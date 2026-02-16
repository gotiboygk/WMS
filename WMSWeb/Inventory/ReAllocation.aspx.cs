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
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Transactions;
using System.IO;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Inventory_ReAllocation : AdminBasePage
    {
        public static string objDataSourceSelect;
        Location.ListLocation locations = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();

                locations = Location.GetLocationsWarehouseID(this.CurrentWarehouseID);
                ddlLocationLocationIDList.DataSource = locations;
                ddlLocationLocationIDList.DataBind();
                ddlFromLoaction.DataSource = locations;
                ddlFromLoaction.DataBind();
                ddlToLocation.DataSource = locations;
                ddlToLocation.DataBind();



                btnCount.Visible = this.IsInRole(Modules.Stock_Relocation, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetInventories"; //default property
                this.objInventory.SelectParameters.Clear();
                this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                gvwInventory.PageSize = Globals.Settings.WMS.PageSize;

                List<ProductTransaction> Reallocation = null;
                if (Session["ReAllocation_" + Session["WarehouseID"].ToString()] == null)
                    Reallocation = new List<ProductTransaction>();
                else
                    Reallocation = (List<ProductTransaction>)Session["ReAllocation_" + Session["WarehouseID"].ToString()];

                gvwProductTransaction.DataSource = Reallocation;
                gvwProductTransaction.DataBind();
            }
            else
            {
                this.objInventory.SelectMethod = objDataSourceSelect;
                this.objInventory.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            objDataSourceSelect = "GetInventories"; //default property
            this.objInventory.SelectParameters.Clear();
            this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
            this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
            FillGridView("0");
        }

        protected void gvwInventory_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwInventory_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlLocationLocationIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                    this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                    
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesLocationID";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("locationID", ddlTmp.SelectedValue);
                    this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories"; //default property
                this.objInventory.SelectParameters.Clear();
                this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                FillGridView("0");
            }
        }
        
        protected void ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                    this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesProductSupplimentIDNew";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("productSupplimentID", ddlTmp.SelectedValue);
                    this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                    this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories"; //default property
                this.objInventory.SelectParameters.Clear();
                this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwInventory.PageIndex = 0;
            if (filter == "0")
            {
                //this.objInventory.SelectParameters.Clear();
            }
            this.objInventory.SelectMethod = objDataSourceSelect;
            this.objInventory.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwInventory.DataSourceID = "objInventory";
            this.gvwInventory.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwInventory.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwInventory.PageIndex = 0;
            this.gvwInventory.DataSourceID = "objInventory";
            gvwInventory.DataBind();
        }
        
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

      
        protected void btnCount_Click(object sender, EventArgs e)
        {
            bool isUpdated = false, isNotcomplete = true;
            int EnteredQty = 0;
            bool isLocationNotSelected = false;
            bool isSamelocation = false, isQtynotselected = false ;
            if (gvwInventory.Rows.Count > 0)
            {
               
                foreach (GridViewRow row in gvwInventory.Rows)
                {
                    if (((TextBox)row.FindControl("txtQty")).Text != "" && ((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue != "")
                    {
                        Inventory inv = Inventory.GetInventoryByID(gvwInventory.DataKeys[row.RowIndex].Values[0].ToString());
                        
                        if (inv != null)
                        {
                            if (((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue != "")
                            {
                                if ((long)inv.LocationID == Convert.ToInt64(((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue))
                                {
                                    row.ForeColor = System.Drawing.Color.Red;
                                    if (isNotcomplete)
                                        isNotcomplete = false;

                                    isSamelocation = true;
                                }
                            }
                            if (inv.Quantity < Convert.ToInt32(((TextBox)row.FindControl("txtQty")).Text))
                            {
                                EnteredQty += Convert.ToInt32(((TextBox)row.FindControl("txtQty")).Text);
                                ((TextBox)row.FindControl("txtQty")).ForeColor = System.Drawing.Color.Red;
                                if (isNotcomplete)
                                    isNotcomplete = false;
                            }
                            else
                            {
                                if (!isUpdated)
                                    isUpdated = true;
                            }
                        }

                    }
                    else if (((TextBox)row.FindControl("txtQty")).Text != "" && ((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue == "")
                    {
                        isLocationNotSelected = true;
                    }
                    else if (((TextBox)row.FindControl("txtQty")).Text == "" && ((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue != "")
                    {
                        isQtynotselected = true;
                    }
                }

                if (isUpdated && isNotcomplete)
                {
                   // using (TransactionScope scope = new TransactionScope())
                   // {
                    try
                    {
                        TransManager.BeginTransaction();

                        List<ProductTransaction> Reallocation = null;
                        if (Session["ReAllocation_" + Session["WarehouseID"].ToString()] == null)
                            Reallocation = new List<ProductTransaction>();
                        else
                            Reallocation = (List<ProductTransaction>)Session["ReAllocation_" + Session["WarehouseID"].ToString()];

                        Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Relocation));
                        string TransactionNo = seq.SqnceNo.ToString();
                        seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                        Sequenceno.UpdateSequenceno(seq);
                        Int64 orderID = OrderHeader.InsertOrderHeader(TransactionNo, TransactionNo, Globals.GetDate(), null, Convert.ToInt32(OrderType.Relocation), null, null, null, null, null, false, this.CurrentWarehouseID, null,
                                 Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(OrderType.Relocation), null, null,null,null);


                        foreach (GridViewRow row in gvwInventory.Rows)
                        {
                            if (((TextBox)row.FindControl("txtQty")).Text != "" && ((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue != "")
                            {
                                Inventory inv = Inventory.GetInventoryByID(gvwInventory.DataKeys[row.RowIndex].Values[0].ToString());

                                if (inv != null)
                                {
                                    if (inv.Quantity >= Convert.ToInt32(((TextBox)row.FindControl("txtQty")).Text))
                                    {

                                        Inventory.InsertInventory(Globals.GetUniqueKey(), inv.ProductSupplimentID,
                                            Convert.ToInt32(((TextBox)row.FindControl("txtQty")).Text),
                                            0, inv.UOM, inv.BatchNo,
                                            Convert.ToInt64(((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue),
                                            inv.StockTypeID, inv.SubStockTypeID,
                                            Globals.GetDate(), inv.Status,
                                            inv.WarehouseSupplimentID,
                                            Convert.ToInt32(Page.User.Identity.Name),
                                            Globals.GetDate(), null, Convert.ToInt32(Session["AuditID"]), inv.LotNo, null);

                                        // Modified by Jay Chung(2011-3-10) for including OrderLineID in Production Transaction
                                        ProductTransaction ProdTran = new ProductTransaction(0, inv.LMID, Convert.ToInt32(((TextBox)row.FindControl("txtQty")).Text),
                                                Globals.GetDate(), inv.LocationID, Convert.ToInt64(((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue),
                                                Convert.ToInt32(TransactionType.Relocation), orderID, inv.WarehouseSupplimentID,
                                                Convert.ToInt32(Page.User.Identity.Name),
                                                Globals.GetDate(), Convert.ToDecimal(TransactionNo));

                                        ProdTran.OrderLineID = inv.OrderLineID;

                                        Int64 TransID = ProductTransaction.InsertProductTransaction(ProdTran);
                                        // -------------------------------------- End Modify ------------------------------------ //

                                        //Int64 TransID = ProductTransaction.InsertProductTransaction(inv.LMID, Convert.ToInt32(((TextBox)row.FindControl("txtQty")).Text),
                                        //        Globals.GetDate(), inv.LocationID, Convert.ToInt64(((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue),
                                        //        Convert.ToInt32(TransactionType.Relocation), orderID, inv.WarehouseSupplimentID,
                                        //        Convert.ToInt32(Page.User.Identity.Name),
                                        //        Globals.GetDate(), Convert.ToDecimal(TransactionNo));

                                        ProductTransaction Ptrans = ProductTransaction.GetProductTransactionByID(TransID);
                                        if (Ptrans != null)
                                        {
                                            Reallocation.Add(Ptrans);
                                        }

                                        inv.Quantity = inv.Quantity - Convert.ToInt32(((TextBox)row.FindControl("txtQty")).Text);

                                        Inventory.UpdateInventory(inv);

                                        if (!isUpdated)
                                            isUpdated = true;
                                        ((TextBox)row.FindControl("txtQty")).Text = "";
                                        ((DropDownList)row.FindControl("ddlNewLocation")).SelectedValue = "";


                                    }
                                }
                            }
                        }



                        Session["ReAllocation"] = Reallocation;
                        gvwProductTransaction.DataSource = Reallocation;
                        gvwProductTransaction.DataBind();



                        objDataSourceSelect = "GetInventories"; //default property
                        this.objInventory.SelectParameters.Clear();
                        this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                        this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                        FillGridView("0");

                        ///scope.Complete();
                        TransManager.CommitTransaction();
                        this.PopupMsg(" Stock has been relocated.");

                        /// }
                    }
                    catch
                    {
                        TransManager.RoleBackTransaction();
                    }
                }
                else
                {
                   // PopupMsg("samelocation : "+ isSamelocation.ToString() + " Ente"
                    if (isSamelocation)
                        this.PopupMsg("You have selected target location same as current location, please input a valid target location.");
                     else if (isQtynotselected)
                        this.PopupMsg("You have entered invalid quantity, please input a valid quantity to relocate.");
                    else if (isLocationNotSelected)
                        this.PopupMsg("Please input select Target Location to proceed with relocation.");
                    else if(EnteredQty==0)
                        this.PopupMsg("Please enter quantity of product to relocate.");                    
                    

                }
            }
        }

        int k = 0;
        protected void gvwInventory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if(e.Row.RowType == DataControlRowType.Header)
            {
                k = gvwInventory.PageSize * gvwInventory.PageIndex;
                locations = Location.GetLocationsWarehouseID(this.CurrentWarehouseID);
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Inventory inventory = e.Row.DataItem as Inventory;

                if (((int)inventory.Quantity + (int)inventory.ReservedQuantity) <= 0)
                    e.Row.Visible = false;
                else
                {
                    
                    k = k + 1;
                    ((Label)e.Row.FindControl("lblSNO")).Text = k.ToString();

                    ((DropDownList)e.Row.FindControl("ddlNewLocation")).DataSource = locations;
                    ((DropDownList)e.Row.FindControl("ddlNewLocation")).DataBind();
                }                                  
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (ddlFromLoaction.SelectedValue != "" && ddlToLocation.SelectedValue != "")
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                this.objInventory.SelectParameters.Add("FromLocationID", ddlFromLoaction.SelectedValue);
                this.objInventory.SelectParameters.Add("ToLocationID", ddlToLocation.SelectedValue);
                this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                FillGridView(ddlFromLoaction.SelectedValue);
            }
            else
            {
                objDataSourceSelect = "GetInventories"; //default property
                this.objInventory.SelectParameters.Clear();
                this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                FillGridView("0");
            }
        }

        protected void gvwProductTransaction_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //ProductTransaction ptrans = e.Row.DataItem as ProductTransaction;

                //if (ptrans.OrderHeaderByOrderHeaderID != null)
                //{
                //    e.Row.Cells[0].Text = ptrans.OrderHeaderByOrderHeaderID.OrderNo;
                //}
            }
        }
}
}
