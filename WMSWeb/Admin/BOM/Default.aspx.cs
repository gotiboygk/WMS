//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Wednesday October 29, 2008  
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
    public partial class Admin_BOM_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                Session["dt"] = null;
                //btnAdd.Visible = this.IsInRole(Modules.Bill_of_Material, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetBOMs";
                gvwBOM.PageSize = Globals.Settings.WMS.PageSize;
                //QI.BLL.WMS.ProductSuppliment.ListProductSuppliment Temp = QI.BLL.WMS.ProductSuppliment.GetProductSuppliments();
                //DataSet Temp = null;
                var Temp = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                ((DropDownList)ddlProductCode).DataSource = Temp;
                ((DropDownList)ddlProductCode).DataBind();
                ((DropDownList)ddlProductSupplimentProductSupplimentIDList).DataSource = Temp;
                ((DropDownList)ddlProductSupplimentProductSupplimentIDList).DataBind();

            }
            else
            {
                this.objBOM.SelectMethod = objDataSourceSelect;
                this.objBOM.SelectCountMethod = objDataSourceSelect + "Count";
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
        protected void gvwBOM_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwBOM_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            var btnView = e.Row.FindControl("btnUpdate") as Button;

            if (btnView == null)
                return;

            //for disable button after click
            PostBackOptions optionsSubmit = new PostBackOptions(btnView);
            btnView.OnClientClick = "disableButtonOnClick(this, '',''); ";
            btnView.OnClientClick += ClientScript.GetPostBackEventReference(optionsSubmit);
        }

        protected void gvwBOM_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //this.GridView_RowCommand(sender, e);
            string cmdType = e.CommandSource.GetType().ToString();
            if (cmdType == "System.Web.UI.WebControls.Button")
            {
                GridViewRow grdRow = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                if (e.CommandName == "Edit")
                {
                    string pname = ((Label)grdRow.FindControl("lblProduct")).Text;
                    Response.Redirect("New.aspx?vikatakavi=" + gvwBOM.DataKeys[grdRow.RowIndex].Values[0].ToString() + "&vikatakavi1=" + pname);
                }
            }
        }

        protected void gvwBOM_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {

                    objDataSourceSelect = "GetBOMs"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetBOMByProductID";
                    this.objBOM.SelectParameters.Clear();
                    this.objBOM.SelectParameters.Add("ProductID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch
            {
                objDataSourceSelect = "GetBOMs";
                this.objBOM.SelectParameters.Clear();
                FillGridView("0");
            }
        }


        private void FillGridView(string filter)
        {
            this.gvwBOM.PageIndex = 0;
            if (filter == "0")
            {
                this.objBOM.SelectParameters.Clear();
            }
            this.objBOM.SelectMethod = objDataSourceSelect;
            this.objBOM.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwBOM.DataBind();
        }

        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwBOM.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwBOM.PageIndex = 0;
            gvwBOM.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("Test.aspx");
        }
    }
}