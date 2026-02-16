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
using System.IO;
using QI.BLL.WMS;
using QI.WS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_ProductSuppliment_Test : AdminBasePage
    {
        //WMSWebService ws = new WMSWebService();
        WarehouseSuppliment warehouse = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["vikatakavi"] != "")
                {
                    ProductSuppliment.ListProductSuppliment products = new ProductSuppliment.ListProductSuppliment();
                    products.Add(ProductSuppliment.GetProductSupplimentByID4CurrentStock(Convert.ToInt64(Request.QueryString["vikatakavi"]), this.CurrentWarehouseID));

                    gvwProductSuppliment.DataSource = products;
                    gvwProductSuppliment.DataBind();

                }
            }
            base.Page_Load(sender, e);
        }

        protected void gvwProductSuppliment_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwProductSuppliment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwProductSuppliment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        int k = 0;
        protected void gvwProductSuppliment_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                k += 1;

                ((Label)e.Row.FindControl("lblSNo")).Text = k.ToString();
                ProductSuppliment product = e.Row.DataItem as ProductSuppliment;

                // Function moved to webservice scope

                //int NonResInv = Inventory.GetCurrentAvailableProductStock(product.ProductSupplimentID, this.CurrentWarehouseID, false);                                               
                // int QCZone = Inventory.GetCurrentAvailableReserveProductQty(product.ProductSupplimentID, this.CurrentWarehouseID, InventoryStatus.Received_QCZone.ToString());
                // int Outgoing = Inventory.GetCurrentAvailableReserveProductQty(product.ProductSupplimentID, this.CurrentWarehouseID, InventoryStatus.StockIn.ToString());
                // int unloaded = OrderLine.GetOrderLinesUnloadedProductCount(product.ProductSupplimentID, OrderlineStatus.Unloaded.ToString(), this.CurrentWarehouseID);

                ((Label)e.Row.FindControl("lblStock")).Text = product.NonReservedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockUnload")).Text = product.UnloadedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockQC")).Text = product.QCZoneQty.ToString();
                ((Label)e.Row.FindControl("lblReservedSubContract")).Text = product.SubContractQty.ToString();
                //commented by raymond chiu on 2010-04-16 to make consistent with inventory/productstats.aspx.cs
                ((Label)e.Row.FindControl("lblReservedStockOG")).Text = string.Format("{0:f0}", product.OutgoingQty - (product.Price5.Value ));  // product.Price3.Value
                ((Label)e.Row.FindControl("lblReservedStockST")).Text = product.Price5.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblReservedStockINTR")).Text = product.Price4.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblCustPick")).Text = product.Price3.Value.ToString("f0");



                ((Label)e.Row.FindControl("lblTotalStock")).Text = String.Format("{0}", product.UnloadedQty + product.QCZoneQty + product.OutgoingQty + product.NonReservedQty + product.Price4.Value);

               
                    if ((product.UnloadedQty + product.QCZoneQty + product.OutgoingQty + product.NonReservedQty + product.Price4.Value) <= 0)
                    {
                        e.Row.Visible = false;
                        k -= 1;
                    }
                

                    // commented by raymond chiu on 2010-03-12
                    //if (warehouse == null)
                    //    warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                    //if (warehouse != null)
                    //{
                    //    DataSet ds = ws.wsGetProduct(ConfigurationManager.AppSettings["ISMPass"].ToString(), product.ProductID, (int)warehouse.WarehouseID);
                    //    if (ds.Tables.Count > 0)
                    //    {
                    //        if (ds.Tables[0].Rows.Count > 0)
                    //        {
                    //            ((Label)e.Row.FindControl("lblISM")).Text = ds.Tables[0].Rows[0]["Prod_CurrentQuantity"].ToString();
                    //        }
                    //    }
                    //}
                

            }
        }
      
}
}