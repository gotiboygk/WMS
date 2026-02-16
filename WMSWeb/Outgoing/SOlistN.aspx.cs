//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     2011-09-02    James               Change for btnPacked_Click function
//     2011-12-13    Jason                Enhancement of this page
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Excel;
using QI.BLL.WMS;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.Inventory;
using System.Text;

namespace QI.UI.Admin
{
    public partial class Outgoing_SOlistN : AdminBasePage
    {
        /// <summary>
        /// Page method for getting product list
        /// </summary>
        /// <param name="prefixText">User wording</param>
        /// <param name="count">Number of wording to fire the event</param>
        /// <returns>a result return by the webservice wsGetProdList</returns>
        [System.Web.Services.WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string[] wsGetProdList(string prefixText, int count)
        {
            var service = new QI.BLL.Inventory.WMSQNDBService();
            service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            service.SetPolicy("ClientPolicy");
            return service.wsGetProdList(prefixText, count);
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
                    _qndbproxy.Timeout = 5 * 60 * 1000;
                }
                return _qndbproxy;
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
        }

        #region Private Member

        private bool hasError = false;

        private const int MAXROWS = System.Int32.MaxValue / 2;

        QI.BLL.Inventory.Courier.ListCourier courierlist = null;

        bool isClientSearch = true;

        bool isSearchByShip = true;

        string lastSearch = "";

        List<string> SearchShipNos { get; set; }

        List<string> ValidShipNos { get; set; }

        decimal shipno { get; set; }

        #endregion

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["vikatakavi"] != null)
            {
                if (Request.QueryString["vikatakavi"].ToString() == "1002")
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

            if (btnPackConfirm.Visible) btnPackConfirm.Visible = this.IsInRole(Modules.Packing, AccessLevel.WriteAccess);
            if (btnPickConfirm.Visible) btnPickConfirm.Visible = this.IsInRole(Modules.SO_Picking, AccessLevel.WriteAccess);


            if (!Page.IsPostBack)
            {
                Session["WSSoList"] = null;
                txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                if (txtBatchNo.Text.Length > 30)
                    txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;

                ddlPackingType.Visible = Request.QueryString["vikatakavi"].ToString() == "1002";
                lblPackingType.Visible = ddlPackingType.Visible;
                if (ddlPackingType.Visible)
                {
                    courierlist = QI.BLL.Inventory.Courier.GetCouriers();
                    foreach (var courier in courierlist)
                    {
                        ddlBulkCourier.Items.Add(new ListItem(courier.Fullname, courier.ID));
                    }
                }

                var dsTemp = WMSServiceProxy.wsGetOutstandingCustomKitForOutgoingStock(Globals.LoggedinUserID().Value, CurrentWarehouseID, 0);
                ddlCustomKitBatch.DataSource = dsTemp;
                ddlCustomKitBatch.DataBind();

                if (ddlCustomKitBatch.Items.Count > 0)
                    ddlCustomKitBatch.Items.Insert(0, new ListItem("Select Seq Lot", "0"));
                else
                    ddlCustomKitBatch.Items.Insert(0, new ListItem("Not Available", "0"));

                if (Session["picklist1"] != null)
                    Session.Remove("picklist1");

                if (Session["picklist2"] != null)
                    Session.Remove("picklist2");

                if (Session["picklist3"] != null)
                    Session.Remove("picklist3");
            }

            lblMsg.Text = "";
            base.Page_Load(sender, e);


            aceProduct.ServiceMethod = "wsGetProdList";
            aceSProduct.ServiceMethod = "wsGetProdList";
            SearchShipNos = new List<string>();
            ValidShipNos = new List<string>();
            shipno = 0;
            lblInvalidShipNo.Text = String.Empty;
        }

        #endregion

        #region Button Click Events


        private string GetBatchNo()
        {
            string batchno = null;

            if (txtBatchNo.Text != "")
            {
                batchno = txtBatchNo.Text;
            }
            else
            {
                txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                if (txtBatchNo.Text.Length > 30)
                    txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);
                batchno = txtBatchNo.Text;
            }

            return batchno;
        }

        protected void btnPacked_Click(object sender, EventArgs e)
        {
            try
            {
                var outgoingShipments = new List<OutgoingShipment>();
                var mPickInventories = new List<ManualPicking>();
                var mPickProdSupp = new List<long>();
                var remarkDict = Session["RemarkDict"] as System.Collections.Generic.Dictionary<string, string>;

                #region Looping for Shipment Selection
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
                    var chkCustomKit = gvrow.FindControl("chkCustomKit") as CheckBox;
                    var ddlBomLotID = gvrow.FindControl("ddlBomLotID") as DropDownList;
                    var hdnShipNo = gvrow.FindControl("hdnShipNo") as HiddenField;
                    var hdnProdID = gvrow.FindControl("hdnProdID") as HiddenField;

                    if (chkCheck == null || !chkCheck.Checked || !chkCheck.Visible)
                        continue;

                    var shipno = Convert.ToDecimal(hdnShipNo.Value);
                    var ProductSupplimentID = Convert.ToInt64(hdnProdID.Value);

                    var outgonigShipment = new OutgoingShipment();
                    outgonigShipment.ShipNo = shipno;
                    outgonigShipment.BatchNo = GetBatchNo();
                    outgonigShipment.LotNo = txtLotNo.Text;
                    outgonigShipment.Remark = remarkDict[shipno.ToString()];

                    if (chkCustomKit.Checked || ckbCustomKitBatch.Checked)
                    {
                        if (ckbCustomKitBatch.Checked && (string.IsNullOrEmpty(ddlCustomKitBatch.SelectedValue) || ddlCustomKitBatch.SelectedValue == "0"))
                        {
                            PopupMsg("Please select custom kitted item.");
                        }

                        if (chkCustomKit.Checked && (string.IsNullOrEmpty(ddlBomLotID.SelectedValue) || ddlBomLotID.SelectedValue == "0"))
                        {
                            PopupMsg("Please select custom kitted item.");
                        }

                        outgonigShipment.IsCustomKit = true;
                        outgonigShipment.CustomKitBatchNo = ckbCustomKitBatch.Checked ? Convert.ToInt64(ddlCustomKitBatch.SelectedValue) : Convert.ToInt64(ddlBomLotID.SelectedValue);
                    }

                    outgoingShipments.Add(outgonigShipment);

                    if (!mPickProdSupp.Contains(ProductSupplimentID))
                        mPickProdSupp.Add(ProductSupplimentID);
                }
                #endregion

                #region Handle Manual Pickup Logic
                foreach (var item in mPickProdSupp)
                {
                    if (Session[string.Format("ManualPick1#{0}", item)] != null)
                    {
                        var mInventories = Session[string.Format("ManualPick1#{0}", item)] as List<ManualPickDTO>;

                        if (mInventories == null)
                            continue;

                        foreach (var inventory in mInventories)
                        {
                            var manualPicking = new ManualPicking();
                            manualPicking.LMID = inventory.LMID;
                            manualPicking.ProductSupplimentID = inventory.ProductSupplimentID.Value;
                            mPickInventories.Add(manualPicking);
                        }
                    }
                }
                #endregion

                if (outgoingShipments.Count == 0)
                {
                    PopupMsg("Please select Items to be picked.");
                }

                var errorMessage = string.Empty;
                PrintInventoryList[] inventories = null;
                var result = WMSQNDBServiceProxy.wsProcessOutgoingShipment(Globals.LoggedinUserID().Value, CurrentWarehouseID,
                    mPickInventories.ToArray(), outgoingShipments.ToArray(), out errorMessage, out inventories);

                if (string.IsNullOrEmpty(errorMessage))
                {
                    var invs = new Inventory.ListInventory();

                    foreach (var item in inventories)
                    {
                        var inv = Inventory.GetInventoryByID(item.LMID);
                        inv.Quantity = item.Quantity;
                        inv.ReservedQuantity = item.ReservedQuantity;
                        inv.UpdatedBy = item.UpdatedBy;
                        invs.Add(inv);
                    }

                    Session["CurrentPickList"] = invs;
                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);
                    return;
                }

                PopupMsg(errorMessage);
            }
            catch (Exception ex)
            {
                var errmsg = "New Shipment Picking Failed.";
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", String.Format("Outgoing->New Shipment->Picking fail. {0}. ", ex.Message), Globals.LoggedinUserID(), ex.StackTrace);
                PopupMsg(errmsg);
            }
        }

        //not used becuase control is hidden
        protected void btnRefreshProd_Click(object sender, EventArgs e)
        {

        }

        //not used becuase control is hidden
        protected void btnSearchTransfer_Click(object sender, EventArgs e)
        {
            if (ddlPOType.SelectedValue == "3")
                lastSearch = "SearchByWMSSO";
            else if (ddlPOType.SelectedValue == "2")

                lastSearch = "SearchByReship";
            GetDataFromWebservice(false);
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=ShipSearchTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipSearchTemplate.xls"));
            Response.End();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            List<string> InvalidShipNos = new List<string>();
            try
            {
                if (!fuExcel.HasFile)
                {
                    PopupMsg("Please select file to upload."); return;
                }
                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];
                var AllShipNos = new List<string>();

                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count == 1)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row[0] != DBNull.Value)
                            {
                                AllShipNos.Add(row[0].ToString());

                                if (Globals.IsNumeric(row[0]))
                                    SearchShipNos.Add(row[0].ToString());
                            }
                        }
                    }
                }
                else
                {
                    PopupMsg("There is no ShipNo in the Excel , please select a valid file to upload."); return;
                }
                lastSearch = "SearchByShip";
                isSearchByShip = true;
                GetDataFromWebservice(true);
                if (ValidShipNos.Count == 0)
                    InvalidShipNos = AllShipNos;
                else
                    InvalidShipNos = AllShipNos.Where(x => !ValidShipNos.Contains(x)).ToList();

                StringBuilder invalidShipNo = new StringBuilder();
                if (!ValidShipNos.Count.Equals(AllShipNos.Count))
                {
                    invalidShipNo.Append("Invalid Ship #: ");
                    foreach (string i in InvalidShipNos)
                    {
                        invalidShipNo.Append(i).Append(", ");
                    }
                    lblInvalidShipNo.Text = invalidShipNo.ToString().Substring(0, invalidShipNo.Length - 2);
                }
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                this.PopupMsg(errorMessage);
            }
        }
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     26-Apr-2011   James               SOlist packed confirm
        protected void btnPackedConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                var btnPack = sender as Button;

                if (btnPack == null)
                    return;

                if (btnPack.CommandArgument != "Packing" && btnPack.CommandArgument != "Picking")
                {
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("Invaild button in SO list page: {0}",
                        btnPack.CommandArgument), Globals.LoggedinUserID(), string.Empty);
                    return;
                }

                bool is1Checked = false;
                var ht = new System.Collections.Hashtable();
                var ht1 = new System.Collections.Hashtable();
                var ht2 = new System.Collections.Hashtable();
                bool isConcurrent = false;
                var ErrorMsg = string.Empty;

                var dtoList = new System.Collections.Generic.List<SOMSWebService.SOListDisplayDTO>();

                var RowList = new List<QI.BLL.WMS.SOListRow>();
                var Parameter = new QI.BLL.WMS.SOListParameters();//James

                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {

                    //Field Validation
                    var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
                    var chkCustomKit = gvrow.FindControl("chkCustomKit") as CheckBox;
                    var ddlBomLotID = gvrow.FindControl("ddlBomLotID") as DropDownList;

                    if (chkCheck == null || !chkCheck.Checked || !chkCheck.Visible)
                        continue;

                    gvrow.ForeColor = System.Drawing.Color.Black;

                    if (chkCustomKit.Checked)
                    {
                        if (string.IsNullOrEmpty(ddlBomLotID.SelectedValue) || ddlBomLotID.SelectedValue == "0")
                        {
                            PopupMsg("Please select custom kitted item.");
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                    }

                    var hdnShipNo = gvrow.FindControl("hdnShipNo") as HiddenField;
                    if (hdnShipNo == null)
                        continue;

                    is1Checked = true;
                    gvrow.ForeColor = System.Drawing.Color.Black;

                    var shipNo = Convert.ToDecimal(hdnShipNo.Value);

                    if (btnPack.CommandArgument == "Packing")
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

                    var soListDisplaydto = new SOMSWebService.SOListDisplayDTO();
                    soListDisplaydto.RowIndex = gvrow.RowIndex;
                    soListDisplaydto.ShipNo = shipNo.ToString();

                    dtoList.Add(soListDisplaydto);

                    int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                    Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                    int SubQuantity = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnSubQuantity")).Value);

                    //Construct Parameters
                    var Row = new QI.BLL.WMS.SOListRow();
                    Row.CustomeKit = chkCustomKit.Checked;
                    Row.ShipNo = Convert.ToDecimal(hdnShipNo.Value);
                    Row.OrderType = hdnOrderType;
                    Row.SubProductSupplimentID = SubProductSupplimentID;
                    Row.SubQuantity = SubQuantity;
                    RowList.Add(Row);
                }

                Parameter.RowList = RowList.ToArray<SOListRow>();
                Parameter.CurrentWarehouseID = this.CurrentWarehouseID;

                ErrorMsg = WMSServiceProxy.SOlistPackedConfirm(ref Parameter);


                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    foreach (GridViewRow row in gvwOrderLine.Rows)
                    {
                        if (Parameter.RowErrorMsg.Where(x => x.Key == gvwOrderLine.DataKeys[row.RowIndex].Value.ToString()).Count() > 0)
                        {
                            row.ToolTip = Parameter.RowErrorMsg.Where(x => x.Key == gvwOrderLine.DataKeys[row.RowIndex].Value.ToString()).First().Value;
                            row.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    PopupMsg(ErrorMsg);
                    return;
                }

                var somsws = new SOMSWebService.SOMSService();
                var solist = somsws.wsCheckAllowGIDeliveryOrder(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dtoList.ToArray());

                if (solist.Where(t => t.IsError).Count() > 0)
                {
                    foreach (var item in solist.Where(t => t.IsError))
                    {
                        var row = gvwOrderLine.Rows[item.RowIndex];
                        var chkCheck = row.FindControl("chkCheck") as CheckBox;

                        if (chkCheck != null)
                        {
                            chkCheck.Checked = false;
                            chkCheck.Enabled = false;
                            chkCheck.Visible = false;
                        }

                        row.ForeColor = System.Drawing.Color.Red;
                        row.ToolTip = item.ToolTip;
                    }

                    return;
                }

                if (hasError)
                {
                    PopupMsg("Please select courier service provider.");
                }
                else if (Parameter.Picklist1.Count() > 0 || Parameter.Picklist2.Count() > 0)
                {
                    Session["picklist1"] = Utilities.Utility.List2HashTable<KeyValueOfStringString>(Parameter.Picklist1);
                    Session["picklist2"] = Utilities.Utility.List2HashTable<KeyValueOfStringString>(Parameter.Picklist2);
                    Session["picklist3"] = Utilities.Utility.List2HashTable<KeyValueOfStringString>(Parameter.Picklist3);

                    if (btnPack.CommandArgument == "Packing")
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_pickconfirm", "callPackConfirm();", true);
                    else if (btnPack.CommandArgument == "Picking")
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_pickconfirm", "callConfirm();", true);
                    else
                    {
                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("Invaild button in SO list page: {0}",
                            btnPack.CommandArgument), Globals.LoggedinUserID(), string.Empty);
                        return;
                    }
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
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Pack Shipment failed", Globals.LoggedinUserID(), ex.StackTrace);
                PopupMsg("Pack Shipment failed");
            }
        }

        //Steven 2011-04-26 btnPacked4Packing_Click Start
        protected void btnPacked4Packing_Click(object sender, EventArgs e)
        {
            if (gvwOrderLine.Rows.Count > 0)
            {
                bool isValid = true;
                bool is1Checked = false;
                string errMsg = "";
                int errRow = 0;

                var packedRows = new List<Packed4PackingRow>();
                OrderLine.ListOrderLine orderLineTemp = new OrderLine.ListOrderLine();
                if (Session["WSSOList"] != null)
                    orderLineTemp = (OrderLine.ListOrderLine)Session["WSSOList"];
                OrderLine.ListOrderLine orderResult = new OrderLine.ListOrderLine();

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
                        errRow = gvrow.RowIndex;
                        break;
                    }

                    Packed4PackingRow packedRow = new Packed4PackingRow();
                    var shipNo = packedRow.shipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);
                    packedRow.subProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                    packedRow.courier = ddl.SelectedValue;
                    packedRow.LMID = chkCustomKit.Checked ? ddlBomLotID.SelectedValue : "";
                    packedRow.rowIndex = gvrow.RowIndex;
                    packedRows.Add(packedRow);

                    if (orderLineTemp != null)
                    {
                        if (orderLineTemp.Count > 0)
                        {
                            OrderLine order = orderLineTemp.First(obj => obj.ShipNo == shipNo);
                            orderResult.Add(order);
                        }
                    }
                }

                if (!is1Checked)
                {
                    PopupMsg("Please select Items to be packed.");
                    return;
                }

                var parameter = ConstructPacked4PackingParameter(packedRows, orderResult);

                errMsg = WMSServiceProxy.SOListPacked4Packing(ref parameter);

                isValid = parameter.isValid;
                errRow = parameter.errRow;

                if (!isValid)
                {
                    if (errRow != 0 || errRow != null)
                    {
                        gvwOrderLine.Rows[errRow].ForeColor = System.Drawing.Color.Red;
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
                    Session["PrintPackingLabel"] = parameter.OrderHeaderIDList;
                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                    lblTotalShipments.Text = string.Empty;
                    this.PopupMsg("Packing completed successfully with process no #" + txtBatchNo.Text);
                }
            }
        }
        private Packed4PackingParameter ConstructPacked4PackingParameter(List<Packed4PackingRow> list, OrderLine.ListOrderLine WSSoList)
        {
            var parameter = new Packed4PackingParameter();

            if (txtBatchNo.Text != "")
                parameter.batchno = txtBatchNo.Text;
            else
            {
                txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
                if (txtBatchNo.Text.Length > 30)
                    txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);
                parameter.batchno = txtBatchNo.Text;
            }

            if (txtLotNo.Text != "")
                parameter.lotno = txtLotNo.Text;

            parameter.CurrentWarehouseID = this.CurrentWarehouseID;
            parameter.courier = (ddlPackingType.SelectedValue == "1" ? "" : ddlBulkCourier.SelectedValue);
            parameter.isValid = false;
            if (list.Count > 0)
                parameter.PackedRowList = list.ToArray();
            if (WSSoList.Count > 0)
                parameter.WSSoList = WSSoList.ToArray();
            parameter.errRow = 0;
            parameter.UserName = Globals.LoggedinUserName();
            parameter.UserID = Convert.ToInt32(User.Identity.Name);

            return parameter;
        }
        //Steven 2011-04-26 btnPacked4Packing_Click End

        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (txtProduct.Text == "" &&
                txtIRID.Text.Trim() == "" && txtShipNo.Text.Trim() == "" && ddlValidCountryCountryCodeList.SelectedValue == "" &&
                txtYearFrom.Text.Trim() == "" && txtYearTo.Text.Trim() == "" &&
                txtWeekFrom.Text.Trim() == "" && txtToWeek.Text.Trim() == "" && txtOrderNo.Text.Trim() == "")
            {
                PopupMsg("Please input valid parameters!");
                return;
            }
            if (txtShipNo.Text != "")
            {
                shipno = Convert.ToDecimal(txtShipNo.Text.Trim());
            }
            isClientSearch = true;
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
        }

        protected void btnBultSearch_Click(object sender, EventArgs e)
        {
            lastSearch = "SearchByProd";
            isSearchByShip = false;
            GetDataFromWebservice(true);
        }

        protected void btnAddSearch_Click(object sender, EventArgs e)
        {
            string ErrorMsg = lstProducts.AddSearchProduct(txtSProduct.Text, true);
            if (!String.IsNullOrEmpty(ErrorMsg))
            {
                PopupMsg(ErrorMsg);
                return;
            }

            if (lstProducts.Items.Count > 0)
            {
                lstProducts.Visible = true;
                btnRemoveSearchByProd.Visible = true;
                btnSearchByProd.Visible = true;
            }
        }

        protected void btnBultSearchRomove_Click(object sender, EventArgs e)
        {
            if (lstProducts.Items.Count > 0)
            {
                if (lstProducts.SelectedIndex > -1)
                    lstProducts.Items.RemoveAt(lstProducts.SelectedIndex);
            }

            if (lstProducts.Items.Count == 0)
            {
                lstProducts.Visible = false;
                btnRemoveSearchByProd.Visible = false;
                btnSearchByProd.Visible = false;
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (Session["DataSource"] == null)
                return;
            //James 2011-04-26
            var item = Session["DataSource"] as List<QI.BLL.WMS.SODTO>;
            if (item == null)
                return;

            gvExport.DataSource = item;
            gvExport.DataBind();
            GridViewExportUtil.Export("Sales Orders", gvExport);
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

        protected void chkCustomKit_CheckedChanged(object sender, EventArgs e)
        {
            var chkCustomKit = sender as CheckBox;
            if (chkCustomKit == null)
                return;

            var gvr = chkCustomKit.Parent.Parent as GridViewRow;
            if (gvr == null)
                return;

            Panel pnlKitDate = (Panel)gvr.FindControl("pnlKitDate");
            DropDownList ddlBomLotID = (DropDownList)gvr.FindControl("ddlBomLotID");

            var hdnProdID = gvr.FindControl("hdnProdID") as HiddenField;
            if (hdnProdID == null)
                return;

            if (chkCustomKit.Checked)
            {
                long prodSuppID = Convert.ToInt64(hdnProdID.Value);

                var dsTemp = WMSServiceProxy.wsGetOutstandingCustomKitForOutgoingStock(Globals.LoggedinUserID().Value, CurrentWarehouseID, prodSuppID);
                ddlBomLotID.DataSource = dsTemp;
                ddlBomLotID.DataBind();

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

        #endregion

        #region Dropdown List Events

        protected void ddlPackingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlBulkCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 2;

            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            {
                DropDownList ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
                ddlCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
            }
        }

        #endregion

        #region Grid Events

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

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //James 2011-04-26 GetDataFromWebService Binding
                var sodto = e.Row.DataItem as QI.BLL.WMS.SODTO;
                if (sodto == null)
                    return;

                var hdnOrderType = e.Row.FindControl("hdnOrderType") as HiddenField;
                if (hdnOrderType != null)
                    hdnOrderType.Value = ((int)SubOrderType.SO).ToString();

                var chkCheck = e.Row.FindControl("chkCheck") as CheckBox;
                if (chkCheck != null && sodto.AvailableQty < sodto.Quantity)
                    chkCheck.Visible = false;

                var lblOrderType = e.Row.FindControl("lblOrderType") as Label;
                lblOrderType.Text = sodto.OrderType;

                var shipNoCell4 = e.Row.Cells[5];
                shipNoCell4.Attributes.Add("onClick", string.Format("javascript:window.open('../Reports/ShipmentHistory.aspx?vikatakavi={0}','{1}','height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1')",sodto.ShipNo, sodto.ShipNo));

                // Modified by Jay Chung(2011-2-9) for Shipment Detail
                var prodCell5 = e.Row.Cells[6];
                prodCell5.Attributes.Add("onClick", string.Format("javascript:GetReport('./Reports/ShipmentDetail.aspx','ShipmentDetail', '{0}');",e.Row.Cells[6].Text));

                // Added by Jay Chung(2011-2-9) for Product List
                var prodCell6 = e.Row.Cells[7];
                var prodCell8 = e.Row.Cells[8];
                prodCell6.Attributes.Add("onClick", string.Format("javascript:parent.GetInventoryPopup('{0}');",sodto.ProductSupplimentID));
                prodCell8.Attributes.Add("onClick", string.Format("javascript:parent.GetInventoryPopup('{0}');",sodto.ProductSupplimentID)); //Steven 2011-07-21 Add link to the product name

                if (sodto.ComboProdSupplimentID.HasValue)
                {
                    var prodCell7 = e.Row.Cells[10]; //Steven 2011-07-21
                    prodCell7.Attributes.Add("onClick", string.Format("javascript:parent.GetInventoryPopup('{0}');",sodto.ComboProdSupplimentID));
                }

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

                    ddl.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
                    ddl.Visible = ddlPackingType.Visible;
                }
                else
                {
                    ddl.Visible = false;
                }
            }
        }

        protected void gvwOrderLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            Int64 OrderLineID = Convert.ToInt64(gvwOrderLine.SelectedValue);
            if (OrderLineID != 0)
            {
                OrderLine orderline = OrderLine.GetOrderLineByID(OrderLineID);
                if (orderline != null)
                {
                    OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                    lastSearch = "SearchByWMSSO";
                    GetDataFromWebservice(false);
                    this.PopupMsg("WMS-SO deleted successfully.");
                }

            }
        }

        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {//James 2011-04-26
            var datasource = Session["DataSource"] as System.Collections.Generic.List<QI.BLL.WMS.SODTO>;

            if (datasource != null)
            {
                gvwOrderLine.PageIndex = e.NewPageIndex;
                gvwOrderLine.DataSource = datasource;
                gvwOrderLine.DataBind();
            }
        }

        #endregion

        #region Direct Packing skip Picking Process Added on 26 sept 2009
        #endregion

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
                res = "Please Input a valid Product.";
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



        #region Business Logic Handler

        private string GetBulkCourierSelectedValue()
        {
            string item = Request[ddlBulkCourier.UniqueID];

            return item == null ? "0" : item;
        }

        private string GetPackingTypeSelectedValue()
        {
            string item = Request[ddlPackingType.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetPOTypeSelectedValue()
        {
            string item = Request[ddlPOType.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetProductCodeSelectedValue()
        {
            string value = string.Empty;
            return value = Validation.GetProductCode(txtProduct.Text);
        }

        [Obsolete("", true)]
        private string GetddlProductName1SelectedValue()
        {
            return string.Empty;
        }

        [Obsolete("", true)]
        private string GetProductSupplimentProductSupplimentIDListSelectedValue()
        {
            return string.Empty;
        }

        private string GetCountryCountryCodeListSelectedValue()
        {
            string item = Request[ddlValidCountryCountryCodeList.UniqueID];
            return item == null ? "0" : item;
        }
        //James 2011-04-26 Outgoing GetDataFromWebService Update Start
        private void GetDataFromWebservice(bool isBulkSearch)
        {
            try
            {
                var wsUtility = new wsLogin.wsUtility();

                ViewState["LastSearchBy"] = lastSearch;
                string ErrorMsg = "";
                var BulkShipNoList = new List<string>();//James 2011-05-26
                var BulkProdCodeList = new List<string>();//James 2011-05-26

                #region Normal search

                int YearFrom = 0;
                if (txtYearFrom.Text.Trim() != "")
                    YearFrom = Convert.ToInt32(txtYearFrom.Text.Trim());

                int YearTo = 0;
                if (txtYearTo.Text.Trim() != "")
                    YearTo = Convert.ToInt32(txtYearTo.Text.Trim());
                int WeekFrom = 0;
                if (txtWeekFrom.Text.Trim() != "")
                    WeekFrom = Convert.ToInt32(txtWeekFrom.Text.Trim());
                int weekTo = 0;
                if (txtToWeek.Text.Trim() != "")
                    weekTo = Convert.ToInt32(txtToWeek.Text.Trim());

                var msg = Validation.CheckDateParameters(YearFrom, YearTo, WeekFrom, weekTo);
                if (!string.IsNullOrEmpty(msg))
                {
                    PopupMsg(msg); return;
                }

                string productcode = String.Empty;
                if (!isSearchByShip || lastSearch.Equals("Mixed"))
                {
                    if (!isBulkSearch)
                    {
                        productcode = GetProductCodeSelectedValue();
                        if (productcode.Equals(""))
                        {
                            productcode = String.Empty;
                        }
                        else if (!Globals.IsNumeric(productcode))
                        {
                            PopupMsg(productcode);
                            return;
                        }
                    }
                }
                string Status = "Normal Outstanding";

                #endregion

                #region Bulk Search

                int SearchType = 1;

                //James 2011-05-26 s
                if (isSearchByShip)
                {
                    if (isBulkSearch)
                    {
                        SearchType = 1;
                        foreach (string lt in SearchShipNos)
                        {
                            BulkShipNoList.Add(lt);
                        }
                    }
                }
                else
                {
                    SearchType = 2;
                    foreach (ListItem lt in lstProducts.Items)
                    {
                        BulkProdCodeList.Add(lt.Value.ToString().Trim());
                    }
                }

                if (isBulkSearch)
                {
                    if (SearchType == 1)
                    {
                        if (BulkShipNoList.Count == 0)
                        {
                            lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                            return;
                        }
                    }
                    else
                    {
                        if (BulkProdCodeList.Count == 0)
                        {
                            lblMsg.Text = "Please add list of Products  to search list  before you search.";
                            return;
                        }
                    }
                }

                #endregion

                //Construct Parameters Start
                var Parameters = new SOListSearchParameters();
                if (lastSearch.Equals("SearchByShip"))
                {
                    Parameters.CountryCode = String.Empty;
                    Parameters.CurrentWarehouseID = this.CurrentWarehouseID;
                    Parameters.GroupStatus = Status;
                    Parameters.IRID = String.Empty;
                    Parameters.isBulkSearch = isBulkSearch;
                    Parameters.isClientSearch = isClientSearch;
                    Parameters.isSearchByShip = isSearchByShip;
                    Parameters.OrderNo = String.Empty;
                    Parameters.ProductCodeSelected = String.Empty;
                    Parameters.SearchType = SearchType;
                    Parameters.ShipNo = shipno;
                    Parameters.WeekFrom = 0;
                    Parameters.WeekTo = 0;
                    Parameters.YearFrom = 0;
                    Parameters.YearTo = 0;
                    Parameters.UserID = Convert.ToInt32(User.Identity.Name);

                    Parameters.BulkProdCodeList = BulkProdCodeList.ToArray();
                    Parameters.BulkShipNoList = BulkShipNoList.ToArray();
                }
                else if (lastSearch.Equals("SearchByProd"))
                {
                    Parameters.CountryCode = String.Empty;
                    Parameters.CurrentWarehouseID = this.CurrentWarehouseID;
                    Parameters.GroupStatus = Status;
                    Parameters.IRID = String.Empty;
                    Parameters.isBulkSearch = isBulkSearch;
                    Parameters.isClientSearch = isClientSearch;
                    Parameters.isSearchByShip = isSearchByShip;
                    Parameters.OrderNo = String.Empty;
                    Parameters.ProductCodeSelected = String.Empty;
                    Parameters.SearchType = SearchType;
                    Parameters.ShipNo = 0;
                    Parameters.WeekFrom = 0;
                    Parameters.WeekTo = 0;
                    Parameters.YearFrom = 0;
                    Parameters.YearTo = 0;
                    Parameters.UserID = Convert.ToInt32(User.Identity.Name);

                    Parameters.BulkProdCodeList = BulkProdCodeList.ToArray();
                    Parameters.BulkShipNoList = BulkShipNoList.ToArray();
                }
                else
                {
                    Parameters.CountryCode = ddlValidCountryCountryCodeList.SelectedValue;
                    Parameters.CurrentWarehouseID = this.CurrentWarehouseID;
                    Parameters.GroupStatus = Status;
                    Parameters.IRID = txtIRID.Text.Trim();
                    Parameters.isBulkSearch = isBulkSearch;
                    Parameters.isClientSearch = isClientSearch;
                    Parameters.isSearchByShip = isSearchByShip;
                    Parameters.OrderNo = txtOrderNo.Text.Trim();
                    Parameters.ProductCodeSelected = productcode;
                    Parameters.SearchType = SearchType;
                    Parameters.ShipNo = shipno;
                    Parameters.WeekFrom = WeekFrom;
                    Parameters.WeekTo = weekTo;
                    Parameters.YearFrom = YearFrom;
                    Parameters.YearTo = YearTo;
                    Parameters.UserID = Convert.ToInt32(User.Identity.Name);

                    Parameters.BulkProdCodeList = BulkProdCodeList.ToArray();
                    Parameters.BulkShipNoList = BulkShipNoList.ToArray();
                }

                //Get Search result
                ErrorMsg = WMSServiceProxy.OutgoingGetDataFromWebService(ref Parameters);

                //If ISMResult has value, then bind data into the gvwISMResult view.
                panelWSResult.Visible = false;
                if (Parameters.ISMResult != null)
                {
                    if (Parameters.ISMResult.Tables.Count > 0)
                    {
                        if (Parameters.ISMResult.Tables[0].Rows.Count > 0)
                        {
                            gvwISMResult.DataSource = Parameters.ISMResult;
                            gvwISMResult.DataBind();
                            panelWSResult.Visible = true;
                        }
                    }
                }

                //Save WSSOlist into Session
                var remarkDict = new System.Collections.Generic.Dictionary<string, string>();
                var WSSoList = new OrderLine.ListOrderLine();
                foreach (var item in Parameters.SOList)
                {
                    if (item.IsProdMainNull)
                    {
                        var newOrderLine = new OrderLine(item.OrderIndex, 1, item.ComboProdSupplimentID, item.ProductSupplimentID, 1, item.Quantity, Convert.ToInt32(item.ItemNo), item.StorageUOM, Convert.ToInt16(item.Year).ToString(), Convert.ToInt16(item.Week).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, item.OrderNo, Convert.ToDecimal(item.ShipNo), 0, null, HttpUtility.HtmlEncode(item.Address), item.CountryCode, item.IRID, null, null, null, null, null, null, null);
                        newOrderLine.CompanyName = item.CompanyName;
                        WSSoList.Add(newOrderLine);
                    }
                    else
                    {
                        var newOrderLine = new OrderLine(item.OrderIndex, 1, null, item.ProductSupplimentID, null, item.Quantity, Convert.ToInt32(item.ItemNo), item.StorageUOM, Convert.ToInt16(item.Year).ToString(), Convert.ToInt16(item.Week).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, item.OrderNo, Convert.ToDecimal(item.ShipNo), 0, null, HttpUtility.HtmlEncode(item.Address), item.CountryCode, item.IRID, null, null, null, null, null, null, null);
                        newOrderLine.CompanyName = item.CompanyName;
                        WSSoList.Add(newOrderLine);
                    }

                    if (!remarkDict.ContainsKey(item.ShipNo))
                        remarkDict.Add(item.ShipNo, HttpUtility.HtmlEncode(item.Address));
                }

                Session["RemarkDict"] = remarkDict;
                Session["WSSoList"] = WSSoList;

                var datasource = Parameters.SOList.ToList<QI.BLL.WMS.SODTO>();

                Session["DataSource"] = datasource;

                gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OutgoingNewShipmentSize"].ToString());
                gvwOrderLine.Columns[1].Visible = false;
                gvwOrderLine.DataSource = datasource;
                gvwOrderLine.DataBind();

                //Record Down the valid shipnos
                ValidShipNos = datasource.Select(item => item.ShipNo).ToList();

                lblTotalShipments.Text = "Total shipments: " + Parameters.SOList.Count();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;
                lblMsg.Text = ErrorMsg;

                if (string.IsNullOrEmpty(ErrorMsg))
                    return;
                PopupMsg(ErrorMsg);
            }
            catch (Exception ex)
            {
                var errmsg = "New Shipments Search Fail.";
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errmsg + "Outgoing-Ship No Process-New Shipments: " + ex.Message,
                    Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(errmsg);
            }
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            Response.ClearHeaders();
            Response.ClearContent();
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

        private void GetQCForm(Int64 Orderlineid)
        {
            Context.Server.Execute(Context.Request.ApplicationPath + "/Outgoing/WordTemplate.aspx?vikatakavi=" + Orderlineid.ToString(), true);
        }

        #endregion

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

        public class ProductXML
        {
            public long ProductSupplimentID { get; set; }
            public string ProductID { get; set; }
            public string ProductDesc { get; set; }
        }
    }
}