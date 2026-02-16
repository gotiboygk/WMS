//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Monday November 17, 2008  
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
    public partial class Admin_StockCount_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                //Product Binding
                ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();

                ddlLocationLocationIDList.DataSource = Location.GetLocationsWarehouseID(this.CurrentWarehouseID);
                ddlLocationLocationIDList.DataBind();

                ResetEditRow();
                objDataSourceSelect = "GetStockCounts";
                objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                gvwStockCount.PageSize = Globals.Settings.WMS.PageSize;
            }
            else
            {
                this.objStockCount.SelectMethod = objDataSourceSelect;
                this.objStockCount.SelectCountMethod = objDataSourceSelect + "Count";
            }
            base.Page_Load(sender, e);
        }

        protected void gvwStockCount_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwStockCount_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwStockCount_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                objDataSourceSelect = "GetStockCounts"; //default property
                this.objStockCount.SelectParameters.Clear();
                objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                objStockCount.SelectParameters.Add("CountFromDate",TypeCode.DateTime, txtFromDate.Text);
                objStockCount.SelectParameters.Add("CountToDate", TypeCode.DateTime, txtToDate.Text);
                FillGridView("0");
            }
            else
            {
                objDataSourceSelect = "GetStockCounts"; //default property
                this.objStockCount.SelectParameters.Clear();
                objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                FillGridView("0");
            }
        }


        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {            
            if (gvwStockCount.Rows.Count > 0)
            {
                GridViewExportUtil.Export("Stock Availability", gvwStockCount);
            }
        }

        protected void ddlLocationLocationIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    this.objStockCount.SelectParameters.Clear();
                    objDataSourceSelect = "GetStockCounts"; //default property
                    this.objStockCount.SelectParameters.Clear();
                    objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    FillGridView("0");

                }
                else
                {
                    objDataSourceSelect = "GetStockCountsLocationID";
                    this.objStockCount.SelectParameters.Clear();
                    this.objStockCount.SelectParameters.Add("locationID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetStockCounts";
                this.objStockCount.SelectParameters.Clear();
                objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                FillGridView("0");
            }
        }
        
        protected void ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetStockCounts"; //default property
                    this.objStockCount.SelectParameters.Clear();
                    objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetStockCountsProductID";
                    this.objStockCount.SelectParameters.Clear();
                    this.objStockCount.SelectParameters.Add("productSupplimentID", ddlTmp.SelectedValue);
                    objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                
                objDataSourceSelect = "GetStockCounts";
                this.objStockCount.SelectParameters.Clear();
                objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                FillGridView("0");
            }
        }       
       
        
        private void FillGridView(string filter)
        {
            this.gvwStockCount.PageIndex = 0;
            if (filter == "0")
            {
               // this.objStockCount.SelectParameters.Clear();
            }
            this.objStockCount.SelectMethod = objDataSourceSelect;
            this.objStockCount.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwStockCount.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvwStockCount.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
            gvwStockCount.PageIndex = 0;
            gvwStockCount.DataBind();
        }
        
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx");
        }


        /*
         *  protected void ddlWarehouseSupplimentWarehouseSupplIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;

                ddlLocationLocationIDList.Items.Clear();
                ddlLocationLocationIDList.DataSource = Location.GetLocationsWarehouseID(Convert.ToInt64(ddlTmp.SelectedValue));
                ddlLocationLocationIDList.DataBind();
                ddlLocationLocationIDList.Items.Insert(0, new ListItem("All Location", "0"));


                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetStockCounts"; //default property
                    objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    FillGridView("0");
                }
                else
                {
                    objDataSourceSelect = "GetStockCountsWarehouseID";
                    this.objStockCount.SelectParameters.Clear();
                    this.objStockCount.SelectParameters.Add("warehouseSupplID", ddlTmp.SelectedValue);
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetStockCounts";
                this.objStockCount.SelectParameters.Clear();
                objStockCount.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                FillGridView("0");
            }
        }
    <asp:DropDownList ID = "ddlWarehouseSupplimentWarehouseSupplIDList"
                      DataSourceID="objWarehouseSupplimentList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="WarehouseSupplID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlWarehouseSupplimentWarehouseSupplIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >                      
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplIDList" runat="server" TargetControlID="ddlWarehouseSupplimentWarehouseSupplIDList" />
    <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
                            SelectMethod="GetWarehouseSuppliments"
                            TypeName="QI.BLL.WMS.WarehouseSuppliment">
                            <SelectParameters>      
                              <asp:UserIDParameter Name="userID" />
                            </SelectParameters>
                            </asp:ObjectDataSource>

         */
    }
}