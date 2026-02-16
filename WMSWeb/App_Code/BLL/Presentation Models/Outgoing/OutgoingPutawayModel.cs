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
/// Proxy to the function GetData4OutgoingUnpackPutawayByPaging() for Outgoing\Putaway. 
/// Added by Steven on 14-Sep-2011.
/// </summary>
namespace QI.BLL.WMS
{
    public partial class OutgoingPutawayModel : QI.BLL.WMS.BaseWMS
    {
        public OutgoingPutawayModel()
        {
        }

        public static OutgoingPutawayModel[] GetOutgoingPutawayModel(long currentWarehouseID, bool checkOnlyAvailableInvenotry, string status, int startRowIndex, int maximumRows)
        {
            var result = WMSServiceProxy.GetData4OutgoingUnpackPutawayByPaging(currentWarehouseID, checkOnlyAvailableInvenotry, status, startRowIndex, maximumRows);
            return result;
        }

        public static int GetOutgoingPutawayModelCount(long currentWarehouseID, bool checkOnlyAvailableInvenotry, string status)
        {
            var result = WMSServiceProxy.GetData4OutgoingUnpackPutawayCount(currentWarehouseID, checkOnlyAvailableInvenotry, status);
            return result;
        }
    }
}
