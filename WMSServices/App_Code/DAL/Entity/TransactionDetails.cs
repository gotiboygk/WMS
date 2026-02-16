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
    internal partial class TransactionDetails : DataAccess
    {
        #region ListTransactionDetails custom collection
        public partial class ListTransactionDetails : List<TransactionDetails>
        {
            public ListTransactionDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<TransactionDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public TransactionDetails() { }

        public TransactionDetails(Int64 transactionID, int warehouseID, int transType, decimal? shipNo, Int64? invID, Int64? dNID, Int64? sSEID, string supplierID, decimal? pONo, int? masterLotNo, string prodCode, string subProdCode, Int64 prodQuantity, decimal subProdQuantity, DateTime transDate, DateTime createDate, string userID, Byte isActive, string remark, Int64? availableOB, Int64? reserveOB)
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
        #endregion
        
        #region properties
        private Int64 _transactionID;
        public Int64 TransactionID
        {
            get { return _transactionID; }
            set { _transactionID = value; }
        }

        private int _warehouseID;
        public int WarehouseID
        {
            get { return _warehouseID; }
            set { _warehouseID = value; }
        }

        private int _transType;
        public int TransType
        {
            get { return _transType; }
            set { _transType = value; }
        }

        private decimal? _shipNo;
        public decimal? ShipNo
        {
            get { return _shipNo; }
            set { _shipNo = value; }
        }

        private Int64? _invID;
        public Int64? InvID
        {
            get { return _invID; }
            set { _invID = value; }
        }

        private Int64? _dNID;
        public Int64? DNID
        {
            get { return _dNID; }
            set { _dNID = value; }
        }

        private Int64? _sSEID;
        public Int64? SSEID
        {
            get { return _sSEID; }
            set { _sSEID = value; }
        }

        private string _supplierID;
        public string SupplierID
        {
            get { return _supplierID; }
            set { _supplierID = value; }
        }

        private decimal? _pONo;
        public decimal? PONo
        {
            get { return _pONo; }
            set { _pONo = value; }
        }

        private int? _masterLotNo;
        public int? MasterLotNo
        {
            get { return _masterLotNo; }
            set { _masterLotNo = value; }
        }

        private string _prodCode;
        public string ProdCode
        {
            get { return _prodCode; }
            set { _prodCode = value; }
        }

        private string _subProdCode;
        public string SubProdCode
        {
            get { return _subProdCode; }
            set { _subProdCode = value; }
        }

        private Int64 _prodQuantity;
        public Int64 ProdQuantity
        {
            get { return _prodQuantity; }
            set { _prodQuantity = value; }
        }

        private decimal _subProdQuantity;
        public decimal SubProdQuantity
        {
            get { return _subProdQuantity; }
            set { _subProdQuantity = value; }
        }

        private DateTime _transDate;
        public DateTime TransDate
        {
            get { return _transDate; }
            set { _transDate = value; }
        }

        private DateTime _createDate;
        public DateTime CreateDate
        {
            get { return _createDate; }
            set { _createDate = value; }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private Byte _isActive;
        public Byte IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        private string _remark;
        public string Remark
        {
            get { return _remark; }
            set { _remark = value; }
        }

        private Int64? _availableOB;
        public Int64? AvailableOB
        {
            get { return _availableOB; }
            set { _availableOB = value; }
        }

        private Int64? _reserveOB;
        public Int64? ReserveOB
        {
            get { return _reserveOB; }
            set { _reserveOB = value; }
        }  
        # endregion    
    }
}