using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Text;
using System.Transactions;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using QI;
using QI.BLL.WMS;
using QI.WS;

namespace QI.UI.Admin
{
    public partial class StockReceiveWORefs : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnConfirm.Visible = this.IsInRole(Modules.Stock_Receive_WO_Refs, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProducts.DataSource = products;
                ddlProducts.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();

            }
            base.Page_Load(sender, e);
        }


        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            // Validation to check on the page.--------------------------------------------------------

            if (this.ddlProductCode.SelectedValue == "" || this.ddlProducts.SelectedValue == "")
            {
                PopupMsg("Please select the product code!");
                this.btnConfirm.Visible = true;
                return;
            }

            if (this.ddlStorageType.SelectedValue == "")
            {
                PopupMsg("Please select storage type!");
                this.btnConfirm.Visible = true;
                return;
            }

            if (this.ddlStockType.SelectedValue == "")
            {
                PopupMsg("Please select stock type!");
                this.btnConfirm.Visible = true;
                return;
            }

            DateTime tmpdate;
            if (this.txtExpiryDate.Text.Trim() != "")
            {
                if (!DateTime.TryParseExact(this.txtExpiryDate.Text.Trim(), "dd/MM/yyyy", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None,out tmpdate))
                {
                    PopupMsg("Invalid Date");
                    this.btnConfirm.Visible = true;
                    return;
                }
            }

            Int32 tmpqty;
            if (Int32.TryParse(this.txtQty.Text.Trim(), out tmpqty))
            {
                if (tmpqty <= 0)
                {
                    PopupMsg("Quantity cannot be smaller than zero!");
                    this.btnConfirm.Visible = true;
                    return;
                }
            }
            else
            {
                PopupMsg("Invalid Quantity!");
                this.btnConfirm.Visible = true;
                return;
            }
            
            //---------------------End of Validation----------------------------------------------------
            bool isSuccess = true;
            string TransactionNo = "";
            Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Stock_Receive_WO_Refs));

            OrderHeader newOrder = new OrderHeader(0, seq.SqnceNo.ToString(), seq.SqnceNo.ToString(), Globals.GetDate(), null, Convert.ToInt32(OrderType.StockReceiveWORefs), null, null, null, txtExternal.Text, null,
                false, this.CurrentWarehouseID, null, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.StockReceive_WO_Refs), null, null, null, null);

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

            string ErrMsg = "";
            Inventory.ListInventory inventories = new Inventory.ListInventory();
            ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();

            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(this.ddlProductCode.SelectedValue));

            if (!product.UOM.HasValue)
            {
                ErrMsg = "Please set UOM for this product before you process the transaction";
                PopupMsg(ErrMsg);
                this.btnConfirm.Visible = true;
                return;
            }
            int finalQty = 0;
            Int64 location = -1;

            if (ddlLocation.Items.Count > 0)
            {
                if (ddlLocation.SelectedValue == "")
                {
                    ErrMsg = "No location found to stock in.";
                    PopupMsg(ErrMsg);
                    this.btnConfirm.Visible = true;
                    return;
                }
                else
                {
                    getLocation(product, product.UOM.Value, Convert.ToInt32(this.txtQty.Text), out finalQty, out location, Convert.ToInt64(ddlLocation.SelectedValue) == 0, Convert.ToInt64(ddlLocation.SelectedValue), out ErrMsg);
                }
            }

            if (location == -1)
            {
                ErrMsg = "Cannot find location!";
                PopupMsg(ErrMsg);
                this.btnConfirm.Visible = true;
                return;
            }
            else
            {

                int? stocktype = null, subStocktype = null;
                if (ddlStockType.SelectedValue != "")
                    stocktype = Convert.ToInt32(ddlStockType.SelectedValue);
                if (ddlSubStockType.Items.Count > 0)
                    if (ddlSubStockType.SelectedValue != "")
                        subStocktype = Convert.ToInt32(ddlSubStockType.SelectedValue);


                string LMID = Globals.GetUniqueKey();
                string StorageLoc = WarehouseSuppliment.GetSAPLocation(Convert.ToInt32(this.CurrentWarehouseID));

                orderlines.Add(new OrderLine(0, 0, product.ProductSupplimentID, product.ProductSupplimentID, Convert.ToInt32(this.txtQty.Text),
                    Convert.ToInt32(this.txtQty.Text), Convert.ToInt32(this.txtQty.Text),
                    product.StorageUOM, txtBatchNo.Text, null, OrderlineStatus.QCCompleted.ToString(),
                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null,
                    null, null, null, txtLotNo.Text, String.IsNullOrEmpty(txtExpiryDate.Text) == true ? null : txtExpiryDate.Text,
                    null, LMID, null, null, null, null, null, StorageLoc,null));


                newOrder.OrderLines = orderlines;

                if (orderlines.Count == 0)
                {
                    isSuccess = false;
                    ErrMsg = "No Orderlines addes!";
                    PopupMsg(ErrMsg);
                    this.btnConfirm.Visible = true;
                    return;
                }
                inventories.Add(new Inventory(LMID, product.ProductSupplimentID, finalQty, 0, product.StorageUOM,
                    this.txtBatchNo.Text.Trim(), location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.StockIn.ToString(), this.CurrentWarehouseID,
                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, Convert.ToInt64(Session["AuditID"]), this.txtLotNo.Text.Trim(), null));

                ProductTrans.Add(new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_In), null,
                    this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                if (!String.IsNullOrEmpty(ErrMsg))
                {
                    isSuccess = false;
                }

                if (isSuccess)
                {

                    try
                    {
                        TransManager.BeginTransaction();
                        seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Stock_Receive_WO_Refs));
                        TransactionNo = seq.SqnceNo.ToString();
                        seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                        Sequenceno.UpdateSequenceno(seq);

                        newOrder.OrderNo = TransactionNo;
                        newOrder.QNDBOrderNo = TransactionNo;
                        newOrder.Remarks = txtDocumentReference.Text;
                        Int64 orderheaderid = OrderHeader.InsertOrderHeader(newOrder);

                        OrderLine.ListOrderLine orderlinelist = OrderLine.GetOrderLinesOrderHeaderID(orderheaderid);

                        Int64 orderlineid = orderlinelist[0].OrderLineID;

                        DataSet dsSR = new DataSet();
                        DataTable dtSR = new DataTable();
                        dtSR.Columns.Add("OrderLineID", typeof(Int64));
                        dtSR.Columns.Add("MaterialCode", typeof(string));
                        dtSR.Columns.Add("Plant", typeof(string));
                        dtSR.Columns.Add("Quantity", typeof(decimal));
                        dtSR.Columns.Add("StorageLoc", typeof(string));

                        DataRow drSR = dtSR.NewRow();
                        ProductSuppliment prodtemp = ProductSuppliment.GetProductSupplimentByID(product.ProductSupplimentID);
                        drSR["MaterialCode"] = prodtemp.ProductID.ToString().Trim();
                        drSR["Plant"] = "2101";
                        drSR["Quantity"] = finalQty;
                        drSR["StorageLoc"] = StorageLoc;
                        drSR["OrderLineID"] = orderlineid;

                        dtSR.Rows.Add(drSR);
                        dsSR.Tables.Add(dtSR);
                        // added by raymond chiu on 2010-02-25
                        try
                        {
                            DataSet QNDS = new DataSet();
                            SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                            if (dsSR.Tables[0].Rows.Count > 0)
                            {
                                QNDS = wsSoms.wsProcessGRWORef(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsSR, Convert.ToInt64(Globals.LoggedinUserID()));
                                base.errorlogofSOMS(QNDS);
                            }
                        }
                        catch (Exception ex)
                        {
                            PopupMsg(ex.Message);
                            base.ExceptionError(ex);
                        }



                        foreach (Inventory temp in inventories)
                        {
                            temp.OrderLineID = orderlineid;
                            Inventory.InsertInventory(temp);
                        }

                        foreach (ProductTransaction temp1 in ProductTrans)
                        {
                            temp1.OrderHeaderID = orderheaderid;
                            temp1.TransactionNo = Convert.ToInt64(TransactionNo);
                            ProductTransaction.InsertProductTransaction(temp1);
                        }

                        TransManager.CommitTransaction();
                    }
                    catch (Exception ex)
                    {
                        ErrMsg = ex.Message;
                        TransManager.RoleBackTransaction();
                        isSuccess = false;
                    }
                }

                this.btnConfirm.Visible = true;
                if (!isSuccess)
                {
                    PopupMsg(ErrMsg);
                }
                else
                {
                    PopupMsg("The Product is stocked with transaction no: " + TransactionNo.ToString());
                    ddlProducts.SelectedValue = "";
                    ddlProductCode.SelectedValue = "";

                    ddlLocation.Visible = false;
                    ddlSubStockType.Visible = false;
                    ddlStockType.SelectedIndex = 0;
                    ddlStorageType.SelectedIndex = 0;
                    txtExpiryDate.Text = "";
                    txtBatchNo.Text = "";
                    txtLotNo.Text = "";
                }
            }
        }

            
        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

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

        protected void getLocation(ProductSuppliment product, int UOM, int Qty, out int finalQty, out Int64 location, bool isAutoLocation, Int64 selectedLocation, out string ErrMsg)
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




    }
}
