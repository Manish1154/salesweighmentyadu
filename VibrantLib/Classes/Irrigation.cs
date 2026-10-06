using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
namespace VibrantLib.Classes
{
public class Irrigation : comman.Comman
    {
        public Irrigation()
        {
        }

        public DataRow selectIrrigationById(string IrCode)
        {
            string sql = "select Ir_Code,Ir_Name,Ir_HName,Type_of_water,Ph_of_water,Ir_Description from IRRIGATION where Ir_Code='" + IrCode + "' ";

            return get_data_row( sql);
        }
        public DataSet selectDivisionAll(string IrCode, string Irname)
        {
            string query = "select Ir_Code,Ir_Name,Ir_HName,Type_of_water,Ph_of_water,Ir_Description from IRRIGATION  where isnull(Ir_Code,'') like @Ircode and isnull(Ir_Name,'') like @Irname ";
            return get_data_set(query, Parameter("@Ircode", "%" + IrCode + "%"), Parameter("@Irname", "%" + Irname + "%"));
        }

        public void Start(string IrCode, string IrName, string HinName, string IrTofWater, string IrPhOfWater, string Description)
        {
            data.Clear();
            data.Add("Ir_Code", IrCode, true);
            data.Add("Ir_Name", IrName);
            data.Add("Ir_HName", HinName);
            data.Add("Type_of_water", IrTofWater);
            data.Add("Ph_of_water", IrPhOfWater);//Ir_Description
            data.Add("Ir_Description", Description);
        }

        public void deleteby(string IrCode)
        {
            data.Clear();
            data.Add("Ir_Code", IrCode, true);
        }

        public string GetIrrigationName(string IrrCode)
        {
            return get_text_data("select Ir_Name from IRRIGATION where Ir_Code='" + IrrCode.Trim() + "'");
        }
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";
            if (Id != "")
            {
                sql = "Select Ir_Code, Ir_Name, Ir_HName, Type_of_water, Ph_of_water,Ir_Description from IRRIGATION where Ir_Code='" + Id + "'";
            }
            else
            {
                sql = "Select Ir_Code, Ir_Name, Ir_HName, Type_of_water, Ph_of_water,Ir_Description from IRRIGATION";
            }
            return get_data_set( sql);


        }
        public DataSet SearchRecord(string code, string Name)
        {
            string sql = "";

            sql = "Select Ir_Code, Ir_Name, Ir_HName, Type_of_water, Ph_of_water,Ir_Description from IRRIGATION where Ir_Code like'" + code + "%' and Ir_Name like'" + Name + "%'";

            return get_data_set( sql);


        }
        public void InserData(string Code, string Name, string Ir_HName, string Type_of_water, double Ph_of_water, string Ir_Description)
        {
            string sql = "";
            sql = "Insert into IRRIGATION(Ir_Code, Ir_Name, Ir_HName, Type_of_water, Ph_of_water,Ir_Description)values('" + Code + "','" + Name + "','" + Ir_HName + "','" + Type_of_water + "','" + Ph_of_water + ",'" + Ir_Description + "')";
           execute_non_query( sql);

        }
        public void UpdateData(string Code, string Name, string Ir_HName, string Type_of_water, double Ph_of_water, string Ir_Description)
        {

            string sql = "";
            sql = "update IRRIGATION set Ir_Name='" + Name + "',Ir_HName='" + Ir_HName + "',Type_of_water='" + Type_of_water + "',Type_of_water='" + Type_of_water + "',Ir_Description='" + Ir_Description + "' where Ir_Code='" + Code + "'";
           execute_non_query( sql);
        }
        public void Deletedata(string Code)
        {
            string sql = "";
            sql = "Delete from IRRIGATION where Ir_Code='" + Code + "'";
           execute_non_query( sql);
        }

        public bool ifExists(string Code)
        {
            string sql = "";
            sql = "Select Ir_Code from IRRIGATION where Ir_Code='" + Code + "'";

            string obj = get_text_data(sql);
            if (obj != null)
                return true;

            return false;
        }

        public DataTable GetIrrgationList()
        {
            return get_data_set("select Ir_Code,Ir_Name from IRRIGATION").Tables[0];
        }

        public string GetIrrigationType(string IrrigCpde)
        {
            return get_text_data("select Ir_Name from IRRIGATION where Ir_Code=@ucode", Parameter("ucode", IrrigCpde));
        }
    }
}
