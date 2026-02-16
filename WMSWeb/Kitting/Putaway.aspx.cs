//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: December 4, 2008  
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
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QI.BLL.WMS;
using System.Linq;
using System.Configuration;
using System.Collections;

namespace QI.UI.Admin
{
    public partial class Admin_Kitting_Putaway : AdminBasePage
    {
        #region Page Load Events

        protected new void Page_Load(object sender, EventArgs e)
        {
            btnPutaway.Visible = this.IsInRole(Modules.Putaway_Kitting, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                try
                {
                    Session["subStockHash"] = null;

                    Inventory.ListInventory invlist = new Inventory.ListInventory();
                    invlist.AddRange(Inventory.GetInventoriesWarehouseSupplimentID(this.CurrentWarehouseID, true, InventoryStatus.Unkitted.ToString()));
                    invlist.AddRange(Inventory.GetInventoriesWarehouseSupplimentID(this.CurrentWarehouseID, true, InventoryStatus.Kitted.ToString()));

                    var sortedInvList = invlist.OrderBy(t => t.PutawayDate).ToList();
                    Session["DataSource"] = sortedInvList;
                    gvwInventory.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["KittingPutawayPageSize"].ToString());
                    gvwInventory.DataSource = sortedInvList;
                    //gvwInventory.DataBind();
                    gvwInventory.PagerSettings.FirstPageText = "1";
                    gvwInventory.PagerSettings.LastPageText = "" + gvwInventory.PageCount + "";
                    gvwInventory.DataBind();

                    if (Request.QueryString["flag"] != null)
                    {
                        if (Request.QueryString["flag"].ToString() == "11")
                        {
                            string script = String.Format(@"parent.GetParentModelPopup1('Kitting details','<iframe src=\'Kitting/PrintPutawayLMID.aspx?flag=11\' width=\'100%\' height=\'500px\' title=\'Kitting Details\' ></iframe>');");
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_popkittedlist", script, true);
                        }
                    }

                    LoadSubStockType();
                    LoadLocation();

                    base.Page_Load(sender, e);
                }
                catch (Exception ex)
                {
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
                    PopupMsg("Unexpected Error");
                }

            }

        }

        #endregion
       
        #region Data Grid Events

        protected void gvwInventory_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwInventory_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwInventory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Repeater rpt = (Repeater)e.Row.FindControl("rptUOM");
                    Inventory inventory = e.Row.DataItem as Inventory;
                    if (inventory.OrderLineID.HasValue)
                    {
                        OrderLine orderline = OrderLine.GetOrderLineByID((Int64)inventory.OrderLineID);
                        if (orderline != null)
                        {
                            e.Row.Cells[2].Text = orderline.OrderHeaderByOrderHeaderID.DefaultLookUpText;
                        }
                    }
                    rpt.DataSource = inventory.ProductSupplimentByProductSupplimentID.ProductUOMList;
                    rpt.DataBind();

                    var ddlStorageType = e.Row.FindControl("ddlStorageType") as DropDownList;
                    var ddlStockType = e.Row.FindControl("ddlStockType") as DropDownList;

                    if (ddlStorageType == null || ddlStockType == null)
                        return;

                    //ddlStorageType.DataSource = QI.BLL.WMS.StorageType.GetStorageTypes();
                    //ddlStorageType.DataBind();

                    //ddlStockType.DataSource = QI.BLL.WMS.StockType.GetStockTypes();
                    //ddlStockType.DataBind();

                    if (ddlStorageType.Items.Count > 0)
                        ddlStorageType.SelectedValue = "2";

                    if (ddlStockType.Items.Count > 0)
                        ddlStockType.SelectedValue = "6";

                    GetLocationList(ddlStorageType);
                }
            }
        }

        protected void gvwInventory_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["DataSource"] == null)
                return;

            var datasource = Session["DataSource"] as List<Inventory>;

            if (datasource != null)
            {
                gvwInventory.PageIndex = e.NewPageIndex;
                gvwInventory.DataSource = datasource;
                gvwInventory.DataBind();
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
                ddlLocation.Visible = true;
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

        #endregion

        #region Drop down list

        protected void ddlStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlStockType = (DropDownList)sender;
            GridViewRow gvr = (GridViewRow)((DropDownList)sender).Parent.Parent.Parent.Parent;
            DropDownList ddlSubStockType = (DropDownList)gvr.FindControl("ddlSubStockType");
            ddlSubStockType.Items.Clear();
            if (ddlStockType.SelectedValue != "")
            {
                //ddlSubStockType.DataSource = StockTypeLite.GetSubStockTypeLite(Convert.ToInt32(ddlStockType.SelectedValue));
                Hashtable subStockHash = (Hashtable)Session["subStockHash"];
                ddlSubStockType.DataSource = subStockHash[ddlStockType.SelectedValue];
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
                //ddlLocation.DataSource = LocationLite.GetLocations(ddlStorageType.SelectedValue, this.CurrentWarehouseID);
                Hashtable locationHash = (Hashtable)Session["locationHash"];
                ddlLocation.DataSource = locationHash[ddlStorageType.SelectedValue];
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

        #endregion

        #region Button Events

        protected void btnPutaway_Click(object sender, EventArgs e)
        {
            var errorMessage = string.Empty;
            var oldInventories = new Inventory.ListInventory();
            var inventories = new Inventory.ListInventory();
            var ProductTrans = new ProductTransaction.ListProductTransaction();
            var customKitItems = new List<CustomKitFGTransaction>();

            try
            {
                foreach (GridViewRow gvrow in gvwInventory.Rows)
                {
                    var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
                    var hdnReceiveQty = gvrow.FindControl("hdnReceiveQty") as HiddenField;
                    gvrow.ForeColor = System.Drawing.Color.Black;

                    if (chkCheck == null || !chkCheck.Checked)
                        continue;

                    var putawayQty = Convert.ToInt32(hdnReceiveQty.Value);
                    var lmid = gvwInventory.DataKeys[gvrow.RowIndex].Value.ToString();
                    var ddlLoc = gvrow.FindControl("ddlLocation") as DropDownList;
                    var ddlUOM = gvrow.FindControl("hdnDefaultUOM") as HiddenField;
                    var inventory = Inventory.GetInventoryByID(lmid);
                    var finalQty = 0;
                    var location = -1L;
                    var ddlStock = gvrow.FindControl("ddlStockType") as DropDownList;
                    var ddlSubStock = gvrow.FindControl("ddlSubStockType") as DropDownList;
                    var txtExpiryDate = gvrow.FindControl("txtExpiryDate") as TextBox;
                    var newLMID = Globals.GetUniqueKey();
                    int? stocktype = null, subStocktype = null;

                    var isCustomKit = WMSServiceProxy.IsCustomBOMInventory(lmid);

                    #region Validation

                    //1. if received quantity existing
                    if (hdnReceiveQty == null || hdnReceiveQty.Value == "" || hdnReceiveQty.Value == "0")
                    {
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        PopupMsg("Please enter putaway quantity.");
                        return;
                    }

                    //2. if unit of measurement existing
                    if (String.IsNullOrEmpty(ddlUOM.Value) || ddlUOM.Value == "")
                    {
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Please set UOM for this product before you process the transaction";
                        PopupMsg("Please set UOM before you process this transaction");
                        return;
                    }

                    //3. location for putaway
                    if (ddlLoc.Items.Count > 0 && ddlLoc.SelectedValue == "")
                    {
                        PopupMsg("No location found to putaway.");
                        return;
                    }

                    //4. inventory
                    if (!inventory.Quantity.HasValue)
                    {
                        PopupMsg("No valid inventory record found to putaway.");
                        return;
                    }

                    #endregion

                    GetLocation(inventory.ProductSupplimentByProductSupplimentID, Convert.ToInt32(ddlUOM.Value), putawayQty,
                        out finalQty, out location, Convert.ToInt64(ddlLoc.SelectedValue) == 0, Convert.ToInt64(ddlLoc.SelectedValue), out errorMessage);

                    if (location == -1)
                    {
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "No location found to putaway.";
                        PopupMsg("No location found to putaway.");
                        return;
                    }

                    if (finalQty > inventory.Quantity.Value)
                    {
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Putaway Quantity can not be more than " + String.Format("{0} units. (You have entered {1} Units as a Putaway Quantity.)", (int)inventory.Quantity, finalQty) + ".";
                        PopupMsg("Putaway Quantity can not be more than " + String.Format("{0} (You have entered {1} as a Putaway Quantity.)", (int)inventory.Quantity, finalQty) + ".");
                        return;
                    }

                    if (ddlStock.SelectedValue != "")
                        stocktype = Convert.ToInt32(ddlStock.SelectedValue);

                    if (ddlSubStock.Items.Count > 0 && ddlSubStock.SelectedValue != "")
                        subStocktype = Convert.ToInt32(ddlSubStock.SelectedValue);

                    inventory.Quantity = finalQty;
                    inventory.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                    inventory.Updatedate = Globals.GetDate();
                    inventory.BatchNo = ((TextBox)gvrow.FindControl("txtBatchNo")).Text;
                    inventory.LotNo = ((TextBox)gvrow.FindControl("txtLotNo")).Text;

                    if (!String.IsNullOrEmpty(txtExpiryDate.Text))
                        inventory.ExpiryDate = DateTime.Parse(txtExpiryDate.Text);

                    oldInventories.Add(inventory);
                    inventories.Add(new Inventory(newLMID, inventory.ProductSupplimentID, finalQty, 0, inventory.ProductSupplimentByProductSupplimentID.StorageUOM,
                        ((TextBox)gvrow.FindControl("txtBatchNo")).Text, location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.StockIn.ToString(), this.CurrentWarehouseID,
                        Convert.ToInt32(User.Identity.Name), Globals.GetDate(), inventory.OrderLineID, Convert.ToInt64(Session["AuditID"]), ((TextBox)gvrow.FindControl("txtLotNo")).Text, inventory.ExpiryDate));


                    // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction                    
                    ProductTransaction ProdTranAdd = new ProductTransaction(0, inventory.LMID, -1 * finalQty, Globals.GetDate(), inventory.LocationID, location, Convert.ToInt32(TransactionType.Stock_In),
                        null, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                    ProductTransaction ProdTranDeduct = new ProductTransaction(0, newLMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_In),
                        null, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                    // modified by chris - to add orderheaderid / orderlineid if available; else inventory record's value
                    if (inventory.OrderLineID.HasValue)
                    {
                        var orderline = OrderLine.GetOrderLineByID(inventory.OrderLineID.Value);
                        ProdTranAdd.OrderHeaderID = orderline.OrderHeaderID;
                        ProdTranAdd.OrderLineID = orderline.OrderLineID;
                        ProdTranDeduct.OrderHeaderID = orderline.OrderHeaderID;
                        ProdTranDeduct.OrderLineID = orderline.OrderLineID;
                    }
                    else
                    {
                        ProdTranAdd.OrderLineID = inventory.OrderLineID;
                        ProdTranDeduct.OrderLineID = inventory.OrderLineID;
                    }

                    ProductTrans.Add(ProdTranAdd);
                    ProductTrans.Add(ProdTranDeduct);
                    // ---------------------------------- End Modify ---------------------------------- //

                    //ProductTrans.Add(new ProductTransaction(0, inventory.LMID, -1 * finalQty, Globals.GetDate(), inventory.LocationID, location, Convert.ToInt32(TransactionType.Stock_In),
                    //    null, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
                    //ProductTrans.Add(new ProductTransaction(0, newLMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_In),
                    //    null, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                    if (isCustomKit)
                    {
                        var customKitItem = new CustomKitFGTransaction()
                        {
                            AssemblyID = inventory.ProductSupplimentID.Value,
                            BOMLotID = 0L,
                            LastLMID = inventory.LMID,
                            IsActive = Byte.Parse("1"),
                            LMID = newLMID,
                            Quantity = finalQty,
                            Reference = string.Empty,
                            SAPDocNo = 0M,
                            SAPKitID = 0M,
                            Status = "4",
                            ShipNo = 0M,
                            UpdatedDate = DateTime.Now
                        };

                        if (inventory.OrderLineID.HasValue)
                            customKitItem.OrderLineID = inventory.OrderLineID.Value;

                        customKitItems.Add(customKitItem);
                    }
                }

                if (ProductTrans.Count == 0 || inventories.Count == 0 || oldInventories.Count == 0)
                {
                    PopupMsg("No items selected to putaway.");                    
                    return;
                }

                var message = WMSServiceProxy.wsProcessKittingPutaway(Globals.LoggedinUserID().Value, oldInventories.ToArray(), inventories.ToArray(), customKitItems.ToArray(), ProductTrans.ToArray());

                //foreach (Inventory invold in oldInventories)
                //{
                //    Inventory.UpdateInventory(invold);
                //}

                //foreach (Inventory inv in inventories)
                //{
                //    Inventory.InsertInventory(inv);
                //}

                //foreach (CustomKitItem item in customKitItems)
                //{
                //    WMSServiceProxy.InsertCustomKitFGTrans(item.ShipNo, item.BomLotID, item.AssemblyID, item.Qty, item.Description, item.Status, item.SapKitID,
                //        item.SapDocNo, item.Reference, item.UpdatedDate, item.IsActive);
                //}

                //foreach (ProductTransaction trans in ProductTrans)
                //{
                //    ProductTransaction.InsertProductTransaction(trans);
                //}

                if (string.IsNullOrEmpty(message))
                {
                    gvwInventory.DataSource = null;
                    gvwInventory.DataBind();
                    Session["KittedList"] = inventories;
                    Response.Redirect("Putaway.aspx?flag=11", true);
                    return;
                }

                PopupMsg(message);
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
                PopupMsg("Unexpected Error");
            }

            #region Comment

            //if (!isValid)
            //{
            //    PopupMsg(ErrMsg);
            //}
            //else if (!isChecked && !isQtyEntered)
            //{
            //    PopupMsg("Please select the items to be putaway.");
            //}
            //else if (isChecked && !isQtyEntered)
            //{
            //    PopupMsg("Please enter putaway quantity.");
            //}
            //else
            //{
            //    bool isSuccess = true;

            //    try
            //    {
            //        TransManager.BeginTransaction();
            //        foreach (Inventory invold in oldInventories)
            //        {
            //            Inventory.UpdateInventory(invold);
            //        }

            //        foreach (Inventory inv in inventories)
            //        {
            //            Inventory.InsertInventory(inv);
            //        }

            //        foreach (ProductTransaction trans in ProductTrans)
            //        {
            //            ProductTransaction.InsertProductTransaction(trans);
            //        }
            //    }
            //    catch
            //    {
            //        isSuccess = false;
            //    }

            //    if (isSuccess)
            //    {
            //        TransManager.CommitTransaction();
            //        Session["KittedList"] = inventories;
            //        Response.Redirect("Putaway.aspx?flag=11", true);
            //    }
            //    else
            //    {
            //        TransManager.RoleBackTransaction();
            //        PopupMsg("Transaction failed.");
            //    }
            //} 
            #endregion
        }

        #endregion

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

        // Added for CustKit by Paul on 20101203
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

        private void LoadSubStockType()
        {
            Hashtable subStockHash = new Hashtable();

            if (ddlStockType != null)
            {
                for (int i = 0; i < ddlStockType.Items.Count; i++)
                {
                    var subStockTypeList = StockTypeLite.GetSubStockTypeLite(Convert.ToInt32(ddlStockType.Items[i].Value));

                    var result = from x in subStockTypeList
                                 select new DropdownListModelInt
                                 {
                                     DataText = x.DataText,
                                     DataValue = x.DataValue
                                 };

                    subStockHash.Add(ddlStockType.Items[i].Value, result);

                }

                Session["subStockHash"] = subStockHash;
            }
        }

        private void LoadLocation()
        {
            Hashtable locationHash = new Hashtable();

            if (ddlStorageType != null)
            {
                for (int i = 0; i < ddlStorageType.Items.Count; i++)
                {
                    var locationList = LocationLite.GetLocations(ddlStorageType.Items[i].Value, this.CurrentWarehouseID);

                    var result = from x in locationList
                                 select new DropdownListModelLong
                                 {
                                     DataText = x.DataText,
                                     DataValue = x.DataValue
                                 };

                    locationHash.Add(ddlStorageType.Items[i].Value, result);

                }

                Session["locationHash"] = locationHash;
            }
        }
    }
}