//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Thursday November 13, 2008  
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
    public partial class Admin_WarehouseType_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            // btnAdd.Visible = this.IsInRole(Modules.Warehouse_Type, AccessLevel.WriteAccess);
            if (!this.Page.IsPostBack)
            {
                ResetEditRow();
                objDataSourceSelect = "GetWarehouseTypes";
                gvwWarehouseType.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objWarehouseType.SelectMethod = objDataSourceSelect;
                this.objWarehouseType.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwWarehouseType_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwWarehouseType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwWarehouseType_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlWarehouseTypeWarehouseTypeIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetWarehouseTypes"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetWarehouseTypesWarehouseTypeID";
                    this.objWarehouseType.SelectParameters.Clear();
                    this.objWarehouseType.SelectParameters.Add("warehouseTypeID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetWarehouseTypes";
                this.objWarehouseType.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwWarehouseType.PageIndex = 0;
            if (filter == "0")
            {
                this.objWarehouseType.SelectParameters.Clear();
            }
            this.objWarehouseType.SelectMethod = objDataSourceSelect;
            this.objWarehouseType.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwWarehouseType.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwWarehouseType.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwWarehouseType.PageIndex = 0;
            gvwWarehouseType.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}