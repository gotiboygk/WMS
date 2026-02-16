using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using QI.BLL.WMS;

/// <summary>
/// Summary description for Location
/// </summary>
public class LocationLite : BaseWMS
{
    public LocationLite()
	{
		//
		// TODO: Add constructor logic here
		//
	}


    public static DropdownListModelLong[] GetLocations(string StorageTypeID, long WarehouseID) 
    {
        DropdownListModelLong[] locationlist;

        var isExist = false;
        var locDict = new Dictionary<string,DropdownListModelLong[]>();
        var Key = string.Format("{0}_{1}", StorageTypeID, WarehouseID);
        var CacheKey = "LocationDict";

        if (BaseWMS.Cache.Get(CacheKey) != null)
        {
            locDict = BaseWMS.Cache.Get(CacheKey) as Dictionary<string, DropdownListModelLong[]>;

            if (locDict.ContainsKey(Key))
            {
                isExist = true;
                locationlist = locDict[Key];
                return locationlist;
            }                
        }

        if (BaseWMS.Cache.Get(CacheKey) == null || (BaseWMS.Cache.Get(CacheKey) != null && !isExist))
        {
            locationlist = WMSServiceProxy.GetLocationsByStorageTypeID(Convert.ToInt32(StorageTypeID), WarehouseID);
            locDict.Add(Key, locationlist);
            BaseWMS.Insert(CacheKey, locDict);

            return locationlist;
        }

        return null;
    }
}
