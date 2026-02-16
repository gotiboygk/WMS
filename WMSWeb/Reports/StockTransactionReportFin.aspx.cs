using System;
using System.Data;
using System.Data.SqlTypes;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using QI.UI.Admin;
using System.Linq;

public partial class Reports_StockTransactionReport : AdminBasePage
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
                _qndbproxy.wsGetProductSupplimentListCompleted += new QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventHandler(_qndbproxy_wsGetProductSupplimentListCompleted);
                _qndbproxy.wsGetStocksTransactionReportFinCompleted += new QI.BLL.Inventory.wsGetStocksTransactionReportFinCompletedEventHandler(_qndbproxy_wsGetStocksTransactionReportFinCompleted);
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

        if (Session["StocksTransactionFin"] != null)
            Session.Remove("StocksTransactionFin");

        gvStockTransaction.PageSize = MaxPagingSize;
        WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value);
        //aceProduct.ServicePath = System.Configuration.ConfigurationManager.AppSettings["WMSQNDBWebService"];
    }
    #endregion

    #region Button Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
       //var shipno = 0m;
        var prodsuppid = 0L;


        //var orderno = txtOrderNo.Text;
        //var transno = txtTranNo.Text;
        //shipno = Decimal.TryParse(txtShipNo.Text, out shipno) ? shipno : 0m;

        DateTime tmpdate;   
        if (this.txtFromDate.Text.Trim() != "")
        {
            if (!DateTime.TryParseExact(this.txtFromDate.Text.Trim(), "dd/MM/yyyy", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out tmpdate))
            {
                PopupMsg("Invalid Date");
                return;
            }
        }
        else
        {
            PopupMsg("Date is required");
            return;
        }

        var fdate = new DateTime();
        var tdate = new DateTime();
        fdate = DateTime.TryParse(txtFromDate.Text, out fdate) ? fdate.Date : SqlDateTime.MinValue.Value;
        //tdate = DateTime.TryParse(txtToDate.Text, out tdate) ? tdate.Date.AddDays(1) : SqlDateTime.MaxValue.Value;
        tdate = DateTime.TryParse(txtFromDate.Text, out tdate) ? tdate.Date.AddDays(1) : SqlDateTime.MaxValue.Value;
        prodsuppid = Convert.ToInt64(ddlProduct.SelectedValue);

        WMSQNDBServiceProxy.wsGetStocksTransactionReportFinAsync(Globals.LoggedinUserID().Value, prodsuppid, fdate, tdate, 1);
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        var datasource = Session["StocksTransactionFin"] as DataSet;
        if (datasource == null)
            return;

        GridViewExportUtil.Export("Stock Movement Report", gvStockTransaction, datasource, "TransDate");
    }

    #endregion

    #region Grid Events

    protected void gvStockTransaction_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var datasource = Session["StocksTransactionFin"] as DataSet;
        if (datasource == null)
            return;

        gvStockTransaction.PageIndex = e.NewPageIndex;
        gvStockTransaction.DataSource = datasource;
        gvStockTransaction.DataBind();
    }

    protected void gvStockTransaction_DataBound(object sender, EventArgs e)
    {
        GridView_DataBound(sender, e);
    }

    protected void gvStockTransaction_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        var dataRow = e.Row.DataItem as DataRowView;
        var lblOrderType = e.Row.FindControl("lblOrderType") as Label;
        var lblHeaderStatus = e.Row.FindControl("lblHeaderStatus") as Label;       
    }

    protected void gvStockTransaction_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView_RowCommand(sender, e);
    }

    protected void gvStockTransaction_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        GridView_RowCreated(sender, e);
    }
    #endregion

    #region Business Logic Handler

    protected void _qndbproxy_wsGetStocksTransactionReportFinCompleted(object sender, QI.BLL.Inventory.wsGetStocksTransactionReportFinCompletedEventArgs e)
    {
        Session.Add("StocksTransactionFin", e.Result);
        gvStockTransaction.DataSource = e.Result;
        gvStockTransaction.DataBind();
    }

    protected void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
    {
        var item = e.Result;
        ddlProduct.DataSource = item.OrderBy(t => t.ProdCodeName);
        ddlProduct.DataBind();
        ddlProduct.Items.Insert(0, new ListItem("Select ALL", "0"));
    }

    #endregion
}
