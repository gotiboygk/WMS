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

namespace QI.BLL.WMS
{
    public  partial class StockLevel : BaseWMS
    {
        #region ListStockLevel custom collection
        public   partial class ListStockLevel : List<StockLevel>
        {
            public  ListStockLevel () { }           
        }

        private static ListStockLevel converter(StockLevel[] objects)
        {
            ListStockLevel list = new ListStockLevel();
            foreach (StockLevel obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion    

        #region Stock Level

        /// <summary>
        /// Returns a collection with all StockLevel
        /// </summary>
        ///LOCAL
        public static  StockLevel.ListStockLevel GetStockLevels()
        {
            return GetStockLevels("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all StockLevel
        /// </summary>
        
        public static  StockLevel.ListStockLevel GetStockLevels(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockLevels(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        
        public static  int GetStockLevelsCount()
        {
            return WMSServiceProxy.GetStockLevelsCount();
        }

        #region parent methods

        /// <summary>
        ///  Returns a collection with all StockLevel by AlertTypeID
        /// </summary>
        ///LOCAL
        public static  StockLevel.ListStockLevel GetStockLevelsAlertTypeID(int alertTypeID)
        {
            return GetStockLevelsAlertTypeID(alertTypeID, "", 0, MAXROWS);
        }

        
        public static  StockLevel.ListStockLevel GetStockLevelsAlertTypeID(int alertTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return  converter(WMSServiceProxy.GetStockLevelsAlertTypeID(alertTypeID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        
        public static  int GetStockLevelsAlertTypeIDCount(int alertTypeID)
        {
            return WMSServiceProxy.GetStockLevelsAlertTypeIDCount(alertTypeID);
        }


        /// <summary>
        ///  Returns a collection with all StockLevel by UpdatedBy
        /// </summary>
        ///LOCAL
        public static  StockLevel.ListStockLevel GetStockLevelsUpdatedBy(int userID)
        {
            return GetStockLevelsUpdatedBy(userID, "", 0, MAXROWS);
        }
        
        public static  StockLevel.ListStockLevel GetStockLevelsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return  converter(WMSServiceProxy.GetStockLevelsUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        
        public static  int GetStockLevelsUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetStockLevelsUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all StockLevel by WarehouseID
        /// </summary>
        ///LOCAL
        public static  StockLevel.ListStockLevel GetStockLevelsWarehouseID(Int64 warehouseSupplID)
        {
            return GetStockLevelsWarehouseID(warehouseSupplID, "", 0, MAXROWS);
        }
        
        public static  StockLevel.ListStockLevel GetStockLevelsWarehouseID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockLevelsWarehouseID(warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        
        public static  int GetStockLevelsWarehouseIDCount(Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetStockLevelsWarehouseIDCount(warehouseSupplID);
        }

        /// <summary>
        ///  Returns a collection with all StockLevel by ProductID
        /// </summary>
        ///LOCAL
        public static  StockLevel.ListStockLevel GetStockLevelsProductID(Int64 productSupplimentID)
        {
            return GetStockLevelsProductID(productSupplimentID, "", 0, MAXROWS);
        }
        
        public static  StockLevel.ListStockLevel GetStockLevelsProductID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockLevelsProductID(productSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        
        public static  int GetStockLevelsProductIDCount(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetStockLevelsProductIDCount(productSupplimentID);
        }
        #endregion



        /// <summary>
        /// Returns an object of StockLevel filtered by id
        /// </summary>
        
        public static  StockLevel GetStockLevelByID(Int64 productID, Int64 warehouseID)
        {
            return WMSServiceProxy.GetStockLevelByID(productID, warehouseID);
        }

        /// <summary>
        /// Returns list of StockLevel objects that have reached alert level
        /// AlertType ID : used to store current stock.
        /// UpdatedBy: used to store Reserved Stock.
        /// </summary>
        
        public static  StockLevel.ListStockLevel GetStockLevelByWarehouse(Int64 warehouseID)
        {
            return converter(WMSServiceProxy.GetStockLevelByWarehouse(warehouseID));
        }


        /// <summary>
        /// Insert a StockLevel
        /// </summary>
        
        public static  int InsertStockLevel(Int64 productID, Int64 warehouseID, int qtyLevel, int? alertTypeID, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertStockLevel(productID, warehouseID, qtyLevel, alertTypeID, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a StockLevel
        /// </summary>
        ///LOCAL
        public static  bool UpdateStockLevel(Int64 productID, Int64 warehouseID, int qtyLevel, int? alertTypeID, int? updatedBy, DateTime? updatedDate)
        {
           StockLevel stock = new StockLevel();
                stock.ProductID= productID;
                stock.WarehouseID = warehouseID;
                stock.QtyLevel =qtyLevel;
                stock.AlertTypeID =alertTypeID;
                stock.UpdatedBy =updatedBy;
                stock.UpdatedDate = updatedDate;

            return UpdateStockLevel(stock);
        }

        /// <summary>
        /// Update a StockLevel
        /// </summary>
        
        public static  bool UpdateStockLevel(StockLevel wMS_StockLevel)
        {
            return WMSServiceProxy.UpdateStockLevel(wMS_StockLevel);
        }


        /// <summary>
        /// Delete a StockLevel
        /// </summary>
        ///LOCAL
        public static  bool DeleteStockLevel(Int64 productID, Int64 warehouseID)
        {
            return DeleteStockByWarehouseProduct(productID, warehouseID);
        }

        /// <summary>
        /// Delete a StockLevel
        /// </summary>
        
        public static  bool DeleteStockByWarehouseProduct(Int64 productID, Int64 warehouseID)
        {
            return WMSServiceProxy.DeleteStockByWarehouseProduct(productID, warehouseID);
        }


        #endregion
    }
}