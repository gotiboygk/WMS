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
    public partial class Outgoing_Invoice_Custom : AdminBasePage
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
                "content-disposition", string.Format("attachment; filename=Invoice.xls"));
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

        decimal tot = 0;
        protected void rptSub_ItemDataBound(object sender, RepeaterItemEventArgs e) 
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Inventory inv = e.Item.DataItem as Inventory;
                if (inv.ProductSupplimentByProductSupplimentID.Price.HasValue)
                {
                    tot += inv.ProductSupplimentByProductSupplimentID.Price.Value * inv.UpdatedBy.Value;
                    ((Literal)e.Item.FindControl("ltlTotal")).Text = String.Format("{0:f2}", inv.ProductSupplimentByProductSupplimentID.Price.Value * inv.UpdatedBy.Value);
                }

            }
        }

        protected void rptHeader_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                tot = 0;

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


                Inventory.ListInventory invList = new Inventory.ListInventory();
                OrderLine orderline = e.Item.DataItem as OrderLine;
                
                if (!String.IsNullOrEmpty(orderline.Description))
                    {
                        string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
                        if (LMID_Qty.Length > 0)
                        {
                            foreach (string lmid_qty in LMID_Qty)
                            {
                                string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                                if (LMID_AND_Qty.Length == 2)
                                {
                                    Inventory inventory1 = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                                    if (inventory1 != null)
                                    {
                                        inventory1.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                        inventory1.Status = "";
                                        if (inventory1.OrderLineID != null)
                                        {
                                            OrderLine orderline1 = OrderLine.GetOrderLineByID(inventory1.OrderLineID.Value);
                                            if (orderline1 != null)
                                                inventory1.Status = orderline1.OrderHeaderByOrderHeaderID.ForwardOrderRef;
                                        }
                                        invList.Add(inventory1);
                                    }
                                }
                            }
                        }
                    }

                ((Repeater)e.Item.FindControl("rptSub")).DataSource = invList;
                ((Repeater)e.Item.FindControl("rptSub")).DataBind();

                ((Literal)e.Item.FindControl("ltlTotal")).Text = tot.ToString("f2");
                ((Literal)e.Item.FindControl("ltlTotal1")).Text = tot.ToString("f2");

                if (orderline.OrderHeaderByOrderHeaderID.SubOrderType.Value == (int)SubOrderType.StockTransferOut)
                {
                    if (orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID != null)
                    {
                        ((Literal)e.Item.FindControl("ltlWarehouse")).Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseName;
                        ((Literal)e.Item.FindControl("ltlAddress")).Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.Address;

                        ((Literal)e.Item.FindControl("ltlContactNo")).Text = "Contact No: " + orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.ContactNo1;
                        if (orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.UserByPersonIncharge != null)
                            ((Literal)e.Item.FindControl("ltlContactPerson")).Text = "Contact Person: " + orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.UserByPersonIncharge.FullName;

                    }
                }
                else
                {
                    ((Literal)e.Item.FindControl("ltlAddress")).Text = orderline.OrderHeaderByOrderHeaderID.Address;
                }

            }

           
        }

}
}