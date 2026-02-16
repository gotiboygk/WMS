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
    public partial class Admin_Module_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                gvwModule.DataBind();                            
            }
            base.Page_Load(sender, e);
        }

        protected void ddlGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwModule.DataBind();
        }

        protected void gvwModule_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwModule_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwModule_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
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
                    objDataSourceSelect = "GetModules"; //default property
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetModulesUpdatedBy";
                    this.objModule.SelectParameters.Clear();
                    this.objModule.SelectParameters.Add("userID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetModules";
                this.objModule.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        private void FillGridView(string filter)
        {
            this.gvwModule.PageIndex = 0;
            if (filter == "0")
            {
                this.objModule.SelectParameters.Clear();
            }
            this.objModule.SelectMethod = objDataSourceSelect;
            this.objModule.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwModule.DataBind();
        }
        
        
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }
        protected void objModule_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (ddlGroup.SelectedValue != "")
            {
                e.Arguments.SortExpression = "CUSTOMGROUPID";
                e.Arguments.MaximumRows = Convert.ToInt32(ddlGroup.SelectedValue);
            }
        }
}
}