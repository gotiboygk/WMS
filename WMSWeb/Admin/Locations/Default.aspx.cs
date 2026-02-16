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
    public partial class Admin_Location_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.Storage_Locations, AccessLevel.WriteAccess);
                btnPrint.Visible = this.IsInRole(Modules.Storage_Locations, AccessLevel.ReadAccess);
                ResetEditRow();
                objDataSourceSelect = "GetLocationsWarehouseID";
                this.objLocation.SelectParameters.Clear();
                this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                gvwLocation.PageSize = Globals.Settings.WMS.PageSize;

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "1")
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "offpopup", "parent.GetActionBlockerModelPopupOFF();", true); 
                    }
                }
            }
            else
            {
                this.objLocation.SelectMethod = objDataSourceSelect;
                this.objLocation.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwLocation_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwLocation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //this.GridView_RowCommand(sender, e);
            string cmdType = e.CommandSource.GetType().ToString();
            if (cmdType == "System.Web.UI.WebControls.Button")
            {
                GridViewRow grdRow = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                if (e.CommandName == "Edit")
                {
                    Response.Redirect("Edit.aspx?vikatakavi=" + gvwLocation.DataKeys[grdRow.RowIndex].Value.ToString());
                }
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlLocationFrom.SelectedValue == "" || ddlLocationTo.SelectedValue=="")
                {                 
                    objDataSourceSelect = "GetLocationsWarehouseID";
                    this.objLocation.SelectParameters.Clear();
                    this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetLocationsRangeInWarehouse";
                    this.objLocation.SelectParameters.Clear();
                    this.objLocation.SelectParameters.Add("FromLocationID", ddlLocationFrom.SelectedValue);
                    this.objLocation.SelectParameters.Add("ToLocationID", ddlLocationTo.SelectedValue);
                    this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                    FillGridView("-1");
                }
            }
            catch
            {
                objDataSourceSelect = "GetLocationsWarehouseID";
                this.objLocation.SelectParameters.Clear();
                this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                FillGridView("0");
            }

        }
        protected void gvwLocation_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlStorageTypeStorageTypeIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetLocationsWarehouseID";
                    this.objLocation.SelectParameters.Clear();
                    this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetLocationsStorageTypeIDWarehouseID";
                    this.objLocation.SelectParameters.Clear();
                    this.objLocation.SelectParameters.Add("storageTypeID", ddlTmp.SelectedValue);
                    this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetLocationsWarehouseID";
                this.objLocation.SelectParameters.Clear();
                this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                FillGridView("0");
            }
        }

                     
        
        protected void ddlAccountStatusStatusList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetLocationsWarehouseID";
                    this.objLocation.SelectParameters.Clear();
                    this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetLocationsStatusWarehouseID";
                    this.objLocation.SelectParameters.Clear();
                    this.objLocation.SelectParameters.Add("status", ddlTmp.SelectedValue);
                    this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetLocationsWarehouseID";
                this.objLocation.SelectParameters.Clear();
                this.objLocation.SelectParameters.Add("warehouseSupplID", Session["WarehouseID"].ToString());
                FillGridView("0");
            }
        }


       
        
        private void FillGridView(string filter)
        {
            this.gvwLocation.PageIndex = 0;
            if (filter == "0")
            {
               // this.objLocation.SelectParameters.Clear();
            }
            this.objLocation.SelectMethod = objDataSourceSelect;
            this.objLocation.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwLocation.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwLocation.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwLocation.PageIndex = 0;
            gvwLocation.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}