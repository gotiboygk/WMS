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

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class StockType : BaseWMS
    {
        #region ListStockType custom collection
        public partial class ListStockType : List<StockType>
        {
            public ListStockType () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<StockType> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public StockType() 
        {
            this.Inventories = new BLL.WMS.Inventory.ListInventory();
        }

        public StockType(int stockTypeId, string stockType, int? parentID, int? updatedBy, DateTime? updatedDate, string description, bool isAllowPicking)
        {
            this.StockTypeId = stockTypeId;
            this.StockTypeProperty = stockType;
            this.ParentID = parentID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
            this.IsAllowPicking = isAllowPicking;
        }

        public StockType Clone() 
        { 
            StockType newStockType = new StockType(
                this.StockTypeId,
                this.StockTypeProperty,
                this.ParentID,
                this.UpdatedBy,
                this.UpdatedDate,
                this.Description,
                this.IsAllowPicking );
            newStockType.Inventories = this.Inventories;
            return newStockType;
        }
        #endregion

        #region properties
        private int _stockTypeId;
        public int StockTypeId
        {
            get 
            { 
                return _stockTypeId;
            }
            set 
            { 
                _stockTypeId = value; 
            }
        }

        private string _stockType;
        public string StockTypeProperty
        {
            get 
            { 
                return _stockType;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for StockTypeProperty", value, value.ToString());
                _stockType = value; 
            }
        }

        private int? _parentID;
        public int? ParentID
        {
            get 
            { 
                return _parentID;
            }
            set 
            { 
                _parentID = value; 
            }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get 
            { 
                return _updatedBy;
            }
            set 
            { 
                _updatedBy = value; 
            }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get 
            { 
                return _updatedDate;
            }
            set 
            { 
                _updatedDate = value; 
            }
        }


        private string _description;
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value;
            }
        }

        private bool _isAllowPicking = false;
        public bool IsAllowPicking
        {
            get { return _isAllowPicking; }
            set { _isAllowPicking = value; }
        }

        public string DefaultLookUpText
        {
            get { return this.StockTypeProperty; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory Inventories { get; set; }
        #endregion

        #region parent objects

        private StockType _stocktypeParentID = null;
        public StockType StockTypeByParentID
        {
            get {
                if (_stocktypeParentID == null && this.ParentID != null)
                    _stocktypeParentID = StockType.GetStockTypeByID((int)this.ParentID);
                return _stocktypeParentID;
            }
            set { }
        }

        private User _userUpdatedBy = null;
        public User UserByUpdatedBy
        {
            get {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set { }
        }

        private BLL.WMS.StockType.ListStockType _stocktypesParentID = null;
        [XmlIgnore]
        public BLL.WMS.StockType.ListStockType StockTypesByParentID
        {
            get
            {
                if (_stocktypesParentID == null && this.ParentID != null)
                    _stocktypesParentID = BLL.WMS.StockType.GetStockTypesParentID((int)this.ParentID);
                return _stocktypesParentID;
            }
        }
        #endregion

        #region child collections


        private BLL.WMS.Inventory.ListInventory _inventoriesStockTypeID = null;
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory InventoriesByStockTypeID
        {
            get
            {
                if (_inventoriesStockTypeID == null)
                    _inventoriesStockTypeID = BLL.WMS.Inventory.GetInventoriesStockTypeID(this.StockTypeId);
                return _inventoriesStockTypeID;
            }
        }

        private BLL.WMS.Inventory.ListInventory _inventoriesSubStockTypeID = null;
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory InventoriesBySubStockTypeID
        {
            get
            {
                if (_inventoriesSubStockTypeID == null)
                    _inventoriesSubStockTypeID = BLL.WMS.Inventory.GetInventoriesSubStockTypeID(this.StockTypeId);
                return _inventoriesSubStockTypeID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all StockType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockType GetStockTypes()
        {
            return StockType.GetStockTypes("", 0, BizObject.MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all StockType which has Parent ID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockType GetStockTypesWithParentID()
        {
            return StockType.GetStockTypesWithParentID("", 0, BizObject.MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all StockType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockType GetStockTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockType list_StockType = null;
            string key = "WMS_StockType_GetStockType_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_StockType = (ListStockType)data;
            }
            else
            {
                list_StockType = StockType.GetStockTypeListFromStockTypeDetailsList(SiteProvider.WMS.GetStockTypes(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_StockType);
            }
            return list_StockType;
        }

        /// <summary>
        /// Returns a collection with all StockType which has ParentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockType GetStockTypesWithParentID(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockType list_StockType = null;
            string key = "WMS_StockType_GetStockTypeNotParentID_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_StockType = (ListStockType)data;
            }
            else
            {
                list_StockType = StockType.GetStockTypeListFromStockTypeDetailsList(SiteProvider.WMS.GetStockTypesParentNotNull(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_StockType);
            }
            return list_StockType;
        }

        /// <summary>
        /// Returns the total number of StockType
        /// </summary>
        public static int GetStockTypesCount()
        {
            int StockTypeCount = 0;
            string key = "WMS_StockType_GetStockTypesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockTypeCount = (int)data;
            }
            else
            {
                StockTypeCount = SiteProvider.WMS.GetStockTypesCount();
                BaseWMS.CacheData(key, StockTypeCount);
            }
            return StockTypeCount;
        }

        /// <summary>
        /// Returns the total number of StockType
        /// </summary>
        public static int GetStockTypesWithParentIDCount()
        {
            int StockTypeCount = 0;
            string key = "WMS_StockType_GetStockTypesWithParentCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockTypeCount = (int)data;
            }
            else
            {
                StockTypeCount = SiteProvider.WMS.GetStockTypesParentNotNullCount();
                BaseWMS.CacheData(key, StockTypeCount);
            }
            return StockTypeCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all StockType by ParentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockType GetStockTypesParentID(int stockTypeId)
        {
            return StockType.GetStockTypesParentID(stockTypeId, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockType GetStockTypesParentID(int stockTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockType list_WMS_StockType = null;

            string key = "WMS_StockTypeGetStockTypesParentIDStockTypeId_" + stockTypeId.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockType = (ListStockType)data;
            }
            else
            {
                list_WMS_StockType = StockType.GetStockTypeListFromStockTypeDetailsList(SiteProvider.WMS.GetStockTypesParentID(stockTypeId, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockType);
            }
            return list_WMS_StockType;
        }

        /// <summary>
        /// Returns the total number of StockType
        /// </summary>
        public static int GetStockTypesParentIDCount(int stockTypeId)
        {
            int StockTypeCount = 0;
            string key = "WMS_StockTypeGetStockTypesParentIDStockTypeId_" + stockTypeId.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockTypeCount = (int)data;
            }
            else
            {
                StockTypeCount = SiteProvider.WMS.GetStockTypesParentIDCount(stockTypeId);
                BaseWMS.CacheData(key, StockTypeCount);
            }
            return StockTypeCount;
        }

        /// <summary>
        ///  Returns a collection with all StockType by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockType GetStockTypesUpdatedBy(int userID)
        {
            return StockType.GetStockTypesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockType GetStockTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockType list_WMS_StockType = null;

            string key = "WMS_StockTypeGetStockTypesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockType = (ListStockType)data;
            }
            else
            {
                list_WMS_StockType = StockType.GetStockTypeListFromStockTypeDetailsList(SiteProvider.WMS.GetStockTypesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockType);
            }
            return list_WMS_StockType;
        }

        /// <summary>
        /// Returns the total number of StockType
        /// </summary>
        public static int GetStockTypesUpdatedByCount(int userID)
        {
            int StockTypeCount = 0;
            string key = "WMS_StockTypeGetStockTypesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockTypeCount = (int)data;
            }
            else
            {
                StockTypeCount = SiteProvider.WMS.GetStockTypesUpdatedByCount(userID);
                BaseWMS.CacheData(key, StockTypeCount);
            }
            return StockTypeCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of StockType filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static StockType GetStockTypeByID(int stockTypeId)
        {
            StockType wMS_StockTypeByID = null;
            string key = "WMS_StockType_GetStockTypeByID_" + stockTypeId.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_StockTypeByID = (StockType)data;
            }
            else
            {
                wMS_StockTypeByID = StockType.GetStockTypeFromStockTypeDetails(SiteProvider.WMS.GetStockTypeByID(stockTypeId));
                BaseWMS.CacheData(key, wMS_StockTypeByID);
            }
            return wMS_StockTypeByID;
        }

        /// <summary>
        /// Insert a StockType and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertStockType(StockType stocktype)
        {
            int stocktypeid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master StockType
            /* 
               we plug the stocktypeid variable into 
               any child instance where StockTypeId is required
            */
            try
            {
                TransManager.BeginTransaction();

                stocktypeid = SiteProvider.WMS.InsertStockType(new StockTypeDetails(
                0,
                stocktype.StockTypeProperty,
                stocktype.ParentID,
                stocktype.UpdatedBy,
                stocktype.UpdatedDate,
                stocktype.Description,
                stocktype.IsAllowPicking));

                // insert the child Inventory
                foreach (BLL.WMS.Inventory item in stocktype.Inventories)
                {
                    InventoryDetails inventory = new InventoryDetails(
                        item.LMID,
                        item.ProductSupplimentID,
                        item.Quantity,
                        item.ReservedQuantity,
                        item.UOM,
                        item.BatchNo,
                        item.LocationID,
                        item.StockTypeID,
                        item.SubStockTypeID,
                        item.PutawayDate,
                        item.Status,
                        item.WarehouseSupplimentID,
                        item.UpdatedBy,
                        item.Updatedate,
                        item.OrderLineID,
                        item.AuditID,
                        item.LotNo,
                        item.ExpiryDate);
                    SiteProvider.WMS.InsertInventory(inventory);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_Inventory");
                BizObject.PurgeCacheItems("WMS_Inventory");
                BizObject.PurgeCacheItems("WMS_StockType");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////scope.Complete();
            /////}
            return stocktypeid;
        }

        /// <summary>
        /// Insert a StockType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertStockType(string stockTypeProperty, int? parentID, int? updatedBy, DateTime? updatedDate, string description, bool isAllowPicking)
        {
            int ret = SiteProvider.WMS.InsertStockType(new StockTypeDetails(
                0,
                stockTypeProperty,
                parentID,
                updatedBy,
                updatedDate,
                description,
                isAllowPicking));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Type),
                    updatedBy, "Stock Type", Actions.Add.ToString(),
                    "Stock Type: " + stockTypeProperty + " has been Added.");
            }

            BizObject.PurgeCacheItems("WMS_StockType");
            return ret;
        }

        /// <summary>
        /// Update a StockType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateStockType(int stockTypeId, string stockTypeProperty, int? parentID, int? updatedBy, DateTime? updatedDate, string description, bool isAllowPicking)
        {
            return StockType.UpdateStockType(new StockType(
                stockTypeId,
                stockTypeProperty,
                parentID,
                updatedBy,
                updatedDate,
                description,
                isAllowPicking));
        }

        /// <summary>
        /// Update a StockType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateStockType(StockType wMS_StockType)
        {
            bool ret = SiteProvider.WMS.UpdateStockType(new StockTypeDetails(
                wMS_StockType.StockTypeId,
                wMS_StockType.StockTypeProperty,
                wMS_StockType.ParentID,
                wMS_StockType.UpdatedBy,
                wMS_StockType.UpdatedDate,
                wMS_StockType.Description,
                wMS_StockType.IsAllowPicking));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Type),
                    wMS_StockType.UpdatedBy, "Stock Type", Actions.Update.ToString(),
                    "Stock Type: " + wMS_StockType.StockTypeProperty + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_StockType");
            return ret;
        }


        /// <summary>
        /// Delete a StockType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteStockType(int stockTypeId)
        {
            bool ret = SiteProvider.WMS.DeleteStockType(stockTypeId);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Type),
                    Globals.LoggedinUserID(), "Stock Type", Actions.Delete.ToString(),
                    String.Format("StockType# " + stockTypeId.ToString() + " has been deleted."));
            }

            BizObject.PurgeCacheItems("WMS_StockType");
            return ret;
        }

        /// <summary>
        /// Returns a StockType object filled with the data taken from the input StockTypeDetails
        /// </summary>
        private static StockType GetStockTypeFromStockTypeDetails(StockTypeDetails wMS_StockType)
        {
            return wMS_StockType != null ? new StockType(
                wMS_StockType.StockTypeId,
                wMS_StockType.StockTypeProperty,
                wMS_StockType.ParentID,
                wMS_StockType.UpdatedBy,
                wMS_StockType.UpdatedDate,
                wMS_StockType.Description,
                wMS_StockType.IsAllowPicking) : null;
        }

        /// <summary>
        /// Returns a list of StockType objects filled with the data taken from the input list of StockTypeDetails
        /// </summary>
        internal static ListStockType GetStockTypeListFromStockTypeDetailsList(StockTypeDetails.ListStockTypeDetails recordset)
        {
            ListStockType list_wMS_StockType = new ListStockType();
            recordset.ForEach(delegate(StockTypeDetails record)
            {
                list_wMS_StockType.Add(StockType.GetStockTypeFromStockTypeDetails(record));
            });
            return list_wMS_StockType;
        }
        #endregion
    }
}