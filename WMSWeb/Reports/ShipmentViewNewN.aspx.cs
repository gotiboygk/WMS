using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using QI;
using QI.UI.Admin;
using QI.BLL.WMS;
using Microsoft.Web.Services3.Security.Tokens;
using Utilities.Extensions;
using System.Web.Script.Services;
using System.Collections.Generic;

public partial class Reports_ShipmentViewNew : AdminBasePage
{
    #region Utility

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


    private QI.BLL.SOMS.SOMSWebService _qServer;
    private QI.BLL.SOMS.SOMSWebService QueryManager
    {
        get
        {
            if (_qServer == null)
            {
                _qServer = new QI.BLL.SOMS.SOMSWebService();
                _qServer.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                _qServer.SetPolicy("ClientPolicy");
                _qServer.Timeout = 5 * 60 * 1000;
                _qServer.GetUserGroupStatusCompleted += new QI.BLL.SOMS.GetUserGroupStatusCompletedEventHandler(_qServer_GetUserGroupStatusCompleted);
                _qServer.GetAllCountrysCompleted += new QI.BLL.SOMS.GetAllCountrysCompletedEventHandler(_qServer_GetAllCountrysCompleted);
                _qServer.GetAllShipTypesCompleted += new QI.BLL.SOMS.GetAllShipTypesCompletedEventHandler(_qServer_GetAllShipTypesCompleted);
                _qServer.GetGatewayListCompleted += new QI.BLL.SOMS.GetGatewayListCompletedEventHandler(_qServer_GetGetewayListCompleted);
            }
            return _qServer;
        }
    }

    #endregion

    #region Page Events

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        aceProduct.ServiceMethod = "wsGetProdList";
        this.gvShipment.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["ShipmentViewReportPageSize"].ToString());
        if (Page.IsPostBack)
            return;

        if (Session["ShipmentView"] != null)
            Session.Remove("ShipmentView");

        SetForm();
    }

    #endregion

    #region Grid Events

    protected void gvShipment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[2].Text = string.Format("{0}ID", Resources.Resource.Str_Label_IR);
            e.Row.Cells[3].Text = Resources.Resource.Str_Label_TCExt;
        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            var lnkShip = e.Row.FindControl("lnkShip") as Label;
            var lnkStatus = e.Row.FindControl("lnkStatus") as Label;
            var dataRow = e.Row.DataItem as DataRowView;

            lnkStatus.Text = dataRow.Row.Field<string>("StatusDesc");
            lnkShip.Attributes.Add("onclick", "javascript:GetReport('ShipmentDetail.aspx','ShipmentDetail', " + dataRow.Row.Field<decimal>("ShipNo") + ");");
            lnkStatus.Attributes.Add("onclick", "javascript:GetReport('ShipmentHistoryView.aspx','ShipmentHistoryView', " + dataRow.Row.Field<decimal>("ShipNo") + ");");
        }
    }

    protected void gvExport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        e.Row.Cells[2].Text = string.Format("{0} ID", Resources.Resource.Str_Label_IR);
    }

    #endregion

    #region Button Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Page.Validate("VSearch");
        if (Page.IsValid)
        {
            var prodcode = Validation.GetProductCode(txtProduct.Text);
            if (!string.IsNullOrEmpty(prodcode) && !Globals.IsNumeric(prodcode))
            {
                PopupMsg(prodcode);
                return;
            }

            ShipmentViewModel.ClearCache(Session["SearchParam"] as object[]);
            this.gvShipment.PageIndex = 0;
            this.gvShipment.DataSourceID = this.objShipmentView.ID;
            this.gvShipment.DataBind();
        }
    }

    protected void chkOS_CheckedChanged(object sender, EventArgs e)
    {

    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        GridViewExportUtil.Export("ShipmentView", gvShipment);
    }

    protected void btnExportAll_Click(object sender, EventArgs e)
    {
        if (gvShipment.Rows.Count <= 0) return;

        //1. Get All Query Result
        var model = new ShipmentViewModel();
        var Result = model.GetShipmentViewAll(GetAllParameters());

        //2. Temporary Remove Paging DataSource
        var pagingDataSourceID = gvShipment.DataSourceID;
        gvShipment.DataSourceID = null;

        //3. Export result into Excel, Cast fields with gridview format
        GridViewExportUtil.Export("ShipmentView", gvShipment, Result, "Shipno");

        //4. Reset to the paging DataSource
        gvShipment.DataSourceID = pagingDataSourceID;
    }

    protected void btnPrev_Click(object sender, EventArgs e)
    {
        this.gvShipment.DataSourceID = this.objShipmentView.ID;
        this.gvShipment.PageIndex--;
        this.gvShipment.DataBind();
        SetPageNumber(Convert.ToInt32(txtPageNum.Text));
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        this.gvShipment.DataSourceID = this.objShipmentView.ID;
        this.gvShipment.PageIndex++;
        this.gvShipment.DataBind();
        SetPageNumber(Convert.ToInt32(txtPageNum.Text));
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {
        var page = Convert.ToInt32(txtPageNum.Text) - 1;
        if (page < 0 || page > gvShipment.PageCount)
        {
            PopupMsg(string.Format("Invaild Page number. Please enter the page number between {0} to {1}", "1", gvShipment.PageCount));
            return;
        }
        this.gvShipment.DataSourceID = this.objShipmentView.ID;
        this.gvShipment.PageIndex = page;
        this.gvShipment.DataBind();
        SetPageNumber(page+1);
    }

    #endregion

    #region Business Logic Handler

    public object[] GetAllParameters()
    {
        //Get Product Suppliment ID
        var productcode = txtProduct.Text.Trim();

        if (string.IsNullOrEmpty(productcode))
            productcode = "%";
        else
            productcode = productcode.Substring(0, 10);

        ArrayList param = new ArrayList();

        param.Add(ddlShipType.SelectedValue);
        param.Add(ddlStatus.SelectedValue);
        param.Add(productcode);
        param.Add(ddlCountry.SelectedValue);

        if (string.IsNullOrEmpty(txtShipNo.Text.Trim()))
            param.Add("%");
        else
            param.Add(txtShipNo.Text.Trim());

        if (robWeek.Checked)
        {
            param.Add(ddlWeek.SelectedValue);
            param.Add(ddlYear.SelectedValue);
        }
        else
        {
            param.Add("%");
            param.Add("%");
        }

        if (string.IsNullOrEmpty(txtIRID.Text.Trim()))
            param.Add("%");
        else
            param.Add(txtIRID.Text.Trim());

        if (string.IsNullOrEmpty(txtTCExt.Text.Trim()))
            param.Add("%");
        else
            param.Add(txtTCExt.Text.Trim());

        if (string.IsNullOrEmpty(txtAWB.Text.Trim()))
            param.Add("%");
        else
            param.Add(txtAWB.Text.Trim());

        if (robRange.Checked)
        {
            param.Add(Convert.ToInt32(ddlfWeek.SelectedValue));
            param.Add(Convert.ToInt32(ddlfYear.SelectedValue));
            param.Add(Convert.ToInt32(ddltWeek.SelectedValue));
            param.Add(Convert.ToInt32(ddltYear.SelectedValue));
        }
        else
        {
            param.Add("%");
            param.Add("%");
            param.Add("%");
            param.Add("%");
        }

        param.Add(ddlPaymentMode.SelectedValue);
        param.Add(ddlOnOffline.SelectedValue);

        //index 16
        if (this.chkOS.Checked)
            param.Add(1);
        else
            param.Add(0);

        if (!string.IsNullOrEmpty(this.txtOrderNo.Text.Trim()))
            param.Add(this.txtOrderNo.Text.Trim());
        else
            param.Add("%");


        if (!string.IsNullOrEmpty(this.txtItemNo.Text.Trim()))
            param.Add(this.txtItemNo.Text.Trim());
        else
            param.Add("%");

        if (!string.IsNullOrEmpty(this.txtRefNo.Text.Trim()))
            param.Add(this.txtRefNo.Text.Trim());
        else
            param.Add("%");

        param.Add(this.CurrentWarehouseID);
        param.Add(Globals.LoggedinUserID());

        //index 22
        param.Add(this.ddlGateway.SelectedValue);

        //index 23
        param.Add(this.ddlWarehouse.SelectedValue);

        //index 24
        if (!string.IsNullOrEmpty(this.txtSiteCoreNum.Text.Trim()))
            param.Add(this.txtSiteCoreNum.Text.Trim());
        else
            param.Add("%");

        //CR000349 - Country matrix: Check and limit country drop down
        //index 25
        DataSet ds = this.CheckUserCountryAccess();
        
        if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            param.Add("%");
        else
            param.Add(Globals.LoggedinUserID().Value.ToString());

        return param.ToArray();
     }

    void _qServer_GetAllShipTypesCompleted(object sender, QI.BLL.SOMS.GetAllShipTypesCompletedEventArgs e)
    {
        ddlShipType.DataSource = e.Result;
        ddlShipType.DataTextField = "Detail";
        ddlShipType.DataValueField = "Type";
        ddlShipType.DataBind();
        ddlShipType.Items.Insert(0, new ListItem("All ship types", "%"));
    }

    void _qServer_GetAllCountrysCompleted(object sender, QI.BLL.SOMS.GetAllCountrysCompletedEventArgs e)
    {
        ddlCountry.DataSource = e.Result;
        ddlCountry.DataTextField = "CountryName";
        ddlCountry.DataValueField = "CountryCode";
        ddlCountry.DataBind();
        ddlCountry.Items.Insert(0, new ListItem("Choose a country", "%"));

        //CR000349 - Country matrix: Check and limit country drop down
        DataSet ds = this.CheckUserCountryAccess();

        if (ds.Tables[0].Rows.Count > 0)
        {
            this.lblAccess.Visible = true;

            List<ListItem> countryRemainList = new List<ListItem>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                int index = ddlCountry.Items.IndexOf(this.ddlCountry.Items.FindByText(dr["CountryName"].ToString()));
                ListItem dropdown = this.ddlCountry.Items[index];

                if (countryRemainList.Count == 0)
                {
                    countryRemainList.Add(this.ddlCountry.Items[0]);
                }

                countryRemainList.Add(dropdown);
            }

            var sortedList = countryRemainList.OrderBy(x => x.Value).ToList();
            this.ddlCountry.Items.Clear();

            foreach (ListItem li in sortedList)
            {
                this.ddlCountry.Items.Add(li);
            }
        }
    }

    void _qServer_GetUserGroupStatusCompleted(object sender, QI.BLL.SOMS.GetUserGroupStatusCompletedEventArgs e)
    {
        ddlStatus.DataSource = e.Result;
        ddlStatus.DataTextField = "StatusDesc";
        ddlStatus.DataValueField = "StatusID";
        ddlStatus.DataBind();
        ddlStatus.Items.Insert(0, new ListItem("Select a status", "%"));

        SetDDLStatus();
    }

    void _qServer_GetGetewayListCompleted(object sender, QI.BLL.SOMS.GetGatewayListCompletedEventArgs e)
    {
        ddlGateway.DataSource = e.Result;
        ddlGateway.DataTextField = "GatewayDesc";
        ddlGateway.DataValueField = "GatewayCode";
        ddlGateway.DataBind();
        ddlGateway.Items.Insert(0, new ListItem("Select a gateway", "%"));
    }

    protected bool GetBool(string reserved)
    {
        if (reserved == "True")
            return true;
        else
            return false;
    }

    #endregion

    #region Page Setting

    private void SetForm()
    {
        string group = "%";

        QueryManager.GetUserGroupStatusAsync(group, 1);
        QueryManager.GetAllShipTypesAsync(2);
        QueryManager.GetAllCountrysAsync(3);
        QueryManager.GetGatewayListAsync(4);

        SetWeek();
        SetYear();

        //for disable button after click
        PostBackOptions optionsSubmit = new PostBackOptions(btnSearch);
        btnSearch.OnClientClick = "disableButtonOnClick(this, '',''); ";
        btnSearch.OnClientClick += ClientScript.GetPostBackEventReference(optionsSubmit);

        robWeek.Checked = true;
        ddlfWeek.Enabled = false;
        ddlfYear.Enabled = false;
        ddltWeek.Enabled = false;
        ddltYear.Enabled = false;

        PageTable.Visible = false;

        robRange.Attributes.Add("onclick", "InverseControl();");
        robWeek.Attributes.Add("onclick", "InverseControl();");

        chkOS.Attributes.Add("onclick", "ChkOSClick();");
        lblIRID.Text = string.Format("{0} ID :", Resources.Resource.Str_Label_IR);

        lblMsg.Visible = false;
        lblAccess.Visible = false;

        var warehouseList = WarehouseSuppliment.GetWarehouseSuppliments();
        this.ddlWarehouse.DataSource = warehouseList;
        this.ddlWarehouse.DataBind();
        this.ddlWarehouse.Items.Insert(0, new ListItem("Select a warehouse", "%"));
    }

    private void SetYear()
    {
        int year = GQCalendar.Year;

        for (int i = 1999; i <= year; i++)
        {
            ddlYear.Items.Add(i.ToString());
            ddlfYear.Items.Add(i.ToString());
            ddltYear.Items.Add(i.ToString());
        }

        ddlYear.Items.Insert(0, new ListItem("Choose a year", "%"));
        ddlfYear.Items.Insert(0, new ListItem("Choose a year", "-10000"));
        ddltYear.Items.Insert(0, new ListItem("Choose a year", "10000"));

        SetDefaultRange();
    }

    private void SetWeek()
    {
        int week = GQCalendar.Week;

        for (int i = 1; i <= 53; i++)
        {
            ddlWeek.Items.Add(i.ToString());
            ddlfWeek.Items.Add(i.ToString());
            ddltWeek.Items.Add(i.ToString());
        }

        this.ddlWeek.Items.Add(new ListItem("99", "99"));
        this.ddlfWeek.Items.Add(new ListItem("99", "99"));
        this.ddltWeek.Items.Add(new ListItem("99", "99"));

        this.ddlWeek.Items.Insert(0, new ListItem("Choose a week", "%"));
        this.ddlfWeek.Items.Insert(0, new ListItem("Choose a week", "1"));
        this.ddltWeek.Items.Insert(0, new ListItem("Choose a week", "53"));

        this.ddlWeek.SelectedIndex = 0;

        SetDefaultWeek();
    }

    private void SetDefaultWeek()
    {
        ddlfWeek.Items.FindByText(DateTime.Now.GetCurrentWeek().ToString()).Selected = true;
        ddltWeek.Items.FindByText(DateTime.Now.GetCurrentWeek().ToString()).Selected = true;
    }
    private void SetDefaultRange()
    {
        ddlYear.Items.FindByText(DateTime.Now.GetCurrentYear().ToString()).Selected = true;
        ddlfYear.Items.FindByText((DateTime.Now.GetCurrentYear() - 1).ToString()).Selected = true;
        ddltYear.Items.FindByText(DateTime.Now.GetCurrentYear().ToString()).Selected = true;
    }

    private void SetDDLStatus()
    {
        foreach (ListItem item in ddlStatus.Items)
        {
            if (item.Text.Contains("Shipped To TCO"))
                item.Text = item.Text.Replace("TCO", Resources.Resource.Str_Label_TCO);
            else if (item.Text.Contains("IR Hold"))
                item.Text = item.Text.Replace("IR", Resources.Resource.Str_Label_IR);
            else if (item.Text.Contains("Product in Quex"))
                item.Text = item.Text.Replace("Quex", Resources.Resource.Str_Label_Quex);
            else if (item.Text.Contains("QN Subscription Program"))
                item.Text = item.Text.Replace("QN Subscription", Resources.Resource.Str_Label_QN_Subscription);
            else if (item.Text.Contains("Invalid TCType"))
                item.Text = item.Text.Replace("TCType", Resources.Resource.Str_Label_TCType);
        }
    }
    #endregion
    protected void objShipmentView_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        var Param = GetAllParameters();
        if (Param != null)
        {
            Session["SearchParam"] = Param;
            e.InputParameters["param"] = Param;
        }
    }
    protected void gvShipment_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        gvShipment.DataSourceID = this.objShipmentView.ID;
        this.gvShipment.DataBind();
    }
    protected void gvShipment_DataBound(object sender, EventArgs e)
    {
        if (gvShipment.PageCount == 0)
        {
            PageTable.Visible = false;
            lblMsg.Visible = true;
        }
        else
        {
            PageTable.Visible = true;
            lblMsg.Visible = false;
        }
        lblTotalPage.Text = gvShipment.PageCount.ToString();

        SetPageNumber(gvShipment.PageIndex + 1);
    }

    private void SetPageNumber(int pageNum)
    {
        txtPageNum.Text = pageNum.ToString();
        btnNext.Enabled = gvShipment.PageCount - 1 > gvShipment.PageIndex;
        btnPrev.Enabled = gvShipment.PageIndex > 0;
    }
    protected void objShipmentView_Selected(object sender, ObjectDataSourceStatusEventArgs e)
    {
        if (e.ReturnValue != null)
            lblTotalNo.Text = e.ReturnValue.ToString();  
    }

    public string GetRppInfo(int transactionType, object obj1, object obj2)
    {
        Boolean checkRPP = true;

        int a = transactionType;
        string orderNo = obj1.ToString();
        int itemNo = Convert.ToInt32(obj2);
        string result = "";

        if (checkRPP)
        {
            var wmsService = new QI.BLL.WMS.WMSService();
            wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            wmsService.SetPolicy("ClientPolicy");
            WMSService.Timeout = 5 * 60 * 1000;
            DataSet resultDS = wmsService.GetRPPDetail(transactionType, orderNo, itemNo, Convert.ToInt32(Globals.LoggedinUserID()));

            foreach (DataTable table in resultDS.Tables)
            {
                foreach (DataRow dr in table.Rows)
                {
                    result = "";

                    if (transactionType == 1)
                        result = dr["Description"].ToString();
                    else if (transactionType == 2)
                        result = dr["FirstOrder"].ToString();
                    else if (transactionType == 3)
                        result = dr["RepeatCounter"].ToString();
                }
            }
        }

        return result;
    }

    private DataSet CheckUserCountryAccess()
    {
        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;

        DataSet resultDS = somsService.GetUserCountryAccess(Convert.ToInt32(Globals.LoggedinUserID().Value), "0");

        return resultDS;
    }
}
