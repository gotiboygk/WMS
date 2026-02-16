using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using QI.WS;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class RepOfficeAmend : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //this.btnupdate.Attributes.Add("OnClick", "return confirm ('Do you really want to update shipment ?');");
            }
            base.Page_Load(sender, e);
        }

        #region Dropdown list

        protected void listsearch_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            lblShipAction.Visible = (listsearch.SelectedValue == "3");
            ddlShipAction.Visible = (listsearch.SelectedValue == "3");

            if (ddlShipAction.Visible)
            {
                ddlShipAction.Items.Clear();
                ddlShipAction.Items.Add(new ListItem("--- Please select ---"));
                ddlShipAction.Items.Add(new ListItem("Yes", "1"));
                ddlShipAction.Items.Add(new ListItem("No", "0"));
            }
        }

        #endregion

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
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
            myds = WMSWebService.WS_GetRepOfficeAmend(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(), txtIR.Text.Trim(), txtOISNo.Text.Trim(), (int)userSuppWH, Convert.ToInt16(this.listsearch.SelectedValue));
            //myds = wmsweb.WS_GetRepOfficeAmend(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(), txtIR.Text.Trim(), txtOISNo.Text.Trim(), (int)userSuppWH, Convert.ToInt16(this.listsearch.SelectedValue));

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

        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ddlShipAction.SelectedIndex == 0)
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
                        MyRow["ShipNo"] = this.dgresult.Items[i].Cells[1].Text;
                        MyRow["OISNo"] = this.dgresult.Items[i].Cells[10].Text;
                        MyRow["OrderNum"] = this.dgresult.Items[i].Cells[2].Text;
                        MyRow["Remark"] = txtremark.Text;
                        mydt.Rows.Add(MyRow);

                        DataRow dr = dt.NewRow();
                        dr[0] = this.dgresult.Items[i].Cells[1].Text.ToString();
                        ht.Add(this.dgresult.Items[i].Cells[1].Text.ToString(), i);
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
                        dsReShip.Tables.Add(dt);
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
                                                            transactionList.Add(new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Reserve), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
                                                            transactionList.Add(new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_UnReserved), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                                                        }
                                                        else
                                                            isAllSuccess = false;
                                                    }
                                                    else if (this.listsearch.SelectedValue == "2")
                                                    {
                                                        inventory.Quantity += Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                        inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                        inventoryList.Add(inventory);
                                                        transactionList.Add(new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_Returned), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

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
                                        ProductTransaction.InsertProductTransaction(trans.LMID, trans.Quantity, trans.TransactionDate,
                                            trans.FromLocation, trans.ToLocation, trans.TransTypeID, trans.OrderHeaderID, trans.WarehouseSupplimentID,
                                            trans.UpdatedBy, trans.UpdatedDate, null);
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
                                    if (this.listsearch.SelectedValue != "2")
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
                                    TransManager.CommitTransaction();
                                }
                                else
                                {
                                    //Not success --> Not update
                                    this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ToolTip = "Error in Release Reserved. Please check data!";
                                    this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ForeColor = System.Drawing.Color.Red;
                                    this.lblmsg.Text = "Error occurred. ";
                                    this.lblmsg.Visible = true;
                                    TransManager.RoleBackTransaction();
                                    return;
                                }
                            }
                            else
                            {
                                this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ToolTip = "Error in Release Reserved. Please check data!";
                                this.dgresult.Items[Convert.ToInt32(ht[mydt.Rows[i][0].ToString()])].ForeColor = System.Drawing.Color.Red;
                                this.lblmsg.Text = "Error occurred. ";
                                this.lblmsg.Visible = true;
                                TransManager.RoleBackTransaction();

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
    }
}
