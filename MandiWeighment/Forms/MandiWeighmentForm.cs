using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Interlocked = System.Threading.Interlocked;
using MandiWeighment.Data;
using MandiWeighment.Printing;
using LibVLCSharp.Shared;

namespace MandiWeighment.Forms
{
    public partial class MandiWeighmentForm : Form
    {
        private static int zeroRequired;
        private readonly MandiRepository repository = new MandiRepository();
        private readonly DigitizerType digitizer = new DigitizerType();
        private readonly SerialPort port = new SerialPort();
        private readonly object weightLock = new object();
        private readonly bool developmentMode = GWControl.DIGITIZER_DEVELOPMENT_MODE;
        private MandiKanta kanta;
        private MandiDetails current;
        private MandiDetails lastSavedWeighment;
        private decimal liveWeight;
        private long lastReadingTicks;
        private bool hasReading;
        private long stabilityGeneration;
        private long sampledGeneration;
        private string indicatorError = "Waiting for indicator data";
        private decimal previousWeight;
        private int stableSamples;
        private readonly List<CameraPreview> cameraPreviews = new List<CameraPreview>();
        private LibVLC cameraLibrary;
        private string resolvedVehicle;
        private bool reviewLoadedPending;
        private readonly Timer anprTimer = new Timer { Interval = 2000 };
        private readonly Dictionary<string, long> seenAnpr = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        private bool anprPollRunning;
        private bool anprBaselineEstablished;
        private bool capturingImages;
        private bool resetAfterZero;

        public MandiWeighmentForm()
        {
            InitializeComponent();
            btnSave.Enabled = false;
            btnPrint.Enabled = false;
            txtVehicleNo.Leave += VehicleNo_Leave;
            txtVehicleNo.TextChanged += VehicleNo_TextChanged;
            anprTimer.Tick += AnprTimer_Tick;
        }

        private void MandiWeighmentForm_Load(object sender, EventArgs e)
        {
            try
            {
                GWControl.ClearKanta();
                kanta = repository.GetKanta(!developmentMode);
                GWControl.SetKanta(kanta);
                if (developmentMode)
                {
                    Text = "Mandi Weighment - SIMULATED WEIGHT (SAVES TRANSACTIONS)";
                    lblIndicator.Text = "SIMULATED WEIGHT - waiting for weight.txt; saves to database";
                }
                else
                {
                    port.PortName = GWControl.KANTA_WEIGHTPORTNAME;
                    port.BaudRate = GWControl.KANTA_BAUDRATE;
                    port.DataBits = 8;
                    port.Parity = Parity.None;
                    port.StopBits = StopBits.One;
                    port.ReadTimeout = 1000;
                    port.DataReceived += Port_DataReceived;
                    port.Open();
                }
                weightTimer.Start();
                UpdateModeAvailability();
                StartCameraPreviews();
                if (kanta.CameraMode != (int)CameraMode.None &&
                    (!string.IsNullOrEmpty(kanta.Device1) || !string.IsNullOrEmpty(kanta.Device2) || !string.IsNullOrEmpty(kanta.Device3)))
                {
                    anprTimer.Start();
                    AnprTimer_Tick(this, EventArgs.Empty);
                }
                else
                    lblAnprStatus.Text = "ANPR unavailable: no selected ANPR camera.";
            }
            catch (SqlException ex) { ShowSetupError(ex.Message); }
            catch (InvalidOperationException ex) { ShowSetupError(ex.Message); }
            catch (IOException ex) { ShowSetupError(ex.Message); }
            catch (UnauthorizedAccessException ex) { ShowSetupError(ex.Message); }
            catch (ArgumentException ex) { ShowSetupError(ex.Message); }
        }

        private async void AnprTimer_Tick(object sender, EventArgs e)
        {
            if (anprPollRunning) return;
            anprPollRunning = true;
            try
            {
                List<AnprReading> readings = await Task.Run(delegate { return repository.GetLatestAnpr(kanta); });
                if (IsDisposed || Disposing) return;
                List<string> fresh = new List<string>();
                foreach (AnprReading reading in readings)
                {
                    long previous;
                    if (anprBaselineEstablished && seenAnpr.TryGetValue(reading.Device, out previous) &&
                        reading.Id > previous && reading.VehicleNo.Length > 0)
                        fresh.Add(reading.VehicleNo);
                    seenAnpr[reading.Device] = reading.Id;
                }
                anprBaselineEstablished = true;
                lblAnprStatus.Text = "ANPR:\n" + string.Join("\n", readings.Select(r =>
                    r.Device + ": " + (r.VehicleNo.Length == 0 ? "no reading" : r.VehicleNo)));
                string[] vehicles = fresh.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
                if (vehicles.Length > 1)
                    lblAnprStatus.Text += "\nConflicting new readings; enter the correct vehicle manually.";
                else if (vehicles.Length == 1)
                {
                    if (vehicles[0].Length > txtVehicleNo.MaxLength)
                        lblAnprStatus.Text += "\nVehicle number exceeds the 50-character limit.";
                    else
                    {
                        txtVehicleNo.Text = vehicles[0];
                        if (current == null)
                            ResolveVehicle(vehicles[0]);
                        else
                            lblAnprStatus.Text += "\nSaved transaction vehicle: " + current.VehicleNo;
                    }
                }
            }
            catch (SqlException ex) { if (!IsDisposed) lblAnprStatus.Text = "ANPR unavailable: " + ex.Message; }
            catch (InvalidOperationException ex) { if (!IsDisposed) lblAnprStatus.Text = "ANPR unavailable: " + ex.Message; }
            catch (FormatException ex) { if (!IsDisposed) lblAnprStatus.Text = "Invalid ANPR reading: " + ex.Message; }
            catch (OverflowException ex) { if (!IsDisposed) lblAnprStatus.Text = "Invalid ANPR reading: " + ex.Message; }
            finally { anprPollRunning = false; }
        }

        private void StartCameraPreviews()
        {
            CameraMode mode = (CameraMode)kanta.CameraMode;
            if (mode == CameraMode.None)
                return;
            try
            {
                Core.Initialize();
                cameraLibrary = new LibVLC("--rtsp-tcp", "--no-audio", "--quiet");
                if (CameraSelection.HasFront(mode))
                    cameraPreviews.Add(new CameraPreview(cameraLibrary, this, new Point(850, 35), "Front", "URLFRONT", kanta.Front));
                if (CameraSelection.HasTop(mode))
                    cameraPreviews.Add(new CameraPreview(cameraLibrary, this, new Point(850, 205), "Top", "URLTOP", kanta.Top));
                if (CameraSelection.HasBack(mode))
                    cameraPreviews.Add(new CameraPreview(cameraLibrary, this, new Point(850, 375), "Back", "URLBACK", kanta.Back));
            }
            catch (DllNotFoundException)
            {
                MessageBox.Show(this, "Camera video is unavailable: VLC native files are missing.");
            }
            catch (BadImageFormatException)
            {
                MessageBox.Show(this, "Camera video is unavailable: VLC does not match the application architecture.");
            }
            catch (VLCException)
            {
                MessageBox.Show(this, "Camera video could not be initialized.");
            }
        }

        private void ShowSetupError(string message)
        {
            lblIndicator.Text = "Indicator setup failed: " + message;
            MessageBox.Show(this, lblIndicator.Text, "Mandi Weighment", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string text;
                digitizer.getWeight(port, GWControl.KANTA_DIGITIZERTYPE, out text);
                RecordWeight(text, "Invalid weight from indicator");
            }
            catch (TimeoutException ex) { SetIndicatorError("Indicator timeout: " + ex.Message); }
            catch (IOException ex) { SetIndicatorError("Indicator error: " + ex.Message); }
            catch (InvalidOperationException ex) { SetIndicatorError("Indicator error: " + ex.Message); }
            catch (UnauthorizedAccessException ex) { SetIndicatorError("Indicator error: " + ex.Message); }
            catch (FormatException ex) { SetIndicatorError("Invalid indicator data: " + ex.Message); }
            catch (OverflowException ex) { SetIndicatorError("Invalid indicator data: " + ex.Message); }
            catch (ArgumentOutOfRangeException ex) { SetIndicatorError("Invalid indicator data: " + ex.Message); }
        }

        private void ReadDevelopmentWeight(string path)
        {
            try
            {
                RecordWeight(File.ReadAllText(path), "weight.txt must contain a non-negative whole number of kilograms");
            }
            catch (IOException ex) { SetIndicatorError("Unable to read weight.txt: " + ex.Message); }
            catch (UnauthorizedAccessException ex) { SetIndicatorError("Unable to read weight.txt: " + ex.Message); }
        }

        private void RecordWeight(string text, string invalidMessage)
        {
            decimal weight;
            if (!decimal.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out weight) || weight < 0)
            {
                SetIndicatorError(invalidMessage);
                return;
            }
            lock (weightLock)
            {
                long now = Stopwatch.GetTimestamp();
                bool interrupted = !hasReading || now - lastReadingTicks > Stopwatch.Frequency * 2L;
                if (interrupted || Math.Abs(liveWeight - weight) > 5 || (liveWeight == 0) != (weight == 0))
                    stabilityGeneration++;
                if (weight == 0)
                    Interlocked.Exchange(ref zeroRequired, 0);
                liveWeight = weight;
                lastReadingTicks = now;
                hasReading = true;
                indicatorError = null;
            }
        }

        private void SetIndicatorError(string error)
        {
            lock (weightLock)
            {
                if (hasReading)
                    stabilityGeneration++;
                hasReading = false;
                indicatorError = error;
            }
        }

        private bool GetRecentWeight(out decimal weight, out string error, out long generation, out bool waitingForZero)
        {
            lock (weightLock)
            {
                weight = liveWeight;
                error = indicatorError;
                generation = stabilityGeneration;
                waitingForZero = Interlocked.CompareExchange(ref zeroRequired, 0, 0) != 0;
                if (!hasReading || (Stopwatch.GetTimestamp() - lastReadingTicks) > Stopwatch.Frequency * 2L)
                {
                    if (string.IsNullOrEmpty(error))
                        error = "Indicator data is not current";
                    return false;
                }
                return true;
            }
        }

        private void ResetWeightCycle()
        {
            lock (weightLock)
            {
                Interlocked.Exchange(ref zeroRequired, 1);
                stabilityGeneration++;
                resetAfterZero = true;
            }
        }

        private void weightTimer_Tick(object sender, EventArgs e)
        {
            if (developmentMode)
                ReadDevelopmentWeight(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "weight.txt"));
            decimal weight;
            string error;
            long generation;
            bool waitingForZero;
            if (!GetRecentWeight(out weight, out error, out generation, out waitingForZero))
            {
                stableSamples = 0;
                lblLiveWeight.Text = "-- kg";
                lblIndicator.ForeColor = Color.DarkRed;
                lblIndicator.Text = developmentMode ? "SIMULATED WEIGHT - " + error + "; saves to database" : error;
                UpdateWeightPreview();
                return;
            }
            if (resetAfterZero && !waitingForZero && !capturingImages)
            {
                if (ReferenceEquals(current, lastSavedWeighment))
                    ResetForm(true);
                else
                    resetAfterZero = false;
            }
            if (generation == sampledGeneration && Math.Abs(weight - previousWeight) <= 5 && weight > 0)
                stableSamples = Math.Min(stableSamples + 1, 31);
            else
                stableSamples = 0;
            sampledGeneration = generation;
            previousWeight = weight;
            lblLiveWeight.Text = weight.ToString("0", CultureInfo.InvariantCulture) + " kg";
            string status = waitingForZero ? "Waiting for zero (0 kg) before the next weighment" :
                weight == 0 ? "Waiting for vehicle weight" :
                stableSamples > 30 ? "Weight stable - preview; save to record" : "Waiting for stable weight";
            if (developmentMode)
            {
                lblIndicator.ForeColor = Color.DarkRed;
                lblIndicator.Text = "SIMULATED WEIGHT - " + status + "; saves to database";
            }
            else
            {
                lblIndicator.ForeColor = !waitingForZero && stableSamples > 30 ? Color.DarkGreen : Color.DarkOrange;
                lblIndicator.Text = status;
            }
            UpdateWeightPreview();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (kanta == null || (!developmentMode && !port.IsOpen))
            {
                MessageBox.Show(this, "The weight indicator is not connected.");
                return;
            }
            if (!rbGross.Checked && !rbTare.Checked)
            {
                MessageBox.Show(this, "No permitted weight mode is available for this transaction.");
                return;
            }
            string vehicle = txtVehicleNo.Text.Trim();
            if (vehicle.Length == 0)
            {
                MessageBox.Show(this, "Enter the vehicle number.");
                txtVehicleNo.Focus();
                return;
            }
            if (current == null && !string.Equals(resolvedVehicle, vehicle, StringComparison.OrdinalIgnoreCase))
            {
                if (!ResolveVehicle(vehicle))
                    return;
                if (current != null)
                {
                    reviewLoadedPending = false;
                    return;
                }
            }
            if (reviewLoadedPending)
            {
                reviewLoadedPending = false;
                MessageBox.Show(this, "Review the loaded pending transaction, then press Save again.");
                return;
            }
            if (current != null && ((rbGross.Checked && current.Gross.HasValue) || (rbTare.Checked && current.Tare.HasValue)))
            {
                MessageBox.Show(this, "This weight is already recorded. Select the missing gross or tare weight.");
                return;
            }
            MandiDetails details = current ?? new MandiDetails
            {
                VehicleNo = vehicle,
                VehicleType = txtVehicleType.Text.Trim(),
                Customer = txtCustomer.Text.Trim(),
                Material = txtMaterial.Text.Trim(),
                Receiver = txtReceiver.Text.Trim(),
                GateEntryNo = txtGateEntry.Text.Trim()
            };
            bool gross = rbGross.Checked;
            try
            {
                CaptureStableWeight();
                current = repository.Save(details, kanta, gross, CaptureStableWeight);
                lastSavedWeighment = current;
                ResetWeightCycle();
                ApplyCurrent();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Unable to save weighment: " + ex.Message, "Mandi Weighment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Mandi Weighment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            capturingImages = true;
            btnSave.Enabled = btnRefresh.Enabled = btnPending.Enabled = btnExit.Enabled = btnPrint.Enabled = false;
            try
            {
                string[] errors = await Task.WhenAll(cameraPreviews.Select(p => p.CaptureToQueue(kanta.Id, current.Id, gross)));
                List<string> failures = errors.Where(error => error != null).ToList();
                CameraMode selected = (CameraMode)kanta.CameraMode;
                int expected = (CameraSelection.HasFront(selected) ? 1 : 0) +
                    (CameraSelection.HasTop(selected) ? 1 : 0) + (CameraSelection.HasBack(selected) ? 1 : 0);
                if (cameraPreviews.Count != expected)
                    failures.Add("One or more selected camera previews could not be initialized.");
                if (failures.Count > 0)
                    MessageBox.Show(this, "Weighment saved, but some camera images were not queued:\n" +
                        string.Join("\n", failures), "Camera capture", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MainForm main = MdiParent as MainForm;
                if (main != null) main.RetryFtpQueue();
                PrintSavedWeighment();
            }
            finally
            {
                capturingImages = false;
                btnRefresh.Enabled = btnPending.Enabled = btnExit.Enabled = true;
                btnPrint.Enabled = current != null;
                UpdateModeAvailability();
            }
        }

        private void VehicleNo_Leave(object sender, EventArgs e)
        {
            string vehicle = txtVehicleNo.Text.Trim();
            if (kanta != null && current == null && vehicle.Length > 0 &&
                !string.Equals(vehicle, resolvedVehicle, StringComparison.OrdinalIgnoreCase))
                ResolveVehicle(vehicle);
        }

        private void VehicleNo_TextChanged(object sender, EventArgs e)
        {
            if (current == null && !string.Equals(txtVehicleNo.Text.Trim(), resolvedVehicle, StringComparison.OrdinalIgnoreCase))
            {
                resolvedVehicle = null;
            }
        }

        private bool ResolveVehicle(string vehicle)
        {
            try
            {
                VehicleResolution result = repository.ResolveVehicle(vehicle);
                resolvedVehicle = result.VehicleNo;
                if (result.Pending != null)
                {
                    current = result.Pending;
                    reviewLoadedPending = true;
                    ApplyCurrent();
                    MessageBox.Show(this, "The pending transaction for this vehicle has been loaded.");
                }
                return true;
            }
            catch (SqlException ex) { MessageBox.Show(this, "Unable to look up the vehicle: " + ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message); }
            catch (ArgumentException ex) { MessageBox.Show(this, ex.Message); }
            return false;
        }

        private void PrintSavedWeighment()
        {
            try
            {
                string text = MandiPrintFormat.Render(MandiPrintFormat.LoadActive(), current, kanta.Id);
                string portName = repository.GetLptPort(kanta.Id);
                LptPrinter.Print(portName, text);
                MessageBox.Show(this, "Weighment saved and sent to " + portName + ". Slip No: " + current.Id);
            }
            catch (SqlException ex) { ShowPrintFailure(ex.Message); }
            catch (Win32Exception ex) { ShowPrintFailure(ex.Message); }
            catch (TimeoutException ex) { ShowPrintFailure(ex.Message); }
            catch (InvalidOperationException ex) { ShowPrintFailure(ex.Message); }
            catch (IOException ex) { ShowPrintFailure(ex.Message); }
            catch (UnauthorizedAccessException ex) { ShowPrintFailure(ex.Message); }
            catch (ArgumentException ex) { ShowPrintFailure(ex.Message); }
        }

        private void ShowPrintFailure(string message)
        {
            MessageBox.Show(this, "Weighment saved (Slip No: " + current.Id +
                "), but printing failed. Do not save it again; use Print to preview and reprint.\n" + message,
                "Printing failed after save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private decimal CaptureStableWeight()
        {
            if (developmentMode)
                ReadDevelopmentWeight(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "weight.txt"));
            decimal weight;
            if (!TryGetStableWeight(out weight))
                throw new InvalidOperationException("A current, stable positive weight is required. After a successful weighment, the indicator must read zero before the next weighment.");
            return weight;
        }

        private bool TryGetStableWeight(out decimal weight)
        {
            string error;
            long generation;
            bool waitingForZero;
            return GetRecentWeight(out weight, out error, out generation, out waitingForZero) && !waitingForZero && stableSamples > 30 &&
                generation == sampledGeneration && Math.Abs(weight - previousWeight) <= 5 && weight > 0;
        }

        private void WeightMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWeightPreview();
        }

        private void UpdateWeightPreview()
        {
            decimal weight;
            string preview = TryGetStableWeight(out weight) ? FormatWeight(weight) : "";
            txtGross.Text = current != null && current.Gross.HasValue
                ? FormatWeight(current.Gross) : (rbGross.Checked ? preview : "");
            txtTare.Text = current != null && current.Tare.HasValue
                ? FormatWeight(current.Tare) : (rbTare.Checked ? preview : "");
        }

        private void ApplyCurrent()
        {
            txtSlip.Text = current.Id.ToString(CultureInfo.InvariantCulture);
            txtVehicleNo.Text = current.VehicleNo;
            txtVehicleType.Text = current.VehicleType;
            txtCustomer.Text = current.Customer;
            txtMaterial.Text = current.Material;
            txtReceiver.Text = current.Receiver;
            txtGateEntry.Text = current.GateEntryNo;
            txtGross.Text = FormatWeight(current.Gross);
            txtTare.Text = FormatWeight(current.Tare);
            txtNet.Text = current.Gross.HasValue && current.Tare.HasValue ? FormatWeight(current.Gross.Value - current.Tare.Value) : "";
            txtGrossDate.Text = FormatDate(current.GrossDate);
            txtTareDate.Text = FormatDate(current.TareDate);
            SetDetailsReadOnly(true);
            UpdateModeAvailability();
            btnPrint.Enabled = true;
            UpdateWeightPreview();
        }

        private void UpdateModeAvailability()
        {
            rbGross.Enabled = kanta != null && kanta.AllowGross && (current == null || !current.Gross.HasValue);
            rbTare.Enabled = kanta != null && kanta.AllowTare && (current == null || !current.Tare.HasValue);
            if (!rbGross.Enabled) rbGross.Checked = false;
            if (!rbTare.Enabled) rbTare.Checked = false;
            if (!rbGross.Checked && !rbTare.Checked)
            {
                if (rbGross.Enabled) rbGross.Checked = true;
                else if (rbTare.Enabled) rbTare.Checked = true;
            }
            btnSave.Enabled = kanta != null && (developmentMode || port.IsOpen) && (rbGross.Enabled || rbTare.Enabled);
        }

        private static string FormatWeight(decimal? weight)
        {
            return weight.HasValue ? weight.Value.ToString("0.##", CultureInfo.InvariantCulture) : "";
        }

        private static string FormatDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("dd-MM-yyyy HH:mm:ss") : "";
        }

        private void SetDetailsReadOnly(bool readOnly)
        {
            txtVehicleNo.ReadOnly = txtVehicleType.ReadOnly = txtCustomer.ReadOnly =
                txtMaterial.ReadOnly = txtReceiver.ReadOnly = txtGateEntry.ReadOnly = readOnly;
        }

        private void btnPending_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable pending = repository.GetPending();
                if (pending.Rows.Count == 0)
                {
                    MessageBox.Show(this, "There are no pending transactions.");
                    return;
                }
                using (Form dialog = new Form())
                using (DataGridView grid = new DataGridView())
                using (Button select = new Button())
                {
                    dialog.Text = "Pending Transactions";
                    dialog.StartPosition = FormStartPosition.CenterParent;
                    dialog.ClientSize = new Size(1000, 400);
                    grid.Dock = DockStyle.Fill;
                    grid.ReadOnly = true;
                    grid.MultiSelect = false;
                    grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    grid.AllowUserToAddRows = false;
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    grid.DataSource = pending;
                    select.Dock = DockStyle.Bottom;
                    select.Text = "Select";
                    select.Height = 36;
                    select.DialogResult = DialogResult.OK;
                    dialog.Controls.Add(grid);
                    dialog.Controls.Add(select);
                    dialog.AcceptButton = select;
                    if (dialog.ShowDialog(this) != DialogResult.OK || grid.CurrentRow == null)
                        return;
                    long id = Convert.ToInt64(grid.CurrentRow.Cells["Slip No"].Value);
                    current = repository.Get(id);
                    ApplyCurrent();
                    if (kanta != null && ((!current.Gross.HasValue && !kanta.AllowGross) ||
                        (!current.Tare.HasValue && !kanta.AllowTare)))
                        MessageBox.Show(this, "The missing weight type is not allowed for this weighbridge. Update Weighbridge Master and reopen this form before completing this transaction.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Unable to load pending transactions: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ResetForm(false);
        }

        private void ResetForm(bool preserveLastPrint)
        {
            resetAfterZero = false;
            current = null;
            resolvedVehicle = null;
            reviewLoadedPending = false;
            txtSlip.Clear();
            txtGross.Clear();
            txtTare.Clear();
            txtNet.Clear();
            txtGrossDate.Clear();
            txtTareDate.Clear();
            txtVehicleNo.Clear();
            txtVehicleType.Clear();
            txtCustomer.Clear();
            txtMaterial.Clear();
            txtReceiver.Clear();
            txtGateEntry.Clear();
            SetDetailsReadOnly(false);
            UpdateModeAvailability();
            btnPrint.Enabled = preserveLastPrint && lastSavedWeighment != null;
            UpdateWeightPreview();
            txtVehicleNo.Focus();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MandiDetails printDetails = current ?? lastSavedWeighment;
            if (printDetails == null)
                return;
            try
            {
                string text = MandiPrintFormat.Render(MandiPrintFormat.LoadActive(), printDetails, kanta.Id);
                using (Form preview = new Form())
                using (TextBox content = new TextBox())
                using (Button print = new Button())
                {
                    preview.Text = "LPT Print Preview";
                    preview.StartPosition = FormStartPosition.CenterParent;
                    preview.ClientSize = new Size(850, 500);
                    content.Multiline = true;
                    content.ReadOnly = true;
                    content.ScrollBars = ScrollBars.Both;
                    content.WordWrap = false;
                    content.Font = new Font(FontFamily.GenericMonospace, 10F);
                    content.Dock = DockStyle.Fill;
                    content.Text = text;
                    print.Text = "Print to LPT";
                    print.Dock = DockStyle.Bottom;
                    print.Height = 36;
                    print.Click += delegate
                    {
                        try
                        {
                            string portName = repository.GetLptPort(kanta.Id);
                            LptPrinter.Print(portName, text);
                            MessageBox.Show(preview, "Slip sent to " + portName + ".");
                        }
                        catch (SqlException ex) { MessageBox.Show(preview, "Printing failed: " + ex.Message); }
                        catch (Win32Exception ex) { MessageBox.Show(preview, "Printing failed: " + ex.Message); }
                        catch (TimeoutException ex) { MessageBox.Show(preview, "Printing failed: " + ex.Message); }
                        catch (IOException ex) { MessageBox.Show(preview, "Printing failed: " + ex.Message); }
                        catch (UnauthorizedAccessException ex) { MessageBox.Show(preview, "Printing failed: " + ex.Message); }
                        catch (InvalidOperationException ex) { MessageBox.Show(preview, "Printing failed: " + ex.Message); }
                        catch (ArgumentException ex) { MessageBox.Show(preview, "Printing failed: " + ex.Message); }
                    };
                    preview.Controls.Add(content);
                    preview.Controls.Add(print);
                    preview.ShowDialog(this);
                }
            }
            catch (IOException ex) { MessageBox.Show(this, "Unable to preview: " + ex.Message); }
            catch (UnauthorizedAccessException ex) { MessageBox.Show(this, "Unable to preview: " + ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(this, "Unable to preview: " + ex.Message); }
            catch (ArgumentException ex) { MessageBox.Show(this, "Unable to preview: " + ex.Message); }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MandiWeighmentForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (capturingImages)
            {
                e.Cancel = true;
                MessageBox.Show(this, "Please wait for camera capture and printing to finish.");
                return;
            }
            weightTimer.Stop();
            anprTimer.Stop();
            anprTimer.Dispose();
            foreach (CameraPreview preview in cameraPreviews)
                preview.Dispose();
            cameraPreviews.Clear();
            if (cameraLibrary != null)
                cameraLibrary.Dispose();
            port.DataReceived -= Port_DataReceived;
            if (port.IsOpen)
                port.Close();
            port.Dispose();
        }
    }
}
