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
    public partial class Admin_AlertType_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
               // btnAdd.Visible = this.IsInRole(Modules.Alert_Master, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetAlertTypes";
                gvwAlertType.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objAlertType.SelectMethod = objDataSourceSelect;
                this.objAlertType.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwAlertType_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwAlertType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwAlertType_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetAlertTypes"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetAlertTypesUpdatedBy";
                    this.objAlertType.SelectParameters.Clear();
                    this.objAlertType.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetAlertTypes";
                this.objAlertType.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetAlertTypes"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetAlertTypesRoleID";
                    this.objAlertType.SelectParameters.Clear();
                    this.objAlertType.SelectParameters.Add("roleID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch
            {
                objDataSourceSelect = "GetAlertTypes";
                this.objAlertType.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwAlertType.PageIndex = 0;
            if (filter == "0")
            {
                this.objAlertType.SelectParameters.Clear();
            }
            this.objAlertType.SelectMethod = objDataSourceSelect;
            this.objAlertType.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwAlertType.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwAlertType.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwAlertType.PageIndex = 0;
            gvwAlertType.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
            
        }

        
    }
}