using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Model
{
    public class PreCalendar
    {
        public int ID { get; set; }
        public int Vill { get; set; }
        public int Grow { get; set; }
        public byte Category { get; set; }
        public byte CaneType { get; set; }
        public decimal Bond { get; set; }
        public int Purchy { get; set; }
        public byte Weight { get; set; }

    }
}
