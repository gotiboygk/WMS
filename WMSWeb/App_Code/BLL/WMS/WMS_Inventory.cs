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
    public partial class Inventory : BaseWMS
    {
        #region ListInventory custom collection

        public partial class ListInventory : List<Inventory>
        {
            public ListInventory() { }
        }

        private static ListInventory converter(Inventory[] objects)
        {
            ListInventory list = new ListInventory();
            foreach (Inventory obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region constructors
        public Inventory()
        {
            // this.ProductTransactions = new BLL.WMS.ProductTransaction.ListProductTransaction();
        }

        public Inventory(string lMID, Int64? productSupplimentID, int? quantity, int? reservedQuantity, int? uOM, string batchNo, Int64? locationID, int? stockTypeID, int? subStockTypeID, DateTime? putawayDate, string status, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedate, Int64? orderlineID, Int64? auditID, string lotNo, DateTime? expiryDate)
        {
            this.LMID = lMID;
            this.ProductSupplimentID = productSupplimentID;
            this.Quantity = quantity;
            this.ReservedQuantity = reservedQuantity;
            this.UOM = uOM;
            this.BatchNo = batchNo;
            this.LocationID = locationID;
            this.StockTypeID = stockTypeID;
            this.SubStockTypeID = subStockTypeID;
            this.PutawayDate = putawayDate;
            this.Status = status;
            this.WarehouseSupplimentID = warehouseSupplimentID;
            this.UpdatedBy = updatedBy;
            this.Updatedate = updatedate;
            this.OrderLineID = orderlineID;
            this.AuditID = auditID;
            this.LotNo = lotNo;
            this.ExpiryDate = expiryDate;
        }

        public Inventory Clone()
        {
            Inventory newInventory = new Inventory(
                this.LMID,
                this.ProductSupplimentID,
                this.Quantity,
                this.ReservedQuantity,
                this.UOM,
                this.BatchNo,
                this.LocationID,
                this.StockTypeID,
                this.SubStockTypeID,
                this.PutawayDate,
                this.Status,
                this.WarehouseSupplimentID,
                this.UpdatedBy,
                this.Updatedate,
                this.OrderLineID,
                this.AuditID,
                this.LotNo,
                this.ExpiryDate);
            // newInventory.ProductTransactions = this.ProductTransactions;
            return newInventory;
        }
        #endregion


        #region Inventory


        public static Inventory.ListInventory GetInventories(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventories(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesCount()
        {
            return WMSServiceProxy.GetInventoriesCount();
        }



        public static Inventory.ListInventory GetInventoriesLocationID(Int64 locationID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesLocationID(locationID, CheckOnlyAvailableInventory, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesLocationIDCount(Int64 locationID, bool CheckOnlyAvailableInventory)
        {
            return WMSServiceProxy.GetInventoriesLocationIDCount(locationID, CheckOnlyAvailableInventory);
        }


        /// <summary>
        ///  Returns a collection with all Inventory by OrderlineID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesOrderlineID(Int64 orderlineID)
        {
            return Inventory.GetInventoriesOrderlineID(orderlineID, false, "", 0, BizObject.MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all Inventory by OrderlineID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesOrderlineID(Int64 orderlineID, bool CheckOnlyAvailableInventory)
        {
            return Inventory.GetInventoriesOrderlineID(orderlineID, CheckOnlyAvailableInventory, "", 0, BizObject.MAXROWS);
        }
        public static Inventory.ListInventory GetInventoriesOrderlineID(Int64 orderlineID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesOrderlineID(orderlineID, CheckOnlyAvailableInventory, sortExpression, startRowIndex, maximumRows));
        }


        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesOrderlineIDCount(Int64 orderlineID, bool CheckOnlyAvailableInventory)
        {
            return WMSServiceProxy.GetInventoriesOrderlineIDCount(orderlineID, CheckOnlyAvailableInventory);
        }



        public static Inventory.ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesProductSupplimentID(productSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetInventoriesProductSupplimentIDCount(productSupplimentID);
        }


        public static Inventory.ListInventory GetInventoriesStockTypeID(int stockTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesStockTypeID(stockTypeId, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesStockTypeIDCount(int stockTypeId)
        {
            return GetInventoriesStockTypeIDCount(stockTypeId);
        }



        public static Inventory.ListInventory GetInventoriesSubStockTypeID(int stockTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesSubStockTypeID(stockTypeId, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesSubStockTypeIDCount(int stockTypeId)
        {
            return WMSServiceProxy.GetInventoriesSubStockTypeIDCount(stockTypeId);
        }


        /// <summary>
        ///  Returns a collection with all Inventory by AuditID
        /// </summary>

        public static Inventory.ListInventory GetInventoriesAuditID(int auditID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesAuditID(auditID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesAuditIDCount(int auditID)
        {
            return WMSServiceProxy.GetInventoriesAuditIDCount(auditID);
        }

        /// <summary>
        ///  Returns a collection with all Inventory by UOM
        /// </summary>

        public static Inventory.ListInventory GetInventoriesUOM(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesUOM(uOMID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesUOMCount(int uOMID)
        {
            return WMSServiceProxy.GetInventoriesUOMCount(uOMID);
        }

        /// <summary>
        ///  Returns a collection with all Inventory by UpdatedBy
        /// </summary>

        public static Inventory.ListInventory GetInventoriesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetInventoriesUpdatedByCount(userID);
        }

        public static Inventory.ListInventory GetInventoriesWarehouseSupplimentID(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string status)
        {

            return GetInventoriesWarehouseSupplimentID(warehouseSupplID, CheckOnlyAvailableInventory, status, "", 0, MAXROWS);
        }

        public static Inventory.ListInventory GetInventoriesWarehouseSupplimentID(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string status, string sortExpression, int startRowIndex, int maximumRows)
        {

            return converter(WMSServiceProxy.GetInventoriesWarehouseSupplimentID(warehouseSupplID, CheckOnlyAvailableInventory, status, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesWarehouseSupplimentIDCount(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string status)
        {
            return GetInventoriesWarehouseSupplimentIDCount(warehouseSupplID, CheckOnlyAvailableInventory, status);
        }


        /// <summary>
        /// Returns an object of Inventory filtered by id
        /// </summary>

        public static Inventory GetInventoryByID(string lMID)
        {
            return WMSServiceProxy.GetInventoryByID(lMID);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertInventory(string lMID, Int64? productSupplimentID, int? quantity, int? reservedQuantity, int? uOM, string batchNo, Int64? locationID, int? stockTypeID, int? subStockTypeID, DateTime? putawayDate, string status, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedate, Int64? orderLineID, Int64? auditID, string lotNo, DateTime? expiryDate)
        {
            Inventory inventory = new Inventory();
            inventory.LMID = lMID;
            inventory.ProductSupplimentID = productSupplimentID;
            inventory.Quantity = quantity;
            inventory.ReservedQuantity = reservedQuantity;
            inventory.UOM = uOM;
            inventory.BatchNo = batchNo;
            inventory.LocationID = locationID;
            inventory.StockTypeID = stockTypeID;
            inventory.SubStockTypeID = subStockTypeID;
            inventory.PutawayDate = putawayDate;
            inventory.Status = status;
            inventory.WarehouseSupplimentID = warehouseSupplimentID;
            inventory.UpdatedBy = updatedBy;
            inventory.Updatedate = updatedate;
            inventory.OrderLineID = orderLineID;
            inventory.AuditID = auditID;
            inventory.LotNo = lotNo;
            inventory.ExpiryDate = expiryDate;

            return InsertInventory(inventory);
        }


        /// <summary>
        /// Insert a Inventory
        /// </summary>        
        public static int InsertInventory(Inventory inventory)
        {
            return WMSServiceProxy.InsertInventory(inventory);
        }


        /// <summary>
        /// Update a Inventory
        /// </summary>

        public static bool UpdateInventory(Inventory wMS_Inventory)
        {
            return WMSServiceProxy.UpdateInventory(wMS_Inventory);
        }

        /// <summary>
        /// Update a Inventory
        /// </summary>

        public static bool UpdateInventory(string lMID, int UpdatableQuantity, int UpdatableReservedQuantity, int updatedBy, DateTime updatedate)
        {
            return WMSServiceProxy.UpdateInventoryQty(lMID, UpdatableQuantity, UpdatableReservedQuantity, updatedBy, updatedate);
        }

        /// <summary>
        /// Delete a Inventory
        /// </summary>

        public static bool DeleteInventory(string lMID)
        {
            return WMSServiceProxy.DeleteInventory(lMID);
        }



        #region Custom Inventory

        public static Inventory.ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return GetInventoriesProductSupplimentID(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory, "", 0, MAXROWS);
        }


        public static Inventory.ListInventory GetInventoriesProductSupplimentIDNew(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {            
            return converter(WMSServiceProxy.GetInventoriesProductSupplimentIDwarehouseSupplIDNew(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        ///  Returns a collection with all Inventory by ProductSupplimentID
        /// </summary>
        public static Inventory.ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesProductSupplimentIDwarehouseSupplID(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, startRowIndex, maximumRows));
        }


        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return WMSServiceProxy.GetInventoriesProductSupplimentIDwarehouseSupplIDCount(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory);
        }

        public static int GetInventoriesProductSupplimentIDNewCount(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return WMSServiceProxy.GetInventoriesProductSupplimentIDwarehouseSupplIDNewCount(productSupplimentID, warehouseSupplID, CheckOnlyAvailableInventory);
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
            return WMSServiceProxy.GetCurrentAvailableProductStock(productSupplimentID, warehouseSupplID, IsReservedIncluded, isSOPickup);
        }

        /// <summary>
        /// Returns the Current Reserve Stock of the Specified Product with specified status
        /// </summary>
        public static int GetCurrentAvailableReserveProductQty(long productSupplimentID, long warehouseSupplID, string status)
        {
            return WMSServiceProxy.GetCurrentAvailableReserveProductQty(productSupplimentID, warehouseSupplID, status);
        }

        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>        
        public static Inventory.ListInventory GetInventories(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return GetInventories(warehouseSupplID, CheckOnlyAvailableInventory, "", 0, MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>        
        public static Inventory.ListInventory GetInventories(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesWarehouseSupplID(warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, startRowIndex, maximumRows));
        }


        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesCount(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return WMSServiceProxy.GetInventoriesWarehouseSupplIDCount(warehouseSupplID, CheckOnlyAvailableInventory);
        }


        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>

        public static Inventory.ListInventory GetInventories(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesLocationWarehouseID(FromLocationID, ToLocationID, warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesCount(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return WMSServiceProxy.GetInventoriesLocationWarehouseIDCount(FromLocationID, ToLocationID, warehouseSupplID, CheckOnlyAvailableInventory);
        }



        public static Inventory.ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity, bool isReservedQtyIncluded, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesProductSupplimentIDWarehoudIDMinimum(productSupplimentID, warehouseSupplID, MinQuantity, isReservedQtyIncluded, sortExpression, startRowIndex, maximumRows));
        }


        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID, Int64 warehouseSupplID, int MinQuantity, bool isReservedQtyIncluded, bool isSpecialCase)
        {
            return WMSServiceProxy.GetInventoriesProductSupplimentIDWarehoudIDMinimumCount(productSupplimentID, warehouseSupplID, MinQuantity, isReservedQtyIncluded, isSpecialCase);
        }



        /// <summary>
        ///  Returns a collection with all Inventory by StockTypeID
        /// </summary>

        public static Inventory.ListInventory GetInventoriesStockTypeID(int stockTypeId, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetInventoriesStockTypeIDWarehouseID(stockTypeId, warehouseSupplID, CheckOnlyAvailableInventory, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>

        public static int GetInventoriesStockTypeIDCount(int stockTypeId, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return WMSServiceProxy.GetInventoriesStockTypeIDWarehouseIDCount(stockTypeId, warehouseSupplID, CheckOnlyAvailableInventory);
        }


        #endregion

        #endregion
    }
}