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
using System.IO;

namespace QI.UI.Admin
{
    public partial class Admin_Reports_StockAvailability : AdminBasePage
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

                
                ResetEditRow();
                
                ddlZones.DataSource = QI.BLL.Inventory.Product.GetShipmentInfo("SELECT DISTINCT [Zone] FROM [WMS_Locations] WHERE [WarehouseID]=" + this.CurrentWarehouseID.ToString());
                ddlZones.DataBind();

                ddlLocationLocationIDList.DataSource = Location.GetLocationsWarehouseID(this.CurrentWarehouseID);
                ddlLocationLocationIDList.DataBind();

                objDataSourceSelect = "GetInventories";
                objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
                gvwInventory.DataSourceID = "objInventory";
                gvwInventory.PageSize = Globals.Settings.WMS.PageSize;
             
              
            }
            else
            {
                this.objInventory.SelectMethod = objDataSourceSelect;
                this.objInventory.SelectCountMethod = objDataSourceSelect + "Count";
            }

            this.gvwInventory.AllowSorting = true;
            this.gvwInventory.AllowPaging = true;
            base.Page_Load(sender, e);
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (((Button)sender).Text == "Export to Excel")
                {
                    if (gvwInventory.Rows.Count > 0)
                        GridViewExportUtil.Export("Stock Availability", gvwInventory);
                }
                else
                {
                    gvwExport.PageSize = 10000;
                    gvwExport.DataSource = Inventory.GetInventories(this.CurrentWarehouseID, true, "", 0, 10000);
                    gvwExport.DataBind();
                    GridViewExportUtil.Export("Stock Availability", gvwExport);                    
                }

            }
            catch
            {
                gvwExport.DataSource = null;
                gvwExport.DataBind();
            }

        }


        protected void gvwInventory_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwInventory_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        bool isZones = false;
        protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    gvwInventory.DataSourceID = "objInventory";
                    objDataSourceSelect = "GetInventories"; //default property
                    FillGridView("0");
                    objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");

                }
                else
                {
                    isZones = true;
                    Inventory.ListInventory inv = Inventory.GetInventoriesStockTypeID(9999, this.CurrentWarehouseID, true, ddlZones.SelectedValue, 0, 1000);

                    //objDataSourceSelect = "GetInventoriesStockTypeID";
                    //this.objInventory.SelectParameters.Clear();
                    //this.objInventory.SelectParameters.Add("stockTypeId", "9999");
                    //objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    //objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
                    //FillGridView(ddlTmp.SelectedValue);
                    gvwInventory.DataSourceID = "";
                    this.gvwInventory.PageIndex = 0;
                    this.gvwInventory.AllowSorting = false;
                    this.gvwInventory.AllowPaging = false;
                    gvwInventory.DataSource = inv;
                    gvwInventory.DataBind();


                }
            }
            catch
            {
                gvwInventory.DataSourceID = "objInventory";
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
                objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
            }
        }
        protected void ddlLocationLocationIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                gvwInventory.DataSourceID = "objInventory";
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    FillGridView("0");
                    objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesLocationID";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("locationID", ddlTmp.SelectedValue);
                    this.objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
            }
        }
        
        protected void ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                gvwInventory.DataSourceID = "objInventory";
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    FillGridView("0");
                    objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesProductSupplimentID";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("productSupplimentID", ddlTmp.SelectedValue);
                    objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
                objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
            }
        }
        
        protected void ddlStockTypeStockTypeIdList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                gvwInventory.DataSourceID = "objInventory";
                DropDownList ddlTmp = (DropDownList)sender;
                if (ddlTmp.SelectedValue == "0")
                {
                    objDataSourceSelect = "GetInventories"; //default property
                    FillGridView("0");
                    objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
                 
                }
                else
                {
                    objDataSourceSelect = "GetInventoriesStockTypeID";
                    this.objInventory.SelectParameters.Clear();
                    this.objInventory.SelectParameters.Add("stockTypeId", ddlTmp.SelectedValue);
                    objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                    objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
                    FillGridView(ddlTmp.SelectedValue);
                }
            }
            catch 
            {
                objDataSourceSelect = "GetInventories";
                this.objInventory.SelectParameters.Clear();
                FillGridView("0");
                objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
                objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
            }
        }       
       
       
        
        private void FillGridView(string filter)
        {
            this.gvwInventory.PageIndex = 0;
            if (filter == "0")
            {
                this.objInventory.SelectParameters.Clear();
               
            }
            this.objInventory.SelectMethod = objDataSourceSelect;
            this.objInventory.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwInventory.DataBind();
        }
        
        protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {            
           // gvwInventory.DataSourceID = "objInventory";
            gvwInventory.PageSize = int.Parse(ddlItemsPerPage.SelectedValue);
           // gvwInventory.PageIndex = 0;
            gvwInventory.DataBind();
        }


        
        #region code deleted from User Interface
       
        //protected void ddlWarehouseSupplimentWarehouseSupplIDList_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        DropDownList ddlTmp = (DropDownList)sender;

        //        ddlLocationLocationIDList.Items.Clear();
        //        ddlLocationLocationIDList.DataSource = Location.GetLocationsWarehouseID(Convert.ToInt64(ddlTmp.SelectedValue));
        //        ddlLocationLocationIDList.DataBind();
        //        ddlLocationLocationIDList.Items.Insert(0, new ListItem("All Location", "0"));

        //        if (ddlTmp.SelectedValue == "")
        //        {
        //            objDataSourceSelect = "GetInventories"; //default property
        //            FillGridView("0");
        //            objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
        //            objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
        //        }
        //        else
        //        {
        //            objDataSourceSelect = "GetInventories"; //default property
        //            FillGridView("0");
        //            objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
        //            objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
        //        }
        //    }
        //    catch
        //    {
        //        objDataSourceSelect = "GetInventories";
        //        this.objInventory.SelectParameters.Clear();
        //        FillGridView("0");
        //        objInventory.SelectParameters.Add("warehouseSupplID", this.CurrentWarehouseID.ToString());
        //        objInventory.SelectParameters.Add("CheckOnlyAvailableInventory", "true");
        //    }
        //}


        /*

          
    <asp:DropDownList ID = "ddlWarehouseSupplimentWarehouseSupplIDList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="WarehouseSupplID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      DataSourceID="objWarehouseSupplimentList"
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

        #endregion

        protected void objInventory_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            //if (isZones)
            //{
            //    e.Arguments.SortExpression = "'" + ddlZones.SelectedValue + "'";
            //}
        }
}
}