using System.Drawing;
using System.Resources;

namespace MandiWeighment.Properties
{
    internal static class Resources
    {
        private static readonly ResourceManager Manager =
            new ResourceManager("MandiWeighment.Properties.Resources", typeof(Resources).Assembly);

        internal static Bitmap forgetpasswordbutton2 { get { return (Bitmap)Manager.GetObject("forgetpasswordbutton2"); } }
        internal static Bitmap logoutbutton { get { return (Bitmap)Manager.GetObject("logoutbutton"); } }
        internal static Bitmap remove { get { return (Bitmap)Manager.GetObject("remove"); } }
        internal static Bitmap check { get { return (Bitmap)Manager.GetObject("check"); } }
        internal static Bitmap login_panel { get { return (Bitmap)Manager.GetObject("login_panel"); } }
        internal static Bitmap new_small { get { return (Bitmap)Manager.GetObject("new_small"); } }
        internal static Bitmap login_button { get { return (Bitmap)Manager.GetObject("login_button"); } }
        internal static Bitmap User_group_256 { get { return (Bitmap)Manager.GetObject("User_group_256"); } }
    }
}
