//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     31-May-2011   Kerry               Stock Transfer \ STConfirmShipment \ Confirm     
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
using QI.BLL.Inventory;
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Excel;
using System.Net.Mail;
using System.Threading;
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_ConfirmShipment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Server.ScriptTimeout = 1000;
            btnConfirm.Visible = this.IsInRole(Modules.ST_Confirm_Shipment, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
                ddlProductSupplimentProductSupplimentIDList.DataBind();
            }
            base.Page_Load(sender, e);
        }

        private void showAll()
        {
            //gvwOrderHeader.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0,0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, true);
            //gvwOrderHeader.DataBind();

            var parameter = new SearchParameters();
            var OrderTypes = new List<int>();
            var SubOrderTypes = new List<int>();

            ViewState["LastSearchBy"] = lastSearch;

            //Int64? ProductID = null;

            //if (ddlProductSupplimentProductSupplimentIDList.SelectedValue != "")
            //    ProductID = Convert.ToInt64(ddlProductSupplimentProductSupplimentIDList.SelectedValue);

            parameter.productID = null;
            parameter.validCountryCode = null;
            parameter.yearTo = 0;
            parameter.yearFrom = 0;
            parameter.weekFrom = 0;
            parameter.weekTo = 0;
            parameter.currentWarehouseID = this.CurrentWarehouseID;
            parameter.courier = null;            
            parameter.onlyPickShipment = true;            
            parameter.shipNo = 0;
            parameter.IRID = null;

            OrderTypes.Add(Convert.ToInt32(OrderType.SO));
            SubOrderTypes.Add(Convert.ToInt32(SubOrderType.StockTransferOut));

            var result = WMSServiceProxy.GetDataFromWebServiceSTConfirmShipment(lastSearch, false, parameter, Convert.ToByte(QI.OrderStatus.Ready_to_ship), OrderlineStatus.Packed, OrderTypes.ToArray(), SubOrderTypes.ToArray());

            Session["STPacking_List"] = result;
            gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STPackingSize"].ToString());

            gvwOrderHeader.DataSource = result;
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
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     31-May-2011   Kerry               Stock Transfer \ STConfirmShipment \ Confirm  
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isProcessed = false;

            try
            {
                if (gvwOrderHeader.Rows.Count > 0)
                {
                    STConfirmShipmentParameter STParameter = new STConfirmShipmentParameter();
                    List<STConfirmShipmentRowInfo> STRowInfoList = new List<STConfirmShipmentRowInfo>();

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

                            STConfirmShipmentRowInfo STRowInfo = new STConfirmShipmentRowInfo();
                            STRowInfo.AWB = lblAWB.Text;
                            STRowInfo.OrderHeaderid = Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value);
                            STRowInfo.RowIndex = gvrow.RowIndex;
                            STRowInfoList.Add(STRowInfo);
                            #region Not needed
                            //?
                            //if (1 == 1)
                            //{
                            //TransManager.BeginTransaction();
                            //bool isValidTrans = false;

                            //OrderHeaderID* Long
                            //OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));

                            //OrderLine.ListOrderLine orderslist = new OrderLine.ListOrderLine();
                            //Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                            //ProductTransaction.ListProductTransaction transactionList = new ProductTransaction.ListProductTransaction();
                            //bool isAllSuccess = true;

                            //if (Convert.ToInt32(orderheader.SubOrderType) != Convert.ToInt32(SubOrderType.StockTransferOut))
                            //{
                            //    //Different form WebService,Redefine*
                            //    DataSet ds = GetShipDataset();

                            //    foreach (OrderLine Temporderline in orderheader.OrderLinesByOrderHeaderID)
                            //    {
                            //        OrderLine orderline = Temporderline;                                    

                            //        DataRow dr = ds.Tables[0].NewRow();
                            //        dr[0] = Convert.ToDecimal(orderline.ShipNo);
                            //        dr[1] = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                            //        dr[2] = lblAWB.Text;

                            //        ds.Tables[0].Rows.Add(dr);

                            //        //In WebService has relevent function
                            //        #region Inventory Verify
                            //        if (!String.IsNullOrEmpty(orderline.Description))
                            //        {
                            //            string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
                            //            if (LMID_Qty.Length > 0)
                            //            {
                            //                foreach (string lmid_qty in LMID_Qty)
                            //                {
                            //                    string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                            //                    if (LMID_AND_Qty.Length == 2)
                            //                    {
                            //                        Inventory inventory1 = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                            //                        if (inventory1 != null)
                            //                        {
                            //                            Inventory inventory = inventory1;
                            //                            if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                            //                            {
                            //                                inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                            //                                inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                            //                                inventoryList.Add(inventory);

                            //                                // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                            //                                ProductTransaction ProdTran = new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_out), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                            //                                ProdTran.OrderLineID = orderline.OrderLineID;
                            //                                transactionList.Add(ProdTran);
                            //                                // ------------------------------ End Modify ------------------------------ //

                            //                                //transactionList.Add(new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_out), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                            //                            }
                            //                            else
                            //                            {
                            //                                isAllSuccess = false;
                            //                                ErrorMsg = "Insufficient reserved quantity at location " + inventory.LocationByLocationID.DefaultLookUpText + ".";
                            //                            }
                            //                        }
                            //                        else
                            //                        {
                            //                            isAllSuccess = false;
                            //                            ErrorMsg = "Reserved location not available.";
                            //                        }
                            //                    }
                            //                    else
                            //                    {
                            //                        isAllSuccess = false;
                            //                        ErrorMsg = "Incorrect data collection at pick up.";
                            //                    }
                            //                }
                            //            }
                            //            else
                            //            {
                            //                isAllSuccess = false;
                            //                ErrorMsg = "Incorrect data collection at pick up.";
                            //            }
                            //        }
                            //        else
                            //        {
                            //            isAllSuccess = false;
                            //            ErrorMsg = "Stock pickup details not available";
                            //        }
                            //        #endregion 

                            //    if (!isAllSuccess)
                            //    {
                            //        if (isAllTranSuccess)
                            //            isAllTranSuccess = false;
                            //        gvrow.ForeColor = System.Drawing.Color.Red;
                            //        gvrow.ToolTip = "Airway Bill No:" + orderheader.ForwardOrderRef + ": not Confirmed. (Insufficient Inventory : " + orderline.ProductSupplimentBySubProductSupplimentID.ProductName + ").  " + ErrorMsg;
                            //    }
                            //    else
                            //    {
                            //        orderslist.Add(orderline);
                            //    }

                            //}

                            //    if (isAllSuccess)
                            //    {
                            //        //UserName* string
                            //        DataSet dsResult = ws.wsShipOut(ConfigurationManager.AppSettings["ISMPass"].ToString(), orderheader.CourierID, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);

                            //        if (dsResult.Tables.Count > 0)
                            //        {
                            //            if (dsResult.Tables[0].Columns.Count == 3)
                            //            {
                            //                //UserID* Int32
                            //                WSTracking.InsertWSTracking(orderheader.OrderLinesByOrderHeaderID[0].OrderLineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), ShipOutErrMsg(dsResult.Tables[0].Rows[0][2].ToString()), "Confirm Shipment", Convert.ToInt32(User.Identity.Name), "");

                            //                if (Convert.ToInt32(dsResult.Tables[0].Rows[0][2]) == 111)
                            //                    isValidTrans = true;
                            //                else
                            //                {
                            //                    ErrorMsg = ShipOutErrMsg(dsResult.Tables[0].Rows[0][2].ToString());
                            //                }
                            //            }
                            //            else
                            //                ErrorMsg = "Empty dataset return by webservice.";
                            //        }
                            //        else
                            //        {
                            //            ErrorMsg = "Empty dataset return by webservice.";
                            //        }

                            //    }
                            //    else
                            //    {
                            //        // PopupMsg(ErrorMsg);
                            //        // return;
                            //    }

                            //}


                            //if ((byte)orderheader.Status == (int)OrderStatus.Delivered)
                            //{
                            //    isValidTrans = false;
                            //    ErrorMsg = "Shipment already delived.";
                            //    gvrow.ForeColor = System.Drawing.Color.Red;                             
                            //}
                            //else if (Convert.ToInt32(orderheader.SubOrderType) == Convert.ToInt32(SubOrderType.StockTransferOut))
                            //{
                            //    OrderLine.ListOrderLine stOrderlines = new OrderLine.ListOrderLine();                                                        

                            //    foreach (OrderLine Temporderline in orderheader.OrderLinesByOrderHeaderID)
                            //    {
                            //        #region not need
                            //        //int TransactionLogID = 0;
                            //        //if (orderheader.WarehouseSupplimentByToWarehouseSupplimentID != null)
                            //        //{
                            //        //    if (!String.IsNullOrEmpty(Temporderline.Description))
                            //        //    {
                            //        //        DataSet ds;
                            //        //        ds = ws.wsStockTransferUpdate(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(orderheader.WarehouseSupplimentByWarehouseSupplimentID.WarehouseID), Convert.ToInt32(orderheader.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseID),
                            //        //            Temporderline.ProductSupplimentBySubProductSupplimentID.ProductID, Temporderline.ProductSupplimentBySubProductSupplimentID.ProductID, Convert.ToInt32(Temporderline.SubQuantity), Globals.LoggedinUserName());

                            //        //        int errorcode = 0;

                            //        //        if (ds.Tables.Count > 0)
                            //        //        {
                            //        //            if (ds.Tables[0].Rows.Count > 0)
                            //        //            {
                            //        //                TransactionLogID = Convert.ToInt32(ds.Tables[0].Rows[0][0]);

                            //        //                if (TransactionLogID == 0)
                            //        //                    errorcode = Convert.ToInt32(ds.Tables[0].Rows[0][1]);

                            //        //                string emsg1 = "";
                            //        //                TransactionLogStatus(Convert.ToInt32(ds.Tables[0].Rows[0][1]), out emsg1);
                            //        //                if (emsg1 == "")
                            //        //                    emsg1 = "Success";

                            //        //                WSTracking.InsertWSTracking(Temporderline.OrderLineID, "LogID : " + ds.Tables[0].Rows[0][0].ToString(), Globals.GetDate(), emsg1, "Stock Transfer: forward", Convert.ToInt32(User.Identity.Name), ds.Tables[0].Rows[0][1].ToString());

                            //        //            }
                            //        //        }

                            //        //        isValidTrans = TransactionLogID != 0;
                            //        //        if (!isValidTrans)
                            //        //        {
                            //        //            string emsg = "";
                            //        //            TransactionLogStatus(errorcode, out emsg);
                            //        //            if (!String.IsNullOrEmpty(emsg))
                            //        //            {
                            //        //                //PopupMsg(emsg);
                            //        //                ErrorMsg = emsg;
                            //        //            }
                            //        //            // return;
                            //        //        }
                            //        //    }
                            //        //    else
                            //        //    {
                            //        //        isAllSuccess = false;
                            //        //        ErrorMsg = "Stock pickup details not available";
                            //        //    }
                            //        //}
                            //        //else
                            //        //{
                            //        //    isValidTrans = false;
                            //        //    ErrorMsg = "Warehouse details not available.";
                            //        //}
                            //        #endregion
                            //        isValidTrans = true;
                            //        if (isValidTrans)
                            //        {
                            //            OrderLine temp = new OrderLine(0, 0, Temporderline.SubProductSupplimentID, Temporderline.SubProductSupplimentID, Temporderline.SubQuantity, Temporderline.SubQuantity, null, Temporderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                            //            null, null, OrderlineStatus.Pending.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, Convert.ToDecimal(Temporderline.ShipNo), null, null, null, null, null, Temporderline.PONo, Temporderline.ItemNoOfPO, Temporderline.IsDelete, Temporderline.ItemCat, Temporderline.AccCategory, Temporderline.StorageLoc, null);
                            //            temp.ProductSupplimentByProductSupplimentID = Temporderline.ProductSupplimentByProductSupplimentID;
                            //            temp.ProductSupplimentBySubProductSupplimentID = Temporderline.ProductSupplimentBySubProductSupplimentID;

                            //            stOrderlines.Add(temp);

                            //            OrderLine orderline = Temporderline.Clone();

                            //            #region Inventory Verify
                            //            if (!String.IsNullOrEmpty(orderline.Description))
                            //            {
                            //                string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
                            //                if (LMID_Qty.Length > 0)
                            //                {
                            //                    foreach (string lmid_qty in LMID_Qty)
                            //                    {
                            //                        string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                            //                        if (LMID_AND_Qty.Length == 2)
                            //                        {
                            //                            Inventory inventory = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                            //                            if (inventory != null)
                            //                            {
                            //                                if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                            //                                {
                            //                                    inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                            //                                    inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                            //                                    inventoryList.Add(inventory);

                            //                                    // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                            //                                    ProductTransaction ProdTran = new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_out), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                            //                                    ProdTran.OrderLineID = orderline.OrderLineID;
                            //                                    transactionList.Add(ProdTran);
                            //                                    // ------------------------------ End Modify ------------------------------ //

                            //                                    //transactionList.Add(new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_out), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                            //                                }
                            //                                else
                            //                                    isAllSuccess = false;
                            //                            }
                            //                            else
                            //                                isAllSuccess = false;
                            //                        }
                            //                        else
                            //                            isAllSuccess = false;
                            //                    }
                            //                }
                            //                else
                            //                    isAllSuccess = false;
                            //            }
                            //            else
                            //                isAllSuccess = false;

                            //            isAllSuccess = true;
                            //            #endregion

                            //            if (!isAllSuccess)
                            //            {
                            //                if (isAllTranSuccess)
                            //                    isAllTranSuccess = false;
                            //                gvrow.ForeColor = System.Drawing.Color.Red;
                            //                gvrow.ToolTip = "Airway Bill No:" + orderheader.ForwardOrderRef + ": not Confirmed. (Insufficient Inventory : " + Temporderline.ProductSupplimentBySubProductSupplimentID.ProductName + "). " + ErrorMsg;
                            //                isValidTrans = false;
                            //                ErrorMsg = "Stock pick up details not available.";
                            //                #region not need
                            //                //DataSet ds;
                            //                //ds = ws.wsStockTransferUpdate(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(orderheader.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseID), Convert.ToInt32(orderheader.WarehouseSupplimentByWarehouseSupplimentID.WarehouseID),
                            //                //    Temporderline.ProductSupplimentBySubProductSupplimentID.ProductID, Temporderline.ProductSupplimentBySubProductSupplimentID.ProductID, Convert.ToInt32(Temporderline.SubQuantity), Globals.LoggedinUserName());

                            //                //if (ds.Tables.Count > 0)
                            //                //{
                            //                //    if (ds.Tables[0].Rows.Count > 0)
                            //                //    {
                            //                //        string emsg1 = "";
                            //                //        TransactionLogStatus(Convert.ToInt32(ds.Tables[0].Rows[0][1]), out emsg1);
                            //                //        if (emsg1 == "")
                            //                //            emsg1 = "Success";

                            //                //        WSTracking.InsertWSTracking(Temporderline.OrderLineID, "LogID : " + ds.Tables[0].Rows[0][0].ToString(), Globals.GetDate(), emsg1, "Stock Transfer: Reverse", Convert.ToInt32(User.Identity.Name), ds.Tables[0].Rows[0][1].ToString());
                            //                //    }
                            //                //}
                            //                #endregion
                            //            }
                            //            else
                            //            {
                            //                orderslist.Add(orderline);
                            //            }
                            //        }
                            //    }

                            //                                if (stOrderlines.Count > 0)
                            //                                {
                            //                                    if (orderheader.WarehouseSupplimentByToWarehouseSupplimentID != null)
                            //                                    {

                            //                                        OrderHeader order = new OrderHeader(0, "IN-" + Globals.GetDate().ToString("yyyyMMddHHmmss"), "IN" + Globals.GetDate().ToString("yyyyMMddHHmmss"), Globals.GetDate(), null, Convert.ToInt32(OrderType.PO),
                            //                                                  null, null, null, null, null, false, orderheader.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseSupplID, orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Pending),
                            //                                                  Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderheader.WarehouseSupplimentID, null, orderheader.CountryCode, null, Convert.ToInt32(SubOrderType.StockTransferIn), null, null, orderheader.PONo, orderheader.PODocType);

                            //                                        order.OrderLines = stOrderlines.ToArray();
                            //                                        OrderHeader.InsertOrderHeader(order);

                            //                                        #region Email alert

                            //                                        if (!String.IsNullOrEmpty(orderheader.WarehouseSupplimentByToWarehouseSupplimentID.Email))
                            //                                        {

                            //                                            // AlertType.ListAlertType alerts = AlertType.GetAlertTypes();
                            //                                            // if (alerts.Count > 0)
                            //                                            // {

                            //                                            string Subject = "Stock Transfer_In from " + orderheader.WarehouseSupplimentByWarehouseSupplimentID.DefaultLookUpText;

                            //                                            StringBuilder mailbody = new StringBuilder();

                            //                                            // if (!String.IsNullOrEmpty(alerts[0].Messege))
                            //                                            //    mailbody.Append(alerts[0].Messege);

                            //                                            mailbody.Append("You have Stock Transfer In, Please complete Stock Transfer Incoming process in WMS.");
                            //                                            mailbody.Append(@"<br><br>
                            //                                                        <table cellpadding=2 cellspacing=2 width=100% border=1 style='border-collapse:collapse;'>
                            //                                                            <tr style='font-weight:bold;'>
                            //                                                                <td>
                            //                                                                    Product
                            //                                                                </td> 
                            //                                                                 <td>
                            //                                                                    Qty
                            //                                                                </td><td>
                            //                                                                    LogID
                            //                                                                </td>
                            //                                                            </tr>
                            //                                                       ");
                            //                                            foreach (OrderLine orderline in stOrderlines)
                            //                                            {
                            //                                                mailbody.Append(@"<tr><td>");
                            //                                                mailbody.Append(orderline.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + orderline.ProductSupplimentBySubProductSupplimentID.ProductID + ")");
                            //                                                mailbody.Append(@"</td><td>");
                            //                                                mailbody.Append(orderline.SubQuantity.ToString());
                            //                                                mailbody.Append(@"</td><td>");
                            //                                                mailbody.Append(orderline.ShipNo.ToString());
                            //                                                mailbody.Append(@"</td></tr>");

                            //                                            }

                            //                                            mailbody.Append("</table><div><br><br><br><br></div><div>Regards,</div><br><div>QEX WMS Team.</div>");


                            //                                            if (!String.IsNullOrEmpty(orderheader.WarehouseSupplimentByToWarehouseSupplimentID.Email))
                            //                                            {
                            //                                                // send the newsletters asynchronously
                            //                                                object[] parameters = new object[] { Subject, mailbody.ToString(), ConfigurationManager.AppSettings["notifymail"], orderheader.WarehouseSupplimentByToWarehouseSupplimentID.Email };
                            //                                                ParameterizedThreadStart pts = new ParameterizedThreadStart(Globals.SendMail);
                            //                                                Thread thread = new Thread(pts);
                            //                                                thread.Name = DateTime.Now.Ticks.ToString() + "_" + User.Identity.Name;
                            //                                                thread.Priority = ThreadPriority.BelowNormal;
                            //                                                thread.Start(parameters);
                            //                                            }


                            //                                        }

                            //                                        #endregion
                            //                                    }
                            //                                }
                            //                                else
                            //                                {
                            //                                    isValidTrans = false;
                            //                                }
                            //                            }

                            //    if (isValidTrans)
                            //    {
                            //        #region not need
                            //        //foreach (Inventory inv in inventoryList)
                            //        //{
                            //        //    //Inventory.UpdateInventory(inv);
                            //        //    Inventory.UpdateInventory(inv.LMID, 0, -(int)inv.UpdatedBy, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                            //        //}
                            //        //foreach (ProductTransaction trans in transactionList)
                            //        //{
                            //        //    ProductTransaction.InsertProductTransaction(trans.LMID, trans.Quantity, trans.TransactionDate,
                            //        //        trans.FromLocation, trans.ToLocation, trans.TransTypeID, trans.OrderHeaderID, trans.WarehouseSupplimentID,
                            //        //        trans.UpdatedBy, trans.UpdatedDate, null);
                            //        //}
                            //        //DataSet dsST = new DataSet();
                            //        //DataTable dtST = new DataTable();
                            //        //dtST.Columns.Add("OrderLineID", typeof(Int64));
                            //        //dtST.Columns.Add("MaterialCode", typeof(Int64));
                            //        //dtST.Columns.Add("Quantity", typeof(decimal));
                            //        //dtST.Columns.Add("ReceivingPlant", typeof(string));
                            //        //dtST.Columns.Add("SenderSLoc", typeof(string));
                            //        //dtST.Columns.Add("ReceivingSLoc", typeof(string));
                            //        //dtST.Columns.Add("SenderPlant", typeof(string));
                            //        //foreach (OrderLine orderline in orderslist)
                            //        //{
                            //        //    //OrderLine.UpdateOrderLine(orderline);
                            //        //    bool res = OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Delivered.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                            //        //    //OrderLine.UpdateSAP_GoodsIssue_NormalSO(orderheader.ForwardOrderRef, "", orderline.OrderLineID);
                            //        //    //(new SOMSWebService.Service()).wsCompleteGoodsIssueBasedOnSalesOrder(
                            //        //    //    orderline.OrderHeaderByOrderHeaderID.ForwardOrderRef, "", orderline.OrderLineID, (long)Globals.LoggedinUserID());
                            //        //    DataRow dr = dtST.NewRow();
                            //        //    ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline.SubProductSupplimentID));
                            //        //    dr["OrderLineID"] = orderline.OrderLineID;
                            //        //    dr["MaterialCode"] = prod.ProductID;
                            //        //    dr["Quantity"] = orderline.SubQuantity;
                            //        //    dr["ReceivingPlant"] = "2010";
                            //        //    OrderHeader ordhdr = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(orderline.OrderHeaderID));
                            //        //    dr["SenderSLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(ordhdr.WarehouseSupplimentID));
                            //        //    dr["ReceivingSLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(ordhdr.ToWarehouseID));
                            //        //    dr["SenderPlant"] = "";
                            //        //    dtST.Rows.Add(dr);
                            //        //    if (!res)
                            //        //        OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Delivered.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                            //        //}
                            //        //dsST.Tables.Add(dtST);
                            //        //SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                            //        //if (dsST.Tables[0].Rows.Count > 0)
                            //        //{
                            //        //    DataSet QNDS = new DataSet();
                            //        //    try
                            //        //    {
                            //        //        QNDS = wsSoms.wsProcessST(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 311, dsST, Convert.ToInt64(Globals.LoggedinUserID()));
                            //        //        base.errorlogofSOMS(QNDS);
                            //        //    }
                            //        //    catch (Exception ex)
                            //        //    {
                            //        //        PopupMsg(ex.Message);
                            //        //        base.ExceptionError(ex);
                            //        //    }
                            //        //}
                            //        #endregion
                            //        try
                            //        {
                            //            QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                            //            bool tmp_STConfirmShipment = WMSService.wsSTConfirmShipment(Convert.ToInt32(User.Identity.Name),
                            //                                            inventoryList.ToArray(), transactionList.ToArray(), orderslist.ToArray()
                            //                                     );
                            //            if (tmp_STConfirmShipment == false)
                            //            {
                            //                PopupMsg("Confirm fail.");
                            //            }
                            //        }
                            //        catch (Exception ex)
                            //        {
                            //            PopupMsg(ex.Message);
                            //            base.ExceptionError(ex);
                            //        }

                            //        orderheader.ShipmentDate = Globals.GetDate();
                            //        orderheader.Status = Convert.ToByte(OrderStatus.Delivered);
                            //        orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            //        orderheader.UpatedDate = Globals.GetDate();

                            //        //  OrderHeader.UpdateOrderHeader(orderheader);
                            //        bool res1 = OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Globals.GetDate(), Convert.ToByte(OrderStatus.Delivered), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            //        if (!res1)
                            //            OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Globals.GetDate(), Convert.ToByte(OrderStatus.Delivered), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            //        /////    scope.Complete();
                            //        TransManager.CommitTransaction();
                            //        chk.Enabled = false;
                            //        txtProdLMID.Enabled = false;
                            //        gvrow.ForeColor = System.Drawing.Color.Green;
                            //        gvrow.ToolTip = "Airway bill No:" + orderheader.ForwardOrderRef + " Confirmed";

                            //        if (!isSingleRecordUpdated)
                            //            isSingleRecordUpdated = true;
                            //    }
                            //    else
                            //    {
                            //        TransManager.RoleBackTransaction();
                            //        if (isAllTranSuccess)
                            //            isAllTranSuccess = false;
                            //        gvrow.ForeColor = System.Drawing.Color.Red;
                            //        if (ErrorMsg != "Shipment already delived.")
                            //            gvrow.ToolTip = "Airway Bill No:" + orderheader.ForwardOrderRef + " not Confirmed. " + ErrorMsg;
                            //        else
                            //            gvrow.ToolTip = "Shipment already delived.";

                            //        //PopupMsg(gvrow.ToolTip);
                            //        //return;
                            //        ErrorMsg = gvrow.ToolTip;
                            //        isBreakAll = true;
                            //        break;
                            //    }
                            //    ///// }
                            //}
                            //else
                            //{
                            //    if (txtProdLMID.Enabled)
                            //    {
                            //        gvrow.ForeColor = System.Drawing.Color.Red;
                            //        gvrow.ToolTip = "Please enter LMID.";
                            //        if (IsDataValid)
                            //            IsDataValid = false;
                            //    }
                            //}
                            #endregion

                        }
                    }

                    if (!isProcessed)
                    {
                        PopupMsg("Please select orders to Confirm.");
                        return;
                    }

                    STParameter.UserID = Convert.ToInt32(User.Identity.Name); ;
                    STParameter.UserName = Globals.LoggedinUserName();
                    STParameter.WareHouseID = this.CurrentWarehouseID;
                    STParameter.STRowInfo = STRowInfoList.ToArray();

                    ErrorMsg = WMSServiceProxy.StockTransferConfirmShipmentClick(ref STParameter);

                    if (ErrorMsg != "" && ErrorMsg.Length != 0)
                    {
                        GridViewRow gvrow = gvwOrderHeader.Rows[STParameter.ErrorRowIndex];
                        gvrow.ForeColor = System.Drawing.Color.Red;

                        PopupMsg(ErrorMsg);

                        return;
                    }
                    else
                    {
                        PopupMsg("Shipment confirmation successfully completed.");
                        gvwOrderHeader.DataSource = null;
                        gvwOrderHeader.DataBind();
                    }
                }
                else
                {
                    this.PopupMsg("No Orders available.");
                }

                HideAndSeek();
            }
            catch (Exception ex) 
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Stock Transfer Confirm Shipment Error:" + ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg("Error:" + ex.Message);
            }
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
                //The Page only has 1 option, that is Stock Transfer Out
                e.Row.Cells[12].Text = "To Warehouse";
                //if (lastSearch == "SearchByWMSSO")
                //    e.Row.Cells[12].Text = "To Warehouse";
                //else
                //    e.Row.Cells[12].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var stModel = e.Row.DataItem as STConfirmShipmentModel;
                if (Convert.ToInt32(stModel.SubOrderType) == (int)SubOrderType.StockTransferOut)
                    e.Row.Cells[12].Text = stModel.WarehouseSuppliment;

                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                if (ckbCusKit != null)
                {
                    ckbCusKit.Checked = (stModel.IsCusKit != null & stModel.IsCusKit != 0);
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
        bool isSearchByShip = true;

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     31-May-2011   Kerry               Stock Transfer \ STConfirmShipment \ Confirm  
        private void GetDataFromWebservice(bool isBulkSearch)
        {

            //ViewState["LastSearchBy"] = lastSearch;

            //bool call2Ws = true;

            //if (lastSearch.Equals("SearchByWMSSO"))
            //    call2Ws = false;

            //if (lastSearch.Equals("SearchByReship"))
            //    call2Ws = false;

            //if (!call2Ws)
            //{
            //    //Int64? ProductID = null;

            //    if (ddlProductSupplimentProductSupplimentIDList.SelectedValue != "")
            //        ProductID = Convert.ToInt64(ddlProductSupplimentProductSupplimentIDList.SelectedValue);

            //    if (lastSearch != "SearchByReship")
            //        gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, true, null, null);
            //    //gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, null);
            //    else
                    //gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID,Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, true, null, null);
            //    //gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, null);

            //    gvwOrderHeader.DataBind();
            //}

            var parameter = new SearchParameters();
            var OrderTypes = new List<int>();
            var SubOrderTypes = new List<int>();

            ViewState["LastSearchBy"] = lastSearch;

            Int64? ProductID = null;

            if (ddlProductSupplimentProductSupplimentIDList.SelectedValue != "")
                ProductID = Convert.ToInt64(ddlProductSupplimentProductSupplimentIDList.SelectedValue);

            parameter.productID = ProductID;
            parameter.validCountryCode = ddlValidCountryCountryCodeList.SelectedValue;
            parameter.yearTo = 0;
            parameter.yearFrom = 0;
            parameter.weekFrom = 0;
            parameter.weekTo = 0;
            parameter.currentWarehouseID = this.CurrentWarehouseID;
            parameter.courier = null;
            parameter.batchNo = txtBatchNo.Text;
            parameter.lotNo = null;
            parameter.onlyPickShipment = true;
            parameter.userId = null;
            parameter.orderDate = null;
            parameter.shipNo = 0;
            parameter.IRID = null;

            OrderTypes.Add(Convert.ToInt32(OrderType.SO));
            SubOrderTypes.Add(Convert.ToInt32(SubOrderType.StockTransferOut));

            var result = WMSServiceProxy.GetDataFromWebServiceSTConfirmShipment(lastSearch, isBulkSearch, parameter, Convert.ToByte(QI.OrderStatus.Ready_to_ship), OrderlineStatus.Packed, OrderTypes.ToArray(), SubOrderTypes.ToArray());

            Session["STConfirmShipment"] = result;
            gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STConfirmShipmentSize"].ToString());            

            gvwOrderHeader.DataSource = result;
            gvwOrderHeader.DataBind();          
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
                GridViewExportUtil.Export("ShipmentsList", gvwOrderHeader);
            }
        }

        #endregion


        protected void btnDownload_Click(object sender, EventArgs e)
        {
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

        protected static WMSService WMSServiceProxy
        {
            get
            {
                WMSService proxy = null;

                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name] != null)
                    {
                        proxy = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                    }
                    else
                        HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
                }
                else
                    HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
                proxy.Timeout = -1;

                return proxy;
            }
        }

        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["STConfirmShipment"] == null)
                return;

            var invlist = Session["STConfirmShipment"] as STConfirmShipmentModel[];

            if (invlist == null)
                return;

            gvwOrderHeader.PageIndex = e.NewPageIndex;
            gvwOrderHeader.DataSource = invlist;
            gvwOrderHeader.DataBind();
        }
    }
}