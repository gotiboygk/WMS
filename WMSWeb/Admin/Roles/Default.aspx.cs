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
using QI.BLL.WMS;

namespace QI.UI.Admin
{
    public partial class Admin_Role_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        Role.ListRole roles = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.Roles, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetRoles";
                gvwRole.PageSize = Globals.Settings.WMS.PageSize;
               
                gvwRole.DataBind();
                ddlRole.DataSource = roles;
                ddlRole.DataBind();
            }
            else
            {
                this.objRole.SelectMethod = objDataSourceSelect;
                this.objRole.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwRole_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwRole_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwRole_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetRoles"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetRolesUpdatedBy";
                    this.objRole.SelectParameters.Clear();
                    this.objRole.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetRoles";
                this.objRole.SelectParameters.Clear();
                FillGridView("0");
            }
        }

        protected void ddlRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetRoles"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetRolesByID";
                    this.objRole.SelectParameters.Clear();
                    this.objRole.SelectParameters.Add("roleID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch
            {
                objDataSourceSelect = "GetRoles";
                this.objRole.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwRole.PageIndex = 0;
            if (filter == "0")
            {
                this.objRole.SelectParameters.Clear();
            }
            this.objRole.SelectMethod = objDataSourceSelect;
            this.objRole.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwRole.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwRole.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwRole.PageIndex = 0;
            gvwRole.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }

        protected void gvwRole_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            e.NewValues["UpdatedBy"] = Page.User.Identity.Name;
            e.NewValues["UpdatedDate"] = Globals.GetDate();
        }
        protected void objRole_Selected(object sender, ObjectDataSourceStatusEventArgs e)
        {
            if(roles ==null)
                roles = (Role.ListRole)e.ReturnValue; 
        }
}
}