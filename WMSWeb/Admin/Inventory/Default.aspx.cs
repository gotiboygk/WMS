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
                ResetEditRow();
                objDataSourceSelect = "GetInventories";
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
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesLocationID";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("locationID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesProductSupplimentID";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("productSupplimentID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlStockTypeStockTypeIdList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesStockTypeID";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("stockTypeId", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        
        protected void ddlUnitOfMeasureUOMIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesUOM";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("uOMID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlUserUserIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesUpdatedBy";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlWarehouseSupplimentWarehouseSupplIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesWarehouseSupplimentID";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("warehouseSupplID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwInventory.PageIndex = 0;
            if (filter == "0")
            {
                this.objInventory.SelectParameters.Clear();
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
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}