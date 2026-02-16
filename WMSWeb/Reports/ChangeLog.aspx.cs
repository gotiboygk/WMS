//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday January 13, 2009  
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
    public partial class Admin_ChangeLog_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                ResetEditRow();
                objDataSourceSelect = "GetChangeLogs";
                gvwChangeLog.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objChangeLog.SelectMethod = objDataSourceSelect;
                this.objChangeLog.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwChangeLog_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwChangeLog_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwChangeLog_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetChangeLogs"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetChangeLogsModuleID";
                    this.objChangeLog.SelectParameters.Clear();
                    this.objChangeLog.SelectParameters.Add("moduleID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetChangeLogs";
                this.objChangeLog.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetChangeLogs"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetChangeLogsUserID";
                    this.objChangeLog.SelectParameters.Clear();
                    this.objChangeLog.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetChangeLogs";
                this.objChangeLog.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwChangeLog.PageIndex = 0;
            if (filter == "0")
            {
                this.objChangeLog.SelectParameters.Clear();
            }
            this.objChangeLog.SelectMethod = objDataSourceSelect;
            this.objChangeLog.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwChangeLog.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwChangeLog.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwChangeLog.PageIndex = 0;
            gvwChangeLog.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}