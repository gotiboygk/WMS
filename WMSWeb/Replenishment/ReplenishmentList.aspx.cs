//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday October 10, 2009  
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
using Excel;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_UnpackShipment : AdminBasePage        
    {
        protected void Page_Load(object sender, EventArgs e)
        {          
            if (!Page.IsPostBack)
            {
                OrderHeader.ListOrderHeader orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.Replenishment), Convert.ToInt32(SubOrderType.Replenishment), null, null, null, null, null, null, null, null);
                orders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.Replenishment), Convert.ToInt32(SubOrderType.DamageReplenishment), null, null, null, null, null, null, null, null));

                gvwOrderHeader.DataSource = orders;
                gvwOrderHeader.DataBind();
            }
            base.Page_Load(sender, e);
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

      

        #endregion


        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderHeader order = e.Row.DataItem as OrderHeader;

                ((GridView)e.Row.FindControl("gvwOrderLine")).DataSource = order.OrderLinesByOrderHeaderID;
                ((GridView)e.Row.FindControl("gvwOrderLine")).DataBind();
            }
        }


        protected void gvwOrderHeader_SelectedIndexChanged(object sender, EventArgs e)
        {
            OrderHeader order = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(gvwOrderHeader.SelectedValue));

            if (order != null)
            {
                foreach (OrderLine orderline in order.OrderLinesByOrderHeaderID)
                {
                    orderline.Status = OrderlineStatus.Received.ToString();
                    OrderLine.UpdateOrderLine(orderline);
                }

                OrderHeader.UpdateOrderHeader(order.OrderHeaderID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                ((Button)gvwOrderHeader.SelectedRow.FindControl("btnUpdate")).Enabled = false;

                PopupMsg("Record updated successfully.");
            }
        }
} 
}