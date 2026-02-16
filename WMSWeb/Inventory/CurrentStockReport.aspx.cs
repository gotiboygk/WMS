using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using QI.UI.Admin;

public partial class Inventory_CurrentStockReport : AdminBasePage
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
                _qndbproxy.wsGetCurrentStockReportCompleted += new QI.BLL.Inventory.wsGetCurrentStockReportCompletedEventHandler(_qndbproxy_wsGetCurrentStockReportCompleted);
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

        if (Session["CurrentStockReport"] != null)
            Session.Remove("CurrentStockReport");

        WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value, 1);
        //aceProduct.ServiceMethod = "GetCompletionList";
        //aceProduct.ServicePath = System.Configuration.ConfigurationManager.AppSettings["WMSQNDBWebService"];
    }

    #endregion

    #region Button Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        var prodsuppid = ddlProduct.SelectedValue == "0" ? (long?)null : Convert.ToInt64(ddlProduct.SelectedValue);
        WMSQNDBServiceProxy.wsGetCurrentStockReportAsync(Globals.LoggedinUserID().Value, CurrentWarehouseID, txtBatchNo.Text, txtLotNo.Text, prodsuppid, 1);

        //var result = WMSQNDBServiceProxy.wsGetCurrentStockReport(Globals.LoggedinUserID().Value, CurrentWarehouseID, prodsuppid);
        //Session.Add("CurrentStockReport", result);
        //gvResult.DataSource = result;
        //gvResult.DataBind();
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        var datasource = Session["CurrentStockReport"] as DataSet;
        if (datasource == null)
            return;

        GridViewExportUtil.Export("Current Stock Report", datasource);
    }

    #endregion

    #region Grid Events

    protected void gvResult_DataBound(object sender, EventArgs e)
    {
        GridView_DataBound(sender, e);
    }

    protected void gvResult_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView_RowCommand(sender, e);
    }

    protected void gvResult_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        GridView_RowCreated(sender, e);
    }
    #endregion

    #region Business Logic Handler

    protected void _qndbproxy_wsGetCurrentStockReportCompleted(object sender, QI.BLL.Inventory.wsGetCurrentStockReportCompletedEventArgs e)
    {
        Session.Add("CurrentStockReport", e.Result);
        gvResult.DataSource = e.Result;
        gvResult.DataBind();
    }


    protected void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
    {
        var item = e.Result;
        ddlProduct.DataSource = item.OrderBy(t => t.ProdCodeName);
        ddlProduct.DataBind();
        ddlProduct.Items.Insert(0, new ListItem("All Product", "0"));
    }

    #endregion
}
