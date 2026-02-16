using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;
using System.Web;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class India_Invoice : BaseWMS
    {
        #region methods
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static Boolean India_BulkShipAdd(System.Data.DataSet BulkShip, string DateReceive, string UserID, ref int BatchNo, ref string ReturnMsg)
        {
            Boolean ret = SiteProvider.WMS.India_BulkShipAdd(BulkShip, DateReceive, UserID, ref BatchNo, ref ReturnMsg);

            //if (BaseWMS.Settings.EnableChangelog)
            //{
            //    ChangeLog.InsertChangeLog(Globals.GetDate(),
            //        Convert.ToInt32(Modules.WMS_StockRelease_Shipments),
            //       Globals.LoggedinUserID(), "WMS_StockRelease_Shipments", Actions.Add.ToString(),
            //        " #SRDate: " + string.Format("{0:yyyy/MM/dd}", SRDate) + " with #BatchNo" + Batchno.ToString() + " Added.");
            //}

            //BizObject.PurgeCacheItems("WMS_StockRelease_Shipments");
            return ret;
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static Boolean India_BulkShipUpdate(DateTime DateReceive, int BatchNo, ref string ReturnMsg)
        {
            return SiteProvider.WMS.India_BulkShipUpdate(DateReceive, BatchNo, ref ReturnMsg);
        }
        
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static System.Data.DataSet India_Export(DateTime DateReceive, int BatchNo)
        {
            return SiteProvider.WMS.India_Export(DateReceive, BatchNo);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static System.Data.DataSet India_PrintBulkShipAdd(System.Xml.XmlDocument BulkShip, string type)
        {
            return SiteProvider.WMS.India_PrintBulkShipAdd(BulkShip, type);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static System.Data.DataSet India_PrintBulkShipUpdate(System.Data.DataSet myDs, System.Xml.XmlDocument BulkShip)
        {
            return SiteProvider.WMS.India_PrintBulkShipUpdate(myDs,BulkShip);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static System.Data.DataSet India_RePrintInvoice(System.Xml.XmlDocument BulkShip)
        {
            return SiteProvider.WMS.India_RePrintInvoice(BulkShip);
        }


        #endregion

    }
}
