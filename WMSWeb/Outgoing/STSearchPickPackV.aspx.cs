//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     5/20/2011     Steven              Modify function btnPacked_Click and btnPacked4Packing_Click
//     5/22/2011     Steven              Modify function btnPackedConfirm_Click to make it faster
//     5/24/2011     Steven              Add paging for gridview
//     6/05/2011     Steven              Modify function GetDataFromWebService to make the search faster.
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
using System.Text;
using QI.BLL.WMS;
using QI.WS;
using QI;
using Excel;
using QI.BLL.Inventory;
using System.Collections.Generic;
using System.Linq;

namespace QI.UI.Admin
{
    public partial class Outgoing_STSearchPickPackV : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;

        QI.BLL.Inventory.Courier.ListCourier courierlist = null;

        protected void Page_Load(object sender, EventArgs e)
        {


            if (Request.QueryString["vikatakavi"] != null)
            {
                if (Request.QueryString["vikatakavi"].ToString() == "2002")
                {
                    btnPackConfirm.Visible = true;
                    btnPickConfirm.Visible = false;
                }
                else
                {
                    btnPackConfirm.Visible = false;
                    btnPickConfirm.Visible = true;
                }
            }

            if (btnPackConfirm.Visible) btnPackConfirm.Visible = this.IsInRole(Modules.ST_Packing, AccessLevel.WriteAccess);
            if (btnPickConfirm.Visible) btnPickConfirm.Visible = this.IsInRole(Modules.ST_Picking, AccessLevel.WriteAccess);


            if (!Page.IsPostBack)
            {

                txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                if (txtBatchNo.Text.Length > 30)
                    txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;
                // Page.EnableEventValidation = true;

                ddlPackingType.Visible = Request.QueryString["vikatakavi"].ToString() == "2002";
                lblPackingType.Visible = ddlPackingType.Visible;
                if (ddlPackingType.Visible)
                {
                    courierlist = Courier.GetCouriers();
                    foreach (Courier courier in courierlist)
                    {
                        ddlBulkCourier.Items.Add(new ListItem(courier.Fullname, courier.ID));
                    }
                }
            }
            lblMsg.Text = "";
            base.Page_Load(sender, e);

            if (Page.IsPostBack)
                return;

            //ddlCustomKitBatch.DataSource = WMSServiceProxy.GetCustomKitFGTransDailySeqID(Globals.LoggedinUserID(), CurrentWarehouseID, null);
            //ddlCustomKitBatch.DataBind();
            var dsTemp = WMSServiceProxy.wsGetOutstandingCustomKitForOutgoingStock(Globals.LoggedinUserID().Value, CurrentWarehouseID, 0);
            ddlCustomKitBatch.DataSource = dsTemp;
            ddlCustomKitBatch.DataBind();
            if (ddlCustomKitBatch.Items.Count <= 0)
                ddlCustomKitBatch.Items.Insert(0, new ListItem("Not Available", "0"));
        }

        protected void ddlPackingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlBulkCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 2;

            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            {
                DropDownList ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
                ddlCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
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

        protected void chkCustomKit_CheckedChanged(object sender, EventArgs e)
        {
            var chkCustomKit = sender as CheckBox;
            if (chkCustomKit == null)
                return;

            var gvr = chkCustomKit.Parent.Parent as GridViewRow;
            if (gvr == null)
                return;

            //GridViewRow gvr = (GridViewRow)((CheckBox)sender).Parent.Parent.Parent.Parent;

            Panel pnlKitDate = (Panel)gvr.FindControl("pnlKitDate");
            DropDownList ddlBomLotID = (DropDownList)gvr.FindControl("ddlBomLotID");

            var hdnProdID = gvr.FindControl("hdnProdID") as HiddenField;
            if (hdnProdID == null)
                return;

            var prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(hdnProdID.Value));
            if (chkCustomKit.Checked)
            {
                //ddlBomLotID.DataSource = Location.GetLocationsStorageTypeID(Convert.ToInt32(ddlProdType.SelectedValue), this.CurrentWarehouseID);
                //ddlBomLotID.DataSource = WMSServiceProxy.GetCustomBOMLotIDByAssemblyID(Convert.ToInt64(lblProdCode.Text), string.Empty);

                // Need to change
                //ddlBomLotID.DataSource = WMSServiceProxy.GetCustomBOMLotIDByAssemblyID(Convert.ToInt64(ProductSuppliment.GetProductSupplimentByCode(lblProdCode.Text).ProductSupplimentID), string.Empty).Tables[0];
                long prodSuppID = Convert.ToInt64(hdnProdID.Value);

                //var dtTemp = WMSServiceProxy.GetCustomKitFGTransDailySeqID(Globals.LoggedinUserID(), CurrentWarehouseID, prodSuppID);
                var dsTemp = WMSServiceProxy.wsGetOutstandingCustomKitForOutgoingStock(Globals.LoggedinUserID().Value, CurrentWarehouseID, prodSuppID);
                ddlCustomKitBatch.DataSource = dsTemp;
                ddlCustomKitBatch.DataBind();
                if (ddlCustomKitBatch.Items.Count <= 0)
                    ddlCustomKitBatch.Items.Insert(0, new ListItem("Not Available", "0"));
                if (dsTemp != null && dsTemp.Tables.Count > 0)
                {
                    var dsBOM = WMSServiceProxy.wsGetOutstandingCustomKitForOutgoingStock(Globals.LoggedinUserID().Value, CurrentWarehouseID, prodSuppID);
                    ddlBomLotID.DataSource = dsBOM;
                    ddlBomLotID.DataBind();
                    //ddlBomLotID.DataSource = new DataView(dtTemp.Tables[0], "AssemblyID='" + prodSuppID.ToString() + "'", "ID", DataViewRowState.CurrentRows);
                    //ddlBomLotID.DataBind();
                }
                //SELECT ROW_NUMBER() OVER(ORDER BY BomLotID) AS ID, BomLotID 
                //FROM WMS_CustomKitFGTrans WITH(NOLOCK)
                //WHERE UpdatedDate BETWEEN '' AND '' AND
                //Status = 1 AND IsActive = 1

                if (ddlBomLotID.Items.Count > 0)
                    ddlBomLotID.Items.Insert(0, new ListItem("Select Seq Lot", "0"));
                else
                    ddlBomLotID.Items.Insert(0, new ListItem("Not Available", "0"));
                ddlBomLotID.Visible = true;
            }
            else
            {
                //this.PopupMsg("Select Storage Type");
                ddlBomLotID.Items.Insert(0, new ListItem("Select Seq Lot", "0"));
                ddlBomLotID.Visible = false;
            }

        }

        protected void btnPackedConfirm_Click(object sender, EventArgs e)
        {

            bool is1Checked = false, hasError = false;
            Hashtable ht = new Hashtable();
            Hashtable ht1 = new Hashtable();
            Hashtable ht2 = new System.Collections.Hashtable();
            bool isConcurrent = false;
            QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    gvrow.ForeColor = System.Drawing.Color.Black;


                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {

                        if (!is1Checked)
                            is1Checked = true;

                        var chkCustomKit = gvrow.FindControl("chkCustomKit") as CheckBox;
                        var ddlBomLotID = gvrow.FindControl("ddlBomLotID") as DropDownList;


                        if (((Button)sender).CommandArgument == "Packing")
                        {
                            DropDownList ddl = null;
                            if (ddlPackingType.SelectedValue == "1")
                                ddl = ((DropDownList)gvrow.FindControl("ddlCourier"));
                            else
                                ddl = ddlBulkCourier;

                            if (ddl.SelectedValue == "")
                            {
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "please select courier service provider";
                                hasError = true;
                                break;
                            }
                        }

                        if (ckbCustomKitBatch.Checked)
                        {
                            if (string.IsNullOrEmpty(ddlCustomKitBatch.SelectedValue) || ddlCustomKitBatch.SelectedValue == "0")
                            {
                                PopupMsg("Please select custom kitted batch item.");
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }
                        else if (chkCustomKit.Checked)
                        {
                            if (string.IsNullOrEmpty(ddlBomLotID.SelectedValue) || ddlBomLotID.SelectedValue == "0")
                            {
                                PopupMsg("Please select custom kitted item.");
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }

                        //OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value)).Clone();

                        decimal ShipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);

                        int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
                        //var productSuppliment = ProductSuppliment.GetProductSupplimentByID(SubProductSupplimentID);

                        if (hdnOrderType != Convert.ToInt32(SubOrderType.SO))
                        {
                            //if (ht1.ContainsKey(SubProductSupplimentID))
                            //    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                            //else
                            //    ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));

                            if (ckbCustomKitBatch.Checked || chkCustomKit.Checked)
                            {
                                //1. the hasttable should contain this item, without quantity
                                //2. hasttable 2 should contain this item, and use for disable button
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht1.Add(SubProductSupplimentID, SubQuantity);


                                if (ht2.Contains(SubProductSupplimentID))
                                {
                                    var subqty = Convert.ToInt32(ht2[SubProductSupplimentID]);
                                    ht2[SubProductSupplimentID] = subqty + SubQuantity;
                                }
                                else
                                    ht2.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                            }
                            else
                            {
                                if (!WMSService.CheckProductSupplimentAvailable(SubProductSupplimentID, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS))
                                {
                                    var productSuppliment = ProductSuppliment.GetProductSupplimentByID(SubProductSupplimentID);
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Insufficient Inventory : " + productSuppliment.ProductName + " (" + productSuppliment.ProductID + ")";
                                    hasError = true;
                                    PopupMsg(gvrow.ToolTip);
                                    return;
                                }

                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                            }
                        }
                        else
                        {
                            OrderLine ShipOrder = OrderLine.GetOrderLineByShipNo(ShipNo, SubProductSupplimentID, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);

                            if (ShipOrder == null)
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                isConcurrent = true;
                                ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = "Shipment is already picked.";
                            }

                        }

                    }
                }
            }
            if (hasError)
                PopupMsg("Please select courier service provider.");
            else if (ht.Count > 0 || ht1.Count > 0)
            {
                Session["picklist1"] = ht;
                Session["picklist2"] = ht1;
                Session["picklist3"] = ht2;

                if (((Button)sender).CommandArgument == "Packing")
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_pickconfirm", "callPackConfirm();", true);
                else
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_pickconfirm", "callConfirm();", true);
            }
            else
            {
                if (!is1Checked)
                    PopupMsg("Please select items to be picked.");
            }

            if (isConcurrent)
            {
                PopupMsg("Some of the shipments have been picked by another user.");
            }

        }

        bool isClientSearch = true;
        protected void btnPacked_Click(object sender, EventArgs e)
        {
            try
            {
                #region initial
                bool is1Checked = false;
                bool isValid = true;
                string errMsg = string.Empty;
                string batchno = null, lotno = null;

                if (txtBatchNo.Text != "")
                    batchno = txtBatchNo.Text;
                else
                {
                    txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                    if (txtBatchNo.Text.Length > 30)
                        txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);
                    batchno = txtBatchNo.Text;
                }

                if (txtLotNo.Text != "")
                    lotno = txtLotNo.Text;

                if (gvwOrderLine.Rows.Count <= 0)
                {
                    PopupMsg("No data found.");
                    return;
                }

                List<RowInfoSTSearchPickPackPacked> packedRowList = new List<RowInfoSTSearchPickPackPacked>();
                OrderLine.ListOrderLine WSSolist = (Session["WSSoList"] != null) ? (OrderLine.ListOrderLine)Session["WSSoList"] : null;
                OrderLine.ListOrderLine sessionWSSolist = new OrderLine.ListOrderLine();
                var MannualPickList = new List<ManualPickDTO>();
                var SubProductSupplimentIDList = new List<long>();
                #endregion

                #region get checked row information
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    gvrow.ForeColor = System.Drawing.Color.Black;
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        RowInfoSTSearchPickPackPacked packedRow = new RowInfoSTSearchPickPackPacked();
                        packedRow.ShipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);
                        var subProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        packedRow.SubProductSupplimentID = subProductSupplimentID;
                        var hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        packedRow.hdnOrderType = hdnOrderType;
                        packedRow.SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
                        packedRow.OrderLineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value);
                        packedRow.RowIndex = gvrow.RowIndex;

                        var chkCustomKit = gvrow.FindControl("chkCustomKit") as CheckBox;
                        var ddlBomLotID = gvrow.FindControl("ddlBomLotID") as DropDownList;

                        if (ckbCustomKitBatch.Checked)
                        {
                            if (string.IsNullOrEmpty(ddlCustomKitBatch.SelectedValue) || ddlCustomKitBatch.SelectedValue == "0")
                            {
                                isValid = false;
                                PopupMsg("Please select custom kitted item.");
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }
                        else if (chkCustomKit.Checked)
                        {
                            if (string.IsNullOrEmpty(ddlBomLotID.SelectedValue) || ddlBomLotID.SelectedValue == "0")
                            {
                                isValid = false;
                                PopupMsg("Please select custom kitted item.");
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                            else
                            {
                                packedRow.CustomeKit = true;
                                packedRow.BomLotID = ddlBomLotID.SelectedValue;
                            }
                        }
                        else
                            packedRow.CustomeKit = false;

                        packedRowList.Add(packedRow);

                        //--- Logic changed, No need to used. Refer to STPackedClick in webservice ---
                        //get parameter.WSSolist, condition not null
                        //if (Session["WSSoList"] != null && hdnOrderType == Convert.ToInt32(SubOrderType.SO))
                        //{
                        //    var shipNoCollection = WSSolist[gvrow.RowIndex];
                        //    if (shipNoCollection != null)
                        //        sessionWSSolist[gvrow.RowIndex] = shipNoCollection;
                        //}

                        //get parameter.ManualPickList, condition not customkit, and not null
                        if (!chkCustomKit.Checked)
                        {
                            if (Session[ string.Format("ManualPick1#{0}",subProductSupplimentID)] != null)
                            {
                                if (!MannualPickList.Exists(x => x.ProductSupplimentID == subProductSupplimentID))
                                {
                                    var tempManualPickList = (List<ManualPickDTO>)Session[string.Format("ManualPick1#{0}", subProductSupplimentID)];
                                    MannualPickList.AddRange(tempManualPickList);
                                }
                            }
                            if (!SubProductSupplimentIDList.Contains(subProductSupplimentID))
                            {
                                SubProductSupplimentIDList.Add(subProductSupplimentID);
                            }
                        }
                    }
                }
                #endregion

                if (!is1Checked)
                {
                    PopupMsg("Please select Items to be picked.");
                }

                #region construct parameter
                var parameter = new ParameterSTSearchPickPackPacked();
                parameter.currentWarehouseID = this.CurrentWarehouseID;
                parameter.MAXROWS = MAXROWS;
                parameter.UserID = Convert.ToInt32(User.Identity.Name);
                parameter.batchno = batchno;
                parameter.lotno = lotno;
                parameter.orderLineList = packedRowList.ToArray();
                parameter.customKitBatch = ckbCustomKitBatch.Checked ? ddlCustomKitBatch.SelectedValue : "";
                //parameter.WSSOlist = sessionWSSolist.ToArray();
                parameter.MannualPickList = MannualPickList.ToArray();
                #endregion

                QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                errMsg = WMSService.STPackedClick(ref parameter);
                isValid = parameter.isValid;

                #region result handler
                if (!isValid)
                {
                    if (parameter.ErrorRowID != "")
                    {
                        foreach (GridViewRow row in gvwOrderLine.Rows)
                        {
                            if (gvwOrderLine.DataKeys[row.RowIndex].Value.ToString() == parameter.ErrorRowID)
                            {
                                row.ToolTip = errMsg;
                                row.ForeColor = System.Drawing.Color.Red;
                            }
                        }
                    }

                    PopupMsg(errMsg);
                    if (ViewState["LastSearchBy"] != null)
                    {
                        if (ViewState["LastSearchBy"].ToString() == "SearchByWMSSO")
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""3"");',1000);", true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""2"")',1000);", true);
                        }
                    }
                }
                else
                {
                    Session["picklist1"] = null;
                    Session["picklist2"] = null;
                    Session["ManualPick1"] = null;

                    foreach (long subProductSuppliment in SubProductSupplimentIDList)
                    {
                        if (Session["ManualPick1#" + subProductSuppliment.ToString()] != null)
                        {
                            Session.Remove("ManualPick1#" + subProductSuppliment.ToString());
                        }
                    }
                    Session["CurrentPickList"] = parameter.CurrentPickList;

                    if (ViewState["LastSearchBy"] != null)
                    {
                        isClientSearch = false;
                        if (ViewState["LastSearchBy"].ToString() == "Mixed")
                        {
                            lastSearch = "Mixed";
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                        {
                            lastSearch = "SearchByShip";
                            isSearchByShip = true;
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                        {
                            lastSearch = "SearchByProd";
                            isSearchByShip = false;
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                        {
                            lastSearch = "SearchByReship";
                        }
                        else
                        {
                            lastSearch = "SearchByWMSSO";
                        }
                    }
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);

                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                    txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                }
                #endregion
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "STPackedClick: " + ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(ex.Message);
                return;
            }
        }

        #region Direct Packing skip Picking Process Added on 26 sept 2009

        protected void btnPacked4Packing_Click(object sender, EventArgs e)
        {
            if (gvwOrderLine.Rows.Count <= 0)
            {
                PopupMsg("No data found.");
                return;
            }

            bool isValid = true;
            bool is1Checked = false;
            string errMsg = "";
            int errRow = -1;
            string batchno = null, lotno = null;

            try
            {
                if (txtBatchNo.Text != "")
                    batchno = txtBatchNo.Text;
                else
                {
                    txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                    if (txtBatchNo.Text.Length > 30)
                        txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);
                    batchno = txtBatchNo.Text;
                }

                if (txtLotNo.Text != "")
                    lotno = txtLotNo.Text;

                List<RowInfoSTSearchPickPackPacked4Packing> packed4PackingList = new List<RowInfoSTSearchPickPackPacked4Packing>();
                OrderLine.ListOrderLine WSSolist = (Session["WSSoList"] != null) ? (OrderLine.ListOrderLine)Session["WSSoList"] : null;
                OrderLine.ListOrderLine sessionWSSolist = new OrderLine.ListOrderLine();

                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    gvrow.ForeColor = System.Drawing.Color.Black;
                    var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
                    var chkCustomKit = gvrow.FindControl("chkCustomKit") as CheckBox;
                    var ddlBomLotID = gvrow.FindControl("ddlBomLotID") as DropDownList;
                    DropDownList ddl = (ddlPackingType.SelectedValue == "1" ? (DropDownList)gvrow.FindControl("ddlCourier") : ddlBulkCourier);

                    if (chkCheck == null || !chkCheck.Checked || !chkCheck.Visible)
                        continue;

                    if (!is1Checked)
                        is1Checked = true;

                    if (ddl.SelectedValue == string.Empty)
                    {
                        isValid = false;
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Please select courier service provider.";
                        errMsg = "Please select courier service provider.";
                        break;
                    }

                    //Consruct RowInfoSTSearchPickPackPacked4Packing
                    var packed4PackingRow = new RowInfoSTSearchPickPackPacked4Packing();
                    packed4PackingRow.orderLineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value);
                    var orderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                    packed4PackingRow.orderType = orderType;
                    packed4PackingRow.shipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);
                    packed4PackingRow.subProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                    packed4PackingRow.LMID = chkCustomKit.Checked ? ddlBomLotID.SelectedValue : "";
                    packed4PackingRow.courier = ddl.SelectedValue;
                    packed4PackingRow.rowIndex = gvrow.RowIndex;
                    packed4PackingList.Add(packed4PackingRow);

                    if (Session["WSSoList"] != null && orderType == Convert.ToInt32(SubOrderType.SO))
                    {
                        var shipNoCollection = WSSolist[gvrow.RowIndex];
                        if (shipNoCollection != null)
                            sessionWSSolist[gvrow.RowIndex] = shipNoCollection;
                    }
                }

                if (!is1Checked)
                {
                    PopupMsg("Please select Items to be packed.");
                }

                //Construct parameter
                var parameter = new ParameterSTSearchPickPackPacked4Packing();
                parameter.CurrentWarehouseID = this.CurrentWarehouseID;
                parameter.batchno = batchno;
                parameter.lotno = lotno;
                parameter.courier = (ddlPackingType.SelectedValue == "1" ? "" : ddlBulkCourier.SelectedValue);
                //parameter.orderPacking = null;
                parameter.isValid = true;
                parameter.errRow = errRow;
                parameter.UserID = Convert.ToInt32(User.Identity.Name);
                parameter.UserName = Globals.LoggedinUserName();
                parameter.PackedRowList = packed4PackingList.ToArray();
                parameter.WSSoList = sessionWSSolist.ToArray();
                parameter.customKitBatch = ckbCustomKitBatch.Checked ? ddlCustomKitBatch.SelectedValue : "";

                QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                errMsg = WMSService.STPacked4Packing(ref parameter);
                isValid = parameter.isValid;
                errRow = parameter.errRow;

                #region result handler
                if (!isValid)
                {
                    if (errRow != -1)
                    {
                        gvwOrderLine.Rows[errRow].ForeColor = System.Drawing.Color.Red;
                        gvwOrderLine.Rows[errRow].ToolTip = errMsg;
                    }
                    PopupMsg(errMsg);
                    if (ViewState["LastSearchBy"] != null)
                    {
                        if (ViewState["LastSearchBy"].ToString() == "SearchByWMSSO")
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""3"");',1000);", true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""2"")',1000);", true);
                        }
                    }
                }
                else
                {
                    Session["WSSoList"] = null;

                    if (ViewState["LastSearchBy"] != null)
                    {
                        isClientSearch = false;
                        if (ViewState["LastSearchBy"].ToString() == "Mixed")
                        {
                            lastSearch = "Mixed";
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                        {
                            lastSearch = "SearchByShip";
                            isSearchByShip = true;
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                        {
                            lastSearch = "SearchByProd";
                            isSearchByShip = false;
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                        {
                            lastSearch = "SearchByReship";
                        }
                        else
                        {
                            lastSearch = "SearchByWMSSO";
                        }
                    }

                    Session["PrintPackingLabel"] = parameter.OrderHeaderIDList;
                    this.PopupMsg("Packing completed successfully with process no #" + batchno);
                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                    txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                }
                #endregion
            }
            catch (Exception ex)
            {
                errMsg = ex.Message;
                PopupMsg(errMsg);
                return;
            }
        }

        private DataSet GetShipDataset()
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");
            dt.Columns.Add("ProdCode");
            ds.Tables.Add(dt);

            return ds;
        }

        private string WsPackErrMsg(string errcode)
        {
            string res = "";

            if (errcode == "100")
                res = "Invalid Password";
            if (errcode == "101")
                res = "Invalid ShipNo";
            if (errcode == "102")
                res = "Different Product Code";
            if (errcode == "103")
                res = "Invalid status";
            if (errcode == "104")
                res = "Different courier";
            if (errcode == "105")
                res = "Different warehouse";
            if (errcode == "106")
                res = "Invalid TCType";
            if (errcode == "107")
                res = "Invalid ShipOutDetail";
            if (errcode == "108")
                res = "Duplicate ShipNo";
            if (errcode == "109")
                res = "Not enough stock";
            if (errcode == "110")
                res = "Webservice Error";
            if (errcode == "111")
                res = "Success";

            return res;
        }

        #endregion

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     05-July-2011  Steven Zhang        Modify due to the change of bounding object.
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                STSearchPickPackDTO dto = e.Row.DataItem as STSearchPickPackDTO;

                if (dto.CurrentQty == 0)
                {
                    ((CheckBox)e.Row.FindControl("chkCheck")).Visible = false;
                }

                ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = dto.StrOrderType;

                DropDownList ddl = ((DropDownList)e.Row.FindControl("ddlCourier"));
                if (ddlPackingType.Visible)
                {
                    if (courierlist == null)
                        courierlist = QI.BLL.Inventory.Courier.GetCouriers();

                    if (courierlist.Count > 0)
                    {
                        foreach (QI.BLL.Inventory.Courier courier in courierlist)
                        {
                            ddl.Items.Add(new ListItem(courier.Fullname, courier.ID));
                        }
                    }
                }
                ddl.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
                ddl.Visible = ddlPackingType.Visible;
            }
        }
        //     End Revisions -------------------------------------------------------------


        string lastSearch = "";

        bool isSearchByShip = true;


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     05-July-2011  Steven Zhang        Add new method for searching in webservice to make it faster.
        private void GetDataFromWebservice(bool isBulkSearch)
        {
            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;

            if (lastSearch.Equals("SearchByWMSSO"))
                call2Ws = false;

            if (lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (!call2Ws)
            {
                var parameter = new ParameterSearch4STSearchPickPack();
                parameter.lastSearch = lastSearch;
                parameter.productid = (Int64?)null;
                parameter.CurrentWarehouseID = this.CurrentWarehouseID;
                parameter.errMsg = string.Empty;
                parameter.searchResult = null;
                bool isValid = WMSServiceProxy.STSearchPickPackGetDataFromWebservice(ref parameter);

                if (isValid)
                {
                    var searchResult = parameter.searchResult;
                    Session["pickpack_Shipment_List"] = searchResult;
                    gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STNewShipmentSize"].ToString());

                    gvwOrderLine.DataSource = searchResult;
                    gvwOrderLine.DataBind();

                    panelButton.Visible = gvwOrderLine.Rows.Count != 0;
                }
                else
                {
                    PopupMsg(parameter.errMsg);
                }
            }

            if (gvwOrderLine.Rows.Count > 0 && gvwOrderLine.Columns.Count > 1 && lastSearch.Equals("SearchByWMSSO"))
                gvwOrderLine.Columns[1].Visible = true;
            else
                gvwOrderLine.Columns[1].Visible = false;

        }
        //     End Revisions -------------------------------------------------------------


        protected void btnSearchTransfer_Click(object sender, EventArgs e)
        {
            if (ddlPOType.SelectedValue == "3")
                lastSearch = "SearchByWMSSO";
            else if (ddlPOType.SelectedValue == "2")
                lastSearch = "SearchByReship";
            GetDataFromWebservice(false);
        }



        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderLine.Rows.Count > 0)
            {
                GridViewExportUtil.Export1("Sales Orders", gvwOrderLine);
                // Table tbl =  GridViewExportUtil.Export2Table(gvwOrderLine);
            }
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=Shipment.doc");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/Shipment.doc"));
            Response.End();
        }

        public string ViewShip(string OrderlineID)
        {
            string retstring = "";

            retstring = String.Format(@"GetQCForm(""{0}"");", OrderlineID.ToString());

            return retstring;
        }

        protected void btnGetQCform_Click(object sender, EventArgs e)
        {
            if (hdnOrderid.Value != "")
            {
                if (Globals.IsNumeric(hdnOrderid.Value))
                {
                    GetQCForm(Convert.ToInt64(hdnOrderid.Value));
                }
            }
        }

        private void GetQCForm(Int64 Orderlineid)
        {
            Context.Server.Execute(Context.Request.ApplicationPath + "/Outgoing/WordTemplate.aspx?vikatakavi=" + Orderlineid.ToString(), true);
        }

        protected void gvwOrderLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            Int64 OrderLineID = Convert.ToInt64(gvwOrderLine.SelectedValue);
            int userID = Convert.ToInt32(User.Identity.Name);
            if (OrderLineID != 0)
            {
                string errorMsg = WMSServiceProxy.UpdateOrderStatusCancel(OrderLineID, userID);

                if (string.IsNullOrEmpty(errorMsg))
                {
                    lastSearch = "SearchByWMSSO";
                    GetDataFromWebservice(false);
                    this.PopupMsg("Stock Transfer SO successfully deleted.");
                }
                else
                {
                    this.PopupMsg(errorMsg);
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

                proxy.Timeout = -1;
                return proxy;
            }
        }

        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["pickPack_Shipment_List"] == null)
                return;

            var invlist = Session["pickPack_Shipment_List"] as STSearchPickPackDTO[];
            //( if the datasource value you assigned is not Dataset, such as ConfirmModel, then should have session object casted as ConfirmModel[];)
            if (invlist == null)
                return;

            gvwOrderLine.PageIndex = e.NewPageIndex;
            gvwOrderLine.DataSource = invlist;
            gvwOrderLine.DataBind();
        }

    }
}