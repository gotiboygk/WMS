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
    public partial class Admin_ProductType_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.Product_Type, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetProductTypes";
                gvwProductType.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objProductType.SelectMethod = objDataSourceSelect;
                this.objProductType.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwProductType_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwProductType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwProductType_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlProductTypeProductTypeIdList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductTypes"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductTypesProductTypeId";
                    this.objProductType.SelectParameters.Clear();
                    this.objProductType.SelectParameters.Add("productTypeId", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductTypes";
                this.objProductType.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwProductType.PageIndex = 0;
            if (filter == "0")
            {
                this.objProductType.SelectParameters.Clear();
            }
            this.objProductType.SelectMethod = objDataSourceSelect;
            this.objProductType.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwProductType.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwProductType.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwProductType.PageIndex = 0;
            gvwProductType.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}