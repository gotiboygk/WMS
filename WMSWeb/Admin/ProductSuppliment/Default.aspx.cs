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
    public partial class Admin_ProductSuppliment_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                ResetEditRow();
                //objDataSourceSelect = "GetProductSuppliments";
                gvwProductSuppliment.PageSize = Globals.Settings.WMS.PageSize;
                var temp = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = temp;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = temp;
                ddlProductCode.DataBind();
            }
            else
            {
                //this.objProductSuppliment.SelectMethod = objDataSourceSelect;
                //this.objProductSuppliment.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }
        //Added by raymond chiu on 2010-01-25
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            string selectprodid = "";
            DataSet products = base.GetSelectProduct(((DataSet)Session["dt"]), ddlProductCode, ref selectprodid);

            ddlProductSupplimentProductSupplimentIDList.DataSource = products;
            ddlProductSupplimentProductSupplimentIDList.DataBind();
            

            ddlProductCode.DataSource = products;
            ddlProductCode.DataBind();
            
        }
        protected void gvwProductSuppliment_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwProductSuppliment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //this.GridView_RowCommand(sender, e);

            string cmdType = e.CommandSource.GetType().ToString();
            if (cmdType == "System.Web.UI.WebControls.Button")
            {
                GridViewRow grdRow = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                if (e.CommandName == "Edit")
                {
                    Response.Redirect("Edit.aspx?vikatakavi=" + gvwProductSuppliment.DataKeys[grdRow.RowIndex].Value.ToString());
                }
            }        
        }
        
        protected void gvwProductSuppliment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        protected void ddlCategoryCategoryIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductSuppliments"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductSupplimentsCategoryID";
                    this.objProductSuppliment.SelectParameters.Clear();
                    this.objProductSuppliment.SelectParameters.Add("categoryID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductSuppliments";
                this.objProductSuppliment.SelectParameters.Clear();
                FillGridView("0");
            }
        }

        protected void ddlValidCountryCountryCodeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductSuppliments"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductSupplimentsCountryOfOrigin";
                    this.objProductSuppliment.SelectParameters.Clear();
                    this.objProductSuppliment.SelectParameters.Add("countryCode", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch
            {
                objDataSourceSelect = "GetProductSuppliments";
                this.objProductSuppliment.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        

        protected void ddlClassOfGoodClassIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductSuppliments"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductSupplimentsClassID";
                    this.objProductSuppliment.SelectParameters.Clear();
                    this.objProductSuppliment.SelectParameters.Add("classID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductSuppliments";
                this.objProductSuppliment.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlProductTypeProductTypeIdList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductSuppliments"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductSupplimentsProductTypeID";
                    this.objProductSuppliment.SelectParameters.Clear();
                    this.objProductSuppliment.SelectParameters.Add("productTypeId", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductSuppliments";
                this.objProductSuppliment.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlUnitOfMeasureUOMIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetProductSuppliments"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductSupplimentsUOM";
                    this.objProductSuppliment.SelectParameters.Clear();
                    this.objProductSuppliment.SelectParameters.Add("uOMID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductSuppliments";
                this.objProductSuppliment.SelectParameters.Clear();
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
                    objDataSourceSelect = "GetProductSuppliments"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetProductSupplimentsProductSupplimentID";
                    this.objProductSuppliment.SelectParameters.Clear();
                    this.objProductSuppliment.SelectParameters.Add("productSupplimentID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetProductSuppliments";
                this.objProductSuppliment.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwProductSuppliment.PageIndex = 0;
            if (filter == "0")
            {
                this.objProductSuppliment.SelectParameters.Clear();
            }
            this.objProductSuppliment.SelectMethod = objDataSourceSelect;
            this.objProductSuppliment.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwProductSuppliment.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwProductSuppliment.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwProductSuppliment.PageIndex = 0;
            gvwProductSuppliment.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}