//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by Raymond Chiu 
//     Created: Tuesday January 05, 2010  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     30-May-2011   James Zhan          Order Processing\Cancel Shipment     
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

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;

                this.insertDDLGateway();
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
                ErrMsg = "Please select file to upload.";
                this.PopupMsg(ErrMsg);
            }
        }


        bool isClientSearch = true;
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     30-May-2011   James Zhan          Order Processing\Cancel Shipment   
        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool is1Checked = false, isStatusselected = true;

            var parameter = new OrderProcessingCancelParameter();
            var RowInfoList = new List<RowInfoOrderProcessing>();

            try
            {
                if (gvwOrderLine.Rows.Count > 0)
                {
                    foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                    {
                        var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;

                        if (chkCheck == null || !chkCheck.Checked || !chkCheck.Enabled)
                            continue;

                        var ddlStatus = gvrow.FindControl("ddlStatus") as DropDownList;
                        var txtLineInfo = gvrow.FindControl("txtLineInfo") as TextBox;

                        is1Checked = true;
                        if (string.IsNullOrEmpty(ddlStatus.SelectedValue))
                        {
                            isStatusselected = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Please select Shipment Cancel Status";
                            PopupMsg(gvrow.ToolTip);
                            return;
                        }
                        if (string.IsNullOrEmpty(txtLineInfo.Text))
                        {
                            isStatusselected = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Remarks is required! Please fill in and try again.";
                            PopupMsg(gvrow.ToolTip);
                            return;
                        }

                        var hdnShipNo = gvrow.FindControl("hdnShipNo") as HiddenField;
                        if (hdnShipNo == null)
                            continue;

                        var rowinfo = new RowInfoOrderProcessing();
                        rowinfo.LineInfo = txtLineInfo.Text;
                        rowinfo.RowIndex = gvrow.RowIndex;
                        rowinfo.ShipNo = Convert.ToInt64(hdnShipNo.Value);

                        RowInfoList.Add(rowinfo);
                    }

                    if (!is1Checked)
                    {
                        PopupMsg("Please select shipment to be cancelled.");
                    }

                    else if (is1Checked)
                    {
                        parameter.RowInfo = RowInfoList.ToArray();
                        parameter.UserID = Globals.LoggedinUserID().Value;
                        parameter.UserName = Globals.LoggedinUserName();
                        parameter.CurrentWarehouseID = this.CurrentWarehouseID;

                        var ErrorMsg = WMSServiceProxy.OrderProcCancel(ref parameter);

                        if (string.IsNullOrEmpty(ErrorMsg))
                        {
                            PopupMsg("Selected Shipment/s have been cancelled!");
                            gvwOrderLine.DataSource = null;
                            gvwOrderLine.DataBind();
                        }
                        else
                        {
                            PopupMsg(ErrorMsg);
                            gvwOrderLine.Rows[parameter.ErrorRowIndex].ForeColor = System.Drawing.Color.Red;
                            gvwOrderLine.Rows[parameter.ErrorRowIndex].ToolTip = ErrorMsg;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                PopupMsg("Cancel shipment failed");
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Cancel Shipment failed", Globals.LoggedinUserID().Value, ex.StackTrace);
            }
        }

        private string Inv_Reserved(string ShipNo)
        {

            try
            {
                Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                ProductTransaction.ListProductTransaction transactionList = new ProductTransaction.ListProductTransaction();

                bool isAllSuccess = true;
                OrderLine orderline;
                orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(ShipNo), null, Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Pending), long.Parse(Session["WarehouseID"].ToString()));

                inventoryList.Clear();
                transactionList.Clear();
                if (orderline != null)
                {
                    if (!String.IsNullOrEmpty(orderline.Description))
                    {
                        string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
                        if (LMID_Qty.Length > 0)
                        {
                            foreach (string lmid_qty in LMID_Qty)
                            {
                                string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                                if (LMID_AND_Qty.Length == 2)
                                {
                                    Inventory inventory = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                                    if (inventory != null)
                                    {

                                        if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                        {
                                            inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                            inventory.Quantity += Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                            inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                            inventoryList.Add(inventory);

                                            // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                            ProductTransaction ProdTran = new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_UnReserved), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                            ProdTran.OrderLineID = orderline.OrderLineID;
                                            transactionList.Add(ProdTran);
                                            // -------------------------------- End Modify -------------------------------- //

                                            //transactionList.Add(new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_UnReserved), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                                        }
                                        else
                                            isAllSuccess = false;
                                    }
                                    else
                                        isAllSuccess = false;
                                }
                                else
                                    isAllSuccess = false;
                            }
                        }
                        else
                            isAllSuccess = false;
                    }
                    else
                        isAllSuccess = false;
                    if (isAllSuccess)
                    {
                        foreach (Inventory inv in inventoryList)
                        {
                            //Inventory.UpdateInventory(inv);
                            Inventory.UpdateInventory(inv.LMID, (int)inv.UpdatedBy, -(int)inv.UpdatedBy, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                        }

                        foreach (ProductTransaction trans in transactionList)
                        {
                            // Modified by Jay Chung(2011-3-28) for including OrderLineID in Product Transaction
                            WMSServiceProxy.AddProductTransaction(trans, Convert.ToInt32(Globals.LoggedinUserID()));
                            //ProductTransaction.InsertProductTransaction(trans.LMID, -1 * trans.Quantity, trans.TransactionDate,
                            //    trans.FromLocation, trans.ToLocation, trans.TransTypeID, trans.OrderHeaderID, trans.WarehouseSupplimentID,
                            //    trans.UpdatedBy, trans.UpdatedDate, null);
                        }


                        orderline.Status = OrderlineStatus.Cancelled.ToString();
                        orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        orderline.UpdatedDate = Globals.GetDate();
                        //orderline.LotNo = txtCustIC.Text;
                        //orderline.LMID = txtCustomer.Text;
                        //orderline.Remarks = attchname;

                        OrderLine.UpdateOrderLine(orderline);
                        OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Cancelled), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                    }
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        //string orderno = "";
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
                //int CurrentQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "SubProductSupplimentID")), this.CurrentWarehouseID, false);
                //if (CurrentQty == 0)
                //{
                //    ((CheckBox)e.Row.FindControl("chkCheck")).Visible = false;
                //}
                //e.Row.Cells[14].Text = CurrentQty.ToString();

                //OrderLine orderline = e.Row.DataItem as OrderLine;

                //string AddressDescription = null;
                //if (orderline.OrderHeaderByOrderHeaderID != null)
                //{
                //    AddressDescription = orderline.OrderHeaderByOrderHeaderID.Address;
                //    if (lastSearch == "SearchByWMSSO")
                //    {
                //        if (orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID != null)
                //        {
                //            e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;//IRID
                //            AddressDescription = null;
                //            e.Row.Cells[18].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.Address;//Address1
                //        }
                //        else
                //            e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;//IRID
                //    }
                //    else
                //        e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;//IRID

                //    e.Row.Cells[16].Text = orderline.OrderHeaderByOrderHeaderID.OrderYear.ToString();//Year
                //    e.Row.Cells[17].Text = orderline.OrderHeaderByOrderHeaderID.OrderWeek.ToString();//Week
                //    e.Row.Cells[13].Text = ((TimeSpan)(Globals.GetDate().Date - ((DateTime)orderline.OrderHeaderByOrderHeaderID.OrderDate).Date)).Days.ToString();

                //    ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = orderline.OrderHeaderByOrderHeaderID.SubOrderType.ToString();

                //}
                //else
                //{
                //    AddressDescription = orderline.Description;
                //    e.Row.Cells[15].Text = orderline.LMID1;//IRID
                //    e.Row.Cells[16].Text = orderline.BatchNo;//Year
                //    e.Row.Cells[17].Text = orderline.LineInfo;//Week
                //    ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = ((int)SubOrderType.SO).ToString();
                //}

                //if (!String.IsNullOrEmpty(AddressDescription))
                //{
                //    string[] stringSeparators = new string[] { "&lt;br&gt;" };
                //    string[] address = AddressDescription.Split(stringSeparators, StringSplitOptions.None);

                //    if (address.Length == 7)
                //    {
                //        e.Row.Cells[18].Text = address.GetValue(1).ToString().Replace("Address1: ", "");
                //        e.Row.Cells[19].Text = address.GetValue(2).ToString().Replace("Address2: ", "");
                //        e.Row.Cells[20].Text = address.GetValue(3).ToString().Replace("City: ", "");
                //        e.Row.Cells[21].Text = address.GetValue(4).ToString().Replace("ZipCode: ", "");
                //        e.Row.Cells[22].Text = address.GetValue(5).ToString().Replace("State: ", "");
                //        e.Row.Cells[23].Text = address.GetValue(6).ToString().Replace("Country: ", "");
                //    }
                //}


            //}
        }

        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (txtIRID.Text.Trim() == "" && txtShipNo.Text.Trim() == "" && txtOrderNo.Text.Trim() == "")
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
        //     Date          Name                Description
        //     30-May-2011   James Zhan          Order Processing\Cancel Shipment   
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

                //lastSearch only has 1 option that is SO, thus below two condtions are invalid
                if (lastSearch.Equals("SearchByWMSSO"))
                    call2Ws = false;

                if (lastSearch.Equals("SearchByReship"))
                    call2Ws = false;

                if (call2Ws)
                {
                    DataSet ds = null;
                    string ErrorMsg = "";

                    #region Normal search

                    int YearFrom = 0;
                    int YearTo = 0;
                    int WeekFrom = 0;
                    int weekTo = 0;

                    decimal shipno = 0;
                    if (txtShipNo.Text != "")
                    {
                        if (Globals.IsNumeric(txtShipNo.Text.Trim()))
                            shipno = Convert.ToDecimal(txtShipNo.Text.Trim());
                        else
                        {
                            PopupMsg("Please input Ship No.");
                            return;
                        }
                    }

                    string productcode = "";


                    string Status = ddlStatus.SelectedItem.Text; //"Normal Outstanding";

                    //if (ddlPOType.SelectedValue == "1")
                    //    Status = "Normal Outstanding";
                    //else if (ddlPOType.SelectedValue == "2")
                    //    Status = "Return Outstanding";
                    //else
                    //    Status = OrderStatus.Pending.ToString();


                    #endregion

                    #region Bulk Search

                    //DataSet inputds = new DataSet();
                    DataTable dt = new DataTable();
                    dt.Columns.Add("SearchValue");
                    int SearchType = 1;
                    StringBuilder Searchlist = new StringBuilder();
                    var BulkShipNoList = new System.Collections.Generic.List<string>();

                    if (isSearchByShip)
                    {
                        SearchType = 1;
                        foreach (ListItem lt in lstSearchValues.Items)
                        {
                            DataRow dr = dt.NewRow();
                            dr[0] = lt.Value;
                            dt.Rows.Add(dr);
                            Searchlist.Append(lt.Value + ",");
                            BulkShipNoList.Add(lt.Value);
                        }
                    }
                    else
                    {
                        SearchType = 2;

                    }

                    //inputds.Tables.Add(dt);

                    if (isBulkSearch)
                    {
                        if (dt.Rows.Count == 0)
                        {
                            if (SearchType == 1)
                                lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                            else
                                lblMsg.Text = "Please add list of Products  to search list  before you search.";

                            return;
                        }
                    }

                    #endregion

                    var parameter = new OrderProcSearchParameters();
                    parameter.CurrentWarehouseID = this.CurrentWarehouseID;
                    parameter.IRID = txtIRID.Text.Trim();
                    if (!isBulkSearch && !string.IsNullOrEmpty(txtShipNo.Text.Trim()))
                        parameter.ShipNo = Convert.ToInt64(txtShipNo.Text.Trim());
                    parameter.OrderNo = txtOrderNo.Text.Trim();
                    parameter.SearchType = SearchType;
                    parameter.isClientSearch = isClientSearch;
                    parameter.isBulkSearch = isBulkSearch;
                    parameter.BulkShipNoList = BulkShipNoList.ToArray();
                    parameter.SearchList = Searchlist.ToString();
                    parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());
                    parameter.ProductCodeSelected = string.Empty;
                    parameter.CountryCode = string.Empty;
                    parameter.YearFrom = 0;
                    parameter.YearTo = 0;
                    parameter.WeekFrom = 0;
                    parameter.WeekTo = 0;
                    parameter.GatewayCode = ddlGateway.SelectedValue;

                    ErrorMsg = WMSServiceProxy.GetDataFromWebServiceOrderProcCancel(ref parameter, ConfigurationManager.AppSettings["IsAllowMultiWarehouse"].ToString(), Status);

                    Session["OPCancelShipment_List"] = parameter.DTOList;
                    gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OPCancelShipmentSize"].ToString());

                    gvwOrderLine.DataSource = parameter.DTOList;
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
                var errrmsg = "Cancel Shipment Search Fail.";
                PopupMsg(errrmsg);
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR",  errrmsg + ex.Message, Convert.ToInt32(Globals.LoggedinUserID()), ex.StackTrace);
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

        private string wsError(string errorcode)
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

        // Added by Jay Chung(2011-3-15)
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
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     30-May-2011   James Zhan          Order Processing\Cancel Shipment
        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["OPCancelShipment_List"] == null)
                return;

            var invlist = Session["OPCancelShipment_List"] as OrderProcessingDTO[];

            if (invlist == null)
                return;

            gvwOrderLine.PageIndex = e.NewPageIndex;
            gvwOrderLine.DataSource = invlist;
            gvwOrderLine.DataBind();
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