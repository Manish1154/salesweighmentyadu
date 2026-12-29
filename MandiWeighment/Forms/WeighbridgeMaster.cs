using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MandiWeighment.Data;
using sql_san;

namespace MandiWeighment.Master
{
    public partial class WeighbridgeMaster : SForm
    {
        private readonly WeighbridgeMasterRepository repository = new WeighbridgeMasterRepository();
        private readonly KantaAudit audit = new KantaAudit();
        private static readonly CameraMode[] CameraModes = {
            CameraMode.None, CameraMode.Front, CameraMode.Top, CameraMode.Back,
            CameraMode.FrontTop, CameraMode.FrontBack, CameraMode.TopBack, CameraMode.All
        };
        private string currentId;
        private DataRow original;

        public WeighbridgeMaster()
        {
            InitializeComponent();
            chkAnprFirst.CheckedChanged += delegate { txtAnprFirst.Enabled = chkAnprFirst.Checked; };
            chkAnprSecond.CheckedChanged += delegate { txtAnprSecond.Enabled = chkAnprSecond.Checked; };
            chkAnprThird.CheckedChanged += delegate { txtAnprThird.Enabled = chkAnprThird.Checked; };
            txtAnprFirst.Enabled = false;
            txtAnprSecond.Enabled = false;
            txtAnprThird.Enabled = false;
        }

        private void Katta_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                label20.Visible = txtVarietySlip.Visible = cbLastVarietySlip.Visible = GWControl.FACTORY_CODE == 50;
                LoadGrid();
            }
            catch (SqlException ex) { MessageBox.Show(this, ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message); }
        }

        private bool ValidateSettings()
        {
            errorProvider1.Clear();
            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtKattaNumber.Text))
            {
                errorProvider1.SetError(txtKattaNumber, "Cannot be blank.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtmachineid.Text))
            {
                errorProvider1.SetError(txtmachineid, "Cannot be blank.");
                valid = false;
            }
            if (ddlcameramode.SelectedIndex < 0)
            {
                errorProvider1.SetError(ddlcameramode, "Select a camera mode.");
                valid = false;
            }
            if (ddlcameramode.SelectedIndex >= 0)
            {
                CameraMode mode = CameraModes[ddlcameramode.SelectedIndex];
                if (CameraSelection.HasFront(mode))
                    valid = ValidateCamera(txt_IP_I, txt_User_I, txt_Pass_I) && valid;
                if (CameraSelection.HasTop(mode))
                    valid = ValidateCamera(txt_IP_II, txt_User_II, txt_Pass_II) && valid;
                if (CameraSelection.HasBack(mode))
                    valid = ValidateCamera(txt_IP_III, txt_User_III, txt_Pass_III) && valid;
            }
            if (chkAnprFirst.Checked && string.IsNullOrWhiteSpace(txtAnprFirst.Text))
            {
                errorProvider1.SetError(txtAnprFirst, "Enter the ANPR device ID.");
                valid = false;
            }
            if (chkAnprSecond.Checked && string.IsNullOrWhiteSpace(txtAnprSecond.Text))
            {
                errorProvider1.SetError(txtAnprSecond, "Enter the ANPR device ID.");
                valid = false;
            }
            if (chkAnprThird.Checked && string.IsNullOrWhiteSpace(txtAnprThird.Text))
            {
                errorProvider1.SetError(txtAnprThird, "Enter the ANPR device ID.");
                valid = false;
            }
            valid = ValidateNumber(txtBAUDRATE, 999999) && valid;
            valid = ValidateNumber(txtDIGITIZERTYPE, 999) && valid;
            return valid;
        }

        private bool ValidateNumber(TextBox field, int maximum)
        {
            int number;
            if (string.IsNullOrWhiteSpace(field.Text) ||
                (int.TryParse(field.Text, out number) && number >= 0 && number <= maximum))
                return true;
            errorProvider1.SetError(field, "Enter a non-negative number within the allowed range.");
            return false;
        }

        private bool ValidateCamera(params TextBox[] fields)
        {
            bool valid = true;
            foreach (TextBox field in fields)
            {
                if (!string.IsNullOrWhiteSpace(field.Text)) continue;
                errorProvider1.SetError(field, "Cannot be blank.");
                valid = false;
            }
            return valid;
        }

        private Dictionary<string, object> GetValues()
        {
            int baud, digitizer;
            int.TryParse(txtBAUDRATE.Text, out baud);
            int.TryParse(txtDIGITIZERTYPE.Text, out digitizer);
            return new Dictionary<string, object> {
                { "K_KANTA_NAME", txtKattaNumber.Text.Trim() }, { "K_IP", txtmachineip.Text.Trim() },
                { "K_COMPUTERID", txtmachineid.Text.Trim() },
                { "K_CAMERAI_IP", txt_IP_I.Text.Trim() }, { "K_CAMERAI_USER", txt_User_I.Text.Trim() },
                { "K_CAMERAI_PASS", txt_Pass_I.Text.Trim() }, { "K_CAMERAII_IP", txt_IP_II.Text.Trim() },
                { "K_CAMERAII_USER", txt_User_II.Text.Trim() }, { "K_CAMERAII_PASS", txt_Pass_II.Text.Trim() },
                { "K_CAMERAIII_IP", txt_IP_III.Text.Trim() }, { "K_CAMERAIII_USER", txt_User_III.Text.Trim() },
                { "K_CAMERAIII_PASS", txt_Pass_III.Text.Trim() },
                { "K_CAMERA_MODE", (int)CameraModes[ddlcameramode.SelectedIndex] },
                { "K_CAMERAI_IS_ANPR", chkAnprFirst.Checked }, { "K_CAMERAII_IS_ANPR", chkAnprSecond.Checked },
                { "K_CAMERAIII_IS_ANPR", chkAnprThird.Checked },
                { "K_ANPR_FIRST", txtAnprFirst.Text.Trim() }, { "K_ANPR_SECOND", txtAnprSecond.Text.Trim() },
                { "K_ANPR_THIRD", txtAnprThird.Text.Trim() },
                { "K_AI", chkAI.Checked ? 1 : 0 }, { "K_AI_API_URL", txtAIAPIUrl.Text.Trim() },
                { "K_WEIGHTPORTNAME", cmbWeightPortName.Text.Trim() }, { "K_BUTTONPORTNAME", cmbButtonPortName.Text.Trim() },
                { "K_LPTPORT", cmbLptPort.Text.Trim() }, { "K_ALLOW_GROSS", cbGross.Checked },
                { "K_ALLOW_TARE", cbTare.Checked }, { "K_BAUDRATE", baud },
                { "K_DIGITIZERTYPE", digitizer }, { "K_VOICE", CbVoice.Checked ? 1 : 0 }
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateSettings()) return;
            bool saved = false;
            try
            {
                Dictionary<string, object> values = GetValues();
                bool insert = currentId == null;
                int id = insert ? int.Parse(repository.getid()) + 1 : int.Parse(currentId);
                if (!repository.SaveSettings(id, insert, values))
                    throw new InvalidOperationException("The weighbridge settings were not saved.");
                saved = true;
                if (!insert && original != null)
                {
                    foreach (KeyValuePair<string, object> value in values)
                    {
                        string oldValue = Convert.ToString(original[value.Key]).Trim();
                        string newValue = Convert.ToString(value.Value).Trim();
                        if (original[value.Key] is bool)
                            newValue = Convert.ToBoolean(value.Value) ? "True" : "False";
                        if (oldValue != newValue)
                            audit.InsertVibLog(id.ToString(), "0", "WeighbridgeMaster", value.Key, oldValue, newValue);
                    }
                    if (GWControl.FACTORY_CODE == 50 && original["K_LAST_VARITY_SLIP"].ToString() != txtVarietySlip.Text.Trim())
                    {
                        if (!repository.UpdatekantaLastVARITY_SLIP(id.ToString(), txtVarietySlip.Text.Trim()))
                            throw new InvalidOperationException("The last variety slip was not updated.");
                        audit.InsertVibLog(id.ToString(), "0", "WeighbridgeMaster", "K_LAST_VARITY_SLIP",
                            original["K_LAST_VARITY_SLIP"].ToString(), txtVarietySlip.Text.Trim());
                    }
                }
                MessageBox.Show(this, "Saved successfully.");
                ResetForm();
                LoadGrid();
            }
            catch (SqlException ex) { ShowSaveError(saved, ex.Message); }
            catch (InvalidOperationException ex) { ShowSaveError(saved, ex.Message); }
            catch (FormatException ex) { ShowSaveError(saved, ex.Message); }
            catch (OverflowException ex) { ShowSaveError(saved, ex.Message); }
        }

        private void ShowSaveError(bool saved, string message)
        {
            MessageBox.Show(this, (saved ? "Settings were saved, but follow-up failed: " : "Unable to save settings: ") + message);
            if (saved) ResetForm();
        }

        private void LoadGrid()
        {
            gv_dispaly.DataSource = repository.GetData().Tables[0];
        }

        private void ResetForm()
        {
            currentId = null;
            original = null;
            txtKattaNumber.Enabled = true;
            txtKattaNumber.Clear();
            txtmachineip.Clear(); txtmachineid.Clear();
            txt_IP_I.Clear(); txt_User_I.Clear(); txt_Pass_I.Clear();
            txt_IP_II.Clear(); txt_User_II.Clear(); txt_Pass_II.Clear();
            txt_IP_III.Clear(); txt_User_III.Clear(); txt_Pass_III.Clear();
            chkAnprFirst.Checked = chkAnprSecond.Checked = chkAnprThird.Checked = false;
            txtAnprFirst.Clear(); txtAnprSecond.Clear(); txtAnprThird.Clear();
            chkAI.Checked = false; txtAIAPIUrl.Clear();
            cbGross.Checked = cbTare.Checked = CbVoice.Checked = false;
            cmbWeightPortName.SelectedIndex = cmbButtonPortName.SelectedIndex = cmbLptPort.SelectedIndex = -1;
            ddlcameramode.SelectedIndex = 0;
            txtBAUDRATE.Clear(); txtDIGITIZERTYPE.Clear(); txtVarietySlip.Clear();
            cbLastVarietySlip.Checked = false;
            errorProvider1.Clear();
        }

        private void gv_dispaly_DoubleClick(object sender, EventArgs e)
        {
            if (gv_dispaly.SelectedRows.Count == 0) return;
            try
            {
                currentId = Convert.ToString(gv_dispaly.SelectedRows[0].Cells["K_ID"].Value);
                original = repository.getDataRow(currentId);
                if (original == null) throw new InvalidOperationException("The weighbridge no longer exists.");
                txtKattaNumber.Text = Convert.ToString(original["K_KANTA_NAME"]);
                txtKattaNumber.Enabled = false;
                txtmachineip.Text = Convert.ToString(original["K_IP"]);
                txtmachineid.Text = Convert.ToString(original["K_COMPUTERID"]);
                txt_IP_I.Text = Convert.ToString(original["K_CAMERAI_IP"]);
                txt_User_I.Text = Convert.ToString(original["K_CAMERAI_USER"]);
                txt_Pass_I.Text = Convert.ToString(original["K_CAMERAI_PASS"]);
                txt_IP_II.Text = Convert.ToString(original["K_CAMERAII_IP"]);
                txt_User_II.Text = Convert.ToString(original["K_CAMERAII_USER"]);
                txt_Pass_II.Text = Convert.ToString(original["K_CAMERAII_PASS"]);
                txt_IP_III.Text = Convert.ToString(original["K_CAMERAIII_IP"]);
                txt_User_III.Text = Convert.ToString(original["K_CAMERAIII_USER"]);
                txt_Pass_III.Text = Convert.ToString(original["K_CAMERAIII_PASS"]);
                int storedMode = Convert.ToInt32(original["K_CAMERA_MODE"]);
                int selectedMode = Array.IndexOf(CameraModes, (CameraMode)storedMode);
                if (selectedMode < 0)
                    throw new InvalidOperationException("The saved camera mode is invalid.");
                ddlcameramode.SelectedIndex = selectedMode;
                chkAnprFirst.Checked = Convert.ToBoolean(original["K_CAMERAI_IS_ANPR"]);
                chkAnprSecond.Checked = Convert.ToBoolean(original["K_CAMERAII_IS_ANPR"]);
                chkAnprThird.Checked = Convert.ToBoolean(original["K_CAMERAIII_IS_ANPR"]);
                txtAnprFirst.Text = Convert.ToString(original["K_ANPR_FIRST"]);
                txtAnprSecond.Text = Convert.ToString(original["K_ANPR_SECOND"]);
                txtAnprThird.Text = Convert.ToString(original["K_ANPR_THIRD"]);
                chkAI.Checked = Convert.ToInt32(original["K_AI"]) != 0;
                txtAIAPIUrl.Text = Convert.ToString(original["K_AI_API_URL"]);
                cbGross.Checked = Convert.ToBoolean(original["K_ALLOW_GROSS"]);
                cbTare.Checked = Convert.ToBoolean(original["K_ALLOW_TARE"]);
                CbVoice.Checked = Convert.ToInt32(original["K_VOICE"]) != 0;
                cmbWeightPortName.Text = Convert.ToString(original["K_WEIGHTPORTNAME"]).Trim();
                cmbButtonPortName.Text = Convert.ToString(original["K_BUTTONPORTNAME"]).Trim();
                cmbLptPort.Text = Convert.ToString(original["K_LPTPORT"]).Trim();
                txtBAUDRATE.Text = Convert.ToString(original["K_BAUDRATE"]);
                txtDIGITIZERTYPE.Text = Convert.ToString(original["K_DIGITIZERTYPE"]);
                txtVarietySlip.Text = Convert.ToString(original["K_LAST_VARITY_SLIP"]);
            }
            catch (SqlException ex) { ResetForm(); MessageBox.Show(this, ex.Message); }
            catch (InvalidOperationException ex) { ResetForm(); MessageBox.Show(this, ex.Message); }
            catch (FormatException ex) { ResetForm(); MessageBox.Show(this, ex.Message); }
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            e.Cancel = true;
            if (e.Row == null || MessageBox.Show(this, "Delete this weighbridge?", "Confirm",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
            try
            {
                if (!repository.DeleteData(Convert.ToString(e.Row.Cells["K_ID"].Value)))
                    throw new InvalidOperationException("The weighbridge was not deleted.");
                ResetForm();
                LoadGrid();
            }
            catch (SqlException ex) { MessageBox.Show(this, ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message); }
        }

        private void button3_Click(object sender, EventArgs e) { ResetForm(); }
        private void btnDelete_Click(object sender, EventArgs e) { Close(); }
        private void Katta_FormClosed(object sender, FormClosedEventArgs e) { }
        private void txtKattaNumber_Leave(object sender, EventArgs e)
        {
            if (currentId != null || string.IsNullOrWhiteSpace(txtKattaNumber.Text)) return;
            try
            {
                if (repository.GetKattaNo(txtKattaNumber.Text.Trim()) == txtKattaNumber.Text.Trim())
                {
                    MessageBox.Show(this, "This weighbridge number already exists.");
                    txtKattaNumber.Clear();
                    txtKattaNumber.Focus();
                }
            }
            catch (SqlException ex) { MessageBox.Show(this, ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message); }
        }
    }
}
