//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: December 4, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     31-May-2011   James               Update    
//     8-July-2011   James               Change DataBound function, Load location function, Load StockType id
//     8-Sep-2011    Steven              Change the DataBinding of the gridview to ObjectDataSource to get patial data.     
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
    public partial class Admin_Revert_Putaway : AdminBasePage
    {   //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     31-May-2011   James               Add Paging for gridview, move search function into web service
        //     8-Sep-2011    Steven              Change the DataBinding of the gridview to ObjectDataSource
        protected void Page_Load(object sender, EventArgs e)
        {
            btnPutaway.Visible = this.IsInRole(Modules.Reverted_Putaway, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                var PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STPutawaySize"].ToString());
               
                this.ObjDS_STPutawayModel.SelectParameters.Clear();
                this.ObjDS_STPutawayModel.SelectParameters.Add("CurrentWarehouseID", this.CurrentWarehouseID.ToString());
                this.ObjDS_STPutawayModel.SelectParameters.Add("Status", InventoryStatus.Reverted_StockTransfer.ToString());

                gvwInventory.PageSize = PageSize;
                gvwInventory.DataSourceID = this.ObjDS_STPutawayModel.ID;
                gvwInventory.DataBind();

                if (btnPutaway.Visible)
                    btnPutaway.Visible = gvwInventory.Rows.Count > 0;

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        string script = String.Format(@"parent.GetParentModelPopup1('Putaway details','<iframe src=\'Outgoing/PrintRevertedPutawayN.aspx?flag=11\' width=\'100%\' height=\'500px\' title=\'Putaway Details\' ></iframe>');");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_popkittedlist", script, true);
                    }
                }
            }
            base.Page_Load(sender, e);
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
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     8-July-2011   James               Change DataBound function
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            var startIndex = gvwInventory.PageIndex * gvwInventory.PageSize;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {               
                //1. Set the S.No column. Added by Steven 11.09.08.
                e.Row.Cells[1].Text = (startIndex + e.Row.RowIndex + 1).ToString();

                //2. Set OrderNo Column Header Text
                var inventory = e.Row.DataItem as STPutawayModel;
                if (inventory.OrderlineID.HasValue)
                {
                    e.Row.Cells[2].Text = inventory.OrderNo;
                }

                //3. Bind Data to UOM list
                Repeater rpt = (Repeater)e.Row.FindControl("rptUOM");

                //var rptData = WMSService.GetrptUOMValues(inventory.ProductSupplimentID);
                var rptData = inventory.ProductUOMList;
                rpt.DataSource = rptData;
                rpt.DataBind();

                //4. Set UOM Count
                var hdnUOMCount = (HiddenField)e.Row.FindControl("hdnUOMCount");
                hdnUOMCount.Value = rptData.Length.ToString();

                //5. Bind data to Storage Type list
                var ddlStorage = (DropDownList)e.Row.FindControl("ddlStorageType");                

                if (ddlStorage.Items.Count > 0)
                    ddlStorage.SelectedValue = "2";
                GetLocationList(ddlStorage, ddlStorage.SelectedValue);
                //5. Bind data to Stock Type list
                var ddlStock = (DropDownList)e.Row.FindControl("ddlStockType");                

                if (ddlStock.Items.Count > 0)
                    ddlStock.SelectedValue = "6";
            }
        }
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     8-July-2011   James               Change Loading Stock Type ParentID function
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
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     8-July-2011   James               Change Loading Location list function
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

        private void GetLocationList(DropDownList sender, string StorageTypeID)
        {            
            GridViewRow gvr = (GridViewRow)((DropDownList)sender).Parent.Parent.Parent.Parent;
            DropDownList ddlLocation = (DropDownList)gvr.FindControl("ddlLocation");
            ddlLocation.Items.Clear();
            if (StorageTypeID != "")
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

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     31-May-2011   James               Add Paging for gridview
        protected void btnPutaway_Click(object sender, EventArgs e)
        {
            bool isChecked = false;
            bool isValid = true;
            bool isQtyEntered = false;
            string ErrMsg = "";
            int ErrorRowIndex = 0;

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
                        ErrorRowIndex = gvrow.RowIndex;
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
                    gvwInventory.Rows[ErrorRowIndex].ForeColor = System.Drawing.Color.Red;
                    gvwInventory.Rows[ErrorRowIndex].ToolTip = ErrMsg;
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
                    var ErrorMsg = WMSService.STPutaway(ref parameter);

                    //If successful
                    if (string.IsNullOrEmpty(ErrorMsg))
                    {
                        //var UnpackedList = new Inventory.ListInventory();
                        //UnpackedList.AddRange(parameter.newInventories);
                        var RevertList = new List<PutawayInventory>();
                        RevertList.AddRange(parameter.PrintInvList);
                        Session["RevertedList"] = RevertList;
                        //Response.Redirect("RevertPutawayN.aspx?flag=11", true);
                        gvwInventory.DataSourceID = null;
                        gvwInventory.DataBind();
                        string script = String.Format(@"parent.GetParentModelPopup1('Putaway details','<iframe src=\'Outgoing/PrintRevertedPutawayN.aspx?flag=11\' width=\'100%\' height=\'500px\' title=\'Putaway Details\' ></iframe>');");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_popkittedlist", script, true);
                    }
                    else//Set row color as red
                    {
                        if (parameter.ErrorRowIndex != null)
                        {
                            gvwInventory.Rows[parameter.ErrorRowIndex].ForeColor = System.Drawing.Color.Red;
                            gvwInventory.Rows[parameter.ErrorRowIndex].ToolTip = ErrorMsg;
                        }
                        PopupMsg("Stock Transfer putaway failed.");
                    }
                }
            }
            catch (Exception ex)//James 31-May-2011, Log down any exception.
            {
                QI.BLL.WMS.WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "btnPutaway_Click:" + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
                PopupMsg("Stock Transfer putaway failed. Exception happen.");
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

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     31-May-2011   James               Add Paging for gridview
        //     8-Sep-2011    Steven              Delete to use the auto page index changing of controls.       
        //protected void gvwInventory_PageIndexChanging(object sender, GridViewPageEventArgs e)
        //{
        //    gvwInventory.PageIndex = e.NewPageIndex;
        //    gvwInventory.DataSourceID = ObjDS_STPutawayModel.ID;
        //    gvwInventory.DataBind();
        //}
    }
}
