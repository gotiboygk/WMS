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
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using QI.WS;
using QI.BLL.WMS;
using QI;
using System.Linq;
using Microsoft.Web.Services3.Security.Tokens;
using QI.UI.Admin;


public partial class Report_StockMovement : AdminBasePageN
{
    #region Page Events

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;

        if (Session["dsStockMovement"] != null)
            Session["dsStockMovement"] = null;

        SetPage();

        //if (!Page.IsPostBack)
        //{
        //    btnExport.Visible = false;

        //    //Product Binding
        //    ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
        //    ddlProductSupplimentProductSupplimentIDList.DataSource = products;
        //    ddlProductSupplimentProductSupplimentIDList.DataBind();
        //    ddlProductCode.DataSource = products;
        //    ddlProductCode.DataBind();

        //    if (Request.QueryString["vikatakavi"] != null)
        //    {
        //        ddlProductSupplimentProductSupplimentIDList.SelectedValue = Request.QueryString["vikatakavi"].ToString();
        //        txtFromDate.Text = new DateTime(1990, 01, 01).ToString("d");
        //        txtToDate.Text = Globals.GetDate().ToString("d");
        //        GetDataFromWebservice(Convert.ToInt64(Request.QueryString["vikatakavi"].ToString()), "1990-01-01", Globals.GetDate().ToString("yyyy-MM-dd"));

        //    }
        //}
        //base.Page_Load(sender, e);
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        SetFormDescription();
    }

    #endregion

    #region Button Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(GetDropDownListValue(ddlProdName)))
            return;

        var prodsuppID = Int64.Parse(GetDropDownListValue(ddlProdName));
        var fdate = string.IsNullOrEmpty(txtFromDate.Text) ? System.Data.SqlTypes.SqlDateTime.MinValue :
            Convert.ToDateTime(txtFromDate.Text).Date;
        var tdate = string.IsNullOrEmpty(txtToDate.Text) ? System.Data.SqlTypes.SqlDateTime.MaxValue :
            Convert.ToDateTime(txtToDate.Text).Date;

        GetDataFromWebservice(prodsuppID, fdate.Value, tdate.Value);

        //if (string.IsNullOrEmpty(txtFromDate))
        //    if (ddlTmp.SelectedValue != "")
        //    {
        //        ListItem lt = ddlTmp.Items.FindByValue("");
        //        if (lt != null)
        //            ddlTmp.Items.Remove(lt)
        //        GetDataFromWebservice(Convert.ToInt64(ddlTmp.SelectedValue), Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd"), Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd"));
        //    }
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        //if (gvwStockMovement.Rows.Count > 0)
        //{
        //    var dsStockMovement = Session["dsStockMovement"] as DataSet;
        //    GridViewExportUtil.Export("Stock Count", dsStockMovement);
        //}


        var dsStockMovement = Session["dsStockMovement"] as DataSet;
        if (dsStockMovement != null && dsStockMovement.Tables.Count > 0)
        {
            DataSet dsExport = new DataSet();
            DataTable dtExport = new DataTable();
            dtExport.Columns.Add("TransactionDate");
            dtExport.Columns.Add("TransactionNo");
            dtExport.Columns.Add("ShipNo");
            dtExport.Columns.Add("FullName");
            dtExport.Columns.Add("ProductDesc");
            dtExport.Columns.Add("ProductID");
            dtExport.Columns.Add("TransactionName");
            dtExport.Columns.Add("Quantity");
            dtExport.Columns.Add("FromLocation");
            dtExport.Columns.Add("ToLocation");
            dtExport.Columns.Add("IsStockTake");
            dtExport.Columns.Add("Remark");
            dtExport.Columns.Add("OrderType");
            dtExport.Columns.Add("OrderNum");
            dtExport.Columns.Add("ItemNo");

            foreach (DataRow dr in dsStockMovement.Tables[0].Rows)
            {
                var transdate = dr.Field<DateTime>("TransactionDate");
                var transno = dr.Field<string>("TransactionNo");                
                var shipno = dr.Field<decimal?>("ShipNo");
                var fullname = dr.Field<string>("FullName");
                var proddesc = dr.Field<string>("ProductDesc");
                var prodid = dr.Field<string>("ProductID");
                var transname = dr.Field<string>("TransactionName");
                var quantity = dr.Field<int>("Quantity");
                var fromlocation = dr.Field<string>("FromLocation");
                var tolocation = dr.Field<string>("ToLocation");
                var isStockTake = dr.Field<int?>("IsStockTake");
                var remark = dr.Field<string>("Remark");
                var orderType = dr.Field<string>("OrderType");
                var orderNum = dr.Field<string>("OrderNum");
                var itemNo = dr.Field<int?>("ItemNo");

                var stocktakeflag = isStockTake.HasValue ? isStockTake.Value : 0;

                dtExport.Rows.Add(new object[]
                {
                    //transdate, transno, fullname, proddesc, prodid, transname, quantity, fromlocation, tolocation, stocktakeflag == 0? "No" : "Yes",remark
                    transdate, transno, shipno, fullname, proddesc, prodid, transname, quantity, fromlocation, tolocation, stocktakeflag == 0? "No" : "Yes",remark, orderType, orderNum, itemNo
                });
            }

            dsExport.Tables.Add(dtExport);
            GridViewExportUtil.Export("Stock Count", dsExport);
        }
    }

    #endregion

    #region Grid Events

    protected void gvwUser_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvwUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvwUser_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    protected void gvwStockMovement_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            var datarow = e.Row.DataItem as DataRowView;
            var ckbStockTake = e.Row.FindControl("ckbStockTake") as CheckBox;

            var stocktake = datarow.Row.Field<int?>("IsStockTake");
            ckbStockTake.Checked = stocktake.HasValue && stocktake == 1;
        }
    }

    #endregion

    #region Business Logic Handler

    private void GetDataFromWebservice(long prodsuppid, DateTime fdate, DateTime tdate)
    {
        var dsStockMovement = WMSQNDBServiceProxy.wsGetWMSStockMovement(Globals.LoggedinUserID().Value, WarehouseSuppID, prodsuppid, fdate, tdate);

        if (dsStockMovement == null)
            return;

        Session["dsStockMovement"] = dsStockMovement;
        gvwStockMovement.DataSource = dsStockMovement;
        gvwStockMovement.DataBind();
        //if (ds != null)
        //{
        //    if (ds.Tables.Count > 0)
        //        btnExport.Visible = ds.Tables[0].Rows.Count != 0;
        //}
    }

    private void InitialProdDropDown(QI.BLL.Inventory.ProductInfo[] items)
    {
        ddlProdName.DataSource = items;
        ddlProdName.DataTextField = "ProdName";
        ddlProdName.DataValueField = "ProdSuppID";
        ddlProdName.DataBind();

        ddlProdCode.DataSource = items.OrderBy(t => t.ProdCode);
        ddlProdCode.DataTextField = "ProdCode";
        ddlProdCode.DataValueField = "ProdSuppID";
        ddlProdCode.DataBind();

        ddlProdName.Items.Insert(0, new ListItem("--Search By Product Name--", ""));
        ddlProdCode.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
    }

    private void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
    {
        if (e.Result.Count() > 0)
        {
            InitialProdDropDown(e.Result);
            Page.Cache.Insert("ProductList", e.Result);
        }
    }

    #endregion

    #region Form Setting

    private void SetPage()
    {
        if (Page.IsPostBack)
            return;

        //Get product dropdown list
        if (Page.Cache["ProductList"] == null)
            InitialProdDropDown(WMSQNDBServiceProxy.wsGetProductSupplimentList(Globals.LoggedinUserID().Value));
        else
            InitialProdDropDown((QI.BLL.Inventory.ProductInfo[])Page.Cache["ProductList"]);
    }

    private void SetFormDescription()
    {

    }

    private void GetDataFromWebservice(long prodsuppID, string from, string to)
    {
        DataSet ds = WMSQNDBServiceProxy.wsGetWMSStockMovement(Globals.LoggedinUserID().Value, WarehouseSuppID, prodsuppID,
            Convert.ToDateTime(txtFromDate.Text), Convert.ToDateTime(txtToDate.Text));

        if (ds != null)
        {
            if (ds.Tables.Count > 0)
                btnExport.Visible = ds.Tables[0].Rows.Count != 0;
        }

        gvwStockMovement.DataSource = ds;
        gvwStockMovement.DataBind();
    }

    #endregion

    //#region Utility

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

    //// Added for CustKit by Paul on 20101203
    //protected static WMSService WMSServiceProxy
    //{
    //    get
    //    {
    //        WMSService proxy = null;

    //        if (HttpContext.Current.User.Identity.IsAuthenticated)
    //        {
    //            if (HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name] != null)
    //            {
    //                proxy = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
    //            }
    //            else
    //                HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
    //        }
    //        else
    //            HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");

    //        return proxy;
    //    }
    //}

    //private QI.BLL.Inventory.WMSQNDBService _qndbproxy;
    //private QI.BLL.Inventory.WMSQNDBService WMSQNDBServiceProxy
    //{
    //    get
    //    {
    //        if (_qndbproxy == null)
    //        {
    //            _qndbproxy = new QI.BLL.Inventory.WMSQNDBService();
    //            _qndbproxy.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
    //            _qndbproxy.SetPolicy("ClientPolicy");
    //            _qndbproxy.wsGetProductSupplimentListCompleted += new QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventHandler(_qndbproxy_wsGetProductSupplimentListCompleted);
    //            _qndbproxy.wsProcessRepOfficeCompleted += new QI.BLL.Inventory.wsProcessRepOfficeCompletedEventHandler(_qndbproxy_wsProcessRepOfficeCompleted);
    //        }
    //        return _qndbproxy;
    //    }
    //}

    //private string wsError(string errorcode)
    //{
    //    switch (errorcode)
    //    {
    //        case "100":
    //            return "Invalid Password";
    //        case "101":
    //            return "Invalid Warehouse";
    //        case "102":
    //            return "Invalid UserID";
    //        case "103":
    //            return "Invalid ShipStatus";
    //        case "104":
    //            return "Invalid ShipNo";
    //        case "105":
    //            return "No record found";
    //        case "106":
    //            return "Invalid TCType";
    //        case "107":
    //            return "Not Enough Stock";
    //        case "110":
    //            return "Webservice Error";
    //        default:
    //            return "Successful";
    //    }
    //}

    //#endregion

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
}
