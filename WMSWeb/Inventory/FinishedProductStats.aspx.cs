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
    public partial class Admin_ProductSuppliment_Current_stock : AdminBasePage
    {
        //WMSWebService ws = new WMSWebService();
        WarehouseSuppliment warehouse = null;
        bool isISM = false ;
        bool onlyInventory = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            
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

        int k = 0, pcount =0, allcount=0;
        long pid = 0;

        protected void gvwProductSuppliment_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Attributes.Add("class", "header");
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {                
                ProductSuppliment product = e.Row.DataItem as ProductSuppliment;

                if (product.Price2.Value != pid)
                {
                    allcount += 1;
                    pcount += 1;
                    k = 0;
                    pid = Convert.ToInt64(product.Price2.Value);
                    string prod = Convert.ToInt64(product.Price2.Value).ToString(), lotno = "", batchno = "";
                    ProductSuppliment.ListProductSuppliment finishedgood = ProductSuppliment.GetProductSuppliments4CurrentStock(this.CurrentWarehouseID, prod + "#" + lotno + "#" + batchno, 0, 10000);

                     k += 1;
                     if (finishedgood.Count > 0)
                     {
                         ((Literal)e.Row.FindControl("lblSNo")).Text = string.Format(@"
                        {0}&nbsp;&nbsp;&nbsp;</td><td>{1}</td><td>{2}</td><td>{3}</td><td>{4}</td><td>{5}</td><td>{6}</td>
                       <td>{7}</td><td>{8}</td><td>{9}</td><td>{10}</td><td>{11}</td><tr class='{12}'><td align='right'>{13}",
                         pcount, finishedgood[0].ProductID, finishedgood[0].ProductName,
                         finishedgood[0].NonReservedQty, finishedgood[0].Price4.Value,
                         finishedgood[0].UnloadedQty, finishedgood[0].QCZoneQty,
                         finishedgood[0].OutgoingQty, finishedgood[0].Price5.Value,
                         finishedgood[0].Price3.Value,
                         finishedgood[0].UnloadedQty + finishedgood[0].QCZoneQty + finishedgood[0].OutgoingQty + finishedgood[0].NonReservedQty + finishedgood[0].Price4.Value + finishedgood[0].Price5.Value,
                         ((QI.AccountStatus)Convert.ToInt32(finishedgood[0].Status.Value)).ToString(),
                         allcount % 2 == 0 ? "alternate" : "normal",
                         pcount.ToString() + "." + k.ToString());

                         e.Row.Attributes.Add("class", allcount % 2 == 0 ? "normal" : "alternate");
                         e.Row.Attributes.Add("style", "font-weight:bold;");
                     }
                     else
                     {
                         ProductSuppliment pd = ProductSuppliment.GetProductSupplimentByID(pid);

                         ((Literal)e.Row.FindControl("lblSNo")).Text = string.Format(@"
                        {0}&nbsp;&nbsp;&nbsp;</td><td>{1}</td><td>{2}</td><td>{3}</td><td>{4}</td><td>{5}</td><td>{6}</td>
                       <td>{7}</td><td>{8}</td><td>{9}</td><td>{10}</td><td>{11}</td><tr class='{12}'><td  align='right'>{13}",
                       pcount, pd.ProductID, pd.ProductName,
                       0, 0, 0, 0, 0, 0, 0, 0, ((QI.AccountStatus)Convert.ToInt32(pd.Status.Value)).ToString(),
                       allcount % 2 == 0 ? "alternate" : "normal",
                       pcount.ToString() + "." + k.ToString());

                         e.Row.Attributes.Add("class", allcount % 2 == 0 ? "normal" : "alternate");
                         e.Row.Attributes.Add("style", "font-weight:bold;");
                     }

                }
                else
                {
                     allcount += 1;
                     k += 1;
                     ((Literal)e.Row.FindControl("lblSNo")).Text = pcount.ToString() + "." + k.ToString();
                     e.Row.Attributes.Add("class", allcount % 2 == 0 ? "normal" : "alternate");
                }

               
                                 
                ((Label)e.Row.FindControl("lblStock")).Text = product.NonReservedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockUnload")).Text = product.UnloadedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockQC")).Text = product.QCZoneQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockOG")).Text =  string.Format("{0:f0}" ,product.OutgoingQty); //+ product.Price3.Value
                ((Label)e.Row.FindControl("lblReservedStockST")).Text = product.Price5.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblReservedStockINTR")).Text = product.Price4.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblCustPick")).Text = product.Price3.Value.ToString("f0");



                ((Label)e.Row.FindControl("lblTotalStock")).Text = String.Format("{0}", product.UnloadedQty + product.QCZoneQty + product.OutgoingQty + product.NonReservedQty + product.Price4.Value + product.Price5.Value);
            
               // commented by raymond chiu on 2010-07-07
                //if (isISM)
                //{
                //    if (warehouse == null)
                //        warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                //    if (warehouse != null)
                //    {
                //        DataSet ds = ws.wsGetProduct(ConfigurationManager.AppSettings["ISMPass"].ToString(), product.ProductID, (int)warehouse.WarehouseID);
                //        if (ds.Tables.Count > 0)
                //        {
                //            if (ds.Tables[0].Rows.Count > 0)
                //            {
                //                ((Label)e.Row.FindControl("lblISM")).Text = ds.Tables[0].Rows[0]["Prod_CurrentQuantity"].ToString();
                //            }
                //        }
                //    }
                //}
               
            }
        }
      
        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            // 0 -> productSupplement                       
            // 1 -> lotno
            // 2 -> batchno

            isISM = false;
            onlyInventory = true;
            gvwProductSuppliment.DataSource = ProductSuppliment.GetProductSuppliments4CurrentStock(this.CurrentWarehouseID, "Finished2ComponentReport", 0, 100);
            gvwProductSuppliment.DataBind();
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwProductSuppliment.Rows.Count > 0)
            {
                GridViewExportUtil.Export("Inventory", gvwProductSuppliment);
            }
        }



        
        
}
}