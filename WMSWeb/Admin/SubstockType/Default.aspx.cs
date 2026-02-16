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
    public partial class Admin_StockType_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.Damage_Code, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetStockTypesWithParentID";
                gvwStockType.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objStockType.SelectMethod = objDataSourceSelect;
                this.objStockType.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwStockType_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwStockType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwStockType_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlStockTypeStockTypeIdList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetStockTypesWithParentID"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetStockTypesParentID";
                    this.objStockType.SelectParameters.Clear();
                    this.objStockType.SelectParameters.Add("stockTypeId", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetStockTypesWithParentID";
                this.objStockType.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetStockTypesWithParentID"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetStockTypesUpdatedBy";
                    this.objStockType.SelectParameters.Clear();
                    this.objStockType.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetStockTypesWithParentID";
                this.objStockType.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwStockType.PageIndex = 0;
            if (filter == "0")
            {
                this.objStockType.SelectParameters.Clear();
            }
            this.objStockType.SelectMethod = objDataSourceSelect;
            this.objStockType.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwStockType.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwStockType.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwStockType.PageIndex = 0;
            gvwStockType.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}