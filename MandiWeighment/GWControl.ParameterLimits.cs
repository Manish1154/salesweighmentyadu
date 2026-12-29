using System;
using System.Collections.Generic;
using System.Linq;

namespace MandiWeighment
{
    public static partial class GWControl
    {
        private static List<ParameterLimit> objList = new List<ParameterLimit>();

        static GWControl()
        {
            setParameterLimit();
        }

        public static bool CheckValidate(int Code, Int64 TempValues, out Int64 Min, out Int64 Max)
        {
            bool isValid = true;
            Min = 0; Max = 0;
            if (objList != null && objList.Count > 0)
            {
                ParameterLimit pl = objList.Where(c => c.PID == Code).FirstOrDefault();
                if (pl != null && (TempValues < pl.MinValue || TempValues > pl.MaxValue))
                {
                    Min = pl.MinValue; Max = pl.MaxValue;
                    return false;
                }
            }
            return isValid;
        }


        class ParameterLimit
        {
            public int PID { get; set; }
            public Int64 MinValue { get; set; }
            public Int64 MaxValue { get; set; }
        }
        static void setParameterLimit()
        {
            objList = new List<ParameterLimit>();
            objList.Add(new ParameterLimit { PID = FactoryCodeParameterId, MinValue = 1, MaxValue = 10 });
            objList.Add(new ParameterLimit { PID = 2, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 3, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 4, MinValue = 0, MaxValue = 999999999 });
            objList.Add(new ParameterLimit { PID = 5, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 6, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 7, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 8, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 9, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 10, MinValue = 0, MaxValue = 99 });
            objList.Add(new ParameterLimit { PID = 11, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 12, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 13, MinValue = 0, MaxValue = 999 });
            objList.Add(new ParameterLimit { PID = 14, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 15, MinValue = 0, MaxValue = 3 });
            objList.Add(new ParameterLimit { PID = 16, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 17, MinValue = 0, MaxValue = 900 });
            objList.Add(new ParameterLimit { PID = 18, MinValue = 0, MaxValue = 2359 });
            objList.Add(new ParameterLimit { PID = 19, MinValue = 0, MaxValue = 2359 });
            objList.Add(new ParameterLimit { PID = 20, MinValue = 0, MaxValue = 900 });
            objList.Add(new ParameterLimit { PID = 21, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 22, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 23, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 24, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 25, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 26, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 27, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 28, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 29, MinValue = 0, MaxValue = 99999999 });
            objList.Add(new ParameterLimit { PID = 30, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 31, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 32, MinValue = 0, MaxValue = 1 });
            //objList.Add(new ParameterLimit { PID = 33, MinValue = 0, MaxValue = 999999999999 });
            objList.Add(new ParameterLimit { PID = 34, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 35, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 36, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 37, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 38, MinValue = 0, MaxValue = 999 });
            objList.Add(new ParameterLimit { PID = 39, MinValue = 0, MaxValue = 9999 });

            objList.Add(new ParameterLimit { PID = 51, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 52, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 53, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 54, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 55, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 56, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 57, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 59, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 60, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 62, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 65, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 66, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 67, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 68, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 69, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 70, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 71, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 72, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 73, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 74, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 75, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 76, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 77, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 78, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 101, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 102, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 103, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 105, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 108, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 109, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 110, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 111, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 112, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 113, MinValue = 0, MaxValue = 999999999 });
            objList.Add(new ParameterLimit { PID = 114, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 115, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 116, MinValue = 0, MaxValue = 9 });
            objList.Add(new ParameterLimit { PID = 117, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 118, MinValue = 0, MaxValue = 9000 });
            objList.Add(new ParameterLimit { PID = 119, MinValue = 0, MaxValue = 1 });

            objList.Add(new ParameterLimit { PID = 151, MinValue = 0, MaxValue = 9 });
            objList.Add(new ParameterLimit { PID = 152, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 153, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 154, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 156, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 157, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 158, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 159, MinValue = 0, MaxValue = 999999999 });
            objList.Add(new ParameterLimit { PID = 161, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 162, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 163, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 164, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 165, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 166, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 167, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 168, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 169, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 170, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 171, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 172, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 173, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 174, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 175, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 176, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 201, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 202, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 203, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 205, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 206, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 208, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 209, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 211, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 214, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 215, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 216, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 217, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 218, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 219, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 220, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 221, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 222, MinValue = 0, MaxValue = 1 });

            objList.Add(new ParameterLimit { PID = 251, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 252, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 253, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 254, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 255, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 258, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 259, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 260, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 261, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 263, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 264, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 265, MinValue = 0, MaxValue = 999999999 });
            objList.Add(new ParameterLimit { PID = 266, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 267, MinValue = 0, MaxValue = 1 });


            objList.Add(new ParameterLimit { PID = 301, MinValue = 0, MaxValue = 9000000 });
            objList.Add(new ParameterLimit { PID = 302, MinValue = 0, MaxValue = 900000 });
            objList.Add(new ParameterLimit { PID = 303, MinValue = 1, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 304, MinValue = 1, MaxValue = 1000 });
            objList.Add(new ParameterLimit { PID = 305, MinValue = 0, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 306, MinValue = 0, MaxValue = 1000 });
            objList.Add(new ParameterLimit { PID = 307, MinValue = 0, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 308, MinValue = 0, MaxValue = 7 });
            objList.Add(new ParameterLimit { PID = 309, MinValue = 0, MaxValue = 2359 });
            objList.Add(new ParameterLimit { PID = 310, MinValue = 0, MaxValue = 2359 });
            objList.Add(new ParameterLimit { PID = 311, MinValue = 0, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 312, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 313, MinValue = 0, MaxValue = 10 });

            objList.Add(new ParameterLimit { PID = 351, MinValue = 0, MaxValue = 900 });
            objList.Add(new ParameterLimit { PID = 352, MinValue = 0, MaxValue = 1000 });
            objList.Add(new ParameterLimit { PID = 353, MinValue = 0, MaxValue = 1000 });
            objList.Add(new ParameterLimit { PID = 354, MinValue = 0, MaxValue = 200 });
            objList.Add(new ParameterLimit { PID = 355, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 356, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 357, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 358, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 359, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 360, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 361, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 362, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 363, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 364, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 365, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 366, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 367, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 368, MinValue = 0, MaxValue = 3 });
            objList.Add(new ParameterLimit { PID = 369, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 370, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 371, MinValue = 0, MaxValue = 999 });
            objList.Add(new ParameterLimit { PID = 372, MinValue = 0, MaxValue = 999 });
            objList.Add(new ParameterLimit { PID = 373, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 374, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 375, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 376, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 377, MinValue = 0, MaxValue = 7 });
            objList.Add(new ParameterLimit { PID = 377, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 378, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 379, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 380, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 381, MinValue = 0, MaxValue = 60 });
            objList.Add(new ParameterLimit { PID = 382, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 383, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 384, MinValue = 0, MaxValue = 99999999});



            objList.Add(new ParameterLimit { PID = 401, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 402, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 403, MinValue = 0, MaxValue = 3 });
            objList.Add(new ParameterLimit { PID = 404, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 405, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 406, MinValue = 0, MaxValue = 300 });
            objList.Add(new ParameterLimit { PID = 407, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 408, MinValue = 0, MaxValue = 99 });


            objList.Add(new ParameterLimit { PID = 501, MinValue = 10, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 502, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 503, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 504, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 505, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 506, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 507, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 508, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 509, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 510, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 511, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 512, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 513, MinValue = 706, MaxValue = 708 });
            objList.Add(new ParameterLimit { PID = 514, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 515, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 516, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 517, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 518, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 519, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 704, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 705, MinValue = 0, MaxValue = 1 });
        }
    }
}
