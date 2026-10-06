using sql_san;  
using System;  
using System.Collections.Generic;  
using System.ComponentModel;  
using System.Data;  
using System.Data.SqlClient;  
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;  
using System.Windows.Forms;using VibrantLib;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Master
{
    public partial class Truck : SForm
    {
        ModeMasterCla Mod = new ModeMasterCla();  
        private string MoCode;
        string FLAG = "";
        public string TCode = "";

        public Truck()
        {
            InitializeComponent();  
        }        

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtvehicleCode.Text == "")
            {
                errorProvider1.SetError(txtvehicleCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtvehiclename.Text == "")
            {
                errorProvider1.SetError(txtvehiclename, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtvehicleowner.Text == "")
            {
                errorProvider1.SetError(txtvehicleowner, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVOMobile.Text == "")
            {
                errorProvider1.SetError(txtVOMobile, "Cannot Be Blank");
                isvalidate = false;
            }
            //if (txtVdriver.Text == "")
            //{
            //    errorProvider1.SetError(txtVdriver, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            //if (txtVDMobile.Text == "")
            //{
            //    errorProvider1.SetError(txtVDMobile, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            //if (txtVDLicence.Text == "")
            //{
            //    errorProvider1.SetError(txtVDLicence, "Cannot Be Blank");
            //    isvalidate = false;
            //}
            return isvalidate;
        }
         
        private void ModeMaster_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
            
            userActions1.HideSaveButton(userActions1.WillShowSaveButton(), button1);
            Mod.TableName = "Mode";  
            DataRow dr = null;
            LoadGrid();
                DataSet dtmode = Mod.GetvehicleDetails();
                if (dtmode != null && dtmode.Tables[0].Rows.Count > 0)
                {
                    ddlvehicletype.DataSource = dtmode.Tables[0];
                    ddlvehicletype.DisplayMember = "VT_NAME";
                    ddlvehicletype.ValueMember = "VT_CODE";
                }
                    if (MoCode != null)
                {
                        //txtModeCode.Enabled = false;  
                        //dr = Mod.selectModeSupplyById(MoCode);  
                        //    txtModeCode.Text = dr["md_code"].ToString().Trim();  
                        //    txtModeName.Text = dr["md_name"].ToString().Trim();  
                        //    txtHinName.Text = dr["md_hname"].ToString().Trim();  
                        //    txtDiscri.Text = dr["md_Discription"].ToString().Trim();                    
                        //    txtStdWeight.Text = dr["md_qty"].ToString().Trim();
                        //    txtCartPurchy.Text = dr["md_no_pu"].ToString().Trim();
                        //    txtMinSupWeight.Text = dr["md_minqty"].ToString().Trim();
                        //    txtOldMinGrosswt.Text = dr["md_min_Gr"].ToString();
                        //    txtMaxGrossWeight.Text = dr["md_maxqty"].ToString().Trim();
                        //    txtMinTareWt.Text = dr["md_min_tr"].ToString();
               
                }
            } 
            catch (Exception ex) { }
        }
            

        private void ModeOfSupply_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }    

        public void Reset()
        {
            txtvehicleCode.Text = "";
            txtvehiclename.Text = "";
            txtvehicleowner.Text = ""; 
            txtVOMobile.Text = ""; 
            txtVdriver.Text = ""; 
            txtVDMobile.Text = ""; 
            txtVDLicence.Text = "";
            button1.Text = "Save";
            txtvehicleCode.Focus();
            txtVinsurance.Text = "";
            txtVinsuComp.Text = "";
            dtpvalidinsudate.Value = DateTime.Now;
            ddlvehicletype.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (button1.Text == "Save")
                {
                    string Count = Mod.CheckTruckNo(txtvehicleCode.Text.Trim());
                    if (Count != "0")
                    {
                        MessageBox.Show("Already Exist");
                        txtvehicleCode.Text = "";
                        txtvehicleCode.Focus();
                        return;
                    }
                    bool data = Mod.InsertTruck(txtvehicleCode.Text.Trim(), txtvehiclename.Text.Trim(), txtvehicleowner.Text.Trim(), txtVOMobile.Text.Trim(), txtVdriver.Text.Trim(), txtVDMobile.Text.Trim(), txtVDLicence.Text.Trim(), txtVinsurance.Text,txtVinsuComp.Text,dtpvalidinsudate.Value.ToString("dd-MMM-yyyy"),ddlvehicletype.SelectedValue.ToString());
                    if (data == true)
                    {
                        //    if (OldMinGrosswt != txtmingrwt.Text.Trim())
                        //    {
                        //        FLAG = "ModeMinGrosswt";
                        //        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMinGrosswt.Trim(), txtmingrwt.Text.Trim());
                        //    }
                        //    if (OldMaxGrosswt != txtmaxgrwt.Text)
                        //    {
                        //        FLAG = "ModeMaxGrosswt";
                        //        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMaxGrosswt.Trim(), txtmaxgrwt.Text.Trim());
                        //    }
                        //    if (OldMinTrwt.Trim() != txtmintarewt.Text.Trim())
                        //    {
                        //        FLAG = "ModeMinTareWt";
                        //        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMinTrwt.Trim(), txtmintarewt.Text.Trim());
                        //    }
                        //    if (OldMaxTrwt.Trim() != txtmaxtarewt.Text.Trim())
                        //    {
                        //        FLAG = "ModeMaxTareWt";
                        //        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMaxTrwt.Trim(), txtmaxtarewt.Text.Trim());
                        //    }
                        //    if (OldMinnetwt.Trim() != txtminnetwt.Text.Trim())
                        //    {
                        //        FLAG = "ModeMinNetWt";
                        //        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMinnetwt.Trim(), txtminnetwt.Text.Trim());
                        //    }
                        //    if (OldMaxnetwt.Trim() != txtmaxnetwt.Text.Trim())
                        //    {
                        //        FLAG = "ModeMaxNetWt";
                        //        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMaxnetwt.Trim(), txtmaxnetwt.Text.Trim());
                        //    }
                        MessageBox.Show("Insert Successfully");
                        Reset();
                    }
                    else
                    {
                        MessageBox.Show(" Not Inserted");
                        return;
                    }
                }
                else
                {
                    bool data = Mod.UpdateTruck(TCode, txtvehicleCode.Text.Trim(), txtvehiclename.Text.Trim(), txtvehicleowner.Text.Trim(), txtVOMobile.Text.Trim(), txtVdriver.Text.Trim(), txtVDMobile.Text.Trim(), txtVDLicence.Text.Trim(), txtVinsurance.Text, txtVinsuComp.Text, dtpvalidinsudate.Value.ToString("dd-MMM-yyyy"), ddlvehicletype.SelectedValue.ToString());
                    if (data == true)
                    {
                        MessageBox.Show("Updated Successfully");
                        Reset();
                    }
                    else
                    {
                        MessageBox.Show("Not Updated");
                        return;
                    }
                }
                //else 
                //{
                //    MessageBox.Show("Not Updated");
                //}
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }// [Vehicle_Code], [Vehicle_Name], [Vehicle_Type], [Vehicle_Owner], [Owner_mobile], [Vehicle_driver], [Driver_mobile], [Driver_licence]

        void LoadGrid()
        {
            try
            {
                gv_dispaly.DataSource = Mod.GetTruckData(txttrucksearch.Text.Trim());
                gv_dispaly.Columns["Vehicle_sr"].HeaderText = "SrNo.";
                gv_dispaly.Columns["Vehicle_Code"].HeaderText = "Vehicle_Code";
                gv_dispaly.Columns["Vehicle_Name"].HeaderText = "Vehicle_Name";
                gv_dispaly.Columns["Vehicle_Owner"].HeaderText = "Vehicle_Owner ";
                gv_dispaly.Columns["Owner_mobile"].HeaderText = "Owner_mobile ";
                gv_dispaly.Columns["Vehicle_driver"].HeaderText = "Vehicle_driver";
                gv_dispaly.Columns["Driver_mobile"].HeaderText = "Driver_mobile ";
                gv_dispaly.Columns["Vehicle_Insurance"].HeaderText = "Vehicle_Insurance ";
                gv_dispaly.Columns["Vehicle_Insu_Comp"].HeaderText = "Vehicle_Insu_Comp";
                gv_dispaly.Columns["Vehicle_Insu_validdate"].HeaderText ="Vehicle_Insu_validdate ";
                //gv_dispaly.Columns["G_MODE"].Width = 50;;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void txtvillcodesearch_TextChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void gv_dispaly_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    TCode = row.Cells["Vehicle_sr"].Value.ToString();
                    DataTable dt = Mod.GetTruckUpdateData(TCode);
                    //[Vehicle_Code], [Vehicle_Name], [Vehicle_Type], [Vehicle_Owner], [Owner_mobile], [Vehicle_driver], [Driver_mobile], [Driver_licence] from TRUCK_MASTER";
                    txtvehicleCode.Text = dt.Rows[0]["Vehicle_Code"].ToString();
                    txtvehiclename.Text = dt.Rows[0]["Vehicle_Name"].ToString();
                    txtvehicleowner.Text = dt.Rows[0]["Vehicle_Owner"].ToString();
                    txtVOMobile.Text = dt.Rows[0]["Owner_mobile"].ToString();
                    txtVdriver.Text = dt.Rows[0]["Vehicle_driver"].ToString();
                    txtVDMobile.Text = dt.Rows[0]["Driver_mobile"].ToString();
                    txtVDLicence.Text = dt.Rows[0]["Driver_licence"].ToString();
                    txtVinsurance.Text = dt.Rows[0]["Vehicle_Insurance"].ToString();
                    txtVinsuComp.Text = dt.Rows[0]["Vehicle_Insu_Comp"].ToString();
                    dtpvalidinsudate.Value =Convert.ToDateTime( dt.Rows[0]["Vehicle_Insu_validdate"]);
                    if (dt.Rows[0]["Vehicle_Type"].ToString()!="")
                    {
                        ddlvehicletype.SelectedIndex = Convert.ToInt32(dt.Rows[0]["Vehicle_Type"].ToString());
                    }                    
                    button1.Text = "Update";
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void btnupload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image and PDF Files|*.jpg;*.jpeg;*.png;*.bmp;*.pdf",
                Title = "Select an Image or PDF file"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                txtlicencepath.Text = filePath;

                //Save file path to the database
                //SaveFilePathToDatabase(filePath);

                // FTP credentials
                string ftpServer = "ftp://yourftpserver.com/";
                string ftpUsername = "ftp_username";
                string ftpPassword = "ftp_password";
                string serverImagePath = UploadFileToFtp(filePath, ftpServer, ftpUsername, ftpPassword);
            }
        }
        OpenFileDialog openFileDialog = new OpenFileDialog
        {
            Filter = "Image and PDF Files|*.jpg;*.jpeg;*.png;*.bmp;*.pdf",
            Title = "Select an Image or PDF file"
        };


        private string UploadFileToFtp(string filePath, string ftpServer, string ftpUsername, string ftpPassword)
        {
            string fileName = Path.GetFileName(filePath);
            string ftpFullPath = ftpServer + fileName;  // Full FTP path of the uploaded file

            // Create an FTP request
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpFullPath);
            request.Method = WebRequestMethods.Ftp.UploadFile;

            // FTP login credentials
            request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);

            // Read the file data
            byte[] fileContents;
            using (FileStream sourceStream = new FileStream(filePath, FileMode.Open))
            {
                fileContents = new byte[sourceStream.Length];
                sourceStream.Read(fileContents, 0, fileContents.Length);
            }
            request.ContentLength = fileContents.Length;

            // Upload the file
            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(fileContents, 0, fileContents.Length);
            }

            // Get FTP response
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            MessageBox.Show("Upload File Complete, status "+ response.StatusDescription);
            response.Close();

            // Return the server image path
            return ftpFullPath;
        }

        private void txtvehicleCode_Leave(object sender, EventArgs e)
        {
            if (txtvehicleCode.Text.Length>0 && button1.Text=="Save")
            {
                string Count = Mod.CheckTruckNo(txtvehicleCode.Text.Trim());
                if (Count!="0")
                {
                    MessageBox.Show("Already Exist");
                    txtvehicleCode.Text = "";
                    txtvehicleCode.Focus();
                    return;
                }
            }
        }
    }
}
