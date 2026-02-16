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

public partial class Reports_ShipmentViewNew : AdminBasePage
{
    #region Utility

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
                _qServer.GetTransactionViewCompleted += new QI.BLL.SOMS.GetTransactionViewCompletedEventHandler(_qServer_GetTransactionViewCompleted);
                _qServer.GetUserGroupStatusCompleted += new QI.BLL.SOMS.GetUserGroupStatusCompletedEventHandler(_qServer_GetUserGroupStatusCompleted);
                _qServer.GetAllCountrysCompleted += new QI.BLL.SOMS.GetAllCountrysCompletedEventHandler(_qServer_GetAllCountrysCompleted);
                _qServer.GetAllShipTypesCompleted += new QI.BLL.SOMS.GetAllShipTypesCompletedEventHandler(_qServer_GetAllShipTypesCompleted);
            }
            return _qServer;
        }
    }

    #endregion

    private WarehouseSuppliment _warehouse;
    public WarehouseSuppliment Warehouse
    {
        get
        {
            if (_warehouse == null)
            {
                _warehouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
            }

            return _warehouse;
        }
    }

    #region Page Events

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        if (Page.IsPostBack)
            return;

        if (Session["ShipmentView"] != null)
            Session.Remove("ShipmentView");

        SetForm();
    }

    #endregion

    #region Grid Events

    protected void gvShipment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var result = Session["ShipmentView"] as DataSet;
        var dataview = result.Tables[0].AsDataView();
        dataview.Sort = "shipno";

        gvShipment.PageIndex = e.NewPageIndex;
        txtPageNum.Text = (gvShipment.PageIndex + 1).ToString();
        gvShipment.DataSource = dataview;
        gvShipment.DataBind();
    }

    protected void gvShipment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        var lnkShip = e.Row.FindControl("lnkShip") as Label;
        var lnkStatus = e.Row.FindControl("lnkStatus") as Label;
        var dataRow = e.Row.DataItem as DataRowView;

        lnkStatus.Text = dataRow.Row.Field<string>("StatusDesc");
        lnkShip.Attributes.Add("onclick", "javascript:GetReport('ShipmentDetail.aspx','ShipmentDetail', " + dataRow.Row.Field<decimal>("ShipNo") + ");");
        lnkStatus.Attributes.Add("onclick", "javascript:GetReport('ShipmentHistoryView.aspx','ShipmentHistoryView', " + dataRow.Row.Field<decimal>("ShipNo") + ");");
    }

    #endregion

    #region Button Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Page.Validate("VSearch");
        if (Page.IsValid)
            QueryManager.GetTransactionViewAsync(GetAllParameters());
    }

    protected void chkOS_CheckedChanged(object sender, EventArgs e)
    {

    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        var result = Session["ShipmentView"] as DataSet;

        if (result != null)
            GridViewExportUtil.Export("ShipmentView", gvExport, result, "ShipNo");
    }

    protected void btnPrev_Click(object sender, EventArgs e)
    {
        var result = Session["ShipmentView"] as DataSet;
        gvShipment.PageIndex--;
        gvShipment.DataSource = result;
        gvShipment.DataBind();

        txtPageNum.Text = (Convert.ToInt32(txtPageNum.Text) - 1).ToString();
        btnNext.Enabled = gvShipment.PageCount - 1 > gvShipment.PageIndex;
        btnPrev.Enabled = gvShipment.PageIndex > 0;
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        var result = Session["ShipmentView"] as DataSet;
        gvShipment.PageIndex++;
        gvShipment.DataSource = result;
        gvShipment.DataBind();

        txtPageNum.Text = (Convert.ToInt32(txtPageNum.Text) + 1).ToString();
        btnNext.Enabled = gvShipment.PageCount - 1 > gvShipment.PageIndex;
        btnPrev.Enabled = gvShipment.PageIndex > 0;
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {
        var result = Session["ShipmentView"] as DataSet;
        gvShipment.DataSource = result;
        gvShipment.DataBind();

        var page = Convert.ToInt32(txtPageNum.Text) - 1;
        if (page < 0 || page > gvShipment.PageCount)
        {
            PopupMsg(string.Format("Invaild Page number. Please enter the page number between {0} to {1}", "1", gvShipment.PageCount));
            return;
        }

        gvShipment.PageIndex = page;
        btnNext.Enabled = gvShipment.PageCount - 1 > gvShipment.PageIndex;
        btnPrev.Enabled = gvShipment.PageIndex > 0;
    }

    #endregion

    #region Business Logic Handler

    public object[] GetAllParameters()
    {
        ArrayList param = new ArrayList();

        param.Add(ddlShipType.SelectedValue);
        param.Add(ddlStatus.SelectedValue);
        param.Add(ddlProduct.SelectedValue);
        param.Add(ddlCountry.SelectedValue);

        if (string.IsNullOrEmpty(txtShipNo.Text))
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

        if (string.IsNullOrEmpty(txtIRID.Text))
            param.Add("%");
        else
            param.Add(txtIRID.Text.Trim());

        if (string.IsNullOrEmpty(txtTCExt.Text))
            param.Add("%");
        else
            param.Add(txtTCExt.Text.Trim());

        if (string.IsNullOrEmpty(txtAWB.Text))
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
            param.Add(1);
            param.Add(-10000);
            param.Add(53);
            param.Add(10000);
        }

        param.Add(ddlPaymentMode.SelectedValue);
        param.Add(ddlOnOffline.SelectedValue);

        if (this.chkOS.Checked)
            param.Add(1);
        else
            param.Add(0);

        if (this.txtOrderNo.Text != "")
            param.Add(this.txtOrderNo.Text.Trim());
        else
            param.Add("%");


        if (this.txtItemNo.Text != "")
            param.Add(this.txtItemNo.Text.Trim());
        else
            param.Add("%");


        if (this.txtRefNo.Text != "")
            param.Add(this.txtRefNo.Text.Trim());
        else
            param.Add("%");

        param.Add(this.CurrentWarehouseID);
        param.Add(Globals.LoggedinUserID());
        return param.ToArray();
     }

    void _qServer_GetTransactionViewCompleted(object sender, QI.BLL.SOMS.GetTransactionViewCompletedEventArgs e)
    {
        Session["ShipmentView"] = e.Result;

        if (e.Result.Tables.Count == 0)
            return;

        if (e.Result.Tables[0].Columns.Contains("TCO"))
            e.Result.Tables[0].Columns["TCO"].ColumnName = "IRID";

        PageTable.Visible = true;
        var dataview = e.Result.Tables[0].AsDataView();
        dataview.Sort = "shipno";
        gvShipment.PageIndex = 0;
        gvShipment.DataSource = dataview;
        gvShipment.DataBind();

        lblTotalPage.Text = gvShipment.PageCount.ToString();
        lblTotalNo.Text = e.Result.Tables[0].Rows.Count.ToString();
        txtPageNum.Text = "1";
        btnNext.Enabled = gvShipment.PageCount - 1 > gvShipment.PageIndex;
        btnPrev.Enabled = false;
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
    }

    void _qServer_GetUserGroupStatusCompleted(object sender, QI.BLL.SOMS.GetUserGroupStatusCompletedEventArgs e)
    {
        ddlStatus.DataSource = e.Result;
        ddlStatus.DataTextField = "StatusDesc";
        ddlStatus.DataValueField = "StatusID";
        ddlStatus.DataBind();
        ddlStatus.Items.Insert(0, new ListItem("Select a status", "%"));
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

        ddlProduct.DataSource = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
        ddlProduct.DataTextField = "ProductName";
        ddlProduct.DataValueField = "ProductID";
        ddlProduct.DataBind();
        ddlProduct.Items.Insert(0, new ListItem("Choose a product", "%"));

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
    #endregion
}
