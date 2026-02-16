//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Monday November 17, 2008  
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

namespace QI.BLL.WMS
{
    public partial class StockCount : BaseWMS
    {
        #region ListStockCount custom collection
        public partial class ListStockCount : List<StockCount>
        {
            public ListStockCount() { }

        }

        private static ListStockCount converter(StockCount[] objects)
        {
            ListStockCount list = new ListStockCount();
            foreach (StockCount obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }

        #endregion

        #region Stock Count

        /// <summary>
        /// Returns a collection with all StockCount
        /// </summary>
        ///LOCAL
        public static StockCount.ListStockCount GetStockCounts()
        {
            return GetStockCounts("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all StockCount
        /// </summary>

        public static StockCount.ListStockCount GetStockCounts(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockCounts(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>

        public static int GetStockCountsCount()
        {
            return WMSServiceProxy.GetStockCountsCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all StockCount by LocationID
        /// </summary>
        ///LOCAL
        public static StockCount.ListStockCount GetStockCountsLocationID(Int64 locationID)
        {
            return GetStockCountsLocationID(locationID, "", 0, MAXROWS);
        }


        public static StockCount.ListStockCount GetStockCountsLocationID(Int64 locationID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockCountsLocationID(locationID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>

        public static int GetStockCountsLocationIDCount(Int64 locationID)
        {
            return WMSServiceProxy.GetStockCountsLocationIDCount(locationID);
        }

        /// <summary>
        ///  Returns a collection with all StockCount by ProductID
        /// </summary>
        ///LOCAL
        public static StockCount.ListStockCount GetStockCountsProductID(Int64 productSupplimentID)
        {
            return GetStockCountsProductID(productSupplimentID, "", 0, MAXROWS);
        }


        public static StockCount.ListStockCount GetStockCountsProductID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockCountsProductID(productSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>

        public static int GetStockCountsProductIDCount(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetStockCountsProductIDCount(productSupplimentID);
        }

        /// <summary>
        ///  Returns a collection with all StockCount by UOM
        /// </summary>
        ///LOCAL
        public static StockCount.ListStockCount GetStockCountsUOM(int uOMID)
        {
            return GetStockCountsUOM(uOMID, "", 0, MAXROWS);
        }

        public static StockCount.ListStockCount GetStockCountsUOM(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockCountsUOM(uOMID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>

        public static int GetStockCountsUOMCount(int uOMID)
        {
            return WMSServiceProxy.GetStockCountsUOMCount(uOMID);
        }

        /// <summary>
        ///  Returns a collection with all StockCount by UpdatedBy
        /// </summary>
        ///LOCAL
        public static StockCount.ListStockCount GetStockCountsUpdatedBy(int userID)
        {
            return GetStockCountsUpdatedBy(userID, "", 0, MAXROWS);
        }


        public static StockCount.ListStockCount GetStockCountsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockCountsUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>

        public static int GetStockCountsUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetStockCountsUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all StockCount by WarehouseID
        /// </summary>
        ///LOCAL
        public static StockCount.ListStockCount GetStockCountsWarehouseID(Int64 warehouseSupplID)
        {
            return GetStockCountsWarehouseID(warehouseSupplID, "", 0, MAXROWS);
        }

        public static StockCount.ListStockCount GetStockCountsWarehouseID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockCountsWarehouseID(warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>

        public static int GetStockCountsWarehouseIDCount(Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetStockCountsWarehouseIDCount(warehouseSupplID);
        }
        #endregion


        /// <summary>
        /// Returns an object of StockCount filtered by id
        /// </summary>

        public static StockCount GetStockCountByID(Int64 stockCountID)
        {
            return WMSServiceProxy.GetStockCountByID(stockCountID);
        }


        /// <summary>
        /// Insert a StockCount
        /// </summary>

        public static int InsertStockCount(DateTime? countDate, Int64? productID, int? actualQty, int? phyQty, int? uOM, Int64? locationID, string gropuID, int? updatedBy, DateTime? updatedDate, Int64? warehouseID)
        {
            return WMSServiceProxy.InsertStockCount(countDate,
                productID,
                actualQty,
                phyQty,
                uOM,
                locationID,
                gropuID,
                updatedBy,
                updatedDate,
                warehouseID);

        }

        /// <summary>
        /// Update a StockCount
        /// </summary>
        ///LOCAL
        public static bool UpdateStockCount(Int64 stockCountID, DateTime? countDate, Int64? productID, int? actualQty, int? phyQty, int? uOM, Int64? locationID, string gropuID, int? updatedBy, DateTime? updatedDate, Int64? warehouseID)
        {
            StockCount stock = new StockCount();
            stock.StockCountID = stockCountID;
            stock.CountDate = countDate;
            stock.ProductID = productID;
            stock.ActualQty = actualQty;
            stock.PhyQty = phyQty;
            stock.UOM = uOM;
            stock.LocationID = locationID;
            stock.GropuID = gropuID;
            stock.UpdatedBy = updatedBy;
            stock.UpdatedDate = updatedDate;
            stock.WarehouseID = warehouseID;

            return UpdateStockCount(stock);
        }

        /// <summary>
        /// Update a StockCount
        /// </summary>

        public static bool UpdateStockCount(StockCount wMS_StockCount)
        {
            return WMSServiceProxy.UpdateStockCount(wMS_StockCount);
        }


        /// <summary>
        /// Delete a StockCount
        /// </summary>

        public static bool DeleteStockCount(Int64 stockCountID)
        {
            return WMSServiceProxy.DeleteStockCount(stockCountID);
        }


        #region Custom Methods

        /// <summary>
        /// Returns a collection with all StockCount
        /// </summary>
        ///LOCAL
        public static StockCount.ListStockCount GetStockCounts(Int64 warehouseSupplID)
        {
            return GetStockCounts(warehouseSupplID, "", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all StockCount
        /// </summary>        
        public static StockCount.ListStockCount GetStockCounts(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockCountsByWarehouseID(warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>

        public static int GetStockCountsCount(Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetStockCountsByWarehouseIDCount(warehouseSupplID);
        }



        /// <summary>
        /// Returns a collection with all StockCount
        /// </summary>
        ///LOCAL
        public static StockCount.ListStockCount GetStockCounts(DateTime CountFromDate, DateTime CountToDate, Int64 warehouseSupplID)
        {
            return GetStockCounts(CountFromDate, CountToDate, warehouseSupplID, "", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all StockCount
        /// </summary>

        public static StockCount.ListStockCount GetStockCounts(DateTime CountFromDate, DateTime CountToDate, Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockCountsByDates(CountFromDate, CountToDate, warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>

        public static int GetStockCountsCount(DateTime CountFromDate, DateTime CountToDate, Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetStockCountsByDatesCount(CountFromDate, CountToDate, warehouseSupplID);
        }


        /// <summary>
        ///  Returns a collection with all StockCount by ProductID
        /// </summary>
        ///LOCAL
        public static StockCount.ListStockCount GetStockCountsProductID(Int64 productSupplimentID, Int64 warehouseSupplID)
        {
            return GetStockCountsProductID(productSupplimentID, warehouseSupplID, "", 0, MAXROWS);
        }

        public static StockCount.ListStockCount GetStockCountsProductID(Int64 productSupplimentID, Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockCountsProductIDwarehouseSupplID(productSupplimentID, warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>

        public static int GetStockCountsProductIDCount(Int64 productSupplimentID, Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetStockCountsProductIDwarehouseSupplIDCount(productSupplimentID, warehouseSupplID);
        }

        #endregion


        #endregion
    }
}