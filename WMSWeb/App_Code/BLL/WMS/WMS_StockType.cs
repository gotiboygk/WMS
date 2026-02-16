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
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class StockType : BaseWMS
    {
        #region ListStockType custom collection
        public partial class ListStockType : List<StockType>
        {
            public ListStockType() { }

        }

        private static ListStockType converter(StockType[] objects)
        {
            ListStockType list = new ListStockType();
            foreach (StockType obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region Stock Type

        /// <summary>
        /// Returns a collection with all StockType
        /// </summary>
        ///LOCAL
        public static StockType.ListStockType GetStockTypes()
        {
            return GetStockTypes("", 0, MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all StockType which has Parent ID
        /// </summary>
        ///LOCAL
        public static StockType.ListStockType GetStockTypesWithParentID()
        {
            return GetStockTypesWithParentID("", 0, MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all StockType
        /// </summary>        
        public static StockType.ListStockType GetStockTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockTypes(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns a collection with all StockType which has ParentID
        /// </summary>        
        public static StockType.ListStockType GetStockTypesWithParentID(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockTypesWithParentID(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockType
        /// </summary>

        public static int GetStockTypesCount()
        {
            return WMSServiceProxy.GetStockTypesCount();
        }

        /// <summary>
        /// Returns the total number of StockType
        /// </summary>

        public static int GetStockTypesWithParentIDCount()
        {
            return WMSServiceProxy.GetStockTypesWithParentIDCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all StockType by ParentID
        /// </summary>
        ///LOCAL
        public static StockType.ListStockType GetStockTypesParentID(int stockTypeId)
        {
            return GetStockTypesParentID(stockTypeId, "", 0, MAXROWS);
        }

        public static StockType.ListStockType GetStockTypesParentID(int stockTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockTypesParentID(stockTypeId, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockType
        /// </summary>
        public static int GetStockTypesParentIDCount(int stockTypeId)
        {
            return WMSServiceProxy.GetStockTypesParentIDCount(stockTypeId);
        }

        /// <summary>
        ///  Returns a collection with all StockType by UpdatedBy
        /// </summary>
        ///LOCAL
        public static StockType.ListStockType GetStockTypesUpdatedBy(int userID)
        {
            return GetStockTypesUpdatedBy(userID, "", 0, MAXROWS);
        }

        public static StockType.ListStockType GetStockTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStockTypesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StockType
        /// </summary>

        public static int GetStockTypesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetStockTypesUpdatedByCount(userID);
        }
        #endregion

        /// <summary>
        /// Returns an object of StockType filtered by id
        /// </summary>

        public static StockType GetStockTypeByID(int stockTypeId)
        {
            return WMSServiceProxy.GetStockTypeByID(stockTypeId);
        }


        /// <summary>
        /// Insert a StockType
        /// </summary>

        public static int InsertStockType(string stockTypeProperty, int? parentID, int? updatedBy, DateTime? updatedDate, string description, bool isAllowPicking)
        {
            return WMSServiceProxy.InsertStockType(
                 stockTypeProperty,
                 parentID,
                 updatedBy,
                 updatedDate,
                 description,
                 isAllowPicking);
        }

        /// <summary>
        /// Update a StockType
        /// </summary>
        ///Local
        public static bool UpdateStockType(int stockTypeId, string stockTypeProperty, int? parentID, int? updatedBy, DateTime? updatedDate, string description, bool isAllowPicking)
        {
            StockType stock = new StockType();
            stock.StockTypeId = stockTypeId;
            stock.StockTypeProperty = stockTypeProperty;
            stock.ParentID = parentID;
            stock.UpdatedBy = updatedBy;
            stock.UpdatedDate = updatedDate;
            stock.Description = description;
            stock.IsAllowPicking = isAllowPicking;

            return UpdateStockType(stock);
        }

        /// <summary>
        /// Update a StockType
        /// </summary>

        public static bool UpdateStockType(StockType wMS_StockType)
        {
            return WMSServiceProxy.UpdateStockType(wMS_StockType);
        }


        /// <summary>
        /// Delete a StockType
        /// </summary>

        public static bool DeleteStockType(int stockTypeId)
        {
            return WMSServiceProxy.DeleteStockType(stockTypeId);
        }

        #endregion
    }
}