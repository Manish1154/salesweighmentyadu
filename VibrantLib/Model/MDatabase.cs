using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Model
{
    public class MDatabase
    {
        public string Season { get; set; }
        public string Server { get; set; }
        public string UserID { get; set; }
        public byte[] Password { get; set; }
        public string Database { get; set; }
    }
}
