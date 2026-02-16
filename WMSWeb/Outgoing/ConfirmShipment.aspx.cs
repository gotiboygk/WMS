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
    public partial class Admin_Outgoing_ConfirmShipment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);

            //Server.ScriptTimeout = 1000;
            btnConfirm.Visible = this.IsInRole(Modules.Confirm_Shipment, AccessLevel.WriteAccess);
            if (Page.IsPostBack)
                return;

            var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductDesc") select product;
            ddlProductSupplimentProductSupplimentIDList.DataSource = productname.AsDataView();
            ddlProductSupplimentProductSupplimentIDList.DataBind();
            ddlProductName1.DataSource = productname.AsDataView();
            ddlProductName1.DataBind();
            ddlProductCode.DataSource = products.AsDataView();
            ddlProductCode.DataBind();
            ddlProductCode1.DataSource = products.AsDataView();
            ddlProductCode1.DataBind();
        }

        protected void btnRefreshProd_Click(object sender, EventArgs e)
        {
            string selectprodid = "";
            DataSet products = base.GetSelectProduct(((DataSet)Session["dt"]), ddlProductCode, ref selectprodid);

            ddlProductSupplimentProductSupplimentIDList.DataSource = products;
            ddlProductSupplimentProductSupplimentIDList.DataBind();
            ddlProductSupplimentProductSupplimentIDList.SelectedValue = selectprodid;

            ddlProductCode.DataSource = products;
            ddlProductCode.DataBind();
            ddlProductCode.SelectedValue = selectprodid;
            ddlProductName1.DataSource = products;
            ddlProductName1.DataBind();
            ddlProductName1.SelectedValue = selectprodid;
            ddlProductCode1.DataSource = products;
            ddlProductCode1.DataBind();
            ddlProductCode1.SelectedValue = selectprodid;
        }

        private void showAll()
        {
            gvwOrderHeader.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, true);
            gvwOrderHeader.DataBind();
            lblTotalShipments.Text = "Total shipments: " + gvwOrderHeader.Rows.Count.ToString();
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

        protected void btnScanner_Click(object sender, EventArgs e)
        {
            //if (txtAirwayBill.Text != "" && txtLMID.Text != "")
            if (txtAirwayBill.Text != "")
            {
                bool isMatched = false;
                //bool isProdMatched = true;

                foreach (GridViewRow row in gvwOrderHeader.Rows)
                {
                    CheckBox chk = (CheckBox)row.FindControl("chkCheck");
                    Label lbl = (Label)row.FindControl("lblAWB");
                    //TextBox txt = (TextBox)row.FindControl("txtProdLMID");
                    lblMsg.Text = "";
                    if (!chk.Checked && lbl.Text.Equals(txtAirwayBill.Text))
                    {
                        isMatched = true;
                        chk.Checked = true;
                        row.ForeColor = System.Drawing.Color.Green;
                        /*
                        Inventory inventory = Inventory.GetInventoryByID(txtLMID.Text);
                        if (inventory != null)
                        {
                            int Qty = Convert.ToInt32(((Label)row.FindControl("lblQty")).Text);
                            Int64 ProductID = Convert.ToInt32(((HiddenField)row.FindControl("hdnProdID")).Value);

                            if (Convert.ToInt64(inventory.ProductSupplimentID) == ProductID)
                            {
                                if ((int)inventory.ReservedQuantity >= Qty)
                                {
                                    chk.Checked = true;
                                    row.ForeColor = System.Drawing.Color.Green;
                                    txt.Text = txtLMID.Text;
                                    row.ToolTip = "Matched";
                                    lblMsg.Text = "  Done.";
                                }
                                else
                                {
                                    row.ForeColor = System.Drawing.Color.Red;
                                    row.ToolTip = "Insufficient Inventory at specified location.";
                                    lblMsg.Text = "Insufficient Inventory at specified location.";
                                }
                            }
                            else
                            {
                                row.ForeColor = System.Drawing.Color.Red;
                                row.ToolTip = "Product Not Matched.";
                                lblMsg.Text = "Product Not Matched."; 

                            }
                        }
                        else
                        {
                            row.ForeColor = System.Drawing.Color.Red;
                            row.ToolTip = "Invalid LMID.";
                            lblMsg.Text = "Invalid LMID.";
                        }
                         break;
                        */

                    }
                    //else
                    //    if(!chk.Checked)
                    //        row.ForeColor = System.Drawing.Color.White;


                }
                if (!isMatched)
                    lblMsg.Text = " Not Matched";
            }
            txtAirwayBill.Text = "";
            //txtLMID.Text = "";

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh_scannerWatcher", "StartWatcher();", true);

        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isProcessed = false;
            bool IsDataValid = true;
            bool isSingleRecordUpdated = false;
            bool isAllTranSuccess = true;
            bool isBreakAll = false;

            if (gvwOrderHeader.Rows.Count > 0)
            {
                //WMSWebService ws = new WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                string ErrorMsg = "";

                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    CheckBox chk = (CheckBox)gvrow.FindControl("chkCheck");
                    Label lblAWB = (Label)gvrow.FindControl("lblAWB");
                    TextBox txtProdLMID = (TextBox)gvrow.FindControl("txtProdLMID");

                    if (chk.Checked && chk.Enabled)
                    {
                        if (!isProcessed)
                            isProcessed = true;

                        if (1 == 1)
                        {
                            ///// using (TransactionScope scope = new TransactionScope())
                            /////{
                            TransManager.BeginTransaction();
                            bool isValidTrans = false;

                            OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));
                            OrderLine.ListOrderLine orderslist = new OrderLine.ListOrderLine();
                            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                            ProductTransaction.ListProductTransaction transactionList = new ProductTransaction.ListProductTransaction();
                            bool isAllSuccess = true;

                            if (Convert.ToInt32(orderheader.SubOrderType) != Convert.ToInt32(SubOrderType.StockTransferOut))
                            {
                                DataSet ds = GetShipDataset();

                                foreach (OrderLine Temporderline in orderheader.OrderLinesByOrderHeaderID)
                                {
                                    OrderLine orderline = Temporderline;
                                    //orderline.Status = OrderlineStatus.Delivered.ToString();
                                    //orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                    //orderline.UpdatedDate = Globals.GetDate();

                                    DataRow dr = ds.Tables[0].NewRow();
                                    dr[0] = Convert.ToDecimal(orderline.ShipNo);
                                    dr[1] = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                                    dr[2] = lblAWB.Text.Trim();

                                    ds.Tables[0].Rows.Add(dr);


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
                                                        Inventory inventory = inventory1;
                                                        if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                                        {
                                                            inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                            inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                            inventoryList.Add(inventory);
                                                            transactionList.Add(new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_out), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                                                        }
                                                        //else
                                                        //{
                                                        //    isAllSuccess = false;
                                                        //    ErrorMsg = "Insufficient reserved quantity at location " + inventory.LocationByLocationID.DefaultLookUpText + ".";
                                                        //}
                                                    }
                                                    else
                                                    {
                                                        isAllSuccess = false;
                                                        ErrorMsg = "Reserved location not available.";
                                                    }
                                                }
                                                else
                                                {
                                                    isAllSuccess = false;
                                                    ErrorMsg = "Incorrect data collection at pick up.";
                                                }
                                            }
                                        }
                                        else
                                        {
                                            isAllSuccess = false;
                                            ErrorMsg = "Incorrect data collection at pick up.";
                                        }
                                    }
                                    else
                                    {
                                        isAllSuccess = false;
                                        ErrorMsg = "Stock pickup details not available";
                                    }

                                    if (!isAllSuccess)
                                    {
                                        if (isAllTranSuccess)
                                            isAllTranSuccess = false;
                                        gvrow.ForeColor = System.Drawing.Color.Red;
                                        gvrow.ToolTip = "Airway Bill No:" + orderheader.ForwardOrderRef + ": not Confirmed. (Insufficient Inventory : " + orderline.ProductSupplimentBySubProductSupplimentID.ProductName + ").  " + ErrorMsg;
                                    }
                                    else
                                    {
                                        orderslist.Add(orderline);
                                    }

                                }

                                if (isAllSuccess)
                                {
                                    DataSet dsResult = WMSWebService.wsShipOut(ConfigurationManager.AppSettings["ISMPass"].ToString(), orderheader.CourierID, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);

                                    if (dsResult.Tables.Count > 0)
                                    {
                                        if (dsResult.Tables[0].Columns.Count == 3)
                                        {
                                            WSTracking.InsertWSTracking(orderheader.OrderLinesByOrderHeaderID[0].OrderLineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), ShipOutErrMsg(dsResult.Tables[0].Rows[0][2].ToString()), "Confirm Shipment", Convert.ToInt32(User.Identity.Name), "");

                                            if (Convert.ToInt32(dsResult.Tables[0].Rows[0][2]) == 111)
                                                isValidTrans = true;
                                            else
                                            {
                                                ErrorMsg = ShipOutErrMsg(dsResult.Tables[0].Rows[0][2].ToString());
                                            }
                                        }
                                        else
                                            ErrorMsg = "Empty dataset return by webservice.";
                                    }
                                    else
                                    {
                                        ErrorMsg = "Empty dataset return by webservice.";
                                    }

                                }
                                else
                                {
                                    // PopupMsg(ErrorMsg);
                                    // return;
                                }

                            }


                            if ((byte)orderheader.Status == (int)OrderStatus.Delivered)
                            {
                                isValidTrans = false;
                                ErrorMsg = "Shipment already delived.";
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Airway Bill No:" + orderheader.ForwardOrderRef + ": not Confirmed." + ErrorMsg;
                                PopupMsg(gvrow.ToolTip);
                                return;
                            }
                            else if (Convert.ToInt32(orderheader.SubOrderType) == Convert.ToInt32(SubOrderType.StockTransferOut))
                            {
                                OrderLine.ListOrderLine stOrderlines = new OrderLine.ListOrderLine();
                                // WarehouseSuppliment wmswarehouse = WareHouse.GetWareHouseByID((int)orderheader.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseID);                        

                                foreach (OrderLine Temporderline in orderheader.OrderLinesByOrderHeaderID)
                                {
                                    // commented by raymond chiu on 2010-03-11 
                                    //int TransactionLogID = 0;
                                    //if (orderheader.WarehouseSupplimentByToWarehouseSupplimentID != null)
                                    //{
                                    //    if (!String.IsNullOrEmpty(Temporderline.Description))
                                    //    {
                                    //        DataSet ds;
                                    //        ds = ws.wsStockTransferUpdate(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(orderheader.WarehouseSupplimentByWarehouseSupplimentID.WarehouseID), Convert.ToInt32(orderheader.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseID),
                                    //            Temporderline.ProductSupplimentBySubProductSupplimentID.ProductID, Temporderline.ProductSupplimentBySubProductSupplimentID.ProductID, Convert.ToInt32(Temporderline.SubQuantity), Globals.LoggedinUserName());

                                    //        int errorcode = 0;

                                    //        if (ds.Tables.Count > 0)
                                    //        {
                                    //            if (ds.Tables[0].Rows.Count > 0)
                                    //            {
                                    //                TransactionLogID = Convert.ToInt32(ds.Tables[0].Rows[0][0]);

                                    //                if (TransactionLogID == 0)
                                    //                    errorcode = Convert.ToInt32(ds.Tables[0].Rows[0][1]);

                                    //                string emsg1 = "";
                                    //                TransactionLogStatus(Convert.ToInt32(ds.Tables[0].Rows[0][1]), out emsg1);
                                    //                if (emsg1 == "")
                                    //                    emsg1 = "Success";

                                    //                WSTracking.InsertWSTracking(Temporderline.OrderLineID, "LogID : " + ds.Tables[0].Rows[0][0].ToString(), Globals.GetDate(), emsg1, "Stock Transfer: forward", Convert.ToInt32(User.Identity.Name), ds.Tables[0].Rows[0][1].ToString());

                                    //            }
                                    //        }

                                    //        isValidTrans = TransactionLogID != 0;
                                    //        if (!isValidTrans)
                                    //        {
                                    //            string emsg = "";
                                    //            TransactionLogStatus(errorcode, out emsg);
                                    //            if (!String.IsNullOrEmpty(emsg))
                                    //            {
                                    //                //PopupMsg(emsg);
                                    //                ErrorMsg = emsg;
                                    //            }
                                    //            // return;
                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        isAllSuccess = false;
                                    //        ErrorMsg = "Stock pickup details not available";
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    isValidTrans = false;
                                    //    ErrorMsg = "Warehouse details not available.";
                                    //}

                                    if (isValidTrans)
                                    {
                                        stOrderlines.Add(new OrderLine(0, 0, Temporderline.SubProductSupplimentID, Temporderline.SubProductSupplimentID, Temporderline.SubQuantity, Temporderline.SubQuantity, null, Temporderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                                        null, null, OrderlineStatus.Pending.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, Convert.ToDecimal(Temporderline.ShipNo), null, null, null, null, null, null, null, null, null, null, null, null));

                                        OrderLine orderline = Temporderline.Clone();
                                        //orderline.Status = OrderlineStatus.Delivered.ToString();
                                        //orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                        //orderline.UpdatedDate = Globals.GetDate();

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
                                                                inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                                inventoryList.Add(inventory);
                                                                transactionList.Add(new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_out), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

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
                                            isAllSuccess = false;

                                        if (!isAllSuccess)
                                        {
                                            if (isAllTranSuccess)
                                                isAllTranSuccess = false;
                                            gvrow.ForeColor = System.Drawing.Color.Red;
                                            gvrow.ToolTip = "Airway Bill No:" + orderheader.ForwardOrderRef + ": not Confirmed. (Insufficient Inventory : " + orderline.ProductSupplimentBySubProductSupplimentID.ProductName + "). " + ErrorMsg;
                                            //PopupMsg(gvrow.ToolTip);
                                            //return;
                                            isValidTrans = false;
                                            ErrorMsg = "Stock pick up details not available.";
                                            //DataSet ds;
                                            //ds = ws.wsStockTransferUpdate(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(orderheader.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseID), Convert.ToInt32(orderheader.WarehouseSupplimentByWarehouseSupplimentID.WarehouseID),
                                            //    Temporderline.ProductSupplimentBySubProductSupplimentID.ProductID, Temporderline.ProductSupplimentBySubProductSupplimentID.ProductID, Convert.ToInt32(Temporderline.SubQuantity), Globals.LoggedinUserName());

                                            //if (ds.Tables.Count > 0)
                                            //{
                                            //    if (ds.Tables[0].Rows.Count > 0)
                                            //    {
                                            //        string emsg1 = "";
                                            //        TransactionLogStatus(Convert.ToInt32(ds.Tables[0].Rows[0][1]), out emsg1);
                                            //        if (emsg1 == "")
                                            //            emsg1 = "Success";

                                            //        WSTracking.InsertWSTracking(Temporderline.OrderLineID, "LogID : " + ds.Tables[0].Rows[0][0].ToString(), Globals.GetDate(), emsg1, "Stock Transfer: Reverse", Convert.ToInt32(User.Identity.Name), ds.Tables[0].Rows[0][1].ToString());
                                            //    }
                                            //}

                                        }
                                        else
                                        {
                                            orderslist.Add(orderline);
                                        }
                                    }
                                }

                                if (stOrderlines.Count > 0)
                                {
                                    if (orderheader.WarehouseSupplimentByToWarehouseSupplimentID != null)
                                    {

                                        OrderHeader order = new OrderHeader(0, "IN-" + Globals.GetDate().ToString("yyyyMMddHHmmss"), "IN" + Globals.GetDate().ToString("yyyyMMddHHmmss"), Globals.GetDate(), null, Convert.ToInt32(OrderType.PO),
                                                  null, null, null, null, null, false, orderheader.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseSupplID, orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Pending),
                                                  Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderheader.WarehouseSupplimentID, null, orderheader.CountryCode, null, Convert.ToInt32(SubOrderType.StockTransferIn), null, null, orderheader.PONo, orderheader.PODocType);

                                        order.OrderLines = stOrderlines;
                                        OrderHeader.InsertOrderHeader(order);

                                        #region Email alert

                                        if (!String.IsNullOrEmpty(orderheader.WarehouseSupplimentByToWarehouseSupplimentID.Email))
                                        {
                                            if (!String.IsNullOrEmpty(orderheader.WarehouseSupplimentByWarehouseSupplimentID.Email))
                                            {
                                                AlertType.ListAlertType alerts = AlertType.GetAlertTypes();
                                                if (alerts.Count > 0)
                                                {
                                                    MailMessage mail = new MailMessage(orderheader.WarehouseSupplimentByWarehouseSupplimentID.Email, orderheader.WarehouseSupplimentByToWarehouseSupplimentID.Email);

                                                    mail.Subject = "Stock Transfer_In from " + orderheader.WarehouseSupplimentByWarehouseSupplimentID.DefaultLookUpText;

                                                    StringBuilder mailbody = new StringBuilder();

                                                    if (!String.IsNullOrEmpty(alerts[0].Messege))
                                                        mailbody.Append(alerts[0].Messege);

                                                    mailbody.Append(@"<br><br>
                                                        <table cellpadding=2 cellspacing=2 width=100% border=1 style='border-collapse:collapse;'>
                                                            <tr style='font-weight:bold;'>
                                                                <td>
                                                                    Product
                                                                </td> 
                                                                 <td>
                                                                    Qty
                                                                </td><td>
                                                                    LogID
                                                                </td>
                                                            </tr>
                                                       ");
                                                    foreach (OrderLine orderline in stOrderlines)
                                                    {
                                                        mailbody.Append(@"<tr><td>");
                                                        mailbody.Append(orderline.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + orderline.ProductSupplimentBySubProductSupplimentID.ProductID + ")");
                                                        mailbody.Append(@"</td><td>");
                                                        mailbody.Append(orderline.SubQuantity.ToString());
                                                        mailbody.Append(@"</td><td>");
                                                        mailbody.Append(orderline.ShipNo.ToString());
                                                        mailbody.Append(@"</td></tr>");

                                                    }

                                                    mailbody.Append("</table>");

                                                    mail.IsBodyHtml = true;
                                                    mail.Body = mailbody.ToString();
                                                    SmtpClient smtp = new SmtpClient();

                                                    try
                                                    {
                                                        smtp.Send(mail);
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        PopupMsg(ex.Message);
                                                    }
                                                }

                                            }
                                        }

                                        #endregion
                                    }
                                }
                                else
                                {
                                    isValidTrans = false;
                                }
                            }

                            if (isValidTrans)
                            {
                                //foreach (Inventory inv in inventoryList)
                                //{
                                //    //Inventory.UpdateInventory(inv);
                                //    Inventory.UpdateInventory(inv.LMID, 0, -(int)inv.UpdatedBy, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                //}
                                //foreach (ProductTransaction trans in transactionList)
                                //{
                                //    ProductTransaction.InsertProductTransaction(trans.LMID, trans.Quantity, trans.TransactionDate,
                                //        trans.FromLocation, trans.ToLocation, trans.TransTypeID, trans.OrderHeaderID, trans.WarehouseSupplimentID,
                                //        trans.UpdatedBy, trans.UpdatedDate, null);
                                //}
                                //DataSet dsGIComplete = new DataSet();
                                //DataTable dtGIComplete = new DataTable();
                                //dtGIComplete.Columns.Add("OrderLineID", typeof(Int64));
                                //dtGIComplete.Columns.Add("AWBNo", typeof(string));
                                //dtGIComplete.Columns.Add("Remarks", typeof(string));
                                //foreach (OrderLine orderline in orderslist)
                                //{
                                //    //OrderLine.UpdateOrderLine(orderline);
                                //    bool res = OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Delivered.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                //    DataRow dr2 = dtGIComplete.NewRow();
                                //    dr2["OrderLineID"] = orderline.OrderLineID;
                                //    dr2["AWBNo"] = orderheader.ForwardOrderRef.Trim();
                                //    dr2["Remarks"] = "";
                                //    dtGIComplete.Rows.Add(dr2);
                                //    //OrderLine.UpdateSAP_GoodsIssue_NormalSO(orderheader.ForwardOrderRef, "", orderline.OrderLineID);
                                //    //(new SOMSWebService.Service()).wsProcessReturnStockFromCustomer(orderline.OrderHeaderID, orderline.OrderLineID, (long)Globals.LoggedinUserID());
                                //    if (!res)
                                //        OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Delivered.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                //}
                                //var starttimelog = DateTime.Now;
                                //dsGIComplete.Tables.Add(dtGIComplete);
                                //(new SOMSWebService.SOMSService()).wsCompleteGIAsync(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIComplete, Convert.ToInt64(Globals.LoggedinUserID()));
                                //                                wsConfirmShipment(int userID, Inventory[] inventoryList, ProductTransaction[] listProductTransaction, OrderLine[] listOrderLine, string orderHeader_forwardOrderRef)
                                //                                wsConfirmShipment(Int32 userID, QI.BLL.WMS.Inventory.ListInventory inventoryList,
                                //    ProductTransaction.ListProductTransaction listProductTransaction,
                                //    OrderLine.ListOrderLine listOrderLine,
                                //    string orderHeader_forwardOrderRef
                                //)

                                try
                                {
                                    QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                                    bool tmp_ConfirmShipment = WMSService.wsConfirmShipment(Convert.ToInt32(User.Identity.Name),
                                                                    inventoryList.ToArray(), transactionList.ToArray(), orderslist.ToArray(),
                                                                    orderheader.ForwardOrderRef.Trim()
                                                             );
                                    if (tmp_ConfirmShipment == false)
                                    {
                                        PopupMsg("Confirm fail.");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    PopupMsg(ex.Message);
                                    base.ExceptionError(ex);
                                }

                                //try
                                //{
                                //    DataSet QNDS = new DataSet();
                                //    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                                //    if (dsGIComplete.Tables[0].Rows.Count > 0)
                                //    {
                                //        QNDS = wsSoms.wsCompleteGI(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIComplete, Convert.ToInt64(Globals.LoggedinUserID()));
                                //        base.errorlogofSOMS(QNDS);
                                //    }
                                //}
                                //catch (Exception ex)
                                //{
                                //    PopupMsg(ex.Message);
                                //    base.ExceptionError(ex);
                                //}
                                //finally
                                //{
                                //    var endtimelog = DateTime.Now;
                                //    var ipAddress = Request.UserHostAddress;
                                //    var wsUtility = new wsLogin.wsUtility();

                                //    wsUtility.wsInsertAuditWebService("WMS wsCompleteGI", string.Format("user:{0},userip:{1},datasize:{2}", Globals.LoggedinUserID(),
                                //        Session["Session_IPAddress"], dsGIComplete.Tables[0].Rows.Count), string.Empty, starttimelog, endtimelog, wsLogin.WebServiceResultType.NoError);
                                //}

                                orderheader.ShipmentDate = Globals.GetDate();
                                orderheader.Status = Convert.ToByte(OrderStatus.Delivered);
                                orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                orderheader.UpatedDate = Globals.GetDate();

                                //  OrderHeader.UpdateOrderHeader(orderheader);
                                bool res1 = OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Globals.GetDate(), Convert.ToByte(OrderStatus.Delivered), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                                if (!res1)
                                    OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Globals.GetDate(), Convert.ToByte(OrderStatus.Delivered), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                                /////    scope.Complete();
                                TransManager.CommitTransaction();
                                chk.Enabled = false;
                                txtProdLMID.Enabled = false;
                                gvrow.ForeColor = System.Drawing.Color.Green;
                                gvrow.ToolTip = "Airway bill No:" + orderheader.ForwardOrderRef + " Confirmed";

                                if (!isSingleRecordUpdated)
                                    isSingleRecordUpdated = true;
                            }
                            else
                            {
                                TransManager.RoleBackTransaction();
                                if (isAllTranSuccess)
                                    isAllTranSuccess = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                if (ErrorMsg != "Shipment already delived.")
                                    gvrow.ToolTip = "Airway Bill No:" + orderheader.ForwardOrderRef + " not Confirmed. " + ErrorMsg;
                                else
                                    gvrow.ToolTip = "Shipment already delived.";

                                //PopupMsg(gvrow.ToolTip);
                                //return;
                                ErrorMsg = gvrow.ToolTip;
                                isBreakAll = true;
                                break;
                            }
                            ///// }
                        }
                        else
                        {
                            if (txtProdLMID.Enabled)
                            {
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Please enter LMID.";
                                if (IsDataValid)
                                    IsDataValid = false;
                            }
                        }

                    }
                }

                if (isBreakAll)
                    PopupMsg(ErrorMsg);
                else if (!isProcessed)
                    PopupMsg("Please select orders to Confirm.");
                else if (!IsDataValid)
                    PopupMsg("Please Enter Air Way Bill No.");
                else if (!isSingleRecordUpdated)
                    PopupMsg("Failed, Check the data and try again.");
                else if (isAllTranSuccess)
                {
                    gvwOrderHeader.DataBind();
                    PopupMsg("Shipment confirmation successfully completed.");
                }
            }
            else
            {
                this.PopupMsg("No Orders available.");
            }

            HideAndSeek();
        }

        private DataSet GetShipDataset()
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");
            dt.Columns.Add("ProdCode");
            dt.Columns.Add("AWB");
            ds.Tables.Add(dt);

            return ds;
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
                //if (lastSearch == "SearchByWMSSO")
                //    e.Row.Cells[11].Text = "To Warehouse";
                //else
                //    e.Row.Cells[11].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderLine orderline = e.Row.DataItem as OrderLine;
                if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                    e.Row.Cells[11].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;

                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                if (ckbCusKit != null)
                {
                    ckbCusKit.Checked = (orderline.IsCusKit.HasValue && orderline.IsCusKit.Value != 0);
                }
            }
        }

        #endregion


        #region Code for Multiple.. SO to update ShipPack Webservice and WMS
        /*
        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string ErrMsg = "";
            DataTable dt = new DataTable();
            dt.Columns.Add("OrderHeaderID");
            dt.Columns.Add("CourierID");

            if (gvwOrderHeader.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        DropDownList ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
                        if (ddlCourier.SelectedValue == "")
                        {
                            ErrMsg = "Assign a Courier Service Provider";
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            if (isValid)
                                isValid = false;

                            break;
                        }
                        else
                        {
                            DataRow row = dt.NewRow();
                            row[0] = gvwOrderHeader.DataKeys[gvrow.RowIndex].Value.ToString();
                            row[1] = ddlCourier.SelectedValue;
                            dt.Rows.Add(row);
                        }
                    }
                }

                if (!isValid)
                {
                    PopupMsg(ErrMsg);
                }
                else if (!is1Checked)
                {
                    PopupMsg("Please select Items to be picked.");
                }
                else if (isValid && is1Checked)
                {
                    if (dt.Rows.Count > 0)
                    {
                       ///// using (TransactionScope scope = new TransactionScope())
                        /////{
                        try
                        {
                            TransManager.BeginTransaction();
                            WMSWebService ws = new WMSWebService();
                            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                            Inventory.ListInventory InventoryComboList = new Inventory.ListInventory();
                            foreach (DataRow row in dt.Rows)
                            {
                                OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(row[0]));
                                orderheader.CourierID = row[1].ToString();
                                orderheader.Status = Convert.ToByte(OrderStatus.Packed);
                                orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                orderheader.UpatedDate = Globals.GetDate();

                                foreach (OrderLine orderline in orderheader.OrderLinesByOrderHeaderID)
                                {
                                    orderline.Status = OrderlineStatus.Packed.ToString();
                                    orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                    orderline.UpdatedDate = Globals.GetDate();

                                    Inventory inventory = Inventory.GetInventoryByID(orderline.LineInfo);
                                    inventory.ReservedQuantity -= orderline.SubQuantity;
                                    inventory.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                    inventory.Updatedate = Globals.GetDate();

                                    int ret = 0;// ws.wsShipPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(orderline.BatchNo), orderline.ProductSupplimentBySubProductSupplimentID.ProductID, orderheader.CourierID, Convert.ToInt32(warehouse.WarehouseID), User.Identity.Name);
                                    Inventory.UpdateInventory(inventory);
                                    ProductTransaction.InsertProductTransaction(inventory.LMID, orderline.SubQuantity, Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_out), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                                    string newLMID = Globals.GetUniqueKey();
                                    if (!Convert.ToBoolean(orderheader.IsBOM))
                                    {
                                        Inventory.InsertInventory(newLMID, orderline.SubProductSupplimentID, orderline.SubQuantity, 0, orderline.SUOM, null, null, inventory.StockTypeID, inventory.SubStockTypeID, Globals.GetDate(), InventoryStatus.ReadyToShip.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), orderline.LotNo);
                                        orderline.LineInfo = newLMID;
                                        ProductTransaction.InsertProductTransaction(newLMID, orderline.SubQuantity, Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Stock_In), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                    }

                                    OrderLine.UpdateOrderLine(orderline);

                                }

                                if (Convert.ToBoolean(orderheader.IsBOM))
                                {
                                    string newLMID = Globals.GetUniqueKey();
                                    ProductSuppliment Comboproduct = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderheader.OrderLines[0].ProductSupplimentID));
                                    if (Comboproduct != null)
                                    {
                                        Inventory.InsertInventory(newLMID, Comboproduct.ProductSupplimentID, 1, 0, Comboproduct.StorageUOM, null, null, null, null, Globals.GetDate(), InventoryStatus.ReadyToShip.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, Convert.ToInt64(Session["AuditID"]), null);
                                        ProductTransaction.InsertProductTransaction(newLMID, 1, Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Stock_In), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                    }
                                    orderheader.CustomerReference = newLMID;
                                }

                                OrderHeader.UpdateOrderHeader(orderheader);
                            }

                            TransManager.CommitTransaction();
                        }
                        catch
                        {
                            TransManager.RoleBackTransaction();
                        }
                            /////scope.Complete();
                       ///// }

                        gvwOrderHeader.DataBind();
                        PopupMsg("Goods packed successfully.");
                    }

                }

            }



        }
        */
        #endregion


        private bool TransactionLogStatus(int Logid, out string errmsg)
        {
            errmsg = "";
            bool result = false;
            if (Logid == 1 || (Logid >= 100 && Logid <= 106))
            {
                result = false;

                if (Logid == 1)
                    errmsg = "Fail, error occurred";

                if (Logid == 100)
                    errmsg = "Invalid Password";

                if (Logid == 101)
                    errmsg = "Invalid FromWarehouseID";

                if (Logid == 102)
                    errmsg = "Invalid ToWarehouseID";

                if (Logid == 103)
                    errmsg = "Invalid FromProdCode";

                if (Logid == 104)
                    errmsg = "Invalid ToProdCode";

                if (Logid == 105)
                    errmsg = "Invalid Quantity";

                if (Logid == 106)
                    errmsg = "Not enough stock for transfer";
            }
            else
                result = true;

            return result;
        }

        private enum StockTransferStatus
        {
            Fail = 1,
            Invalid_Password = 100,
            Invalid_FromWarehouseID = 101,
            Invalid_ToWarehouseID = 102,
            Invalid_FromProdCode = 103,
            Invalid_ToProdCode = 104,
            Invali_Quantity = 105,
            Not_Enough_stock_for_transfer = 106
        }


        private string ShipOutErrMsg(string errcode)
        {
            string err = "";

            if (errcode == "100")
                err = "Webservice Error: Invalid Password";
            if (errcode == "101")
                err = "Webservice Error: Invalid ShipNo";
            if (errcode == "102")
                err = "Webservice Error: Different Product Code";
            if (errcode == "103")
                err = "Webservice Error: Invalid status";
            if (errcode == "104")
                err = "Webservice Error: Different courier";
            if (errcode == "105")
                err = "Webservice Error: Different warehouse";
            if (errcode == "106")
                err = "Webservice Error: Invalid TCType.";

            if (errcode == "107")
                err = "Webservice Error: Invalid ShipOutDetail.";
            if (errcode == "108")
                err = "Webservice Error: Duplicate ShipNo.";
            if (errcode == "109")
                err = "Webservice Error: Not enough stock.";

            if (errcode == "110")
                err = "Webservice Error: Error occured.";

            if (errcode == "111")
                err = "Success";

            return err;
        }

        #region Search Area

        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
        }


        bool isSearchByShip = true;
        protected void btnBultSearch_Click(object sender, EventArgs e)
        {
            if (((Button)sender).ID == "btnSearchByShip")
            {
                lastSearch = "SearchByShip";
                isSearchByShip = true;
            }
            else
            {
                lastSearch = "SearchByProd";
                isSearchByShip = false;
            }
            GetDataFromWebservice(true);
            lblTotalShipments.Text = "Total shipments: " + gvwOrderHeader.Rows.Count.ToString();
        }

        private void GetDataFromWebservice(bool isBulkSearch)
        {

            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;

            if (lastSearch.Equals("SearchByWMSSO"))
                call2Ws = false;

            if (lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (call2Ws)
            {

                #region Normal search

                int YearFrom = 0;
                if (txtYearFrom.Text != "")
                    YearFrom = Convert.ToInt32(txtYearFrom.Text);

                int YearTo = 0;
                if (txtYearTo.Text != "")
                    YearTo = Convert.ToInt32(txtYearTo.Text);
                int WeekFrom = 0;
                if (txtWeekFrom.Text != "")
                    WeekFrom = Convert.ToInt32(txtWeekFrom.Text);
                int weekTo = 0;
                if (txtToWeek.Text != "")
                    weekTo = Convert.ToInt32(txtToWeek.Text);

                decimal shipno = 0;
                if (txtShipNo.Text != "")
                {
                    shipno = Convert.ToDecimal(txtShipNo.Text);
                }

                #endregion

                #region Bulk Search

                int SearchType = 1;
                StringBuilder Searchlist = new StringBuilder();

                if (isSearchByShip)
                {
                    SearchType = 1;
                    foreach (ListItem lt in lstSearchValues.Items)
                    {
                        Searchlist.Append(lt.Value + ",");
                    }
                }
                else
                {
                    SearchType = 2;
                    foreach (ListItem lt in lstProducts.Items)
                    {
                        Searchlist.Append(lt.Value + ",");
                    }
                }

                if (isBulkSearch)
                {
                    if (Searchlist.Length <= 0)
                    {
                        if (SearchType == 1)
                            lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                        else
                            lblMsg.Text = "Please add list of Products  to search list  before you search.";

                        return;
                    }
                }

                #endregion

                // Get Data from WMS
                SubOrderType subOrderType = SubOrderType.SO;
                if (ddlPOType.SelectedValue == "1")
                    subOrderType = SubOrderType.SO;
                else if (ddlPOType.SelectedValue == "2")
                    subOrderType = SubOrderType.ReShipment;
                else if (ddlPOType.SelectedValue == "3")
                    subOrderType = SubOrderType.StockTransferOut;

                OrderLine.ListOrderLine result = new OrderLine.ListOrderLine();

                if (isBulkSearch)
                {
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1R4), Convert.ToInt32(SubOrderType.Y1R4), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
                    gvwOrderHeader.DataSource = result;
                    gvwOrderHeader.DataBind();
                }
                else
                {
                    Int64? ProductID = null;

                    if (GetProductCodeSelectedValue() != "")
                        ProductID = Convert.ToInt64(GetProductCodeSelectedValue());

                    //if (ddlProductCode.SelectedValue != "")
                    //    ProductID = Convert.ToInt64(ddlProductCode.SelectedValue);

                    DateTime? orderdate = null;
                    int? userid = null;

                    //if (ddlUserUserIDList.SelectedValue != "")
                    //    userid = Convert.ToInt32(ddlUserUserIDList.SelectedValue);

                    if (txtOrderDate.Text != "")
                        orderdate = Convert.ToDateTime(txtOrderDate.Text);

                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1R4), Convert.ToInt32(SubOrderType.Y1R4), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
                    gvwOrderHeader.DataSource = result;
                    gvwOrderHeader.DataBind();
                }
            }
            else
            {
                Int64? ProductID = null;
                if (lastSearch != "SearchByReship")
                    gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue);
                else
                    gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue);

                gvwOrderHeader.DataBind();
            }
            lblTotalShipments.Text = "Total shipments: " + gvwOrderHeader.Rows.Count.ToString();
        }

        protected void btnAddSearch_Click(object sender, EventArgs e)
        {
            if (((Button)sender).ID == "btnAddSearchByShip")
            {
                if (txtSearchValue.Text != "")
                {
                    if (lstSearchValues.Items.FindByText(txtSearchValue.Text) == null)
                        lstSearchValues.Items.Add(new ListItem(txtSearchValue.Text));
                }

                if (lstSearchValues.Items.Count > 0)
                {
                    lstSearchValues.Visible = true;
                    btnRemoveSearchByShip.Visible = true;
                    btnSearchByShip.Visible = true;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(GetProductCode1SelectedValue()))
                {
                    var productSupplimentID = Convert.ToInt64(GetProductCode1SelectedValue());
                    var productSuppliment = ProductSuppliment.GetProductSupplimentByID(productSupplimentID);

                    if (lstProducts.Items.FindByText(productSuppliment.DefaultLookUpText.ToString()) == null)
                        lstProducts.Items.Add(new ListItem(productSuppliment.DefaultLookUpText.ToString(), productSuppliment.ProductSupplimentID.ToString()));
                }

                if (lstProducts.Items.Count > 0)
                {
                    lstProducts.Visible = true;
                    btnRemoveSearchByProd.Visible = true;
                    btnSearchByProd.Visible = true;
                }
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

        protected void btnBultSearchRomove_Click(object sender, EventArgs e)
        {
            if (lstSearchValues.Items.Count > 0)
            {
                if (lstSearchValues.SelectedIndex > -1)
                    lstSearchValues.Items.RemoveAt(lstSearchValues.SelectedIndex);
            }

            if (lstSearchValues.Items.Count == 0)
            {
                lstSearchValues.Visible = false;
                btnRemoveSearchByShip.Visible = false;
                btnSearchByShip.Visible = false;
            }


            if (lstProducts.Items.Count > 0)
            {
                if (lstProducts.SelectedIndex > -1)
                    lstProducts.Items.RemoveAt(lstProducts.SelectedIndex);
            }

            if (lstProducts.Items.Count == 0)
            {
                lstProducts.Visible = false;
                btnRemoveSearchByProd.Visible = false;
                btnSearchByProd.Visible = false;
            }
        }


        #endregion

        private void HideAndSeek()
        {
            if (ViewState["LastSearchBy"] != null)
            {
                if (ViewState["LastSearchBy"].ToString() == "SearchByWMSSO")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""3"");',1000);", true);
                }
                else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""2"")',1000);", true);
                }
            }
            else
            {
                showAll();
            }
        }

        #region ShipNo Download and upload area
        protected void btnDownloadShip_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=ShipSearchTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipSearchTemplate.xls"));
            Response.End();
        }

        protected void btnUpdateShipNo_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            try
            {
                bool istrue = false;
                ExcelDataReader excelReader = new ExcelDataReader(fuShipNoUpload.FileContent, true);
                fuShipNoUpload.FileContent.Close();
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
                                    lstSearchValues.Items.Add(new ListItem(row[0].ToString()));
                                }
                            }
                        }
                    }
                }

                if (lstSearchValues.Items.Count > 0)
                {
                    lstSearchValues.Visible = true;
                    btnRemoveSearchByShip.Visible = true;
                    btnSearchByShip.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrMsg = ex.Message;
                this.PopupMsg(ErrMsg);
            }
        }

        #endregion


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
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[14].Text + "</td>");
                    excelbld.Append("</tr>");
                }
                foreach (GridViewRow row in gvwOrderHeader.Rows)
                {
                    excelbld.Append("<tr>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[3].Controls[0]).Text + "</td>");
                    //excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[4].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((Label)row.Cells[4].Controls[1]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[5].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[6].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[7].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[8].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[9].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[10].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((Label)row.Cells[11].Controls[1]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[12].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[13].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[14].Controls[0]).Text + "</td>");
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

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            int k = 0;
            try
            {
                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count > 1)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (dr[0] != DBNull.Value && dr[1] != DBNull.Value)
                            {
                                if (Globals.IsNumeric(dr[0]) && !String.IsNullOrEmpty(dr[1].ToString()))
                                {
                                    foreach (GridViewRow row in gvwOrderHeader.Rows)
                                    {
                                        if (((Label)row.FindControl("lblShipNo")).Text != dr[0].ToString() && ((Label)row.FindControl("lblAWB")).Text != dr[1].ToString())
                                        {
                                            ((CheckBox)row.FindControl("chkCheck")).Checked = true;
                                            k += 1;
                                        }
                                    }
                                }
                                else
                                {
                                    ErrMsg = "Invalid data.";
                                }
                            }
                        }
                    }
                    else
                        ErrMsg = "Uploaded file is not in a specified format, please download the excel template, fill in the details and upload.";
                }
                else
                    ErrMsg = "Please enter the details, before you upload.";
            }
            catch (Exception ex)
            {
                // ErrMsg = "Incorrect format. Please check and upload again.";
                ErrMsg = ex.Message;
            }

            if (ErrMsg != "")
                PopupMsg(ErrMsg);

            if (k > 0)
                PopupMsg(k.ToString() + " record(s) matched.");

        }



        #region Unpack shipments

        protected void btnUnpack_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string ErrMsg = "";
            bool breakall = false;

            if (gvwOrderHeader.Rows.Count > 0)
            {
                ///WMSWebService ws = new WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                if (warehouse != null)
                {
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
                                if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType != Convert.ToInt32(SubOrderType.StockTransferOut))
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
                                                        Inventory inventory = inventory1.Clone();
                                                        if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                                        {
                                                            inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                            inventory.Quantity = (int)inventory.Quantity + Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                            inventoryList.Add(inventory);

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
                                        isAllSuccess = false;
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
                                        Inventory.UpdateInventory(inv);
                                    }
                                    OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                                    //gvrow.Enabled = false;
                                    ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                    gvrow.ToolTip = "Shipment Unpacked.";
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

        #region Business Logic Handler

        private string GetPOTypeSelectedValue()
        {
            string item = Request[ddlPOType.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetProductCodeSelectedValue()
        {
            string item = Request[ddlProductCode.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetProductCode1SelectedValue()
        {
            string item = Request[ddlProductCode1.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetddlProductName1SelectedValue()
        {
            string item = Request[ddlProductName1.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetProductSupplimentProductSupplimentIDListSelectedValue()
        {
            string item = Request[ddlProductSupplimentProductSupplimentIDList.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetCountryCountryCodeListSelectedValue()
        {
            string item = Request[ddlValidCountryCountryCodeList.UniqueID];
            return item == null ? "0" : item;
        }

        #endregion
    }
}
