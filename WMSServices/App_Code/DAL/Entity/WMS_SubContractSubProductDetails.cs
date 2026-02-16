/// <summary>
/// Summary description for WMS_SubContractDetails
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class SubContractSubProductDetails : DataAccess
    {
        #region ListSubContract custom collection
        public partial class ListSubContractSubProductDetails : List<SubContractSubProductDetails>
        {
            public ListSubContractSubProductDetails() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<SubContractSubProductDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public SubContractSubProductDetails()
        {
        }

        public SubContractSubProductDetails(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? SubProductID, decimal? SubProdReqQty, decimal? SubProdRecQty, string OutSubProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive, long? AltProductID, int AltQty)
        {
            this.OrderLineID = orderLineID;
            this.OrderHeaderID = orderHeaderID;
            this.SubProductID = SubProductID;
            this.PONo = PONo;
            this.ItemNoOfPO = ItemNoOfPO;
            this.SubProdRecQty = SubProdRecQty;
            this.SubProdReqQty = SubProdReqQty;
            this.OutSubProdDesc = OutSubProdDesc;
            this.UpdateUser = updatedBy;
            this.UpdateDate = UpdateDate;
            this.CreateUser = createdBy;
            this.CreateDate = CreateDate;
            this.IsActive = IsActive;
            this.AltProductID = AltProductID;
            this.AltQty = AltQty;
        }


        #endregion

        #region properties
        private Int64 _ID;
        public Int64 ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        private Int64? _orderLineID;
        public Int64? OrderLineID
        {
            get
            {
                return _orderLineID;
            }
            set
            {
                _orderLineID = value;
            }
        }

        private Int64? _orderHeaderID;
        public Int64? OrderHeaderID
        {
            get
            {
                return _orderHeaderID;
            }
            set
            {
                _orderHeaderID = value;
            }
        }

        private Int64? _subProductID;
        public Int64? SubProductID
        {
            get
            {
                return _subProductID;
            }
            set
            {
                _subProductID = value;
            }
        }

        
        private decimal? _subProdReqQty;
        public decimal? SubProdReqQty
        {
            get
            {
                return _subProdReqQty;
            }
            set
            {
                _subProdReqQty = value;
            }
        }

        private decimal? _subProdRecQty;
        public decimal? SubProdRecQty
        {
            get { return _subProdRecQty; }
            set { _subProdRecQty = value; }
        }

        

        private string _outSubProdDesc;
        public string OutSubProdDesc
        {
            get { return _outSubProdDesc; }
            set { _outSubProdDesc = value; }
        }

        private string _poNo;
        public string PONo
        {
            get
            {
                return _poNo;
            }
            set { _poNo = value; }
        }

        private decimal? _itemNoOfPO;
        public decimal? ItemNoOfPO
        {
            get { return _itemNoOfPO; }
            set { _itemNoOfPO = value; }
        }
        private int? _isActive;
        public int? IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }
        private Int64? _createUser;
        public Int64? CreateUser
        {
            get { return _createUser; }
            set { _createUser = value; }
        }
        private DateTime? _createDate;
        public DateTime? CreateDate
        {
            get { return _createDate; }
            set { _createDate = value; }
        }
        private Int64? _updateUser;
        public Int64? UpdateUser
        {
            get { return _updateUser; }
            set { _updateUser = value; }
        }
        private DateTime? _updateDate;
        public DateTime? UpdateDate
        {
            get { return _updateDate; }
            set { _updateDate = value; }
        }
        private long? _altProductID;
        public long? AltProductID
        {
            get { return _altProductID; }
            set { _altProductID = value; }
        }
        private int _altQty;
        public int AltQty
        {
            get { return _altQty; }
            set { _altQty = value; }
        }


        #endregion

        #region Custom properties
        #endregion

        #region child property collections
        #endregion


    }

}
