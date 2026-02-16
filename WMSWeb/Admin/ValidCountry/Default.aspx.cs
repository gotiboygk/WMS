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
    public partial class Admin_ValidCountry_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                ResetEditRow();
                objDataSourceSelect = "GetValidCountries";
                gvwValidCountry.PageSize = Globals.Settings.Inventory.PageSize;
            }
            else
            {
                this.objValidCountry.SelectMethod = objDataSourceSelect;
                this.objValidCountry.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwValidCountry_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwValidCountry_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwValidCountry_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwValidCountry.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwValidCountry.PageIndex = 0;
            gvwValidCountry.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}