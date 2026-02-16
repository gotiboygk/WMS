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
using QI.UI.Admin;
using QI.BLL.WMS;

public partial class Reports_CustomKittingReport : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);

        //initial value
        LastSNo = 0;
    }

    private string LastOrderNo;
    private int LastSNo;
    protected void gvwCustomKitDetails_RowDataBind(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            var datarow = e.Row.DataItem as DataRowView;
            if (datarow == null)
                return;

            var orderno = datarow.Row.Field<string>("OrderNo");
            var lblOrderNo = e.Row.FindControl("lblOrderNo") as Label;
            var lblSNo = e.Row.FindControl("lblSNo") as Label;
            if (LastOrderNo == orderno)
            {
                lblOrderNo.Text = string.Empty;
                lblSNo.Text = string.Empty;
            }
            else
            {
                lblOrderNo.Text = orderno;
                lblSNo.Text = (++LastSNo).ToString();
            }

            LastOrderNo = orderno;
        }
    }

    protected void gvwCustomKitFGTrans_RowDataBind(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.DataItem != null)
            {

            }
        }
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {
        Int64? transID = null;
        if (txtTransNo.Text != "")
            transID = Convert.ToInt64(txtTransNo.Text);

        DateTime? FromDate = null, ToDate = null;
        if (txtFromDate.Text != "" && txtToDate.Text != "")
        {
            FromDate = DateTime.Parse(txtFromDate.Text);
            ToDate = DateTime.Parse(txtToDate.Text);
        }


        //Convert.ToInt64(txtTransNo.Text)        
        //OrderHeader.ListOrderHeader orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(OrderType.Kitting), null, FromDate, ToDate, txtPONo.Text, null, null, null, null, null);

        DataSet dsBomDetails = WMSServiceProxy.GetCustomKitDetailsReport(CurrentWarehouseID, txtTransNo.Text, 1, transID, FromDate, ToDate); // TransType : 1 = Custom Kit
        gvwCustomKitDetails.DataSource = dsBomDetails;
        gvwCustomKitDetails.DataBind();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        if (gvwCustomKitDetails.Rows.Count > 0)
        {
            GridViewExportUtil.Export("Custom Kitting Transaction Reportt", gvwCustomKitDetails);
        }
    }


    #region Grid events

    protected void gvwCustomKitDetails_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvwCustomKitDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvwCustomKitDetails_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }


    protected void gvwCustomKitFGTrans_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvwCustomKitFGTrans_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvwCustomKitFGTrans_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    #endregion


    // Added for CustKit by Paul on 20101203
    protected static WMSService WMSServiceProxy
    {
        get
        {
            WMSService proxy = null;

            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                if (HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name] != null)
                {
                    proxy = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                }
                else
                    HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
            }
            else
                HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");

            return proxy;
        }
    }
}
