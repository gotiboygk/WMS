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
    public partial class Admin_Supplier_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                ResetEditRow();
                objDataSourceSelect = "GetSuppliers";
                gvwSupplier.PageSize = Globals.Settings.Inventory.PageSize;
                
            }
            else
            {
                this.objSupplier.SelectMethod = objDataSourceSelect;
                if (objDataSourceSelect.Equals("GetSuppliers"))
                    this.objSupplier.SelectCountMethod = objDataSourceSelect + "Count";
                else
                    this.objSupplier.SelectCountMethod = "";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwSupplier_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwSupplier_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwSupplier_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwSupplier.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwSupplier.PageIndex = 0;
            gvwSupplier.DataBind();
        }
        // add by raymond chiu on 31-Dec-2009
        protected void ddlSupplierIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetSuppliers";
                    this.objSupplier.SelectMethod = "GetSuppliers"; //default property
                    this.objSupplier.SelectParameters.Clear();
                    this.objSupplier.SelectCountMethod = objDataSourceSelect + "Count";
                    this.gvwSupplier.DataBind();
                }
                else
                {
                    objDataSourceSelect = "GetSupplierByID";
                    this.objSupplier.SelectMethod = "GetSupplierByID";
                    this.objSupplier.SelectParameters.Clear();
                    this.objSupplier.SelectParameters.Add("supplierID", ddlTmp.SelectedValue);
                    this.objSupplier.SelectCountMethod = "";
                    this.gvwSupplier.DataBind();
                }
            }
            catch (Exception ex)
            {
                this.PopupMsg(ex.Message.ToString());
                objDataSourceSelect = "GetSuppliers";
                this.objSupplier.SelectMethod = "GetSuppliers"; //default property
                this.objSupplier.SelectParameters.Clear();
                this.objSupplier.SelectCountMethod = objDataSourceSelect + "Count";
                this.gvwSupplier.DataBind();
            }
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}