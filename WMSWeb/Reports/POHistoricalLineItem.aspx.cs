using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using QI.BLL.WMS;
using QI;
using System.Data.SqlClient;
using System.Collections.Generic;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Reports_POHistoricalLineItem : AdminBasePage//System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string childID = Request.QueryString["childID"];
            string ID = childID.Substring(0, childID.IndexOf("@"));
            string subOrderType = childID.Substring(childID.IndexOf("@") + 1, childID.Length - (childID.IndexOf("@") + 1));

            var wmsService = new BLL.WMS.WMSService();
            wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            wmsService.SetPolicy("ClientPolicy");
            WMSService.Timeout = 5 * 60 * 1000;
            var ds = wmsService.GetDetailsForPOIncomingOrderReport(this.CurrentWarehouseID, "", "", subOrderType, null, null, "", ID, 2, Convert.ToInt32(Globals.LoggedinUserID()));
            Session["POHistoricalData"] = ds;

            gvwPOHistoricalItem.PageIndex = 0;
            gvwPOHistoricalItem.DataSource = ds;
            gvwPOHistoricalItem.DataBind();
        }

        
        protected void gvwPOHistoricalItem_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        protected void gvwPOHistoricalItem_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.gvwPOHistoricalItem.PageIndex = e.NewPageIndex;
            this.gvwPOHistoricalItem.DataSource = Session["POHistoricalData"];
            this.gvwPOHistoricalItem.DataBind();
        }
        protected void gvwPOHistoricalItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        protected void gvwPOHistoricalItem_RowCreated(object sender, GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

    }
}
