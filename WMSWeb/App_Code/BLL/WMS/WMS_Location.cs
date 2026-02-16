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
    public partial class Location : BaseWMS
    {
        #region ListLocation custom collection
        public partial class ListLocation : List<Location>
        {
            public ListLocation() { }

        }

        public Location()
        {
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

        private static ListLocation converter(Location[] objects)
        {
            ListLocation list = new ListLocation();
            foreach (Location obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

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



        #region  Locations


        /// <summary>
        /// Returns a collection with all Location
        /// </summary>       
        public static Location.ListLocation GetLocations()
        {
            return GetLocations("", 0, BizObject.MAXROWS);
        }

        public static Location.ListLocation GetLocations(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocations(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsCount()
        {
            return WMSServiceProxy.GetLocationsCount();
        }


        /// <summary>
        ///  Returns a collection with all Location by StorageTypeID
        /// </summary>

        public static Location.ListLocation GetLocationsStorageTypeID(int storageTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocationsStorageTypeID(storageTypeID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsStorageTypeIDCount(int storageTypeID)
        {
            return WMSServiceProxy.GetLocationsStorageTypeIDCount(storageTypeID);
        }

        /// <summary>
        ///  Returns a collection with all Location by Units
        /// </summary>

        public static Location.ListLocation GetLocationsUnits(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocationsUnits(uOMID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsUnitsCount(int uOMID)
        {
            return WMSServiceProxy.GetLocationsUnitsCount(uOMID);
        }

        /// <summary>
        ///  Returns a collection with all Location by UpdatedBy
        /// </summary>

        public static Location.ListLocation GetLocationsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocationsUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetLocationsUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all Location by Status
        /// </summary>

        public static Location.ListLocation GetLocationsStatus(string status, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocationsStatus(status, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsStatusCount(string status)
        {
            return WMSServiceProxy.GetLocationsStatusCount(status);
        }


        /// <summary>
        ///  Returns a collection with all Location by WarehouseID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocationsWarehouseID(Int64 warehouseSupplID)
        {
            return GetLocationsWarehouseID(warehouseSupplID, "", 0, BizObject.MAXROWS);
        }


        /// <summary>
        ///  Returns a collection with all Location by WarehouseID
        /// </summary>        
        public static Location.ListLocation GetLocationsWarehouseID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocationsWarehouseID(warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsWarehouseIDCount(Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetLocationsWarehouseIDCount(warehouseSupplID);
        }



        /// <summary>
        /// Returns an object of Location filtered by id
        /// </summary>

        public static Location GetLocationByID(Int64 locationID)
        {
            return WMSServiceProxy.GetLocationByID(locationID);
        }


        /// <summary>
        /// Insert a Location and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>

        public static int InsertLocationWithChild(Location location)
        {
            return WMSServiceProxy.InsertLocationWithChild(location);
        }

        /// <summary>
        /// Insert a Location
        /// </summary>

        public static int InsertLocation(Int64? warehouseID, string zone, short? aisle, short? bay, short? level, int? capacity, int? units, decimal? height, decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength, string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertLocation(warehouseID, zone, aisle, bay, level, capacity, units, height, length, width, labelWidth, labelHeight, labelLength, bayType, barcode, status, storageTypeID, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a Location
        /// </summary>

        public static bool UpdateLocation(Location wMS_Location)
        {
            return WMSServiceProxy.UpdateLocation(wMS_Location);
        }


        /// <summary>
        /// Delete a Location
        /// </summary>

        public static bool DeleteLocation(Int64 locationID)
        {
            return WMSServiceProxy.DeleteLocation(locationID);
        }

        #region Custom Location Methods

        /// <summary>
        /// Insert a Location
        /// </summary>

        public static int InsertLocationWithRange(Int64? warehouseID, string zone, string aisle1, string bay1, string level1,
            string aisle2, string bay2, string level2, int? capacity, int? units, decimal? height,
            decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength,
            string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertLocationWithRange(warehouseID, zone, aisle1, bay1, level1, aisle2, bay2, level2, capacity, units, height,
                                                     length, width, labelWidth, labelHeight, labelLength,
                                                     bayType, barcode, status, storageTypeID, updatedBy, updatedDate);
        }

        /// <summary>
        ///  Returns a collection with all Location by Status
        /// </summary>

        public static Location.ListLocation GetLocationsStatusWarehouseID(string status, Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocationsStatusWarehouseID(status, warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsStatusWarehouseIDCount(string status, Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetLocationsStatusWarehouseIDCount(status, warehouseSupplID);
        }


        /// <summary>
        /// Returns the Available space for a specific Location
        /// </summary>

        public static decimal GetLocationsAvailableSpace(Int64 locationID)
        {
            return WMSServiceProxy.GetLocationsAvailableSpace(locationID);
        }

        /// <summary>
        /// Returns the No of Locations are available with specified Space
        /// </summary>

        public static int GetLocationsCountWithSpecifiedSpace(decimal requiredSpace, Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetLocationsCountWithSpecifiedSpace(requiredSpace, warehouseSupplID);
        }

        /// <summary>
        /// Returns the location which have very near space left in that
        /// </summary>

        public static Int64 GetLocationWithSpecifiedSpace(decimal requiredSpace, Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetLocationWithSpecifiedSpace(requiredSpace, warehouseSupplID);
        }


        /// <summary>
        /// Returns the location which have very near space left in that
        /// </summary>

        public static Int64 GetLocationWithSpecifiedSpace(int ProductQuantity, decimal ProductHeight, decimal ProductWidth, decimal ProductLength, Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetLocationWithSpecifiedSpaceStatistics(ProductQuantity, ProductHeight, ProductWidth, ProductLength, warehouseSupplID);
        }

        /// <summary>
        ///  Returns a collection with all Location by Status
        /// </summary>

        public static Location.ListLocation GetLocationsStatusWithWarehouseSpace(string status, Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocationsStatusWithWarehouseSpace(status, warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsStatusWithWarehouseSpaceCount(string status, Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetLocationsStatusWithWarehouseSpaceCount(status, warehouseSupplID);
        }

        /// <summary>
        ///  Returns a collection with all Location by StorageTypeID
        /// </summary>        
        public static Location.ListLocation GetLocationsStorageTypeID(int storageTypeID, Int64 warehouseSupplID)
        {
            return GetLocationsStorageTypeID(storageTypeID, warehouseSupplID, "", 0, MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all Location by StorageTypeID
        /// </summary>        
        public static Location.ListLocation GetLocationsStorageTypeID(int storageTypeID, Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocationsStorageTypeIDWarehouseID(storageTypeID, warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsStorageTypeIDCount(int storageTypeID, Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetLocationsStorageTypeIDWarehouseIDCount(storageTypeID, warehouseSupplID);

        }


        /// <summary>
        /// Returns a collection with all Location
        /// </summary>        
        public static Location.ListLocation GetLocationsRangeInWarehouse(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID)
        {
            return GetLocationsRangeInWarehouse(FromLocationID, ToLocationID, warehouseSupplID, "", 0, MAXROWS);
        }


        /// <summary>
        /// Returns a collection with all Location
        /// </summary>        
        public static Location.ListLocation GetLocationsRangeInWarehouse(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetLocationsRangeInWarehouse(FromLocationID, ToLocationID, warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>

        public static int GetLocationsRangeInWarehouseCount(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetLocationsRangeInWarehouseCount(FromLocationID, ToLocationID, warehouseSupplID);
        }


        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateLocation(Int64 locationID, Int64? warehouseID, string zone, short? aisle, short? bay, short? level, int? capacity, int? units, decimal? height, decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength, string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.UpdateLocation(new Location(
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

        #endregion

        #endregion
    }
}