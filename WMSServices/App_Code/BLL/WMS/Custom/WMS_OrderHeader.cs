//--------------------------------------------------------------------------------
// <Customization> 
//     Created: Tuesday October 21, 2008  
//
//     This file can be used to save custom user code and 
//     won't be over-written in subsequent runs if renamed 
//     from SqlInventoryProvider.txt 
//
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//
// </Customization>  
//--------------------------------------------------------------------------------
using System;
using System.Collections;
using System.Collections.Generic;
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;
using System.Data.SqlClient;

namespace QI.BLL.WMS
{
    public partial class OrderHeader : BaseWMS
    {
        #region ListOrderHeader custom collection extensions
        public partial class ListOrderHeader : List<OrderHeader>
        {
            // your user cutom code for ListOrderHeader goes here
        }
        #endregion

        #region user content at OrderHeader level
        // this would probably contain collection and parent objects plus static methods and any
        // other custom business logic
        #endregion

        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeaders(string qNDBOrderNo)
        {
            return OrderHeader.GetOrderHeaders(qNDBOrderNo, "", 0, BizObject.MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeaders(string qNDBOrderNo, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_OrderHeader = null;
            string key = "WMS_OrderHeader_GetOrderHeader_" + qNDBOrderNo.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeaders(qNDBOrderNo, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_OrderHeader);
            }
            return list_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersCount(string qNDBOrderNo)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeader_GetOrderHeadersCount_" + qNDBOrderNo.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersCount(qNDBOrderNo);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }


        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetWMSShipmentCount(DateTime ShipmentFrom, DateTime ShipmentTo, Int64? WarehouseID)
        {
            int OrderHeaderCount = 0;
            string key = "WMS_OrderHeader_GetWMSShipmentCount_" + ShipmentFrom.ToShortDateString() + "_" + ShipmentTo.ToShortDateString() + "_" + WarehouseID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetWMSShipmentCount(ShipmentFrom, ShipmentTo, WarehouseID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }

        /// <summary>
        /// Returns the comma seperated list of ship no of a combo product.
        /// </summary>
        public static string GetComboShipNoList(decimal ShipNo, Int64 warehouseSupplimentID)
        {
            string shiplist = "";
            string key = "WMS_OrderHeader_GetComboShipNoList_" + ShipNo.ToString() + "_" + warehouseSupplimentID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                shiplist = (string)data;
            }
            else
            {
                shiplist = SiteProvider.WMS.GetComboShipNoList(ShipNo, warehouseSupplimentID);
                BaseWMS.CacheData(key, shiplist);
            }
            return shiplist;
        }


        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeaders(string qNDBOrderNo, long? warehouseSupplimentID)
        {
            return OrderHeader.GetOrderHeaders(qNDBOrderNo, warehouseSupplimentID, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeaders(string qNDBOrderNo, long? warehouseSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_OrderHeader = null;
            string key = "";
            if (warehouseSupplimentID.HasValue)
                key = "WMS_OrderHeader_GetOrderHeader_" + qNDBOrderNo.ToString() + "_" + Convert.ToInt64(warehouseSupplimentID).ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            else
                key = "WMS_OrderHeader_GetOrderHeader_" + qNDBOrderNo.ToString() + "_Main_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeaders(qNDBOrderNo, warehouseSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_OrderHeader);
            }
            return list_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersCount(string qNDBOrderNo, long? warehouseSupplimentID)
        {
            int OrderHeaderCount = 0;
            string key = "";
            if (warehouseSupplimentID.HasValue)
                key = "WMS_OrderHeader_GetOrderHeadersCount_" + qNDBOrderNo.ToString();
            else
                key = "WMS_OrderHeader_GetOrderHeadersCount_" + qNDBOrderNo.ToString() + "_Main";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersCount(qNDBOrderNo, warehouseSupplimentID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }

        /// <summary>
        ///  Returns the list of the Orders which are waiting above the 24 hrs after changed tro specified status, ExternalReference has used for ShipNo.
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersByWaitingTimeAbove24Hrs(long warehouseSupplimentID, byte statusID, DateTime cutOffDate)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersByWaitingTimeAbove24Hrs_" + warehouseSupplimentID.ToString() + "_" + statusID.ToString() + "_" + cutOffDate.ToString("yyyyMMdd");


            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersByWaitingTime(warehouseSupplimentID, statusID, cutOffDate));
                // BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader (Use this function maily for Reports or Search)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeaders(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef)
        {
            return GetOrderHeaders(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, null, null);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader (Use this function maily for Reports or Search)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeaders(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersWarehouseStatusOrderType_" + warehouseSupplimentID.ToString() + "_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + QNDBOrderNo + "_" + OrderNo + fromDate.ToString() + "_" + toDate.ToString() + "_" + CustomerReference + "_" + ExternalReference + "_" + DocumentReference + "_" + ForwardOrderRef + "_" + BatchNo + "_" + LotNo;


            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeaders(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            BaseWMS.CacheData(key, list_WMS_OrderHeader);
            //}
            return list_WMS_OrderHeader;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersPO(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersPOWarehouseStatusOrderType_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + QNDBOrderNo + "_" + OrderNo + fromDate.ToString() + "_" + toDate.ToString() + "_" + CustomerReference + "_" + ExternalReference + "_" + DocumentReference + "_" + ForwardOrderRef + "_" + BatchNo + "_" + LotNo;


            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersPO(statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            BaseWMS.CacheData(key, list_WMS_OrderHeader);
            //}
            return list_WMS_OrderHeader;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeaders1(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeaders1WarehouseStatusOrderType_" + warehouseSupplimentID.ToString() + "_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + QNDBOrderNo + "_" + OrderNo + fromDate.ToString() + "_" + toDate.ToString() + "_" + CustomerReference + "_" + ExternalReference + "_" + DocumentReference + "_" + ForwardOrderRef + "_" + BatchNo + "_" + LotNo;


            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeaders1(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            BaseWMS.CacheData(key, list_WMS_OrderHeader);
            //}
            return list_WMS_OrderHeader;
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOutStandingSubContractOrderHeaders4Reports(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_GetOutStandingSubContractOrderHeaders4Reports_" + warehouseSupplimentID.ToString() + "_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + QNDBOrderNo + "_" + OrderNo + fromDate.ToString() + "_" + toDate.ToString() + "_" + CustomerReference + "_" + ExternalReference + "_" + DocumentReference + "_" + ForwardOrderRef + "_" + BatchNo + "_" + LotNo;


            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOutStandingSubContractOrderHeaders4Reports(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            BaseWMS.CacheData(key, list_WMS_OrderHeader);
            //}
            return list_WMS_OrderHeader;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersSubContract4Reports(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_GetOrderHeadersSubContract4Reports_" + warehouseSupplimentID.ToString() + "_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + QNDBOrderNo + "_" + OrderNo + fromDate.ToString() + "_" + toDate.ToString() + "_" + CustomerReference + "_" + ExternalReference + "_" + DocumentReference + "_" + ForwardOrderRef + "_" + BatchNo + "_" + LotNo;


            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersSubContract4Reports(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            BaseWMS.CacheData(key, list_WMS_OrderHeader);
            //}
            return list_WMS_OrderHeader;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOutStandingPOSubContractOrderHeaders4Reports(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_GetOutStandingPOSubContractOrderHeaders4Reports_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + QNDBOrderNo + "_" + OrderNo + fromDate.ToString() + "_" + toDate.ToString() + "_" + CustomerReference + "_" + ExternalReference + "_" + DocumentReference + "_" + ForwardOrderRef + "_" + BatchNo + "_" + LotNo;


            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOutStandingPOSubContractOrderHeaders4Reports(statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            BaseWMS.CacheData(key, list_WMS_OrderHeader);
            //}
            return list_WMS_OrderHeader;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersPOSubContract4Reports(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_GetOrderHeadersPOSubContract4Reports_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + QNDBOrderNo + "_" + OrderNo + fromDate.ToString() + "_" + toDate.ToString() + "_" + CustomerReference + "_" + ExternalReference + "_" + DocumentReference + "_" + ForwardOrderRef + "_" + BatchNo + "_" + LotNo;


            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersPOSubContract4Reports(statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            BaseWMS.CacheData(key, list_WMS_OrderHeader);
            //}
            return list_WMS_OrderHeader;
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOutStandingOrderHeaders4Reports(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_GetOutStandingOrderHeaders4Reports_" + warehouseSupplimentID.ToString() + "_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + QNDBOrderNo + "_" + OrderNo + fromDate.ToString() + "_" + toDate.ToString() + "_" + CustomerReference + "_" + ExternalReference + "_" + DocumentReference + "_" + ForwardOrderRef + "_" + BatchNo + "_" + LotNo;


            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOutStandingOrderHeaders4Reports(warehouseSupplimentID, statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            BaseWMS.CacheData(key, list_WMS_OrderHeader);
            //}
            return list_WMS_OrderHeader;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOutStandingOrderHeadersPO4Reports(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_GetOutStandingOrderHeadersPO4Reports_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + QNDBOrderNo + "_" + OrderNo + fromDate.ToString() + "_" + toDate.ToString() + "_" + CustomerReference + "_" + ExternalReference + "_" + DocumentReference + "_" + ForwardOrderRef + "_" + BatchNo + "_" + LotNo;


            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_OrderHeader = (ListOrderHeader)data;
            //}
            //else
            //{
            list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOutStandingOrderHeadersPO4Reports(statusID, orderTypeID, subOrderTypeID, fromDate, toDate, QNDBOrderNo, OrderNo, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, BatchNo, LotNo));
            BaseWMS.CacheData(key, list_WMS_OrderHeader);
            //}
            return list_WMS_OrderHeader;
        }


        /// <summary>
        ///  Returns a collection with all OrderHeader by Status And Warehouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersStatus(Byte statusID, long? warehouseSupplimentID)
        {
            return OrderHeader.GetOrderHeadersStatus(statusID, warehouseSupplimentID, null, null, "", 0, BizObject.MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all OrderHeader by Status, Warehouse and Ordertype
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersStatus(Byte statusID, long? warehouseSupplimentID, int? orderTypeID)
        {
            return OrderHeader.GetOrderHeadersStatus(statusID, warehouseSupplimentID, orderTypeID, null, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        ///  Returns a collection with all OrderHeader by Status, Warehouse, OrderType and SubOrdertype
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersStatus(Byte statusID, long? warehouseSupplimentID, int? orderTypeID, int? subOrderTypeID)
        {
            return OrderHeader.GetOrderHeadersStatus(statusID, warehouseSupplimentID, orderTypeID, subOrderTypeID, "", 0, BizObject.MAXROWS);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersStatus(Byte statusID, long? warehouseSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return OrderHeader.GetOrderHeadersStatus(statusID, warehouseSupplimentID, null, null, sortExpression, startRowIndex, maximumRows);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderHeader GetOrderHeadersStatus(Byte statusID, long? warehouseSupplimentID, int? orderTypeID, int? subOrderTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "WMS_OrderHeaderGetOrderHeadersStatusStatusID_" + warehouseSupplimentID.ToString() + "_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();


            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersStatus(statusID, warehouseSupplimentID, orderTypeID, subOrderTypeID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        public static int GetOrderHeadersStatusCount(Byte statusID, long? warehouseSupplimentID, int? orderTypeID, int? subOrderTypeID)
        {
            int OrderHeaderCount = 0;
            string key = "";

            key = "WMS_OrderHeaderGetOrderHeadersStatusStatusID_" + warehouseSupplimentID.ToString() + "_" + orderTypeID.ToString() + subOrderTypeID.ToString() + "_" + statusID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersStatusCount(statusID, warehouseSupplimentID, orderTypeID, subOrderTypeID);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderHeader GetOrderHeadersByOrderlineStatus(string Status, long warehouseSupplimentID, int orderTypeID)
        {
            ListOrderHeader list_WMS_OrderHeader = null;

            string key = "";
            key = "WMS_OrderHeaderGetOrderHeadersByOrderlineStatus_" + warehouseSupplimentID.ToString() + "_" + orderTypeID.ToString() + "_" + Status;


            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderHeader = (ListOrderHeader)data;
            }
            else
            {
                list_WMS_OrderHeader = OrderHeader.GetOrderHeaderListFromOrderHeaderDetailsList(SiteProvider.WMS.GetOrderHeadersByOrderlineStatus(Status, warehouseSupplimentID, orderTypeID));
                BaseWMS.CacheData(key, list_WMS_OrderHeader);
            }
            return list_WMS_OrderHeader;
        }

        /// <summary>
        ///  It returns 1 if all orderline records reache the specified status
        /// </summary>
        public static int GetOrderHeadersByOrderlineStatusCount(Int64 OrderHeaderID, string OrderlineStatus)
        {
            int OrderHeaderCount = 0;
            string key = "";
            key = "WMS_OrderLineGetOrderHeadersByOrderlineStatus_" + OrderHeaderID.ToString() + "_" + OrderlineStatus + "_Count";


            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderHeaderCount = (int)data;
            }
            else
            {
                OrderHeaderCount = SiteProvider.WMS.GetOrderHeadersByOrderlineStatusCount(OrderHeaderID, OrderlineStatus);
                BaseWMS.CacheData(key, OrderHeaderCount);
            }
            return OrderHeaderCount;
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
            bool isCompleted = false;
            string key = "WMS_OrderLineIsOrderCompletedOrderHeaderID_" + orderHeaderID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                isCompleted = (bool)data;
            }
            else
            {
                isCompleted = SiteProvider.WMS.IsOrderCompleted(orderHeaderID);
                BaseWMS.CacheData(key, isCompleted);
            }
            return isCompleted;
        }

        /// <summary>
        /// Returns True if All Items of the Order are putaway.
        /// </summary>
        public static bool IsPutawayCompleted(Int64 orderHeaderID)
        {
            bool isCompleted = false;
            string key = "WMS_OrderLineIsPutawayCompletedOrderHeaderID_" + orderHeaderID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                isCompleted = (bool)data;
            }
            else
            {
                isCompleted = SiteProvider.WMS.IsPutAwayCompleted(orderHeaderID);
                BaseWMS.CacheData(key, isCompleted);
            }
            return isCompleted;
        }

        /// <summary>
        /// Update a OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderHeader(Int64 orderHeaderID, Byte status, int updatedBy, DateTime upatedDate)
        {
            bool ret = SiteProvider.WMS.UpdateOrderHeader(orderHeaderID, status, updatedBy, upatedDate);

            if (ret)
            {
                if (BaseWMS.Settings.EnableChangelog)
                {
                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                        null,
                        updatedBy, "", Actions.Update.ToString(),
                        //String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, status));
                        String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, ((QI.OrderStatus)status).ToString()));
                }
            }

            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;
        }


        /// <summary>
        /// Update a OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderHeader(Int64 orderHeaderID, DateTime? Shipment, Byte status, int updatedBy, DateTime upatedDate)
        {
            bool ret = SiteProvider.WMS.UpdateOrderHeader(orderHeaderID, Shipment, status, updatedBy, upatedDate);

            if (ret)
            {
                if (BaseWMS.Settings.EnableChangelog)
                {
                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                        null,
                        updatedBy, "", Actions.Update.ToString(),
                        //String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, status));
                        String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, ((QI.OrderStatus)status).ToString()));
                }
            }

            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;
        }


        /// <summary>
        /// Update a OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderHeader(Int64 orderHeaderID, Byte status, string CourierID, string AWBillNo, int updatedBy, DateTime upatedDate)
        {
            bool ret = SiteProvider.WMS.UpdateOrderHeader(orderHeaderID, CourierID, AWBillNo, status, updatedBy, upatedDate);

            if (ret)
            {
                if (BaseWMS.Settings.EnableChangelog)
                {
                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                        Convert.ToInt32(Modules.Update_AWB),
                        updatedBy, "", Actions.Update.ToString(),
                        //String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, status));
                        String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, ((QI.OrderStatus)status).ToString()));
                }
            }

            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;
        }


        /// <summary>
        /// Update a OrderHeader with transaction
        /// Update by Steven on 4.27
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderHeader(Int64 orderHeaderID, Byte status, string CourierID, string AWBillNo, int updatedBy, DateTime upatedDate, SqlConnection cn, SqlTransaction tran)
        {
            bool ret = SiteProvider.WMS.UpdateOrderHeader(orderHeaderID, CourierID, AWBillNo, status, updatedBy, upatedDate, cn, tran);

            if (ret)
            {
                if (BaseWMS.Settings.EnableChangelog)
                {
                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                        Convert.ToInt32(Modules.Update_AWB),
                        updatedBy, "", Actions.Update.ToString(),
                        //String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, status));
                        String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, ((QI.OrderStatus)status).ToString()));
                }
            }

            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;
        }


        /// <summary>
        /// Update a OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderHeader(Int64 orderHeaderID, Byte status, string AWBillNo, int updatedBy, DateTime upatedDate)
        {
            bool ret = SiteProvider.WMS.UpdateOrderHeader(orderHeaderID, AWBillNo, status, updatedBy, upatedDate);

            if (ret)
            {
                if (BaseWMS.Settings.EnableChangelog)
                {
                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                        Convert.ToInt32(Modules.Update_AWB),
                        updatedBy, "", Actions.Update.ToString(),
                        //String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, status));
                        String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, ((QI.OrderStatus)status).ToString()));
                }
            }

            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;
        }


        /// <summary>
        /// Updates Forward reference based on ship no
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateAWB(decimal ShipNo, string AWBNo, int updatedBy, DateTime updatedDate)
        {
            bool ret = SiteProvider.WMS.UpdateAWB(ShipNo, AWBNo, updatedBy, updatedDate);

            if (ret)
            {
                if (BaseWMS.Settings.EnableChangelog)
                {
                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                        Convert.ToInt32(Modules.Update_AWB),
                        updatedBy, "", Actions.Update.ToString(),
                        String.Format("Ship No# {0}, Airway bill has been updated.", ShipNo));
                }
            }

            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;
        }

        /// <summary>
        /// Update a OrderHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderHeaderISMCounter(Int64 orderHeaderID)
        {
            bool ret = SiteProvider.WMS.UpdateOrderHeaderISMCounter(orderHeaderID);

            BizObject.PurgeCacheItems("WMS_OrderHeader");
            BizObject.PurgeCacheItems("WMS_OrderLine_GetSOList");
            return ret;
        }






    }
}