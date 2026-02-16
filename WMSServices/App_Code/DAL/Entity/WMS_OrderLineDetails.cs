//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Friday October 31, 2008  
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
    internal partial class OrderLineDetails : DataAccess
    {
        #region ListOrderLineDetails custom collection
        public partial class ListOrderLineDetails : List<OrderLineDetails>
        {
            public ListOrderLineDetails() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<OrderLineDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public OrderLineDetails() { }

        public OrderLineDetails(Int64 orderLineID, Int64? orderHeaderID, Int64? productSupplimentID, Int64? subProductSupplimentID, int? quantity,
            int? subQuantity, int? putAwayQuantity, int? sUOM, string batchNo, string lineInfo, string status, int? updatedBy, DateTime? updatedDate, Int64? parentID,
            string remarks, decimal? shipNo, int? qCQty, string lotNo, string description, string lMID, string lMID1, decimal? PONo, decimal? ItemNoOfPO,
            string isDelete, string ItemCat, string AccCategory, string StorageLoc, string SerialNum, int? IsChgProd, int? isCusKit)
        {
            this.OrderLineID = orderLineID;
            this.OrderHeaderID = orderHeaderID;
            this.ProductSupplimentID = productSupplimentID;
            this.SubProductSupplimentID = subProductSupplimentID;
            this.Quantity = quantity;
            this.SubQuantity = subQuantity;
            this.PutAwayQuantity = putAwayQuantity;
            this.SUOM = sUOM;
            this.BatchNo = batchNo;
            this.LineInfo = lineInfo;
            this.Status = status;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.ParentID = parentID;
            this.Remarks = remarks;
            this.ShipNo = shipNo;
            this.QCQty = qCQty;
            this.LotNo = lotNo;
            this.Description = description;
            this.LMID = lMID;
            this.LMID1 = lMID1;
            this.PONo = PONo;
            this.ItemNoOfPO = ItemNoOfPO;
            this.IsDelete = isDelete;
            this.ItemCat = ItemCat;
            this.AccCategory = AccCategory;
            this.StorageLoc = StorageLoc;
            this.SerialNum = SerialNum;
            this.IsChgProd = IsChgProd;
            this.IsCusKit = isCusKit;
        }

        #endregion

        #region properties

        private string _serialnum;
        public string SerialNum
        {
            get { return _serialnum; }
            set { _serialnum = value; }
        }

        private Int64 _orderLineID;
        public Int64 OrderLineID
        {
            get { return _orderLineID; }
            set { _orderLineID = value; }
        }

        private Int64? _orderHeaderID;
        public Int64? OrderHeaderID
        {
            get { return _orderHeaderID; }
            set { _orderHeaderID = value; }
        }

        private Int64? _productSupplimentID;
        public Int64? ProductSupplimentID
        {
            get { return _productSupplimentID; }
            set { _productSupplimentID = value; }
        }


        //Added by Greg Reyes to accomodate IRID in Searching Ship Nos in Incoming>Return Shipment
        private string _iRID;
        public string iRID
        {
            get { return _iRID; }
            set { _iRID = value; }
        }


        private Int64? _subProductSupplimentID;
        public Int64? SubProductSupplimentID
        {
            get { return _subProductSupplimentID; }
            set { _subProductSupplimentID = value; }
        }

        private int? _quantity;
        public int? Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }

        private int? _subquantity;
        public int? SubQuantity
        {
            get { return _subquantity; }
            set { _subquantity = value; }
        }
        private int? _putAwayQuantity;
        public int? PutAwayQuantity
        {
            get { return _putAwayQuantity; }
            set { _putAwayQuantity = value; }
        }

        private int? _sUOM;
        public int? SUOM
        {
            get { return _sUOM; }
            set { _sUOM = value; }
        }

        private string _batchNo;
        public string BatchNo
        {
            get { return _batchNo; }
            set { _batchNo = value; }
        }

        private string _lineInfo;
        public string LineInfo
        {
            get { return _lineInfo; }
            set { _lineInfo = value; }
        }

        private string _status;
        public string Status
        {
            get { return _status; }
            set { _status = value; }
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

        private Int64? _parentID;
        public Int64? ParentID
        {
            get { return _parentID; }
            set { _parentID = value; }
        }

        private string _remarks;
        public string Remarks
        {
            get { return _remarks; }
            set { _remarks = value; }
        }

        private decimal? _shipNo;
        public decimal? ShipNo
        {
            get { return _shipNo; }
            set { _shipNo = value; }
        }

        private int? _qCQty;
        public int? QCQty
        {
            get { return _qCQty; }
            set { _qCQty = value; }
        }

        private string _lotNo;
        public string LotNo
        {
            get { return _lotNo; }
            set { _lotNo = value; }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        private string _lMID;
        public string LMID
        {
            get { return _lMID; }
            set { _lMID = value; }
        }

        private string _lMID1;
        public string LMID1
        {
            get { return _lMID1; }
            set { _lMID1 = value; }
        }

        private decimal? _poNo;
        public decimal? PONo
        {
            get { return _poNo; }
            set { _poNo = value; }
        }

        private decimal? _itemNoOfPO;
        public decimal? ItemNoOfPO
        {
            get { return _itemNoOfPO; }
            set { _itemNoOfPO = value; }
        }

        private string _isDelete;
        public string IsDelete
        {
            get { return _isDelete; }
            set { _isDelete = value; }
        }

        private string _itemCat;
        public string ItemCat
        {
            get { return _itemCat; }
            set { _itemCat = value; }

        }

        private string _accCategory;
        public string AccCategory
        {
            get { return _accCategory; }
            set { _accCategory = value; }
        }

        private string _storageLoc;
        public string StorageLoc
        {
            get { return _storageLoc; }
            set { _storageLoc = value; }
        }

        public int? IsChgProd { get; set; }
        public int? IsCusKit { get; set; }

        # endregion
    }
}