//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday December 23, 2008  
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
    public partial class WareHouse : BaseWMS
    {
        #region ListWareHouse custom collection
        public partial class ListWareHouse : List<WareHouse>
        {
            public ListWareHouse () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WareHouse> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public WareHouse() 
        {
        }

        public WareHouse(int wareHouseID, string description, int? isActive, string countryId, int? isRepPickup, int? isAllowShip, int? updatedBy, DateTime? updatedDate)
        {
            this.WareHouseID = wareHouseID;
            this.Description = description;
            this.IsActive = isActive;
            this.CountryId = countryId;
            this.IsRepPickup = isRepPickup;
            this.IsAllowShip = isAllowShip;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public WareHouse Clone() 
        { 
            WareHouse newWareHouse = new WareHouse(
                this.WareHouseID,
                this.Description,
                this.IsActive,
                this.CountryId,
                this.IsRepPickup,
                this.IsAllowShip,
                this.UpdatedBy,
                this.UpdatedDate);
            return newWareHouse;
        }
        #endregion

        #region properties
        private int _wareHouseID;
        public int WareHouseID
        {
            get 
            { 
                return _wareHouseID;
            }
            set 
            { 
                _wareHouseID = value; 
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
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
            }
        }

        private int? _isActive;
        public int? IsActive
        {
            get 
            { 
                return _isActive;
            }
            set 
            { 
                _isActive = value; 
            }
        }

        private string _countryId;
        public string CountryId
        {
            get 
            { 
                return _countryId;
            }
            set 
            { 
                if (value != null && value.Length > 5)
                    throw new ArgumentOutOfRangeException("Invalid value for CountryId", value, value.ToString());
                _countryId = value; 
            }
        }

        private int? _isRepPickup;
        public int? IsRepPickup
        {
            get 
            { 
                return _isRepPickup;
            }
            set 
            { 
                _isRepPickup = value; 
            }
        }

        private int? _isAllowShip;
        public int? IsAllowShip
        {
            get 
            { 
                return _isAllowShip;
            }
            set 
            { 
                _isAllowShip = value; 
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


        #endregion

        #region child collections
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all WareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWareHouse GetWareHouses()
        {
            return WareHouse.GetWareHouses("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all WareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWareHouse GetWareHouses(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWareHouse list_WareHouse = null;
            string key = "WMS_WareHouse_GetWareHouse_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WareHouse = (ListWareHouse)data;
            }
            else
            {
                list_WareHouse = WareHouse.GetWareHouseListFromWareHouseDetailsList(SiteProvider.WMS.GetWareHouses(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WareHouse);
            }
            return list_WareHouse;
        }

        /// <summary>
        /// Returns the total number of WareHouse
        /// </summary>
        public static int GetWareHousesCount()
        {
            int WareHouseCount = 0;
            string key = "WMS_WareHouse_GetWareHousesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WareHouseCount = (int)data;
            }
            else
            {
                WareHouseCount = SiteProvider.WMS.GetWareHousesCount();
                BaseWMS.CacheData(key, WareHouseCount);
            }
            return WareHouseCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all WareHouse by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWareHouse GetWareHousesUpdatedBy(int userID)
        {
            return WareHouse.GetWareHousesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWareHouse GetWareHousesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWareHouse list_WMS_WareHouse = null;

            string key = "WMS_WareHouseGetWareHousesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WareHouse = (ListWareHouse)data;
            }
            else
            {
                list_WMS_WareHouse = WareHouse.GetWareHouseListFromWareHouseDetailsList(SiteProvider.WMS.GetWareHousesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WareHouse);
            }
            return list_WMS_WareHouse;
        }

        /// <summary>
        /// Returns the total number of WareHouse
        /// </summary>
        public static int GetWareHousesUpdatedByCount(int userID)
        {
            int WareHouseCount = 0;
            string key = "WMS_WareHouseGetWareHousesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WareHouseCount = (int)data;
            }
            else
            {
                WareHouseCount = SiteProvider.WMS.GetWareHousesUpdatedByCount(userID);
                BaseWMS.CacheData(key, WareHouseCount);
            }
            return WareHouseCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of WareHouse filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static WareHouse GetWareHouseByID(int wareHouseID)
        {
            WareHouse wMS_WareHouseByID = null;
            string key = "WMS_WareHouse_GetWareHouseByID_" + wareHouseID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_WareHouseByID = (WareHouse)data;
            }
            else
            {
                wMS_WareHouseByID = WareHouse.GetWareHouseFromWareHouseDetails(SiteProvider.WMS.GetWareHouseByID(wareHouseID));
                BaseWMS.CacheData(key, wMS_WareHouseByID);
            }
            return wMS_WareHouseByID;
        }


        /// <summary>
        /// Insert a WareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertWareHouse(int wareHouseID, string description, int? isActive, string countryId, int? isRepPickup, int? isAllowShip, int? updatedBy, DateTime? updatedDate)
        {
            int ret = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            try
            {
                TransManager.BeginTransaction();

                ret = SiteProvider.WMS.InsertWareHouse(new WareHouseDetails(
                   wareHouseID,
                   description,
                   isActive,
                   countryId,
                   isRepPickup,
                   isAllowShip,
                   updatedBy,
                   updatedDate));

                QI.BLL.WMS.WarehouseSuppliment.InsertWarehouseSuppliment(wareHouseID, null, null, null, null, null, null, null, null, null, null, null, null);

                if (BaseWMS.Settings.EnableChangelog)
                {
                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                        Convert.ToInt32(Modules.Warehouse_Supplement),
                        updatedBy, "WMS Warehouse", Actions.Add.ToString(),
                        "WMS Warehouse# " + ret.ToString() + " has been Inserted.");
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_WareHouse");
                BizObject.PurgeCacheItems("Inventory_ValidWareHouse");
                BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");

            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            ///// scope.Complete();
            ///// }
            return ret;
        }

        /// <summary>
        /// Update a WareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateWareHouse(int wareHouseID, string description, int? isActive, string countryId, int? isRepPickup, int? isAllowShip, int? updatedBy, DateTime? updatedDate)
        {
            return WareHouse.UpdateWareHouse(new WareHouse(
                wareHouseID,
                description,
                isActive,
                countryId,
                isRepPickup,
                isAllowShip,
                updatedBy,
                updatedDate));
        }

        /// <summary>
        /// Update a WareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateWareHouse(WareHouse wMS_WareHouse)
        {
            bool ret = SiteProvider.WMS.UpdateWareHouse(new WareHouseDetails(
                wMS_WareHouse.WareHouseID,
                wMS_WareHouse.Description,
                wMS_WareHouse.IsActive,
                wMS_WareHouse.CountryId,
                wMS_WareHouse.IsRepPickup,
                wMS_WareHouse.IsAllowShip,
                wMS_WareHouse.UpdatedBy,
                wMS_WareHouse.UpdatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.New_Warehouse),
                    wMS_WareHouse.UpdatedBy, "WMS Warehouse", Actions.Update.ToString(),
                    "WMS Warehouse: " + wMS_WareHouse.WareHouseID + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_WareHouse");
            BizObject.PurgeCacheItems("Inventory_ValidWareHouse");
            BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            return ret;
        }


        /// <summary>
        /// Delete a WareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteWareHouse(int wareHouseID)
        {
            bool ret = false;

            /////using (TransactionScope scope = new TransactionScope())
            /////{
            try
            {
                TransManager.BeginTransaction();

                ret = SiteProvider.WMS.DeleteWareHouse(wareHouseID);

                WarehouseSuppliment.ListWarehouseSuppliment warehouses = WarehouseSuppliment.GetWarehouseSupplimentsWarehouseID(wareHouseID);
                if (warehouses.Count > 0)
                {
                    foreach (WarehouseSuppliment warehouse in warehouses)
                    {
                        WarehouseSuppliment.DeleteWarehouseSuppliment(warehouse.WarehouseSupplID);
                    }
                }

                if (BaseWMS.Settings.EnableChangelog)
                {

                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                           Convert.ToInt32(Modules.New_Warehouse),
                           Globals.LoggedinUserID(), "WMS Warehouse", Actions.Delete.ToString(),
                           String.Format("WMS Warehouse# " + wareHouseID + " has been tried to delete."));

                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_WareHouse");
                BizObject.PurgeCacheItems("Inventory_ValidWareHouse");
                BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////   scope.Complete();
            ///// }
            return ret;
        }

        /// <summary>
        /// Returns a WareHouse object filled with the data taken from the input WareHouseDetails
        /// </summary>
        private static WareHouse GetWareHouseFromWareHouseDetails(WareHouseDetails wMS_WareHouse)
        {
            return wMS_WareHouse != null ? new WareHouse(
                wMS_WareHouse.WareHouseID,
                wMS_WareHouse.Description,
                wMS_WareHouse.IsActive,
                wMS_WareHouse.CountryId,
                wMS_WareHouse.IsRepPickup,
                wMS_WareHouse.IsAllowShip,
                wMS_WareHouse.UpdatedBy,
                wMS_WareHouse.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of WareHouse objects filled with the data taken from the input list of WareHouseDetails
        /// </summary>
        internal static ListWareHouse GetWareHouseListFromWareHouseDetailsList(WareHouseDetails.ListWareHouseDetails recordset)
        {
            ListWareHouse list_wMS_WareHouse = new ListWareHouse();
            recordset.ForEach(delegate(WareHouseDetails record)
            {
                list_wMS_WareHouse.Add(WareHouse.GetWareHouseFromWareHouseDetails(record));
            });
            return list_wMS_WareHouse;
        }
        #endregion
    }
}