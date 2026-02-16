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
using System.Transactions;
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    public partial class ProductSuppliment : BaseWMS
    {
        #region ListProductSuppliment custom collection extensions
        public partial class ListProductSuppliment : List<ProductSuppliment>
        {
        // your user cutom code for ListProductSuppliment goes here
        }
        #endregion
        
        #region user content at ProductSuppliment level
        // just rename this file to ProductSupplimentDetails.cs and you're away
        // this would probably contain collection and parent objects plus static methods and any
        // other custom business logic


        /// <summary>
        /// Updates Product Suppliment from QNDB Product details
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static int UpdateProductSupplimentFromQNDB()
        {
            int ret = 0; // SiteProvider.WMS.UpdateProductSupplimentFromQNDB(); 

            QI.BLL.Inventory.Product.ListProduct products = QI.BLL.Inventory.Product.GetProductsFromQNDB();

           ///// using (TransactionScope scope = new TransactionScope())
            ///// {
            try
            {
                TransManager.BeginTransaction();
                foreach (QI.BLL.Inventory.Product product in products)
                {
                    ProductSuppliment.InsertProductSuppliment(product.ProdCode, product.ProdName, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, Globals.GetUniqueKey(12), null,null, null, null, null,null, null, null, true, null, null, null, null);
                }
                TransManager.CommitTransaction();
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
                /////scope.Complete();
           ///// }  

            BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            return ret;
        }

        

        /// <summary>
        /// Returns an object of ProductSuppliment filtered by code
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ProductSuppliment GetProductSupplimentByCode(string ProductCode)
        {
            ProductSuppliment wMS_ProductSupplimentByID = null;
            string key = "WMS_ProductSuppliment_GetProductSupplimentByCode_" + ProductCode;

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_ProductSupplimentByID = (ProductSuppliment)data;
            }
            else
            {
                wMS_ProductSupplimentByID = ProductSuppliment.GetProductSupplimentFromProductSupplimentDetails(SiteProvider.WMS.GetProductSupplimentByCode(ProductCode));
                BaseWMS.CacheData(key, wMS_ProductSupplimentByID);
            }
            return wMS_ProductSupplimentByID;
        }



        /// <summary>
        /// Returns the total number of Inventory based on specified product and warehouse
        /// </summary>
        public static int GetProductCurrentStock(Int64 ProductSupplementID, Int64 WarehouseSupplementID, bool IsReservedStockIncluded)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductCurrentStockProductID_" + ProductSupplementID.ToString() + "_" + WarehouseSupplementID.ToString() + "_" + IsReservedStockIncluded.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductCurrentStock(ProductSupplementID, IsReservedStockIncluded, WarehouseSupplementID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }

        /// <summary>
        /// Returns the total number of Inventory based on specified product and warehouse
        /// </summary>
        public static int GetProductCurrentReservedStock(Int64 ProductSupplementID, Int64 WarehouseSupplementID)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductCurrentReservedStockProductID_" + ProductSupplementID.ToString() + "_" + WarehouseSupplementID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductCurrentReservedStock(ProductSupplementID, WarehouseSupplementID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }

        /// <summary>
        /// Products based on supplied Inventory related search
        /// </summary>
        /// <param name="productSupplimentID"></param>
        /// <param name="warehouseSupplID"></param>
        /// <param name="lotNo"></param>
        /// <param name="batchNo"></param>
        /// <param name="status">Inventory Status</param>
        /// <returns></returns>
        public static  ProductSuppliment.ListProductSuppliment GetProductInventory4Report(long? productSupplimentID, long warehouseSupplID, string lotNo, string batchNo, string status)
        {
            ListProductSuppliment list_ProductSuppliment = null;
            string key = "WMS_ProductSuppliment_GetProductInventory4Report_" + productSupplimentID.ToString() + "_" + warehouseSupplID.ToString() + "_" + lotNo + "_" + batchNo + "_" + status;

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductInventory4Report(productSupplimentID, warehouseSupplID, lotNo, batchNo, status));
                BaseWMS.CacheData(key, list_ProductSuppliment);
            }
            return list_ProductSuppliment;
        }
     

        #endregion


        
    }
}