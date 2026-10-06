using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class RunCol : comman.Comman
    {
        public DataSet getData()
        {
            string Query = "Select rc_soc,so_Name ,rc_cnt,c_name ,rc_cal_no, RC_erlyrftn, rc_erly_rcol, rc_erly_rvill, rc_erly_rgrow from runcol join society on rc_soc=so_code join Centre on rc_cnt=c_code";  
            return get_data_set(Query);
        }
        public DataRow getRuncolByCentreCode(string Code,string soc)
        {
            string Query = "Select rc_soc, rc_cnt, rc_cal_no, RC_erlyrftn, rc_erly_rcol, rc_erly_rvill, rc_erly_rgrow, rc_gen_rftn, rc_gen_rcol, rc_gen_rvill, rc_gen_rgrow, RC_rej_rftn, RC_rej_rcol, RC_rej_rvill, RC_rej_rgrow, RC_erly_pftn, RC_erly_pcol, RC_erly_pvill, RC_erly_pgrow, RC_gen_pftn, RC_gen_pcol, RC_gen_pvill, RC_gen_pgrow, RC_rej_pftn, RC_rej_pcol, RC_rej_pvill, RC_rej_pgrow, RC_erly_trftn, RC_erly_trCol, RC_erly_trVill, RC_erly_trGrow, RC_gen_trftn, RC_gen_trcol, RC_gen_trVill, RC_gen_trGrow, RC_rej_trFtn, RC_rej_trCol, RC_rej_trVill, RC_rej_trGrow, RC_alt_cnt from runcol where rc_cnt=@code";
            return get_data_row(Query,Parameter("code",Code));
        }

        public string getSocietyName(string code)
        {
            return get_text_data("Select so_name from SOCIETY where so_code=@code", Parameter("@code", code));
        }
        public string get_CentreName(string soc, string code)
        {
            return get_text_data("Select c_name from Centre where c_code=@code and c_soc_cd=@soc", Parameter("@code", code), Parameter("@soc", soc));
        }
    }
}
