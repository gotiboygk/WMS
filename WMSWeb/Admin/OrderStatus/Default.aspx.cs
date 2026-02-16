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
    public partial class Admin_OrderStatus_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                
                ResetEditRow();
                objDataSourceSelect = "GetOrderStatusses";
                gvwOrderStatus.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objOrderStatus.SelectMethod = objDataSourceSelect;
                this.objOrderStatus.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwOrderStatus_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwOrderStatus_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwOrderStatus_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetOrderStatusses"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetOrderStatussesUpdatedBy";
                    this.objOrderStatus.SelectParameters.Clear();
                    this.objOrderStatus.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetOrderStatusses";
                this.objOrderStatus.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwOrderStatus.PageIndex = 0;
            if (filter == "0")
            {
                this.objOrderStatus.SelectParameters.Clear();
            }
            this.objOrderStatus.SelectMethod = objDataSourceSelect;
            this.objOrderStatus.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwOrderStatus.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwOrderStatus.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwOrderStatus.PageIndex = 0;
            gvwOrderStatus.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
    }
}