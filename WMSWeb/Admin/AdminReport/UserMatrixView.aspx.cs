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

public partial class Admin_AdminReport_UserMatrixView : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            var userList = QI.BLL.WMS.User.GetUsers();
            var moduleList = Module.GetModules();
            var warehouseList = WarehouseSuppliment.GetWarehouseSuppliments();
            var departmentList = somsService.GetAllUserDepartment();
            
            this.ddlUserID.DataSource = userList.OrderBy(a => a.UserName);
            this.ddlUserID.DataBind();
            this.ddlUserID.Items.Insert(0, new ListItem("--Select a username--", "0"));

            this.ddlUser.DataSource = userList.OrderBy(a => a.FullName);
            this.ddlUser.DataBind();
            this.ddlUser.Items.Insert(0, new ListItem("--Select a fullname--", "0"));

            this.ddlModule.DataSource = moduleList;
            this.ddlModule.DataBind();
            this.ddlModule.Items.Insert(0, new ListItem("--Select--", "0"));

            this.ddlDepartmentID.DataSource = departmentList;
            this.ddlDepartmentID.DataBind();
            this.ddlDepartmentID.Items.Insert(0, new ListItem("--Select--", ""));

            this.ddlWarehouse.DataSource = warehouseList;
            this.ddlWarehouse.DataBind();
            this.ddlWarehouse.Items.Insert(0, new ListItem("--Select--", "0"));
        }
    }
    protected void btnExport_Click(object sender, EventArgs e)
    {
        DataSet ds = (DataSet)Session["UserMatrix"];
        GridViewExportUtil.Export("UserMatrixReport", ds);
    }
    
    protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (this.gvwUserMatrix.Rows.Count != 0)
        {
            this.gvwUserMatrix.PageSize = Convert.ToInt32(((DropDownList)sender).SelectedValue);

            var datasource = Session["UserMatrix"];

            if (datasource != null)
            {
                this.gvwUserMatrix.DataSource = datasource;
                this.gvwUserMatrix.DataBind();
            }
        }
    }
   
    private void prepareResult(bool SearchAll)
    {
        DataSet ds = new DataSet();
        ds = SearchUserMatrix(SearchAll);

        this.gvwUserMatrix.PageSize = Convert.ToInt32(this.ddlItemsPerPage.SelectedValue);
        this.gvwUserMatrix.DataSource = (DataSet)Session["UserMatrix"]; //result;
        this.gvwUserMatrix.PageIndex = 0;
        this.gvwUserMatrix.DataBind();
        this.gvwUserMatrix.Visible = true;
    }

    private DataSet SearchUserMatrix(bool SearchAll)
    {
        try
        {
            int userID = Convert.ToInt32(this.ddlUser.SelectedValue);
            int moduleID = Convert.ToInt32(this.ddlModule.SelectedValue);
            int warehouseSuppID = Convert.ToInt32(this.ddlWarehouse.SelectedValue);
            int excludeIT = Convert.ToInt32(this.ddlExcludeIT.SelectedValue);
            string departmentID = this.ddlDepartmentID.SelectedValue.ToString();
            string status = this.ddlStatus.SelectedValue.ToString();

            if (SearchAll)
            {
                userID = 0;
                moduleID = 0;
                warehouseSuppID = 0;
                departmentID = "";
            }

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            DataSet resultDS = somsService.GetUserMatrix(userID, moduleID, warehouseSuppID, excludeIT, departmentID, status);
            Session["UserMatrix"] = resultDS;

            int RowCount = resultDS.Tables[0].Rows.Count;
            lblTotalRecords.Text = "Total record(s): " + RowCount.ToString("N0");

            return resultDS;
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "AdminReport-UserMatrix: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
            return new DataSet();
        }
    }

    protected void gvwUserMatrix_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwUserMatrix_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.gvwUserMatrix.PageIndex = e.NewPageIndex;
        this.gvwUserMatrix.DataSource = Session["UserMatrix"];
        this.gvwUserMatrix.DataBind();
    }
    protected void gvwUserMatrix_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwUserMatrix_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.prepareResult(false);
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.ddlExcludeIT.SelectedIndex = 0;
        this.ddlStatus.SelectedIndex = 0;
        this.ddlUser.SelectedIndex = 0;
        this.ddlUserID.SelectedIndex = 0;
        this.ddlModule.SelectedIndex = 0;
        this.ddlDepartmentID.SelectedIndex = 0;
        this.ddlWarehouse.SelectedIndex = 0;
        this.ddlItemsPerPage.SelectedIndex = 0;

        lblTotalRecords.Text = "";

        this.gvwUserMatrix.DataSource = null;
        this.gvwUserMatrix.DataBind();
        this.gvwUserMatrix.Visible = false;

    }
    protected void gvwUserMatrix_Sorting(object sender, GridViewSortEventArgs e)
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

        DataSet datasource = (DataSet)Session["UserMatrix"];

        DataView sortedView = new DataView(datasource.Tables[0]);
        sortedView.Sort = e.SortExpression + " " + sortingDirection;

        this.gvwUserMatrix.PageIndex = 0;
        this.gvwUserMatrix.DataSource = sortedView;
        this.gvwUserMatrix.DataBind();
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
