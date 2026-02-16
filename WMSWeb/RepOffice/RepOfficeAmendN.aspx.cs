using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QI;
using QI.BLL.WMS;
using QI.UI.Admin;
using QI.WS;
using OrderStatus = QI.OrderStatus;
using OrderType = QI.OrderType;
using TransactionType = QI.TransactionType;
using Microsoft.Web.Services3.Security.Tokens;
using System.Collections.Generic;
using QI.BLL.Inventory;

public partial class RepOffice_RepOfficeAmendN : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);

        if (Page.IsPostBack)
            return;

        //Added - 05192015 for CR000291 - Enhancement on return shipment module with plan verification
        //ddlWarehouse.Items.Clear();

        var activeWarehouseSupplimentList = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSuppliments();

        ddlWarehouse.DataSource = activeWarehouseSupplimentList;
        ddlWarehouse.DataBind();

        RemoveInvalidPlanSloc(ddlWarehouse, activeWarehouseSupplimentList);
    }

    #region Dropdown list

    protected void listsearch_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        switch (listsearch.SelectedValue)
        {
            case "1":
                SetUpReleaseShipment();
                break;
            case "2":
                SetUpReturnShipment();
                break;
            case "3":
                SetUpReShipment();
                break;
            default:
                break;
        }
    }

    private void SetUpReleaseShipment()
    {
        lblAction.Text = string.Empty;
        ddlShipAction.Visible = false;
        ddlWarehouse.Visible = false;
        this.lblNote.Visible = false;
    }

    private void SetUpReturnShipment()
    {
        lblAction.Text = string.Empty;
        lblStorageLoc.Visible = true;
        ddlShipAction.Visible = false;
        ddlWarehouse.Visible = true;
        this.lblNote.Visible = true;
    }

    private void SetUpReShipment()
    {
        lblAction.Text = "Is this returned shipment for Change Product??";
        lblAction.Visible = true;
        ddlShipAction.Visible = true;
        lblStorageLoc.Visible = false;
        ddlWarehouse.Visible = false;
        this.lblNote.Visible = false;

        ddlShipAction.Items.Clear();
        ddlShipAction.Items.Add(new ListItem("--- Please select ---"));
        ddlShipAction.Items.Add(new ListItem("Yes", "1"));
        ddlShipAction.Items.Add(new ListItem("No", "0"));
    }

    #endregion

    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    this.btnupdate.Enabled = false;
    //    this.dgresult.Visible = false;
    //    this.lblmsg.Text = "";

    //    DataSet myds = new DataSet();

    //    if (this.txtIR.Text.ToString().Trim() == "" && this.txtOISNo.Text.ToString().Trim() == "")
    //    {
    //        this.lblmsg.Text = "Please input IR ID or OIS No.";
    //        this.lblmsg.Visible = true;
    //        this.Progressdiv.Disabled = false;
    //        this.btnSubmit.Enabled = true;
    //        return;
    //    }
    //    WarehouseUser.ListWarehouseUser dtwarehouse = QI.BLL.WMS.WarehouseUser.GetWarehouseUsersUserID(Convert.ToInt32(User.Identity.Name));
    //    string userWH = "0";
    //    foreach (WarehouseUser dtWH in dtwarehouse)
    //    {
    //        userWH = dtWH.WarehouseID.ToString();
    //        if (Session["WarehouseID"].ToString().Equals(dtWH.WarehouseID.ToString()))
    //            break;
    //    }

    //    WarehouseSuppliment dtSuppWH = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt32(userWH));
    //    int? userSuppWH = dtSuppWH.WarehouseID;

    //    WMSWebService wmsweb = new WMSWebService();

    //    if (ddlShipAction.SelectedValue == "2")
    //    {
    //        var whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt32(ddlWarehouse.SelectedValue));
    //        myds = wmsweb.WS_GetRepOfficeAmend(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(), txtIR.Text.Trim(), txtOISNo.Text.Trim(), whsupp.WarehouseID.Value, Convert.ToInt16(this.listsearch.SelectedValue));
    //    }
    //    else
    //    {
    //        myds = wmsweb.WS_GetRepOfficeAmend(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(), txtIR.Text.Trim(), txtOISNo.Text.Trim(), (int)userSuppWH, Convert.ToInt16(this.listsearch.SelectedValue));
    //    }

    //    if (myds.Tables[0].Rows.Count > 0)
    //    {
    //        this.dgresult.DataSource = myds;
    //        this.dgresult.DataBind();
    //        this.btnupdate.Enabled = true;
    //        this.dgresult.Visible = true;
    //    }
    //    else
    //    {
    //        this.lblmsg.Text = "No record found.";
    //        this.lblmsg.Visible = true;
    //    }

    //    this.Progressdiv.Disabled = false;
    //    this.btnSubmit.Enabled = true;

    //}

    //protected void btnUpdate_Click(object sender, EventArgs e)
    //{
    //    if (this.listsearch.SelectedValue == "3" && ddlShipAction.SelectedIndex == 0)
    //    {
    //        PopupMsg("Please decise this shipment will process 'change product' or not.");
    //        return;
    //    }

    //    int i = 0;
    //    CheckBox cb;
    //    TextBox txtremark;
    //    Boolean check = false;

    //    this.lblmsg.Text = "";

    //    DataTable mydt = new DataTable();
    //    DataRow MyRow;
    //    mydt = CreateDataTable();
    //    DataTable dt = new DataTable();
    //    dt.Columns.Add("ShipNo");

    //    Hashtable ht = new Hashtable();

    //    DataSet dsGIReverse = new DataSet();
    //    DataTable dtGIReverse = new DataTable();
    //    dtGIReverse.Columns.Add("OrderLineID", typeof(Int64));

    //    DataSet dsGIReturn = new DataSet();
    //    DataTable dtGIReturn = new DataTable();
    //    dtGIReturn.Columns.Add("OrderLineID", typeof(Int64));
    //    dtGIReturn.Columns.Add("ReturnSalesOrderNo", typeof(string));
    //    dtGIReturn.Columns.Add("SalesOrderMaterialNo", typeof(string));
    //    dtGIReturn.Columns.Add("MaterialCode", typeof(Int64));
    //    dtGIReturn.Columns.Add("Quantity", typeof(decimal));
    //    dtGIReturn.Columns.Add("StorageLoc", typeof(string));
    //    dtGIReturn.Columns.Add("SOMSShipmentNo", typeof(string));
    //    dtGIReturn.Columns.Add("AWBNo", typeof(string));
    //    dtGIReturn.Columns.Add("UnitOfMesurement", typeof(string));


    //    DataSet dsReShip = new DataSet();
    //    DataTable dtReShip = new DataTable();
    //    dtReShip.Columns.Add("ShipNo", typeof(string));

    //    DataSet dsSOReturn = new DataSet();
    //    DataTable dtSOReturn = new DataTable();
    //    dtSOReturn.Columns.Add("ShipNo", typeof(string));

    //    for (i = 0; i <= this.dgresult.Items.Count - 1; i++)
    //    {
    //        cb = ((CheckBox)this.dgresult.Items[i].FindControl("Select"));
    //        txtremark = ((TextBox)this.dgresult.Items[i].FindControl("txtRemark"));
    //        if (cb.Checked == true)
    //        {
    //            OrderLine orderline = null;
    //            var shipno = Convert.ToDecimal(this.dgresult.Items[i].Cells[1].Text);

    //            switch (listsearch.SelectedValue)
    //            {
    //                case "1":
    //                    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Pending), this.CurrentWarehouseID);
    //                    break;
    //                case "2":
    //                    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);
    //                    break;
    //                case "3":
    //                    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Returned), this.CurrentWarehouseID);
    //                    break;
    //                default:
    //                    lblmsg.Text = "Invaild search type is selected";
    //                    break;
    //            }
    //            //if (this.listsearch.SelectedValue == "1")
    //            //    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), null, this.CurrentWarehouseID);
    //            //else if (this.listsearch.SelectedValue == "2")
    //            //    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);
    //            //else if (this.listsearch.SelectedValue == "3")
    //            //    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Returned), this.CurrentWarehouseID);

    //            if (orderline != null)
    //            {
    //                check = true;

    //                MyRow = mydt.NewRow();
    //                MyRow["ShipNo"] = this.dgresult.Items[i].Cells[1].Text;
    //                MyRow["OISNo"] = this.dgresult.Items[i].Cells[10].Text;
    //                MyRow["OrderNum"] = this.dgresult.Items[i].Cells[2].Text;
    //                MyRow["Remark"] = txtremark.Text;
    //                mydt.Rows.Add(MyRow);

    //                DataRow dr = dt.NewRow();
    //                dr[0] = this.dgresult.Items[i].Cells[1].Text.ToString();
    //                ht.Add(this.dgresult.Items[i].Cells[1].Text.ToString(), i);
    //                dt.Rows.Add(dr);
    //            }
    //            else
    //            {
    //                dgresult.Items[i].ToolTip = "Shipment not belongs to this warehouse.";
    //                dgresult.Items[i].ForeColor = System.Drawing.Color.Red;
    //            }
    //        }
    //    }



    //    if (check == false)
    //    {
    //        this.lblmsg.Text = "Please choose at least one valid record.";
    //        this.lblmsg.Visible = true;
    //        this.Progressdiv.Disabled = false;
    //        this.btnupdate.Enabled = true;
    //        return;
    //    }
    //    else
    //    {
    //        DataSet myDataset = new DataSet();
    //        myDataset.Tables.Add(mydt);
    //        myDataset.Tables[0].TableName = "myDataset";

    //        string msg = "";
    //        WMSWebService wmsweb = new WMSWebService();
    //        msg = wmsweb.WS_RepOfficePickAmend_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(), myDataset, this.listsearch.SelectedValue.Trim());

    //        if (msg == "111")
    //        {
    //            Reset();

    //            if (this.listsearch.SelectedValue == "3")
    //            {
    //                dsReShip.Tables.Add(dt);
    //            }
    //            else
    //            {
    //                Inventory.ListInventory inventoryList = new Inventory.ListInventory();
    //                ProductTransaction.ListProductTransaction transactionList = new ProductTransaction.ListProductTransaction();

    //                for (i = 0; i <= mydt.Rows.Count - 1; i++)
    //                {
    //                    #region Inventory Release Reserved and return
    //                    bool isAllSuccess = true;
    //                    OrderLine orderline;
    //                    if (this.listsearch.SelectedValue == "1")
    //                        orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(mydt.Rows[i][0].ToString()), null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Pending), this.CurrentWarehouseID);
    //                    else
    //                        orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(mydt.Rows[i][0].ToString()), null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);

    //                    inventoryList.Clear();
    //                    transactionList.Clear();
    //                    if (orderline != null)
    //                    {
    //                        if (!String.IsNullOrEmpty(orderline.Description))
    //                        {
    //                            string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
    //                            if (LMID_Qty.Length > 0)
    //                            {
    //                                foreach (string lmid_qty in LMID_Qty)
    //                                {
    //                                    string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
    //                                    if (LMID_AND_Qty.Length == 2)
    //                                    {
    //                                        Inventory inventory = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
    //                                        if (inventory != null)
    //                                        {
    //                                            if (this.listsearch.SelectedValue == "1")
    //                                            {
    //                                                if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
    //                                                {
    //                                                    inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
    //                                                    inventory.Quantity += Convert.ToInt32(LMID_AND_Qty.GetValue(1));
    //                                                    inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
    //                                                    inventoryList.Add(inventory);

    //                                                    // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
    //                                                    ProductTransaction ProdTranDeduct = new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Reserve), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
    //                                                    ProductTransaction ProdTranAdd = new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_UnReserved), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
    //                                                    ProdTranAdd.OrderLineID = orderline.OrderLineID;
    //                                                    ProdTranDeduct.OrderLineID = orderline.OrderLineID;

    //                                                    transactionList.Add(ProdTranDeduct);
    //                                                    transactionList.Add(ProdTranAdd);
    //                                                    // --------------------------------------- End Modify --------------------------------------- //

    //                                                    //transactionList.Add(new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Reserve), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
    //                                                    //transactionList.Add(new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_UnReserved), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

    //                                                }
    //                                                else
    //                                                    isAllSuccess = false;
    //                                            }
    //                                            else if (this.listsearch.SelectedValue == "2")
    //                                            {
    //                                                inventory.Quantity += Convert.ToInt32(LMID_AND_Qty.GetValue(1));
    //                                                inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
    //                                                inventoryList.Add(inventory);

    //                                                // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
    //                                                ProductTransaction ProdTran = new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Returned), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
    //                                                ProdTran.OrderLineID = orderline.OrderLineID;
    //                                                transactionList.Add(ProdTran);
    //                                                // -------------------------------- End Modify -------------------------------- //

    //                                                //transactionList.Add(new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Returned), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

    //                                            }
    //                                        }
    //                                        else
    //                                            isAllSuccess = false;
    //                                    }
    //                                    else
    //                                        isAllSuccess = false;
    //                                }
    //                            }
    //                            else
    //                                isAllSuccess = false;
    //                        }
    //                        else
    //                            isAllSuccess = false;

    //                        if (isAllSuccess)
    //                        {
    //                            foreach (Inventory inv in inventoryList)
    //                            {
    //                                //Inventory.UpdateInventory(inv);
    //                                if (this.listsearch.SelectedValue == "1")
    //                                    Inventory.UpdateInventory(inv.LMID, (int)inv.UpdatedBy, -(int)inv.UpdatedBy, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
    //                                else
    //                                    Inventory.UpdateInventory(inv.LMID, (int)inv.UpdatedBy, 0, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
    //                            }

    //                            foreach (ProductTransaction trans in transactionList)
    //                            {
    //                                // Modified by Jay Chung(2011-3-30) for including OrderLineID in Product Transaction
    //                                WMSServiceProxy.AddProductTransaction(trans, Convert.ToInt32(Globals.LoggedinUserID()));
    //                                //ProductTransaction.InsertProductTransaction(trans.LMID, trans.Quantity, trans.TransactionDate,
    //                                //    trans.FromLocation, trans.ToLocation, trans.TransTypeID, trans.OrderHeaderID, trans.WarehouseSupplimentID,
    //                                //    trans.UpdatedBy, trans.UpdatedDate, null);
    //                            }

    //                            if (this.listsearch.SelectedValue == "2")
    //                                orderline.Status = OrderlineStatus.Returned.ToString();
    //                            else
    //                                orderline.Status = OrderlineStatus.Cancelled.ToString();
    //                            orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
    //                            orderline.UpdatedDate = Globals.GetDate();
    //                            orderline.IsChgProd = string.IsNullOrEmpty(ddlShipAction.SelectedValue) ? 0 : 1;
    //                            //orderline.LotNo = txtCustIC.Text;
    //                            //orderline.LMID = txtCustomer.Text;
    //                            //orderline.Remarks = attchname;

    //                            OrderLine.UpdateOrderLine(orderline);
    //                            if (this.listsearch.SelectedValue == "2")
    //                            {
    //                                OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Returned), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
    //                            }
    //                            else
    //                            {
    //                                OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Cancelled), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
    //                            }

    //                            //update rop
    //                            string updatemsg;
    //                            if (this.listsearch.SelectedValue != "2")
    //                                updatemsg = RepOffice.UpdateWMS_RopDetails_InActive(myDataset);

    //                            if (this.listsearch.SelectedValue == "1")
    //                            {
    //                                DataRow dr = dtGIReverse.NewRow();
    //                                dr["OrderLineID"] = orderline.OrderLineID;
    //                                dtGIReverse.Rows.Add(dr);
    //                                //(new SOMSWebService.Service()).wsProcessReverseGoodIssue(orderline.OrderHeaderID, orderline.OrderLineID, (long)Globals.LoggedinUserID());
    //                                //OrderLine.InsertSAP_ReverseGoodsIssue(long.Parse(orderline.OrderHeaderID.ToString()), long.Parse(orderline.OrderLineID.ToString()));
    //                            }
    //                            else if (this.listsearch.SelectedValue == "2")
    //                            {
    //                                DataRow dr = dtGIReturn.NewRow();
    //                                dr["OrderLineID"] = orderline.OrderLineID;
    //                                OrderHeader ordhdr = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(orderline.OrderHeaderID.ToString()));
    //                                dr["ReturnSalesOrderNo"] = ordhdr.OrderNo.ToString();
    //                                dr["SalesOrderMaterialNo"] = "";
    //                                ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline.SubProductSupplimentID));
    //                                dr["MaterialCode"] = Convert.ToInt64(prod.ProductID);
    //                                dr["Quantity"] = orderline.SubQuantity;
    //                                dr["StorageLoc"] = orderline.StorageLoc;
    //                                dr["SOMSShipmentNo"] = orderline.ShipNo.ToString();
    //                                dr["AWBNo"] = "";
    //                                dr["UnitOfMesurement"] = "";
    //                                dtGIReturn.Rows.Add(dr);

    //                                DataRow dr1 = dtSOReturn.NewRow();
    //                                dr1["ShipNo"] = orderline.ShipNo.ToString();
    //                                dtSOReturn.Rows.Add(dr1);
    //                                //(new SOMSWebService.Service()).wsProcessReturnStockFromCustomer(orderline.OrderHeaderID, orderline.OrderLineID, (long)Globals.LoggedinUserID());
    //                                //OrderLine.InsertSAP_GoodsIssue_Return("651", long.Parse(orderline.OrderHeaderByOrderHeaderID.OrderNo.ToString()), long.Parse(orderline.OrderHeaderID.ToString()), long.Parse(orderline.OrderLineID.ToString()), long.Parse(orderline.ProductSupplimentBySubProductSupplimentID.ProductID.ToString()), orderline.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText.ToString(), long.Parse(orderline.SubProductSupplimentID.ToString()), long.Parse(orderline.SubQuantity.ToString()), orderline.StorageLoc);
    //                            }
    //                            this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ToolTip = "Updated successfully";
    //                            this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ForeColor = System.Drawing.Color.Green;
    //                            this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].Visible = false;
    //                            ((CheckBox)this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].FindControl("Select")).Enabled = false;
    //                        }
    //                        else
    //                        {
    //                            //Not success --> Not update
    //                            this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ToolTip = "Error in Release Reserved. Please check data!";
    //                            this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ForeColor = System.Drawing.Color.Red;
    //                            this.lblmsg.Text = "Error occurred. ";
    //                            this.lblmsg.Visible = true;
    //                            return;
    //                        }
    //                    }
    //                    else
    //                    {
    //                        this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ToolTip = "Error in Release Reserved. Please check data!";
    //                        this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ForeColor = System.Drawing.Color.Red;
    //                        this.lblmsg.Text = "Error occurred. ";
    //                        this.lblmsg.Visible = true;
    //                        return;
    //                    }
    //                    #endregion
    //                }
    //            }

    //            dsGIReturn.Tables.Add(dtGIReturn);
    //            dsGIReverse.Tables.Add(dtGIReverse);
    //            dsSOReturn.Tables.Add(dtSOReturn);

    //            try
    //            {
    //                DataSet QNDS1 = new DataSet();
    //                DataSet QNDS2 = new DataSet();
    //                DataSet QNDS4 = new DataSet();
    //                DataSet QNDS3 = new DataSet();

    //                SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
    //                if (dsGIReturn.Tables[0].Rows.Count > 0)
    //                {
    //                    QNDS1 = wsSoms.wsProcessGIReturnFromCust(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIReturn, Convert.ToInt64(Globals.LoggedinUserID()));
    //                    base.errorlogofSOMS(QNDS1);
    //                }
    //                if (dsGIReverse.Tables[0].Rows.Count > 0)
    //                {
    //                    //comment by chris-au.yeung by requested
    //                    //QNDS2 = wsSoms.wsProcessGIReverse(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIReverse, Convert.ToInt64(Globals.LoggedinUserID()));
    //                    //base.errorlogofSOMS(QNDS2);
    //                }
    //                if (dsSOReturn.Tables[0].Rows.Count > 0)
    //                {
    //                    //QNDS3 = wsSoms.wsProcessShipmentReturn(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsSOReturn, Convert.ToInt64(Globals.LoggedinUserID()));
    //                    //base.errorlogofSOMS(QNDS3);
    //                }
    //                if (dsReShip.Tables.Count > 0 && dsReShip.Tables[0].Rows.Count > 0)
    //                {
    //                    if (Convert.ToInt32(ddlShipAction.SelectedValue) == 0)
    //                    {
    //                        QNDS4 = wsSoms.wsProcessReshipmentByOldShipNo(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsReShip, Convert.ToInt64(Globals.LoggedinUserID()));
    //                        base.errorlogofSOMS(QNDS4);
    //                    }
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //                PopupMsg(ex.Message);
    //                base.ExceptionError(ex);
    //            }
    //            this.lblmsg.Text = "Successful.";
    //            this.lblmsg.Visible = true;
    //            this.Progressdiv.Disabled = false;
    //            this.btnupdate.Enabled = true;
    //            return;

    //        }
    //        else
    //        {
    //            this.lblmsg.Text = "Error occurred. " + msg;
    //            this.lblmsg.Visible = true;
    //            TransManager.RoleBackTransaction();

    //        }

    //    }
    //    this.Progressdiv.Disabled = false;
    //    this.btnupdate.Enabled = true;
    //}

    private DataTable CreateDataTable()
    {
        DataTable MyTable = new DataTable();
        MyTable.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        MyTable.Columns.Add(new DataColumn("OISNo", typeof(string)));
        MyTable.Columns.Add(new DataColumn("OrderNum", typeof(string)));
        MyTable.Columns.Add(new DataColumn("Remark", typeof(string)));
        return MyTable;
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        Reset();
    }
    private void Reset()
    {
        this.txtIR.Text = "";
        this.txtOISNo.Text = "";
        this.lblmsg.Text = "";
        this.btnupdate.Enabled = false;
        this.dgresult.Visible = false;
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

    private QI.BLL.Inventory.WMSQNDBService _qndbproxy;
    private QI.BLL.Inventory.WMSQNDBService WMSQNDBServiceProxy
    {
        get
        {
            if (_qndbproxy == null)
            {
                _qndbproxy = new QI.BLL.Inventory.WMSQNDBService();
                _qndbproxy.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                _qndbproxy.SetPolicy("ClientPolicy");
            }
            return _qndbproxy;
        }
    }


    #region Button Events

    /// <summary>
    /// Submit Button Events
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        if (listsearch.SelectedValue == "3" && txtIR.Text.Trim().ToUpper() == "ADV00001")
        {
            this.lblmsg.Text = "IRID for NES SO not allowed to process reship.";
            this.lblmsg.Visible = true;
            this.Progressdiv.Disabled = false;
            this.btnSubmit.Enabled = true;
            return;
        }

        switch (listsearch.SelectedValue)
        {
            case "2":
                this.lblmsg.Text = "";
                SearchReturnShipment();
                break;
            default:
                this.btnupdate.Enabled = false;
                this.dgresult.Visible = false;
                this.lblmsg.Text = "";

                DataSet myds = new DataSet();

                if (this.txtIR.Text.ToString().Trim() == "" && this.txtOISNo.Text.ToString().Trim() == "")
                {
                    this.lblmsg.Text = "Please input IR ID or OIS No.";
                    this.lblmsg.Visible = true;
                    this.Progressdiv.Disabled = false;
                    this.btnSubmit.Enabled = true;
                    return;
                }
                WarehouseUser.ListWarehouseUser dtwarehouse = QI.BLL.WMS.WarehouseUser.GetWarehouseUsersUserID(Convert.ToInt32(User.Identity.Name));
                string userWH = "0";
                foreach (WarehouseUser dtWH in dtwarehouse)
                {
                    userWH = dtWH.WarehouseID.ToString();
                    if (Session["WarehouseID"].ToString().Equals(dtWH.WarehouseID.ToString()))
                        break;
                }

                WarehouseSuppliment dtSuppWH = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt32(userWH));
                int? userSuppWH = dtSuppWH.WarehouseID;

                //WMSWebService wmsweb = new WMSWebService();
                var whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt32(this.CurrentWarehouseID));
                myds = WMSWebService.WS_GetRepOfficeAmend(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(),
                    txtIR.Text.Trim(), txtOISNo.Text.Trim(), whsupp.WarehouseID.Value, Convert.ToInt16(this.listsearch.SelectedValue));
                //myds = wmsweb.WS_GetRepOfficeAmend(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(),
                //    txtIR.Text.Trim(), txtOISNo.Text.Trim(), whsupp.WarehouseID.Value, Convert.ToInt16(this.listsearch.SelectedValue));

                if (myds.Tables[0].Rows.Count > 0)
                {
                    this.dgresult.DataSource = myds;
                    this.dgresult.DataBind();
                    this.btnupdate.Enabled = true;
                    this.dgresult.Visible = true;
                }
                else
                {
                    this.lblmsg.Text = "No record found.";
                    this.lblmsg.Visible = true;
                }

                this.Progressdiv.Disabled = false;
                this.btnSubmit.Enabled = true;


                break;
        }
    }

    /// <summary>
    /// Process RepOffice Amend, only handle release and reship after update
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        if (listsearch.SelectedValue == "2")
        {
            ProcessReturnShipment();
            return;
        }


        if (this.listsearch.SelectedValue == "3" && ddlShipAction.SelectedIndex == 0)
        {
            PopupMsg("Please decise this shipment will process 'change product' or not.");
            return;
        }

        int i = 0;
        CheckBox cb;
        TextBox txtremark;
        Boolean check = false;

        this.lblmsg.Text = "";

        DataTable mydt = new DataTable();
        DataRow MyRow;
        mydt = CreateDataTable();
        DataTable dt = new DataTable();
        dt.Columns.Add("ShipNo");

        Hashtable ht = new Hashtable();

        DataSet dsGIReverse = new DataSet();
        DataTable dtGIReverse = new DataTable();
        dtGIReverse.Columns.Add("OrderLineID", typeof(Int64));

        DataSet dsGIReturn = new DataSet();
        DataTable dtGIReturn = new DataTable();
        dtGIReturn.Columns.Add("OrderLineID", typeof(Int64));
        dtGIReturn.Columns.Add("ReturnSalesOrderNo", typeof(string));
        dtGIReturn.Columns.Add("SalesOrderMaterialNo", typeof(string));
        dtGIReturn.Columns.Add("MaterialCode", typeof(Int64));
        dtGIReturn.Columns.Add("Quantity", typeof(decimal));
        dtGIReturn.Columns.Add("StorageLoc", typeof(string));
        dtGIReturn.Columns.Add("SOMSShipmentNo", typeof(string));
        dtGIReturn.Columns.Add("AWBNo", typeof(string));
        dtGIReturn.Columns.Add("UnitOfMesurement", typeof(string));


        DataSet dsReShip = new DataSet();
        DataTable dtReShip = new DataTable();
        dtReShip.Columns.Add("ShipNo", typeof(string));

        DataSet dsSOReturn = new DataSet();
        DataTable dtSOReturn = new DataTable();
        dtSOReturn.Columns.Add("ShipNo", typeof(string));

        for (i = 0; i <= this.dgresult.Items.Count - 1; i++)
        {
            cb = ((CheckBox)this.dgresult.Items[i].FindControl("Select"));
            txtremark = ((TextBox)this.dgresult.Items[i].FindControl("txtRemark"));
            if (cb.Checked == true)
            {
                OrderLine orderline = null;
                var shipno = Convert.ToDecimal(this.dgresult.Items[i].Cells[1].Text);

                switch (listsearch.SelectedValue)
                {
                    case "1":
                        orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Pending), this.CurrentWarehouseID);
                        break;
                    case "2":
                        orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);
                        break;
                    case "3":
                        orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Returned), this.CurrentWarehouseID);
                        break;
                    default:
                        lblmsg.Text = "Invaild search type is selected";
                        break;
                }
                //if (this.listsearch.SelectedValue == "1")
                //    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), null, this.CurrentWarehouseID);
                //else if (this.listsearch.SelectedValue == "2")
                //    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);
                //else if (this.listsearch.SelectedValue == "3")
                //    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Returned), this.CurrentWarehouseID);

                if (orderline != null)
                {
                    check = true;

                    MyRow = mydt.NewRow();

                    //CR000288
                    string remark = txtremark.Text;

                    if (this.listsearch.SelectedValue == "3")
                    {
                        if (ddlShipAction.SelectedValue == "0") //1-Yes, 0-No
                            remark = remark + "-Reship without Product Change";
                        else
                            remark = remark + "-Reship with Product Change";
                    }

                    MyRow["ShipNo"] = this.dgresult.Items[i].Cells[1].Text;
                    MyRow["OISNo"] = this.dgresult.Items[i].Cells[10].Text;
                    MyRow["OrderNum"] = this.dgresult.Items[i].Cells[2].Text;
                    MyRow["Remark"] = remark;
                    mydt.Rows.Add(MyRow);

                    DataRow dr = dt.NewRow();
                    dr[0] = this.dgresult.Items[i].Cells[1].Text.ToString();
                    ht.Add(this.dgresult.Items[i].Cells[1].Text.ToString(), i);

                    //temp solution for HWC
                    //if (!ht.Contains(this.dgresult.Items[i].Cells[1].Text.ToString()))
                    //{
                    //    ht.Add(this.dgresult.Items[i].Cells[1].Text.ToString(), i);
                    //}
                    dt.Rows.Add(dr);
                }
                else
                {
                    dgresult.Items[i].ToolTip = "Shipment not belongs to this warehouse.";
                    dgresult.Items[i].ForeColor = System.Drawing.Color.Red;
                }
            }
        }



        if (check == false)
        {
            this.lblmsg.Text = "Please choose at least one valid record.";
            this.lblmsg.Visible = true;
            this.Progressdiv.Disabled = false;
            this.btnupdate.Enabled = true;
            return;
        }
        else
        {
            DataSet myDataset = new DataSet();
            myDataset.Tables.Add(mydt);
            myDataset.Tables[0].TableName = "myDataset";

            string msg = "";
            //WMSWebService wmsweb = new WMSWebService();
            msg = WMSWebService.WS_RepOfficePickAmend_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(), myDataset, this.listsearch.SelectedValue.Trim());
            //msg = wmsweb.WS_RepOfficePickAmend_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(), myDataset, this.listsearch.SelectedValue.Trim());

            if (msg == "111")
            {
                Reset();

                if (this.listsearch.SelectedValue == "3")
                {
                    if (ddlShipAction.SelectedValue == "0") //1-Yes, 0-No
                    {
                        dsReShip.Tables.Add(dt);
                    }

                    ////CR000288-temp solution for HWC - enhancement fot the rep office capture reship with PCH
                    for (i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        OrderLine orderline;
                        orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(dt.Rows[i][0].ToString()), null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Returned), this.CurrentWarehouseID);
                        if (orderline != null)
                        {
                            orderline.Status = OrderlineStatus.Reship.ToString();
                            orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            orderline.UpdatedDate = Globals.GetDate();
                            orderline.IsChgProd = Convert.ToInt32(ddlShipAction.SelectedValue);

                            OrderLine.UpdateOrderLine(orderline);
                        }
                    }         
                }
                else
                {
                    Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                    ProductTransaction.ListProductTransaction transactionList = new ProductTransaction.ListProductTransaction();

                    for (i = 0; i <= mydt.Rows.Count - 1; i++)
                    {
                        #region Inventory Release Reserved and return
                        bool isAllSuccess = true;
                        OrderLine orderline;
                        if (this.listsearch.SelectedValue == "1")
                            orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(mydt.Rows[i][0].ToString()), null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Pending), this.CurrentWarehouseID);
                        else
                            orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(mydt.Rows[i][0].ToString()), null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);

                        inventoryList.Clear();
                        transactionList.Clear();
                        if (orderline != null)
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
                                                if (this.listsearch.SelectedValue == "1")
                                                {
                                                    if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                                    {
                                                        inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                        inventory.Quantity += Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                        inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                        inventoryList.Add(inventory);

                                                        // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                                        ProductTransaction ProdTranDeduct = new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Reserve), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                                        ProductTransaction ProdTranAdd = new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_UnReserved), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                                        ProdTranAdd.OrderLineID = orderline.OrderLineID;
                                                        ProdTranDeduct.OrderLineID = orderline.OrderLineID;

                                                        transactionList.Add(ProdTranDeduct);
                                                        transactionList.Add(ProdTranAdd);
                                                        // --------------------------------------- End Modify --------------------------------------- //

                                                        //transactionList.Add(new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Reserve), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
                                                        //transactionList.Add(new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_UnReserved), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                                                    }
                                                    else
                                                        isAllSuccess = false;
                                                }
                                                else if (this.listsearch.SelectedValue == "2")
                                                {
                                                    inventory.Quantity += Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                    inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                    inventoryList.Add(inventory);

                                                    // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                                    ProductTransaction ProdTran = new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Returned), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                                    ProdTran.OrderLineID = orderline.OrderLineID;
                                                    transactionList.Add(ProdTran);
                                                    // -------------------------------- End Modify -------------------------------- //

                                                    //transactionList.Add(new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Returned), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                                                }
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

                            if (isAllSuccess)
                            {
                                foreach (Inventory inv in inventoryList)
                                {
                                    //Inventory.UpdateInventory(inv);
                                    if (this.listsearch.SelectedValue == "1")
                                        Inventory.UpdateInventory(inv.LMID, (int)inv.UpdatedBy, -(int)inv.UpdatedBy, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                    else
                                        Inventory.UpdateInventory(inv.LMID, (int)inv.UpdatedBy, 0, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                }

                                foreach (ProductTransaction trans in transactionList)
                                {
                                    // Modified by Jay Chung(2011-3-30) for including OrderLineID in Product Transaction
                                    WMSServiceProxy.AddProductTransaction(trans, Convert.ToInt32(Globals.LoggedinUserID()));
                                    //ProductTransaction.InsertProductTransaction(trans.LMID, trans.Quantity, trans.TransactionDate,
                                    //    trans.FromLocation, trans.ToLocation, trans.TransTypeID, trans.OrderHeaderID, trans.WarehouseSupplimentID,
                                    //    trans.UpdatedBy, trans.UpdatedDate, null);
                                }

                                if (this.listsearch.SelectedValue == "2")
                                    orderline.Status = OrderlineStatus.Returned.ToString();
                                else
                                    orderline.Status = OrderlineStatus.Cancelled.ToString();
                                orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                orderline.UpdatedDate = Globals.GetDate();
                                orderline.IsChgProd = string.IsNullOrEmpty(ddlShipAction.SelectedValue) ? 0 : 1;
                                //orderline.LotNo = txtCustIC.Text;
                                //orderline.LMID = txtCustomer.Text;
                                //orderline.Remarks = attchname;

                                OrderLine.UpdateOrderLine(orderline);
                                if (this.listsearch.SelectedValue == "2")
                                {
                                    OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Returned), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                }
                                else
                                {
                                    OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Cancelled), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                }

                                //update rop
                                string updatemsg;
                                if (this.listsearch.SelectedValue != "2")   //1-Release, 2-Return, 3-Reship
                                    updatemsg = RepOffice.UpdateWMS_RopDetails_InActive(myDataset);

                                if (this.listsearch.SelectedValue == "1")
                                {
                                    DataRow dr = dtGIReverse.NewRow();
                                    dr["OrderLineID"] = orderline.OrderLineID;
                                    dtGIReverse.Rows.Add(dr);
                                    //(new SOMSWebService.Service()).wsProcessReverseGoodIssue(orderline.OrderHeaderID, orderline.OrderLineID, (long)Globals.LoggedinUserID());
                                    //OrderLine.InsertSAP_ReverseGoodsIssue(long.Parse(orderline.OrderHeaderID.ToString()), long.Parse(orderline.OrderLineID.ToString()));
                                }
                                else if (this.listsearch.SelectedValue == "2")
                                {
                                    DataRow dr = dtGIReturn.NewRow();
                                    dr["OrderLineID"] = orderline.OrderLineID;
                                    OrderHeader ordhdr = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(orderline.OrderHeaderID.ToString()));
                                    dr["ReturnSalesOrderNo"] = ordhdr.OrderNo.ToString();
                                    dr["SalesOrderMaterialNo"] = "";
                                    ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline.SubProductSupplimentID));
                                    dr["MaterialCode"] = Convert.ToInt64(prod.ProductID);
                                    dr["Quantity"] = orderline.SubQuantity;
                                    dr["StorageLoc"] = orderline.StorageLoc;
                                    dr["SOMSShipmentNo"] = orderline.ShipNo.ToString();
                                    dr["AWBNo"] = "";
                                    dr["UnitOfMesurement"] = "";
                                    dtGIReturn.Rows.Add(dr);

                                    DataRow dr1 = dtSOReturn.NewRow();
                                    dr1["ShipNo"] = orderline.ShipNo.ToString();
                                    dtSOReturn.Rows.Add(dr1);
                                    //(new SOMSWebService.Service()).wsProcessReturnStockFromCustomer(orderline.OrderHeaderID, orderline.OrderLineID, (long)Globals.LoggedinUserID());
                                    //OrderLine.InsertSAP_GoodsIssue_Return("651", long.Parse(orderline.OrderHeaderByOrderHeaderID.OrderNo.ToString()), long.Parse(orderline.OrderHeaderID.ToString()), long.Parse(orderline.OrderLineID.ToString()), long.Parse(orderline.ProductSupplimentBySubProductSupplimentID.ProductID.ToString()), orderline.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText.ToString(), long.Parse(orderline.SubProductSupplimentID.ToString()), long.Parse(orderline.SubQuantity.ToString()), orderline.StorageLoc);
                                }
                                this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ToolTip = "Updated successfully";
                                this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ForeColor = System.Drawing.Color.Green;
                                this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].Visible = false;
                                ((CheckBox)this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].FindControl("Select")).Enabled = false;
                            }
                            else
                            {
                                //Not success --> Not update
                                this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ToolTip = "Error in Release Reserved. Please check data!";
                                this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ForeColor = System.Drawing.Color.Red;
                                this.lblmsg.Text = "Error occurred. ";
                                this.lblmsg.Visible = true;
                                return;
                            }
                        }
                        else
                        {
                            this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ToolTip = "Error in Release Reserved. Please check data!";
                            this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ForeColor = System.Drawing.Color.Red;
                            this.lblmsg.Text = "Error occurred. ";
                            this.lblmsg.Visible = true;
                            return;
                        }
                        #endregion
                    }
                }

                dsGIReturn.Tables.Add(dtGIReturn);
                dsGIReverse.Tables.Add(dtGIReverse);
                dsSOReturn.Tables.Add(dtSOReturn);

                try
                {
                    DataSet QNDS1 = new DataSet();
                    DataSet QNDS2 = new DataSet();
                    DataSet QNDS4 = new DataSet();
                    DataSet QNDS3 = new DataSet();

                    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                    if (dsGIReturn.Tables[0].Rows.Count > 0)
                    {
                        QNDS1 = wsSoms.wsProcessGIReturnFromCust(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIReturn, Convert.ToInt64(Globals.LoggedinUserID()));
                        base.errorlogofSOMS(QNDS1);
                    }
                    if (dsGIReverse.Tables[0].Rows.Count > 0)
                    {
                        //comment by chris-au.yeung by requested
                        //QNDS2 = wsSoms.wsProcessGIReverse(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIReverse, Convert.ToInt64(Globals.LoggedinUserID()));
                        //base.errorlogofSOMS(QNDS2);
                    }
                    if (dsSOReturn.Tables[0].Rows.Count > 0)
                    {
                        //QNDS3 = wsSoms.wsProcessShipmentReturn(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsSOReturn, Convert.ToInt64(Globals.LoggedinUserID()));
                        //base.errorlogofSOMS(QNDS3);
                    }
                    if (dsReShip.Tables.Count > 0 && dsReShip.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToInt32(ddlShipAction.SelectedValue) == 0)
                        {
                            QNDS4 = wsSoms.wsProcessReshipmentByOldShipNo(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsReShip, Convert.ToInt64(Globals.LoggedinUserID()));
                            base.errorlogofSOMS(QNDS4);
                        }
                    }
                }
                catch (Exception ex)
                {
                    PopupMsg(ex.Message);
                    base.ExceptionError(ex);
                }
                this.lblmsg.Text = "Successful.";
                this.lblmsg.Visible = true;
                this.Progressdiv.Disabled = false;
                this.btnupdate.Enabled = true;
                return;

            }
            else
            {
                this.lblmsg.Text = "Error occurred. " + msg;
                this.lblmsg.Visible = true;
                TransManager.RoleBackTransaction();

            }

        }
        this.Progressdiv.Disabled = false;
        this.btnupdate.Enabled = true;
    }

    #endregion

    private void SearchReturnShipment()
    {
        if (string.IsNullOrEmpty(ddlWarehouse.SelectedValue))
        {
            PopupMsg("Please select from storage location!");
            return;
        }

        var whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(ddlWarehouse.SelectedValue));
        var dsResult = WMSQNDBServiceProxy.wsGetRepOfficeReturnShipment(Globals.LoggedinUserID().Value, txtIR.Text.Trim(), txtOISNo.Text.Trim(), whsupp.WarehouseID.Value, 2);

        dgresult.DataSource = dsResult;
        dgresult.DataBind();

        dgresult.Visible = true;
        btnupdate.Enabled = true;
    }

    private void ProcessReturnShipment()
    {
        var returnShipments = new List<ReturnShipment>();

        foreach (DataGridItem item in dgresult.Items)
        {
            var chkSelect = item.FindControl("Select") as CheckBox;
            var remark = item.FindControl("txtRemark") as TextBox;

            if (chkSelect == null || !chkSelect.Checked)
                continue;

            var shipno = Convert.ToDecimal(item.Cells[1].Text);
            var returnShipment = new ReturnShipment();
            returnShipment.ShipNo = shipno;
            returnShipment.WarehouseSupplimentID = CurrentWarehouseID;
            returnShipment.Remarks = remark.Text;
            returnShipments.Add(returnShipment);
        }

        var result = WMSQNDBServiceProxy.wsProcessRepOfficeReturnShipment(Globals.LoggedinUserID().Value, returnShipments.ToArray());

        if (string.IsNullOrEmpty(result))
        {
            lblmsg.Text = "Successful.";
            lblmsg.Visible = true;
            Progressdiv.Disabled = false;
            btnupdate.Enabled = true;
            SearchReturnShipment();
        }
        else
        {
            lblmsg.Text = "Error occurred. " + result;
            lblmsg.Visible = true;
        }
    }

    private void RemoveInvalidPlanSloc(DropDownList ddlDropDown, WarehouseSuppliment.ListWarehouseSuppliment FullWarehouseList)
    {
        int warehouseSelected = Convert.ToInt32(this.CurrentWarehouseID);//Convert.ToInt32(ddlWarehouses.SelectedValue);

        var wmsService = new QI.BLL.WMS.WMSService();
        wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        wmsService.SetPolicy("ClientPolicy");
        wmsService.Timeout = 5 * 60 * 1000;
        DataSet validTransferSlocDS = wmsService.GetValidTransferPlan(warehouseSelected, Convert.ToInt32(Globals.LoggedinUserID()));


        string wSupplimentID = "";
        Hashtable hashValidWarehouse = new Hashtable();

        foreach (DataTable table in validTransferSlocDS.Tables)
        {
            foreach (DataRow dr in table.Rows)
            {
                wSupplimentID = "";
                wSupplimentID = dr["WarehouseSupplID"].ToString();

                if (!hashValidWarehouse.ContainsValue(wSupplimentID))
                {
                    hashValidWarehouse.Add(wSupplimentID, wSupplimentID);
                }
            }
        }

        ListItem warehouseToRemovePlan;

        for (int j = 0; j < FullWarehouseList.Count; j++)
        {
            string dropdownSuppliID = FullWarehouseList[j].WarehouseSupplID.ToString();
            if (!hashValidWarehouse.ContainsValue(dropdownSuppliID))
            {
                warehouseToRemovePlan = new ListItem();
                warehouseToRemovePlan = ddlDropDown.Items.FindByValue(dropdownSuppliID);

                ddlDropDown.Items.Remove(warehouseToRemovePlan);
            }
        }
    }

}
