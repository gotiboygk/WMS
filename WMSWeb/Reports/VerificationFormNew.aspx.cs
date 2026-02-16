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
using QI.UI.Admin;
using QI.BLL.WMS;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using System.Threading;
using System.Collections.Generic;

public partial class Reports_VerificationFormNew : AdminBasePage
{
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

    private User _user;
    public User CurrentUser
    {
        get
        {
            if (_user == null)
            {
                _user = QI.BLL.WMS.User.GetUserByID(Globals.LoggedinUserID().Value);
            }

            return _user;
        }
    }

    #region Page Events

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        if (Page.IsPostBack)
            return;

        if (Session["VerificationForm"] != null)
            Session.Remove("VerificationForm");

        this.lblDepartmentID.DataBind();
        SetForm();
    }

    #endregion

    #region Grid Events

    protected void gvResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var result = Session["VerificationForm"] as DataSet;
        var dataview = result.Tables[0].AsDataView();
        dataview.Sort = "shipno";

        gvResult.PageIndex = e.NewPageIndex;
        txtPage.Text = (gvResult.PageIndex + 1).ToString();
        gvResult.DataSource = dataview;
        gvResult.DataBind();
    }

    protected void gvResult_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        var displayString = string.Empty;
        var datarow = e.Row.DataItem as DataRowView;

        var verificationString = QueryManager.GetDepartmentVerification(datarow.Row.Field<decimal>("ShipNo"));
        foreach (string departmentString in verificationString.Split(';'))
            displayString += departmentString + "\r\n";
        e.Row.Cells[1].Text = displayString;

        var lblIRID = e.Row.FindControl("lblIRID") as Label;
        if (lblIRID != null)
        {
            lblIRID.Attributes.Add("onclick", "window.open('mailto:" + datarow.Row.Field<string>("Email") + "', 1);");
        }

        if (ckbAll.Checked)
        {
            var chkBox = e.Row.FindControl("chkCheck") as CheckBox;
            chkBox.Checked = true;
        }
    }

    #endregion

    #region Button Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ResetRemark();
        Page.Validate("VSearch");
        if (Page.IsValid)
        {
            Search();
        }
    }

    protected void btnPrev_Click(object sender, EventArgs e)
    {
        var result = Session["VerificationForm"] as DataSet;
        gvResult.PageIndex--;
        gvResult.DataSource = result;
        gvResult.DataBind();

        btnNext.Enabled = gvResult.PageCount - 1 > gvResult.PageIndex;
        btnPrev.Enabled = gvResult.PageIndex > 0;
        txtPage.Text = (gvResult.PageIndex + 1).ToString();
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        var result = Session["VerificationForm"] as DataSet;
        gvResult.PageIndex++;
        gvResult.DataSource = result;
        gvResult.DataBind();

        btnNext.Enabled = gvResult.PageCount - 1 > gvResult.PageIndex;
        btnPrev.Enabled = gvResult.PageIndex > 0;
        txtPage.Text = (gvResult.PageIndex + 1).ToString();
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {
        ResetRemark();
        var result = Session["VerificationForm"] as DataSet;
        var page = Convert.ToInt32(txtPage.Text) - 1;
        if (page < 0 || page > gvResult.PageCount)
        {
            PopupMsg(string.Format("Invaild Page number. Please enter the page number between {0} to {1}", "1", gvResult.PageCount));
            return;
        }

        gvResult.PageIndex = page;
        gvResult.DataSource = result;
        gvResult.DataBind();
        btnNext.Enabled = gvResult.PageCount - 1 > gvResult.PageIndex;
        btnPrev.Enabled = gvResult.PageIndex > 0;
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        ResetRemark();
        var ds = Session["VerificationForm"] as DataSet;
        if (ds == null || ds.Tables.Count == 0)
            return;

        GridViewExportUtil.Export("VerificationForm", gvExport, ds, "ShipNo");

        //HttpContext.Current.Response.Clear();
        //HttpContext.Current.Response.ClearHeaders();
        //HttpContext.Current.Response.ClearContent();
        //Response.ContentType = "application/vnd.ms-excel";
        //Response.Charset = "";

        //System.IO.StringWriter sWriter = new System.IO.StringWriter();
        //System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);

        //DataTable myExcel = ds.Tables[0].AsDataView().Table;

        //if (myExcel.Columns.Contains("StatusIdentifier"))
        //{
        //    if (myExcel.Columns.CanRemove(myExcel.Columns["StatusIdentifier"]))
        //    {
        //        myExcel.Columns.Remove("StatusIdentifier");
        //        myExcel.Columns.Remove("DepartmentID");
        //        myExcel.Columns.Remove("VStatusID");
        //        myExcel.Columns.Remove("VRemark");
        //        myExcel.Columns.Remove("Editable");
        //    }
        //}

        //GridView dgGrid = new GridView();
        //dgGrid.DataSource = myExcel;
        //dgGrid.DataBind();

        //string strStyle;
        //strStyle = "<style>.text { mso-number-format:\\@; } </style>";
        //for (int intTemp = 0; intTemp <= myExcel.Rows.Count - 1; intTemp++)
        //{
        //    dgGrid.Rows[intTemp].Cells[7].Attributes.Add("class", "text");
        //}

        //dgGrid.RenderControl(htWriter);

        //string x = sWriter.ToString();

        //x = "<head><meta http-equiv='Content-Language' content='en-us'>" +
        //    "<meta http-equiv='Content-Type' content='text/html; charset=big5'>" + strStyle + "</head>" + x;

        //Response.Write(x);
        //Response.End();
    }

    protected void btnApprove_Click(object sender, EventArgs e)
    {
        ResetRemark();
        string errorMsg = "";

        if (Verificate("PAS", string.Empty, ref errorMsg))
        {
            if (string.IsNullOrEmpty(errorMsg))
            {
                ResetRemark();
                PopupMsg("Verification approve process completed.");
            }
            else
            {
                lblRemark.Text = "Remark : <br/>" + errorMsg;
                //PopupMsg(errorMsg);
            }
        }
        else
        {
            if (string.IsNullOrEmpty(errorMsg))
            {
                ResetRemark();
                PopupMsg("Please select a record to approve.");
            }
            else
            {
                lblRemark.Text = "Remark : <br/>" + errorMsg;
                //PopupMsg("Error: " + errorMsg);
            }
        }

    }
   
    protected void btnDisApprove_Click(object sender, EventArgs e)
    {
        ResetRemark();
        string errorMsg = "";

        if (Verificate("FAL", ddlRemarks.Text, ref errorMsg))
        {
            if (string.IsNullOrEmpty(errorMsg))
            {
                ResetRemark();
                PopupMsg("Verification disapprove process completed.");
            }
            else
            {
                lblRemark.Text = "Remark : " + errorMsg;
                //PopupMsg(errorMsg);
            }
        }
        else
        {
            if (string.IsNullOrEmpty(errorMsg))
            {
                ResetRemark();
                PopupMsg("Please select a record to disapprove.");
            }
            else
            {
                lblRemark.Text = "Remark : " + errorMsg;
                //PopupMsg("Error :" + errorMsg);
            }
        }
    }

    protected void ckbAll_CheckedChanged(object sender, EventArgs e)
    {
        var dataset = Session["VerificationForm"] as DataSet;
        gvResult.DataSource = dataset;
        gvResult.DataBind();

        pButton.Visible = (gvResult.Rows.Count != 0);
        pControl.Visible = (gvResult.Rows.Count != 0);
    }

    #endregion

    #region Business Logic Handler

    delegate string ProcessApprove(int shipno, string status, string remarks, User user);

    protected void BindData2Grid()
    {
        var ds = Session["VerificationForm"] as DataSet;

        var dataview = ds.Tables[0].AsDataView();
        dataview.Sort = "shipno";
        gvResult.DataSource = dataview;
        gvResult.DataBind();

        lblTotal.Text = "Total Shipments: " + ds.Tables[0].Rows.Count.ToString();
        lblTotalPage.Text = " of " + gvResult.PageCount.ToString();
        txtPage.Text = "1";

        pButton.Visible = (gvResult.Rows.Count != 0);
        pControl.Visible = (gvResult.Rows.Count != 0);
    }

    protected bool Verificate(string status, string remarks, ref string errorMsg)
    {
        try
        {
            var msgList = new ArrayList();
            var approvalWorker = new ProcessApprove(StartVerification);

            var results = new List<IAsyncResult>();
            if (ckbAll.Checked)
            {
                var dataset = Session["VerificationForm"] as DataSet;
                foreach (DataRow drw in dataset.Tables[0].Rows)
                {
                    var shipno = (decimal)drw["ShipNo"];
                    var result = approvalWorker.BeginInvoke(Convert.ToInt32(shipno), status, remarks, CurrentUser, null, shipno);
                    var msg = approvalWorker.EndInvoke(result);

                    var tempList = new ArrayList();

                    if (string.IsNullOrEmpty(msg))
                        results.Add(result);
                    else
                    {
                        tempList.Add(shipno);
                        tempList.Add(msg);
                        msgList.Add(tempList);
                    }
                }

                while (results.Count(t => t.IsCompleted) < results.Count)
                {
                    Thread.Sleep(500);
                }

                Search();


                if (msgList.Count > 0)
                {
                    for (int i = 0; i < msgList.Count; i++)
                    {
                        var array = new ArrayList();
                        array = (ArrayList)msgList[i];
                        errorMsg += array[0] + "-" + array[1] + " <br/>";//System.Environment.NewLine;//"< br / >";
                    }
                    return false;
                }
            }
            else
            {
                var shipnos = new List<int>();
               
                #region MyRegion
                foreach (GridViewRow drw in gvResult.Rows)
                {
                    var chkCheck = drw.FindControl("chkCheck") as CheckBox;
                    var lnkShip = drw.FindControl("lnkShip") as Label;

                    if (chkCheck == null || lnkShip == null)
                        continue;

                    if (!chkCheck.Enabled || !chkCheck.Checked)
                        continue;

                    var shipno = Convert.ToInt32(lnkShip.Text);
                    var result = approvalWorker.BeginInvoke(shipno, status, remarks, CurrentUser, null, shipno);
                    var msg = approvalWorker.EndInvoke(result);

                    var tempList = new ArrayList();

                    if (string.IsNullOrEmpty(msg))
                    {
                        results.Add(result);
                        shipnos.Add(shipno);
                    }
                    else
                    {
                        tempList.Add(shipno);
                        tempList.Add(msg);
                        msgList.Add(tempList);
                    }

                }

                if (msgList.Count > 0)
                {
                    for (int i = 0; i < msgList.Count; i++)
                    {
                        var array = new ArrayList();
                        array = (ArrayList)msgList[i];
                        errorMsg += array[0] + "-" + array[1] + " <br/>";//System.Environment.NewLine;//"< br / >";
                    }
                }

                while (results.Count(t => t.IsCompleted) < results.Count)
                {
                    Thread.Sleep(500);
                }
                #endregion

                //no shipno in the list indicating nth process
                if (shipnos.Count == 0)
                    return false;

                var dsSession = Session["VerificationForm"] as DataSet;
                if (dsSession == null || dsSession.Tables.Count == 0)
                    return true;

                foreach (var shipno in shipnos)
                {
                    var index = GetRowIndexByShipNo("VerificationForm", shipno);
                    dsSession.Tables[0].Rows.RemoveAt(index);
                }
                BindData2Grid();
               
            }

            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    private void Search()
    {
        var ds = QueryManager.GetVerificaitonLog(GetAllParameters(), Warehouse.WarehouseID.Value.ToString());
        Session["VerificationForm"] = ds;
        BindData2Grid();
    }

    /// <summary>
    /// Iterate the session dataset
    /// </summary>
    /// <param name="shipno"></param>
    /// <returns>return rowindex from the dataset, or 0 if cannot found</returns>
    protected int GetRowIndexByShipNo(string sessionkey, int shipno)
    {
        int rowindex = 0;
        var dsSession = Session["VerificationForm"] as DataSet;
        foreach (DataRow drw in dsSession.Tables[0].Rows)
        {
            var cshipno = (decimal)drw["ShipNo"];
            if (cshipno == shipno)
                return rowindex;

            rowindex++;
        }

        return 0;
    }

    protected string StartVerification(int shipno, string status, string remarks, User user)
    {
        try
        {
            DataSet dataset = QueryManager.GetLatestShipStatus(shipno);
            if (dataset.Tables.Count == 0)
                return string.Format("shipno {0}: No table belong to this shipment", shipno);

            if (QueryManager.CheckValidTCType(shipno) == "9")
                return string.Format("shipno {0}: Invaild shipno", shipno);


            var param = new ArrayList();
            param.Add(shipno);
            param.Add(user.DepartmentID);
            param.Add(status);
            param.Add(user.UserName);
            param.Add(remarks);
            param.Add(user.AccessLevelID);

            string message = string.Empty;
            QueryManager.VServer_AddVerificationLog(param.ToArray(), ref message);
            return message;
        }
        catch (Exception ex)
        {
            WMSService ws = new WMSService();
            ws.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            ws.SetPolicy("ClientPolicy");
            ws.InsertWSTracking(0, shipno.ToString(), DateTime.Now, "ERROR", string.Format("VerificationFormNew -> Process failed. Detail: {0}", ex.Message), user.UserID, ex.StackTrace);
 
            return "Internal Error Occur";
            throw ex;
        }
    }

    private void ResetRemark()
    {
        this.lblRemark.Text = "";
    }
    public object[] GetAllParameters()
    {
        ArrayList param = new ArrayList();
        param.Add(CurrentUser.DepartmentID);
        param.Add(CurrentUser.AccessLevelID);
        param.Add(CurrentUser.UserName);
        param.Add(GetDropDownListValue(ddlShipType));

        if (string.IsNullOrEmpty(GetDropDownListValue(ddlMainStatus)))
            param.Add("%");
        else
            param.Add(GetDropDownListValue(ddlMainStatus));

        param.Add(GetDropDownListValue(ddlStatus));
        param.Add(GetDropDownListValue(ddlProduct));
        param.Add(GetDropDownListValue(ddlCountry));

        if (string.IsNullOrEmpty(txtShipNo.Text))
            param.Add("%");
        else
            param.Add(txtShipNo.Text.Trim());

        param.Add(GetDropDownListValue(ddlWeek));
        param.Add(GetDropDownListValue(ddlYear));

        if (string.IsNullOrEmpty(txtIRID.Text))
            param.Add("%");
        else
            param.Add(txtIRID.Text.Trim());

        param.Add(GetDropDownListValue(ddlPaymentMode));
        param.Add(GetDropDownListValue(ddlOnOffline));

        if (string.IsNullOrEmpty(txtOrderNo.Text))
            param.Add("%");
        else
            param.Add(txtOrderNo.Text.Trim());

        if (ckbPWV.Checked == true)
            param.Add(1);
        else
            param.Add("%");

        if (chkDateRange.Checked == true)
        {
            //index 16, 17, 18
            param.Add(true);
            param.Add(DateTime.ParseExact(GetDropDownListValue(ddlfYear) + "/" + GetDropDownListValue(ddlfMth) + "/" + GetDropDownListValue(ddlfDay), "yyyy/M/d", new System.Globalization.CultureInfo("en-US")));
            param.Add(DateTime.ParseExact(GetDropDownListValue(ddltYear) + "/" + GetDropDownListValue(ddltMth) + "/" + GetDropDownListValue(ddltDay), "yyyy/M/d", new System.Globalization.CultureInfo("en-US")));
        }
        else
        {
            //index 16, 17, 18
            param.Add(false);
            param.Add(false);
            param.Add(false);
        }
        //CR000265
        param.Add(GetDropDownListValue(ddlGateway));

        return param.ToArray();
        //if (this.MainStatusDDL.SelectedIndex != 0)
        //    param.Add(GetDropDownListValue(ddlStatus));
        //else
        //    param.Add("%");


        //param.Add(this.StatusDDL.SelectedValue);

        //param.Add(this.ProductDDL.SelectedValue);
        //param.Add(this.CountryDDL.SelectedValue);

        //if (this.SearchShipNoTB.Text == "")
        //    param.Add("%");
        //else
        //    param.Add(this.SearchShipNoTB.Text);

        //param.Add(this.WeekCalendar3.Week());
        //param.Add(this.WeekCalendar3.Year());

        //if (this.SearchTCOTB.Text != "")
        //    param.Add(this.SearchTCOTB.Text);
        //else
        //    param.Add("%");


        //param.Add(this.cboPaymentMode.SelectedValue);
        //param.Add(this.cboOnline.SelectedValue);               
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

    void _qServer_GetUserStatusGroupCompleted(object sender, QI.BLL.SOMS.GetUserStatusGroupCompletedEventArgs e)
    {
        //ddlStatus.DataSource = e.Result;
        //ddlStatus.DataTextField = "StatusDesc";
        //ddlStatus.DataValueField = "StatusID";
        //ddlStatus.DataBind();
        //ddlStatus.Items.Insert(0, new ListItem("Select a status", "%"));
        ddlMainStatus.DataSource = e.Result;
        ddlMainStatus.DataTextField = "Group";
        ddlMainStatus.DataValueField = "Group";
        ddlMainStatus.DataBind();
    }

    void _qServer_GetUserGroupStatusCompleted(object sender, QI.BLL.SOMS.GetUserGroupStatusCompletedEventArgs e)
    {
        //ddlMainStatus.DataSource = e.Result;
        //ddlMainStatus.DataTextField = "Group";
        //ddlMainStatus.DataValueField = "Group";
        //ddlMainStatus.DataBind();
        ddlStatus.DataSource = e.Result;
        ddlStatus.DataTextField = "StatusDesc";
        ddlStatus.DataValueField = "StatusID";
        ddlStatus.DataBind();
        ddlStatus.Items.Insert(0, new ListItem("Select a status", "%"));
    }

    void _qServer_GetVerificaitonLogCompleted(object sender, QI.BLL.SOMS.GetVerificaitonLogCompletedEventArgs e)
    {
        Session["VerificationForm"] = e.Result;
        gvResult.DataSource = e.Result;
        gvResult.DataBind();

        pButton.Visible = (gvResult.Rows.Count != 0);
        pControl.Visible = (gvResult.Rows.Count != 0);
    }

    void _qServer_GetGetewayListCompleted(object sender, QI.BLL.SOMS.GetGatewayListCompletedEventArgs e)
    {
        ddlGateway.DataSource = e.Result;
        ddlGateway.DataTextField = "GatewayDesc";
        ddlGateway.DataValueField = "GatewayCode";
        ddlGateway.DataBind();
        ddlGateway.Items.Insert(0, new ListItem("Select a gateway", "%"));
    }

    void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
    {
        ddlProduct.DataSource = e.Result.OrderBy(t => t.ProdName);
        ddlProduct.DataTextField = "ProdName";
        ddlProduct.DataValueField = "ProdCode";
        ddlProduct.DataBind();
        ddlProduct.Items.Insert(0, new ListItem("Choose a product", "%"));
    }

    #endregion

    #region Page Setting

    private void SetForm()
    {
        string group = "%";

        QueryManager.GetUserGroupStatusAsync(group, 1);
        QueryManager.GetUserStatusGroupAsync(CurrentUser.UserName);
        QueryManager.GetAllShipTypesAsync(2);
        QueryManager.GetAllCountrysAsync(3);
        QueryManager.GetGatewayListAsync(4);
        WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value);

        ddlProduct.DataBind();
        SetDay();
        SetMonth();
        SetWeek();
        SetYear();
        SetupRemark();

        ddlfDay.Enabled = false;
        ddlfMth.Enabled = false;
        ddlfYear.Enabled = false;

        ddltDay.Enabled = false;
        ddltMth.Enabled = false;
        ddltYear.Enabled = false;

        pButton.Visible = false;
        pControl.Visible = false;

        chkDateRange.Attributes.Add("onclick", "InverseControl()");

        //CHECK DEPARTMENTID FOR LP / WP FINANCE USER
        string departmentID = getUserDepartment();

        if (departmentID == "AVC" || departmentID == "AVR")
        {
            this.ddlCountry.SelectedValue = "I4 ";
            this.ddlCountry.Enabled = false;

            this.ddlStatus.SelectedValue = "21";
            //this.ddlStatus.Enabled = false;
        }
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

        ddlYear.SelectedIndex = 0;
        ddlfYear.SelectedValue = DateTime.Today.Year.ToString();
        ddltYear.SelectedValue = DateTime.Today.Year.ToString();
    }

    private void SetMonth()
    {
        ddlfMth.SelectedValue = DateTime.Today.Month.ToString();
        ddltMth.SelectedValue = DateTime.Today.Month.ToString();
    }

    private void SetDay()
    {
        int week = GQCalendar.Week;

        for (int i = 1; i <= 31; i++)
        {
            ddlfDay.Items.Add(new ListItem(i.ToString(), i.ToString()));
            ddltDay.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }

        ddlfDay.SelectedValue = DateTime.Today.Day.ToString();
        ddltDay.SelectedValue = DateTime.Today.Day.ToString();
    }

    private void SetWeek()
    {
        int week = GQCalendar.Week;

        for (int i = 1; i <= 53; i++)
        {
            ddlWeek.Items.Add(i.ToString());
        }

        this.ddlWeek.Items.Add(new ListItem("99", "99"));
        this.ddlWeek.Items.Insert(0, new ListItem("Choose a week", "%"));
        this.ddlWeek.SelectedIndex = 0;
    }

    private void SetupRemark()
    {
        ddlRemarks.Items.Add("");
        ddlRemarks.Items.Add("Advance Pick Up");
        ddlRemarks.Items.Add("Advance Shipment");
        ddlRemarks.Items.Add("Charge Back");
        ddlRemarks.Items.Add("Duplicate Transaction");
        ddlRemarks.Items.Add("From OP to PP");
        ddlRemarks.Items.Add("Put on hold by RNF");
        ddlRemarks.Items.Add("Refund");
        ddlRemarks.Items.Add("Return draft");
        ddlRemarks.Items.Add("Others");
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
                _qndbproxy.wsGetProductSupplimentListCompleted += new QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventHandler(_qndbproxy_wsGetProductSupplimentListCompleted);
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

    #region Utility
    private object _syncRoot = new object();
    private QI.BLL.SOMS.SOMSWebService _qServer;
    private QI.BLL.SOMS.SOMSWebService QueryManager
    {
        get
        {
            if (this._qServer == null)
            {
                this._qServer = new QI.BLL.SOMS.SOMSWebService();
                this._qServer.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                // lock from here
                lock (_syncRoot)
                {
                    this._qServer.SetPolicy("ClientPolicy");
                }
                // lock to here
                this._qServer.Timeout = 5 * 60 * 1000;
                this._qServer.GetVerificaitonLogCompleted += new QI.BLL.SOMS.GetVerificaitonLogCompletedEventHandler(_qServer_GetVerificaitonLogCompleted);
                this._qServer.GetUserGroupStatusCompleted += new QI.BLL.SOMS.GetUserGroupStatusCompletedEventHandler(_qServer_GetUserGroupStatusCompleted);
                this._qServer.GetUserStatusGroupCompleted += new QI.BLL.SOMS.GetUserStatusGroupCompletedEventHandler(_qServer_GetUserStatusGroupCompleted);
                this._qServer.GetAllCountrysCompleted += new QI.BLL.SOMS.GetAllCountrysCompletedEventHandler(_qServer_GetAllCountrysCompleted);
                this._qServer.GetAllShipTypesCompleted += new QI.BLL.SOMS.GetAllShipTypesCompletedEventHandler(_qServer_GetAllShipTypesCompleted);
                this._qServer.GetGatewayListCompleted += new QI.BLL.SOMS.GetGatewayListCompletedEventHandler(_qServer_GetGetewayListCompleted);
            }
            return this._qServer;
        }
    }

   
    protected string getUserDepartment()
    {
        User users = QI.BLL.WMS.User.GetUserByID(Convert.ToInt32(Globals.LoggedinUserID()));
        string departmentID = users.DepartmentID.ToUpper();
        return departmentID;
    }

    #endregion
}

