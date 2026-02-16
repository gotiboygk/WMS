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
    public partial class Admin_WarehouseUser_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.Users, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetWarehouseUsersUserID";
                gvwWarehouseUser.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objWarehouseUser.SelectMethod = objDataSourceSelect;
                this.objWarehouseUser.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwWarehouseUser_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwWarehouseUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwWarehouseUser_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetWarehouseUsers"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetWarehouseUsersUserID";
                    this.objWarehouseUser.SelectParameters.Clear();
                    this.objWarehouseUser.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetWarehouseUsers";
                this.objWarehouseUser.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetWarehouseUsers"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetWarehouseUsersWarehouseID";
                    this.objWarehouseUser.SelectParameters.Clear();
                    this.objWarehouseUser.SelectParameters.Add("warehouseSupplID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetWarehouseUsers";
                this.objWarehouseUser.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlRoleRoleIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetWarehouseUsers"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetWarehouseUsersRoleID";
                    this.objWarehouseUser.SelectParameters.Clear();
                    this.objWarehouseUser.SelectParameters.Add("roleID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetWarehouseUsers";
                this.objWarehouseUser.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwWarehouseUser.PageIndex = 0;
            if (filter == "0")
            {
                this.objWarehouseUser.SelectParameters.Clear();
            }
            this.objWarehouseUser.SelectMethod = objDataSourceSelect;
            this.objWarehouseUser.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwWarehouseUser.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwWarehouseUser.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwWarehouseUser.PageIndex = 0;
            gvwWarehouseUser.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx?vikatakavi=" + Request.QueryString["vikatakavi"].ToString());
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("../Users/", true);
        }
    }
}