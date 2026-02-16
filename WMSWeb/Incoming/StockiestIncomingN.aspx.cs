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
using QI;
using System.Collections.Generic;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_Putway : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                OrderHeader.ListOrderHeader orders = new OrderHeader.ListOrderHeader();
                orders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.StockTransferIn), null, null, null, null, null, null, null, null));
                OrderLine.ListOrderLine wmsorderlines = new OrderLine.ListOrderLine();


                foreach (OrderHeader order in orders)
                {

                    foreach (OrderLine orderline in order.OrderLinesByOrderHeaderID)
                    {
                        orderline.OrderHeaderByOrderHeaderID = order;
                        wmsorderlines.Add(orderline);
                    }

                }
                Session["DataSource"] = wmsorderlines;
                gvwOrderLine.PageSize = Convert.ToInt32( ConfigurationManager.AppSettings["InvTransferredStockPageSize"]);
                gvwOrderLine.DataSource = wmsorderlines;
                gvwOrderLine.DataBind();
                

                HideShow();
            }
            btnPutaway.Visible = this.IsInRole(Modules.Stockiest_Repoffice_Incoming, AccessLevel.WriteAccess);
            base.Page_Load(sender, e);
        }

        private void HideShow()
        {
            gvwOrderLine.SelectedIndex = -1;
            btnPutaway.Visible = gvwOrderLine.Rows.Count > 0;
            btnPrint.Visible = gvwOrderLine.Rows.Count != 0;
            btnPutawayLMID.Visible = gvwOrderLine.Rows.Count != 0;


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


        protected void btnPutaway_Click(object sender, EventArgs e)
        {
            bool isChecked = false;
            bool isQtyEntered = false;
            bool isValid = true;
            string ErrMsg = "";


            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            Inventory.ListInventory inventories = new Inventory.ListInventory();
            ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();

            if (gvwOrderLine.Rows.Count > 0)
            {

                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    gvrow.ForeColor = System.Drawing.Color.Black;
                    gvrow.ToolTip = "";
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                    {
                        if (!isChecked)
                            isChecked = true;
                        if (((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "" && ((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "0")
                        {
                            if (!isQtyEntered)
                                isQtyEntered = true;

                            DropDownList ddlStock = (DropDownList)gvrow.FindControl("ddlStockType");
                            DropDownList ddlSubStock = (DropDownList)gvrow.FindControl("ddlSubStockType");

                            int stocktype;
                            int? subStocktype = null;
                            if (string.IsNullOrEmpty(ddlStock.SelectedValue))
                            {
                                isValid = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Please set stocktype before you process the transaction";
                                ErrMsg = "Please set stocktype before you process this transaction";
                                break;
                            }
                            else
                                stocktype = Convert.ToInt32(ddlStock.SelectedValue);

                            if (ddlSubStock.Items.Count > 0 && ddlSubStock.SelectedValue != "")
                                subStocktype = Convert.ToInt32(ddlSubStock.SelectedValue);

                            Int64 Orderlineid = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value.ToString());
                            DropDownList ddlLoc = (DropDownList)gvrow.FindControl("ddlLocation");
                            HiddenField ddlUOM = (HiddenField)gvrow.FindControl("hdnDefaultUOM");

                            OrderLine orderline = OrderLine.GetOrderLineByID(Orderlineid);

                            int putaway = 0;
                            putaway = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);

                            if (String.IsNullOrEmpty(ddlUOM.Value) || ddlUOM.Value == "")
                            {
                                isValid = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Please set UOM for this product before you process the transaction";

                                ErrMsg = "Please set UOM before you process this transaction";
                                break;
                            }

                            // int finalQty = 0;
                            int finalQty = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);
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
                                    getLocation(orderline.ProductSupplimentBySubProductSupplimentID, Convert.ToInt32(ddlUOM.Value), putaway, out finalQty, out location, Convert.ToInt64(ddlLoc.SelectedValue) == 0, Convert.ToInt64(ddlLoc.SelectedValue), out ErrMsg);
                                    //location = Convert.ToInt64(ddlLoc.SelectedValue);
                                }
                            }

                            if (location == -1)
                            {
                                isValid = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = ErrMsg;
                                HideShow();
                                break;
                            }

                            if ((int)orderline.SubQuantity < finalQty)
                            {
                                isValid = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Putaway Quantity can not be more than " + String.Format("{0} units. (You have entered {1} Units as a Putaway Quantity.)", (int)orderline.SubQuantity - (int)orderline.PutAwayQuantity, finalQty) + ".";
                                ErrMsg = "Putaway Quantity can not be more than " + String.Format("{0} (You have entered {1} as a Putaway Quantity.)", (int)orderline.SubQuantity - (int)orderline.PutAwayQuantity, finalQty) + ".";
                                HideShow();
                                break;
                            }
                            else
                            {
                                orderline.ParentID = finalQty;
                            }

                            orderline.ReceivedQty = gvrow.RowIndex;
                            orderline.Status = OrderlineStatus.Putaway.ToString();
                            orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            orderline.UpdatedDate = Globals.GetDate();

                            string LMID = Globals.GetUniqueKey();
                            orderline.LMID = LMID;

                            orderlines.Add(orderline);

                            //orderline.Remarks = null;

                            Int64? fromloc = null;



                            DateTime? expiryDate = null;
                            if (((TextBox)gvrow.FindControl("txtExpiryDate")).Text != "")
                            {
                                expiryDate = DateTime.Parse(((TextBox)gvrow.FindControl("txtExpiryDate")).Text);
                            }

                            inventories.Add(new Inventory(LMID, orderline.SubProductSupplimentID, finalQty, 0, orderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                                ((TextBox)gvrow.FindControl("txtBatchNo")).Text, location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.StockIn.ToString(), this.CurrentWarehouseID,
                                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), ((TextBox)gvrow.FindControl("txtLotNo")).Text, expiryDate));

                            var productTran = new ProductTransaction();
                            productTran.FromLocation = fromloc;
                            productTran.IsStockTake = 0;
                            productTran.LMID = LMID;
                            productTran.OrderHeaderID = orderline.OrderHeaderID;
                            productTran.OrderLineID = orderline.OrderLineID;
                            productTran.Quantity = finalQty;
                            productTran.Remark = string.Empty;
                            productTran.ToLocation = location;
                            productTran.TransactionDate = DateTime.Now;
                            productTran.TransTypeID = Convert.ToInt32(TransactionType.Stock_In);
                            productTran.UpdatedBy = Globals.LoggedinUserID().Value;
                            productTran.UpdatedDate = DateTime.Now;
                            productTran.WarehouseSupplimentID = CurrentWarehouseID;
                            ProductTrans.Add(productTran);
                            //ProductTrans.Add(new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), fromloc, location, Convert.ToInt32(TransactionType.Stock_In), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));


                            ((CheckBox)gvrow.FindControl("chkCheck")).Checked = false;
                            ((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value = "0";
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

            if (!isValid)
            {
                PopupMsg(ErrMsg);
            }
            else if (!isChecked && !isQtyEntered)
            {
                PopupMsg("Please select the items to be putaway.");
            }
            else if (isChecked && !isQtyEntered)
            {
                PopupMsg("Please enter quantity to putaway.");
            }
            else if (isValid)
            {
                /////using (TransactionScope scope = new TransactionScope())
                /////{
                try
                {
                    TransManager.BeginTransaction();

                    foreach (OrderLine order in orderlines)
                    {
                        ////string LMID = Globals.GetUniqueKey();

                        OrderLine.UpdateOrderLine(order.OrderLineID, Convert.ToInt32(order.ParentID), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                        //OrderLine.UpdateOrderLine(orderline);

                        //report purpose
                        order.PutAwayQuantity = Convert.ToInt32(order.ParentID);
                        gvwOrderLine.Rows[order.ReceivedQty].ToolTip = " Stock received successfully";
                        gvwOrderLine.Rows[order.ReceivedQty].Enabled = false;
                        gvwOrderLine.Rows[order.ReceivedQty].ForeColor = System.Drawing.Color.Red;

                        ////order.Status = LMID;
                        if ((int)order.PutAwayQuantity == (int)order.SubQuantity)
                        {
                            OrderLine.UpdateOrderLine(order.OrderLineID, OrderlineStatus.Putaway.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                        }

                        if (OrderHeader.IsOrderCompleted(order.OrderHeaderID.Value, OrderlineStatus.Putaway))
                        {
                            OrderHeader.UpdateOrderHeader(order.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                        }
                    }

                    foreach (Inventory inv in inventories)
                    {
                        Inventory.InsertInventory(inv);
                        //OrderLine order = OrderLine.GetOrderLineByID(long.Parse(inv.OrderLineID.ToString()));
                        //ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(long.Parse(inv.ProductSupplimentID.ToString()));
                        //OrderLine.InsertSAP_GoodsReceive_NormalPO("101", "A01", "R01", long.Parse(order.PONo.ToString()),
                        //    order.OrderHeaderID, order.OrderLineID, long.Parse(prod.ProductID.ToString()), prod.ProductSupplimentID,
                        //    Convert.ToInt32(order.ItemNoOfPO), inv.ReservedQuantity, order.StorageLoc, DateTime.Now, Globals.LoggedinUserID(), null);

                    }

                    foreach (ProductTransaction trans in ProductTrans)
                    {
                        ProductTransaction.InsertProductTransaction(trans);
                    }

                    Session["Putawaylist"] = inventories;

                    TransManager.CommitTransaction();

                }
                catch
                {
                    TransManager.RoleBackTransaction();
                }
                /////scope.Complete();

                /////}

                btnPutaway.Visible = gvwOrderLine.Rows.Count != 0;
                btnPrint.Visible = gvwOrderLine.Rows.Count != 0;
                btnPutawayLMID.Visible = gvwOrderLine.Rows.Count != 0;


                PopupMsg("Items are successfully putaway.");
                gvwOrderLine.DataSource = null;
                gvwOrderLine.DataBind();
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop_lmid", String.Format(@"parent.GetParentModelPopup1(""Putaway List"",""<iframe src='Incoming/PrintLMID.aspx' width='100%' height='500px' title='Putaway List' ></iframe>"");"), true);
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop_lmid", String.Format(@"window.open('../Reports/PutawayListIncoming.aspx?vikatakavi={0}', 'PutawayReceive{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');", 1, 1), true);

            }

        }


        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    ////Repeater rpt = (Repeater)e.Row.FindControl("rptUOM");
                    ////OrderLine orderline = e.Row.DataItem as OrderLine;
                    ////rpt.DataSource = orderline.ProductSupplimentBySubProductSupplimentID.ProductUOMList;
                    ////rpt.DataBind();

                }
            }
        }

        public string ViewShip1(string OrderlineID)
        {
            return String.Format(@"javascript:PrintBarcode('{0}');", OrderlineID.ToString());
        }

        protected void ddlStockType_SelectedIndexChanged(object sender, EventArgs e)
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

        protected void ddlStorageType_SelectedIndexChanged(object sender, EventArgs e)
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

        public static string GetUserName(object userId)
        {
            userId = QI.BLL.WMS.User.GetUserByID((Int32)userId).UserName;
            return userId.ToString();
        }

        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            var datasource = Session["DataSource"] as OrderLine.ListOrderLine;

            if (datasource != null)
            {
                gvwOrderLine.PageIndex = e.NewPageIndex;
                gvwOrderLine.DataSource = datasource;
                gvwOrderLine.DataBind();
            }
        }

        public string GetOrderPOData(int transID, object obj1, object obj2, object obj3)
        {
            int a = transID;
            string orderNo = obj1.ToString();
            string prodCode = obj2.ToString();
            int SubQty = Convert.ToInt32(obj3);
            string result = "";

            var wmsService = new QI.BLL.WMS.WMSService();
            wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            wmsService.SetPolicy("ClientPolicy");
            WMSService.Timeout = 5 * 60 * 1000;            
            DataSet resultDS = wmsService.GetOrderPODetail(Convert.ToInt32(this.CurrentWarehouseID), orderNo, prodCode, SubQty, Convert.ToInt32(Globals.LoggedinUserID()));
            foreach (DataTable table in resultDS.Tables)
            {
                foreach (DataRow dr in table.Rows)
                {
                    result = "";

                    if (transID == 1)
                        result = dr["PONo"].ToString();
                    else if (transID == 2)
                        result = dr["PO_ItemNo"].ToString();
                }
            }
            return result;
        }
    }
}