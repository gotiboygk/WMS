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
    public partial class Outgoing_Invoice_New_Consolidate : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string strHTTPHost = HttpContext.Current.Request.ServerVariables["HTTP_HOST"];
            if (strHTTPHost.IndexOf("globallifestyle.lk") >= 0)
                //true for L4 domain
                this.divquex.Visible = false;
            else
                this.divquex.Visible = true;
            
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
                    repHeader.RenderControl(htw);

                    HttpContext.Current.Response.Write(sw.ToString());
                    HttpContext.Current.Response.End();
                }
            }
        }

        int noofrec = 1;
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            noofrec = 1;
            ltlInv.Text = Globals.GetDate().ToString("ddMMyyyyHHmm");
            if (txtSearch.Text != "" || txtBatch.Text != "")
            {
                OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
                if (txtSearch.Text != "" && txtBatch.Text != "")
                {
                    ltlInv.Text = txtBatch.Text;
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, Convert.ToDecimal(txtSearch.Text), "", OrderlineStatus.Delivered, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, Convert.ToDecimal(txtSearch.Text), "", OrderlineStatus.Packed, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));
                }
                else if (txtSearch.Text != "")
                {
                    OrderLine ord = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtSearch.Text), null, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);
                    if (ord != null)
                        orders.Add(ord);
                }
                else if (txtBatch.Text != "")
                {
                    ltlInv.Text = txtBatch.Text;
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Delivered, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));

                }

                BindRpt(orders);

            }
            else
            {
                PopupMsg("Please enter shipno or process no.");
            }
        }

        private void BindRpt(OrderLine.ListOrderLine orders)
        {
            Inventory.ListInventory invList = new Inventory.ListInventory();

            Inventory.ListInventory newinvList = new Inventory.ListInventory();

            foreach (OrderLine orderline in orders)
            {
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
                                    inventory1.Status = HttpUtility.HtmlDecode(orderline.OrderHeaderByOrderHeaderID.Address);
                                    inventory1.BatchNo = "";

                                    if (inventory1.ProductSupplimentByProductSupplimentID.GrossWeight.HasValue)
                                        inventory1.BatchNo = inventory1.ProductSupplimentByProductSupplimentID.GrossWeight.Value.ToString("f2");
                                    if (inventory1.ProductSupplimentByProductSupplimentID.GrossWeight1.HasValue)
                                        inventory1.BatchNo = inventory1.ProductSupplimentByProductSupplimentID.GrossWeight1.Value.ToString("f2");
                                    if (inventory1.ProductSupplimentByProductSupplimentID.GrossWeight2.HasValue)
                                        inventory1.BatchNo = inventory1.ProductSupplimentByProductSupplimentID.GrossWeight2.Value.ToString("f2");
                                    if (inventory1.ProductSupplimentByProductSupplimentID.GrossWeight3.HasValue)
                                        inventory1.BatchNo = inventory1.ProductSupplimentByProductSupplimentID.GrossWeight3.Value.ToString("f2");

                                    invList.Add(inventory1);
                                }
                            }
                        }
                    }
                }
            }

            

            rptSub.DataSource = invList;
            noofrec = orders.Count;
            rptSub.DataBind();

            ltlGndTot.Text = "Total Quantity: " + wht.ToString("f0") + " pcs (packed into " + invList.Count + " Packages) ";
            ltlAmt.Text = "USD: " + tot.ToString("f2") + " only";

            tot = 0;
            wht = 0;

            Hashtable ht = new Hashtable();

            foreach (Inventory inv in invList)
            {
                if (ht.ContainsKey(inv.ProductSupplimentID.ToString() + "_" + inv.LotNo))
                {
                    newinvList[Convert.ToInt32(ht[inv.ProductSupplimentID.ToString() + "_" + inv.LotNo])].UpdatedBy = newinvList[Convert.ToInt32(ht[inv.ProductSupplimentID.ToString() + "_" + inv.LotNo])].UpdatedBy.Value + inv.UpdatedBy.Value;
                }
                else
                {
                    newinvList.Add(inv);
                    ht.Add(inv.ProductSupplimentID.ToString() + "_" + inv.LotNo, newinvList.Count - 1);
                }
            }
            rptSumm.DataSource = newinvList;
            rptSumm.DataBind();

            hdnTopRows.Value = rptSub.Items.Count.ToString();
            hdnBtmRows.Value = rptSumm.Items.Count.ToString();

        }

        protected void btnBulk_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            try
            {
                ltlInv.Text = Globals.GetDate().ToString("ddMMyyyyHHmm");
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

                BindRpt(orders);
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
        decimal wht = 0;
        protected void rptSub_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Inventory inv = e.Item.DataItem as Inventory;
                if (inv.ProductSupplimentByProductSupplimentID.Price.HasValue)
                {
                    tot += inv.ProductSupplimentByProductSupplimentID.Price.Value * inv.UpdatedBy.Value;
                    ((Label)e.Item.FindControl("ltlTotal")).Text = String.Format("{0:f2}", inv.ProductSupplimentByProductSupplimentID.Price.Value * inv.UpdatedBy.Value);
                }

                wht += inv.UpdatedBy.Value;

                if (inv.BatchNo != "")
                {
                    
                    ((Literal)e.Item.FindControl("ltlTotalW")).Text = String.Format("{0:f2}", Convert.ToDecimal(inv.BatchNo) * inv.UpdatedBy.Value);
                }

            }

            if (e.Item.ItemType == ListItemType.Footer)
            {
                string temp = "<span id='sublistTotal'>{0}</span>";
                if (((Repeater)sender).ID == "rptSumm")
                    temp = "<span id='sumlistTotal'>{0}</span>";

                ((Label)e.Item.FindControl("ltlTotal")).Text = string.Format(temp, tot.ToString("f2"));
                    ((Literal)e.Item.FindControl("ltlTotalW")).Text = wht.ToString("f0");
            }
        }

}
}