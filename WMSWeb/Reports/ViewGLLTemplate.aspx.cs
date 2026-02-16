using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Microsoft.Web.Services3.Security.Tokens;
using QI.UI.Admin;
using QI.BLL.WMS;
using QI;


public partial class Reports_ViewGLLTemplate : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.rdbType.Enabled = false;

        int TemplateType = Convert.ToInt32(this.rdbType.SelectedValue);
        string IRID = this.txtIRID.Text.Trim();
        string OrderNo = this.txtOrderNo.Text.Trim();
        decimal ShipNo = (this.txtShipNo.Text.Trim() == "") ? 0 : Convert.ToDecimal(this.txtShipNo.Text.Trim());
        string OISID = this.txtOISID.Text.Trim();


        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;

        DataSet resultDS = somsService.GenerateGLLTemplate(TemplateType, OISID, IRID, OrderNo, ShipNo, Convert.ToInt32(this.CurrentWarehouseID));
        Session["GLLTemplate"] = resultDS;

        //int RowCount = resultDS.Tables[0].Rows.Count;
        //lblTotalRecords.Text = "Total record(s): " + RowCount.ToString("N0");

        //this.gvwGLL.PageSize = Convert.ToInt32(this.ddlItemsPerPage.SelectedValue);
        this.gvwGLL.DataSource = resultDS;
        this.gvwGLL.PageIndex = 0;
        this.gvwGLL.DataBind();
        this.gvwGLL.Visible = true;

       
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.txtIRID.Text = "";
        this.txtOrderNo.Text = "";
        this.txtShipNo.Text = "";
        this.txtOISID.Text = "";

        this.gvwGLL.DataSource = null;
        this.gvwGLL.DataBind();
        this.gvwGLL.Visible = false;
        this.rdbType.Enabled = true;
    }
    protected void gvwGLL_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkTemplate = (LinkButton)e.Row.FindControl("lnkTemplate");

            if (rdbType.SelectedValue == "1")
            {
                //lnkTemplate.OnClientClick = "javascript:window.open('GLLOIS.aspx?GLLTrackingNo=" + lnkTemplate.Text + "', 50, 50);";
                lnkTemplate.Attributes.Add("onclick", @"parent.GetParentModelPopup1('GLL Outgoing Issuance Slip','<iframe src=\'Reports/GLLOIS.aspx?GLLID="
                    + lnkTemplate.Text
                    + @"\' width=\'100%\' height=\'500px\' title=\'GLL Outgoing Issuance Slip\' ></iframe>');");
            }
            else if(rdbType.SelectedValue == "2")
            {
                //lnkTemplate.OnClientClick = "javascript:window.open('GLLCourierTemplate.aspx?GLLTrackingNo=" + lnkTemplate.Text + "', 50, 50);";
                lnkTemplate.Attributes.Add("onclick", @"parent.GetParentModelPopup1('GLL Courier Template','<iframe src=\'Reports/GLLCourierTemplate.aspx?GLLID="
                    + lnkTemplate.Text
                    + @"\' width=\'100%\' height=\'500px\' title=\'GLL Courier Template\' ></iframe>');");
            }

           
        }
    }
    protected void gvwGLL_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwGLL_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.gvwGLL.PageIndex = e.NewPageIndex;
        this.gvwGLL.DataSource = Session["GLLTemplate"];
        this.gvwGLL.DataBind();
    }
    protected void gvwGLL_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwGLL_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }
    protected void gvwGLL_Sorting(object sender, GridViewSortEventArgs e)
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

        DataSet datasource = (DataSet)Session["GLLTemplate"];

        DataView sortedView = new DataView(datasource.Tables[0]);
        sortedView.Sort = e.SortExpression + " " + sortingDirection;

        this.gvwGLL.PageIndex = 0;
        this.gvwGLL.DataSource = sortedView;
        this.gvwGLL.DataBind();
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
