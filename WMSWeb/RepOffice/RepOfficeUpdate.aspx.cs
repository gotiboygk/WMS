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
using System.Linq;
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
using System.Net.Mail;
using Excel;
using System.IO;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_ConfirmShipment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Server.ScriptTimeout = 1000;
            btnConfirm.Visible = this.IsInRole(Modules.RepOfficeOutgoingFormUpdate, AccessLevel.WriteAccess);
            fuAttachment1.Attributes.Add("onchange", "return validateFileUpload(this);");
            fuAttachment1.Attributes.Add("onchange", "return validateFileUpload(this);");
            btnConfirm.Attributes.Add("onclick", "return validateFileUploads(document.getElementById('" + fuAttachment1.ClientID + "'),document.getElementById('" + fuAttachment2.ClientID + "'));");
            panelButtons.Visible = false;

            if (!Page.IsPostBack)
            {
                //Product Binding
                //ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
                //var products = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                //ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                //ddlProductSupplimentProductSupplimentIDList.DataBind();
                //ddlProductCode.DataSource = products;
                //ddlProductCode.DataBind();
                //ddlProductName1.DataSource = products;
                //ddlProductName1.DataBind();
                //ddlProductCode1.DataSource = products;
                //ddlProductCode1.DataBind();
            }
            base.Page_Load(sender, e);
            SetPage();
        }


        private void SetPage()
        {
            var validCountries = Session["ValidCountries"] as QI.BLL.Inventory.ValidCountry.ListValidCountry;
            if (validCountries == null)
            {
                validCountries = QI.BLL.Inventory.ValidCountry.GetValidCountries();
                Session.Add("ValidCountries", validCountries);
            }

            //ddlCountryCode.DataSource = validCountries;
            //ddlCountryCode.DataBind();

            //Get product dropdown list
            if (Page.Cache["ProductInfoList"] == null)
                WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value, "ProductInfoList");
            else
                InitialProdDropDown((QI.BLL.Inventory.ProductInfo[])Page.Cache["ProductInfoList"]);

            if (Page.IsPostBack)
                return;

            //btnAdd.Visible = false;
            //pFooter.Visible = false;

            if (Session["RepOfficeSearch_DataSource"] != null)
                Session.Remove("RepOfficeSearch_DataSource");

            if (Session["RepOfficeSearch_AdditionalDataSource"] != null)
                Session.Remove("RepOfficeSearch_AdditionalDataSource");
        }

        private void InitialProdDropDown(QI.BLL.Inventory.ProductInfo[] items)
        {
            ddlProductSupplimentProductSupplimentIDList.DataSource = items;
            ddlProductSupplimentProductSupplimentIDList.DataBind();

            ddlProductCode.DataSource = items.OrderBy(t => t.ProdCode);
            ddlProductCode.DataBind();

            ddlProductSupplimentProductSupplimentIDList.Items.Insert(0, new ListItem("--Search By Product Name--", ""));
            ddlProductCode.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
        }


        private void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
        {
            if (e.Result.Count() > 0)
            {
                InitialProdDropDown(e.Result);
                Page.Cache.Insert("ProductInfoList", e.Result);
            }
        }


        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            panelButtons.Visible = gvwOrderHeader.Rows.Count > 0;
        }

        private void showAll()
        {
            gvwOrderHeader.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToInt32(SubOrderType.RepOfficeOutgoing), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null, true);
            gvwOrderHeader.DataBind();
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            ddlBatchNo.Items.Clear();
            ddlBatchNo.Items.Add(new ListItem("All ORS Nos", ""));
            showAll();
            panelButtons.Visible = gvwOrderHeader.Rows.Count > 0;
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

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            if (ddlShipTypeStatus.SelectedValue == "0" && string.IsNullOrEmpty(txtNewAWB.Text.Trim()))
            {
                PopupMsg("AWB No cannot be empty.");
                return;
            }

            bool isSelected = false;
            bool isFailure = false;

            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");
            dt.Columns.Add("OISNo");
            int ReqQty = 0;
            Hashtable ht = new Hashtable();

            Hashtable htPQty = new Hashtable();

            string IRID = Globals.GetDate().ToString("yyyyMMddHHmm_" + User.Identity.Name);

            foreach (GridViewRow row in gvwOrderHeader.Rows)
            {
                if (((CheckBox)row.FindControl("chkCheck")).Checked && ((CheckBox)row.FindControl("chkCheck")).Enabled)
                {

                    isSelected = true;

                    OrderLine orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(gvwOrderHeader.DataKeys[row.RowIndex].Value), null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Pending), this.CurrentWarehouseID);

                    if (orderline != null)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = gvwOrderHeader.DataKeys[row.RowIndex].Values[0];
                        dr[1] = orderline.BatchNo;
                        ht.Add(gvwOrderHeader.DataKeys[row.RowIndex].Values[0].ToString(), row.RowIndex);
                        dt.Rows.Add(dr);
                    }
                    else
                    {
                        row.ToolTip = "Shipment not belongs to this warehouse.";
                        row.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }

            if (isSelected && dt.Rows.Count > 0)
            {
                //QI.WS.WMSWebService ws = new QI.WS.WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                ds.Tables.Add(dt);

                var strAWB = string.IsNullOrEmpty(txtNewAWB.Text) ? string.Empty : txtNewAWB.Text.Trim();

                //DataSet dsResult = ws.wsRepOffice_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(warehouse.WarehouseID), ConfigurationManager.AppSettings["wmsWsuser"].ToString(), ds, txtLineInfo.Text); //Globals.LoggedinUserName()
                //DataSet dsResult = ws.wsRepOffice_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds, txtLineInfo.Text); 
                DataSet dsResult = WMSWebService.wsRepOffice_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(),
                    Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds, txtLineInfo.Text, strAWB, ddlShipTypeStatus.SelectedValue);
                //DataSet dsResult = ws.wsRepOffice_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(),
                //   Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds, txtLineInfo.Text, strAWB, ddlShipTypeStatus.SelectedValue);
                bool isSuccess = false;
                int cnt = 0;

                //DataSet dsGI = new DataSet();
                //DataTable dtGI = new DataTable();
                //dtGI.Columns.Add("SONo", typeof(string));
                //dtGI.Columns.Add("OrderLineID", typeof(Int64));
                //dtGI.Columns.Add("SONoMaterialNo", typeof(string));
                //dtGI.Columns.Add("MaterialCode", typeof(Int64));
                //dtGI.Columns.Add("Quantity", typeof(Int64));
                //dtGI.Columns.Add("StorageLoc", typeof(string));

                DataSet dsGIComplete = new DataSet();
                DataTable dtGIComplete = new DataTable();
                dtGIComplete.Columns.Add("OrderLineID", typeof(Int64));
                dtGIComplete.Columns.Add("AWBNo", typeof(string));
                dtGIComplete.Columns.Add("Remarks", typeof(string));



                if (dsResult.Tables.Count > 0)
                {
                    if (dsResult.Tables[0].Columns.Count == 2)
                    {
                        if (dsResult.Tables[0].Rows.Count > 0)
                        {

                            string attch1 = "", attch2 = "", attchname = null;

                            AttchmentUpload(fuAttachment1, IRID + "_1", out attch1);
                            AttchmentUpload(fuAttachment2, IRID + "_2", out attch2);

                            if (attch1 != "" && attch2 != "")
                            {
                                if (attch1 != "")
                                    attchname = attch1;

                                if (attch1 != "")
                                {
                                    if (attchname != "")
                                        attchname += "#" + attch2;
                                    else
                                        attchname = attch2;
                                }
                            }

                            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                            ProductTransaction.ListProductTransaction transactionList = new ProductTransaction.ListProductTransaction();

                            foreach (DataRow row in dsResult.Tables[0].Rows)
                            {
                                GridViewRow gvwrow = gvwOrderHeader.Rows[Convert.ToInt32(ht[row[0]])];

                                if (row[1].ToString() == "111")
                                {
                                    OrderLine orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(row[0]), null, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Pending), this.CurrentWarehouseID);


                                    #region Inventory Deduction
                                    bool isAllSuccess = true;

                                    inventoryList.Clear();
                                    transactionList.Clear();
                                    ReqQty = 0;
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
                                                            ReqQty += Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                            inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                            inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                            inventoryList.Add(inventory);
                                                            transactionList.Add(new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_out), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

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
                                            Inventory.UpdateInventory(inv.LMID, 0, -(int)inv.UpdatedBy, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                        }

                                        foreach (ProductTransaction trans in transactionList)
                                        {
                                            ProductTransaction.InsertProductTransaction(trans.LMID, trans.Quantity, trans.TransactionDate,
                                                trans.FromLocation, trans.ToLocation, trans.TransTypeID, trans.OrderHeaderID, trans.WarehouseSupplimentID,
                                                trans.UpdatedBy, trans.UpdatedDate, null);
                                        }
                                    }

                                    orderline.Status = OrderlineStatus.Delivered.ToString();
                                    orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                    orderline.UpdatedDate = Globals.GetDate();
                                    orderline.LotNo = txtCustIC.Text;
                                    orderline.LMID = txtCustomer.Text;
                                    orderline.LMID1 = ddlShipTypeStatus.SelectedItem.Text;
                                    orderline.Remarks = attchname;

                                    OrderLine.UpdateOrderLine(orderline);


                                    //OrderLine.InsertSAP_GoodsIssue_NormalSO("601", long.Parse(orderline.OrderHeaderByOrderHeaderID.OrderNo.ToString()),
                                    //    orderline.OrderHeaderID, orderline.OrderLineID, long.Parse(Prod.ProductID.ToString()), Prod.ProductDesc,
                                    //    Prod.ProductSupplimentID, ReqQty, orderline.StorageLoc);
                                    //(new SOMSWebService.Service()).wsProcessGoodsIssueBasedOnSalesOrder(
                                    //    Convert.ToInt64(orderline.OrderHeaderByOrderHeaderID.OrderNo), orderline.OrderHeaderID, orderline.OrderLineID,
                                    //    Convert.ToInt64(Prod.ProductID), Prod.ProductDesc,
                                    //    Prod.ProductSupplimentID, ReqQty, orderline.StorageLoc, (long)Globals.LoggedinUserID());
                                    OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Delivered), txtNewAWB.Text, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                                    //OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Delivered), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                    //(new SOMSWebService.Service()).wsCompleteGoodsIssueBasedOnSalesOrder(
                                    //    orderline.OrderHeaderByOrderHeaderID.ForwardOrderRef, "", orderline.OrderLineID, (long)Globals.LoggedinUserID());
                                    if (ddlShipTypeStatus.SelectedValue == "0")
                                    {
                                        DataRow dr2 = dtGIComplete.NewRow();
                                        dr2["OrderLineID"] = orderline.OrderLineID;
                                        dr2["AWBNo"] = "";
                                        dr2["Remarks"] = this.txtLineInfo.Text.Trim();
                                        dtGIComplete.Rows.Add(dr2);
                                    }
                                    else
                                    {
                                        DataRow dr2 = dtGIComplete.NewRow();
                                        dr2["OrderLineID"] = orderline.OrderLineID;
                                        dr2["AWBNo"] = this.txtNewAWB.Text.Trim();
                                        dr2["Remarks"] = "";
                                        dtGIComplete.Rows.Add(dr2);
                                    }
                                    //OrderLine.UpdateSAP_GoodsIssue_NormalSO(orderline.OrderHeaderByOrderHeaderID.ForwardOrderRef, "", orderline.OrderLineID);

                                    gvwrow.ToolTip = "Updated successfully";
                                    gvwrow.ForeColor = System.Drawing.Color.Green;
                                    gvwrow.Visible = false;
                                    ((CheckBox)gvwrow.FindControl("chkCheck")).Enabled = false;

                                    isSuccess = true;

                                    #endregion
                                }
                                else
                                {
                                    cnt += 1;
                                    isFailure = true;
                                    if (row[0].ToString() == "0")
                                    {
                                        cnt = -1;
                                    }
                                    else
                                    {
                                        gvwrow.ToolTip = wsError(row[1].ToString());
                                        gvwrow.ForeColor = System.Drawing.Color.Red;
                                    }
                                }
                            }
                        }
                    }
                }

                dsGIComplete.Tables.Add(dtGIComplete);
                try
                {
                    DataSet QNDS = new DataSet();
                    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();

                    if (dsGIComplete.Tables[0].Rows.Count > 0)
                    {
                        QNDS = wsSoms.wsCompleteGI(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIComplete, Convert.ToInt64(Globals.LoggedinUserID()));
                        base.errorlogofSOMS(QNDS);
                    }
                }
                catch (Exception ex)
                {
                    PopupMsg(ex.Message);
                    base.ExceptionError(ex);
                }

                if (isSuccess)
                {
                    if (isFailure)
                        PopupMsg("Some of the Outgoing slip(s) not updated, please check the error details");
                    else
                        PopupMsg("Outgoing slip(s) updated successfully");


                    gvwOrderHeader.DataBind();
                    txtCustIC.Text = "";
                    txtCustomer.Text = "";
                    txtLineInfo.Text = "";
                    panelButtons.Visible = false;
                    this.txtShipNo.Text = "";
                    this.txtIRID.Text = "";

                    ddlBatchNo.Items.Clear();
                    ddlBatchNo.Items.Add(new ListItem("All ORS Nos", ""));

                }
                else if (isFailure)
                {

                    if (ht.Keys.Count == cnt)
                    {
                        PopupMsg("Outgoing slip(s) not updated, please check the error details");
                    }
                    else
                    {
                        if (cnt == -1)
                            PopupMsg("Some of the Outgoing slip(s) not updated, Webservice error.");
                        else
                            PopupMsg("Some of the Outgoing slip(s) not updated, please check the error details");
                    }
                }


            }
            else
            {
                PopupMsg("Please select items to create outgoing slip");
            }


        }


        private string wsError(string errcode)
        {
            string res = "Successful";

            if (errcode == "100")
                res = "Invalid Password";
            else if (errcode == "101")
                res = "Invalid warehouse";
            else if (errcode == "102")
                res = "Invalid UserID";
            else if (errcode == "103")
                res = "No record found";
            else if (errcode == "104")
                res = "Invalid TCType";
            else if (errcode == "105")
                res = "Not Enough Stock";
            else if (errcode == "110")
                res = "Webservice Error";
            else if (errcode == "111")
                res = "Successful";

            return res;


        }

        private bool AttchmentUpload(FileUpload filUpload, string refFileName, out string outFileName)
        {

            bool ret = false;

            outFileName = "";

            // If file field isn’t empty
            if (filUpload.PostedFile != null)
            {
                try
                {
                    // Check file size (mustn’t be 0)
                    HttpPostedFile myFile = filUpload.PostedFile;
                    int nFileLen = myFile.ContentLength;
                    if (nFileLen == 0)
                    {
                        return false;
                    }

                    string sFileExtension = Path.GetExtension(myFile.FileName).ToLower();


                    string sFilename = refFileName + sFileExtension;

                    if (sFilename != "")
                    {
                        System.IO.File.Delete(Server.MapPath("~/Attachments/" + sFilename));
                    }

                    // Read file into a data stream
                    byte[] myData = new Byte[nFileLen];
                    myFile.InputStream.Read(myData, 0, nFileLen);

                    //Save the stream to disk
                    System.IO.FileStream newFile = new System.IO.FileStream(Server.MapPath("~/Attachments/" + sFilename), System.IO.FileMode.Create);
                    newFile.Write(myData, 0, myData.Length);
                    newFile.Close();

                    outFileName = sFilename;
                    ret = true;
                }
                catch (Exception ex)
                {
                    PopupMsg(ex.Message);
                    ret = false;
                }
            }

            return ret;
        }

        private DataSet GetShipDataset()
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");
            dt.Columns.Add("ProdCode");
            dt.Columns.Add("AWB");
            ds.Tables.Add(dt);

            return ds;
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

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderLine orderline = e.Row.DataItem as OrderLine;

                ListItem lt = ddlBatchNo.Items.FindByValue(orderline.BatchNo);
                if (lt == null)
                {
                    ddlBatchNo.Items.Add(new ListItem(orderline.BatchNo));
                }

                var irname = e.Row.FindControl("lblIRName") as Label;
                if (orderline.ShipNo.HasValue)
                    irname.Text = WMSQNDBServiceProxy.wsGetIRNameByShipNo(Globals.LoggedinUserID().Value, orderline.ShipNo.Value);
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

            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;

            if (lastSearch.Equals("SearchByWMSSO"))
                call2Ws = false;

            if (lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (call2Ws)
            {

                #region Normal search

                int YearFrom = 0;
                if (txtYearFrom.Text != "")
                    YearFrom = Convert.ToInt32(txtYearFrom.Text);

                int YearTo = 0;
                if (txtYearTo.Text != "")
                    YearTo = Convert.ToInt32(txtYearTo.Text);
                int WeekFrom = 0;
                if (txtWeekFrom.Text != "")
                    WeekFrom = Convert.ToInt32(txtWeekFrom.Text);
                int weekTo = 0;
                if (txtToWeek.Text != "")
                    weekTo = Convert.ToInt32(txtToWeek.Text);

                decimal shipno = 0;
                if (txtShipNo.Text != "")
                {
                    shipno = Convert.ToDecimal(txtShipNo.Text);
                }

                #endregion

                #region Bulk Search

                int SearchType = 1;
                StringBuilder Searchlist = new StringBuilder();

                if (isSearchByShip)
                {
                    SearchType = 1;
                    foreach (ListItem lt in lstSearchValues.Items)
                    {
                        Searchlist.Append(lt.Value + ",");
                    }
                }
                else
                {
                    //SearchType = 2;
                    //foreach (ListItem lt in lstProducts.Items)
                    //{
                    //    Searchlist.Append(lt.Value + ",");
                    //}
                }

                if (isBulkSearch)
                {
                    if (Searchlist.Length <= 0)
                    {
                        if (SearchType == 1)
                            lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                        else
                            lblMsg.Text = "Please add list of Products  to search list  before you search.";

                        return;
                    }
                }

                #endregion

                // Get Data from WMS
                SubOrderType subOrderType = SubOrderType.RepOfficeOutgoing;

                if (isBulkSearch)
                {

                    gvwOrderHeader.DataSource = OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Pending, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, true);
                    ddlBatchNo.Items.Clear();
                    ddlBatchNo.Items.Add(new ListItem("All ORS Nos", ""));
                    gvwOrderHeader.DataBind();
                }
                else
                {
                    Int64? ProductID = null;
                    if (ddlProductCode.SelectedValue != "")
                        ProductID = Convert.ToInt64(ddlProductCode.SelectedValue);

                    DateTime? orderdate = null;
                    int? userid = null;

                    //if (ddlUserUserIDList.SelectedValue != "")
                    //    userid = Convert.ToInt32(ddlUserUserIDList.SelectedValue);

                    if (txtOrderDate.Text != "")
                        orderdate = Convert.ToDateTime(txtOrderDate.Text);

                    string batchno = "";
                    if (txtORSNo.Text != "")
                        batchno = txtORSNo.Text;
                    if (ddlBatchNo.SelectedValue != "")
                        batchno = ddlBatchNo.SelectedValue;

                    //gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.RepOfficeOutgoing), 
                    //    Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, 
                    //    YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID, 
                    //    (Byte)OrderStatus.Pending, ddlCourier2.SelectedValue, batchno, txtLotNo.Text, true, userid, orderdate);
                    gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.RepOfficeOutgoing),
                        Convert.ToInt32(subOrderType), string.Empty,
                        YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID,
                        (Byte)OrderStatus.Pending, string.Empty, batchno, txtLotNo.Text, true, userid, orderdate);
                    ddlBatchNo.Items.Clear();
                    ddlBatchNo.Items.Add(new ListItem("All ORS Nos", ""));
                    gvwOrderHeader.DataBind();
                }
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
                //if (ddlProductCode1.SelectedValue != "")
                //{
                //    if (lstProducts.Items.FindByText(ddlProductCode1.SelectedItem.Text) == null)
                //        lstProducts.Items.Add(new ListItem(ddlProductCode1.SelectedItem.Text, ddlProductName1.SelectedValue));
                //}

                //if (lstProducts.Items.Count > 0)
                //{
                //    lstProducts.Visible = true;
                //    btnRemoveSearchByProd.Visible = true;
                //    btnSearchByProd.Visible = true;
                //}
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


            //if (lstProducts.Items.Count > 0)
            //{
            //    if (lstProducts.SelectedIndex > -1)
            //        lstProducts.Items.RemoveAt(lstProducts.SelectedIndex);
            //}

            //if (lstProducts.Items.Count == 0)
            //{
            //    lstProducts.Visible = false;
            //    btnRemoveSearchByProd.Visible = false;
            //    btnSearchByProd.Visible = false;
            //}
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
            else
            {
                showAll();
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
                StringBuilder excelbld = new StringBuilder();
                excelbld.Append("<table>");
                if (gvwOrderHeader.HeaderRow != null)
                {
                    excelbld.Append("<tr>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[2].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[3].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[4].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[5].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[6].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[7].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[8].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[9].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[10].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[11].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[12].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[13].Text + "</td>");
                    excelbld.Append("</tr>");
                }
                foreach (GridViewRow row in gvwOrderHeader.Rows)
                {
                    excelbld.Append("<tr>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[2].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[3].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[4].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[5].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[6].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[7].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[7].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[9].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((Label)row.Cells[10].Controls[1]).Text + "</td>");
                    excelbld.Append("<td>" + row.Cells[11].Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[12].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[13].Controls[0]).Text + "</td>");
                    excelbld.Append("</tr>");
                }
                excelbld.Append("</table>");

                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.ClearHeaders();
                HttpContext.Current.Response.ClearContent();
                HttpContext.Current.Response.AddHeader(
                    "content-disposition", "attachment; filename=ShipmentsList.xls");
                HttpContext.Current.Response.ContentType = "application/ms-excel";
                HttpContext.Current.Response.Write(excelbld.ToString());
                HttpContext.Current.Response.End();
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

        #region Utility

        //private WMSWebService _ismService;
        //private WMSWebService ISMService
        //{
        //    get
        //    {
        //        if (_ismService == null)
        //        {
        //            _ismService = new WMSWebService();
        //        }

        //        return _ismService;
        //    }
        //}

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
                    _qndbproxy.wsGetProductSupplimentListCompleted += new QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventHandler(_qndbproxy_wsGetProductSupplimentListCompleted);
                }
                return _qndbproxy;
            }
        }

        #endregion
    }
}