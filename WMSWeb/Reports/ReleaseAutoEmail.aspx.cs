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
    public partial class ReleaseAutoEmail : AdminBasePage
    {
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

                this.txtShipNo.Enabled = false;

                this.btnUpdate.Attributes.Add("OnClick", "return confirm ('Do you really want to update the status ?');");

                if (ViewState["SortExpression"] == null)
                    ViewState["SortExpression"] = "ShipNo ASC";
            }
            base.Page_Load(sender, e);

            dtgresult.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["MaxPagingSize"]);
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {// Handles MyBase.PreRender
            SetupSelectAllClientScript();
            SetupSelectSingleClientScript();
            SetupSynchronizeClientScript();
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

        private void SetupSelectSingleClientScript()
        {
            string cs = "<SCRIPT language='JavaScript'>" + "\r\n";
            cs += "<!--" + "\r\n";
            cs += "function Select()" + "\r\n";
            cs += "{" + "\r\n";
            cs += "var checkBoxAll = document.getElementById('ctl00_MainContent_SelectAll');" + "\r\n";
            cs += "var checkBoxSingle;" + "\r\n";
            cs += "var t = document.getElementById('ctl00_MainContent_dtgresult');" + "\r\n";
            cs += "var ok = true;" + "\r\n";
            cs += "for (i = 1; i < t.rows.length - 1 && ok; i++)" + "\r\n";
            cs += "{" + "\r\n";
            cs += "checkBoxSingle = t.rows[i].cells[0].children[0];" + "\r\n";
            cs += "if (checkBoxSingle.checked != true)" + "\r\n";
            cs += "{" + "\r\n";
            cs += "ok = false;" + "\r\n";
            cs += "break;" + "\r\n";
            cs += "}" + "\r\n";
            cs += "else" + "\r\n";
            cs += "{" + "\r\n";
            cs += "ok = true;" + "\r\n";
            cs += "}" + "\r\n";
            cs += "}" + "\r\n";
            cs += "if (checkBoxAll.checked == true)" + "\r\n";
            cs += "checkBoxAll.checked = ok;" + "\r\n";
            cs += "}" + "\r\n";
            cs += "//-->" + "\r\n";
            cs += "</SCRIPT>" + "\r\n";

            if (!this.IsClientScriptBlockRegistered("SelectSingle"))
                this.RegisterClientScriptBlock("SelectSingle", cs);

        }

        private void SetupSelectAllClientScript()
        {
            string ss = "<SCRIPT language='JavaScript'>" + "\r\n";
            ss += "<!--" + "\r\n";
            ss += "function OnSelectAll()" + "\r\n";
            ss += "{" + "\r\n";
            ss += "var checkBoxAll = document.getElementById('ctl00_MainContent_SelectAll');" + "\r\n";
            ss += "var checkBoxSingle;" + "\r\n";
            ss += "var t = document.getElementById('ctl00_MainContent_dtgresult');" + "\r\n";
            ss += "var c;" + "\r\n";
            ss += "if (checkBoxAll.checked == true)" + "\r\n";
            ss += "{" + "\r\n";
            ss += "c = true;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "else" + "\r\n";
            ss += "{" + "\r\n";
            ss += "c = false;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "for (i = 1; i < t.rows.length - 1; i++)" + "\r\n";
            ss += "{" + "\r\n";
            ss += "checkBoxSingle = t.rows[i].cells[0].children[0];" + "\r\n";
            ss += "checkBoxSingle.checked = c;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "}" + "\r\n";
            ss += "//-->" + "\r\n";
            ss += "</SCRIPT>" + "\r\n";

            if (!this.IsClientScriptBlockRegistered("SelectAll"))
                this.RegisterClientScriptBlock("SelectAll", ss);

            this.SelectAll.Attributes.Add("onClick", "OnSelectAll();");
        }

        private void SetupSynchronizeClientScript()
        {
            string ss = "<SCRIPT language='JavaScript'>" + "\r\n";
            ss += "<!--" + "\r\n";
            ss += "function Synchronize()" + "\r\n";
            ss += "{" + "\r\n";
            ss += "var checkBoxAll = document.getElementById('ctl00_MainContent_SelectAll');" + "\r\n";
            ss += "var checkBoxSingle;" + "\r\n";
            ss += "var t = document.getElementById('ctl00_MainContent_dtgresult');" + "\r\n";
            ss += "var ok = true;" + "\r\n";
            ss += "for (i = 1; i < t.rows.length - 1 && ok; i++)" + "\r\n";
            ss += "{" + "\r\n";
            ss += "checkBoxSingle = t.rows[i].cells[0].children[0];" + "\r\n";
            ss += "if (checkBoxSingle.checked != true)" + "\r\n";
            ss += "{" + "\r\n";
            ss += "ok = false;" + "\r\n";
            ss += "break;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "else" + "\r\n";
            ss += "{" + "\r\n";
            ss += "ok = true;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "}" + "\r\n";
            ss += "if (checkBoxAll.checked == true)" + "\r\n";
            ss += "checkBoxAll.checked = ok;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "//-->" + "\r\n";
            ss += "</SCRIPT>" + "\r\n";

            if (!this.IsClientScriptBlockRegistered("SelectSyn"))
                this.RegisterClientScriptBlock("SelectSyn", ss);
        }

        protected void SelectAll_CheckedChanged(object sender, EventArgs e) // Handles SelectAll.CheckedChanged
        {
            if (this.SelectAll.Checked)
            {
                Response.Write(this.CreateMessageBox("All records are selected."));
                return;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e) //Handles btnReset.Click
        {
            Reset();
        }

        protected void Reset()
        {
            this.cboYr.SelectedIndex = DateTime.Now.Year - 1999;
            this.cboMon.SelectedIndex = DateTime.Now.Month - 1;
            this.cboDay.SelectedIndex = DateTime.Now.Day - 1;

            this.txtShipNo.Enabled = false;
            this.rdoEmailType.Checked = true;
            this.cboEmailType.SelectedIndex = 0;
            this.cboEmailType.Enabled = true;
            this.rdoShipNo.Checked = false;
            this.txtShipNo.Text = "";

            this.lblmsg.Visible = false;
            this.btnUpdate.Visible = false;
            this.btnExport.Visible = false;
            this.lbltotal.Visible = false;
            this.SelectAll.Visible = false;
            this.dtgresult.Visible = false;
            this.dtgresult.CurrentPageIndex = 0;

        }

        protected void btnSearch_Click(object sender, EventArgs e) //Handles btnSearch.Click
        {
            try
            {
                this.lblmsg.Visible = false;
                this.lbltotal.Visible = false;
                this.SelectAll.Visible = false;
                this.dtgresult.Visible = false;
                this.SelectAll.Checked = false;
                this.btnUpdate.Visible = false;
                this.btnExport.Visible = false;

                this.dtgresult.CurrentPageIndex = 0;
                int searchtype = 1;
                if (rdoShipNo.Checked)
                {
                    if (txtShipNo.Text.Trim() == "")
                    {
                        this.lblmsg.Text = "Please Input ShipNo.";
                        this.lblmsg.Visible = true;
                        EnableAfterFinish();
                        return;
                    }
                    searchtype = 1;
                }
                else if (rdoEmailType.Checked)
                {
                    searchtype = 2;
                }
                int i;
                string strShipNo = "";
                DataSet SearchDetail = new DataSet();
                DataTable dt = new DataTable();
                dt.Columns.Add(new DataColumn("Shipno", typeof(string)));

                if (txtShipNo.Text.Trim() != "")
                {
                    string[] aShipNo = txtShipNo.Text.Trim().Split('\n');

                    for (i = 0; i <= aShipNo.GetUpperBound(0); i++)
                    {
                        decimal trydec;
                        if (!Decimal.TryParse(aShipNo[i], out trydec))
                        {
                            this.lblmsg.Text = "Invalid ShipNo.";
                            this.lblmsg.Visible = true;
                            EnableAfterFinish();
                            return;
                        }
                        DataRow dr = dt.NewRow();
                        dr["Shipno"] = aShipNo[i].ToString().Replace('\r', ' ').Trim();
                        dt.Rows.Add(dr);
                        strShipNo = strShipNo + aShipNo[i] + ",";
                    }
                    if (dt.Rows.Count > 0)
                        SearchDetail.Tables.Add(dt);
                    //strShipNo = strShipNo.Substring(0, strShipNo.Length);
                }
                else
                {
                    DataRow dr = dt.NewRow();
                    dr["Shipno"] = "";
                    dt.Rows.Add(dr);
                    SearchDetail.Tables.Add(dt);
                }

                DateTime emaildate;
                if (!DateTime.TryParseExact(cboYr.SelectedItem.Text.ToString() + "/" + (cboMon.SelectedIndex + 1).ToString() + "/" + (cboDay.SelectedIndex + 1).ToString(), "yyyy/M/d", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out emaildate))
                {
                    this.lblmsg.Text = "Invalid Date.";
                    this.lblmsg.Visible = true;
                    EnableAfterFinish();
                    return;
                }
                DataSet myDs = null;
                myDs = WMSWebService.ws_GetAutoEmailList(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), searchtype, SearchDetail, cboEmailType.SelectedValue, string.Format("{0:yyyy/MM/dd}", emaildate));
                //myDs = wmsweb.ws_GetAutoEmailList(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), searchtype, SearchDetail, cboEmailType.SelectedValue, string.Format("{0:yyyy/MM/dd}", emaildate));


                if (myDs == null || myDs.Tables[0].Rows.Count == 0)
                {
                    this.lblmsg.Text = "No record found.";
                    this.lblmsg.Visible = true;
                    EnableAfterFinish();
                    return;
                }

                Session["myDs"] = myDs;
                this.dtgresult.DataSource = myDs;
                this.dtgresult.DataBind();
                this.dtgresult.Visible = true;

                this.lbltotal.Text = "Total Shipment : " + myDs.Tables[0].Rows.Count.ToString();
                this.lbltotal.Visible = true;
                this.SelectAll.Visible = true;

                this.btnUpdate.Visible = true;
                this.btnExport.Visible = true;

                CheckBox cb;
                for (i = 0; i <= this.dtgresult.Items.Count - 1; i++)
                {
                    cb = (CheckBox)this.dtgresult.Items[i].FindControl("Select");
                    cb.Attributes.Add("onClick", "Select();");
                }
            }
            catch (Exception ex)
            {
                PopupMsg(ex.Message);
                EnableAfterFinish();
            }
            finally
            {
                EnableAfterFinish();
            }
        }

        protected void rdoEmailType_CheckedChanged(object sender, EventArgs e) //Handles rdoEmailType.CheckedChanged
        {
            if (rdoEmailType.Checked)
            {
                this.cboEmailType.Enabled = true;
                this.cboEmailType.SelectedIndex = 0;
                this.txtShipNo.Enabled = false;
                this.txtShipNo.Text = "";
            }
        }

        protected void rdoShipNo_CheckedChanged(object sender, EventArgs e) //Handles rdoShipNo.CheckedChanged
        {
            if (rdoShipNo.Checked)
            {
                this.cboEmailType.Enabled = false;
                this.cboEmailType.SelectedIndex = 0;
                this.txtShipNo.Enabled = true;
                this.txtShipNo.Text = "";
            }
        }

        protected void dtgresult_PageIndexChanged(object sender, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {//Handles dtgresult.PageIndexChanged
            dtgresult.CurrentPageIndex = e.NewPageIndex;

            Data();

        }

        private string ReverseOrder(int indexOfSpace, string currentSortExpression)
        {
            string order = currentSortExpression.Substring(indexOfSpace + 1);

            if (order == "ASC")
                return "DESC";
            else
                return "ASC";

        }

        protected void dtgresult_SortCommand(object source, System.Web.UI.WebControls.DataGridSortCommandEventArgs e)
        {//Handles dtgresult.SortCommand
            int indexOfSpace = ViewState["SortExpression"].ToString().IndexOf(" ");
            string currentSort = ViewState["SortExpression"].ToString();

            if (String.Compare(e.SortExpression, currentSort.Substring(0, indexOfSpace), true) == 0)
                ViewState["SortExpression"] = e.SortExpression + " " + ReverseOrder(indexOfSpace, currentSort);
            else
                ViewState["SortExpression"] = e.SortExpression + " ASC";

            Data();
        }

        protected void btnExport_Click(object sender, EventArgs e) //Handles btnExport.Click
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=ReleaseAutoEmail.xls");
            Response.Charset = "";
            this.EnableViewState = false;
            System.IO.StringWriter sWriter = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataSet myExcel = (DataSet)Session["myDs"];

            if (myExcel.Tables[0].Columns.Contains("ID"))
                if (myExcel.Tables[0].Columns.Contains("ID"))
                {
                    myExcel.Tables[0].Columns.Remove("ID");
                    myExcel.Tables[0].Columns.Remove("LastModified");
                    myExcel.Tables[0].Columns.Remove("CreateDate");
                    myExcel.Tables[0].Columns.Remove("SendFlag");
                    myExcel.Tables[0].Columns.Remove("Type");
                }


            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = myExcel;
            dgGrid.DataBind();
            string strStyle;
            strStyle = "<style>.text { mso-number-format:\\@; } </style>";
            for (int intTemp = 0; intTemp <= myExcel.Tables[0].Rows.Count - 1; intTemp++)
                dgGrid.Items[intTemp].Cells[5].Attributes.Add("class", "text");

            dgGrid.RenderControl(htWriter);

            string x = sWriter.ToString();

            x = "<head><meta http-equiv='Content-Language' content='en-us'><meta http-equiv='Content-Type' content='text/html; charset=big5'>" + strStyle + "</head>" + x;

            Response.Write(x);
            Response.End();


        }

        protected void btnUpdate_Click(object sender, EventArgs e) //Handles btnUpdate.Click
        {
            //int newStatus;
            //string MyMsg = "";
            //string returnString = "";

            //UpdateManager uManager = new UpdateManager;
            //Dim ui As QI.Security.UserIdentity = this.Context.User.Identity
            //if (Session["myDs"] != null && ((DataSet)Session["myds"]).Tables[0].Rows.Count > 0)            

            int i = 0;
            bool selected = false;
            string timeStamp;
            decimal shipNo;

            CheckBox cb;
            var myDs = Session["myds"] as DataSet;

            if (myDs == null || myDs.Tables.Count == 0 || myDs.Tables[0].Rows.Count == 0)
            {
                Response.Write(this.CreateMessageBox("No Record could be found"));
                return;
            }

            if (this.SelectAll.Checked == true)
            {
                selected = true;
                for (i = 0; i <= ((DataSet)myDs).Tables[0].Rows.Count - 1; i++)
                {
                    DataRow dr = ((DataSet)myDs).Tables[0].Rows[i];
                    shipNo = Convert.ToDecimal(dr["shipno"]);

                    timeStamp = this.GetSessionTimeStamp(shipNo);

                    if (WMSWebService.ws_CheckTimeStamp(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), shipNo, timeStamp) == "111")
                    //if (wmsweb.ws_CheckTimeStamp(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), shipNo, timeStamp) == "111")
                    {
                        WMSWebService.ws_Update_AutoEmailSendFlag(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), Convert.ToInt32(dr["ID"]));
                        WMSWebService.ws_UpdateTimeStamp(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), shipNo);
                        //wmsweb.ws_Update_AutoEmailSendFlag(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), Convert.ToInt32(dr["ID"]));
                        //wmsweb.ws_UpdateTimeStamp(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), shipNo);
                    }
                    else
                        Response.Write(this.CreateMessageBox("The Status of Shipment Case No. " + shipNo + " had been changed by another user already."));
                }
            }
            else
            {
                if (this.dtgresult.Items.Count > 0)
                {
                    for (i = 0; i <= this.dtgresult.Items.Count - 1; i++)
                    {
                        cb = ((CheckBox)this.dtgresult.Items[i].FindControl("Select"));

                        if (cb.Checked == true)
                        {
                            selected = true;
                            shipNo = Convert.ToDecimal(this.dtgresult.Items[i].Cells[1].Text);
                            timeStamp = this.GetSessionTimeStamp(shipNo);

                            if (WMSWebService.ws_CheckTimeStamp(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), shipNo, timeStamp) == "111")
                            //if (wmsweb.ws_CheckTimeStamp(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), shipNo, timeStamp) == "111")
                            {
                                WMSWebService.ws_Update_AutoEmailSendFlag(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), Convert.ToInt32(dtgresult.Items[i].Cells[dtgresult.Columns.Count - 1].Text));
                                WMSWebService.ws_UpdateTimeStamp(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), shipNo);
                                //wmsweb.ws_Update_AutoEmailSendFlag(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), Convert.ToInt32(dtgresult.Items[i].Cells[dtgresult.Columns.Count - 1].Text));
                                //wmsweb.ws_UpdateTimeStamp(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), shipNo);
                            }
                            else
                                Response.Write(this.CreateMessageBox("The Status of Shipment Case No. " + shipNo + " had been changed by another user already."));

                        }
                    }
                }
            }

            this.dtgresult.CurrentPageIndex = 0;
            Data();

            if (selected == false)
            {
                Response.Write(this.CreateMessageBox("Please choose at least one shipment to update status"));
                return;
            }

            this.SelectAll.Checked = false;
        }

        private void Data()
        {

            int searchtype = 1;
            if (rdoShipNo.Checked)
            {
                if (txtShipNo.Text.Trim() == "")
                {
                    this.lblmsg.Text = "Please Input ShipNo.";
                    this.lblmsg.Visible = true;
                    return;
                }
                searchtype = 1;
            }
            else if (rdoEmailType.Checked)
            {
                searchtype = 2;
            }
            int i;
            string strShipNo = "";
            DataSet SearchDetail = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("shipno", typeof(string)));

            if (txtShipNo.Text.Trim() != "")
            {
                string[] aShipNo = txtShipNo.Text.Trim().Split('\n');

                for (i = 0; i <= aShipNo.GetUpperBound(0); i++)
                {
                    decimal trydec;
                    if (!Decimal.TryParse(aShipNo[i], out trydec))
                    {
                        this.lblmsg.Text = "Invalid ShipNo.";
                        this.lblmsg.Visible = true;
                        return;
                    }
                    DataRow dr = dt.NewRow();
                    dr["shipno"] = aShipNo[i].ToString().Replace('\r', ' ').Trim();
                    dt.Rows.Add(dr);
                    strShipNo = strShipNo + aShipNo[i] + ",";
                }
                if (dt.Rows.Count > 0)
                    SearchDetail.Tables.Add(dt);
                //strShipNo = strShipNo.Substring(0, strShipNo.Length);
            }
            else
            {
                DataRow dr = dt.NewRow();
                dr["shipno"] = "";
                dt.Rows.Add(dr);
                SearchDetail.Tables.Add(dt);
            }

            DateTime emaildate;
            if (!DateTime.TryParseExact(cboYr.SelectedItem.Text.ToString() + "/" + (cboMon.SelectedIndex + 1).ToString() + "/" + (cboDay.SelectedIndex + 1).ToString(), "yyyy/M/d", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out emaildate))
            {
                this.lblmsg.Text = "Invalid Date.";
                this.lblmsg.Visible = true;
                return;
            }
            DataSet myDs = null;
            myDs = WMSWebService.ws_GetAutoEmailList(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), searchtype, SearchDetail, cboEmailType.SelectedValue, string.Format("{0:yyyy/MM/dd}", emaildate));
            //myDs = wmsweb.ws_GetAutoEmailList(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), searchtype, SearchDetail, cboEmailType.SelectedValue, string.Format("{0:yyyy/MM/dd}", emaildate));

            Session["myds"] = myDs;
            if (myDs != null)
            {
                this.lbltotal.Text = "Total Shipment : " + myDs.Tables[0].Rows.Count;
                this.lbltotal.Visible = true;


                myDs.Tables[0].DefaultView.Sort = ViewState["SortExpression"].ToString();

                this.dtgresult.DataSource = myDs.Tables[0].DefaultView;
                this.dtgresult.DataBind();
                this.dtgresult.Visible = true;
                this.lblmsg.Text = "";
            }
            else
            {
                this.lblmsg.Text = "No Record found!";
                this.lblmsg.Visible = true;
            }
        }

        private string GetSessionTimeStamp(decimal prmShipNo)
        {
            int i;
            DataView x;

            for (i = 0; i <= ((DataSet)Session["myds"]).Tables[0].Rows.Count - 1; i++)
            {
                DataRow dr = ((DataSet)Session["myds"]).Tables[0].Rows[i];
                if (Convert.ToDecimal(dr["ShipNo"]) == prmShipNo)
                    return dr["LastModified"].ToString();

            }
            return "";
        }
        protected void EnableAfterFinish()
        {
            this.Progressdiv.Disabled = false;
            this.btnSearch.Enabled = true;
            this.btnSearch.Text = "Search";
        }
    }

}