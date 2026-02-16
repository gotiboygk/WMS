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
    public partial class Admin_UnitOfMeasure_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                btnAdd.Visible = this.IsInRole(Modules.Units_of_Measurements, AccessLevel.WriteAccess);
                ResetEditRow();
                objDataSourceSelect = "GetUnitOfMeasures";
                gvwUnitOfMeasure.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objUnitOfMeasure.SelectMethod = objDataSourceSelect;
                this.objUnitOfMeasure.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwUnitOfMeasure_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwUnitOfMeasure_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwUnitOfMeasure_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetUnitOfMeasures"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetUnitOfMeasuresUpdatedBy";
                    this.objUnitOfMeasure.SelectParameters.Clear();
                    this.objUnitOfMeasure.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetUnitOfMeasures";
                this.objUnitOfMeasure.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwUnitOfMeasure.PageIndex = 0;
            if (filter == "0")
            {
                this.objUnitOfMeasure.SelectParameters.Clear();
            }
            this.objUnitOfMeasure.SelectMethod = objDataSourceSelect;
            this.objUnitOfMeasure.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwUnitOfMeasure.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwUnitOfMeasure.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwUnitOfMeasure.PageIndex = 0;
            gvwUnitOfMeasure.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}