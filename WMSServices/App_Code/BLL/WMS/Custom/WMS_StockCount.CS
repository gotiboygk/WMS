//--------------------------------------------------------------------------------
// <Customization> 
//     Created: Monday November 17, 2008  
//
//     This file can be used to save custom user code and 
//     won't be over-written in subsequent runs if renamed 
//     from SqlWMSProvider.txt 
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

namespace QI.BLL.WMS
{
    public partial class StockCount : BaseWMS
    {
        #region ListStockCount custom collection extensions
        public partial class ListStockCount : List<StockCount>
        {
        // your user cutom code for ListStockCount goes here
        }
        #endregion
        
        #region user content at StockCount level
        // just rename this file to StockCountDetails.cs and you're away
        // this would probably contain collection and parent objects plus static methods and any
        // other custom business logic
        #endregion



        #region Static methods

            /// <summary>
            /// Returns a collection with all StockCount
            /// </summary>
            [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
            public static ListStockCount GetStockCounts(Int64 warehouseSupplID)
            {
                return StockCount.GetStockCounts(warehouseSupplID, "", 0, BizObject.MAXROWS);
            }
            /// <summary>
            /// Returns a collection with all StockCount
            /// </summary>
            [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
            public static ListStockCount GetStockCounts(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
            {
                ListStockCount list_StockCount = null;
                string key = "WMS_StockCount_GetStockCount_" + warehouseSupplID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

                object data = BizObject.Cache[key];
                if (BaseWMS.Settings.EnableCaching && data != null)
                {
                    list_StockCount = (ListStockCount)data;
                }
                else
                {
                    list_StockCount = StockCount.GetStockCountListFromStockCountDetailsList(SiteProvider.WMS.GetStockCounts(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                    BaseWMS.CacheData(key, list_StockCount);
                }
                return list_StockCount;
            }

            /// <summary>
            /// Returns the total number of StockCount
            /// </summary>
            public static int GetStockCountsCount(Int64 warehouseSupplID)
            {
                int StockCountCount = 0;
                string key = "WMS_StockCount_GetStockCountsCount_" + warehouseSupplID.ToString();

                object data = BizObject.Cache[key];
                if (BaseWMS.Settings.EnableCaching && data != null)
                {
                    StockCountCount = (int)data;
                }
                else
                {
                    StockCountCount = SiteProvider.WMS.GetStockCountsCount(warehouseSupplID);
                    BaseWMS.CacheData(key, StockCountCount);
                }
                return StockCountCount;
            }



            /// <summary>
            /// Returns a collection with all StockCount
            /// </summary>
            [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
            public static ListStockCount GetStockCounts(DateTime CountFromDate, DateTime CountToDate, Int64 warehouseSupplID)
            {
                return StockCount.GetStockCounts(CountFromDate,CountToDate, warehouseSupplID, "", 0, BizObject.MAXROWS);
            }
            /// <summary>
            /// Returns a collection with all StockCount
            /// </summary>
            [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
            public static ListStockCount GetStockCounts(DateTime CountFromDate, DateTime CountToDate, Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
            {
                ListStockCount list_StockCount = null;
                string key = "WMS_StockCount_GetStockCount_" + CountFromDate.ToString("yyyyMMdd") + "_" + CountToDate.ToString("yyyyMMdd") + "_" + warehouseSupplID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

                object data = BizObject.Cache[key];
                if (BaseWMS.Settings.EnableCaching && data != null)
                {
                    list_StockCount = (ListStockCount)data;
                }
                else
                {
                    list_StockCount = StockCount.GetStockCountListFromStockCountDetailsList(SiteProvider.WMS.GetStockCounts(CountFromDate, CountToDate,warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                    BaseWMS.CacheData(key, list_StockCount);
                }
                return list_StockCount;
            }

            /// <summary>
            /// Returns the total number of StockCount
            /// </summary>
            public static int GetStockCountsCount(DateTime CountFromDate, DateTime CountToDate, Int64 warehouseSupplID)
            {
                int StockCountCount = 0;
                string key = "WMS_StockCount_GetStockCountsCount_" + CountFromDate.ToString("yyyyMMdd") + "_" + CountToDate.ToString("yyyyMMdd") + "_"  + warehouseSupplID.ToString();

                object data = BizObject.Cache[key];
                if (BaseWMS.Settings.EnableCaching && data != null)
                {
                    StockCountCount = (int)data;
                }
                else
                {
                    StockCountCount = SiteProvider.WMS.GetStockCountsCount(CountFromDate, CountToDate, warehouseSupplID);
                    BaseWMS.CacheData(key, StockCountCount);
                }
                return StockCountCount;
            }



            /// <summary>
            ///  Returns a collection with all StockCount by ProductID
            /// </summary>
            [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockCount GetStockCountsProductID(Int64 productSupplimentID, Int64 warehouseSupplID)
            {
                return StockCount.GetStockCountsProductID(productSupplimentID, warehouseSupplID, "", 0, BizObject.MAXROWS);
            }
            [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
            public static ListStockCount GetStockCountsProductID(Int64 productSupplimentID,Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
            {
                ListStockCount list_WMS_StockCount = null;

                string key = "WMS_StockCountGetStockCountsProductIDProductSupplimentID_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

                object data = BizObject.Cache[key];
                if (BaseWMS.Settings.EnableCaching && data != null)
                {
                    list_WMS_StockCount = (ListStockCount)data;
                }
                else
                {
                    list_WMS_StockCount = StockCount.GetStockCountListFromStockCountDetailsList(SiteProvider.WMS.GetStockCountsProductID(productSupplimentID, warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                    BaseWMS.CacheData(key, list_WMS_StockCount);
                }
                return list_WMS_StockCount;
            }

            /// <summary>
            /// Returns the total number of StockCount
            /// </summary>
        public static int GetStockCountsProductIDCount(Int64 productSupplimentID, Int64 warehouseSupplID)
            {
                int StockCountCount = 0;
                string key = "WMS_StockCountGetStockCountsProductIDProductSupplimentID_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + "Count";

                object data = BizObject.Cache[key];
                if (BaseWMS.Settings.EnableCaching && data != null)
                {
                    StockCountCount = (int)data;
                }
                else
                {
                    StockCountCount = SiteProvider.WMS.GetStockCountsProductIDCount(productSupplimentID, warehouseSupplID);
                    BaseWMS.CacheData(key, StockCountCount);
                }
                return StockCountCount;
            }
            
        #endregion
    }
}