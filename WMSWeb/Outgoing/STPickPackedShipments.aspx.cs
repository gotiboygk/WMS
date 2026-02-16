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
using QI.BLL.Inventory;
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Excel;
using System.Net.Mail;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_PickingPacked : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;
        protected void Page_Load(object sender, EventArgs e)
        {
            //Server.ScriptTimeout = 1000;

            btnConfirm.Visible = this.IsInRole(Modules.ST_Picking, AccessLevel.WriteAccess);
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
            gvwOrderHeader.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, false);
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

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string ErrMsg = "";
            Hashtable ht = new Hashtable();



            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            OrderLine.ListOrderLine orderlineList = new OrderLine.ListOrderLine();

            OrderLine.ListOrderLine orderlineDS = null;
            bool isConcurrent = false;

            if (gvwOrderHeader.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {

                    gvrow.ForeColor = System.Drawing.Color.Black;
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        decimal ShipNo = Convert.ToDecimal(((Label)gvrow.FindControl("lblShipNo")).Text);

                        int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                        OrderLine orderline;
                        if (hdnOrderType == Convert.ToInt32(SubOrderType.SO))
                        {
                            orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));
                            orderlineList.Add(orderline);
                        }
                        else
                        {
                            orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));
                            orderlineList.Add(orderline);
                        }

                        if (orderline.Status == OrderlineStatus.Delivered.ToString())
                        {
                            isValid = false;
                            ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "ShipNo #" + ShipNo.ToString() + " already shipped.";
                            ErrMsg = "ShipNo #" + ShipNo.ToString() + " already shipped.";
                            PopupMsg(ErrMsg);
                            return;
                        }

                        //check if description is null or empty in the case. 
                        //if null or empty then normal prod; else custom kit prod used
                        if (string.IsNullOrEmpty(orderline.LMID))
                        {
                            if (ht.ContainsKey(SubProductSupplimentID))
                                ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + Convert.ToInt32(SubQuantity);
                            else
                                ht.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                        }

                        gvrow.ForeColor = System.Drawing.Color.Black;

                        //OrderLine ConcurrencyCheck = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));
                        //string strcheck = ConcurrencyCheck.Status.ToString();

                        //if (strcheck == OrderlineStatus.Delivered.ToString())
                        //{
                        //    isValid = false;
                        //    ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                        //    gvrow.ForeColor = System.Drawing.Color.Red;
                        //    gvrow.ToolTip = "ShipNo #" + ShipNo.ToString() + " already shipped.";
                        //    ErrMsg = "ShipNo #" + ShipNo.ToString() + " already shipped.";
                        //    PopupMsg(ErrMsg);
                        //    return;
                        //}

                        //if (hdnOrderType == Convert.ToInt32(SubOrderType.SO))
                        //{
                        //    OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));
                        //    orderlineList.Add(orderline);

                        //}
                        //else
                        //{
                        //    OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));
                        //    orderlineList.Add(orderline);
                        //}

                        //if (ht.ContainsKey(SubProductSupplimentID))
                        //    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + Convert.ToInt32(SubQuantity);
                        //else
                        //    ht.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                    }
                }


                if (ht.Count > 0)
                {
                    foreach (DictionaryEntry item in ht)
                    {
                        if (Session["ManualPick2#" + item.Key.ToString()] == null)
                        {
                            int AvailQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(item.Key), this.CurrentWarehouseID, false, true);
                            if (AvailQty >= Convert.ToInt32(item.Value))
                            {
                                int reqQty = Convert.ToInt32(item.Value);
                                Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(Convert.ToInt64(item.Key), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                                foreach (Inventory inventory in inventories)
                                {
                                    Inventory tempInv = inventory;
                                    if (Convert.ToInt32(inventory.Quantity) >= reqQty)
                                    {
                                        tempInv.Quantity = Convert.ToInt32(tempInv.Quantity) - reqQty;
                                        tempInv.UpdatedBy = reqQty;
                                        tempInv.ReservedQuantity += reqQty;
                                        reqQty = 0;
                                    }
                                    else if ((Convert.ToInt32(inventory.Quantity) < reqQty) && inventory.Quantity > 0)
                                    {
                                        tempInv.ReservedQuantity += (int)tempInv.Quantity;
                                        reqQty -= Convert.ToInt32(tempInv.Quantity);
                                        tempInv.UpdatedBy = tempInv.Quantity;
                                        tempInv.Quantity = 0;
                                    }

                                    inventoryList.Add(tempInv);
                                    if (reqQty == 0)
                                        break;
                                }
                            }
                            else
                            {
                                isValid = false;
                                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(item.Key));
                                if (AvailQty >= 0)
                                    ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " , Required :" + item.Value.ToString();
                                else
                                    ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required :" + item.Value.ToString();
                                break;
                            }
                        }
                        else
                            inventoryList.AddRange((Inventory.ListInventory)Session["ManualPick2#" + item.Key.ToString()]);
                    }
                }

                if (!isValid)
                {
                    PopupMsg(ErrMsg);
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
                }
                else if (!is1Checked)
                {
                    PopupMsg("Please select Items to be picked.");
                }
                else if (isValid && is1Checked)
                {

                    try
                    {
                        /////using (TransactionScope scope = new TransactionScope())
                        /////{

                        TransManager.BeginTransaction();






                        //Jacky, Transaction
                        //foreach (Inventory inv in inventoryList)
                        //{
                        //    int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

                        //    //Updated on 10/05/2009

                        //    // inv.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        //    // inv.Updatedate = Globals.GetDate();
                        //    //Inventory.UpdateInventory(inv);

                        //    Inventory.UpdateInventory(inv.LMID, -QtyTaken, QtyTaken, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                        //    ProductTransaction.InsertProductTransaction(inv.LMID, QtyTaken, Globals.GetDate(), inv.LocationID, null,
                        //      Convert.ToInt32(TransactionType.Stock_Reserve), null, this.CurrentWarehouseID,
                        //      Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                        //    ProductTransaction.InsertProductTransaction(inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                        //      Convert.ToInt32(TransactionType.Stock_Reserve), null, this.CurrentWarehouseID,
                        //      Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                        //    inv.Quantity = QtyTaken;
                        //    inv.UpdatedBy = QtyTaken;
                        //}

                        //foreach (OrderLine order in orderlineList)
                        //{
                        //    StringBuilder lmidList = new StringBuilder();
                        //    int ReqQty = (int)order.SubQuantity;
                        //    bool isFirstLMID = true;
                        //    for (int k = 0; k < inventoryList.Count; k++)
                        //    {
                        //        if ((int)inventoryList[k].Quantity > 0 && (Int64)inventoryList[k].ProductSupplimentID == (Int64)order.SubProductSupplimentID)
                        //        {
                        //            int QtyTaken = (int)inventoryList[k].Quantity;

                        //            if (QtyTaken >= ReqQty)
                        //            {
                        //                if (isFirstLMID)
                        //                {
                        //                    lmidList.Append(inventoryList[k].LMID + "#" + ReqQty.ToString());
                        //                    isFirstLMID = false;
                        //                }
                        //                else
                        //                {
                        //                    lmidList.Append("$" + inventoryList[k].LMID + "#" + ReqQty.ToString());
                        //                }

                        //                QtyTaken = QtyTaken - ReqQty;
                        //                inventoryList[k].Quantity = QtyTaken;
                        //                k = inventoryList.Count;
                        //            }
                        //            else
                        //            {
                        //                if (isFirstLMID)
                        //                {
                        //                    lmidList.Append(inventoryList[k].LMID + "#" + QtyTaken.ToString());
                        //                    isFirstLMID = false;
                        //                }
                        //                else
                        //                {
                        //                    lmidList.Append("$" + inventoryList[k].LMID + "#" + QtyTaken.ToString());
                        //                }

                        //                ReqQty = ReqQty - QtyTaken;
                        //                inventoryList[k].Quantity = 0;
                        //                if (ReqQty == 0)
                        //                    k = inventoryList.Count;
                        //            }
                        //        }
                        //    }


                        //    order.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        //    order.UpdatedDate = Globals.GetDate();
                        //    order.Description = lmidList.ToString();
                        //    OrderLine.UpdateOrderLine(order);

                        //    //ProductSuppliment Prod = ProductSuppliment.GetProductSupplimentByID(long.Parse(order.SubProductSupplimentID.ToString()));
                        //    //OrderLine.InsertSAP_GoodsIssue_NormalSO("601", long.Parse(order.OrderHeaderByOrderHeaderID.OrderNo.ToString()),
                        //    //    order.OrderHeaderID, order.OrderLineID, long.Parse(Prod.ProductID.ToString()), Prod.ProductDesc,
                        //    //    Prod.ProductSupplimentID, ReqQty, order.StorageLoc);
                        //    //(new SOMSWebService.Service()).wsProcessGoodsIssueBasedOnSalesOrder(
                        //    //    Convert.ToInt64(orderline.OrderHeaderByOrderHeaderID.OrderNo), orderline.OrderHeaderID, orderline.OrderLineID,
                        //    //    Convert.ToInt64(Prod.ProductID), Prod.ProductDesc,
                        //    //    Prod.ProductSupplimentID, ReqQty, orderline.StorageLoc, (long)Globals.LoggedinUserID());

                        //    foreach (DictionaryEntry item in ht)
                        //    {
                        //        Session["picklist21"] = null;
                        //        Session["picklist22"] = null;
                        //        Session["ManualPick2"] = null;
                        //        if (Session["ManualPick2#" + item.Key.ToString()] != null)
                        //        {
                        //            Session.Remove("ManualPick2#" + item.Key.ToString());
                        //        }
                        //    }
                        //}
                        try
                        {
                            Inventory[] inventory_array_ref = inventoryList.ToArray();
                            QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                            bool tmp_UnpackShipment = WMSService.wsSTPickPackedShipments(Convert.ToInt32(User.Identity.Name),
                                                            ref inventory_array_ref, this.CurrentWarehouseID, orderlineList.ToArray()
                                                     );
                            if (tmp_UnpackShipment == false)
                            {
                                PopupMsg("Stocks transfer order cannot be processed. Please try again later.");
                                return;
                            }

                            foreach (DictionaryEntry item in ht)
                            {
                                Session["picklist21"] = null;
                                Session["picklist22"] = null;
                                Session["ManualPick2"] = null;
                                if (Session["ManualPick2#" + item.Key.ToString()] != null)
                                {
                                    Session.Remove("ManualPick2#" + item.Key.ToString());
                                }
                            }
                            inventoryList.Clear();
                            inventoryList.AddRange(inventory_array_ref);
                        }
                        catch (Exception ex)
                        {
                            PopupMsg(ex.Message);
                            base.ExceptionError(ex);
                        }








                        Session["WSSoList"] = null;
                        /////   scope.Complete();

                        Session["CurrentPickList"] = inventoryList;
                        ///// }
                        TransManager.CommitTransaction();
                    }
                    catch (Exception ex)
                    {
                        PopupMsg(ex.Message);
                        TransManager.RoleBackTransaction();
                        return;
                    }

                    if (ViewState["LastSearchBy"] != null)
                    {
                        if (ViewState["LastSearchBy"].ToString() == "Mixed")
                        {
                            lastSearch = "Mixed";
                            GetDataFromWebservice(false);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                        {
                            lastSearch = "SearchByShip";
                            isSearchByShip = true;
                            GetDataFromWebservice(true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                        {
                            lastSearch = "SearchByProd";
                            isSearchByShip = false;
                            GetDataFromWebservice(true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                        {
                            lastSearch = "SearchByReship";
                            GetDataFromWebservice(false);
                        }
                        else
                        {
                            lastSearch = "SearchByWMSSO";
                            GetDataFromWebservice(false);
                        }
                    }
                    else
                        showAll();

                    //gvwOrderLine.DataBind();
                    //btnPacked.Visible = false; //gvwOrderLine.Rows.Count != 0;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);

                }

            }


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

                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                if (ckbCusKit != null)
                {
                    ckbCusKit.Checked = (orderline.IsCusKit != 0);
                }
            }
        }

        #endregion


        #region Search Area

        string lastSearch = "";

        bool isSearchByShip = true;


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
                Int64? ProductID = null;

                //if (ddlProductSupplimentProductSupplimentIDList.SelectedValue != "")
                //    ProductID = Convert.ToInt64(ddlProductSupplimentProductSupplimentIDList.SelectedValue);
                if (!string.IsNullOrEmpty(Request[ddlProductSupplimentProductSupplimentIDList.UniqueID]))
                    ProductID = Convert.ToInt64(Request[ddlProductSupplimentProductSupplimentIDList.UniqueID]);

                if (lastSearch != "SearchByReship")
                    gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, false);
                else
                    gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, false);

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
                    excelbld.Append("<td>" + ((LiteralControl)row.Cells[3].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[4].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((LiteralControl)row.Cells[5].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((LiteralControl)row.Cells[6].Controls[0]).Text + "</td>");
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

        protected void btnConfirmPick_Click(object sender, EventArgs e)
        {

            bool is1Checked = false;
            Hashtable ht = new Hashtable();
            Hashtable ht1 = new Hashtable();
            Hashtable ht2 = new Hashtable();
            bool isConcurrent = false;
            if (gvwOrderHeader.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    bool isCustomKit = false;
                    gvrow.ForeColor = System.Drawing.Color.Black;


                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {

                        if (!is1Checked)
                            is1Checked = true;

                        //use back for check
                        OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value)).Clone();

                        //since this is awb process, therefore description should be null or a num if bom
                        //else error.
                        isCustomKit = !string.IsNullOrEmpty(orderline.LMID);

                        decimal ShipNo = Convert.ToDecimal(((Label)gvrow.FindControl("lblShipNo")).Text);

                        int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                        if (hdnOrderType != Convert.ToInt32(SubOrderType.SO))
                        {
                            if (isCustomKit)
                            {
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + 0;
                                else
                                    ht1.Add(SubProductSupplimentID, 0);

                                ht2.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                            }
                        }
                        else
                        {
                            if (isCustomKit)
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + 0;
                                else
                                    ht.Add(SubProductSupplimentID, 0);

                                ht2.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht.Add(SubProductSupplimentID, SubQuantity);
                            }
                        }

                        //if (hdnOrderType != Convert.ToInt32(SubOrderType.SO))
                        //{
                        //    if (ht1.ContainsKey(SubProductSupplimentID))
                        //        ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                        //    else
                        //        ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                        //}
                        //else
                        //{
                        //    if (ht.ContainsKey(SubProductSupplimentID))
                        //        ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + SubQuantity;
                        //    else
                        //        ht.Add(SubProductSupplimentID, SubQuantity);
                        //}

                    }
                }
            }
            if (ht.Count > 0 || ht1.Count > 0)
            {
                Session["picklist21"] = ht;
                Session["picklist22"] = ht1;
                Session["picklist23"] = ht2;

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_pickconfirm", "callConfirm();", true);
            }
            else
            {
                if (!is1Checked)
                    PopupMsg("Please select items to be picked.");
            }

            if (isConcurrent)
            {
                PopupMsg("Some of the shipments have been picked by another user.");
            }

        }
    }
}