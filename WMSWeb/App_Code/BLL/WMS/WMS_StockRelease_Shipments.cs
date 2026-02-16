using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Summary description for WMS_StockRelease_Shipments
/// </summary>
namespace QI.BLL.WMS
{
    public partial class WMS_StockRelease_Shipments : BaseWMS
    {
        #region ListWMS_StockRelease_Shipments custom collection
        public partial class ListWMS_StockRelease_Shipments : List<WMS_StockRelease_Shipments>
        {
            public ListWMS_StockRelease_Shipments() { }
        }

        private static ListWMS_StockRelease_Shipments converter(WMS_StockRelease_Shipments[] objects)
        {
            ListWMS_StockRelease_Shipments list = new ListWMS_StockRelease_Shipments();
            foreach (WMS_StockRelease_Shipments obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region Public Memebers
        public Decimal? ShipNo { get; set; }
        public DateTime? SRDate { get; set; }
        public int? Batchno { get; set; }
        public string Total { get; set; }
        public int? WarehouseID { get; set; }
        #endregion

        #region constructors
        public WMS_StockRelease_Shipments()
        {
        }

        public WMS_StockRelease_Shipments(Decimal? ShipNo, DateTime? SRDate, int? Batchno, string Total, int? WarehouseID)
        {
            this.ShipNo = ShipNo;
            this.SRDate = SRDate;
            this.Batchno = Batchno;
            this.Total = Total;
            this.WarehouseID = WarehouseID;
        }
        public WMS_StockRelease_Shipments Clone()
        {
            WMS_StockRelease_Shipments newWMS_StockRelease_Shipments = new WMS_StockRelease_Shipments(
                this.ShipNo,
                this.SRDate,
                this.Batchno,
                this.Total,
                this.WarehouseID);
            return newWMS_StockRelease_Shipments;
        }
        #endregion

        #region WMS_StockRelease_Shipments
        public static bool InsertWMS_StockRelease_Shipments(System.Data.DataSet ShipNo, DateTime? SRDate, int? Batchno, string Total, int? WarehouseID)
        {
            return WMSServiceProxy.InsertWMS_StockRelease_Shipments(ShipNo, SRDate, Batchno, Total, WarehouseID);
        }
        #endregion
    }
    /// <summary>
    /// ///////////////////////////////////////////////////////////////////////
    /// </summary>
    public partial class WMS_GetSRBatchno : BaseWMS
    {
        #region ListWMS_GetSRBatchno custom collection
        public partial class ListWMS_GetSRBatchno : List<WMS_GetSRBatchno>
        {
            public ListWMS_GetSRBatchno() { }
        }

        private static ListWMS_GetSRBatchno converter(WMS_GetSRBatchno[] objects)
        {
            ListWMS_GetSRBatchno list = new ListWMS_GetSRBatchno();
            foreach (WMS_GetSRBatchno obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region constructors
        public WMS_GetSRBatchno()
        {
        }

        public WMS_GetSRBatchno(string SRBatchno)
        {
            this.SRBatchno = SRBatchno;
        }
        public WMS_GetSRBatchno Clone()
        {
            WMS_GetSRBatchno newWMS_GetSRBatchno = new WMS_GetSRBatchno(
                this.SRBatchno);
            return newWMS_GetSRBatchno;
        }
        #endregion

        #region WMS_GetSRBatchno
        public static WMS_GetSRBatchno.ListWMS_GetSRBatchno GetSRBatchno(string courier, int? WarehouseID)
        {
            return GetSRBatchno(courier, WarehouseID, "", 0, MAXROWS);
        }

        public static WMS_GetSRBatchno.ListWMS_GetSRBatchno GetSRBatchno(string courier, int? WarehouseID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetSRBatchno(courier, WarehouseID, sortExpression, startRowIndex, maximumRows));
        }

        #endregion

    }
}
