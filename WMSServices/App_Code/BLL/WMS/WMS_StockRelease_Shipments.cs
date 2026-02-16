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
    public partial class WMS_StockRelease_Shipments : BaseWMS
    {
        #region ListWMS_StockRelease_Shipments custom collection
        public partial class ListWMS_StockRelease_Shipments : List<WMS_StockRelease_Shipments>
        {
            public ListWMS_StockRelease_Shipments() { }
            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WMS_StockRelease_Shipments> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        #region constructors
        public WMS_StockRelease_Shipments()
        {
        }

        public WMS_StockRelease_Shipments(System.Data.DataSet ShipNo, DateTime? SRDate, int? Batchno, string Total, int? WarehouseID)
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

        #region properties
        private System.Data.DataSet ShipNoField;
        private System.Nullable<DateTime> SRDateField;
        private System.Nullable<int> BatchnoField;
        private string TotalField;
        private System.Nullable<int> WarehouseIDField;

        /// <remarks/>
        /// <remarks/>
        System.Data.DataSet ShipNo
        {
            get
            {
                return this.ShipNoField;
            }
            set
            {
                this.ShipNoField = value;
            }
        }

        public DateTime? SRDate
        {
            get
            {
                return this.SRDateField;
            }
            set
            {
                this.SRDateField = value;
            }
        }
        public int? Batchno
        {
            get
            {
                return this.BatchnoField;
            }
            set
            {
                this.BatchnoField = value;
            }
        }

        public string Total
        {
            get
            {
                return this.TotalField;
            }
            set
            {
                this.TotalField = value;
            }
        }
        
        public int? WarehouseID
        {
            get
            {
                return this.WarehouseIDField;
            }
            set
            {
                this.WarehouseIDField = value;
            }
        }
        #endregion

        #region methods
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static bool InsertWMS_StockRelease_Shipments(System.Data.DataSet ShipNo, DateTime? SRDate, int? Batchno, string Total, int? WarehouseID)
        {
            bool ret = SiteProvider.WMS.InsertWMS_StockRelease_Shipments(new WMS_StockRelease_Shipments_Details(
                ShipNo,
                SRDate,
                Batchno,
                Total,
                WarehouseID
                ));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.WMS_StockRelease_Shipments),
                   Globals.LoggedinUserID(), "WMS_StockRelease_Shipments", Actions.Add.ToString(),
                    " #SRDate: " + string.Format("{0:yyyy/MM/dd}", SRDate) + " with #BatchNo" + Batchno.ToString() + " Added.");
            }

            BizObject.PurgeCacheItems("WMS_StockRelease_Shipments");
            return ret;
        }
        #endregion

    }

    [Serializable]
    public partial class WMS_GetSRBatchno : BaseWMS
    {
        #region ListWMS_GetSRBatchno custom collection
        public partial class ListWMS_GetSRBatchno : List<WMS_GetSRBatchno>
        {
            public ListWMS_GetSRBatchno() { }
            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WMS_GetSRBatchno> Load(string path)
            {
                return LoadFromXml(path, this);
            }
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

        #region properties
        private string SRBatchnoField;

        public string SRBatchno
        {
            get { return this.SRBatchnoField; }
            set { this.SRBatchnoField = value; }
        }
        #endregion

        #region Methods
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWMS_GetSRBatchno GetSRBatchno(string courier, int? WarehouseID)
        {
            return WMS_GetSRBatchno.GetSRBatchno(courier, WarehouseID, "", 0, BizObject.MAXROWS);
        }
        
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWMS_GetSRBatchno GetSRBatchno(string courier, int? WarehouseID,string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWMS_GetSRBatchno list_WMS_GetSRBatchno = null;
            //string key = "WMS_GetSRBatchno_GetSRBatchno_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_GetSRBatchno = (ListWMS_GetSRBatchno)data;
            //}
            //else
            //{
                list_WMS_GetSRBatchno = WMS_GetSRBatchno.GetSRBatchnoListFromGetSRBatchnoDetailsList(SiteProvider.WMS.GetSRBatchno(courier, WarehouseID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
            //    BaseWMS.CacheData(key, list_WMS_GetSRBatchno);
            //}
            return list_WMS_GetSRBatchno;
        }

        public static int GetSRBatchnoCount(string courier, int? WarehouseID)
        {
            int GetSRBatchnoCount = 0;
            string key = "WMS_GetSRBatchno_GetSRBatchnoCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                GetSRBatchnoCount = (int)data;
            }
            else
            {
                GetSRBatchnoCount = SiteProvider.WMS.GetSRBatchnoCount(courier,WarehouseID);
                BaseWMS.CacheData(key, GetSRBatchnoCount);
            }
            return GetSRBatchnoCount;
        }

        internal static ListWMS_GetSRBatchno GetSRBatchnoListFromGetSRBatchnoDetailsList(WMS_GetSRBatchno_Details.ListWMS_GetSRBatchno_Details recordset)
        {
            ListWMS_GetSRBatchno list_wMS_GetSRBatchno = new ListWMS_GetSRBatchno();
            recordset.ForEach(delegate(WMS_GetSRBatchno_Details record)
            {
                list_wMS_GetSRBatchno.Add(WMS_GetSRBatchno.GetSRBatchNoFromWMS_GetSRBatchno_Details(record));
            });
            return list_wMS_GetSRBatchno;
        }

        private static WMS_GetSRBatchno GetSRBatchNoFromWMS_GetSRBatchno_Details(WMS_GetSRBatchno_Details wMS_GetSRBatchno)
        {
            return wMS_GetSRBatchno != null ? new WMS_GetSRBatchno(
                wMS_GetSRBatchno.SRBatchno) : null;
        }
        #endregion

    }
}
