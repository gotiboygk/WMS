using System;
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class WMS_StockRelease_Shipments_Details : DataAccess
    {
        #region ListWMS_StockRelease_Shipments_Details custom collection
        public partial class ListWMS_StockRelease_Shipments_Details : List<WMS_StockRelease_Shipments_Details>
        {
            public ListWMS_StockRelease_Shipments_Details() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WMS_StockRelease_Shipments_Details> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region Constructors
        public WMS_StockRelease_Shipments_Details() { }

        public WMS_StockRelease_Shipments_Details(System.Data.DataSet ShipNo, DateTime? SRDate, int? Batchno, string Total, int? WarehouseID) 
        {
            this.ShipNo = ShipNo;
            this.SRDate = SRDate;
            this.Batchno = Batchno;
            this.Total = Total;
            this.WarehouseID = WarehouseID;
        }

        #endregion

        #region Properties
        private System.Data.DataSet _ShipNo;
        private DateTime? _SRDate;
        private int? _Batchno;
        private string _Total;
        private int? _WarehouseID;

        public System.Data.DataSet ShipNo
        {
            get { return _ShipNo; }
            set { _ShipNo = value; }
        }

        public DateTime? SRDate
        {
            get { return _SRDate; }
            set { _SRDate = value; }
        }
        public int? Batchno
        {
            get { return _Batchno; }
            set { _Batchno = value; }
        }
        public string Total
        {
            get { return _Total; }
            set { _Total = value; }
        }
        public int? WarehouseID
        {
            get { return _WarehouseID; }
            set { _WarehouseID = value; }
        }
        #endregion

    }

    internal partial class WMS_GetSRBatchno_Details : DataAccess
    {
        #region ListWMS_GetSRBatchno_Details custom collection
        public partial class ListWMS_GetSRBatchno_Details : List<WMS_GetSRBatchno_Details>
        {
            public ListWMS_GetSRBatchno_Details() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WMS_GetSRBatchno_Details> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region Constructors
        public WMS_GetSRBatchno_Details() { }

        public WMS_GetSRBatchno_Details(string SRBatchno) 
        {
            this.SRBatchno = SRBatchno;
        }
        #endregion

        #region Properties
        private string _SRBatchno;
        public string SRBatchno
        {
            get { return _SRBatchno; }
            set { _SRBatchno = value; }
        }
        #endregion
    }
}
