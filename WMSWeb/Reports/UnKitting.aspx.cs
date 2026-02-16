//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Satuarday April 10, 2010  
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
    public partial class Reports_Internal_Kitting : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void gvwOrderHeader_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.DataItem != null)
                {
                    
                }
            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            DateTime? FromDate= null, ToDate=null;
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                FromDate = DateTime.Parse(txtFromDate.Text);
                ToDate = DateTime.Parse(txtToDate.Text);
            }

            
            OrderHeader.ListOrderHeader orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(OrderType.Unkitting), null, FromDate, ToDate, txtPONo.Text, null, null, null, null, null);
            
            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

            foreach (OrderHeader order in orders)
            {
                foreach (OrderLine orderline in order.OrderLinesByOrderHeaderID)
                {
                    orderline.OrderHeaderByOrderHeaderID = order;
                    orderlines.Add(orderline);
                }
            }

            gvwOrderHeader.DataSource = orderlines;
            gvwOrderHeader.DataBind();

        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {

                GridViewExportUtil.Export("Unkitting List", gvwOrderHeader);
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

        #endregion
    }
}