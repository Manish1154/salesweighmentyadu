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

namespace CaneDevelopment.Weighment
{
    public partial class OtherExit : SForm
    {
        #region Object Creation
        VibrantLib.Classes.Weighment.PurTokenCaneWt Token = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        OtherWmntQuery other = new OtherWmntQuery();
        SmartCard smCard = new SmartCard();
        Speaker speaker = new Speaker();
        VibrantLib.Server.Command cmd = new VibrantLib.Server.Command();
        #endregion

        #region Variable creation  
        bool soundplaying = false;
        MediaPlayer mediaPlayer1;
        string TokKantaFlg = "";
        public static int CameraMode = 0;
        public static int ModeGroup = 0;
        string FImagName = " ", BImagName = " ";
        int KACHA_NO_UPDATE = 0;
        int Retry = 0;
        string CardNo = "";
        string istype = "";
        public static int Kg50 = 0;
        public static int Kg100 = 0;
        DateTime dtPurchasedt = new DateTime();
        #endregion

      
        #region Main Code
        private void PurchaseTokenCaneWeighment_Load(object sender, EventArgs e)
        {
            if (GWControl.KANTA_COUNTERNO <= 0)
            {
                MessageBox.Show("COUNTER NO NOT SET");
                this.BeginInvoke(new MethodInvoker(Close));
                return;
            }        
            lblPort.Text = "LPT:" + GWControl.KANTA_LPTCENTRE.ToString();
            san_form1.start();
            if (GWControl.KANTA_COUNTERNO != 0)
            {
                videoView1.Visible = false;
                CameraMode = GWControl.KANTA_CAMERA_MODE;
                if (CameraMode >= 1)
                {
                    if (CameraMode == 2 || CameraMode == 3)
                    {
                        string[] anpripdata = GWControl.KANTA_CameraII_IP.Split(new Char[] { ':' });
                        if (anpripdata.Length == 2)
                        {
                            string[] camtype = anpripdata[1].Split(new Char[] { '@' });
                            anpripdata[1] = camtype[0];
                            videoView1.Visible = true;
                            string Port = camtype[0];
                            string password = HttpUtility.UrlEncode(GWControl.KANTA_CameraII_Pass);
                            string userid = HttpUtility.UrlEncode(GWControl.KANTA_CameraII_User);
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
                            MessageBox.Show("Invalid Camera IP  & Port" + GWControl.KANTA_CameraI_IP);
                        }
                    }

                }

            }
            else
            {
                MessageBox.Show("Please Set Counter No. from Setting");
                panel2.Enabled = false;
            }
            speaker.OnPlayComplete += speaker_OnPlayComplete;
            speaker.OnPlayStarted += speaker_OnPlayStarted;           
            panel2.Visible = true;
        }

        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            #region Card               
            try
            {
                errorProvider1.Clear();
                bool IsConnected = true;
                string cardnumber = GWControl.getUHF2();
                if (cardnumber.Length < 1)
                {
                    if (IsConnected)
                        MessageBox.Show("TAG NOT FOUND");
                    CardNo = "";
                    return;
                }             
                string tokenNo = OracleDb.get_String("Select Oth_No from VIB_OTHER_CANE WHERE oth_card_no Like '%"+cardnumber+"%' and OTH_EXIT_FLAG=0 and oth_gross>0 and oth_tare>0 order by Oth_No desc", Constr.constr);
                if (tokenNo.Trim().Length == 0)
                {
                    MessageBox.Show("DATA NOT FOUND FOR THIS CARD " + cardnumber+ " or Gross or Tare Is pending");
                    return;
                }
                DataSet Ds = other.TokenData_ForExit(tokenNo);
                if (Ds.Tables[0].Rows.Count > 0)
                {
                    txtTruck.Text = Ds.Tables[0].Rows[0]["Oth_truck"].ToString();
                    txtTokenNo.Text = Ds.Tables[0].Rows[0]["Oth_No"].ToString();
                    string Tdate = Ds.Tables[0].Rows[0]["oth_Token_Date"].ToString();
                    txtTokenDT.Text = Tdate.ToString();
                    txtTokenTime.Text = Ds.Tables[0].Rows[0]["Oth_Token_Time"].ToString();
                    txtGrossWt.Text = Ds.Tables[0].Rows[0]["Oth_Gross"].ToString();
                    txtGrossTime.Text = Ds.Tables[0].Rows[0]["Oth_Gross_Time"].ToString();
                    string GDtate = Ds.Tables[0].Rows[0]["Oth_Gross_date"].ToString();
                    txtGrossDT.Text = GDtate.ToString();
                    txtTareWt.Text = Ds.Tables[0].Rows[0]["Oth_tare"].ToString();
                    txtTareTime.Text = Ds.Tables[0].Rows[0]["oth_tare_Time"].ToString();
                    string TareDt = Ds.Tables[0].Rows[0]["oth_Tare_date"].ToString();
                    txtTareDT.Text = TareDt.ToString();
                    txtItemCode.Text = Ds.Tables[0].Rows[0]["oth_item"].ToString();
                    txtNarration.Text = Ds.Tables[0].Rows[0]["oth_narration"].ToString();
                    txtDriverName.Text = Ds.Tables[0].Rows[0]["Oth_Driver"].ToString();
                    txtAddress.Text = Ds.Tables[0].Rows[0]["oth_Add"].ToString();                 
                    txtFinalWt.Text = Ds.Tables[0].Rows[0]["netWt"].ToString();
                    txtCardNo.Text = Ds.Tables[0].Rows[0]["oth_card_no"].ToString();
                    string val = Ds.Tables[0].Rows[0]["Oth_wmnt_Type"].ToString();
               
                    CheckParty();
                    if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
                    {
                        txtPartyCode.Text = Ds.Tables[0].Rows[0]["oth_supplier"].ToString();
                        txtPartyName.Text = Ds.Tables[0].Rows[0]["oth_party_name"].ToString();

                        txtPartyCode.ReadOnly = false;
                        txtPartyName.ReadOnly = true;
                    }
                    else
                    {
                        txtPartyName.Text = Ds.Tables[0].Rows[0]["oth_party_name"].ToString();
                    }
                    if (val == "1")
                    {
                        cbWmntType.SelectedIndex = 0;
                    }
                    else if (val == "2")
                    {
                        cbWmntType.SelectedIndex = 1;
                    }
                   
                }
                CardNo = "";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
            #endregion
        }
        public void CheckParty()
        {
            ////if (GWControl.OTH_PARTY_MASTER_IMPLEMENT == 1)
            ////{
            ////    txtPartyCode.Visible = true;
            ////    txtPartyName.Width = 249;
            ////    txtPartyName.Visible = true;
            ////    txtPartyName.Location = new Point(223, 152);
            ////    txtPartyName.Width = 187;
            ////    txtPartyCode.TabStop = true;
            ////    txtPartyName.TabStop = false;
            ////    txtPartyName.ReadOnly = true;
            ////}
            ////else
            ////{
            ////    txtPartyCode.Visible = false;
            ////    txtPartyName.Visible = true;
            ////    txtPartyName.Location = new Point(109, 187);
            ////    txtPartyName.BackColor = System.Drawing.Color.PapayaWhip;
            ////    txtPartyName.Width = 294;
            ////    txtPartyCode.TabStop = false;
            ////    txtPartyName.TabStop = true;
            ////    txtPartyName.ReadOnly = false;
            ////}
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    if (MessageBox.Show("Do You Want Process ?", "Process Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        if (CameraMode == 2 || CameraMode == 3)
                        {
                            DateTime TDate = VibrantLib.Classes.Constr.getDateTime();
                            string[] anpripdata = GWControl.KANTA_CameraI_IP.Split(new Char[] { ':' });
                            FImagName = txtTokenNo.Text + "-" + TDate.ToString("yyyyMMdd_HHmmss") + "OTHEXIT.bmp";
                            //string OurResponse = httpCam.CaptureScreenCPWebRequest(FImagName, anpripdata[0], GWControl.KANTA_CameraI_User, GWControl.KANTA_CameraI_Pass);
                            string OurResponse = "";
                            SaveToPictures(mediaPlayer1, FImagName, out OurResponse);
                            if (OurResponse != "OK")
                            {
                                MessageBox.Show("Camera Error:"+OurResponse);
                                return;
                            }
                        }
                        string Query = "";
                        Query = "update VIB_OTHER_CANE set OTH_TOK_BIMG='" + FImagName+"', OTH_EXIT_OPER='" + Constr.currentuser + "',OTH_EXIT_DATE=GETDATE(), OTH_EXIT_FLAG=1 where OTH_NO ='" + txtTokenNo.Text.Trim() + "'";
                        OracleDb.ExecuteNonQuery(Query, Constr.constr);
                        PrintImgExit _PRINT = new PrintImgExit(txtTokenNo.Text.Trim());
                        _PRINT.ShowDialog();
                        AllReset();                     
                    }
                    else
                    {
                        MessageBox.Show("Canceled");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
        #endregion

        #region Besic

        void SaveToPictures(MediaPlayer m_Player, string sBmpPicFileName, out string msgerror)
        {
            msgerror = "";
            string filepathNew = @"ImgFileBackup/" + sBmpPicFileName;
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "ImgFileBackup\\" + sBmpPicFileName;
            if (m_Player == null)
            {
                msgerror = "Video is not playing NULL";
                return;
            }
            if (!m_Player.IsPlaying)
            {
                msgerror = "Video is not playing";
                return;
            }
            bool ISCapture = m_Player.TakeSnapshot(0, filepath, 1280, 720);
            if (!ISCapture)
            {
                msgerror = "IMAGE NOT CAPTURE";
                return;
            }
            msgerror = "OK";
            return;
        }


        public bool validate()
        {
            errorProvider1.Clear();
            bool Val = true;
            if (txtTokenNo.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtTokenNo, "Enter Token");
                Val = false;
            }
            if (txtTruck.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtTruck, "Enter Truck No");
                Val = false;
            }
            if (txtItemCode.Text.Trim() == string.Empty)
            {
                errorProvider1.SetError(txtItemCode, "Enter Item Code");
                Val = false;
            }
            return Val;
        }

        public void AllReset()
        {
            txtTokenNo.Text = "";
            txtTareWt.Text = "";
            txtGrossWt.Text = "";
            txtFinalWt.Text = "";
            txtDriverName.Text = "";
            txtAddress.Text = "";
            txtDriverName.Text = "";
            txtFinalWt.Text = "";
            txtGrossDT.Text = "";
            txtGrossTime.Text = "";
            txtGrossWt.Text = "";
            txtItemCode.Text = "";
            txtItemName.Text = "";
            txtNarration.Text = "";
            txtPartyCode.Text = "";
            txtPartyName.Text = "";
            txtTareDT.Text = "";
            txtTareTime.Text = "";
            txtTareWt.Text = "";
            txtTokenDT.Text = "";
            cbWmntType.SelectedIndex = -1;
            txtTokenNo.Text = "";
            txtTokenTime.Text = "";
            txtTruck.Text = "";
            txtCardNo.Text = "";
        }
        void speaker_OnPlayComplete(object sender, PlayEventArgs e)
        {
            soundplaying = false;
        }
        void speaker_OnPlayStarted(object sender, PlayEventArgs e)
        {
            soundplaying = true;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }



        public OtherExit()
        {
            GWControl.SetData(0);
           

            InitializeComponent();
        }

        private void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            txtItemName.Text = "";
            if (txtItemCode.Text.Length > 0)
            {
                txtItemName.Text = other.Itemname(txtItemCode.Text.Trim());
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        #endregion

        #region  NotUsed

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

    }
}
