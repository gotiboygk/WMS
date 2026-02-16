using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Summary description for WMS_StockRelease_Shipments
/// </summary>
namespace QI.BLL.WMS
{
    public partial class India_Invoice : BaseWMS
    {
        #region methods for india_invoice
        public static Boolean India_BulkShipAdd(System.Data.DataSet BulkShip, string DateReceive, string UserID, ref int BatchNo, ref string ReturnMsg)
        {
            return WMSServiceProxy.India_BulkShipAdd(BulkShip, DateReceive, UserID, ref BatchNo, ref ReturnMsg);
        }
        public static Boolean India_BulkShipUpdate(DateTime DateReceive, int BatchNo, ref string ReturnMsg)
        {
            return WMSServiceProxy.India_BulkShipUpdate(DateReceive, BatchNo, ref ReturnMsg);
        }

        public static System.Data.DataSet India_Export(DateTime DateReceive, int BatchNo)
        {
            return WMSServiceProxy.India_Export(DateReceive, BatchNo);
        }

        public static System.Data.DataSet India_PrintBulkShipAdd(System.Xml.XmlDocument BulkShip, string type)
        {
            return WMSServiceProxy.India_PrintBulkShipAdd(BulkShip, type);
        }

        public static System.Data.DataSet India_PrintBulkShipUpdate(System.Data.DataSet myDs, System.Xml.XmlDocument BulkShip)
        {
            return WMSServiceProxy.India_PrintBulkShipUpdate(myDs, BulkShip);
        }

        public static System.Data.DataSet India_RePrintInvoice(System.Xml.XmlDocument BulkShip)
        {
            return WMSServiceProxy.India_RePrintInvoice(BulkShip);
        }
        #endregion
    }
}
