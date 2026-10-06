using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using System.Data;  
using System.Configuration;  
using System.Web;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  

namespace VibrantLib.Classes.Activity
{
public class ItemRecieptInfoCaneStores:comman.Comman
    {


        public ItemRecieptInfoCaneStores()
        {

        }

        public DataRow selectItemRecieptById(string Item_DocNo)
        {
            string sql = "select *  from Item_Reciept_Info_Cane_Stores_Entry  where Item_DocNo='" + Item_DocNo + "'";  

            return get_data_row( sql);  
        }
        public DataSet selectItemRecieptAll(string Item_Item, string ItemCode, string I_NAME)
        {
            string sql = "select Item_Reciept_Info_Cane_Stores_Entry.*,ITEM.I_NAME ,OFFICER.O_NAME from Item_Reciept_Info_Cane_Stores_Entry inner join  ITEM on Item_Reciept_Info_Cane_Stores_Entry.Item_Item=Item.I_CODE inner join Officer on Item_Reciept_Info_Cane_Stores_Entry.Item_Officer=Officer.O_CODE where 1=1";  
            if (!string.IsNullOrEmpty(Item_Item))
            {
                sql = sql + "and Item_Item like '" + Item_Item + "%'";  
            }
            if (!string.IsNullOrEmpty(ItemCode))
            {
                sql = sql + "and  Item_Item like '" + ItemCode + "%'";  
            }
            if (!string.IsNullOrEmpty(I_NAME))
            {
                sql = sql + "and I_NAME like '" + I_NAME + "%'";  
            }


            return get_data_set( sql);  
        }

        public void Start(string Item_DocNo, string Item_Officer, string Item_Item, string Item_Qty, string Item_BasicCost, string Item_duties, string Item_UnLoading, string Item_Amout, string Item_Remark)
        {
            data.Add("Item_DocNo", Item_DocNo, true);  
            data.Add("Item_Officer", Item_Officer);  
            data.Add("Item_Item", Item_Item);  
            data.Add("Item_Qty", Item_Qty);  
            data.Add("Item_BasicCost", Item_BasicCost);  
            data.Add("Item_duties", Item_duties);  
            data.Add("Item_UnLoading", Item_UnLoading);  
            data.Add("Item_Amout", Item_Amout);  
            data.Add("Item_Remark", Item_Remark);  
            


        }

        public void deleteby(string Item_DocNo)
        {
            data.Clear();  
            data.Add("Item_DocNo", Item_DocNo, true);  
           



        }
    }
}
