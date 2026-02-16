//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class StockCount : BaseWMS
    {
        #region ListStockCount custom collection
        public partial class ListStockCount : List<StockCount>
        {
            public ListStockCount () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<StockCount> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public StockCount() 
        {
        }

        public StockCount(Int64 stockCountID, DateTime? countDate, Int64? productID, int? actualQty, int? phyQty, int? uOM, Int64? locationID, string gropuID, int? updatedBy, DateTime? updatedDate, Int64? warehouseID)
        {
            this.StockCountID = stockCountID;
            this.CountDate = countDate;
            this.ProductID = productID;
            this.ActualQty = actualQty;
            this.PhyQty = phyQty;
            this.UOM = uOM;
            this.LocationID = locationID;
            this.GropuID = gropuID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.WarehouseID = warehouseID;
        }

        public StockCount Clone() 
        { 
            StockCount newStockCount = new StockCount(
                this.StockCountID,
                this.CountDate,
                this.ProductID,
                this.ActualQty,
                this.PhyQty,
                this.UOM,
                this.LocationID,
                this.GropuID,
                this.UpdatedBy,
                this.UpdatedDate,
                this.WarehouseID);
            return newStockCount;
        }
        #endregion

        #region properties
        private Int64 _stockCountID;
        public Int64 StockCountID
        {
            get 
            { 
                return _stockCountID;
            }
            set 
            { 
                _stockCountID = value; 
            }
        }

        private DateTime? _countDate;
        public DateTime? CountDate
        {
            get 
            { 
                return _countDate;
            }
            set 
            { 
                _countDate = value; 
            }
        }

        private Int64? _productID;
        public Int64? ProductID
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

        private int? _actualQty;
        public int? ActualQty
        {
            get 
            { 
                return _actualQty;
            }
            set 
            { 
                _actualQty = value; 
            }
        }

        private int? _phyQty;
        public int? PhyQty
        {
            get 
            { 
                return _phyQty;
            }
            set 
            { 
                _phyQty = value; 
            }
        }

        private int? _uOM;
        public int? UOM
        {
            get 
            { 
                return _uOM;
            }
            set 
            { 
                _uOM = value; 
            }
        }

        private Int64? _locationID;
        public Int64? LocationID
        {
            get 
            { 
                return _locationID;
            }
            set 
            { 
                _locationID = value; 
            }
        }

        private string _gropuID;
        public string GropuID
        {
            get 
            { 
                return _gropuID;
            }
            set 
            { 
                if (value != null && value.Length > 12)
                    throw new ArgumentOutOfRangeException("Invalid value for GropuID", value, value.ToString());
                _gropuID = value; 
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

        private Int64? _warehouseID;
        public Int64? WarehouseID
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

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects

        private Location _locationLocationID = null;
        public Location LocationByLocationID
        {
            get {
                if (_locationLocationID == null && this.LocationID != null)
                    _locationLocationID = Location.GetLocationByID((Int64)this.LocationID);
                return _locationLocationID;
            }
            set
            {
            }
        }

        private ProductSuppliment _productsupplimentProductID = null;
        public ProductSuppliment ProductSupplimentByProductID
        {
            get {
                if (_productsupplimentProductID == null && this.ProductID != null)
                    _productsupplimentProductID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductID);
                return _productsupplimentProductID;
            }
            set { }
        }

        private UnitOfMeasure _unitofmeasureUOM = null;
        public UnitOfMeasure UnitOfMeasureByUOM
        {
            get {
                if (_unitofmeasureUOM == null && this.UOM != null)
                    _unitofmeasureUOM = UnitOfMeasure.GetUnitOfMeasureByID((int)this.UOM);
                return _unitofmeasureUOM;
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

        private WarehouseSuppliment _warehousesupplimentWarehouseID = null;
        public WarehouseSuppliment WarehouseSupplimentByWarehouseID
        {
            get {
                if (_warehousesupplimentWarehouseID == null && this.WarehouseID != null)
                    _warehousesupplimentWarehouseID = WarehouseSuppliment.GetWarehouseSupplimentByID((Int64)this.WarehouseID);
                return _warehousesupplimentWarehouseID;
            }
            set { }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all StockCount
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockCount GetStockCounts()
        {
            return StockCount.GetStockCounts("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all StockCount
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockCount GetStockCounts(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockCount list_StockCount = null;
            string key = "WMS_StockCount_GetStockCount_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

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
        public static int GetStockCountsCount()
        {
            int StockCountCount = 0;
            string key = "WMS_StockCount_GetStockCountsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockCountCount = (int)data;
            }
            else
            {
                StockCountCount = SiteProvider.WMS.GetStockCountsCount();
                BaseWMS.CacheData(key, StockCountCount);
            }
            return StockCountCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all StockCount by LocationID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockCount GetStockCountsLocationID(Int64 locationID)
        {
            return StockCount.GetStockCountsLocationID(locationID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockCount GetStockCountsLocationID(Int64 locationID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockCount list_WMS_StockCount = null;

            string key = "WMS_StockCountGetStockCountsLocationIDLocationID_" + locationID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockCount = (ListStockCount)data;
            }
            else
            {
                list_WMS_StockCount = StockCount.GetStockCountListFromStockCountDetailsList(SiteProvider.WMS.GetStockCountsLocationID(locationID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockCount);
            }
            return list_WMS_StockCount;
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>
        public static int GetStockCountsLocationIDCount(Int64 locationID)
        {
            int StockCountCount = 0;
            string key = "WMS_StockCountGetStockCountsLocationIDLocationID_" + locationID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockCountCount = (int)data;
            }
            else
            {
                StockCountCount = SiteProvider.WMS.GetStockCountsLocationIDCount(locationID);
                BaseWMS.CacheData(key, StockCountCount);
            }
            return StockCountCount;
        }

        /// <summary>
        ///  Returns a collection with all StockCount by ProductID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockCount GetStockCountsProductID(Int64 productSupplimentID)
        {
            return StockCount.GetStockCountsProductID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockCount GetStockCountsProductID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockCount list_WMS_StockCount = null;

            string key = "WMS_StockCountGetStockCountsProductIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockCount = (ListStockCount)data;
            }
            else
            {
                list_WMS_StockCount = StockCount.GetStockCountListFromStockCountDetailsList(SiteProvider.WMS.GetStockCountsProductID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockCount);
            }
            return list_WMS_StockCount;
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>
        public static int GetStockCountsProductIDCount(Int64 productSupplimentID)
        {
            int StockCountCount = 0;
            string key = "WMS_StockCountGetStockCountsProductIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockCountCount = (int)data;
            }
            else
            {
                StockCountCount = SiteProvider.WMS.GetStockCountsProductIDCount(productSupplimentID);
                BaseWMS.CacheData(key, StockCountCount);
            }
            return StockCountCount;
        }

        /// <summary>
        ///  Returns a collection with all StockCount by UOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockCount GetStockCountsUOM(int uOMID)
        {
            return StockCount.GetStockCountsUOM(uOMID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockCount GetStockCountsUOM(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockCount list_WMS_StockCount = null;

            string key = "WMS_StockCountGetStockCountsUOMUOMID_" + uOMID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockCount = (ListStockCount)data;
            }
            else
            {
                list_WMS_StockCount = StockCount.GetStockCountListFromStockCountDetailsList(SiteProvider.WMS.GetStockCountsUOM(uOMID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockCount);
            }
            return list_WMS_StockCount;
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>
        public static int GetStockCountsUOMCount(int uOMID)
        {
            int StockCountCount = 0;
            string key = "WMS_StockCountGetStockCountsUOMUOMID_" + uOMID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockCountCount = (int)data;
            }
            else
            {
                StockCountCount = SiteProvider.WMS.GetStockCountsUOMCount(uOMID);
                BaseWMS.CacheData(key, StockCountCount);
            }
            return StockCountCount;
        }

        /// <summary>
        ///  Returns a collection with all StockCount by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockCount GetStockCountsUpdatedBy(int userID)
        {
            return StockCount.GetStockCountsUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockCount GetStockCountsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockCount list_WMS_StockCount = null;

            string key = "WMS_StockCountGetStockCountsUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockCount = (ListStockCount)data;
            }
            else
            {
                list_WMS_StockCount = StockCount.GetStockCountListFromStockCountDetailsList(SiteProvider.WMS.GetStockCountsUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockCount);
            }
            return list_WMS_StockCount;
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>
        public static int GetStockCountsUpdatedByCount(int userID)
        {
            int StockCountCount = 0;
            string key = "WMS_StockCountGetStockCountsUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockCountCount = (int)data;
            }
            else
            {
                StockCountCount = SiteProvider.WMS.GetStockCountsUpdatedByCount(userID);
                BaseWMS.CacheData(key, StockCountCount);
            }
            return StockCountCount;
        }

        /// <summary>
        ///  Returns a collection with all StockCount by WarehouseID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStockCount GetStockCountsWarehouseID(Int64 warehouseSupplID)
        {
            return StockCount.GetStockCountsWarehouseID(warehouseSupplID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStockCount GetStockCountsWarehouseID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStockCount list_WMS_StockCount = null;

            string key = "WMS_StockCountGetStockCountsWarehouseIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StockCount = (ListStockCount)data;
            }
            else
            {
                list_WMS_StockCount = StockCount.GetStockCountListFromStockCountDetailsList(SiteProvider.WMS.GetStockCountsWarehouseID(warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StockCount);
            }
            return list_WMS_StockCount;
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>
        public static int GetStockCountsWarehouseIDCount(Int64 warehouseSupplID)
        {
            int StockCountCount = 0;
            string key = "WMS_StockCountGetStockCountsWarehouseIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StockCountCount = (int)data;
            }
            else
            {
                StockCountCount = SiteProvider.WMS.GetStockCountsWarehouseIDCount(warehouseSupplID);
                BaseWMS.CacheData(key, StockCountCount);
            }
            return StockCountCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of StockCount filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static StockCount GetStockCountByID(Int64 stockCountID)
        {
            StockCount wMS_StockCountByID = null;
            string key = "WMS_StockCount_GetStockCountByID_" + stockCountID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_StockCountByID = (StockCount)data;
            }
            else
            {
                wMS_StockCountByID = StockCount.GetStockCountFromStockCountDetails(SiteProvider.WMS.GetStockCountByID(stockCountID));
                BaseWMS.CacheData(key, wMS_StockCountByID);
            }
            return wMS_StockCountByID;
        }

        /// <summary>
        /// Insert a StockCount and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertStockCount(StockCount stockcount)
        {
            int stockcountid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master StockCount
            /* 
               we plug the stockcountid variable into 
               any child instance where StockCountID is required
            */
            stockcountid = SiteProvider.WMS.InsertStockCount(new StockCountDetails(
            0,
            stockcount.CountDate,
            stockcount.ProductID,
            stockcount.ActualQty,
            stockcount.PhyQty,
            stockcount.UOM,
            stockcount.LocationID,
            stockcount.GropuID,
            stockcount.UpdatedBy,
            stockcount.UpdatedDate,
            stockcount.WarehouseID));

            BizObject.PurgeCacheItems("WMS_StockCount");
            /////scope.Complete();
            /////}
            return stockcountid;
        }

        /// <summary>
        /// Insert a StockCount
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertStockCount(DateTime? countDate, Int64? productID, int? actualQty, int? phyQty, int? uOM, Int64? locationID, string gropuID, int? updatedBy, DateTime? updatedDate, Int64? warehouseID)
        {
            int ret = SiteProvider.WMS.InsertStockCount(new StockCountDetails(
                0,
                countDate,
                productID,
                actualQty,
                phyQty,
                uOM,
                locationID,
                gropuID,
                updatedBy,
                updatedDate,
                warehouseID));

            
            BizObject.PurgeCacheItems("WMS_StockCount");
            BizObject.PurgeCacheItems("WMS_ProductSuppliment_GetProductSuppliment_Next7DayReport");
            
            return ret;
        }

        /// <summary>
        /// Update a StockCount
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateStockCount(Int64 stockCountID, DateTime? countDate, Int64? productID, int? actualQty, int? phyQty, int? uOM, Int64? locationID, string gropuID, int? updatedBy, DateTime? updatedDate, Int64? warehouseID)
        {
            return StockCount.UpdateStockCount(new StockCount(
                stockCountID,
                countDate,
                productID,
                actualQty,
                phyQty,
                uOM,
                locationID,
                gropuID,
                updatedBy,
                updatedDate,
                warehouseID));
        }

        /// <summary>
        /// Update a StockCount
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateStockCount(StockCount wMS_StockCount)
        {
            bool ret = SiteProvider.WMS.UpdateStockCount(new StockCountDetails(
                wMS_StockCount.StockCountID,
                wMS_StockCount.CountDate,
                wMS_StockCount.ProductID,
                wMS_StockCount.ActualQty,
                wMS_StockCount.PhyQty,
                wMS_StockCount.UOM,
                wMS_StockCount.LocationID,
                wMS_StockCount.GropuID,
                wMS_StockCount.UpdatedBy,
                wMS_StockCount.UpdatedDate,
                wMS_StockCount.WarehouseID));

            BizObject.PurgeCacheItems("WMS_StockCount");
            return ret;
        }


        /// <summary>
        /// Delete a StockCount
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteStockCount(Int64 stockCountID)
        {
            bool ret = SiteProvider.WMS.DeleteStockCount(stockCountID);

            BizObject.PurgeCacheItems("WMS_StockCount");
            return ret;
        }

        /// <summary>
        /// Returns a StockCount object filled with the data taken from the input StockCountDetails
        /// </summary>
        private static StockCount GetStockCountFromStockCountDetails(StockCountDetails wMS_StockCount)
        {
            return wMS_StockCount != null ? new StockCount(
                wMS_StockCount.StockCountID,
                wMS_StockCount.CountDate,
                wMS_StockCount.ProductID,
                wMS_StockCount.ActualQty,
                wMS_StockCount.PhyQty,
                wMS_StockCount.UOM,
                wMS_StockCount.LocationID,
                wMS_StockCount.GropuID,
                wMS_StockCount.UpdatedBy,
                wMS_StockCount.UpdatedDate,
                wMS_StockCount.WarehouseID) : null;
        }

        /// <summary>
        /// Returns a list of StockCount objects filled with the data taken from the input list of StockCountDetails
        /// </summary>
        internal static ListStockCount GetStockCountListFromStockCountDetailsList(StockCountDetails.ListStockCountDetails recordset)
        {
            ListStockCount list_wMS_StockCount = new ListStockCount();
            recordset.ForEach(delegate(StockCountDetails record)
            {
                list_wMS_StockCount.Add(StockCount.GetStockCountFromStockCountDetails(record));
            });
            return list_wMS_StockCount;
        }
        #endregion
    }
}