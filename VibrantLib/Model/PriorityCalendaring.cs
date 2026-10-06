using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Model
{
    public class PriorityCalendaring
    {
        public int ID { get; set; }
        public byte Category { get; set; }
        public byte CaneType { get; set; }
        public byte Priority { get; set; }
    }

    public class GrowerSattaUpdate
    {
        public int Vill { get; set; }
        public int Grow { get; set; }
        public decimal Bond { get; set; }
        public decimal Satta { get; set; }
    }
}
