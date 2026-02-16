//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class InventoryDetails : DataAccess
    {
        #region ListInventoryDetails custom collection
        public partial class ListInventoryDetails : List<InventoryDetails>
        {
            public ListInventoryDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<InventoryDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public InventoryDetails() { }

        public InventoryDetails(string lMID, Int64? productSupplimentID, int? quantity, int? reservedQuantity, int? uOM, string batchNo, Int64? locationID, int? stockTypeID, int? subStockTypeID, DateTime? putawayDate, string status, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedate, Int64? orderlineID, Int64? auditID, string lotNo, DateTime? expiryDate)
        {
            this.LMID = lMID;
            this.ProductSupplimentID = productSupplimentID;
            this.Quantity = quantity;
            this.ReservedQuantity = reservedQuantity;
            this.UOM = uOM;
            this.BatchNo = batchNo;
            this.LocationID = locationID;
            this.StockTypeID = stockTypeID;
            this.SubStockTypeID = subStockTypeID;
            this.PutawayDate = putawayDate;
            this.Status = status;
            this.WarehouseSupplimentID = warehouseSupplimentID;
            this.UpdatedBy = updatedBy;
            this.Updatedate = updatedate;
            this.OrderLineID = orderlineID;
            this.AuditID = auditID;
            this.LotNo = lotNo;
            this.ExpiryDate = expiryDate;
        }
        #endregion
        
        #region properties
        private string _lMID;
        public string LMID
        {
            get { return _lMID; }
            set { _lMID = value; }
        }

        private Int64? _productSupplimentID;
        public Int64? ProductSupplimentID
        {
            get { return _productSupplimentID; }
            set { _productSupplimentID = value; }
        }

        private int? _quantity;
        public int? Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }

        private int? _reservedQuantity;
        public int? ReservedQuantity
        {
            get { return _reservedQuantity; }
            set { _reservedQuantity = value; }
        }

        private int? _uOM;
        public int? UOM
        {
            get { return _uOM; }
            set { _uOM = value; }
        }

        private string _batchNo;
        public string BatchNo
        {
            get { return _batchNo; }
            set { _batchNo = value; }
        }

        private string _lotNo;
        public string LotNo
        {
            get { return _lotNo; }
            set { _lotNo = value; }
        }
        
        private Int64? _locationID;
        public Int64? LocationID
        {
            get { return _locationID; }
            set { _locationID = value; }
        }

        private int? _stockTypeID;
        public int? StockTypeID
        {
            get { return _stockTypeID; }
            set { _stockTypeID = value; }
        }

        private int? _subStockTypeID;
        public int? SubStockTypeID
        {
            get { return _subStockTypeID; }
            set { _subStockTypeID = value; }
        }

        private DateTime? _putawayDate;
        public DateTime? PutawayDate
        {
            get { return _putawayDate; }
            set { _putawayDate = value; }
        }

        private DateTime? _expiryDate;
        public DateTime? ExpiryDate
        {
            get { return _expiryDate; }
            set { _expiryDate = value; }
        }
        
        private string _status;
        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        private Int64? _warehouseSupplimentID;
        public Int64? WarehouseSupplimentID
        {
            get { return _warehouseSupplimentID; }
            set { _warehouseSupplimentID = value; }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get { return _updatedBy; }
            set { _updatedBy = value; }
        }

        private DateTime? _updatedate;
        public DateTime? Updatedate
        {
            get { return _updatedate; }
            set { _updatedate = value; }
        }


        private Int64? _orderLineID;
        public Int64? OrderLineID
        {
            get { return _orderLineID; }
            set { _orderLineID = value; }
        }

        private Int64? _auditID;
        public Int64? AuditID
        {
            get { return _auditID; }
            set { _auditID = value; }
        }

        # endregion    
    }
}