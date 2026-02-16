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
        StockType.ListStockType stocktypes = null;
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnCount.Visible = this.IsInRole(Modules.Stock_Relocation, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetInventories"; //default property
                this.objInventory.SelectParameters.Clear();
                this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                gvwInventory.PageSize = Globals.Settings.WMS.PageSize;

                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();

                Location.ListLocation locations = Location.GetLocationsWarehouseID(this.CurrentWarehouseID);
                ddlLocationLocationIDList.DataSource = locations;
                ddlLocationLocationIDList.DataBind();
                ddlFromLoaction.DataSource = locations;
                ddlFromLoaction.DataBind();
                ddlToLocation.DataSource = locations;
                ddlToLocation.DataBind();

                
            }
            else
            {
                this.objInventory.SelectMethod = objDataSourceSelect;
                this.objInventory.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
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
            this.gvwInventory.DataBind();
        }

        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwInventory.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwInventory.PageIndex = 0;
            gvwInventory.DataBind();
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }


        protected void btnCount_Click(object sender, EventArgs e)
        {
            bool isUpdated = false, isChecked = false, isSameType = false;

            Inventory.ListInventory inventories = new Inventory.ListInventory();

            if (gvwInventory.Rows.Count > 0)
            {
                foreach (GridViewRow row in gvwInventory.Rows)
                {
                    if (((CheckBox)row.FindControl("chkCheck")).Checked && ((DropDownList)row.FindControl("ddlStockType")).SelectedValue != "")
                    {
                        isChecked = true;

                        Inventory inv = Inventory.GetInventoryByID(gvwInventory.DataKeys[row.RowIndex].Values[0].ToString());

                        if (inv != null)
                        {
                            if (((DropDownList)row.FindControl("ddlStockType")).SelectedValue != inv.StockTypeID.ToString())
                            {                               
                                inv.StockTypeID = Convert.ToInt32(((DropDownList)row.FindControl("ddlStockType")).SelectedValue);
                                Inventory.UpdateInventory(inv);

                                inv.StockTypeBySubStockTypeID = new StockType();
                                inv.StockTypeBySubStockTypeID.StockTypeId = inv.StockTypeID.Value;
                                inv.StockTypeBySubStockTypeID.DefaultLookUpText = ((DropDownList)row.FindControl("ddlStockType")).SelectedItem.Text;
                                inventories.Add(inv);

                                isUpdated = true;
                                row.ForeColor = System.Drawing.Color.Green;
                                ((Label)row.FindControl("lblStockType")).Text = ((DropDownList)row.FindControl("ddlStockType")).SelectedItem.Text;
                                ((CheckBox)row.FindControl("chkCheck")).Checked = false;
                            }
                            else
                            {
                                isSameType = true;
                                row.ForeColor = System.Drawing.Color.Red;
                                row.ToolTip = "You have selected same stock type.";

                            }
                        }

                    }

                }
            }

            if (!isChecked)
                PopupMsg("Please select Inventory to change the Stocktype");
            else if (isUpdated)
            {
                PopupMsg("Records Updated successfully");
                if (inventories.Count > 0)
                {
                    Session["CurrentStockTypeChange"] = inventories;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintStockChangeReport", String.Format(@"parent.GetActionBlockerModelPopupOFF();parent.GetParentModelPopup1('Change Stock Type','<iframe src=""Inventory/StockTypeChangeReport.aspx"" width=""100%"" height=""500px"" title=""Change Stock Type Report"" ></iframe>');"), true);

                }
            }
        }

        int k = 0;
        protected void gvwInventory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                k = gvwInventory.PageSize * gvwInventory.PageIndex;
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
                }               
              
                if (stocktypes == null)
                    stocktypes = StockType.GetStockTypes();

                DropDownList ddl = (DropDownList)e.Row.FindControl("ddlStockType");
                ddl.DataSource = stocktypes;
                ddl.DataBind();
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
    }

}
