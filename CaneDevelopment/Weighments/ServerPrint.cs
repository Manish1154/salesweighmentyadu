using Newtonsoft.Json;
using sql_san;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class ServerPrint : SForm
    {
        QueryClass CLA = new QueryClass();
        BackgroundWorker bgInsert = null;
        public static bool IsActve = false;
        public static string _URL = "";
        public static string _PrintCounter = "";
        public ServerPrint()
        {
            InitializeComponent();
        }
        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                cbSeason.SelectedIndex = 0;
                cbPrintSource.SelectedIndex = 0;
                _URL = ConfigurationManager.AppSettings["PrintURLLocal"].ToString();
                _PrintCounter = ConfigurationManager.AppSettings["PrintCounter"].ToString();
                lblCounter.Text = "Counter: " + _PrintCounter;
                btnSave.Text = "Start";
                btnSave.BackColor = System.Drawing.Color.Green;
                btnSave.ForeColor = System.Drawing.Color.White;
                bgInsert = new BackgroundWorker();
                bgInsert.WorkerSupportsCancellation = true;
                bgInsert.DoWork += isSyncForInsert;// Local To Server
                bgInsert.RunWorkerCompleted += rewriteOnlineStatus;
                bgInsert.RunWorkerAsync();
            }
            catch (Exception ex) { }
        }

        private void isSyncForInsert(object sender, DoWorkEventArgs e)
        {
            //string WaitSec = ConfigurationManager.AppSettings["WaitSec"].ToString();
            int minute;
            //int.TryParse(WaitSec, out minute);
            minute = 10;
            //if (minute <= 2) { minute = 2; };
            //string RowCount = ConfigurationManager.AppSettings["LTS_CRowCount"].ToString();
            //int _RowCount;
            //int.TryParse(RowCount, out _RowCount);
            //if (_RowCount <= 0) { _RowCount = 1; }
            //else if (_RowCount > 20000) { _RowCount = 20000; }
            while (true)
            {
                if (IsActve)
                {
                    GetDataForPrint();
                    System.Threading.Thread.Sleep(1000 * minute);
                    SetServer("Please Wait");
                }
                else
                {
                    SetServer(" ");
                    System.Threading.Thread.Sleep(1000 * 1);
                }
            }
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            // GetDataForPrint();
            if (IsActve)
            {
                IsActve = false;
                btnSave.Text = "Start";
                btnSave.BackColor = System.Drawing.Color.Green;
                btnSave.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                IsActve = true;
                btnSave.Text = "Stop";
                btnSave.BackColor = System.Drawing.Color.Red;
                btnSave.ForeColor = System.Drawing.Color.White;
            }
            DataSet dsa = CLA.BindaAPIGetData();

            if (dsa != null)
            {
                var url = "https://testapigateway.upexciseonline.co/retailpos/v1.0.0/weighingbridgecontroller/saveweighingbridge";
                var bearerToken = "ba19d949-90a3-3b37-9eb8-7f4f67e7caba";

                try
                {
                    // Manually create JSON string (replace with your actual dsa object fields)
                    // Example: assuming dsa has fields Field1 and Field2
                    string json = "{ \"Field1\": \"" + dsa+ "\", \"Field2\": \"" + dsa + "\" }";

                    using (WebClient client = new WebClient())
                    {
                        client.Headers[HttpRequestHeader.ContentType] = "application/json";
                        client.Headers[HttpRequestHeader.Authorization] = "Bearer " + bearerToken;

                        // Post the data as a string
                        string response = client.UploadString(url, "POST", json);

                        MessageBox.Show($"Response from API: {response}", "API Response", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (WebException ex)
                {
                    using (var reader = new System.IO.StreamReader(ex.Response.GetResponseStream()))
                    {
                        string responseText = reader.ReadToEnd();
                        MessageBox.Show($"Error: {responseText}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("DataSet is null", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            //var url = "https://testapigateway.upexciseonline.co/retailpos/v1.0.0/weighingbridgecontroller/saveweighingbridge";
            //string json = JsonConvert.SerializeObject(dsa, Formatting.Indented);
            //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            //var bearerToken = "ba19d949-90a3-3b37-9eb8-7f4f67e7caba";
            //request.Headers.Add("Authorization", "Basic " + bearerToken);
            //request.Method = "GET";
            //request.ContentType = "Bearer/json";
            //var content = new StringContent(json, Encoding.UTF8, "application/json");
            //WebResponse response = request.GetResponse();



            //if (dsa != null)
            //{
            //    string json = JsonConvert.SerializeObject(dsa, Formatting.Indented);

            //    var url = "https://testapigateway.upexciseonline.co/retailpos/v1.0.0/weighingbridgecontroller/saveweighingbridge";

            //    var bearerToken = "ba19d949-90a3-3b37-9eb8-7f4f67e7caba";
            //    try
            //    {
            //        using (var client = new HttpClient())
            //        {
            //            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

            //            var content = new StringContent(json, Encoding.UTF8, "application/json");

            //            HttpResponseMessage response = await client.PostAsync(url, content);

            //            response.EnsureSuccessStatusCode();

            //            string responseBody = await response.Content.ReadAsStringAsync();
            //            MessageBox.Show($"Response from API: {responseBody}", "API Response", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        }
            //    }
            //    catch (HttpRequestException ex)
            //    {
            //        MessageBox.Show($"Error: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("DataSet is null", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}        
            SetServer("");
        SetError("");
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            IsActve = false;
            while (bgInsert.IsBusy)
            {
                bgInsert.CancelAsync();
                bgInsert.Dispose();
                break;
            }
            this.Close();
        }

        private void rewriteOnlineStatus(object sender, RunWorkerCompletedEventArgs e)
        {
            //Subs.Connection connection = new Subs.Connection();
            //changeStatus(connection.isDbAvail());
        }

        void SetServer(string mgs)
        {
            try
            {
                if (lblMsg.InvokeRequired)
                {
                    lblMsg.Invoke(new MethodInvoker(delegate
                    {
                        lblMsg.Text = mgs;
                    }));
                }
            }
            catch (Exception ex)
            {
            }


        }

        void SetError(string mgs)
        {
            try
            {
                if (lblError.InvokeRequired)
                {
                    lblError.Invoke(new MethodInvoker(delegate
                    {
                        lblError.Text = mgs;
                    }));
                }
            }
            catch (Exception ex)
            {
            }
        }


        string GetSeason()
        {
            string mgs = "";
            try
            {
                if (cbSeason.InvokeRequired)
                {
                    cbSeason.Invoke(new MethodInvoker(delegate
                    {
                        mgs = cbSeason.SelectedItem.ToString();
                    }));
                }
            }
            catch (Exception ex)
            {
            }
            return mgs;
        }

        void GetDataForPrint()
        {
            try
            {
                ASCIIEncoding encoding = new ASCIIEncoding();
                string SeasonSelected = GetSeason();
                if (_URL.Length <= 0)
                {
                    SetServer("Url Not Found");
                    Thread.Sleep(3 * 1000);
                    return;
                }
                if (SeasonSelected.Length <= 0)
                {
                    SetServer("Season Not Found");
                    Thread.Sleep(3 * 1000);
                    return;
                }
                if (_PrintCounter.Length <= 0)
                {
                    SetServer("Print Counter Not Found");
                    Thread.Sleep(3 * 1000);
                    return;
                }
                SetError(" ");
                SetServer("Getting Data");                
                if (SeasonSelected.Trim().Length <= 0)
                {
                    SetError("Invalid Session");
                    Thread.Sleep(1000 * 2);
                    return;
                }
                string postData = "season=" + SeasonSelected + "&Type=0&Factory=" + GWControl.FACTORY_CODE+"&Counter="+ _PrintCounter + "&IP=" + GWControl.LocalIPAddress + "&ComputerName=" + GWControl.HostName;
                byte[] data = encoding.GetBytes(postData);
                HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(_URL);
                objRequest.Method = "POST";
                objRequest.ContentType = "application/x-www-form-urlencoded";
                objRequest.ContentLength = data.Length;
                Stream stream = objRequest.GetRequestStream();
                stream.Write(data, 0, data.Length);
                stream.Close();
                WebResponse response = objRequest.GetResponse();
                stream = response.GetResponseStream();
                StreamReader sr99 = new StreamReader(stream);
                string result = sr99.ReadToEnd();
                result = result.Replace('^', ' ');
                bool Isprint = true;
                if (result.Trim().ToLower() == "no data found")
                {
                    SetServer("No Data Found " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
                    return;
                }
                if (!result.Contains("vibrepver3625253"))
                {
                    Isprint = false;
                    SetServer("Something Went Wrong " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
                }
                string FileName = "print.vib";
                StreamWriter writer = new StreamWriter(FileName);
                writer.Write(result);
                writer.Close();
                if (Isprint)
                {
                    string RunFile = "PRINT_";
                    RunFile += "LPT1".Trim() + ".bat";
                    System.Diagnostics.Process.Start(RunFile);
                }
            }
            catch (Exception ex)
            {
                SetError(ex.Message);
            }
        }

        private void ServerPrint_FormClosing(object sender, FormClosingEventArgs e)
        {
            IsActve = false;
            while (bgInsert.IsBusy)
            {
                bgInsert.CancelAsync();
                bgInsert.Dispose();
                break;
            }
        }

        private void cbPrintSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPrintSource.SelectedIndex == 0)
            {
                _URL = ConfigurationManager.AppSettings["PrintURLLocal"].ToString();
            }
            else
            {
                _URL = ConfigurationManager.AppSettings["PrintURLOnline"].ToString();
            }
        }
    }
}
