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
/// Summary description for STPutawayModel
/// </summary>

namespace QI.BLL.WMS
{
    public partial class STPutawayModel : QI.BLL.WMS.BaseWMS
    {
        public STPutawayModel()
        {

        }

        public static STPutawayModel[] GetSTPutawayModel(long CurrentWarehouseID, string Status, int startRowIndex, int maximumRows)
        {
            return WMSServiceProxy.GetDataFromWebServiceSTPutawayByPaging(CurrentWarehouseID, Status, startRowIndex, maximumRows);
        }

        public static int GetSTPutawayModelCount(long CurrentWarehouseID, string Status)
        {
            return WMSServiceProxy.GetDataFromWebServiceSTPutawayByPagingCount(CurrentWarehouseID, Status);
        }
    }
}
