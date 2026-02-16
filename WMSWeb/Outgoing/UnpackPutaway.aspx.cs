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

namespace QI.UI.Admin
{
    public partial class Admin_Unpack_Putaway : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnPutaway.Visible = this.IsInRole(Modules.Unpack_Putaway, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                if (Session["invlist"] != null)
                    Session["invlist"] = null;

                Inventory.ListInventory invlist = new Inventory.ListInventory();
                invlist.AddRange(Inventory.GetInventoriesWarehouseSupplimentID(this.CurrentWarehouseID, true, InventoryStatus.Unpacked.ToString()));

                Session["invlist"] = invlist;

                gvwInventory.DataSource = invlist;
                gvwInventory.DataBind();

                if (btnPutaway.Visible)
                    btnPutaway.Visible = gvwInventory.Rows.Count > 0;

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        string script = String.Format(@"parent.GetParentModelPopup1('Putaway details','<iframe src=\'Outgoing/PrintUnpackPutaway.aspx?flag=11\' width=\'100%\' height=\'500px\' title=\'Putaway Details\' ></iframe>');");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_popkittedlist", script, true);
                    }
                }
            }
            base.Page_Load(sender, e);
        }

        protected void gvwInventory_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            Inventory.ListInventory invlist = Session["invlist"] as Inventory.ListInventory;

            gvwInventory.PageIndex = e.NewPageIndex;
            gvwInventory.DataSource = invlist;
            gvwInventory.DataBind();
        }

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

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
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

                InitControls(sender, e);
            }
        }

        private StockType.ListStockType _stockTypes;
        public StockType.ListStockType StockTypes
        {
            get
            {
                if (_stockTypes == null)
                {
                    _stockTypes = QI.BLL.WMS.StockType.GetStockTypes();
                }
                return _stockTypes;
            }
        }

        private Dictionary<int, Location.ListLocation> _locations;
        public Location.ListLocation GetLocations(int storageType)
        {
            if (_locations == null)
                _locations = new Dictionary<int, Location.ListLocation>();

            if (_locations.ContainsKey(storageType))
                return _locations[storageType];

            var locations = Location.GetLocationsStorageTypeID(storageType, this.CurrentWarehouseID);
            _locations.Add(storageType, locations);

            return locations;
        }

        private void InitControls(object sender, GridViewRowEventArgs e)
        {
            var ddlStorageType = e.Row.FindControl("ddlStorageType") as DropDownList;
            var ddlStockType = e.Row.FindControl("ddlStockType") as DropDownList;
            var ddlLocation = e.Row.FindControl("ddlLocation") as DropDownList;

            if (ddlStorageType == null || ddlStockType == null)
                return;

            ddlStorageType.DataSource = QI.BLL.WMS.StorageType.GetStorageTypes();
            ddlStorageType.DataBind();

            if (ddlStorageType.Items.Count > 0)
            {
                ddlStorageType.SelectedValue = "2";
                ddlLocation.Visible = true;
                ddlLocation.DataSource = GetLocations(Convert.ToInt32(ddlStorageType.SelectedValue));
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

            ddlStockType.DataSource = StockTypes;
            ddlStockType.DataBind();

            if (ddlStockType.Items.Count > 0)
                ddlStockType.SelectedValue = "6";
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

        protected void btnPutaway_Click(object sender, EventArgs e)
        {
            bool isChecked = false;
            bool isValid = true;
            bool isQtyEntered = false;
            string ErrMsg = "";

            Inventory.ListInventory oldInventories = new Inventory.ListInventory();
            Inventory.ListInventory inventories = new Inventory.ListInventory();
            ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();

            if (gvwInventory.Rows.Count > 0)
            {

                foreach (GridViewRow gvrow in gvwInventory.Rows)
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

                            string _lmid = gvwInventory.DataKeys[gvrow.RowIndex].Value.ToString();

                            DropDownList ddlLoc = (DropDownList)gvrow.FindControl("ddlLocation");
                            HiddenField ddlUOM = (HiddenField)gvrow.FindControl("hdnDefaultUOM");

                            Inventory inventory = Inventory.GetInventoryByID(_lmid);

                            int putawayQty = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);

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
                                    getLocation(inventory.ProductSupplimentByProductSupplimentID, Convert.ToInt32(ddlUOM.Value), putawayQty, out finalQty, out location, Convert.ToInt64(ddlLoc.SelectedValue) == 0, Convert.ToInt64(ddlLoc.SelectedValue), out ErrMsg);
                                }
                            }

                            if (location == -1)
                            {
                                isValid = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = ErrMsg;

                                break;
                            }

                            if ((int)inventory.Quantity < finalQty)
                            {
                                isValid = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Putaway Quantity can not be more than " + String.Format("{0} units. (You have entered {1} Units as a Putaway Quantity.)", (int)inventory.Quantity, finalQty) + ".";
                                ErrMsg = "Putaway Quantity can not be more than " + String.Format("{0} (You have entered {1} as a Putaway Quantity.)", (int)inventory.Quantity, finalQty) + ".";
                                break;
                            }
                            else
                            {
                                inventory.Quantity -= finalQty;
                            }

                            DropDownList ddlStock = (DropDownList)gvrow.FindControl("ddlStockType");
                            DropDownList ddlSubStock = (DropDownList)gvrow.FindControl("ddlSubStockType");

                            int? stocktype = null, subStocktype = null;
                            if (ddlStock.SelectedValue != "")
                                stocktype = Convert.ToInt32(ddlStock.SelectedValue);
                            if (ddlSubStock.Items.Count > 0)
                                if (ddlSubStock.SelectedValue != "")
                                    subStocktype = Convert.ToInt32(ddlSubStock.SelectedValue);


                            inventory.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            inventory.Updatedate = Globals.GetDate();
                            inventory.BatchNo = ((TextBox)gvrow.FindControl("txtBatchNo")).Text;
                            inventory.LotNo = ((TextBox)gvrow.FindControl("txtLotNo")).Text;

                            if (!String.IsNullOrEmpty(((TextBox)gvrow.FindControl("txtExpiryDate")).Text))
                                inventory.ExpiryDate = DateTime.Parse(((TextBox)gvrow.FindControl("txtExpiryDate")).Text);

                            string LMID = Globals.GetUniqueKey();
                            oldInventories.Add(inventory);


                            Inventory inv = new Inventory(LMID, inventory.ProductSupplimentID, finalQty, 0, inventory.ProductSupplimentByProductSupplimentID.StorageUOM,
                                ((TextBox)gvrow.FindControl("txtBatchNo")).Text, location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.StockIn.ToString(), this.CurrentWarehouseID,
                                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), inventory.OrderLineID, Convert.ToInt64(Session["AuditID"]), ((TextBox)gvrow.FindControl("txtLotNo")).Text, inventory.ExpiryDate);

                            inv.ProductSupplimentByProductSupplimentID = inventory.ProductSupplimentByProductSupplimentID;
                            inv.UnitOfMeasureByUOM = inventory.UnitOfMeasureByUOM;
                            inv.StockTypeByStockTypeID = inventory.StockTypeByStockTypeID;
                            inv.LocationByLocationID = Location.GetLocationByID(location);
                            inventories.Add(inv);

                            ProductTrans.Add(new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.UnPackPutaway), null, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
                            ProductTrans.Add(new ProductTransaction(0, LMID, -1 * finalQty, Globals.GetDate(), location, location, Convert.ToInt32(TransactionType.UnPackShipment), null, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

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
                PopupMsg("Please enter putaway quantity.");
            }
            else
            {
                bool isSuccess = true;
                /////using (TransactionScope scope = new TransactionScope())
                /////{
                try
                {
                    TransManager.BeginTransaction();
                    foreach (Inventory invold in oldInventories)
                    {
                        Inventory.UpdateInventory(invold);
                    }

                    foreach (Inventory inv in inventories)
                    {
                        Inventory.InsertInventory(inv);
                    }

                    foreach (ProductTransaction trans in ProductTrans)
                    {
                        ProductTransaction.InsertProductTransaction(trans);
                    }
                }
                catch
                {
                    isSuccess = false;
                }

                if (isSuccess)
                {
                    /////scope.Complete();
                    TransManager.CommitTransaction();
                    Session["UnpackedList"] = inventories;
                    Response.Redirect("UnpackPutaway.aspx?flag=11", true);
                }
                else
                {
                    TransManager.RoleBackTransaction();
                    PopupMsg("Transaction failed.");
                }
                ///// }               
            }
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

    }
}