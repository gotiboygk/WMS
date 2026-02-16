/// <summary>
/// Summary description for WMS_SubContractDetails
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class SubContractDetails : DataAccess
    {
        #region ListSubContract custom collection
        public partial class ListSubContractDetails : List<SubContractDetails>
        {
            public ListSubContractDetails() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<SubContractDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public SubContractDetails()
        {
        }

        public SubContractDetails(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? ProductID, decimal? ProdReqQty, decimal? ProdRecQty, string OutProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive)
        {
            this.OrderLineID = orderLineID;
            this.OrderHeaderID = orderHeaderID;
            this.ProductID = ProductID;
            this.PONo = PONo;
            this.ItemNoOfPO = ItemNoOfPO;
            this.ProdRecQty = ProdRecQty;
            this.ProdReqQty = ProdReqQty;
            this.OutProdDesc = OutProdDesc;
           this.UpdateUser = updatedBy;
            this.UpdateDate = UpdateDate;
            this.CreateUser = createdBy;
            this.CreateDate = CreateDate;
            this.IsActive = IsActive;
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

        private Int64? _productID;
        public Int64? ProductID
        {
            get
            {
                return _productID;
            }
            set
            {
                _productID = value;
            }
        }

       private decimal? _prodReqQty;
        public decimal? ProdReqQty
        {
            get
            {
                return _prodReqQty;
            }
            set
            {
                _prodReqQty = value;
            }
        }

        private decimal? _prodRecQty;
        public decimal? ProdRecQty
        {
            get { return _prodRecQty; }
            set { _prodRecQty = value; }
        }

        

        private string _outProdDesc;
        public string OutProdDesc
        {
            get { return _outProdDesc; }
            set { _outProdDesc = value; }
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

        #endregion

        #region Custom properties
        #endregion

        #region child property collections
        #endregion

        
    }

}
