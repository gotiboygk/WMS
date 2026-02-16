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
using System.IO;
using System.Linq;
using System.Web;
using System.Data;
using System.Text;
using System.Net.Mail;
using System.Web.UI;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

using QI.WS;
using QI.BLL.WMS;

using Excel;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_RevertShipment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Server.ScriptTimeout = 1000;
            btnUnpack.Visible = this.IsInRole(Modules.RevertShipment, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
                //var products = ProductSuppliment.GetProductSupplimentFilteredList();
                //ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                //ddlProductCode.DataSource = products;
                //ddlProductCode.DataBind();
                //ddlProductSupplimentProductSupplimentIDList.DataBind(); 
            }


            //var items = Session["WMS_ProductXML"] as List<ProductXML>;

            //if (items == null)
            //{
            //    using (var sr = new StreamReader(Server.MapPath(ConfigurationManager.AppSettings["XMLFolder"] + @"WMS_ProductSuppliments.xml")))
            //    {
            //        var deserializer = new XmlSerializer(typeof(List<ProductXML>));
            //        items = (List<ProductXML>)deserializer.Deserialize(sr);
            //    }
            //}

            //ddlProductCode.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode.DataBind();

            //ddlProductSupplimentProductSupplimentIDList.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProductSupplimentProductSupplimentIDList.DataBind();

            var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductDesc") select product;
            ddlProductSupplimentProductSupplimentIDList.DataSource = productname.AsDataView();
            ddlProductSupplimentProductSupplimentIDList.DataBind();
            ddlProductCode.DataSource = products.AsDataView();
            ddlProductCode.DataBind();

            base.Page_Load(sender, e);
        }

        private void showAll()
        {
            OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, null));
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null));
            gvwOrderHeader.DataSource = orders;
            gvwOrderHeader.DataBind();
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            showAll();
        }

        public string ViewShip(string OrderheaderID)
        {
            return String.Format(@"return ViewShip('{0}');", OrderheaderID.ToString());
        }

        public string GetSummary(object orderslines)
        {
            StringBuilder str = new StringBuilder();

            if (orderslines != null)
            {
                OrderLine.ListOrderLine orders = (OrderLine.ListOrderLine)orderslines;
                foreach (OrderLine order in orders)
                {
                    str.Append("&nbsp;&nbsp;" + order.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + order.ProductSupplimentBySubProductSupplimentID.ProductID + ")<br>");

                }
            }
            return str.ToString();
        }


        #region Grid events

        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[11].Text = "To Warehouse";
                else
                    e.Row.Cells[11].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderLine orderline = e.Row.DataItem as OrderLine;
                if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                    e.Row.Cells[11].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;

            }
        }

        #endregion


        #region Search Area

        string lastSearch = "";

        private void GetDataFromWebservice(bool isBulkSearch)
        {

            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;

            if (lastSearch.Equals("SearchByWMSSO"))
                call2Ws = false;

            if (lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (!call2Ws)
            {
                OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

                Int64? ProductID = null;
                //if (ddlProductSupplimentProductSupplimentIDList.SelectedValue != "")
                //    ProductID = Convert.ToInt64(ddlProductSupplimentProductSupplimentIDList.SelectedValue);
                if(!string.IsNullOrEmpty(Request[ddlProductSupplimentProductSupplimentIDList.UniqueID]))
                    ProductID = Convert.ToInt64(Request[ddlProductSupplimentProductSupplimentIDList.UniqueID]);

                if (lastSearch != "SearchByReship")
                {
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Picking, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                }
                else
                {
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Picking, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                }

                gvwOrderHeader.DataSource = orderlines;
                gvwOrderHeader.DataBind();
            }
        }


        protected void btnSearchTransfer_Click(object sender, EventArgs e)
        {
            if (ddlPOType.SelectedValue == "3")
                lastSearch = "SearchByWMSSO";
            else if (ddlPOType.SelectedValue == "2")
                lastSearch = "SearchByReship";
            GetDataFromWebservice(false);
        }



        #endregion

        private void HideAndSeek()
        {
            //if (ViewState["LastSearchBy"] != null)
            //{
            //    if (ViewState["LastSearchBy"].ToString() == "SearchByWMSSO")
            //    {
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""3"");',1000);", true);
            //    }
            //    else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
            //    {
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""2"")',1000);", true);
            //    }
            //}
            //else
            //{
            //    showAll();
            //}
        }


        #region Export to excel

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {
                StringBuilder excelbld = new StringBuilder();
                excelbld.Append("<table>");
                if (gvwOrderHeader.HeaderRow != null)
                {
                    excelbld.Append("<tr>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[2].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[3].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[4].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[5].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[6].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[7].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[8].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[9].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[10].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[11].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[12].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[13].Text + "</td>");
                    excelbld.Append("</tr>");
                }
                foreach (GridViewRow row in gvwOrderHeader.Rows)
                {
                    excelbld.Append("<tr>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[2].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[3].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[4].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[5].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[6].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[7].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[7].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[9].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((Label)row.Cells[10].Controls[1]).Text + "</td>");
                    excelbld.Append("<td>" + row.Cells[11].Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[12].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[13].Controls[0]).Text + "</td>");
                    excelbld.Append("</tr>");
                }
                excelbld.Append("</table>");

                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.ClearHeaders();
                HttpContext.Current.Response.ClearContent();
                HttpContext.Current.Response.AddHeader(
                    "content-disposition", "attachment; filename=ShipmentsList.xls");
                HttpContext.Current.Response.ContentType = "application/ms-excel";
                HttpContext.Current.Response.Write(excelbld.ToString());
                HttpContext.Current.Response.End();
            }
        }

        #endregion


        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=AWBTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/AWBTemplate.xls"));
            Response.End();
        }





        #region Unpack shipments

        protected void btnUnpack_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string ErrMsg = "";
            bool breakall = false;

            ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();
            DataSet dsGIReverse = new DataSet();
            DataTable dtGIReverse = new DataTable();
            dtGIReverse.Columns.Add("OrderLineID", typeof(Int64));

            if (gvwOrderHeader.Rows.Count > 0)
            {
                Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    bool isValidTrans = false;
                    inventoryList.Clear();


                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        bool isAllSuccess = true;
                        OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnOrderlineID")).Value));
                        if (orderline != null)
                        {
                            if (orderline.Status == OrderlineStatus.Reverted.ToString())
                            {
                                ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "ShipNo #" + orderline.ShipNo.ToString() + " already Reverted.";
                                ErrMsg = "ShipNo #" + orderline.ShipNo.ToString() + " already Reverted.";
                                PopupMsg(ErrMsg);
                                return;
                            }

                            if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == Convert.ToInt32(SubOrderType.StockTransferOut))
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
                                                Inventory inventory = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                                                if (inventory != null)
                                                {
                                                    if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                                    {
                                                        inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                        inventory.Quantity = (int)inventory.Quantity + Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                        inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                        inventoryList.Add(inventory);
                                                        ProductTrans.Add(new ProductTransaction(0, LMID_AND_Qty.GetValue(0).ToString(), Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.RevertShipment), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                                                    }
                                                    else
                                                        isAllSuccess = false;
                                                }
                                                else
                                                    isAllSuccess = false;
                                            }
                                            else
                                                isAllSuccess = false;
                                        }
                                    }
                                    else
                                        isAllSuccess = false;
                                }
                                else
                                    isAllSuccess = true; // Unpicked Shipments
                            }
                            else
                                isAllSuccess = false;
                        }
                        else
                            isAllSuccess = false;


                        if (isAllSuccess)
                        {
                            if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType != Convert.ToInt32(SubOrderType.StockTransferOut))
                            {
                                //WMSWebService ws = new WMSWebService();
                                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);


                                DataSet ds = new DataSet();
                                DataTable dt = new DataTable();
                                dt.Columns.Add("ShipNo");
                                dt.Columns.Add("ProdCode");
                                dt.Columns.Add("Remark");
                                DataRow dr = dt.NewRow();
                                dr[0] = orderline.ShipNo;
                                dr[1] = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                                dr[2] = "";

                                dt.Rows.Add(dr);
                                ds.Tables.Add(dt);

                                DataSet dsResult = WMSWebService.wsShipUnPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);

                                if (dsResult.Tables.Count > 0)
                                {
                                    if (dsResult.Tables[0].Columns.Count == 3)
                                    {
                                        if (Convert.ToInt32(dsResult.Tables[0].Rows[0][2]) == 111)
                                            isValidTrans = true;
                                        else
                                        {
                                            ErrMsg = "Webservice : " + WsUnpackErrMsg(dsResult.Tables[0].Rows[0][2].ToString());
                                        }

                                    }
                                    else
                                        ErrMsg = "Invalid dataset returned by webservice.";
                                }
                                else
                                    ErrMsg = "Invalid dataset returned by webservice.";
                            }
                            else
                            {
                                isValidTrans = true;
                            }

                            if (isValidTrans)
                            {
                                foreach (Inventory inv in inventoryList)
                                {
                                    //if (chkPutaway.Checked)
                                    //{
                                    Inventory.InsertInventory(Globals.GetUniqueKey(), inv.ProductSupplimentID, inv.UpdatedBy.Value, 0, inv.UOM, inv.BatchNo, inv.LocationID, inv.StockTypeID, inv.SubStockTypeID, inv.PutawayDate, InventoryStatus.Reverted_StockTransfer.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), inv.OrderLineID, null, inv.LotNo, inv.ExpiryDate);
                                    Inventory.UpdateInventory(inv.LMID, 0, -inv.UpdatedBy.Value, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                    //}
                                    //else
                                    //{
                                    //    Inventory.UpdateInventory(inv.LMID, -(inv.UpdatedBy), (inv.UpdatedBy), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                    //}
                                }

                                foreach (ProductTransaction trans in ProductTrans)
                                {
                                    ProductTransaction.InsertProductTransaction(trans);
                                }

                                //OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                                //gvrow.Enabled = false;
                                OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Reverted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(QI.OrderStatus.Cancelled), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                DataRow dr = dtGIReverse.NewRow();
                                dr["OrderLineID"] = orderline.OrderLineID;
                                dtGIReverse.Rows.Add(dr);
                                //(new SOMSWebService.Service()).wsProcessReverseGoodIssue(orderline.OrderHeaderID, orderline.OrderLineID, (long)Globals.LoggedinUserID());
                                //OrderLine.InsertSAP_ReverseGoodsIssue(long.Parse(orderline.OrderHeaderID.ToString()), long.Parse(orderline.OrderLineID.ToString()));

                                ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                gvrow.ToolTip = "Stock Transfer reverted successfully.";
                                gvrow.ForeColor = System.Drawing.Color.Green;
                            }
                            else
                            {
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = ErrMsg;

                                breakall = true;
                                break;
                            }
                        }
                        else
                        {
                            ErrMsg = "Invalid shipment details.";
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = ErrMsg;

                            breakall = true;
                            break;
                        }

                    }
                }

                dsGIReverse.Tables.Add(dtGIReverse);

                if (breakall)
                {
                    PopupMsg(ErrMsg);
                }
                else if (!is1Checked)
                {
                    PopupMsg("Please select items to be packed.");
                }
                else
                {
                    PopupMsg("Shipment(s) unpacked successfully.");
                }
            }


            HideAndSeek();
        }


        private string WsUnpackErrMsg(string errcode)
        {
            string res = "";

            if (errcode == "100")
                res = "Invalid Password";
            if (errcode == "101")
                res = "Invalid ShipNo";
            if (errcode == "102")
                res = "Different Product Code";
            if (errcode == "103")
                res = "Invalid status";
            if (errcode == "104")
                res = "Different warehouse";
            if (errcode == "105")
                res = "Invalid ShipOutDetail (empty or >100)";
            if (errcode == "106")
                res = "Duplicate ShipNo";
            if (errcode == "110")
                res = "Webservice Error";

            return res;
        }


        #endregion
    }
}