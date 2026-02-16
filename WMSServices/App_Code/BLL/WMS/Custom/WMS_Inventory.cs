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

namespace QI.BLL.WMS
{
    public partial class Inventory : BaseWMS
    {
        #region ListInventory custom collection extensions
        public partial class ListInventory : List<Inventory>
        {
        // your user cutom code for ListInventory goes here
        }
        #endregion
        
        #region user content at Inventory level
        // just rename this file to InventoryDetails.cs and you're away
        // this would probably contain collection and parent objects plus static methods and any
        // other custom business logic

        /// <summary>
        ///  Returns a collection with all Inventory by ProductSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID)
        {
            return Inventory.GetInventoriesProductSupplimentID(productSupplimentID, warehouseSupplID, false, "", 0, BizObject.MAXROWS);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return Inventory.GetInventoriesProductSupplimentID(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory, "", 0, BizObject.MAXROWS);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentID_" + CheckOnlyAvailableInventory.ToString() + "_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesProductSupplimentID(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesProductSupplimentIDNew(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentIDNew_" + CheckOnlyAvailableInventory.ToString() + "_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesProductSupplimentIDNew(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

         /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID, Int64 warehouseSupplID)
        {
            return GetInventoriesProductSupplimentIDCount(productSupplimentID, warehouseSupplID, false);
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentID_" + CheckOnlyAvailableInventory.ToString() + "_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesProductSupplimentIDCount(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesProductSupplimentIDNewCount(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentIDNew_" + CheckOnlyAvailableInventory.ToString() + "_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesProductSupplimentIDNewCount(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        public static int GetCurrentAvailableProductStock(Int64 productSupplimentID, Int64 warehouseSupplID, bool IsReservedIncluded)
        {
            return GetCurrentAvailableProductStock(productSupplimentID, warehouseSupplID, IsReservedIncluded, false);
        }

        /// <summary>
        /// Returns the Current Available Stock of the Specified Product
        /// </summary>
        public static int GetCurrentAvailableProductStock(Int64 productSupplimentID, Int64 warehouseSupplID, bool IsReservedIncluded, bool isSOPickup)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetCurrentAvailableProductStockProductSupplimentID_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + IsReservedIncluded.ToString() + "_" + isSOPickup.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetCurrentAvailableProductQty(productSupplimentID, warehouseSupplID, IsReservedIncluded, isSOPickup);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        /// <summary>
        /// Returns the Current Reserve Stock of the Specified Product with specified status
        /// </summary>
        public static int GetCurrentAvailableReserveProductQty(long productSupplimentID, long warehouseSupplID, string status)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetCurrentAvailableReserveProductQty_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + status.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetCurrentAvailableReserveProductQty(productSupplimentID, warehouseSupplID, status);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
       }

        public static int GetCurrentAvailableReserveProductSubContractQty(long productSupplimentID, long warehouseSupplID, string status, string stocktype)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetCurrentAvailableReserveProductSubContractQty_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + status.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetCurrentAvailableReserveProductSubContractQty(productSupplimentID, warehouseSupplID, status, stocktype);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }
        /// <summary>
        ///  Inventory based on search fields
        /// </summary>
        /// <param name="productSupplimentID"></param>
        /// <param name="warehouseSupplID"></param>
        /// <param name="isReservedQtyIncluded">Null-> Qty +reserve, True->  Reserved Qty Only, False -> NonReserved Qty</param>
        /// <param name="lotNo"></param>
        /// <param name="batchNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static int GetInventory4Report(long productSupplimentID, long warehouseSupplID, bool? isReservedQtyIncluded, string lotNo, string batchNo, string status)
        {
            int InventoryCount = 0;
            string key = "WMS_GetInventory4Report_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + isReservedQtyIncluded.ToString() + "_" + lotNo + "_" + batchNo + "_" + status;

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    InventoryCount = (int)data;
            //}
            //else
            //{
                InventoryCount = SiteProvider.WMS.GetInventory4Report(productSupplimentID, warehouseSupplID, isReservedQtyIncluded, lotNo, batchNo, status);
                BaseWMS.CacheData(key, InventoryCount);
            //}
            return InventoryCount;
        }

        public static int GetInventory4ReportSubContract(long productSupplimentID, long warehouseSupplID, bool? isReservedQtyIncluded, string lotNo, string batchNo, string status, string stocktype)
        {
            int InventoryCount = 0;
            string key = "WMS_GetInventory4ReportSubContract_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + isReservedQtyIncluded.ToString() + "_" + lotNo + "_" + batchNo + "_" + status;

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    InventoryCount = (int)data;
            //}
            //else
            //{
                InventoryCount = SiteProvider.WMS.GetInventory4ReportSubContract(productSupplimentID, warehouseSupplID, isReservedQtyIncluded, lotNo, batchNo, status, stocktype);
                BaseWMS.CacheData(key, InventoryCount);
            //}
            return InventoryCount;
        }


        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventories(Int64 warehouseSupplID)
        {
            return Inventory.GetInventories(warehouseSupplID, true, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventories(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return Inventory.GetInventories(warehouseSupplID, CheckOnlyAvailableInventory, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventories( Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            if (String.IsNullOrEmpty(sortExpression))
                sortExpression = "PutawayDate ASC";

            ListInventory list_Inventory = null;
            string key = "WMS_Inventory_GetInventory_" + warehouseSupplID.ToString() + "_" + CheckOnlyAvailableInventory.ToString() +"_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Inventory = (ListInventory)data;
            }
            else
            {
                list_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventories(warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Inventory);
            }
            return list_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesCount(Int64 warehouseSupplID)
        {
            return GetInventoriesCount(warehouseSupplID, true);
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesCount(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            int InventoryCount = 0;
            string key = "WMS_Inventory_GetInventoriesCount_" + warehouseSupplID.ToString() + "_" + CheckOnlyAvailableInventory.ToString() ;

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesCount(warehouseSupplID, CheckOnlyAvailableInventory);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }



        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventories(Int64  FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return Inventory.GetInventories(FromLocationID, ToLocationID, warehouseSupplID, CheckOnlyAvailableInventory, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventories(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            if (String.IsNullOrEmpty(sortExpression))
                sortExpression = "PutawayDate ASC";

            ListInventory list_Inventory = null;
            string key = "WMS_Inventory_GetInventory_" + FromLocationID.ToString() + "_" + ToLocationID.ToString() + "_" + warehouseSupplID.ToString() + "_" + CheckOnlyAvailableInventory.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Inventory = (ListInventory)data;
            }
            else
            {
                list_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventories(FromLocationID, ToLocationID, warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Inventory);
            }
            return list_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesCount(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID)
        {
            return GetInventoriesCount(FromLocationID, ToLocationID,warehouseSupplID, true);
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesCount(Int64 FromLocationID, Int64 ToLocationID,Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            int InventoryCount = 0;
            string key = "WMS_Inventory_GetInventoriesCount_" + FromLocationID.ToString() + "_" + ToLocationID.ToString() + "_" + warehouseSupplID.ToString() + "_" + CheckOnlyAvailableInventory.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesCount(FromLocationID, ToLocationID, warehouseSupplID, CheckOnlyAvailableInventory);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }


        /// <summary>
        ///  Returns a collection with all Inventory by ProductSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity)
        {
            return Inventory.GetInventoriesProductSupplimentID(productSupplimentID, warehouseSupplID,MinQuantity, false, "", 0, BizObject.MAXROWS);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity, bool isReservedQtyIncluded)
        {
            return Inventory.GetInventoriesProductSupplimentID(productSupplimentID, warehouseSupplID, MinQuantity, isReservedQtyIncluded, "", 0, BizObject.MAXROWS);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity, bool isReservedQtyIncluded, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentID_" + isReservedQtyIncluded.ToString() + "_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + MinQuantity.ToString() +"_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesProductSupplimentID(productSupplimentID, warehouseSupplID, MinQuantity, isReservedQtyIncluded, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }


        // Added bu Cathy - 15 Jun 2012 (Remove logic for Custom Kit)
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesProductSupplimentIDForStockTransfer(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity, bool isReservedQtyIncluded, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentID_" + isReservedQtyIncluded.ToString() + "_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + MinQuantity.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesProductSupplimentIDForStockTransfer(productSupplimentID, warehouseSupplID, MinQuantity, isReservedQtyIncluded, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        //   Revisions -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //   Added by Jason on Jan-18-2012
        #region New function for New Shipment page to get InventoriesProductSupplimentID , add by Jason on Jan-18-2012
        /// <summary>
        /// Get InventoriesProductSupplimentID for New Shipment
        /// </summary>
        /// <param name="productSupplimentID"></param>
        /// <param name="warehouseSupplID"></param>
        /// <param name="MinQuantity"></param>
        /// <param name="isReservedQtyIncluded"></param>
        /// <param name="sortExpression"></param>
        /// <param name="startRowIndex"></param>
        /// <param name="maximumRows"></param>
        /// <returns></returns>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesProductSupplimentIDForNewShipment(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity, bool isReservedQtyIncluded, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentID_" + isReservedQtyIncluded.ToString() + "_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + MinQuantity.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesProductSupplimentIDForNewShipment(productSupplimentID, warehouseSupplID, MinQuantity, isReservedQtyIncluded, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }
        #endregion
        //   End Revisions ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity)
        {
            return GetInventoriesProductSupplimentIDCount(productSupplimentID, warehouseSupplID, MinQuantity , false, false);
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity, bool isReservedQtyIncluded, bool isSpecialCase)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentID_" + isReservedQtyIncluded.ToString() + "_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + MinQuantity.ToString() + "_" + isSpecialCase.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesProductSupplimentIDCount(productSupplimentID, warehouseSupplID, MinQuantity, isReservedQtyIncluded, isSpecialCase );
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }



        /// <summary>
        ///  Returns a collection with all Inventory by StockTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesStockTypeID(int stockTypeId, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return Inventory.GetInventoriesStockTypeID(stockTypeId, warehouseSupplID, CheckOnlyAvailableInventory, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesStockTypeID(int stockTypeId,Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesStockTypeIDStockTypeId_" + stockTypeId.ToString() + "_" + warehouseSupplID.ToString() +"_" + CheckOnlyAvailableInventory.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesStockTypeID(stockTypeId, warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesStockTypeIDCount(int stockTypeId, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesStockTypeIDStockTypeId_" + stockTypeId.ToString()+ "_" + warehouseSupplID.ToString() +"_" + CheckOnlyAvailableInventory.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesStockTypeIDCount(stockTypeId, warehouseSupplID, CheckOnlyAvailableInventory);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        //James 2011-06-03
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesProductSupplimentIDWithCustomKit(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity, bool isReservedQtyIncluded, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentID_" + isReservedQtyIncluded.ToString() + "_" + warehouseSupplID.ToString() + "_" + productSupplimentID.ToString() + "_" + MinQuantity.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesProductSupplimentIDWithCustomKit(productSupplimentID, warehouseSupplID, MinQuantity, isReservedQtyIncluded, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        #endregion
    }
}