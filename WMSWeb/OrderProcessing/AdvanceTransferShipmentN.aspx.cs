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
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_Picking_goods : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;

        QI.BLL.Inventory.Courier.ListCourier courierlist = null;

        [System.Web.Services.WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string[] wsGetProdList(string prefixText, int count)
        {
            var service = new WMSQNDBService();
            service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            service.SetPolicy("ClientPolicy");
            return service.wsGetProdList(prefixText, count);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            btnPacked.Visible = this.IsInRole(Modules.AdvanceTransferShipment, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                //Product Binding
                aceProduct.ServiceMethod = "wsGetProdList";
                aceProduct_Bulk.ServiceMethod = "wsGetProdList";
                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;
            }
            lblMsg.Text = "";
            base.Page_Load(sender, e);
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
                bool istrue = false;
                if (!fuExcel.HasFile)
                {
                    PopupMsg("Please select the excel file to upload.");
                    return;
                }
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
        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string errMsg = string.Empty;
            var shipNoList = new System.Collections.Generic.List<decimal>();
            var parameter = new OPAdvTransShipmentPackedParameter();

            try
            {
                if (ViewState["TransferFrom"] == null)
                {
                    errMsg = "Please select from warehouse.";
                    lblMsg.Text = errMsg;
                    return;
                }
                var fromWarehouseID = Convert.ToInt64(ViewState["TransferFrom"]);

                if (gvwOrderLine.Rows.Count > 0)
                {
                    foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                    {
                        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                        {
                            if (!is1Checked)
                                is1Checked = true;

                            decimal shipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);
                            shipNoList.Add(shipNo);
                        }
                    }
                }

                if (!is1Checked)
                {
                    PopupMsg("Please select shipment to be transfered.");
                    return;
                }

                parameter.FromWarehouseID = fromWarehouseID;
                parameter.ToWarehouseID = Convert.ToInt64(ddlWarehouses.SelectedValue);
                parameter.ShipNoList = shipNoList.ToArray();
                parameter.UserName = Globals.LoggedinUserName();
                parameter.UserID = Convert.ToInt32(User.Identity.Name);
                parameter.Remarks = txtRemarks.Text;

                errMsg = WMSServiceProxy.OPAdvTransShipmentPacked(parameter);
                if (!string.IsNullOrEmpty(errMsg))
                {
                    PopupMsg(errMsg);
                }
                else
                {
                    string sucMsg = "Shipments have been packed successfully.";
                    PopupMsg(sucMsg);
                    gvwOrderLine.DataSourceID = null;
                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                }
            }
            catch (Exception ex)
            {
                errMsg = string.Format("Order Processing AdvTransferShipment page error: {0}", ex.Message);
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errMsg, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(errMsg);
            }
        }

        //string orderno = "";
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[12].Text = "To Warehouse";
                else
                    e.Row.Cells[12].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label rowIndexLabel = (Label)e.Row.FindControl("RowIndex");
                rowIndexLabel.Text = (gvwOrderLine.PageIndex * gvwOrderLine.PageSize + e.Row.RowIndex + 1).ToString();

                OrderProcessingDTO item = e.Row.DataItem as OrderProcessingDTO;

                var subProductSupplimentID = item.ProductSupplimentID;
                int CurrentQty = WMSServiceProxy.GetCurrentDeductableProductStock(subProductSupplimentID, this.CurrentWarehouseID);
                e.Row.Cells[11].Text = CurrentQty.ToString();

                ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = ((int)SubOrderType.SO).ToString();
            }
        }

        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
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

        private void GetDataFromWebservice(bool isBulkSearch)
        {
            //Check if the user accessible to the warehouse
            if (!OrderProcCommon.isWarehouseAccessible(this.CurrentWarehouseID, Globals.LoggedinUserID().Value))
            {
                gvwOrderLine.DataSource = null;
                gvwOrderLine.DataBind();
            }

            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;
            if (lastSearch.Equals("SearchByWMSSO") || lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (call2Ws)
            {
                var parameter = new OrderProcSearchParameters();
                string ErrorMsg = "";

                #region Normal Search
                //Check whether the warehouse is selected.
                if (string.IsNullOrEmpty(ddlWarehouseFrom.SelectedValue) || ddlWarehouseFrom == null)
                {
                    ErrorMsg = "Please select from warehouse.";
                    lblMsg.Text = ErrorMsg;
                    return;
                }

                //Get product code inputted.
                if (!isBulkSearch)
                {
                    var productCode = Validation.GetProductCode(txtProduct.Text);
                    if (Globals.IsNumeric(productCode) || string.IsNullOrEmpty(productCode))
                    {
                        parameter.ProductCodeSelected = productCode;
                    }
                    else
                    {
                        lblMsg.Text = productCode;
                        PopupMsg(productCode);
                        return;
                    }
                }

                parameter.YearFrom = 0;
                if (!string.IsNullOrEmpty(txtYearFrom.Text.Trim()))
                    parameter.YearFrom = Convert.ToInt32(txtYearFrom.Text.Trim());

                parameter.YearTo = 0;
                if (!string.IsNullOrEmpty(txtYearTo.Text.Trim()))
                    parameter.YearTo = Convert.ToInt32(txtYearTo.Text.Trim());

                parameter.WeekFrom = 0;
                if (!string.IsNullOrEmpty(txtWeekFrom.Text.Trim()))
                    parameter.WeekFrom = Convert.ToInt32(txtWeekFrom.Text.Trim());

                parameter.WeekTo = 0;
                if (!string.IsNullOrEmpty(txtToWeek.Text.Trim()))
                    parameter.WeekTo = Convert.ToInt32(txtToWeek.Text.Trim());

                parameter.ShipNo = 0;
                if (!string.IsNullOrEmpty(txtShipNo.Text.Trim()))
                    parameter.ShipNo = Convert.ToInt64(txtShipNo.Text.Trim());

                var msg = Validation.CheckDateParameters(parameter.YearFrom, parameter.YearTo, parameter.WeekFrom, parameter.WeekTo);
                if (!string.IsNullOrEmpty(msg))
                {
                    PopupMsg(msg); return;
                }

                parameter.isClientSearch = isClientSearch;
                parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());
                parameter.CountryCode = ddlValidCountryCountryCodeList.SelectedValue;
                parameter.isBulkSearch = isBulkSearch;
                parameter.IRID = txtIRID.Text.Trim();
                parameter.OrderNo = txtOrderNo.Text.Trim();
                parameter.CurrentWarehouseID = Convert.ToInt64(ddlWarehouseFrom.SelectedValue);
                #endregion

                #region Bulk Search
                int SearchType = 1;
                var bulkShipNoList = new System.Collections.Generic.List<string>();
                var bulkProductCodeList = new System.Collections.Generic.List<string>();

                if (isSearchByShip)
                {
                    SearchType = 1;
                    foreach (ListItem lt in lstSearchValues.Items)
                    {
                        bulkShipNoList.Add(lt.Value);
                    }
                }
                else
                {
                    SearchType = 2;
                    foreach (ListItem lt in lstProducts.Items)
                    {
                        bulkProductCodeList.Add(lt.Text);
                    }
                }

                if (isBulkSearch)
                {
                    if (SearchType == 1 && bulkShipNoList.Count <= 0)
                    {
                        lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                        return;
                    }
                    if (SearchType == 2 && bulkProductCodeList.Count <= 0)
                    {
                        lblMsg.Text = "Please add list of Products  to search list  before you search.";
                        return;
                    }
                }

                parameter.SearchType = SearchType;
                parameter.BulkShipNoList = bulkShipNoList.ToArray();
                parameter.BulkProdCodeList = bulkProductCodeList.ToArray();
                #endregion

                ViewState["TransferFrom"] = ddlWarehouseFrom.SelectedValue;
                Session["OrderProcSearchParameters"] = parameter;

                ObjSearchResult.SelectParameters.Clear();
                SessionParameter sessionParameter = new SessionParameter("parameter", TypeCode.Object, "OrderProcSearchParameters");
                ObjSearchResult.SelectParameters.Add(sessionParameter);
                ObjSearchResult.SelectParameters.Add("allowMultiWarehouse", ConfigurationManager.AppSettings["IsAllowMultiWarehouse"].ToString());
                ObjSearchResult.SelectParameters.Add("Status", ddlStatus.SelectedItem.Text); //"Normal Outstanding"

                gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OPAdvTransferShipmentSize"]);
                gvwOrderLine.DataSourceID = ObjSearchResult.ID;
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
                string productCode = Validation.GetProductCode(txtProduct_Bulk.Text);
                if (Globals.IsNumeric(productCode))
                {
                    if (lstProducts.Items.FindByText(productCode) == null)
                    {
                        lstProducts.Items.Add(new ListItem(productCode));
                    }
                }
                else
                {
                    lblMsg.Text = productCode;
                    PopupMsg(productCode);
                    return;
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

        private string WsError(string errorcode)
        {
            switch (errorcode)
            {
                case "100":
                    return "Invalid Password";
                case "101":
                    return "Invalid Warehouse";
                case "102":
                    return "Invalid UserID";
                case "103":
                    return "Invalid ShipStatus";
                case "104":
                    return "Invalid ShipNo";
                case "105":
                    return "No record found";
                case "106":
                    return "Invalid TCType";
                case "107":
                    return "Not Enough Stock";
                case "110":
                    return "Webservice Error";
                default:
                    return "Successful";
            }
        }

        #endregion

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
    }
}
