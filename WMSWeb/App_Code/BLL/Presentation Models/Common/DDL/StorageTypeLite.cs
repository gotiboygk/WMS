using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using QI.BLL.WMS;

namespace QI.BLL.WMS
{
    /// <summary>
    /// Summary description for StorageTypeLite
    /// </summary>
    public class StorageTypeLite : BaseWMS
    {
        public StorageTypeLite()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public static DropdownListModelInt[] GetStorageTypeLite()
        {
            //return WMSServiceProxy.GetStorageTypesLite();

            if (BaseWMS.Cache.Get("StorageTypes") != null)
            {
                return BaseWMS.Cache.Get("StorageTypes") as DropdownListModelInt[];
            }
            else 
            {
                var storagetypes = WMSServiceProxy.GetStorageTypesLite();
                BaseWMS.Cache.Insert("StorageTypes", storagetypes);

                return storagetypes;
            }
        }
    }
}
