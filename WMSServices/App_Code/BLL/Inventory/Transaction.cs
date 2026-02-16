//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.Inventory
{
    public partial class Transaction : BaseInventory
    {
        #region ListTransaction custom collection
        public partial class ListTransaction : List<Transaction>
        {
            public ListTransaction () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Transaction> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Transaction() 
        {
        }

        public Transaction(Int64 transactionID, int warehouseID, int transType, decimal? shipNo, Int64? invID, Int64? dNID, Int64? sSEID, string supplierID, decimal? pONo, int? masterLotNo, string prodCode, string subProdCode, Int64 prodQuantity, decimal subProdQuantity, DateTime transDate, DateTime createDate, string userID, Byte isActive, string remark, Int64? availableOB, Int64? reserveOB)
        {
            this.TransactionID = transactionID;
            this.WarehouseID = warehouseID;
            this.TransType = transType;
            this.ShipNo = shipNo;
            this.InvID = invID;
            this.DNID = dNID;
            this.SSEID = sSEID;
            this.SupplierID = supplierID;
            this.PONo = pONo;
            this.MasterLotNo = masterLotNo;
            this.ProdCode = prodCode;
            this.SubProdCode = subProdCode;
            this.ProdQuantity = prodQuantity;
            this.SubProdQuantity = subProdQuantity;
            this.TransDate = transDate;
            this.CreateDate = createDate;
            this.UserID = userID;
            this.IsActive = isActive;
            this.Remark = remark;
            this.AvailableOB = availableOB;
            this.ReserveOB = reserveOB;
        }

        public Transaction Clone() 
        { 
            Transaction newTransaction = new Transaction(
                this.TransactionID,
                this.WarehouseID,
                this.TransType,
                this.ShipNo,
                this.InvID,
                this.DNID,
                this.SSEID,
                this.SupplierID,
                this.PONo,
                this.MasterLotNo,
                this.ProdCode,
                this.SubProdCode,
                this.ProdQuantity,
                this.SubProdQuantity,
                this.TransDate,
                this.CreateDate,
                this.UserID,
                this.IsActive,
                this.Remark,
                this.AvailableOB,
                this.ReserveOB);
            return newTransaction;
        }
        #endregion

        #region properties
        private Int64 _transactionID;
        public Int64 TransactionID
        {
            get 
            { 
                return _transactionID;
            }
            set 
            { 
                _transactionID = value; 
            }
        }

        private int _warehouseID;
        public int WarehouseID
        {
            get 
            { 
                return _warehouseID;
            }
            set 
            { 
                _warehouseID = value; 
            }
        }

        private int _transType;
        public int TransType
        {
            get 
            { 
                return _transType;
            }
            set 
            { 
                _transType = value; 
            }
        }

        private decimal? _shipNo;
        public decimal? ShipNo
        {
            get 
            { 
                return _shipNo;
            }
            set 
            { 
                _shipNo = value; 
            }
        }

        private Int64? _invID;
        public Int64? InvID
        {
            get 
            { 
                return _invID;
            }
            set 
            { 
                _invID = value; 
            }
        }

        private Int64? _dNID;
        public Int64? DNID
        {
            get 
            { 
                return _dNID;
            }
            set 
            { 
                _dNID = value; 
            }
        }

        private Int64? _sSEID;
        public Int64? SSEID
        {
            get 
            { 
                return _sSEID;
            }
            set 
            { 
                _sSEID = value; 
            }
        }

        private string _supplierID;
        public string SupplierID
        {
            get 
            { 
                return _supplierID;
            }
            set 
            { 
                if (value != null && value.Length > 5)
                    throw new ArgumentOutOfRangeException("Invalid value for SupplierID", value, value.ToString());
                _supplierID = value; 
            }
        }

        private decimal? _pONo;
        public decimal? PONo
        {
            get 
            { 
                return _pONo;
            }
            set 
            { 
                _pONo = value; 
            }
        }

        private int? _masterLotNo;
        public int? MasterLotNo
        {
            get 
            { 
                return _masterLotNo;
            }
            set 
            { 
                _masterLotNo = value; 
            }
        }

        private string _prodCode;
        public string ProdCode
        {
            get 
            { 
                return _prodCode;
            }
            set 
            { 
                if (value != null && value.Length > 13)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdCode", value, value.ToString());
                _prodCode = value; 
            }
        }

        private string _subProdCode;
        public string SubProdCode
        {
            get 
            { 
                return _subProdCode;
            }
            set 
            { 
                if (value != null && value.Length > 13)
                    throw new ArgumentOutOfRangeException("Invalid value for SubProdCode", value, value.ToString());
                _subProdCode = value; 
            }
        }

        private Int64 _prodQuantity;
        public Int64 ProdQuantity
        {
            get 
            { 
                return _prodQuantity;
            }
            set 
            { 
                _prodQuantity = value; 
            }
        }

        private decimal _subProdQuantity;
        public decimal SubProdQuantity
        {
            get 
            { 
                return _subProdQuantity;
            }
            set 
            { 
                _subProdQuantity = value; 
            }
        }

        private DateTime _transDate;
        public DateTime TransDate
        {
            get 
            { 
                return _transDate;
            }
            set 
            { 
                _transDate = value; 
            }
        }

        private DateTime _createDate;
        public DateTime CreateDate
        {
            get 
            { 
                return _createDate;
            }
            set 
            { 
                _createDate = value; 
            }
        }

        private string _userID;
        public string UserID
        {
            get 
            { 
                return _userID;
            }
            set 
            { 
                if (value != null && value.Length > 10)
                    throw new ArgumentOutOfRangeException("Invalid value for UserID", value, value.ToString());
                _userID = value; 
            }
        }

        private Byte _isActive;
        public Byte IsActive
        {
            get 
            { 
                return _isActive;
            }
            set 
            { 
                _isActive = value; 
            }
        }

        private string _remark;
        public string Remark
        {
            get 
            { 
                return _remark;
            }
            set 
            { 
                if (value != null && value.Length > 8000)
                    throw new ArgumentOutOfRangeException("Invalid value for Remark", value, value.ToString());
                _remark = value; 
            }
        }

        private Int64? _availableOB;
        public Int64? AvailableOB
        {
            get 
            { 
                return _availableOB;
            }
            set 
            { 
                _availableOB = value; 
            }
        }

        private Int64? _reserveOB;
        public Int64? ReserveOB
        {
            get 
            { 
                return _reserveOB;
            }
            set 
            { 
                _reserveOB = value; 
            }
        }

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all Transaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListTransaction GetTransactions()
        {
            return Transaction.GetTransactions("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Transaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListTransaction GetTransactions(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListTransaction list_Transaction = null;
            string key = "Inventory_Transaction_GetTransactions_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_Transaction = (ListTransaction)data;
            }
            else
            {
                list_Transaction = Transaction.GetTransactionListFromTransactionDetailsList(SiteProvider.Inventory.GetTransactions(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_Transaction);
            }
            return list_Transaction;
        }

        /// <summary>
        /// Returns the total number of Transaction
        /// </summary>
        public static int GetTransactionsCount()
        {
            int TransactionCount = 0;
            string key = "Inventory_Transaction_GetTransactionsCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                TransactionCount = (int)data;
            }
            else
            {
                TransactionCount = SiteProvider.Inventory.GetTransactionsCount();
                BaseInventory.CacheData(key, TransactionCount);
            }
            return TransactionCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of Transaction filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Transaction GetTransactionByID(Int64 transactionID)
        {
            Transaction transactionByID = null;
            string key = "Inventory_Transaction_GetTransactionByID_" + transactionID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                transactionByID = (Transaction)data;
            }
            else
            {
                transactionByID = Transaction.GetTransactionFromTransactionDetails(SiteProvider.Inventory.GetTransactionByID(transactionID));
                BaseInventory.CacheData(key, transactionByID);
            }
            return transactionByID;
        }
        
        /// <summary>
        /// Insert a Transaction and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertTransaction(Transaction transaction)
        {
            int transactionid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
                // insert the master Transaction
                /* 
                   we plug the transactionid variable into 
                   any child instance where TransactionID is required
                */
                transactionid = SiteProvider.Inventory.InsertTransaction(new TransactionDetails(
                0,
                transaction.WarehouseID,
                transaction.TransType,
                transaction.ShipNo,
                transaction.InvID,
                transaction.DNID,
                transaction.SSEID,
                transaction.SupplierID,
                transaction.PONo,
                transaction.MasterLotNo,
                transaction.ProdCode,
                transaction.SubProdCode,
                transaction.ProdQuantity,
                transaction.SubProdQuantity,
                transaction.TransDate,
                transaction.CreateDate,
                transaction.UserID,
                transaction.IsActive,
                transaction.Remark,
                transaction.AvailableOB,
                transaction.ReserveOB));
                
                BizObject.PurgeCacheItems("Inventory_Transaction");
                ///// scope.Complete();
            /////}
            return transactionid;
        }
        
        /// <summary>
        /// Insert a Transaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertTransaction(int warehouseID, int transType, decimal? shipNo, Int64? invID, Int64? dNID, Int64? sSEID, string supplierID, decimal? pONo, int? masterLotNo, string prodCode, string subProdCode, Int64 prodQuantity, decimal subProdQuantity, DateTime transDate, DateTime createDate, string userID, Byte isActive, string remark, Int64? availableOB, Int64? reserveOB)
        {
            int ret = SiteProvider.Inventory.InsertTransaction(new TransactionDetails(
                0,
                warehouseID,
                transType,
                shipNo,
                invID,
                dNID,
                sSEID,
                supplierID,
                pONo,
                masterLotNo,
                prodCode,
                subProdCode,
                prodQuantity,
                subProdQuantity,
                transDate,
                createDate,
                userID,
                isActive,
                remark,
                availableOB,
                reserveOB));

            BizObject.PurgeCacheItems("Inventory_Transaction");
            return ret;
        }
        
        /// <summary>
        /// Update a Transaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateTransaction(Int64 transactionID, int warehouseID, int transType, decimal? shipNo, Int64? invID, Int64? dNID, Int64? sSEID, string supplierID, decimal? pONo, int? masterLotNo, string prodCode, string subProdCode, Int64 prodQuantity, decimal subProdQuantity, DateTime transDate, DateTime createDate, string userID, Byte isActive, string remark, Int64? availableOB, Int64? reserveOB)
        {
            return Transaction.UpdateTransaction(new Transaction(
                transactionID,
                warehouseID,
                transType,
                shipNo,
                invID,
                dNID,
                sSEID,
                supplierID,
                pONo,
                masterLotNo,
                prodCode,
                subProdCode,
                prodQuantity,
                subProdQuantity,
                transDate,
                createDate,
                userID,
                isActive,
                remark,
                availableOB,
                reserveOB));
        }

        /// <summary>
        /// Update a Transaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateTransaction(Transaction transaction)
        {
            bool ret = SiteProvider.Inventory.UpdateTransaction(new TransactionDetails(
                transaction.TransactionID,
                transaction.WarehouseID,
                transaction.TransType,
                transaction.ShipNo,
                transaction.InvID,
                transaction.DNID,
                transaction.SSEID,
                transaction.SupplierID,
                transaction.PONo,
                transaction.MasterLotNo,
                transaction.ProdCode,
                transaction.SubProdCode,
                transaction.ProdQuantity,
                transaction.SubProdQuantity,
                transaction.TransDate,
                transaction.CreateDate,
                transaction.UserID,
                transaction.IsActive,
                transaction.Remark,
                transaction.AvailableOB,
                transaction.ReserveOB));

            BizObject.PurgeCacheItems("Inventory_Transaction");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a Transaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteTransaction(Int64 transactionID)
        {
            bool ret = SiteProvider.Inventory.DeleteTransaction(transactionID);

            BizObject.PurgeCacheItems("Inventory_Transaction");
            return ret;
        }

        /// <summary>
        /// Returns a Transaction object filled with the data taken from the input TransactionDetails
        /// </summary>
        private static Transaction GetTransactionFromTransactionDetails(TransactionDetails transaction)
        {
            return transaction != null ? new Transaction(
                transaction.TransactionID,
                transaction.WarehouseID,
                transaction.TransType,
                transaction.ShipNo,
                transaction.InvID,
                transaction.DNID,
                transaction.SSEID,
                transaction.SupplierID,
                transaction.PONo,
                transaction.MasterLotNo,
                transaction.ProdCode,
                transaction.SubProdCode,
                transaction.ProdQuantity,
                transaction.SubProdQuantity,
                transaction.TransDate,
                transaction.CreateDate,
                transaction.UserID,
                transaction.IsActive,
                transaction.Remark,
                transaction.AvailableOB,
                transaction.ReserveOB) : null;
        }

        /// <summary>
        /// Returns a list of Transaction objects filled with the data taken from the input list of TransactionDetails
        /// </summary>
        internal static ListTransaction GetTransactionListFromTransactionDetailsList(TransactionDetails.ListTransactionDetails recordset)
        {
            ListTransaction list_transaction = new ListTransaction();
            recordset.ForEach(delegate(TransactionDetails record)
            {
                list_transaction.Add(Transaction.GetTransactionFromTransactionDetails(record));
            });
            return list_transaction;
        }
        #endregion
    }
}