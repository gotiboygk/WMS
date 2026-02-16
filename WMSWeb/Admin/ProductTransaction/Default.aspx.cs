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
    public partial class Admin_ProductTransaction_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                ResetEditRow();
                objDataSourceSelect = "GetProductTransactions";
                gvwProductTransaction.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objProductTransaction.SelectMethod = objDataSourceSelect;
                this.objProductTransaction.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwProductTransaction_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwProductTransaction_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwProductTransaction_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlInventoryLMIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductTransactions"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductTransactionsLMID";
                    this.objProductTransaction.SelectParameters.Clear();
                    this.objProductTransaction.SelectParameters.Add("lMID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductTransactions";
                this.objProductTransaction.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlLocationLocationIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductTransactions"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductTransactionsFromLocation";
                    this.objProductTransaction.SelectParameters.Clear();
                    this.objProductTransaction.SelectParameters.Add("locationID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductTransactions";
                this.objProductTransaction.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        
        protected void ddlOrderHeaderOrderHeaderIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductTransactions"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductTransactionsOrderHeaderID";
                    this.objProductTransaction.SelectParameters.Clear();
                    this.objProductTransaction.SelectParameters.Add("orderHeaderID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductTransactions";
                this.objProductTransaction.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlTransactionTypeTransIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductTransactions"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductTransactionsTransTypeID";
                    this.objProductTransaction.SelectParameters.Clear();
                    this.objProductTransaction.SelectParameters.Add("transID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductTransactions";
                this.objProductTransaction.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetProductTransactions"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductTransactionsUpdatedBy";
                    this.objProductTransaction.SelectParameters.Clear();
                    this.objProductTransaction.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductTransactions";
                this.objProductTransaction.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetProductTransactions"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductTransactionsWarehouseSupplimentID";
                    this.objProductTransaction.SelectParameters.Clear();
                    this.objProductTransaction.SelectParameters.Add("warehouseSupplID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductTransactions";
                this.objProductTransaction.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwProductTransaction.PageIndex = 0;
            if (filter == "0")
            {
                this.objProductTransaction.SelectParameters.Clear();
            }
            this.objProductTransaction.SelectMethod = objDataSourceSelect;
            this.objProductTransaction.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwProductTransaction.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwProductTransaction.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwProductTransaction.PageIndex = 0;
            gvwProductTransaction.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}