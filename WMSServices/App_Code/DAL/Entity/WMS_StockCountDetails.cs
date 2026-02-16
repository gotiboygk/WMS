//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Monday November 17, 2008  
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
    internal partial class StockCountDetails : DataAccess
    {
        #region ListStockCountDetails custom collection
        public partial class ListStockCountDetails : List<StockCountDetails>
        {
            public ListStockCountDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<StockCountDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public StockCountDetails() { }

        public StockCountDetails(Int64 stockCountID, DateTime? countDate, Int64? productID, int? actualQty, int? phyQty, int? uOM, Int64? locationID, string gropuID, int? updatedBy, DateTime? updatedDate, Int64? warehouseID)
        {
            this.StockCountID = stockCountID;
            this.CountDate = countDate;
            this.ProductID = productID;
            this.ActualQty = actualQty;
            this.PhyQty = phyQty;
            this.UOM = uOM;
            this.LocationID = locationID;
            this.GropuID = gropuID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.WarehouseID = warehouseID;
        }
        #endregion
        
        #region properties
        private Int64 _stockCountID;
        public Int64 StockCountID
        {
            get { return _stockCountID; }
            set { _stockCountID = value; }
        }

        private DateTime? _countDate;
        public DateTime? CountDate
        {
            get { return _countDate; }
            set { _countDate = value; }
        }

        private Int64? _productID;
        public Int64? ProductID
        {
            get { return _productID; }
            set { _productID = value; }
        }

        private int? _actualQty;
        public int? ActualQty
        {
            get { return _actualQty; }
            set { _actualQty = value; }
        }

        private int? _phyQty;
        public int? PhyQty
        {
            get { return _phyQty; }
            set { _phyQty = value; }
        }

        private int? _uOM;
        public int? UOM
        {
            get { return _uOM; }
            set { _uOM = value; }
        }

        private Int64? _locationID;
        public Int64? LocationID
        {
            get { return _locationID; }
            set { _locationID = value; }
        }

        private string _gropuID;
        public string GropuID
        {
            get { return _gropuID; }
            set { _gropuID = value; }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get { return _updatedBy; }
            set { _updatedBy = value; }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }

        private Int64? _warehouseID;
        public Int64? WarehouseID
        {
            get { return _warehouseID; }
            set { _warehouseID = value; }
        }  
        # endregion    
    }
}