using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using NFCcardreader;
using VibrantLib.Speech;
using System.Web;
using LibVLCSharp.Shared;
using VibrantLib.Classes.oracle;
using CaneDevelopment.Weighments;

namespace CaneDevelopment.Weighments
{
    public partial class AnprCheck : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        #endregion
        #region Variable creation   
        string DeviceID_1 = "";
        string DeviceID_2 = "";
        MediaPlayer mediaPlayer1;
        MediaPlayer mediaPlayer2;
        public static int CameraMode = 0;
        public static int ModeGroup = 0;
        #endregion
        public AnprCheck()
        {
            InitializeComponent();
        }
        private void PrintImg_Load(object sender, EventArgs e)
        {
            ModeMasterCla Mod = new ModeMasterCla();
            DataSet dtmode = Mod.GetKanta();
            if (dtmode == null || dtmode.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("Counter Not Found");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }
            cbWmntType.SelectedIndexChanged -= cbWmntType_SelectedIndexChanged;
            if (dtmode != null && dtmode.Tables[0].Rows.Count > 0)
            {
                cbWmntType.DataSource = dtmode.Tables[0];
                cbWmntType.DisplayMember = "K_KANTA_NAME";
                cbWmntType.ValueMember = "K_ID";
            }
            cbWmntType.SelectedIndex = -1;
            cbWmntType.SelectedIndexChanged += cbWmntType_SelectedIndexChanged;
        }

        private void cbWmntType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Play();
        }
        string LastVeh1 = "";
        string LastVeh2 = "";
        void RefVehicle(string KANTA_COUNTERNO)
        {
            txtVeh1.Text = "";
            txtVeh2.Text = "";
            lblVeh1.Text = "";
            lblVeh2.Text = "";
            string Query = "Select K_ANPR_FIRST from KANTA where k_id=" + KANTA_COUNTERNO;
            DeviceID_1 = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);
            Query = "Select K_ANPR_Second from KANTA where k_id=" + KANTA_COUNTERNO;
            DeviceID_2 = VibrantLib.Classes.oracle.OracleDb.get_String(Query, Constr.constr);
            Query = "select top(1) ID,VehicleNumber from ANPR_Passages where deviceid = '" + DeviceID_1 + "' and len(VehicleNumber)>6 order by id desc";
            DataRow drVehicleNO = VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (drVehicleNO != null)
            {
                txtVeh1.Text = drVehicleNO["VehicleNumber"].ToString();
                lblVeh1.Text = drVehicleNO["ID"].ToString();
                LastVeh1 = drVehicleNO["VehicleNumber"].ToString();
            }
            Query = "select top(1) ID,VehicleNumber from ANPR_Passages where deviceid = '" + DeviceID_2 + "' and len(VehicleNumber)>6 order by id desc";
            drVehicleNO = VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (drVehicleNO != null)
            {
                txtVeh2.Text = drVehicleNO["VehicleNumber"].ToString();
                lblVeh2.Text = drVehicleNO["ID"].ToString();
                LastVeh2 = drVehicleNO["VehicleNumber"].ToString();
            }
        }
        void Play()
        {
            RefVehicle(cbWmntType.SelectedValue.ToString());
            if (mediaPlayer1 != null)
            {
                mediaPlayer1.Stop();
                mediaPlayer1 = null;
            }
            if (mediaPlayer2 != null)
            {
                mediaPlayer2.Stop();
                mediaPlayer2 = null;
            }
            string Query = @"select K_ID,
  K_KANTA_NAME,
  K_IP,
  K_COMPUTERID,
  K_CAMERAI_IP,
  K_CAMERAI_USER,
  K_CAMERAI_PASS,
  K_CAMERAII_IP,
  K_CAMERAII_USER,
  K_CAMERAII_PASS,
  K_CAMERA_MODE,
  K_WEIGHTPORTNAME,
  K_BUTTONPORTNAME,
  K_LPTPURCHASE,
  K_LPTCENTRE,
  K_PTOKEN,
  K_PGROSS,
  K_PTARE,
  K_PEXITCOUNTER,
  K_CTOKEN,
  K_CGROSS,
  K_CTARE,
  K_CEXITCOUNTER,
  K_BAUDRATE,
  K_DIGITIZERTYPE, K_SPLVILL,k_SEQ_FREE,K_VOICE,K_DIGITIZER_OFFLINE,
  K_TOKWB,K_XP,K_PROCEEDBTN,K_TRAFFICLIGHTPORT,K_TRAFFIC_lIGHT,K_GRAPHICS_PRINT from kanta where k_id='" + cbWmntType.SelectedValue + "'";
            DataRow drKanta = VibrantLib.Classes.oracle.OracleDb.get_DataRow(Query, Constr.constr);
            int KANTA_CAMERA_MODE = Convert.ToInt32(drKanta["K_CAMERA_MODE"].ToString());
            string KANTA_CameraI_User = drKanta["K_CameraI_User"].ToString();
            string KANTA_CameraI_Pass = drKanta["K_CameraI_Pass"].ToString();
            string KANTA_CameraI_IP = drKanta["K_CameraI_IP"].ToString();
            string KANTA_CameraII_User = drKanta["K_CameraII_User"].ToString();
            string KANTA_CameraII_Pass = drKanta["K_CameraII_Pass"].ToString();
            string KANTA_CameraII_IP = drKanta["K_CameraII_IP"].ToString();
            CameraMode = KANTA_CAMERA_MODE;
            if (CameraMode >= 1)
            {
                videoView1.Visible = false;
                videoView2.Visible = false;
                CameraMode = KANTA_CAMERA_MODE;
                if (CameraMode >= 1)
                {
                    if (CameraMode == 1 || CameraMode == 3)
                    {
                        string[] anpripdata = KANTA_CameraI_IP.Split(new Char[] { ':' });
                        if (anpripdata.Length == 2)
                        {
                            string[] camtype = anpripdata[1].Split(new Char[] { '@' });
                            anpripdata[1] = camtype[0];
                            videoView1.Visible = true;
                            string Port = camtype[0];
                            string password = HttpUtility.UrlEncode(KANTA_CameraI_Pass);
                            string userid = HttpUtility.UrlEncode(KANTA_CameraI_User);
                            string url = string.Format(GWControl.VLCFRONT, userid, password, anpripdata[0] + ":" + Port);
                            var uri = new Uri(url);
                            var convertedURI = uri.AbsoluteUri;
                            string rtspUrl = convertedURI;// "rtsp://admin:Vibrant@2017@192.168.2.251:554/video/live?channel=1&amp;subtype=1";
                            LibVLC libVLC1 = new LibVLC();
                            mediaPlayer1 = new MediaPlayer(libVLC1);
                            videoView1.MediaPlayer = mediaPlayer1;
                            var media1 = new Media(libVLC1, rtspUrl, FromType.FromLocation);
                            mediaPlayer1.Play(media1);
                        }
                        else
                        {
                            MessageBox.Show("Invalid Camera IP  & Port" + KANTA_CameraI_IP);
                        }
                    }
                    if (CameraMode == 2 || CameraMode == 3)
                    {
                        string[] anpripdata = KANTA_CameraII_IP.Split(new Char[] { ':' });
                        if (anpripdata.Length == 2)
                        {
                            string[] camtype = anpripdata[1].Split(new Char[] { '@' });
                            anpripdata[1] = camtype[0];

                            videoView2.Visible = true;
                            string Port = camtype[0];
                            string password = HttpUtility.UrlEncode(KANTA_CameraII_Pass);
                            string userid = HttpUtility.UrlEncode(KANTA_CameraII_User);
                            string url = string.Format(GWControl.VLCFRONT, userid, password, anpripdata[0] + ":" + Port);
                            var uri = new Uri(url);
                            var convertedURI = uri.AbsoluteUri;
                            string rtspUrl = convertedURI;// "rtsp://admin:Vibrant@2017@192.168.2.251:554/video/live?channel=1&amp;subtype=1";
                            LibVLC libVLC2 = new LibVLC();
                            mediaPlayer2 = new MediaPlayer(libVLC2);
                            videoView2.MediaPlayer = mediaPlayer2;
                            var media = new Media(libVLC2, rtspUrl, FromType.FromLocation);
                            mediaPlayer2.Play(media);
                        }
                        else
                        {
                            MessageBox.Show("Invalid Camera IP  & Port" + KANTA_CameraI_IP);
                        }
                    }
                }
            }

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            try
            {
                CentreMasterCla Cnt = new CentreMasterCla();
                if (MessageBox.Show("Do You Want Update ?", "Update Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (lblVeh1.Text.Length > 0 && txtVeh1.Text.Length > 0)
                    {
                        if (LastVeh1 != txtVeh1.Text.Trim())
                        {
                            Cnt.InsertVibLog(lblVeh1.Text.Trim(), "0", "ANPR_Passages", "VehicleNumber", LastVeh1, txtVeh1.Text.Trim());
                        }
                        string Query = "update ANPR_Passages set VehicleNumber='" + txtVeh1.Text.Trim() + "' where id='" + lblVeh1.Text + "'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);

                    }
                    if (lblVeh2.Text.Length > 0 && txtVeh2.Text.Length > 0)
                    {
                        if (LastVeh2 != txtVeh2.Text.Trim())
                        {
                            Cnt.InsertVibLog(lblVeh2.Text.Trim(), "0", "ANPR_Passages", "VehicleNumber", LastVeh2, txtVeh2.Text.Trim());
                        }
                        string Query = "update ANPR_Passages set VehicleNumber='" + txtVeh2.Text.Trim() + "' where id='" + lblVeh2.Text + "'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);
                    }
                    MessageBox.Show("Done!!!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void savebtn1_Click(object sender, EventArgs e)
        {
            RefVehicle(cbWmntType.SelectedValue.ToString());
        }
    }
}
