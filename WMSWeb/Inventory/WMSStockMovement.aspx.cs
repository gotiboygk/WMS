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
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();

                if (Request.QueryString["vikatakavi"] != null)
                { 
                    ddlProductSupplimentProductSupplimentIDList.SelectedValue = Request.QueryString["vikatakavi"].ToString();
                    txtFromDate.Text = new DateTime(1990, 01, 01).ToString("d");
                    txtToDate.Text = Globals.GetDate().ToString("d");
                    GetDataFromWebservice(Convert.ToInt64(Request.QueryString["vikatakavi"].ToString()), "1990-01-01", Globals.GetDate().ToString("yyyy-MM-dd"));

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

                GetDataFromWebservice(Convert.ToInt64(ddlTmp.SelectedValue), Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd"), Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd"));
            }
           
        }

        private void GetDataFromWebservice(Int64 ProductCode, string  from, string to)
        {

           string  stm =@"
                  SELECT   WMS_ProductTransaction.TransactionDate, (select OrderNo from WMS_OrderHeader Where OrderHeaderID=WMS_ProductTransaction.OrderHeaderID) as TransactionNo,
         vw_ProductNamesQNDB.ProdName, vw_ProductNamesQNDB.ProdCode, WMS_TransactionType.TransactionName, 
                      WMS_ProductTransaction.Quantity,
                      (select zone + '.' + right('00' +cast(Aisle as varchar(2)),2)+ '.' + right('00' +cast(Bay as varchar(2)),2)+ '.' + right('00' +cast([Level] as varchar(2)),2) from WMS_Locations where LocationID = WMS_ProductTransaction.FromLocation) as FromLocation,
                      (select zone + '.' + right('00' +cast(Aisle as varchar(2)),2)+ '.' + right('00' +cast(Bay as varchar(2)),2)+ '.' + right('00' +cast([Level] as varchar(2)),2) from WMS_Locations where LocationID = WMS_ProductTransaction.ToLocation) as ToLocation                      
FROM         WMS_TransactionType INNER JOIN
                      WMS_ProductTransaction ON WMS_TransactionType.TransID = WMS_ProductTransaction.TransTypeID INNER JOIN
                      WMS_Inventory ON WMS_ProductTransaction.LMID = WMS_Inventory.LMID INNER JOIN
                      WMS_ProductSuppliment ON WMS_Inventory.ProductSupplimentID = WMS_ProductSuppliment.ProductSupplimentID INNER JOIN
                      vw_ProductNamesQNDB ON WMS_ProductSuppliment.ProductID = vw_ProductNamesQNDB.ProdCode
WHERE WMS_ProductTransaction.WarehouseSupplimentID=" + this.CurrentWarehouseID.ToString() + " AND (WMS_ProductTransaction.TransactionDate BETWEEN '" + from + "' AND '" + to + "') Order by WMS_ProductTransaction.TransactionDate DESC";

           DataSet ds = QI.BLL.Inventory.Product.GetShipmentInfo(stm);
            if (ds != null)
            {
                if(ds.Tables.Count>0)
                    btnExport.Visible = ds.Tables[0].Rows.Count != 0;
            }

            gvwStockMovement.DataSource = ds;
            gvwStockMovement.DataBind();            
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
}
}