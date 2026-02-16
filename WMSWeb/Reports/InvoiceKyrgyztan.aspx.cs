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
    public partial class Outgoing_Invoice_Kyrgyztan : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        public string GetAddress(object addres)
        {
            string add = string.Empty;
            if (addres != null)
                add = addres.ToString().Replace("&lt;br&gt;", Environment.NewLine);
            return add;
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
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, Convert.ToDecimal(txtSearch.Text), "", OrderlineStatus.Delivered, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, Convert.ToDecimal(txtSearch.Text), "", OrderlineStatus.Packed, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));
                }
                else if (txtSearch.Text != "")
                {
                    OrderLine ord = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtSearch.Text), null, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID) ;
                    if (ord != null)
                        orders.Add(ord);
                    
                }
                else if (txtBatch.Text != "")
                {
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Delivered, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, null, "", txtBatch.Text, null, null));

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

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            if (!Page.IsPostBack)
            {
                if (Request["vikatakavi"] != null)
                {
                    try
                    {
                        DataSet ds = QI.BLL.Inventory.Product.GetShipmentInfo(Request["vikatakavi"].ToString());
                        if (ds.Tables.Count > 0)
                            gvwResult.DataSource = ds.Tables[0];
                        gvwResult.DataBind();
                    }
                    catch { }
                }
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
                 if (order.ProductSupplimentBySubProductSupplimentID != null)
                 {
                     decimal weight = 0;

                     if (order.ProductSupplimentBySubProductSupplimentID.GrossWeight.HasValue)
                         weight = order.ProductSupplimentBySubProductSupplimentID.GrossWeight.Value;
                     if (order.ProductSupplimentBySubProductSupplimentID.GrossWeight1.HasValue)
                         weight = order.ProductSupplimentBySubProductSupplimentID.GrossWeight1.Value;
                     if (order.ProductSupplimentBySubProductSupplimentID.GrossWeight2.HasValue)
                         weight = order.ProductSupplimentBySubProductSupplimentID.GrossWeight2.Value;
                     if (order.ProductSupplimentBySubProductSupplimentID.GrossWeight3.HasValue)
                         weight = order.ProductSupplimentBySubProductSupplimentID.GrossWeight3.Value;

                     ((Literal)e.Item.FindControl("ltlWeight")).Text = String.Format("{0:f2}", weight * order.SubQuantity.Value);

                 }
            }
        }

}
}