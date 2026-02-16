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
using System.Text;
using System.Data.Linq;
using QI.BLL.WMS;
using QI.WS;
using QI;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Shipment_returns_Incoming : AdminBasePage
    {
        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);

            btnConfirm.Visible = this.IsInRole(Modules.Return_Shipment, AccessLevel.WriteAccess);
            //var items = Session["ProductDataSet"] as List<ProductXML>;

            //if (items == null)
            //{
            //    //Server.MapPath("~/Attachments/" + oldfilename)                    
            //    using (var sr = new StreamReader(Server.MapPath(ConfigurationManager.AppSettings["XMLFolder"] + @"WMS_ProductSuppliments.xml")))
            //    {
            //        var deserializer = new XmlSerializer(typeof(List<ProductXML>));
            //        items = (List<ProductXML>)deserializer.Deserialize(sr);
            //    }

            //    Session.Add("ProductDataSet", items);
            //}

            //ddlProducts.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProducts.DataBind();

            //ddlProductCode.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode.DataBind();
            var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductDesc") select product;
            ddlProducts.DataSource = productname.AsDataView();
            ddlProducts.DataBind();
            ddlProductCode.DataSource = products.AsDataView();
            ddlProductCode.DataBind();

            //for disable button after click
            PostBackOptions optionsSubmit = new PostBackOptions(btnConfirm);
            btnConfirm.OnClientClick = "disableButtonOnClick(this, '',''); ";
            btnConfirm.OnClientClick += ClientScript.GetPostBackEventReference(optionsSubmit);

            //if (Page.IsPostBack)
            //{
            //    var productlist = (IEnumerable)Session["ddlProducts_DataSource"];
            //    var productcodelist = (IEnumerable)Session["ddlProductCode_DataSource"];

            //    ddlProducts.DataSource = productlist;
            //    ddlProducts.DataBind();
            //    ddlProductCode.DataSource = productcodelist;
            //    ddlProductCode.DataBind();

            //    ddlProducts.SelectedValue = Request[ddlProducts.UniqueID];
            //    ddlProductCode.SelectedValue = Request[ddlProductCode.UniqueID];
            //}
            //else
            //{
            //    //Product Binding
            //    var products = ProductSuppliment.GetProductSupplimentFilteredList();

            //    var productlist = (from product in products.Tables[0].AsEnumerable()
            //                       select new
            //                       {
            //                           DefaultLookUpText = product.Field<string>("DefaultLookUpText")
            //                           ,
            //                           ProductSupplimentID = product.Field<long>("ProductSupplimentID")
            //                       }).OrderBy(t => t.DefaultLookUpText).AsEnumerable();
            //    var productcodelist = (from product in products.Tables[0].AsEnumerable()
            //                           select new
            //                           {
            //                               ProductID = product.Field<string>("ProductID"),
            //                               ProductSupplimentID = product.Field<long>("ProductSupplimentID")
            //                           }).OrderBy(t => t.ProductID).AsEnumerable();

            //    Session["ddlProducts_DataSource"] = productlist;
            //    Session["ddlProductCode_DataSource"] = productcodelist;

            //    ddlProducts.DataSource = productlist;
            //    ddlProducts.DataBind();
            //    ddlProductCode.DataSource = productcodelist;
            //    ddlProductCode.DataBind();
            //}
        }

        #endregion

        #region Dropdown list Events

        protected void ddlStorageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlStorageType = (DropDownList)sender;
            ddlLocation.Items.Clear();
            if (ddlStorageType.SelectedValue != "")
            {
                ddlLocation.DataSource = Location.GetLocationsStorageTypeID(Convert.ToInt32(ddlStorageType.SelectedValue), this.CurrentWarehouseID);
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

        protected void ddlStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlStockType = (DropDownList)sender;
            ddlSubStockType.Items.Clear();
            if (ddlStockType.SelectedValue != "")
            {
                StockType.ListStockType substocktype = StockType.GetStockTypesParentID(Convert.ToInt32(((DropDownList)sender).SelectedValue));
                ddlSubStockType.DataSource = substocktype;
                ddlSubStockType.DataBind();
            }
            if (ddlSubStockType.Items.Count > 0)
                ddlSubStockType.Visible = true;
            else
                ddlSubStockType.Visible = false;

        }

        #endregion

        #region Button Events

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {

                GridViewExportUtil.Export("PO List", gvwOrderHeader);
            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            string msg = "";
            bool popWMSmsg = true;

            //if (txtPONo.Text != "" && GetddlProducts() != "")
            //Changed by NLT November 23 2010 WMS TASK no 2
            if (txtPONo.Text != "")
            {
                //OrderLine orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), Convert.ToInt64(GetddlProducts()), Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);
                //OrderLine orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);
                //Modified by Greg Reyes to accomodate IRID Searching Ship No.
                OrderLine orderline = null;

                var prodsupp = GetDropDownListValue(ddlProducts) == "0" ? (long?)null : Convert.ToInt64(GetDropDownListValue(ddlProducts));

                orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), prodsupp, Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Delivered), this.txtIRID.Text, this.CurrentWarehouseID);

                #region SAP Order

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), prodsupp, Convert.ToInt32(OrderType.Y105), Convert.ToByte(OrderStatus.Delivered), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), prodsupp, Convert.ToInt32(OrderType.NES), Convert.ToByte(OrderStatus.Delivered), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), prodsupp, Convert.ToInt32(OrderType.Y104), Convert.ToByte(OrderStatus.Delivered), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), prodsupp, Convert.ToInt32(OrderType.Y1F1), Convert.ToByte(OrderStatus.Delivered), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), prodsupp, Convert.ToInt32(OrderType.Y1F2), Convert.ToByte(OrderStatus.Delivered), this.txtIRID.Text, this.CurrentWarehouseID);

                #endregion

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), prodsupp, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Delivered), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), prodsupp, Convert.ToInt32(OrderType.Stockiest), Convert.ToByte(OrderStatus.Delivered), this.txtIRID.Text, this.CurrentWarehouseID);


                if (orderline == null)
                {
                    if (chkISM.Checked)
                    {
                        if (GetShipInfoFromWS(out msg))
                        {
                            orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), Convert.ToInt64(GetddlProducts()), Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);
                        }
                        else
                            popWMSmsg = false;
                    }

                }
                else
                {
                    if (Convert.ToInt32(orderline.OrderHeaderByOrderHeaderID.SubOrderType) == Convert.ToInt32(SubOrderType.StockTransferOut))
                        orderline = null;
                    else if (Convert.ToByte(orderline.OrderHeaderByOrderHeaderID.Status) != Convert.ToByte(OrderStatus.Delivered))
                        orderline = null;
                }


                if (orderline != null)
                {
                    OrderHeader.ListOrderHeader orders = new OrderHeader.ListOrderHeader();
                    OrderHeader orderheader = orderline.OrderHeaderByOrderHeaderID;
                    OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
                    orderlines.Add(orderline);
                    orderheader.OrderLinesByOrderHeaderID = orderlines;
                    orders.Add(orderheader);

                    gvwOrderHeader.DataSource = orders;
                    gvwOrderHeader.DataBind();
                    btnConfirm.Visible = true;
                    divRemarks.Visible = true;
                }
                else
                {
                    btnConfirm.Visible = false;
                    divRemarks.Visible = false;
                    if (popWMSmsg)
                        PopupMsg("Shipment #" + txtPONo.Text + " not available / Delivered.");
                    else
                        PopupMsg(msg);

                }
            }

            InitControls();
        }

        private void InitControls()
        {
            ddlStorageType.DataSource = QI.BLL.WMS.StorageType.GetStorageTypes();
            ddlStorageType.DataBind();

            if (ddlStorageType.Items.Count > 0)
            {
                ddlStorageType.SelectedValue = "2";
                ddlLocation.Visible = true;
                ddlLocation.DataSource = Location.GetLocationsStorageTypeID(Convert.ToInt32(ddlStorageType.SelectedValue), this.CurrentWarehouseID);
                ddlLocation.DataBind();

                if (ddlLocation.Items.Count > 0)
                    ddlLocation.Items.Insert(0, new ListItem("Auto Location", "0"));
                else
                    ddlLocation.Items.Insert(0, new ListItem("Not Available", ""));
            }
            else
            {
                ddlLocation.Visible = false;
            }

            ddlStockType.DataSource = QI.BLL.WMS.StockType.GetStockTypes();
            ddlStockType.DataBind();

            if (ddlStockType.Items.Count > 0)
                ddlStockType.SelectedValue = "6";
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            #region DataSet for soms web service call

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

            DataSet dsSOReturn = new DataSet();
            DataTable dtSOReturn = new DataTable();
            dtSOReturn.Columns.Add("ShipNo", typeof(string));

            #endregion

            string errorMessage = string.Empty;

            //QI.WS.WMSWebService ws = new QI.WS.WMSWebService();

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            Inventory.ListInventory inventories = new Inventory.ListInventory();
            ProductTransaction.ListProductTransaction productTrans = new ProductTransaction.ListProductTransaction();

            if (gvwOrderHeader.Rows.Count == 0)
                return;

            bool isSuccess = true;
            string msg = "Shipment not returned.";

            long orderid = Convert.ToInt64(gvwOrderHeader.DataKeys[0].Value);
            OrderHeader orderHeader = OrderHeader.GetOrderHeaderByID(orderid);

            #region Validation Rules

            if ((byte)orderHeader.Status == (byte)OrderStatus.Returned)
            {
                msg = "Shipment already returned by another user.";
                PopupMsg(msg);
                return;
            }

            if (ddlLocation.Items.Count > 0 && ddlLocation.SelectedValue.Trim() == string.Empty)
            {
                msg = "No location found to putaway.";
                PopupMsg(msg);
                return;
            }

            foreach (OrderLine orderline in orderHeader.OrderLinesByOrderHeaderID)
            {
                if (!orderline.ProductSupplimentBySubProductSupplimentID.UOM.HasValue)
                {
                    msg = "Please set UOM for this product before you process the transaction";
                    PopupMsg(msg);
                    return;
                }
            }

            #endregion

            int isWMSSO = Convert.ToInt32(orderHeader.SubOrderType) == Convert.ToInt32(SubOrderType.StockTransferOut) ? 1 : 0;

            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

            OrderHeader newOrder = new OrderHeader(0, "", orderHeader.QNDBOrderNo, Globals.GetDate(), null, Convert.ToInt32(OrderType.PO), isWMSSO.ToString(), orderHeader.CustomerReference, orderHeader.DocumentReference, txtExternal.Text, orderHeader.ForwardOrderRef,
                orderHeader.IsBOM, this.CurrentWarehouseID, orderHeader.OrderHeaderID, Convert.ToByte(OrderStatus.Received), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.ShipmentReturn), null, null, orderHeader.PONo, orderHeader.PODocType);

            foreach (OrderLine orderline in orderHeader.OrderLinesByOrderHeaderID)
            {
                
                int wsResult = WMSWebService.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(orderline.ShipNo),
                    orderline.ProductSupplimentBySubProductSupplimentID.ProductID, txtDocumentReference.Text, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                //int wsResult = ws.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(orderline.ShipNo),
                //    orderline.ProductSupplimentBySubProductSupplimentID.ProductID, txtDocumentReference.Text, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                //int Ret = Ret = ws.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(orderline.ShipNo), orderline.ProductSupplimentBySubProductSupplimentID.ProductID, txtDocumentReference.Text, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());

                if (wsResult != 0)
                {
                    isSuccess = false;
                    WSTracking.InsertWSTracking(orderline.OrderLineID, orderline.ShipNo.ToString(), DateTime.Now, "ERROR",
                        string.Format("Shipno: {0} returns {1} from wms web service", orderline.ShipNo, wsResult), Globals.LoggedinUserID(), "ShipmentReturn");
                    msg = ErrMsg(wsResult);
                    return;
                }

                int finalQty = 0;
                long location = -1;

                GetLocation(orderline.ProductSupplimentBySubProductSupplimentID, orderline.ProductSupplimentBySubProductSupplimentID.UOM.Value,
                    orderline.SubQuantity.Value, out finalQty, out location, Convert.ToInt64(ddlLocation.SelectedValue) == 0, Convert.ToInt64(ddlLocation.SelectedValue), out errorMessage);
                if (location == -1)
                    break;


                int? stocktype = null, subStocktype = null;

                if (ddlStockType.SelectedValue != "")
                    stocktype = Convert.ToInt32(ddlStockType.SelectedValue);

                if (ddlSubStockType.Items.Count > 0 && ddlSubStockType.SelectedValue != "")
                    subStocktype = Convert.ToInt32(ddlSubStockType.SelectedValue);

                string LMID = Globals.GetUniqueKey();
                orderline.LMID1 = LMID;

                inventories.Add(new Inventory(LMID, orderline.SubProductSupplimentID, 0, finalQty, orderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                    orderline.BatchNo, location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.Received_QCZone.ToString(), this.CurrentWarehouseID,
                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), orderline.LotNo, null));

                productTrans.Add(new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Received), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));


                orderlines.Add(new OrderLine(0, 0, orderline.ProductSupplimentID.HasValue ? orderline.ProductSupplimentID : orderline.SubProductSupplimentID, orderline.SubProductSupplimentID, orderline.Quantity.HasValue ? orderline.Quantity : orderline.SubQuantity, orderline.SubQuantity,
                  null, orderline.SUOM, txtBatchNo.Text, null, OrderlineStatus.Received.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, null, orderline.ShipNo, null, txtLotNo.Text, String.IsNullOrEmpty(txtExpiryDate.Text) == true ? null : txtExpiryDate.Text, null, LMID, orderline.PONo, orderline.ItemNoOfPO, orderline.IsDelete, orderline.ItemCat, orderline.AccCategory, orderline.StorageLoc, null));
            }

            newOrder.OrderLines = orderlines;

            if (orderlines.Count == 0)
                isSuccess = false;

            if (!String.IsNullOrEmpty(errorMessage))
            {
                isSuccess = false;
                msg = errorMessage;
            }

            if (isSuccess)
            {

                /////using (TransactionScope scope = new TransactionScope())
                /////{
                try
                {
                    TransManager.BeginTransaction();

                    Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.ReturnShipment));
                    string TransactionNo = seq.SqnceNo.ToString();
                    seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                    Sequenceno.UpdateSequenceno(seq);

                    newOrder.OrderNo = TransactionNo;
                    newOrder.Remarks = txtDocumentReference.Text;
                    OrderHeader.InsertOrderHeader(newOrder);

                    // added by raymond chiu on 2010-02-25
                    foreach (Inventory temp in inventories)
                    {
                        Inventory.InsertInventory(temp);
                    }

                    foreach (ProductTransaction temp1 in productTrans)
                    {
                        ProductTransaction.InsertProductTransaction(temp1);
                    }

                    foreach (OrderLine orderline in orderHeader.OrderLinesByOrderHeaderID)
                    {
                        orderline.Status = OrderlineStatus.Returned.ToString();
                        orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        orderline.UpdatedDate = Globals.GetDate();
                        OrderLine.UpdateOrderLine(orderline);


                        DataRow dr = dtGIReturn.NewRow();
                        dr["OrderLineID"] = orderline.OrderLineID;
                        dr["ReturnSalesOrderNo"] = orderHeader.OrderNo.ToString();
                        dr["SalesOrderMaterialNo"] = "1";
                        ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline.SubProductSupplimentID));
                        dr["MaterialCode"] = Convert.ToInt64(prod.ProductID);
                        dr["Quantity"] = orderline.SubQuantity;
                        dr["StorageLoc"] = orderline.StorageLoc;
                        dr["SOMSShipmentNo"] = orderline.ShipNo.ToString();
                        dr["AWBNo"] = "";
                        dr["UnitOfMesurement"] = "";
                        dtGIReturn.Rows.Add(dr);
                        //OrderLine.InsertSAP_GoodsIssue_Return("651", long.Parse(orderline.OrderHeaderByOrderHeaderID.OrderNo.ToString()), long.Parse(orderline.OrderHeaderID.ToString()), long.Parse(orderline.OrderLineID.ToString()), long.Parse(orderline.ProductSupplimentBySubProductSupplimentID.ProductID.ToString()), orderline.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText.ToString(), long.Parse(orderline.SubProductSupplimentID.ToString()), long.Parse(orderline.SubQuantity.ToString()), orderline.StorageLoc);
                        DataRow dr1 = dtSOReturn.NewRow();
                        dr1["ShipNo"] = orderline.ShipNo.ToString();
                        dtSOReturn.Rows.Add(dr1);
                    }

                    //order.Remarks = txtDocumentReference.Text;
                    orderHeader.Status = Convert.ToByte(OrderStatus.Returned);
                    orderHeader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                    orderHeader.UpatedDate = Globals.GetDate();

                    OrderHeader.UpdateOrderHeader(orderHeader);

                    TransManager.CommitTransaction();
                }
                catch
                {
                    TransManager.RoleBackTransaction();
                }
                ///// scope.Complete();
                isSuccess = true;
                ///// }
            }



            dsGIReturn.Tables.Add(dtGIReturn);
            dsSOReturn.Tables.Add(dtSOReturn);
            try
            {
                DataSet QNDS = new DataSet();
                DataSet QNDS1 = new DataSet();

                (new SOMSWebService.SOMSService()).wsProcessGIReturnFromCustAsync(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIReturn, Convert.ToInt64(Globals.LoggedinUserID()));

                //if (dsSOReturn.Tables[0].Rows.Count > 0)
                //{
                //    //QNDS1 = wsSoms.wsProcessShipmentReturn(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsSOReturn, Convert.ToInt64(Globals.LoggedinUserID()));
                //    //base.errorlogofSOMS(QNDS1);
                //}

                //if (dsGIReturn.Tables[0].Rows.Count > 0)
                //{                    
                //    base.errorlogofSOMS(QNDS);
                //}
            }
            catch (Exception ex)
            {
                PopupMsg(ex.Message);
                base.ExceptionError(ex);
            }



            if (isSuccess)
            {
                gvwOrderHeader.DataBind();
                txtPONo.Text = "";
                txtDocumentReference.Text = "";
                ddlProducts.SelectedValue = "0";


                ddlLocation.Visible = false;
                ddlSubStockType.Visible = false;
                ddlStockType.SelectedIndex = 0;
                ddlStorageType.SelectedIndex = 0;
                txtExpiryDate.Text = "";
                txtBatchNo.Text = "";
                txtLotNo.Text = "";
                divRemarks.Visible = false;
                btnConfirm.Visible = false;


                PopupMsg("Shipment updated successfully.");
            }
            else
                PopupMsg(msg);


        }

        #endregion

        #region Grid Events

        protected void gvwOrderHeader_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.DataItem != null)
                {
                    OrderHeader order = (OrderHeader)e.Row.DataItem as OrderHeader;
                    GridView gdv = (GridView)e.Row.FindControl("gvwOrderLine");
                    gdv.DataSource = order.OrderLinesByOrderHeaderID;
                    gdv.DataBind();
                }
            }
        }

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

        #region Business Logic Handler

        private string GetddlProducts()
        {
            return Request[ddlProducts.UniqueID];
        }

        private string GetddlProductCode()
        {
            return Request[ddlProductCode.UniqueID];
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        private void GetLocation(ProductSuppliment product, int UOM, int Qty, out int finalQty, out Int64 location, bool isAutoLocation, Int64 selectedLocation, out string ErrMsg)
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

        private string ErrMsg(int retValue)
        {
            string emsg = "Success";
            if (retValue == 100)
                emsg = "Invalid Password";

            if (retValue == 101)
                emsg = "Invalid Shipno";

            if (retValue == 102)
                emsg = "Invalid Status";

            if (retValue == 103)
                emsg = "Invalid Prodcode";

            if (retValue == 104)
                emsg = "Invalid warehouse";

            return emsg;

        }

        private bool GetShipInfoFromWS(out string msg)
        {
            bool ret = false;
            DataSet ds = new DataSet();
            msg = "";

            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
            //WMSWebService wmsservice = new WMSWebService();

            ProductSuppliment productSuppl = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(GetddlProducts()));

            if (productSuppl != null)
                ds = WMSWebService.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), productSuppl.ProductID, "", 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), "", "Shipments To TCO", Convert.ToInt32(warehouse.WarehouseID), string.Empty);
                //ds = wmsservice.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), productSuppl.ProductID, "", 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), "", "Shipments To TCO", Convert.ToInt32(warehouse.WarehouseID), string.Empty);

            if (ds != null)
            {
                try
                {
                    // new code goes here                
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Columns.Count > 1)
                        {
                            OrderLine.ListOrderLine orderlineDS = new OrderLine.ListOrderLine();
                            /////using (TransactionScope scope = new TransactionScope())
                            /////{
                            TransManager.BeginTransaction();
                            int orderIndex = 1;
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                ProductSuppliment productMain = null;
                                ProductSuppliment productSub = null;

                                if (dr["ComboProdCode"] != DBNull.Value)
                                {
                                    if (!String.IsNullOrEmpty(dr["ComboProdCode"].ToString()))
                                    {
                                        productMain = ProductSuppliment.GetProductSupplimentByCode(dr["ComboProdCode"].ToString());
                                    }
                                }

                                productSub = ProductSuppliment.GetProductSupplimentByCode(dr["ProdCode"].ToString());

                                if (productSub != null)
                                {
                                    if (!productSub.StorageUOM.HasValue)
                                    {
                                        msg = "Please set UOM for the Product : " + productSub.ProductName + "(" + productSub.ProductID + ").<br>** You can not receive SOs until you setup UOM for the products, which involved in SO.<br>You can view the result received from the ISM service at the bottom of this page.<br><br> Below SOs are displayed from Warehouse Management System.";
                                        return false;
                                    }
                                    else
                                    {
                                        int Qty = 1;

                                        if (dr["Quantity"] != DBNull.Value)
                                            Qty = Convert.ToInt32(dr["Quantity"]);

                                        string countryCode = null;
                                        if (dr["Country"] != DBNull.Value)
                                            if (dr["Country"] != null)
                                                countryCode = QI.BLL.Inventory.ValidCountry.GetCountryCode(dr["Country"].ToString());
                                        string IRID = null;
                                        if (dr["IRID"] != DBNull.Value)
                                            IRID = dr["IRID"].ToString();

                                        StringBuilder address = new StringBuilder();
                                        if (dr["IRName"] != DBNull.Value)
                                            address.Append(dr["IRName"].ToString());

                                        if (dr["IRID"] != DBNull.Value)
                                            address.Append("(" + dr["IRID"].ToString() + ")");

                                        if (dr["Addr1"] != DBNull.Value)
                                            address.Append("<br> Address1: " + dr["Addr1"].ToString());

                                        if (dr["Addr2"] != DBNull.Value)
                                            address.Append("<br> Address2: " + dr["Addr2"].ToString());

                                        if (dr["City"] != DBNull.Value)
                                            address.Append("<br> City: " + dr["City"].ToString());

                                        if (dr["ZipCode"] != DBNull.Value)
                                            address.Append("<br> ZipCode: " + dr["ZipCode"].ToString());

                                        if (dr["State"] != DBNull.Value)
                                            address.Append("<br> State: " + dr["State"].ToString());

                                        if (dr["Country"] != DBNull.Value)
                                            address.Append("<br> Country: " + dr["Country"].ToString());

                                        if (productMain != null)
                                        {
                                            //   ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
                                            orderlineDS.Add(new OrderLine(orderIndex, 1, productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dr["Year"]).ToString(), Convert.ToInt16(dr["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dr["OrderNum"].ToString(), Convert.ToDecimal(dr["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null));
                                            orderIndex = +1;
                                        }
                                        else
                                        {
                                            // ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
                                            orderlineDS.Add(new OrderLine(orderIndex, 1, null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dr["Year"]).ToString(), Convert.ToInt16(dr["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dr["OrderNum"].ToString(), Convert.ToDecimal(dr["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null));
                                            orderIndex = +1;
                                        }
                                    }
                                }
                            }
                            /////if (isSuccess)
                            /////    scope.Complete();
                            /////}

                            if (orderlineDS.Count > 0)
                            {
                                OrderLine order = orderlineDS[0];
                                OrderLine.InsertQNDBSO2WMS(order.Remarks, Globals.GetDate(), Convert.ToInt64(User.Identity.Name), order.SubProductSupplimentID, order.Quantity, order.SubQuantity, order.PutAwayQuantity, order.SUOM, OrderlineStatus.Delivered.ToString(), order.ShipNo, this.CurrentWarehouseID, Convert.ToInt16(order.BatchNo), Convert.ToInt16(order.LineInfo), Convert.ToInt32(SubOrderType.SO), order.LMID, order.LMID1, order.Description, "Shipments To TCO", Convert.ToByte(OrderStatus.Delivered), null, null, null, null);
                                TransManager.CommitTransaction();
                                ret = true;
                            }
                            else
                            {
                                TransManager.RoleBackTransaction();
                                msg = "Webservice : Shipment details not found.";
                            }

                        }
                        else
                        {
                            msg = "Webservice :" + ds.Tables[0].Rows[0][0].ToString();
                        }
                    }
                    else
                        msg = "Webservice : Shipment details not found.";
                }
                catch (Exception ex)
                {
                    if (msg == "")
                        msg = ex.Message;
                    TransManager.RoleBackTransaction();
                }
            }
            else
                msg = "Webservice : Shipment details not found.";

            return ret;
        }

        #endregion

        #region OLD Confirm Code
        /*
        protected void btnConfirm_Click(object sender, EventArgs e)
        {

            bool isSuccess = false;
            string msg = "Shipment not returned.";
            if (gvwOrderHeader.Rows.Count > 0)
            {
                Int64 orderid = Convert.ToInt64(gvwOrderHeader.DataKeys[0].Value);
                OrderHeader order = OrderHeader.GetOrderHeaderByID(orderid);

                if ((byte)order.Status != (byte)OrderStatus.Returned)
                {
                    int isWMSSO = 0;
                    if (Convert.ToInt32(order.SubOrderType) == Convert.ToInt32(SubOrderType.StockTransferOut))
                        isWMSSO = 1;

                    OrderHeader newOrder = new OrderHeader(0, "", order.QNDBOrderNo, Globals.GetDate(), null, Convert.ToInt32(OrderType.PO), isWMSSO.ToString(), order.CustomerReference, order.DocumentReference, null, order.ForwardOrderRef,
                        order.IsBOM, this.CurrentWarehouseID, order.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.ShipmentReturn), null, null);

                    OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

                    foreach (OrderLine orderline in order.OrderLinesByOrderHeaderID)
                    {
                        orderlines.Add(new OrderLine(0, 0, orderline.ProductSupplimentID.HasValue ? orderline.ProductSupplimentID : orderline.SubProductSupplimentID, orderline.SubProductSupplimentID, orderline.Quantity.HasValue ? orderline.Quantity : orderline.SubQuantity, orderline.SubQuantity,
                            null, orderline.SUOM, orderline.BatchNo, null, null, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, null, orderline.ShipNo, null, null, null, null, null));

                    }

                    newOrder.OrderLines = orderlines;

                    /////using (TransactionScope scope = new TransactionScope())
                    /////{
                    try
                    {
                        TransManager.BeginTransaction();

                        Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.ReturnShipment));
                        string TransactionNo = seq.SqnceNo.ToString();
                        seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                        Sequenceno.UpdateSequenceno(seq);

                        newOrder.OrderNo = TransactionNo;
                        newOrder.Remarks = txtDocumentReference.Text;
                        OrderHeader.InsertOrderHeader(newOrder);

                        foreach (OrderLine orderline in order.OrderLinesByOrderHeaderID)
                        {
                            orderline.Status = OrderlineStatus.Returned.ToString();
                            orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            orderline.UpdatedDate = Globals.GetDate();
                            OrderLine.UpdateOrderLine(orderline);
                        }

                        order.Remarks = txtDocumentReference.Text;
                        order.Status = Convert.ToByte(OrderStatus.Returned);
                        order.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        order.UpatedDate = Globals.GetDate();

                        OrderHeader.UpdateOrderHeader(order);

                        TransManager.CommitTransaction();
                    }
                    catch
                    {
                        TransManager.RoleBackTransaction();
                    }
                    ///// scope.Complete();
                    isSuccess = true;
                    ///// }
                }
                else
                {
                    isSuccess = false;
                    msg = "Shipment already returned by another user.";
                }
            }

            if (isSuccess)
            {
                gvwOrderHeader.DataBind();
                txtPONo.Text = "";
                txtDocumentReference.Text = "";
                ddlProducts.SelectedValue = "";

                PopupMsg("Shipment updated successfully.");
            }
            else
                PopupMsg(msg);


        }
        */
        #endregion
    }
}
