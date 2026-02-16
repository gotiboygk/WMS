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
using System.IO;
using QI.BLL.WMS;
using QI.WS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_ProductSuppliment_Current_stock : AdminBasePage
    {
        //WMSWebService ws = new WMSWebService();
        WarehouseSuppliment warehouse = null;
        bool isISM = true;
        bool onlyInventory = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();

            }
            base.Page_Load(sender, e);
        }

        protected void gvwProductSuppliment_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwProductSuppliment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwProductSuppliment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        int k = 0;
        protected void gvwProductSuppliment_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                k += 1;

                ((Label)e.Row.FindControl("lblSNo")).Text = k.ToString();
                ProductSuppliment product = e.Row.DataItem as ProductSuppliment;

                // Function moved to webservice scope

                //int NonResInv = Inventory.GetCurrentAvailableProductStock(product.ProductSupplimentID, this.CurrentWarehouseID, false);                                               
                // int QCZone = Inventory.GetCurrentAvailableReserveProductQty(product.ProductSupplimentID, this.CurrentWarehouseID, InventoryStatus.Received_QCZone.ToString());
                // int Outgoing = Inventory.GetCurrentAvailableReserveProductQty(product.ProductSupplimentID, this.CurrentWarehouseID, InventoryStatus.StockIn.ToString());
                // int unloaded = OrderLine.GetOrderLinesUnloadedProductCount(product.ProductSupplimentID, OrderlineStatus.Unloaded.ToString(), this.CurrentWarehouseID);

                ((Label)e.Row.FindControl("lblStock")).Text = product.NonReservedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockUnload")).Text = product.UnloadedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockQC")).Text = product.QCZoneQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockOG")).Text = string.Format("{0:f0}", product.OutgoingQty); //+ product.Price3.Value
                ((Label)e.Row.FindControl("lblReservedStockST")).Text = product.Price5.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblReservedStockINTR")).Text = product.Price4.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblCustPick")).Text = product.Price3.Value.ToString("f0");



                ((Label)e.Row.FindControl("lblTotalStock")).Text = String.Format("{0}", product.UnloadedQty + product.QCZoneQty + product.OutgoingQty + product.NonReservedQty + product.Price4.Value + product.Price5.Value);

                if (onlyInventory)
                {
                    if ((product.UnloadedQty + product.QCZoneQty + product.OutgoingQty + product.NonReservedQty + product.Price4.Value + product.Price5.Value) <= 0)
                    {
                        e.Row.Visible = false;
                        k -= 1;
                    }
                }
                // commented by raymond chiu on 2010-03-12
                //if (isISM)
                //{
                //    if (warehouse == null)
                //        warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                //    if (warehouse != null)
                //    {
                //        DataSet ds = ws.wsGetProduct(ConfigurationManager.AppSettings["ISMPass"].ToString(), product.ProductID, (int)warehouse.WarehouseID);
                //        if (ds.Tables.Count > 0)
                //        {
                //            if (ds.Tables[0].Rows.Count > 0)
                //            {
                //                ((Label)e.Row.FindControl("lblISM")).Text = ds.Tables[0].Rows[0]["Prod_CurrentQuantity"].ToString();
                //            }
                //        }
                //    }
                //}

            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            // 0 -> productSupplement                       
            // 1 -> lotno
            // 2 -> batchno

            if (((Button)sender).Text == "Search")
                isISM = true;
            else
                isISM = false;


            string prod = "", lotno = "", batchno = "";


            prod = ddlProductSupplimentProductSupplimentIDList.SelectedValue;
            if (txtBatchNo.Text != "")
                batchno = txtBatchNo.Text;
            else if (ddlBatchNo.SelectedValue != "")
                batchno = ddlBatchNo.SelectedValue;

            if (txtLotNo.Text != "")
                lotno = txtLotNo.Text;
            else if (ddlLotNo.SelectedValue != "")
                lotno = ddlLotNo.SelectedValue;

            var item = ProductSuppliment.GetProductSuppliments4CurrentStock(this.CurrentWarehouseID, prod + "#" + lotno + "#" + batchno, 0, 10000);

            if (Session["ProductStats_GetProdSupp4CurrentStock"] != null)
                Session.Remove("ProductStats_GetProdSupp4CurrentStock");

            Session.Add("ProductStats_GetProdSupp4CurrentStock", item);
            gvwProductSuppliment.DataSource = item;
            gvwProductSuppliment.DataBind();
            txtBatchNo.Text = "";
            txtLotNo.Text = "";

            ddlLotNo.Items.Clear();
            ddlBatchNo.Items.Clear();

            ddlBatchNo.Items.Add(new ListItem("Select Batchno", ""));
            ddlLotNo.Items.Add(new ListItem("Select Lotno", ""));
            if (ddlProductSupplimentProductSupplimentIDList.SelectedValue != "")
            {

                Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(Convert.ToInt64(ddlProductSupplimentProductSupplimentIDList.SelectedValue), this.CurrentWarehouseID, true);
                foreach (Inventory inv in inventories)
                {
                    if (!String.IsNullOrEmpty(inv.BatchNo))
                    {
                        ListItem lt = ddlBatchNo.Items.FindByValue(inv.BatchNo);
                        if (lt == null)
                        {
                            ddlBatchNo.Items.Add(new ListItem(inv.BatchNo, inv.BatchNo));
                        }
                    }

                    if (!String.IsNullOrEmpty(inv.LotNo))
                    {
                        ListItem lt = ddlLotNo.Items.FindByValue(inv.LotNo);
                        if (lt == null)
                        {
                            ddlLotNo.Items.Add(new ListItem(inv.LotNo, inv.LotNo));
                        }
                    }
                }

            }
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            // 0 -> productSupplement                       
            // 1 -> lotno
            // 2 -> batchno

            isISM = false;
            onlyInventory = true;
            txtBatchNo.Text = "";
            txtLotNo.Text = "";

            ddlLotNo.Items.Clear();
            ddlBatchNo.Items.Clear();
            gvwProductSuppliment.DataSource = ProductSuppliment.GetProductSuppliments4CurrentStock(this.CurrentWarehouseID);
            gvwProductSuppliment.DataBind();
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            //if (gvwProductSuppliment.Rows.Count > 0)
            //{
            //    GridViewExportUtil.Export("Inventory", gvwProductSuppliment);
            //}
            if (Session["ProductStats_GetProdSupp4CurrentStock"] == null)
                return;

            var item = Session["ProductStats_GetProdSupp4CurrentStock"] as ProductSuppliment.ListProductSuppliment;
            if (item == null)
                return;

            gvExport.DataSource = item;
            gvExport.DataBind();
            GridViewExportUtil.Export("Inventory", gvExport);
        }


        protected void gvExport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                ProductSuppliment product = e.Row.DataItem as ProductSuppliment;

                // Function moved to webservice scope
                ((Label)e.Row.FindControl("lblStock")).Text = product.NonReservedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockUnload")).Text = product.UnloadedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockQC")).Text = product.QCZoneQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockOG")).Text = string.Format("{0:f0}", product.OutgoingQty); //+ product.Price3.Value
                ((Label)e.Row.FindControl("lblReservedStockST")).Text = product.Price5.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblReservedStockINTR")).Text = product.Price4.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblCustPick")).Text = product.Price3.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblTotalStock")).Text = String.Format("{0}", product.UnloadedQty + product.QCZoneQty + product.OutgoingQty + product.NonReservedQty + product.Price4.Value + product.Price5.Value);

                if (onlyInventory)
                {
                    if ((product.UnloadedQty + product.QCZoneQty + product.OutgoingQty + product.NonReservedQty + product.Price4.Value + product.Price5.Value) <= 0)
                    {
                        e.Row.Visible = false;
                    }
                }
            }

        }
    }
}