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
    public partial class Admin_StockLevel_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.Stock_Level, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetStockLevels";
                gvwStockLevel.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objStockLevel.SelectMethod = objDataSourceSelect;
                this.objStockLevel.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwStockLevel_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwStockLevel_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwStockLevel_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlAlertTypeAlertTypeIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetStockLevels"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetStockLevelsAlertTypeID";
                    this.objStockLevel.SelectParameters.Clear();
                    this.objStockLevel.SelectParameters.Add("alertTypeID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetStockLevels";
                this.objStockLevel.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlWarehouseSupplimentWarehouseSupplIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetStockLevels"; //default property
                    FillGridView("0");
                }
                else
                {
                   
                    objDataSourceSelect = "GetStockLevelsWarehouseID";
                    this.objStockLevel.SelectParameters.Clear();
                    this.objStockLevel.SelectParameters.Add("warehouseSupplID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetStockLevels";
                this.objStockLevel.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetStockLevels"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetStockLevelsProductID";
                    this.objStockLevel.SelectParameters.Clear();
                    this.objStockLevel.SelectParameters.Add("productSupplimentID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetStockLevels";
                this.objStockLevel.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwStockLevel.PageIndex = 0;
            if (filter == "0")
            {
                this.objStockLevel.SelectParameters.Clear();
            }
            this.objStockLevel.SelectMethod = objDataSourceSelect;
            this.objStockLevel.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwStockLevel.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwStockLevel.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwStockLevel.PageIndex = 0;
            gvwStockLevel.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}