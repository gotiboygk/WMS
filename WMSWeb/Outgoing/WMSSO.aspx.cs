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
using System.Transactions;

namespace QI.UI.Admin
{
    public partial class Admin_WMS_SO : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnAdd2List.Visible = this.IsInRole(Modules.Create_SO, AccessLevel.WriteAccess);
            btnSave.Visible = this.IsInRole(Modules.Create_SO, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                txtOrderDate.Text = Globals.GetDate().ToString("d");
                Session["AddSO"] = null;

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        this.PopupMsg("SO (" + Request.QueryString["vikatakavi"].ToString() + ") saved successfully.");
                        lblMsg.Text = "SO (" + Request.QueryString["vikatakavi"].ToString() + ") saved successfully.";
                    }
                }

                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
                ddlProductName.DataSource = products;
                ddlProductName.DataBind();
            }
            base.Page_Load(sender, e);
        }        
       
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (ddlProductName.SelectedValue != "" && txtComboQty.Text !="")
            {
                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlProductName.SelectedValue));
                if (product != null)
                {
                    if (product.StorageUOM.HasValue)
                    {
                        OrderLine.ListOrderLine orderlines = null;
                        if (Session["AddSO"] == null)
                        {
                            orderlines = new OrderLine.ListOrderLine();
                            Session["AddSO"] = orderlines;
                        }
                        else
                            orderlines = (OrderLine.ListOrderLine)Session["AddSO"];

                        OrderLine orderline = new OrderLine(0, 0, null, product.ProductSupplimentID, null, Convert.ToInt32(txtComboQty.Text),
                            null, product.StorageUOM, null, null, OrderlineStatus.Pending.ToString(), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null,null);
                        orderline.ProductSupplimentBySubProductSupplimentID = product;
                        orderline.UnitOfMeasureBySUOM = product.UnitOfMeasureByStorageUOM;

                        orderlines.Add(orderline);

                        gvwInventoryCombo.DataSource = orderlines;
                        gvwInventoryCombo.DataBind();
                    }
                    else
                        lblMsg.Text = ddlProductName.SelectedItem.Text + " : UOM not configured, please set UOM for all the products.";
                                    
                }
            }
        }

        protected void gvwOrderLine_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderLine_RowCreated(object sender, GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            OrderLine.ListOrderLine orderlines = null;
            if (Session["AddSO"] == null)
            {
                orderlines = new OrderLine.ListOrderLine();
                Session["AddSO"] = orderlines;
            }
            else
                orderlines = (OrderLine.ListOrderLine)Session["AddSO"];

            if (orderlines.Count > 0)
            {
                string wmsSo = "";
                /////using (TransactionScope scope = new TransactionScope())
                /////{
                try
                {
                    TransManager.BeginTransaction();
                    int k = 0;
                    Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Shipping));
                     wmsSo = seq.SqnceNo.ToString();
                    seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                    Sequenceno.UpdateSequenceno(seq);
                    string shipno = Globals.GetDate().ToString("yyyyMMddHHmmsss");

                    foreach (OrderLine orderline in orderlines)
                    {
                        k = k + 1;
                        OrderHeader order = new OrderHeader(0, wmsSo, wmsSo, DateTime.Parse(txtOrderDate.Text), null, Convert.ToInt32(OrderType.SO),
                          null, null, txtDocumentReference.Text, null, null, false, this.CurrentWarehouseID, null, Convert.ToByte(OrderStatus.Pending),
                          Convert.ToInt32(User.Identity.Name), Globals.GetDate(), Convert.ToInt64(ddlWarehouses.SelectedValue), null, ddlCountry.SelectedValue, null, Convert.ToInt32(SubOrderType.StockTransferOut), null, null,null,null);

                        OrderLine.ListOrderLine CurrentOrderLines = new OrderLine.ListOrderLine();
                        orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        orderline.UpdatedDate = Globals.GetDate();
                        orderline.ShipNo = Convert.ToDecimal(shipno + k.ToString());
                        CurrentOrderLines.Add(orderline);

                        order.OrderLines = CurrentOrderLines;
                        OrderHeader.InsertOrderHeader(order);
                    }
                    TransManager.CommitTransaction();
                }
                catch
                {
                    TransManager.RoleBackTransaction();
                }

                   ///// scope.Complete();                   
                /////}
                Session["AddSO"] = null;
                Response.Redirect("WMSSO.aspx?flag=11&vikatakavi=" + wmsSo, true);
            }
            else
                PopupMsg("Please add products to SO.");
        }


        protected void gvwInventoryCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            OrderLine.ListOrderLine orderlines = null;
            if (Session["AddSO"] == null)
            {
                orderlines = new OrderLine.ListOrderLine();
                Session["AddSO"] = orderlines;
            }
            else
                orderlines = (OrderLine.ListOrderLine)Session["AddSO"];

            orderlines.RemoveAt(gvwInventoryCombo.SelectedIndex);
            gvwInventoryCombo.DataSource = orderlines;
            gvwInventoryCombo.SelectedIndex = -1;
            gvwInventoryCombo.DataBind();
        }
}
}