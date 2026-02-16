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
using QI.BLL.Inventory;
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_PackingLabel : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Session["PrintPackingLabel"] != null)
                {
                    OrderHeader.ListOrderHeader orderPacking = (OrderHeader.ListOrderHeader)Session["PrintPackingLabel"];

                    /* its based on old logic. doesnt work. commented on 29/03/2009
                    foreach (OrderHeader order in orderPacking)
                    {
                        bool isfound = false;
                        foreach (OrderHeader order1 in orderPacking)
                        {
                           
                            if (order.OrderHeaderID == order1.OrderHeaderID)
                            {
                                if(isfound)
                                       order.UpdatedBy = 1;
                                else
                                       order.UpdatedBy = 0;

                                   isfound = true;
                            }
                            else
                                order.UpdatedBy = 0;

                        }
                    }
                     */

                    gvwOrderHeader.DataSource = orderPacking;
                    gvwOrderHeader.DataBind();
                }
                else
                {
                    if (Request.QueryString["vikatakavi"] != null)
                    {
                        if (Globals.IsNumeric(Request.QueryString["vikatakavi"]))
                        {
                            OrderHeader.ListOrderHeader orderPacking = new OrderHeader.ListOrderHeader();

                            orderPacking.Add(OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"])));
                            gvwOrderHeader.DataSource = orderPacking;
                            gvwOrderHeader.DataBind();
                        }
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
            e.Row.Style.Add("page-break-after", "always");
        }

        #endregion

        public string GetSummary(object orderslines)
        {
            StringBuilder str = new StringBuilder();

            if (orderslines != null)
            {
                OrderLine.ListOrderLine orders = (OrderLine.ListOrderLine)orderslines;
                foreach (OrderLine order in orders)
                {
                    str.Append("&nbsp;&nbsp;" + order.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + order.ProductSupplimentBySubProductSupplimentID.ProductID + ")<br>");
                }
            }
            return str.ToString();
        }


        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {


                OrderHeader order = e.Row.DataItem as OrderHeader;
                /* commented on 29/03/2009 by sudhakar
                e.Row.Visible = (int)order.UpdatedBy != 1;                
                */

                if ((int)order.SubOrderType == (int)SubOrderType.StockTransferOut)
                    ((Label)e.Row.FindControl("lblIRID")).Text = order.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
                else
                    ((Label)e.Row.FindControl("lblIRID")).Text = order.CustomerReference;


            }
        }
    }
}