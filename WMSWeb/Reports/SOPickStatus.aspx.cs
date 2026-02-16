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
    public partial class Reports_Outgoing_SOs : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void gvwOrderHeader_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (txtFromDate.Text == "" && txtToDate.Text == "" && txtBatchNo.Text == "" && txtPONo.Text == "")
            {
                PopupMsg("Please enter any search value");
                return ;
            }
            DateTime? FromDate= null, ToDate=null;
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                FromDate = DateTime.Parse(txtFromDate.Text);
                ToDate = DateTime.Parse(txtToDate.Text);
            }

            OrderHeader.ListOrderHeader orders =new OrderHeader.ListOrderHeader();
            int? subordertype=null;
            int? ordertype = null;
            if (ddlPOType.SelectedValue != "")
            {
                subordertype = Convert.ToInt32(ddlPOType.SelectedValue);

                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Delivered), ordertype, subordertype, FromDate, ToDate, txtPONo.Text, null, null, null, null, null, txtBatchNo.Text, null);
            }
            else
            {
                ordertype = Convert.ToInt32(OrderType.RepOfficeOutgoing);
                orders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Delivered), ordertype, ordertype, FromDate, ToDate, txtPONo.Text, null, null, null, null, null, txtBatchNo.Text, null));
                ordertype = Convert.ToInt32(OrderType.Stockiest);
                orders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Delivered), ordertype, ordertype, FromDate, ToDate, txtPONo.Text, null, null, null, null, null, txtBatchNo.Text, null));

            }

            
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

                GridViewExportUtil.Export("Outgoing List", gvwOrderHeader);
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

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            if (!Page.IsPostBack)
            {
                if (Request["vikatakavi"] != null )
                {
                    try
                    {
                        DataSet ds = QI.BLL.Inventory.Product.GetShipmentInfo(Request["vikatakavi"].ToString());
                        if (ds.Tables.Count > 0)
                            gvwResult.DataSource = ds.Tables[0];
                        gvwResult.DataBind();
                    }
                    catch {  }
                }
            }
        }

        #endregion
    }
}