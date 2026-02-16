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

namespace QI.BLL.Inventory
{
    /// <summary>
    /// Summary description for CurrentStock_Report
    /// </summary>
    public class CurrentStockReport : BaseInventory
    {
        public CurrentStockReport()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        private static int GetPageIndex(int startRowIndex, int maximumRows)
        {
            if (maximumRows <= 0)
                return 0;
            else
                return (int)Math.Floor((double)startRowIndex / (double)maximumRows);
        } 

        public static DataSet GetCurrentStockReport(int userid, long whsuppid, string batchno, string lotno, long? prodsuppid, int startRowIndex, int maximumRows) 
        {
            int pageIndex = GetPageIndex(startRowIndex, maximumRows);

            var result = WMSQNDBServiceProxy.GetCurrentStockReport(userid, whsuppid, batchno, lotno, prodsuppid, pageIndex, maximumRows);
            return result;
        }

        public static int GetCurrentStockReportCount(int userid, long whsuppid, string batchno, string lotno, long? prodsuppid) 
        {
            var result = WMSQNDBServiceProxy.GetCurrentStockReportCount(userid, whsuppid, batchno, lotno, prodsuppid);
            return result;
        }
    }
}
