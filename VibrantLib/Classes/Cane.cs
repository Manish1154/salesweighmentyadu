using System.Data;

namespace VibrantLib.Classes
{
    public class Cane:comman.Comman
    {
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select Code, Name from Cane_type where Code='" + Id + "'";  
            }
            else
            {
                sql = "Select Code, Name from Cane_type";  
            }
            return get_data_set( sql);  


        }

        public string GetCaneType(string code)
        {
            string Query = @"select Name from VarGroup where code = '" + code + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public string priority()
        {
            return get_text_data("select isnull(max(vr_priority),0)+1 from variety");
        }
        public string GetCaneTypeCode(string Name)
        {
            string Query = @"select code from VarGroup where Name = '" + Name + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
            //return get_text_data("Select Code from Cane_type where Name=@CTName", Parameter("CTName",Name));
        }
    }
}
