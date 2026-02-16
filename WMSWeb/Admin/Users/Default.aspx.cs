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
    public partial class Admin_User_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.Users, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetUsers";
                gvwUser.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objUser.SelectMethod = objDataSourceSelect;
                this.objUser.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwUser_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //this.GridView_RowCommand(sender, e);

            string cmdType = e.CommandSource.GetType().ToString();
            if (cmdType == "System.Web.UI.WebControls.Button")
            {
                GridViewRow grdRow = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                if (e.CommandName == "Edit")
                {
                    Response.Redirect("Edit.aspx?vikatakavi=" + gvwUser.DataKeys[grdRow.RowIndex].Value.ToString());
                }
                else if (e.CommandName == "Select")
                {
                    Response.Redirect("../WarehouseUsers/Default.aspx?vikatakavi=" + gvwUser.DataKeys[grdRow.RowIndex].Value.ToString());
                }
            }     
        }
        
        protected void gvwUser_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetUsers"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetUsersUpdatedBy";
                    this.objUser.SelectParameters.Clear();
                    this.objUser.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetUsers";
                this.objUser.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetUsers"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetUsersStatus";
                    this.objUser.SelectParameters.Clear();
                    this.objUser.SelectParameters.Add("status", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetUsers";
                this.objUser.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwUser.PageIndex = 0;
            if (filter == "0")
            {
                this.objUser.SelectParameters.Clear();
            }
            this.objUser.SelectMethod = objDataSourceSelect;
            this.objUser.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwUser.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwUser.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwUser.PageIndex = 0;
            gvwUser.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}