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
using QI.BLL.WMS;
using QI.BLL.Inventory;
using QI;
using Microsoft.Web.Services3.Security.Tokens;
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_Receive_goods : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            btnReceive.Visible = this.IsInRole(Modules.Unloaded_PO, AccessLevel.WriteAccess);

            if (Page.IsPostBack)
                return;

            if (Request.QueryString["vikatakavi"] != null)
            {
                var orderlines = QI.BLL.WMS.OrderLine.GetOrderLinesOrderHeaderIDIgnoreCancel(Convert.ToInt64(Request.QueryString["vikatakavi"].ToString()));

                if (orderlines.TrueForAll(orderline => orderline.Status == OrderlineStatus.Received.ToString()))
                    gvwOrderLine.DataSource = null;
                else
                    gvwOrderLine.DataSource = orderlines;
            }
            gvwOrderLine.DataBind();
            gvwOrderLine.SelectedIndex = -1;
            btnReceive.Visible = gvwOrderLine.Rows.Count != 0;
            btnPrint.Visible = gvwOrderLine.Rows.Count != 0;
            btnPrintLMIDBarcode.Visible = gvwOrderLine.Rows.Count != 0;

            panelOrder.Visible = gvwOrderLine.Rows.Count != 0;
            panelOrder.Enabled = gvwOrderLine.Rows.Count != 0;

            if (Request.QueryString["flag"] != null)
            {
                if (Request.QueryString["flag"].ToString() == "11")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "getPOPunloadlist", String.Format(@"parent.GetParentModelPopup1('Unload List','<iframe src=""Incoming/UnloadList.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Unload List"" ></iframe>""'); ", Request.QueryString["vikatakavi"].ToString()), true);                       
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "getPOPunloadlist", String.Format(@"window.open('../Reports/UnloadList.aspx?vikatakavi={0}', 'UnloadList{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString()), true);
                }
            }
            // btnPrint.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Unload List','<iframe src=""Incoming/UnloadList.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Unload List"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
            if (btnPrint.Visible)
            {
                btnPrint.OnClientClick = String.Format(@"window.open('../Reports/UnloadList.aspx?vikatakavi={0}', 'UnloadList{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());
                btnPrintLMIDBarcode.OnClientClick = String.Format(@"window.open('../Reports/IncomingReceiveLMIDALL.aspx?vikatakavi={0}', 'UnloadList{1}', 'height=600px,width=300px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());
            }
        }

        public string ViewShip(string OrderlineID)
        {
            return String.Format(@"return OrderSplit('{0}');", OrderlineID.ToString());
        }

        public string ViewShip1(string OrderlineID)
        {
            return String.Format(@"javascript:PrintBarcode('{0}');", OrderlineID.ToString());
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            gvwOrderLine.DataBind();
        }

        public string GetFactorQty()
        {
            string _result = "";
            if (counter == 0)
                _result = Qty1.ToString();
            else if (counter == 1)
                _result = Qty2.ToString();
            else if (counter == 2)
                _result = Qty3.ToString();
            else if (counter == 3)
                _result = Qty4.ToString();

            counter += 1;
            return _result;
        }

        int Qty1 = 0;
        int Qty2 = 0;
        int Qty3 = 0;
        int Qty4 = 0;
        int counter = 0;

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                UnitOfMeasure.ListUnitOfMeasure productUOM = (UnitOfMeasure.ListUnitOfMeasure)(DataBinder.Eval(e.Row.DataItem, "ProductSupplimentBySubProductSupplimentID.ProductUOMList"));

                counter = 0;
                int multiply = 1;
                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "SubQuantity")));

                string _qty = "";

                int TemQty = 0;
                for (int k = productUOM.Count - 1; k >= 0; k--)
                {
                    if (_qty == "")
                    {
                        _qty = "completed";
                        TemQty = Qty;
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                    else
                    {
                        TemQty = Qty / multiply;
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }

                    if (k == 3)
                        Qty4 = TemQty;
                    if (k == 2)
                        Qty3 = TemQty;
                    if (k == 1)
                        Qty2 = TemQty;
                    if (k == 0)
                        Qty1 = TemQty;
                }

                Repeater rpt = (Repeater)e.Row.FindControl("rptUOM");
                rpt.DataSource = productUOM;
                rpt.DataBind();

                Button btnSplit = (Button)e.Row.FindControl("btnSplit");
                HiddenField hdnRemarks = (HiddenField)e.Row.FindControl("hdnRemarks");

                btnSplit.OnClientClick = string.Format("javascript:openWindow('{0}'); return false;", hdnRemarks.ClientID);

                OrderLine orderline = e.Row.DataItem as OrderLine;

                var disableStatusList = new System.Collections.Generic.List<string>() { OrderlineStatus.Received.ToString(), OrderlineStatus.QCCompleted.ToString() };

                if (disableStatusList.Contains(orderline.Status))
                    e.Row.Enabled = false;
                else
                    e.Row.Enabled = true;

                var ddlStorageType = e.Row.FindControl("ddlStorageType") as DropDownList;
                var ddlStockType = e.Row.FindControl("ddlStockType") as DropDownList;

                ddlStorageType.DataSource = StorageTypeLite.GetStorageTypeLite();
                ddlStorageType.DataBind();

                ddlStockType.DataSource = StockTypeLite.GetStockTypeLite();
                ddlStockType.DataBind();

                if (ddlStorageType == null || ddlStockType == null)
                    return;

                if (ddlStorageType.Items.Count > 0)
                    ddlStorageType.SelectedValue = "2";

                if (ddlStockType.Items.Count > 0)
                    ddlStockType.SelectedValue = "6";

                //InitControls(sender, e);
                InitControls(ddlStorageType);
            }
        }

        private Dictionary<string, DropdownListModelLong[]> locDict = new Dictionary<string, DropdownListModelLong[]>();

        private void InitControls(DropDownList sender)
        {
            GridViewRow gvr = (GridViewRow)sender.Parent.Parent.Parent.Parent;
            DropDownList ddlLocation = (DropDownList)gvr.FindControl("ddlLocation");
            ddlLocation.Items.Clear();
            if (ddlStorageType.SelectedValue != "")
            {
                var location = LocationLite.GetLocations(ddlStorageType.SelectedValue, this.CurrentWarehouseID);
                ddlLocation.DataSource = location;
                ddlLocation.DataBind();
                ddlLocation.Visible = true;
            }
            else
            {
                ddlLocation.Visible = false;
            }

            if (ddlLocation.Items.Count > 0)
                ddlLocation.Items.Insert(0, new ListItem("Auto Location", "0"));
            else
                ddlLocation.Items.Insert(0, new ListItem("Not Available", ""));            
        }

        //private void InitControls(object sender, GridViewRowEventArgs e)
        //{
        //    var ddlStorageType = e.Row.FindControl("ddlStorageType") as DropDownList;
        //    var ddlStockType = e.Row.FindControl("ddlStockType") as DropDownList;
        //    var ddlLocation = e.Row.FindControl("ddlLocation") as DropDownList;

        //    if (ddlStorageType == null || ddlStockType == null)
        //        return;
           
        //    //ddlStorageType.DataSource = QI.BLL.WMS.StorageType.GetStorageTypes();
        //    ddlStorageType.DataSource = StorageTypeLite.GetStorageTypeLite();
        //    ddlStorageType.DataBind();

        //    if (ddlStorageType.Items.Count > 0)
        //    {
        //        ddlStorageType.SelectedValue = "2";
        //        ddlLocation.Visible = true;
        //        ddlLocation.DataSource = Location.GetLocationsStorageTypeID(Convert.ToInt32(ddlStorageType.SelectedValue), this.CurrentWarehouseID);
        //        ddlLocation.DataBind();

        //        if (ddlLocation.Items.Count > 0)
        //            ddlLocation.Items.Insert(0, new ListItem("Auto Location", "0"));
        //        else
        //            ddlLocation.Items.Insert(0, new ListItem("Not Available", ""));
        //    }
        //    else
        //    {
        //        ddlLocation.Visible = false;
        //    }

        //    //ddlStockType.DataSource = QI.BLL.WMS.StockType.GetStockTypes();
        //    ddlStockType.DataSource = StockTypeLite.GetStockTypeLite();
        //    ddlStockType.DataBind();

        //    if (ddlStockType.Items.Count > 0)
        //        ddlStockType.SelectedValue = "6";

        //    ///GetLocationList(ddlLocation);
        //}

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

        protected void ddlStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //DropDownList ddlStockType = (DropDownList)sender;
            //GridViewRow gvr = (GridViewRow)((DropDownList)sender).Parent.Parent.Parent.Parent;
            //DropDownList ddlSubStockType = (DropDownList)gvr.FindControl("ddlSubStockType");
            //ddlSubStockType.Items.Clear();
            //if (ddlStockType.SelectedValue != "")
            //{
            //    StockType.ListStockType substocktype = StockType.GetStockTypesParentID(Convert.ToInt32(((DropDownList)sender).SelectedValue));
            //    ddlSubStockType.DataSource = substocktype;
            //    ddlSubStockType.DataBind();
            //}
            //if (ddlSubStockType.Items.Count > 0)
            //    ddlSubStockType.Visible = true;
            //else
            //    ddlSubStockType.Visible = false;
            try
            {
                DropDownList ddlStockType = (DropDownList)sender;
                GridViewRow gvr = (GridViewRow)((DropDownList)sender).Parent.Parent.Parent.Parent;
                DropDownList ddlSubStockType = (DropDownList)gvr.FindControl("ddlSubStockType");
                ddlSubStockType.Items.Clear();
                if (ddlStockType.SelectedValue != "")
                {
                    ddlSubStockType.DataSource = StockTypeLite.GetSubStockTypeLite(Convert.ToInt32(((DropDownList)sender).SelectedValue));
                    ddlSubStockType.DataBind();
                }
                if (ddlSubStockType.Items.Count > 0)
                    ddlSubStockType.Visible = true;
                else
                    ddlSubStockType.Visible = false;
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("Incoming Putaway StockType change exception. Detail: {0}", ex.Message), Globals.LoggedinUserID().Value, ex.StackTrace + ex.InnerException == null ? string.Empty : ex.InnerException.StackTrace);
            }
        }

        protected void ddlStorageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetLocationList(sender);            
        }
        
        private void GetLocationList(object sender)
        {
            try
            {
                DropDownList ddlStorageType = (DropDownList)sender;
                GridViewRow gvr = (GridViewRow)((DropDownList)sender).Parent.Parent.Parent.Parent;
                DropDownList ddlLocation = (DropDownList)gvr.FindControl("ddlLocation");
                ddlLocation.Items.Clear();
                if (ddlStorageType.SelectedValue != "")
                {
                    ddlLocation.DataSource = LocationLite.GetLocations(ddlStorageType.SelectedValue, this.CurrentWarehouseID);
                    ddlLocation.DataBind();
                }
                else
                {
                    this.PopupMsg("Select Storage Type");
                }

                if (ddlLocation.Items.Count > 0)
                    ddlLocation.Items.Insert(0, new ListItem("Auto Location", "0"));
                else
                    ddlLocation.Items.Insert(0, new ListItem("Not Available", ""));
                ddlLocation.Visible = true;
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("Incoming Putaway StorageType change exception. Detail: {0}", ex.Message), Globals.LoggedinUserID().Value, ex.StackTrace + ex.InnerException == null ? string.Empty : ex.InnerException.StackTrace);
            }
        }

        protected void btnReceive_Click(object sender, EventArgs e)
        {
            bool isChecked = false;
            bool isQtyEntered = false;
            bool isValid = true;
            string ErrMsg = "";
            var errorMessage = string.Empty;

            DataTable dt = GetWStable();

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            Inventory.ListInventory inventories = new Inventory.ListInventory();
            ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();
            OrderLine.ListOrderLine splitOrderlines = new OrderLine.ListOrderLine();

            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    if (gvrow.Enabled)
                    {
                        gvrow.ForeColor = System.Drawing.Color.Black;
                        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                        {
                            if (!isChecked)
                                isChecked = true;
                            if (((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "" && ((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "0")
                            {
                                if (!isQtyEntered)
                                    isQtyEntered = true;

                                Int64 Orderlineid = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value.ToString());

                                DropDownList ddlLoc = (DropDownList)gvrow.FindControl("ddlLocation");
                                HiddenField ddlUOM = (HiddenField)gvrow.FindControl("hdnDefaultUOM");

                                OrderLine orderline = OrderLine.GetOrderLineByID(Orderlineid);
                                //OrderLine orderline = orderline1.Clone();
                                Int32 subQty = orderline.SubQuantity == null ? 0 : Convert.ToInt32(orderline.SubQuantity);
                                orderline.SubQuantity = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);

                                if (orderline.Status != OrderlineStatus.Unloaded.ToString())
                                {
                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "It has been unloaded by another user.";
                                    ErrMsg = "It has been unloaded by another user.";
                                    break;

                                }
                                if (String.IsNullOrEmpty(ddlUOM.Value) || ddlUOM.Value == "")
                                {
                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Please set UOM for this product before you process the transaction";
                                    ErrMsg = "Please set UOM before you process this transaction";
                                    break;
                                }

                                int finalQty = 0;
                                Int64 location = -1;

                                if (ddlLoc.Items.Count > 0)
                                {

                                    if (ddlLoc.SelectedValue == "")
                                    {
                                        isValid = false;
                                        ErrMsg = "No location found to putaway.";
                                    }
                                    else
                                    {
                                        getLocation(orderline.ProductSupplimentBySubProductSupplimentID, Convert.ToInt32(ddlUOM.Value), (int)orderline.SubQuantity, out finalQty, out location, Convert.ToInt64(ddlLoc.SelectedValue) == 0, Convert.ToInt64(ddlLoc.SelectedValue), out ErrMsg);
                                    }
                                }

                                if (location == -1)
                                {
                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = ErrMsg;

                                    break;
                                }

                                if ((int)orderline.SubQuantity < finalQty)
                                {
                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Receiving Quantity can not be more than unloaded quantity.";
                                    ErrMsg = "Receiving Quantity can not be more than unloaded quantity.";
                                    break;
                                }
                                else
                                {
                                    if (subQty - finalQty > 0)
                                    {
                                        OrderLine splitOrderline = orderline.Clone();
                                        splitOrderline.PutAwayQuantity = 0;
                                        splitOrderline.QCQty = 0;
                                        splitOrderline.SubQuantity = subQty - finalQty;
                                        splitOrderlines.Add(splitOrderline);
                                    }

                                    orderline.SubQuantity = finalQty;
                                }

                                DropDownList ddlStock = (DropDownList)gvrow.FindControl("ddlStockType");
                                DropDownList ddlSubStock = (DropDownList)gvrow.FindControl("ddlSubStockType");

                                int? stocktype = null, subStocktype = null;
                                if (ddlStock.SelectedValue != "")
                                    stocktype = Convert.ToInt32(ddlStock.SelectedValue);
                                if (ddlSubStock.Items.Count > 0)
                                    if (ddlSubStock.SelectedValue != "")
                                        subStocktype = Convert.ToInt32(ddlSubStock.SelectedValue);

                                orderline.Status = OrderlineStatus.Received.ToString();
                                orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                orderline.UpdatedDate = Globals.GetDate();
                                orderline.BatchNo = ((TextBox)gvrow.FindControl("txtBatchNo")).Text;
                                orderline.LotNo = ((TextBox)gvrow.FindControl("txtLotNo")).Text;

                                if (!String.IsNullOrEmpty(((TextBox)gvrow.FindControl("txtExpiryDate")).Text))
                                    orderline.Description = ((TextBox)gvrow.FindControl("txtExpiryDate")).Text;

                                string LMID = Globals.GetUniqueKey();
                                orderline.LMID1 = LMID;
                                orderline.Remarks = ((HiddenField)gvrow.FindControl("hdnRemarks")).Value;

                                orderlines.Add(orderline);

                                DataRow dr = dt.NewRow();
                                dr[0] = orderline.OrderHeaderByOrderHeaderID.QNDBOrderNo;
                                dr[1] = orderline.ProductSupplimentByProductSupplimentID.ProductID;
                                dr[2] = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                                dr[3] = (int)orderline.SubQuantity;
                                dt.Rows.Add(dr);


                                inventories.Add(new Inventory(LMID, orderline.SubProductSupplimentID, 0, finalQty, orderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                                    orderline.BatchNo, location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.Received_QCZone.ToString(), this.CurrentWarehouseID,
                                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), orderline.LotNo, null));

                                var productTran = new ProductTransaction();
                                productTran.FromLocation = null;
                                productTran.IsStockTake = 0;
                                productTran.LMID = LMID;
                                productTran.OrderHeaderID = orderline.OrderHeaderID;
                                productTran.OrderLineID = orderline.OrderLineID;
                                productTran.Quantity = finalQty;
                                productTran.Remark = string.Empty;
                                productTran.ToLocation = location;
                                productTran.TransactionDate = DateTime.Now;
                                productTran.TransTypeID = Convert.ToInt32(TransactionType.Stock_Received);
                                productTran.UpdatedBy = Globals.LoggedinUserID().Value;
                                productTran.UpdatedDate = DateTime.Now;
                                productTran.WarehouseSupplimentID = CurrentWarehouseID;
                                ProductTrans.Add(productTran);
                                //ProductTrans.Add(new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Received), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));


                            }
                            else
                            {
                                isQtyEntered = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                break;
                            }
                        }
                    }
                }
            }

            if (!isValid)
            {
                PopupMsg(ErrMsg);
            }
            else if (!isChecked && !isQtyEntered)
            {
                PopupMsg("Please select the items to be Received.");
            }
            else if (isChecked && !isQtyEntered)
            {
                PopupMsg("Please enter quantity confirmation.");
            }
            else
            {
                bool isSuccess = true;
                /////using (TransactionScope scope = new TransactionScope())
                /////{
                try
                {
                    TransManager.BeginTransaction();

                    OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"])).Clone();
                    //QI.WS.WMSWebService ws = new QI.WS.WMSWebService();

                    Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Putaway));

                    DataSet ds = new DataSet();
                    ds.Tables.Add(dt);

                    if (orderheader != null)
                    {
                        //OrderHeader.ListOrderHeader po = OrderHeader.GetOrderHeaders(orderheader.QNDBOrderNo, orderheader.WarehouseSupplimentID);
                        //if (po.Count > 0)
                        //{
                        int IsbCnt = 1;
                        if (orderheader.ISMCounter.HasValue)
                            IsbCnt = Convert.ToInt32(orderheader.ISMCounter) + 1;
                        int ret = 0;
                        if (Convert.ToInt32(orderheader.SubOrderType) == Convert.ToInt32(SubOrderType.PO))
                        {
                            PopupMsg("You have chosen invalid PO!");
                            return;
                            //WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                            //ret = ws.wsStockIn(ConfigurationManager.AppSettings["ISMPass"].ToString(), orderheader.CustomerReference, String.Format("{0}/{1}", orderheader.QNDBOrderNo, orderheader.OrderNo + "/" + IsbCnt.ToString()), "", Convert.ToDateTime(orderheader.OrderDate), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);
                        }
                        else if (Convert.ToInt32(orderheader.SubOrderType) == Convert.ToInt32(SubOrderType.ShipmentReturn))
                        {
                            bool isWMSSO = false;
                            if (!String.IsNullOrEmpty(orderheader.CourierID))
                                if (orderheader.CourierID == "1")
                                    isWMSSO = true;


                            if (!isWMSSO)
                            {
                                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                                int TempRet = 1;
                                foreach (OrderLine order in orderlines)
                                {
                                    TempRet = WMSWebService.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(order.ShipNo), order.ProductSupplimentBySubProductSupplimentID.ProductID, order.OrderHeaderByOrderHeaderID.Remarks, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                                }
                                if (TempRet != 0)
                                    if (ret == 0)
                                        ret = TempRet;
                            }
                        }

                        if (ret == 0)
                        {
                            //OrderHeader.UpdateOrderHeaderISMCounter(orderheader.OrderHeaderID);

                            foreach (OrderLine order in orderlines)
                            {
                                OrderLine.UpdateOrderLine(order);
                            }

                            foreach (OrderLine splitOrderline in splitOrderlines)
                            {
                                OrderLine.InsertOrderLine(splitOrderline.OrderHeaderID, splitOrderline.ProductSupplimentID, splitOrderline.SubProductSupplimentID, splitOrderline.Quantity, splitOrderline.SubQuantity, splitOrderline.PutAwayQuantity, splitOrderline.SUOM,
                                splitOrderline.BatchNo, splitOrderline.LineInfo, splitOrderline.Status, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), splitOrderline.ParentID, splitOrderline.Remarks, splitOrderline.ShipNo, splitOrderline.QCQty, splitOrderline.LotNo,
                                splitOrderline.Description, splitOrderline.LMID, splitOrderline.LMID1, splitOrderline.PONo, splitOrderline.ItemNoOfPO, splitOrderline.IsDelete, splitOrderline.ItemCat, splitOrderline.AccCategory, splitOrderline.StorageLoc);

                            }

                            DataSet dsGR = new DataSet();
                            DataTable dtGR = new DataTable();
                            dtGR.Columns.Add("ItemOfNoPO", typeof(Int64));
                            dtGR.Columns.Add("MaterialCodeFG", typeof(string));
                            dtGR.Columns.Add("OrderLineID", typeof(Int64));
                            dtGR.Columns.Add("PONo", typeof(Int64));
                            dtGR.Columns.Add("QuantityFG", typeof(decimal));
                            dtGR.Columns.Add("StorageLoc", typeof(string));
                            dtGR.Columns.Add("QuantityComponent", typeof(decimal));
                            dtGR.Columns.Add("MaterialCodeComponent", typeof(string));


                            foreach (Inventory inv in inventories)
                            {
                                Inventory.InsertInventory(inv);
                                OrderLine order = OrderLine.GetOrderLineByID(long.Parse(inv.OrderLineID.ToString()));
                                ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(long.Parse(inv.ProductSupplimentID.ToString()));
                                //(new SOMSWebService.Service()).wsProcessGoodsReceiptBasedOnPurchaseOrder("A01", "R01", long.Parse(order.PONo.ToString()),
                                //    order.OrderHeaderID, order.OrderLineID, long.Parse(prod.ProductID.ToString()), prod.ProductSupplimentID,
                                //    Convert.ToInt32(order.ItemNoOfPO), inv.ReservedQuantity, order.StorageLoc, (long)Globals.LoggedinUserID());
                                DataRow dr = dtGR.NewRow();
                                dr["ItemOfNoPO"] = Convert.ToInt32(order.ItemNoOfPO);
                                dr["MaterialCodeFG"] = prod.ProductID.ToString().Trim();
                                dr["OrderLineID"] = order.OrderLineID;
                                dr["PONo"] = Convert.ToInt64(order.PONo);
                                dr["QuantityFG"] = inv.ReservedQuantity;
                                dr["StorageLoc"] = order.StorageLoc;
                                dr["QuantityComponent"] = 0;
                                dr["MaterialCodeComponent"] = "0";
                                dtGR.Rows.Add(dr);
                                //OrderLine.InsertSAP_GoodsReceive_NormalPO("101", "A01", "R01", long.Parse(order.PONo.ToString()),
                                //    order.OrderHeaderID, order.OrderLineID, long.Parse(prod.ProductID.ToString()), prod.ProductSupplimentID,
                                //    Convert.ToInt32(order.ItemNoOfPO), inv.ReservedQuantity, order.StorageLoc, DateTime.Now, Globals.LoggedinUserID(), null);
                            }

                            dsGR.Tables.Add(dtGR);

                            try
                            {
                                DataSet QNDS = new DataSet();
                                SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                                if (dsGR.Tables[0].Rows.Count > 0)
                                {
                                    QNDS = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 101, dsGR, Convert.ToInt64(Globals.LoggedinUserID()));
                                    base.errorlogofSOMS(QNDS);
                                }
                            }
                            catch (Exception ex)
                            {
                                PopupMsg(ex.Message);
                                base.ExceptionError(ex);
                            }

                            foreach (ProductTransaction trans in ProductTrans)
                            {
                                trans.TransactionNo = seq.SqnceNo;
                                ProductTransaction.InsertProductTransaction(trans);
                            }

                            seq.SqnceNo = seq.SqnceNo + 1;
                            Sequenceno.UpdateSequenceno(seq);

                            orderheader.OrderDate = Convert.ToDateTime(((TextBox)rptHeader.Items[0].FindControl("txtOrderDate")).Text);
                            string docref = ((TextBox)rptHeader.Items[0].FindControl("txtDocumentReference")).Text;
                            string extref = ((TextBox)rptHeader.Items[0].FindControl("txtExternalReference")).Text;
                            string frwdref = ((TextBox)rptHeader.Items[0].FindControl("txtForwardOrderRef")).Text;
                            orderheader.DocumentReference = docref;
                            orderheader.ExternalReference = extref;
                            orderheader.ForwardOrderRef = frwdref;
                            orderheader.ISMCounter = IsbCnt;

                            errorMessage = string.Empty;
                            var statusList = new string[] { OrderlineStatus.Received.ToString(), OrderlineStatus.QCCompleted.ToString() };

                            if (WMSService.GetOrderLinesByOrderHeaderIDExclusiveStatusCount(Convert.ToInt64(orderheader.OrderHeaderID), statusList) == 0)
                            {
                                if (rptHeader.Items.Count > 0)
                                {
                                    orderheader.Status = Convert.ToByte(OrderStatus.Received);
                                    orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                    orderheader.UpatedDate = Globals.GetDate();
                                }
                            }
                            else
                                if (WMSQNDBServiceProxy.wsCheckIsOrderHeaderCompleted(Globals.LoggedinUserID().Value, Convert.ToInt64(orderheader.OrderHeaderID), out errorMessage))
                                {
                                    if (rptHeader.Items.Count > 0)
                                    {
                                        orderheader.Status = Convert.ToByte(OrderStatus.Received);
                                        orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                        orderheader.UpatedDate = Globals.GetDate();
                                    }
                                }

                            OrderHeader.UpdateOrderHeader(orderheader);
                        }
                        else
                            isSuccess = false;
                    }
                    else
                        isSuccess = false;

                    if (isSuccess)
                    {
                        TransManager.CommitTransaction();

                    }
                }
                catch (Exception ex)
                {
                    TransManager.RoleBackTransaction();
                    PopupMsg(ex.Message);
                    return;
                }

                if (isSuccess)
                {
                    // Response.Redirect("PO2Receive.aspx?flag=11");

                    btnReceive.Text = "Print Receive Note";
                    gvwOrderLine.Enabled = false;
                    panelOrder.Enabled = false;

                    //btnReceive.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Receive Note','<iframe src=""Incoming/ReceiveNote.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Receive Note"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                    btnReceive.OnClientClick = String.Format(@"window.open('../Reports/ReceiveNote.aspx?vikatakavi={0}', 'ReceiveNote{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());
                    btnReceive.Font.Bold = false;


                    btnPutawayList.Visible = true;
                    //btnPutawayList.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Putaway List','<iframe src=""Incoming/PutawayReceive.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Receive Note"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                    btnPutawayList.OnClientClick = String.Format(@"window.open('../Reports/PutawayReceive.aspx?vikatakavi={0}', 'PutawayReceive{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());

                    btnLMID.Visible = true;
                    //btnLMID.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Putaway LMID','<iframe src=""Incoming/PutawayReceiveLMID.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Receive Note"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                    btnLMID.OnClientClick = String.Format(@"window.open('../Reports/PutawayReceiveLMID.aspx?vikatakavi={0}', 'PutawayReceiveLMID{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());

                    PopupMsg("Goods have been successfully received.");
                }
                else
                {
                    PopupMsg("Goods not received, Error received from ISM Service.");
                }
            }



        }

        private DataTable GetWStable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PONo");
            dt.Columns.Add("ProdCode");
            dt.Columns.Add("SubProdCode");
            dt.Columns.Add("SubProdQuantity");
            return dt;
        }

        private void getLocation(ProductSuppliment product, int UOM, int Qty, out int finalQty, out Int64 location, bool isAutoLocation, Int64 selectedLocation, out string ErrMsg)
        {
            decimal PL = 0;
            decimal PW = 0;
            decimal PH = 0;
            ErrMsg = "";
            int _productMultiple = 1;

            #region Select UOM and Product Multiple

            bool isUOMfound = false;
            if (product.UOM.HasValue)
            {
                if (product.UOM.ToString() == UOM.ToString())
                {
                    _productMultiple = 1;
                    isUOMfound = true;

                    PL = product.Length.HasValue ? (decimal)product.Length : 0;
                    PW = product.Width.HasValue ? (decimal)product.Width : 0;
                    PH = product.Height.HasValue ? (decimal)product.Height : 0;
                }

                if (product.SUOM1.HasValue)
                {
                    if (isUOMfound)
                        if (product.Factor1.HasValue)
                            _productMultiple = _productMultiple * Convert.ToInt32(product.Factor1);

                    if (product.SUOM1.ToString() == UOM.ToString())
                    {
                        isUOMfound = true;

                        PL = product.Length1.HasValue ? (decimal)product.Length1 : 0;
                        PW = product.Width1.HasValue ? (decimal)product.Width1 : 0;
                        PH = product.Height1.HasValue ? (decimal)product.Height1 : 0;
                    }


                    if (product.SUOM2.HasValue)
                    {
                        if (isUOMfound)
                            if (product.Factor2.HasValue)
                                _productMultiple = _productMultiple * Convert.ToInt32(product.Factor2);


                        if (product.SUOM2.ToString() == UOM.ToString())
                        {
                            isUOMfound = true;

                            PL = product.Length2.HasValue ? (decimal)product.Length2 : 0;
                            PW = product.Width2.HasValue ? (decimal)product.Width2 : 0;
                            PH = product.Height2.HasValue ? (decimal)product.Height2 : 0;
                        }

                        if (product.SUOM3.HasValue)
                        {
                            if (isUOMfound)
                                if (product.Factor3.HasValue)
                                    _productMultiple = _productMultiple * Convert.ToInt32(product.Factor3);

                            if (product.SUOM3.ToString() == UOM.ToString())
                            {
                                isUOMfound = true;

                                PL = product.Length3.HasValue ? (decimal)product.Length3 : 0;
                                PW = product.Width3.HasValue ? (decimal)product.Width3 : 0;
                                PH = product.Height3.HasValue ? (decimal)product.Height3 : 0;
                            }

                        }
                    }
                }
            }

            #endregion

            finalQty = _productMultiple * Qty;
            if (isAutoLocation)
            {
                location = Location.GetLocationWithSpecifiedSpace(Convert.ToInt32(Qty), PH, PW, PL, this.CurrentWarehouseID);
                if (location == -1)
                    ErrMsg = "Location is not available to place the product.";
            }
            else
            {
                Location _location = Location.GetLocationByID(selectedLocation);
                if (_location != null)
                {
                    if ((decimal)_location.Height < PH || (decimal)_location.Width < PW || (decimal)_location.Length < PL)
                    {
                        location = -1;
                        ErrMsg = "Product can not fit in the selected location.";
                    }
                    else if (_location.AvailSpaceDB < (PH * PW * PL * Qty))
                    {
                        location = -1;
                        ErrMsg = "Product can not fit in the selected location.";
                    }
                    else
                    {
                        location = selectedLocation;
                    }
                }
                else
                {
                    location = -1;
                    ErrMsg = "Selected Location not available.";
                }
            }

        }


        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("PO2Receive.aspx");
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (ddlSearch.SelectedValue == "Supplier")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders1(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), null, null, null, null, null, ddlSuppliers.SelectedValue, null, null, null);
            else if (ddlSearch.SelectedValue == "PO No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders1(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), null, null, null, txtSearch.Text, null, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Transaction ID")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders1(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), null, null, null, null, txtSearch.Text, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Document Ref")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders1(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, txtSearch.Text, null, null);
            else if (ddlSearch.SelectedValue == "External Ref")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders1(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "AWB No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders1(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, txtSearch.Text);
            else if (ddlSearch.SelectedValue == "Batch No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders1(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "Lot No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders1(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), null, null, null, null, null, null, null, null, null, null, txtSearch.Text);


            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                DateTime fromDate = Convert.ToDateTime(txtSearch.Text);
                DateTime toDate = fromDate.AddDays(1).AddMinutes(-1);

                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeaders1(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), null, fromDate, toDate, null, null, null, null, null, null);
            }
            gvwOrderHeader.DataBind();

            if (gvwOrderHeader.Rows.Count > 0)
            {
                PanelGrid.Visible = true;
            }
            else
            {
                PanelGrid.Visible = false;
                PopupMsg("No records found.");
            }
            btnReceive.Visible = false;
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

        protected void gvwOrderHeader_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect("ReceiveGoods.aspx?vikatakavi=" + gvwOrderHeader.DataKeys[gvwOrderHeader.SelectedIndex].Value.ToString(), true);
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

        #endregion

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
                    _qndbproxy.Timeout = 5 * 60 * 1000;
                }
                return _qndbproxy;
            }
        }
    }
}