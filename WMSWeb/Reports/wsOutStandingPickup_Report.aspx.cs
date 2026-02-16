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
using System.IO;
using QI.WS;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Inventory_StockMovement : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
            }
            base.Page_Load(sender, e);
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        // Modified by Jay Chung(2011-1-14)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataSet dsExport = new DataSet();
            dsExport = (DataSet)Session["Export"];

            if (gvwStockMovement.Rows.Count > 0)
            {
                //GridViewExportUtil.Export("Outstanding_Pickup", gvwStockMovement);
                GridViewExportUtil.Export("Outstanding_Pickup", dsExport);
            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {

            int warehouseIDFrUser = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(Session["WarehouseID"])).WarehouseID ?? 0;
            //GetDataFromWebservice(Convert.ToInt32(ddlWarehouseFrom.SelectedValue), txtIRID.Text, Convert.ToInt32(txtYear.Text), Convert.ToInt32(txtWeekFrom.Text), Convert.ToInt32(txtToWeek.Text));
            GetDataFromWebservice(warehouseIDFrUser, txtIRID.Text, Convert.ToInt32(txtYear.Text), Convert.ToInt32(txtWeekFrom.Text), Convert.ToInt32(txtToWeek.Text));

            //Convert.ToInt32(this.CurrentWarehouseID)
        }

        private void GetDataFromWebservice(int warehouseid, string IRID, int Year, int WeekFrom, int WeekTo)
        {

            DataSet ds = null;

            //WMSWebService wmsservice = new WMSWebService();
            ds = WMSWebService.wsOutstandingPickUp_Report(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouseid, Globals.LoggedinUserName(), IRID, Year, WeekFrom, WeekTo);
            //ds = wmsservice.wsOutstandingPickUp_Report(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouseid, Globals.LoggedinUserName(), IRID, Year, WeekFrom, WeekTo);

            gvwStockMovement.DataSource = ds.Tables[0];
            gvwStockMovement.DataBind();
            // Added by Jay Chung(2011-1-14)
            Session["Export"] = ds;
            // End Add

            if (gvwStockMovement.Rows.Count > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "___strickfnc", "hideshow('inline');", true);
            }
        }

        protected void gvwUser_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        protected void gvwUser_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwStockMovement_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

            }
        }




        /* Search By Warehouse
     
       
      &nbsp; Warehouse <asp:DropDownList ID="ddlWarehouses"
                          DataSourceID="objWarehouseSupplimentList"
                          DataTextField="DefaultLookUpText"
                          DataValueField="WarehouseID"
                          EnableViewState="true" 
                          runat="server" 
                          CssClass="xTextBox"
                          TabIndex="0"                    
                          AppendDataBoundItems="true" > 
                         </asp:DropDownList>
                        <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplimentIDList" 
                          PromptCssClass="ListSearchExtenderPrompt" 
                          QueryTimeout="2000"
                          runat="server" 
                          TargetControlID="ddlWarehouses" />
                          
                         <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
                            SelectMethod="GetWarehouseSuppliments"
                            TypeName="QI.BLL.WMS.WarehouseSuppliment">
                            <SelectParameters>      
                              <asp:UserIDParameter Name="userID" />
                            </SelectParameters>
                            </asp:ObjectDataSource>
     
     &nbsp;
         */
    }
}