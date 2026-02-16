//----------------------------------------------------------------------------------
// <Introduction>
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     16-May-2011   James Zhan          Update function btnUnpack_Click
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Linq;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Excel;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using QI.UI.Admin;
using System.Web.Script.Services;
using QI.BLL.WMS;

public partial class Outgoing_UnPackShipmentN : AdminBasePageN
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
                _currentWareHouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(WarehouseSuppID);
            }

            return _currentWareHouse;
        }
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


    #region Page Events

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetPage();
        }

        this.aceProduct.ServiceMethod = "wsGetProdList";
        this.aceSProduct.ServiceMethod = "wsGetProdList";
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        SetFormDescription();
    }

    //protected void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
    //{
    //    if (e.Result.Count() > 0)
    //    {
    //        //InitialProdDropDown(e.Result);
    //        Page.Cache.Insert("ProductInfoList", e.Result);
    //    }
    //}

    #endregion

    #region Button Events
    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     16-May-2011   James               Set the grid view to null if update successfully
    protected void btnUnpack_Click(object sender, EventArgs e)
    {
        try
        {
            var unpackShipments = new List<QI.BLL.Inventory.UnPackShipment>();
            List<decimal> shipNoList = new List<decimal>();

            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            {
                var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
                var lblShipNo = gvrow.FindControl("lblShipNo") as Label;

                if (chkCheck != null && chkCheck.Enabled && chkCheck.Checked)
                {
                    var unpackShipment = new QI.BLL.Inventory.UnPackShipment();
                    unpackShipment.LMID = Globals.GetUniqueKey();
                    unpackShipment.OrderlineID = (long)gvwOrderLine.DataKeys[gvrow.RowIndex].Value;
                    unpackShipment.Remark = string.Empty;
                    unpackShipment.ShipNo = Convert.ToDecimal(lblShipNo.Text);
                    unpackShipments.Add(unpackShipment);

                    shipNoList.Add(Convert.ToDecimal(lblShipNo.Text));
                }
            }

            if (unpackShipments.Count == 0)
            {
                PopupMsg("Please select items to be packed.");
                return;
            }


            //add log
            QI.BLL.WMS.WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "Remark", "",
                Globals.LoggedinUserID(), string.Format("{0} is start to unpack number of {1} shipment", Globals.LoggedinUserID().Value, unpackShipments.Count));

            var isUnpackSuccess = WMSQNDBServiceProxy.wsProcessUnpackShipment(Globals.LoggedinUserID().Value, unpackShipments.ToArray());
            if (isUnpackSuccess)
            {
                //add log
                QI.BLL.WMS.WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "Remark", "",
                    Globals.LoggedinUserID(), string.Format("{0} is completed to unpack number of {1} shipment", Globals.LoggedinUserID().Value, unpackShipments.Count));

                PopupMsg("Shipment(s) unpacked successfully.");
                //James 16-May-201 clear the list if successful
                gvwOrderLine.DataSource = null;
                gvwOrderLine.DataBind();
                //GetDataFromWebservice();//James 16-May-2011 deleted
            }
            else
            {
                //add log
                QI.BLL.WMS.WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "Remarks", string.Format("{0} is fail to unpack number of {1} shipment", Globals.LoggedinUserID().Value,
                    unpackShipments.Count), Globals.LoggedinUserID().Value, "");

                PopupMsg("Shipment(s) cannot be updated. Please try again later.");
            }

            //TO DEACTIVATE GLL TEMPLATE
            if (this.CheckWarehouseGLL())
            {
                var somsService = new QI.BLL.SOMS.SOMSWebService();
                somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                somsService.SetPolicy("ClientPolicy");
                somsService.Timeout = 5 * 60 * 1000;

                DataSet OISTemplateList = new DataSet();
                DataSet CourierTemplateList = new DataSet();

                foreach (decimal shipNo in shipNoList)
                {
                    var OISTemplate = somsService.GenerateGLLTemplate(1, "", "", "", shipNo, Convert.ToInt32(this.CurrentWareHouse.WarehouseSupplID));
                    OISTemplateList.Merge(OISTemplate);

                    var CourierTemplate = somsService.GenerateGLLTemplate(2, "", "", "", shipNo, Convert.ToInt32(this.CurrentWareHouse.WarehouseSupplID));
                    CourierTemplateList.Merge(CourierTemplate);
                }

                foreach (DataRow item in OISTemplateList.Tables[0].Rows)
                {
                    var a = somsService.UpdateGLLTemplate(Convert.ToInt32(item["ID"].ToString()), 1, "", Convert.ToDecimal(item["ShipNo"].ToString()));
                }

                foreach (DataRow item in CourierTemplateList.Tables[0].Rows)
                {
                    var a = somsService.UpdateGLLTemplate(Convert.ToInt32(item["ID"].ToString()), 2, "", Convert.ToDecimal(item["ShipNo"].ToString()));
                }
                
            }
            
        }
        catch (Exception ex)//James 16-May-2011 Log down any exception
        {
            QI.BLL.WMS.WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "btnUnpack_Click", Globals.LoggedinUserID().Value, ex.Message + ex.StackTrace);
            PopupMsg("Shipment(s) cannot be updated, there is an exception in unpack function");
        }
        //GetDataFromWebservice(); //James 16-May-2011 deleted
    }

    protected void btnShowAll_Click(object sender, EventArgs e)
    {
        var dsResult = WMSQNDBServiceProxy.wsGetUnpackShipment(Globals.LoggedinUserID().Value, WarehouseSuppID, string.Empty,
            string.Empty, null, null, null, null, null, null, null, string.Empty, string.Empty);

        if (dsResult.Tables.Count == 0)
        {
            var dsEmpty = new DataSet();
            var dtEmpty = new DataTable();

            dsEmpty.Tables.Add(dtEmpty);
            gvwOrderLine.DataSource = dsEmpty;
            gvwOrderLine.DataBind();
        }
        else
        {
            Session["Unpack_Shipment_List"] = dsResult;
            gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["UnpackShipmentSize"].ToString());//James 16-May-2011 Set the page size
            gvwOrderLine.DataSource = dsResult;
            gvwOrderLine.DataBind();
        }
    }

    protected void btnVSearch_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtProduct.Text) && string.IsNullOrEmpty(txtYearFrom.Text) && string.IsNullOrEmpty(txtWeekFrom.Text) && string.IsNullOrEmpty(txtYearTo.Text) &&
            string.IsNullOrEmpty(txtWeekTo.Text) && string.IsNullOrEmpty(txtShipNo.Text) && string.IsNullOrEmpty(txtBatchNo.Text) && string.IsNullOrEmpty(txtOrderDate.Text) &&
            string.IsNullOrEmpty(ddlCourier2.SelectedValue) && string.IsNullOrEmpty(ddlValidCountryCountryCodeList.SelectedValue) && string.IsNullOrEmpty(txtIRID.Text)) 
        {
            PopupMsg("Please input valid parameters.");
            return;
        }

        GetDataFromWebservice();
    }

    protected void btnSSearch_Click(object sender, EventArgs e)
    {
        var ds = new DataSet();
        var dt = new DataTable();
        dt.Columns.Add("SearchValue", typeof(string));

        foreach (var item in lstSearchValues.Items)
        {
            dt.Rows.Add(new object[] { item.ToString() });
        }

        ds.Tables.Add(dt);

        var dsResult = WMSQNDBServiceProxy.wsGetUnpackShipmentBulk(Globals.LoggedinUserID().Value, WarehouseSuppID, ds, 1);

        if (dsResult.Tables.Count == 0)
        {
            var dsEmpty = new DataSet();
            var dtEmpty = new DataTable();

            dsEmpty.Tables.Add(dtEmpty);
            gvwOrderLine.DataSource = dsEmpty;
            gvwOrderLine.DataBind();
        }
        else
        {
            Session["Unpack_Shipment_List"] = dsResult;
            gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["UnpackShipmentSize"].ToString());//James 05-Sep-2011 Set the page size
            gvwOrderLine.DataSource = dsResult;
            gvwOrderLine.DataBind();
        }
    }

    protected void btnPSearch_Click(object sender, EventArgs e)
    {
        var ds = new DataSet();
        var dt = new DataTable();
        dt.Columns.Add("SearchValue", typeof(string));

        foreach (ListItem item in lstProducts.Items)
        {
            dt.Rows.Add(new object[] { item.Value});
        }

        ds.Tables.Add(dt);

        var dsResult = WMSQNDBServiceProxy.wsGetUnpackShipmentBulk(Globals.LoggedinUserID().Value, WarehouseSuppID, ds, 2);

        if (dsResult.Tables.Count == 0)
        {
            var dsEmpty = new DataSet();
            var dtEmpty = new DataTable();

            dsEmpty.Tables.Add(dtEmpty);
            gvwOrderLine.DataSource = dsEmpty;
            gvwOrderLine.DataBind();
        }
        else
        {
            Session["Unpack_Shipment_List"] = dsResult;
            gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["UnpackShipmentSize"].ToString());//James 05-Sep-2011 Set the page size
            gvwOrderLine.DataSource = dsResult;
            gvwOrderLine.DataBind();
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
                btnSSearch.Visible = true;
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(txtSProduct.Text.Trim()))
            {

                var productCode = Validation.GetProductCode(txtSProduct.Text.Trim());

                if (Globals.IsNumeric(productCode))
                {
                    var product = ProductSuppliment.GetProductSupplimentByCode(productCode);
                    if (lstProducts.Items.FindByText(product.DefaultLookUpText) == null)
                        lstProducts.Items.Add(new ListItem(string.Format("{0} - {1}",productCode,product.DefaultLookUpText), product.ProductSupplimentID.ToString()));
                }
                else
                {
                    PopupMsg(productCode);
                    return;
                }
            }
            else 
            {
                PopupMsg("Please input valid Product.");
            }
            //if (!string.IsNullOrEmpty(Request[ddlProdCode1.UniqueID]))
            //{
            //    var product = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(Request[ddlProdCode1.UniqueID]));
            //    if (lstProducts.Items.FindByText(product.DefaultLookUpText) == null)
            //        lstProducts.Items.Add(new ListItem(product.DefaultLookUpText, product.ProductSupplimentID.ToString()));
            //}

            if (lstProducts.Items.Count > 0)
            {
                lstProducts.Visible = true;
                btnRemoveSearchByProd.Visible = true;
                btnPSearch.Visible = true;
            }
        }
    }

    protected void btnUpdateShipNo_Click(object sender, EventArgs e)
    {
        string ErrMsg = "";
        try
        {
            if (!fuShipNoUpload.HasFile) 
            {
                PopupMsg("Please select file to upload.");
                return;
            }
            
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
                btnSSearch.Visible = true;
            }
        }
        catch (Exception ex)
        {
            ErrMsg = ex.Message;
            this.PopupMsg(ErrMsg);
        }
    }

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
            btnSSearch.Visible = false;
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
            btnPSearch.Visible = false;
        }
    }

    protected void btnCheckAWB_Click(object sender, EventArgs e)
    {
        string ErrMsg = "";
        int k = 0;
        try
        {
            if (!fuExcel.HasFile) 
            {
                PopupMsg("Please select file to upload.");
                return;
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
                                foreach (GridViewRow row in gvwOrderLine.Rows)
                                {
                                    var lblShipNo = row.FindControl("lblShipNo") as Label;
                                    var lblAWBNo = row.FindControl("lblAWBNo") as Label;

                                    if (lblShipNo.Text != dr[0].ToString() && lblAWBNo.Text != dr[1].ToString())
                                    {
                                        var chkCheck = row.FindControl("chkCheck") as CheckBox;
                                        chkCheck.Checked = true;
                                        k += 1;
                                    }
                                    //if (((Label)row.FindControl("lblShipNo")).Text != dr[0].ToString() && ((Label)row.FindControl("lblAWB")).Text != dr[1].ToString())
                                    //{
                                    //    ((CheckBox)row.FindControl("chkCheck")).Checked = true;
                                    //    k += 1;
                                    //}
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
    protected void btnScanner_Click(object sender, EventArgs e)
    {
        if (txtAirwayBill.Text != "")
        {
            bool isMatched = false;
            //bool isProdMatched = true;

            foreach (GridViewRow row in gvwOrderLine.Rows)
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
                }
            }

            if (!isMatched)
                lblMsg.Text = " Not Matched";
        }

        txtAirwayBill.Text = "";
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh_scannerWatcher", "StartWatcher();", true);
    }

    #endregion

    #region Grid Events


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

    protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }

    #endregion

    #region Business Logic Handler
    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     16-May-2011   James               Add Try catch block for searching
    private void GetDataFromWebservice()
    {
        try
        {
            long? prodsuppid = null;            
            var productCode = Validation.GetProductCode(txtProduct.Text.Trim());
            if (Globals.IsNumeric(productCode))
            {
                prodsuppid = ProductSuppliment.GetProductSupplimentByCode(productCode).ProductSupplimentID;
            }
            else if(!string.IsNullOrEmpty(productCode))
            {
                PopupMsg(productCode);
                return;
            }
            
            var fyear = string.IsNullOrEmpty(txtYearFrom.Text.Trim()) ? (int?)null : Convert.ToInt32(txtYearFrom.Text.Trim());
            var fweek = string.IsNullOrEmpty(txtYearFrom.Text.Trim()) ? (int?)null : Convert.ToInt32(txtWeekFrom.Text.Trim());
            var tyear = string.IsNullOrEmpty(txtYearFrom.Text.Trim()) ? (int?)null : Convert.ToInt32(txtYearTo.Text.Trim());
            var tweek = string.IsNullOrEmpty(txtYearFrom.Text.Trim()) ? (int?)null : Convert.ToInt32(txtWeekTo.Text.Trim());
            var orderdate = string.IsNullOrEmpty(txtOrderDate.Text.Trim()) ? (DateTime?)null : Convert.ToDateTime(txtOrderDate.Text.Trim());
            var shipno = string.IsNullOrEmpty(txtShipNo.Text.Trim()) ? (decimal?)null : Convert.ToInt32(txtShipNo.Text.Trim());
            //var prodsuppid = string.IsNullOrEmpty(GetDropDownListValue(ddlProdCode)) ? (long?)null : Convert.ToInt64(GetDropDownListValue(ddlProdCode));

            var dsResult = WMSQNDBServiceProxy.wsGetUnpackShipment(Globals.LoggedinUserID().Value, WarehouseSuppID, txtIRID.Text.Trim(),
                GetDropDownListValue(ddlValidCountryCountryCodeList), fyear, fweek, tyear, tweek, orderdate, shipno, prodsuppid,
                txtBatchNo.Text.Trim(), txtLotNo.Text.Trim());

            if (dsResult.Tables.Count == 0)
            {
                var dsEmpty = new DataSet();
                var dtEmpty = new DataTable();

                dsEmpty.Tables.Add(dtEmpty);
            }
            else
            {
                Session["Unpack_Shipment_List"] = dsResult;
                gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["UnpackShipmentSize"].ToString());//James 16-May-2011 Set the page size
                //gvwOrderLine.DataSource = dsResult;
                //gvwOrderLine.DataBind();
                if (ddlCourier2.SelectedValue == string.Empty)
                {
                    gvwOrderLine.DataSource = dsResult;
                    gvwOrderLine.DataBind();
                }
                else
                {
                    if (dsResult.Tables.Count > 0)
                    {
                        var dsResult2 = dsResult.Tables[0].AsEnumerable().Where(t => t.Field<string>("Courier") == ddlCourier2.SelectedValue).AsDataView();
                        gvwOrderLine.DataSource = dsResult2;
                        gvwOrderLine.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            PopupMsg(ex.Message);
        }
    }

    //private void InitialProdDropDown(QI.BLL.Inventory.ProductInfo[] items)
    //{
    //    ddlProdName.DataSource = items;
    //    ddlProdName.DataTextField = "ProdName";
    //    ddlProdName.DataValueField = "ProdSuppID";
    //    ddlProdName.DataBind();
    //    ddlProdName.Items.Insert(0, new ListItem("--Search By Product Name--", ""));

    //    ddlProdName1.DataSource = items;
    //    ddlProdName1.DataTextField = "ProdName";
    //    ddlProdName1.DataValueField = "ProdSuppID";
    //    ddlProdName1.DataBind();
    //    ddlProdName1.Items.Insert(0, new ListItem("--Search By Product Name--", ""));

    //    ddlProdCode.DataSource = items.OrderBy(t => t.ProdCode);
    //    ddlProdCode.DataTextField = "ProdCode";
    //    ddlProdCode.DataValueField = "ProdSuppID";
    //    ddlProdCode.DataBind();
    //    ddlProdCode.Items.Insert(0, new ListItem("--Search By Product Code--", ""));

    //    ddlProdCode1.DataSource = items.OrderBy(t => t.ProdCode);
    //    ddlProdCode1.DataTextField = "ProdCode";
    //    ddlProdCode1.DataValueField = "ProdSuppID";
    //    ddlProdCode1.DataBind();
    //    ddlProdCode1.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
    //}

    public string ViewShip(string OrderheaderID)
    {
        return String.Format(@"return ViewShip('{0}');", OrderheaderID.ToString());
    }

    public bool IsInRole(Modules module, AccessLevel acces)
    {
        bool ret = false;
        string warehouse = "-1";
        //if (Session["WarehouseID"] != null)
        //    warehouse = Session["WarehouseID"].ToString();
        //if (ViewState["isEditMode"] == null)
        //    isEditMode = false;
        //else
        //    isEditMode = (Boolean)ViewState["isEditMode"];        
        //if (isEditMode)
        //{
        //    stopcount += 1;
        //}
        //else
        //    ret = Page.User.IsInRole(warehouse + Convert.ToInt32(module).ToString() + Convert.ToInt32(acces).ToString());

        //if (stopcount == 2)
        //    ViewState["isEditMode"] = false;

        return ret;
    }

    #endregion

    #region Form Setting

    private void SetPage()
    {
        var validCountries = Session["ValidCountries"] as QI.BLL.Inventory.ValidCountry.ListValidCountry;
        if (validCountries == null)
        {
            validCountries = QI.BLL.Inventory.ValidCountry.GetValidCountries();
            Session.Add("ValidCountries", validCountries);
        }

        ddlValidCountryCountryCodeList.DataSource = validCountries;
        ddlValidCountryCountryCodeList.DataBind();

        //Get product dropdown list
        //if (Page.Cache["ProductInfoList"] == null)
        //    WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value, "ProductInfoList");
        //else
        //    InitialProdDropDown((QI.BLL.Inventory.ProductInfo[])Page.Cache["ProductInfoList"]);

        if (Page.IsPostBack)
            return;


        var courierlist = QI.BLL.Inventory.Courier.GetCouriers();
        foreach (var courier in courierlist)
        {
            ddlCourier2.Items.Add(new ListItem(courier.Fullname, courier.ID));
        }

        ddlCourier2.Items.Insert(0, new ListItem("All Couriers", ""));
    }

    private void SetFormDescription()
    {

    }

    #endregion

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
                //_qndbproxy.wsGetProductSupplimentListCompleted += new QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventHandler(_qndbproxy_wsGetProductSupplimentListCompleted);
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

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     16-May-2011   James               Add Paging for gridview
    protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        if (Session["Unpack_Shipment_List"] == null)
            return;

        var invlist = Session["Unpack_Shipment_List"] as DataSet;
        if (invlist == null)
            return;

        gvwOrderLine.PageIndex = e.NewPageIndex;
        gvwOrderLine.DataSource = invlist;
        gvwOrderLine.DataBind();
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        if (gvwOrderLine.Rows.Count > 0)
        {
            GridViewExportUtil.Export("ShipmentsList", gvwOrderLine);
        }
    }

    private bool CheckWarehouseGLL()
    {
        try
        {
            bool isValid = false;

            var wmsService = new QI.BLL.WMS.WMSService();
            wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            wmsService.SetPolicy("ClientPolicy");
            wmsService.Timeout = 5 * 60 * 1000;

            isValid = wmsService.CheckWarehouseForGLL(Convert.ToInt32(this.CurrentWareHouse.WarehouseSupplID));

            return isValid;
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "CheckWarehouseGLL: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
            return false;
        }
    }
}
