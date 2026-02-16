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
    public partial class ValidWareHouse : BaseInventory
    {
        #region ListValidWareHouse custom collection
        public partial class ListValidWareHouse : List<ValidWareHouse>
        {
            public ListValidWareHouse () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ValidWareHouse> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public ValidWareHouse() 
        {
            this.WarehouseSuppliments = new BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment();
        }

        public ValidWareHouse(int wareHouseID, string description, int? isActive, string countryId, int? isRepPickup, int? isAllowShip)
        {
            this.WareHouseID = wareHouseID;
            this.Description = description;
            this.IsActive = isActive;
            this.CountryId = countryId;
            this.IsRepPickup = isRepPickup;
            this.IsAllowShip = isAllowShip;
        }

        public ValidWareHouse Clone() 
        { 
            ValidWareHouse newValidWareHouse = new ValidWareHouse(
                this.WareHouseID,
                this.Description,
                this.IsActive,
                this.CountryId,
                this.IsRepPickup,
                this.IsAllowShip);
            newValidWareHouse.WarehouseSuppliments = this.WarehouseSuppliments;
            return newValidWareHouse;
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

        public string DefaultLookUpText
        {
            get { return this.Description; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment WarehouseSuppliments { get; set; }
        #endregion

        #region parent objects
        #endregion

        #region child collections

        private BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment _warehousesupplimentsWarehouseID = null;
        [XmlIgnore]
        public BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment WarehouseSupplimentsByWarehouseID
        {
            get
            {
                if (_warehousesupplimentsWarehouseID == null)
                    _warehousesupplimentsWarehouseID = BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentsWarehouseID(this.WareHouseID);
                return _warehousesupplimentsWarehouseID;
            }
        }
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all ValidWareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListValidWareHouse GetValidWareHouses()
        {
            return ValidWareHouse.GetValidWareHouses("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ValidWareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListValidWareHouse GetValidWareHouses(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListValidWareHouse list_ValidWareHouse = null;
            string key = "Inventory_ValidWareHouse_GetValidWareHouse_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_ValidWareHouse = (ListValidWareHouse)data;
            }
            else
            {
                list_ValidWareHouse = ValidWareHouse.GetValidWareHouseListFromValidWareHouseDetailsList(SiteProvider.Inventory.GetValidWareHouses(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_ValidWareHouse);
            }
            return list_ValidWareHouse;
        }

        /// <summary>
        /// Returns the total number of ValidWareHouse
        /// </summary>
        public static int GetValidWareHousesCount()
        {
            int ValidWareHouseCount = 0;
            string key = "Inventory_ValidWareHouse_GetValidWareHousesCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                ValidWareHouseCount = (int)data;
            }
            else
            {
                ValidWareHouseCount = SiteProvider.Inventory.GetValidWareHousesCount();
                BaseInventory.CacheData(key, ValidWareHouseCount);
            }
            return ValidWareHouseCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of ValidWareHouse filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ValidWareHouse GetValidWareHouseByID(int wareHouseID)
        {
            ValidWareHouse validWareHouseByID = null;
            string key = "Inventory_ValidWareHouse_GetValidWareHouseByID_" + wareHouseID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                validWareHouseByID = (ValidWareHouse)data;
            }
            else
            {
                validWareHouseByID = ValidWareHouse.GetValidWareHouseFromValidWareHouseDetails(SiteProvider.Inventory.GetValidWareHouseByID(wareHouseID));
                BaseInventory.CacheData(key, validWareHouseByID);
            }
            return validWareHouseByID;
        }
        
        
        /// <summary>
        /// Insert a ValidWareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertValidWareHouse(int wareHouseID, string description, int? isActive, string countryId, int? isRepPickup, int? isAllowShip)
        {
            int ret = SiteProvider.Inventory.InsertValidWareHouse(new ValidWareHouseDetails(
                wareHouseID,
                description,
                isActive,
                countryId,
                isRepPickup,
                isAllowShip));

            BizObject.PurgeCacheItems("Inventory_ValidWareHouse");
            return ret;
        }
        
        /// <summary>
        /// Update a ValidWareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateValidWareHouse(int wareHouseID, string description, int? isActive, string countryId, int? isRepPickup, int? isAllowShip)
        {
            return ValidWareHouse.UpdateValidWareHouse(new ValidWareHouse(
                wareHouseID,
                description,
                isActive,
                countryId,
                isRepPickup,
                isAllowShip));
        }

        /// <summary>
        /// Update a ValidWareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateValidWareHouse(ValidWareHouse validWareHouse)
        {
            bool ret = SiteProvider.Inventory.UpdateValidWareHouse(new ValidWareHouseDetails(
                validWareHouse.WareHouseID,
                validWareHouse.Description,
                validWareHouse.IsActive,
                validWareHouse.CountryId,
                validWareHouse.IsRepPickup,
                validWareHouse.IsAllowShip));

            BizObject.PurgeCacheItems("Inventory_ValidWareHouse");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a ValidWareHouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteValidWareHouse(int wareHouseID)
        {
            bool ret = SiteProvider.Inventory.DeleteValidWareHouse(wareHouseID);

            BizObject.PurgeCacheItems("Inventory_ValidWareHouse");
            return ret;
        }

        /// <summary>
        /// Returns a ValidWareHouse object filled with the data taken from the input ValidWareHouseDetails
        /// </summary>
        private static ValidWareHouse GetValidWareHouseFromValidWareHouseDetails(ValidWareHouseDetails validWareHouse)
        {
            return validWareHouse != null ? new ValidWareHouse(
                validWareHouse.WareHouseID,
                validWareHouse.Description,
                validWareHouse.IsActive,
                validWareHouse.CountryId,
                validWareHouse.IsRepPickup,
                validWareHouse.IsAllowShip) : null;
        }

        /// <summary>
        /// Returns a list of ValidWareHouse objects filled with the data taken from the input list of ValidWareHouseDetails
        /// </summary>
        internal static ListValidWareHouse GetValidWareHouseListFromValidWareHouseDetailsList(ValidWareHouseDetails.ListValidWareHouseDetails recordset)
        {
            ListValidWareHouse list_validWareHouse = new ListValidWareHouse();
            recordset.ForEach(delegate(ValidWareHouseDetails record)
            {
                list_validWareHouse.Add(ValidWareHouse.GetValidWareHouseFromValidWareHouseDetails(record));
            });
            return list_validWareHouse;
        }
        #endregion
    }
}