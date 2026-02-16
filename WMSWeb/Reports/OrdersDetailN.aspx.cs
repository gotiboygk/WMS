using QI;
using QI.UI.Admin;
using System;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.Linq;
using System.Data.SqlTypes;
using System.Web.UI.WebControls;
using Microsoft.Web.Services3.Security.Tokens;

public partial class Reports_OrdersDetailN : AdminBasePage
{
    #region Private Members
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
                _qndbproxy.wsGetTransactionHistoryCompleted += new QI.BLL.Inventory.wsGetTransactionHistoryCompletedEventHandler(_qndbproxy_wsGetTransactionHistoryCompleted);
            }
            return _qndbproxy;
        }
    }
    #endregion

    #region Page Load Events
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;

        if (Session["TransactionHistory"] != null)
            Session.Remove("TransactionHistory");
    }
    #endregion

    #region Button Events
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        int ordertype = 0;
        decimal shipno = 0m;
        DateTime fdate = new DateTime();
        DateTime tdate = new DateTime();

        var irid = txtIRID.Text.Trim();
        var qndbOrderNo = txtOrderNo.Text.Trim();
        var tranNo = txtTransNo.Text.Trim();
        var batchno = txtBatchNo.Text.Trim();

        ordertype = Int32.TryParse(ddlPOType.SelectedValue, out ordertype) ? ordertype : 0;
        shipno = Decimal.TryParse(txtShipNo.Text, out shipno) ? shipno : 0m;
        fdate = DateTime.TryParse(txtFromDate.Text, out fdate) ? fdate.Date : SqlDateTime.MinValue.Value;
        tdate = DateTime.TryParse(txtToDate.Text, out tdate) ? tdate.Date.AddDays(1) : SqlDateTime.MaxValue.Value;

        WMSQNDBServiceProxy.wsGetTransactionHistoryAsync(Globals.LoggedinUserID().Value, CurrentWarehouseID, shipno, irid, qndbOrderNo, tranNo, batchno, ordertype,
            fdate, tdate);
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        var datasource = Session["TransactionHistory"] as DataSet;
        if (datasource == null)
            return;

        GridViewExportUtil.Export("Transaction History", datasource);
    }

    #endregion

    #region Grid Events

    protected void gvGrid_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
    {
        var datasource = Session["TransactionHistory"] as DataSet;
        if (datasource == null)
            return;

        gvGrid.PageIndex = e.NewPageIndex;
        gvGrid.DataSource = datasource;
        gvGrid.DataBind();
    }

    protected void gvGrid_DataBound(object sender, EventArgs e)
    {
        GridView_DataBound(sender, e);
    }

    protected void gvGrid_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        var dataRow = e.Row.DataItem as DataRowView;
        var lblOrderType = e.Row.FindControl("lblOrderType") as Label;
        var lblLineStatus = e.Row.FindControl("lblLineStatus") as Label;
        var lblIsDeleted = e.Row.FindControl("lblIsDelete") as Label;

        if (dataRow.Row.Field<string>("IsDeleted") == "Y")
        {
            lblIsDeleted.Text = "Yes";
        }
        else
        {
            lblIsDeleted.Text = "No";
        }

        if (ddlPOType.SelectedValue != "1" && ddlPOType.SelectedValue != "11" && ddlPOType.SelectedValue != "17" && ddlPOType.SelectedValue != "18")
        {
            gvGrid.Columns[16].Visible = false;
            gvGrid.Columns[17].Visible = false;
            lblLineStatus.Text = dataRow.Row.Field<string>("LineStatus");
        }
        else 
        {
            lblLineStatus.Text = dataRow.Row.Field<string>("LineStatus");
        }

        //lblOrderType.Text = Enum.GetName(typeof(OrderType), dataRow.Row.Field<int>("OrderType"));
        switch (dataRow.Row.Field<int>("OrderType"))
        {
            case 1:
                lblOrderType.Text = "Normal PO";
                break;
            case 2:
                lblOrderType.Text = "Normal SO";
                break;
            case 7:
                lblOrderType.Text = "Rep Off pickup";
                break;
            case 8:
                lblOrderType.Text = "Stockiest Pickup";
                break;
            case 11:
                lblOrderType.Text = "WMS PO";
                break;
            case 14:
                lblOrderType.Text = "Stock Transfer Out";
                break;
            case 17:
                lblOrderType.Text = "SubContract POs";
                break;
            case 18:
                lblOrderType.Text = "Return POs";
                break;
            case 19:
                lblOrderType.Text = "Stock Receive W/O Refs";
                break;
            case 20:
                lblOrderType.Text = "Stock Scrapping";
                break;
            case 22:
                lblOrderType.Text = "Free Of Charge";
                break;
            case 24:
                lblOrderType.Text = "Employee Order SO";
                break;
            case 25:
                lblOrderType.Text = "Intercompany SO";
                break;
            case 36:
                lblOrderType.Text = "Non Estore Sales";
                break;
            case 38:
                lblOrderType.Text = "Lost In Transit";
                break;
            default:
                lblOrderType.Text = Enum.GetName(typeof(OrderType), dataRow.Row.Field<int>("OrderType"));
                break;
        }        
    }

    protected void gvGrid_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView_RowCommand(sender, e);
    }

    protected void gvGrid_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        GridView_RowCreated(sender, e);
    }
    #endregion

    #region Business Logic Handler
    void _qndbproxy_wsGetTransactionHistoryCompleted(object sender, QI.BLL.Inventory.wsGetTransactionHistoryCompletedEventArgs e)
    {
            Session.Add("TransactionHistory", e.Result);
            gvGrid.DataSource = e.Result;
            gvGrid.DataBind();
    }
    #endregion
}
