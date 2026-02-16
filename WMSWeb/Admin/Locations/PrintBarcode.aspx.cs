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
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Location_barcode : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                btnPrint.Visible = false;
                ddlPrint.Visible = false;
            }
            base.Page_Load(sender, e);
        }


        protected void gvwLocation_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        private void bindData()
        {
            if (Session["WarehouseID"] != null)
            {
                gvwLocation.DataSource = Location.GetLocationsRangeInWarehouse(Convert.ToInt64(ddlLocationFrom.SelectedValue), Convert.ToInt64(ddlLocationTo.SelectedValue), Convert.ToInt64(Session["WarehouseID"].ToString()));
                gvwLocation.DataBind();
                btnPrint.Visible = gvwLocation.Rows.Count != 0;
                ddlPrint.Visible = gvwLocation.Rows.Count != 0;
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {

            bindData();
        }

        protected void gvwLocation_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (ddlPrint.SelectedValue == "1")
                {
                    e.Row.Cells[0].Visible = true;
                    e.Row.Cells[1].Visible = false;
                    e.Row.Cells[2].Visible = false;
                }
                else if (ddlPrint.SelectedValue == "2")
                {
                    e.Row.Cells[0].Visible = false;
                    e.Row.Cells[1].Visible = true;
                    e.Row.Cells[2].Visible = false;
                }
                else if (ddlPrint.SelectedValue == "3")
                {
                    e.Row.Cells[0].Visible = false;
                    e.Row.Cells[1].Visible = false;
                    e.Row.Cells[2].Visible = true;
                }
                else 
                {
                    e.Row.Cells[0].Visible = true;
                    e.Row.Cells[1].Visible = true;
                    e.Row.Cells[2].Visible = true;
                }


            }
        }
        protected void ddlPrint_SelectedIndexChanged(object sender, EventArgs e)
        {
            bindData();
        }
}
}