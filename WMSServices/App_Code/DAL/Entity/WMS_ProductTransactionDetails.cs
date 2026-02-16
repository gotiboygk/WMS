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
    internal partial class ProductTransactionDetails : DataAccess
    {
        #region ListProductTransactionDetails custom collection
        public partial class ListProductTransactionDetails : List<ProductTransactionDetails>
        {
            public ListProductTransactionDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProductTransactionDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ProductTransactionDetails() { }

        public ProductTransactionDetails(Int64 transactionID, string lMID, int? quantity, DateTime? transactionDate, Int64? fromLocation, Int64? toLocation, int? transTypeID, Int64? orderHeaderID, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedDate, decimal? transactionNo)
        {
            this.TransactionID = transactionID;
            this.LMID = lMID;
            this.Quantity = quantity;
            this.TransactionDate = transactionDate;
            this.FromLocation = fromLocation;
            this.ToLocation = toLocation;
            this.TransTypeID = transTypeID;
            this.OrderHeaderID = orderHeaderID;
            this.WarehouseSupplimentID = warehouseSupplimentID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.TransactionNo = transactionNo;
        }
        #endregion
        
        #region properties
        private Int64 _transactionID;
        public Int64 TransactionID
        {
            get { return _transactionID; }
            set { _transactionID = value; }
        }

        private string _lMID;
        public string LMID
        {
            get { return _lMID; }
            set { _lMID = value; }
        }

        private int? _quantity;
        public int? Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }

        private DateTime? _transactionDate;
        public DateTime? TransactionDate
        {
            get { return _transactionDate; }
            set { _transactionDate = value; }
        }

        private Int64? _fromLocation;
        public Int64? FromLocation
        {
            get { return _fromLocation; }
            set { _fromLocation = value; }
        }

        private Int64? _toLocation;
        public Int64? ToLocation
        {
            get { return _toLocation; }
            set { _toLocation = value; }
        }

        private int? _transTypeID;
        public int? TransTypeID
        {
            get { return _transTypeID; }
            set { _transTypeID = value; }
        }

        private Int64? _orderHeaderID;
        public Int64? OrderHeaderID
        {
            get { return _orderHeaderID; }
            set { _orderHeaderID = value; }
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

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }

        private decimal? _transactionNo;
        public decimal? TransactionNo
        {
            get { return _transactionNo; }
            set { _transactionNo = value; }
        }
        # endregion    
    }
}