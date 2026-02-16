using System;
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Web.Services.Protocols;


namespace QI.BLL.WMS
{
    public partial class NewStockTransferOrders : BaseWMS
    {
        public string NewOrders(OrderProcNewSTParameter[] parameter, long CurrentWarehouseID, int UserID)
        {
            return WMSServiceProxy.OrderProcCreateNewOrders(parameter, CurrentWarehouseID, UserID);
        }
    }
}