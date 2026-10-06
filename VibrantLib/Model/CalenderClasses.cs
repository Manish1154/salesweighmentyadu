using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Model
{
    public class CalGrower
    {
        public int Code { get; set; }
        public int Vill { get; set; }
        public decimal TotalBond { get; set; }
        public int ScSt { get; set; }
        public int FreedamFt { get; set; }
        public byte Mode { get; set; }
    }
    public class GrowerBondForCriteria
    {
        public int Vill { get; set; }
        public int Grow { get; set; }
        public string Canetypes { get; set; }
        public string Categories { get; set; }
        public decimal Bond { get; set; }

    }
    public class GrowerpreCalendarPurchy
    {
        public int ID { get; set; }
        public int Vill { get; set; }
        public int Grow { get; set; }
        public byte Category { get; set; }
        public byte Canetype { get; set; }
        public decimal Bond { get; set; }
        public int Purchy { get; set; }
        public int Weight { get; set; }
        public int FortNight { get; set; }
        public byte TCanetype { get; set; }
        public byte TCategory { get; set; }
    }
    public class LoadTable
    {
        public int Mode { get; set; }
        public int CaneType { get; set; }
        
        public int Category { get; set; }
        public int TotalPurchy { get; set; }
        public int FortNight { get; set; }
        public int purchycount { get; set; }


    }

    class canetypecategory
    {
        public int Canetypefrom { get; set; }
        public int Categoryfrom { get; set; }
        public byte Canetype { get; set; }
        public byte Category { get; set; }
    }
    
    public class BondPriority
    {
        public int ID { get; set; }
        public int Category { get; set; }
        public int Canetype { get; set; }
        public int Priority { get; set; }
    }

    public class GrowerWiseBond
    {
        public byte CaneType { get; set; }
        public byte category { get; set; }
        public decimal Bond { get; set; }
        public int Vill { get; set; }
        public int Grow { get; set; }

    }
}
