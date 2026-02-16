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
    public partial class Admin_Product_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.New_Product, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetProducts";
                gvwProduct.PageSize = Globals.Settings.Inventory.PageSize;
            }
            else
            {
                this.objProduct.SelectMethod = objDataSourceSelect;
                this.objProduct.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwProduct_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
           
        }
        
        protected void gvwProduct_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string cmdType = e.CommandSource.GetType().ToString();
            if (cmdType == "System.Web.UI.WebControls.Button")
            {
                GridViewRow grdRow = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                if (e.CommandName == "Edit")
                {
                    Response.Redirect("Edit.aspx?vikatakavi=" + gvwProduct.DataKeys[grdRow.RowIndex].Value.ToString());
                }
            }     
        }
        
        protected void gvwProduct_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwProduct.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwProduct.PageIndex = 0;
            gvwProduct.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}