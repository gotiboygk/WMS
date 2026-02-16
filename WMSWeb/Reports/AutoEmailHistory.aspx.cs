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
    public partial class AutoEmailHistory : AdminBasePage
    {
        double total1;
        double total2;
        double totalall;
        //WMSWebService wmsweb = new WMSWebService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                int i;
                for (i = 1; i <= 31; i++)
                    this.cboDay.Items.Add(i.ToString());

                this.cboMon.Items.Add("January");
                this.cboMon.Items.Add("February");
                this.cboMon.Items.Add("March");
                this.cboMon.Items.Add("April");
                this.cboMon.Items.Add("May");
                this.cboMon.Items.Add("June");
                this.cboMon.Items.Add("July");
                this.cboMon.Items.Add("August");
                this.cboMon.Items.Add("September");
                this.cboMon.Items.Add("October");
                this.cboMon.Items.Add("November");
                this.cboMon.Items.Add("December");

                for (i = 1999; i <= DateTime.Now.Year; i++)
                    this.cboYr.Items.Add(i.ToString());


                this.cboYr.SelectedIndex = DateTime.Now.Year - 1999;
                this.cboMon.SelectedIndex = DateTime.Now.Month - 1;
                this.cboDay.SelectedIndex = DateTime.Now.Day - 1;



                this.cboEmailType.DataSource = WMSWebService.ws_GetEmailType(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString());
                //this.cboEmailType.DataSource = wmsweb.ws_GetEmailType(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString());
                this.cboEmailType.DataTextField = "EmailDesc";
                this.cboEmailType.DataValueField = "Type";
                this.cboEmailType.DataBind();
                this.cboEmailType.Items.Insert(0, new ListItem("All", "%"));

            }

            base.Page_Load(sender, e);

            dtgresult.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["MaxPagingSize"]);
        }
        private string CreateMessageBox(string m)
        {
            string script;
            script = "<SCRIPT language='JavaScript'>";
            script += "<!--" + "\r\n";
            script += "alert('" + m + "');" + "\r\n";
            script += "//-->" + "\r\n";
            script += "</SCRIPT>" + "\r\n";

            return script;
        }



        protected void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
            this.cboEmailType.SelectedIndex = 0;
            this.rdoIR.Checked = true;
            this.rdoEmailType.Checked = false;
            this.txtIR.Enabled = true;
        }

        protected void Reset()
        {
            this.cboYr.SelectedIndex = DateTime.Now.Year - 1999;
            this.cboMon.SelectedIndex = DateTime.Now.Month - 1;
            this.cboDay.SelectedIndex = DateTime.Now.Day - 1;
            this.cboYr.Enabled = false;
            this.cboMon.Enabled = false;
            this.cboDay.Enabled = false;

            this.txtIR.Enabled = false;
            this.txtIR.Text = "";
            this.cboEmailType.Enabled = false;

            this.lblmsg.Visible = false;
            this.dtgresult.Visible = false;
            this.lbltotal.Visible = false;
            this.dtgresult.CurrentPageIndex = 0;
            this.dgSummary.Visible = false;

        }
        protected void rdoIR_CheckedChanged(object sender, EventArgs e) // Handles rdoIR.CheckedChanged
        {
            if (rdoIR.Checked)
            {
                Reset();
                this.txtIR.Enabled = true;
            }
        }

        protected void rdoEmailType_CheckedChanged(object sender, EventArgs e) // Handles rdoEmailType.CheckedChanged
        {
            if (rdoEmailType.Checked)
            {
                Reset();
                this.cboYr.Enabled = true;
                this.cboMon.Enabled = true;
                this.cboDay.Enabled = true;
                this.cboEmailType.SelectedIndex = 0;
                this.cboEmailType.Enabled = true;
            }
        }

        protected void dtgresult_PageIndexChanged(object sender, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {// Handles dtgresult.PageIndexChanged
            dtgresult.CurrentPageIndex = e.NewPageIndex;
            dtgresult.DataSource = (DataSet)Session["myDs"];
            dtgresult.DataBind();
        }

        protected void dgSummary_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {//Handles dgSummary.ItemDataBound
            switch (e.Item.ItemType)
            {
                case ListItemType.Item:
                case ListItemType.AlternatingItem:

                    total1 += Convert.ToDouble(e.Item.Cells[1].Text);
                    total2 += Convert.ToDouble(e.Item.Cells[2].Text);
                    totalall += Convert.ToDouble(e.Item.Cells[3].Text);
                    break;
                case ListItemType.Footer:

                    e.Item.Cells[0].Text = "Total";
                    e.Item.Cells[1].Text = total1.ToString();
                    e.Item.Cells[2].Text = total2.ToString();
                    e.Item.Cells[3].Text = totalall.ToString();
                    break;
            }

            e.Item.Cells[3].Font.Bold = true;
        }

        protected void btnSearch_Click(object sender, EventArgs e) //Handles btnSearch.Click
        {
            try
            {
                this.lblmsg.Visible = false;
                this.dtgresult.Visible = false;
                this.lbltotal.Visible = false;
                this.dgSummary.Visible = false;

                this.dtgresult.CurrentPageIndex = 0;

                int intType = 1;
                DateTime emaildate = DateTime.Now;

                if (rdoIR.Checked)  //IR ID 
                {
                    if (this.txtIR.Text.Trim() == "")
                    {
                        this.lblmsg.Text = "Please Input IR ID.";
                        this.lblmsg.Visible = true;
                        EnableAfterFinish();
                        return;
                    }
                    intType = 1;
                }
                else if (rdoEmailType.Checked) //email type
                {

                    if (!DateTime.TryParseExact(cboYr.SelectedItem.Text.ToString() + "/" + (cboMon.SelectedIndex + 1).ToString() + "/" + (cboDay.SelectedIndex + 1).ToString(), "yyyy/M/d", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out emaildate))
                    {
                        this.lblmsg.Text = "Invalid Date.";
                        this.lblmsg.Visible = true;
                        EnableAfterFinish();
                        return;
                    }

                    intType = 2;

                }


                int i;
                string strIR = "";
                //IR ID
                DataSet SearchDetail = new DataSet();
                DataTable dt = new DataTable();
                dt.Columns.Add(new DataColumn("IRID", typeof(string)));

                if (this.txtIR.Text.Trim() != "")
                {
                    string[] aIR = txtIR.Text.Trim().Split('\n');

                    for (i = 0; i <= aIR.GetUpperBound(0); i++)
                    {
                        //  strIR = strIR & "'" & aIR(i) & "',"
                        //strIR = strIR + "'" + aIR[i] + "'" + ",";
                        DataRow dr = dt.NewRow();
                        dr["IRID"] = aIR[i].ToString().Replace('\r', ' ').Trim();
                        dt.Rows.Add(dr);
                    }
                    if (dt.Rows.Count > 0)
                        SearchDetail.Tables.Add(dt);
                    //if(strIR.Length !=0)
                    //    strIR = strIR.Substring(0, strIR.Length-1);
                }
                else
                {
                    DataRow dr = dt.NewRow();
                    dr["IRID"] = "";
                    dt.Rows.Add(dr);
                    SearchDetail.Tables.Add(dt);
                }


                DataSet myDs = null;
                myDs = WMSWebService.ws_GetAutoEmailHistory(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), intType, SearchDetail, cboEmailType.SelectedValue, string.Format("{0:yyyy/MM/dd}", emaildate));
                //myDs = wmsweb.ws_GetAutoEmailHistory(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), intType, SearchDetail, cboEmailType.SelectedValue, string.Format("{0:yyyy/MM/dd}", emaildate));

                if (myDs == null || myDs.Tables[0].Rows.Count == 0)
                {
                    this.lblmsg.Text = "No record found.";
                    this.lblmsg.Visible = true;
                    EnableAfterFinish();
                    return;
                }

                this.lbltotal.Text = "Total Record(s) : " + myDs.Tables[0].Rows.Count.ToString();
                this.lbltotal.Visible = true;

                Session["myDs"] = myDs;
                this.dtgresult.DataSource = myDs;
                this.dtgresult.DataBind();
                this.dtgresult.Visible = true;

                //summary
                this.dgSummary.DataSource = WMSWebService.ws_GetAutoEmailSummary(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), intType, SearchDetail, cboEmailType.SelectedValue, string.Format("{0:yyyy/MM/dd}", emaildate));
                //this.dgSummary.DataSource = wmsweb.ws_GetAutoEmailSummary(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), intType, SearchDetail, cboEmailType.SelectedValue, string.Format("{0:yyyy/MM/dd}", emaildate));

                this.dgSummary.DataBind();
                this.dgSummary.Visible = true;
                EnableAfterFinish();
            }
            catch (Exception ex)
            { EnableAfterFinish(); }
            finally { EnableAfterFinish(); }
        }

        protected void EnableAfterFinish()
        {
            this.Progressdiv.Disabled = false;
            this.btnSearch.Enabled = true;
            this.btnSearch.Text = "Search";
        }

    }
}
