using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class TokenVideoForm : Form
    {
        public TokenVideoForm()
        {
            InitializeComponent();
        }

        private void TokenVideoForm_Load(object sender, EventArgs e)
        {
            //if (VibrantLib.Classes.Constr.RegistryKey.GetValue("CounterNo") != null)
            //{
            //    string counter = VibrantLib.Classes.Constr.RegistryKey.GetValue("CounterNo").ToString();
            //    DataRow katadetail = new Katta().GetKattaDetail(counter);

            //    var uri = new Uri("rtsp://" + katadetail["K_CameraI_User"] + ":" + katadetail["K_CameraI_Pass"] + "@" + katadetail["K_CameraI_IP"] + "/Streaming/Channels/1");
            //    //streamPlayerControl1.StartPlay(uri, TimeSpan.FromSeconds(15.0));
            //}
            //else
            //{
            //    MessageBox.Show("Please Set Counter No. from Setting");
                
            //}
        }
    }
}
