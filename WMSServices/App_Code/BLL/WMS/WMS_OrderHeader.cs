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

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class OrderHeader : BaseWMS
    {
        #region ListOrderHeader custom collection
        public partial class ListOrderHeader : List<OrderHeader>
        {
            public ListOrderHeader() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<OrderHeader> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public OrderHeader()
        {
            this.OrderLines = new BLL.WMS.OrderLine.ListOrderLine();
            this.ProductTransactions = new BLL.WMS.ProductTransaction.ListProductTransaction();
        }

        public OrderHeader(Int64 orderHeaderID, string orderNo, string qNDBOrderNo, DateTime? orderDate, DateTime? shipmentDate, int? orderTypeID, string courierID, string customerReference, string documentReference, string externalReference, string forwardOrderRef, bool? isBOM, Int64? warehouseSupplimentID, Int64? parentID, Byte? status, int? updatedBy, DateTime? upatedDate, Int64? toWarehouseID, int? iSMCounter, string countryCode, string remarks, int? subOrderType, short? orderYear, short? orderWeek, decimal? PONo, string PODocType)
        {
            this.OrderHeaderID = orderHeaderID;
            this.OrderNo = orderNo;
            this.QNDBOrderNo = qNDBOrderNo;
            this.OrderDate = orderDate;
            this.ShipmentDate = shipmentDate;
            this.OrderTypeID = orderTypeID;
            this.CourierID = courierID;
            this.CustomerReference = customerReference;
            this.DocumentReference = documentReference;
            this.ExternalReference = externalReference;
            this.ForwardOrderRef = forwardOrderRef;
            this.IsBOM = isBOM;
            this.WarehouseSupplimentID = warehouseSupplimentID;
            this.ParentID = parentID;
            this.Status = status;
            this.UpdatedBy = updatedBy;
            this.UpatedDate = upatedDate;
            this.ToWarehouseID = toWarehouseID;
            this.ISMCounter = iSMCounter;
            this.CountryCode = countryCode;
            this.Remarks = remarks;
            this.SubOrderType = subOrderType;
            this.OrderYear = orderYear;
            this.OrderWeek = orderWeek;
            this.PONo = PONo;
            this.PODocType = PODocType;

        }

        public OrderHeader Clone()
        {
            OrderHeader newOrderHeader = new OrderHeader(
                this.OrderHeaderID,
                this.OrderNo,
                this.QNDBOrderNo,
                this.OrderDate,
                this.ShipmentDate,
                this.OrderTypeID,
                this.CourierID,
                this.CustomerReference,
                this.DocumentReference,
                this.ExternalReference,
                this.ForwardOrderRef,
                this.IsBOM,
                this.WarehouseSupplimentID,
                this.ParentID,
                this.Status,
                this.UpdatedBy,
                this.UpatedDate,
                this.ToWarehouseID,
                this.ISMCounter,
                this.CountryCode,
                this.Remarks,
                this.SubOrderType,
                this.OrderYear,
                this.OrderWeek,
                this.PONo,
                this.PODocType);
            newOrderHeader.OrderLines = this.OrderLines;
            newOrderHeader.ProductTransactions = this.ProductTransactions;
            return newOrderHeader;
        }
        #endregion

        #region properties
        private Int64 _orderHeaderID;
        public Int64 OrderHeaderID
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

        private string _orderNo;
        public string OrderNo
        {
            get
            {
                return _orderNo;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for OrderNo", value, value.ToString());
                _orderNo = value;
            }
        }

        private string _qNDBOrderNo;
        public string QNDBOrderNo
        {
            get
            {
                return _qNDBOrderNo;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for QNDBOrderNo", value, value.ToString());
                _qNDBOrderNo = value;
            }
        }

        private DateTime? _orderDate;
        public DateTime? OrderDate
        {
            get
            {
                return _orderDate;
            }
            set
            {
                _orderDate = value;
            }
        }

        private DateTime? _shipmentDate;
        public DateTime? ShipmentDate
        {
            get
            {
                return _shipmentDate;
            }
            set
            {
                _shipmentDate = value;
            }
        }

        private int? _orderTypeID;
        public int? OrderTypeID
        {
            get
            {
                return _orderTypeID;
            }
            set
            {
                _orderTypeID = value;
            }
        }

        private string _courierID;
        public string CourierID
        {
            get
            {
                return _courierID;
            }
            set
            {
                if (value != null && value.Length > 3)
                    throw new ArgumentOutOfRangeException("Invalid value for CourierID", value, value.ToString());
                _courierID = value;
            }
        }

        private string _customerReference;
        public string CustomerReference
        {
            get
            {
                return _customerReference;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for CustomerReference", value, value.ToString());
                _customerReference = value;
            }
        }

        private string _documentReference;
        public string DocumentReference
        {
            get
            {
                return _documentReference;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for DocumentReference", value, value.ToString());
                _documentReference = value;
            }
        }

        private string _externalReference;
        public string ExternalReference
        {
            get
            {
                return _externalReference;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for ExternalReference", value, value.ToString());
                _externalReference = value;
            }
        }

        private string _forwardOrderRef;
        public string ForwardOrderRef
        {
            get
            {
                return _forwardOrderRef;
            }
            set
            {
                _forwardOrderRef = value;
            }
        }

        private bool? _isBOM;
        public bool? IsBOM
        {
            get
            {
                if (!_isBOM.HasValue)
                    _isBOM = false;
                return _isBOM;
            }
            set
            {
                _isBOM = value;
            }
        }

        private Int64? _warehouseSupplimentID;
        public Int64? WarehouseSupplimentID
        {
            get
            {
                return _warehouseSupplimentID;
            }
            set
            {
                _warehouseSupplimentID = value;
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

        private Byte? _status;
        public Byte? Status
        {
            get
            {
                return _status;
            }
            set
            {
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

        private DateTime? _upatedDate;
        public DateTime? UpatedDate
        {
            get
            {
                return _upatedDate;
            }
            set
            {
                _upatedDate = value;
            }
        }


        private Int64? _toWarehouseID;
        public Int64? ToWarehouseID
        {
            get { return _toWarehouseID; }
            set { _toWarehouseID = value; }
        }

        private int? _iSMCounter;
        public int? ISMCounter
        {
            get
            {
                if (!_iSMCounter.HasValue)
                    _iSMCounter = 0;
                return _iSMCounter;

            }
            set { _iSMCounter = value; }
        }

        private string _countryCode;
        public string CountryCode
        {
            get
            {
                return _countryCode;
            }
            set
            {
                if (value != null && value.Length > 3)
                    throw new ArgumentOutOfRangeException("Invalid value for CountryCode", value, value.ToString());
                _countryCode = value;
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


        public string Address
        {
            get
            {
                if (String.IsNullOrEmpty(this.Remarks))
                    return "";
                else
                    return this.Remarks;
            }
            set { }
        }

        private int? _subOrderType;
        public int? SubOrderType
        {
            get { return _subOrderType; }
            set { _subOrderType = value; }
        }

        private short? _orderYear;
        public short? OrderYear
        {
            get { return _orderYear; }
            set { _orderYear = value; }
        }

        private short? _orderWeek;
        public short? OrderWeek
        {
            get { return _orderWeek; }
            set { _orderWeek = value; }
        }

        public string DefaultLookUpText
        {
            get { return this.OrderNo; }
            set { }
        }

        private decimal? _PONo;
        public decimal? PONo
        {
            get { return _PONo; }
            set { _PONo = value; }
        }

        private string _poDocType;
        public string PODocType
        {
            get { return _poDocType; }
            set { _poDocType = value; }
        }
        #endregion

        #region child property collections
        public BLL.WMS.OrderLine.ListOrderLine OrderLines { get; set; }
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactions { get; set; }
        #endregion

        #region parent objects

        private WarehouseSuppliment _warehousesupplimentWarehouseSupplimentID = null;
        public WarehouseSuppliment WarehouseSupplimentByWarehouseSupplimentID
        {
            get
            {
                if (_warehousesupplimentWarehouseSupplimentID == null && this.WarehouseSupplimentID.HasValue)
                    _warehousesupplimentWarehouseSupplimentID = WarehouseSuppliment.GetWarehouseSupplimentByID((Int64)this.WarehouseSupplimentID);
                return _warehousesupplimentWarehouseSupplimentID;
            }
            set { }
        }

        private WarehouseSuppliment _warehousesupplimentToWarehouseSupplimentID = null;
        public WarehouseSuppliment WarehouseSupplimentByToWarehouseSupplimentID
        {
            get
            {
                if (_warehousesupplimentToWarehouseSupplimentID == null && this.ToWarehouseID.HasValue)
                    _warehousesupplimentToWarehouseSupplimentID = WarehouseSuppliment.GetWarehouseSupplimentByID((Int64)this.ToWarehouseID);
                return _warehousesupplimentToWarehouseSupplimentID;
            }
            set { }
        }


        private QI.BLL.Inventory.Supplier _supplierBySupplierID = null;
        [XmlIgnore]
        public QI.BLL.Inventory.Supplier SupplierBySupplierID
        {
            get
            {
                if (_supplierBySupplierID == null && this.CustomerReference != null)
                    _supplierBySupplierID = QI.BLL.Inventory.Supplier.GetSupplierByID(this.CustomerReference);
                return _supplierBySupplierID;
            }
        }

        private OrderHeader _orderheaderParentID = null;
        [XmlIgnore]
        public OrderHeader OrderHeaderByParentID
        {
            get
            {
                if (_orderheaderParentID == null && this.ParentID != null)
                    _orderheaderParentID = OrderHeader.GetOrderHeaderByID((Int64)this.ParentID);
                return _orderheaderParentID;
            }
        }

        private OrderType _ordertypeOrderTypeID = null;
        public OrderType OrderTypeByOrderTypeID
        {
            get
            {
                if (_ordertypeOrderTypeID == null && this.OrderTypeID != null)
                    _ordertypeOrderTypeID = OrderType.GetOrderTypeByID((int)this.OrderTypeID);
                return _ordertypeOrderTypeID;
            }
            set { }
        }

        private OrderType _ordertypeSubOrderTypeID = null;
        public OrderType OrderTypeBySubOrderTypeID
        {
            get
            {
                if (_ordertypeSubOrderTypeID == null && this.SubOrderType != null)
                    _ordertypeSubOrderTypeID = OrderType.GetOrderTypeByID((int)this.SubOrderType);
                return _ordertypeSubOrderTypeID;
            }
            set { }
        }

        private User _userUpdatedBy = null;
        [XmlIgnore]
        public User UserByUpdatedBy
        {
            get
            {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
        }

        private BLL.Inventory.Courier _courierCourierID = null;
        [XmlIgnore]
        public BLL.Inventory.Courier CourierByCourierID
        {
            get
            {
                if (_courierCourierID == null && this.CourierID != null)
                    _courierCourierID = BLL.Inventory.Courier.GetCourierByID((string)this.CourierID);
                return _courierCourierID;
            }
        }

        private OrderHeader _orderheaderOrderHeaderID = null;
        [XmlIgnore]
        public OrderHeader OrderHeaderByOrderHeaderID
        {
            get
            {
                if (_orderheaderOrderHeaderID == null)
                    _orderheaderOrderHeaderID = OrderHeader.GetOrderHeaderByID((Int64)this.OrderHeaderID);
                return _orderheaderOrderHeaderID;
            }
        }

        private OrderStatus _orderstatusStatus = null;
        public OrderStatus OrderStatusByStatus
        {
            get
            {
                if (_orderstatusStatus == null && this.Status != null)
                    _orderstatusStatus = OrderStatus.GetOrderStatusByID((Byte)this.Status);
                return _orderstatusStatus;
            }
            set
            {
            }
        }

        private BLL.WMS.OrderHeader.ListOrderHeader _orderheadersParentID = null;
        [XmlIgnore]
        public BLL.WMS.OrderHeader.ListOrderHeader OrderHeadersByParentID
        {
            get
            {
                if (_orderheadersParentID == null && this.ParentID != null)
                    _orderheadersParentID = BLL.WMS.OrderHeader.GetOrderHeadersParentID((Int64)this.ParentID);
                return _orderheadersParentID;
            }
        }

        private BLL.WMS.OrderHeader.ListOrderHeader _orderheadersOrderHeaderID = null;
        [XmlIgnore]
        public BLL.WMS.OrderHeader.ListOrderHeader OrderHeadersByOrderHeaderID
        {
            get
            {
                if (_orderheadersOrderHeaderID == null)
                    _orderheadersOrderHeaderID = BLL.WMS.OrderHeader.GetOrderHeadersOrderHeaderID((Int64)this.OrderHeaderID);
                return _orderheadersOrderHeaderID;
            }
        }


        private BLL.Inventory.ValidCountry _validcountryCountryCode = null;
        [XmlIgnore]
        public BLL.Inventory.ValidCountry ValidCountryByCountryCode
        {
            get
            {
                if (_validcountryCountryCode == null && this.CountryCode != null)
                    _validcountryCountryCode = BLL.Inventory.ValidCountry.GetValidCountryByID((string)this.CountryCode);
                return _validcountryCountryCode;
            }
        }

        #endregion

        #region child collections
        private bool _isOrderLinesRender = true;
        [XmlIgnore]
        public bool IsOrderLinesRendered
        {
            get
            {
                return _isOrderLinesRender;
            }
            set
            {
                _isOrderLinesRender = value;
            }
        }

        private BLL.WMS.OrderLine.ListOrderLine _orderlinesOrderHeaderID = null;
        public BLL.WMS.OrderLine.ListOrderLine OrderLinesByOrderHeaderID
        {
            get
            {
                if (_orderlinesOrderHeaderID == null)
                    _orderlinesOrderHeaderID = BLL.WMS.OrderLine.GetOrderLinesOrderHeaderID(this.OrderHeaderID);

                if (IsOrderLinesRendered)
                {
                    OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

                    foreach (OrderLine order in _orderlinesOrderHeaderID)
                    {
                        OrderLine ordr = order.Clone();
                        ordr.IsOrderHeaderRendered = false;
                        orderlines.Add(ordr);
                    }

                    return orderlines;
                }
                else
                    return new OrderLine.ListOrderLine();

                return _orderlinesOrderHeaderID;
            }
            set { }
        }

        private BLL.WMS.ProductTransaction.ListProductTransaction _producttransactionsOrderHeaderID = null;
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactionsByOrderHeaderID
        {
            get
            {
                if (_producttransactionsOrderHeaderID == null)
                    _producttransactionsOrderHeaderID = BLL.WMS.ProductTransaction.GetProductTransactionsOrderHeaderID(this.OrderHeaderID);
                return _producttransactionsOrderHeaderID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeaders()
        {
            return OrderHeader.GetOrderHeaders("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeaders(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_OrderHeader = null;
            string key = "WMS_OrderHeader_GetOrderHeader_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeaders(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
            BaseWMS.CacheData(key, list_OrderHeader);
            //}
            return list_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersCount()
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeader_GetOrderHeadersCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersCount();
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }


        /// <summary>
        /// Returns SuborderTypeID of OrderHeader
        /// </summary>
        public static int GetOrderHeadersSubOrderType(long OrderHeaderID)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeader_GetOrderHeadersSubOrderType";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersSubOrderType(OrderHeaderID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }


        #region many to many methods
        #endregion

        #region parent methods


        /// <summary>
        ///  Returns a collection with all OrderHeader by CountryCode
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersCountryCode(string countryCode)
        {
            return OrderHeader.GetOrderHeadersCountryCode(countryCode, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersCountryCode(string countryCode, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersCountryCodeCountryCode_" + countryCode.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersCountryCode(countryCode, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersCountryCodeCount(string countryCode)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeaderGetOrderHeadersCountryCodeCountryCode_" + countryCode.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersCountryCodeCount(countryCode);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by WarehouseSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeaders4Putaway(Int64 WarehouseSupplimentID)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeaders4Putaway_" + WarehouseSupplimentID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeaders4Putaway(WarehouseSupplimentID));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }


        /// <summary>
        ///  Returns a collection with all OrderHeader by WarehouseSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersWarehouseSupplimentID(Int64 warehouseSupplID)
        {
            return OrderHeader.GetOrderHeadersWarehouseSupplimentID(warehouseSupplID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersWarehouseSupplimentID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersWarehouseSupplimentIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersWarehouseSupplimentID(warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersWarehouseSupplimentIDCount(Int64 warehouseSupplID)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeaderGetOrderHeadersWarehouseSupplimentIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersWarehouseSupplimentIDCount(warehouseSupplID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }


        /// <summary>
        ///  Returns a collection with all OrderHeader by ParentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersParentID(Int64 orderHeaderID)
        {
            return OrderHeader.GetOrderHeadersParentID(orderHeaderID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersParentID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersParentIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersParentID(orderHeaderID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersParentIDCount(Int64 orderHeaderID)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeaderGetOrderHeadersParentIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersParentIDCount(orderHeaderID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by OrderTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersOrderTypeID(int orderTypeID)
        {
            return OrderHeader.GetOrderHeadersOrderTypeID(orderTypeID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersOrderTypeID(int orderTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersOrderTypeIDOrderTypeID_" + orderTypeID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersOrderTypeID(orderTypeID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersOrderTypeIDCount(int orderTypeID)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeaderGetOrderHeadersOrderTypeIDOrderTypeID_" + orderTypeID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersOrderTypeIDCount(orderTypeID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }


        /// <summary>
        ///  Returns a collection with all OrderHeader by OrderTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersSubOrderTypeID(int subOrderTypeID)
        {
            return OrderHeader.GetOrderHeadersSubOrderTypeID(subOrderTypeID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersSubOrderTypeID(int subOrderTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetSubOrderHeadersSubOrderTypeIDSubOrderTypeID_" + subOrderTypeID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersSubOrderType(subOrderTypeID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersSubOrderTypeIDCount(int subOrderTypeID)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeaderGetOrderHeadersSubOrderTypeIDSubOrderTypeID_" + subOrderTypeID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersSubOrderTypeCount(subOrderTypeID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersUpdatedBy(int userID)
        {
            return OrderHeader.GetOrderHeadersUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersUpdatedByCount(int userID)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeaderGetOrderHeadersUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersUpdatedByCount(userID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by CourierID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersCourierID(string iD)
        {
            return OrderHeader.GetOrderHeadersCourierID(iD, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersCourierID(string iD, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersCourierIDID_" + iD.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersCourierID(iD, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersCourierIDCount(string iD)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeaderGetOrderHeadersCourierIDID_" + iD.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersCourierIDCount(iD);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by OrderHeaderID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersOrderHeaderID(Int64 orderHeaderID)
        {
            return OrderHeader.GetOrderHeadersOrderHeaderID(orderHeaderID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersOrderHeaderID(orderHeaderID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersOrderHeaderIDCount(Int64 orderHeaderID)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeaderGetOrderHeadersOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersOrderHeaderIDCount(orderHeaderID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by Status
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersStatus(Byte statusID)
        {
            return OrderHeader.GetOrderHeadersStatus(statusID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersStatus(Byte statusID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersStatusStatusID_" + statusID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersStatus(statusID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersStatusCount(Byte statusID)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeaderGetOrderHeadersStatusStatusID_" + statusID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersStatusCount(statusID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }
        #endregion

        #region index methods
        #endregion


        /// <summary>
        /// Returns an object of OrderHeader filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static OrderHeader GetOrderHeaderByID(Int64 orderHeaderID)
        {
            OrderHeader wMS_OrderHeaderByID = null;
            string key = "WMS_OrderHeader_GetOrderHeaderByID_" + orderHeaderID.ToString();

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    wMS_OrderHeaderByID = (OrderHeader)data;
            //}
            //else
            //{
            wMS_OrderHeaderByID = OrderHeader.GetOrderHeaderFromOrderHeaderDetails(SiteProvider.WMS.GetOrderHeaderByID(orderHeaderID));
            BaseWMS.CacheData(key, wMS_OrderHeaderByID);
            //}
            return wMS_OrderHeaderByID;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Int64 GetNewPONo()
        {
            Int64 NewPONo = 0;

            NewPONo = SiteProvider.WMS.GetNewPONo();

            return NewPONo;
        }
        /// <summary>
        /// Insert a OrderHeader and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertOrderHeader(OrderHeader orderheader)
        {
            int orderheaderid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master OrderHeader
            /* 
               we plug the orderheaderid variable into 
               any child instance where OrderHeaderID is required
            */
            //try
            //{
            TransManager.BeginTransaction();

            try
            {
                orderheaderid = SiteProvider.WMS.InsertOrderHeader(new OrderHeaderDetails(
                            0,
                            orderheader.OrderNo,
                            orderheader.QNDBOrderNo,
                            orderheader.OrderDate,
                            orderheader.ShipmentDate,
                            orderheader.OrderTypeID,
                            orderheader.CourierID,
                            orderheader.CustomerReference,
                            orderheader.DocumentReference,
                            orderheader.ExternalReference,
                            orderheader.ForwardOrderRef,
                            orderheader.IsBOM,
                            orderheader.WarehouseSupplimentID,
                            orderheader.ParentID,
                            orderheader.Status,
                            orderheader.UpdatedBy,
                            orderheader.UpatedDate,
                            orderheader.ToWarehouseID,
                            orderheader.ISMCounter,
                            orderheader.CountryCode,
                            orderheader.Remarks,
                            orderheader.SubOrderType,
                            orderheader.OrderYear,
                            orderheader.OrderWeek,
                            orderheader.PONo,
                            orderheader.PODocType));

                if (orderheader.OrderLines != null)
                {
                    // insert the child OrderLine
                    foreach (BLL.WMS.OrderLine item in orderheader.OrderLines)
                    {
                        OrderLineDetails orderline = new OrderLineDetails(
                            item.OrderLineID,
                            orderheaderid,
                            item.ProductSupplimentID,
                            item.SubProductSupplimentID,
                            item.Quantity,
                            item.SubQuantity,
                            item.PutAwayQuantity,
                            item.SUOM,
                            item.BatchNo,
                            item.LineInfo,
                            item.Status,
                            item.UpdatedBy,
                            item.UpdatedDate,
                            item.ParentID,
                            item.Remarks,
                            item.ShipNo,
                            item.QCQty,
                            item.LotNo,
                            item.Description,
                            item.LMID,
                            item.LMID1, item.PONo, item.ItemNoOfPO, item.IsDelete, item.ItemCat, item.AccCategory, item.StorageLoc, item.SerialNum, item.IsChgProd, item.IsCusKit);
                        SiteProvider.WMS.InsertOrderLine(orderline);
                    }
                }

                if (orderheader.ProductTransactions != null)
                {
                    // insert the child ProductTransaction
                    foreach (BLL.WMS.ProductTransaction item in orderheader.ProductTransactions)
                    {
                        ProductTransactionDetails producttransaction = new ProductTransactionDetails(
                            item.TransactionID,
                            item.LMID,
                            item.Quantity,
                            item.TransactionDate,
                            item.FromLocation,
                            item.ToLocation,
                            item.TransTypeID,
                            orderheaderid,
                            item.WarehouseSupplimentID,
                            item.UpdatedBy,
                            item.UpdatedDate,
                            item.TransactionNo);
                        SiteProvider.WMS.InsertProductTransaction(producttransaction);
                    }


                }
                if (orderheader.OrderLines != null)
                    if (orderheader.OrderLines.Count > 0)
                        BizObject.PurgeCacheItems("WMS_OrderLine");
                if (orderheader.ProductTransactions != null)
                    if (orderheader.ProductTransactions.Count > 0)
                        BizObject.PurgeCacheItems("WMS_ProductTransaction");

                if (BaseWMS.Settings.EnableChangelog)
                {
                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                        Convert.ToInt32(Modules.New_Shipments),
                        orderheader.UpdatedBy, orderheader.OrderTypeID.HasValue ? ((QI.OrderType)(int)orderheader.OrderTypeID).ToString() : "", Actions.Add.ToString(),
                        String.Format("Order No# {0} has been created.", orderheader.OrderNo));
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            TransManager.CommitTransaction();

            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");

            //}
            //catch
            //{
            //    TransManager.RoleBackTransaction();
            //}
            ///////    scope.Complete();
            ///////}
            return orderheaderid;
        }

        /// <summary>
        /// Insert a OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertOrderHeader(string orderNo, string qNDBOrderNo, DateTime? orderDate, DateTime? shipmentDate, int? orderTypeID, string courierID, string customerReference, string documentReference, string externalReference, string forwardOrderRef, bool? isBOM, Int64? warehouseSupplimentID, Int64? parentID, Byte? status, int? updatedBy, DateTime? upatedDate, Int64? toWarehouseID, int? iSMCounter, string countryCode, string remarks, int? subOrderType, short? orderYear, short? orderWeek, decimal? PONo, string PODocType)
        {
            int ret = SiteProvider.WMS.InsertOrderHeader(new OrderHeaderDetails(
                0,
                orderNo,
                qNDBOrderNo,
                orderDate,
                shipmentDate,
                orderTypeID,
                courierID,
                customerReference,
                documentReference,
                externalReference,
                forwardOrderRef,
                isBOM,
                warehouseSupplimentID,
                parentID,
                status,
                updatedBy,
                upatedDate,
                toWarehouseID,
                iSMCounter,
                countryCode,
                remarks,
                subOrderType,
                orderYear,
                orderWeek,
                PONo,
                PODocType));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.New_Shipments),
                    updatedBy, orderTypeID.HasValue ? ((QI.OrderType)(int)orderTypeID).ToString() : "", Actions.Add.ToString(),
                    String.Format("Order No# {0} has been created.", orderNo));
            }

            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;

        }

        /// <summary>
        /// Update a OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateOrderHeader(Int64 orderHeaderID, string orderNo, string qNDBOrderNo, DateTime? orderDate, DateTime? shipmentDate, int? orderTypeID, string courierID, string customerReference, string documentReference, string externalReference, string forwardOrderRef, bool? isBOM, Int64? warehouseSupplimentID, Int64? parentID, Byte? status, int? updatedBy, DateTime? upatedDate, Int64? toWarehouseID, int? iSMCounter, string countryCode, string remarks, int? subOrderType, short? orderYear, short? orderWeek, decimal? PONo, string PODocType)
        {
            return OrderHeader.UpdateOrderHeader(new OrderHeader(
                orderHeaderID,
                orderNo,
                qNDBOrderNo,
                orderDate,
                shipmentDate,
                orderTypeID,
                courierID,
                customerReference,
                documentReference,
                externalReference,
                forwardOrderRef,
                isBOM,
                warehouseSupplimentID,
                parentID,
                status,
                updatedBy,
                upatedDate,
                toWarehouseID,
                iSMCounter,
                countryCode,
                remarks,
                subOrderType,
                orderYear,
                orderWeek,
                PONo,
                PODocType));
        }

        /// <summary>
        /// Update a OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderHeader(OrderHeader wMS_OrderHeader)
        {
            bool ret = SiteProvider.WMS.UpdateOrderHeader(new OrderHeaderDetails(
                wMS_OrderHeader.OrderHeaderID,
                wMS_OrderHeader.OrderNo,
                wMS_OrderHeader.QNDBOrderNo,
                wMS_OrderHeader.OrderDate,
                wMS_OrderHeader.ShipmentDate,
                wMS_OrderHeader.OrderTypeID,
                wMS_OrderHeader.CourierID,
                wMS_OrderHeader.CustomerReference,
                wMS_OrderHeader.DocumentReference,
                wMS_OrderHeader.ExternalReference,
                wMS_OrderHeader.ForwardOrderRef,
                wMS_OrderHeader.IsBOM,
                wMS_OrderHeader.WarehouseSupplimentID,
                wMS_OrderHeader.ParentID,
                wMS_OrderHeader.Status,
                wMS_OrderHeader.UpdatedBy,
                wMS_OrderHeader.UpatedDate,
                wMS_OrderHeader.ToWarehouseID,
                wMS_OrderHeader.ISMCounter,
                wMS_OrderHeader.CountryCode,
                wMS_OrderHeader.Remarks,
                wMS_OrderHeader.SubOrderType,
                wMS_OrderHeader.OrderYear,
                wMS_OrderHeader.OrderWeek,
                wMS_OrderHeader.PONo,
                wMS_OrderHeader.PODocType));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.New_Shipments),
                    wMS_OrderHeader.UpdatedBy, wMS_OrderHeader.OrderTypeID.HasValue ? ((QI.OrderType)(int)wMS_OrderHeader.OrderTypeID).ToString() : "", Actions.Update.ToString(),
                    String.Format("Order No# {0} has been updated.", wMS_OrderHeader.OrderNo));
            }


            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;
        }


        /// <summary>
        /// Delete a OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteOrderHeader(Int64 orderHeaderID)
        {
            bool ret = SiteProvider.WMS.DeleteOrderHeader(orderHeaderID);

            BizObject.PurgeCacheItems("WMS_Inventory");
            BizObject.PurgeCacheItems("WMS_Space_stats");
            BizObject.PurgeCacheItems("WMS_ProductTransaction");
            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;
        }

        /// <summary>
        /// Returns a OrderHeader object filled with the data taken from the input OrderHeaderDetails
        /// </summary>
        private static OrderHeader GetOrderHeaderFromOrderHeaderDetails(OrderHeaderDetails wMS_OrderHeader)
        {
            return wMS_OrderHeader != null ? new OrderHeader(
                wMS_OrderHeader.OrderHeaderID,
                wMS_OrderHeader.OrderNo,
                wMS_OrderHeader.QNDBOrderNo,
                wMS_OrderHeader.OrderDate,
                wMS_OrderHeader.ShipmentDate,
                wMS_OrderHeader.OrderTypeID,
                wMS_OrderHeader.CourierID,
                wMS_OrderHeader.CustomerReference,
                wMS_OrderHeader.DocumentReference,
                wMS_OrderHeader.ExternalReference,
                wMS_OrderHeader.ForwardOrderRef,
                wMS_OrderHeader.IsBOM,
                wMS_OrderHeader.WarehouseSupplimentID,
                wMS_OrderHeader.ParentID,
                wMS_OrderHeader.Status,
                wMS_OrderHeader.UpdatedBy,
                wMS_OrderHeader.UpatedDate,
                wMS_OrderHeader.ToWarehouseID,
                wMS_OrderHeader.ISMCounter,
                wMS_OrderHeader.CountryCode,
                wMS_OrderHeader.Remarks,
                wMS_OrderHeader.SubOrderType,
                wMS_OrderHeader.OrderYear,
                wMS_OrderHeader.OrderWeek,
                wMS_OrderHeader.PONo,
                wMS_OrderHeader.PODocType) : null;
        }

        /// <summary>
        /// Returns a list of OrderHeader objects filled with the data taken from the input list of OrderHeaderDetails
        /// </summary>
        internal static ListOrderHeader GetOrderHeaderListFromOrderHeaderDetailsList(OrderHeaderDetails.ListOrderHeaderDetails recordset)
        {
            ListOrderHeader list_wMS_OrderHeader = new ListOrderHeader();
            recordset.ForEach(delegate(OrderHeaderDetails record)
            {
                list_wMS_OrderHeader.Add(OrderHeader.GetOrderHeaderFromOrderHeaderDetails(record));
            });
            return list_wMS_OrderHeader;
        }
        #endregion
    }
}