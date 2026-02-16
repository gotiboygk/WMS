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

public partial class RepOffice_ViewRepOfficeOutgoing : AdminBasePage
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

    #region Page Events

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;

        var warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(this.CurrentWarehouseID));
        WMSQNDBServiceProxy.wsGetRSIDNoAsync(Globals.LoggedinUserID().Value, warehouse.WarehouseID.Value, 1);

        gvGrid.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["MaxPagingSize"]);
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        SetForm();
    }

    #endregion

    #region Button Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        DateTime? date = null;

        if (!string.IsNullOrEmpty(txtCreateDate.Text))
            date = Convert.ToDateTime(txtCreateDate.Text);

        WMSQNDBServiceProxy.wsGetOutgoingSlipViewAsync(Globals.LoggedinUserID().Value, Warehouse.WarehouseID.Value, 
            GetDropDownListValue(ddlRSIDNo), txtIRID.Text.Trim(), date, 2);
    }

    #endregion

    #region Grid Events

    protected void gvGrid_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        GridView_RowCreated(sender, e);
    }

    protected void gvGrid_DataBound(object sender, EventArgs e)
    {
        GridView_DataBound(sender, e);
    }

    protected void gvGrid_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView_RowCommand(sender, e);
    }

    protected void gvGrid_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        var datarow = e.Row.DataItem as DataRowView;
        var lblView = e.Row.FindControl("lblView") as Label;

        var orderline = OrderLine.GetOrderLineByShipNo(datarow.Row.Field<decimal>("ShipNo"), null, Convert.ToInt32(QI.OrderType.RepOfficeOutgoing), null, this.CurrentWarehouseID);
        if (orderline == null)
            lblView.Visible = false;

        lblView.Attributes.Add("onclick", @"parent.GetParentModelPopup1('Outgoing Slip','<iframe src=\'RepOffice/OutgoingSlip.aspx?vikatakavi="
            + GetShipNoListByRISNO(datarow.Row.Field<string>("RSIDNo"))
            + @"\' width=\'100%\' height=\'500px\' title=\'Outgoing Slip\' ></iframe>');");
    }

    protected void gvGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var dataset = Session["GetOutgoingSlipView"] as DataSet;
        if (dataset == null)
            return;

        gvGrid.PageIndex = e.NewPageIndex;
        gvGrid.DataSource = dataset;
        gvGrid.DataBind();
    }

    #endregion

    #region Business Logic Handler

    void WMSQNDBServiceProxy_wsGetOutgoingSlipViewCompleted(object sender, QI.BLL.Inventory.wsGetOutgoingSlipViewCompletedEventArgs e)
    {
        Session.Add("GetOutgoingSlipView", e.Result);
        gvGrid.DataSource = e.Result;
        gvGrid.DataBind();
    }

    void WMSQNDBServiceProxy_wsGetRSIDNoCompleted(object sender, QI.BLL.Inventory.wsGetRSIDNoCompletedEventArgs e)
    {
        ddlRSIDNo.DataSource = e.Result;
        ddlRSIDNo.DataTextField = "RSIDNo";
        ddlRSIDNo.DataValueField = "RSIDNo";
        ddlRSIDNo.DataBind();

        ddlRSIDNo.Items.Insert(0, new ListItem("", ""));
    }

    string GetShipNoListByRISNO(string rsidNo)
    {
        var dataset = Session["GetOutgoingSlipView"] as DataSet;
        if (dataset == null)
            return string.Empty;

        var strReturn = string.Empty;
        var result = dataset.Tables[0].AsEnumerable().Where(t => t.Field<string>("RSIDNo") == rsidNo).Select(t => t.Field<decimal>("ShipNo"));

        foreach (var item in result)
        {
            strReturn += string.IsNullOrEmpty(strReturn) ? item.ToString() : "," + item.ToString();
        }

        return strReturn;
    }

    #endregion

    #region Form Setting

    private void SetForm()
    {
        ltlCreateDate.Text = "Created Date";
        ltlIRID.Text = "IRID";
        ltlRSIDNo.Text = "ORS No";
        btnSearch.Text = "Search";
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
                _qndbproxy.wsGetRSIDNoCompleted += new QI.BLL.Inventory.wsGetRSIDNoCompletedEventHandler(WMSQNDBServiceProxy_wsGetRSIDNoCompleted);
                _qndbproxy.wsGetOutgoingSlipViewCompleted += new QI.BLL.Inventory.wsGetOutgoingSlipViewCompletedEventHandler(WMSQNDBServiceProxy_wsGetOutgoingSlipViewCompleted);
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
