using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Summary description for WMS_StockRelease_Shipments
/// </summary>
namespace QI.BLL.WMS
{
    public partial class RepOffice : BaseWMS
    {
        #region methods for Rep Office
        public static string AddRHS(string RecipientName, string RecipientID, string remark, DateTime EPUDate, string UserID, string Country, System.Data.DataSet OutTable, Int32 warehouseid)
        {
            return WMSServiceProxy.AddRHS(RecipientName, RecipientID, remark, EPUDate, UserID, Country, OutTable, warehouseid);
        }

        public static string UpdateWMS_RopDetails_InActive(System.Data.DataSet ds)
        {
            return WMSServiceProxy.UpdateWMS_RopDetails_InActive(ds);
        }

        public static string getBatchNoFromRSID(Int32 RSID)
        {
            return WMSServiceProxy.getBatchNoFromRSID(RSID);
        }
        #endregion
    }
}