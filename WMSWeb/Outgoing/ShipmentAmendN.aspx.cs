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
using System.IO;
using System.Linq;
using System.Web;
using System.Data;
using System.Text;
using System.Net.Mail;
using System.Web.UI;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;

using QI.WS;
using QI.BLL.WMS;

using Excel;
using System;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_UnpackShipment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Server.ScriptTimeout = 1000;
            btnUnpack.Visible = this.IsInRole(Modules.Unpack, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
            }

            aceProduct.ServiceMethod = "wsGetProdList";
            aceSProduct.ServiceMethod = "wsGetProdList";
            base.Page_Load(sender, e);
        }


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


        private void showAll()
        {
            OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, null, null));
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, null, null));
            gvwOrderHeader.DataSource = orders;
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
                    e.Row.Cells[11].Text = "To Warehouse";
                else
                    e.Row.Cells[11].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var shipmentAmendItem = e.Row.DataItem as OutgoingShipmentAmendModel;
                if ((int)shipmentAmendItem.SubOrderType == (int)SubOrderType.StockTransferOut)
                    e.Row.Cells[11].Text = shipmentAmendItem.WarehouseName;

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
            try
            {
                ViewState["LastSearchBy"] = lastSearch;

                OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
                var parameter = new OutgoingSOAmendSearchParameter();
                var amendList = new List<OutgoingShipmentAmendModel>();

                SubOrderType subOrderType = SubOrderType.SO;
                if (ddlPOType.SelectedValue == "1")
                    subOrderType = SubOrderType.SO;
                else if (ddlPOType.SelectedValue == "2")
                    subOrderType = SubOrderType.ReShipment;
                else if (ddlPOType.SelectedValue == "3")
                    subOrderType = SubOrderType.StockTransferOut;

                parameter.isBulkSearch = isBulkSearch;
                parameter.SubOrderType = Convert.ToInt32(subOrderType);
                parameter.WarehouseID = this.CurrentWarehouseID;

                if (isBulkSearch)
                {
                    #region Bulk Search
                    int SearchType = (isSearchByShip ? 1 : 2);
                    StringBuilder Searchlist = new StringBuilder();

                    if (isSearchByShip)
                    {
                        foreach (ListItem lt in lstSearchValues.Items)
                        {
                            Searchlist.Append(lt.Value + ",");
                        }
                    }
                    else
                    {
                        foreach (ListItem lt in lstProducts.Items)
                        {
                            Searchlist.Append(lt.Value + ",");
                        }
                    }

                    if (Searchlist.Length <= 0)
                    {
                        if (SearchType == 1)
                            lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                        else
                            lblMsg.Text = "Please add list of Products  to search list  before you search.";

                        return;
                    }

                    #endregion

                    parameter.SearchType = SearchType;
                    parameter.SearchList = Searchlist.ToString();
                }
                else
                {
                    DateTime? orderdate = null;
                    if (txtOrderDate.Text != "")
                        orderdate = Convert.ToDateTime(txtOrderDate.Text);

                    if (txtProduct.Text != string.Empty)
                    {
                        var product = GetProductSupplimentForNormal();
                        if (product == null)
                        {
                            PopupMsg("Product input was not correct, please check.");
                            return;
                        }
                        else
                        {
                            parameter.ProductID = product.ProductSupplimentID;
                        }
                    }
                    else
                        parameter.ProductID = null;

                    parameter.ValidCountryCode = ddlValidCountryCountryCodeList.SelectedValue;
                    parameter.YearFrom = (txtYearFrom.Text != "" ? Convert.ToInt32(txtYearFrom.Text) : 0);
                    parameter.YearTo = (txtYearTo.Text != "" ? Convert.ToInt32(txtYearTo.Text) : 0);
                    parameter.WeekFrom = (txtWeekFrom.Text != "" ? Convert.ToInt32(txtWeekFrom.Text) : 0);
                    parameter.WeekTo = (txtToWeek.Text != "" ? Convert.ToInt32(txtToWeek.Text) : 0);
                    parameter.Shipno = (txtShipNo.Text != "" ? Convert.ToDecimal(txtShipNo.Text) : 0);
                    parameter.IRID = txtIRID.Text;
                    parameter.CourierID = ddlCourier2.SelectedValue;
                    parameter.BatchNo = txtBatchNo.Text;
                    parameter.LotNo = txtLotNo.Text;
                    parameter.UserID = null;
                    parameter.OrderDate = orderdate;
                }

                Session["SOAmendSearchCriteria"] = parameter;
                this.gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OutgoingSOAmendSize"]);
                this.gvwOrderHeader.DataSourceID = objOrderLine.ID;
                this.gvwOrderHeader.DataBind();
            }
            catch (Exception ex)
            {
                PopupMsg(ex.Message);
            }
        }

        protected void btnAddSearch_Click(object sender, EventArgs e)
        {
            if (((Button)sender).ID == "btnAddSearchByShip")
            {
                if (txtSearchValue.Text != "")
                {
                    if (lstSearchValues.Items.FindByText(txtSearchValue.Text) == null)
                        lstSearchValues.Items.Add(new ListItem(txtSearchValue.Text));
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
                var product = GetProductSupplimentForBulk();

                if (product != null)
                {
                    if (lstProducts.Items.FindByText(product.DefaultLookUpText) == null)
                        lstProducts.Items.Add(new ListItem(product.DefaultLookUpText, product.ProductSupplimentID.ToString()));
                }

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
                if (!fuShipNoUpload.HasFile)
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

        /// <summary>
        /// Get the productSupplimentID of product text box.
        /// </summary>
        /// <returns>Return productSupplimentID; if product input was not correct, return -1; if not value input, return null</returns>
        private ProductSuppliment GetProductSupplimentForNormal()
        {
            if (txtProduct.Text.Length >= 10)
            {
                return ProductSuppliment.GetProductSupplimentByCode(txtProduct.Text.Substring(0, 10));
            }
            return null;
        }

        private ProductSuppliment GetProductSupplimentForBulk()
        {
            if (txtSProduct.Text.Length >= 10)
            {
                return ProductSuppliment.GetProductSupplimentByCode(txtSProduct.Text.Substring(0, 10));
            }
            return null;
        }

        #region Unpack shipments

        protected void btnUnpack_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string ErrMsg = "";
            bool breakall = false;

            try
            {
                if (gvwOrderHeader.Rows.Count > 0)
                {
                    WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                    DataTable dt = new DataTable();
                    dt.Columns.Add("ShipNo");
                    dt.Columns.Add("Remark");

                    if (warehouse != null)
                    {
                        foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                        {

                            if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                            {
                                if (!is1Checked)
                                    is1Checked = true;

                                if (((TextBox)gvrow.FindControl("txtRemarks")).Text != "")
                                {
                                    DataRow dr = dt.NewRow();
                                    dr[0] = ((Label)gvrow.FindControl("lblShipNo")).Text;
                                    dr[1] = ((TextBox)gvrow.FindControl("txtRemarks")).Text;
                                    dt.Rows.Add(dr);

                                }
                                else
                                {
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Please enter Remarks";
                                }

                            }
                        }

                        if (breakall)
                        {
                            PopupMsg(ErrMsg);
                        }
                        else if (!is1Checked)
                        {
                            PopupMsg("Please select items to be packed.");
                        }
                        else
                        {
                            if (dt.Rows.Count > 0)
                            {
                                //WMSWebService ws = new WMSWebService();
                                DataSet ds = new DataSet();
                                ds.Tables.Add(dt);

                                string result = WMSWebService.wsShipRemarkAmend(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouse.WarehouseID.Value, Globals.LoggedinUserName(), ds);
                                if (String.IsNullOrEmpty(result))
                                    PopupMsg("Webservice Error.");
                                else if (result == "111")
                                {
                                    foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                                    {
                                        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                                        {
                                            if (gvrow.ForeColor != System.Drawing.Color.Red)
                                            {
                                                ((CheckBox)gvrow.FindControl("chkCheck")).Checked = false;
                                                ((TextBox)gvrow.FindControl("txtRemarks")).Text = "";
                                            }
                                        }
                                    }
                                    PopupMsg("Shipment(s) Remarks Updated successfully.");
                                    gvwOrderHeader.DataSourceID = null;
                                    gvwOrderHeader.DataBind();
                                }
                                else
                                    PopupMsg(WsShipRemarksAmendErrMsg(result));
                            }
                            else
                            {
                                PopupMsg("Please enter remarks.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMsg = string.Format("ShipmentAmendN Error: {0}", ex.Message);
                PopupMsg(errorMsg);
                WMSService.InsertWSTracking(null, null, Globals.GetDate(), "Error", errorMsg, Convert.ToInt32(User.Identity.Name), 
                    string.Format("ShipmentAmendN Exception: {0}", ex.StackTrace));
            }

            HideAndSeek();
        }


        private string WsShipRemarksAmendErrMsg(string errcode)
        {
            string res = "";
            if (String.IsNullOrEmpty(errcode))
                res = "";
            else if (errcode == "100")
                res = "Webservice: Invalid Password";
            else if (errcode == "101")
                res = "Webservice: Invalid warehouse";
            else if (errcode == "102")
                res = "Webservice: Invalid UserID";
            else if (errcode == "103")
                res = "Webservice: No record found";
            else if (errcode == "104")
                res = "Invalid ShipOutDetail (empty or >100)";
            else if (errcode == "105")
                res = "Webservice: Duplicate ShipNo";
            else if (errcode == "110")
                res = "Webservice: Error";
            else if (errcode == "111")
                res = "Successful";

            return res;
        }

        #endregion
    }
}