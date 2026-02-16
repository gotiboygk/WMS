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

namespace QI.UI.Admin
{
    public partial class PreCall : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                int i;
                for (i = 1; i <= 31; i++)
                {
                    this.cboDayFrom.Items.Add(i.ToString());
                    this.cboDayTo.Items.Add(i.ToString());
                }

                this.cboMonFrom.Items.Add("January");
                this.cboMonFrom.Items.Add("February");
                this.cboMonFrom.Items.Add("March");
                this.cboMonFrom.Items.Add("April");
                this.cboMonFrom.Items.Add("May");
                this.cboMonFrom.Items.Add("June");
                this.cboMonFrom.Items.Add("July");
                this.cboMonFrom.Items.Add("August");
                this.cboMonFrom.Items.Add("September");
                this.cboMonFrom.Items.Add("October");
                this.cboMonFrom.Items.Add("Novemeber");
                this.cboMonFrom.Items.Add("December");

                this.cboMonTo.Items.Add("January");
                this.cboMonTo.Items.Add("February");
                this.cboMonTo.Items.Add("March");
                this.cboMonTo.Items.Add("April");
                this.cboMonTo.Items.Add("May");
                this.cboMonTo.Items.Add("June");
                this.cboMonTo.Items.Add("July");
                this.cboMonTo.Items.Add("August");
                this.cboMonTo.Items.Add("September");
                this.cboMonTo.Items.Add("October");
                this.cboMonTo.Items.Add("Novemeber");
                this.cboMonTo.Items.Add("December");

                for (i = 1999; i <= DateTime.Now.Year; i++)
                {
                    this.cboYrFrom.Items.Add(i.ToString());
                    this.cboYrTo.Items.Add(i.ToString());
                }

                this.cboDayFrom.SelectedIndex = DateTime.Now.Day - 2;
                this.cboMonFrom.SelectedIndex = DateTime.Now.Month - 1;
                this.cboYrFrom.SelectedIndex = DateTime.Now.Year - 1999;
                this.cboDayTo.SelectedIndex = DateTime.Now.Day - 2;
                this.cboMonTo.SelectedIndex = DateTime.Now.Month - 1;
                this.cboYrTo.SelectedIndex = DateTime.Now.Year - 1999;

                this.lblMsg.Text = "";
                this.lblTotal.Text = "";
                this.btnExport.Enabled = false;
            }
            base.Page_Load(sender, e);
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            Server.Transfer("PreCall.aspx");
        }

        protected void dgDetails_PageIndexChanged(object sender, DataGridPageChangedEventArgs e)
        {
            dgDetails.CurrentPageIndex = e.NewPageIndex;
            dgDetails.DataSource = Session["PreCall_Export"];
            dgDetails.DataBind();
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.Charset = "";

            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=PreCall.xls");

            this.EnableViewState = false;
            System.IO.StringWriter sWriter = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataSet myExcel = (DataSet)Session["PreCall_Export"];

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = myExcel;
            dgGrid.DataBind();
            dgGrid.RenderControl(htWriter);

            string x = sWriter.ToString();
            x = "<head><meta http-equiv='Content-Language' content='en-us'><meta http-equiv='Content-Type' content='text/html; charset=big5'></head>" + x;
            Response.Write(x);
            Response.End();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            this.lblMsg.Text = "";
            this.lblTotal.Text = "";
            this.btnExport.Enabled = false;
            this.dgDetails.Visible = false;
            this.lblMsg.Visible = false;

            DateTime DateFrom, DateTo;
            try
            {
                DateFrom = DateTime.ParseExact(cboYrFrom.SelectedItem.Text + "-" + (cboMonFrom.SelectedIndex + 1).ToString() + "-" + cboDayFrom.SelectedItem.Text, "yyyy-M-d", new System.Globalization.CultureInfo("en-US"));
                DateTo = DateTime.ParseExact(cboYrTo.SelectedItem.Text + "-" + (cboMonTo.SelectedIndex + 1).ToString() + "-" + cboDayTo.SelectedItem.Text, "yyyy-M-d", new System.Globalization.CultureInfo("en-US"));
            }
            catch (Exception ex)
            {
                this.lblMsg.Text = "Invalid Date format.";
                this.lblMsg.Visible = true;
                return;
            }
            //chk date from
            if (DateFrom > DateTime.Now)
            {
                this.lblMsg.Text = "Invalid Date From.";
                this.lblMsg.Visible = true;
                return;
            }

            //chk date to
            if (DateTo > DateTime.Now)
            {
                this.lblMsg.Text = "Invalid Date To.";
                this.lblMsg.Visible = true;
                return;
            }

            //chk date range
            if (DateFrom > DateTo)
            {
                this.lblMsg.Text = "Invalid Date Range.";
                this.lblMsg.Visible = true;
                return;
            }

            DataSet myds = new DataSet();
            //WMSWebService wmsweb = new WMSWebService();
            int cboTypevalue;
            if (cboType.SelectedIndex == 0)
                cboTypevalue = 0;
            else
                cboTypevalue = 1;

            myds = WMSWebService.ws_rptPreCall(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), DateFrom, DateTo, cboTypevalue);
            //myds = wmsweb.ws_rptPreCall(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), DateFrom, DateTo, cboTypevalue);

            if (myds.Tables.Count > 0)
                if (myds.Tables[0].Rows.Count > 0)
                {
                    this.dgDetails.CurrentPageIndex = 0;
                    this.dgDetails.DataSource = myds;
                    this.dgDetails.DataBind();
                    this.dgDetails.Visible = true;
                    Session["PreCall_Export"] = myds;
                    this.btnExport.Enabled = true;
                    this.lblTotal.Text = "Total " + myds.Tables[0].Rows.Count + " record(s) found";
                    return;
                }
                else
                {
                    this.lblMsg.Text = "No record found.";
                    this.lblMsg.Visible = true;
                    return;
                }
            else
            {
                this.lblMsg.Text = "No record found.";
                this.lblMsg.Visible = true;
                return;
            }
        }
    }
}
