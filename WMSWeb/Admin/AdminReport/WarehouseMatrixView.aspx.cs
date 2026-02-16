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


public partial class Admin_AdminReport_WarehouseMatrixView : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;


            var countryList = somsService.GetAllCountrys();
            var categoryList = somsService.GetAllProductCategory();
            var warehouseList = WarehouseSuppliment.GetWarehouseSuppliments();

            this.ddlCountry.DataSource = countryList;
            this.ddlCountry.DataBind();
            this.ddlCountry.Items.Insert(0, new ListItem("--Select--", "0"));

            this.ddlProductCategory.DataSource = categoryList;
            this.ddlProductCategory.DataBind();
            this.ddlProductCategory.Items.Insert(0, new ListItem("--Select--", "0"));

            this.ddlWarehouse.DataSource = warehouseList;
            this.ddlWarehouse.DataBind();
            this.ddlWarehouse.Items.Insert(0, new ListItem("--Select--", "0"));
        }
    }
    protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (this.gvwWarehouseMatrix.Rows.Count != 0)
        {
            this.gvwWarehouseMatrix.PageSize = Convert.ToInt32(((DropDownList)sender).SelectedValue);

            var datasource = Session["WarehouseMatrix"];

            if (datasource != null)
            {
                this.gvwWarehouseMatrix.DataSource = datasource;
                this.gvwWarehouseMatrix.DataBind();
            }
        }
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        DataSet ds = (DataSet)Session["WarehouseMatrix"];
        ds.Tables[0].Columns.Remove("CountryCode");
        ds.Tables[0].Columns.Remove("CategoryID");

        GridViewExportUtil.Export("WarehouseMatrixReport", ds);
    }
    
    protected void gvwWarehouseMatrix_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwWarehouseMatrix_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.gvwWarehouseMatrix.PageIndex = e.NewPageIndex;
        this.gvwWarehouseMatrix.DataSource = Session["WarehouseMatrix"];
        this.gvwWarehouseMatrix.DataBind();
    }
    protected void gvwWarehouseMatrix_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwWarehouseMatrix_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    private void prepareResult(bool SearchAll)
    {
        DataSet ds = new DataSet();
        ds = SearchWarehouseMatrix(SearchAll);

        this.gvwWarehouseMatrix.PageSize = Convert.ToInt32(this.ddlItemsPerPage.SelectedValue);
        this.gvwWarehouseMatrix.DataSource = (DataSet)Session["WarehouseMatrix"]; //result;
        this.gvwWarehouseMatrix.PageIndex = 0;
        this.gvwWarehouseMatrix.DataBind();
        this.gvwWarehouseMatrix.Visible = true;
    }

    private DataSet SearchWarehouseMatrix(bool SearchAll)
    {
        try
        {
            string countryID = this.ddlCountry.SelectedValue.ToString();
            int categoryID = Convert.ToInt32(this.ddlProductCategory.SelectedValue);
            int warehouseSuppID = Convert.ToInt32(this.ddlWarehouse.SelectedValue);

            if (SearchAll)
            {
                countryID = "0";
                categoryID = 0;
                warehouseSuppID = 0;
            }

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            DataSet resultDS = somsService.GetWarehouseMatrix(countryID, categoryID, warehouseSuppID);
            Session["WarehouseMatrix"] = resultDS;

            int RowCount = resultDS.Tables[0].Rows.Count;
            lblTotalRecords.Text = "Total record(s): " + RowCount.ToString("N0");

            return resultDS;
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "AdminReport-WarehouseMatrix: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
            return new DataSet();
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ddlItemsPerPage.SelectedIndex = 0;
        ddlCountry.SelectedIndex = 0;
        ddlProductCategory.SelectedIndex = 0;
        ddlWarehouse.SelectedIndex = 0;

        lblTotalRecords.Text = "";

        this.gvwWarehouseMatrix.DataSource = null;
        this.gvwWarehouseMatrix.DataBind();
        this.gvwWarehouseMatrix.Visible = false;
    }
    protected void gvwWarehouseMatrix_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkCategoryDesc = (LinkButton)e.Row.FindControl("lnkCategoryDesc");
            Label lblCategoryID = (Label)e.Row.FindControl("lblCategoryID");

            lnkCategoryDesc.OnClientClick = "javascript:window.open('WarehouseMatrixProduct.aspx?ReportsCategoryID=" + lblCategoryID.Text + "', '','scrollbars=1,resizable=1, width=1000, height=500');";
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.prepareResult(false);
    }
    protected void gvwWarehouseMatrix_Sorting(object sender, GridViewSortEventArgs e)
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

        DataSet datasource = (DataSet)Session["WarehouseMatrix"];

        DataView sortedView = new DataView(datasource.Tables[0]);
        sortedView.Sort = e.SortExpression + " " + sortingDirection;

        this.gvwWarehouseMatrix.PageIndex = 0;
        this.gvwWarehouseMatrix.DataSource = sortedView;
        this.gvwWarehouseMatrix.DataBind();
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
