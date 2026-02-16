//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     08-May-2011   James Zhan          Update function btnConfirm_Click and function GetDataFromWebService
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
using QI.BLL.Inventory;

using QI.WS;
using QI.BLL.WMS;

using Excel;
using System;

namespace QI.UI.Admin
{
    public partial class ShipmentAWB : AdminBasePage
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

        #region Private Member
        private const int MAXROWS = System.Int32.MaxValue / 2;

        Courier.ListCourier Couriers = new Courier.ListCourier();

        string lastSearch = "";

        bool isSearchByShip = true;

        List<string> SearchShipNos { get; set; }

        List<string> ValidShipNos { get; set; }

        decimal shipno { get; set; }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            btnConfirm.Visible = this.IsInRole(Modules.Update_AWB, AccessLevel.WriteAccess);

            base.Page_Load(sender, e);

            aceProduct.ServiceMethod = "wsGetProdList";
            aceSProduct.ServiceMethod = "wsGetProdList";

            SearchShipNos = new List<string>();
            ValidShipNos = new List<string>();
            shipno = 0;
            lblInvalidShipNo.Text = String.Empty;
        }

        //protected void btnRefreshProd_Click(object sender, EventArgs e)
        //{

        //}

        private void showAll()
        {
            var mOrderType = new List<int>();
            var mSubOrderType = new List<int>();

            mOrderType.Add(Convert.ToInt32(OrderType.SO));
            mOrderType.Add(Convert.ToInt32(OrderType.Y105));
            mOrderType.Add(Convert.ToInt32(OrderType.NES));
            mOrderType.Add(Convert.ToInt32(OrderType.Y104));
            mOrderType.Add(Convert.ToInt32(OrderType.Y1F1));
            mOrderType.Add(Convert.ToInt32(OrderType.Y1F2));

            mSubOrderType.Add(Convert.ToInt32(SubOrderType.SO));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.Y105));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.NES));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.Y104));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.Y1F1));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.Y1F2));


            var parameter = new SearchParameters();
            parameter.validCountryCode = "";
            parameter.weekFrom = 0;
            parameter.weekTo = 0;
            parameter.yearFrom = 0;
            parameter.yearTo = 0;
            parameter.shipNo = 0;
            parameter.courier = null;
            parameter.IRID = "";
            parameter.currentWarehouseID = this.CurrentWarehouseID;

            var ds = WMSServiceProxy.GetDataFromWebServiceUpdateAWB("Mixed", false, parameter, (Byte)OrderStatus.Packed, OrderlineStatus.Packed, mOrderType.ToArray(), mSubOrderType.ToArray());
            Session["OutgoingShipmentAWB_List"] = ds;
            gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OutgoingUpdateAWBSize"].ToString());
            gvwOrderHeader.DataSource = ds;
            gvwOrderHeader.DataBind();

            lblTotalShipments.Text = "Total shipments: " + ds.Count().ToString();
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            showAll();
            lblInvalidShipNo.Text = String.Empty;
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

		//James 2011-05-04 update AWB Confirm Click
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isProcessed = false;
            bool IsDataValid = true;
            bool isSingleRecordUpdated = false;
            bool isAllTranSuccess = true;
            var ErrorMsg = string.Empty;

            try
            {
                if (gvwOrderHeader.Rows.Count <= 0)
                {
                    this.PopupMsg("No Orders available.");
                    return;
                }

                var parameter = new UpdateAWBParameter();
                var Rowlist = new List<UpdateAWBRow>();

                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    bool isValidTrans = true;
                    CheckBox chk = (CheckBox)gvrow.FindControl("chkCheck");
                    TextBox txtAWBill = (TextBox)gvrow.FindControl("txtAWB");

                    //Ignore unchecked row
                    if (!(chk.Checked && chk.Enabled))
                        continue;

                    //Set flag, if any record selected for process, then isProcessed = true
                    if (!isProcessed)
                        isProcessed = true;

                    //If AWBill is blank, then end loop
                    if (!txtAWBill.Enabled || txtAWBill.Text == "")
                    {
                        if (txtAWBill.Enabled)
                        {
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Please enter Air Way Bill No.";
                            if (IsDataValid)
                                IsDataValid = false;
                            break;
                        }
                    }

                    ////If a selected shipment's status is Ready to ship or Delivered, then return.
                    //OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));

                    //if (((byte)orderheader.Status == (byte)OrderStatus.Ready_to_ship) || ((byte)orderheader.Status == (byte)OrderStatus.Delivered))
                    //{
                    //    isAllTranSuccess = false;
                    //    gvrow.ForeColor = System.Drawing.Color.Red;
                    //    gvrow.ToolTip = "Order No:" + orderheader.OrderNo + " Shipment's Airwaybill has been updated!";
                    //    PopupMsg("Order No:" + orderheader.OrderNo + " Shipment's Airwaybill has been updated!");
                    //    return;
                    //}

                    var row = new UpdateAWBRow();

                    row.AWBill = txtAWBill.Text;
                    row.OrderHeaderID = gvwOrderHeader.DataKeys[gvrow.RowIndex].Value.ToString();
                    Rowlist.Add(row);
                }
                //Popup error message.
                if (!isProcessed)
                {
                    PopupMsg("Please select orders to Confirm.");
                    return;
                }
                else if (!IsDataValid)
                {
                    PopupMsg("Please Enter Air Way Bill No.");
                    return;
                }


                parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());
                parameter.Rows = Rowlist.ToArray();

                QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];

                ErrorMsg = WMSService.OutgoingUpdateAWB(ref parameter);


                //Set error row color to red
                foreach (GridViewRow row in gvwOrderHeader.Rows)
                {
                    if (gvwOrderHeader.DataKeys[row.RowIndex].Value.ToString() == parameter.ErrorRowID)
                    {
                        row.ToolTip = ErrorMsg;
                        row.ForeColor = System.Drawing.Color.Red;
                    }
                }


                //else if (!isSingleRecordUpdated)
                //    PopupMsg("Failed, Check the data and try again.");
                if (!string.IsNullOrEmpty(ErrorMsg))
                    PopupMsg(ErrorMsg);
                else if (isAllTranSuccess)
                {
                    gvwOrderHeader.DataSource = null;
                    gvwOrderHeader.DataBind();
                    PopupMsg("Airway Bill updated.");
                }


                //HideAndSeek();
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
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "btnConfirm_Click: " + ex.Message, Globals.LoggedinUserID(), ex.StackTrace);
            }

            //HideAndSeek();
        }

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
            else
                showAll();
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
                    e.Row.Cells[9].Text = "To Warehouse";//James 2011-05-12 change index from 8 to 9
                else
                    e.Row.Cells[9].Text = "IRID";//James 2011-05-12 change index from 8 to 9
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //OrderLine orderline = e.Row.DataItem as OrderLine;
                //if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                //    e.Row.Cells[8].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
                //else
                //    e.Row.Cells[8].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;

                //James 2011-05-12 start 
                var row = (UpdateAWBModel)e.Row.DataItem;
                if(row.SubOrderType.ToString() == SubOrderType.StockTransferOut.ToString())
                    e.Row.Cells[9].Text = row.WarehouseSuppliment;
                else
                    e.Row.Cells[9].Text = row.IRID;

                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                if (ckbCusKit != null)
                {
                    if (row.IsCusKit == null)
                        ckbCusKit.Checked = false;
                    else
                        ckbCusKit.Checked = (row.IsCusKit != null & Convert.ToInt32(row.IsCusKit) != 0);
                }
                //James 2011-05-12 End
            }
        }



        #endregion

        #region Code for Multiple.. SO to update ShipPack Webservice and WMS
        /*

        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string ErrMsg = "";
            DataTable dt = new DataTable();
            dt.Columns.Add("OrderHeaderID");
            dt.Columns.Add("CourierID");

            if (gvwOrderHeader.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        DropDownList ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
                        if (ddlCourier.SelectedValue == "")
                        {
                            ErrMsg = "Assign a Courier Service Provider";
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            if (isValid)
                                isValid = false;

                            break;
                        }
                        else
                        {
                            DataRow row = dt.NewRow();
                            row[0] = gvwOrderHeader.DataKeys[gvrow.RowIndex].Value.ToString();
                            row[1] = ddlCourier.SelectedValue;
                            dt.Rows.Add(row);
                        }
                    }
                }

                if (!isValid)
                {
                    PopupMsg(ErrMsg);
                }
                else if (!is1Checked)
                {
                    PopupMsg("Please select Items to be picked.");
                }
                else if (isValid && is1Checked)
                {
                    if (dt.Rows.Count > 0)
                    {
                       ///// using (TransactionScope scope = new TransactionScope())
                        /////{
                        try
                        {
                            TransManager.BeginTransaction();

                            WMSWebService ws = new WMSWebService();
                            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                            Inventory.ListInventory InventoryComboList = new Inventory.ListInventory();
                            foreach (DataRow row in dt.Rows)
                            {
                                OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(row[0]));
                                orderheader.CourierID = row[1].ToString();
                                orderheader.Status = Convert.ToByte(OrderStatus.Packed);
                                orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                orderheader.UpatedDate = Globals.GetDate();

                                foreach (OrderLine orderline in orderheader.OrderLinesByOrderHeaderID)
                                {
                                    orderline.Status = OrderlineStatus.Packed.ToString();
                                    orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                    orderline.UpdatedDate = Globals.GetDate();

                                    Inventory inventory = Inventory.GetInventoryByID(orderline.LineInfo);
                                    inventory.ReservedQuantity -= orderline.SubQuantity;
                                    inventory.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                    inventory.Updatedate = Globals.GetDate();

                                    int ret = 0;// ws.wsShipPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(orderline.BatchNo), orderline.ProductSupplimentBySubProductSupplimentID.ProductID, orderheader.CourierID, Convert.ToInt32(warehouse.WarehouseID), User.Identity.Name);
                                    Inventory.UpdateInventory(inventory);
                                    ProductTransaction.InsertProductTransaction(inventory.LMID, orderline.SubQuantity, Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_out), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                                    string newLMID = Globals.GetUniqueKey();
                                    if (!Convert.ToBoolean(orderheader.IsBOM))
                                    {
                                        Inventory.InsertInventory(newLMID, orderline.SubProductSupplimentID, orderline.SubQuantity, 0, orderline.SUOM, null, null, inventory.StockTypeID, inventory.SubStockTypeID, Globals.GetDate(), InventoryStatus.ReadyToShip.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), orderline.LotNo);
                                        orderline.LineInfo = newLMID;
                                        ProductTransaction.InsertProductTransaction(newLMID, orderline.SubQuantity, Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Stock_In), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                    }

                                    OrderLine.UpdateOrderLine(orderline);

                                }

                                if (Convert.ToBoolean(orderheader.IsBOM))
                                {
                                    string newLMID = Globals.GetUniqueKey();
                                    ProductSuppliment Comboproduct = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderheader.OrderLines[0].ProductSupplimentID));
                                    if (Comboproduct != null)
                                    {
                                        Inventory.InsertInventory(newLMID, Comboproduct.ProductSupplimentID, 1, 0, Comboproduct.StorageUOM, null, null, null, null, Globals.GetDate(), InventoryStatus.ReadyToShip.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, Convert.ToInt64(Session["AuditID"]), null);
                                        ProductTransaction.InsertProductTransaction(newLMID, 1, Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Stock_In), orderheader.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                    }
                                    orderheader.CustomerReference = newLMID;
                                }

                                OrderHeader.UpdateOrderHeader(orderheader);
                            }

                            TransManager.CommitTransaction();
                        }
                        catch
                        {
                            TransManager.RoleBackTransaction();
                        }

                       /////     scope.Complete();
                       ///// }

                        gvwOrderHeader.DataBind();
                        PopupMsg("Goods packed successfully.");
                    }

                }

            }
        }
        */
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
            panelExcel.Visible = false;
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
                        dt.Columns.Add("Status");
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (dr[0] != DBNull.Value && dr[1] != DBNull.Value)
                            {
                                if (Globals.IsNumeric(dr[0]) && !String.IsNullOrEmpty(dr[1].ToString()))
                                {
                                    dr["Status"] = OrderHeader.UpdateAWB(Convert.ToDecimal(dr[0]), dr[1].ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                }
                                else
                                    dr["Status"] = false;
                            }
                            else
                                dr["Status"] = false;
                        }

                        gvwShinoStatus.DataSource = dt.DefaultView;
                        gvwOrderHeader.DataBind();
                        panelExcel.Visible = true;
                    }
                    else
                        ErrMsg = "Uploaded file is not in a specified format, please download the excel template, fill in the details and upload.";
                }
                else
                    ErrMsg = "please enter the details, before you upload.";
            }
            catch (Exception ex)
            {
                // ErrMsg = "Incorrect format. Please check and upload again.";
                ErrMsg = ex.Message;
            }

            gvwShinoStatus.DataBind();
            if (ErrMsg != "")
                PopupMsg(ErrMsg);
            lblTotalShipments.Text = "Total shipments: 0";
        }

        protected void gvwShinoStatus_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "Status")))
                {
                    e.Row.ForeColor = System.Drawing.Color.Green;
                    e.Row.Cells[2].Text = "Updated";
                }
                else
                {
                    e.Row.ForeColor = System.Drawing.Color.Red;
                    e.Row.Cells[2].Text = "Not Updated";
                }
            }
        }

        #region Search Area

        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (txtProduct.Text == "" &&
                    txtIRID.Text.Trim() == "" && txtShipNo.Text.Trim() == "" && ddlValidCountryCountryCodeList.SelectedValue == "" &&
                    txtYearFrom.Text.Trim() == "" && txtYearTo.Text.Trim() == "" &&
                    txtWeekFrom.Text.Trim() == "" && txtToWeek.Text.Trim() == "" && txtOrderDate.Text.Trim() == "" && txtBatchNo.Text.Trim() == "")
            {
                PopupMsg("Please input valid parameters!");
                return;
            }
            if (txtShipNo.Text != "")
            {
                shipno = Convert.ToDecimal(txtShipNo.Text.Trim());
            }
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
        }

        protected void btnBultSearch_Click(object sender, EventArgs e)
        {
                lastSearch = "SearchByProd";
                isSearchByShip = false;
                GetDataFromWebservice(true);
        }
        /// <summary>
        /// GetDataFromWebService update. James 2011-05-10
        /// </summary>
        /// <param name="isBulkSearch">Flag to indicate whether is bulk search</param>
        private void GetDataFromWebservice(bool isBulkSearch)
        {
            try
            {
                var parameter = new SearchParameters();
                var OrderTypes = new List<int>();
                var SubOrderTypes = new List<int>();
                var subOrderType = new SubOrderType();
                var searchList = new System.Text.StringBuilder();
                ViewState["LastSearchBy"] = lastSearch;

                if (lastSearch.Equals("SearchByWMSSO") || lastSearch.Equals("SearchByReship"))
                {
                    parameter.courier = ddlCourier.SelectedValue;
                }
                else if (isBulkSearch)//Contruct Bulk SearchList
                {
                    if (isSearchByShip)
                    {
                        parameter.searchType = 1;
                        foreach (var s in SearchShipNos)
                        {
                            searchList.Append(s).Append(",");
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
                else//Not bulk Search list
                {
                    var prosupplimentid = GetProductCodeSelectedValue();
                    if (prosupplimentid.Equals(0))
                    {
                        if (!String.IsNullOrEmpty(txtProduct.Text))
                        {
                            gvwOrderHeader.DataSource = null;
                            gvwOrderHeader.DataBind();
                            lblTotalShipments.Text = "Total shipments: 0";
                            PopupMsg(WsUnpackErrMsg("102"));
                            return;
                        }
                    }
                    parameter.yearFrom = 0;
                    if (!string.IsNullOrEmpty(txtYearFrom.Text.Trim()))
                        parameter.yearFrom = Convert.ToInt32(txtYearFrom.Text.Trim());
                    parameter.yearTo = 0;
                    if (!string.IsNullOrEmpty(txtYearTo.Text.Trim()))
                        parameter.yearTo = Convert.ToInt32(txtYearTo.Text.Trim());
                    parameter.weekFrom = 0;
                    if (!string.IsNullOrEmpty(txtWeekFrom.Text.Trim()))
                        parameter.weekFrom = Convert.ToInt32(txtWeekFrom.Text.Trim());
                    parameter.weekTo = 0;
                    if (!string.IsNullOrEmpty(txtToWeek.Text.Trim()))
                        parameter.weekTo = Convert.ToInt32(txtToWeek.Text.Trim());
                    parameter.shipNo = 0;
                    if (!string.IsNullOrEmpty(txtShipNo.Text.Trim()))
                        parameter.shipNo = Convert.ToDecimal(txtShipNo.Text.Trim());

                    var msg = Validation.CheckDateParameters(parameter.yearFrom, parameter.yearTo, parameter.weekFrom, parameter.weekTo);
                    if (!string.IsNullOrEmpty(msg))
                    {
                        PopupMsg(msg); return;
                    }

                    if (prosupplimentid != 0)
                        parameter.productID = prosupplimentid;

                    //if (ddlUserUserIDList.SelectedValue != "")
                    //parameter.userId = Convert.ToInt32(ddlUserUserIDList.SelectedValue);
                    parameter.orderDate = null;
                    if (!string.IsNullOrEmpty(txtOrderDate.Text.Trim()))
                        parameter.orderDate = Convert.ToDateTime(txtOrderDate.Text.Trim());

                    parameter.IRID = txtIRID.Text.Trim();
                    //parameter.courier = ddlCourier2.SelectedValue;
                    parameter.batchNo = txtBatchNo.Text.Trim();
                    parameter.lotNo = txtLotNo.Text.Trim();
                    parameter.validCountryCode = ddlValidCountryCountryCodeList.SelectedValue;
                }
                subOrderType = SubOrderType.SO;
                if (ddlPOType.SelectedValue == "1")
                    subOrderType = SubOrderType.SO;
                else if (ddlPOType.SelectedValue == "2")
                    subOrderType = SubOrderType.ReShipment;
                parameter.currentWarehouseID = this.CurrentWarehouseID;
                parameter.onlyPickShipment = null;


                //Search Ordertypes and subordertypes
                OrderTypes.Add(Convert.ToInt32(OrderType.SO));
                OrderTypes.Add(Convert.ToInt32(OrderType.Y105));
                OrderTypes.Add(Convert.ToInt32(OrderType.NES));
                OrderTypes.Add(Convert.ToInt32(OrderType.Y104));
                OrderTypes.Add(Convert.ToInt32(OrderType.Y1F1));
                OrderTypes.Add(Convert.ToInt32(OrderType.Y1F2));
                SubOrderTypes.Add(Convert.ToInt32(subOrderType));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y105));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.NES));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y104));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1F1));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1F2));
                //Search records where OrderHeader status = "Packed" and those OrderLine status = "Packed"

                var ds = WMSServiceProxy.GetDataFromWebServiceUpdateAWB(lastSearch, isBulkSearch, parameter, (Byte)OrderStatus.Packed, OrderlineStatus.Packed, OrderTypes.ToArray(), SubOrderTypes.ToArray());
                Session["OutgoingShipmentAWB_List"] = ds;
                gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OutgoingUpdateAWBSize"].ToString());
                gvwOrderHeader.DataSource = ds;
                gvwOrderHeader.DataBind();

                //Record Down the valid shipnos
                ValidShipNos = ds.Select(item => item.ShipNo).ToList();

                lblTotalShipments.Text = "Total shipments: " + ds.Count().ToString();
            }
            catch (Exception ex)
            {
                var errmsg = "Update AWB Search Fail.";
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errmsg + "Outgoing-Ship No Process-Update AWB: " + ex.Message,
                    Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(errmsg);
            }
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
            List<string> InvalidShipNos = new List<string>();
            string ErrMsg = "";
            try
            {
                if (!FileUpload1.HasFile)
                {
                    PopupMsg("Please select file to upload."); return;
                }
                ExcelDataReader excelReader = new ExcelDataReader(FileUpload1.FileContent, true);
                FileUpload1.FileContent.Close();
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
                ErrMsg = ex.Message;
                this.PopupMsg(ErrMsg);
            }
        }

        #endregion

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

        protected void btnUnpack_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string ErrMsg = "";
            bool breakall = false;

            if (gvwOrderHeader.Rows.Count > 0)
            {
                //WMSWebService ws = new WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                if (warehouse != null)
                {
                    foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                    {
                        bool isValidTrans = false;
                        inventoryList.Clear();


                        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                        {
                            if (!is1Checked)
                                is1Checked = true;

                            bool isAllSuccess = true;
                            OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnOrderlineID")).Value));

                            if (orderline != null)
                            {
                                if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType != Convert.ToInt32(SubOrderType.StockTransferOut))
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
                                                    Inventory inventory1 = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                                                    if (inventory1 != null)
                                                    {
                                                        Inventory inventory = inventory1.Clone();
                                                        if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                                        {
                                                            inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                            inventory.Quantity = (int)inventory.Quantity + Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                            inventoryList.Add(inventory);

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
                                }
                                else
                                    isAllSuccess = false;
                            }
                            else
                                isAllSuccess = false;


                            if (isAllSuccess)
                            {
                                if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType != Convert.ToInt32(SubOrderType.StockTransferOut))
                                {
                                    DataSet ds = new DataSet();
                                    DataTable dt = new DataTable();
                                    dt.Columns.Add("ShipNo");
                                    dt.Columns.Add("ProdCode");
                                    dt.Columns.Add("Remark");
                                    DataRow dr = dt.NewRow();
                                    dr[0] = orderline.ShipNo;
                                    dr[1] = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                                    dr[2] = "";

                                    dt.Rows.Add(dr);
                                    ds.Tables.Add(dt);

                                    DataSet dsResult = WMSWebService.wsShipUnPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);


                                    if (dsResult.Tables.Count > 0)
                                    {
                                        if (dsResult.Tables[0].Columns.Count == 3)
                                        {
                                            if (Convert.ToInt32(dsResult.Tables[0].Rows[0][2]) == 111)
                                                isValidTrans = true;
                                            else
                                            {
                                                ErrMsg = "Webservice : " + WsUnpackErrMsg(dsResult.Tables[0].Rows[0][2].ToString());
                                            }

                                        }
                                        else
                                            ErrMsg = "Invalid dataset returned by webservice.";
                                    }
                                    else
                                        ErrMsg = "Invalid dataset returned by webservice.";
                                }
                                else
                                {
                                    isValidTrans = true;
                                }

                                if (isValidTrans)
                                {
                                    foreach (Inventory inv in inventoryList)
                                    {
                                        Inventory.UpdateInventory(inv);
                                    }
                                    OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                                    //gvrow.Enabled = false;
                                    ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                    gvrow.ToolTip = "Shipment Unpacked.";
                                    gvrow.ForeColor = System.Drawing.Color.Green;
                                }
                                else
                                {
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = ErrMsg;

                                    breakall = true;
                                    break;
                                }
                            }
                            else
                            {
                                ErrMsg = "Invalid shipment details.";
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = ErrMsg;

                                breakall = true;
                                break;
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
                        PopupMsg("Shipment(s) unpacked successfully.");
                    }
                }
            }

            HideAndSeek();
        }


        private string WsUnpackErrMsg(string errcode)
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
                res = "Different warehouse";
            if (errcode == "105")
                res = "Invalid ShipOutDetail (empty or >100)";
            if (errcode == "106")
                res = "Duplicate ShipNo";
            if (errcode == "110")
                res = "Webservice Error";

            return res;
        }

        #region Business Logic Handler

        private string GetPOTypeSelectedValue()
        {
            string item = Request[ddlPOType.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetCountryCountryCodeListSelectedValue()
        {
            string item = Request[ddlValidCountryCountryCodeList.UniqueID];
            return item == null ? "0" : item;
        }

        #endregion

        // Added for CustKit by James 20110510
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

        protected void gvwOrderHeader_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["OutgoingShipmentAWB_List"] == null)
                return;

            var datasource = Session["OutgoingShipmentAWB_List"] as UpdateAWBModel[];

            if (datasource != null)
            {
                gvwOrderHeader.PageIndex = e.NewPageIndex;
                gvwOrderHeader.DataSource = datasource;
                gvwOrderHeader.DataBind();
            }
        }

        private long GetProductCodeSelectedValue()
        {
            string value = string.Empty;

            value = Validation.GetProductCode(txtProduct.Text);

            if (!Globals.IsNumeric(value))
            {
                return 0;
            }

            var proSuppliment = WMSServiceProxy.GetProductSupplimentByCode(value);
            var proSupplimentID = proSuppliment == null ? 0 : proSuppliment.ProductSupplimentID;
            return proSupplimentID;
        }
    }
}
