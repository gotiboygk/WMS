using System;
using System.Data;
using System.Linq;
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
using QI.BLL.Inventory;
using QI;
using System.Text;
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Incoming_SubContractPOCancel : AdminBasePage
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

            var somsReturnSubCons = new List<SOMSReturnSubCon>();
            var productTransactions = new ProductTransaction.ListProductTransaction();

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

                    if (lblOrderType.Text != SubOrderType.SubContractPO.ToString())
                    {
                        chkCheck.Enabled = false;
                        chkCheck.Visible = false;
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Invalid Order Type. This function is only apply for SubContract PO";
                        PopupMsg("Invalid Order Type. This function is only apply for SubContract PO");
                        return;
                    }

                    var orderline = OrderLine.GetOrderLineByID((long)datakey.Value);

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

                    orderlines.Add(orderline);
                    var parentOrderline = OrderLine.GetOrderLineByID(orderline.ParentID.Value);
                    var parentOrderheader = OrderHeader.GetOrderHeaderByID(parentOrderline.OrderHeaderID.Value);

                    if (parentOrderheader.Status == Convert.ToByte(OrderStatus.Completed))
                        orderHeader4ConvertStatus.Add(parentOrderheader);

                    var orderlineQCList = OrderLine.GetOrderLinesParentID(orderline.OrderLineID);

                    BOM.ListBOM beforeAltbomlist = SubContract.GetBOMsPOLevel1(parentOrderline.OrderLineID);
                    ALTORDBOM.ListALTORDBOM bomlist = GetAfterAltBomList(parentOrderline.OrderLineID.ToString(), beforeAltbomlist);
                    ProductSuppliment productSuppliment = ProductSuppliment.GetProductSupplimentByID(parentOrderline.ProductSupplimentID.Value);

                    if (bomlist.Count == 0)
                    {
                        chkCheck.Enabled = false;
                        chkCheck.Visible = false;
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "No Bom in SubContract PO( " + parentOrderline.PONo.ToString() + ") of " + productSuppliment.ProductName + " (" + productSuppliment.ProductID + "), Please Check!!!";
                        PopupMsg("No Bom in SubContract PO( " + parentOrderline.PONo.ToString() + ") of " + productSuppliment.ProductName + " (" + productSuppliment.ProductID + "), Please Check!!!");
                        return;
                    }

                    var productSupplimentDict = new Dictionary<long, ProductSuppliment>();
                    foreach (ALTORDBOM oBom in bomlist)
                    {
                        long childID = oBom.AltProductID.HasValue ? oBom.AltProductID.Value : oBom.ProductID;
                        int childReturnQty = oBom.Qty * oBom.AltQty * orderline.SubQuantity.Value;
                        Inventory.ListInventory returnInventories = Inventory.GetInventoriesProductSupplimentID(childID, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, 1000);

                        if (!productSupplimentDict.ContainsKey(childID))
                            productSupplimentDict.Add(childID, ProductSuppliment.GetProductSupplimentByID(childID));

                        var somsReturnSubCon = new SOMSReturnSubCon();
                        somsReturnSubCon.ItemNoOfPO = (long)orderline.ItemNoOfPO.Value;
                        somsReturnSubCon.MaterialCodeComponent = productSupplimentDict[childID].ProductID;
                        somsReturnSubCon.MaterialCodeFG = productSuppliment.ProductID;
                        somsReturnSubCon.OrderLineID = orderline.OrderLineID;
                        somsReturnSubCon.PONo = (long)orderline.PONo.Value;
                        somsReturnSubCon.QuantityFG = orderline.SubQuantity.Value;
                        somsReturnSubCon.QuantityComponent = childReturnQty;
                        somsReturnSubCon.StorageLoc = orderline.StorageLoc;
                        somsReturnSubCons.Add(somsReturnSubCon);

                        foreach (Inventory returnInventory in returnInventories)
                        {
                            if (returnInventory.Status != "StockIn")
                                continue;

                            returnInventory.Quantity += childReturnQty;
                            returnInventory.Updatedate = DateTime.Now;
                            inventories.Add(returnInventory);

                            productTransactions.Add(new ProductTransaction(0, returnInventory.LMID, returnInventory.Quantity,
                                Globals.GetDate(), null, returnInventory.LocationID, Convert.ToInt32(TransactionType.Stock_Cancelled),
                                orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name),
                                Globals.GetDate(), null));

                            var invStockInshow = Inventory.GetInventoryByID(returnInventory.LMID);
                            invStockInshow.Quantity = childReturnQty;
                            invStockInshow.UpdatedBy = 1 * orderline.SubQuantity.Value;
                            showInventories.Add(invStockInshow);
                            break;
                        }
                    }
                }

                try
                {
                    #region SOMS Web Service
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

                    foreach (var item in somsReturnSubCons)
                    {
                        dtGRSub.Rows.Add(item.ItemNoOfPO, item.MaterialCodeFG, item.MaterialCodeComponent, item.OrderLineID, item.PONo, item.QuantityFG, item.QuantityComponent, item.StorageLoc);
                    }

                    dsGRSub.Tables.Add(dtGRSub);

                    var wsSoms = new SOMSWebService.SOMSService();
                    var resultSet = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 542, dsGRSub, Convert.ToInt64(Globals.LoggedinUserID()));
                    base.errorlogofSOMS(resultSet);
                    #endregion

                    //#region SOMS Web Service Calling
                    //DataSet QNDS1 = new DataSet();
                    //DataSet QNDS2 = new DataSet();
                    //SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                    //if (dsCancelGR.Tables[0].Rows.Count > 0)
                    //{
                    //    QNDS1 = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 102,
                    //                               dsCancelGR, Convert.ToInt64(Globals.LoggedinUserID()));
                    //    base.errorlogofSOMS(QNDS1);
                    //}
                    //if (dsCancelGRSub.Tables[0].Rows.Count > 0)
                    //{
                    //    QNDS2 = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 102,
                    //                               dsCancelGRSub, Convert.ToInt64(Globals.LoggedinUserID()));
                    //    base.errorlogofSOMS(QNDS2);
                    //}
                    //if (dsGRSub.Tables[0].Rows.Count > 0)
                    //{
                    //    foreach (DataRow dr in dsGRSub.Tables[0].Rows)
                    //    {
                    //        DataSet ds = new DataSet();
                    //        DataTable dt = new DataTable();
                    //        dt.Columns.Add("ItemOfNoPO", typeof(Int64));
                    //        dt.Columns.Add("MaterialCodeFG", typeof(string));
                    //        dt.Columns.Add("MaterialCodeComponent", typeof(string));
                    //        dt.Columns.Add("OrderLineID", typeof(Int64));
                    //        dt.Columns.Add("PONo", typeof(Int64));
                    //        dt.Columns.Add("QuantityFG", typeof(decimal));
                    //        dt.Columns.Add("QuantityComponent", typeof(decimal));
                    //        dt.Columns.Add("StorageLoc", typeof(string));

                    //        DataRow dr1 = dt.NewRow();
                    //        dr1["ItemOfNoPO"] = dr["ItemOfNoPO"];
                    //        dr1["MaterialCodeFG"] = dr["MaterialCodeFG"];
                    //        dr1["MaterialCodeComponent"] = dr["MaterialCodeComponent"];
                    //        dr1["OrderLineID"] = dr["OrderLineID"];
                    //        dr1["PONo"] = dr["PONo"];
                    //        dr1["QuantityFG"] = dr["QuantityFG"];
                    //        dr1["QuantityComponent"] = dr["QuantityComponent"];
                    //        dr1["StorageLoc"] = dr["StorageLoc"];

                    //        dt.Rows.Add(dr1);
                    //        ds.Tables.Add(dt);
                    //        DataSet QNDS3 = new DataSet();
                    //        QNDS3 = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 542,
                    //                                   ds, Convert.ToInt64(Globals.LoggedinUserID()));
                    //        base.errorlogofSOMS(QNDS3);
                    //    }
                    //}
                    //#endregion
                }
                catch (Exception ex)
                {
                    PopupMsg(ex.Message);
                    ExceptionError(ex);
                }

                if (isValid)
                {
                    #region Save Data

                    //force to change parent's status to pending
                    foreach (OrderHeader orderheader in orderHeader4ConvertStatus)
                        OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);

                    foreach (OrderLine orderline in orderlines)
                    {
                        OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Cancelled), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);
                        OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Cancelled.ToString(), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);
                    }

                    foreach (Inventory inventory in inventories)
                    {
                        Inventory.UpdateInventory(inventory);
                    }

                    Session["CurrentPickList"] = inventories;

                    foreach (ProductTransaction trans in productTransactions)
                    {
                        ProductTransaction.InsertProductTransaction(trans);
                    }

                    foreach (SubContractSubProduct subContractUpdate in subprodlist)
                    {
                        SubContractSubProduct.UpdateSubContractSubProductOrderLine1(subContractUpdate.OrderLineID,
                                subContractUpdate.OrderHeaderID, subContractUpdate.PONo, subContractUpdate.ItemNoOfPO,
                                subContractUpdate.SubProductID, subContractUpdate.SubProdReqQty, subContractUpdate.SubProdRecQty,
                                subContractUpdate.OutSubProdDesc, subContractUpdate.CreateUser,
                                subContractUpdate.CreateDate, subContractUpdate.UpdateUser, subContractUpdate.UpdateDate,
                                subContractUpdate.IsActive, subContractUpdate.AltProductID, subContractUpdate.AltQty);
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
        //    int recordno = 0;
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

        //    if (gvwOrderLine.Rows.Count == 0)
        //    {
        //        PopupMsg("No record for processing SubCon PO Cancel!");
        //        return;
        //    }

        //    try
        //    {
        //        TransManager.BeginTransaction();

        //        foreach (GridViewRow gvrow in gvwOrderLine.Rows)
        //        {
        //            var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
        //            var lblOrderType = gvrow.FindControl("lblOrderType") as Label;
        //            var datakey = gvwOrderLine.DataKeys[gvrow.RowIndex];

        //            if (chkCheck == null || lblOrderType == null)
        //                continue;

        //            if (!(chkCheck.Checked && chkCheck.Enabled))
        //                continue;

        //            recordno++;

        //            if (lblOrderType.Text != SubOrderType.SubContractPO.ToString())
        //            {
        //                gvrow.ForeColor = System.Drawing.Color.Red;
        //                gvrow.ToolTip = "Invalid Order Type. This function is only for SubContract PO.";
        //                chkCheck.Enabled = false;
        //                chkCheck.Visible = false;
        //                return;
        //            }

        //            OrderLine orderline = OrderLine.GetOrderLineByID((long)datakey.Value);
        //            Inventory.ListInventory inventory = Inventory.GetInventoriesOrderlineID(orderline.ParentID.Value);
        //            SubContract subContractUpd = SubContract.GetSubContractOrderLineByID(long.Parse(orderline.ParentID.ToString()));
        //            subContractUpd.UpdateUser = Globals.LoggedinUserID();

        //            if (orderline.Status == OrderlineStatus.Cancelled.ToString())
        //            {
        //                chkCheck.Enabled = false;
        //                gvrow.ToolTip = "It has been cancelled by another user!";
        //                gvrow.ForeColor = System.Drawing.Color.Red;
        //                PopupMsg("It has been cancelled by another user!");
        //                return;
        //            }
        //            else if (inventory != null && inventory.Count == 1)
        //            {
        //                gvrow.ForeColor = System.Drawing.Color.Red;
        //                gvrow.ToolTip = "Some invalid records for Cancel!";
        //                chkCheck.Enabled = false;
        //                chkCheck.Visible = false;
        //                return;
        //            }
        //            else
        //            {
        //                orderlinelist.Add(orderline);
        //                OrderLine orderline2 = OrderLine.GetOrderLineByID(Convert.ToInt64(orderline.ParentID));
        //                int ParentQty = Convert.ToInt32(inventory[0].ReservedQuantity);
        //                //inventory[0].Status = InventoryStatus.Cancelled.ToString();
        //                //inventoryList.Add(inventory[0]);
        //                //Inventory invshow = Inventory.GetInventoryByID(inventory[0].LMID);
        //                //invshow.UpdatedBy = -1 * invshow.ReservedQuantity;
        //                //if (invshow.UpdatedBy != 0)
        //                //    showinvlist.Add(invshow);
        //                //int ParentQty = Convert.ToInt32(inventory[0].ReservedQuantity);

        //                //OrderLine orderline2 = OrderLine.GetOrderLineByID(Convert.ToInt64(orderline.ParentID));
        //                //OrderHeader orderheader2 = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(orderline2.OrderHeaderID));
        //                //if (orderheader2.Status == Convert.ToByte(OrderStatus.Completed))
        //                //    orderHeader4ConvertStatus.Add(orderheader2);

        //                //OrderLine.ListOrderLine orderlineQCList = OrderLine.GetOrderLinesParentID(orderline.OrderLineID);
        //                //foreach (OrderLine orderlineQC in orderlineQCList)
        //                //{
        //                //    orderlinelist.Add(orderlineQC);
        //                //    Inventory.ListInventory invstockInList = Inventory.GetInventoriesOrderlineID(orderlineQC.OrderLineID);
        //                //    foreach (Inventory invstockIn in invstockInList)
        //                //    {
        //                //        if (invstockIn.ReservedQuantity > 0)
        //                //        {
        //                //            gvrow.ForeColor = System.Drawing.Color.Red;
        //                //            gvrow.ToolTip = "This line has goods issue and cannot cancel goods receive!";
        //                //            chkCheck.Enabled = false;
        //                //            chkCheck.Visible = false;
        //                //            return;
        //                //        }
        //                //        else
        //                //        {
        //                //            ParentQty += Convert.ToInt32(invstockIn.Quantity);
        //                //            invstockIn.Status = InventoryStatus.Cancelled.ToString();
        //                //            inventoryList.Add(invstockIn);
        //                //            Inventory invStockInshow = Inventory.GetInventoryByID(invstockIn.LMID);
        //                //            invStockInshow.UpdatedBy = -1 * invStockInshow.Quantity;
        //                //            showinvlist.Add(invStockInshow);
        //                //        }
        //                //    }
        //                //}

        //                // increase stock qty of child issue product in sub contract PO-----------
        //                Hashtable ht = new Hashtable();
        //                LMIDLink1.ListLMIDLink1 lmidlink1 = LMIDLink1.GetLMIDLink1ByParentLMID(inventory[0].LMID, orderline2.OrderLineID);

        //                DataRow dr = null;
        //                DataTable dt = new DataTable();
        //                dt.Columns.Add("ChildID", typeof(Int64));
        //                dt.Columns.Add("ChildQty", typeof(Int32));
        //                dt.Columns.Add("LMID", typeof(string));

        //                foreach (LMIDLink1 temp in lmidlink1)
        //                {
        //                    int reqQty = 0;
        //                    int updateChildQty = 0;
        //                    bool isLMID = true;

        //                    //updateChildQty = ParentQty * Convert.ToInt32(temp.BomQty);
        //                    if (ht.ContainsKey(temp.ChildID))
        //                    {
        //                        reqQty = Convert.ToInt32(ht[temp.ChildID]);
        //                        isLMID = false;
        //                    }
        //                    else
        //                    {
        //                        ht.Add(temp.ChildID, ParentQty * Convert.ToInt32(temp.BomQty));
        //                        reqQty = ParentQty * Convert.ToInt32(temp.BomQty);
        //                        isLMID = true;
        //                        dr = dt.NewRow();
        //                        dr["ChildID"] = temp.ChildID;
        //                        dr["ChildQty"] = reqQty;
        //                        dr["LMID"] = "";
        //                    }

        //                    if (reqQty > 0)
        //                    {
        //                        if (reqQty >= Convert.ToInt32(temp.ChildQty))
        //                        {
        //                            updateChildQty = Convert.ToInt32(temp.ChildQty);
        //                            reqQty = reqQty - Convert.ToInt32(temp.ChildQty);

        //                        }
        //                        else
        //                        {
        //                            updateChildQty = reqQty;
        //                            reqQty = 0;
        //                        }
        //                        temp.CancelQty += updateChildQty;
        //                        ht[temp.ChildID] = reqQty;
        //                        LMIDUpdate.Add(temp);

        //                        Inventory invchild = Inventory.GetInventoryByID(temp.LMIDChild);
        //                        invchild.Quantity += updateChildQty;
        //                        invchild.Updatedate = DateTime.Now;
        //                        invchild.UpdatedBy = Globals.LoggedinUserID();
        //                        inventoryList.Add(invchild);

        //                        Inventory invshowchild = Inventory.GetInventoryByID(invchild.LMID);
        //                        invshowchild.UpdatedBy = updateChildQty;
        //                        showinvlist.Add(invshowchild);

        //                        if (isLMID)
        //                        {
        //                            dr["LMID"] += "$" + temp.LMIDChild + "#-" + updateChildQty;
        //                            dt.Rows.Add(dr);
        //                        }
        //                        else
        //                        {
        //                            foreach (DataRow tempdr in dt.Rows)
        //                            {
        //                                if (Convert.ToInt64(tempdr["ChildID"]) == temp.ChildID)
        //                                {
        //                                    dr["LMID"] += "$" + temp.LMIDChild + "#-" + updateChildQty;
        //                                    break;
        //                                }
        //                            }
        //                        }
        //                    }
        //                }

        //                foreach (DataRow tempdr in dt.Rows)
        //                {
        //                    SubContractSubProduct subprodcontract = SubContractSubProduct.GetSubContractSubProductOrderLineByID(orderline2.OrderLineID, Convert.ToInt64(tempdr["ChildID"]));
        //                    subprodcontract.SubProdRecIssueQty -= Convert.ToInt32(tempdr["ChildQty"]);
        //                    subprodcontract.UpdateDate = DateTime.Now;
        //                    subprodcontract.UpdateUser = Globals.LoggedinUserID();
        //                    subprodcontract.OutSubProdDesc += tempdr["LMID"].ToString();
        //                    subprodlist.Add(subprodcontract);

        //                    ProductSuppliment prodFG = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline.SubProductSupplimentID));

        //                    DataRow dr1 = dtGRSub.NewRow();
        //                    dr1["ItemOfNoPO"] = Convert.ToInt64(orderline.ItemNoOfPO);
        //                    dr1["MaterialCodeFG"] = prodFG.ProductID.ToString().Trim();
        //                    ProductSuppliment prodComponent = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(tempdr["ChildID"]));
        //                    dr1["MaterialCodeComponent"] = prodComponent.ProductID.ToString().Trim();
        //                    dr1["OrderLineID"] = orderline2.OrderLineID;
        //                    dr1["PONo"] = orderline.PONo;
        //                    dr1["QuantityFG"] = orderline.SubQuantity;
        //                    dr1["QuantityComponent"] = Convert.ToInt32(tempdr["ChildQty"]);
        //                    dr1["StorageLoc"] = orderline.StorageLoc;
        //                    dtGRSub.Rows.Add(dr1);

        //                    DataRow drCancelGRSub = dtCancelGRSub.NewRow();
        //                    drCancelGRSub["PONo"] = orderline.PONo;
        //                    drCancelGRSub["OrderLineID"] = orderline.OrderLineID;
        //                    drCancelGRSub["MaterialCodeFG"] = prodFG.ProductID.ToString().Trim();
        //                    ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(subprodcontract.SubProductID));
        //                    drCancelGRSub["MaterialCodeComponent"] = prod.ProductID.ToString().Trim();
        //                    drCancelGRSub["ItemOfNoPO"] = orderline.ItemNoOfPO;
        //                    drCancelGRSub["StorageLoc"] = orderline.StorageLoc;
        //                    drCancelGRSub["QuantityFG"] = orderline.SubQuantity;
        //                    drCancelGRSub["QuantityComponent"] = 0;
        //                    dtCancelGRSub.Rows.Add(drCancelGRSub);
        //                }
        //            }
        //        }

        //        dsCancelGR.Tables.Add(dtCancelGR);
        //        dsCancelGRSub.Tables.Add(dtCancelGRSub);
        //        dsGRSub.Tables.Add(dtGRSub);

        //        try
        //        {
        //            DataSet QNDS1 = new DataSet();
        //            DataSet QNDS2 = new DataSet();
        //            SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();

        //            if (dsGRSub.Tables[0].Rows.Count > 0)
        //            {
        //                foreach (DataRow dr in dsGRSub.Tables[0].Rows)
        //                {
        //                    DataSet ds = new DataSet();
        //                    DataTable dt = new DataTable();
        //                    dt.Columns.Add("ItemOfNoPO", typeof(Int64));
        //                    dt.Columns.Add("MaterialCodeFG", typeof(string));
        //                    dt.Columns.Add("MaterialCodeComponent", typeof(string));
        //                    dt.Columns.Add("OrderLineID", typeof(Int64));
        //                    dt.Columns.Add("PONo", typeof(Int64));
        //                    dt.Columns.Add("QuantityFG", typeof(decimal));
        //                    dt.Columns.Add("QuantityComponent", typeof(decimal));
        //                    dt.Columns.Add("StorageLoc", typeof(string));

        //                    DataRow dr1 = dt.NewRow();
        //                    dr1["ItemOfNoPO"] = dr["ItemOfNoPO"];
        //                    dr1["MaterialCodeFG"] = dr["MaterialCodeFG"];
        //                    dr1["MaterialCodeComponent"] = dr["MaterialCodeComponent"];
        //                    dr1["OrderLineID"] = dr["OrderLineID"];
        //                    dr1["PONo"] = dr["PONo"];
        //                    dr1["QuantityFG"] = dr["QuantityFG"];
        //                    dr1["QuantityComponent"] = dr["QuantityComponent"];
        //                    dr1["StorageLoc"] = dr["StorageLoc"];

        //                    dt.Rows.Add(dr1);
        //                    ds.Tables.Add(dt);
        //                    DataSet QNDS3 = new DataSet();
        //                    QNDS3 = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 542, ds, Convert.ToInt64(Globals.LoggedinUserID()));
        //                    base.errorlogofSOMS(QNDS3);
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            PopupMsg(ex.Message);
        //            base.ExceptionError(ex);
        //        }

        //        if (!isValid)
        //        {
        //            TransManager.RoleBackTransaction();
        //            return;
        //        }

        //        foreach (OrderLine temp in orderlinelist)
        //            OrderLine.UpdateOrderLine(temp.OrderLineID, OrderlineStatus.Cancelled.ToString(), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);

        //        foreach (Inventory temp in inventoryList)
        //            Inventory.UpdateInventory(temp);

        //        ProductTransaction.ListProductTransaction transList = new ProductTransaction.ListProductTransaction();
        //        foreach (Inventory inv in showinvlist)
        //        {
        //            int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

        //            if (inv.UpdatedBy != 0)
        //            {
        //                transList.Add(new ProductTransaction(0, inv.LMID, QtyTaken, Globals.GetDate(), inv.LocationID, null,
        //                  Convert.ToInt32(TransactionType.Stock_Cancelled), null, this.CurrentWarehouseID,
        //                  Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
        //            }

        //        }

        //        foreach (ProductTransaction trans in transList)
        //        {
        //            ProductTransaction.InsertProductTransaction(trans);
        //        }

        //        foreach (OrderHeader temp in orderHeader4ConvertStatus)
        //            OrderHeader.UpdateOrderHeader(temp.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(Globals.LoggedinUserID()), DateTime.Now);

        //        foreach (SubContractSubProduct subContractUpdate in subprodlist)
        //        {
        //            SubContractSubProduct.UpdateSubContractSubProductOrderLine1(subContractUpdate.OrderLineID,
        //                    subContractUpdate.OrderHeaderID, subContractUpdate.PONo, subContractUpdate.ItemNoOfPO,
        //                    subContractUpdate.SubProductID, subContractUpdate.SubProdReqQty, subContractUpdate.SubProdRecQty,
        //                    subContractUpdate.OutSubProdDesc, subContractUpdate.CreateUser,
        //                    subContractUpdate.CreateDate, subContractUpdate.UpdateUser, subContractUpdate.UpdateDate,
        //                    subContractUpdate.IsActive, subContractUpdate.AltProductID, subContractUpdate.AltQty);
        //        }

        //        foreach (LMIDLink1 temp in LMIDUpdate)
        //            LMIDLink1.UpdateCancelQty(Convert.ToInt64(temp.ID), Convert.ToInt32(temp.CancelQty));

        //        Session["CurrentPickList"] = showinvlist;
        //        TransManager.CommitTransaction();
        //    }

        //    catch (Exception ex)
        //    {
        //        isValid = false;
        //        PopupMsg(ex.Message);
        //        TransManager.RoleBackTransaction();
        //    }


        //    if (recordno == 0)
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            #region GetOrderHeader
            OrderHeader.ListOrderHeader orderheaders = new OrderHeader.ListOrderHeader();

            if (ddlSearch.SelectedValue == "Supplier")
                orderheaders = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, ddlSuppliers.SelectedValue, null, null, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "PO No")
                orderheaders = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, txtSearch.Text, null, null, null, null, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "Transaction ID")
                orderheaders = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, txtSearch.Text, null, null, null, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "Document Ref")
                orderheaders = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, txtSearch.Text, null, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "External Ref")
                orderheaders = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, null, txtSearch.Text, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "AWB No")
                orderheaders = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, null, null, txtSearch.Text, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "Batch No")
                orderheaders = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, null, null, null, txtSearch.Text, null, "Trans");
            else if (ddlSearch.SelectedValue == "Lot No")
                orderheaders = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, null, null, null, null, txtSearch.Text, "Trans");

            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                DateTime fromDate = Convert.ToDateTime(txtSearch.Text);
                DateTime toDate = fromDate.AddDays(1).AddMinutes(-1);
                orderheaders = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), fromDate, toDate, null, null, null, null, null, null, null, null, "Trans");
            }
            #endregion

            Hashtable hashtable = new Hashtable();
            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            foreach (OrderHeader orderheader in orderheaders)
            {
                //amend by raymond chiu on 2010-02-08 to remove duplicate
                if (hashtable.ContainsKey(orderheader.OrderHeaderID))
                    continue;

                foreach (OrderLine orderLine in orderheader.OrderLinesByOrderHeaderID)
                {
                    if (orderLine.Status != "Unloaded")
                        continue;

                    orderLine.OrderHeaderByOrderHeaderID = orderheader;
                    orderlines.Add(orderLine);
                }
                hashtable.Add(orderheader.OrderHeaderID, orderheader.OrderLinesByOrderHeaderID.Count);
            }

            gvwOrderLine.DataSource = orderlines;
            gvwOrderLine.DataBind();

            btnGenerate.Visible = gvwOrderLine.Rows.Count > 0;
            btnGenerate.Visible = this.IsInRole(Modules.SubContractPO_Receive, AccessLevel.WriteAccess);

            ChangeSearch();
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

        protected ALTORDBOM.ListALTORDBOM GetAfterAltBomList(string orderlineid, BOM.ListBOM beforeAltbomlist)
        {

            ALTORDBOM.ListALTORDBOM oAltBom = new ALTORDBOM.ListALTORDBOM();
            foreach (BOM temp in beforeAltbomlist)
            {
                ALTORDBOM a = new ALTORDBOM();
                a.ProductID = temp.ProductID;
                a.AssemblyID = temp.AssemblyID;
                a.Qty = temp.Qty;
                a.RootQty = temp.RootQty;
                a.Level = temp.Level;
                a.Path = temp.Path;
                a.UpdatedDate = temp.UpdatedDate;
                a.AltQty = 1;
                a.AltProductID = null;
                oAltBom.Add(a);
            }

            //foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            //{
            //    string hdnorderlineid = ((HiddenField)gvrow.FindControl("hdnOrderLineID")).Value.ToString();

            //    if (hdnorderlineid == orderlineid)
            //    {
            //        foreach (ALTORDBOM oBom in oAltBom)
            //        {
            //            GridView Component = ((GridView)gvrow.FindControl("gvwComponent"));
            //            foreach (GridViewRow orow in Component.Rows)
            //            {
            //                if (oBom.ProductID == long.Parse(((HiddenField)orow.FindControl("hdnAssemblyID")).Value.ToString()))
            //                {
            //                    if (((DropDownList)orow.FindControl("ddlAltProduct")).SelectedValue != "")
            //                    {
            //                        long newID = long.Parse(((DropDownList)orow.FindControl("ddlAltProduct")).SelectedValue.ToString());
            //                        ALTBOM getQtyBom = ALTBOM.GetALTBOMByID(newID, oBom.ProductID);
            //                        oBom.AltProductID = newID;
            //                        oBom.AltQty = getQtyBom.Qty;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            return oAltBom;
        }
    }

    public struct SOMSReturnSubCon
    {
        public long ItemNoOfPO;
        public string MaterialCodeFG;
        public string MaterialCodeComponent;
        public long OrderLineID;
        public long PONo;
        public decimal QuantityFG;
        public decimal QuantityComponent;
        public string StorageLoc;
    }
}