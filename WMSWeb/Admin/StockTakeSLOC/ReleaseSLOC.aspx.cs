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
using QI.UI.Admin;
using QI;
using Microsoft.Web.Services3.Security.Tokens;
using System.Data.OleDb;
using QI.BLL.WMS;

public partial class Admin_StockTakeSLOC_ReleaseSLOC : AdminBasePage
{
    //public delegate void PageSizeChangeHandler(object s, PageSizeChangeEventArgs e);
    //public event PageSizeChangeHandler OnPageSizeChanged;

    //public class PageSizeChangeEventArgs : System.EventArgs
    //{
    //    public int NewPageSize;
    //    public PageSizeChangeEventArgs(int pNewPageSize)
    //    {
    //        NewPageSize = pNewPageSize;
    //    }
    //}

    protected void Page_Load(object sender, EventArgs e)
    {        
        if (!IsPostBack)
        {
            GetDefaultSlocType();
            AllInactiveUsersDropDownLists();
        }
        
        //btnRelease.Visible = this.IsInRole(Modules.ReleaseSLOC, AccessLevel.WriteAccess);
    }



    private void GetDefaultSlocType()
    {
        string defaultsloctype = ddlTypeOfWarehouse.SelectedValue;
        var somsService = new QI.BLL.SOMS.SOMSWebService();

        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;

        DataSet resultDS = somsService.GetActiveWarehouseByType(defaultsloctype);

        ddlAllActiveWarehouse.DataSource = resultDS;
        ddlAllActiveWarehouse.DataTextField = "Description";
        ddlAllActiveWarehouse.DataValueField = "WarehouseSupplID";
        ddlAllActiveWarehouse.DataBind();
        ddlAllActiveWarehouse.Items.Insert(0, new ListItem("--Select--", "0"));
    }

    private void AllInactiveUsersDropDownLists()
    {
        ddlAllInactiveUsers.Items.Clear();

        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;
        DataSet inactiveUserDS = somsService.GetReleaseUserlist();

        ddlAllInactiveUsers.DataSource = inactiveUserDS;
        ddlAllInactiveUsers.DataTextField = "FullName";
        ddlAllInactiveUsers.DataValueField = "UserID";
        ddlAllInactiveUsers.DataBind();
        ddlAllInactiveUsers.Items.Insert(0, new ListItem("--Select--", "0"));
    }    

 
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            int numberPerPage = Convert.ToInt32(ddlItemsPerPage.SelectedValue);
            gvwSLOCUsers.PageSize = numberPerPage;
            getUserToRelease();
        }
        catch (Exception ex)
        {
            PopupMsg(ex.Message);
            base.ExceptionError(ex);
            btnRelease.Visible = false;
        }

    }

    private void getUserToRelease()
    {
        string ErrMsg = "";

        if (ddlTypeOfWarehouse.SelectedValue == "0" && ddlAllActiveWarehouse.SelectedValue == "0" && ddlAllInactiveUsers.SelectedValue == "0")
        {
            //this part will never entered
            ErrMsg = "Please Select one of the input";
            PopupMsg(ErrMsg);
            return;
        }
        else
        {
            string typeofsloc = ddlTypeOfWarehouse.SelectedValue;

            int WH = 0;
            int userid = 0;

            WH = Convert.ToInt32(ddlAllActiveWarehouse.SelectedValue.ToString());
            userid = Convert.ToInt32(ddlAllInactiveUsers.SelectedValue.ToString());

            GetInactiveSLOCUsersBySelection(typeofsloc, WH, userid);            
        }
    }

    public string GetInactiveSLOCUsersBySelection(string typeofsloc, int WH, int userid)
    {
        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;

        DataSet resultDS = somsService.GetStockReleaseUser(typeofsloc, WH, userid);

        Session["Result"] = resultDS;
        gvwSLOCUsers.PageIndex = 0;
        gvwSLOCUsers.DataSource = resultDS;
        gvwSLOCUsers.DataBind();

        int RowCount = resultDS.Tables[0].Rows.Count;
        lblTotalRecords.Text = "Total record(s): " + Convert.ToString(RowCount);

        if (RowCount == 0)
            btnRelease.Visible = false;
        else
            btnRelease.Visible = true;

        return "Success";
    }


    protected void ddlItemsPerPage_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (gvwSLOCUsers.Rows.Count != 0)
        {
            gvwSLOCUsers.PageSize = Convert.ToInt32(((DropDownList)sender).SelectedValue);

            var datasource = Session["Result"];

            if (datasource != null)
            {
                gvwSLOCUsers.DataSource = datasource;
                gvwSLOCUsers.DataBind();
            }
        }
    }

    protected void gvwSLOCUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var datasource = Session["Result"];

        if (datasource != null)
        {
            gvwSLOCUsers.PageIndex = e.NewPageIndex;
            gvwSLOCUsers.DataSource = datasource;
            gvwSLOCUsers.DataBind();
        }
    }

    protected void gvwSLOCUsers_Sorting(object sender, GridViewSortEventArgs e)
    {
        DataTable dataTable = gvwSLOCUsers.DataSource as DataTable;

        if (dataTable != null)
        {
            DataView dataView = new DataView(dataTable);
            dataView.Sort = e.SortExpression;

            gvwSLOCUsers.DataSource = dataView;
            gvwSLOCUsers.DataBind();
        }

        //SetSortDirection(SortDireaction);
        //if (dataTable != null)
        //{
        //    //Sort the data.
        //    dataTable.DefaultView.Sort = e.SortExpression + " " +_sortDirection;
        //    gvwSLOCUsers.DataSource = dataTable;
        //    gvwSLOCUsers.DataBind();
        //    SortDireaction = _sortDirection;
        //}
    }

    protected void ddlTypeOfWarehouse_SelectedIndexChanged(object sender, EventArgs e)
    {
        string typeofsloc = ddlTypeOfWarehouse.SelectedValue;

        if (gvwSLOCUsers.Rows.Count != 0)
            btnRelease.Visible = true;
        else
            btnRelease.Visible = false;


        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;

        DataSet resultDS = somsService.GetActiveWarehouseByType(typeofsloc);

        ddlAllActiveWarehouse.DataSource = resultDS;
        ddlAllActiveWarehouse.DataTextField = "Description";
        ddlAllActiveWarehouse.DataValueField = "WarehouseSupplID";

        ddlAllActiveWarehouse.Items.Clear();
        ddlAllActiveWarehouse.DataBind();
        ddlAllActiveWarehouse.Items.Insert(0, new ListItem("--Select--", "0"));
        
    }

    protected void btnRelease_Click(object sender, EventArgs e)
    {
        bool resultFlag = false;
        bool isSelected = false;
        int createdby = Convert.ToInt32(User.Identity.Name);
        string result = "";
        

        try
        {
            string[] confirmValue = Request.Form["confirm_value"].Split(',');
            int lastCount = confirmValue.Length - 1;

            if (confirmValue[lastCount] == "Yes")
            {
                if (gvwSLOCUsers.Rows.Count == 0)
                {
                    PopupMsg("No warehouse/user(s) to Release.");
                    return;
                }

                foreach (GridViewRow gvrow in gvwSLOCUsers.Rows)
                {
                    CheckBox chk = (CheckBox)gvrow.FindControl("chkCheck");

                    if (chk.Checked)
                    {
                        isSelected = true;
                        break;
                    }            
                }

                if (!isSelected)
                {
                    PopupMsg("Please select warehouse/user(s) to Release.");
                    btnRelease.Visible = true;
                    return;
                }
                else
                {

                    for (int i = 0; i <= gvwSLOCUsers.Rows.Count - 1; i++)
                    {
                        if (((CheckBox)gvwSLOCUsers.Rows[i].FindControl("chkCheck")).Checked)
                        {
                            result = "";
                            var userid = ((Label)gvwSLOCUsers.Rows[i].FindControl("lblUserID")).Text;
                            var warehouseid = ((Label)gvwSLOCUsers.Rows[i].FindControl("lblWarehouseID")).Text;
                            int useridforupdate = Convert.ToInt32(userid);
                            int warehouseidforhistory = Convert.ToInt32(warehouseid);
                            result = ReleaseInactiveSLOCUsers(useridforupdate, createdby, warehouseidforhistory);

                            if (result == "OK")
                                resultFlag = true;
                            else
                            {
                                resultFlag = false;
                                break;
                            }
                        }
                    }

                    if (resultFlag)
                    {
                        PopupMsg("Warehouse/user(s) have been released.");
                    }
                    else
                    {
                        PopupMsg("Error occurs during release.");
                    }

                    gvwSLOCUsers.DataSource = null;
                    gvwSLOCUsers.DataBind();
                    lblTotalRecords.Text = string.Empty;

                    //ddlAllInactiveUsers.Items.Clear();
                    AllInactiveUsersDropDownLists();
                    btnRelease.Visible = false;
                }
            }
            else if (confirmValue[lastCount] == "No")
            {
            }
            else
            {
            }

        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
            PopupMsg("Error! " + ex.Message);
        }
    }

    public string ReleaseInactiveSLOCUsers(int userid, int createdby, int warehouseid)
    {
        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;

        string result = String.Empty;
        result = somsService.StockRelease(userid, createdby, warehouseid);
        return result;
        
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        if (this.gvwSLOCUsers.Rows.Count > 0)
        {
            GridViewExportUtil.Export("WarehouseRelease", this.gvwSLOCUsers);
        }
    }

    #region Grid events

    protected void gvwSLOCUsers_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvwSLOCUsers_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvwSLOCUsers_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    #endregion

    public void PopupMsg(String Msg)
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop", @"setTimeout(""popMsgDirect('" + Msg.Replace("'", "") + @"')"",10);", true);
    }
    protected void btnExportAll_Click(object sender, EventArgs e)
    {
        DataSet ds = (DataSet)Session["Result"];

        if (this.gvwSLOCUsers.Rows.Count > 0)
        {
            GridViewExportUtil.Export("WarehouseReleaseAll", ds);
        }
    }
}
