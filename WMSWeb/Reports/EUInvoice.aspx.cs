using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using QI.UI.Admin;
using System.Data;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using QI.BLL.WMS;

public partial class Reports_EUInvoice : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);
    }
    protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwOrderHeader_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }
    protected void gvwOrderHeader_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.gvwOrderHeader.PageIndex = e.NewPageIndex;
        this.gvwOrderHeader.DataSource = Session["EUInvoice"];
        this.gvwOrderHeader.DataBind();
    }
    protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //LinkButton lnkInvoice = (LinkButton)e.Row.FindControl("lnkInvoice");
            //Label lblIRID = (Label)e.Row.FindControl("lblIRID");
            //Label lblOrderNo = (Label)e.Row.FindControl("lblOrderNo");
            //Label lblReceiptNo = (Label)e.Row.FindControl("lblReceiptNo");

            //string tco = lblIRID.Text.Trim();
            //string orderNo = lblOrderNo.Text.Trim();
            //string receiptNo = lblReceiptNo.Text.Trim();
        }
    }

    private void GenerateInvoice(string irid, string orderNo, string ReceiptNo)
    {
        string tmp1 = "";
        string language = "EN";
        string l_tco = irid;
        string l_orderNo = orderNo;
        string l_receiptNo = ReceiptNo;
        string URL = ConfigurationManager.AppSettings["EUInvoiceURL"].ToString();

        tmp1 = l_tco + "*" + l_receiptNo + "*" + l_orderNo + "**" + language;

        QNWebServiceKen.QNWebServiceKen QNWSKen = new QNWebServiceKen.QNWebServiceKen();
        tmp1 = QNWSKen.EveformatURL(URL + "?key=" + QNWSKen.Encryp(tmp1), Request.ServerVariables["HTTP_HOST"]);

        //Page.ClientScript.RegisterStartupScript(this.GetType(), "myScript", "<script>window.open('" + tmp1 + "','MyWindow', 'toolbar=no,location=no,directories=no,status=yes,menubar=no,scrollbars=yes,resizable=yes,width=800,height=600');</script>", false);
        ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "myScript", "<script>window.open('" + tmp1 + "','MyWindow', 'toolbar=no,location=no,directories=no,status=yes,menubar=no,scrollbars=yes,resizable=yes,width=800,height=600');</script>", false);
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

        try
        {
            string tco = "";
            string orderNo = "";
            string receiptNo = "";

            if (txtIRID.Text.Trim() == "" && txtOrderNo.Text.Trim() == "" && txtReceiptNo.Text.Trim() == "")
            {
                PopupMsg("One of the field cannot be empty");
                this.gvwOrderHeader.DataSource = null;
                this.gvwOrderHeader.DataBind();
                return;
            }

            tco = txtIRID.Text.Trim();
            orderNo = txtOrderNo.Text.Trim();
            receiptNo = txtReceiptNo.Text.Trim();


            var wmsService = new QI.BLL.WMS.WMSService();
            wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            wmsService.SetPolicy("ClientPolicy");
            WMSService.Timeout = 5 * 60 * 1000;
            var sqlDR = wmsService.GetOrderForInvoice(tco, orderNo, receiptNo, Convert.ToInt32(Globals.LoggedinUserID()));

            Session["EUInvoice"] = sqlDR;

            this.gvwOrderHeader.PageIndex = 0;
            this.gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["EUInvoiceSize"].ToString());
            this.gvwOrderHeader.DataSource = sqlDR;
            this.gvwOrderHeader.DataBind();
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "EUInvoice-btnSearch: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
            return;
        }

    }
    protected void lnkInvoice_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkInvoice = (LinkButton)sender;
            GridViewRow Grow = (GridViewRow)lnkInvoice.NamingContainer;

            Label lblIRID = (Label)Grow.FindControl("lblIRID");
            Label lblOrderNo = (Label)Grow.FindControl("lblOrderNo");
            Label lblReceiptNo = (Label)Grow.FindControl("lblReceiptNo");

            string tco = lblIRID.Text.Trim();
            string orderNo = lblOrderNo.Text.Trim();
            string receiptNo = lblReceiptNo.Text.Trim();

            this.GenerateInvoice(tco, orderNo, receiptNo);
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "EUInvoice-lnkInvoice: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
            return;
        }
    }
}
