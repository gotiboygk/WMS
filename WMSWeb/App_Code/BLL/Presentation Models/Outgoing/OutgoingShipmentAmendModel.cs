using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

/// <summary>
/// Proxy to the search function for Outgoing\ShipmentAmend. 
/// Added by Steven on 24-Nov-2011.
/// </summary>
namespace QI.BLL.WMS
{
    public partial class OutgoingShipmentAmendModel : QI.BLL.WMS.BaseWMS
    {
        public OutgoingShipmentAmendModel()
        {
        }

        public static OutgoingShipmentAmendModel[] GetRecords(OutgoingSOAmendSearchParameter parameter, int startPageIndex, int pageSize)
        {
            return WMSServiceProxy.OutgoingSOAmendSearch(parameter, startPageIndex, pageSize);
        }

        public static int GetRecordsCount(OutgoingSOAmendSearchParameter parameter)
        {
            return WMSServiceProxy.OutgoingSOAmendSearchCount(parameter);
        }

        public static OutgoingShipmentAmendModel[] GetPODRecords(OutgoingSOAmendSearchParameter parameter, int startPageIndex, int pageSize)
        {
            return WMSServiceProxy.OutgoingPODSearch(parameter, startPageIndex, pageSize);
        }

        public static int GetPODRecordsCount(OutgoingSOAmendSearchParameter parameter)
        {
            return WMSServiceProxy.OutgoingPODSearchCount(parameter);
        }
    }
}
