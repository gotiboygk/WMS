using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Threading;
using QI.WS;

namespace QI.UI
{
    /// <summary>
    /// Summary description for OrderLoader
    /// </summary>
    public class OrderLoader
    {

        public static void LoadOrders(int QndbWarehouseID, SubOrderType ordertype, DataSet ds)
        {
            if (ordertype == SubOrderType.PO || ordertype == SubOrderType.StockTransferIn)
            {
                // send the newsletters asynchronously
                object[] parameters = new object[] { QndbWarehouseID, ordertype, ds };
                ParameterizedThreadStart pts = new ParameterizedThreadStart(LoadPOs);
                Thread thread = new Thread(pts);
                thread.Name = "LoadPOs";
                thread.Priority = ThreadPriority.BelowNormal;
                thread.Start(parameters);
            }
            else if (ordertype == SubOrderType.SO || ordertype == SubOrderType.StockTransferOut)
            {
                // send the newsletters asynchronously
                object[] parameters = new object[] { QndbWarehouseID, ordertype, ds };
                ParameterizedThreadStart pts = new ParameterizedThreadStart(LoadPOs);
                Thread thread = new Thread(pts);
                thread.Name = "LoadSOs";
                thread.Priority = ThreadPriority.BelowNormal;
                thread.Start(parameters);
            }

        }

        private static void LoadPOs(object data)
        {
            object[] parameters = (object[])data;
            int warehouseID = (Int32)parameters[0];
            SubOrderType ordertype = (SubOrderType)parameters[1];
            DataSet ds = (DataSet)parameters[2];
   


        }

        private static void LoadSOs(object data)
        {
            object[] parameters = (object[])data;
            int warehouseID = (Int32)parameters[0];
            SubOrderType ordertype = (SubOrderType)parameters[1];
            DataSet ds = (DataSet)parameters[2];



        }

        private DataTable GetWSPODatatable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");
            dt.Columns.Add("IRID");
            dt.Columns.Add("IRName");
            dt.Columns.Add("ProdCode");
            dt.Columns.Add("ProdName");
            dt.Columns.Add("Week");
            dt.Columns.Add("Year");
            dt.Columns.Add("Addr1");
            dt.Columns.Add("Addr2");
            dt.Columns.Add("City");
            dt.Columns.Add("ZipCode");
            dt.Columns.Add("State");
            dt.Columns.Add("Country");
            dt.Columns.Add("ShipStatus");
            dt.Columns.Add("Week");
            dt.Columns.Add("ContactNo_Home");
            dt.Columns.Add("ContactNo_Office");
            dt.Columns.Add("ContactNo_Mobile");
            dt.Columns.Add("OrderNum");
            return dt;
        }
    }
}
