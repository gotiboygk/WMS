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
using Excel;
using System.IO;

namespace QI.UI.Admin
{
    public partial class Outgoing_CustomInvoicePackingList : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            

        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            //HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            HttpContext.Current.Response.AddHeader(
                "content-disposition", string.Format("attachment; filename=Custom_Invoice_Packlist.xls"));
            HttpContext.Current.Response.ContentType = "application/ms-excel";

            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                {
                    //  render the table into the htmlwriter
                    rptHeader.RenderControl(htw);

                    HttpContext.Current.Response.Write(sw.ToString());
                    HttpContext.Current.Response.End();
                }
            }

        }
        int noofrec = 1;
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            noofrec = 1;
            if (txtSearch.Text != "" || txtBatch.Text != "")
            {
                OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
                if (txtSearch.Text != "" && txtBatch.Text != "")
                {
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, Convert.ToDecimal(txtSearch.Text), "", OrderlineStatus.Delivered, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, Convert.ToDecimal(txtSearch.Text), "", OrderlineStatus.Packed, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));
                }
                else if (txtSearch.Text != "")
                {
                    OrderLine ord = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtSearch.Text), null, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);
                    if (ord != null)
                        orders.Add(ord);
                }
                else if (txtBatch.Text != "")
                {
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Delivered, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));

                }
               
                rptHeader.DataSource = orders;
                noofrec = orders.Count;
               
                rptHeader.DataBind();
            }
            else
            {
                PopupMsg("Please enter shipno or process no.");
            }
        }

        protected void btnBulk_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            try
            {
                OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count == 1)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row[0] != DBNull.Value)
                            {
                                if (Globals.IsNumeric(row[0]))
                                {
                                    orders.Add(OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(row[0]), null, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID));
                                }
                            }
                        }
                    }
                }

                noofrec = orders.Count;
                rptHeader.DataSource = orders;
                rptHeader.DataBind();
            }
            catch (Exception ex)
            {
                ErrMsg = ex.Message;
                this.PopupMsg(ErrMsg);
            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=ShipSearchTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipSearchTemplate.xls"));
            Response.End();
        }
        protected void rptHeader_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string strHTTPHost = HttpContext.Current.Request.ServerVariables["HTTP_HOST"];
                HtmlControl xdiv = ((HtmlControl)e.Item.FindControl("divquex"));

                if (strHTTPHost.IndexOf("globallifestyle.lk") >= 0)
                    //true for L4 domain
                    xdiv.Visible = false;
                else
                    xdiv.Visible = true;
                if (e.Item.ItemIndex != noofrec - 1)
                    ((Literal)e.Item.FindControl("ltlBreak")).Text = "<table cellpadding='2' cellspacing='2' width='100%' border='0' style='border-collapse:collapse;page-break-after:always'>";
                else
                    ((Literal)e.Item.FindControl("ltlBreak")).Text = "<table cellpadding='2' cellspacing='2' width='100%' border='0' style='border-collapse:collapse;'>";

                 //WarehouseSuppliment warehouse =WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                 //if (warehouse != null)
                 //{
                 //    ((Literal)e.Item.FindControl("ltlWarehouse")).Text = warehouse.WarehouseName;
                 //    ((Literal)e.Item.FindControl("ltlAddress")).Text = warehouse.Address;
                 //}

                OrderLine order = e.Item.DataItem as OrderLine;

                decimal btmweight = 0, finalunitsb2t=1;
                string units = "", maxunits="", LHM="";

                if (order.ProductSupplimentBySubProductSupplimentID.Width.HasValue && order.ProductSupplimentBySubProductSupplimentID.Length.HasValue && order.ProductSupplimentBySubProductSupplimentID.Height.HasValue)
                    LHM = order.ProductSupplimentBySubProductSupplimentID.Length.Value.ToString() + " X " + order.ProductSupplimentBySubProductSupplimentID.Width.Value.ToString() + " X " + order.ProductSupplimentBySubProductSupplimentID.Height.Value.ToString();

                if(order.ProductSupplimentBySubProductSupplimentID.GrossWeight.HasValue)
                    btmweight = order.ProductSupplimentBySubProductSupplimentID.GrossWeight.Value;

                if (order.ProductSupplimentBySubProductSupplimentID.UnitOfMeasureByUOM != null)
                {
                    maxunits = order.ProductSupplimentBySubProductSupplimentID.UnitOfMeasureByUOM.UOM;
                    units = order.ProductSupplimentBySubProductSupplimentID.UnitOfMeasureByUOM.UOM;                   
                    finalunitsb2t = 1;

                }

                if (order.ProductSupplimentBySubProductSupplimentID.UnitOfMeasureBySUOM1 != null)
                {
                    units = order.ProductSupplimentBySubProductSupplimentID.UnitOfMeasureBySUOM1.UOM;
                    //btmweight = order.ProductSupplimentBySubProductSupplimentID.GrossWeight1.Value;
                    finalunitsb2t = order.ProductSupplimentBySubProductSupplimentID.Factor1.Value * 1;

                }

                if (order.ProductSupplimentBySubProductSupplimentID.UnitOfMeasureBySUOM2 != null)
                {
                    units = order.ProductSupplimentBySubProductSupplimentID.UnitOfMeasureBySUOM2.UOM;
                   // btmweight = order.ProductSupplimentBySubProductSupplimentID.GrossWeight2.Value;
                    finalunitsb2t = order.ProductSupplimentBySubProductSupplimentID.Factor2.Value * order.ProductSupplimentBySubProductSupplimentID.Factor1.Value;

                }

                if (order.ProductSupplimentBySubProductSupplimentID.UnitOfMeasureBySUOM3 != null)
                {
                    units = order.ProductSupplimentBySubProductSupplimentID.UnitOfMeasureBySUOM3.UOM;
                  //  btmweight = order.ProductSupplimentBySubProductSupplimentID.GrossWeight3.Value;
                    finalunitsb2t = order.ProductSupplimentBySubProductSupplimentID.Factor3.Value * order.ProductSupplimentBySubProductSupplimentID.Factor2.Value * order.ProductSupplimentBySubProductSupplimentID.Factor1.Value;                    

                }

                  ((Literal)e.Item.FindControl("ltlRow")).Text =String.Format(@"<tr style=""font-weight:bold;text-align:center;"">
                                   <td style=""width:5%"">SNo.</td>
                                   <td  style=""width:45%"">Product</td>
                                   <td style=""width:10%"">Total {0}</td>
                                   <td style=""width:8%"">Quantity Per {0}</td>
                                   <td  style=""width:8%"">Total Quantity</td>
                                   <td  style=""width:8%"" nowrap=""nowrap"">Measurement<br>(L X W X H) m</td>
                                   <td style=""width:8%"">Weight Per {0} (KG)</td>
                                   <td  style=""width:8%"">Total Weight (KG)</td>
                               </tr>", maxunits);

                  ((Literal)e.Item.FindControl("ltlTotQtn")).Text = Math.Ceiling(Convert.ToDecimal(order.SubQuantity / finalunitsb2t)).ToString();
                  ((Literal)e.Item.FindControl("ltlTotQtn1")).Text = ((Literal)e.Item.FindControl("ltlTotQtn")).Text;
                  ((Literal)e.Item.FindControl("ltlTotQtn2")).Text = maxunits + " : "  + ((Literal)e.Item.FindControl("ltlTotQtn")).Text;
                  ((Literal)e.Item.FindControl("ltlQpC")).Text = finalunitsb2t.ToString();
                  ((Literal)e.Item.FindControl("ltlLWH")).Text = LHM;
                  ((Literal)e.Item.FindControl("ltlWpC")).Text = btmweight.ToString();
                  ((Literal)e.Item.FindControl("ltlTotWht")).Text = String.Format("{0:f2}", Math.Ceiling(Convert.ToDecimal(order.SubQuantity / finalunitsb2t)) * btmweight);
                  ((Literal)e.Item.FindControl("ltlTotWht1")).Text = ((Literal)e.Item.FindControl("ltlTotWht")).Text;
                  ((Literal)e.Item.FindControl("ltlTotWht2")).Text = ((Literal)e.Item.FindControl("ltlTotWht")).Text;


            }
        }

}
}