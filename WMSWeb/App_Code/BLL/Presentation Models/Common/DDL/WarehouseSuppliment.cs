using System;
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Web.Services.Protocols;


namespace QI.BLL.WMS
{
    public partial class WarehouseSuppliment : BaseWMS
    {
        public List<DropdownListModelLong> GetWarehouseSupplimentsLite(long? CurrentWarehouseID)
        {
            var warehousees = WMSServiceProxy.GetWarehouseSupplimentsLite("", 0, MAXROWS).OrderBy(t => t.DataText).ToList();

            if (CurrentWarehouseID.HasValue)
                warehousees.RemoveAll(wh => wh.DataValue.Equals(CurrentWarehouseID));

            return warehousees;
        }
    }
}