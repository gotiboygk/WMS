using System;
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Web.Services.Protocols;


namespace QI.BLL.WMS
{
    public partial class OrderProcCommon : BaseWMS
    {
        public static bool isWarehouseAccessible(long CurrentWarehouseID, int UserID)
        {
            var exceptionList = System.Configuration.ConfigurationManager.AppSettings["BlockWHAccess"];
            var exceptionWHIDs = exceptionList.Split(';');
            return WMSServiceProxy.isValidWarehouseOrderProc(CurrentWarehouseID, UserID, exceptionWHIDs);
        }
    }
}

