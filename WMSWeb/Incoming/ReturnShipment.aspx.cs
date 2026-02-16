using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using QI.BLL.Inventory;
using QI.BLL.WMS;
using QI.UI.Admin;
using System.Collections;

public partial class Incoming_ReturnShipment : AdminBasePageN
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;

        aceProduct.ServiceMethod = "wsGetProdList";
        //aceProduct.ServicePath = System.Configuration.ConfigurationManager.AppSettings["WMSQNDBWebService"];

        ddlStorageType.DataSource = StorageType.GetStorageTypes();
        ddlStorageType.DataBind();
        ddlStorageType.Items.Insert(0, new ListItem("----- Select Storage Type -----", ""));

        ddlStockType.DataSource = StockType.GetStockTypes();
        ddlStockType.DataBind();
        ddlStockType.Items.Insert(0, new ListItem("----- Select Stock Type -----", ""));

        udpPanel.Visible = false;
        btnConfirm.Visible = false;

        ddlLocation.Visible = false;
        ddlSubStockType.Visible = false;

        //Added - 05192015 for CR000291 - Enhancement on return shipment module with plan verification

        ddlWarehouses.DataSource = null;
        ddlWarehouses.DataBind();

        var activeWarehouseSupplimentList = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSuppliments();

        ddlWarehouses.DataSource = activeWarehouseSupplimentList;
        ddlWarehouses.DataBind();

        RemoveInvalidPlanSloc(ddlWarehouses, activeWarehouseSupplimentList);
    }

    protected void ddlStorageType_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlLocation.Visible = true;
        ddlLocation.Items.Clear();

        var storagetypeid = Convert.ToInt32(ddlStorageType.SelectedValue);
        var items = Location.GetLocationsStorageTypeID(storagetypeid, WarehouseSuppID);
        ddlLocation.DataSource = items;
        ddlLocation.DataBind();


        if (items.Count == 0)
        {
            ddlLocation.Items.Add(new ListItem("---- Not Available ----", ""));
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetReturnShipment();
    }

    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        Page.Validate("Confirm");
        if (!Page.IsValid)
            return;

        var returnShipments = new List<ReturnShipment>();
        var dsShipment = Session["Result"] as DataSet;

        if (string.IsNullOrEmpty(ddlLocation.SelectedValue))
        {
            PopupMsg("Pleases select a valid storage location! ");
            ddlLocation.Focus();
            return;
        }

        if (string.IsNullOrEmpty(ddlStockType.SelectedValue))
        {
            PopupMsg("Pleases select a valid stock type! ");
            ddlStockType.Focus();
            return;
        }

        foreach (DataRow drwShipment in dsShipment.Tables[0].Rows)
        {
            var irid = drwShipment.Field<string>("IRID");
            var qndbOrderNo = drwShipment.Field<string>("OrderNo");
            var prodcode = drwShipment.Field<string>("ProdCode");
            var quantity = drwShipment.Field<int>("Quantity");
            var shipno = drwShipment.Field<decimal>("ShipNo");

            var prodsupp = ProductSuppliment.GetProductSupplimentByCode(prodcode);

            var returnShipment = new ReturnShipment();
            returnShipment.AWB = txtAWB.Text;
            returnShipment.BatchNo = txtBatchNo.Text;
            returnShipment.CustomDescription = irid;
            returnShipment.ExpiryDate = string.IsNullOrEmpty(txtExpiryDate.Text) ? (DateTime?)null : Convert.ToDateTime(txtExpiryDate.Text);
            returnShipment.LotNo = txtBatchNo.Text;
            returnShipment.ProductSupplimentID = prodsupp.ProductSupplimentID;
            returnShipment.QNDBOrderNo = qndbOrderNo;
            returnShipment.Quantity = quantity;
            returnShipment.Remarks = txtDocumentReference.Text;
            returnShipment.ShipNo = shipno;
            returnShipment.StockType = string.IsNullOrEmpty(ddlStockType.SelectedValue) ? 0 : Convert.ToInt32(ddlStockType.SelectedValue);
            returnShipment.LocationID = string.IsNullOrEmpty(ddlLocation.SelectedValue) ? 0 : Convert.ToInt32(ddlLocation.SelectedValue);
            returnShipment.StorageType = txtBatchNo.Text;
            if (!string.IsNullOrEmpty(ddlSubStockType.SelectedValue))
                returnShipment.SubStockType = Convert.ToInt32(ddlSubStockType.SelectedValue);
            returnShipment.WarehouseSupplimentID = WarehouseSuppID;
            returnShipments.Add(returnShipment);
        }

        var result = WMSQNDBServiceProxy.wsProcessReturnShipment(Globals.LoggedinUserID().Value, returnShipments.ToArray());

        if (string.IsNullOrEmpty(result))
        {
            gvwShipment.DataSource = null;
            gvwShipment.DataBind();
            udpPanel.Visible = false;
            btnConfirm.Visible = false;

            Session.Remove("Result");
            PopupMsg("Shipment updated successfully.");
        }
        else
        {
            PopupMsg(result);
        }
    }

    #region Business Events Handler

    private void GetReturnShipment()
    {
        if (!IsNumeric(txtShipNo.Text))
        {
            PopupMsg("Shipno must be numeric!");
            return;
        }

        int whid;
        WarehouseSuppliment whsupp;

        if (string.IsNullOrEmpty(ddlWarehouses.SelectedValue))
        {
            whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(WarehouseSuppID);
        }
        else
        {
            whid = Convert.ToInt32(ddlWarehouses.SelectedValue);
            whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(whid);
        }

        var pcode = GetProductCodeSelectedValue();
        var shipno = Convert.ToInt64(txtShipNo.Text);
        var result = WMSQNDBServiceProxy.wsGetReturnShipment(Globals.LoggedinUserID().Value, txtIRID.Text, whsupp.WarehouseID.Value, shipno, pcode);

        Session["Result"] = result;

        if (result.Tables.Count > 0 && result.Tables[0].Rows.Count > 0)
        {
            var prodcode = result.Tables[0].Rows[0].Field<string>("ProdCode");

            if (string.IsNullOrEmpty(pcode) || pcode == prodcode)
            {
                udpPanel.Visible = true;
                btnConfirm.Visible = true;
                gvwShipment.DataSource = result;
                gvwShipment.DataBind();
            }
            else
            {
                PopupMsg(string.Format("Shipment #" + txtShipNo.Text + " is not available or delivered in the warehouse: {0}.", whsupp.DefaultLookUpText));
                udpPanel.Visible = false;
                btnConfirm.Visible = false;
                gvwShipment.DataSource = null;
                gvwShipment.DataBind();
            }
        }
        else
        {
            PopupMsg(string.Format("Shipment #" + txtShipNo.Text + " is not available or delivered in the warehouse: {0}.", whsupp.DefaultLookUpText));
            udpPanel.Visible = false;
            btnConfirm.Visible = false;
            gvwShipment.DataSource = null;
            gvwShipment.DataBind();
        }
    }

    private string GetProductCodeSelectedValue()
    {
        return txtProduct.Text.Length >= 10 ? txtProduct.Text.Substring(0, 10) : txtProduct.Text;
    }

    private void ProcessReturnShipment()
    {
        //string errorMessage = string.Empty;

        //QI.WS.WMSWebService ws = new QI.WS.WMSWebService();

        //OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
        //Inventory.ListInventory inventories = new Inventory.ListInventory();
        //ProductTransaction.ListProductTransaction productTrans = new ProductTransaction.ListProductTransaction();

        //if (gvwOrderHeader.Rows.Count == 0)
        //    return;

        //bool isSuccess = true;
        //string msg = "Shipment not returned.";

        //long orderid = Convert.ToInt64(gvwOrderHeader.DataKeys[0].Value);
        //OrderHeader orderHeader = OrderHeader.GetOrderHeaderByID(orderid);

        //#region Validation Rules

        //if ((byte)orderHeader.Status == (byte)OrderStatus.Returned)
        //{
        //    msg = "Shipment already returned by another user.";
        //    PopupMsg(msg);
        //    return;
        //}

        //if (ddlLocation.Items.Count > 0 && ddlLocation.SelectedValue.Trim() == string.Empty)
        //{
        //    msg = "No location found to putaway.";
        //    PopupMsg(msg);
        //    return;
        //}

        //foreach (OrderLine orderline in orderHeader.OrderLinesByOrderHeaderID)
        //{
        //    if (!orderline.ProductSupplimentBySubProductSupplimentID.UOM.HasValue)
        //    {
        //        msg = "Please set UOM for this product before you process the transaction";
        //        PopupMsg(msg);
        //        return;
        //    }
        //}

        //#endregion

        //int isWMSSO = Convert.ToInt32(orderHeader.SubOrderType) == Convert.ToInt32(SubOrderType.StockTransferOut) ? 1 : 0;

        //WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

        //OrderHeader newOrder = new OrderHeader(0, "", orderHeader.QNDBOrderNo, Globals.GetDate(), null, Convert.ToInt32(OrderType.PO), isWMSSO.ToString(), orderHeader.CustomerReference, orderHeader.DocumentReference, txtExternal.Text, orderHeader.ForwardOrderRef,
        //    orderHeader.IsBOM, this.CurrentWarehouseID, orderHeader.OrderHeaderID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.ShipmentReturn), null, null, orderHeader.PONo, orderHeader.PODocType);

        //foreach (OrderLine orderline in orderHeader.OrderLinesByOrderHeaderID)
        //{
        //    int wsResult = ws.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(orderline.ShipNo),
        //        orderline.ProductSupplimentBySubProductSupplimentID.ProductID, txtDocumentReference.Text, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
        //    //int Ret = Ret = ws.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(orderline.ShipNo), orderline.ProductSupplimentBySubProductSupplimentID.ProductID, txtDocumentReference.Text, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());

        //    if (wsResult != 0)
        //    {
        //        isSuccess = false;
        //        WSTracking.InsertWSTracking(orderline.OrderLineID, orderline.ShipNo.ToString(), DateTime.Now, "ERROR",
        //            string.Format("Shipno: {0} returns {1} from wms web service", orderline.ShipNo, wsResult), Globals.LoggedinUserID(), "ShipmentReturn");
        //        msg = ErrMsg(wsResult);
        //        return;
        //    }

        //    int finalQty = 0;
        //    long location = -1;

        //    GetLocation(orderline.ProductSupplimentBySubProductSupplimentID, orderline.ProductSupplimentBySubProductSupplimentID.UOM.Value,
        //        orderline.SubQuantity.Value, out finalQty, out location, Convert.ToInt64(ddlLocation.SelectedValue) == 0, Convert.ToInt64(ddlLocation.SelectedValue), out errorMessage);
        //    if (location == -1)
        //        break;

        //    int? stocktype = null, subStocktype = null;

        //    if (ddlStockType.SelectedValue != "")
        //        stocktype = Convert.ToInt32(ddlStockType.SelectedValue);

        //    if (ddlSubStockType.Items.Count > 0 && ddlSubStockType.SelectedValue != "")
        //        subStocktype = Convert.ToInt32(ddlSubStockType.SelectedValue);

        //    string LMID = Globals.GetUniqueKey();
        //    orderline.LMID1 = LMID;

        //    //get orderline by id, and then retriving a list of lmid for displaying stock movement @ screen                
        //    var lmidArray = orderline.Description.Split('$');
        //    foreach (var item in lmidArray)
        //    {
        //        var itemarray = item.Split('#');
        //        var inventory = Inventory.GetInventoryByID(itemarray[0]);

        //        if (WMSServiceProxy.IsCustomBOMInventory(inventory.LMID))
        //        {
        //            int newBomLotID = Convert.ToInt32(WMSServiceProxy.GetCustomBOMsMstMaxLotID()) + 1;
        //            WMSServiceProxy.InsertCustomKitFGTrans(Globals.LoggedinUserID().Value, orderline.OrderLineID, orderline.ShipNo.Value, newBomLotID, orderline.SubProductSupplimentID.Value, finalQty,
        //                LMID, 5, string.Empty, string.Empty, string.Empty, Globals.GetDate(), true, Globals.LoggedinUserID().Value); // Status = 5 : Return
        //        }
        //    }

        //    inventories.Add(new Inventory(LMID, orderline.SubProductSupplimentID, 0, finalQty, orderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
        //        orderline.BatchNo, location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.Received_QCZone.ToString(), this.CurrentWarehouseID,
        //        Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), orderline.LotNo, null));

        //    // Modified by Jay Chung(2011-3-10) for including OrderLineID in Production Transaction
        //    ProductTransaction ProdTran = new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Received), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

        //    ProdTran.OrderLineID = orderline.OrderLineID;

        //    productTrans.Add(ProdTran);
        //    // --------------------------- End Modify --------------------------------------- //


        //    orderlines.Add(new OrderLine(0, 0, orderline.ProductSupplimentID.HasValue ? orderline.ProductSupplimentID : orderline.SubProductSupplimentID, orderline.SubProductSupplimentID, orderline.Quantity.HasValue ? orderline.Quantity : orderline.SubQuantity, orderline.SubQuantity,
        //      null, orderline.SUOM, txtBatchNo.Text, null, OrderlineStatus.Received.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, null, orderline.ShipNo, null, txtLotNo.Text, String.IsNullOrEmpty(txtExpiryDate.Text) == true ? null : txtExpiryDate.Text, null, LMID, orderline.PONo, orderline.ItemNoOfPO, orderline.IsDelete, orderline.ItemCat, orderline.AccCategory, orderline.StorageLoc, null));
        //}

        //newOrder.OrderLines = orderlines.ToArray();

        //if (orderlines.Count == 0)
        //    isSuccess = false;

        //if (!String.IsNullOrEmpty(errorMessage))
        //{
        //    isSuccess = false;
        //    msg = errorMessage;
        //}

        //if (isSuccess)
        //{

        //    /////using (TransactionScope scope = new TransactionScope())
        //    /////{
        //    try
        //    {
        //        TransManager.BeginTransaction();

        //        Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.ReturnShipment));
        //        string TransactionNo = seq.SqnceNo.ToString();
        //        seq.SqnceNo = (decimal)seq.SqnceNo + 1;
        //        Sequenceno.UpdateSequenceno(seq);

        //        newOrder.OrderNo = TransactionNo;
        //        newOrder.Remarks = txtDocumentReference.Text;
        //        OrderHeader.InsertOrderHeader(newOrder);

        //        // added by raymond chiu on 2010-02-25
        //        foreach (Inventory temp in inventories)
        //        {
        //            Inventory.InsertInventory(temp);
        //        }

        //        foreach (ProductTransaction temp1 in productTrans)
        //        {
        //            // Modified by Jay Chung(2011-3-25) for including OrderLineID in Product Transaction
        //            WMSServiceProxy.AddProductTransaction(temp1, Convert.ToInt32(Globals.LoggedinUserID()));
        //            //ProductTransaction.InsertProductTransaction(temp1);
        //        }

        //        foreach (OrderLine orderline in orderHeader.OrderLinesByOrderHeaderID)
        //        {
        //            orderline.Status = OrderlineStatus.Returned.ToString();
        //            orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
        //            orderline.UpdatedDate = Globals.GetDate();
        //            OrderLine.UpdateOrderLine(orderline);


        //            DataRow dr = dtGIReturn.NewRow();
        //            dr["OrderLineID"] = orderline.OrderLineID;
        //            dr["ReturnSalesOrderNo"] = orderHeader.OrderNo.ToString();
        //            dr["SalesOrderMaterialNo"] = "1";
        //            ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline.SubProductSupplimentID));
        //            dr["MaterialCode"] = Convert.ToInt64(prod.ProductID);
        //            dr["Quantity"] = orderline.SubQuantity;
        //            dr["StorageLoc"] = orderline.StorageLoc;
        //            dr["SOMSShipmentNo"] = orderline.ShipNo.ToString();
        //            dr["AWBNo"] = "";
        //            dr["UnitOfMesurement"] = "";
        //            dtGIReturn.Rows.Add(dr);
        //            //OrderLine.InsertSAP_GoodsIssue_Return("651", long.Parse(orderline.OrderHeaderByOrderHeaderID.OrderNo.ToString()), long.Parse(orderline.OrderHeaderID.ToString()), long.Parse(orderline.OrderLineID.ToString()), long.Parse(orderline.ProductSupplimentBySubProductSupplimentID.ProductID.ToString()), orderline.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText.ToString(), long.Parse(orderline.SubProductSupplimentID.ToString()), long.Parse(orderline.SubQuantity.ToString()), orderline.StorageLoc);
        //            DataRow dr1 = dtSOReturn.NewRow();
        //            dr1["ShipNo"] = orderline.ShipNo.ToString();
        //            dtSOReturn.Rows.Add(dr1);
        //        }

        //        //order.Remarks = txtDocumentReference.Text;
        //        orderHeader.Status = Convert.ToByte(OrderStatus.Returned);
        //        orderHeader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
        //        orderHeader.UpatedDate = Globals.GetDate();

        //        OrderHeader.UpdateOrderHeader(orderHeader);

        //        TransManager.CommitTransaction();
        //    }
        //    catch
        //    {
        //        TransManager.RoleBackTransaction();
        //    }
        //    ///// scope.Complete();
        //    isSuccess = true;
        //    ///// }
        //}



        //dsGIReturn.Tables.Add(dtGIReturn);
        //dsSOReturn.Tables.Add(dtSOReturn);
        //try
        //{
        //    DataSet QNDS = new DataSet();
        //    DataSet QNDS1 = new DataSet();

        //    (new SOMSWebService.SOMSService()).wsProcessGIReturnFromCustAsync(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIReturn, Convert.ToInt64(Globals.LoggedinUserID()));

        //    //if (dsSOReturn.Tables[0].Rows.Count > 0)
        //    //{
        //    //    //QNDS1 = wsSoms.wsProcessShipmentReturn(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsSOReturn, Convert.ToInt64(Globals.LoggedinUserID()));
        //    //    //base.errorlogofSOMS(QNDS1);
        //    //}

        //    //if (dsGIReturn.Tables[0].Rows.Count > 0)
        //    //{                    
        //    //    base.errorlogofSOMS(QNDS);
        //    //}
        //}
        //catch (Exception ex)
        //{
        //    PopupMsg(ex.Message);
        //    base.ExceptionError(ex);
        //}



        //if (isSuccess)
        //{
        //    gvwOrderHeader.DataBind();
        //    txtPONo.Text = "";
        //    txtDocumentReference.Text = "";
        //    ddlProducts.SelectedValue = "0";


        //    ddlLocation.Visible = false;
        //    ddlSubStockType.Visible = false;
        //    ddlStockType.SelectedIndex = 0;
        //    ddlStorageType.SelectedIndex = 0;
        //    txtExpiryDate.Text = "";
        //    txtBatchNo.Text = "";
        //    txtLotNo.Text = "";
        //    divRemarks.Visible = false;
        //    btnConfirm.Visible = false;


        //    PopupMsg("Shipment updated successfully.");
        //}
        //else
        //    PopupMsg(msg);


    }

    private bool IsShipmentValid(decimal shipno)
    {
        return true;
    }

    #endregion

    #region Grid Events

    protected void gvwShipment_RowDataBind(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        if (e.Row.DataItem != null)
        {
            var result = Session["Result"] as DataSet;

            var gvwShipmentDetail = e.Row.FindControl("gvwShipmentDetail") as GridView;
            gvwShipmentDetail.DataSource = result;
            gvwShipmentDetail.DataBind();
        }
    }

    protected void gvwShipment_DataBound(object sender, EventArgs e)
    {
        GridView_DataBound(sender, e);
    }

    protected void gvwShipment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView_RowCommand(sender, e);
    }

    protected void gvwShipment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        GridView_RowCreated(sender, e);
    }

    #endregion

    #region Utility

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

    /// <summary>
    /// Page method for getting product list
    /// </summary>
    /// <param name="prefixText">User wording</param>
    /// <param name="count">Number of wording to fire the event</param>
    /// <returns>a result return by the webservice wsGetProdList</returns>
    [System.Web.Services.WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static string[] wsGetProdList(string prefixText, int count)
    {
        var service = new QI.BLL.Inventory.WMSQNDBService();
        service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        service.SetPolicy("ClientPolicy");
        return service.wsGetProdList(prefixText, count);
    }

    #endregion

    private bool IsNumeric(string p)
    {
        var items = p.ToCharArray();

        foreach (var item in items)
        {
            if (char.IsNumber(item))
                continue;

            return false;
        }

        return true;
    }

    private void RemoveInvalidPlanSloc(DropDownList ddlDropDown, WarehouseSuppliment.ListWarehouseSuppliment FullWarehouseList)
    {
        int warehouseSelected = Convert.ToInt32(this.WarehouseSuppID);//Convert.ToInt32(ddlWarehouses.SelectedValue);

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
