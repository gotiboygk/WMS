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
    public partial class Admin_TransactionType_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                ResetEditRow();
                objDataSourceSelect = "GetTransactionTypes";
                gvwTransactionType.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objTransactionType.SelectMethod = objDataSourceSelect;
                this.objTransactionType.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwTransactionType_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwTransactionType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwTransactionType_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetTransactionTypes"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetTransactionTypesUpdatedBy";
                    this.objTransactionType.SelectParameters.Clear();
                    this.objTransactionType.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetTransactionTypes";
                this.objTransactionType.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwTransactionType.PageIndex = 0;
            if (filter == "0")
            {
                this.objTransactionType.SelectParameters.Clear();
            }
            this.objTransactionType.SelectMethod = objDataSourceSelect;
            this.objTransactionType.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwTransactionType.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwTransactionType.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwTransactionType.PageIndex = 0;
            gvwTransactionType.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}