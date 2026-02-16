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
    public partial class Admin_Privilege_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.Privileges, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetPrivileges";
                gvwPrivilege.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objPrivilege.SelectMethod = objDataSourceSelect;
                this.objPrivilege.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwPrivilege_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwPrivilege_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwPrivilege_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlModuleModuleIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetPrivileges"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetPrivilegesModuleID";
                    this.objPrivilege.SelectParameters.Clear();
                    this.objPrivilege.SelectParameters.Add("moduleID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetPrivileges";
                this.objPrivilege.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetPrivileges"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetPrivilegesRoleID";
                    this.objPrivilege.SelectParameters.Clear();
                    this.objPrivilege.SelectParameters.Add("roleID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetPrivileges";
                this.objPrivilege.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetPrivileges"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetPrivilegesUpdatedBy";
                    this.objPrivilege.SelectParameters.Clear();
                    this.objPrivilege.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetPrivileges";
                this.objPrivilege.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwPrivilege.PageIndex = 0;
            if (filter == "0")
            {
                this.objPrivilege.SelectParameters.Clear();
            }
            this.objPrivilege.SelectMethod = objDataSourceSelect;
            this.objPrivilege.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwPrivilege.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwPrivilege.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwPrivilege.PageIndex = 0;
            gvwPrivilege.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}