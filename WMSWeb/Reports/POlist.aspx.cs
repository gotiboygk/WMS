//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday November 26, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     
//
// </Introduction>
//----------------------------------------------------------------------------------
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

namespace QI.UI.Admin
{
    public partial class Reports_PO_List : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                gvwCombo.DataSource = OrderHeader.GetOrderHeadersSubOrderTypeID(Convert.ToInt32(OrderType.PO));
                gvwCombo.DataBind();
            }
            base.Page_Load(sender, e);
        }

        protected void gvwCombo_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.DataItem != null)
                {
                    OrderHeader order = (OrderHeader)e.Row.DataItem as OrderHeader;
                    GridView gdv = (GridView)e.Row.FindControl("gvwOrderLine");
                    gdv.DataSource = order.OrderLinesByOrderHeaderID;
                    gdv.DataBind();
                }
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwCombo.Rows.Count > 0)
            {

                GridViewExportUtil.Export("Pick List", gvwCombo);
            }
        }

    }
}