using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using QI.BLL.WMS;

namespace QI.BLL.WMS
{
    /// <summary>
    /// Summary description for StockTypeLite
    /// </summary>
    public class StockTypeLite : BaseWMS
    {
        public StockTypeLite()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public static DropdownListModelInt[] GetStockTypeLite()
        {
            if (BaseWMS.Cache.Get("StockTypes") != null)
            {
                return BaseWMS.Cache.Get("StockTypes") as DropdownListModelInt[];
            }
            else 
            {
                var stocktypes = WMSServiceProxy.GetStockTypesLite();
                BaseWMS.Cache.Insert("StockTypes", stocktypes);

                return stocktypes;
            }
        }

        public static DropdownListModelInt[] GetSubStockTypeLite(int TypeID) 
        {
            var Key = string.Format("SubStockTypes_{0}", TypeID);

            if (BaseWMS.Cache.Get(Key) != null)
            {
                return BaseWMS.Cache.Get(Key) as DropdownListModelInt[];
            }
            else
            {
                var substocktypes = WMSServiceProxy.GetStockTypesParentByStockTypeID(TypeID);
                BaseWMS.Cache.Insert(Key, substocktypes);

                return substocktypes;
            }
        }
    }
}
