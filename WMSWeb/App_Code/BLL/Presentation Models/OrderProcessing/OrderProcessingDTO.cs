using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for OrderProcessingDTO
/// </summary>
namespace QI.BLL.WMS
{
    public partial class OrderProcessingDTO : QI.BLL.WMS.BaseWMS
    {
        public static List<OrderProcessingDTO> GetAdvTranShipments(OrderProcSearchParameters parameter, string allowMultiWarehouse, string Status,int startRowIndex, int maximumRows)
        {
            return WMSServiceProxy.GetDataFromWebServiceOrderProcAdvTrans(parameter, allowMultiWarehouse, Status, startRowIndex, maximumRows).ToList();
        }

        public static int GetAdvTranShipmentsCount(OrderProcSearchParameters parameter, string allowMultiWarehouse, string Status)
        {
            return WMSServiceProxy.GetDataFromWebServiceOrderProcAdvTransCount(parameter, allowMultiWarehouse, Status);
        }
    }
}
