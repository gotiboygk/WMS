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
    public partial class Admin_Privilege_New : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        Privilege.ListPrivilege privilages = null;
        protected void gvwPrivilege_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);           
        }       

        protected void gvwPrivilege_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void objPrivilege_Inserted(object sender, System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs e)
        {
            if (this.IsValid)
            {
                Response.Redirect("~/Admin/Privileges/Default.aspx?flag=1", true);
            }
        }
        protected void ddlRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetRec();
        }
      
        protected void dtvPrivilege_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                Response.Redirect("~/Admin/Privileges/Default.aspx", true);
            }
        }


        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ddlRoles.SelectedValue != "")
            {
                if( ViewState["ModuleMode"].ToString() == "ALL")
                    Privilege.DeletePrivilegeByRole(Convert.ToInt32(ddlRoles.SelectedValue));
                else
                    Privilege.DeletePrivilegeByRole(Convert.ToInt32(ddlRoles.SelectedValue),Convert.ToInt32(ddlGroup.SelectedValue));

                if (gvwPrivilege.Rows.Count > 0)
                {
                    foreach (GridViewRow row in gvwPrivilege.Rows)
                    {
                        Privilege.InsertPrivilege(Convert.ToInt32(ddlRoles.SelectedValue),
                            Convert.ToInt32(gvwPrivilege.DataKeys[row.RowIndex].Value),
                            ((CheckBox)row.FindControl("chkRead")).Checked,
                            ((CheckBox)row.FindControl("chkWrite")).Checked,
                            ((CheckBox)row.FindControl("chkDelete")).Checked,
                            ((CheckBox)row.FindControl("chkUpdate")).Checked,
                             Convert.ToInt32(Page.User.Identity.Name),
                             Globals.GetDate());
                    }
                }
            }

            Response.Redirect("~/Admin/Privileges/Default.aspx?flag=2", true);
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Admin/Privileges/", true);
        }

        protected void gvwPrivilege_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (privilages.Count > 0)
                {
                    Module module = e.Row.DataItem as Module;
                    foreach (Privilege privilage in privilages)
                    {
                        if (privilage.ModuleID == module.ModuleID)
                        {
                            ((CheckBox)e.Row.FindControl("chkRead")).Checked = privilage.ReadAccess;
                            ((CheckBox)e.Row.FindControl("chkWrite")).Checked = privilage.WriteAccess;
                            ((CheckBox)e.Row.FindControl("chkDelete")).Checked = privilage.DeleteAccess;
                            ((CheckBox)e.Row.FindControl("chkUpdate")).Checked = privilage.UpdateAccess;
                        }
                    }
                }
            }
        }


        protected void ddlGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetRec();
        }

        private void GetRec()
        {
            if (ddlRoles.SelectedValue != "")
            {
                privilages = Privilege.GetPrivilegesRoleID(Convert.ToInt32(ddlRoles.SelectedValue));
                if (ddlGroup.SelectedValue != "")
                {
                    gvwPrivilege.DataSource = Module.GetModulesGroupID(Convert.ToInt32(ddlGroup.SelectedValue));
                    ViewState["ModuleMode"] = "Filter";
                }
                else
                {
                    gvwPrivilege.DataSource = Module.GetModules();
                    ViewState["ModuleMode"] = "ALL";
                }
                
                gvwPrivilege.DataBind();

            }
           
        }
}
}