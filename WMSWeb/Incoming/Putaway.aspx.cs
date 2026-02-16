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

            if (Page.IsPostBack)
                return;

            if (Session["PutawayList"] != null)
                Session.Remove("PutawayList");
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
                OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                    {
                        Int64 Orderlineid = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value.ToString());

                        OrderLine orderline = OrderLine.GetOrderLineByID(Orderlineid);
                        if (((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "0")
                            orderline.SubQuantity = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);
                        else
                            orderline.SubQuantity = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnQty")).Value);
                        orderlines.Add(orderline);
                    }
                }

                if (orderlines.Count > 0)
                {
                    if (btnUnloadList.Visible)
                    {
                        Session["QCUnloadList"] = orderlines;
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop_QC_unloadlist", String.Format(@"window.open('../Reports/QCUnloadList.aspx', 'PutawayReceive', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');"), true);
                    }
                }
            }
        }

        protected void btnPutaway_Click(object sender, EventArgs e)
        {
            bool isChecked = false;
            bool isQtyEntered = false;
            bool isValid = true;
            string ErrMsg = "";
            //Hashtable htorder = new Hashtable();

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            Inventory.ListInventory inventories = new Inventory.ListInventory();
            Inventory.ListInventory Oldinventories = new Inventory.ListInventory();
            ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();

            LMIDLink2.ListLMIDLink2 ListLMIDLink2 = new LMIDLink2.ListLMIDLink2();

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

                            Int64 Orderlineid = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value.ToString());

                            DropDownList ddlLoc = (DropDownList)gvrow.FindControl("ddlLocation");
                            DropDownList ddlStock = (DropDownList)gvrow.FindControl("ddlStockType");
                            DropDownList ddlSubStock = (DropDownList)gvrow.FindControl("ddlSubStockType");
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

                            if (string.IsNullOrEmpty(ddlStock.SelectedValue))
                            {
                                isValid = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Please set stock type for this product before you process the transaction";

                                ErrMsg = "Please set  stock type before you process this transaction";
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
                                    getLocation(orderline.ProductSupplimentBySubProductSupplimentID, Convert.ToInt32(ddlUOM.Value), putaway, out finalQty, out location, Convert.ToInt64(ddlLoc.SelectedValue) == 0, Convert.ToInt64(ddlLoc.SelectedValue), out ErrMsg);
                                }
                            }

                            if (location == -1)
                            {
                                isValid = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = ErrMsg;

                                break;
                            }

                            if ((int)orderline.SubQuantity < finalQty + (int)orderline.PutAwayQuantity)
                            {
                                WSTracking.InsertWSTracking(orderline.OrderLineID, orderline.ShipNo.ToString(), DateTime.Now, "ERROR",
                                    string.Format("Orderline sub_quantity: {0}; Orderline finalQty: {1}; Orderline PutAwayQuantity: {2}", orderline.Quantity, finalQty, orderline.PutAwayQuantity), Globals.LoggedinUserID(),
                                    "Calaucation for qc putaway");

                                isValid = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Putaway Quantity can not be more than " + String.Format("{0} units. (You have entered {1} Units as a Putaway Quantity.)", (int)orderline.SubQuantity - (int)orderline.PutAwayQuantity, finalQty) + ".";
                                ErrMsg = "Putaway Quantity can not be more than " + String.Format("{0} (You have entered {1} as a Putaway Quantity.)", (int)orderline.SubQuantity - (int)orderline.PutAwayQuantity, finalQty) + ".";
                                break;
                            }
                            else
                            {
                                orderline.ParentID = finalQty;
                            }

                            int? stocktype = null, subStocktype = null;
                            if (ddlStock.SelectedValue != "")
                                stocktype = Convert.ToInt32(ddlStock.SelectedValue);
                            if (ddlSubStock.Items.Count > 0)
                                if (ddlSubStock.SelectedValue != "")
                                    subStocktype = Convert.ToInt32(ddlSubStock.SelectedValue);

                            orderline.Status = OrderlineStatus.Putaway.ToString();
                            orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            orderline.UpdatedDate = Globals.GetDate();

                            string LMID = Globals.GetUniqueKey();
                            orderline.LMID = LMID;
                            //htorder.Add(orderline.OrderLineID, LMID);

                            orderlines.Add(orderline);

                            Inventory oldInventory = null;
                            if (!String.IsNullOrEmpty(orderline.LMID1))
                            {
                                oldInventory = Inventory.GetInventoryByID(orderline.LMID1);
                            }

                            //orderline.Remarks = null;

                            Int64? fromloc = null;

                            LMIDLink2 LMIDLink2 = new LMIDLink2();

                            LMIDLink2.OrderHeaderID = Convert.ToInt64(orderline.OrderHeaderID);
                            LMIDLink2.OrderLineID = orderline.OrderLineID;
                            LMIDLink2.PONo = orderline.PONo;
                            LMIDLink2.ItemNoOfPO = orderline.ItemNoOfPO;

                            if (oldInventory != null)
                            {
                                oldInventory.ReservedQuantity = (int)oldInventory.ReservedQuantity - finalQty;
                                oldInventory.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                oldInventory.Updatedate = Globals.GetDate();
                                fromloc = oldInventory.LocationID;
                                Oldinventories.Add(oldInventory);
                                LMIDLink2.LMIDChild = oldInventory.LMID;
                                LMIDLink2.ChildID = Convert.ToInt64(oldInventory.ProductSupplimentID);
                                LMIDLink2.ChildQty = finalQty;
                            }

                            DateTime? expiryDate = null;
                            if (!String.IsNullOrEmpty(orderline.Description))
                            {
                                expiryDate = DateTime.Parse(orderline.Description);
                            }

                            inventories.Add(new Inventory(LMID, orderline.SubProductSupplimentID, finalQty, 0, orderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                                orderline.BatchNo, location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.StockIn.ToString(), this.CurrentWarehouseID,
                                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), orderline.LotNo, expiryDate));

                            LMIDLink2.LMIDParent = LMID;
                            LMIDLink2.ParentID = Convert.ToInt64(orderline.SubProductSupplimentID);
                            LMIDLink2.ParentQty = finalQty;

                            ListLMIDLink2.Add(LMIDLink2);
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

                        //foreach(DictionaryEntry item in htorder)
                        //{
                        //    if (item.Key.ToString() == order.OrderLineID.ToString())
                        bool flag = OrderLine.UpdateOrderLineLMID(long.Parse(order.OrderLineID.ToString()), order.LMID);
                        //}
                        ////order.Status = LMID;
                        if ((int)order.PutAwayQuantity + (int)order.ParentID == (int)order.SubQuantity)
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
                    }
                    foreach (LMIDLink2 temp in ListLMIDLink2)
                    {
                        // insert data for link3 here
                        LMIDLink2.InsertLMIDLink2(3, temp);
                    }
                    foreach (Inventory inv in Oldinventories)
                    {
                        Inventory.UpdateInventory(inv);
                    }

                    Session["Putawaylist"] = inventories;

                    TransManager.CommitTransaction();

                }
                catch (Exception ex)
                {
                    TransManager.RoleBackTransaction();
                    PopupMsg(ex.Message);
                    return;
                }
                /////scope.Complete();

                /////}

                //searchAll();
                //btnPutaway.Visible = gvwOrderLine.Rows.Count > 0;
                //btnPrint.Visible = gvwOrderLine.Rows.Count != 0;
                //btnPutawayLMID.Visible = gvwOrderLine.Rows.Count != 0;
                //btnUnloadList.Visible = gvwOrderLine.Rows.Count != 0;
                //panelOrder.Visible = gvwOrderLine.Rows.Count != 0;                
                gvwOrderLine.DataSource = null;
                gvwOrderLine.DataBind();
                btnPutaway.Visible = gvwOrderLine.Rows.Count > 0;
                btnPrint.Visible = gvwOrderLine.Rows.Count != 0;
                btnPutawayLMID.Visible = gvwOrderLine.Rows.Count != 0;
                btnUnloadList.Visible = gvwOrderLine.Rows.Count != 0;
                PopupMsg("Items are successfully putaway.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop_lmid", String.Format(@"parent.GetParentModelPopup1(""Putaway List"",""<iframe src='Incoming/PrintLMID.aspx' width='100%' height='500px' title='Putaway List' ></iframe>"");"), true);
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop_lmid", String.Format(@"window.open('../Reports/PutawayListIncoming.aspx?vikatakavi={0}', 'PutawayReceive{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');", 1, 1), true);

            }

        }

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    var orderline = e.Row.DataItem as OrderLine;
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
                            if (orderline.ShipNo.HasValue)
                                WSTracking.InsertWSTracking(orderline.OrderLineID, orderline.ShipNo.Value.ToString(), DateTime.Now, "Error",
                                    "orderline.ProductSupplimentID and orderline.SubProductSupplimentID is null", Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
                            else
                                WSTracking.InsertWSTracking(orderline.OrderLineID, string.Empty, DateTime.Now, "Error",
                                    "orderline.ProductSupplimentID and orderline.SubProductSupplimentID is null", Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
                        }

                        #endregion
                    }
                    else
                    {
                        #region MyRegion

                        var productSupplimentID = orderline.ProductSupplimentID == null ? orderline.SubProductSupplimentID.Value : orderline.ProductSupplimentID.Value;
                        var productSuppliment = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentByID(productSupplimentID);

                        if (productSuppliment.ProductUOMList != null)
                        {
                            rpt.DataSource = productSuppliment.ProductUOMList;
                            rpt.DataBind();
                        }
                        else
                        {
                            WSTracking.InsertWSTracking(orderline.OrderLineID, orderline.ShipNo.Value.ToString(), DateTime.Now, "Error",
                                string.Format("ProductSuppliment: {0}, productSuppliment.ProductUOMList is null", productSupplimentID), Globals.LoggedinUserID().Value, "gvwOrderLine_RowDataBound");
                        }

                        #endregion
                    }

                    var ddlStorageType = e.Row.FindControl("ddlStorageType") as DropDownList;
                    var ddlStockType = e.Row.FindControl("ddlStockType") as DropDownList;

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
                    ex.InnerException.ToString(), Globals.LoggedinUserID().Value, string.Format("gvwOrderLine_RowDataBound, row index {0}", e.Row.RowIndex));
            }
        }

        private Dictionary<string, Location.ListLocation> locDict = new Dictionary<string, Location.ListLocation>();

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
                    var locations = Location.GetLocationsStorageTypeID(Convert.ToInt32(ddlStorageType.SelectedValue), this.CurrentWarehouseID);
                    locDict.Add(ddlStorageType.Text, locations);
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
            DropDownList ddlStockType = (DropDownList)sender;
            GridViewRow gvr = (GridViewRow)((DropDownList)sender).Parent.Parent.Parent.Parent;
            DropDownList ddlSubStockType = (DropDownList)gvr.FindControl("ddlSubStockType");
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

        protected void ddlStorageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlStorageType = (DropDownList)sender;
            GridViewRow gvr = (GridViewRow)((DropDownList)sender).Parent.Parent.Parent.Parent;
            DropDownList ddlLocation = (DropDownList)gvr.FindControl("ddlLocation");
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



        protected void btnSearch_Click(object sender, EventArgs e)
        {
            var items = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), "", 0, 0, 0, 0, 0, "", OrderlineStatus.QCCompleted, this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), "", txtBatchNo.Text, txtLotNo.Text, null, null, null);
            gvwOrderLine.DataSource = items;
            gvwOrderLine.DataBind();
            HideShow();
            Session["PutawayList"] = items;
        }

        protected void btnSearch1_Click(object sender, EventArgs e)
        {
            searchAll();
        }

        private void searchAll()
        {
            try
            {
                var items = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), "", 0, 0, 0, 0, 0, "", OrderlineStatus.QCCompleted, this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), "", null, null, null, null, null);
                gvwOrderLine.DataSource = items;
                gvwOrderLine.DataBind();

                Session["PutawayList"] = items;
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
            OrderHeader.ListOrderHeader orders = new OrderHeader.ListOrderHeader();
            if (ddlSearch.SelectedValue == "Supplier")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, ddlSuppliers.SelectedValue, null, null, null);
            else if (ddlSearch.SelectedValue == "PO No")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, txtSearch.Text, null, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Transaction ID")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, txtSearch.Text, null, null, null, null);
            else if (ddlSearch.SelectedValue == "Document Ref")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, txtSearch.Text, null, null);
            else if (ddlSearch.SelectedValue == "External Ref")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "AWB No")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, null, null, txtSearch.Text);
            else if (ddlSearch.SelectedValue == "Batch No")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, null, null, null, txtSearch.Text, null);
            else if (ddlSearch.SelectedValue == "Lot No")
                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, null, null, null, null, null, null, txtSearch.Text);


            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                DateTime fromDate = Convert.ToDateTime(txtSearch.Text);
                DateTime toDate = fromDate.AddDays(1).AddMinutes(-1);

                orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), fromDate, toDate, null, null, null, null, null, null);
            }

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            Hashtable ht = new Hashtable();
            foreach (OrderHeader order in orders)
            {
                //amend by raymond chiu on 2010-02-08 to remove duplicate
                if (ht.ContainsKey(order.OrderHeaderID))
                {

                }
                else
                {
                    ht.Add(order.OrderHeaderID, order.OrderLinesByOrderHeaderID.Count);
                    foreach (OrderLine line in order.OrderLinesByOrderHeaderID)
                    {
                        if (line.Status == OrderlineStatus.QCCompleted.ToString())
                        {
                            line.OrderHeaderByOrderHeaderID = order;
                            orderlines.Add(line);
                        }
                    }
                }
            }

            gvwOrderLine.DataSource = orderlines;
            gvwOrderLine.DataBind();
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

        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            var items = Session["PutawayList"];
            gvwOrderLine.PageIndex = e.NewPageIndex;
            gvwOrderLine.DataSource = items;
            gvwOrderLine.DataBind();
        }
    }
}