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

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_POReturned : AdminBasePage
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
                            if ((int)order.SubOrderType == Convert.ToInt32(SubOrderType.ReturnPO))
                            {
                                txtDocumentReference.Text = order.DocumentReference;
                                txtExternalReference.Text = order.ExternalReference;
                                txtForwardOrderRef.Text = order.ForwardOrderRef;
                            }
                        }
                    }
                }
            }
            base.Page_Load(sender, e);
        }
        public string ViewShip(string OrderlineID)
        {
            return String.Format(@"return ViewShip('{0}');", OrderlineID.ToString());
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("POReturnList.aspx");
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

        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderLine_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        #endregion

        protected void btnReceive_Click(object sender, EventArgs e)
        {
            bool IsValid = false;
            Int64 orderheaderid = 0;
            Hashtable ht = new Hashtable();
            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            string ErrMsg = "";

            DataSet dsReturnPO = new DataSet();
            DataTable dtReturnPO = new DataTable();
            dtReturnPO.Columns.Add("PONo", typeof(Int64));
            dtReturnPO.Columns.Add("OrderLineID", typeof(Int64));
            dtReturnPO.Columns.Add("MaterialCodeFG", typeof(string));
            dtReturnPO.Columns.Add("ItemOfNoPO", typeof(Int64));
            dtReturnPO.Columns.Add("QuantityFG", typeof(Int64));
            dtReturnPO.Columns.Add("StorageLoc", typeof(string));
            dtReturnPO.Columns.Add("MaterialCodeComponent", typeof(string));
            dtReturnPO.Columns.Add("QuantityComponent", typeof(Int64));

            if (Request.QueryString["vikatakavi"] != null)
            {
                OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
                ProductTransaction.ListProductTransaction transList = new ProductTransaction.ListProductTransaction();

                if (gvwOrderLine.Rows.Count > 0)
                {
                    foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                    {
                        HiddenField hdnQty = (HiddenField)gvrow.FindControl("hdnReceiveQty");

                        if (hdnQty.Value != "" && hdnQty.Value != "0")
                        {
                            OrderLine pOrderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));

                            int OrgQty = 0, recQty = 0;

                            if (pOrderline.SubQuantity.HasValue)
                                OrgQty = (int)pOrderline.SubQuantity;

                            recQty = pOrderline.ReceivedQty;

                            if (Convert.ToInt32(hdnQty.Value) <= (OrgQty - recQty))
                            {
                                orderlines.Add(new OrderLine(0, 0, 0, 0, 0, Convert.ToInt32(hdnQty.Value), null, null, ((TextBox)gvrow.FindControl("txtBatchNo")).Text, null, OrderlineStatus.Returned.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value), null, null, null, ((TextBox)gvrow.FindControl("txtLotNo")).Text, null, null, null, null, null, null, null, null, null,null));
                                //transList.Add(new ProductTransaction(0, null, Convert.ToInt32(hdnQty.Value), Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Stock_Returned), null, this.CurrentWarehouseID, null, null, null));
                                IsValid = true;
                                if (ht.ContainsKey(pOrderline.SubProductSupplimentID))
                                {
                                    ht[pOrderline.SubProductSupplimentID] = Convert.ToInt32(ht[pOrderline.SubProductSupplimentID]) + Convert.ToInt32(hdnQty.Value);
                                }
                                else
                                    ht.Add(pOrderline.SubProductSupplimentID, Convert.ToInt32(hdnQty.Value));

                            }
                            else
                            {
                                IsValid = false;
                                gvrow.ToolTip = "It has been returned by another user!";
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                PopupMsg("It has been returned by another user!");
                                return;
                            }
                        }
                        //else
                        //    IsValid = false;
                    }
                }
                //else
                //    IsValid = false;

                if (ht.Count > 0 && IsValid != false)
                {
                    foreach (DictionaryEntry item in ht)
                    {
                        //int AvailQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(item.Key), this.CurrentWarehouseID, false, true);
                        int AvailQty = WMSServiceProxy.GetCurrentDeductableProductStock(Convert.ToInt64(item.Key), this.CurrentWarehouseID);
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
                                    //tempInv.ReservedQuantity += reqQty;
                                    reqQty = 0;
                                }
                                else if ((Convert.ToInt32(inventory.Quantity) < reqQty) && inventory.Quantity > 0)
                                {
                                    //tempInv.ReservedQuantity += (int)tempInv.Quantity;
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
                            IsValid = false;
                            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(item.Key));
                            if (AvailQty >= 0)
                                ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " , Required :" + item.Value.ToString();
                            else
                                ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required :" + item.Value.ToString();
                            break;
                        }
                    }
                }


                if (IsValid)
                {
                    OrderHeader order = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                    if (order != null)
                    {
                        try
                        {
                            TransManager.BeginTransaction();

                            Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.PO));


                            OrderHeader newOrder = new OrderHeader(0, seq.SqnceNo.ToString(), order.QNDBOrderNo, Convert.ToDateTime(txtOrderDate.Text), null, order.OrderTypeID,
                                 null, order.CustomerReference, txtDocumentReference.Text, txtExternalReference.Text, txtForwardOrderRef.Text,
                                 order.IsBOM, this.CurrentWarehouseID, order.OrderHeaderID, Convert.ToByte(OrderStatus.Returned), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, order.SubOrderType, null, null, order.PONo, order.PODocType);

                            if (order.OrderLinesByOrderHeaderID.Count > 0)
                            {
                                foreach (OrderLine line in orderlines)
                                {
                                    for (int k = 0; k < order.OrderLinesByOrderHeaderID.Count; k++)
                                    {
                                        if (Convert.ToInt64(line.ParentID) == order.OrderLinesByOrderHeaderID[k].OrderLineID)
                                        {
                                            line.ProductSupplimentID = order.OrderLinesByOrderHeaderID[k].ProductSupplimentID;
                                            line.Quantity = order.OrderLinesByOrderHeaderID[k].Quantity;
                                            line.SubProductSupplimentID = order.OrderLinesByOrderHeaderID[k].SubProductSupplimentID;
                                            line.SUOM = order.OrderLinesByOrderHeaderID[k].SUOM;
                                            line.UpdatedDate = Globals.GetDate();
                                            line.ShipNo = order.OrderLinesByOrderHeaderID[k].ShipNo;
                                            line.PONo = order.OrderLinesByOrderHeaderID[k].PONo;
                                            line.ItemNoOfPO = order.OrderLinesByOrderHeaderID[k].ItemNoOfPO;
                                            line.IsDelete = order.OrderLinesByOrderHeaderID[k].IsDelete;
                                            line.ItemCat = order.OrderLinesByOrderHeaderID[k].ItemCat;
                                            line.AccCategory = order.OrderLinesByOrderHeaderID[k].AccCategory;
                                            line.StorageLoc = order.OrderLinesByOrderHeaderID[k].StorageLoc;

                                            
                                        }
                                    }
                                }
                            }

                            newOrder.OrderLines = orderlines;
                            newOrder.Remarks = order.Remarks;
                            orderheaderid = OrderHeader.InsertOrderHeader(newOrder);
                            seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                            Sequenceno.UpdateSequenceno(seq);

                            OrderLine.ListOrderLine orderlinesbyheader = OrderLine.GetOrderLinesOrderHeaderID(orderheaderid);
                            //Inventory.ListInventory returninvlist=new Inventory.ListInventory();
                            Inventory.ListInventory updateinvlist = new Inventory.ListInventory();
                            foreach (Inventory invupd in inventoryList)
                            {
                                Inventory temp = invupd.Clone();
                                temp.ProductSupplimentByProductSupplimentID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductSupplimentID));
                                updateinvlist.Add(temp);
                            }

                            foreach (OrderLine tempord in orderlines)
                            {
                                foreach (OrderLine realorder in orderlinesbyheader)
                                {
                                    if (realorder.ParentID == tempord.ParentID)
                                    {
                                        DataRow dr = dtReturnPO.NewRow();
                                        dr["PONo"] = realorder.PONo;
                                        dr["OrderLineID"] = realorder.OrderLineID;
                                        ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(realorder.SubProductSupplimentID));
                                        dr["MaterialCodeFG"] = prod.ProductID.ToString().Trim();
                                        dr["ItemOfNoPO"] = realorder.ItemNoOfPO;
                                        dr["QuantityFG"] = realorder.SubQuantity;
                                        dr["StorageLoc"] = realorder.StorageLoc;
                                        dr["MaterialCodeComponent"] = "0";
                                        dr["QuantityComponent"] = 0;
                                        dtReturnPO.Rows.Add(dr);

                                        // substract qty from inventory here
                                        //realorder.SubQuantity, realorder.OrderLineID, realorder.SubProductSupplimentID
                                        int reqQty = Convert.ToInt32(realorder.SubQuantity);
                                        string sLMID = "";
                                        foreach (Inventory retinv in inventoryList)
                                        {
                                            if (retinv.ProductSupplimentID == realorder.SubProductSupplimentID && retinv.UpdatedBy > 0)
                                            {
                                                if (retinv.UpdatedBy >= reqQty)
                                                {
                                                    retinv.UpdatedBy -= reqQty;
                                                    if (sLMID == "")
                                                        sLMID += retinv.LMID.ToString() + "#" + reqQty.ToString();
                                                    else
                                                        sLMID += "$" + retinv.LMID.ToString() + "#" + reqQty.ToString();
                                                    //returninvlist.Add(new Inventory(retinv.LMID, realorder.SubProductSupplimentID, reqQty, 0, realorder.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                                                    //retinv.BatchNo, retinv.location, 6, null, Globals.GetDate(), InventoryStatus.Returned.ToString(), this.CurrentWarehouseID,
                                                    //Convert.ToInt32(User.Identity.Name), Globals.GetDate(), realorder.OrderLineID, Convert.ToInt64(Session["AuditID"]), retinv.LotNo, null));
                                                    //transList.Add(new ProductTransaction(0, null, reqQty, Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.POReturned), null, this.CurrentWarehouseID, null, null, null));
                                                    reqQty = 0;
                                                    
                                                }
                                                else
                                                {
                                                     if (sLMID == "")
                                                        sLMID += retinv.LMID.ToString() + "#" + retinv.UpdatedBy.ToString();
                                                    else
                                                        sLMID += "$" + retinv.LMID.ToString() + "#" + retinv.UpdatedBy.ToString();
                                                    //returninvlist.Add(new Inventory(retinv.LMID, realorder.SubProductSupplimentID, retinv.UpdatedBy, 0, realorder.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                                                    //retinv.BatchNo, retinv.location, 6, null, Globals.GetDate(), InventoryStatus.Returned.ToString(), this.CurrentWarehouseID,
                                                    //Convert.ToInt32(User.Identity.Name), Globals.GetDate(), realorder.OrderLineID, Convert.ToInt64(Session["AuditID"]), retinv.LotNo, null));
                                                    //transList.Add(new ProductTransaction(0, null, retinv.UpdatedBy, Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.POReturned), null, this.CurrentWarehouseID, null, null, null));
                                                    reqQty -= Convert.ToInt32(retinv.UpdatedBy);
                                                    retinv.UpdatedBy = 0;
                                                   
                                                }
                                                if (reqQty == 0)
                                                    break;
                                            }

                                        }
                                        realorder.Description = sLMID;
                                        break;
                                    }
                                }
                            }

                            dsReturnPO.Tables.Add(dtReturnPO);
                            try
                            {
                                DataSet QNDS = new DataSet();
                                SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                                if (dsReturnPO.Tables[0].Rows.Count > 0)
                                {
                                    QNDS = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 161, dsReturnPO, Convert.ToInt64(Globals.LoggedinUserID()));
                                    base.errorlogofSOMS(QNDS);
                                }
                            }
                            catch (Exception ex)
                            {
                                PopupMsg(ex.Message);
                                base.ExceptionError(ex);
                            }
                            //foreach (Inventory inv in returninvlist)
                            //{
                            //	Inventory.InsertInventory(inv);
                            //}
                            foreach (Inventory inv in updateinvlist)
                            {
                                int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

                                Inventory.UpdateInventory(inv.LMID, -QtyTaken, 0, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                                // Modified by Jay Chung(2011-3-10) for including OrderLineID in Product Transaction
                                foreach (OrderLine orderline in orderlinesbyheader)
                                {
                                    if (inv.ProductSupplimentID == orderline.ProductSupplimentID)
                                    {
                                        ProductTransaction ProdTran = new ProductTransaction(0, inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                                          Convert.ToInt32(TransactionType.POReturned), null, this.CurrentWarehouseID,
                                          Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                                        ProdTran.OrderLineID = orderline.OrderLineID;

                                        transList.Add(ProdTran);
                                    }
                                }
                                // --------------------------------- End Modify ---------------------------------- //

                                inv.Quantity = QtyTaken;
                                inv.UpdatedBy = QtyTaken; // Convert.ToInt32(User.Identity.Name)
                            }
                            foreach (OrderLine orderupd in orderlinesbyheader)
                            {

                                OrderLine.UpdateOrderLine(orderupd);
                            }
                            foreach (ProductTransaction trans in transList)
                            {
                                trans.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                trans.UpdatedDate = Globals.GetDate();
                                trans.OrderHeaderID = order.OrderHeaderID;
                                trans.TransactionNo = seq.SqnceNo;

                                // Modified by Jay Chung(2011-3-24) for including OrderLineID in Product Transaction
                                WMSServiceProxy.AddProductTransaction(trans, Convert.ToInt32(Globals.LoggedinUserID()));
                                //ProductTransaction.InsertProductTransaction(trans);
                            }

                            if (OrderHeader.IsOrderCompleted(order.OrderHeaderID))
                                OrderHeader.UpdateOrderHeader(order.OrderHeaderID, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                            //else
                            //    OrderHeader.UpdateOrderHeader(order.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            Session["CurrentPickList"] = updateinvlist;

                            TransManager.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            PopupMsg(ex.Message);
                            TransManager.RoleBackTransaction();
                            return;
                        }
                        /////scope.Complete();
                        /////}

                    }
                }
            }

            if (IsValid)
            {
                gvwOrderHeader.DataBind();
                gvwOrderLine.DataBind();

                txtOrderDate.Text = "";
                txtDocumentReference.Text = "";
                txtExternalReference.Text = "";
                txtForwardOrderRef.Text = "";

                // Context.Response.Redirect("PendingPOs.aspx?flag=11&vikatakavi=" + orderheaderid.ToString() );
                Context.Response.Redirect("POReturnList.aspx?flag=11&vikatakavi=" + orderheaderid.ToString());
                
                // PopupMsg("Items " + ((Button)sender).Text + " Successfully.");
            }
            else
            {
                if (ErrMsg == "")
                    PopupMsg("Please enter the quantity to be returned.");
                else
                    PopupMsg(ErrMsg);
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

            }
        }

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