//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     24-May-2011   James               Change for Confirm AWB update     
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
using QI.BLL.Inventory;
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Excel;
using System.Collections.Generic;
using System.Linq;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_SO2PAck_AWB : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnConfirm.Visible = this.IsInRole(Modules.ST_Update_AWB, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
                ddlProductSupplimentProductSupplimentIDList.DataBind();
            }
            base.Page_Load(sender, e);
        }

        private void showAll()
        {
            gvwOrderHeader.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed);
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
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     24-May-2011   James               Change for Confirm AWB update
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isProcessed = false; ;
            bool isAllTranSuccess = true;

            var parameter = new STUpdateAWBParameter();
            var rowinfolist = new List<STUpdateAWBRowInfo>();

            try
            {
                if (gvwOrderHeader.Rows.Count > 0)
                {
                    foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                    {

                        CheckBox chk = (CheckBox)gvrow.FindControl("chkCheck");
                        TextBox txtAWBill = (TextBox)gvrow.FindControl("txtAWB");

                        if (chk.Checked && chk.Enabled)
                        {
                            if (!isProcessed)
                                isProcessed = true;

                            if (txtAWBill.Enabled && txtAWBill.Text != "")
                            {
                                var row = new STUpdateAWBRowInfo();
                                row.OrderHeaderID = gvwOrderHeader.DataKeys[gvrow.RowIndex].Value.ToString();
                                row.RowIndex = gvrow.RowIndex;
                                row.AWBill = txtAWBill.Text;
                                rowinfolist.Add(row);
                            }
                            else
                            {
                                if (txtAWBill.Enabled)
                                {
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Please enter Air Way Bill No.";

                                    PopupMsg(gvrow.ToolTip);
                                    return;
                                }
                            }

                        }
                    }
                    //If none of them selected, return.
                    if (!isProcessed)
                    {
                        PopupMsg("Please select orders to Confirm.");
                        return;
                    }
                    //Assign value to parameters
                    parameter.Rows = rowinfolist.ToArray();
                    parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());
                    //Call Web Service function to perform update.
                    var ErrMsg = WMSServiceProxy.STUpdateAWBConfirm(ref parameter);

                    if (isAllTranSuccess & string.IsNullOrEmpty(ErrMsg))
                    {
                        gvwOrderHeader.DataSource = null;
                        gvwOrderHeader.DataBind();
                        PopupMsg("Airway Bill updated.");
                    }
                    if (!string.IsNullOrEmpty(ErrMsg))
                    {
                        gvwOrderHeader.Rows[parameter.ErrorRowIndex].ToolTip = ErrMsg;
                        gvwOrderHeader.Rows[parameter.ErrorRowIndex].ForeColor = System.Drawing.Color.Red;
                        PopupMsg(ErrMsg);
                    }
                }
                else
                {
                    this.PopupMsg("No Orders available.");
                }

                HideAndSeek();
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "btnConfirm_Click:" + ex.Message, Globals.LoggedinUserID(), ex.StackTrace);
            }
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
            //else
            //showAll();
        }
        //     End Revisions --------------------------------------------------------------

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
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     24-May-2011   James               Change the Gridview header for ST update AWB, all Stock Transfer suborder type should all be stock transfer out
        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //if (lastSearch == "SearchByWMSSO")
                if (ddlPOType.SelectedItem.Text == "Stock Transfer")
                    e.Row.Cells[9].Text = "To Warehouse";
                else
                    e.Row.Cells[9].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //OrderLine orderline = e.Row.DataItem as OrderLine;
                //if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                //    e.Row.Cells[9].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
                //else
                //    e.Row.Cells[9].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;

                //var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                //if (ckbCusKit != null)
                //{
                //    ckbCusKit.Checked = (orderline.IsCusKit != 0);
                //}
                var row = e.Row.DataItem as STUpdateAWBModel;
                if (row.SubOrderType.ToString() == ((int)SubOrderType.StockTransferOut).ToString())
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

        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
        }


        bool isSearchByShip = true;
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     24-May-2011   James               Change the GetDataFromWebService Function
        /// <summary>
        /// Stock Transfer module do only load orderlines that subordertype == StockTransferOut
        /// </summary>
        /// <param name="isBulkSearch"></param>
        private void GetDataFromWebservice(bool isBulkSearch)
        {

            ViewState["LastSearchBy"] = lastSearch;
            var parameter = new SearchParameters();
            var OrderTypes = new List<int>();
            var SubOrderTypes = new List<int>();

            OrderTypes.Add(Convert.ToInt32(OrderType.SO));
            SubOrderTypes.Add(Convert.ToInt32(SubOrderType.StockTransferOut));

            parameter.batchNo = txtBatchNo.Text;
            parameter.yearFrom = 0;
            parameter.yearTo = 0;
            parameter.weekFrom = 0;
            parameter.weekTo = 0;

            parameter.shipNo = 0;

            parameter.courier = ddlCourier.SelectedValue;
            parameter.currentWarehouseID = this.CurrentWarehouseID;
            parameter.validCountryCode = ddlValidCountryCountryCodeList.SelectedValue;
            parameter.productID = null;
            if (!string.IsNullOrEmpty(Request[ddlProductSupplimentProductSupplimentIDList.UniqueID]))
                parameter.productID = Convert.ToInt64(Request[ddlProductSupplimentProductSupplimentIDList.UniqueID]);

            var data = WMSServiceProxy.GetDataFromWebServiceSTUpdateAWB(lastSearch, false, parameter, (byte)OrderStatus.Packed, OrderlineStatus.Packed, OrderTypes.ToArray(), SubOrderTypes.ToArray());

            Session["ST_UpdateAWB_List"] = data;
            gvwOrderHeader.DataSource = data;
            gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STUpdateAWBSize"].ToString());
            gvwOrderHeader.DataBind();
        }
        //     End Revisions --------------------------------------------------------------

        protected void btnSearchTransfer_Click(object sender, EventArgs e)
        {
            if (ddlPOType.SelectedValue == "3")
                lastSearch = "SearchByWMSSO";
            else if (ddlPOType.SelectedValue == "2")
                lastSearch = "SearchByReship";
            GetDataFromWebservice(false);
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


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     24-May-2011   James               Add Paging for gridview
        protected void gvwOrderHeader_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["ST_UpdateAWB_List"] == null)
                return;

            var invlist = Session["ST_UpdateAWB_List"] as STUpdateAWBModel[];
            if (invlist == null)
                return;

            gvwOrderHeader.PageIndex = e.NewPageIndex;
            gvwOrderHeader.DataSource = invlist;
            gvwOrderHeader.DataBind();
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

                return proxy;
            }
        }
        //     End Revisions --------------------------------------------------------------

    }
}
