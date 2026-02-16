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
using System.Transactions;
using QI.BLL.WMS;
using QI.BLL.Inventory;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_Receive_goods : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            base.Page_Load(sender, e);
        }

        public string ViewShip(string OrderlineID)
        {
            return String.Format(@"return printReceiveNote('{0}');", OrderlineID.ToString());
        }

        public string ViewShip1(string OrderlineID)
        {
            return String.Format(@"javascript:PrintBarcode('{0}');", OrderlineID.ToString());
        }

      

        public string GetFactorQty()
        {
            string _result = "";
            if (counter == 0)
                _result = Qty1.ToString();
            else if (counter == 1)
                _result = Qty2.ToString();
            else if (counter == 2)
                _result = Qty3.ToString();
            else if (counter == 3)
                _result = Qty4.ToString();

            counter += 1;
            return _result;
        }

        int Qty1 = 0;
        int Qty2 = 0;
        int Qty3 = 0;
        int Qty4 = 0;
        int counter = 0;
       
      

        protected void btnSearch_Click(object sender, EventArgs e)
        {

            if (ddlSearch.SelectedValue == "Supplier")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(OrderType.PO), null, null, null, null,null, ddlSuppliers.SelectedValue, null, null, null);
            else if (ddlSearch.SelectedValue == "PO No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(OrderType.PO), null, null, null, txtSearch.Text, null, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Transaction ID")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(OrderType.PO), null, null, null, null, txtSearch.Text, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Document Ref")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, txtSearch.Text, null, null);
            else if (ddlSearch.SelectedValue == "External Ref")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "AWB No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, txtSearch.Text);
            else if (ddlSearch.SelectedValue == "Batch No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "Lot No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, null, null, txtSearch.Text);

              
            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                DateTime fromDate = Convert.ToDateTime(txtSearch.Text);
                DateTime toDate = fromDate.AddDays(1).AddMinutes(-1);

                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(OrderType.PO), null, fromDate, toDate, null, null, null, null, null, null);
            }                  
            gvwOrderHeader.DataBind();

            if (gvwOrderHeader.Rows.Count > 0)
            {
                PanelGrid.Visible = true;                
            }
            else
            {
                PanelGrid.Visible = false;                
                PopupMsg("No records found.");
            }

            ChangeSearch();
        }

        protected void ddlSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlSuppliers.SelectedValue = "";
            ChangeSearch();
        }

        private void ChangeSearch()
        {
            if (ddlSearch.SelectedValue == "Supplier")
            {
                ddlSuppliers.Visible = true;
                if (ddlSuppliers.Items.Count < 2)
                {
                    Supplier.ListSupplier suppliers = Supplier.GetSuppliers();
                    ddlSuppliers.DataSource = suppliers;
                    ddlSuppliers.DataBind();
                }
                txtSearch.Visible = false;
                imgOrderDate.Visible = false;
                cvOrderDate.Enabled = false;
                calOrderDate.Enabled = false;
                rfvSuppliers.Enabled = true;
                rfvSearch.Enabled = false;
                cvOrderDate.Enabled = false;
                    
            }
            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                ddlSuppliers.Visible = false;
                txtSearch.Visible = true;
                imgOrderDate.Visible = true;
                cvOrderDate.Enabled = true;
                calOrderDate.Enabled = true;
                rfvSuppliers.Enabled = false;
                rfvSearch.Enabled = true;
                cvOrderDate.Enabled = true;
            }
            else
            {
                
                txtSearch.Visible = true;
                rfvSearch.Enabled = true;
                ddlSuppliers.Visible = false;
                imgOrderDate.Visible = false;
                cvOrderDate.Enabled = false;
                calOrderDate.Enabled = false;
                rfvSuppliers.Enabled = false;               
                cvOrderDate.Enabled = false;
            }
        }

        protected void gvwOrderHeader_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect("ReceiveGoods.aspx?vikatakavi=" + gvwOrderHeader.DataKeys[gvwOrderHeader.SelectedIndex].Value.ToString(), true);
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