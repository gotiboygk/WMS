//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class OrderLine : BaseWMS
    {
        #region ListOrderLine custom collection
        public partial class ListOrderLine : List<OrderLine>
        {
            public ListOrderLine() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<OrderLine> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public OrderLine()
        {
        }

        public OrderLine(Int64 orderLineID, Int64? orderHeaderID, Int64? productSupplimentID, Int64? subProductSupplimentID, int? quantity, int? subQuantity,
            int? putAwayQuantity, int? sUOM, string batchNo, string lineInfo, string status, int? updatedBy, DateTime? updatedDate, Int64? parentID, string remarks,
            decimal? shipNo, int? qCQty, string lotNo, string description, string lMID, string lMID1, decimal? PONo, decimal? ItemNoOfPO, string isDelete, string ItemCat,
            string AccCategory, string StorageLoc, string SerialNum, int? isChgProd, int? isCusKit)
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
            this.IsChgProd = isChgProd;
            this.IsCusKit = isCusKit;
        }

        public OrderLine Clone()
        {
            OrderLine newOrderLine = new OrderLine(
                this.OrderLineID,
                this.OrderHeaderID,
                this.ProductSupplimentID,
                this.SubProductSupplimentID,
                this.Quantity,
                this.SubQuantity,
                this.PutAwayQuantity,
                this.SUOM,
                this.BatchNo,
                this.LineInfo,
                this.Status,
                this.UpdatedBy,
                this.UpdatedDate,
                this.ParentID,
                this.Remarks,
                this.ShipNo,
                this.QCQty,
                this.LotNo,
                this.Description,
                this.LMID,
                this.LMID1,
                this.PONo,
                this.ItemNoOfPO,
                this.IsDelete,
                this.ItemCat,
                this.AccCategory,
                this.StorageLoc,
                this.SerialNum,
                this.IsChgProd,
                this.IsCusKit);
            return newOrderLine;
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

        private Int64? _productSupplimentID;
        public Int64? ProductSupplimentID
        {
            get
            {
                return _productSupplimentID;
            }
            set
            {
                _productSupplimentID = value;
            }
        }

        private Int64? _subProductSupplimentID;
        public Int64? SubProductSupplimentID
        {
            get
            {
                return _subProductSupplimentID;
            }
            set
            {
                _subProductSupplimentID = value;
            }
        }

        private int? _quantity;
        public int? Quantity
        {
            get
            {
                return _quantity;
            }
            set
            {
                _quantity = value;
            }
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
            get
            {
                if (!_putAwayQuantity.HasValue)
                    _putAwayQuantity = 0;
                return _putAwayQuantity;
            }
            set
            {
                _putAwayQuantity = value;
            }
        }

        private int? _sUOM;
        public int? SUOM
        {
            get
            {
                return _sUOM;
            }
            set
            {
                _sUOM = value;
            }
        }

        private string _batchNo;
        public string BatchNo
        {
            get
            {
                return _batchNo;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for BatchNo", value, value.ToString());
                _batchNo = value;
            }
        }

        private string _lineInfo;
        public string LineInfo
        {
            get
            {
                return _lineInfo;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for LineInfo", value, value.ToString());
                _lineInfo = value;
            }
        }

        private string _status;
        public string Status
        {
            get
            {
                return _status;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for Status", value, value.ToString());
                _status = value;
            }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get
            {
                return _updatedBy;
            }
            set
            {
                _updatedBy = value;
            }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get
            {
                return _updatedDate;
            }
            set
            {
                _updatedDate = value;
            }
        }

        private Int64? _parentID;
        public Int64? ParentID
        {
            get
            {
                return _parentID;
            }
            set
            {
                _parentID = value;
            }
        }


        private string _remarks;
        public string Remarks
        {
            get
            {
                return _remarks;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Remarks", value, value.ToString());
                _remarks = value;
            }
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
            get
            {
                if (!_qCQty.HasValue)
                    _qCQty = 0;
                return _qCQty;
            }
            set { _qCQty = value; }
        }

        private string _lotNo;
        public string LotNo
        {
            get { return _lotNo; }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for Lotno", value, value.ToString());
                _lotNo = value;
            }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value;
            }
        }

        private string _lMID;
        public string LMID
        {
            get { return _lMID; }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for LMID", value, value.ToString());
                _lMID = value;
            }
        }

        private string _lMID1;
        public string LMID1
        {
            get { return _lMID1; }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for LMID1", value, value.ToString());
                _lMID1 = value;
            }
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

        public string DefaultLookUpText
        {
            get { return this.BatchNo; }
        }

        public int? IsChgProd { get; set; }
        public int? IsCusKit { get; set; }


        #endregion

        #region Custom properties
        public int ReceivedQty
        {
            get
            {
                return OrderLine.GetReceivedOrderLinesQty(this.OrderLineID);
            }
            set
            {
            }
        }
        // added by raymond chiu on 2010-02-11 for subcontract issue receive
        public int ReturnedQty
        {
            get
            {
                return OrderLine.GetReceivedOrderLinesQty(this.OrderLineID);
            }
            set
            {
            }
        }
        public int ReceivedSubContractQty
        {
            get
            {
                return OrderLine.GetReceivedSubContractOrderLinesQty(this.OrderLineID);
            }
            set
            {
            }
        }
        private bool _isOrderHeaderRender = true;
        [XmlIgnore]
        public bool IsOrderHeaderRendered
        {
            get
            {
                return _isOrderHeaderRender;
            }
            set
            {
                _isOrderHeaderRender = value;
            }
        }

        #endregion

        #region child property collections
        #endregion

        #region parent objects

        private OrderHeader _orderheaderOrderHeaderID = null;
        public OrderHeader OrderHeaderByOrderHeaderID
        {
            get
            {
                if (_orderheaderOrderHeaderID == null && this.OrderHeaderID != null)
                    _orderheaderOrderHeaderID = OrderHeader.GetOrderHeaderByID((Int64)this.OrderHeaderID);

                if (this.IsOrderHeaderRendered)
                {
                    OrderHeader order = null;
                    if (_orderheaderOrderHeaderID != null)
                    {
                        order = _orderheaderOrderHeaderID.Clone();
                        order.IsOrderLinesRendered = false;

                        return order;
                    }
                }
                else
                    return null;


                return _orderheaderOrderHeaderID;
            }
            set { }
        }

        private User _userUpdatedBy = null;
        public User UserByUpdatedBy
        {
            get
            {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set { }
        }

        private ProductSuppliment _productsupplimentProductSupplimentID = null;
        public ProductSuppliment ProductSupplimentByProductSupplimentID
        {
            get
            {
                if (_productsupplimentProductSupplimentID == null && this.ProductSupplimentID != null)
                    _productsupplimentProductSupplimentID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductSupplimentID);
                return _productsupplimentProductSupplimentID;
            }
            set { }
        }

        private UnitOfMeasure _unitofmeasureSUOM = null;
        public UnitOfMeasure UnitOfMeasureBySUOM
        {
            get
            {
                if (_unitofmeasureSUOM == null && this.SUOM != null)
                    _unitofmeasureSUOM = UnitOfMeasure.GetUnitOfMeasureByID((int)this.SUOM);
                return _unitofmeasureSUOM;
            }
            set { }
        }

        private OrderLine _orderlineParentID = null;
        public OrderLine OrderLineByParentID
        {
            get
            {
                if (_orderlineParentID == null && this.ParentID != null)
                    _orderlineParentID = OrderLine.GetOrderLineByID((Int64)this.ParentID);
                return _orderlineParentID;
            }
            set { }
        }

        private ProductSuppliment _productsupplimentSubProductSupplimentID = null;
        public ProductSuppliment ProductSupplimentBySubProductSupplimentID
        {
            get
            {
                if (_productsupplimentSubProductSupplimentID == null && this.SubProductSupplimentID != null)
                    _productsupplimentSubProductSupplimentID = ProductSuppliment.GetProductSupplimentByID((Int64)this.SubProductSupplimentID);
                return _productsupplimentSubProductSupplimentID;
            }
            set { }
        }

        private BLL.WMS.OrderLine.ListOrderLine _orderlinesParentID = null;
        [XmlIgnore]
        public BLL.WMS.OrderLine.ListOrderLine OrderLinesByParentID
        {
            get
            {
                if (_orderlinesParentID == null && this.ParentID != null)
                    _orderlinesParentID = BLL.WMS.OrderLine.GetOrderLinesParentID((Int64)this.ParentID);
                return _orderlinesParentID;
            }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLines()
        {
            return OrderLine.GetOrderLines("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLines(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_OrderLine = null;
            string key = "WMS_OrderLine_GetOrderLine_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLines(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_OrderLine);
            }
            return list_OrderLine;
        }

        // added by raymond chiu on 2010-04-08-----------------------------
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLineBatchNoByProduct(Int32 productSupplimentID, DateTime datefrom, DateTime dateto)
        {
            ListOrderLine list_OrderLine = null;

            list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLineBatchNoByProduct(productSupplimentID, datefrom, dateto));

            return list_OrderLine;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLineBatchNoByShipNo(Int32 ShipNo)
        {
            ListOrderLine list_OrderLine = null;

            list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLineBatchNoByShipNo(ShipNo));

            return list_OrderLine;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLineBatchNoByBatchNo(string BatchNo)
        {
            ListOrderLine list_OrderLine = null;

            list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLineBatchNoByBatchNo(BatchNo));

            return list_OrderLine;
        }
        //-----------------------------------------------------------------

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesCount()
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLine_GetOrderLinesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesCount();
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all OrderLine by OrderHeaderID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLinesOrderHeaderID(Int64 orderHeaderID)
        {
            return OrderLine.GetOrderLinesOrderHeaderID(orderHeaderID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLinesOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_WMS_OrderLine = null;

            string key = "WMS_OrderLineGetOrderLinesOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderLine = (ListOrderLine)data;
            //}
            //else
            //{
            list_WMS_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLinesOrderHeaderID(orderHeaderID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
            BaseWMS.CacheData(key, list_WMS_OrderLine);
            //}
            return list_WMS_OrderLine;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesOrderHeaderIDCount(Int64 orderHeaderID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLineGetOrderLinesOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesOrderHeaderIDCount(orderHeaderID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLinesOrderHeaderIDIgnoreCancel(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_WMS_OrderLine = null;


            list_WMS_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLinesOrderHeaderIDIgnoreCancel(orderHeaderID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));

            return list_WMS_OrderLine;
        }

        public static int GetOrderLinesOrderHeaderIDIgnoreCancelCount(Int64 orderHeaderID)
        {
            int OrderLineCount = 0;

            OrderLineCount = SiteProvider.WMS.GetOrderLinesOrderHeaderIDIgnoreCancelCount(orderHeaderID);

            return OrderLineCount;
        }
        /// <summary>
        ///  Returns a collection with all OrderLine by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLinesUpdatedBy(int userID)
        {
            return OrderLine.GetOrderLinesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLinesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_WMS_OrderLine = null;

            string key = "WMS_OrderLineGetOrderLinesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_WMS_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLinesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderLine);
            }
            return list_WMS_OrderLine;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesUpdatedByCount(int userID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLineGetOrderLinesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesUpdatedByCount(userID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by ProductSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLinesProductSupplimentID(Int64 productSupplimentID)
        {
            return OrderLine.GetOrderLinesProductSupplimentID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLinesProductSupplimentID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_WMS_OrderLine = null;

            string key = "WMS_OrderLineGetOrderLinesProductSupplimentIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_WMS_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLinesProductSupplimentID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderLine);
            }
            return list_WMS_OrderLine;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesProductSupplimentIDCount(Int64 productSupplimentID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLineGetOrderLinesProductSupplimentIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesProductSupplimentIDCount(productSupplimentID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by SUOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLinesSUOM(int uOMID)
        {
            return OrderLine.GetOrderLinesSUOM(uOMID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLinesSUOM(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_WMS_OrderLine = null;

            string key = "WMS_OrderLineGetOrderLinesSUOMUOMID_" + uOMID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_WMS_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLinesSUOM(uOMID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderLine);
            }
            return list_WMS_OrderLine;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesSUOMCount(int uOMID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLineGetOrderLinesSUOMUOMID_" + uOMID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesSUOMCount(uOMID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by ParentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLinesParentID(Int64 orderLineID)
        {
            return OrderLine.GetOrderLinesParentID(orderLineID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLinesParentID(Int64 orderLineID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_WMS_OrderLine = null;

            string key = "WMS_OrderLineGetOrderLinesParentIDOrderLineID_" + orderLineID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_WMS_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLinesParentID(orderLineID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderLine);
            }
            return list_WMS_OrderLine;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesParentIDCount(Int64 orderLineID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLineGetOrderLinesParentIDOrderLineID_" + orderLineID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesParentIDCount(orderLineID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by SubProductSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLinesSubProductSupplimentID(Int64 productSupplimentID)
        {
            return OrderLine.GetOrderLinesSubProductSupplimentID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLinesSubProductSupplimentID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_WMS_OrderLine = null;

            string key = "WMS_OrderLineGetOrderLinesSubProductSupplimentIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_WMS_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLinesSubProductSupplimentID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderLine);
            }
            return list_WMS_OrderLine;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesSubProductSupplimentIDCount(Int64 productSupplimentID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLineGetOrderLinesSubProductSupplimentIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesSubProductSupplimentIDCount(productSupplimentID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of OrderLine filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static OrderLine GetOrderLineByID(Int64 orderLineID)
        {
            OrderLine wMS_OrderLineByID = null;
            string key = "WMS_OrderLine_GetOrderLineByID_" + orderLineID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_OrderLineByID = (OrderLine)data;
            }
            else
            {
                wMS_OrderLineByID = OrderLine.GetOrderLineFromOrderLineDetails(SiteProvider.WMS.GetOrderLineByID(orderLineID));
                BaseWMS.CacheData(key, wMS_OrderLineByID);
            }
            return wMS_OrderLineByID;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static long? GetOrderLineID(long orderheaderid, decimal ItemNoOfPO)
        {
            return SiteProvider.WMS.getOrderLineID(orderheaderid, ItemNoOfPO);
        }


        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static bool getEnableSerialNum(string productid)
        {
            return SiteProvider.WMS.getEnableSerialNum(productid);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static long? GetOrderLineIDByPONo(string PONo, decimal ItemNoOfPO)
        {
            return SiteProvider.WMS.GetOrderLineIDByPONo(PONo, ItemNoOfPO);
        }
        /// <summary>
        /// Insert a OrderLine
        /// </summary>
        /// 
        // added by raymond chiu on 2010-03-02
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSAP_GoodsIssue_NormalSO(string Movement_Type, Int64? SONo, Int64? OrderHeaderID
            , Int64? OrderLineID, Int64? MaterialNo, string MaterialDesc, Int64? ProductSupplimentID, Int64? Quantity
            , string StorageLoc)
        {
            int ret = SiteProvider.WMS.InsertSAP_GoodsIssue_NormalSO(Movement_Type, SONo, OrderHeaderID
                , OrderLineID, MaterialNo, MaterialDesc, ProductSupplimentID, Quantity, StorageLoc);

            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSAP_GoodsIssue_Return(string Movement_Type, Int64? SONo, Int64? OrderHeaderID
            , Int64? OrderLineID, Int64? MaterialNo, string MaterialDesc, Int64? ProductSupplimentID, Int64? Quantity
            , string StorageLoc)
        {
            int ret = SiteProvider.WMS.InsertSAP_GoodsIssue_Return(Movement_Type, OrderHeaderID
                , OrderLineID, SONo, ProductSupplimentID, MaterialNo, MaterialDesc, Quantity, StorageLoc);

            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static int UpdateSAP_GoodsIssue_NormalSO(string AWBNo, string Remarks, Int64 OrderLineID)
        {
            int ret = SiteProvider.WMS.UpdateSAP_GoodsIssue_NormalSO(AWBNo, Remarks, OrderLineID);

            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSAP_ReverseGoodsIssue(Int64 OrderHeaderID, Int64 OrderLineID)
        {
            int ret = SiteProvider.WMS.InsertSAP_ReverseGoodsIssue(OrderHeaderID, OrderLineID);

            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSAP_GoodsReceive_NormalPO(string Movement_Type, string Movement_Code, string Movement_Doc, Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? MaterialCode, Int64? SubProductSupplimentID, Int32? ItemNoOfPO, int? Quantity, string StorageLoc, DateTime? CreateDate, int? CreatedBy, string DocNo)
        {
            int ret = SiteProvider.WMS.InsertSAP_GoodsReceive_NormalPO(
                Movement_Type, Movement_Code, Movement_Doc,
                PONo, OrderheaderID, OrderlineID, MaterialCode, SubProductSupplimentID,
                ItemNoOfPO, Quantity, StorageLoc, CreateDate, CreatedBy, DocNo);

            return ret;
        }


        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSAP_GoodsReceive_SubContractPO(string Movement_Type, string Movement_Code, string Movement_Doc, Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? FGMaterialCode, Int64? ProductSupplimentID, Int32? ItemNoOfPO, int? Quantity, string StorageLoc, Int64? ComponentCode, Int64? SubProductSupplimentID, string DocNo)
        {
            int ret = SiteProvider.WMS.InsertSAP_GoodsReceive_SubContractPO(
                Movement_Type, Movement_Code, Movement_Doc,
                PONo, OrderheaderID, OrderlineID, FGMaterialCode, ProductSupplimentID,
                ItemNoOfPO, Quantity, StorageLoc, ComponentCode, SubProductSupplimentID, DocNo);
            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSAP_GoodsReceive_SubConIssue(string Movement_Type, Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? ComponentCode, Int64? SubProductSupplimentID, Int32? ItemNoOfPO, int? Quantity, string StorageLoc, string DocNo)
        {
            int ret = SiteProvider.WMS.InsertSAP_GoodsReceive_SubConIssue(
                Movement_Type, PONo, OrderheaderID, OrderlineID, ComponentCode, SubProductSupplimentID,
                ItemNoOfPO, Quantity, StorageLoc, DocNo);
            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertOrderLine(Int64? orderHeaderID, Int64? productSupplimentID, Int64? subProductSupplimentID, int? quantity, int? subQuantity,
            int? putAwayQuantity, int? sUOM, string batchNo, string lineInfo, string status, int? updatedBy, DateTime? updatedDate, Int64? parentID,
            string remarks, decimal? shipNo, int? qCQty, string lotNo, string description, string lMID, string lMID1, decimal? PONo, decimal? ItemNoOfPO,
            string isDelete, string ItemCat, string AccCategory, string StorageLoc, string SerialNum, int? isChgProd, int? isCusKit)
        {
            int ret = SiteProvider.WMS.InsertOrderLine(new OrderLineDetails(
                0,
                orderHeaderID,
                productSupplimentID,
                subProductSupplimentID,
                quantity,
                subQuantity,
                putAwayQuantity,
                sUOM,
                batchNo,
                lineInfo,
                status,
                updatedBy,
                updatedDate,
                parentID,
                remarks,
                shipNo,
                qCQty,
                lotNo,
                description,
                lMID,
                lMID1, PONo, ItemNoOfPO, isDelete, ItemCat, AccCategory, StorageLoc, SerialNum, isChgProd, isCusKit));

            BizObject.PurgeCacheItems("WMS_OrderLine");
            return ret;
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateOrderLine(Int64 orderLineID, Int64? orderHeaderID, Int64? productSupplimentID, Int64? subProductSupplimentID,
            int? quantity, int? subQuantity, int? putAwayQuantity, int? sUOM, string batchNo, string lineInfo, string status,
            int? updatedBy, DateTime? updatedDate, Int64? parentID, string remarks, decimal? shipNo, int? qCQty, string lotNo, string description,
            string lMID, string lMID1, decimal? PONo, decimal? ItemNoOfPO, string isDelete, string ItemCat, string AccCategory, string StorageLoc, string SerialNum,
            int? isChgProd, int? isCusKit)
        {
            return OrderLine.UpdateOrderLine(new OrderLine(
                orderLineID,
                orderHeaderID,
                productSupplimentID,
                subProductSupplimentID,
                quantity,
                subQuantity,
                putAwayQuantity,
                sUOM,
                batchNo,
                lineInfo,
                status,
                updatedBy,
                updatedDate,
                parentID,
                remarks,
                shipNo,
                qCQty,
                lotNo,
                description,
                lMID,
                lMID1, PONo, ItemNoOfPO, isDelete, ItemCat, AccCategory, StorageLoc, SerialNum, isChgProd, isCusKit));
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>
        /// 
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateOrderLineLMID(Int64 orderLineID, string LMID)
        {
            return SiteProvider.WMS.UpdateOrderLineLMID(orderLineID, LMID);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderLine(OrderLine wMS_OrderLine)
        {
            bool ret = SiteProvider.WMS.UpdateOrderLine(new OrderLineDetails(
                wMS_OrderLine.OrderLineID,
                wMS_OrderLine.OrderHeaderID,
                wMS_OrderLine.ProductSupplimentID,
                wMS_OrderLine.SubProductSupplimentID,
                wMS_OrderLine.Quantity,
                wMS_OrderLine.SubQuantity,
                wMS_OrderLine.PutAwayQuantity,
                wMS_OrderLine.SUOM,
                wMS_OrderLine.BatchNo,
                wMS_OrderLine.LineInfo,
                wMS_OrderLine.Status,
                wMS_OrderLine.UpdatedBy,
                wMS_OrderLine.UpdatedDate,
                wMS_OrderLine.ParentID,
                wMS_OrderLine.Remarks,
                wMS_OrderLine.ShipNo,
                wMS_OrderLine.QCQty,
                wMS_OrderLine.LotNo,
                wMS_OrderLine.Description,
                wMS_OrderLine.LMID,
                wMS_OrderLine.LMID1,
                wMS_OrderLine.PONo,
                wMS_OrderLine.ItemNoOfPO,
                wMS_OrderLine.IsDelete,
                wMS_OrderLine.ItemCat,
                wMS_OrderLine.AccCategory,
                wMS_OrderLine.StorageLoc, wMS_OrderLine.SerialNum, wMS_OrderLine.IsChgProd, wMS_OrderLine.IsCusKit));

            BizObject.PurgeCacheItems("WMS_OrderLine");
            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool DeleteOrderLineItems(long orderlineid, int? UpdUser)
        {
            //OrderLineDetails.ListOrderLineDetails orderdetails = new OrderLineDetails.ListOrderLineDetails();
            //foreach (OrderLine temp in wMS_OrderLine)
            //{
            //    orderdetails.Add(new OrderLineDetails(
            //    temp.OrderLineID,
            //    temp.OrderHeaderID,
            //    temp.ProductSupplimentID,
            //    temp.SubProductSupplimentID,
            //    temp.Quantity,
            //    temp.SubQuantity,
            //    temp.PutAwayQuantity,
            //    temp.SUOM,
            //    temp.BatchNo,
            //    temp.LineInfo,
            //    temp.Status,
            //    temp.UpdatedBy,
            //    temp.UpdatedDate,
            //    temp.ParentID,
            //    temp.Remarks,
            //    temp.ShipNo,
            //    temp.QCQty,
            //    temp.LotNo,
            //    temp.Description,
            //    temp.LMID,
            //    temp.LMID1,
            //    temp.PONo,
            //    temp.ItemNoOfPO,
            //    temp.IsDelete,
            //    temp.ItemCat,
            //    temp.AccCategory,
            //    temp.StorageLoc));
            //}


            bool ret = SiteProvider.WMS.DeleteOrderLineItems(orderlineid, UpdUser);

            BizObject.PurgeCacheItems("WMS_OrderLine");
            return ret;
        }
        /// <summary>
        /// Delete a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteOrderLine(Int64 orderLineID)
        {
            bool ret = SiteProvider.WMS.DeleteOrderLine(orderLineID);

            BizObject.PurgeCacheItems("WMS_OrderLine");
            return ret;
        }

        /// <summary>
        /// Returns a OrderLine object filled with the data taken from the input OrderLineDetails
        /// </summary>
        private static OrderLine GetOrderLineFromOrderLineDetails(OrderLineDetails wMS_OrderLine)
        {
            return wMS_OrderLine != null ? new OrderLine(
                wMS_OrderLine.OrderLineID,
                wMS_OrderLine.OrderHeaderID,
                wMS_OrderLine.ProductSupplimentID,
                wMS_OrderLine.SubProductSupplimentID,
                wMS_OrderLine.Quantity,
                wMS_OrderLine.SubQuantity,
                wMS_OrderLine.PutAwayQuantity,
                wMS_OrderLine.SUOM,
                wMS_OrderLine.BatchNo,
                wMS_OrderLine.LineInfo,
                wMS_OrderLine.Status,
                wMS_OrderLine.UpdatedBy,
                wMS_OrderLine.UpdatedDate,
                wMS_OrderLine.ParentID,
                wMS_OrderLine.Remarks,
                wMS_OrderLine.ShipNo,
                wMS_OrderLine.QCQty,
                wMS_OrderLine.LotNo,
                wMS_OrderLine.Description,
                wMS_OrderLine.LMID,
                wMS_OrderLine.LMID1,
                wMS_OrderLine.PONo,
                wMS_OrderLine.ItemNoOfPO,
                wMS_OrderLine.IsDelete,
                wMS_OrderLine.ItemCat,
                wMS_OrderLine.AccCategory,
                wMS_OrderLine.StorageLoc,
                wMS_OrderLine.SerialNum,
                wMS_OrderLine.IsChgProd,
                wMS_OrderLine.IsCusKit) : null;
        }

        /// <summary>
        /// Returns a list of OrderLine objects filled with the data taken from the input list of OrderLineDetails
        /// </summary>
        internal static ListOrderLine GetOrderLineListFromOrderLineDetailsList(OrderLineDetails.ListOrderLineDetails recordset)
        {
            ListOrderLine list_wMS_OrderLine = new ListOrderLine();
            recordset.ForEach(delegate(OrderLineDetails record)
            {
                list_wMS_OrderLine.Add(OrderLine.GetOrderLineFromOrderLineDetails(record));
            });
            return list_wMS_OrderLine;
        }
        #endregion
    }
}