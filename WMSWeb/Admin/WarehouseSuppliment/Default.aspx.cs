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
    public partial class Admin_WarehouseSuppliment_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                //  btnAdd.Visible = this.IsInRole(Modules.Warehouse_Supplement, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetWarehouseSuppliments";
                gvwWarehouseSuppliment.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objWarehouseSuppliment.SelectMethod = objDataSourceSelect;
                this.objWarehouseSuppliment.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwWarehouseSuppliment_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwWarehouseSuppliment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // Below line is for inline editing
            // this.GridView_RowCommand(sender, e);

            // Edit at next page
             string cmdType = e.CommandSource.GetType().ToString();
             if (cmdType == "System.Web.UI.WebControls.Button")
             {
                 GridViewRow grdRow = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                 if (e.CommandName == "Edit")
                 {
                     Response.Redirect("Edit.aspx?vikatakavi=" + gvwWarehouseSuppliment.DataKeys[grdRow.RowIndex].Value.ToString());
                 }
             }            
        }
        
        protected void gvwWarehouseSuppliment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlUserUserIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetWarehouseSuppliments"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetWarehouseSupplimentsUpdatedBy";
                    this.objWarehouseSuppliment.SelectParameters.Clear();
                    this.objWarehouseSuppliment.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetWarehouseSuppliments";
                this.objWarehouseSuppliment.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        
        protected void ddlValidWareHouseWareHouseIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetWarehouseSuppliments"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetWarehouseSupplimentsWarehouseID";
                    this.objWarehouseSuppliment.SelectParameters.Clear();
                    this.objWarehouseSuppliment.SelectParameters.Add("wareHouseID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetWarehouseSuppliments";
                this.objWarehouseSuppliment.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwWarehouseSuppliment.PageIndex = 0;
            if (filter == "0")
            {
                this.objWarehouseSuppliment.SelectParameters.Clear();
            }
            this.objWarehouseSuppliment.SelectMethod = objDataSourceSelect;
            this.objWarehouseSuppliment.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwWarehouseSuppliment.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwWarehouseSuppliment.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwWarehouseSuppliment.PageIndex = 0;
            gvwWarehouseSuppliment.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}