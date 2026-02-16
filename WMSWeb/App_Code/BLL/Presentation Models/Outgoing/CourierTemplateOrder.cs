using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

/// <summary>
/// Summary description for CourierTemplateOrder
/// </summary>
namespace QI.BLL.WMS
{
    public partial class OrderHeader
    {
        public static DataTable GetCourierIDByOrderlineStatusByPaging(string OrderLineStatus, long? warehouseSupplimentID, int? orderTypeID, int startRowIndex, int maximumRows)
        {
            try
            {
                string[] courierIDList = WMSServiceProxy.GetCourierIDByOrderlineStatusByPaging(OrderLineStatus, warehouseSupplimentID, orderTypeID, startRowIndex, maximumRows);

                DataTable dt = new DataTable();
                dt.Columns.Add("CourierID");
                dt.Columns.Add("CourierName");
                dt.Columns.Add("ProdCode");
                dt.Columns.Add("CountryCode");

                if (courierIDList.Count() > 0)
                {
                    foreach (string courierID in courierIDList)
                    {
                        DataRow dr = dt.NewRow();
                        if (!String.IsNullOrEmpty(courierID))
                        {
                            dr[0] = courierID;
                            BLL.Inventory.Courier courier = BLL.Inventory.Courier.GetCourierByID(courierID);
                            if (courier != null)
                                dr[1] = courier.DefaultLookUpText;
                            else
                                dr[1] = "";

                            dr[2] = "";
                            dr[3] = "";
                            dt.Rows.Add(dr);
                        }
                    }
                }

                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static int GetCourierIDByOrderlineStatusByPagingCount(string OrderLineStatus, long? warehouseSupplimentID, int? orderTypeID)
        {
            return WMSServiceProxy.GetCourierIDByOrderlineStatusByPagingCount(OrderLineStatus, warehouseSupplimentID, orderTypeID);
        }
    }
}
