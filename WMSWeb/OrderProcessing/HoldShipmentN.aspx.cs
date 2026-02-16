//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description    
//     13-Jun-2011   Steven              Modify btnPacked_Click()
//     15-Jun-2011   Steven              Modify GetDataFromWebService()
//     16-Jun-2011   Steven              Modify gvwOrderLine_RowDataBound() and the page bound.
//     16-Jun-2011   Steven              Add paging for this page and add gvwOrderLine_PageIndexChanging().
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
using System.Text;
using QI.BLL.WMS;
using QI.WS;
using QI;
using Excel;
using QI.BLL.Inventory;
using Microsoft.Web.Services3.Security.Tokens;
using System.Collections.Generic;
using System.Web.Script.Services;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_Picking_goods : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;

        QI.BLL.Inventory.Courier.ListCourier courierlist = null;

        protected void Page_Load(object sender, EventArgs e)
        {


            if (!Page.IsPostBack)
            {
                aceProduct.ServiceMethod = "wsGetProdList";
                aceProduct_Bulk.ServiceMethod = "wsGetProdList";

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;

                this.insertDDLGateway();
            }
            lblMsg.Text = "";
            base.Page_Load(sender, e);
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
            string ErrMsg = "";
            try
            {
                if (!fuExcel.HasFile)
                {
                    PopupMsg("Please select file to upload."); return;
                }
                bool istrue = false;
                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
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


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     13-June-2011  Steven Zhang        Divide code into UI and logic parts.
        protected void btnPacked_Click(object sender, EventArgs e)
        {

            bool isValid = false;
            bool is1Checked = false;
            var packedRowList = new List<OrderProHoldSOPackedRowInfo>();
            Hashtable ht = new Hashtable();

            if (gvwOrderLine.Rows.Count <= 0)
                return;

            try
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    gvrow.ForeColor = System.Drawing.Color.Black;
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        DropDownList ddlStatus = (DropDownList)gvrow.FindControl("ddlStatus");
                        if (ddlStatus.SelectedValue != "")
                        {
                            decimal ShipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);
                            var packedRow = new OrderProHoldSOPackedRowInfo();
                            packedRow.shipNo = ShipNo;
                            packedRow.statusID = ddlStatus.SelectedValue;
                            packedRow.remark = ((TextBox)gvrow.FindControl("txtLineInfo")).Text;
                            packedRowList.Add(packedRow);

                            ht.Add(ShipNo, gvrow.RowIndex);
                        }
                        else
                        {
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Please select Shipment Hold Status";
                            PopupMsg("Please select Shipment Hold Status.");
                            return;
                        }
                    }
                }

                if (!is1Checked)
                {
                    PopupMsg("Please select shipment to be hold.");
                    return;
                }

                var parameter = new OrderProHoldSOPackedParameter();
                parameter.warehouseID = this.CurrentWarehouseID;
                parameter.userName = Globals.LoggedinUserName();
                parameter.userID = Convert.ToInt32(User.Identity.Name);
                parameter.packedRows = packedRowList.ToArray();
                parameter.errMsg = string.Empty;
                parameter.errRowList = null;

                QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                isValid = WMSService.OrderProHoldSOPacked(ref parameter);

                if (isValid == true)
                {
                    PopupMsg("Selected Shipment/s have been put to hold.");
                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                }
                else
                {
                    if (parameter.errRowList.Count() > 0)
                    {
                        foreach (var errRow in parameter.errRowList)
                        {
                            decimal shipNO = errRow.Key;
                            if (shipNO != 0)
                            {
                                GridViewRow gvwrow = gvwOrderLine.Rows[Convert.ToInt32(ht[shipNO])];
                                gvwrow.ToolTip = "Error: " + WsError(errRow.Value.ToString());
                                gvwrow.ForeColor = System.Drawing.Color.Red;
                            }
                        }
                    }

                    PopupMsg(parameter.errMsg);
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message,
                    Convert.ToInt32(User.Identity.Name), ex.StackTrace);

                PopupMsg(ex.Message);
            }
        }
        //     End Revisions -------------------------------------------------------------


        bool isClientSearch = true;

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     16-June-2011  Steven Zhang        Comment it.
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.Header)
            //{
            //    if (lastSearch == "SearchByWMSSO")
            //        e.Row.Cells[15].Text = "To Warehouse";
            //    else
            //        e.Row.Cells[15].Text = "IRID";
            //}
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    int CurrentQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "SubProductSupplimentID")), this.CurrentWarehouseID, false);
            //    //if (CurrentQty == 0)
            //    //{
            //    //    ((CheckBox)e.Row.FindControl("chkCheck")).Visible = false;
            //    //}
            //    e.Row.Cells[14].Text = CurrentQty.ToString();

            //    OrderLine orderline = e.Row.DataItem as OrderLine;

            //    string AddressDescription = null;
            //    if (orderline.OrderHeaderByOrderHeaderID != null)
            //    {
            //        AddressDescription = orderline.OrderHeaderByOrderHeaderID.Address;
            //        if (lastSearch == "SearchByWMSSO")
            //        {
            //            if (orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID != null)
            //            {
            //                e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
            //                AddressDescription = null;
            //                e.Row.Cells[18].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.Address;
            //            }
            //            else
            //                e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;
            //        }
            //        else
            //            e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;

            //        e.Row.Cells[16].Text = orderline.OrderHeaderByOrderHeaderID.OrderYear.ToString();
            //        e.Row.Cells[17].Text = orderline.OrderHeaderByOrderHeaderID.OrderWeek.ToString();
            //        e.Row.Cells[13].Text = ((TimeSpan)(Globals.GetDate().Date - ((DateTime)orderline.OrderHeaderByOrderHeaderID.OrderDate).Date)).Days.ToString();

            //        ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = orderline.OrderHeaderByOrderHeaderID.SubOrderType.ToString();

            //    }
            //    else
            //    {
            //        AddressDescription = orderline.Description;
            //        e.Row.Cells[15].Text = orderline.LMID1;
            //        e.Row.Cells[16].Text = orderline.BatchNo;
            //        e.Row.Cells[17].Text = orderline.LineInfo;
            //        ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = ((int)SubOrderType.SO).ToString();
            //    }

            //    if (!String.IsNullOrEmpty(AddressDescription))
            //    {
            //        string[] stringSeparators = new string[] { "&lt;br&gt;" };
            //        string[] address = AddressDescription.Split(stringSeparators, StringSplitOptions.None);

            //        if (address.Length == 7)
            //        {
            //            e.Row.Cells[18].Text = address.GetValue(1).ToString().Replace("Address1: ", "");
            //            e.Row.Cells[19].Text = address.GetValue(2).ToString().Replace("Address2: ", "");
            //            e.Row.Cells[20].Text = address.GetValue(3).ToString().Replace("City: ", "");
            //            e.Row.Cells[21].Text = address.GetValue(4).ToString().Replace("ZipCode: ", "");
            //            e.Row.Cells[22].Text = address.GetValue(5).ToString().Replace("State: ", "");
            //            e.Row.Cells[23].Text = address.GetValue(6).ToString().Replace("Country: ", "");
            //        }
            //    }


            //}
        }
        //     End Revisions -------------------------------------------------------------

        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (txtProduct.Text == "" && txtIRID.Text.Trim() == "" && txtShipNo.Text.Trim() == "" && 
                ddlValidCountryCountryCodeList.SelectedValue == "" && txtYearFrom.Text.Trim() == "" && 
                txtYearTo.Text.Trim() == "" && txtWeekFrom.Text.Trim() == "" && 
                txtToWeek.Text.Trim() == "" && txtOrderNo.Text.Trim() == "")
            {
                PopupMsg("Please input valid search criteria.");
                return;
            }
            isClientSearch = true;
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
        }


        bool isSearchByShip = true;
        protected void btnBultSearch_Click(object sender, EventArgs e)
        {
            isClientSearch = true;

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


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     15-June-2011  Steven Zhang        Divide code into UI and logic parts.
        private void GetDataFromWebservice(bool isBulkSearch)
        {
            try
            {
                //Check if the user accessible to the warehouse
                if (!OrderProcCommon.isWarehouseAccessible(this.CurrentWarehouseID, Globals.LoggedinUserID().Value))
                {
                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                }

                ViewState["LastSearchBy"] = lastSearch;

                bool call2Ws = true;
                if (lastSearch.Equals("SearchByWMSSO"))
                    call2Ws = false;

                if (lastSearch.Equals("SearchByReship"))
                    call2Ws = false;

                if (call2Ws)
                {
                    string ErrorMsg = "";

                    #region Normal search

                    int YearFrom = 0;
                    if (!string.IsNullOrEmpty(txtYearFrom.Text.Trim()))
                        YearFrom = Convert.ToInt32(txtYearFrom.Text.Trim());
                    int YearTo = 0;
                    if (!string.IsNullOrEmpty(txtYearTo.Text.Trim()))
                        YearTo = Convert.ToInt32(txtYearTo.Text.Trim());
                    int WeekFrom = 0;
                    if (!string.IsNullOrEmpty(txtWeekFrom.Text.Trim()))
                        WeekFrom = Convert.ToInt32(txtWeekFrom.Text.Trim());
                    int weekTo = 0;
                    if (!string.IsNullOrEmpty(txtToWeek.Text.Trim()))
                        weekTo = Convert.ToInt32(txtToWeek.Text.Trim());

                    var msg = Validation.CheckDateParameters(YearFrom, YearTo, WeekFrom, weekTo);
                    if (!string.IsNullOrEmpty(msg))
                    {
                        PopupMsg(msg); return;
                    }

                    var productcode = Validation.GetProductCode(txtProduct.Text);
                    if (!string.IsNullOrEmpty(productcode) && !Globals.IsNumeric(productcode))
                    {
                        PopupMsg(productcode);
                        return;
                    }

                    decimal shipno = 0;
                    if (!string.IsNullOrEmpty(txtShipNo.Text.Trim()))
                    {
                        shipno = Convert.ToDecimal(txtShipNo.Text.Trim());
                    }

                    string Status = ddlStatus.SelectedItem.Text; //"Normal Outstanding"

                    #endregion

                    #region Bulk Search

                    //DataSet inputds = new DataSet();
                    DataTable dt = new DataTable();
                    dt.Columns.Add("SearchValue");
                    int SearchType = 1;
                    StringBuilder Searchlist = new StringBuilder();
                    var BulkShipNoList = new List<string>();

                    if (isSearchByShip)
                    {
                        SearchType = 1;
                        foreach (ListItem lt in lstSearchValues.Items)
                        {
                            DataRow dr = dt.NewRow();
                            dr[0] = lt.Value;
                            dt.Rows.Add(dr);
                            Searchlist.Append(lt.Value).Append(",");
                            BulkShipNoList.Add(lt.Value);
                        }
                    }
                    else
                    {
                        SearchType = 2;
                        foreach (ListItem lt in lstProducts.Items)
                        {
                            DataRow dr = dt.NewRow();
                            dr[0] = lt.Text.Substring(0, 10);
                            dt.Rows.Add(dr);
                            Searchlist.Append(lt.Value).Append(",");
                            BulkShipNoList.Add(lt.Text.Substring(0, 10));
                        }
                    }

                    //inputds.Tables.Add(dt);

                    if (isBulkSearch)
                    {
                        if (dt.Rows.Count == 0)
                        {
                            if (SearchType == 1)
                                lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                            else
                                lblMsg.Text = "Please add list of Products to search list before you search.";

                            return;
                        }
                    }

                    #endregion

                    var parameter = new OrderProcSearchParameters();
                    parameter.CurrentWarehouseID = this.CurrentWarehouseID;
                    parameter.IRID = txtIRID.Text.Trim();
                    if (!isBulkSearch)
                        parameter.ShipNo = Convert.ToInt64(shipno);
                    parameter.OrderNo = txtOrderNo.Text.Trim();
                    parameter.SearchType = SearchType;
                    parameter.isClientSearch = isClientSearch;
                    parameter.isBulkSearch = isBulkSearch;
                    parameter.BulkShipNoList = BulkShipNoList.ToArray();
                    parameter.BulkProdCodeList = BulkShipNoList.ToArray();
                    parameter.SearchList = Searchlist.ToString();
                    parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());
                    parameter.ProductCodeSelected = productcode;
                    parameter.CountryCode = ddlValidCountryCountryCodeList.SelectedValue;
                    parameter.YearFrom = YearFrom;
                    parameter.YearTo = YearTo;
                    parameter.WeekFrom = WeekFrom;
                    parameter.WeekTo = weekTo;
                    parameter.GatewayCode = ddlGateway.SelectedValue;

                    if (!string.IsNullOrEmpty(productcode))
                    {
                        parameter.ProductSupplimentID = ProductSuppliment.GetProductSupplimentByCode(productcode).ProductSupplimentID;
                    }
                    else
                    {
                        parameter.ProductSupplimentID = -1;
                    }

                    ErrorMsg = WMSServiceProxy.GetDataFromWebServiceOrderProcHold(ref parameter, ConfigurationManager.AppSettings["IsAllowMultiWarehouse"].ToString(), Status);
                    if (!string.IsNullOrEmpty(ErrorMsg))
                    {
                        PopupMsg(ErrorMsg);
                        return;
                    }

                    Session["OrderProc_HoldShipment_List"] = parameter.DTOList;
                    gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OrderProcHoldSOSize"].ToString());
                    gvwOrderLine.DataSource = parameter.DTOList;
                    gvwOrderLine.DataBind();

                    panelButton.Visible = gvwOrderLine.Rows.Count != 0;

                    lblMsg.Text = ErrorMsg;
                }
                else
                {
                    Int64? productid = null;
                    if (lastSearch != "SearchByReship")
                        gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID);
                    else
                        gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID);

                    gvwOrderLine.DataBind();
                    panelButton.Visible = gvwOrderLine.Rows.Count != 0;

                }

                if (gvwOrderLine.Rows.Count > 0 && gvwOrderLine.Columns.Count > 1 && lastSearch.Equals("SearchByWMSSO"))
                    gvwOrderLine.Columns[1].Visible = true;
                else
                    gvwOrderLine.Columns[1].Visible = false;
            }
            catch (Exception ex)
            {
                var errmsg = "Hold Shipment Search Fail.";
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errmsg+ ex.Message,
                    Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(errmsg);
            }
        }
        //     End Revisions -------------------------------------------------------------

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
            if (OrderLineID != 0)
            {
                OrderLine orderline = OrderLine.GetOrderLineByID(OrderLineID);
                if (orderline != null)
                {
                    OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                    //OrderHeader.UpdateOrderHeader(OrderHeaderID, (Byte)OrderStatus.Cancelled, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                    lastSearch = "SearchByWMSSO";
                    GetDataFromWebservice(false);
                    this.PopupMsg("WMS-SO deleted successfully.");
                }

            }
        }

        #region Utility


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
                }
                return _qndbproxy;
            }
        }


        private string WsError(string errcode)
        {
            string res = "";

            if (errcode == "100")
                res = "Invalid Password";
            else if (errcode == "101")
                res = "IInvalid UserID";
            else if (errcode == "102")
                res = "Invalid warehouse";
            else if (errcode == "103")
                res = "No record found";
            else if (errcode == "104")
                res = "Invalid Ship Status";
            else if (errcode == "105")
                res = "Invalid ShipOutDetail (empty or >100)";
            else if (errcode == "106")
                res = "Duplicate ShipNo";
            else if (errcode == "107")
                res = "Webservice Error";
            else if (errcode == "108")
                res = "Successful";

            return res;

        }


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     16-June-2011  Steven Zhang        Add for paging
        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                if (Session["OrderProc_HoldShipment_List"] == null)
                    return;

                var invlist = Session["OrderProc_HoldShipment_List"] as OrderProcessingDTO[];
                if (invlist == null)
                    return;

                gvwOrderLine.PageIndex = e.NewPageIndex;
                gvwOrderLine.DataSource = invlist;
                gvwOrderLine.DataBind();
            }
            catch (Exception ex)
            {
                var errmsg = string.Format("Hold Shipment Pageing Fail. Page #:{0}",e.NewPageIndex);
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errmsg + ex.Message,
                    Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(errmsg);
            }
        }
        //     End Revisions -------------------------------------------------------------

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

        #endregion

        private void insertDDLGateway()
        {
            var somswebserviceWS = new QI.BLL.SOMS.SOMSWebService();
            somswebserviceWS.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somswebserviceWS.SetPolicy("ClientPolicy");

            var ds = somswebserviceWS.GetGatewayList();
            ddlGateway.DataTextField = "GatewayDesc";
            ddlGateway.DataValueField = "GatewayCode";
            ddlGateway.DataSource = ds;
            ddlGateway.DataBind();
            ddlGateway.Items.Insert(0, new ListItem("Select a gateway", ""));
        }
    }
}
