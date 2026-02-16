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
    public partial class Location : BaseWMS
    {
        #region ListLocation custom collection
        public partial class ListLocation : List<Location>
        {
            public ListLocation () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Location> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Location() 
        {
            this.Inventories = new BLL.WMS.Inventory.ListInventory();
            this.ProductTransactions = new BLL.WMS.ProductTransaction.ListProductTransaction();
        }

        public Location(Int64 locationID, Int64? warehouseID, string zone, short? aisle, short? bay, short? level, int? capacity, int? units, decimal? height, decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength, string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate)
        {
            this.LocationID = locationID;
            this.WarehouseID = warehouseID;
            this.Zone = zone;
            this.Aisle = aisle;
            this.Bay = bay;
            this.Level = level;
            this.Capacity = capacity;
            this.Units = units;
            this.Height = height;
            this.Length = length;
            this.Width = width;
            this.LabelWidth = labelWidth;
            this.LabelHeight = labelHeight;
            this.LabelLength = labelLength;
            this.BayType = bayType;
            this.Barcode = barcode;
            this.Status = status;
            this.StorageTypeID = storageTypeID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public Location(Int64 locationID, Int64? warehouseID, string zone, short? aisle, short? bay, short? level, int? capacity, int? units, decimal? height, decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength, string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate, decimal actualSpace, decimal usedSpace)
        {
            this.LocationID = locationID;
            this.WarehouseID = warehouseID;
            this.Zone = zone;
            this.Aisle = aisle;
            this.Bay = bay;
            this.Level = level;
            this.Capacity = capacity;
            this.Units = units;
            this.Height = height;
            this.Length = length;
            this.Width = width;
            this.LabelWidth = labelWidth;
            this.LabelHeight = labelHeight;
            this.LabelLength = labelLength;
            this.BayType = bayType;
            this.Barcode = barcode;
            this.Status = status;
            this.StorageTypeID = storageTypeID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.UsedSpace = usedSpace;
            this.ActualSpace = actualSpace;
        }

        public Location Clone() 
        { 
            Location newLocation = new Location(
                this.LocationID,
                this.WarehouseID,
                this.Zone,
                this.Aisle,
                this.Bay,
                this.Level,
                this.Capacity,
                this.Units,
                this.Height,
                this.Length,
                this.Width,
                this.LabelWidth,
                this.LabelHeight,
                this.LabelLength,
                this.BayType,
                this.Barcode,
                this.Status,
                this.StorageTypeID,
                this.UpdatedBy,
                this.UpdatedDate);
            newLocation.Inventories = this.Inventories;
            newLocation.ProductTransactions = this.ProductTransactions;
            return newLocation;
        }
        #endregion

        #region properties
        private Int64 _locationID;
        public Int64 LocationID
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

        private string _zone;
        public string Zone
        {
            get 
            { 
                return _zone;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for Zone", value, value.ToString());
                _zone = value; 
            }
        }

        private short? _aisle;
        public short? Aisle
        {
            get 
            { 
                return _aisle;
            }
            set 
            { 
                _aisle = value; 
            }
        }

        private short? _bay;
        public short? Bay
        {
            get 
            { 
                return _bay;
            }
            set 
            { 
                _bay = value; 
            }
        }

        private short? _level;
        public short? Level
        {
            get 
            { 
                return _level;
            }
            set 
            { 
                _level = value; 
            }
        }

        private int? _capacity;
        public int? Capacity
        {
            get 
            { 
                return _capacity;
            }
            set 
            { 
                _capacity = value; 
            }
        }

        private int? _units;
        public int? Units
        {
            get 
            { 
                return _units;
            }
            set 
            { 
                _units = value; 
            }
        }

        private decimal? _height;
        public decimal? Height
        {
            get 
            { 
                return _height;
            }
            set 
            { 
                _height = value; 
            }
        }

        private decimal? _length;
        public decimal? Length
        {
            get 
            { 
                return _length;
            }
            set 
            { 
                _length = value; 
            }
        }

        private decimal? _width;
        public decimal? Width
        {
            get 
            { 
                return _width;
            }
            set 
            { 
                _width = value; 
            }
        }

        private decimal _actualSpace = -1;
        public decimal ActualSpace
        {
            get
            {
                if (_actualSpace == -1)
                {
                    _actualSpace = 0;

                    if (this.Height.HasValue && this.Width.HasValue && this.Length.HasValue)
                        _actualSpace = Convert.ToDecimal(this.Height) * Convert.ToDecimal(this.Width) * Convert.ToDecimal(this.Length);
                }

                return _actualSpace;
            }
            set
            {
                _actualSpace = value;
            }
        }

        private decimal _usedSpace = 0;
        public decimal UsedSpace
        {
            get { return _usedSpace; }
            set { _usedSpace = value; }
        }
        #region Custom Properties 

        private decimal _availSpace = -1;
        /// <summary>
        /// Gets Available Space for Storage
        /// </summary>
        public decimal AvailSpace
        {
            get
            {
                if (_availSpace == -1)
                    _availSpace = this.ActualSpace - this.UsedSpace;

                return _availSpace;
            }
        }

        public decimal AvailSpaceDB
        {
            get
            {
                if (_availSpace == -1)
                {
                    _availSpace = Location.GetLocationsAvailableSpace(this.LocationID);
                }

                return _availSpace;
            }
        }

        public string LocationIDWithAvailSpace
        {
            get
            {
              return this.LocationID.ToString() + "$" + this.AvailSpace.ToString();
            }
        }

        #endregion
        private decimal? _labelWidth;
        public decimal? LabelWidth
        {
            get 
            { 
                return _labelWidth;
            }
            set 
            { 
                _labelWidth = value; 
            }
        }

        private decimal? _labelHeight;
        public decimal? LabelHeight
        {
            get 
            { 
                return _labelHeight;
            }
            set 
            { 
                _labelHeight = value; 
            }
        }

        private decimal? _labelLength;
        public decimal? LabelLength
        {
            get 
            { 
                return _labelLength;
            }
            set 
            { 
                _labelLength = value; 
            }
        }

        private string _bayType;
        public string BayType
        {
            get 
            { 
                return _bayType;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for BayType", value, value.ToString());
                _bayType = value; 
            }
        }

        private string _barcode;
        public string Barcode
        {
            get 
            { 
                return _barcode;
            }
            set 
            { 
                if (value != null && value.Length > 12)
                    throw new ArgumentOutOfRangeException("Invalid value for Barcode", value, value.ToString());
                _barcode = value; 
            }
        }

        private string _status;
        public string Status
        {
            get 
            { 
                return _status;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for Status", value, value.ToString());
                _status = value; 
            }
        }

        private int? _storageTypeID;
        public int? StorageTypeID
        {
            get 
            { 
                return _storageTypeID;
            }
            set 
            { 
                _storageTypeID = value; 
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

        public string DefaultLookUpText
        {
            get { return this.Zone + "." + this.Aisle.Value.ToString("00") + "." + this.Bay.Value.ToString("00") + "." + this.Level.Value.ToString("00"); }
            set { }
        }

        public string DefaultLookUpTextWithSpace
        {
            get
            {
                return DefaultLookUpText + " (" + this.UsedSpace.ToString("f3") + "/" + this.ActualSpace.ToString("f3") + ")";
            }
            set { }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory Inventories { get; set; }
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactions { get; set; }
        #endregion

        #region parent objects

        private StorageType _storagetypeStorageTypeID = null;
        public StorageType StorageTypeByStorageTypeID
        {
            get {
                if (_storagetypeStorageTypeID == null && this.StorageTypeID != null)
                    _storagetypeStorageTypeID = StorageType.GetStorageTypeByID((int)this.StorageTypeID);
                return _storagetypeStorageTypeID;
            }
            set { }
        }

        private UnitOfMeasure _unitofmeasureUnits = null;
        public UnitOfMeasure UnitOfMeasureByUnits
        {
            get {
                if (_unitofmeasureUnits == null && this.Units != null)
                    _unitofmeasureUnits = UnitOfMeasure.GetUnitOfMeasureByID((int)this.Units);
                return _unitofmeasureUnits;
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
            set {}
        }

        private AccountStatus _accountstatusStatus = null;
         public AccountStatus AccountStatusByStatus
        {
            get {
                if (_accountstatusStatus == null && this.Status != null)
                    _accountstatusStatus = AccountStatus.GetAccountStatusByID((string)this.Status);
                return _accountstatusStatus;
            }
            set { }
        }

        private WarehouseSuppliment _warehousesupplimentWarehouseID = null;
        public WarehouseSuppliment WarehouseSupplimentByWarehouseID
        {
            get
            {
                if (_warehousesupplimentWarehouseID == null)
                    _warehousesupplimentWarehouseID = WarehouseSuppliment.GetWarehouseSupplimentByID((Int64)this.WarehouseID);
                return _warehousesupplimentWarehouseID;
            }
            set { }
        }


        #endregion

        #region child collections

        private BLL.WMS.Inventory.ListInventory _inventoriesLocationID = null;
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory InventoriesByLocationID
        {
            get
            {
                if (_inventoriesLocationID == null)
                    _inventoriesLocationID = BLL.WMS.Inventory.GetInventoriesLocationID(this.LocationID);
                return _inventoriesLocationID;
            }
        }

        private BLL.WMS.ProductTransaction.ListProductTransaction _producttransactionsFromLocation = null;
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactionsByFromLocation
        {
            get
            {
                if (_producttransactionsFromLocation == null)
                    _producttransactionsFromLocation = BLL.WMS.ProductTransaction.GetProductTransactionsFromLocation(this.LocationID);
                return _producttransactionsFromLocation;
            }
        }

        private BLL.WMS.ProductTransaction.ListProductTransaction _producttransactionsToLocation = null;
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactionsByToLocation
        {
            get
            {
                if (_producttransactionsToLocation == null)
                    _producttransactionsToLocation = BLL.WMS.ProductTransaction.GetProductTransactionsToLocation(this.LocationID);
                return _producttransactionsToLocation;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all Location
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocations()
        {
            return Location.GetLocations("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Location
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocations(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_Location = null;
            string key = "WMS_Location_GetLocations_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (data != null)
            {
                list_Location = (ListLocation)data;
            }
            else
            {
                list_Location = Location.GetLocationListFromLocationDetailsList(SiteProvider.WMS.GetLocations(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Location);
            }
            return list_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsCount()
        {
            int LocationCount = 0;
            string key = "WMS_Location_GetLocationsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsCount();
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all Location by StorageTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocationsStorageTypeID(int storageTypeID)
        {
            return Location.GetLocationsStorageTypeID(storageTypeID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocationsStorageTypeID(int storageTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_WMS_Location = null;

            string key = "WMS_LocationGetLocationsStorageTypeIDStorageTypeID_" + storageTypeID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (data != null)
            {
                list_WMS_Location = (ListLocation)data;
            }
            else
            {
                list_WMS_Location = Location.GetLocationListFromLocationDetailsList(SiteProvider.WMS.GetLocationsStorageTypeID(storageTypeID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Location);
            }
            return list_WMS_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsStorageTypeIDCount(int storageTypeID)
        {
            int LocationCount = 0;
            string key = "WMS_LocationGetLocationsStorageTypeIDStorageTypeID_" + storageTypeID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsStorageTypeIDCount(storageTypeID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }

        /// <summary>
        ///  Returns a collection with all Location by Units
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocationsUnits(int uOMID)
        {
            return Location.GetLocationsUnits(uOMID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocationsUnits(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_WMS_Location = null;

            string key = "WMS_LocationGetLocationsUnitsUOMID_" + uOMID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Location = (ListLocation)data;
            }
            else
            {
                list_WMS_Location = Location.GetLocationListFromLocationDetailsList(SiteProvider.WMS.GetLocationsUnits(uOMID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Location);
            }
            return list_WMS_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsUnitsCount(int uOMID)
        {
            int LocationCount = 0;
            string key = "WMS_LocationGetLocationsUnitsUOMID_" + uOMID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsUnitsCount(uOMID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }

        /// <summary>
        ///  Returns a collection with all Location by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocationsUpdatedBy(int userID)
        {
            return Location.GetLocationsUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocationsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_WMS_Location = null;

            string key = "WMS_LocationGetLocationsUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Location = (ListLocation)data;
            }
            else
            {
                list_WMS_Location = Location.GetLocationListFromLocationDetailsList(SiteProvider.WMS.GetLocationsUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Location);
            }
            return list_WMS_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsUpdatedByCount(int userID)
        {
            int LocationCount = 0;
            string key = "WMS_LocationGetLocationsUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsUpdatedByCount(userID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }

        /// <summary>
        ///  Returns a collection with all Location by Status
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocationsStatus(string status)
        {
            return Location.GetLocationsStatus(status, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocationsStatus(string status, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_WMS_Location = null;

            string key = "WMS_LocationGetLocationsStatusStatus_" + status.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Location = (ListLocation)data;
            }
            else
            {
                list_WMS_Location = Location.GetLocationListFromLocationDetailsList(SiteProvider.WMS.GetLocationsStatus(status, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Location);
            }
            return list_WMS_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsStatusCount(string status)
        {
            int LocationCount = 0;
            string key = "WMS_LocationGetLocationsStatusStatus_" + status.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsStatusCount(status);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }


        /// <summary>
        ///  Returns a collection with all Location by WarehouseID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocationsWarehouseID(Int64 warehouseSupplID)
        {
            return Location.GetLocationsWarehouseID(warehouseSupplID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocationsWarehouseID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_WMS_Location = null;

            string key = "WMS_LocationGetLocationsWarehouseIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Location = (ListLocation)data;
            }
            else
            {
                list_WMS_Location = Location.GetLocationListFromLocationDetailsList(SiteProvider.WMS.GetLocationsWarehouseID(warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Location);
            }
            return list_WMS_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsWarehouseIDCount(Int64 warehouseSupplID)
        {
            int LocationCount = 0;
            string key = "WMS_LocationGetLocationsWarehouseIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsWarehouseIDCount(warehouseSupplID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }


        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of Location filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Location GetLocationByID(Int64 locationID)
        {
            Location wMS_LocationByID = null;
            string key = "WMS_Location_GetLocationByID_" + locationID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_LocationByID = (Location)data;
            }
            else
            {
                wMS_LocationByID = Location.GetLocationFromLocationDetails(SiteProvider.WMS.GetLocationByID(locationID));
                BaseWMS.CacheData(key, wMS_LocationByID);
            }
            return wMS_LocationByID;
        }


        /// <summary>
        /// Insert a Location and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertLocation(Location location)
        {
            int locationid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master Location
            /* 
               we plug the locationid variable into 
               any child instance where LocationID is required
            */
            try
            {
                TransManager.BeginTransaction();

                locationid = SiteProvider.WMS.InsertLocation(new LocationDetails(
                0,
                location.WarehouseID,
                location.Zone,
                location.Aisle,
                location.Bay,
                location.Level,
                location.Capacity,
                location.Units,
                location.Height,
                location.Length,
                location.Width,
                location.LabelWidth,
                location.LabelHeight,
                location.LabelLength,
                location.BayType,
                location.Barcode,
                location.Status,
                location.StorageTypeID,
                location.UpdatedBy,
                location.UpdatedDate));

                // insert the child Inventory
                foreach (BLL.WMS.Inventory item in location.Inventories)
                {
                    InventoryDetails inventory = new InventoryDetails(
                        item.LMID,
                        item.ProductSupplimentID,
                        item.Quantity,
                        item.ReservedQuantity,
                        item.UOM,
                        item.BatchNo,
                        locationid,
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

                // insert the child ProductTransaction
                foreach (BLL.WMS.ProductTransaction item in location.ProductTransactions)
                {
                    ProductTransactionDetails producttransaction = new ProductTransactionDetails(
                        item.TransactionID,
                        item.LMID,
                        item.Quantity,
                        item.TransactionDate,
                        item.FromLocation,
                        item.ToLocation,
                        item.TransTypeID,
                        item.OrderHeaderID,
                        item.WarehouseSupplimentID,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.TransactionNo);
                    SiteProvider.WMS.InsertProductTransaction(producttransaction);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_Inventory");
                BizObject.PurgeCacheItems("WMS_ProductTransaction");
                BizObject.PurgeCacheItems("WMS_ProductTransaction");

                BizObject.PurgeCacheItems("WMS_Location");
                BizObject.PurgeCacheItems("WMS_Space_stats");

            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////    scope.Complete();
            /////}
            return locationid;
        }

        /// <summary>
        /// Insert a Location
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertLocation(Int64? warehouseID, string zone, short? aisle, short? bay, short? level, int? capacity, int? units, decimal? height, decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength, string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertLocation(new LocationDetails(
                0,
                warehouseID,
                zone,
                aisle,
                bay,
                level,
                capacity,
                units,
                height,
                length,
                width,
                labelWidth,
                labelHeight,
                labelLength,
                bayType,
                barcode,
                status,
                storageTypeID,
                updatedBy,
                updatedDate));


            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Storage_Locations),
                    updatedBy, "Storage Location", Actions.Add.ToString(),
                    String.Format(@"Storage Location# {0}/{1}/{2}/{3} ", zone, aisle, bay, level) + " has been Added to Warehouse#" + warehouseID.ToString());
            }

            BizObject.PurgeCacheItems("WMS_Location");
            BizObject.PurgeCacheItems("WMS_Space_stats");
            return ret;
        }

        /// <summary>
        /// Update a Location
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateLocation(Int64 locationID, Int64? warehouseID, string zone, short? aisle, short? bay, short? level, int? capacity, int? units, decimal? height, decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength, string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate)
        {
            return Location.UpdateLocation(new Location(
                locationID,
                warehouseID,
                zone,
                aisle,
                bay,
                level,
                capacity,
                units,
                height,
                length,
                width,
                labelWidth,
                labelHeight,
                labelLength,
                bayType,
                barcode,
                status,
                storageTypeID,
                updatedBy,
                updatedDate));
        }

        /// <summary>
        /// Update a Location
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateLocation(Location wMS_Location)
        {
            bool ret = SiteProvider.WMS.UpdateLocation(new LocationDetails(
                wMS_Location.LocationID,
                wMS_Location.WarehouseID,
                wMS_Location.Zone,
                wMS_Location.Aisle,
                wMS_Location.Bay,
                wMS_Location.Level,
                wMS_Location.Capacity,
                wMS_Location.Units,
                wMS_Location.Height,
                wMS_Location.Length,
                wMS_Location.Width,
                wMS_Location.LabelWidth,
                wMS_Location.LabelHeight,
                wMS_Location.LabelLength,
                wMS_Location.BayType,
                wMS_Location.Barcode,
                wMS_Location.Status,
                wMS_Location.StorageTypeID,
                wMS_Location.UpdatedBy,
                wMS_Location.UpdatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Storage_Locations),
                    wMS_Location.UpdatedBy, "Locations", Actions.Update.ToString(),
                    String.Format("Locations# {0}/{1}/{2}/{3} in warehouse#{4} has been updated.", wMS_Location.Zone, wMS_Location.Aisle, wMS_Location.Bay, wMS_Location.Level, wMS_Location.WarehouseID.HasValue ? wMS_Location.WarehouseID.ToString() : ""));
            }

            BizObject.PurgeCacheItems("WMS_Location");
            BizObject.PurgeCacheItems("WMS_Space_stats");
            return ret;
        }


        /// <summary>
        /// Delete a Location
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteLocation(Int64 locationID)
        {
            bool ret = SiteProvider.WMS.DeleteLocation(locationID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Storage_Locations),
                    Globals.LoggedinUserID(), "Locations", Actions.Delete.ToString(),
                   String.Format("Location # " + locationID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }

            BizObject.PurgeCacheItems("WMS_Location");
            BizObject.PurgeCacheItems("WMS_Space_stats");
            return ret;
        }

        /// <summary>
        /// Returns a Location object filled with the data taken from the input LocationDetails
        /// </summary>
        private static Location GetLocationFromLocationDetails(LocationDetails wMS_Location)
        {
            return wMS_Location != null ? new Location(
                wMS_Location.LocationID,
                wMS_Location.WarehouseID,
                wMS_Location.Zone,
                wMS_Location.Aisle,
                wMS_Location.Bay,
                wMS_Location.Level,
                wMS_Location.Capacity,
                wMS_Location.Units,
                wMS_Location.Height,
                wMS_Location.Length,
                wMS_Location.Width,
                wMS_Location.LabelWidth,
                wMS_Location.LabelHeight,
                wMS_Location.LabelLength,
                wMS_Location.BayType,
                wMS_Location.Barcode,
                wMS_Location.Status,
                wMS_Location.StorageTypeID,
                wMS_Location.UpdatedBy,
                wMS_Location.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of Location objects filled with the data taken from the input list of LocationDetails
        /// </summary>
        internal static ListLocation GetLocationListFromLocationDetailsList(LocationDetails.ListLocationDetails recordset)
        {
            ListLocation list_wMS_Location = new ListLocation();
            recordset.ForEach(delegate(LocationDetails record)
            {
                list_wMS_Location.Add(Location.GetLocationFromLocationDetails(record));
            });
            return list_wMS_Location;
        }
        #endregion
    }
}