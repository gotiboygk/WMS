//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     06-May-2011   Steven              Updated the function of btnConfirmClick & GetDataFromWebService.
//                                       Put the logical part into WMSService.
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

using QI.WS;
using QI.BLL.WMS;

using Excel;
using QI.BLL.Inventory;
using System.Collections;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_PickingPacked : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;
        protected void Page_Load(object sender, EventArgs e)
        {
            btnConfirm.Visible = this.IsInRole(Modules.SO_Picking, AccessLevel.WriteAccess);
            aceProduct.ServiceMethod = "wsGetProdList";
            aceProduct_Bulk.ServiceMethod = "wsGetProdList";

            base.Page_Load(sender, e);
        }
        protected void btnRefreshProd_Click(object sender, EventArgs e)
        {

        }


        [System.Web.Services.WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string[] wsGetProdList(string prefixText, int count)
        {
            var service = new QI.BLL.Inventory.WMSQNDBService();
            service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            service.SetPolicy("ClientPolicy");
            return service.wsGetProdList(prefixText, count);
        }


        private void showAll()
        {
            var parameter = new PickShipmentsSearchParameters();
            parameter.currentWarehouseID = this.CurrentWarehouseID;
            parameter.IRID = string.Empty;
            parameter.shipNo = 0;
            parameter.yearFrom = 0;
            parameter.yearTo = 0;
            parameter.weekFrom = 0;
            parameter.weekTo = 0;
            parameter.validCountryCode = string.Empty;
            var orderlines = WMSServiceProxy.GetPickPackShipment(string.Empty, false, parameter);

            Session["OutgoingPicking_List"] = orderlines;
            gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OutgoingPickingSize"].ToString());

            gvwOrderHeader.DataSource = orderlines;
            gvwOrderHeader.DataBind();
        }
        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            showAll();
        }

        public string ViewShip(string OrderheaderID)
        {
            return String.Format(@"return ViewShip('{0}');", OrderheaderID.ToString());
        }

        public string GetSummary(object orderslines)
        {
            StringBuilder str = new StringBuilder();

            if (orderslines != null)
            {
                OrderLine.ListOrderLine orders = (OrderLine.ListOrderLine)orderslines;
                foreach (OrderLine order in orders)
                {
                    str.Append("&nbsp;&nbsp;" + order.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + order.ProductSupplimentBySubProductSupplimentID.ProductID + ")<br>");

                }
            }
            return str.ToString();
        }

        protected void btnScanner_Click(object sender, EventArgs e)
        {
            //if (txtAirwayBill.Text != "" && txtLMID.Text != "")
            if (txtAirwayBill.Text != "")
            {
                bool isMatched = false;
                //bool isProdMatched = true;

                foreach (GridViewRow row in gvwOrderHeader.Rows)
                {
                    CheckBox chk = (CheckBox)row.FindControl("chkCheck");
                    Label lbl = (Label)row.FindControl("lblAWB");
                    //TextBox txt = (TextBox)row.FindControl("txtProdLMID");
                    lblMsg.Text = "";
                    if (!chk.Checked && lbl.Text.Equals(txtAirwayBill.Text))
                    {
                        isMatched = true;
                        chk.Checked = true;
                        row.ForeColor = System.Drawing.Color.Green;
                        /*
                        Inventory inventory = Inventory.GetInventoryByID(txtLMID.Text);
                        if (inventory != null)
                        {
                            int Qty = Convert.ToInt32(((Label)row.FindControl("lblQty")).Text);
                            Int64 ProductID = Convert.ToInt32(((HiddenField)row.FindControl("hdnProdID")).Value);

                            if (Convert.ToInt64(inventory.ProductSupplimentID) == ProductID)
                            {
                                if ((int)inventory.ReservedQuantity >= Qty)
                                {
                                    chk.Checked = true;
                                    row.ForeColor = System.Drawing.Color.Green;
                                    txt.Text = txtLMID.Text;
                                    row.ToolTip = "Matched";
                                    lblMsg.Text = "  Done.";
                                }
                                else
                                {
                                    row.ForeColor = System.Drawing.Color.Red;
                                    row.ToolTip = "Insufficient Inventory at specified location.";
                                    lblMsg.Text = "Insufficient Inventory at specified location.";
                                }
                            }
                            else
                            {
                                row.ForeColor = System.Drawing.Color.Red;
                                row.ToolTip = "Product Not Matched.";
                                lblMsg.Text = "Product Not Matched."; 

                            }
                        }
                        else
                        {
                            row.ForeColor = System.Drawing.Color.Red;
                            row.ToolTip = "Invalid LMID.";
                            lblMsg.Text = "Invalid LMID.";
                        }
                         break;
                        */

                    }
                    //else
                    //    if(!chk.Checked)
                    //        row.ForeColor = System.Drawing.Color.White;


                }
                if (!isMatched)
                    lblMsg.Text = " Not Matched";
            }
            txtAirwayBill.Text = "";
            //txtLMID.Text = "";

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh_scannerWatcher", "StartWatcher();", true);

        }


        /// <summary>
        /// Updated by Steven 2011-05-05 btnConfirm_Click Start
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string errMsg = "";
            Hashtable ht = new Hashtable();

            var packedShipmentList = new List<PickPackedShipmentInfo>();
            var manualPickList = new List<ManualPickDTO>();

            try
            {
                if (gvwOrderHeader.Rows.Count == 0)
                    return;

                // Get the shipmentInfo of selected rows
                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
                    if (chkCheck == null || !chkCheck.Checked | !chkCheck.Visible)
                        continue;

                    if (!is1Checked)
                        is1Checked = true;

                    var subProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                    PickPackedShipmentInfo packedShipment = new PickPackedShipmentInfo();

                    packedShipment.RowIndex = gvrow.RowIndex;
                    packedShipment.OrderLineID = Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value);
                    packedShipment.OrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                    packedShipment.SubProductSupplimentID = subProductSupplimentID;
                    packedShipment.SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                    packedShipmentList.Add(packedShipment);

                    // Get manual pick list
                    if (Session["ManualPick2#" + subProductSupplimentID.ToString()] != null)
                    {//Manual Pick List contains the Sub Product Suppliment ID.
                        if (!manualPickList.Exists(x => x.ProductSupplimentID == subProductSupplimentID))
                        {
                            var tempManualPickList = (List<ManualPickDTO>)Session["ManualPick2#" + subProductSupplimentID.ToString()];
                            manualPickList.AddRange(tempManualPickList);
                        }
                    }
                }
                //If no record selected, return
                if (!is1Checked)
                {
                    errMsg = "Please select a item to process packing";
                    PopupMsg(errMsg);
                    return;
                }

                // Construct parameter
                var parameter = new PickPackedShipmentsParameter();
                parameter.PackedShipmentList = packedShipmentList.ToArray();
                parameter.ErrMsg = errMsg;
                parameter.CurrentWarehouseID = this.CurrentWarehouseID;
                parameter.MAXROWS = MAXROWS;
                parameter.ManualPickList = manualPickList.ToArray();
                parameter.userID = Globals.LoggedinUserID();
                //Call web service function to proceed update
                isValid = WMSServiceProxy.OutgoingPickConfirm(ref parameter);
                errMsg = parameter.ErrMsg;

                //If error happens
                if (!isValid)
                {
                    PopupMsg(errMsg);
                    if (parameter.returnedRow != -1)
                    {
                        gvwOrderHeader.Rows[parameter.returnedRow].ForeColor = System.Drawing.Color.Red;
                    }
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
                    return;
                }
                else//If successful
                {
                    var returnInventoryList = parameter.returnedInventoryList;
                    if (returnInventoryList.Count() == 0)
                    {
                        PopupMsg("Picked process cannot completed. Please try again");
                        return;
                    }
                    else
                        Session["CurrentPickList"] = returnInventoryList;

                    if (ViewState["LastSearchBy"] != null)
                    {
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
                    gvwOrderHeader.DataSource = null;
                    gvwOrderHeader.DataBind();
                    return;
                }
            }
            catch (Exception ex)
            {
                errMsg = ex.Message;
                PopupMsg(errMsg);
            }
        }
        // Updated by Steven 2011-05-05 btnConfirm_Click End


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

        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[12].Text = "To Warehouse";//James 2011-05-12 change index from 11 to 12
                else
                    e.Row.Cells[12].Text = "IRID";//James 2011-05-12 change index from 11 to 12
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var orderline = e.Row.DataItem as STPickPackedShipmentsModel;

                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                if (ckbCusKit != null)
                {
                    ckbCusKit.Checked = (orderline.isCusKit != null & orderline.isCusKit != 0);
                }
            }
        }

        #endregion


        #region Search Area

        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
        }


        bool isSearchByShip = true;
        protected void btnBultSearch_Click(object sender, EventArgs e)
        {
            if (((Button)sender).ID == "btnSearchByShip")
            {
                lastSearch = "SearchByShip";
                isSearchByShip = true;
            }
            else
            {
                lastSearch = "SearchByProd";
                isSearchByShip = false;
            }
            GetDataFromWebservice(true);
        }

        private void GetDataFromWebservice(bool isBulkSearch)
        {
            var parameter = new PickShipmentsSearchParameters();
            ViewState["LastSearchBy"] = lastSearch;
            var searchList = new System.Text.StringBuilder();
            parameter.currentWarehouseID = this.CurrentWarehouseID;

            if (lastSearch.Equals("SearchByWMSSO") || lastSearch.Equals("SearchByReship"))
            {
                parameter.courier = ddlCourier.SelectedValue;
            }
            else if (isBulkSearch)
            {
                if (isSearchByShip)
                {
                    parameter.searchType = 1;
                    foreach (ListItem lt in lstSearchValues.Items)
                    {
                        searchList.Append(lt.Value).Append(",");
                    }
                }
                else
                {
                    parameter.searchType = 2;
                    foreach (ListItem lt in lstProducts.Items)
                    {
                        searchList.Append(lt.Value).Append(",");
                    }
                }
                if (searchList.Length <= 0)
                {
                    if (parameter.searchType == 1)
                        lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                    else
                        lblMsg.Text = "Please add list of Products  to search list  before you search.";

                    return;
                }
                parameter.searchList = searchList.ToString();
            }
            else
            {
                if (txtYearFrom.Text.Trim() != "")
                    parameter.yearFrom = Convert.ToInt32(txtYearFrom.Text.Trim());

                if (txtYearTo.Text.Trim() != "")
                    parameter.yearTo = Convert.ToInt32(txtYearTo.Text.Trim());

                if (txtWeekFrom.Text.Trim() != "")
                    parameter.weekFrom = Convert.ToInt32(txtWeekFrom.Text.Trim());

                if (txtToWeek.Text.Trim() != "")
                    parameter.weekTo = Convert.ToInt32(txtToWeek.Text.Trim());

                var msg = Validation.CheckDateParameters(parameter.yearFrom, parameter.yearTo, parameter.weekFrom, parameter.weekTo);
                if (!string.IsNullOrEmpty(msg))
                {
                    PopupMsg(msg); return;
                }

                if (txtShipNo.Text.Trim() != "")
                    parameter.shipNo = Convert.ToDecimal(txtShipNo.Text.Trim());

                var productCode = Validation.GetProductCode(txtProduct.Text);
                if (Globals.IsNumeric(productCode))
                {
                    //To get the productSupplID
                    parameter.productID = ProductSuppliment.GetProductSupplimentByCode(productCode).ProductSupplimentID;
                }
                else if (string.IsNullOrEmpty(productCode))
                {
                    parameter.productID = null;
                }
                else
                {
                    PopupMsg(productCode);
                    return;
                }

                //if (ddlUserUserIDList.SelectedValue != "")
                //    parameter.userId = Convert.ToInt32(ddlUserUserIDList.SelectedValue);

                if (txtOrderDate.Text.Trim() != "")
                    parameter.orderDate = Convert.ToDateTime(txtOrderDate.Text.Trim());

                parameter.IRID = txtIRID.Text.Trim();
                parameter.courier = ddlCourier2.SelectedValue;
                parameter.batchNo = txtBatchNo.Text.Trim();
                parameter.lotNo = txtLotNo.Text.Trim();
                parameter.validCountryCode = ddlValidCountryCountryCodeList.SelectedValue;
            }
            var result = WMSServiceProxy.GetPickPackShipment(lastSearch, isBulkSearch, parameter);

            Session["OutgoingPicking_List"] = result;
            gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OutgoingPickingSize"].ToString());
            gvwOrderHeader.DataSource = result;
            gvwOrderHeader.DataBind();
        }


        protected void btnAddSearch_Click(object sender, EventArgs e)
        {
            if (((Button)sender).ID == "btnAddSearchByShip")
            {
                if (txtSearchValue.Text.Trim() != "")
                {
                    if (lstSearchValues.Items.FindByText(txtSearchValue.Text.Trim()) == null)
                        lstSearchValues.Items.Add(new ListItem(txtSearchValue.Text.Trim()));
                }

                if (lstSearchValues.Items.Count > 0)
                {
                    lstSearchValues.Visible = true;
                    btnRemoveSearchByShip.Visible = true;
                    btnSearchByShip.Visible = true;
                }
            }
            else
            {
                var errmsg = lstProducts.AddSearchProduct(txtProduct_Bulk.Text, true);
                if (!string.IsNullOrEmpty(errmsg))
                    PopupMsg(errmsg);

                if (lstProducts.Items.Count > 0)
                {
                    lstProducts.Visible = true;
                    btnRemoveSearchByProd.Visible = true;
                    btnSearchByProd.Visible = true;
                }
            }

        }

        protected void btnSearchTransfer_Click(object sender, EventArgs e)
        {
            if (ddlPOType.SelectedValue == "3")
                lastSearch = "SearchByWMSSO";
            else if (ddlPOType.SelectedValue == "2")
                lastSearch = "SearchByReship";
            GetDataFromWebservice(false);
        }

        protected void btnBultSearchRomove_Click(object sender, EventArgs e)
        {
            if (lstSearchValues.Items.Count > 0)
            {
                if (lstSearchValues.SelectedIndex > -1)
                    lstSearchValues.Items.RemoveAt(lstSearchValues.SelectedIndex);
            }

            if (lstSearchValues.Items.Count == 0)
            {
                lstSearchValues.Visible = false;
                btnRemoveSearchByShip.Visible = false;
                btnSearchByShip.Visible = false;
            }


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


        #endregion

        private void HideAndSeek()
        {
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

        #region ShipNo Download and upload area
        protected void btnDownloadShip_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=ShipSearchTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipSearchTemplate.xls"));
            Response.End();
        }

        protected void btnUpdateShipNo_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            try
            {
                if (!fuExcel.HasFile)
                {
                    PopupMsg("Please select file to upload."); return;
                }

                bool istrue = false;
                ExcelDataReader excelReader = new ExcelDataReader(fuShipNoUpload.FileContent, true);
                fuShipNoUpload.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count == 1)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row[0] != DBNull.Value)
                            {
                                if (Globals.IsNumeric(row[0]))
                                {
                                    lstSearchValues.Items.Add(new ListItem(row[0].ToString()));
                                }
                            }
                        }
                    }
                }

                if (lstSearchValues.Items.Count > 0)
                {
                    lstSearchValues.Visible = true;
                    btnRemoveSearchByShip.Visible = true;
                    btnSearchByShip.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrMsg = ex.Message;
                this.PopupMsg(ErrMsg);
            }
        }

        #endregion


        #region Export to excel

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {
                GridViewExportUtil.Export("ShipmentsList", gvwOrderHeader);
            }
        }

        #endregion


        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=AWBTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/AWBTemplate.xls"));
            Response.End();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            int k = 0;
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

                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count > 1)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (dr[0] != DBNull.Value && dr[1] != DBNull.Value)
                            {
                                if (Globals.IsNumeric(dr[0]) && !String.IsNullOrEmpty(dr[1].ToString()))
                                {
                                    foreach (GridViewRow row in gvwOrderHeader.Rows)
                                    {
                                        if (((Label)row.FindControl("lblShipNo")).Text != dr[0].ToString() && ((Label)row.FindControl("lblAWB")).Text != dr[1].ToString())
                                        {
                                            ((CheckBox)row.FindControl("chkCheck")).Checked = true;
                                            k += 1;
                                        }
                                    }
                                }
                                else
                                {
                                    ErrMsg = "Invalid data.";
                                }
                            }
                        }
                    }
                    else
                        ErrMsg = "Uploaded file is not in a specified format, please download the excel template, fill in the details and upload.";
                }
                else
                    ErrMsg = "Please enter the details, before you upload.";
            }
            catch (Exception ex)
            {
                // ErrMsg = "Incorrect format. Please check and upload again.";
                ErrMsg = ex.Message;
            }

            if (ErrMsg != "")
                PopupMsg(ErrMsg);

            if (k > 0)
                PopupMsg(k.ToString() + " record(s) matched.");

        }

        protected void btnConfirmPick_Click(object sender, EventArgs e)
        {

            bool is1Checked = false;
            Hashtable ht = new Hashtable();
            Hashtable ht1 = new Hashtable();
            Hashtable ht2 = new Hashtable();

            bool isConcurrent = false;
            if (gvwOrderHeader.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    bool isCustomKit = false;
                    gvrow.ForeColor = System.Drawing.Color.Black;


                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {

                        if (!is1Checked)
                            is1Checked = true;

                        ////use back for check
                        //OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value)).Clone();

                        ////since this is awb process, therefore description should be null or a num if bom
                        ////else error.
                        //isCustomKit = !string.IsNullOrEmpty(orderline.IsCusKit);

                        isCustomKit = ((CheckBox)gvrow.FindControl("ckbCusKit")).Checked;
                        decimal ShipNo = Convert.ToDecimal(((Label)gvrow.FindControl("lblShipNo")).Text);

                        int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                        if (hdnOrderType != Convert.ToInt32(SubOrderType.SO))
                        {
                            if (isCustomKit)
                            {
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + 0;
                                else
                                    ht1.Add(SubProductSupplimentID, 0);

                                //ht2.Add(SubProductSupplimentID, SubQuantity);

                                if (ht2.ContainsKey(SubProductSupplimentID))
                                    ht2[SubProductSupplimentID] = Convert.ToInt32(ht2[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht2.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                            }
                        }
                        else
                        {
                            if (isCustomKit)
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + 0;
                                else
                                    ht.Add(SubProductSupplimentID, 0);

                                //ht2.Add(SubProductSupplimentID, SubQuantity);

                                if (ht2.ContainsKey(SubProductSupplimentID))
                                    ht2[SubProductSupplimentID] = Convert.ToInt32(ht2[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht2.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht.Add(SubProductSupplimentID, SubQuantity);
                            }
                        }

                    }
                }
            }
            if (ht.Count > 0 || ht1.Count > 0)
            {
                Session["picklist21"] = ht;
                Session["picklist22"] = ht1;
                Session["picklist23"] = ht2;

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

        protected void gvwOrderHeader_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["OutgoingPicking_List"] == null)
                return;

            var datasource = Session["OutgoingPicking_List"] as STPickPackedShipmentsModel[];

            if (datasource != null)
            {
                gvwOrderHeader.PageIndex = e.NewPageIndex;
                gvwOrderHeader.DataSource = datasource;
                gvwOrderHeader.DataBind();
            }
        }
    }
}