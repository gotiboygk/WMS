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


                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();


                //ddlWarehouseFrom.DataTextField = "Warehousename";
                //ddlWarehouseFrom.DataValueField = "WarehouseID";

                //<asp:DropDownList ID="ddlWarehouseFrom"
                //  DataSourceID="objWarehouseSupplimentList"
                //  DataTextField="DefaultLookUpText"
                //  DataValueField="WarehouseID"
                //  EnableViewState="true" 
                //  runat="server" 
                //  CssClass="xTextBox"
                //  TabIndex="0"                    
                //  AppendDataBoundItems="true" > 
                //  <asp:ListItem Value="">Select Warehouse</asp:ListItem>

                //<asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
                //SelectMethod="GetWarehouseSuppliments"
                //TypeName="QI.BLL.WMS.WarehouseSuppliment">
                //</asp:ObjectDataSource>

                ddlWarehouseFrom.DataValueField = "WarehouseID";

                if (this.GetWHIDByUserId(Convert.ToInt32(Globals.LoggedinUserID())) > 0)
                {
                    this.ddlWarehouseFrom.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
                    this.ddlWarehouseFrom.DataBind();
                    this.ddlWarehouseFrom.Visible = true;
                }
                else
                {
                    ddlWarehouseFrom.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
                    ddlWarehouseFrom.DataBind();

                    if (Session["WarehouseID"] != null)
                    {
                        //ListItem lt = ddlWarehouseFrom.Items.FindByValue(Session["WarehouseID"].ToString());

                        string warehouseIDFrUser = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(Session["WarehouseID"])).WarehouseID.ToString();
                        ListItem lt = ddlWarehouseFrom.Items.FindByValue(warehouseIDFrUser);
                        if (lt != null)
                            lt.Selected = true;
                    }
                    ddlWarehouseFrom.Enabled = false;
                }

            }
            base.Page_Load(sender, e);
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwStockMovement.Rows.Count > 0)
            {
                GridViewExportUtil.Export("Outstanding_Shipments", gvwStockMovement);
            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            DropDownList ddlTmp = ddlProductSupplimentProductSupplimentIDList;
            GetDataFromWebservice(Convert.ToInt32(ddlWarehouseFrom.SelectedValue), ddlTmp.SelectedValue, ddlValidCountryCountryCodeList.SelectedValue, ddlStatus.SelectedValue, txtYear.Text == "" ? 0 : Convert.ToInt32(txtYear.Text), txtWeekFrom.Text == "" ? 0 : Convert.ToInt32(txtWeekFrom.Text), txtToWeek.Text == "" ? 0 : Convert.ToInt32(txtToWeek.Text));

        }

        private void GetDataFromWebservice(int warehouseid, string ProductCode, string Country, string GroupStatus, int Year, int WeekFrom, int WeekTo)
        {

            DataSet ds = null;


            //WMSWebService wmsservice = new WMSWebService();
            ds = WMSWebService.wsOutstandingbyWarehouse(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouseid, Globals.LoggedinUserName(), Country, ProductCode, GroupStatus, Year, WeekFrom, WeekTo);
            //ds = wmsservice.wsOutstandingbyWarehouse(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouseid, Globals.LoggedinUserName(), Country, ProductCode, GroupStatus, Year, WeekFrom, WeekTo);



            gvwStockMovement.DataSource = ds.Tables[0];
            gvwStockMovement.DataBind();

            if (gvwStockMovement.Rows.Count > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "___strickfnc", "hideshow('');", true);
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

        private int GetWHIDByUserId(object userID)
        {
            object whId = QI.BLL.WMS.User.GetUserByID((Int32)userID).ChangeWHID;
            return (Int32)whId;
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