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
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    public partial class Location : BaseWMS
    {
        #region ListLocation custom collection extensions
        public partial class ListLocation : List<Location>
        {
        // your user cutom code for ListLocation goes here
        }
        #endregion
        
        #region user content at Location level
        // just rename this file to LocationDetails.cs and you're away
        // this would probably contain collection and parent objects plus static methods and any
        // other custom business logic

        /// <summary>
        /// Insert a Location
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertLocationWithRange(Int64? warehouseID, string zone, string aisle1, string bay1, string level1,
            string aisle2, string bay2, string level2, int? capacity, int? units, decimal? height, 
            decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength,
            string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertLocationWithRange(new LocationDetails(
                0,
                warehouseID,
                zone,
                null,
                null,
                null,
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
                updatedDate),
                aisle1,
                bay1,
                level1,
                aisle2,
                bay2,
                level2);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Relocation),
                    updatedBy, "Locations", Actions.Add.ToString(),
                    String.Format("Locations from {0}/{1}/{2}/{3} to {4}/{5}/{6}/{7} in warehouse#{8} has been created.", zone,aisle1,bay1,level1,zone,aisle2,bay2,level2, warehouseID.HasValue ? warehouseID.ToString() : ""));
            }

            BizObject.PurgeCacheItems("WMS_Location");
            BizObject.PurgeCacheItems("WMS_Space_stats");
            return ret;
        }

        /// <summary>
        ///  Returns a collection with all Location by Status
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocationsStatus(string status, Int64 warehouseSupplID)
        {
            return Location.GetLocationsStatus(status, warehouseSupplID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocationsStatus(string status,Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_WMS_Location = null;

            string key = "WMS_LocationGetLocationsStatusStatus_" + warehouseSupplID.ToString() + "_" + status.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Location = (ListLocation)data;
            }
            else
            {
                list_WMS_Location = Location.GetLocationListFromLocationDetailsList(SiteProvider.WMS.GetLocationsStatus(status, warehouseSupplID,  sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Location);
            }
            return list_WMS_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsStatusCount(string status, Int64 warehouseSupplID)
        {
            int LocationCount = 0;
            string key = "WMS_LocationGetLocationsStatusStatus_" + warehouseSupplID.ToString() + "_" + status.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsStatusCount(status, warehouseSupplID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }


        /// <summary>
        /// Returns the Available space for a specific Location
        /// </summary>
        public static decimal GetLocationsAvailableSpace(Int64 locationID)
        {
            decimal LocationAvailableSpace = 0;
            string key = "WMS_Space_stats_LocationID_" + locationID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationAvailableSpace = (decimal)data;
            }
            else
            {
                LocationAvailableSpace = SiteProvider.WMS.GetLocationsAvailableSpace(locationID);
                BaseWMS.CacheData(key, LocationAvailableSpace);
            }
            return LocationAvailableSpace;
        }

        /// <summary>
        /// Returns the No of Locations are available with specified Space
        /// </summary>
        public static int GetLocationsCountWithSpecifiedSpace(decimal requiredSpace, Int64 warehouseSupplID)
        {
            int LocationCount = 0;
            string key = "WMS_Space_stats_WarehouseID_" + warehouseSupplID.ToString() + "_" + requiredSpace.ToString();

            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsCountWithSpecifiedSpace(requiredSpace, warehouseSupplID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }

        /// <summary>
        /// Returns the location which have very near space left in that
        /// </summary>
        public static Int64 GetLocationWithSpecifiedSpace(decimal requiredSpace, Int64 warehouseSupplID)
        {
            Int64 LocationCount = -1;
            string key = "WMS_Space_stats_LocationWarehouseID_" + warehouseSupplID.ToString() + "_" + requiredSpace.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (Int64)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationWithSpecifiedSpace(requiredSpace, warehouseSupplID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }

        /// <summary>
        /// Returns the location which have very near space left in that
        /// </summary>
        public static Int64 GetLocationWithSpecifiedSpace(int ProductQuantity, decimal ProductHeight, decimal ProductWidth, decimal ProductLength, Int64 warehouseSupplID)
        {
            Int64 LocationCount = -1;
            string key = "WMS_Space_stats_LocationWarehouseID_" + warehouseSupplID.ToString() + "_" + ProductQuantity.ToString() + "_" + ProductHeight.ToString() + "_" + ProductWidth.ToString() + "_" + ProductLength.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (Int64)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationWithSpecifiedSpace(ProductQuantity, ProductHeight, ProductWidth, ProductLength, warehouseSupplID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }

        /// <summary>
        ///  Returns a collection with all Location by Status
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocationsStatusWithSpace(string status, Int64 warehouseSupplID)
        {
            return Location.GetLocationsStatusWithSpace(status, warehouseSupplID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocationsStatusWithSpace(string status, Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_WMS_Location = null;

            string key = "WMS_Space_stats_" + warehouseSupplID.ToString() + "_" + status.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Location = (ListLocation)data;
            }
            else
            {
                LocationDetails.ListLocationDetails  listLocDet = SiteProvider.WMS.GetLocationsStatusWithSpace(status, warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows);
                list_WMS_Location = new ListLocation();
                listLocDet.ForEach(delegate(LocationDetails record)
                {
                    list_WMS_Location.Add(Location.GetLocationFromLocationDetails1(record));
                });
               
                BaseWMS.CacheData(key, list_WMS_Location);
            }
            return list_WMS_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsStatusWithSpaceCount(string status, Int64 warehouseSupplID)
        {
            int LocationCount = 0;
            string key = "WMS_Space_stats_" + warehouseSupplID.ToString() + "_" + status.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsStatusCount(status, warehouseSupplID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }





        /// <summary>
        ///  Returns a collection with all Location by StorageTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocationsStorageTypeID(int storageTypeID, Int64 warehouseSupplID)
        {
            return Location.GetLocationsStorageTypeID(storageTypeID, warehouseSupplID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocationsStorageTypeID(int storageTypeID,  Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_WMS_Location = null;

            string key = "WMS_LocationGetLocationsStorageTypeIDStorageTypeID_" + warehouseSupplID.ToString() + "_" + storageTypeID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            //object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    list_WMS_Location = (ListLocation)data;
            //}
            //else
            //{
                list_WMS_Location = Location.GetLocationListFromLocationDetailsList(SiteProvider.WMS.GetLocationsStorageTypeID(storageTypeID, warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Location);
            //}
            return list_WMS_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsStorageTypeIDCount(int storageTypeID, Int64 warehouseSupplID)
        {
            int LocationCount = 0;
            string key = "WMS_LocationGetLocationsStorageTypeIDStorageTypeID_" + warehouseSupplID.ToString() + "_" + storageTypeID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsStorageTypeIDCount(storageTypeID, warehouseSupplID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }


        /// <summary>
        /// Returns a collection with all Location
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListLocation GetLocations(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID)
        {
            return Location.GetLocations(FromLocationID, ToLocationID,warehouseSupplID, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Location
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListLocation GetLocations(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListLocation list_Location = null;
            string key = "WMS_Location_GetLocations_" + warehouseSupplID.ToString() +"_" + FromLocationID.ToString() + "_" + ToLocationID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Location = (ListLocation)data;
            }
            else
            {
                list_Location = Location.GetLocationListFromLocationDetailsList(SiteProvider.WMS.GetLocations(FromLocationID,ToLocationID,warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Location);
            }
            return list_Location;
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        public static int GetLocationsCount(Int64 FromLocationID, Int64 ToLocationID, Int64 warehouseSupplID)
        {
            int LocationCount = 0;
            string key = "WMS_Location_GetLocationsCount_" + warehouseSupplID.ToString() + "_" + FromLocationID.ToString() + "_" + ToLocationID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                LocationCount = (int)data;
            }
            else
            {
                LocationCount = SiteProvider.WMS.GetLocationsCount(FromLocationID, ToLocationID, warehouseSupplID);
                BaseWMS.CacheData(key, LocationCount);
            }
            return LocationCount;
        }


        /// <summary>
        /// Returns a Location object filled with the data taken from the input LocationDetails
        /// </summary>
        private static Location GetLocationFromLocationDetails1(LocationDetails wMS_Location)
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
                wMS_Location.UpdatedDate,
                wMS_Location.ActualSpace,
                wMS_Location.UsedSpace) : null;
        }



        #endregion
    }
}