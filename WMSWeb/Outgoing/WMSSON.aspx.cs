//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     2011/9/19     James               Add try catch block and Insert tracking log for Page_Load and btnSave_Click   
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using QI.BLL.WMS;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.Inventory;
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Admin_WMS_SO : AdminBasePage
    {
        /// <summary>
        /// Page method for getting product list
        /// </summary>
        /// <param name="prefixText">User wording</param>
        /// <param name="count">Number of wording to fire the event</param>
        /// <returns>a result return by the webservice wsGetProdList</returns>
        [System.Web.Services.WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string[] wsGetProdList(string prefixText, int count)
        {
            var service = new WMSQNDBService();
            service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            service.SetPolicy("ClientPolicy");
            return service.wsGetProdList(prefixText, count);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                objWarehouseSupplimentList.SelectParameters.Add("CurrentWarehouseID", this.CurrentWarehouseID.ToString());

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
                }
                base.Page_Load(sender, e);
                aceProduct.ServiceMethod = "wsGetProdList";
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Globals.LoggedinUserID(), ex.StackTrace);
            }
        }        

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblMsg.Text = string.Empty;
            if (!string.IsNullOrEmpty(txtProduct.Text.Trim()) && !string.IsNullOrEmpty(txtComboQty.Text.Trim()))
            {
                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByCode(GetProductID());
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
                            null, product.StorageUOM, null, null, OrderlineStatus.Pending.ToString(), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
                        orderline.ProductSupplimentBySubProductSupplimentID = product;
                        orderline.UnitOfMeasureBySUOM = product.UnitOfMeasureByStorageUOM;

                        orderlines.Add(orderline);

                        gvwInventoryCombo.DataSource = orderlines;
                        gvwInventoryCombo.DataBind();
                    }
                    else
                        lblMsg.Text = string.Format("{0} : UOM not configured, please set UOM for all the products.", txtProduct.Text);

                }
                else
                {
                    lblMsg.Text = "Please input a correct Product Code.";
                }
            }
            else if (!string.IsNullOrEmpty(txtComboQty.Text.Trim()))
            {
                lblMsg.Text = "Please input Product Code.";
            }
            else
                lblMsg.Text = "Please input Quantity.";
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
            var errormsg = string.Empty;
            var wmsSo = string.Empty;
            if (gvwInventoryCombo.Rows.Count > 0)
            {
                var parameter = new List<OrderProcNewSTParameter>();
                foreach (GridViewRow gvrow in gvwInventoryCombo.Rows)
                {
                    var item = new OrderProcNewSTParameter();
                    item.Quantity = Convert.ToInt32(((Label)gvrow.FindControl("Qty")).Text.Trim());
                    item.Date = DateTime.Parse(txtOrderDate.Text.Trim());
                    item.DocumentRef = txtDocumentReference.Text.Trim();
                    item.Country = ddlCountry.SelectedValue;
                    item.Warehouse = Convert.ToInt64(ddlWarehouses.SelectedValue);
                    item.ProductID = ((Label)gvrow.FindControl("ProductID")).Text.Trim();

                    parameter.Add(item);
                }
                var OrderProcNewOrders = new NewStockTransferOrders();
                errormsg = OrderProcNewOrders.NewOrders(parameter.ToArray(), this.CurrentWarehouseID, Globals.LoggedinUserID().Value);

                if (Globals.IsNumeric(errormsg))
                {
                    wmsSo = string.Format("SO ({0}) saved successfully.", errormsg);
                    Session["AddSO"] = null;
                    gvwInventoryCombo.DataSource = null;
                    gvwInventoryCombo.DataBind();
                    PopupMsg(wmsSo);
                    lblMsg.Text = wmsSo;
                }
                else
                    PopupMsg(errormsg);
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

        private string GetProductID()
        {
            return txtProduct.Text.Length >= 10 ? txtProduct.Text.Substring(0, 10) : string.Empty;
        }
    }
}