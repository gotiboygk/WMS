using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.Linq;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using QI.UI.Admin;
using QI.WS;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using QI;
using System.Threading;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.WMS;

public partial class RepOffice_RepOfficeSearchN : AdminBasePage
{
    #region Private Members

    private const string SOStatus = "Normal Outstanding";

    #endregion

    private QI.BLL.WMS.WarehouseSuppliment _currentWareHouse;
    private QI.BLL.WMS.WarehouseSuppliment CurrentWareHouse
    {
        get
        {
            if (_currentWareHouse == null)
            {
                _currentWareHouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                //_currentWareHouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(WarehouseSuppID);
            }

            return _currentWareHouse;
        }
    }

    private Dictionary<string, int> _inventoryQty;
    private Dictionary<string, int> InventoryQty
    {
        get
        {
            if (_inventoryQty == null)
                _inventoryQty = new Dictionary<string, int>();

            return _inventoryQty;
        }
    }


    #region Page Events

    protected void Page_Load(object sender, EventArgs e)
    {
        SetPage();
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        SetFormDescription();

        //udpProductSearch.Visible = (lstProducts.Items.Count > 0);
        udpShipSearch.Visible = (lstShipNo.Items.Count > 0);
        //btnPSearch.Visible = (lstProducts.Items.Count > 0);
        //btnRemoveSearchByProd.Visible = (lstProducts.Items.Count > 0);
        btnRemoveSearchByShip.Visible = (lstShipNo.Items.Count > 0);
        btnSSearch.Visible = (lstShipNo.Items.Count > 0);
    }

    #endregion

    #region Button Events

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        var dsShipmentInfo = Session["RepOfficeSearch_DataSource"] as DataSet;
        var dsAddShipmentInfo = Session["RepOfficeSearch_AdditionalDataSource"] as DataSet;

        if (dsShipmentInfo == null || dsShipmentInfo.Tables.Count == 0)
            return;

        if (dsAddShipmentInfo == null || dsAddShipmentInfo.Tables.Count == 0)
        {
            dsAddShipmentInfo = dsShipmentInfo.Clone();
            dsAddShipmentInfo.Tables[0].Clear();
            Session.Add("RepOfficeSearch_AdditionalDataSource", dsAddShipmentInfo);
        }

        foreach (GridViewRow dvRow in gvShipmentInfo.Rows)
        {
            var chkCheck = dvRow.FindControl("chkCheck") as CheckBox;
            var txtSerialNo = dvRow.FindControl("txtSerialNo") as TextBox;
            if (chkCheck == null || !chkCheck.Checked)
                continue;

            var shipno = gvShipmentInfo.DataKeys[dvRow.RowIndex].Value;

            var shipment = (from rShipmentInfo in dsShipmentInfo.Tables[0].AsEnumerable()
                            where rShipmentInfo.Field<decimal>("ShipNo") == (decimal)gvShipmentInfo.DataKeys[dvRow.RowIndex].Value
                            select rShipmentInfo).FirstOrDefault();

            if (shipment == null)
                continue;

            //search add shipment grid
            var ashipment = (from aShipmentInfo in dsAddShipmentInfo.Tables[0].AsEnumerable()
                             where aShipmentInfo.Field<decimal>("ShipNo") == (decimal)gvShipmentInfo.DataKeys[dvRow.RowIndex].Value
                             select aShipmentInfo).FirstOrDefault();

            if (ashipment != null)
            {
                continue;
            }

            shipment["IsSelected"] = true;
            shipment["SerialNo"] = txtSerialNo.Text;
            dsAddShipmentInfo.Tables[0].Rows.Add(shipment.ItemArray);
        }

        gvShipmentInfo.DataSource = dsShipmentInfo;
        gvShipmentInfo.DataBind();

        gvAddShipment.DataSource = dsAddShipmentInfo;
        gvAddShipment.DataBind();

        pFooter.Visible = dsAddShipmentInfo.Tables.Count > 0 && dsAddShipmentInfo.Tables[0].Rows.Count > 0;
    }

    protected void btnPacked_Click(object sender, EventArgs e)
    {
        var shipments = new List<QI.BLL.Inventory.ShipmentInfo>();
        var dsAddShipmentInfo = Session["RepOfficeSearch_AdditionalDataSource"] as DataSet;
        if (dsAddShipmentInfo == null)
            return;

        var shiplist = string.Empty;
        foreach (GridViewRow dvRow in gvAddShipment.Rows)
        {
            var chkCheck = dvRow.FindControl("chkCheck1") as CheckBox;
            if (chkCheck == null || !chkCheck.Checked || !chkCheck.Enabled)
                continue;

            var shipno = gvAddShipment.DataKeys[dvRow.RowIndex].Value;
            var drwShipment = (from rNewShipment in dsAddShipmentInfo.Tables[0].AsEnumerable()
                               where rNewShipment.Field<decimal>("ShipNo") == (decimal)gvAddShipment.DataKeys[dvRow.RowIndex].Value
                               select rNewShipment).FirstOrDefault();

            if (drwShipment == null)
                continue;
            Globals.GetUniqueKey();
            var shipment = new QI.BLL.Inventory.ShipmentInfo();
            shipment.ShipNo = Convert.ToDecimal(drwShipment["ShipNo"]);
            shipment.ProdCode = drwShipment["ProdCode"].ToString();
            shipment.Quantity = Convert.ToInt32(drwShipment["Quantity"]);
            shipment.SerialNo = drwShipment["SerialNo"].ToString();
            shiplist = string.IsNullOrEmpty(shiplist) ? shipment.ShipNo.ToString() : shiplist + "," + shipment.ShipNo.ToString();
            shipments.Add(shipment);
        }

        if (shipments.Count == 0)
        {
            PopupMsg("Please select Items to create outgoing slip.");
            return;
        }

        WMSQNDBServiceProxy.wsProcessRepOfficeAsync(shipments.ToArray(), Globals.LoggedinUserID().Value, Globals.LoggedinUserName(), this.CurrentWarehouseID, txtRecpName.Text,
        txtRecpIRID.Text, Convert.ToDateTime(txtOrderDate.Text), txtLineInfo.Text, shiplist);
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

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(fuExcel.FileName))
        {
            PopupMsg("No file is selected");
            return;
        }

        try
        {
            var excelReader = new Excel.ExcelDataReader(fuExcel.FileContent, true);
            fuExcel.FileContent.Close();
            var ds = excelReader.WorkbookData;    // get the first worksheet of the workbook   
            var dt = excelReader.WorkbookData.Tables[0];

            if (dt.Rows.Count > 0 && dt.Columns.Count == 1)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (row[0] == DBNull.Value)
                        continue;

                    if (Globals.IsNumeric(row[0]))
                        lstShipNo.Items.Add(new ListItem(row[0].ToString(), row[0].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Invalid file", Globals.LoggedinUserID().Value, ex.Message);
            PopupMsg("Invalid file content / format to upload, please check");
        }
    }

    protected void btnVSearch_Click(object sender, EventArgs e)
    {
        ViewState["Search"] = "btnVSearch";
        SearchByVariable();
    }

    protected void btnPSearch_Click(object sender, EventArgs e)
    {
        ViewState["Search"] = "btnPSearch";
        SearchByProd();
    }

    protected void btnSSearch_Click(object sender, EventArgs e)
    {
        ViewState["Search"] = "btnSSearch";
        SearchByShipNo();
    }

    protected void btnAddSearchByProd_Click(object sender, EventArgs e)
    {
        //var product = ProductSuppliment.GetProductSupplimentByCode(GetDropDownListValue(ddlBProdCode));
        //lstProducts.Items.Add(new ListItem(product.ProductDesc, product.ProductID));
    }

    protected void btnAddSearchByShip_Click(object sender, EventArgs e)
    {
        if (lstShipNo.Items.FindByValue(txtSShipNo.Text) != null)
            return;

        lstShipNo.Items.Add(new ListItem(txtSShipNo.Text.Trim(), txtSShipNo.Text.Trim()));
        btnAddSearchByShip.Visible = true;
        btnRemoveSearchByShip.Visible = true;
    }

    protected void btnRemoveSearchByShip_Click(object sender, EventArgs e)
    {
        if (lstShipNo.SelectedIndex != -1)
            return;

        lstShipNo.Items.RemoveAt(lstShipNo.SelectedIndex);
    }

    protected void btnRemoveSearchByProd_Click(object sender, EventArgs e)
    {
        //if (lstProducts.SelectedIndex != -1)
        //    return;

        //lstProducts.Items.RemoveAt(lstProducts.SelectedIndex);
    }

    #endregion

    #region Grid Events

    protected void gvAddShipment_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvAddShipment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvAddShipment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    protected void gvAddShipment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
    }

    protected void gvAddShipment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var datasource = Session["RepOfficeSearch_AdditionalDataSource"] as DataSet;

        if (datasource != null)
        {
            gvAddShipment.PageIndex = e.NewPageIndex;
            gvAddShipment.DataSource = datasource;
            gvAddShipment.DataBind();
        }
    }

    protected void gvShipmentInfo_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvShipmentInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvShipmentInfo_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    protected void gvShipmentInfo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        var shipment = e.Row.DataItem as DataRowView;
        if (shipment == null)
            return;

        var isSelected = shipment.Row["IsSelected"];
        var serialNo = shipment.Row["SerialNo"];
        var prodcode = shipment.Row["ProdCode"].ToString();
        var reqQty = Convert.ToInt32(shipment.Row["Quantity"]);
        var chkCheck = e.Row.FindControl("chkCheck") as CheckBox;
        var txtSerialNo = e.Row.FindControl("txtSerialNo") as TextBox;
        int dbQty = 0;

        if (InventoryQty.ContainsKey(prodcode))
        {
            dbQty = InventoryQty[prodcode];
        }
        else
        {
            dbQty = WMSQNDBServiceProxy.wsGetOutgoingStock(Globals.LoggedinUserID().Value, this.CurrentWarehouseID, prodcode, 12);
            //dbQty = WMSQNDBServiceProxy.wsGetOutgoingStock(Globals.LoggedinUserID().Value, WarehouseSuppID, prodcode, 12);
            InventoryQty.Add(prodcode, dbQty);
        }

        if (reqQty > dbQty)
        {
            chkCheck.Checked = false;
            chkCheck.Visible = false;
            return;
        }

        if (chkCheck == null || txtSerialNo == null)
            return;

        if (isSelected == DBNull.Value || !(bool)isSelected)
            return;

        chkCheck.Checked = false;
        chkCheck.Visible = false;
        txtSerialNo.Text = serialNo == DBNull.Value ? string.Empty : (string)serialNo;
        txtSerialNo.ReadOnly = true;
        e.Row.ForeColor = System.Drawing.Color.Green;
    }

    protected void gvShipmentInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var datasource = Session["RepOfficeSearch_DataSource"] as DataSet;

        if (datasource != null)
        {
            gvShipmentInfo.PageIndex = e.NewPageIndex;
            gvShipmentInfo.DataSource = datasource;
            gvShipmentInfo.DataBind();
        }
    }

    #endregion

    #region Business Logic Handler

    private void GetDataFromWebservice()
    {
        //var wmsservice = new WMSWebService();

        if (!CurrentWareHouse.WarehouseID.HasValue)
            return;

        var fyear = string.IsNullOrEmpty(txtfYear.Text) ? 0 : Convert.ToInt32(txtfYear.Text);
        var tyear = string.IsNullOrEmpty(txttYear.Text) ? 0 : Convert.ToInt32(txttYear.Text);
        var fweek = string.IsNullOrEmpty(txtfWeek.Text) ? 0 : Convert.ToInt32(txtfWeek.Text);
        var tweek = string.IsNullOrEmpty(txttWeek.Text) ? 0 : Convert.ToInt32(txttWeek.Text);
        var shipno = string.IsNullOrEmpty(txtShipNo.Text) ? 0 : Convert.ToDecimal(txtShipNo.Text);

        //ISMService.wsGetShipmentInfoAsync(ConfigurationManager.AppSettings["ISMPass"].ToString(),
        //    GetDropDownListValue(ddlProdCode), GetDropDownListValue(ddlCountryCode), fyear, tyear, fweek, tweek,
        //    shipno, txtIRID.Text, SOStatus, CurrentWareHouse.WarehouseID.Value, string.Empty);

        WMSWebService.wsGetShipmentInfoAsync(ConfigurationManager.AppSettings["ISMPass"].ToString(),
            GetDropDownListValue(ddlProdCode), string.Empty, fyear, tyear, fweek, tweek,
            shipno, txtIRID.Text, SOStatus, CurrentWareHouse.WarehouseID.Value, string.Empty);
        //ISMService.wsGetShipmentInfoAsync(ConfigurationManager.AppSettings["ISMPass"].ToString(),
        //    GetDropDownListValue(ddlProdCode), string.Empty, fyear, tyear, fweek, tweek,
        //    shipno, txtIRID.Text, SOStatus, CurrentWareHouse.WarehouseID.Value, string.Empty);

        //ViewState["LastSearchBy"] = lastSearch;

        //bool call2Ws = true;

        //if (lastSearch.Equals("SearchByWMSSO"))
        //    call2Ws = false;

        //if (lastSearch.Equals("SearchByReship"))
        //    call2Ws = false;

        //if (call2Ws)
        //{
        //    DataSet ds = null;
        //    string ErrorMsg = "";

        //    #region Normal search

        //    int YearFrom = 0;
        //    if (txtfYear.Text != "")
        //        YearFrom = Convert.ToInt32(txtfYear.Text);

        //    int YearTo = 0;
        //    if (txttYear.Text != "")
        //        YearTo = Convert.ToInt32(txttYear.Text);
        //    int WeekFrom = 0;
        //    if (txtfWeek.Text != "")
        //        WeekFrom = Convert.ToInt32(txtfWeek.Text);
        //    int weekTo = 0;
        //    if (txtToWeek.Text != "")
        //        weekTo = Convert.ToInt32(txtToWeek.Text);

        //    decimal shipno = 0;
        //    if (txtShipNo.Text != "")
        //    {
        //        shipno = Convert.ToDecimal(txtShipNo.Text);
        //    }

        //    string productcode = "";
        //    if (GetProductCodeSelectedValue() != "")
        //    {
        //        var productsuppliment = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt32(GetProductCodeSelectedValue()));
        //        productcode = productsuppliment.ProductID;
        //    }
        //    string Status = "Normal Outstanding";

        //    //if (ddlPOType.SelectedValue == "1")
        //    //    Status = "Normal Outstanding";
        //    //else if (ddlPOType.SelectedValue == "2")
        //    //    Status = "Return Outstanding";
        //    //else
        //    //    Status = OrderStatus.Pending.ToString();


        //    #endregion

        //    #region Bulk Search

        //    DataSet inputds = new DataSet();
        //    DataTable dt = new DataTable();
        //    dt.Columns.Add("SearchValue");
        //    int SearchType = 1;
        //    StringBuilder Searchlist = new StringBuilder();

        //    if (isSearchByShip)
        //    {
        //        SearchType = 1;
        //        foreach (ListItem lt in lstSearchValues.Items)
        //        {
        //            DataRow dr = dt.NewRow();
        //            dr[0] = lt.Value;
        //            dt.Rows.Add(dr);
        //            Searchlist.Append(lt.Value + ",");
        //        }
        //    }
        //    else
        //    {
        //        SearchType = 2;
        //        foreach (ListItem lt in lstProducts.Items)
        //        {
        //            DataRow dr = dt.NewRow();
        //            dr[0] = lt.Text;
        //            dt.Rows.Add(dr);
        //            Searchlist.Append(lt.Value + ",");
        //        }
        //    }

        //    inputds.Tables.Add(dt);

        //    if (isBulkSearch)
        //    {
        //        if (dt.Rows.Count == 0)
        //        {
        //            if (SearchType == 1)
        //                lblMsg.Text = "Please add list of ShipNos to search list before you search.";
        //            else
        //                lblMsg.Text = "Please add list of Products  to search list  before you search.";

        //            return;
        //        }
        //    }

        //    #endregion

        //    OrderLine.ListOrderLine orderlineDS = new OrderLine.ListOrderLine();
        //    Session["RepOfficeSearch_dsROP_Pre"] = null;
        //    DataTable dtrop = CreateDataTable();
        //    // If User Click on search Button
        //    if (isClientSearch)
        //    {

        //        WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
        //        WMSWebService wmsservice = new WMSWebService();

        //        try
        //        {
        //            if (!isBulkSearch)
        //                ds = wmsservice.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), productcode, ddlValidCountryCountryCodeList.SelectedValue,
        //                    YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, Status, Convert.ToInt32(warehouse.WarehouseID), string.Empty);
        //            else
        //                ds = wmsservice.wsGetShipmentInfo_bulk(ConfigurationManager.AppSettings["ISMPass"].ToString(), SearchType, inputds, Status, Convert.ToInt32(warehouse.WarehouseID));
        //        }
        //        catch (Exception expt)
        //        {
        //            if (expt.Message.ToString().Contains("The operation has timed out"))
        //            {
        //                PopupMsg("Operation Timeout. Please input more valid parameters to filter the records.");
        //                return;
        //            }
        //            else
        //            {
        //                throw expt;
        //            }
        //        }

        //        Session["RepOfficeSearch_dsROP_Pre"] = ds;

        //        panelWSResult.Visible = false;

        //        if (Status == "Normal Outstanding")
        //        {
        //            try
        //            {
        //                // new code goes here                
        //                if (ds.Tables.Count > 0)
        //                {

        //                    if (ds.Tables[0].Columns.Count > 1)
        //                    {
        //                        bool isSuccess = true;
        //                        /////using (TransactionScope scope = new TransactionScope())
        //                        /////{
        //                        TransManager.BeginTransaction();
        //                        int orderIndex = 1;
        //                        ds.Tables[0].DefaultView.Sort = "OrderNum";
        //                        DataView dv = ds.Tables[0].DefaultView;
        //                        foreach (DataRowView dr in dv) // foreach (DataRow dr in ds.Tables[0].Rows)
        //                        {
        //                            ProductSuppliment productMain = null;
        //                            ProductSuppliment productSub = null;

        //                            ////if (dr["ComboProdCode"] != DBNull.Value)
        //                            ////{
        //                            ////    if (!String.IsNullOrEmpty(dr["ComboProdCode"].ToString()))
        //                            ////    {
        //                            ////        productMain = ProductSuppliment.GetProductSupplimentByCode(dr["ComboProdCode"].ToString());
        //                            ////    }
        //                            ////}

        //                            productSub = ProductSuppliment.GetProductSupplimentByCode(dr["ProdCode"].ToString());

        //                            if (productSub != null)
        //                            {
        //                                if (!productSub.StorageUOM.HasValue)
        //                                {
        //                                    ErrorMsg = "Please set UOM for the Product : " + productSub.ProductName + "(" + productSub.ProductID + ").<br>** You can not receive SOs until you setup UOM for the products, which involved in SO.<br>You can view the result received from the ISM service at the bottom of this page.<br><br> Below SOs are displayed from Warehouse Management System.";
        //                                    isSuccess = false;
        //                                    //gvwISMResult.DataSource = ds;
        //                                    //gvwISMResult.DataBind();
        //                                    //panelWSResult.Visible = true;
        //                                    break;
        //                                }
        //                                else
        //                                {
        //                                    int Qty = 1;

        //                                    if (dr["Quantity"] != DBNull.Value)
        //                                        Qty = Convert.ToInt32(dr["Quantity"]);

        //                                    string countryCode = null;
        //                                    if (dr["Country"] != DBNull.Value)
        //                                        if (dr["Country"] != null)
        //                                            countryCode = QI.BLL.Inventory.ValidCountry.GetCountryCode(dr["Country"].ToString());
        //                                    string IRID = null;
        //                                    if (dr["IRID"] != DBNull.Value)
        //                                        IRID = dr["IRID"].ToString();

        //                                    StringBuilder address = new StringBuilder();
        //                                    if (dr["IRName"] != DBNull.Value)
        //                                        address.Append(dr["IRName"].ToString());

        //                                    if (dr["IRID"] != DBNull.Value)
        //                                        address.Append("(" + dr["IRID"].ToString() + ")");

        //                                    if (dr["Addr1"] != DBNull.Value)
        //                                        address.Append("<br> Address1: " + dr["Addr1"].ToString());

        //                                    if (dr["Addr2"] != DBNull.Value)
        //                                        address.Append("<br> Address2: " + dr["Addr2"].ToString());

        //                                    if (dr["City"] != DBNull.Value)
        //                                        address.Append("<br> City: " + dr["City"].ToString());

        //                                    if (dr["ZipCode"] != DBNull.Value)
        //                                        address.Append("<br> ZipCode: " + dr["ZipCode"].ToString());

        //                                    if (dr["State"] != DBNull.Value)
        //                                        address.Append("<br> State: " + dr["State"].ToString());

        //                                    if (dr["Country"] != DBNull.Value)
        //                                        address.Append("<br> Country: " + dr["Country"].ToString());

        //                                    if (dr["ContactNo_Home"] != DBNull.Value)
        //                                        address.Append("<br> ContactNo_Home: " + dr["ContactNo_Home"].ToString());

        //                                    if (dr["ContactNo_Mobile"] != DBNull.Value)
        //                                        address.Append("<br> ContactNo_Mobile: " + dr["ContactNo_Mobile"].ToString());

        //                                    if (dr["ContactNo_Office"] != DBNull.Value)
        //                                        address.Append("<br> ContactNo_Office: " + dr["ContactNo_Office"].ToString());

        //                                    // bool ret = false;
        //                                    bool ret = true;
        //                                    if (productMain != null)
        //                                    {
        //                                        //   ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
        //                                        OrderLine orderline = new OrderLine(orderIndex, 1, productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dr["Year"]).ToString(), Convert.ToInt16(dr["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dr["OrderNum"].ToString(), Convert.ToDecimal(dr["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null);
        //                                        orderline.ProductSupplimentByProductSupplimentID = productMain;
        //                                        orderline.ProductSupplimentBySubProductSupplimentID = productSub;
        //                                        orderlineDS.Add(orderline);
        //                                        orderIndex = +1;
        //                                    }
        //                                    else
        //                                    {
        //                                        // ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
        //                                        OrderLine orderline = new OrderLine(orderIndex, 1, null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dr["Year"]).ToString(), Convert.ToInt16(dr["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dr["OrderNum"].ToString(), Convert.ToDecimal(dr["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null);
        //                                        orderline.ProductSupplimentBySubProductSupplimentID = productSub;
        //                                        orderlineDS.Add(orderline);
        //                                        orderIndex = +1;
        //                                    }
        //                                    DataRow drROP = dtrop.NewRow();
        //                                    drROP["IRID"] = dr["IRID"].ToString();
        //                                    drROP["IRName"] = dr["IRName"].ToString();
        //                                    drROP["tcext"] = dr["tcext"].ToString();
        //                                    drROP["Earntype"] = dr["Earntype"].ToString();
        //                                    drROP["Canno"] = dr["Canno"].ToString();
        //                                    drROP["OrderNum"] = dr["OrderNum"].ToString();
        //                                    drROP["itemno"] = Convert.ToInt32(dr["itemno"]);
        //                                    drROP["Country"] = dr["Country"].ToString();
        //                                    drROP["Year"] = Convert.ToInt32(dr["Year"]);
        //                                    drROP["Week"] = Convert.ToInt32(dr["Week"]);
        //                                    drROP["ProdCode"] = dr["ProdCode"].ToString();
        //                                    drROP["ProdName"] = dr["ProdName"].ToString();
        //                                    drROP["Shipno"] = Convert.ToDecimal(dr["Shipno"]);
        //                                    dtrop.Rows.Add(drROP);

        //                                    if (!ret)
        //                                        if (isSuccess)
        //                                            isSuccess = false;
        //                                }
        //                            }
        //                            else
        //                            {
        //                                ErrorMsg = "Product Code: " + dr["ProdCode"].ToString() + " does not exist in WMS System. Please check!";
        //                                isSuccess = false;
        //                                //gvwISMResult.DataSource = ds;
        //                                //gvwISMResult.DataBind();
        //                                //panelWSResult.Visible = true;
        //                                break;
        //                            }
        //                        }
        //                        /////if (isSuccess)
        //                        /////    scope.Complete();
        //                        /////}

        //                        if (isSuccess)
        //                            TransManager.CommitTransaction();
        //                        else
        //                            TransManager.RoleBackTransaction();
        //                    }
        //                    else
        //                    {
        //                        ErrorMsg = "Webservice :" + ds.Tables[0].Rows[0][0].ToString();
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                if (ErrorMsg == "")
        //                    ErrorMsg = ex.Message;
        //                TransManager.RoleBackTransaction();
        //            }
        //        }
        //        else
        //        {
        //            gvwOrderLine.DataBind();
        //            //gvwISMResult.DataSource = ds;
        //            //gvwISMResult.DataBind();
        //            //panelWSResult.Visible = true;
        //        }
        //    }

        //    DataSet dsrop = new DataSet();
        //    dsrop.Tables.Add(dtrop);
        //    Session["RepOfficeSearch_dsROP_Pre"] = dsrop;

        //    // Get Data from WMS
        //    SubOrderType subOrderType = SubOrderType.SO;
        //    if (ddlPOType.SelectedValue == "1")
        //        subOrderType = SubOrderType.SO;
        //    else if (ddlPOType.SelectedValue == "2")
        //        subOrderType = SubOrderType.ReShipment;

        //    OrderLine.ListOrderLine localOrders = new OrderLine.ListOrderLine();
        //    if (isBulkSearch)
        //    {
        //        //gvwOrderLine.DataSource = OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Pending, this.CurrentWarehouseID);
        //        // gvwOrderLine.DataBind();
        //        localOrders = OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID);

        //    }
        //    else
        //    {
        //        Int64? ProductID = null;
        //        if (GetProductCodeSelectedValue() != "")
        //        {
        //            var productsuppliment = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt32(GetProductCodeSelectedValue()));
        //            ProductID = Convert.ToInt64(productsuppliment.ProductID);
        //            //ProductID = Convert.ToInt64(ddlProdCode.SelectedValue);
        //        }

        //        //gvwOrderLine.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID);
        //        // gvwOrderLine.DataBind();
        //        localOrders = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID);

        //    }


        //    foreach (OrderLine orderline in localOrders)
        //    {
        //        for (int k = 0; k < orderlineDS.Count; k++)
        //        {
        //            if (orderline.ShipNo == orderlineDS[k].ShipNo)
        //            {
        //                orderlineDS.RemoveAt(k);
        //                k = orderlineDS.Count;

        //            }

        //        }
        //        if (isClientSearch)
        //        {
        //            for (int k = 0; k < ((DataSet)Session["RepOfficeSearch_dsROP_Pre"]).Tables[0].Rows.Count; k++)
        //            {
        //                if (orderline.ShipNo.ToString() == ((DataSet)Session["RepOfficeSearch_dsROP_Pre"]).Tables[0].Rows[k]["ShipNo"].ToString())
        //                {
        //                    DataSet dsROP_Pre = (DataSet)Session["RepOfficeSearch_dsROP_Pre"];
        //                    dsROP_Pre.Tables[0].Rows.RemoveAt(k);
        //                    Session["RepOfficeSearch_dsROP_Pre"] = dsROP_Pre;
        //                    k = ((DataSet)Session["RepOfficeSearch_dsROP_Pre"]).Tables[0].Rows.Count;
        //                }
        //            }
        //        }
        //    }

        //    OrderLine.ListOrderLine orderlineDS1 = null;
        //    if (Session["WSSoList"] != null)
        //        orderlineDS1 = (OrderLine.ListOrderLine)Session["WSSoList"];
        //    else
        //        orderlineDS1 = new OrderLine.ListOrderLine();

        //    foreach (OrderLine orderline in orderlineDS1)
        //    {
        //        for (int k = 0; k < orderlineDS.Count; k++)
        //        {
        //            if (orderline.ShipNo == orderlineDS[k].ShipNo)
        //            {
        //                orderlineDS.RemoveAt(k);
        //                k = orderlineDS.Count;
        //            }
        //        }
        //        if (isClientSearch)
        //        {
        //            for (int k = 0; k < ((DataSet)Session["RepOfficeSearch_dsROP_Pre"]).Tables[0].Rows.Count; k++)
        //            {
        //                if (orderline.ShipNo.ToString() == ((DataSet)Session["RepOfficeSearch_dsROP_Pre"]).Tables[0].Rows[k]["ShipNo"].ToString())
        //                {
        //                    DataSet dsROP_Pre = (DataSet)Session["RepOfficeSearch_dsROP_Pre"];
        //                    dsROP_Pre.Tables[0].Rows.RemoveAt(k);
        //                    Session["RepOfficeSearch_dsROP_Pre"] = dsROP_Pre;
        //                    k = ((DataSet)Session["RepOfficeSearch_dsROP_Pre"]).Tables[0].Rows.Count;
        //                }
        //            }
        //        }
        //    }


        //    Session["WSSoList1"] = orderlineDS;
        //    gvwOrderLine1.DataSource = orderlineDS;
        //    gvwOrderLine1.DataBind();
        //    btnAddToList.Visible = gvwOrderLine1.Rows.Count != 0;

        //    panelButton.Visible = gvwOrderLine.Rows.Count != 0;

        //    lblMsg.Text = ErrorMsg;
        //}
        //else
        //{
        //    Int64? productid = null;
        //    if (lastSearch != "SearchByReship")
        //        gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID);
        //    else
        //        gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID);

        //    gvwOrderLine.DataBind();
        //    panelButton.Visible = gvwOrderLine.Rows.Count != 0;

        //}

        //if (gvwOrderLine.Rows.Count > 0 && gvwOrderLine.Columns.Count > 1 && lastSearch.Equals("SearchByWMSSO"))
        //    gvwOrderLine.Columns[1].Visible = true;
        //else
        //    gvwOrderLine.Columns[1].Visible = false;

    }

    private void SearchByVariable()
    {
        //var wmsservice = new WMSWebService();
        var fyear = string.IsNullOrEmpty(txtfYear.Text) ? 0 : Convert.ToInt32(txtfYear.Text);
        var tyear = string.IsNullOrEmpty(txttYear.Text) ? 0 : Convert.ToInt32(txttYear.Text);
        var fweek = string.IsNullOrEmpty(txtfWeek.Text) ? 0 : Convert.ToInt32(txtfWeek.Text);
        var tweek = string.IsNullOrEmpty(txttWeek.Text) ? 0 : Convert.ToInt32(txttWeek.Text);
        var shipno = string.IsNullOrEmpty(txtShipNo.Text) ? 0 : Convert.ToDecimal(txtShipNo.Text);

        //var result = WMSQNDBServiceProxy.wsGetShipmentInfo(Globals.LoggedinUserID().Value,
        //    GetDropDownListValue(ddlProdCode), GetDropDownListValue(ddlCountryCode), fyear, tyear, fweek, tweek,
        //    shipno, txtIRID.Text, SOStatus, CurrentWareHouse.WarehouseID.Value, string.Empty, 1);

        var result = WMSQNDBServiceProxy.wsGetShipmentInfo(Globals.LoggedinUserID().Value,
            GetDropDownListValue(ddlProdCode), string.Empty, fyear, tyear, fweek, tweek,
            shipno, txtIRID.Text, SOStatus, CurrentWareHouse.WarehouseID.Value, string.Empty, 1);

        if (result.Tables.Count > 0)
        {
            result.Tables[0].Columns.Add("IsSelected", typeof(bool));
            result.Tables[0].Columns.Add("SerialNo", typeof(string));
            Session.Add("RepOfficeSearch_DataSource", result);
            gvShipmentInfo.DataSource = result;
            gvShipmentInfo.DataBind();

            btnAdd.Visible = (gvShipmentInfo.Rows.Count > 0);
        }
    }

    private void SearchByShipNo()
    {
        var ds = new DataSet();
        var dt = new DataTable();
        dt.Columns.Add("SearchValue", typeof(string));
        foreach (ListItem item in lstShipNo.Items)
        {
            dt.Rows.Add(new object[] { item.Value });
        }
        ds.Tables.Add(dt);

        var result = WMSQNDBServiceProxy.wsGetShipmentInfo_bulk(Globals.LoggedinUserID().Value,
            1, ds, "Normal Outstanding", CurrentWareHouse.WarehouseID, 1);
        if (result.Tables.Count > 0)
        {
            result.Tables[0].Columns.Add("IsSelected", typeof(bool));
            result.Tables[0].Columns.Add("SerialNo", typeof(string));
            Session.Add("RepOfficeSearch_DataSource", result);
            gvShipmentInfo.DataSource = result;
            gvShipmentInfo.DataBind();

            btnAdd.Visible = (gvShipmentInfo.Rows.Count > 0);
        }
    }

    private void SearchByProd()
    {
        //var ds = new DataSet();
        //var dt = new DataTable();
        //dt.Columns.Add("SearchValue", typeof(string));
        //foreach (ListItem item in lstProducts.Items)
        //{
        //    dt.Rows.Add(new object[] { item.Value });
        //}
        //ds.Tables.Add(dt);

        //var result = WMSQNDBServiceProxy.wsGetShipmentInfo_bulk(Globals.LoggedinUserID().Value, 2, ds, "Normal Outstanding",
        //    CurrentWareHouse.WarehouseID, 1);
        //if (result.Tables.Count > 0)
        //{
        //    result.Tables[0].Columns.Add("IsSelected", typeof(bool));
        //    result.Tables[0].Columns.Add("SerialNo", typeof(string));
        //    Session.Add("RepOfficeSearch_DataSource", result);
        //    gvShipmentInfo.DataSource = result;
        //    gvShipmentInfo.DataBind();

        //    btnAdd.Visible = (gvShipmentInfo.Rows.Count > 0);
        //}
    }

    private void InitialProdDropDown(QI.BLL.Inventory.ProductInfo[] items)
    {
        ddlProdName.DataSource = items;
        //ddlBProdName.DataSource = items;
        ddlProdName.DataBind();
        //ddlBProdName.DataBind();

        ddlProdCode.DataSource = items.OrderBy(t => t.ProdCode);
        //ddlBProdCode.DataSource = items.OrderBy(t => t.ProdCode);
        ddlProdCode.DataBind();
        //ddlBProdCode.DataBind();


        ddlProdName.Items.Insert(0, new ListItem("--Search By Product Name--", ""));
        ddlProdCode.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
        //ddlBProdName.Items.Insert(0, new ListItem("--Search By Product Name--", ""));
        //ddlBProdCode.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
    }

    private void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
    {
        if (e.Result.Count() > 0)
        {
            InitialProdDropDown(e.Result);
            Page.Cache.Insert("ProductInfoList", e.Result);
        }
    }

    private void _qndbproxy_wsProcessRepOfficeCompleted(object sender, QI.BLL.Inventory.wsProcessRepOfficeCompletedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.Result))
        {
            var dsAddShipmentInfo = Session["RepOfficeSearch_AdditionalDataSource"] as DataSet;

            string script = String.Format(@"parent.GetParentModelPopup1('Outgoing Slip','<iframe src=\'RepOffice/OutgoingSlip.aspx?vikatakavi=" +
                e.UserState + @"\' width=\'100%\' height=\'500px\' title=\'Outgoing Slip\' ></iframe>');");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_outgoinglist", script, true);

            pFooter.Visible = false;
            dsAddShipmentInfo.Tables[0].Clear();
            gvAddShipment.DataSource = dsAddShipmentInfo;
            gvAddShipment.DataBind();
            GetDataFromWebservice();
            return;
        }

        PopupMsg(e.Result);
    }

    #endregion

    #region Form Setting

    private void SetPage()
    {
        //var validCountries = Session["ValidCountries"] as QI.BLL.Inventory.ValidCountry.ListValidCountry;
        //if (validCountries == null)
        //{
        //    validCountries = QI.BLL.Inventory.ValidCountry.GetValidCountries();
        //    Session.Add("ValidCountries", validCountries);
        //}

        //ddlCountryCode.DataSource = validCountries;
        //ddlCountryCode.DataBind();

        //Get product dropdown list
        if (Page.Cache["ProductInfoList"] == null)
            WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value, "ProductInfoList");
        else
            InitialProdDropDown((QI.BLL.Inventory.ProductInfo[])Page.Cache["ProductInfoList"]);

        if (Page.IsPostBack)
            return;

        btnAdd.Visible = false;
        pFooter.Visible = false;

        if (Session["RepOfficeSearch_DataSource"] != null)
            Session.Remove("RepOfficeSearch_DataSource");

        if (Session["RepOfficeSearch_AdditionalDataSource"] != null)
            Session.Remove("RepOfficeSearch_AdditionalDataSource");
    }

    private void SetFormDescription()
    {
        btnAdd.Text = "Add To List";
        //btnAddSearchByProd.Text = "Add";
        btnAddSearchByShip.Text = "Add";
        btnDownload.Text = "Download the search template";
        //btnPSearch.Text = "Search";
        //btnRemoveSearchByProd.Text = "Remove";
        btnRemoveSearchByShip.Text = "Remove";
        btnSSearch.Text = "Search";
        btnUpload.Text = "Upload";
        btnVSearch.Text = "Search";
    }

    #endregion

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
                _qndbproxy.wsProcessRepOfficeCompleted += new QI.BLL.Inventory.wsProcessRepOfficeCompletedEventHandler(_qndbproxy_wsProcessRepOfficeCompleted);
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
}
