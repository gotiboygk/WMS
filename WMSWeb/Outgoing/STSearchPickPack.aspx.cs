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
using System.Transactions;
using System.Text;
using QI.BLL.WMS;
using QI.WS;
using QI;
using Excel;
using QI.BLL.Inventory;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_Picking_goods : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;

        QI.BLL.Inventory.Courier.ListCourier courierlist = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["vikatakavi"] != null)
            {
                if (Request.QueryString["vikatakavi"].ToString() == "2002")
                {
                    btnPackConfirm.Visible = true;
                    btnPickConfirm.Visible = false;
                }
                else
                {
                    btnPackConfirm.Visible = false;
                    btnPickConfirm.Visible = true;
                }
            }

            if (btnPackConfirm.Visible) btnPackConfirm.Visible = this.IsInRole(Modules.ST_Packing, AccessLevel.WriteAccess);
            if (btnPickConfirm.Visible) btnPickConfirm.Visible = this.IsInRole(Modules.ST_Picking, AccessLevel.WriteAccess);


            if (!Page.IsPostBack)
            {

                txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                if (txtBatchNo.Text.Length > 30)
                    txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;
                // Page.EnableEventValidation = true;

                ddlPackingType.Visible = Request.QueryString["vikatakavi"].ToString() == "2002";
                lblPackingType.Visible = ddlPackingType.Visible;
                if (ddlPackingType.Visible)
                {
                    courierlist = Courier.GetCouriers();
                    foreach (Courier courier in courierlist)
                    {
                        ddlBulkCourier.Items.Add(new ListItem(courier.Fullname, courier.ID));
                    }
                }
            }
            lblMsg.Text = "";
            base.Page_Load(sender, e);

            if (Page.IsPostBack)
                return;

            //ddlCustomKitBatch.DataSource = WMSServiceProxy.GetCustomKitFGTransDailySeqID(Globals.LoggedinUserID(), CurrentWarehouseID, null);
            //ddlCustomKitBatch.DataBind();
            var dsTemp = WMSServiceProxy.wsGetOutstandingCustomKitForOutgoingStock(Globals.LoggedinUserID().Value, CurrentWarehouseID, 0);
            ddlCustomKitBatch.DataSource = dsTemp;
            ddlCustomKitBatch.DataBind();
        }

        protected void ddlPackingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlBulkCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 2;

            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            {
                DropDownList ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
                ddlCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
            }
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

        protected void chkCustomKit_CheckedChanged(object sender, EventArgs e)
        {
            var chkCustomKit = sender as CheckBox;
            if (chkCustomKit == null)
                return;

            var gvr = chkCustomKit.Parent.Parent as GridViewRow;
            if (gvr == null)
                return;

            //GridViewRow gvr = (GridViewRow)((CheckBox)sender).Parent.Parent.Parent.Parent;

            Panel pnlKitDate = (Panel)gvr.FindControl("pnlKitDate");
            DropDownList ddlBomLotID = (DropDownList)gvr.FindControl("ddlBomLotID");

            var hdnProdID = gvr.FindControl("hdnProdID") as HiddenField;
            if (hdnProdID == null)
                return;

            var prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(hdnProdID.Value));
            if (chkCustomKit.Checked)
            {
                //ddlBomLotID.DataSource = Location.GetLocationsStorageTypeID(Convert.ToInt32(ddlProdType.SelectedValue), this.CurrentWarehouseID);
                //ddlBomLotID.DataSource = WMSServiceProxy.GetCustomBOMLotIDByAssemblyID(Convert.ToInt64(lblProdCode.Text), string.Empty);

                // Need to change
                //ddlBomLotID.DataSource = WMSServiceProxy.GetCustomBOMLotIDByAssemblyID(Convert.ToInt64(ProductSuppliment.GetProductSupplimentByCode(lblProdCode.Text).ProductSupplimentID), string.Empty).Tables[0];
                long prodSuppID = Convert.ToInt64(hdnProdID.Value);

                //var dtTemp = WMSServiceProxy.GetCustomKitFGTransDailySeqID(Globals.LoggedinUserID(), CurrentWarehouseID, prodSuppID);
                var dsTemp = WMSServiceProxy.wsGetOutstandingCustomKitForOutgoingStock(Globals.LoggedinUserID().Value, CurrentWarehouseID, prodSuppID);

                if (dsTemp != null && dsTemp.Tables.Count > 0)
                {
                    //ddlBomLotID.DataSource = new DataView(dsTemp.Tables[0], "AssemblyID='" + prodSuppID.ToString() + "'", "ID", DataViewRowState.CurrentRows);
                    //ddlBomLotID.DataBind();                    
                    ddlBomLotID.DataSource = dsTemp;
                    ddlBomLotID.DataBind();
                }
                //SELECT ROW_NUMBER() OVER(ORDER BY BomLotID) AS ID, BomLotID 
                //FROM WMS_CustomKitFGTrans WITH(NOLOCK)
                //WHERE UpdatedDate BETWEEN '' AND '' AND
                //Status = 1 AND IsActive = 1

                if (ddlBomLotID.Items.Count > 0)
                    ddlBomLotID.Items.Insert(0, new ListItem("Select Seq Lot", "0"));
                else
                    ddlBomLotID.Items.Insert(0, new ListItem("Not Available", "0"));
                ddlBomLotID.Visible = true;
            }
            else
            {
                //this.PopupMsg("Select Storage Type");
                ddlBomLotID.Items.Insert(0, new ListItem("Select Seq Lot", "0"));
                ddlBomLotID.Visible = false;
            }

        }

        protected void btnPackedConfirm_Click(object sender, EventArgs e)
        {

            bool is1Checked = false, hasError = false;
            Hashtable ht = new Hashtable();
            Hashtable ht1 = new Hashtable();
            Hashtable ht2 = new System.Collections.Hashtable();
            bool isConcurrent = false;
            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    gvrow.ForeColor = System.Drawing.Color.Black;


                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {

                        if (!is1Checked)
                            is1Checked = true;

                        var chkCustomKit = gvrow.FindControl("chkCustomKit") as CheckBox;
                        var ddlBomLotID = gvrow.FindControl("ddlBomLotID") as DropDownList;


                        if (((Button)sender).CommandArgument == "Packing")
                        {
                            DropDownList ddl = null;
                            if (ddlPackingType.SelectedValue == "1")
                                ddl = ((DropDownList)gvrow.FindControl("ddlCourier"));
                            else
                                ddl = ddlBulkCourier;

                            if (ddl.SelectedValue == "")
                            {
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "please select courier service provider";
                                hasError = true;
                                break;
                            }
                        }

                        if (ckbCustomKitBatch.Checked)
                        {
                            if (string.IsNullOrEmpty(ddlCustomKitBatch.SelectedValue) || ddlCustomKitBatch.SelectedValue == "0")
                            {
                                PopupMsg("Please select custom kitted batch item.");
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }
                        else if (chkCustomKit.Checked)
                        {
                            if (string.IsNullOrEmpty(ddlBomLotID.SelectedValue) || ddlBomLotID.SelectedValue == "0")
                            {
                                PopupMsg("Please select custom kitted item.");
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }

                        //OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value)).Clone();

                        decimal ShipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);

                        int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
                        var productSuppliment = ProductSuppliment.GetProductSupplimentByID(SubProductSupplimentID);

                        if (hdnOrderType != Convert.ToInt32(SubOrderType.SO))
                        {
                            //if (ht1.ContainsKey(SubProductSupplimentID))
                            //    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                            //else
                            //    ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));

                            if (ckbCustomKitBatch.Checked || chkCustomKit.Checked)
                            {
                                //1. the hasttable should contain this item, without quantity
                                //2. hasttable 2 should contain this item, and use for disable button
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht1.Add(SubProductSupplimentID, SubQuantity);

                                if (ht2.Contains(SubProductSupplimentID))
                                {
                                    var subqty = Convert.ToInt32(ht2[SubProductSupplimentID]);
                                    ht2[SubProductSupplimentID] = subqty + SubQuantity;
                                }
                                else
                                    ht2.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                            }
                            else
                            {
                                Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(SubProductSupplimentID, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                                if (inventories.Count == 0)
                                {
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Insufficient Inventory : " + productSuppliment.ProductName + " (" + productSuppliment.ProductID + ")";
                                    hasError = true;
                                    PopupMsg(gvrow.ToolTip);
                                    return;
                                }

                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                            }
                        }
                        else
                        {
                            OrderLine ShipOrder = OrderLine.GetOrderLineByShipNo(ShipNo, SubProductSupplimentID, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);

                            if (ShipOrder == null)
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                isConcurrent = true;
                                ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Shipment is already picked.";
                            }

                        }

                    }
                }
            }
            if (hasError)
                PopupMsg("Please select courier service provider.");
            else if (ht.Count > 0 || ht1.Count > 0)
            {
                Session["picklist1"] = ht;
                Session["picklist2"] = ht1;
                Session["picklist3"] = ht2;

                if (((Button)sender).CommandArgument == "Packing")
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_pickconfirm", "callPackConfirm();", true);
                else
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

        bool isClientSearch = true;
        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool isNewOrders = false;
            bool isValid = true;
            bool is1Checked = false;
            string ErrMsg = "";
            Hashtable ht = new Hashtable();

            string batchno = null, lotno = null;

            if (txtBatchNo.Text != "")
                batchno = txtBatchNo.Text;
            else
            {
                txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                if (txtBatchNo.Text.Length > 30)
                    txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);
                batchno = txtBatchNo.Text;
            }

            if (txtLotNo.Text != "")
                lotno = txtLotNo.Text;

            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            OrderLine.ListOrderLine orderlineList = new OrderLine.ListOrderLine();

            OrderLine.ListOrderLine orderlineDS = null;
            bool isConcurrent = false;

            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {

                    gvrow.ForeColor = System.Drawing.Color.Black;
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        decimal ShipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);

                        int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                        OrderLine ConcurrencyCheck = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
                        string strcheck = ConcurrencyCheck.Status.ToString();

                        var chkCustomKit = gvrow.FindControl("chkCustomKit") as CheckBox;
                        var ddlBomLotID = gvrow.FindControl("ddlBomLotID") as DropDownList;
                        var productSuppliment = ProductSuppliment.GetProductSupplimentByID(SubProductSupplimentID);

                        if (ckbCustomKitBatch.Checked)
                        {
                            if (string.IsNullOrEmpty(ddlCustomKitBatch.SelectedValue) || ddlCustomKitBatch.SelectedValue == "0")
                            {
                                isValid = false;
                                PopupMsg("Please select custom kitted item.");
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }
                        else if (chkCustomKit.Checked)
                        {
                            if (string.IsNullOrEmpty(ddlBomLotID.SelectedValue) || ddlBomLotID.SelectedValue == "0")
                            {
                                isValid = false;
                                PopupMsg("Please select custom kitted item.");
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }
                        else
                        {
                            Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(SubProductSupplimentID, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                            if (inventories.Count == 0)
                            {
                                isValid = false;
                                ErrMsg = "Insufficient Inventory : " + productSuppliment.ProductName + " (" + productSuppliment.ProductID + ")--> Please process goods receipt or select custom kit item to continue";
                                PopupMsg(ErrMsg);
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }

                            int sumOfInventory = 0;
                            foreach (var item in inventories)
                            {
                                sumOfInventory += item.Quantity.Value;
                            }

                            if (SubQuantity > sumOfInventory)
                            {
                                isValid = false;
                                ErrMsg = "Insufficient Inventory : " + productSuppliment.ProductName + " (" + productSuppliment.ProductID + ")--> Available :" + sumOfInventory.ToString() + " , Required :" + SubQuantity.ToString();
                                PopupMsg(ErrMsg);
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }

                        if (strcheck == OrderlineStatus.Packing.ToString() ||
                            strcheck == OrderlineStatus.Packed.ToString() ||
                            strcheck == OrderlineStatus.Delivered.ToString())
                        {
                            isValid = false;
                            ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "ShipNo #" + ShipNo.ToString() + " already picked.";
                            ErrMsg = "ShipNo #" + ShipNo.ToString() + " already picked.";
                            PopupMsg(ErrMsg);
                            return;
                        }

                        if (hdnOrderType == Convert.ToInt32(SubOrderType.SO))
                        {
                            OrderLine ShipOrder = OrderLine.GetOrderLineByShipNo(ShipNo, SubProductSupplimentID, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);

                            if (ShipOrder == null)
                            {
                                isNewOrders = true;
                                if (orderlineDS == null)
                                {
                                    if (Session["WSSoList"] != null)
                                        orderlineDS = (OrderLine.ListOrderLine)Session["WSSoList"];
                                    else
                                        orderlineDS = new OrderLine.ListOrderLine();

                                }
                                orderlineList.Add(orderlineDS[gvrow.RowIndex]);
                            }
                            else
                            {
                                isConcurrent = true;
                                ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Shipment is already picked.";
                            }
                        }
                        else
                        {
                            OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
                            orderline.Status = OrderlineStatus.Packing.ToString();

                            if (ckbCustomKitBatch.Checked)
                                orderline.IsCusKit = Convert.ToInt32(ddlCustomKitBatch.SelectedValue);
                            else if (chkCustomKit.Checked)
                                orderline.IsCusKit = Convert.ToInt32(ddlBomLotID.SelectedValue);

                            orderlineList.Add(orderline);
                        }

                        if (!(ckbCustomKitBatch.Checked || chkCustomKit.Checked))
                        {
                            if (ht.ContainsKey(SubProductSupplimentID))
                                ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + Convert.ToInt32(SubQuantity);
                            else
                                ht.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                        }

                        gvrow.ForeColor = System.Drawing.Color.Black;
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
                        if (Session["ManualPick1#" + item.Key.ToString()] == null)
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
                            inventoryList.AddRange((Inventory.ListInventory)Session["ManualPick1#" + item.Key.ToString()]);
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
                        ///////using (TransactionScope scope = new TransactionScope())
                        ///////{

                        //TransManager.BeginTransaction();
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


                        //    if (!isNewOrders)
                        //    {
                        //        order.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        //        order.UpdatedDate = Globals.GetDate();
                        //        order.Description = lmidList.ToString();
                        //        order.Status = OrderlineStatus.Packing.ToString();
                        //        order.BatchNo = batchno;
                        //        order.LotNo = lotno;
                        //        OrderLine.UpdateOrderLine(order);
                        //        //ProductSuppliment Prod = ProductSuppliment.GetProductSupplimentByID(long.Parse(order.SubProductSupplimentID.ToString()));
                        //        //OrderLine.InsertSAP_GoodsIssue_NormalSO("601", long.Parse(order.OrderHeaderByOrderHeaderID.OrderNo.ToString()),
                        //        //    order.OrderHeaderID, order.OrderLineID, long.Parse(Prod.ProductID.ToString()), Prod.ProductDesc,
                        //        //    Prod.ProductSupplimentID, ReqQty, order.StorageLoc);
                        //        //(new SOMSWebService.Service()).wsProcessGoodsIssueBasedOnSalesOrder(
                        //        //    Convert.ToInt64(orderline.OrderHeaderByOrderHeaderID.OrderNo), orderline.OrderHeaderID, orderline.OrderLineID,
                        //        //    Convert.ToInt64(Prod.ProductID), Prod.ProductDesc,
                        //        //    Prod.ProductSupplimentID, ReqQty, orderline.StorageLoc, (long)Globals.LoggedinUserID());

                        //    }
                        //    else
                        //    {
                        //        OrderLine.InsertQNDBSO2WMS(order.Remarks, Globals.GetDate(), Convert.ToInt64(User.Identity.Name), order.SubProductSupplimentID, order.Quantity, order.SubQuantity, order.PutAwayQuantity, order.SUOM, OrderlineStatus.Packing.ToString(), order.ShipNo, this.CurrentWarehouseID, Convert.ToInt16(order.BatchNo), Convert.ToInt16(order.LineInfo), Convert.ToInt32(SubOrderType.SO), order.LMID, order.LMID1, order.Description, lmidList.ToString(), Convert.ToByte(OrderStatus.Pending), batchno, lotno, null, null);
                        //        //ProductSuppliment Prod = ProductSuppliment.GetProductSupplimentByID(long.Parse(order.SubProductSupplimentID.ToString()));
                        //        //OrderLine neworderline = OrderLine.GetOrderLineByShipNo(decimal.Parse(order.ShipNo.ToString()), order.SubProductSupplimentID, Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Pending), long.Parse(this.CurrentWarehouseID.ToString());
                        //        //OrderLine.InsertSAP_GoodsIssue_NormalSO("601", long.Parse(neworderline.OrderHeaderByOrderHeaderID.OrderNo.ToString()),
                        //        //    neworderline.OrderHeaderID, neworderline.OrderLineID, long.Parse(Prod.ProductID.ToString()), Prod.ProductDesc,
                        //        //    Prod.ProductSupplimentID, ReqQty, neworderline.StorageLoc);
                        //        //(new SOMSWebService.Service()).wsProcessGoodsIssueBasedOnSalesOrder(
                        //        //    Convert.ToInt64(orderline.OrderHeaderByOrderHeaderID.OrderNo), orderline.OrderHeaderID, orderline.OrderLineID,
                        //        //    Convert.ToInt64(Prod.ProductID), Prod.ProductDesc,
                        //        //    Prod.ProductSupplimentID, ReqQty, orderline.StorageLoc, (long)Globals.LoggedinUserID());
                        //    }


                        //    foreach (DictionaryEntry item in ht)
                        //    {
                        //        Session["picklist1"] = null;
                        //        Session["picklist2"] = null;
                        //        Session["ManualPick1"] = null;
                        //        if (Session["ManualPick1#" + item.Key.ToString()] != null)
                        //        {
                        //            Session.Remove("ManualPick1#" + item.Key.ToString());
                        //        }
                        //    }
                        //}
                        //Session["WSSoList"] = null;
                        ///////   scope.Complete();

                        //Session["CurrentPickList"] = inventoryList;
                        /////// }
                        //TransManager.CommitTransaction();
                        //Inventory[] inventory_array_ref = inventoryList.ToArray();
                        string message = string.Empty;
                        QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                        Inventory[] inventory_array_ref = WMSService.wsSTSearchPickPack(Globals.LoggedinUserID().Value, this.CurrentWarehouseID, inventoryList.ToArray(), orderlineList.ToArray(), batchno, lotno, ref message);
                        //if (tmp_UnpackShipment == false)
                        //{
                        //    PopupMsg("Stock transfer cannot be process. Please try again later");
                        //    return;
                        //}
                        if (inventory_array_ref == null || inventory_array_ref.Length == 0 || !string.IsNullOrEmpty(message))
                        {
                            if (string.IsNullOrEmpty(message))
                            {
                                PopupMsg("Stock transfer cannot be process. Please try again later");
                                return;
                            }
                            else
                            {
                                PopupMsg(message);
                                return;
                            }
                        }

                        foreach (DictionaryEntry item in ht)
                        {
                            Session["picklist1"] = null;
                            Session["picklist2"] = null;
                            Session["ManualPick1"] = null;
                            if (Session["ManualPick1#" + item.Key.ToString()] != null)
                            {
                                Session.Remove("ManualPick1#" + item.Key.ToString());
                            }
                        }
                        inventoryList.Clear();
                        inventoryList.AddRange(inventory_array_ref);
                        Session["CurrentPickList"] = inventoryList;
                    }
                    catch (Exception ex)
                    {
                        PopupMsg(ex.Message);
                        TransManager.RoleBackTransaction();
                        return;
                    }

                    if (ViewState["LastSearchBy"] != null)
                    {
                        isClientSearch = false;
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
                    //gvwOrderLine.DataBind();
                    //btnPacked.Visible = false; //gvwOrderLine.Rows.Count != 0;
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?vikatakavi=" + batchno + "&flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);

                    if (isConcurrent)
                    {
                        PopupMsg("Some of the shipments have been picked by another user.");
                    }
                }

            }

        }

        #region Direct Packing skip Picking Process Added on 26 sept 2009

        protected void btnPacked4Packing_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string ErrMsg = "";

            string batchno = null, lotno = null;

            if (txtBatchNo.Text != "")
                batchno = txtBatchNo.Text;
            else
            {
                txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                if (txtBatchNo.Text.Length > 30)
                    txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);
                batchno = txtBatchNo.Text;
            }

            if (txtLotNo.Text != "")
                lotno = txtLotNo.Text;


            //WMSWebService ws = new WMSWebService();
            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

            OrderLine.ListOrderLine orderlineList = new OrderLine.ListOrderLine();

            OrderLine.ListOrderLine orderlineDS = null;

            StringBuilder shipnos = new StringBuilder();
            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    var chkCustomKit = gvrow.FindControl("chkCustomKit") as CheckBox;
                    var ddlBomLotID = gvrow.FindControl("ddlBomLotID") as DropDownList;

                    gvrow.ForeColor = System.Drawing.Color.Black;
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        DropDownList ddl = null;
                        if (ddlPackingType.SelectedValue == "1")
                            ddl = ((DropDownList)gvrow.FindControl("ddlCourier"));
                        else
                            ddl = ddlBulkCourier;

                        if (ddl.SelectedValue != "")
                        {
                            decimal ShipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);

                            int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                            Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                            int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);


                            OrderLine ConcurrencyCheck = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
                            string strcheck = ConcurrencyCheck.Status.ToString();

                            if (strcheck == OrderlineStatus.Packed.ToString() ||
                                strcheck == OrderlineStatus.Delivered.ToString())
                            {
                                isValid = false;
                                ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "ShipNo #" + ShipNo.ToString() + " already picked.";
                                ErrMsg = "ShipNo #" + ShipNo.ToString() + " already picked.";
                                PopupMsg(ErrMsg);
                                return;
                            }


                            if (hdnOrderType == Convert.ToInt32(SubOrderType.SO))
                            {
                                OrderLine ShipOrder = OrderLine.GetOrderLineByShipNo(ShipNo, SubProductSupplimentID, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);

                                if (ShipOrder == null)
                                {
                                    if (orderlineDS == null)
                                    {
                                        if (Session["WSSoList"] != null)
                                            orderlineDS = (OrderLine.ListOrderLine)Session["WSSoList"];
                                        else
                                            orderlineDS = new OrderLine.ListOrderLine();

                                    }

                                    OrderLine order = orderlineDS[gvrow.RowIndex];


                                    #region Webservice call wsShipPack

                                    if (warehouse != null)
                                    {
                                        DataSet ds = GetShipDataset();
                                        DataRow dr = ds.Tables[0].NewRow();
                                        dr[0] = order.ShipNo;
                                        dr[1] = order.ProductSupplimentBySubProductSupplimentID.ProductID;
                                        ds.Tables[0].Rows.Add(dr);
                                        DataSet dsResult = WMSWebService.wsShipPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), ddl.SelectedValue, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);

                                        isValid = false;
                                        if (dsResult.Tables.Count > 0)
                                        {
                                            if (dsResult.Tables[0].Columns.Count == 3)
                                            {
                                                WSTracking.InsertWSTracking(null, order.ShipNo.ToString(), Globals.GetDate(), WsPackErrMsg(dsResult.Tables[0].Rows[0][2].ToString()), "Packing", Convert.ToInt32(User.Identity.Name), "");

                                                if (Convert.ToInt32(dsResult.Tables[0].Rows[0][2]) == 111)
                                                {
                                                    isValid = true;
                                                }
                                                else
                                                {
                                                    ErrMsg = "Webservice Error :" + WsPackErrMsg(dsResult.Tables[0].Rows[0][2].ToString());

                                                    //PopupMsg("ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not packed." + ErrMsg);
                                                    //return;
                                                }

                                            }
                                            else
                                            {
                                                ErrMsg = "Invalid dataset returned by webservice.";
                                                if (dsResult.Tables[0].Rows.Count > 0)
                                                    WSTracking.InsertWSTracking(null, order.ShipNo.ToString(), Globals.GetDate(), dsResult.Tables[0].Rows[0][0].ToString(), "Packing : failure case", Convert.ToInt32(User.Identity.Name), "");
                                                else
                                                    WSTracking.InsertWSTracking(null, order.ShipNo.ToString(), Globals.GetDate(), "an error or no record match", "Packing : failure case", Convert.ToInt32(User.Identity.Name), "");

                                            }
                                        }
                                        else
                                            ErrMsg = "Invalid dataset returned by webservice.";

                                    }
                                    else
                                    {
                                        isValid = false;
                                        ErrMsg = "Warehouse detailes are not available.";

                                    }

                                    #endregion

                                    if (isValid)
                                    {
                                        OrderLine.InsertQNDBSO2WMS(order.Remarks, Globals.GetDate(), order.ProductSupplimentID, order.SubProductSupplimentID, order.Quantity, order.SubQuantity, order.PutAwayQuantity, order.SUOM, OrderlineStatus.Packed.ToString(), order.ShipNo, this.CurrentWarehouseID, Convert.ToInt16(order.BatchNo), Convert.ToInt16(order.LineInfo), Convert.ToInt32(SubOrderType.SO), order.LMID, order.LMID1, order.Description, null, Convert.ToByte(OrderStatus.Packed), batchno, lotno, ddl.SelectedValue, null);
                                        gvrow.ToolTip = order.ShipNo.ToString() + " has been packed successfully";
                                        ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                        ddl.Enabled = false;
                                        gvrow.ForeColor = System.Drawing.Color.Green;

                                        if (shipnos.Length == 0)
                                            shipnos.Append(order.ShipNo.ToString());
                                        else
                                            shipnos.Append("," + order.ShipNo.ToString());
                                    }
                                    else
                                    {
                                        gvrow.ForeColor = System.Drawing.Color.Red;
                                        gvrow.ToolTip = ErrMsg;
                                        break;
                                    }
                                }
                                else
                                {
                                    isValid = false;
                                    ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "ShipNo #" + ShipOrder.ShipNo.ToString() + " already picked.";
                                    ErrMsg = "ShipNo #" + ShipOrder.ShipNo.ToString() + " already picked.";
                                    break;
                                }
                            }
                            else
                            {
                                OrderLine order = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
                                order.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                order.UpdatedDate = Globals.GetDate();
                                order.Description = null;
                                order.BatchNo = batchno;
                                order.Status = OrderlineStatus.Packed.ToString();
                                order.LotNo = lotno;

                                //assign order description as custom kit
                                if (ckbCustomKitBatch.Checked)
                                {
                                    order.LMID = ddlCustomKitBatch.SelectedValue;
                                    order.IsCusKit = Convert.ToInt32(ddlCustomKitBatch.SelectedValue);
                                    OrderLine.UpdateOrderLine(order);
                                }
                                else if (chkCustomKit.Checked)
                                {
                                    order.LMID = ddlBomLotID.SelectedValue;
                                    order.IsCusKit = Convert.ToInt32(ddlBomLotID.SelectedValue);
                                    OrderLine.UpdateOrderLine(order);
                                }


                                bool res1 = OrderHeader.UpdateOrderHeader(order.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Packed), ddl.SelectedValue, "", Convert.ToInt32(User.Identity.Name), Globals.GetDate()); //OrderHeader.UpdateOrderHeader(orderheader);
                                if (!res1)
                                    OrderHeader.UpdateOrderHeader(order.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Packed), ddl.SelectedValue, "", Convert.ToInt32(User.Identity.Name), Globals.GetDate()); //OrderHeader.UpdateOrderHeader(orderheader);

                                OrderLine.UpdateOrderLine(order);
                                gvrow.ToolTip = order.ShipNo.ToString() + " has been packed successfully";
                                ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                ddl.Enabled = false;
                                gvrow.ForeColor = System.Drawing.Color.Green;

                                if (shipnos.Length == 0)
                                    shipnos.Append(order.ShipNo.ToString());
                                else
                                    shipnos.Append("," + order.ShipNo.ToString());
                            }
                        }
                        else
                        {
                            isValid = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Please select courier service provider.";
                            ErrMsg = "Please select courier service provider.";
                            break;
                        }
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
                    PopupMsg("Please select Items to be packed.");
                }
                else if (isValid && is1Checked)
                {

                    Session["WSSoList"] = null;


                    if (ViewState["LastSearchBy"] != null)
                    {
                        isClientSearch = false;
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


                    OrderHeader.ListOrderHeader orderPacking = new OrderHeader.ListOrderHeader();

                    OrderLine.ListOrderLine orderlines = OrderLine.GetSOList(1, Convert.ToInt32(OrderType.SO), null, shipnos.ToString(), OrderlineStatus.Packed, this.CurrentWarehouseID);
                    foreach (OrderLine orderline in orderlines)
                    {
                        OrderHeader orderheader = orderline.OrderHeaderByOrderHeaderID;
                        OrderLine.ListOrderLine orderlinesofOrder = new OrderLine.ListOrderLine();
                        orderlinesofOrder.Add(orderline);
                        orderheader.OrderLinesByOrderHeaderID = orderlinesofOrder;
                        orderPacking.Add(orderheader);
                    }

                    Session["PrintPackingLabel"] = orderPacking;

                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Packing Labels','<iframe src=\'Outgoing/PackingLabel.aspx\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);


                    this.PopupMsg("Packing completed successfully with process no #" + batchno);


                }

            }
        }

        private DataSet GetShipDataset()
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");
            dt.Columns.Add("ProdCode");
            ds.Tables.Add(dt);

            return ds;
        }

        private string WsPackErrMsg(string errcode)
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
                res = "Different courier";
            if (errcode == "105")
                res = "Different warehouse";
            if (errcode == "106")
                res = "Invalid TCType";
            if (errcode == "107")
                res = "Invalid ShipOutDetail";
            if (errcode == "108")
                res = "Duplicate ShipNo";
            if (errcode == "109")
                res = "Not enough stock";
            if (errcode == "110")
                res = "Webservice Error";
            if (errcode == "111")
                res = "Success";

            return res;
        }

        #endregion

        //string orderno = "";
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[13].Text = "To Warehouse";
                else
                    e.Row.Cells[13].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int CurrentQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "SubProductSupplimentID")), this.CurrentWarehouseID, false);
                if (CurrentQty == 0)
                {
                    ((CheckBox)e.Row.FindControl("chkCheck")).Visible = false;
                }
                e.Row.Cells[12].Text = CurrentQty.ToString();

                OrderLine orderline = e.Row.DataItem as OrderLine;

                string AddressDescription = null;
                if (orderline.OrderHeaderByOrderHeaderID != null)
                {
                    AddressDescription = orderline.OrderHeaderByOrderHeaderID.Address;
                    if (lastSearch == "SearchByWMSSO")
                    {
                        if (orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID != null)
                        {
                            e.Row.Cells[13].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
                            AddressDescription = null;
                            e.Row.Cells[16].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.Address;
                        }
                        else
                            e.Row.Cells[13].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;
                    }
                    else
                        e.Row.Cells[13].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;

                    e.Row.Cells[14].Text = orderline.OrderHeaderByOrderHeaderID.OrderYear.ToString();
                    e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.OrderWeek.ToString();
                    e.Row.Cells[11].Text = ((TimeSpan)(Globals.GetDate().Date - ((DateTime)orderline.OrderHeaderByOrderHeaderID.OrderDate).Date)).Days.ToString();

                    ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = orderline.OrderHeaderByOrderHeaderID.SubOrderType.ToString();

                }
                else
                {
                    AddressDescription = orderline.Description;
                    e.Row.Cells[13].Text = orderline.LMID1;
                    e.Row.Cells[14].Text = orderline.BatchNo;
                    e.Row.Cells[15].Text = orderline.LineInfo;
                    ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = ((int)SubOrderType.SO).ToString();
                }

                if (!String.IsNullOrEmpty(AddressDescription))
                {
                    string[] stringSeparators = new string[] { "&lt;br&gt;" };
                    string[] address = AddressDescription.Split(stringSeparators, StringSplitOptions.None);

                    if (address.Length == 7)
                    {
                        e.Row.Cells[16].Text = address.GetValue(1).ToString().Replace("Address1: ", "");
                        e.Row.Cells[17].Text = address.GetValue(2).ToString().Replace("Address2: ", "");
                        e.Row.Cells[18].Text = address.GetValue(3).ToString().Replace("City: ", "");
                        e.Row.Cells[19].Text = address.GetValue(4).ToString().Replace("ZipCode: ", "");
                        e.Row.Cells[20].Text = address.GetValue(5).ToString().Replace("State: ", "");
                        e.Row.Cells[21].Text = address.GetValue(6).ToString().Replace("Country: ", "");
                    }
                }

                DropDownList ddl = ((DropDownList)e.Row.FindControl("ddlCourier"));
                if (ddlPackingType.Visible)
                {
                    if (courierlist == null)
                        courierlist = QI.BLL.Inventory.Courier.GetCouriers();

                    if (courierlist.Count > 0)
                    {
                        foreach (QI.BLL.Inventory.Courier courier in courierlist)
                        {
                            ddl.Items.Add(new ListItem(courier.Fullname, courier.ID));
                        }
                    }
                }
                ddl.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
                ddl.Visible = ddlPackingType.Visible;
            }
        }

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
                Int64? productid = null;
                if (lastSearch != "SearchByReship")
                    gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID);
                else
                    gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID);

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;

            }

            if (gvwOrderLine.Rows.Count > 0 && gvwOrderLine.Columns.Count > 1 && lastSearch.Equals("SearchByWMSSO"))
                gvwOrderLine.Columns[1].Visible = true;
            else
                gvwOrderLine.Columns[1].Visible = false;

        }


        protected void btnSearchTransfer_Click(object sender, EventArgs e)
        {
            if (ddlPOType.SelectedValue == "3")
                lastSearch = "SearchByWMSSO";
            else if (ddlPOType.SelectedValue == "2")
                lastSearch = "SearchByReship";
            GetDataFromWebservice(false);
        }



        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderLine.Rows.Count > 0)
            {
                GridViewExportUtil.Export1("Sales Orders", gvwOrderLine);
                // Table tbl =  GridViewExportUtil.Export2Table(gvwOrderLine);
            }
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=Shipment.doc");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/Shipment.doc"));
            Response.End();
        }

        public string ViewShip(string OrderlineID)
        {
            string retstring = "";

            retstring = String.Format(@"GetQCForm(""{0}"");", OrderlineID.ToString());

            return retstring;
        }

        protected void btnGetQCform_Click(object sender, EventArgs e)
        {
            if (hdnOrderid.Value != "")
            {
                if (Globals.IsNumeric(hdnOrderid.Value))
                {
                    GetQCForm(Convert.ToInt64(hdnOrderid.Value));
                }
            }
        }

        private void GetQCForm(Int64 Orderlineid)
        {
            Context.Server.Execute(Context.Request.ApplicationPath + "/Outgoing/WordTemplate.aspx?vikatakavi=" + Orderlineid.ToString(), true);
        }

        protected void gvwOrderLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            Int64 OrderLineID = Convert.ToInt64(gvwOrderLine.SelectedValue);
            if (OrderLineID != 0)
            {
                OrderLine orderline = OrderLine.GetOrderLineByID(OrderLineID);
                if (orderline != null)
                {
                    OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                    //OrderHeader.UpdateOrderHeader(OrderHeaderID, (Byte)OrderStatus.Cancelled, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                    lastSearch = "SearchByWMSSO";
                    GetDataFromWebservice(false);
                    this.PopupMsg("WMS-SO deleted successfully.");
                }

            }
        }

        // Added for CustKit by Paul on 20101203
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