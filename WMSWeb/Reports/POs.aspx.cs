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
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using QI.BLL.WMS;
using QI;
using System.Data.SqlClient;
using System.Collections.Generic;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Reports_Incoming_PendingPOs : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {   
            GenerateResult(this.gvwOrderHeader, 1);
        }

        protected void GenerateResult(GridView gridView, int resultType)
        {
            try
            {
                string vendorID = "";
                if (ddlVendor.SelectedValue == "All Vendor")
                    vendorID = "";
                else
                    vendorID = ddlVendor.SelectedValue;

                if (txtFromDate.Text != "" || txtToDate.Text != "")
                {
                    if (txtFromDate.Text == "")
                    {
                        PopupMsg("Date-From Cannot be empty");
                        return;
                    }
                    else if (txtToDate.Text == "")
                    {
                        PopupMsg("Date-To Cannot be empty");
                        return;
                    }
                }

                if (txtPONo.Text == "" && ddlPOType.SelectedValue == "" && txtFromDate.Text == "" && txtToDate.Text == "" && vendorID == "")
                {
                    if (resultType == 1)
                        PopupMsg("Please choose at least one criteria!");
                    else if (resultType == 3)
                        PopupMsg("No result to export!");


                    this.gvwOrderHeader.DataSource = null;
                    this.gvwOrderHeader.DataBind();

                    this.gvwPOReport.DataSource = null;
                    this.gvwPOReport.DataBind();

                    return;
                }

                DateTime? FromDate = null, ToDate = null;
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    FromDate = DateTime.Parse(txtFromDate.Text);
                    ToDate = DateTime.Parse(txtToDate.Text).AddDays(1).AddSeconds(-1);
                }

                string subordertype = "";
                string ordertype = "";
                if (ddlPOType.SelectedValue != "")
                    subordertype = ddlPOType.SelectedValue;
                else
                    ordertype = Convert.ToInt32(OrderType.PO).ToString();


                string parentID = "";
                var wmsService = new BLL.WMS.WMSService();
                wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                wmsService.SetPolicy("ClientPolicy");
                WMSService.Timeout = 5 * 60 * 1000;
                var sqlDR = wmsService.GetDetailsForPOIncomingOrderReport(this.CurrentWarehouseID, txtPONo.Text, ordertype, subordertype, FromDate, ToDate, vendorID, parentID, resultType, Convert.ToInt32(Globals.LoggedinUserID()));

                if (resultType == 1)
                    Session["POData1"] = sqlDR;
                else if (resultType == 3)
                    Session["POData3"] = sqlDR;

                gridView.PageIndex = 0;
                gridView.DataSource = sqlDR;
                gridView.DataBind();
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "POIncomingReport: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
                PopupMsg("Internal Error Occurred");
                return;
            }
        }
      
        protected string CheckNull(object objGrid)
        {
            if (object.ReferenceEquals(objGrid, DBNull.Value))
                return ""; 
            else  
                return "History";
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            this.GenerateResult(this.gvwPOReport, 3);

            if (this.gvwPOReport.Rows.Count > 0)
            {
                GridViewExportUtil.Export("PO List", this.gvwPOReport);
            }
        }
      

        #region Grid events 

        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwOrderHeader_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.gvwOrderHeader.PageIndex = e.NewPageIndex;
            this.gvwOrderHeader.DataSource = Session["POData1"];
            this.gvwOrderHeader.DataBind();
        }

        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
           

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lblActions  = (LinkButton)e.Row.FindControl("lnkActions");
                Label lblChildID = (Label)e.Row.FindControl("lblChildID");
                Label lblOrderType = (Label)e.Row.FindControl("lblSubOrderType");

                lblActions.OnClientClick = "javascript:window.open('POHistoricalLineItem.aspx?childID=" + lblChildID.Text + "@" + lblOrderType.Text + "', 50, 50);";

            }
        }

        #endregion

        protected void gvwPOReport_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        protected void gvwPOReport_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        protected void gvwPOReport_RowCreated(object sender, GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

}
}