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
    internal partial class StockLevelDetails : DataAccess
    {
        #region ListStockLevelDetails custom collection
        public partial class ListStockLevelDetails : List<StockLevelDetails>
        {
            public ListStockLevelDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<StockLevelDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public StockLevelDetails() { }

        public StockLevelDetails(Int64 productID, Int64 warehouseID, int qtyLevel, int? alertTypeID, int? updatedBy, DateTime? updatedDate)
        {
            this.ProductID = productID;
            this.WarehouseID = warehouseID;
            this.QtyLevel = qtyLevel;
            this.AlertTypeID = alertTypeID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }
        #endregion
        
        #region properties
        private Int64 _productID;
        public Int64 ProductID
        {
            get { return _productID; }
            set { _productID = value; }
        }

        private Int64 _warehouseID;
        public Int64 WarehouseID
        {
            get { return _warehouseID; }
            set { _warehouseID = value; }
        }

        private int _qtyLevel;
        public int QtyLevel
        {
            get { return _qtyLevel; }
            set { _qtyLevel = value; }
        }

        private int? _alertTypeID;
        public int? AlertTypeID
        {
            get { return _alertTypeID; }
            set { _alertTypeID = value; }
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
        # endregion    
    }
}