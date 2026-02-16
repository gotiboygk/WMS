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
using System.IO;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Inventory_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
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

                Location.ListLocation locations = Location.GetLocationsWarehouseID(this.CurrentWarehouseID);
                ddlLocationLocationIDList.DataSource = locations;
                ddlLocationLocationIDList.DataBind();
                ddlFromLoaction.DataSource = locations;
                ddlFromLoaction.DataBind();
                ddlToLocation.DataSource = locations;
                ddlToLocation.DataBind();



                ResetEditRow();
                objDataSourceSelect = "GetInventories"; //default property
                this.objInventory.SelectParameters.Clear();
                this.objInventory.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", true.ToString());
                gvwInventory.PageSize = Globals.Settings.WMS.PageSize;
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

        int count = 0;
        protected void gvwInventory_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                count++;
                if (count == 10)
                {
                    e.Row.Style.Add("page-break-after", "always");
                    count = 0;
                }
            }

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
                    objDataSourceSelect = "GetInventoriesProductSupplimentID";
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

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwInventory.Rows.Count > 0)
            {
              
               GridViewExportUtil.Export("Stock Count", gvwInventory);                
            }
        }


        protected void btnCount_Click(object sender, EventArgs e)
        {
            bool isUpdated = false;
            if (gvwInventory.Rows.Count > 0)
            {
                string grpID = Globals.GetUniqueKey(12);
                foreach (GridViewRow row in gvwInventory.Rows)
                {
                    if (((TextBox)row.FindControl("txtQty")).Text != "")
                    {
                        StockCount.InsertStockCount(Globals.GetDate(),
                            Convert.ToInt64(gvwInventory.DataKeys[row.RowIndex].Values[0]),
                            Convert.ToInt32(((Label)row.FindControl("lblTotalQuantity")).Text),
                            Convert.ToInt32(((TextBox)row.FindControl("txtQty")).Text),
                            Convert.ToInt32(gvwInventory.DataKeys[row.RowIndex].Values[1]),
                            Convert.ToInt64(gvwInventory.DataKeys[row.RowIndex].Values[2]),
                            grpID,
                            Convert.ToInt32(Page.User.Identity.Name), 
                            Globals.GetDate(),
                            this.CurrentWarehouseID);

                       

                        if (!isUpdated)
                            isUpdated = true;
                    }
                }
            }

            if (isUpdated)
                this.PopupMsg("Stock count has been recorded.");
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