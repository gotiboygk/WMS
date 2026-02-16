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
using System.Linq;
using QI;
using QI.BLL.WMS;
using QI.BLL.Inventory;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_CancelGoodsReceive : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //btnGenerate.Visible = this.IsInRole(Modules.QC_Picking, AccessLevel.WriteAccess);
                //getALL();
                //btnGenerate.Visible = gvwOrderLine.Rows.Count > 0;

            }
            base.Page_Load(sender, e);
        }

        protected void gvwOrderLine_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                UnitOfMeasure.ListUnitOfMeasure productUOM = (UnitOfMeasure.ListUnitOfMeasure)(DataBinder.Eval(e.Row.DataItem, "ProductSupplimentBySubProductSupplimentID.ProductUOMList"));

                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "SubQuantity")));

                string _qty = "";
                int multiply = 1;
                for (int k = productUOM.Count - 1; k >= 0; k--)
                {
                    if (_qty == "")
                    {
                        _qty = Qty.ToString() + " " + productUOM[k].DefaultLookUpText;
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                    else
                    {
                        _qty = String.Format("{0} {1}</br> {2}", Qty / multiply, productUOM[k].DefaultLookUpText, _qty);
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                }


                e.Row.Cells[6].Text = _qty;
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

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            var isValid = true;
            var recordcouter = 0;
            var orderlines = new OrderLine.ListOrderLine();
            var inventories = new Inventory.ListInventory();
            var showInventories = new Inventory.ListInventory();
            var orderHeader4ConvertStatus = new OrderHeader.ListOrderHeader();
            var subprodlist = new SubContractSubProduct.ListSubContractSubProduct();
            var lmidUpdate = new LMIDLink1.ListLMIDLink1();

            #region DataSet Creation
            DataSet dsCancelGR = new DataSet();
            DataTable dtCancelGR = new DataTable();

            DataSet dsCancelGRSub = new DataSet();
            DataTable dtCancelGRSub = new DataTable();

            dtCancelGR.Columns.Add("PONo", typeof(Int64));
            dtCancelGR.Columns.Add("OrderLineID", typeof(Int64));
            dtCancelGR.Columns.Add("MaterialCodeFG", typeof(string));
            dtCancelGR.Columns.Add("ItemOfNoPO", typeof(Int64));
            dtCancelGR.Columns.Add("QuantityFG", typeof(Int64));
            dtCancelGR.Columns.Add("StorageLoc", typeof(string));
            dtCancelGR.Columns.Add("MaterialCodeComponent", typeof(string));
            dtCancelGR.Columns.Add("QuantityComponent", typeof(Int64));

            dtCancelGRSub.Columns.Add("PONo", typeof(Int64));
            dtCancelGRSub.Columns.Add("OrderLineID", typeof(Int64));
            dtCancelGRSub.Columns.Add("MaterialCodeFG", typeof(string));
            dtCancelGRSub.Columns.Add("MaterialCodeComponent", typeof(string));
            dtCancelGRSub.Columns.Add("ItemOfNoPO", typeof(Int64));
            dtCancelGRSub.Columns.Add("QuantityFG", typeof(Int64));
            dtCancelGRSub.Columns.Add("StorageLoc", typeof(string));
            dtCancelGRSub.Columns.Add("QuantityComponent", typeof(Int64));

            DataSet dsGRSub = new DataSet();
            DataTable dtGRSub = new DataTable();
            dtGRSub.Columns.Add("ItemOfNoPO", typeof(Int64));
            dtGRSub.Columns.Add("MaterialCodeFG", typeof(string));
            dtGRSub.Columns.Add("MaterialCodeComponent", typeof(string));
            dtGRSub.Columns.Add("OrderLineID", typeof(Int64));
            dtGRSub.Columns.Add("PONo", typeof(Int64));
            dtGRSub.Columns.Add("QuantityFG", typeof(decimal));
            dtGRSub.Columns.Add("QuantityComponent", typeof(decimal));
            dtGRSub.Columns.Add("StorageLoc", typeof(string));
            #endregion

            try
            {
                TransManager.BeginTransaction();

                foreach (GridViewRow gvrow in from GridViewRow gvrow in gvwOrderLine.Rows
                                              let chkCheck = gvrow.FindControl("chkCheck") as CheckBox
                                              where chkCheck.Checked && chkCheck.Enabled
                                              select gvrow)
                {
                    recordcouter++;
                    var lblOrderType = gvrow.FindControl("lblOrderType") as Label;
                    var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
                    var datakey = gvwOrderLine.DataKeys[gvrow.RowIndex];

                    if (lblOrderType == null)
                    {
                        chkCheck.Enabled = false;
                        chkCheck.Visible = false;
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Invalid Order Type. Only WMS PO and SubContract PO";
                        PopupMsg("Invalid Order Type. Only WMS PO and SubContract PO");
                        return;
                    }

                    if (lblOrderType.Text == SubOrderType.WMS_PO.ToString())
                    {
                        #region WMS Normal PO Cancelling

                        OrderLine orderline1 =
                            OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
                        if (orderline1.Status == OrderlineStatus.Cancelled.ToString())
                        {
                            ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                            gvrow.ToolTip = "It has been cancelled by another user!";
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            PopupMsg("It has been cancelled by another user!");
                            return;
                        }
                        Inventory.ListInventory inv = Inventory.GetInventoriesOrderlineID(orderline1.OrderLineID);
                        if (inv != null && inv.Count == 1)
                        {
                            orderlines.Add(orderline1);
                            inv[0].Status = InventoryStatus.Cancelled.ToString();
                            inventories.Add(inv[0]);
                            Inventory invshow = Inventory.GetInventoryByID(inv[0].LMID);
                            invshow.UpdatedBy = -1 * invshow.ReservedQuantity;
                            if (invshow.UpdatedBy != 0)
                                showInventories.Add(invshow);
                            OrderLine orderline2 = OrderLine.GetOrderLineByID(Convert.ToInt64(orderline1.ParentID));
                            OrderHeader orderheader2 =
                                OrderHeader.GetOrderHeaderByID(Convert.ToInt64(orderline2.OrderHeaderID));
                            if (orderheader2.Status == Convert.ToByte(OrderStatus.Completed))
                                orderHeader4ConvertStatus.Add(orderheader2);
                            int ParentQty = Convert.ToInt32(inv[0].ReservedQuantity);

                            OrderLine.ListOrderLine orderlineQCList =
                                OrderLine.GetOrderLinesParentID(orderline1.OrderLineID);

                            DataRow drCancelGR = dtCancelGR.NewRow();
                            drCancelGR["PONo"] = orderline1.PONo;
                            drCancelGR["OrderLineID"] = orderline1.OrderLineID;
                            ProductSuppliment prod =
                                ProductSuppliment.GetProductSupplimentByID(
                                    Convert.ToInt64(orderline1.SubProductSupplimentID));
                            drCancelGR["MaterialCodeFG"] = prod.ProductID.ToString().Trim();
                            drCancelGR["ItemOfNoPO"] = orderline1.ItemNoOfPO;
                            drCancelGR["QuantityFG"] = orderline1.SubQuantity;
                            drCancelGR["StorageLoc"] = orderline1.StorageLoc;
                            drCancelGR["MaterialCodeComponent"] = "0";
                            drCancelGR["QuantityComponent"] = 0;
                            dtCancelGR.Rows.Add(drCancelGR);

                            foreach (OrderLine orderlineQC in orderlineQCList)
                            {
                                orderlines.Add(orderlineQC);
                                Inventory.ListInventory invstockInList =
                                    Inventory.GetInventoriesOrderlineID(orderlineQC.OrderLineID);
                                foreach (Inventory invstockIn in invstockInList)
                                {
                                    if (invstockIn.ReservedQuantity > 0)
                                    {
                                        isValid = false;
                                        //gvrow.Enabled = false;
                                        gvrow.ForeColor = System.Drawing.Color.Red;
                                        gvrow.ToolTip = "This line has goods issue and cannot cancel goods receive!";
                                        ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                        ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                                    }
                                    else
                                    {
                                        ParentQty += Convert.ToInt32(invstockIn.Quantity);
                                        invstockIn.Status = InventoryStatus.Cancelled.ToString();
                                        inventories.Add(invstockIn);
                                        Inventory invStockInshow = Inventory.GetInventoryByID(invstockIn.LMID);
                                        invStockInshow.UpdatedBy = -1 * invStockInshow.Quantity;
                                        showInventories.Add(invStockInshow);
                                    }
                                }
                            }

                            if (ParentQty != orderline1.SubQuantity)
                            {
                                isValid = false;
                                //gvrow.Enabled = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Some invalid records for Cancel!";
                                ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                            }
                        }
                        else
                        {
                            isValid = false;
                            //gvrow.Enabled = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Some invalid records for Cancel!";
                            ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                            ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                        }

                        #endregion

                        if (isValid)
                        {
                            #region Save Data
                            foreach (OrderLine temp in orderlines)
                            {
                                OrderLine.UpdateOrderLine(temp.OrderLineID, OrderlineStatus.Cancelled.ToString(), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);
                            }

                            foreach (Inventory temp in inventories)
                                Inventory.UpdateInventory(temp);

                            var transList = new ProductTransaction.ListProductTransaction();
                            foreach (Inventory showInventory in showInventories)
                            {
                                int QtyTaken = Convert.ToInt32(showInventory.UpdatedBy);

                                if (showInventory.UpdatedBy != 0)
                                {
                                    transList.Add(new ProductTransaction(0, showInventory.LMID, QtyTaken, Globals.GetDate(),
                                                                         showInventory.LocationID, null,
                                                                         Convert.ToInt32(TransactionType.Stock_Cancelled),
                                                                         null, this.CurrentWarehouseID,
                                                                         Convert.ToInt32(User.Identity.Name),
                                                                         Globals.GetDate(), null));
                                }

                            }
                            foreach (ProductTransaction trans in transList)
                            {
                                ProductTransaction.InsertProductTransaction(trans);
                            }

                            foreach (OrderHeader temp in orderHeader4ConvertStatus)
                                OrderHeader.UpdateOrderHeader(temp.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);

                            foreach (SubContractSubProduct subContractUpdate in subprodlist)
                            {
                                SubContractSubProduct.UpdateSubContractSubProductOrderLine1(subContractUpdate.OrderLineID,
                                                                                            subContractUpdate.OrderHeaderID,
                                                                                            subContractUpdate.PONo,
                                                                                            subContractUpdate.ItemNoOfPO,
                                                                                            subContractUpdate.SubProductID,
                                                                                            subContractUpdate.SubProdReqQty,
                                                                                            subContractUpdate.SubProdRecQty,
                                                                                            subContractUpdate.OutSubProdDesc,
                                                                                            subContractUpdate.CreateUser,
                                                                                            subContractUpdate.CreateDate,
                                                                                            subContractUpdate.UpdateUser,
                                                                                            subContractUpdate.UpdateDate,
                                                                                            subContractUpdate.IsActive,
                                                                                            subContractUpdate.AltProductID,
                                                                                            subContractUpdate.AltQty);
                            }

                            foreach (LMIDLink1 temp in lmidUpdate)
                                LMIDLink1.UpdateCancelQty(Convert.ToInt64(temp.ID), Convert.ToInt32(temp.CancelQty));

                            Session["CurrentPickList"] = showInventories;
                            TransManager.CommitTransaction();
                            #endregion
                        }
                        else
                            TransManager.RoleBackTransaction();
                    }
                    else if (lblOrderType.Text == SubOrderType.SubContractPO.ToString())
                    {
                        #region MyRegion
                        var orderline = OrderLine.GetOrderLineByID((long)datakey.Value);
                        var orderlineInventories = Inventory.GetInventoriesOrderlineID(orderline.OrderLineID);

                        //ensure orderline is not already cancelled
                        if (orderline.Status == OrderlineStatus.Cancelled.ToString())
                        {
                            chkCheck.Enabled = false;
                            chkCheck.Visible = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "It has been cancelled by another user!";
                            PopupMsg("It has been cancelled by another user!");
                            return;
                        }

                        ////ensure inventory must be equal to 1
                        if (orderlineInventories == null || orderlineInventories.Count != 1)
                        {
                            chkCheck.Enabled = false;
                            chkCheck.Visible = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Some invalid records for Cancel!";
                            PopupMsg("Some invalid records for Cancel!");
                            return;
                        }

                        var orderlineInventory = orderlineInventories[0];
                        if (!orderline.ParentID.HasValue)
                        {
                            chkCheck.Enabled = false;
                            chkCheck.Visible = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "No parent can be found for this records";
                            PopupMsg("No parent can be found for this records");
                            return;
                        }

                        if (!orderline.OrderHeaderID.HasValue)
                        {
                            chkCheck.Enabled = false;
                            chkCheck.Visible = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "No parent can be found for this records";
                            PopupMsg("No parent can be found for this records");
                            return;
                        }

                        orderline.Status = OrderlineStatus.Unloaded.ToString();
                        orderlineInventory.Status = InventoryStatus.Cancelled.ToString();
                        inventories.Add(orderlineInventory);

                        var inventoryShow = Inventory.GetInventoryByID(orderlineInventory.LMID);
                        inventoryShow.UpdatedBy = -1 * inventoryShow.ReservedQuantity;
                        if (inventoryShow.UpdatedBy != 0)
                            showInventories.Add(inventoryShow);

                        var parentQty = orderlineInventory.ReservedQuantity.Value;
                        var parentOrderline = OrderLine.GetOrderLineByID(orderline.ParentID.Value);
                        var parentOrderheader = OrderHeader.GetOrderHeaderByID(parentOrderline.OrderHeaderID.Value);

                        if (parentOrderheader.Status == Convert.ToByte(OrderStatus.Completed))
                            orderHeader4ConvertStatus.Add(parentOrderheader);

                        #region Orderline QC List
                        var orderlineQCList = OrderLine.GetOrderLinesParentID(orderline.OrderLineID);
                        foreach (OrderLine orderlineQC in orderlineQCList)
                        {
                            if (orderlineQC.Status == OrderStatus.Cancelled.ToString())
                                continue;

                            orderline.QCQty -= orderlineQC.Quantity;
                            orderlineQC.Status = OrderStatus.Cancelled.ToString();
                            orderlines.Add(orderlineQC);
                            var invstockInList = Inventory.GetInventoriesOrderlineID(orderlineQC.OrderLineID);
                            foreach (Inventory invstockIn in invstockInList)
                            {
                                if (invstockIn.ReservedQuantity > 0)
                                {
                                    chkCheck.Enabled = false;
                                    chkCheck.Visible = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "This line has goods issue and cannot cancel goods receive!!";
                                    PopupMsg("This line has goods issue and cannot cancel goods receive!");
                                    return;
                                }

                                parentQty += invstockIn.Quantity.Value;
                                invstockIn.Status = InventoryStatus.Cancelled.ToString();
                                inventories.Add(invstockIn);

                                var invStockInshow = Inventory.GetInventoryByID(invstockIn.LMID);
                                invStockInshow.UpdatedBy = -1 * invStockInshow.Quantity;
                                showInventories.Add(invStockInshow);
                            }
                        }
                        #endregion

                        if (parentQty != orderline.SubQuantity)
                        {
                            chkCheck.Enabled = false;
                            chkCheck.Visible = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Some invalid records for Cancel!";
                            PopupMsg("Some invalid records for Cancel!");
                            return;
                        }

                        var poInventorylist = Inventory.GetInventoriesOrderlineID(orderline.ParentID.Value);
                        foreach (var item in poInventorylist)
                        {
                            if (item.Status != "Received_QCZone")
                                continue;

                            item.ReservedQuantity += parentQty;
                            item.Updatedate = DateTime.Now;
                            inventories.Add(item);
                            break;
                        }

                        #region SubProduct Handling
                        // increase stock qty of child issue product in sub contract PO-----------
                        var hashtable = new Hashtable();
                        var lmidQCZone = LMIDLink2.GetLMIDLink2ByParentLMID(2, orderlineInventory.LMID, orderline.OrderLineID);
                        var lmidPO = LMIDLink1.GetLMIDLink1ByParentLMID(lmidQCZone[0].LMIDChild, parentOrderline.OrderLineID);

                        var dtLMIDPO = new DataTable();
                        dtLMIDPO.Columns.Add("ChildID", typeof(Int64));
                        dtLMIDPO.Columns.Add("ChildQty", typeof(Int32));
                        dtLMIDPO.Columns.Add("LMID", typeof(string));
                        DataRow dr = null;

                        //#region Process LMID

                        //foreach (LMIDLink1 limdPO in
                        //    lmidPO.Where(limdPO => limdPO.AltChildID == null && limdPO.ChildQty > limdPO.CancelQty))
                        //{
                        //    var updateChildQty = 0;
                        //    var reqQty = 0;
                        //    var isLMID = false;

                        //    if (limdPO.ChildID != null)
                        //    {
                        //        if (hashtable.ContainsKey(limdPO.ChildID.Value))
                        //        {
                        //            reqQty = Convert.ToInt32(hashtable[limdPO.ChildID.Value]);
                        //            isLMID = false;
                        //        }
                        //        else
                        //        {
                        //            hashtable.Add(limdPO.ChildID.Value, parentQty * limdPO.BomQty.Value);
                        //            reqQty = parentQty * limdPO.BomQty.Value;
                        //            isLMID = true;
                        //            dr = dtLMIDPO.NewRow();
                        //            dr["ChildID"] = limdPO.ChildID;
                        //            dr["ChildQty"] = reqQty;
                        //            dr["LMID"] = string.Empty;
                        //        }
                        //    }

                        //    if (reqQty <= 0)
                        //        continue;

                        //    if (reqQty >= limdPO.ChildQty.Value)
                        //    {
                        //        updateChildQty = limdPO.ChildQty.Value;
                        //        reqQty = reqQty - limdPO.ChildQty.Value;
                        //    }
                        //    else
                        //    {
                        //        updateChildQty = reqQty;
                        //        reqQty = 0;
                        //    }
                        //    limdPO.CancelQty += updateChildQty;
                        //    hashtable[limdPO.ChildID] = reqQty;
                        //    lmidUpdate.Add(limdPO);

                        //    var inventoryChild = Inventory.GetInventoryByID(limdPO.LMIDChild);
                        //    inventoryChild.Quantity += updateChildQty;
                        //    inventoryChild.Updatedate = DateTime.Now;
                        //    inventoryChild.UpdatedBy = Globals.LoggedinUserID();
                        //    inventories.Add(inventoryChild);

                        //    var invshowchild = Inventory.GetInventoryByID(inventoryChild.LMID);
                        //    invshowchild.UpdatedBy = updateChildQty;
                        //    showInventories.Add(invshowchild);

                        //    if (isLMID)
                        //    {
                        //        dr["LMID"] += "$" + limdPO.LMIDChild + "#-" + updateChildQty;
                        //        dtLMIDPO.Rows.Add(dr);
                        //    }
                        //    else
                        //    {
                        //        if (dtLMIDPO.Rows.Cast<DataRow>().Any(tempdr => Convert.ToInt64(tempdr["ChildID"]) == limdPO.ChildID))
                        //        {
                        //            dr["LMID"] += "$" + limdPO.LMIDChild + "#-" + updateChildQty;
                        //        }
                        //    }
                        //#endregion 
                        #endregion

                        #region Process Datatable
                        //foreach (DataRow dataRow in dtLMIDPO.Rows)
                        //{
                        //var subContractSubProduct = SubContractSubProduct.GetSubContractSubProductOrderLineByID(parentOrderline.OrderLineID, Convert.ToInt64(dataRow["ChildID"]));
                        //subContractSubProduct.SubProdRecIssueQty -= Convert.ToInt32(dataRow["ChildQty"]);
                        //subContractSubProduct.UpdateDate = DateTime.Now;
                        //subContractSubProduct.UpdateUser = Globals.LoggedinUserID();
                        //subContractSubProduct.OutSubProdDesc += dataRow["LMID"].ToString();
                        //subprodlist.Add(subContractSubProduct);


                        //#region Dataset for SOMS
                        //var productSupplimentFG = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline.SubProductSupplimentID));
                        //DataRow dr1 = dtGRSub.NewRow();
                        //dr1["ItemOfNoPO"] = Convert.ToInt64(orderline.ItemNoOfPO);
                        //dr1["MaterialCodeFG"] = productSupplimentFG.ProductID.Trim();
                        //ProductSuppliment prodComponent =
                        //    ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(dataRow["ChildID"]));
                        //dr1["MaterialCodeComponent"] = prodComponent.ProductID.Trim();
                        //dr1["OrderLineID"] = parentOrderline.OrderLineID;
                        //dr1["PONo"] = orderline.PONo;
                        //dr1["QuantityFG"] = orderline.SubQuantity;
                        //dr1["QuantityComponent"] = Convert.ToInt32(dataRow["ChildQty"]);
                        //dr1["StorageLoc"] = orderline.StorageLoc;
                        //dtGRSub.Rows.Add(dr1);

                        //DataRow drCancelGRSub = dtCancelGRSub.NewRow();
                        //drCancelGRSub["PONo"] = orderline.PONo;
                        //drCancelGRSub["OrderLineID"] = orderline.OrderLineID;
                        //drCancelGRSub["MaterialCodeFG"] = productSupplimentFG.ProductID.ToString().Trim();
                        //ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(subContractSubProduct.SubProductID));
                        //drCancelGRSub["MaterialCodeComponent"] = prod.ProductID.ToString().Trim();
                        //drCancelGRSub["ItemOfNoPO"] = orderline.ItemNoOfPO;
                        //drCancelGRSub["StorageLoc"] = orderline.StorageLoc;
                        //drCancelGRSub["QuantityFG"] = orderline.SubQuantity;
                        //drCancelGRSub["QuantityComponent"] = 0;
                        //dtCancelGRSub.Rows.Add(drCancelGRSub);

                        //#endregion
                        //}
                        #endregion
                        #endregion

                        if (isValid)
                        {
                            #region Save Data
                            foreach (OrderLine temp in orderlines)
                            {
                                //OrderLine.UpdateOrderLine(temp.OrderLineID, OrderlineStatus.Unloaded.ToString(), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);
                                OrderLine.UpdateOrderLine(temp.OrderLineID, temp.Status, Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);
                            }

                            OrderLine.UpdateOrderLine(orderline);
                            OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);

                            foreach (Inventory temp in inventories)
                                Inventory.UpdateInventory(temp);

                            var transList = new ProductTransaction.ListProductTransaction();
                            foreach (Inventory inv in showInventories)
                            {
                                int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

                                if (inv.UpdatedBy != 0)
                                {
                                    transList.Add(new ProductTransaction(0, inv.LMID, QtyTaken, Globals.GetDate(),
                                                                         inv.LocationID, null,
                                                                         Convert.ToInt32(TransactionType.Stock_Cancelled),
                                                                         null, this.CurrentWarehouseID,
                                                                         Convert.ToInt32(User.Identity.Name),
                                                                         Globals.GetDate(), null));
                                }

                            }
                            foreach (ProductTransaction trans in transList)
                            {
                                ProductTransaction.InsertProductTransaction(trans);
                            }

                            //foreach (OrderHeader temp in orderHeader4ConvertStatus)
                            //    OrderHeader.UpdateOrderHeader(temp.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);

                            //foreach (SubContractSubProduct subContractUpdate in subprodlist)
                            //{
                            //    SubContractSubProduct.UpdateSubContractSubProductOrderLine1(subContractUpdate.OrderLineID,
                            //                                                                subContractUpdate.OrderHeaderID,
                            //                                                                subContractUpdate.PONo,
                            //                                                                subContractUpdate.ItemNoOfPO,
                            //                                                                subContractUpdate.SubProductID,
                            //                                                                subContractUpdate.SubProdReqQty,
                            //                                                                subContractUpdate.SubProdRecQty,
                            //                                                                subContractUpdate.OutSubProdDesc,
                            //                                                                subContractUpdate.CreateUser,
                            //                                                                subContractUpdate.CreateDate,
                            //                                                                subContractUpdate.UpdateUser,
                            //                                                                subContractUpdate.UpdateDate,
                            //                                                                subContractUpdate.IsActive,
                            //                                                                subContractUpdate.AltProductID,
                            //                                                                subContractUpdate.AltQty);
                            //}

                            foreach (LMIDLink1 temp in lmidUpdate)
                                LMIDLink1.UpdateCancelQty(Convert.ToInt64(temp.ID), Convert.ToInt32(temp.CancelQty));

                            Session["CurrentPickList"] = showInventories;
                            TransManager.CommitTransaction();
                            #endregion
                        }
                    }
                }

                dsCancelGR.Tables.Add(dtCancelGR);
                dsCancelGRSub.Tables.Add(dtCancelGRSub);
                dsGRSub.Tables.Add(dtGRSub);
                try
                {
                    #region SOMS Web Service Calling
                    DataSet QNDS1 = new DataSet();
                    DataSet QNDS2 = new DataSet();
                    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                    if (dsCancelGR.Tables[0].Rows.Count > 0)
                    {
                        QNDS1 = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 102,
                                                   dsCancelGR, Convert.ToInt64(Globals.LoggedinUserID()));
                        base.errorlogofSOMS(QNDS1);
                    }
                    if (dsCancelGRSub.Tables[0].Rows.Count > 0)
                    {
                        QNDS2 = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 102,
                                                   dsCancelGRSub, Convert.ToInt64(Globals.LoggedinUserID()));
                        base.errorlogofSOMS(QNDS2);
                    }
                    if (dsGRSub.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in dsGRSub.Tables[0].Rows)
                        {
                            DataSet ds = new DataSet();
                            DataTable dt = new DataTable();
                            dt.Columns.Add("ItemOfNoPO", typeof(Int64));
                            dt.Columns.Add("MaterialCodeFG", typeof(string));
                            dt.Columns.Add("MaterialCodeComponent", typeof(string));
                            dt.Columns.Add("OrderLineID", typeof(Int64));
                            dt.Columns.Add("PONo", typeof(Int64));
                            dt.Columns.Add("QuantityFG", typeof(decimal));
                            dt.Columns.Add("QuantityComponent", typeof(decimal));
                            dt.Columns.Add("StorageLoc", typeof(string));

                            DataRow dr1 = dt.NewRow();
                            dr1["ItemOfNoPO"] = dr["ItemOfNoPO"];
                            dr1["MaterialCodeFG"] = dr["MaterialCodeFG"];
                            dr1["MaterialCodeComponent"] = dr["MaterialCodeComponent"];
                            dr1["OrderLineID"] = dr["OrderLineID"];
                            dr1["PONo"] = dr["PONo"];
                            dr1["QuantityFG"] = dr["QuantityFG"];
                            dr1["QuantityComponent"] = dr["QuantityComponent"];
                            dr1["StorageLoc"] = dr["StorageLoc"];

                            dt.Rows.Add(dr1);
                            ds.Tables.Add(dt);
                            DataSet QNDS3 = new DataSet();
                            QNDS3 = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 542,
                                                       ds, Convert.ToInt64(Globals.LoggedinUserID()));
                            base.errorlogofSOMS(QNDS3);
                        }
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    PopupMsg(ex.Message);
                    ExceptionError(ex);
                }
            }
            catch (Exception ex)
            {
                isValid = false;
                PopupMsg(ex.Message);
                TransManager.RoleBackTransaction();
            }

            if (recordcouter == 0)
            {
                PopupMsg("Please select the items for Cancel!");
                return;
            }

            if (!isValid)
            {
                PopupMsg("Some invalid records for Cancel!");
                return;
            }

            gvwOrderLine.DataBind();
            btnGenerate.Visible = gvwOrderLine.Rows.Count > 0;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);

            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);
            //Commented by raymond chiu on 2010-04-14
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop_qcChecklist", String.Format(@"javascript:window.open('../Reports/PrintSelectiveQCchecklist.aspx?vikatakavi={0}', 'PrintSelectiveQCchecklist{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');", OrderID, OrderID), true);
        }

        //protected void btnGenerate_Click(object sender, EventArgs e)
        //{
        //    bool isValid = true;
        //    int RecNo = 0;
        //    OrderLine.ListOrderLine orderlinelist = new OrderLine.ListOrderLine();
        //    Inventory.ListInventory inventoryList = new Inventory.ListInventory();
        //    Inventory.ListInventory showinvlist = new Inventory.ListInventory();
        //    OrderHeader.ListOrderHeader orderHeader4ConvertStatus = new OrderHeader.ListOrderHeader();
        //    SubContractSubProduct.ListSubContractSubProduct subprodlist = new SubContractSubProduct.ListSubContractSubProduct();
        //    LMIDLink1.ListLMIDLink1 LMIDUpdate = new LMIDLink1.ListLMIDLink1();

        //    DataSet dsCancelGR = new DataSet();
        //    DataTable dtCancelGR = new DataTable();

        //    DataSet dsCancelGRSub = new DataSet();
        //    DataTable dtCancelGRSub = new DataTable();

        //    dtCancelGR.Columns.Add("PONo", typeof(Int64));
        //    dtCancelGR.Columns.Add("OrderLineID", typeof(Int64));
        //    dtCancelGR.Columns.Add("MaterialCodeFG", typeof(string));
        //    dtCancelGR.Columns.Add("ItemOfNoPO", typeof(Int64));
        //    dtCancelGR.Columns.Add("QuantityFG", typeof(Int64));
        //    dtCancelGR.Columns.Add("StorageLoc", typeof(string));
        //    dtCancelGR.Columns.Add("MaterialCodeComponent", typeof(string));
        //    dtCancelGR.Columns.Add("QuantityComponent", typeof(Int64));

        //    dtCancelGRSub.Columns.Add("PONo", typeof(Int64));
        //    dtCancelGRSub.Columns.Add("OrderLineID", typeof(Int64));
        //    dtCancelGRSub.Columns.Add("MaterialCodeFG", typeof(string));
        //    dtCancelGRSub.Columns.Add("MaterialCodeComponent", typeof(string));
        //    dtCancelGRSub.Columns.Add("ItemOfNoPO", typeof(Int64));
        //    dtCancelGRSub.Columns.Add("QuantityFG", typeof(Int64));
        //    dtCancelGRSub.Columns.Add("StorageLoc", typeof(string));
        //    dtCancelGRSub.Columns.Add("QuantityComponent", typeof(Int64));

        //    DataSet dsGRSub = new DataSet();
        //    DataTable dtGRSub = new DataTable();
        //    dtGRSub.Columns.Add("ItemOfNoPO", typeof(Int64));
        //    dtGRSub.Columns.Add("MaterialCodeFG", typeof(string));
        //    dtGRSub.Columns.Add("MaterialCodeComponent", typeof(string));
        //    dtGRSub.Columns.Add("OrderLineID", typeof(Int64));
        //    dtGRSub.Columns.Add("PONo", typeof(Int64));
        //    dtGRSub.Columns.Add("QuantityFG", typeof(decimal));
        //    dtGRSub.Columns.Add("QuantityComponent", typeof(decimal));
        //    dtGRSub.Columns.Add("StorageLoc", typeof(string));

        //    if (gvwOrderLine.Rows.Count > 0)
        //    {
        //         try
        //        {
        //            TransManager.BeginTransaction();

        //            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
        //            {
        //                if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
        //                {
        //                    RecNo++;
        //                    Label lblOrderType = (Label)gvrow.FindControl("lblOrderType");
        //                    if(lblOrderType.Text== SubOrderType.WMS_PO.ToString())
        //                    {
        //                        OrderLine orderline1 = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
        //                        if (orderline1.Status == OrderlineStatus.Cancelled.ToString())
        //                        {
        //                            ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //                            gvrow.ToolTip = "It has been cancelled by another user!";
        //                            gvrow.ForeColor = System.Drawing.Color.Red;
        //                            PopupMsg("It has been cancelled by another user!");
        //                            return;
        //                        }
        //                        Inventory.ListInventory inv = Inventory.GetInventoriesOrderlineID(orderline1.OrderLineID);
        //                        if (inv != null && inv.Count == 1)
        //                        {
        //                            orderlinelist.Add(orderline1);
        //                            inv[0].Status = InventoryStatus.Cancelled.ToString();
        //                            inventoryList.Add(inv[0]);
        //                            Inventory invshow = Inventory.GetInventoryByID(inv[0].LMID);
        //                            invshow.UpdatedBy = -1*invshow.ReservedQuantity;
        //                            if (invshow.UpdatedBy!=0)
        //                                showinvlist.Add(invshow);
        //                            OrderLine orderline2 = OrderLine.GetOrderLineByID(Convert.ToInt64(orderline1.ParentID));
        //                            OrderHeader orderheader2 = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(orderline2.OrderHeaderID));
        //                            if (orderheader2.Status == Convert.ToByte(OrderStatus.Completed))
        //                                orderHeader4ConvertStatus.Add(orderheader2);
        //                            int ParentQty = Convert.ToInt32(inv[0].ReservedQuantity);

        //                            OrderLine.ListOrderLine orderlineQCList = OrderLine.GetOrderLinesParentID(orderline1.OrderLineID);

        //                            DataRow drCancelGR = dtCancelGR.NewRow();
        //                            drCancelGR["PONo"] = orderline1.PONo;
        //                            drCancelGR["OrderLineID"] = orderline1.OrderLineID;
        //                            ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline1.SubProductSupplimentID));
        //                            drCancelGR["MaterialCodeFG"] = prod.ProductID.ToString().Trim();
        //                            drCancelGR["ItemOfNoPO"] = orderline1.ItemNoOfPO;
        //                            drCancelGR["QuantityFG"] = orderline1.SubQuantity;
        //                            drCancelGR["StorageLoc"] = orderline1.StorageLoc;
        //                            drCancelGR["MaterialCodeComponent"] = "0";
        //                            drCancelGR["QuantityComponent"] = 0;
        //                            dtCancelGR.Rows.Add(drCancelGR);

        //                            foreach (OrderLine orderlineQC in orderlineQCList)
        //                            {
        //                                orderlinelist.Add(orderlineQC);
        //                                Inventory.ListInventory invstockInList = Inventory.GetInventoriesOrderlineID(orderlineQC.OrderLineID);
        //                                foreach (Inventory invstockIn in invstockInList)
        //                                {
        //                                    if (invstockIn.ReservedQuantity > 0)
        //                                    {
        //                                        isValid = false;
        //                                        //gvrow.Enabled = false;
        //                                        gvrow.ForeColor = System.Drawing.Color.Red;
        //                                        gvrow.ToolTip = "This line has goods issue and cannot cancel goods receive!";
        //                                        ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //                                        ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
        //                                    }
        //                                    else
        //                                    {
        //                                        ParentQty += Convert.ToInt32(invstockIn.Quantity);
        //                                        invstockIn.Status = InventoryStatus.Cancelled.ToString();
        //                                        inventoryList.Add(invstockIn);
        //                                        Inventory invStockInshow = Inventory.GetInventoryByID(invstockIn.LMID);
        //                                        invStockInshow.UpdatedBy = -1 * invStockInshow.Quantity;
        //                                        showinvlist.Add(invStockInshow);
        //                                    }
        //                                }
        //                            }

        //                            if (ParentQty != orderline1.SubQuantity)
        //                            {
        //                                isValid = false;
        //                                //gvrow.Enabled = false;
        //                                gvrow.ForeColor = System.Drawing.Color.Red;
        //                                gvrow.ToolTip = "Some invalid records for Cancel!";
        //                                ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //                                ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            isValid = false;
        //                            //gvrow.Enabled = false;
        //                            gvrow.ForeColor = System.Drawing.Color.Red;
        //                            gvrow.ToolTip = "Some invalid records for Cancel!";
        //                            ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //                            ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
        //                        }
        //                    }
        //                    else if (lblOrderType.Text == SubOrderType.SubContractPO.ToString())
        //                    {
        //                        OrderLine orderline1 = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
        //                        Inventory.ListInventory inv = Inventory.GetInventoriesOrderlineID(orderline1.OrderLineID);
        //                        if (orderline1.Status == OrderlineStatus.Cancelled.ToString())
        //                        {
        //                            ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //                            gvrow.ToolTip = "It has been cancelled by another user!";
        //                            gvrow.ForeColor = System.Drawing.Color.Red;
        //                            PopupMsg("It has been cancelled by another user!");
        //                            return;
        //                        }
        //                        //if (inv != null && inv.Count == 1 && orderline1.SubQuantity == inv[0].ReservedQuantity && orderline1.Status == OrderlineStatus.Received.ToString() && orderline1.QCQty == 0)
        //                        if (inv != null && inv.Count == 1)
        //                        {
        //                            orderlinelist.Add(orderline1);
        //                            inv[0].Status = InventoryStatus.Cancelled.ToString();
        //                            inventoryList.Add(inv[0]);
        //                            Inventory invshow = Inventory.GetInventoryByID(inv[0].LMID);
        //                            invshow.UpdatedBy = -1*invshow.ReservedQuantity;
        //                            if (invshow.UpdatedBy!=0)
        //                                showinvlist.Add(invshow);
        //                            int ParentQty = Convert.ToInt32(inv[0].ReservedQuantity);

        //                            OrderLine orderline2 = OrderLine.GetOrderLineByID(Convert.ToInt64(orderline1.ParentID));
        //                            OrderHeader orderheader2 = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(orderline2.OrderHeaderID));
        //                            if (orderheader2.Status == Convert.ToByte(OrderStatus.Completed))
        //                                orderHeader4ConvertStatus.Add(orderheader2);

        //                            OrderLine.ListOrderLine orderlineQCList = OrderLine.GetOrderLinesParentID(orderline1.OrderLineID);
        //                            foreach (OrderLine orderlineQC in orderlineQCList)
        //                            {
        //                                orderlinelist.Add(orderlineQC);
        //                                Inventory.ListInventory invstockInList = Inventory.GetInventoriesOrderlineID(orderlineQC.OrderLineID);
        //                                foreach (Inventory invstockIn in invstockInList)
        //                                {
        //                                    if (invstockIn.ReservedQuantity > 0)
        //                                    {
        //                                        isValid = false;
        //                                        //gvrow.Enabled = false;
        //                                        gvrow.ForeColor = System.Drawing.Color.Red;
        //                                        gvrow.ToolTip = "This line has goods issue and cannot cancel goods receive!";
        //                                        ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //                                        ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
        //                                    }
        //                                    else
        //                                    {
        //                                        ParentQty += Convert.ToInt32(invstockIn.Quantity);
        //                                        invstockIn.Status= InventoryStatus.Cancelled.ToString();
        //                                        inventoryList.Add(invstockIn);
        //                                        Inventory invStockInshow = Inventory.GetInventoryByID(invstockIn.LMID);
        //                                        invStockInshow.UpdatedBy = -1 * invStockInshow.Quantity;
        //                                        showinvlist.Add(invStockInshow);
        //                                    }
        //                                }
        //                            }

        //                            if (ParentQty != orderline1.SubQuantity)
        //                            {
        //                                isValid = false;
        //                                //gvrow.Enabled = false;
        //                                gvrow.ForeColor = System.Drawing.Color.Red;
        //                                gvrow.ToolTip = "Some invalid records for Cancel!";
        //                                ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //                                ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
        //                            }
        //                            // increase stock qty of child issue product in sub contract PO-----------
        //                            Hashtable ht = new Hashtable();
        //                            LMIDLink2.ListLMIDLink2 LMIDQCZone = LMIDLink2.GetLMIDLink2ByParentLMID(2, inv[0].LMID, orderline1.OrderLineID);
        //                            LMIDLink1.ListLMIDLink1 LMIDPO = LMIDLink1.GetLMIDLink1ByParentLMID(LMIDQCZone[0].LMIDChild, orderline2.OrderLineID);

        //                            DataTable dt = new DataTable();
        //                            dt.Columns.Add("ChildID", typeof(Int64));
        //                            dt.Columns.Add("ChildQty", typeof(Int32));
        //                            dt.Columns.Add("LMID", typeof(string));
        //                            DataRow dr=null;
        //                            foreach (LMIDLink1 temp in LMIDPO)
        //                            {
        //                                int updateChildQty=0;
        //                                int reqQty = 0;
        //                                bool isLMID = true;
        //                                if (temp.AltChildID == null && temp.ChildQty > temp.CancelQty)
        //                                {
        //                                    //updateChildQty = ParentQty * Convert.ToInt32(temp.BomQty);
        //                                    if (ht.ContainsKey(temp.ChildID))
        //                                    {
        //                                        reqQty = Convert.ToInt32(ht[temp.ChildID]);
        //                                        isLMID = false;
        //                                    }
        //                                    else
        //                                    {
        //                                        ht.Add(temp.ChildID, ParentQty * Convert.ToInt32(temp.BomQty));
        //                                        reqQty = ParentQty * Convert.ToInt32(temp.BomQty);
        //                                        isLMID = true;
        //                                        dr = dt.NewRow();
        //                                        dr["ChildID"] = temp.ChildID;
        //                                        dr["ChildQty"] = reqQty;
        //                                        dr["LMID"]="";
        //                                    }
        //                                    if (reqQty > 0)
        //                                    {
        //                                        if (reqQty >= Convert.ToInt32(temp.ChildQty))
        //                                        {
        //                                            updateChildQty = Convert.ToInt32(temp.ChildQty);
        //                                            reqQty = reqQty - Convert.ToInt32(temp.ChildQty);

        //                                        }
        //                                        else
        //                                        {
        //                                            updateChildQty = reqQty;
        //                                            reqQty = 0;
        //                                        }
        //                                        temp.CancelQty += updateChildQty;
        //                                        ht[temp.ChildID] = reqQty;
        //                                        LMIDUpdate.Add(temp);

        //                                        Inventory invchild = Inventory.GetInventoryByID(temp.LMIDChild.ToString());
        //                                        invchild.Quantity += updateChildQty;
        //                                        invchild.Updatedate = DateTime.Now;
        //                                        invchild.UpdatedBy = Globals.LoggedinUserID();
        //                                        inventoryList.Add(invchild);
        //                                        Inventory invshowchild = Inventory.GetInventoryByID(invchild.LMID);
        //                                        invshowchild.UpdatedBy = updateChildQty;
        //                                        showinvlist.Add(invshowchild);

        //                                        if (isLMID)
        //                                        {
        //                                            dr["LMID"] += "$" + temp.LMIDChild.ToString() + "#-" + updateChildQty.ToString();
        //                                            dt.Rows.Add(dr);
        //                                        }
        //                                        else
        //                                        {
        //                                            foreach (DataRow tempdr in dt.Rows)
        //                                            {
        //                                                if (Convert.ToInt64(tempdr["ChildID"]) == temp.ChildID)
        //                                                {
        //                                                    dr["LMID"] += "$" + temp.LMIDChild.ToString() + "#-" + updateChildQty.ToString();
        //                                                    break;
        //                                                }
        //                                            }
        //                                        }

        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    // Alternative Product here....
        //                                }

        //                             }
        //                            foreach (DataRow tempdr in dt.Rows)
        //                            {
        //                                //1. update issued sub product for 542
        //                                SubContractSubProduct subprodcontract = SubContractSubProduct.GetSubContractSubProductOrderLineByID(orderline2.OrderLineID, Convert.ToInt64(tempdr["ChildID"]));
        //                                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline1.SubProductSupplimentID));
        //                                ProductSuppliment subProduct = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(subprodcontract.SubProductID));
        //                                //subprodcontract.SubProdRecIssueQty -= Convert.ToInt32(tempdr["ChildQty"]);
        //                                //subprodcontract.UpdateDate = DateTime.Now;
        //                                //subprodcontract.UpdateUser = Globals.LoggedinUserID();
        //                                //subprodcontract.OutSubProdDesc += tempdr["LMID"].ToString();
        //                                //subprodlist.Add(subprodcontract);                                        
        //                                //DataRow dr1 = dtGRSub.NewRow();
        //                                //dr1["ItemOfNoPO"] = Convert.ToInt64(orderline1.ItemNoOfPO);
        //                                //dr1["MaterialCodeFG"] = prodFG.ProductID.ToString().Trim();
        //                                //ProductSuppliment prodComponent = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(tempdr["ChildID"]));
        //                                //dr1["MaterialCodeComponent"] = prodComponent.ProductID.ToString().Trim();
        //                                //dr1["OrderLineID"] = orderline2.OrderLineID;
        //                                //dr1["PONo"] = orderline1.PONo;
        //                                //dr1["QuantityFG"] = orderline1.SubQuantity;
        //                                //dr1["QuantityComponent"] = Convert.ToInt32(tempdr["ChildQty"]);
        //                                //dr1["StorageLoc"] = orderline1.StorageLoc;
        //                                //dtGRSub.Rows.Add(dr1);

        //                                DataRow drCancelGRSub = dtCancelGRSub.NewRow();
        //                                drCancelGRSub["PONo"] = orderline1.PONo;
        //                                drCancelGRSub["OrderLineID"] = orderline1.OrderLineID;
        //                                drCancelGRSub["MaterialCodeFG"] = product.ProductID.ToString().Trim();                                        
        //                                drCancelGRSub["MaterialCodeComponent"] = subProduct.ProductID.ToString().Trim();
        //                                drCancelGRSub["ItemOfNoPO"] = orderline1.ItemNoOfPO;
        //                                drCancelGRSub["StorageLoc"] = orderline1.StorageLoc;
        //                                drCancelGRSub["QuantityFG"] = orderline1.SubQuantity;
        //                                drCancelGRSub["QuantityComponent"] = 0;
        //                                dtCancelGRSub.Rows.Add(drCancelGRSub);
        //                            }
        //                            //------------------------------------------------------------------------
        //                        }
        //                        else
        //                        {
        //                            isValid = false;
        //                            //gvrow.Enabled = false;
        //                            gvrow.ForeColor = System.Drawing.Color.Red;
        //                            gvrow.ToolTip = "Some invalid records for Cancel!";
        //                            ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //                            ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        isValid = false;
        //                        //gvrow.Enabled = false;
        //                        gvrow.ForeColor = System.Drawing.Color.Red;
        //                        gvrow.ToolTip = "Invalid Order Type. Only WMS PO and SubContract PO";
        //                        ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //                        ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
        //                    }
        //                }
        //            }

        //            dsCancelGR.Tables.Add(dtCancelGR);
        //            dsCancelGRSub.Tables.Add(dtCancelGRSub);
        //            dsGRSub.Tables.Add(dtGRSub);
        //            try
        //            {
        //                DataSet QNDS1 = new DataSet();
        //                DataSet QNDS2 = new DataSet();
        //                SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
        //                if (dsCancelGR.Tables[0].Rows.Count > 0)
        //                {
        //                    QNDS1=wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 102, dsCancelGR, Convert.ToInt64(Globals.LoggedinUserID()));
        //                    base.errorlogofSOMS(QNDS1);
        //                }
        //                if (dsCancelGRSub.Tables[0].Rows.Count > 0)
        //                {
        //                    QNDS2 = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 102, dsCancelGRSub, Convert.ToInt64(Globals.LoggedinUserID()));
        //                    base.errorlogofSOMS(QNDS2);
        //                }
        //                if (dsGRSub.Tables[0].Rows.Count > 0)
        //                {
        //                    foreach (DataRow dr in dsGRSub.Tables[0].Rows)
        //                    {
        //                        DataSet ds = new DataSet();
        //                        DataTable dt = new DataTable();
        //                        dt.Columns.Add("ItemOfNoPO", typeof(Int64));
        //                        dt.Columns.Add("MaterialCodeFG", typeof(string));
        //                        dt.Columns.Add("MaterialCodeComponent", typeof(string));
        //                        dt.Columns.Add("OrderLineID", typeof(Int64));
        //                        dt.Columns.Add("PONo", typeof(Int64));
        //                        dt.Columns.Add("QuantityFG", typeof(decimal));
        //                        dt.Columns.Add("QuantityComponent", typeof(decimal));
        //                        dt.Columns.Add("StorageLoc", typeof(string));

        //                        DataRow dr1 = dt.NewRow();
        //                        dr1["ItemOfNoPO"] = dr["ItemOfNoPO"];
        //                        dr1["MaterialCodeFG"] = dr["MaterialCodeFG"];
        //                        dr1["MaterialCodeComponent"] = dr["MaterialCodeComponent"];
        //                        dr1["OrderLineID"] = dr["OrderLineID"];
        //                        dr1["PONo"] = dr["PONo"];
        //                        dr1["QuantityFG"] = dr["QuantityFG"];
        //                        dr1["QuantityComponent"] = dr["QuantityComponent"];
        //                        dr1["StorageLoc"] = dr["StorageLoc"];

        //                        dt.Rows.Add(dr1);
        //                        ds.Tables.Add(dt);
        //                        DataSet QNDS3 = new DataSet();
        //                        QNDS3 = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 542, ds, Convert.ToInt64(Globals.LoggedinUserID()));
        //                        base.errorlogofSOMS(QNDS3);
        //                    }
        //                }

        //            }
        //            catch (Exception ex)
        //            {
        //                PopupMsg(ex.Message);
        //                base.ExceptionError(ex);
        //            }

        //            if (isValid)
        //            {
        //                foreach(OrderLine temp in orderlinelist)
        //                    OrderLine.UpdateOrderLine(temp.OrderLineID, OrderlineStatus.Cancelled.ToString(), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);
        //                foreach(Inventory temp in inventoryList)
        //                    Inventory.UpdateInventory(temp);
        //                ProductTransaction.ListProductTransaction transList = new ProductTransaction.ListProductTransaction();
        //                foreach (Inventory inv in showinvlist)
        //                {
        //                    int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

        //                    if (inv.UpdatedBy != 0)
        //                    {
        //                        transList.Add(new ProductTransaction(0, inv.LMID, QtyTaken, Globals.GetDate(), inv.LocationID, null,
        //                          Convert.ToInt32(TransactionType.Stock_Cancelled), null, this.CurrentWarehouseID,
        //                          Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
        //                    }

        //                }
        //                foreach (ProductTransaction trans in transList)
        //                {
        //                    ProductTransaction.InsertProductTransaction(trans);
        //                }
        //                foreach(OrderHeader temp in orderHeader4ConvertStatus)
        //                    OrderHeader.UpdateOrderHeader(temp.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);
        //                foreach (SubContractSubProduct subContractUpdate in subprodlist)
        //                {
        //                    SubContractSubProduct.UpdateSubContractSubProductOrderLine1(subContractUpdate.OrderLineID,
        //                            subContractUpdate.OrderHeaderID, subContractUpdate.PONo, subContractUpdate.ItemNoOfPO,
        //                            subContractUpdate.SubProductID, subContractUpdate.SubProdReqQty, subContractUpdate.SubProdRecQty,
        //                            subContractUpdate.OutSubProdDesc, subContractUpdate.CreateUser,
        //                            subContractUpdate.CreateDate, subContractUpdate.UpdateUser, subContractUpdate.UpdateDate,
        //                            subContractUpdate.IsActive, subContractUpdate.AltProductID, subContractUpdate.AltQty);
        //                }

        //                foreach (LMIDLink1 temp in LMIDUpdate)
        //                    LMIDLink1.UpdateCancelQty(Convert.ToInt64(temp.ID), Convert.ToInt32(temp.CancelQty));

        //                Session["CurrentPickList"] = showinvlist;
        //                TransManager.CommitTransaction();
        //            }
        //            else
        //                TransManager.RoleBackTransaction();
        //        }
        //        catch(Exception ex)
        //        {
        //            isValid = false;
        //            PopupMsg(ex.Message);
        //            TransManager.RoleBackTransaction();
        //        }

        //    }

        //    if (RecNo==0)
        //        PopupMsg("Please select the items for Cancel!");
        //    else if (!isValid)
        //    {
        //        PopupMsg("Some invalid records for Cancel!");
        //    }
        //    else
        //    {
        //        gvwOrderLine.DataBind();
        //        btnGenerate.Visible = gvwOrderLine.Rows.Count > 0;
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);

        //        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);
        //        //Commented by raymond chiu on 2010-04-14
        //        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop_qcChecklist", String.Format(@"javascript:window.open('../Reports/PrintSelectiveQCchecklist.aspx?vikatakavi={0}', 'PrintSelectiveQCchecklist{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');", OrderID, OrderID), true);
        //    }
        //}

        //protected void btnSearch_Click(object sender, EventArgs e)
        //{
        //    gvwOrderLine.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.PO), null, "", 0, 0, 0, 0, 0, "", OrderlineStatus.Received, this.CurrentWarehouseID, null, "", txtBatchNo.Text, txtLotNo.Text, null);
        //    gvwOrderLine.DataBind();
        //}

        //protected void btnAll_Click(object sender, EventArgs e)
        //{
        //    getALL();
        //}
        //private void getALL()
        //{
        //    gvwOrderLine.DataSource = OrderLine.GetOrderLines(OrderlineStatus.Received.ToString(), this.CurrentWarehouseID);
        //    gvwOrderLine.DataBind();
        //}

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            OrderHeader.ListOrderHeader orders = new OrderHeader.ListOrderHeader();
            if (ddlSearch.SelectedValue == "Supplier")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 111, Convert.ToInt32(OrderType.PO), null, null, null, null, null, ddlSuppliers.SelectedValue, null, null, null);
            else if (ddlSearch.SelectedValue == "PO No")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 111, Convert.ToInt32(OrderType.PO), null, null, null, txtSearch.Text, null, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Transaction ID")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 111, Convert.ToInt32(OrderType.PO), null, null, null, null, txtSearch.Text, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Document Ref")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 111, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, txtSearch.Text, null, null);
            else if (ddlSearch.SelectedValue == "External Ref")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 111, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "AWB No")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 111, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, txtSearch.Text);
            else if (ddlSearch.SelectedValue == "Batch No")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 111, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "Lot No")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 111, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, null, null, txtSearch.Text);


            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                DateTime fromDate = Convert.ToDateTime(txtSearch.Text);
                DateTime toDate = fromDate.AddDays(1).AddMinutes(-1);

                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 111, Convert.ToInt32(OrderType.PO), null, fromDate, toDate, null, null, null, null, null, null);
            }

            // added by raymond chiu on 2010-04-16 for QC Completed PO orderlines
            OrderHeader.ListOrderHeader ordersQC = new OrderHeader.ListOrderHeader();
            if (ddlSearch.SelectedValue == "Supplier")
                ordersQC = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 112, Convert.ToInt32(OrderType.PO), null, null, null, null, null, ddlSuppliers.SelectedValue, null, null, null);
            else if (ddlSearch.SelectedValue == "PO No")
                ordersQC = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 112, Convert.ToInt32(OrderType.PO), null, null, null, txtSearch.Text, null, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Transaction ID")
                ordersQC = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 112, Convert.ToInt32(OrderType.PO), null, null, null, null, txtSearch.Text, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Document Ref")
                ordersQC = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 112, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, txtSearch.Text, null, null);
            else if (ddlSearch.SelectedValue == "External Ref")
                ordersQC = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 112, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "AWB No")
                ordersQC = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 112, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, txtSearch.Text);
            else if (ddlSearch.SelectedValue == "Batch No")
                ordersQC = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 112, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "Lot No")
                ordersQC = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 112, Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, null, null, txtSearch.Text);


            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                DateTime fromDate = Convert.ToDateTime(txtSearch.Text);
                DateTime toDate = fromDate.AddDays(1).AddMinutes(-1);

                ordersQC = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, 112, Convert.ToInt32(OrderType.PO), null, fromDate, toDate, null, null, null, null, null, null);
            }
            //---------------------------------------------------------------------------------




            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            Hashtable ht = new Hashtable();
            foreach (OrderHeader order in orders)
            {
                //amend by raymond chiu on 2010-02-08 to remove duplicate
                if (ht.ContainsKey(order.OrderHeaderID))
                {

                }
                else
                {
                    ht.Add(order.OrderHeaderID, order.OrderLinesByOrderHeaderID.Count);
                    foreach (OrderLine line in order.OrderLinesByOrderHeaderID)
                    {
                        if (line.Status == OrderlineStatus.Received.ToString() && isGoodsValid4Cancel(line.OrderLineID))
                        {
                            line.OrderHeaderByOrderHeaderID = order;
                            orderlines.Add(line);
                        }
                    }
                }
            }

            Hashtable htQC = new Hashtable();
            foreach (OrderHeader order in ordersQC)
            {
                //amend by raymond chiu on 2010-02-08 to remove duplicate
                if (htQC.ContainsKey(order.OrderHeaderID))
                {

                }
                else
                {
                    htQC.Add(order.OrderHeaderID, order.OrderLinesByOrderHeaderID.Count);
                    foreach (OrderLine line in order.OrderLinesByOrderHeaderID)
                    {
                        if (line.Status == OrderlineStatus.QCCompleted.ToString() && isGoodsValid4Cancel(line.OrderLineID))
                        {
                            line.OrderHeaderByOrderHeaderID = order;
                            orderlines.Add(line);
                        }
                    }
                }
            }

            gvwOrderLine.DataSource = orderlines;
            gvwOrderLine.DataBind();

            btnGenerate.Visible = gvwOrderLine.Rows.Count > 0;
            btnGenerate.Visible = this.IsInRole(Modules.Cancel_GoodsReceive, AccessLevel.WriteAccess);

            ChangeSearch();
        }

        private bool isGoodsValid4Cancel(long orderlineid)
        {
            OrderLine.ListOrderLine orderlineQCList = OrderLine.GetOrderLinesParentID(orderlineid);

            if (orderlineQCList.Count == 0)
            {
                var inventory = Inventory.GetInventoriesOrderlineID(orderlineid).OrderByDescending(t => t.Updatedate).FirstOrDefault();
                var orderline = OrderLine.GetOrderLineByID(orderlineid);

                Session.Add(string.Format("InventorySession_{0}", orderline.OrderLineID), inventory);

                if (inventory == null || inventory.ReservedQuantity != orderline.SubQuantity || orderline.QCQty != 0)
                {
                    return false;
                }

                return true;
                //Inventory.ListInventory inv = Inventory.GetInventoriesOrderlineID(orderlineid);
                //OrderLine order = OrderLine.GetOrderLineByID(orderlineid);
                //if (inv.Count != 1)
                //{
                //    return false;
                //}
                //else
                //{
                //    if (order.SubQuantity != inv[0].ReservedQuantity || order.QCQty != 0)
                //    {
                //        return false;
                //    }
                //    else
                //    {
                //        return true;
                //    }
                //}
            }
            else
            {
                foreach (OrderLine orderlineQC in orderlineQCList)
                {
                    Inventory.ListInventory inv = Inventory.GetInventoriesOrderlineID(orderlineQC.OrderLineID);
                    if (inv.Count > 0)
                    {
                        int putawayqty = 0;
                        foreach (Inventory inv1 in inv)
                            putawayqty += Convert.ToInt32(inv1.Quantity);
                        if (orderlineQC.PutAwayQuantity != putawayqty)
                            return false;
                    }
                    else
                    {
                        if (orderlineQC.PutAwayQuantity != 0)
                        {
                            return false;
                        }

                    }

                    var orderline = OrderLine.GetOrderLineByID(orderlineid);
                    Session.Add(string.Format("InventorySession_{0}", orderline.OrderLineID), inv);
                }
            }

            return true;
        }

        protected void ddlSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlSuppliers.SelectedValue = "";
            ChangeSearch();
        }

        private void ChangeSearch()
        {
            if (ddlSearch.SelectedValue == "Supplier")
            {
                ddlSuppliers.Visible = true;
                if (ddlSuppliers.Items.Count < 2)
                {
                    Supplier.ListSupplier suppliers = Supplier.GetSuppliers();
                    ddlSuppliers.DataSource = suppliers;
                    ddlSuppliers.DataBind();
                }
                txtSearch.Visible = false;
                imgOrderDate.Visible = false;
                cvOrderDate.Enabled = false;
                calOrderDate.Enabled = false;
                rfvSuppliers.Enabled = true;
                rfvSearch.Enabled = false;
                cvOrderDate.Enabled = false;

            }
            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                ddlSuppliers.Visible = false;
                txtSearch.Visible = true;
                imgOrderDate.Visible = true;
                cvOrderDate.Enabled = true;
                calOrderDate.Enabled = true;
                rfvSuppliers.Enabled = false;
                rfvSearch.Enabled = true;
                cvOrderDate.Enabled = true;
            }
            else
            {

                txtSearch.Visible = true;
                rfvSearch.Enabled = true;
                ddlSuppliers.Visible = false;
                imgOrderDate.Visible = false;
                cvOrderDate.Enabled = false;
                calOrderDate.Enabled = false;
                rfvSuppliers.Enabled = false;
                cvOrderDate.Enabled = false;
            }
        }

        public string GetOrderType(string subordertypeid)
        {
            return Enum.GetName(typeof(SubOrderType), Convert.ToInt16(subordertypeid));
        }
    }
}