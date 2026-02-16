using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using QI.UI.Admin;
using QI;
using QI.BLL.WMS;
using System.Collections.Generic;
using OrderType = QI.OrderType;
using OrderStatus = QI.OrderStatus;
using TransactionType = QI.TransactionType;
using System.Text;
using Excel;
using QI.WS;
using Microsoft.Web.Services3.Security.Tokens;

public partial class Outgoing_ConfirmShipmentN2 : AdminBasePage
{
    #region Private Members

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
                _qndbproxy.wsGetProductSupplimentListCompleted += new QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventHandler(_qndbproxy_wsGetProductSupplimentListCompleted);
            }
            return _qndbproxy;
        }
    }

    #endregion

    protected void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
    {
        var item = e.Result;
        ddlProduct.DataSource = item.OrderBy(t => t.ProdCodeName);
        ddlProduct.DataBind();
        ddlProduct.Items.Insert(0, new ListItem("Select Product(By Name or Code)", "0"));

        ddlSProduct.DataSource = item.OrderBy(t => t.ProdCodeName);
        ddlSProduct.DataBind();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);

        //Server.ScriptTimeout = 1000;
        btnConfirm.Visible = this.IsInRole(Modules.Confirm_Shipment, AccessLevel.WriteAccess);
        if (Page.IsPostBack)
            return;

        WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value, 1);
    }

    protected void btnRefreshProd_Click(object sender, EventArgs e)
    {
        string selectprodid = "";
        //DataSet products = base.GetSelectProduct(((DataSet)Session["dt"]), ddlProductCode, ref selectprodid);

        //ddlProductSupplimentProductSupplimentIDList.DataSource = products;
        //ddlProductSupplimentProductSupplimentIDList.DataBind();
        //ddlProductSupplimentProductSupplimentIDList.SelectedValue = selectprodid;

        //ddlProductCode.DataSource = products;
        //ddlProductCode.DataBind();
        //ddlProductCode.SelectedValue = selectprodid;
        //ddlProductName1.DataSource = products;
        //ddlProductName1.DataBind();
        //ddlProductName1.SelectedValue = selectprodid;
        //ddlProductCode1.DataSource = products;
        //ddlProductCode1.DataBind();
        //ddlProductCode1.SelectedValue = selectprodid;
    }
    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     12-May-2011   Kerry               Outgoing\Confirm Shipment
    //     13-June-2011  James               Align show all with search
    private void showAll()
    {
        //gvwOrderHeader.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, true);
        //gvwOrderHeader.DataBind();

        //var orderlines = new OrderLine.ListOrderLine();
        //orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
        //orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
        //orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
        //orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
        //orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
        //orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));

        SearchParameters parameter = new SearchParameters();
        var OrderTypes = new List<int>();
        var SubOrderTypes = new List<int>();

        OrderTypes.Add(Convert.ToInt32(OrderType.SO));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y105));
        OrderTypes.Add(Convert.ToInt32(OrderType.NES));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y104));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y1F1));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y1F2));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y1R4));

        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.SO));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y105));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.NES));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y104));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1F1));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1F2));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1R4));

        parameter.productID = null;
        parameter.validCountryCode = "";
        parameter.yearFrom = 0;
        parameter.yearTo = 0;
        parameter.weekFrom = 0;
        parameter.weekTo = 0;
        parameter.shipNo = 0;
        parameter.IRID = "";
        parameter.currentWarehouseID = this.CurrentWarehouseID;
        parameter.courier = null;
        parameter.onlyPickShipment = true;//13-June-2011  James

        var list = WMSServiceProxy.GetDataFromWebServiceConfirm(lastSearch, false, parameter, (Byte)OrderStatus.Ready_to_ship, OrderlineStatus.Packed, OrderTypes.ToArray(), SubOrderTypes.ToArray());

        Session["Confirm_Shipment_List"] = list;//James 2011-05-23 Paging
        gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["ConfirmShipmentSize"].ToString());//James 2011-05-23 Paging
        gvwOrderHeader.DataSource = list;
        gvwOrderHeader.DataBind();

        lblTotalShipments.Text = "Total shipments: " + list.Count().ToString();
    }
    //     End Revisions -------------------------------------------------------------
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
    //     12-May-2011   Kerry               Outgoing\Confirm Shipment
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        bool isProcessed = false;
        bool IsDataValid = true;

        try
        {
            if (gvwOrderHeader.Rows.Count == 0)
            {
                PopupMsg("No Orders available.");
                return;
            }

            string ErrorMsg = "";

            List<OutgoingConfirmShipmentGridviewRowInfo> RowInfoList = new List<OutgoingConfirmShipmentGridviewRowInfo>();
            OutgoingConfirmParamater paramater = new OutgoingConfirmParamater();

            foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("chkCheck");
                Label lblAWB = (Label)gvrow.FindControl("lblAWB");
                TextBox txtProdLMID = (TextBox)gvrow.FindControl("txtProdLMID");

                if (!chk.Checked || !chk.Enabled)
                    continue;

                if (!isProcessed)
                    isProcessed = true;

                //OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));

                //#region Orderheader data checking
                //if (Convert.ToInt32(orderheader.SubOrderType) == Convert.ToInt32(SubOrderType.StockTransferOut))
                //    continue;
                //if ((byte)orderheader.Status == (int)OrderStatus.Delivered)
                //{
                //    ErrorMsg = "Shipment already delived.";
                //    gvrow.ForeColor = System.Drawing.Color.Red;
                //    gvrow.ToolTip = "Airway Bill No:" + orderheader.ForwardOrderRef + ": not Confirmed." + ErrorMsg;
                //    PopupMsg(gvrow.ToolTip);
                //    return;
                //}
                //#endregion

                OutgoingConfirmShipmentGridviewRowInfo gRowInfo = new OutgoingConfirmShipmentGridviewRowInfo();
                gRowInfo.AWB = lblAWB.Text.Trim();
                gRowInfo.OrderHeaderID = Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value);
                gRowInfo.RowIndex = gvrow.RowIndex;
                RowInfoList.Add(gRowInfo);
            }

            if (!isProcessed)
            {
                PopupMsg("Please select orders to Confirm.");
                return;
            }

            else if (!IsDataValid)
            {
                PopupMsg("Please Enter Air Way Bill No.");
                return;
            }

            paramater.ConfirmRowInfo = RowInfoList.ToArray();
            paramater.UserID = Convert.ToInt32(User.Identity.Name);
            paramater.UserName = Globals.LoggedinUserName();
            paramater.warehouseID = this.CurrentWarehouseID;
            paramater.TransactionType = Convert.ToInt32(TransactionType.Stock_out);

            ErrorMsg = WMSServiceProxy.OutgoingShipmentConfirmClick(ref paramater);

            if (ErrorMsg == "" && ErrorMsg.Length == 0)
            {
                gvwOrderHeader.DataSource = null;
                gvwOrderHeader.DataBind();
                lblTotalShipments.Text = string.Empty;
                PopupMsg("Shipment confirmation successfully completed.");
            }
            else
            {
                GridViewRow gvrow = gvwOrderHeader.Rows[paramater.errorRowIndex];
                gvrow.ForeColor = System.Drawing.Color.Red;
                gvrow.ToolTip = ErrorMsg;
                PopupMsg(ErrorMsg);
                return;
            }
            HideAndSeek();
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
            PopupMsg("Error! " + ex.Message);
        }
    }
    //     End Revisions -------------------------------------------------------------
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
            if (lastSearch == "SearchByWMSSO")
                e.Row.Cells[12].Text = "To Warehouse";//James 2011-05-12 change index from 11 to 12
            else
                e.Row.Cells[12].Text = "IRID";//James 2011-05-12 change index from 11 to 12
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            var row = (ConfirmModel)e.Row.DataItem;//Kerry 2011-05-16 redifine row type to ConfirmModel
            var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
            if (ckbCusKit != null)
            {
                ckbCusKit.Checked = (row.IsCusKit != 0);//Kerry 2011-05-16 change object reference to row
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

    //private void GetDataFromWebservice(bool isBulkSearch)
    //{

    //    ViewState["LastSearchBy"] = lastSearch;

    //    bool call2Ws = true;

    //    if (lastSearch.Equals("SearchByWMSSO"))
    //        call2Ws = false;

    //    if (lastSearch.Equals("SearchByReship"))
    //        call2Ws = false;

    //    if (call2Ws)
    //    {

    //        #region Normal search

    //        int YearFrom = 0;
    //        if (txtYearFrom.Text != "")
    //            YearFrom = Convert.ToInt32(txtYearFrom.Text);

    //        int YearTo = 0;
    //        if (txtYearTo.Text != "")
    //            YearTo = Convert.ToInt32(txtYearTo.Text);
    //        int WeekFrom = 0;
    //        if (txtWeekFrom.Text != "")
    //            WeekFrom = Convert.ToInt32(txtWeekFrom.Text);
    //        int weekTo = 0;
    //        if (txtToWeek.Text != "")
    //            weekTo = Convert.ToInt32(txtToWeek.Text);

    //        decimal shipno = 0;
    //        if (txtShipNo.Text != "")
    //        {
    //            shipno = Convert.ToDecimal(txtShipNo.Text);
    //        }

    //        #endregion

    //        #region Bulk Search

    //        int SearchType = 1;
    //        StringBuilder Searchlist = new StringBuilder();

    //        if (isSearchByShip)
    //        {
    //            SearchType = 1;
    //            foreach (ListItem lt in lstSearchValues.Items)
    //            {
    //                Searchlist.Append(lt.Value + ",");
    //            }
    //        }
    //        else
    //        {
    //            SearchType = 2;
    //            foreach (ListItem lt in lstProducts.Items)
    //            {
    //                Searchlist.Append(lt.Value + ",");
    //            }
    //        }

    //        if (isBulkSearch)
    //        {
    //            if (Searchlist.Length <= 0)
    //            {
    //                if (SearchType == 1)
    //                    lblMsg.Text = "Please add list of ShipNos to search list before you search.";
    //                else
    //                    lblMsg.Text = "Please add list of Products  to search list  before you search.";

    //                return;
    //            }
    //        }

    //        #endregion

    //        // Get Data from WMS
    //        SubOrderType subOrderType = SubOrderType.SO;
    //        if (ddlPOType.SelectedValue == "1")
    //            subOrderType = SubOrderType.SO;
    //        else if (ddlPOType.SelectedValue == "2")
    //            subOrderType = SubOrderType.ReShipment;
    //        else if (ddlPOType.SelectedValue == "3")
    //            subOrderType = SubOrderType.StockTransferOut;

    //        OrderLine.ListOrderLine result = new OrderLine.ListOrderLine();

    //        if (isBulkSearch)
    //        {
    //            result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
    //            result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
    //            result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
    //            result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
    //            result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
    //            result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, true));
    //            gvwOrderHeader.DataSource = result;
    //            gvwOrderHeader.DataBind();
    //        }
    //        else
    //        {
    //            Int64? ProductID = null;

    //            if (GetProductCodeSelectedValue() != "")
    //                ProductID = Convert.ToInt64(GetProductCodeSelectedValue());

    //            //if (ddlProductCode.SelectedValue != "")
    //            //    ProductID = Convert.ToInt64(ddlProductCode.SelectedValue);

    //            DateTime? orderdate = null;
    //            int? userid = null;

    //            //if (ddlUserUserIDList.SelectedValue != "")
    //            //    userid = Convert.ToInt32(ddlUserUserIDList.SelectedValue);

    //            if (txtOrderDate.Text != "")
    //                orderdate = Convert.ToDateTime(txtOrderDate.Text);

    //            result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
    //            result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
    //            result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
    //            result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
    //            result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
    //            result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, true, userid, orderdate));
    //            gvwOrderHeader.DataSource = result;
    //            gvwOrderHeader.DataBind();
    //        }
    //    }
    //    else
    //    {
    //        Int64? ProductID = null;
    //        if (lastSearch != "SearchByReship")
    //            gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue);
    //        else
    //            gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue);

    //        gvwOrderHeader.DataBind();
    //    }
    //    lblTotalShipments.Text = "Total shipments: " + gvwOrderHeader.Rows.Count.ToString();
    //}

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     12-May-2011   Kerry               Outgoing\Confirm Shipment
    private void GetDataFromWebservice(bool isBulkSearch)
    {
        var parameter = new SearchParameters();
        var OrderTypes = new List<int>();
        var SubOrderTypes = new List<int>();
        var subOrderType = new SubOrderType();
        var searchList = new System.Text.StringBuilder();
        ViewState["LastSearchBy"] = lastSearch;

        if (lastSearch.Equals("SearchByWMSSO") || lastSearch.Equals("SearchByReship"))
        {
            parameter.productID = null;
        }
        else if (isBulkSearch)//Contruct Bulk SearchList
        {
            if (isSearchByShip)
            {
                parameter.searchType = 1;
                foreach (ListItem lt in lstSearchValues.Items)
                {
                    searchList.Append(lt.Value + ",");
                }
            }
            else
            {
                parameter.searchType = 2;
                foreach (ListItem lt in lstProducts.Items)
                {
                    searchList.Append(lt.Value + ",");
                }
            }
            if (searchList.Length <= 0)
            {
                if (parameter.searchType == 1)
                    lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                else
                    lblMsg.Text = "Please add list of Products  to search list  before you search.";

                return;
            }
            parameter.searchList = searchList.ToString();
        }
        else//Not bulk Search list
        {
            parameter.yearFrom = 0;
            if (txtYearFrom.Text != "")
                parameter.yearFrom = Convert.ToInt32(txtYearFrom.Text);
            parameter.yearTo = 0;
            if (txtYearTo.Text != "")
                parameter.yearTo = Convert.ToInt32(txtYearTo.Text);
            parameter.weekFrom = 0;
            if (txtWeekFrom.Text != "")
                parameter.weekFrom = Convert.ToInt32(txtWeekFrom.Text);
            parameter.weekTo = 0;
            if (txtToWeek.Text != "")
                parameter.weekTo = Convert.ToInt32(txtToWeek.Text);
            parameter.shipNo = 0;
            if (txtShipNo.Text != "")
                parameter.shipNo = Convert.ToDecimal(txtShipNo.Text);

            if (ddlProduct.SelectedValue != string.Empty)
            {
                var prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlProduct.SelectedValue));
                parameter.productID = prod.ProductSupplimentID;
            }
            //if (GetProductCodeSelectedValue() != "")
            //{
            //    var prod = ProductSuppliment.GetProductSupplimentByCode(GetProductCodeSelectedValue());
            //    parameter.productID = prod.ProductSupplimentID;
            //}

            //if (ddlUserUserIDList.SelectedValue != "")
            //parameter.userId = Convert.ToInt32(ddlUserUserIDList.SelectedValue);
            parameter.orderDate = null;
            if (txtOrderDate.Text != "")
                parameter.orderDate = Convert.ToDateTime(txtOrderDate.Text);

            parameter.IRID = txtIRID.Text;
            //parameter.courier = ddlCourier2.SelectedValue;
            parameter.batchNo = txtBatchNo.Text;
            parameter.lotNo = txtLotNo.Text;
            parameter.validCountryCode = ddlValidCountryCountryCodeList.SelectedValue;
        }
        subOrderType = SubOrderType.SO;
        if (ddlPOType.SelectedValue == "1")
            subOrderType = SubOrderType.SO;
        else if (ddlPOType.SelectedValue == "2")
            subOrderType = SubOrderType.ReShipment;
        else if (ddlPOType.SelectedValue == "3")
            subOrderType = SubOrderType.StockTransferOut;
        parameter.currentWarehouseID = this.CurrentWarehouseID;

        parameter.courier = null;
        parameter.onlyPickShipment = true;
        parameter.userId = null;

        //Search Ordertypes and subordertypes
        OrderTypes.Add(Convert.ToInt32(OrderType.SO));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y105));
        OrderTypes.Add(Convert.ToInt32(OrderType.NES));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y104));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y1F1));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y1F2));
        OrderTypes.Add(Convert.ToInt32(OrderType.Y1R4));

        SubOrderTypes.Add(Convert.ToInt32(subOrderType));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y105));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.NES));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y104));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1F1));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1F2));
        SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1R4));

        //Search records where OrderHeader status = "Packed" and those OrderLine status = "Packed"
        //QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];

        var orderheader = WMSServiceProxy.GetDataFromWebServiceConfirm(lastSearch, isBulkSearch, parameter, (Byte)OrderStatus.Ready_to_ship, OrderlineStatus.Packed, OrderTypes.ToArray(), SubOrderTypes.ToArray());
        Session["Confirm_Shipment_List"] = orderheader;//James 2011-05-23 Paging
        gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["ConfirmShipmentSize"].ToString());//James 2011-05-23 Paging
        gvwOrderHeader.DataSource = orderheader;//James 2011-05-23 Paging
        gvwOrderHeader.DataBind();

        //Couriers = Courier.GetCouriers();
        //panelButton.Visible = gvwOrderLine.Rows.Count != 0;

        lblTotalShipments.Text = "Total shipments: " + orderheader.Count().ToString();//James 2011-05-23 Paging

    }
    //     End Revisions -------------------------------------------------------------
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
            if (!string.IsNullOrEmpty(ddlSProduct.SelectedValue))
            {
                var productSuppliment = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlSProduct.SelectedValue));

                //var productSupplimentID = Convert.ToInt64(GetProductCode1SelectedValue());
                //var productSuppliment = ProductSuppliment.GetProductSupplimentByID(productSupplimentID);

                if (lstProducts.Items.FindByText(productSuppliment.DefaultLookUpText.ToString()) == null)
                    lstProducts.Items.Add(new ListItem(productSuppliment.DefaultLookUpText.ToString(), productSuppliment.ProductSupplimentID.ToString()));
            }

            if (lstProducts.Items.Count > 0)
            {
                lstProducts.Visible = true;
                btnRemoveSearchByProd.Visible = true;
                btnSearchByProd.Visible = true;
            }

            //if (!string.IsNullOrEmpty(GetProductCode1SelectedValue()))
            //{
            //    var productSuppliment = ProductSuppliment.GetProductSupplimentByCode(GetProductCode1SelectedValue());

            //    //var productSupplimentID = Convert.ToInt64(GetProductCode1SelectedValue());
            //    //var productSuppliment = ProductSuppliment.GetProductSupplimentByID(productSupplimentID);

            //    if (lstProducts.Items.FindByText(productSuppliment.DefaultLookUpText.ToString()) == null)
            //        lstProducts.Items.Add(new ListItem(productSuppliment.DefaultLookUpText.ToString(), productSuppliment.ProductSupplimentID.ToString()));
            //}

            //if (lstProducts.Items.Count > 0)
            //{
            //    lstProducts.Visible = true;
            //    btnRemoveSearchByProd.Visible = true;
            //    btnSearchByProd.Visible = true;
            //}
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
            //showAll();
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
            GridViewExportUtil.Export("ShipmentList", gvwOrderHeader);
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

    #region Unpack shipments

    protected void btnUnpack_Click(object sender, EventArgs e)
    {
        bool is1Checked = false;
        string ErrMsg = "";
        bool breakall = false;

        if (gvwOrderHeader.Rows.Count > 0)
        {
            //WMSWebService ws = new WMSWebService();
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

    [Obsolete("", true)]
    private string GetProductCodeSelectedValue()
    {
        //string item = Request[ddlProductCode.UniqueID];
        //return item == null ? "0" : item;
        //return string.Empty;

        return string.Empty;
        //return txtProduct.Text.Length >= 10 ? txtProduct.Text.Substring(0, 10) : string.Empty;
    }

    [Obsolete("", true)]
    private string GetProductCode1SelectedValue()
    {
        //string item = Request[ddlProductCode1.UniqueID];
        //return item == null ? "0" : item;            

        return string.Empty;
        //return txtSProduct.Text.Length >= 10 ? txtSProduct.Text.Substring(0, 10) : string.Empty;
    }

    [Obsolete("", true)]
    private string GetddlProductName1SelectedValue()
    {
        //string item = Request[ddlProductName1.UniqueID];
        //return item == null ? "0" : item;
        return string.Empty;
    }

    [Obsolete("", true)]
    private string GetProductSupplimentProductSupplimentIDListSelectedValue()
    {
        //string item = Request[ddlProductSupplimentProductSupplimentIDList.UniqueID];
        //return item == null ? "0" : item;
        return string.Empty;
    }

    private string GetCountryCountryCodeListSelectedValue()
    {
        string item = Request[ddlValidCountryCountryCodeList.UniqueID];
        return item == null ? "0" : item;
    }

    #endregion
    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     23-May-2011   James               Add Paging for gridview
    protected void gvwOrderHeader_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        if (Session["Confirm_Shipment_List"] == null)
            return;

        var invlist = Session["Confirm_Shipment_List"] as ConfirmModel[];
        if (invlist == null)
            return;

        gvwOrderHeader.PageIndex = e.NewPageIndex;
        gvwOrderHeader.DataSource = invlist;
        gvwOrderHeader.DataBind();
    }
}
