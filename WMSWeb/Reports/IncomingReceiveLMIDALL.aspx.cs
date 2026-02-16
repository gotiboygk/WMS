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
    public partial class Admin_Putaway_receive_lMID_v2 : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["vikatakavi"] != null)
                {
                    if (Globals.IsNumeric(Request.QueryString["vikatakavi"]))
                    {
                        OrderLine.ListOrderLine orders = OrderLine.GetOrderLinesOrderHeaderID(Convert.ToInt64(Request.QueryString["vikatakavi"]));

                        OrderLine.ListOrderLine orders1 = new OrderLine.ListOrderLine();

                        foreach (OrderLine order in orders)
                        {
                            if (!String.IsNullOrEmpty(order.LMID1))
                            {
                                orders1.Add(order);
                            }
                        }

                        gvwOrderLine.DataSource = orders1;
                        gvwOrderLine.DataBind();
                    }
                }
            }
            base.Page_Load(sender, e);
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

        public string GetImagePath(object src)
        {
            string result="";
            if (src != null)
            {
                if (!string.IsNullOrEmpty(src.ToString()))
                {
                    result = @"~/BarcodeFetch.ashx?vikatakavi=" + src.ToString();
                }
            }
            return result;
        }

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderLine orderline = e.Row.DataItem as OrderLine;
                Literal ltl = (Literal)e.Row.FindControl("ltlText");

                Inventory inventory = Inventory.GetInventoryByID(orderline.LMID1);
                ltl.Text = "<br>" + orderline.ProductSupplimentBySubProductSupplimentID.ProductName + "(" + orderline.ProductSupplimentBySubProductSupplimentID.ProductID + ")<br>";
                if (inventory != null)
                {
                    ltl.Text += inventory.LocationByLocationID.DefaultLookUpText;
                }
            }
        }
}
}