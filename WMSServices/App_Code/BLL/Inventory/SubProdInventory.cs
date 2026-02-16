//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.Inventory
{
    public partial class SubProdInventory : BaseInventory
    {
        #region ListSubProdInventory custom collection
        public partial class ListSubProdInventory : List<SubProdInventory>
        {
            public ListSubProdInventory () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<SubProdInventory> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public SubProdInventory() 
        {
        }

        public SubProdInventory(string subProdCode, int warehouseID, decimal currentQuantity, decimal reserveQuantity, Int64? defectQuantity, decimal? repairQuantity, string measureUnit, DateTime? dateCreated, decimal? pendingQty, decimal? rPendingQty)
        {
            this.SubProdCode = subProdCode;
            this.WarehouseID = warehouseID;
            this.CurrentQuantity = currentQuantity;
            this.ReserveQuantity = reserveQuantity;
            this.DefectQuantity = defectQuantity;
            this.RepairQuantity = repairQuantity;
            this.MeasureUnit = measureUnit;
            this.DateCreated = dateCreated;
            this.PendingQty = pendingQty;
            this.RPendingQty = rPendingQty;
        }

        public SubProdInventory Clone() 
        { 
            SubProdInventory newSubProdInventory = new SubProdInventory(
                this.SubProdCode,
                this.WarehouseID,
                this.CurrentQuantity,
                this.ReserveQuantity,
                this.DefectQuantity,
                this.RepairQuantity,
                this.MeasureUnit,
                this.DateCreated,
                this.PendingQty,
                this.RPendingQty);
            return newSubProdInventory;
        }
        #endregion

        #region properties
        private string _subProdCode;
        public string SubProdCode
        {
            get 
            { 
                return _subProdCode;
            }
            set 
            { 
                if (value != null && value.Length > 13)
                    throw new ArgumentOutOfRangeException("Invalid value for SubProdCode", value, value.ToString());
                _subProdCode = value; 
            }
        }

        private int _warehouseID;
        public int WarehouseID
        {
            get 
            { 
                return _warehouseID;
            }
            set 
            { 
                _warehouseID = value; 
            }
        }

        private decimal _currentQuantity;
        public decimal CurrentQuantity
        {
            get 
            { 
                return _currentQuantity;
            }
            set 
            { 
                _currentQuantity = value; 
            }
        }

        private decimal _reserveQuantity;
        public decimal ReserveQuantity
        {
            get 
            { 
                return _reserveQuantity;
            }
            set 
            { 
                _reserveQuantity = value; 
            }
        }

        private Int64? _defectQuantity;
        public Int64? DefectQuantity
        {
            get 
            { 
                return _defectQuantity;
            }
            set 
            { 
                _defectQuantity = value; 
            }
        }

        private decimal? _repairQuantity;
        public decimal? RepairQuantity
        {
            get 
            { 
                return _repairQuantity;
            }
            set 
            { 
                _repairQuantity = value; 
            }
        }

        private string _measureUnit;
        public string MeasureUnit
        {
            get 
            { 
                return _measureUnit;
            }
            set 
            { 
                if (value != null && value.Length > 10)
                    throw new ArgumentOutOfRangeException("Invalid value for MeasureUnit", value, value.ToString());
                _measureUnit = value; 
            }
        }

        private DateTime? _dateCreated;
        public DateTime? DateCreated
        {
            get 
            { 
                return _dateCreated;
            }
            set 
            { 
                _dateCreated = value; 
            }
        }

        private decimal? _pendingQty;
        public decimal? PendingQty
        {
            get 
            { 
                return _pendingQty;
            }
            set 
            { 
                _pendingQty = value; 
            }
        }

        private decimal? _rPendingQty;
        public decimal? RPendingQty
        {
            get 
            { 
                return _rPendingQty;
            }
            set 
            { 
                _rPendingQty = value; 
            }
        }

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all SubProdInventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListSubProdInventory GetSubProdInventories()
        {
            return SubProdInventory.GetSubProdInventories("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all SubProdInventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListSubProdInventory GetSubProdInventories(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListSubProdInventory list_SubProdInventory = null;
            string key = "Inventory_SubProdInventory_GetSubProdInventory_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_SubProdInventory = (ListSubProdInventory)data;
            }
            else
            {
                list_SubProdInventory = SubProdInventory.GetSubProdInventoryListFromSubProdInventoryDetailsList(SiteProvider.Inventory.GetSubProdInventories(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_SubProdInventory);
            }
            return list_SubProdInventory;
        }

        /// <summary>
        /// Returns the total number of SubProdInventory
        /// </summary>
        public static int GetSubProdInventoriesCount()
        {
            int SubProdInventoryCount = 0;
            string key = "Inventory_SubProdInventory_GetSubProdInventoriesCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                SubProdInventoryCount = (int)data;
            }
            else
            {
                SubProdInventoryCount = SiteProvider.Inventory.GetSubProdInventoriesCount();
                BaseInventory.CacheData(key, SubProdInventoryCount);
            }
            return SubProdInventoryCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of SubProdInventory filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static SubProdInventory GetSubProdInventoryByID(string subProdCode, int warehouseID)
        {
            SubProdInventory subProdInventoryByID = null;
            string key = "Inventory_SubProdInventory_GetSubProdInventoryByID_" + subProdCode.ToString() + "_" + warehouseID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                subProdInventoryByID = (SubProdInventory)data;
            }
            else
            {
                subProdInventoryByID = SubProdInventory.GetSubProdInventoryFromSubProdInventoryDetails(SiteProvider.Inventory.GetSubProdInventoryByID(subProdCode, warehouseID));
                BaseInventory.CacheData(key, subProdInventoryByID);
            }
            return subProdInventoryByID;
        }
        
        
        /// <summary>
        /// Insert a SubProdInventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSubProdInventory(string subProdCode, int warehouseID, decimal currentQuantity, decimal reserveQuantity, Int64? defectQuantity, decimal? repairQuantity, string measureUnit, DateTime? dateCreated, decimal? pendingQty, decimal? rPendingQty)
        {
            int ret = SiteProvider.Inventory.InsertSubProdInventory(new SubProdInventoryDetails(
                subProdCode,
                warehouseID,
                currentQuantity,
                reserveQuantity,
                defectQuantity,
                repairQuantity,
                measureUnit,
                dateCreated,
                pendingQty,
                rPendingQty));

            BizObject.PurgeCacheItems("Inventory_SubProdInventory");
            return ret;
        }
        
        /// <summary>
        /// Update a SubProdInventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateSubProdInventory(string subProdCode, int warehouseID, decimal currentQuantity, decimal reserveQuantity, Int64? defectQuantity, decimal? repairQuantity, string measureUnit, DateTime? dateCreated, decimal? pendingQty, decimal? rPendingQty)
        {
            return SubProdInventory.UpdateSubProdInventory(new SubProdInventory(
                subProdCode,
                warehouseID,
                currentQuantity,
                reserveQuantity,
                defectQuantity,
                repairQuantity,
                measureUnit,
                dateCreated,
                pendingQty,
                rPendingQty));
        }

        /// <summary>
        /// Update a SubProdInventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateSubProdInventory(SubProdInventory subProdInventory)
        {
            bool ret = SiteProvider.Inventory.UpdateSubProdInventory(new SubProdInventoryDetails(
                subProdInventory.SubProdCode,
                subProdInventory.WarehouseID,
                subProdInventory.CurrentQuantity,
                subProdInventory.ReserveQuantity,
                subProdInventory.DefectQuantity,
                subProdInventory.RepairQuantity,
                subProdInventory.MeasureUnit,
                subProdInventory.DateCreated,
                subProdInventory.PendingQty,
                subProdInventory.RPendingQty));

            BizObject.PurgeCacheItems("Inventory_SubProdInventory");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a SubProdInventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteSubProdInventory(string subProdCode, int warehouseID)
        {
            bool ret = SiteProvider.Inventory.DeleteSubProdInventory(subProdCode, warehouseID);

            BizObject.PurgeCacheItems("Inventory_SubProdInventory");
            return ret;
        }

        /// <summary>
        /// Returns a SubProdInventory object filled with the data taken from the input SubProdInventoryDetails
        /// </summary>
        private static SubProdInventory GetSubProdInventoryFromSubProdInventoryDetails(SubProdInventoryDetails subProdInventory)
        {
            return subProdInventory != null ? new SubProdInventory(
                subProdInventory.SubProdCode,
                subProdInventory.WarehouseID,
                subProdInventory.CurrentQuantity,
                subProdInventory.ReserveQuantity,
                subProdInventory.DefectQuantity,
                subProdInventory.RepairQuantity,
                subProdInventory.MeasureUnit,
                subProdInventory.DateCreated,
                subProdInventory.PendingQty,
                subProdInventory.RPendingQty) : null;
        }

        /// <summary>
        /// Returns a list of SubProdInventory objects filled with the data taken from the input list of SubProdInventoryDetails
        /// </summary>
        internal static ListSubProdInventory GetSubProdInventoryListFromSubProdInventoryDetailsList(SubProdInventoryDetails.ListSubProdInventoryDetails recordset)
        {
            ListSubProdInventory list_subProdInventory = new ListSubProdInventory();
            recordset.ForEach(delegate(SubProdInventoryDetails record)
            {
                list_subProdInventory.Add(SubProdInventory.GetSubProdInventoryFromSubProdInventoryDetails(record));
            });
            return list_subProdInventory;
        }
        #endregion
    }
}