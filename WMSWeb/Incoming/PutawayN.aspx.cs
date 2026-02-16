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
//     11-July-2011  James               Change the function of loading StockTypeID list, StorageTypeID list, and Location ID list
//     12-July-2011  Steven              Change the function of btnPutaway_Click
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Linq;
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
using QI.BLL.Inventory;
using System.Collections.Generic;
using Microsoft.Web.Services3.Security.Tokens;


namespace QI.UI.Admin
{
    public partial class Admin_Incoming_Putway : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnPutaway.Visible = this.IsInRole(Modules.QC_Putaway, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["vikatakavi"] != null)
                {
                    if (Request.QueryString["vikatakavi"].ToString() == "-1")
                    {
                        this.PopupMsg("QC checklist prepared successfully.");
                    }
                }
                HideShow();
            }
            base.Page_Load(sender, e);
        }

        private void HideShow()
        {
            gvwOrderLine.Visible = true;
            gvwOrderLine.SelectedIndex = -1;
            btnPutaway.Visible = gvwOrderLine.Rows.Count > 0;
            btnPrint.Visible = gvwOrderLine.Rows.Count != 0;
            btnPutawayLMID.Visible = gvwOrderLine.Rows.Count != 0;
            btnUnloadList.Visible = gvwOrderLine.Rows.Count != 0;

            if (btnPrint.Visible)
            {
                btnPrint.OnClientClick = String.Format(@"window.open('../Reports/PutawayListIncoming.aspx?vikatakavi={0}', 'UnloadList{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", 1, 1);
                btnPutawayLMID.OnClientClick = String.Format(@"window.open('../Reports/PrintLMID.aspx?vikatakavi={0}', 'UnloadList{1}', 'height=600px,width=300px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", 1, 1);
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

        protected void btnUnloadList_Click(object sender, EventArgs e)
        {
            if (gvwOrderLine.Rows.Count > 0)
            {                                
                List<QCUnload> QcList = new List<QCUnload>();

                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                    {
                        QCUnload un = new QCUnload();

                        un.OrderlineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value.ToString());

                        if (((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "0")
                            un.SubQuantity = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);
                        else                        
                            un.SubQuantity = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnQty")).Value);

                        QcList.Add(un);
                    }
                }

                QCUnloadParameter parameter = new QCUnloadParameter();
                parameter.QuUnloadList = QcList.ToArray();

                List<QCUnloadModel> QCUnLoadList = (WMSServiceProxy.GetUnLoadList(parameter)).ToList<QCUnloadModel>();

                if (QCUnLoadList.Count > 0)
                {
                    if (btnUnloadList.Visible)
                    {
                        Session["QCUnloadList"] = QCUnLoadList;
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop_QC_unloadlist", String.Format(@"window.open('../Reports/QCUnloadListN.aspx', 'PutawayReceive', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');"), true);
                    }
                }
            }
        }


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     12-July-2011  Steven Zhang        Put the logic part into WMSQNDBService
        protected void btnPutaway_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            var putawayRowList = new List<RowInfoIncomingPutaway>();

            try
            {
                if (gvwOrderLine.Rows.Count <= 0)
                {
                    PopupMsg("No item was found.");
                    return;
                }

                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    gvrow.ForeColor = System.Drawing.Color.Black;

                    #region validation
                    if (!((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                        continue;

                    if (is1Checked == false)
                        is1Checked = true;

                    // --- No quantity was inputted.
                    if (((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value == "" || ((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value == "0")
                    {
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Please enter quantity to putaway.";
                        PopupMsg("Please enter quantity to putaway.");
                        return;
                    }

                    Int64 Orderlineid = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value.ToString());
                    DropDownList ddlLoc = (DropDownList)gvrow.FindControl("ddlLocation");
                    DropDownList ddlStock = (DropDownList)gvrow.FindControl("ddlStockType");
                    DropDownList ddlSubStock = (DropDownList)gvrow.FindControl("ddlSubStockType");
                    HiddenField ddlUOM = (HiddenField)gvrow.FindControl("hdnDefaultUOM");

                    // --- No UOM was selected.
                    if (String.IsNullOrEmpty(ddlUOM.Value) || ddlUOM.Value == "")
                    {
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Please set UOM for this product before you process the transaction";
                        PopupMsg("Please set UOM before you process this transaction");
                        return;
                    }

                    // --- No stock was selected
                    if (string.IsNullOrEmpty(ddlStock.SelectedValue))
                    {
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Please set stock type for this product before you process the transaction";
                        PopupMsg("Please set  stock type before you process this transaction");
                        return;
                    }

                    // --- No location was selected
                    if (ddlLoc.Items.Count <= 0 || ddlLoc.SelectedValue == "")
                    {
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "No location found to putaway.";
                        PopupMsg("No location found to putaway.");
                        return;
                    }
                    #endregion

                    #region construct parameter row info
                    var putawayRow = new RowInfoIncomingPutaway();
                    putawayRow.orderlineID = Orderlineid;
                    putawayRow.putaway = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);
                    putawayRow.UOM = Convert.ToInt32(ddlUOM.Value);
                    putawayRow.locationSelected = Convert.ToInt64(ddlLoc.SelectedValue);

                    if (ddlStock.SelectedValue != "")
                        putawayRow.stockType = Convert.ToInt32(ddlStock.SelectedValue);

                    if (ddlSubStock.Items.Count > 0)
                        if (ddlSubStock.SelectedValue != "")
                            putawayRow.subStockType = Convert.ToInt32(ddlSubStock.SelectedValue);

                    putawayRowList.Add(putawayRow);
                    #endregion
                }

                if (!is1Checked)
                {
                    PopupMsg("Please select the items to be putaway.");
                    return;
                }

                var parameter = new IncomingPutawayParameter();
                parameter.errMsg = "";
                parameter.currentWarehouseID = this.CurrentWarehouseID;
                parameter.loggedInUserID = Convert.ToInt32(Globals.LoggedinUserID());
                parameter.userIdentityName = Convert.ToInt32(User.Identity.Name);
                parameter.auditID = Convert.ToInt64(Session["AuditID"]);
                parameter.putawayRows = putawayRowList.ToArray();
                parameter.inventoryLMID = null;

                isValid = WMSQNDBServiceProxy.IncomingPutawayClick(ref parameter);

                if (!isValid)
                    PopupMsg(parameter.errMsg);
                else
                {
                    var newInventoryList = new Inventory.ListInventory();
                    foreach (string LMID in parameter.inventoryLMID)
                    {
                        var inventory = Inventory.GetInventoryByID(LMID);
                        if (inventory != null)
                            newInventoryList.Add(inventory);
                    }
                    Session["Putawaylist"] = newInventoryList;
                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                    btnPutaway.Visible = gvwOrderLine.Rows.Count > 0;
                    btnPrint.Visible = gvwOrderLine.Rows.Count != 0;
                    btnPutawayLMID.Visible = gvwOrderLine.Rows.Count != 0;
                    btnUnloadList.Visible = gvwOrderLine.Rows.Count != 0;
                    PopupMsg("Items are successfully putaway.");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop_lmid", String.Format(@"window.open('../Reports/PutawayListIncoming.aspx?vikatakavi={0}', 'PutawayReceive{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');", 1, 1), true);
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(ex.Message);
            }
        }
        //     End Revisions -----------------------------------------------------------------


        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    var orderline = e.Row.DataItem as QualityControlPutawayModel;
                    if (orderline == null)
                    {
                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, string.Empty,
                            "orderline is null", Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
                        return;
                    }

                    var rpt = e.Row.FindControl("rptUOM") as Repeater;
                    if (rpt == null)
                    {
                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, string.Empty,
                            "rptUOM is null", Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
                        return;
                    }

                    if (orderline.ProductSupplimentID == null && orderline.SubProductSupplimentID == null)
                    {
                        #region MyRegion

                        if (orderline.OrderLineID == null)
                        {
                            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, string.Empty,
                                "orderline.OrderLineID is null", Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
                        }
                        else
                        {
                            if (orderline.ShipNo != "" && orderline.ShipNo != null)
                                WSTracking.InsertWSTracking(Convert.ToInt64(orderline.OrderLineID), orderline.ShipNo, DateTime.Now, "Error",
                                    "orderline.ProductSupplimentID and orderline.SubProductSupplimentID is null", Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
                            else
                                WSTracking.InsertWSTracking(Convert.ToInt64(orderline.OrderLineID), string.Empty, DateTime.Now, "Error",
                                    "orderline.ProductSupplimentID and orderline.SubProductSupplimentID is null", Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
                        }

                        #endregion
                    }
                    else
                    {
                        #region MyRegion

                        if (orderline.UOMList != null)
                        {
                            rpt.DataSource = orderline.UOMList;
                            rpt.DataBind();
                        }
                        else
                        {
                            WSTracking.InsertWSTracking(Convert.ToInt64(orderline.OrderLineID), orderline.ShipNo, DateTime.Now, "Error",
                                string.Format("ProductSuppliment: {0}, productSuppliment.ProductUOMList is null", orderline.ProductSupplimentID == null ? orderline.SubProductSupplimentID : orderline.ProductSupplimentID), Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
                        }

                        #endregion
                    }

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

                    GetLocationList(ddlStorageType);
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, string.Empty,
                    ex.InnerException.ToString(), Globals.LoggedinUserID().Value, string.Format("QC Putaway Fail. gvwOrderLine_RowDataBound, row index {0}", e.Row.RowIndex));
            }
        }

        private Dictionary<string, DropdownListModelLong[]> locDict = new Dictionary<string, DropdownListModelLong[]>();

        private void GetLocationList(DropDownList sender)
        {
            GridViewRow gvr = (GridViewRow)sender.Parent.Parent.Parent.Parent;
            DropDownList ddlLocation = (DropDownList)gvr.FindControl("ddlLocation");
            ddlLocation.Items.Clear();
            if (ddlStorageType.SelectedValue != "")
            {
                if (locDict.ContainsKey(ddlStorageType.Text))
                {
                    ddlLocation.DataSource = locDict[ddlStorageType.Text];
                    ddlLocation.DataBind();
                }
                else
                {
                    var location = LocationLite.GetLocations(ddlStorageType.SelectedValue, this.CurrentWarehouseID);
                    locDict.Add(ddlStorageType.Text, location);
                    ddlLocation.DataSource = locDict[ddlStorageType.Text];
                    ddlLocation.DataBind();
                }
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

        public string ViewShip1(string OrderlineID)
        {
            return String.Format(@"javascript:PrintBarcode('{0}');", OrderlineID.ToString());
        }

        protected void ddlStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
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
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("Incoming Putaway StorageType change exception. Detail: {0}", ex.Message), Globals.LoggedinUserID().Value, ex.StackTrace + ex.InnerException == null? string.Empty: ex.InnerException.StackTrace);
            }
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            search("NormalSearch");
        }

        protected void btnSearch1_Click(object sender, EventArgs e)
        {
            searchAll();
        }

        private void searchAll()
        {
            search("SearchAll");
        }

        private void search(string searchType) 
        {
            SearchParameters parameter = new SearchParameters();
            List<int> OrderTypeList = new List<int>();
            List<int> SubOrderTypeList = new List<int>();

            try
            {
                OrderTypeList.Add(Convert.ToInt32(OrderType.QC));
                SubOrderTypeList.Add(Convert.ToInt32(SubOrderType.QC));

                
                //parameter.lastSearch = null;
                parameter.productID = null;
                parameter.validCountryCode = null;
                parameter.yearFrom = 0;
                parameter.yearTo = 0;
                parameter.weekFrom = 0;
                parameter.weekTo = 0;
                parameter.shipNo = 0;
                parameter.IRID = null;
                parameter.currentWarehouseID = this.CurrentWarehouseID;
                parameter.courier = null;
                if (searchType == "NormalSearch")
                {
                    parameter.batchNo = txtBatchNo.Text;
                    parameter.lotNo = txtLotNo.Text;
                }
                if (searchType == "SearchAll")
                {
                    parameter.batchNo = null;
                    parameter.lotNo = null;
                }
                parameter.onlyPickShipment = null;
                parameter.userId = null;
                parameter.orderDate = null;                                                                   

                var result = WMSServiceProxy.GetDataFromWebServiceQCPutaway("", false, parameter, Convert.ToByte(OrderStatus.QCCompleted), OrderlineStatus.QCCompleted, OrderTypeList.ToArray(), SubOrderTypeList.ToArray());

                Session["QCPutaway"] = result;
                gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["QCPutawayPageSize"].ToString());

                gvwOrderLine.DataSource = result;
                gvwOrderLine.DataBind();
            }
            catch (Exception ex) 
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, string.Empty,
                    ex.InnerException.ToString(), Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
            }

            HideShow();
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

        protected void btnSearchDate_Click(object sender, EventArgs e)
        {
            OrderHeaderSearchParameter parameter = new OrderHeaderSearchParameter();

            parameter.WarehouseSupplimentID = this.CurrentWarehouseID;
            parameter.StatusID = Convert.ToByte(OrderStatus.QCCompleted);
            parameter.OrderTypeID = Convert.ToInt32(OrderType.QC);
            parameter.SubOrderTypeID = Convert.ToInt32(SubOrderType.QC);

            if (ddlSearch.SelectedValue == "Supplier")
                parameter.CustomerReference = ddlSuppliers.SelectedValue;
            else if (ddlSearch.SelectedValue == "PO No")
                parameter.QNDBOrderNo = txtSearch.Text;
            else if (ddlSearch.SelectedValue == "Transaction ID")
                parameter.OrderNo = txtSearch.Text;
            else if (ddlSearch.SelectedValue == "Document Ref")
                parameter.DocumentReference = txtSearch.Text;
            else if (ddlSearch.SelectedValue == "External Ref")
                parameter.ExternalReference = txtSearch.Text;
            else if (ddlSearch.SelectedValue == "AWB No")
                parameter.ForwardOrderRef = txtSearch.Text;
            else if (ddlSearch.SelectedValue == "Batch No")
                parameter.BatchNo = txtSearch.Text;
            else if (ddlSearch.SelectedValue == "Lot No")
                parameter.LotNo = txtSearch.Text;
            else if (ddlSearch.SelectedValue == "Receive Date") 
            {
                DateTime fromDate = Convert.ToDateTime(txtSearch.Text);
                DateTime toDate = fromDate.AddDays(1).AddMinutes(-1);

                parameter.FromDate = fromDate;
                parameter.ToDate = toDate;
            }

            var result = WMSServiceProxy.GetDataFromWebServiceQCPutawaySearchDate(parameter);

            Session["QCPutaway"] = result;

            gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["QCPutawayPageSize"].ToString());

            gvwOrderLine.DataSource = result;
            gvwOrderLine.DataBind();
            #region Old Version
            //OrderHeader.ListOrderHeader orders = new OrderHeader.ListOrderHeader();
            //if (ddlSearch.SelectedValue == "Supplier")
            //    orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, ddlSuppliers.SelectedValue, null, null, null);
            //else if (ddlSearch.SelectedValue == "PO No")
            //    orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, txtSearch.Text, null, null, null, null, null);
            //else if (ddlSearch.SelectedValue == "Transaction ID")
            //    orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, txtSearch.Text, null, null, null, null);
            //else if (ddlSearch.SelectedValue == "Document Ref")
            //    orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, txtSearch.Text, null, null);
            //else if (ddlSearch.SelectedValue == "External Ref")
            //    orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, null, txtSearch.Text, null);
            //else if (ddlSearch.SelectedValue == "AWB No")
            //    orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, null, null, txtSearch.Text);
            //else if (ddlSearch.SelectedValue == "Batch No")
            //    orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, null, null, null, txtSearch.Text, null);
            //else if (ddlSearch.SelectedValue == "Lot No")
            //    orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, null, null, null, null, txtSearch.Text);


            //else if (ddlSearch.SelectedValue == "Receive Date")
            //{
            //    DateTime fromDate = Convert.ToDateTime(txtSearch.Text);
            //    DateTime toDate = fromDate.AddDays(1).AddMinutes(-1);

            //    orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), fromDate, toDate, null, null, null, null, null, null);
            //}

            //OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            //Hashtable ht = new Hashtable();
            //foreach (OrderHeader order in orders)
            //{
            //    //amend by raymond chiu on 2010-02-08 to remove duplicate
            //    if (ht.ContainsKey(order.OrderHeaderID))
            //    {

            //    }
            //    else
            //    {
            //        ht.Add(order.OrderHeaderID, order.OrderLinesByOrderHeaderID.Length);
            //        foreach (OrderLine line in order.OrderLinesByOrderHeaderID)
            //        {
            //            if (line.Status == OrderlineStatus.QCCompleted.ToString())
            //            {
            //                line.OrderHeaderByOrderHeaderID = order;
            //                orderlines.Add(line);
            //            }
            //        }
            //    }
            //}

            //gvwOrderLine.DataSource = orderlines;
            //gvwOrderLine.DataBind();
            #endregion

            HideShow();

            ChangeSearch();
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

        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["QCPutaway"] == null)
                return;

            var invlist = Session["QCPutaway"] as QualityControlPutawayModel[];

            if (invlist == null)
                return;

            gvwOrderLine.PageIndex = e.NewPageIndex;
            gvwOrderLine.DataSource = invlist;
            gvwOrderLine.DataBind();
        }
    }
}
