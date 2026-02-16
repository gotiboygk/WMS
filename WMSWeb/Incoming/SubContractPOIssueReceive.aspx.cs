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
using System.Transactions;
using QI.BLL.WMS;
using QI;
using System.Text;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_SubContractPOIssueReceive : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                txtOrderDate.Text = DateTime.Now.ToShortDateString();

                if (Request.QueryString["vikatakavi"] != null)
                {
                    if (Globals.IsNumeric(Request.QueryString["vikatakavi"]))
                    {
                        OrderHeader order = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));

                        if (order != null)
                        {
                            if ((int)order.SubOrderType == Convert.ToInt32(SubOrderType.SubContractPO))
                            {

                                txtDocumentReference.Text = order.DocumentReference;
                                txtExternalReference.Text = order.ExternalReference;
                                txtForwardOrderRef.Text = order.ForwardOrderRef;
                            }
                        }
                    }
                }
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Unload loading screen", @"parent.GetActionBlockerModelPopupOFF();", true);
            base.Page_Load(sender, e);

            //for disable button after click
            PostBackOptions optionsSubmit = new PostBackOptions(btnUnload);
            btnUnload.OnClientClick = "disableButtonOnClick(this, '',''); ";
            btnUnload.OnClientClick += ClientScript.GetPostBackEventReference(optionsSubmit);
        }
        public string ViewShip(string OrderlineID)
        {
            return String.Format(@"return ViewShip('{0}');", OrderlineID.ToString());
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("SubContractPOIssue.aspx");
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

        protected void gvwOrderLine_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            gvwOrderLine.DataBind();
        }
        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //this.GridView_RowCommand(sender, e);
            string cmdType = e.CommandSource.GetType().ToString();
            if (cmdType == "System.Web.UI.WebControls.Button")
            {
                GridViewRow grdRow = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                string balqty = ((Label)grdRow.FindControl("lblBalQty")).Text;
                if (e.CommandName == "EditPicking")
                {
                    //DataTable dt = (DataTable)Session["ManualPick2"];
                    //Response.Redirect("SubContractPOIssueManualReceive.aspx?chld_id=" + window.frameElement.id + "&ProductID=" + Convert.ToInt32(e.CommandArgument).ToString() + "&qty=" + balqty + "&Edit=1");
                }

                if (e.CommandName == "CancelPicking")
                {
                    Session["ManualPick2#" + Convert.ToInt32(e.CommandArgument).ToString()] = null;

                    ((Control)e.CommandSource).Parent.Visible = false;

                    ((Button)((Control)e.CommandSource).Parent.Parent.FindControl("btnManualPick")).OnClientClick = "";
                }
                if (e.CommandName == "select")
                {
                    //DataTable dt = (DataTable)Session["ManualPick2"];

                    //Response.Redirect("SubContractPOIssueManualReceive.aspx?chld_id=" +  window.frameElement.id + "&ProductID=" + Convert.ToInt32(e.CommandArgument).ToString() + "&qty=" + balqty + "&Edit=0");

                }
            }
        }

        protected void gvwOrderLine_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }


        protected void gvwOrderLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            //DataTable dt = (DataTable)Session["ManualPick2"];

            //Response.Redirect("SubContractPOIssueManualReceive.aspx?chld_id=" + Request.QueryString["chld_id"].ToString() + "&ProductID=" + gvwOrderHeader.SelectedValue.ToString() + "&qty=" + dt.Rows[gvwOrderHeader.SelectedIndex][1].ToString() + "&Edit=0");

        }

        #endregion

        protected void btnReceive_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string ErrMsg = "";
            Hashtable ht = new Hashtable();
            Hashtable orderReqQty = new Hashtable();
            Inventory.ListInventory createinventories = new Inventory.ListInventory();
            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            OrderLine.ListOrderLine orderlineList = new OrderLine.ListOrderLine();

            OrderLine.ListOrderLine orderlineDS = null;
            bool isConcurrent = false;
            bool isValid = false;
            Int64 orderheaderid = 0;
            ProductTransaction.ListProductTransaction issueTrans = new ProductTransaction.ListProductTransaction();

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            //ProductTransaction.ListProductTransaction transList = new ProductTransaction.ListProductTransaction();

            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    if (((CheckBox)gvrow.FindControl("chkSelect")).Checked && ((CheckBox)gvrow.FindControl("chkSelect")).Visible)
                    {
                        HiddenField hdnQty = (HiddenField)gvrow.FindControl("hdnReceiveQty");

                        if (hdnQty.Value != "" && hdnQty.Value != "0")
                        {
                            OrderLine pOrderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));

                            int OrgQty = 0, recQty = 0;

                            orderReqQty.Add(pOrderline.OrderLineID, Convert.ToInt32(hdnQty.Value));

                            if (pOrderline.SubQuantity.HasValue)
                                OrgQty = (int)pOrderline.SubQuantity;

                            recQty = pOrderline.ReceivedSubContractQty;

                            //BOM tmpBom = BOM.GetBOMByID(long.Parse(pOrderline.SubProductSupplimentID.ToString()), long.Parse(pOrderline.ProductSupplimentID.ToString()));
                            //if (tmpBom != null)
                            //{
                            //    double checkvalue = Convert.ToInt32(hdnQty.Value) * 1000000 / tmpBom.Qty;
                            //    checkvalue = checkvalue * 0.000001;
                            //    double check = checkvalue - ((Int32)(Convert.ToInt32(hdnQty.Value) / tmpBom.Qty));
                            //    if (check != 0)
                            //    {
                            //        PopupMsg(pOrderline.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText + " is incorrect in inputing sub quantity!Please correct");
                            //        return;
                            //    }
                            //}
                            if (Convert.ToInt32(hdnQty.Value) <= (OrgQty - recQty))
                            {
                                orderlines.Add(new OrderLine(0, 0, 0, 0, 0, Convert.ToInt32(hdnQty.Value), null, null, ((TextBox)gvrow.FindControl("txtBatchNo")).Text, null, OrderlineStatus.Unloaded.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value), null, null, null, ((TextBox)gvrow.FindControl("txtLotNo")).Text, null, null, null, null, null, null, null, null, null, null));
                                //transList.Add(new ProductTransaction(0, null, Convert.ToInt32(hdnQty.Value), Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Stock_Unloaded), null, this.CurrentWarehouseID, null, null, null));
                                isValid = true;
                            }
                            else
                            {
                                isValid = false;
                                gvrow.ToolTip = "It has been received by another user!";
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                PopupMsg("It has been received by another user!");
                                return;
                            }

                        }
                        else
                        {
                            //isValid = false;
                            gvrow.ToolTip = "Quantity has not inputed!";
                            gvrow.ForeColor = System.Drawing.Color.Red;
                        }
                    }

                }

                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {

                    gvrow.ForeColor = System.Drawing.Color.Black;
                    if (((CheckBox)gvrow.FindControl("chkSelect")).Checked && ((CheckBox)gvrow.FindControl("chkSelect")).Visible)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        //int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        HiddenField hdnQty = (HiddenField)gvrow.FindControl("hdnReceiveQty");
                        Int32 Qty = 0;
                        if (hdnQty.Value != "" && hdnQty.Value != "0")
                        {
                            Qty = Convert.ToInt32(hdnQty.Value);
                        }
                        else
                        {
                            Qty = 0;
                        }

                        OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
                        orderlineList.Add(orderline);

                        string LMID = Globals.GetUniqueKey();
                        Int32 finalQty = (Int32)orderline.SubQuantity;
                        string BatchNo = ((TextBox)gvrow.FindControl("txtBatchNo")).Text.Trim();
                        string LotNo = ((TextBox)gvrow.FindControl("txtLotNo")).Text.Trim();
                        // get location of storage type == subcontract
                        Location.ListLocation loc = (Location.ListLocation)Location.GetLocationsStorageTypeID(11, this.CurrentWarehouseID);
                        long? location;
                        if (loc == null || loc.Count == 0)
                            location = null;
                        else
                            location = loc[0].LocationID;


                        // Inventory Stock Type=13
                        createinventories.Add(new Inventory(LMID, orderline.SubProductSupplimentID, 0, Qty, orderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                                BatchNo, location, 13, null, Globals.GetDate(), InventoryStatus.Received_QCZone.ToString(), this.CurrentWarehouseID,
                                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), LotNo, null));

                        // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                        ProductTransaction ProdTran = new ProductTransaction(0, LMID, Qty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Issue), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                        ProdTran.OrderLineID = orderline.OrderLineID;

                        issueTrans.Add(ProdTran);
                        // ---------------------------------- End Modify ----------------------------------- //
 
                        if (Qty != 0)
                        {
                            if (ht.ContainsKey(SubProductSupplimentID))
                            {
                                //isValid = false;
                                //ErrMsg = "Cannot Process Duplicate items! Please uncheck one of them and process again!";
                                ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + Convert.ToInt32(Qty);
                            }
                            else
                                ht.Add(SubProductSupplimentID, Convert.ToInt32(Qty));
                        }
                    }
                }

                Hashtable htchildqty = new Hashtable();
                if (ht.Count > 0 && isValid != false)
                {
                    foreach (DictionaryEntry item in ht)
                    {
                        //if (Session["ManualPick2#" + item.Key.ToString()] == null)
                        //{
                        foreach (OrderLine order in orderlineList)
                        {
                            if (item.Key.ToString() == order.SubProductSupplimentID.ToString())
                            {
                                int ReqParentQty = 0;
                                foreach (DictionaryEntry orditem in orderReqQty)
                                {
                                    if (orditem.Key.ToString() == order.OrderLineID.ToString())
                                        ReqParentQty = Convert.ToInt32(orditem.Value);
                                }
                                BOM.ListBOM beforeAltbomlist = SubContract.GetBOMsPOLevel1(long.Parse(order.OrderLineID.ToString()));
                                //ALTORDBOM.ListALTORDBOM bomlist = getAfterAltBomList(order.OrderLineID.ToString(), beforeAltbomlist);
                                //if (bomlist.Count > 0)
                                if (beforeAltbomlist.Count > 0)
                                {
                                    //foreach (ALTORDBOM oBom in bomlist)
                                    foreach (BOM oBom in beforeAltbomlist)
                                    {
                                        //Int64 ChildReqQty = oBom.Qty * oBom.AltQty * ReqParentQty;
                                        //Int64 ChildID;
                                        //if (oBom.AltProductID == null)
                                        //    ChildID = oBom.ProductID;
                                        //else
                                        //    ChildID = Convert.ToInt64(oBom.AltProductID);
                                        //int AvailQty = Inventory.GetCurrentAvailableProductStock(ChildID, this.CurrentWarehouseID, false, true);
                                        //int TotalAvailQty = AvailQty;
                                        //int TotalReqQty = Convert.ToInt32(item.Value) * oBom.Qty * oBom.AltQty;

                                        Int64 ChildReqQty = oBom.Qty * ReqParentQty;
                                        Int64 ChildID = oBom.ProductID;
                                        //int AvailQty = Inventory.GetCurrentAvailableProductStock(ChildID, this.CurrentWarehouseID, false, true);
                                        int AvailQty = WMSServiceProxy.GetCurrentDeductableProductStock(ChildID, this.CurrentWarehouseID);
                                        int TotalAvailQty = AvailQty;
                                        int TotalReqQty = Convert.ToInt32(item.Value) * oBom.Qty;

                                        if (htchildqty.ContainsKey(ChildID))
                                            AvailQty = Convert.ToInt32(AvailQty - Convert.ToInt64(htchildqty[ChildID]));

                                        if (AvailQty >= Convert.ToInt32(ChildReqQty))
                                        {
                                            int reqQty = Convert.ToInt32(ChildReqQty);
                                            Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(ChildID, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                                            foreach (Inventory inventory in inventories)
                                            {
                                                Inventory tempInv = inventory;
                                                tempInv.UpdatedBy = 0;
                                                bool breakflag = false;
                                                foreach (Inventory invpending in inventoryList.ToArray())
                                                {
                                                    if (invpending.LMID.ToString() == inventory.LMID.ToString())
                                                    {
                                                        if (invpending.Quantity > 0)
                                                        {
                                                            tempInv = invpending;
                                                            inventoryList.Remove(invpending);
                                                        }
                                                        else
                                                        {
                                                            breakflag = true;
                                                        }
                                                        break;
                                                    }
                                                }
                                                if (breakflag)
                                                    continue;

                                                if (Convert.ToInt32(tempInv.Quantity) >= reqQty)
                                                {
                                                    tempInv.Quantity = Convert.ToInt32(tempInv.Quantity) - reqQty;
                                                    tempInv.UpdatedBy += reqQty;
                                                    //tempInv.ReservedQuantity += reqQty;
                                                    reqQty = 0;
                                                }
                                                else if ((Convert.ToInt32(tempInv.Quantity) < reqQty) && tempInv.Quantity > 0)
                                                {
                                                    //tempInv.ReservedQuantity += (int)tempInv.Quantity;
                                                    reqQty -= Convert.ToInt32(tempInv.Quantity);
                                                    tempInv.UpdatedBy += tempInv.Quantity;
                                                    tempInv.Quantity = 0;
                                                }

                                                inventoryList.Add(tempInv);
                                                if (reqQty == 0)
                                                    break;
                                            }

                                            if (htchildqty.ContainsKey(ChildID))
                                                htchildqty[ChildID] = Convert.ToInt64(htchildqty[ChildID]) + ChildReqQty;
                                            else
                                                htchildqty.Add(Convert.ToInt64(ChildID), Convert.ToInt64(ChildReqQty));

                                            if (reqQty != 0)
                                            {
                                                isValid = false;
                                                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(ChildID);
                                                if (AvailQty >= 0)
                                                    ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + TotalAvailQty.ToString() + " , Required :" + TotalReqQty.ToString();
                                                else
                                                    ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + TotalAvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required :" + TotalReqQty.ToString();
                                                PopupMsg(ErrMsg);
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            isValid = false;
                                            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(ChildID);
                                            if (AvailQty >= 0)
                                                ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + TotalAvailQty.ToString() + " , Required :" + TotalReqQty.ToString();
                                            else
                                                ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + TotalAvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required :" + TotalReqQty.ToString();
                                            PopupMsg(ErrMsg);
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    isValid = false;
                                    ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(item.Key));
                                    ErrMsg = "No Bom in SubContract PO( " + order.PONo.ToString() + ") of " + product.ProductName + " (" + product.ProductID + "), Please Check!!!";
                                    PopupMsg(ErrMsg);
                                    return;
                                }
                                //}
                                //else
                                //    inventoryList.AddRange((Inventory.ListInventory)Session["ManualPick2#" + item.Key.ToString()]);
                            }
                        }
                    }
                }
                else if (!isValid)
                {
                    if (!is1Checked)
                        ErrMsg = "Please select at least one record.";
                    else if (ht.Count == 0)
                        ErrMsg = "No Quantity has been inputed.";
                    PopupMsg(ErrMsg);

                }
                else
                {
                    ErrMsg = "Please select at least one record.";
                }

                DataSet dsGRSubIssue = new DataSet();
                DataTable dtGRSubIssue = new DataTable();
                dtGRSubIssue.Columns.Add("MaterialCodeComponent", typeof(string));
                dtGRSubIssue.Columns.Add("ItemOfNoPO", typeof(Int64));
                dtGRSubIssue.Columns.Add("PONo", typeof(Int64));
                dtGRSubIssue.Columns.Add("OrderLineID", typeof(Int64));
                dtGRSubIssue.Columns.Add("QuantityComponent", typeof(decimal));
                dtGRSubIssue.Columns.Add("StorageLoc", typeof(string));




                if (!isValid)
                {
                    if (!is1Checked)
                        ErrMsg = "Please select at least one record.";
                    else if (ht.Count == 0)
                        ErrMsg = "No Quantity has been inputed.";
                    PopupMsg(ErrMsg);

                }
                else if (!is1Checked)
                {
                    PopupMsg("Please select Items to be picked.");
                }
                else if (isValid && is1Checked)
                {

                    try
                    {
                        TransManager.BeginTransaction();

                        OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                        if (orderheader != null)
                        {

                            Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.PO));

                            OrderHeader newOrder = new OrderHeader(0, seq.SqnceNo.ToString(), orderheader.QNDBOrderNo, Convert.ToDateTime(txtOrderDate.Text), null, orderheader.OrderTypeID,
                                 null, orderheader.CustomerReference, txtDocumentReference.Text, txtExternalReference.Text, txtForwardOrderRef.Text,
                                 orderheader.IsBOM, this.CurrentWarehouseID, orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.SubContractPO), null, null, orderheader.PONo, orderheader.PODocType);

                            if (orderheader.OrderLinesByOrderHeaderID.Count > 0)
                            {
                                foreach (OrderLine line in orderlines)
                                {
                                    for (int k = 0; k < orderheader.OrderLinesByOrderHeaderID.Count; k++)
                                    {
                                        if (Convert.ToInt64(line.ParentID) == orderheader.OrderLinesByOrderHeaderID[k].OrderLineID)
                                        {
                                            line.ProductSupplimentID = orderheader.OrderLinesByOrderHeaderID[k].ProductSupplimentID;
                                            line.Quantity = orderheader.OrderLinesByOrderHeaderID[k].Quantity;
                                            line.SubProductSupplimentID = orderheader.OrderLinesByOrderHeaderID[k].SubProductSupplimentID;
                                            line.SUOM = orderheader.OrderLinesByOrderHeaderID[k].SUOM;
                                            line.UpdatedDate = Globals.GetDate();
                                            line.ShipNo = orderheader.OrderLinesByOrderHeaderID[k].ShipNo;
                                            line.PONo = orderheader.OrderLinesByOrderHeaderID[k].PONo;
                                            line.ItemNoOfPO = orderheader.OrderLinesByOrderHeaderID[k].ItemNoOfPO;
                                            line.IsDelete = orderheader.OrderLinesByOrderHeaderID[k].IsDelete;
                                            line.ItemCat = orderheader.OrderLinesByOrderHeaderID[k].ItemCat;
                                            line.AccCategory = orderheader.OrderLinesByOrderHeaderID[k].AccCategory;
                                            line.StorageLoc = orderheader.OrderLinesByOrderHeaderID[k].StorageLoc;

                                        }
                                    }
                                }
                            }

                            newOrder.OrderLines = orderlines;
                            newOrder.Remarks = orderheader.Remarks;
                            orderheaderid = OrderHeader.InsertOrderHeader(newOrder);
                            seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                            Sequenceno.UpdateSequenceno(seq);

                            //foreach (ProductTransaction trans in transList)
                            //{
                            //    trans.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            //    trans.UpdatedDate = Globals.GetDate();
                            //    trans.OrderHeaderID = orderheader.OrderHeaderID;
                            //    trans.TransactionNo = seq.SqnceNo;

                            //    ProductTransaction.InsertProductTransaction(trans);
                            //}

                            if (OrderHeader.IsOrderCompleted(orderheader.OrderHeaderID))
                                OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                            //else
                            //    OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                        }

                        foreach (Inventory inv in createinventories)
                        {
                            Inventory.InsertInventory(inv);
                        }
                        foreach (ProductTransaction trans in issueTrans)
                        {
                            // Modified by Jay Chung(2011-3-28) for including OrderLineID in Product Transaction
                            WMSServiceProxy.AddProductTransaction(trans, Convert.ToInt32(Globals.LoggedinUserID()));
                            //ProductTransaction.InsertProductTransaction(trans);
                        }
                        foreach (Inventory inv in inventoryList)
                        {
                            int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

                            Inventory.UpdateInventory(inv.LMID, -QtyTaken, 0, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                            
                            ProductTransaction ProdTran = new ProductTransaction(0, inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                              Convert.ToInt32(TransactionType.Stock_Issue), null, this.CurrentWarehouseID,
                              Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                            //ProdTran.OrderLineID = orderLine.OrderLineID;

                            WMSServiceProxy.AddProductTransaction(ProdTran, Convert.ToInt32(Globals.LoggedinUserID()));
                            //ProductTransaction.InsertProductTransaction(ProdTran);
                               
                            // ---------------------------------------- End Modify ---------------------------------- //

                            //ProductTransaction.InsertProductTransaction(inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                            //  Convert.ToInt32(TransactionType.Stock_Issue), null, this.CurrentWarehouseID,
                            //  Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                            inv.Quantity = QtyTaken;
                            inv.UpdatedBy = QtyTaken; // Convert.ToInt32(User.Identity.Name)
                        }


                        foreach (OrderLine order in orderlineList)
                        {
                            int ReqQty = 0;
                            foreach (DictionaryEntry item in orderReqQty)
                            {
                                if (item.Key.ToString() == order.OrderLineID.ToString())
                                    ReqQty = Convert.ToInt32(item.Value);
                            }
                            // added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                            string LMIDParent = "";
                            Int64 ParentID = 0;
                            int ParentQty = 0;
                            foreach (Inventory inv in createinventories)
                            {
                                if (inv.OrderLineID.ToString() == order.OrderLineID.ToString())
                                {
                                    LMIDParent = inv.LMID.ToString();
                                    ParentID = Convert.ToInt64(inv.ProductSupplimentID);
                                    ParentQty = Convert.ToInt32(inv.ReservedQuantity);
                                    break;
                                }
                            }

                            if (LMIDParent == "")
                            {
                                PopupMsg("Error: Please contract MIS!");
                                TransManager.RoleBackTransaction();
                                return;
                            }
                            //--------------------------------------------------------------------------------------
                            BOM.ListBOM beforeAltbomlist = SubContract.GetBOMsPOLevel1(long.Parse(order.OrderLineID.ToString()));
                            //ALTORDBOM.ListALTORDBOM bomlist = getAfterAltBomList(order.OrderLineID.ToString(), beforeAltbomlist);
                            //foreach (ALTORDBOM oBom in bomlist)                            
                            foreach (BOM oBom in beforeAltbomlist)
                            {
                                LMIDLink1.ListLMIDLink1 ListLMIDLink1 = new LMIDLink1.ListLMIDLink1();

                                StringBuilder lmidList = new StringBuilder();
                                //int ReqBomQty = ReqQty * oBom.Qty * oBom.AltQty;
                                //int UpdReqBomQty = ReqQty * oBom.Qty * oBom.AltQty;
                                //Int64 ProductID4Inv;
                                //if (oBom.AltProductID == null)
                                //    ProductID4Inv = oBom.ProductID;
                                //else
                                //    ProductID4Inv = Convert.ToInt64(oBom.AltProductID);
                                int ReqBomQty = ReqQty * oBom.Qty;
                                int UpdReqBomQty = ReqQty * oBom.Qty;
                                Int64 ProductID4Inv = ProductID4Inv = oBom.ProductID;
                                SubContractSubProduct subContractUpdate = SubContractSubProduct.GetSubContractSubProductOrderLineByID(long.Parse(order.OrderLineID.ToString()), oBom.ProductID);

                                bool isFirstLMID = true;
                                if (subContractUpdate.OutSubProdDesc != null)
                                    if (subContractUpdate.OutSubProdDesc.Trim() != "")
                                        isFirstLMID = false;
                                for (int k = 0; k < inventoryList.Count; k++)
                                {
                                    if ((int)inventoryList[k].Quantity > 0 && (Int64)inventoryList[k].ProductSupplimentID == ProductID4Inv)
                                    {
                                        //added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                                        LMIDLink1 LMIDLink1 = new LMIDLink1();
                                        LMIDLink1.OrderHeaderID = Convert.ToInt64(subContractUpdate.OrderHeaderID);
                                        LMIDLink1.OrderLineID = Convert.ToInt64(subContractUpdate.OrderLineID);
                                        if (string.IsNullOrEmpty(subContractUpdate.PONo))
                                            LMIDLink1.PONo = null;
                                        else
                                            LMIDLink1.PONo = decimal.Parse(subContractUpdate.PONo);
                                        LMIDLink1.ItemNoOfPO = subContractUpdate.ItemNoOfPO;
                                        LMIDLink1.LMIDParent = LMIDParent;
                                        LMIDLink1.ParentID = ParentID;
                                        LMIDLink1.ParentQty = ParentQty;
                                        LMIDLink1.ChildID = oBom.ProductID;
                                        LMIDLink1.BomQty = oBom.Qty;
                                        LMIDLink1.AltBomQty = 1;
                                        //LMIDLink1.AltBomQty = oBom.AltQty;
                                        //-------------------------------------------------------------
                                        int QtyTaken = (int)inventoryList[k].Quantity;
                                        if (QtyTaken >= ReqBomQty)
                                        {
                                            if (isFirstLMID)
                                            {
                                                lmidList.Append(inventoryList[k].LMID + "#" + ReqBomQty.ToString());
                                                isFirstLMID = false;
                                            }
                                            else
                                            {
                                                lmidList.Append("$" + inventoryList[k].LMID + "#" + ReqBomQty.ToString());
                                            }

                                            QtyTaken = QtyTaken - ReqBomQty;
                                            inventoryList[k].Quantity = QtyTaken;
                                            LMIDLink1.AltChildID = null;
                                            LMIDLink1.LMIDAltChild = null;
                                            LMIDLink1.AltChildQty = null;
                                            LMIDLink1.LMIDChild = inventoryList[k].LMID.ToString();
                                            LMIDLink1.ChildQty = ReqBomQty;
                                            //added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                                            //if (oBom.AltProductID == null)
                                            //{
                                            //    LMIDLink1.AltChildID = null;
                                            //    LMIDLink1.LMIDAltChild = null;
                                            //    LMIDLink1.AltChildQty = null;
                                            //    LMIDLink1.LMIDChild = inventoryList[k].LMID.ToString();
                                            //    LMIDLink1.ChildQty = ReqBomQty;
                                            //}
                                            //else
                                            //{
                                            //    LMIDLink1.AltChildID = oBom.AltProductID;
                                            //    LMIDLink1.LMIDAltChild = inventoryList[k].LMID.ToString();
                                            //    LMIDLink1.AltChildQty = ReqBomQty;
                                            //    LMIDLink1.LMIDChild = null;
                                            //    LMIDLink1.ChildQty = null;
                                            //}
                                            k = inventoryList.Count;

                                            //---------------------------------------------------------------
                                        }
                                        else
                                        {
                                            if (isFirstLMID)
                                            {
                                                lmidList.Append(inventoryList[k].LMID + "#" + QtyTaken.ToString());
                                                isFirstLMID = false;
                                            }
                                            else
                                            {
                                                lmidList.Append("$" + inventoryList[k].LMID + "#" + QtyTaken.ToString());
                                            }

                                            ReqBomQty = ReqBomQty - QtyTaken;
                                            inventoryList[k].Quantity = 0;
                                            //added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                                            LMIDLink1.AltChildID = null;
                                            LMIDLink1.LMIDAltChild = null;
                                            LMIDLink1.AltChildQty = null;
                                            LMIDLink1.LMIDChild = inventoryList[k].LMID.ToString();
                                            LMIDLink1.ChildQty = QtyTaken;

                                            //if (oBom.AltProductID == null)
                                            //{
                                            //    LMIDLink1.AltChildID = null;
                                            //    LMIDLink1.LMIDAltChild = null;
                                            //    LMIDLink1.AltChildQty = null;
                                            //    LMIDLink1.LMIDChild = inventoryList[k].LMID.ToString();
                                            //    LMIDLink1.ChildQty = QtyTaken;
                                            //}
                                            //else
                                            //{
                                            //    LMIDLink1.AltChildID = oBom.AltProductID;
                                            //    LMIDLink1.LMIDAltChild = inventoryList[k].LMID.ToString();
                                            //    LMIDLink1.AltChildQty = QtyTaken;
                                            //    LMIDLink1.LMIDChild = null;
                                            //    LMIDLink1.ChildQty = null;
                                            //}
                                            //---------------------------------------------------------------
                                            if (ReqBomQty == 0)
                                                k = inventoryList.Count;

                                        }
                                        ListLMIDLink1.Add(LMIDLink1);
                                    }
                                }

                                subContractUpdate.SubProdRecIssueQty += UpdReqBomQty;
                                subContractUpdate.UpdateUser = Convert.ToInt32(User.Identity.Name);
                                subContractUpdate.UpdateDate = Globals.GetDate();
                                if (subContractUpdate.OutSubProdDesc == null)
                                    subContractUpdate.OutSubProdDesc = lmidList.ToString();
                                else
                                    subContractUpdate.OutSubProdDesc = subContractUpdate.OutSubProdDesc + lmidList.ToString();

                                //added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                                foreach (LMIDLink1 tmpLMIDLink1 in ListLMIDLink1)
                                {
                                    // insert data here
                                    LMIDLink1.InsertLMIDLink1(tmpLMIDLink1);
                                }
                                //-------------------------------------------------------

                                SubContractSubProduct.UpdateSubContractSubProductOrderLine1(subContractUpdate.OrderLineID,
                                    subContractUpdate.OrderHeaderID, subContractUpdate.PONo, subContractUpdate.ItemNoOfPO,
                                    subContractUpdate.SubProductID, subContractUpdate.SubProdReqQty, subContractUpdate.SubProdRecQty,
                                    subContractUpdate.OutSubProdDesc, subContractUpdate.CreateUser,
                                    subContractUpdate.CreateDate, subContractUpdate.UpdateUser, subContractUpdate.UpdateDate,
                                    subContractUpdate.IsActive, null, 1);

                                //SubContractSubProduct.UpdateSubContractSubProductOrderLine1(subContractUpdate.OrderLineID,
                                //    subContractUpdate.OrderHeaderID, subContractUpdate.PONo, subContractUpdate.ItemNoOfPO,
                                //    subContractUpdate.SubProductID, subContractUpdate.SubProdReqQty, subContractUpdate.SubProdRecQty,
                                //    subContractUpdate.OutSubProdDesc, subContractUpdate.CreateUser,
                                //    subContractUpdate.CreateDate, subContractUpdate.UpdateUser, subContractUpdate.UpdateDate,
                                //    subContractUpdate.IsActive, oBom.AltProductID, oBom.AltQty);
                                OrderLine order1 = OrderLine.GetOrderLineByID(long.Parse(subContractUpdate.OrderLineID.ToString()));
                                ProductSuppliment subprod = ProductSuppliment.GetProductSupplimentByID(long.Parse(ProductID4Inv.ToString()));
                                //(new SOMSWebService.Service()).wsProcessGoodsReceiptForComponentIssue(Convert.ToInt64(subContractUpdate.PONo),
                                //    subContractUpdate.OrderHeaderID, subContractUpdate.OrderLineID, Convert.ToInt64(subprod.ProductID), 
                                //    subprod.ProductSupplimentID, Convert.ToInt32(subContractUpdate.ItemNoOfPO), UpdReqBomQty, order1.StorageLoc);

                                DataRow dr = dtGRSubIssue.NewRow();
                                dr["MaterialCodeComponent"] = subprod.ProductID.ToString().Trim();
                                dr["ItemOfNoPO"] = order1.ItemNoOfPO;
                                dr["PONo"] = order1.PONo;
                                dr["OrderLineID"] = order1.OrderLineID;
                                dr["QuantityComponent"] = UpdReqBomQty;
                                dr["StorageLoc"] = order1.StorageLoc;
                                dtGRSubIssue.Rows.Add(dr);
                                //OrderLine.InsertSAP_GoodsReceive_SubConIssue("541", long.Parse(subContractUpdate.PONo.ToString()), subContractUpdate.OrderHeaderID,
                                //    subContractUpdate.OrderLineID, long.Parse(subprod.ProductID.ToString()), subprod.ProductSupplimentID,
                                //    Convert.ToInt32(subContractUpdate.ItemNoOfPO), UpdReqBomQty, order1.StorageLoc, null);

                            }
                        }

                        dsGRSubIssue.Tables.Add(dtGRSubIssue);
                        try
                        {
                            DataSet QNDS = new DataSet();
                            SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                            if (dsGRSubIssue.Tables[0].Rows.Count > 0)
                            {
                                QNDS = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 541, dsGRSubIssue, Convert.ToInt64(Globals.LoggedinUserID()));
                                base.errorlogofSOMS(QNDS);
                            }
                        }
                        catch (Exception ex)
                        {
                            PopupMsg(ex.Message);
                            base.ExceptionError(ex);
                        }


                        foreach (DictionaryEntry item in ht)
                        {
                            Session["ManualPick2"] = null;
                            if (Session["ManualPick2#" + item.Key.ToString()] != null)
                            {
                                Session.Remove("ManualPick2#" + item.Key.ToString());
                            }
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

                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);
                    this.DivOrderLine.Visible = false;
                }

            }
        }
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Repeater rpt = (Repeater)e.Row.FindControl("rptUOM");
                OrderLine orderline = e.Row.DataItem as OrderLine;
                rpt.DataSource = orderline.ProductSupplimentBySubProductSupplimentID.ProductUOMList;
                rpt.DataBind();

                //if (Request.QueryString["flag"] != null)
                //{
                string productid = DataBinder.Eval(e.Row.DataItem, "SubProductSupplimentID").ToString();
                BOM.ListBOM bomlist = SubContract.GetBOMsPOLevel1(long.Parse(DataBinder.Eval(e.Row.DataItem, "OrderLineID").ToString()));
                if (bomlist != null)
                {
                    ((GridView)e.Row.FindControl("gvwComponent")).DataSource = bomlist;
                    ((GridView)e.Row.FindControl("gvwComponent")).DataBind();
                }
                if (Session["ManualPick2#" + productid] != null)
                {
                    Inventory.ListInventory temp = new Inventory.ListInventory();
                    int Qty = 0;
                    temp = (Inventory.ListInventory)Session["ManualPick2#" + productid];
                    ((GridView)e.Row.FindControl("gvwInventory")).DataSource = temp;
                    ((GridView)e.Row.FindControl("gvwInventory")).DataBind();

                    foreach (Inventory inv in temp)
                    {
                        Qty += Convert.ToInt32(inv.UpdatedBy);
                    }

                    //Only one item exist in rpt.items Count, otherwise not work!!!
                    foreach (RepeaterItem item in rpt.Items)
                    {
                        System.Web.UI.WebControls.TextBox txt = (System.Web.UI.WebControls.TextBox)item.FindControl("txtQuantity");
                        txt.Text = Qty.ToString();
                        Page.RegisterStartupScript("starScript" + txt.ClientID.ToString(), "<script language=JavaScript>calculate('" + txt.ClientID + "');</script>");

                    }
                    ((Panel)e.Row.FindControl("panelGrid")).Visible = ((GridView)e.Row.FindControl("gvwInventory")).Rows.Count > 0;

                    //if (((GridView)e.Row.FindControl("gvwInventory")).Rows.Count > 0)
                    //{
                    //    ((Button)e.Row.FindControl("btnManualPick")).OnClientClick = "return HideShow('" + ((Panel)e.Row.FindControl("panelGrid")).ClientID + "')";
                    //}
                }
                //}
            }
        }

        protected void rptUOM_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            //{
            //    string productid = ((HiddenField)e.Item.FindControl("hdnSubProdID")).Value.ToString();
            //    Inventory.ListInventory temp = new Inventory.ListInventory();
            //    int Qty = 0;
            //    temp = (Inventory.ListInventory)Session["ManualPick2#" + productid];
            //    foreach (Inventory inv in temp)
            //    {
            //        Qty += Convert.ToInt32(inv.UpdatedBy);
            //    }
            //    ((TextBox)e.Item.FindControl("txtQuantity")).Text = Qty.ToString();
            //}
        }

        protected void gvwInventory_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwInventory_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwComponent_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwComponent_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwComponent_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwComponent_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                BOM oBom = e.Row.DataItem as BOM;
                //ALTBOM.ListALTBOM oAltBomList = ALTBOM.GetALTBOMsAssemblyID(oBom.ProductID);
                ((DropDownList)e.Row.FindControl("ddlAltProduct")).Items[0].Text = "Not Available";

                //if (oAltBomList != null && oAltBomList.Count > 0)
                //{
                //    ((DropDownList)e.Row.FindControl("ddlAltProduct")).DataSource = oAltBomList;
                //    ((DropDownList)e.Row.FindControl("ddlAltProduct")).DataBind();
                //    GridViewRow gvwOrderLineRow = e.Row.Parent.Parent.Parent.Parent.Parent as GridViewRow;

                //    long orderlineid = long.Parse(((HiddenField)gvwOrderLineRow.FindControl("hdnOrderLineID")).Value.ToString());   // need to assign to orderlineid by raymond chiu on 2010-03-24

                //    ALTPOBOM.ListALTPOBOM altpobom1 = SubContractSubProduct.GetAltBomByOrderlineID(orderlineid);
                //    foreach (ALTPOBOM altpobom2 in altpobom1)
                //    {
                //        if (altpobom2.ProductID == oBom.ProductID)
                //        {
                //            if (altpobom2.AltProductID != null)
                //                ((DropDownList)e.Row.FindControl("ddlAltProduct")).SelectedValue = altpobom2.AltProductID.ToString();
                //            break;
                //        }
                //    }
                //}
                //else
                //{
                //    ((DropDownList)e.Row.FindControl("ddlAltProduct")).Items[0].Text = "Not Available";
                //}

            }

        }

        //protected ALTORDBOM.ListALTORDBOM getAfterAltBomList(string orderlineid, BOM.ListBOM beforeAltbomlist)
        //{

        //    ALTORDBOM.ListALTORDBOM oAltBom = new ALTORDBOM.ListALTORDBOM();
        //    foreach (BOM temp in beforeAltbomlist)
        //    {
        //        ALTORDBOM a = new ALTORDBOM();
        //        a.ProductID = temp.ProductID;
        //        a.AssemblyID = temp.AssemblyID;
        //        a.Qty = temp.Qty;
        //        a.RootQty = temp.RootQty;
        //        a.Level = temp.Level;
        //        a.Path = temp.Path;
        //        a.UpdatedDate = temp.UpdatedDate;
        //        a.AltQty = 1;
        //        a.AltProductID = null;
        //        oAltBom.Add(a);
        //    }

        //    foreach (GridViewRow gvrow in gvwOrderLine.Rows)
        //    {
        //        string hdnorderlineid = ((HiddenField)gvrow.FindControl("hdnOrderLineID")).Value.ToString();

        //        if (hdnorderlineid == orderlineid)
        //        {
        //            foreach (ALTORDBOM oBom in oAltBom)
        //            {
        //                GridView Component = ((GridView)gvrow.FindControl("gvwComponent"));
        //                foreach (GridViewRow orow in Component.Rows)
        //                {
        //                    if (oBom.ProductID == long.Parse(((HiddenField)orow.FindControl("hdnAssemblyID")).Value.ToString()))
        //                    {
        //                        if (((DropDownList)orow.FindControl("ddlAltProduct")).SelectedValue != "")
        //                        {
        //                            long newID = long.Parse(((DropDownList)orow.FindControl("ddlAltProduct")).SelectedValue.ToString());
        //                            ALTBOM getQtyBom = ALTBOM.GetALTBOMByID(newID, oBom.ProductID);
        //                            oBom.AltProductID = newID;
        //                            oBom.AltQty = getQtyBom.Qty;
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    return oAltBom;
        //}

        // Added by Jay Chung(2011-3-15)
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

                return proxy;
            }
        }
    }
}