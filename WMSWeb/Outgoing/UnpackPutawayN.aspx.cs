//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: December 4, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     16-May-2011   James               Update function btnPutaway_Click()
//     16-Sep-2011   Steven              Add ObjectDataSource to imply a new paging method.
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
            base.Page_Load(sender, e);
            btnPutaway.Visible = this.IsInRole(Modules.Unpack_Putaway, AccessLevel.WriteAccess);

            if (Page.IsPostBack)
                return;

            //Get StorageTypes and StockTypes with the lite method and store it in session.
            //QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
            //Session["StorageTypes"] = WMSService.GetStorageTypesLite();
            //Session["StockTypes"] = WMSService.GetStockTypesLite();

            //Initialize the parameter of ObjectDataSource, which will be pass to selectedMethod.
            ObjInvList.SelectParameters.Clear();
            ObjInvList.SelectParameters.Add("currentWarehouseID", this.CurrentWarehouseID.ToString());
            ObjInvList.SelectParameters.Add("checkOnlyAvailableInvenotry", DbType.Boolean, "true");
            ObjInvList.SelectParameters.Add("status", InventoryStatus.Unpacked.ToString());

            gvwInventory.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["UnpackPutawaySize"].ToString());//James 16-May-2011 add page size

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
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[2].Text = "Order No";
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var startIndex = gvwInventory.PageIndex * gvwInventory.PageSize;
                e.Row.Cells[1].Text = (startIndex + e.Row.RowIndex + 1).ToString();

                Repeater rpt = (Repeater)e.Row.FindControl("rptUOM");
                OutgoingPutawayModel inventory = e.Row.DataItem as OutgoingPutawayModel;

                //Display OrderNo for column 3
                e.Row.Cells[2].Text = inventory.OrderNo;
                rpt.DataSource = inventory.ProductUOMList;

                rpt.DataBind();
                InitControls(sender, e);
            }
        }

        //private StockType.ListStockType _stockTypes;
        //public StockType.ListStockType StockTypes
        //{
        //    get
        //    {
        //        if (_stockTypes == null)
        //        {
        //            _stockTypes = QI.BLL.WMS.StockType.GetStockTypes();
        //        }
        //        return _stockTypes;
        //    }
        //}

        //private Dictionary<int, Location.ListLocation> _locations;
        //public Location.ListLocation GetLocations(int storageType)
        //{
        //    if (_locations == null)
        //        _locations = new Dictionary<int, Location.ListLocation>();

        //    if (_locations.ContainsKey(storageType))
        //        return _locations[storageType];

        //    var locations = Location.GetLocationsStorageTypeID(storageType, this.CurrentWarehouseID);
        //    _locations.Add(storageType, locations);

        //    return locations;
        //}

        private void InitControls(object sender, GridViewRowEventArgs e)
        {
            var ddlStorageType = e.Row.FindControl("ddlStorageType") as DropDownList;
            var ddlStockType = e.Row.FindControl("ddlStockType") as DropDownList;
            var ddlLocation = e.Row.FindControl("ddlLocation") as DropDownList;

            if (ddlStorageType == null || ddlStockType == null)
                return;

            //var WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
            //if (Session["StorageTypes"] == null)
            //    Session["StorageTypes"] = WMSService.GetStorageTypesLite();
            //if (Session["StockTypes"] == null)
            //    Session["StockTypes"] = WMSService.GetStockTypesLite();

            //ddlStorageType.DataSource = Session["StorageTypes"] as DropdownListModelInt[];
            //ddlStorageType.DataBind();

            if (ddlStorageType.Items.Count > 0)
            {
                ddlStorageType.SelectedValue = "2";
                ddlLocation.Visible = true;
                ddlLocation.DataSource = LocationLite.GetLocations(ddlStorageType.SelectedValue, this.CurrentWarehouseID);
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

            //ddlStockType.DataSource = Session["StockTypes"] as DropdownListModelInt[];
            //ddlStockType.DataBind();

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
                DropdownListModelInt[] substocktype = StockTypeLite.GetSubStockTypeLite(Convert.ToInt32(ddlStockType.SelectedValue));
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

        /// <summary>
        /// //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     16-May-2011   James               Update function btnPutaway_Click()
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnPutaway_Click(object sender, EventArgs e)
        {
            bool isChecked = false;
            bool isValid = true;
            bool isQtyEntered = false;
            string ErrMsg = "";

            Inventory.ListInventory oldInventories = new Inventory.ListInventory();
            Inventory.ListInventory inventories = new Inventory.ListInventory();
            ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();
            var parameter = new ParameterUnpackPutaway();
            var UnpackPutawaylist = new List<RowInfoUnpackPutaway>();
            try
            {
                if (gvwInventory.Rows.Count > 0)
                {
                    foreach (GridViewRow gvrow in gvwInventory.Rows)
                    {
                        gvrow.ForeColor = System.Drawing.Color.Black;
                        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)//Filter those unchecked
                        {
                            if (!isChecked)
                                isChecked = true;//Set the flag to checked if any row is checked
                            //Filter those ReceiveQuantity that is null or 0
                            if (((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "" && ((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "0")
                            {
                                //Set the flag to true if any row has quantity not 0
                                if (!isQtyEntered)
                                    isQtyEntered = true;

                                var unpackPutaway = new RowInfoUnpackPutaway();

                                DropDownList ddlLoc = (DropDownList)gvrow.FindControl("ddlLocation");
                                HiddenField ddlUOM = (HiddenField)gvrow.FindControl("hdnDefaultUOM");
                                DropDownList ddlStock = (DropDownList)gvrow.FindControl("ddlStockType");
                                DropDownList ddlSubStock = (DropDownList)gvrow.FindControl("ddlSubStockType");

                                //Filter those ddlUOM that is blank
                                if (String.IsNullOrEmpty(ddlUOM.Value) || ddlUOM.Value == "")
                                {
                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Please set UOM for this product before you process the transaction";

                                    ErrMsg = "Please set UOM before you process this transaction";
                                    break;
                                }
                                //if exists row that location is blank, return error.
                                if (ddlLoc.Items.Count > 0)
                                {
                                    if (ddlLoc.SelectedValue == "")
                                    {
                                        isValid = false;
                                        ErrMsg = "No location found to putaway.";
                                        break;
                                    }
                                }

                                int? stocktype = null, subStocktype = null;
                                if (ddlStock.SelectedValue != "")
                                    stocktype = Convert.ToInt32(ddlStock.SelectedValue);
                                if (ddlSubStock.Items.Count > 0)
                                    if (ddlSubStock.SelectedValue != "")
                                        subStocktype = Convert.ToInt32(ddlSubStock.SelectedValue);


                                if (!String.IsNullOrEmpty(((TextBox)gvrow.FindControl("txtExpiryDate")).Text))
                                    unpackPutaway.ExpiryDate = DateTime.Parse(((TextBox)gvrow.FindControl("txtExpiryDate")).Text);

                                unpackPutaway.LMID = gvwInventory.DataKeys[gvrow.RowIndex].Value.ToString();
                                unpackPutaway.RowIndex = gvrow.RowIndex;
                                unpackPutaway.ReceiveQuantity = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);
                                unpackPutaway.UOM = Convert.ToInt32(ddlUOM.Value);
                                unpackPutaway.BatchNo = ((TextBox)gvrow.FindControl("txtBatchNo")).Text;
                                unpackPutaway.LotNo = ((TextBox)gvrow.FindControl("txtLotNo")).Text;
                                unpackPutaway.SelectedLocation = Convert.ToInt64(ddlLoc.SelectedValue);
                                unpackPutaway.StockType = stocktype;
                                unpackPutaway.SubStockType = subStocktype;

                                UnpackPutawaylist.Add(unpackPutaway);
                            }
                            else
                            {
                                isQtyEntered = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Please enter putaway quantity";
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

                    parameter.AuditID = Convert.ToInt32(Session["AuditID"]);
                    parameter.CurrentWareHouseID = this.CurrentWarehouseID;
                    parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());
                    parameter.RowInfo = UnpackPutawaylist.ToArray();
                    QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                    var ErrorMsg = WMSService.OutgoingUnpackPutaway(ref parameter);

                    //If successful
                    if (string.IsNullOrEmpty(ErrorMsg))
                    {
                        //var UnpackedList = new Inventory.ListInventory();
                        //UnpackedList.AddRange(parameter.newInventories);
                        var list = new List<PutawayInventory>();
                        list.AddRange(parameter.PrintInvList);
                        Session["UnpackedList"] = list;
                        gvwInventory.DataSourceID = null;
                        gvwInventory.DataBind();
                        string script = String.Format(@"parent.GetParentModelPopup1('Putaway details','<iframe src=\'Outgoing/PrintUnpackPutawayN.aspx?flag=11\' width=\'100%\' height=\'500px\' title=\'Putaway Details\' ></iframe>');");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_popkittedlist", script, true);
                    }
                    else//Set row color as red
                    {
                        if (parameter.ErrorRowIndex != null)
                        {
                            gvwInventory.Rows[parameter.ErrorRowIndex].ForeColor = System.Drawing.Color.Red;
                            gvwInventory.Rows[parameter.ErrorRowIndex].ToolTip = ErrorMsg;
                        }
                        PopupMsg("Unpack putaway failed.");
                    }
                }
            }
            catch (Exception ex)//James 16-May-2011, Log down any exception.
            {
                QI.BLL.WMS.WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "btnPutaway_Click:" + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
                PopupMsg("Unpack putaway failed. Exception happen.");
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