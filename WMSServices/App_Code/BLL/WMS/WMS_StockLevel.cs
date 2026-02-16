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
    public partial class StockLevel : BaseWMS
    {
        #region ListStockLevel custom collection
        public partial class ListStockLevel : List<StockLevel>
        {
            public ListStockLevel () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<StockLevel> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public StockLevel() 
        {
        }

        public StockLevel(Int64 productID, Int64 warehouseID, int qtyLevel, int? alertTypeID, int? updatedBy, DateTime? updatedDate)
        {
            this.ProductID = productID;
            this.WarehouseID = warehouseID;
            this.QtyLevel = qtyLevel;
            this.AlertTypeID = alertTypeID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public StockLevel Clone() 
        { 
            StockLevel newStockLevel = new StockLevel(
                this.ProductID,
                this.WarehouseID,
                this.QtyLevel,
                this.AlertTypeID,
                this.UpdatedBy,
                this.UpdatedDate);
            return newStockLevel;
        }
        #endregion

        #region properties
        private Int64 _productID;
        public Int64 ProductID
        {
            get 
            { 
                return _productID;
            }
            set 
            { 
                _productID = value; 
            }
        }

        private Int64 _warehouseID;
        public Int64 WarehouseID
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

        private int _qtyLevel;
        public int QtyLevel
        {
            get 
            { 
                return _qtyLevel;
            }
            set 
            { 
                _qtyLevel = value; 
            }
        }

        private int? _alertTypeID;
        public int? AlertTypeID
        {
            get 
            { 
                return _alertTypeID;
            }
            set 
            { 
                _alertTypeID = value; 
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
        

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects

        private AlertType _alerttypeAlertTypeID = null;
        public AlertType AlertTypeByAlertTypeID
        {
            get {
                if (_alerttypeAlertTypeID == null && this.AlertTypeID != null)
                    _alerttypeAlertTypeID = AlertType.GetAlertTypeByID((int)this.AlertTypeID);
                return _alerttypeAlertTypeID;
            }
            set { }
        }


        private User _userUpdatedBy = null;
       public User UserByUpdatedBy
        {
            get
            {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set { }
        }


        private WarehouseSuppliment _warehousesupplimentWarehouseID = null;
        public WarehouseSuppliment WarehouseSupplimentByWarehouseID
        {
            get {
                if (_warehousesupplimentWarehouseID == null )
                    _warehousesupplimentWarehouseID = WarehouseSuppliment.GetWarehouseSupplimentByID((Int64)this.WarehouseID);
                return _warehousesupplimentWarehouseID;
            }
            set { }
        }

        private ProductSuppliment _productsupplimentProductID = null;
        public ProductSuppliment ProductSupplimentByProductID
        {
            get {
                if (_productsupplimentProductID == null )
                    _productsupplimentProductID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductID);
                return _productsupplimentProductID;
            }
            set { }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all StockLevel
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockLevel GetStockLevels()
        {
            return StockLevel.GetStockLevels("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all StockLevel
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockLevel GetStockLevels(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockLevel list_StockLevel = null;
            string key = "WMS_StockLevel_GetStockLevel_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_StockLevel = (ListStockLevel)data;
            }
            else
            {
                list_StockLevel = StockLevel.GetStockLevelListFromStockLevelDetailsList(SiteProvider.WMS.GetStockLevels(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_StockLevel);
            }
            return list_StockLevel;
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        public static int GetStockLevelsCount()
        {
            int StockLevelCount = 0;
            string key = "WMS_StockLevel_GetStockLevelsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockLevelCount = (int)data;
            }
            else
            {
                StockLevelCount = SiteProvider.WMS.GetStockLevelsCount();
                BaseWMS.CacheData(key, StockLevelCount);
            }
            return StockLevelCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all StockLevel by AlertTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockLevel GetStockLevelsAlertTypeID(int alertTypeID)
        {
            return StockLevel.GetStockLevelsAlertTypeID(alertTypeID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockLevel GetStockLevelsAlertTypeID(int alertTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockLevel list_WMS_StockLevel = null;

            string key = "WMS_StockLevelGetStockLevelsAlertTypeIDAlertTypeID_" + alertTypeID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockLevel = (ListStockLevel)data;
            }
            else
            {
                list_WMS_StockLevel = StockLevel.GetStockLevelListFromStockLevelDetailsList(SiteProvider.WMS.GetStockLevelsAlertTypeID(alertTypeID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockLevel);
            }
            return list_WMS_StockLevel;
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        public static int GetStockLevelsAlertTypeIDCount(int alertTypeID)
        {
            int StockLevelCount = 0;
            string key = "WMS_StockLevelGetStockLevelsAlertTypeIDAlertTypeID_" + alertTypeID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockLevelCount = (int)data;
            }
            else
            {
                StockLevelCount = SiteProvider.WMS.GetStockLevelsAlertTypeIDCount(alertTypeID);
                BaseWMS.CacheData(key, StockLevelCount);
            }
            return StockLevelCount;
        }


        /// <summary>
        ///  Returns a collection with all StockLevel by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockLevel GetStockLevelsUpdatedBy(int userID)
        {
            return StockLevel.GetStockLevelsUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockLevel GetStockLevelsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockLevel list_WMS_StockLevel = null;

            string key = "WMS_StockLevelGetStockLevelsUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockLevel = (ListStockLevel)data;
            }
            else
            {
                list_WMS_StockLevel = StockLevel.GetStockLevelListFromStockLevelDetailsList(SiteProvider.WMS.GetStockLevelsUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockLevel);
            }
            return list_WMS_StockLevel;
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        public static int GetStockLevelsUpdatedByCount(int userID)
        {
            int StockLevelCount = 0;
            string key = "WMS_StockLevelGetStockLevelsUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockLevelCount = (int)data;
            }
            else
            {
                StockLevelCount = SiteProvider.WMS.GetStockLevelsUpdatedByCount(userID);
                BaseWMS.CacheData(key, StockLevelCount);
            }
            return StockLevelCount;
        }

        /// <summary>
        ///  Returns a collection with all StockLevel by WarehouseID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockLevel GetStockLevelsWarehouseID(Int64 warehouseSupplID)
        {
            return StockLevel.GetStockLevelsWarehouseID(warehouseSupplID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockLevel GetStockLevelsWarehouseID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockLevel list_WMS_StockLevel = null;

            string key = "WMS_StockLevelGetStockLevelsWarehouseIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockLevel = (ListStockLevel)data;
            }
            else
            {
                list_WMS_StockLevel = StockLevel.GetStockLevelListFromStockLevelDetailsList(SiteProvider.WMS.GetStockLevelsWarehouseID(warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockLevel);
            }
            return list_WMS_StockLevel;
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        public static int GetStockLevelsWarehouseIDCount(Int64 warehouseSupplID)
        {
            int StockLevelCount = 0;
            string key = "WMS_StockLevelGetStockLevelsWarehouseIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockLevelCount = (int)data;
            }
            else
            {
                StockLevelCount = SiteProvider.WMS.GetStockLevelsWarehouseIDCount(warehouseSupplID);
                BaseWMS.CacheData(key, StockLevelCount);
            }
            return StockLevelCount;
        }

        /// <summary>
        ///  Returns a collection with all StockLevel by ProductID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockLevel GetStockLevelsProductID(Int64 productSupplimentID)
        {
            return StockLevel.GetStockLevelsProductID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockLevel GetStockLevelsProductID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockLevel list_WMS_StockLevel = null;

            string key = "WMS_StockLevelGetStockLevelsProductIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockLevel = (ListStockLevel)data;
            }
            else
            {
                list_WMS_StockLevel = StockLevel.GetStockLevelListFromStockLevelDetailsList(SiteProvider.WMS.GetStockLevelsProductID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockLevel);
            }
            return list_WMS_StockLevel;
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        public static int GetStockLevelsProductIDCount(Int64 productSupplimentID)
        {
            int StockLevelCount = 0;
            string key = "WMS_StockLevelGetStockLevelsProductIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockLevelCount = (int)data;
            }
            else
            {
                StockLevelCount = SiteProvider.WMS.GetStockLevelsProductIDCount(productSupplimentID);
                BaseWMS.CacheData(key, StockLevelCount);
            }
            return StockLevelCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of StockLevel filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static StockLevel GetStockLevelByID(Int64 productID, Int64 warehouseID)
        {
            StockLevel wMS_StockLevelByID = null;
            string key = "WMS_StockLevel_GetStockLevelByID_" + productID.ToString() + "_" + warehouseID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_StockLevelByID = (StockLevel)data;
            }
            else
            {
                wMS_StockLevelByID = StockLevel.GetStockLevelFromStockLevelDetails(SiteProvider.WMS.GetStockLevelByID(productID, warehouseID));
                BaseWMS.CacheData(key, wMS_StockLevelByID);
            }
            return wMS_StockLevelByID;
        }

        /// <summary>
        /// Returns list of StockLevel objects that have reached alert level
        /// AlertType ID : used to store current stock.
        /// UpdatedBy: used to store Reserved Stock.
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockLevel GetStockLevelByWarehouse(Int64 warehouseID)
        {
            return StockLevel.GetStockLevelListFromStockLevelDetailsList(SiteProvider.WMS.GetStockLevelByWarehouse(warehouseID));
        }


        /// <summary>
        /// Insert a StockLevel
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertStockLevel(Int64 productID, Int64 warehouseID, int qtyLevel, int? alertTypeID, int? updatedBy, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertStockLevel(new StockLevelDetails(
                productID,
                warehouseID,
                qtyLevel,
                alertTypeID,
                updatedBy,
                updatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Level),
                    updatedBy, "Stock Level", Actions.Add.ToString(),
                    "Stock level For the warehouse# #" + warehouseID.ToString() + " and the product#" + productID.ToString() + " has been added with Quantity level of " + qtyLevel.ToString());
            }
            BizObject.PurgeCacheItems("WMS_StockLevel");
            return ret;
        }

        /// <summary>
        /// Update a StockLevel
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateStockLevel(Int64 productID, Int64 warehouseID, int qtyLevel, int? alertTypeID, int? updatedBy, DateTime? updatedDate)
        {
            return StockLevel.UpdateStockLevel(new StockLevel(
                productID,
                warehouseID,
                qtyLevel,
                alertTypeID,
                updatedBy,
                updatedDate));
        }

        /// <summary>
        /// Update a StockLevel
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateStockLevel(StockLevel wMS_StockLevel)
        {
            bool ret = SiteProvider.WMS.UpdateStockLevel(new StockLevelDetails(
                wMS_StockLevel.ProductID,
                wMS_StockLevel.WarehouseID,
                wMS_StockLevel.QtyLevel,
                wMS_StockLevel.AlertTypeID,
                wMS_StockLevel.UpdatedBy,
                wMS_StockLevel.UpdatedDate));


            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Level),
                    wMS_StockLevel.UpdatedBy, "Stock Level", Actions.Update.ToString(),
                    "Stock level For the warehouse# #" + wMS_StockLevel.WarehouseID.ToString() + " and the product#" + wMS_StockLevel.ProductID.ToString() + " has been updated with Quantity level of " + wMS_StockLevel.QtyLevel.ToString());
            }

            BizObject.PurgeCacheItems("WMS_StockLevel");
            return ret;
        }


        /// <summary>
        /// Delete a StockLevel
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteStockLevel(Int64 productID, Int64 warehouseID)
        {
            bool ret = SiteProvider.WMS.DeleteStockLevel(productID, warehouseID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Level),
                    Globals.LoggedinUserID(), "Stock Level", Actions.Delete.ToString(),
                   String.Format("Stock level For the warehouse# " + warehouseID.ToString() + " and the product#" + productID.ToString() + " has been ", ret ? " Deleted." : " tried to Delete."));
            }


            BizObject.PurgeCacheItems("WMS_StockLevel");
            return ret;
        }

        /// <summary>
        /// Returns a StockLevel object filled with the data taken from the input StockLevelDetails
        /// </summary>
        private static StockLevel GetStockLevelFromStockLevelDetails(StockLevelDetails wMS_StockLevel)
        {
            return wMS_StockLevel != null ? new StockLevel(
                wMS_StockLevel.ProductID,
                wMS_StockLevel.WarehouseID,
                wMS_StockLevel.QtyLevel,
                wMS_StockLevel.AlertTypeID,
                wMS_StockLevel.UpdatedBy,
                wMS_StockLevel.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of StockLevel objects filled with the data taken from the input list of StockLevelDetails
        /// </summary>
        internal static ListStockLevel GetStockLevelListFromStockLevelDetailsList(StockLevelDetails.ListStockLevelDetails recordset)
        {
            ListStockLevel list_wMS_StockLevel = new ListStockLevel();
            recordset.ForEach(delegate(StockLevelDetails record)
            {
                list_wMS_StockLevel.Add(StockLevel.GetStockLevelFromStockLevelDetails(record));
            });
            return list_wMS_StockLevel;
        }
        #endregion
    }
}