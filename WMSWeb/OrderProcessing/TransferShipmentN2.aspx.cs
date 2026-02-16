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
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_Picking_goods : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;

        QI.BLL.Inventory.Courier.ListCourier courierlist = null;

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

        protected void Page_Load(object sender, EventArgs e)
        {
            btnPacked.Visible = this.IsInRole(Modules.TransferShipment, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
 
                //Added - 03102015 
                //Binding for ddlWarehouses 
                var activeWarehouseSupplimentList = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSuppliments();
                ddlWarehouses.DataSource = activeWarehouseSupplimentList;
                ddlWarehouses.DataBind();

                if (this.GetWHIDByUserId(Convert.ToInt32(Globals.LoggedinUserID())) > 0)
                {   
                    //this.ddlWarehouseList.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
                    this.ddlWarehouseList.DataSource = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSuppliments();
                    this.ddlWarehouseList.DataBind();
                    this.ddlWarehouseList.Visible = true;
                }
                else
                {
                    ddlWarehouseList.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
                    ddlWarehouseList.DataBind();
                    if (Session["WarehouseID"] != null)
                    {   
                        ListItem lt = ddlWarehouseList.Items.FindByValue(Session["WarehouseID"].ToString());
                        if (lt != null)
                            lt.Selected = true;                            
                    }
                    ddlWarehouseList.Enabled = false;
                }

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;

                ddlWarehouseList.SelectedValue = this.CurrentWarehouseID.ToString();
                
                ////Added - 03102015
                //ListItem warehouseToRemove = ddlWarehouses.Items.FindByValue(this.CurrentWarehouseID.ToString());
                //Updated - 03172015
                ListItem warehouseToRemove = ddlWarehouses.Items.FindByValue(ddlWarehouseList.SelectedValue);
                if (warehouseToRemove != null)
                {
                    ddlWarehouses.Items.Remove(warehouseToRemove);
                }

                //Added - 03262015 for CR000229 - Disable transfer of shipment to different plan
                RemoveInvalidPlanSloc(ddlWarehouses, activeWarehouseSupplimentList);

                this.insertDDLGateway();
            }
            lblMsg.Text = "";
            base.Page_Load(sender, e);
            aceProduct.ServiceMethod = "wsGetProdList";
            aceSProduct.ServiceMethod = "wsGetProdList";
            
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


        bool isClientSearch = true;
        //     Revisions -----------------------------------------------------------------
        //     Date           Name                Description
        //     15-June-2011   Kerry               Modification 
        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string errorMsg = string.Empty;

            try
            {

                if (gvwOrderLine.Rows.Count == 0)
                    return;

                OPTransferShipmentPackParameter parameter = new OPTransferShipmentPackParameter();
                List<OPTransferShipmentPackRowInfo> rowList = new List<OPTransferShipmentPackRowInfo>();

                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    gvrow.ForeColor = System.Drawing.Color.Black;

                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {

                        #region Collect gridview row infomation
                        if (!is1Checked)
                            is1Checked = true;

                        //remark -- rowinfo
                        var txtRemarks = gvrow.FindControl("txtRemarks") as TextBox;

                        //shipNo -- rowinfo
                        decimal ShipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);

                        OPTransferShipmentPackRowInfo row = new OPTransferShipmentPackRowInfo();

                        row.hdnProductid = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProductid")).Value);
                        row.hdnShipNo = ((HiddenField)gvrow.FindControl("hdnShipNo")).Value.ToString();
                        row.Remark = txtRemarks.Text;
                        row.RowIndex = gvrow.RowIndex;
                        row.ShipNo = ShipNo;

                        rowList.Add(row);
                        #endregion
                    }
                }

                if (!is1Checked)
                {
                    //PopupMsg(watch.Elapsed.TotalSeconds.ToString());
                    PopupMsg("Please select shipment to be transfered.");
                    return;
                }

                parameter.CurrentWarehouseID = this.CurrentWarehouseID;
                parameter.LoginUserID = Globals.LoggedinUserID();
                parameter.LoginUserName = Globals.LoggedinUserName();
                parameter.UserID = Convert.ToInt32(User.Identity.Name);
                parameter.WarehouseID = Convert.ToInt64(ddlWarehouses.SelectedValue);
                parameter.WarehouseListID = Convert.ToInt64(ddlWarehouseList.SelectedValue);
                parameter.RowInfoList = rowList.ToArray();

                //Call webservice
                errorMsg = WMSServiceProxy.OPTransferShipmentPacked(ref parameter);

                if (errorMsg == "" && errorMsg.Length == 0)
                {
                    PopupMsg("Transfer shipment completed.");
                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                }
                else
                {
                    string emsg = WsError(errorMsg);
                    GridViewRow gvrow = gvwOrderLine.Rows[parameter.ErrorRowIndex];
                    gvrow.ForeColor = System.Drawing.Color.Red;
                    PopupMsg(emsg);
                }
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Transfer Shipment Error:" + ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(errorMsg);
            }
        }
        //     End Revission------------------------------------------------------------------


        //string orderno = "";
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[13].Text = "To Warehouse";
                else
                    e.Row.Cells[13].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var orderline = e.Row.DataItem as OrderProcessingDTO;
                //string AddressDescription = null;
                //int CurrentQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "ProductSupplimentID")),
                //    this.CurrentWarehouseID, false);

                //e.Row.Cells[12].Text = CurrentQty.ToString();
                e.Row.Cells[13].Text = orderline.IRID;
            }

            //    if (orderline.OrderHeaderByOrderHeaderID != null)
            //    {
            //        AddressDescription = orderline.OrderHeaderByOrderHeaderID.Address;
            //        if (lastSearch == "SearchByWMSSO")
            //        {
            //            if (orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID != null)
            //            {
            //                e.Row.Cells[13].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
            //                e.Row.Cells[16].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.Address;
            //                AddressDescription = null;
            //            }
            //            else
            //                e.Row.Cells[13].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;
            //        }
            //        else
            //            e.Row.Cells[13].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;

            //        e.Row.Cells[14].Text = orderline.OrderHeaderByOrderHeaderID.OrderYear.ToString();
            //        e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.OrderWeek.ToString();
            //        e.Row.Cells[11].Text = ((TimeSpan)(Globals.GetDate().Date - ((DateTime)orderline.OrderHeaderByOrderHeaderID.OrderDate).Date)).Days.ToString();

            //        ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = orderline.OrderHeaderByOrderHeaderID.SubOrderType.ToString();
            //    }
            //    else
            //    {
            //        AddressDescription = orderline.Description;
            //        e.Row.Cells[13].Text = orderline.LMID1;
            //        e.Row.Cells[14].Text = orderline.BatchNo;
            //        e.Row.Cells[15].Text = orderline.LineInfo;
            //        ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = ((int)SubOrderType.SO).ToString();
            //    }

            //    if (!String.IsNullOrEmpty(AddressDescription))
            //    {
            //        string[] stringSeparators = new string[] { "&lt;br&gt;" };
            //        string[] address = AddressDescription.Split(stringSeparators, StringSplitOptions.None);

            //        if (address.Length == 7)
            //        {
            //            e.Row.Cells[16].Text = address.GetValue(1).ToString().Replace("Address1: ", "");
            //            e.Row.Cells[17].Text = address.GetValue(2).ToString().Replace("Address2: ", "");
            //            e.Row.Cells[18].Text = address.GetValue(3).ToString().Replace("City: ", "");
            //            e.Row.Cells[19].Text = address.GetValue(4).ToString().Replace("ZipCode: ", "");
            //            e.Row.Cells[20].Text = address.GetValue(5).ToString().Replace("State: ", "");
            //            e.Row.Cells[21].Text = address.GetValue(6).ToString().Replace("Country: ", "");
            //        }
            //    }


            //}
        }

        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (txtIRID.Text.Trim().ToUpper() == "ADV00001")
            {
                PopupMsg("IRID for NES SO not allowed transfer sloc in SOMS."); 
                return;
            }

            if ( txtProduct.Text.Trim() == "" &&
                txtIRID.Text.Trim() == "" && txtShipNo.Text.Trim() == "" && ddlValidCountryCountryCodeList.SelectedValue == "" &&
                txtYearFrom.Text.Trim() == "" && txtYearTo.Text.Trim() == "" &&
                txtWeekFrom.Text.Trim() == "" && txtToWeek.Text.Trim() == "" && txtOrderNo.Text.Trim() == "")
            {
                PopupMsg("Please input valid parameters!");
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
        //     Date           Name                Description
        //     13-June-2011   Kerry               Modification 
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
                    DataSet ds = null;
                    string ErrorMsg = "";

                    int YearFrom = 0;
                    int YearTo = 0;
                    int WeekFrom = 0;
                    int weekTo = 0;
                    decimal shipno = 0;
                    string productCode = string.Empty;
                    string Status = ddlStatus.SelectedItem.Text;
                    int SearchType = 1;
                    var parameter = new OrderProcSearchParameters();

                    if (!isBulkSearch)
                    {
                        #region Normal search
                        //Validate Search Criteria
                        if (!string.IsNullOrEmpty(txtYearFrom.Text.Trim()))
                            YearFrom = Convert.ToInt32(txtYearFrom.Text.Trim());
                        if (!string.IsNullOrEmpty(txtYearTo.Text.Trim()))
                            YearTo = Convert.ToInt32(txtYearTo.Text.Trim());
                        if (!string.IsNullOrEmpty(txtWeekFrom.Text.Trim()))
                            WeekFrom = Convert.ToInt32(txtWeekFrom.Text.Trim());
                        if (!string.IsNullOrEmpty(txtToWeek.Text.Trim()))
                            weekTo = Convert.ToInt32(txtToWeek.Text.Trim());

                        var msg = Validation.CheckDateParameters(YearFrom, YearTo, WeekFrom, weekTo);
                        if (!string.IsNullOrEmpty(msg))
                        {
                            PopupMsg(msg); return;
                        }

                        if (!string.IsNullOrEmpty(txtShipNo.Text.Trim()))
                        {
                            shipno = Convert.ToDecimal(txtShipNo.Text.Trim());
                        }

                        productCode = Validation.GetProductCode(txtProduct.Text);
                        if (!Globals.IsNumeric(productCode) & !string.IsNullOrEmpty(productCode))
                        {
                            PopupMsg(productCode);
                            return;
                        }
                        //Assign value for criteria
                        parameter.ProductCodeSelected = productCode;
                        parameter.CountryCode = ddlValidCountryCountryCodeList.SelectedValue;
                        parameter.YearFrom = YearFrom;
                        parameter.YearTo = YearTo;
                        parameter.WeekFrom = WeekFrom;
                        parameter.WeekTo = weekTo;
                        parameter.IRID = txtIRID.Text.Trim();
                        if (!isBulkSearch & !string.IsNullOrEmpty(txtShipNo.Text.Trim()))
                            parameter.ShipNo = Convert.ToInt32(txtShipNo.Text.Trim());
                        parameter.OrderNo = txtOrderNo.Text.Trim();
                        parameter.GatewayCode = ddlGateway.SelectedValue;
                        #endregion
                    }
                    else
                    {
                        #region Bulk Search

                        DataTable dt = new DataTable();
                        dt.Columns.Add("SearchValue");
                        
                        StringBuilder Searchlist = new StringBuilder();
                        var BulkShipNoList = new System.Collections.Generic.List<string>();
                        var BuilProductCodeList = new System.Collections.Generic.List<string>();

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
                                dr[0] = lt.Text;
                                dt.Rows.Add(dr);
                                Searchlist.Append(lt.Value).Append(",");
                                BuilProductCodeList.Add(lt.Value);
                            }
                        }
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
                        parameter.BulkShipNoList = BulkShipNoList.ToArray();
                        parameter.SearchList = Searchlist.ToString();
                        parameter.BulkProdCodeList = BuilProductCodeList.ToArray();
                        #endregion
                    }
                    
                    parameter.CurrentWarehouseID = Convert.ToInt64(ddlWarehouseList.SelectedValue);
                    parameter.SearchType = SearchType;
                    parameter.isClientSearch = isClientSearch;
                    parameter.isBulkSearch = isBulkSearch;
                    parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());


                    //Call webservice
                    ErrorMsg = WMSServiceProxy.GetDataFromWebServiceOrderProcTransfer(ref parameter, "N", Status);

                    var list = new List<OrderProcessingDTO>();
                    list.AddRange(parameter.DTOList);

                    Session["OPTranferShipment"] = list.OrderBy(x => x.OrderNo).ToList();
                    gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OPTransferShipmentSize"].ToString());

                    gvwOrderLine.DataSource = list.OrderBy(x => x.OrderNo).ToList();
                    gvwOrderLine.DataBind();

                    gvwISMResult.DataSource = parameter.ISMResult;
                    gvwISMResult.DataBind();

                    panelWSResult.Visible = gvwISMResult.Rows.Count != 0;
                    panelButton.Visible = gvwOrderLine.Rows.Count != 0;
                    lblMsg.Text = ErrorMsg;
                }

                if (gvwOrderLine.Rows.Count > 0 && gvwOrderLine.Columns.Count > 1 && lastSearch.Equals("SearchByWMSSO"))
                    gvwOrderLine.Columns[1].Visible = true;
                else
                    gvwOrderLine.Columns[1].Visible = false;
            }
            catch (Exception ex)
            {
                var errmsg = "Transfer Shipment Search Fail.";
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errmsg + ex.Message, Convert.ToInt32(Globals.LoggedinUserID()), ex.StackTrace);
                PopupMsg(errmsg);
            }
        }
        //     End Revission------------------------------------------------------------------

        protected void btnAddSearch_Click(object sender, EventArgs e)
        {
            if (((Button)sender).ID == "btnAddSearchByShip")
            {
                if (txtSearchValue.Text != "")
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
                var errmsg = lstProducts.AddSearchProduct(txtSProduct.Text,false);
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



        private string WsError(string errcode)
        {
            string errmsg = errcode;

            if (errcode == "100")
                errmsg = "Invalid password";
            else if (errcode == "101")
                errmsg = "Invalid Userid";
            else if (errcode == "102")
                errmsg = "No record found ";
            else if (errcode == "103")
                errmsg = "Different warehouse";
            else if (errcode == "104")
                errmsg = "Invalid ShipOutDetail (empty or >100)";
            else if (errcode == "105")
                errmsg = "Duplicate ShipNo";
            else if (errcode == "106")
                errmsg = "Invalid warehouse";
            else if (errcode == "110")
                errmsg = "Webservice Error";
            else if (errcode == "111")
                errmsg = "Successful";

            return errmsg;

        }

        private int GetWHIDByUserId(object userID)
        {
            object whId = QI.BLL.WMS.User.GetUserByID((Int32)userID).ChangeWHID;
            return (Int32)whId;
        }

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
            if (Session["OPTranferShipment"] == null)
                return;

            var invlist = Session["OPTranferShipment"] as List<OrderProcessingDTO>;

            if (invlist == null)
                return;

            gvwOrderLine.PageIndex = e.NewPageIndex;
            gvwOrderLine.DataSource = invlist;
            gvwOrderLine.DataBind();
        }
        protected void ddlWarehouseList_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.gvwOrderLine.DataSource = null;
            this.gvwOrderLine.DataBind();
            ////Added - 03172015

            var activeWarehouseSupplimentList = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSuppliments();

            //rebind because maybe drop down is different plan.
            ddlWarehouses.Items.Clear();
            ddlWarehouses.Items.Add("Select Warehouse");
            ddlWarehouses.DataSource = activeWarehouseSupplimentList;
            ddlWarehouses.DataBind();

            //original disable transfer to self sloc
            ListItem warehouseToRemove = ddlWarehouses.Items.FindByValue(ddlWarehouseList.SelectedValue);

            if (warehouseToRemove != null)
            {
                ddlWarehouses.Items.Remove(warehouseToRemove);
            }

            //Added - 03262015 for CR000229 - Disable transfer of shipment to different plan
            this.RemoveInvalidPlanSloc(ddlWarehouses, activeWarehouseSupplimentList);
          
  
        }

        private void RemoveInvalidPlanSloc(DropDownList ddlDropDown, WarehouseSuppliment.ListWarehouseSuppliment FullWarehouseList)
        {
            int warehouseSelected = Convert.ToInt32(ddlWarehouseList.SelectedValue);

            var wmsService = new QI.BLL.WMS.WMSService();
            wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            wmsService.SetPolicy("ClientPolicy");
            WMSService.Timeout = 5 * 60 * 1000;
            DataSet validTransferSlocDS = wmsService.GetValidTransferPlan(warehouseSelected, Convert.ToInt32(Globals.LoggedinUserID()));

            string wSupplimentID = "";
            Hashtable hashValidWarehouse = new Hashtable();

            foreach (DataTable table in validTransferSlocDS.Tables)
            {
                foreach (DataRow dr in table.Rows)
                {
                    wSupplimentID = "";
                    wSupplimentID = dr["WarehouseSupplID"].ToString();

                    if (!hashValidWarehouse.ContainsValue(wSupplimentID))
                    {
                        hashValidWarehouse.Add(wSupplimentID, wSupplimentID);
                    }
                }
            }

            ListItem warehouseToRemovePlan;

            for (int j = 0; j < FullWarehouseList.Count; j++)
            {
                string dropdownSuppliID = FullWarehouseList[j].WarehouseSupplID.ToString();
                if (!hashValidWarehouse.ContainsValue(dropdownSuppliID))
                {
                    warehouseToRemovePlan = new ListItem();
                    warehouseToRemovePlan = ddlDropDown.Items.FindByValue(dropdownSuppliID);

                    ddlDropDown.Items.Remove(warehouseToRemovePlan);
                }
            }
        }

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