using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.WMS;
using System.Configuration;


/// <summary>
/// Summary description for OutstandingByWarehouse
/// </summary>
namespace QI.BLL.Inventory
{
    public class OutStandingByWarehouse : BaseInventory
    {
        public OutStandingByWarehouse() 
        {
            //add construct logic here
        }

        public DataSet getDataFromWebService(int warehouseid, string ProductCode, string Country, string GroupStatus, int Year, int WeekFrom, int WeekTo, int startRowIndex, int pageSize) 
        {            
            DataSet ds = WMSQNDBServiceProxy.wsOutStandingByWarehousePaging(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouseid, Globals.LoggedinUserName(), ProductCode,
                Country, GroupStatus, Year, WeekFrom, WeekTo, startRowIndex, pageSize);            

            return ds;
        }

        public int getDataFromWebServiceCount(int warehouseid, string ProductCode, string Country, string GroupStatus, int Year, int WeekFrom, int WeekTo) 
        {            
            int count = WMSQNDBServiceProxy.wsOutStandingByWarehouseCount(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouseid, Globals.LoggedinUserName(), ProductCode, Country,
                GroupStatus, Year, WeekFrom, WeekTo);

            if (count > 30000) 
            {
                count = 30000;
            }            

            return count;
        }        
    }
}