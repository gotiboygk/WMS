//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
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
    public partial class Admin_Incoming_POView : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!Page.IsPostBack)
                {
                    if (Request.QueryString["vikatakavi"] != null)
                    {
                        Int64 orderheaderid = Convert.ToInt64(Request.QueryString["vikatakavi"]);

                        OrderHeader.ListOrderHeader orders =  OrderHeader.GetOrderHeadersParentID(orderheaderid);

                        OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

                        foreach (OrderHeader order in orders)
                        {
                            if ((Int64)order.WarehouseSupplimentID == this.CurrentWarehouseID)
                            {
                                orderlines.AddRange(OrderLine.GetOrderLinesOrderHeaderID(order.OrderHeaderID));
                                
                            }
                        }

                        gvwOrderLine.DataSource = orderlines;
                        gvwOrderLine.DataBind();

                    }
                }
            }
        }

        #region Grid events
        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwOrderLine_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderLine_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        #endregion

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            Response.Redirect("Picklist.aspx", true);
        }
    }
}