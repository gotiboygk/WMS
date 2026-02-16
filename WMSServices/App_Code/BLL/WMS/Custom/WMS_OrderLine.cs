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
using System.Data;
using System.Data.SqlClient;

namespace QI.BLL.WMS
{
    public partial class OrderLine : BaseWMS
    {
        #region ListOrderLine custom collection extensions
        public partial class ListOrderLine : List<OrderLine>
        {
            // your user cutom code for ListOrderLine goes here
        }
        #endregion

        #region user content at OrderLine level
        // just rename this file to OrderLineDetails.cs and you're away
        // this would probably contain collection and parent objects plus static methods and any
        // other custom business logic
        #endregion

        #region custom methods

        public static DataSet GetOrderLinesForQCPicking(string status, long warehouseSupplimentID)
        {
            return SiteProvider.WMS.GetOrderLinesForQCPicking(status, warehouseSupplimentID);
            //var result = new DataSet();
            //string key = "WMS_GetOrderLinesForQCPicking_" + status + "_" + warehouseSupplimentID;
            //object data = BizObject.Cache[key];

            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    result = (DataSet)data;
            //}
            //else
            //{
            //    result = SiteProvider.WMS.GetOrderLinesForQCPicking(status, warehouseSupplimentID);

            //    if (result.Tables.Count != 0)
            //    {
            //        foreach (var item in result.Tables[0].Rows)
            //        {

            //        }

            //        BaseWMS.CacheData(key, result);
            //    }
            //}
            //return result;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetReceivedOrderLinesQty(Int64 orderLineID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLineGetReceivedOrderLinesQtyOrderLineID_" + orderLineID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetReceivedOrderLinesQty(orderLineID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }

        public static int GetReceivedSubContractOrderLinesQty(Int64 orderLineID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLineGetReceivedSubContractOrderLinesQtyOrderLineID_" + orderLineID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetReceivedSubContractOrderLinesQty(orderLineID, "", GetPageIndex(0, BizObject.MAXROWS), BizObject.MAXROWS);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }

        /// <summary>
        /// Returns an object of OrderLine filtered by Passed in Variables
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static OrderLine GetOrderLineByShipNo(decimal ShipNo, Int64? ProductSupplementID, Int32 orderTypeID, Byte? statusID, Int64 warehouseSupplimentID)
        {
            OrderLine wMS_OrderLineByID = null;
            string key = "WMS_OrderLine_GetOrderLineByShipNo_" + ShipNo.ToString() + "_" + ProductSupplementID.ToString() + "_" + orderTypeID.ToString() + "_" + statusID.ToString() + "_" + warehouseSupplimentID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_OrderLineByID = (OrderLine)data;
            }
            else
            {
                wMS_OrderLineByID = OrderLine.GetOrderLineFromOrderLineDetails(SiteProvider.WMS.GetOrderline(ShipNo, ProductSupplementID, orderTypeID, statusID, warehouseSupplimentID));
                BaseWMS.CacheData(key, wMS_OrderLineByID);
            }
            return wMS_OrderLineByID;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static OrderLine GetOrderLineByShipNoIgnoreCancel(decimal ShipNo, Int64? ProductSupplementID, Int32 orderTypeID, Byte? statusID, Int64 warehouseSupplimentID, string type)
        {
            OrderLine wMS_OrderLineByID = null;
            //string key = "WMS_OrderLine_GetOrderLineByShipNo_" + ShipNo.ToString() + "_" + ProductSupplementID.ToString() + "_" + orderTypeID.ToString() + "_" + statusID.ToString() + "_" + warehouseSupplimentID.ToString();

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    wMS_OrderLineByID = (OrderLine)data;
            //}
            //else
            //{
            wMS_OrderLineByID = OrderLine.GetOrderLineFromOrderLineDetails(SiteProvider.WMS.GetOrderline(ShipNo, ProductSupplementID, orderTypeID, statusID, warehouseSupplimentID, type));
            //    BaseWMS.CacheData(key, wMS_OrderLineByID);
            //}
            return wMS_OrderLineByID;
        }

        //Added by Greg Reyes to accomodate IRID in Searching Ship Nos in Incoming>Return Shipment
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static OrderLine GetOrderLineByShipNoiRID(decimal ShipNo, Int64? ProductSupplementID, Int32 orderTypeID, Byte? statusID, string iRID, Int64 warehouseSupplimentID)
        {
            OrderLine wMS_OrderLineByID = null;
            wMS_OrderLineByID = OrderLine.GetOrderLineFromOrderLineDetails(SiteProvider.WMS.GetOrderline(ShipNo, ProductSupplementID, orderTypeID, statusID, iRID, warehouseSupplimentID));
            return wMS_OrderLineByID;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DataSet GetOrderLineByiRID(Int32 orderTypeID, Byte statusID, string iRID, Int64 warehouseSupplimentID)
        {
            return SiteProvider.WMS.GetOrderlineBasedOniRID(orderTypeID, statusID, iRID, warehouseSupplimentID);
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateOrderLine(Int64 orderLineID, string status, int updatedBy, DateTime updatedDate)
        {
            if (BaseWMS.Settings.EnableChangelog)
            {
                OrderLine orderline = OrderLine.GetOrderLineByID(orderLineID);
                if (status == OrderlineStatus.OnHold.ToString())
                {
                    if (orderline != null)
                    {
                        User user = User.GetUserByID(updatedBy);
                        ChangeLog.InsertChangeLog(Globals.GetDate(),
                        Convert.ToInt32(Modules.HoldShipment),
                        updatedBy, orderline.ShipNo.ToString(), Actions.Update.ToString(),
                        String.Format("ShipNo # {0}  has been put on hold by {1}.", orderline.ShipNo, user.DefaultLookUpText));
                    }
                }
                else if (status != OrderlineStatus.OnHold.ToString())
                {
                    if (orderline != null)
                    {
                        if (orderline.Status == OrderlineStatus.OnHold.ToString())
                        {
                            User user = User.GetUserByID(updatedBy);
                            ChangeLog.InsertChangeLog(Globals.GetDate(),
                            Convert.ToInt32(Modules.ReleaseShipment),
                            updatedBy, orderline.ShipNo.ToString(), Actions.Update.ToString(),
                            String.Format("ShipNo # {0}  has been released by {1}.", orderline.ShipNo, user.DefaultLookUpText));
                        }
                        else
                        {
                            ChangeLog.InsertChangeLog(Globals.GetDate(),
                                Convert.ToInt32(Modules.New_Shipments),
                                updatedBy, "", Actions.Update.ToString(),
                                String.Format("Orderline ID# {0} status has been updated to {1}.", orderLineID, status));
                        }
                    }
                }

            }


            bool ret = SiteProvider.WMS.UpdateOrderLine(orderLineID,
                status,
                updatedBy,
                updatedDate);

            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateOrderLine(Int64 orderLineID, string lineInfo, string status, int updatedBy, DateTime updatedDate)
        {
            if (BaseWMS.Settings.EnableChangelog)
            {
                OrderLine orderline = OrderLine.GetOrderLineByID(orderLineID);
                if (status == OrderlineStatus.OnHold.ToString())
                {

                    if (orderline != null)
                    {
                        User user = User.GetUserByID(updatedBy);
                        ChangeLog.InsertChangeLog(Globals.GetDate(),
                        Convert.ToInt32(Modules.HoldShipment),
                        updatedBy, orderline.ShipNo.ToString(), Actions.Update.ToString(),
                        String.Format("ShipNo # {0}  has been put on hold by {1}. {2}", orderline.ShipNo, user.DefaultLookUpText, String.IsNullOrEmpty(lineInfo) ? "" : "Remarks : " + lineInfo));
                    }
                }
                else if (status != OrderlineStatus.OnHold.ToString())
                {
                    if (orderline != null)
                    {
                        if (orderline.Status == OrderlineStatus.OnHold.ToString())
                        {
                            User user = User.GetUserByID(updatedBy);
                            ChangeLog.InsertChangeLog(Globals.GetDate(),
                            Convert.ToInt32(Modules.ReleaseShipment),
                            updatedBy, orderline.ShipNo.ToString(), Actions.Update.ToString(),
                            String.Format("ShipNo # {0}  has been released by {1}. {2}", orderline.ShipNo, user.DefaultLookUpText, String.IsNullOrEmpty(lineInfo) ? "" : "Remarks : " + lineInfo));
                        }
                        else
                        {
                            ChangeLog.InsertChangeLog(Globals.GetDate(),
                                Convert.ToInt32(Modules.New_Shipments),
                                updatedBy, "", Actions.Update.ToString(),
                                String.Format("Orderline ID# {0} status has been updated to {1}.", orderLineID, status));
                        }
                    }
                }


            }
            bool ret = SiteProvider.WMS.UpdateOrderLine(orderLineID,
                lineInfo,
                status,
                updatedBy,
                updatedDate);

            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderLine(Int64 orderLineID, int putAwayQuantity, int updatedBy, DateTime updatedDate)
        {
            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.New_Shipments),
                    updatedBy, "", Actions.Update.ToString(),
                    String.Format("Orderline ID# {0} : putaway qty {1} has been updated.", orderLineID, putAwayQuantity));
            }

            bool ret = SiteProvider.WMS.UpdateOrderLine(orderLineID,
                putAwayQuantity,
                updatedBy,
                updatedDate);

            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }

        /// <summary>
        /// Inserts OrderHeader if not exist and  OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool InsertQNDBSO2WMS(string OrderNo, DateTime OrderDate, long? ProductSupplID, long? SubProductSupplID, int? Quantity, int? SubQuantity, int? PutAwayQty, int? SUOM, string OrderlineStatus, decimal? ShipNo, long? WarehouseID, short? OrderYear, short? OrderWeek, int? SubOrderType, string CountryCode, string IRID, string Remarks, string LMID, byte? statusID, string batchNo, string lotNo, string courierID, string serialnum)
        {
            bool ret = SiteProvider.WMS.InsertQNDBSO2WMS(OrderNo, OrderDate, ProductSupplID, SubProductSupplID, Quantity, SubQuantity, PutAwayQty, SUOM, OrderlineStatus, ShipNo, WarehouseID, OrderYear, OrderWeek, SubOrderType, CountryCode, IRID, Remarks, LMID, statusID, batchNo, lotNo, courierID, serialnum);

            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }

        /// <summary>
        /// Inserts OrderHeader if not exist and  OrderLine with transaction
        /// Method added by Steven on 11/04/26
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool InsertQNDBSO2WMS(string OrderNo, DateTime OrderDate, long? ProductSupplID, long? SubProductSupplID, int? Quantity, int? SubQuantity, int? PutAwayQty, int? SUOM, string OrderlineStatus, decimal? ShipNo, long? WarehouseID, short? OrderYear, short? OrderWeek, int? SubOrderType, string CountryCode, string IRID, string Remarks, string LMID, byte? statusID, string batchNo, string lotNo, string courierID, string serialnum, SqlConnection cn, SqlTransaction tran)
        {
            bool ret = SiteProvider.WMS.InsertQNDBSO2WMS(OrderNo, OrderDate, ProductSupplID, SubProductSupplID, Quantity, SubQuantity, PutAwayQty, SUOM, OrderlineStatus, ShipNo, WarehouseID, OrderYear, OrderWeek, SubOrderType, CountryCode, IRID, Remarks, LMID, statusID, batchNo, lotNo, courierID, serialnum, cn, tran);

            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateOrderLine(string lineInfo, Int64 orderLineID, int updatedBy, DateTime updatedDate)
        {
            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.QC_Picking),
                    updatedBy, "", Actions.Update.ToString(),
                    String.Format("Orderline ID# {0} : lineInfo has been updated.", orderLineID));
            }


            bool ret = SiteProvider.WMS.UpdateOrderLine(lineInfo,
                orderLineID,
                updatedBy,
                updatedDate);


            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }



        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLines(string status, Int64 warehouseSupplimentID)
        {
            return OrderLine.GetOrderLines(status, warehouseSupplimentID, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderLine GetOrderLines(string status, Int64 warehouseSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_OrderLine = null;
            string key = "WMS_OrderLine_GetOrderLine_" + warehouseSupplimentID.ToString() + "_" + status + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLines(status, warehouseSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_OrderLine);
            }
            return list_OrderLine;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesCount(string status, Int64 warehouseSupplimentID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLine_GetOrderLinesCount_" + warehouseSupplimentID.ToString() + "_" + status.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesCount(status, warehouseSupplimentID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }


        /// <summary>
        /// Returns the total number of Unloaded Products
        /// </summary>
        public static int GetOrderLinesUnloadedProductCount(Int64 ProductSupplimentID, string status, Int64 warehouseSupplimentID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLineGetOrderLinesUnloadedProductCount_" + warehouseSupplimentID.ToString() + ProductSupplimentID.ToString() + "_" + status.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesUnloadedProductCount(ProductSupplimentID, status, warehouseSupplimentID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }




        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetPutawayList(Int64 warehouseSupplimentID, Int64 OrderHeaderID)
        {
            ListOrderLine list_OrderLine = null;
            string key = "WMS_OrderLine_GetPutawayList_WarehouseID_" + warehouseSupplimentID.ToString() + "_" + OrderHeaderID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetPutawayList(warehouseSupplimentID, OrderHeaderID));
                BaseWMS.CacheData(key, list_OrderLine);
            }
            return list_OrderLine;
        }

        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLines(Int64 orderHeaderID, string status, Int64 warehouseSupplimentID)
        {
            return OrderLine.GetOrderLines(orderHeaderID, status, warehouseSupplimentID, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLines(Int64 orderHeaderID, string status, Int64 warehouseSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderLine list_OrderLine = null;
            string key = "WMS_OrderLine_GetOrderLine_OrderID_" + orderHeaderID.ToString() + "_" + warehouseSupplimentID.ToString() + "_" + status + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLines(orderHeaderID, status, warehouseSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_OrderLine);
            }
            return list_OrderLine;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetOrderLineByOrderNo(string OrderNo)
        {
            ListOrderLine list_OrderLine = null;
            string key = "WMS_OrderLine_GetOrderLine_OrderNo_" + OrderNo.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetOrderLineByOrderNo(OrderNo));
                BaseWMS.CacheData(key, list_OrderLine);
            }
            return list_OrderLine;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesCount(Int64 orderHeaderID, string status, Int64 warehouseSupplimentID)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLine_GetOrderLinesCountOrderID_" + orderHeaderID.ToString() + "_" + warehouseSupplimentID.ToString() + "_" + status.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetOrderLinesCount(orderHeaderID, status, warehouseSupplimentID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID)
        {
            return GetSOList(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, null, "", null, null, null, null, null);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus)
        {
            return GetSOList(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, OrderHeaderStatus, "", null, null, null, null, null);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, string CourierID)
        {
            return GetSOList(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, OrderHeaderStatus, CourierID, null, null, null, null, null);
        }

        /// <summary>
        /// Returns a collection with all OrderLine based on specified search criteria
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, string CourierID, string batchNo, string lotNo, bool? onlyPickedShipments, int? userID, DateTime? updatedDate)
        {
            ListOrderLine list_OrderLine = null;
            string key = String.Format("WMS_OrderLine_GetSOList_Search_{0}", ProductSupplID.HasValue ? ProductSupplID.ToString() : "NULL") + "_" + OrderType.ToString() + "_" + SubOrderType.ToString() + "_" + YearFrom.ToString() + "_" + YearTo.ToString() + "_" + WeekFrom.ToString() + "_" + WeekTo.ToString() + "_" + orderlineStatus.ToString() + "_" + WarehouseID.ToString() + "_" + ShipNo.ToString() + "_" + Country + "_" + IRID + "_" + OrderHeaderStatus.ToString() + "_" + CourierID + "_" + batchNo + "_" + lotNo + "_" + userID.ToString() + "_" + String.Format("{0}", updatedDate.HasValue ? updatedDate.Value.ToString("yyyyMMdd") : "null") + "_" + String.Format("{0}", onlyPickedShipments.HasValue ? onlyPickedShipments.Value.ToString() : "null");

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_OrderLine = (ListOrderLine)data;
            //}
            //else
            //{
            list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetSOList(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, OrderHeaderStatus, CourierID, batchNo, lotNo, onlyPickedShipments, userID, updatedDate));
            BaseWMS.CacheData(key, list_OrderLine);
            //}
            return list_OrderLine;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(int SearchType, int? OrderType, int? SubOrderType, string CommaSeperatedSearchList, OrderlineStatus orderlineStatus, long WarehouseID)
        {
            return GetSOList(SearchType, OrderType, SubOrderType, CommaSeperatedSearchList, orderlineStatus, WarehouseID, null, null, null, null);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(int SearchType, int? OrderType, int? SubOrderType, string CommaSeperatedSearchList, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, bool? onlyPickedShipments)
        {
            return GetSOList(SearchType, OrderType, SubOrderType, CommaSeperatedSearchList, orderlineStatus, WarehouseID, OrderHeaderStatus, onlyPickedShipments, null, null);
        }

        /// <summary>
        /// Returns a collection with all OrderLine based on specified search criteria
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(int SearchType, int? OrderType, int? SubOrderType, string CommaSeperatedSearchList, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, bool? onlyPickedShipments, int? userID, DateTime? updatedDate)
        {

            ListOrderLine list_OrderLine = null;
            string key = "WMS_OrderLine_GetSOList_Search_" + SearchType.ToString() + "_" + OrderType.ToString() + "_" + SubOrderType.ToString() + "_" + orderlineStatus.ToString() + "_" + WarehouseID.ToString() + "_" + CommaSeperatedSearchList.Replace(",", "_") + "_" + OrderHeaderStatus.ToString() + "_" + onlyPickedShipments.ToString() + "_" + userID.ToString() + "_" + String.Format("{0}", updatedDate.HasValue ? updatedDate.Value.ToString("yyyyMMdd") : "null");

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderLine = (ListOrderLine)data;
            }
            else
            {
                list_OrderLine = OrderLine.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetSOList(SearchType, OrderType, SubOrderType, CommaSeperatedSearchList, orderlineStatus, WarehouseID, OrderHeaderStatus, onlyPickedShipments, userID, updatedDate));
                BaseWMS.CacheData(key, list_OrderLine);
            }
            return list_OrderLine;
        }


        public static int GetQtyInOrderlines(long ProductSupplimentID, string status, long warehouseSupplimentID, int? OrderType, int? SubOrderType, byte? statusID, string lotNo, string batchNo)
        {
            int OrderLineCount = 0;
            string key = "WMS_OrderLine_GetQtyInOrderlines_" + ProductSupplimentID.ToString() + "_" + status + "_" + warehouseSupplimentID.ToString() + "_" + OrderType.ToString() + "_" + SubOrderType.ToString() + "_" + statusID.ToString() + "_" + lotNo + "_" + batchNo;

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    OrderLineCount = (int)data;
            //}
            //else
            //{
            OrderLineCount = SiteProvider.WMS.GetQtyInOrderlines(ProductSupplimentID, status, warehouseSupplimentID, OrderType, SubOrderType, statusID, lotNo, batchNo);
            BaseWMS.CacheData(key, OrderLineCount);
            //}
            return OrderLineCount;
        }





        #endregion
    }
}
