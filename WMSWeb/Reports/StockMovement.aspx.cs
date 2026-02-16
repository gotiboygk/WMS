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

                btnExport.Visible = false;
                //Product Binding
                ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();

                if (Request.QueryString["vikatakavi"] != null)
                {
                    ddlProductSupplimentProductSupplimentIDList.SelectedValue = Request.QueryString["vikatakavi"].ToString();
                    ddlProductCode.SelectedValue = Request.QueryString["vikatakavi"].ToString();
                    txtFromDate.Text = new DateTime(1990, 01, 01).ToString("d");
                    txtToDate.Text = Globals.GetDate().ToString("d");
                    GetDataFromWebservice(Request.QueryString["vikatakavi"].ToString(), new DateTime(1990,01,01), Globals.GetDate());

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
                GridViewExportUtil.Export("Stock Count", gvwStockMovement);
            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            DropDownList ddlTmp = ddlProductSupplimentProductSupplimentIDList;
            if (ddlTmp.SelectedValue != "")
            {
                ListItem lt = ddlTmp.Items.FindByValue("");
                if (lt != null)
                    ddlTmp.Items.Remove(lt);

                GetDataFromWebservice(ddlTmp.SelectedValue, Convert.ToDateTime(txtFromDate.Text), Convert.ToDateTime(txtToDate.Text));
            }
           
        }

        private void GetDataFromWebservice(string ProductCode, DateTime from, DateTime to)
        {
            if (ProductCode != "")
            {
                DataSet ds = null;
                //if (ddlWarehouses.Items.Count>0)
                //{
                //    WMSWebService wmsservice = new WMSWebService();
                //    ds = wmsservice.wsGetProdTransactions(ConfigurationManager.AppSettings["ISMPass"].ToString(), ProductCode, from, to, Convert.ToInt32(ddlWarehouses.SelectedValue) );
                //}

                //WMSWebService wmsservice = new WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                //commented by raymond chiu on 2010-03-12, this stockmovement is not used.
                //ds = wmsservice.wsGetProdTransactions(ConfigurationManager.AppSettings["ISMPass"].ToString(), ProductCode, from, to, Convert.ToInt32(warehouse.WarehouseID));

                if (ds != null)
                {
                    btnExport.Visible = ds.Tables[0].Rows.Count != 0;
                }

                gvwStockMovement.DataSource = ds.Tables[0];
                gvwStockMovement.DataBind();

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
                string transDesc = DataBinder.Eval(e.Row.DataItem, "TransDesc").ToString();
                string rest = "";

                if (transDesc == "Stock In")
                    rest = " + ";
                else if (transDesc.Contains("Stock In"))
                    rest = " + ";
                else if (transDesc == "Stock Out")
                    rest = " - ";
                else if (transDesc.Contains("Stock Out"))
                    rest = " - ";

                e.Row.Cells[0].Text = rest;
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