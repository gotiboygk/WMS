//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday December 23, 2008  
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
    public partial class Admin_WareHouse_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            btnAdd.Visible = this.IsInRole(Modules.New_Warehouse, AccessLevel.WriteAccess);
            if (!this.Page.IsPostBack)
            {
                ResetEditRow();
                objDataSourceSelect = "GetWareHouses";
                gvwWareHouse.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objWareHouse.SelectMethod = objDataSourceSelect;
                this.objWareHouse.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        public string GetCountryName(object CountryID)
        {
            if (CountryID == null)
                CountryID = "";

            QI.BLL.Inventory.ValidCountry country = QI.BLL.Inventory.ValidCountry.GetValidCountryByID(CountryID.ToString());
             
            string result = "";

            if (country != null)
                result = country.DefaultLookUpText;

            return result;
        }

        protected void gvwWareHouse_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwWareHouse_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwWareHouse_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetWareHouses"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetWareHousesUpdatedBy";
                    this.objWareHouse.SelectParameters.Clear();
                    this.objWareHouse.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetWareHouses";
                this.objWareHouse.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwWareHouse.PageIndex = 0;
            if (filter == "0")
            {
                this.objWareHouse.SelectParameters.Clear();
            }
            this.objWareHouse.SelectMethod = objDataSourceSelect;
            this.objWareHouse.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwWareHouse.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwWareHouse.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwWareHouse.PageIndex = 0;
            gvwWareHouse.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}