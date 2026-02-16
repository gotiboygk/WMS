using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QI;
using QI.UI.Admin;
using Microsoft.Web.Services3.Security.Tokens;
using System.Data;
using QI.BLL.WMS;

public partial class Admin_AdminReport_ProductMatrixView : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            var qndb = new QI.BLL.Inventory.WMSQNDBService();
            qndb.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            qndb.SetPolicy("ClientPolicy");
            qndb.Timeout = 5 * 60 * 1000;

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;


            var productList = qndb.wsGetProductSupplimentList(100);
            var categoryList = somsService.GetAllProductCategory();


            this.ddlProduct.DataSource = productList.OrderBy(a => a.ProdCode);
            this.ddlProduct.DataBind();
            this.ddlProduct.Items.Insert(0, new ListItem("--Select a product id--", ""));

            this.ddlProductName.DataSource = productList.OrderBy(a => a.ProdName);
            this.ddlProductName.DataBind();
            this.ddlProductName.Items.Insert(0, new ListItem("--Select a product name--", ""));

            this.ddlProductCategory.DataSource = categoryList;
            this.ddlProductCategory.DataBind();
            this.ddlProductCategory.Items.Insert(0, new ListItem("--Select--", "0"));

        }
    }
    protected void btnExport_Click(object sender, EventArgs e)
    {
        DataSet ds = (DataSet)Session["ProductMatrix"];
        GridViewExportUtil.Export("ProductMatrixReport", ds);
    }

    protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (this.gvwProductMatrix.Rows.Count != 0)
        {
            this.gvwProductMatrix.PageSize = Convert.ToInt32(((DropDownList)sender).SelectedValue);

            var datasource = Session["ProductMatrix"];

            if (datasource != null)
            {
                this.gvwProductMatrix.DataSource = datasource;
                this.gvwProductMatrix.DataBind();
            }
        }
    }

    protected void gvwProductMatrix_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwProductMatrix_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.gvwProductMatrix.PageIndex = e.NewPageIndex;
        this.gvwProductMatrix.DataSource = Session["ProductMatrix"];
        this.gvwProductMatrix.DataBind();
    }
    protected void gvwProductMatrix_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwProductMatrix_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    private void prepareResult(bool SearchAll)
    {
        DataSet ds = new DataSet();
        ds = SearchProductMatrix(SearchAll);

        this.gvwProductMatrix.PageSize = Convert.ToInt32(this.ddlItemsPerPage.SelectedValue);
        this.gvwProductMatrix.DataSource = (DataSet)Session["ProductMatrix"]; //result;
        this.gvwProductMatrix.PageIndex = 0;
        this.gvwProductMatrix.DataBind();
        this.gvwProductMatrix.Visible = true;
    }

    private DataSet SearchProductMatrix(bool SearchAll)
    {
        try
        {
            string productID = this.ddlProduct.SelectedValue;
            int categoryID = Convert.ToInt32(this.ddlProductCategory.SelectedValue);

            if (SearchAll)
            {
                productID = "";
                categoryID = 0;
            }

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            DataSet resultDS = somsService.GetProductMatrix(productID, categoryID);
            Session["ProductMatrix"] = resultDS;

            int RowCount = resultDS.Tables[0].Rows.Count;
            lblTotalRecords.Text = "Total record(s): " + RowCount.ToString("N0");

            return resultDS;
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "AdminReport-ProductMatrix: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
            return new DataSet();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.prepareResult(false);
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ddlItemsPerPage.SelectedIndex = 0;
        ddlProduct.SelectedIndex = 0;
        ddlProductName.SelectedIndex = 0;
        ddlProductCategory.SelectedIndex = 0;

        lblTotalRecords.Text = "";

        this.gvwProductMatrix.DataSource = null;
        this.gvwProductMatrix.DataBind();
        this.gvwProductMatrix.Visible = false;
    }
    protected void gvwProductMatrix_Sorting(object sender, GridViewSortEventArgs e)
    {
        string sortingDirection = string.Empty;
        if (dir == SortDirection.Ascending)
        {
            dir = SortDirection.Descending;
            sortingDirection = "Desc";
        }
        else
        {
            dir = SortDirection.Ascending;
            sortingDirection = "Asc";
        }

        DataSet datasource = (DataSet)Session["ProductMatrix"];

        DataView sortedView = new DataView(datasource.Tables[0]);
        sortedView.Sort = e.SortExpression + " " + sortingDirection;

        this.gvwProductMatrix.PageIndex = 0;
        this.gvwProductMatrix.DataSource = sortedView;
        this.gvwProductMatrix.DataBind();
        
    }

    public SortDirection dir
    {
        get
        {
            if (ViewState["dirState"] == null)
            {
                ViewState["dirState"] = SortDirection.Ascending;
            }
            return (SortDirection)ViewState["dirState"];
        }
        set
        {
            ViewState["dirState"] = value;
        }
    }
}
