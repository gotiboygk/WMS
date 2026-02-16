//--------------------------------------------------------------------------------
// <Customization> 
//     Created: Tuesday October 21, 2008  
//
//     This file can be used to save custom user code and 
//     won't be over-written in subsequent runs if renamed 
//     from SqlWMSProvider.txt 
//
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     2-June-2011   James               Add custom kit function
// </Customization>  
//--------------------------------------------------------------------------------
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using QI.DAL.Entity;
using System.Data.SqlClient;

namespace QI.DAL.Provider
{
    internal abstract partial class WMSProvider : DataAccess
    {
        #region Custom content
        // just rename this file to WMSProvider.cs and you're away
        // this would probably contain abstract methods that would be overriden in your
        // SQL custom file.
        #endregion

        #region methods for w m s_ warehouse suppliment

        // Methods that work with W M S_ Warehouse Suppliment
        internal abstract int UpdateWarehouseSupplimentFromQNDB();

        #endregion

        #region methods for w m s_ product suppliment

        // Methods that work with W M S_ Product Suppliment
        internal abstract int UpdateProductSupplimentFromQNDB();
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsCountryOfOrigin(string countryCode, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsCountryOfOriginCount(string countryCode);
        internal abstract int GetProductCurrentStock(Int64 ProductSupplimentID, bool IsReservedStockIncluded, Int64 WarehouseSupplimentID);
        internal abstract int GetProductCurrentReservedStock(Int64 ProductSupplimentID, Int64 WarehouseSupplimentID);

        #endregion

        #region methods for w m s_ Users

        // Methods that work with W M S_ Users
        internal abstract UserDetails GetUserByUsernameAndPassword(string Username, string Password);
        internal abstract bool GetIsUserNameAvailable(string Username);

        #endregion

        #region methods for location

        protected virtual LocationDetails GetLocationFromReader1(IDataReader reader)
        {
            return new LocationDetails(
                DataAccess.CastTo<Int64>(reader["LocationID"]),
                DataAccess.CastTo<Int64?>(reader["WarehouseID"]),
                DataAccess.CastTo<string>(reader["Zone"]),
                DataAccess.CastTo<short?>(reader["Aisle"]),
                DataAccess.CastTo<short?>(reader["Bay"]),
                DataAccess.CastTo<short?>(reader["Level"]),
                DataAccess.CastTo<int?>(reader["Capacity"]),
                DataAccess.CastTo<int?>(reader["Units"]),
                DataAccess.CastTo<decimal?>(reader["Height"]),
                DataAccess.CastTo<decimal?>(reader["Length"]),
                DataAccess.CastTo<decimal?>(reader["Width"]),
                DataAccess.CastTo<decimal?>(reader["LabelWidth"]),
                DataAccess.CastTo<decimal?>(reader["LabelHeight"]),
                DataAccess.CastTo<decimal?>(reader["LabelLength"]),
                DataAccess.CastTo<string>(reader["BayType"]),
                DataAccess.CastTo<string>(reader["Barcode"]),
                DataAccess.CastTo<string>(reader["Status"]),
                DataAccess.CastTo<int?>(reader["StorageTypeID"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<decimal>(reader["ActualSpace"]),
                DataAccess.CastTo<decimal>(reader["UsedSpace"]));
        }

        protected virtual LocationDetails.ListLocationDetails GetLocationCollectionFromReader1(IDataReader reader)
        {
            LocationDetails.ListLocationDetails wMS_Location = new LocationDetails.ListLocationDetails();

            while (reader.Read())
            {
                wMS_Location.Add(GetLocationFromReader1(reader));
            }
            return wMS_Location;
        }

        internal abstract LocationDetails.ListLocationDetails GetLocationsWarehouseID(Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsWarehouseIDCount(Int64 warehouseSupplID);

        internal abstract LocationDetails.ListLocationDetails GetLocationsStorageTypeID(int storageTypeID, Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsStorageTypeIDCount(int storageTypeID, Int64 warehouseSupplID);

        internal abstract LocationDetails.ListLocationDetails GetLocationsStatus(string status, Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsStatusCount(string status, Int64 warehouseSupplID);

        internal abstract LocationDetails.ListLocationDetails GetLocationsStatusWithSpace(string status, Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsStatusWithSpaceCount(string status, Int64 warehouseSupplID);

        internal abstract LocationDetails.ListLocationDetails GetLocations(Int64 FromlocationID, Int64 TolocationID, Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsCount(Int64 FromlocationID, Int64 TolocationID, Int64 warehouseSupplID);

        internal abstract decimal GetLocationsAvailableSpace(Int64 locationID);
        internal abstract int GetLocationsCountWithSpecifiedSpace(decimal RequiredSpace, Int64 warehouseID);
        internal abstract Int64 GetLocationWithSpecifiedSpace(decimal RequiredSpace, Int64 warehouseID);
        internal abstract Int64 GetLocationWithSpecifiedSpace(int Quantity, decimal ProductHeight, decimal ProductWidth, decimal ProductLength, Int64 warehouseID);

        internal abstract int InsertLocationWithRange(LocationDetails wMS_Location, string Aisle1, string Bay1, string Level1, string Aisle2, string Bay2, string Level2);
        #endregion

        #region methods for warehouse

        internal abstract WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSuppliments(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseSupplimentsCount(int userID);

        #endregion

        #region methods for OrderHeader

        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders(string qNDBOrderNo, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersCount(string qNDBOrderNo);

        internal abstract int GetOrderHeadersSubOrderType(Int64 OrderHeaderID);

        internal abstract int GetWMSShipmentCount(DateTime ShipmentFrom, DateTime ShipmentTo, Int64? warehouseID);

        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders(string qNDBOrderNo, Int64? warehouseSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersCount(string qNDBOrderNo, Int64? warehouseSupplimentID);

        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersStatus(Byte statusID, Int64? warehouseSupplimentID, int? orderTypeID, int? subOrderTypeID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersStatusCount(Byte statusID, Int64? warehouseSupplimentID, int? orderTypeID, int? subOrderTypeID);
        internal abstract bool UpdateAWB(decimal ShipNo, string AWBNo, int updatedBy, DateTime updatedDate);
        internal abstract string GetComboShipNoList(decimal ShipNo, Int64 warehouseSupplimentID);


        /// <summary>
        ///   It returns the header records if all the child records meets the specified status
        /// </summary>
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders(Int64 warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders1(Int64 warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo);

        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersSubContract4Reports(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOutStandingSubContractOrderHeaders4Reports(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersPOSubContract4Reports(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOutStandingPOSubContractOrderHeaders4Reports(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo);


        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersByOrderlineStatus(string OrderLineStatus, Int64? warehouseSupplimentID, int? orderTypeID);

        internal abstract int GetOrderHeadersByOrderlineStatusCount(Int64 OrderHeaderID, string OrderLineStatus);

        internal abstract bool IsOrderCompleted(Int64 orderHeaderID);
        internal abstract bool IsPutAwayCompleted(Int64 orderHeaderID);
        internal abstract bool UpdateOrderHeader(Int64 orderHeaderID, Byte statusID, int updatedBy, DateTime updatedDate);
        internal abstract bool UpdateOrderHeader(Int64 orderHeaderID, DateTime? ShipmentDate, Byte statusID, int updatedBy, DateTime updatedDate);
        internal abstract bool UpdateOrderHeader(Int64 orderHeaderID, string CourierID, string AWBillNo, Byte statusID, int updatedBy, DateTime updatedDate);
        internal abstract bool UpdateOrderHeader(Int64 orderHeaderID, string CourierID, string AWBillNo, Byte statusID, int updatedBy, DateTime updatedDate, SqlConnection cn, SqlTransaction tran);
        //This function was added by Steven on 4.27. UpdateOrderHeader with connection and transaction.

        internal abstract bool UpdateOrderHeader(Int64 orderHeaderID, string AWBillNo, Byte statusID, int updatedBy, DateTime updatedDate);
        internal abstract bool UpdateOrderHeaderISMCounter(Int64 orderHeaderID);

        #endregion

        #region methods for Orderlines

        internal abstract int GetReceivedOrderLinesQty(Int64 orderLineID);
        internal abstract bool UpdateOrderLine(Int64 orderLineID, string lineInfo, String status, int updatedBy, DateTime updatedDate);
        internal abstract bool UpdateOrderLine(Int64 orderLineID, String status, int updatedBy, DateTime updatedDate);
        internal abstract bool UpdateOrderLine(Int64 orderLineID, int putAwayQty, int updatedBy, DateTime updatedDate);
        internal abstract bool UpdateOrderLine(string lineInfo, Int64 orderLineID, int updatedBy, DateTime updatedDate);

        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLines(String status, Int64 warehouseSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesCount(String status, Int64 warehouseSupplimentID);


        internal abstract OrderLineDetails.ListOrderLineDetails GetPutawayList(Int64 warehouseSupplimentID, Int64 OrderHeaderID);

        internal abstract bool InsertQNDBSO2WMS(string OrderNo, DateTime OrderDate, Int64? ProductSupplID, Int64? SubProductSupplID, int? Quantity, int? SubQuantity, int? PutAwayQty, int? SUOM, string OrderlineStatus, decimal? ShipNo, Int64? WarehouseID, short? OrderYear, short? OrderWeek, int? SubOrderType, string CountryCode, string IRID, string Remarks, string LMID, byte? statusID, string batchNo, string lotNo, string courierID, string serialnum);

        // Method added by Steven on 11/04/26
        internal abstract bool InsertQNDBSO2WMS(string OrderNo, DateTime OrderDate, Int64? ProductSupplID, Int64? SubProductSupplID, int? Quantity, int? SubQuantity, int? PutAwayQty, int? SUOM, string OrderlineStatus, decimal? ShipNo, Int64? WarehouseID, short? OrderYear, short? OrderWeek, int? SubOrderType, string CountryCode, string IRID, string Remarks, string LMID, byte? statusID, string batchNo, string lotNo, string courierID, string serialnum, SqlConnection cn, SqlTransaction tran);

        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLines(Int64 orderHeaderID, String status, Int64 warehouseSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesCount(Int64 orderHeaderID, String status, Int64 warehouseSupplimentID);
        internal abstract int GetOrderLinesUnloadedProductCount(Int64 ProductSupplimentID, String status, Int64 warehouseSupplimentID);

        internal abstract int GetQtyInOrderlines(Int64 ProductSupplimentID, String status, Int64 warehouseSupplimentID, int? OrderType, int? SubOrderType, Byte? statusID, string lotNo, string batchNo);

        internal abstract OrderLineDetails.ListOrderLineDetails GetSOList(Int64? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, Int64 WarehouseID, Byte? statusID, string courierID, string batchNo, string lotNo, bool? OnlyStockPicked, int? userID, DateTime? updatedDate);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="SearchType">1- ShipNo, 2- ProductID</param>
        /// <param name="CommaSeperatedSearchList">Comma Seperated Search Values</param>
        /// <param name="GroupStatus"></param>
        /// <param name="WarehouseID">Warehouse ID</param>
        /// <returns></returns>
        internal abstract OrderLineDetails.ListOrderLineDetails GetSOList(int SearchType, int? OrderType, int? SubOrderType, string CommaSeperatedSearchList, OrderlineStatus orderlineStatus, Int64 WarehouseID, Byte? statusID, bool? OnlyStockPicked, int? userID, DateTime? updatedDate);

        internal abstract OrderLineDetails GetOrderline(decimal ShipNo, Int64? ProductSupplementID, int orderTypeID, Byte? statusID, Int64 warehouseSupplimentID);
        internal abstract OrderLineDetails GetOrderline(decimal ShipNo, long? ProductSupplementID, int orderTypeID, Byte? statusID, long warehouseSupplimentID, string type);
        //Added by Greg Reyes to accomodate IRID in Searching Ship Nos in Incoming>Return Shipment
        internal abstract OrderLineDetails GetOrderline(decimal ShipNo, Int64? ProductSupplementID, int orderTypeID, Byte? statusID, string iRID, Int64 warehouseSupplimentID);
        internal abstract DataSet GetOrderlineBasedOniRID(int orderTypeID, Byte statusID, string iRID, long warehouseSupplimentID);

        #endregion

        #region Inventory

        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesAuditID(Int64 auditID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesAuditIDCount(Int64 auditID);

        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, int Qty, bool isReservedQtyIncluded, string sortExpression, int pageIndex, int pageSize);

        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentIDNew(Int64 productSupplimentID, Int64 warehouseSupplID, bool isReservedQtyIncluded, string sortExpression, int pageIndex, int pageSize);

        //   Revisions --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //   Added by Jason on Jan-18-2012
        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentIDForNewShipment(Int64 productSupplimentID, Int64 warehouseSupplID, int Qty, bool isReservedQtyIncluded, string sortExpression, int pageIndex, int pageSize);
        //   End Revisions ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     15-Jun-2012   Cathy               Stock Transfer / New Shipment (Remove Custom Kit logic)
        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentIDForStockTransfer(Int64 productSupplimentID, Int64 warehouseSupplID, int Qty, bool isReservedQtyIncluded, string sortExpression, int pageIndex, int pageSize);
        //   End Revisions ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     2-June-2011   James               Add custom kit function
        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentIDWithCustomKit(Int64 productSupplimentID, Int64 warehouseSupplID, int Qty, bool isReservedQtyIncluded, string sortExpression, int pageIndex, int pageSize);
        //     End Revisions -------------------------------------------------------------
        internal abstract int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID, Int64 warehouseSupplID, int Qty, bool isReservedQtyIncluded, bool isSpecialCase);

        internal abstract int GetInventoriesProductSupplimentIDNewCount(Int64 productSupplimentID, Int64 warehouseSupplID, bool isReservedQtyIncluded);

        internal abstract int GetCurrentAvailableProductQty(Int64 productSupplimentID, Int64 warehouseSupplID, bool isReservedQtyIncluded, bool isSOPickup);
        internal abstract int GetCurrentAvailableReserveProductQty(Int64 productSupplimentID, Int64 warehouseSupplID, string status);
        internal abstract int GetCurrentAvailableReserveProductSubContractQty(long productSupplimentID, long warehouseSupplID, string status, string stocktype);

        internal abstract int GetInventory4Report(Int64 productSupplimentID, Int64 warehouseSupplID, bool? isReservedQtyIncluded, string lotNo, string batchNo, string status);
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductInventory4Report(Int64? productSupplimentID, Int64 warehouseSupplID, string lotNo, string batchNo, string status);


        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesWarehouseSupplimentID(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string status, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesWarehouseSupplimentIDCount(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string status);

        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesStockTypeID(int stockTypeId, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesStockTypeIDCount(int stockTypeId, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory);

        #endregion
    }
}