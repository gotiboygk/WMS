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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QI.BLL.WMS
{
    public partial class OrderHeader : BaseWMS
    {
        #region ListOrderHeader custom collection
        public partial class ListOrderHeader : List<OrderHeader>
        {
            public ListOrderHeader() { }

        }

        private static ListOrderHeader converter(OrderHeader[] objects)
        {
            ListOrderHeader list = new ListOrderHeader();
            foreach (OrderHeader obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }
        #endregion

        #region constructors
        public OrderHeader()
        {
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
            return newOrderHeader;
        }
        #endregion

        #region  Order Header

        private QI.BLL.Inventory.Supplier _supplierBySupplierID = null;
        [XmlIgnore]
        public QI.BLL.Inventory.Supplier SupplierBySupplierID
        {
            get
            {
                if (this._supplierBySupplierID == null && this.CustomerReference != null)
                    _supplierBySupplierID = QI.BLL.Inventory.Supplier.GetSupplierByID(this.CustomerReference);
                return _supplierBySupplierID;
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

        /// <remarks/>
        /// 
        public QI.BLL.WMS.OrderLine.ListOrderLine OrderLines { get; set; }
        public QI.BLL.WMS.OrderLine.ListOrderLine OrderLinesByOrderHeaderID { get; set; }

        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>  
        public static OrderHeader.ListOrderHeader GetOrderHeaders()
        {
            return GetOrderHeaders("", 0, BizObject.MAXROWS);
        }
        public static OrderHeader.ListOrderHeader GetOrderHeaders(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeaders(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersCount()
        {
            return WMSServiceProxy.GetOrderHeadersCount();
        }


        #region parent methods


        /// <summary>
        ///  Returns a collection with all OrderHeader by CountryCode
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeadersCountryCode(string countryCode, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersCountryCode(countryCode, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersCountryCodeCount(string countryCode)
        {
            return WMSServiceProxy.GetOrderHeadersCountryCodeCount(countryCode);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by WarehouseSupplimentID
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeaders4Putaway(Int64 WarehouseSupplimentID)
        {
            return converter(WMSServiceProxy.GetOrderHeaders4Putaway(WarehouseSupplimentID));
        }


        /// <summary>
        ///  Returns a collection with all OrderHeader by WarehouseSupplimentID
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeadersWarehouseSupplimentID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersWarehouseSupplimentID(warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersWarehouseSupplimentIDCount(Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetOrderHeadersWarehouseSupplimentIDCount(warehouseSupplID);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by ParentID
        /// </summary>        
        public static OrderHeader.ListOrderHeader GetOrderHeadersParentID(Int64 orderHeaderID)
        {
            return GetOrderHeadersParentID(orderHeaderID, "", 0, MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by ParentID
        /// </summary>        
        public static OrderHeader.ListOrderHeader GetOrderHeadersParentID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersParentID(orderHeaderID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersParentIDCount(Int64 orderHeaderID)
        {
            return WMSServiceProxy.GetOrderHeadersParentIDCount(orderHeaderID);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by OrderTypeID
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeadersOrderTypeID(int orderTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersOrderTypeID(orderTypeID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersOrderTypeIDCount(int orderTypeID)
        {
            return WMSServiceProxy.GetOrderHeadersOrderTypeIDCount(orderTypeID);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by OrderTypeID
        /// </summary>        
        public static OrderHeader.ListOrderHeader GetOrderHeadersSubOrderTypeID(int subOrderTypeID)
        {
            return GetOrderHeadersSubOrderTypeID(subOrderTypeID, "", 0, MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by OrderTypeID
        /// </summary>        
        public static OrderHeader.ListOrderHeader GetOrderHeadersSubOrderTypeID(int subOrderTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersSubOrderTypeID(subOrderTypeID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersSubOrderTypeIDCount(int subOrderTypeID)
        {
            return WMSServiceProxy.GetOrderHeadersSubOrderTypeIDCount(subOrderTypeID);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by UpdatedBy
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeadersUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetOrderHeadersUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by CourierID
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeadersCourierID(string iD, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersCourierID(iD, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersCourierIDCount(string iD)
        {
            return WMSServiceProxy.GetOrderHeadersCourierIDCount(iD);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by OrderHeaderID
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeadersOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersOrderHeaderID(orderHeaderID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersOrderHeaderIDCount(Int64 orderHeaderID)
        {
            return WMSServiceProxy.GetOrderHeadersOrderHeaderIDCount(orderHeaderID);
        }


        public static OrderHeader.ListOrderHeader GetOrderHeadersStatus(Byte statusID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersStatus(statusID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersStatusCount(Byte statusID)
        {
            return WMSServiceProxy.GetOrderHeadersStatusCount(statusID);
        }
        #endregion


        /// <summary>
        /// Returns an object of OrderHeader filtered by id
        /// </summary>

        public static OrderHeader GetOrderHeaderByID(Int64 orderHeaderID)
        {
            return WMSServiceProxy.GetOrderHeaderByID(orderHeaderID);
        }
        /// <summary>
        /// Insert a OrderHeader and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>

        public static int InsertOrderHeader(OrderHeader orderheader)
        {
            return WMSServiceProxy.InsertOrderHeaderWithChild(orderheader);
        }


        /// <summary>
        /// Insert a OrderHeader
        /// </summary>        
        public static int InsertOrderHeader(string orderNo, string qNDBOrderNo, DateTime? orderDate, DateTime? shipmentDate, int? orderTypeID, string courierID, string customerReference, string documentReference, string externalReference, string forwardOrderRef, bool? isBOM, Int64? warehouseSupplimentID, Int64? parentID, Byte? status, int? updatedBy, DateTime? upatedDate, Int64? toWarehouseID, int? iSMCounter, string countryCode, string remarks, int? subOrderType, short? orderYear, short? orderWeek, decimal? PONo, string PODocType)
        {
            return WMSServiceProxy.InsertOrderHeader(orderNo, qNDBOrderNo, orderDate, shipmentDate, orderTypeID, courierID, customerReference, documentReference, externalReference, forwardOrderRef, isBOM, warehouseSupplimentID, parentID, status, updatedBy, upatedDate, toWarehouseID, iSMCounter, countryCode, remarks, subOrderType, orderYear, orderWeek, PONo, PODocType);
        }

        public static int InsertOrderHeader(string orderNo, string qNDBOrderNo, DateTime? orderDate, DateTime? shipmentDate, int? orderTypeID, string courierID, string customerReference, string documentReference, string externalReference, string forwardOrderRef, bool? isBOM, Int64? warehouseSupplimentID, Int64? parentID, Byte? status, int? updatedBy, DateTime? upatedDate, Int64? toWarehouseID, int? iSMCounter, string countryCode, string remarks, int? subOrderType, short? orderYear, short? orderWeek)
        {
            return WMSServiceProxy.InsertOrderHeader(orderNo, qNDBOrderNo, orderDate, shipmentDate, orderTypeID, courierID, customerReference, documentReference, externalReference, forwardOrderRef, isBOM, warehouseSupplimentID, parentID, status, updatedBy, upatedDate, toWarehouseID, iSMCounter, countryCode, remarks, subOrderType, orderYear, orderWeek, null, null);
        }

        /// <summary>
        /// Update a OrderHeader
        /// </summary>

        public static bool UpdateOrderHeader(OrderHeader wMS_OrderHeader)
        {
            return WMSServiceProxy.UpdateOrderHeader(wMS_OrderHeader);
        }


        /// <summary>
        /// Delete a OrderHeader
        /// </summary>

        public static bool DeleteOrderHeader(Int64 orderHeaderID)
        {
            return WMSServiceProxy.DeleteOrderHeader(orderHeaderID);
        }

        #region Custom Methods



        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeadersByQNDBNo(string qNDBOrderNo, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersByQNDBNo(qNDBOrderNo, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersByQNDBNoCount(string qNDBOrderNo)
        {
            return WMSServiceProxy.GetOrderHeadersByQNDBNoCount(qNDBOrderNo);
        }


        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetWMSShipmentCount(DateTime ShipmentFrom, DateTime ShipmentTo, Int64? WarehouseID)
        {
            return WMSServiceProxy.GetWMSShipmentCount(ShipmentFrom, ShipmentTo, WarehouseID);
        }

        /// <summary>
        /// Returns the comma seperated list of ship no of a combo product.
        /// </summary>

        public static string GetComboShipNoList(decimal ShipNo, Int64 warehouseSupplimentID)
        {
            return WMSServiceProxy.GetComboShipNoList(ShipNo, warehouseSupplimentID);
        }

        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>
        public static OrderHeader.ListOrderHeader GetOrderHeaders(string qNDBOrderNo, long? warehouseSupplimentID)
        {
            return GetOrderHeaders(qNDBOrderNo, warehouseSupplimentID, "", 0, MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>
        public static OrderHeader.ListOrderHeader GetOrderHeaders(string qNDBOrderNo, long? warehouseSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersQNDBWarehouse(qNDBOrderNo, warehouseSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersCount(string qNDBOrderNo, long? warehouseSupplimentID)
        {
            return WMSServiceProxy.GetOrderHeadersQNDBWarehouseCount(qNDBOrderNo, warehouseSupplimentID);
        }

        /// <summary>
        ///  Returns the list of the Orders which are waiting above the 24 hrs after changed tro specified status, ExternalReference has used for ShipNo.
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeadersByWaitingTimeAbove24Hrs(long warehouseSupplimentID, byte statusID, DateTime cutOffDate)
        {
            return converter(WMSServiceProxy.GetOrderHeadersByWaitingTimeAbove24Hrs(warehouseSupplimentID, statusID, cutOffDate));
        }


        /// <summary>
        ///  Returns a collection with all OrderHeader (Use this function mainly for Reports or Search)
        /// </summary>        
        public static OrderHeader.ListOrderHeader GetOrderHeaders(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef)
        {
            return GetOrderHeaders(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, null, null);
        }

        public static OrderHeader.ListOrderHeader GetOrderHeaders1(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef)
        {
            return GetOrderHeaders1(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, null, null);
        }
        /// <summary>
        ///  Returns a collection with all OrderHeader (Use this function mainly for Reports or Search)
        /// </summary>        
        public static OrderHeader.ListOrderHeader GetOrderHeaders(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            return converter(WMSServiceProxy.GetOrderHeaders4Reports(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
        }

        public static OrderHeader.ListOrderHeader GetOrderHeaders1(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            return converter(WMSServiceProxy.GetOrderHeaders4Reports1(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
        }
        public static OrderHeader.ListOrderHeader GetOrderHeaders(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string NoTran)
        {
            if (NoTran == "NoTran")
                return converter(WMSServiceProxy.GetOutStandingOrderHeaders4Reports(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, null, null));
            else
                return converter(WMSServiceProxy.GetOrderHeaders4Reports(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, null, null));
        }

        public static OrderHeader.ListOrderHeader GetPOOrderHeaders(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string NoTran)
        {
            if (NoTran == "NoTran")
                return converter(WMSServiceProxy.GetOutStandingOrderHeadersPO4Reports(statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, null, null));
            else
                return converter(WMSServiceProxy.GetOrderHeadersPO4Reports(statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, null, null));
        }

        public static OrderHeader.ListOrderHeader GetOrderHeadersSubContract(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo, string NoTran)
        {
            if (NoTran == "NoTran")
                return converter(WMSServiceProxy.GetOutStandingSubContractOrderHeaders4Reports(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            else
                return converter(WMSServiceProxy.GetOrderHeadersSubContract4Reports(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
        }

        public static OrderHeader.ListOrderHeader GetOrderHeadersPOSubContract(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo, string NoTran)
        {
            if (NoTran == "NoTran")
                return converter(WMSServiceProxy.GetOutStandingPOSubContractOrderHeaders4Reports(statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            else
                return converter(WMSServiceProxy.GetOrderHeadersPOSubContract4Reports(statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
        }
        /// <summary>
        ///  Returns a collection with all OrderHeader by Status, Warehouse and Ordertype
        /// </summary>

        public static OrderHeader.ListOrderHeader GetOrderHeadersStatusWarehouseOrderType(Byte statusID, long? warehouseSupplimentID, int? orderTypeID, int? subOrderTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderHeadersStatusWarehouseOrderType(statusID, warehouseSupplimentID, orderTypeID, subOrderTypeID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>

        public static int GetOrderHeadersStatusWarehouseOrderTypeCount(Byte statusID, long? warehouseSupplimentID, int? orderTypeID, int? subOrderTypeID)
        {
            return WMSServiceProxy.GetOrderHeadersStatusWarehouseOrderTypeCount(statusID, warehouseSupplimentID, orderTypeID, subOrderTypeID);
        }


        public static OrderHeader.ListOrderHeader GetOrderHeadersByOrderlineStatus(string Status, long warehouseSupplimentID, int orderTypeID)
        {
            return converter(WMSServiceProxy.GetOrderHeadersByOrderlineStatus(Status, warehouseSupplimentID, orderTypeID));
        }

        /// <summary>
        ///  It returns 1 if all orderline records reache the specified status
        /// </summary>

        public static int GetOrderHeadersByOrderlineStatusCount(Int64 OrderHeaderID, string OrderlineStatus)
        {
            return WMSServiceProxy.GetOrderHeadersByOrderlineStatusCount(OrderHeaderID, OrderlineStatus);
        }

        public static bool IsOrderCompleted(Int64 OrderHeaderID, OrderlineStatus orderlineStatus)
        {
            return GetOrderHeadersByOrderlineStatusCount(OrderHeaderID, orderlineStatus.ToString()) == 1;
        }

        /// <summary>
        /// Returns True if Order Completed, It will be used for Master Po that received from the QNDB
        /// </summary>        
        public static bool IsOrderCompleted(Int64 orderHeaderID)
        {
            return WMSServiceProxy.IsOrderCompleted(orderHeaderID);
        }

        /// <summary>
        /// Returns True if All Items of the Order are putaway.
        /// </summary>

        public static bool IsPutawayCompleted(Int64 orderHeaderID)
        {
            return WMSServiceProxy.IsPutawayCompleted(orderHeaderID);
        }

        /// <summary>
        /// Update a OrderHeader
        /// </summary>

        public static bool UpdateOrderHeader(Int64 orderHeaderID, Byte status, int updatedBy, DateTime upatedDate)
        {
            return WMSServiceProxy.UpdateOrderHeaderStatus(orderHeaderID, status, updatedBy, upatedDate);
        }


        /// <summary>
        /// Update a OrderHeader
        /// </summary>

        public static bool UpdateOrderHeader(Int64 orderHeaderID, DateTime? Shipment, Byte status, int updatedBy, DateTime upatedDate)
        {
            return WMSServiceProxy.UpdateOrderHeaderStatusConfirm(orderHeaderID, Shipment, status, updatedBy, upatedDate);
        }

        /// <summary>
        /// Update a OrderHeader
        /// </summary>

        public static bool UpdateOrderHeader(Int64 orderHeaderID, Byte status, string CourierID, string AWBillNo, int updatedBy, DateTime upatedDate)
        {
            return WMSServiceProxy.UpdateOrderHeaderStatusAWB(orderHeaderID, status, CourierID, AWBillNo, updatedBy, upatedDate);
        }

        /// <summary>
        /// Update a OrderHeader
        /// </summary>

        public static bool UpdateOrderHeader(Int64 orderHeaderID, Byte status, string AWBillNo, int updatedBy, DateTime upatedDate)
        {
            return WMSServiceProxy.UpdateOrderHeaderAWB(orderHeaderID, status, AWBillNo, updatedBy, upatedDate);
        }


        /// <summary>
        /// Updates Forward reference based on ship no
        /// </summary>

        public static bool UpdateAWB(decimal ShipNo, string AWBNo, int updatedBy, DateTime updatedDate)
        {
            return WMSServiceProxy.UpdateAWB(ShipNo, AWBNo, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a OrderHeader
        /// </summary>

        public static bool UpdateOrderHeaderISMCounter(Int64 orderHeaderID)
        {
            return WMSServiceProxy.UpdateOrderHeaderISMCounter(orderHeaderID);
        }

        public static Int64 GetNewPONo()
        {
            return WMSServiceProxy.GetNewPONo();
        }

        #endregion



        #region Test Methods

        /// <summary>
        /// Update a OrderHeader 4 testing
        /// </summary>

        public static bool UpdateOrderHeader4Test(Int64 orderHeaderID, Byte status, string AWBillNo, int updatedBy, DateTime upatedDate)
        {
            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET Status = @Status, ForwardOrderRef =@ForwardOrderRef, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = status;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = upatedDate;
                cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = AWBillNo;

                cn.Open();
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        #endregion
        #endregion
    }
}