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
using QI;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Reports_VerificationForm : AdminBasePage
    {
        //SOMSWebService_Mandy.SOMSWebService SOMSWebService = new SOMSWebService_Mandy.SOMSWebService();

        #region Utility

        private QI.BLL.SOMS.SOMSWebService _qServer;
        private QI.BLL.SOMS.SOMSWebService SOMSWebService
        {
            get
            {
                if (_qServer == null)
                {
                    _qServer = new QI.BLL.SOMS.SOMSWebService();
                    _qServer.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                    _qServer.SetPolicy("ClientPolicy");
                    _qServer.Timeout = 5 * 60 * 1000;
                }
                return _qServer;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
                return;

            this.lblError.Visible = false;
            this.plGvResult.Visible = false;
            this.btnExport.Visible = true;

            if (this.ViewState["SortExpression"] == null)
                this.ViewState["SortExpression"] = "ShipNo ASC";
            SetupRemarkDDL();
            //this.SearchControl1.Setup(Me)
            SetupUIElements(0);
            this.SelectAll.Visible = false;
            this.PageTable.Visible = false;

            //for disable button after click
            PostBackOptions optionsSearch = new PostBackOptions(AcceptBtn);
            AcceptBtn.OnClientClick = "disableButtonOnClick(this, '',''); ";
            AcceptBtn.OnClientClick += ClientScript.GetPostBackEventReference(optionsSearch);

            //for disable button after click
            PostBackOptions optionsSubmit = new PostBackOptions(BanBtn);
            BanBtn.OnClientClick = "disableButtonOnClick(this, '',''); ";
            BanBtn.OnClientClick += ClientScript.GetPostBackEventReference(optionsSubmit);
        }

        //private void Page_PreRender(object sender, EventArgs e)
        //{
        //    //SetupSelectSingleClientScript();
        //    //SetupSelectAllClientScript();
        //    //SetupConfirmBoxClientScript();

        //    //if (!this.IsClientScriptBlockRegistered("SearchOption"))
        //    //    this.RegisterClientScriptBlock("SearchOption", this.SearchControl1.SearchOptionClientScript);


        //    //if (!this.IsClientScriptBlockRegistered("RangeCheck"))
        //    //    this.RegisterClientScriptBlock("RangeCheck", this.SearchControl1.RangeValidateClientScript);

        //}

        protected void SearchBtn_Click(object sender, EventArgs e)
        {
            //Handles SearchControl1.SearchButtonClick
            this.gvResult.PageIndex = 0;

            try
            {
                this.SetupDataGrid(true);
            }
            catch (Exception expt)
            {
                if (expt.Message.ToString().Contains("The operation has timed out"))
                {
                    PopupMsg("Operation Timeout. Please input more valid parameters to filter the records.");
                    return;
                }
                else
                {
                    throw expt;
                }
            }
        }

        protected void ResetBtn_Click(object sender, EventArgs e)
        {
            //Handles SearchControl1.ResetButtonClick
            this.SearchControl1.ResetButton();
            this.RemarkDDL.SelectedIndex = 0;
            this.SetupUIElements(0);
            this.SelectAll.Visible = false;
            this.PageTable.Visible = false;
            this.gvResult.Visible = false;
        }

        [Obsolete("no longer use", true)]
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

        #region "Registering Client Script"

        [Obsolete("no longer use", true)]
        private void SetupConfirmBoxClientScript()
        {

            string ss = "<SCRIPT language='JavaScript'>" + "\r\n";
            ss += "<!--" + "\r\n";
            ss += "function OnClick()" + "\r\n";
            ss += "{" + "\r\n";
            ss += "return confirm('Do you want to apply the change?');" + "\r\n";
            ss += "}" + "\r\n";
            ss += "//-->" + "\r\n";
            ss += "</SCRIPT>" + "\r\n";

            if (!this.IsClientScriptBlockRegistered("Confirm Change"))
                this.RegisterClientScriptBlock("Confirm Change", ss);


            this.AcceptBtn.Attributes.Add("onClick", "return OnClick();");
            this.BanBtn.Attributes.Add("onClick", "return OnClick();");
        }

        [Obsolete("no longer use", true)]
        private void SetupSelectSingleClientScript()
        {
            string cs = "<SCRIPT language='JavaScript'>" + "\r\n";
            cs += "<!--" + "\r\n";
            cs += "function Select()" + "\r\n";
            cs += "{" + "\r\n";
            cs += "var checkBoxAll = document.getElementById('SelectAll');" + "\r\n";
            cs += "var checkBoxSingle;" + "\r\n";
            cs += "var t = document.getElementById('gvResult');" + "\r\n";
            cs += "var ok;" + "\r\n";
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
            cs += "if (ok)" + "\r\n";
            cs += "checkBoxAll.checked = true;" + "\r\n";
            cs += "else" + "\r\n";
            cs += "checkBoxAll.checked = false;" + "\r\n";
            cs += "}" + "\r\n";
            cs += "//-->" + "\r\n";
            cs += "</SCRIPT>" + "\r\n";

            if (!this.IsClientScriptBlockRegistered("SelectSingle"))
                this.RegisterClientScriptBlock("SelectSingle", cs);

        }

        [Obsolete("no longer use", true)]
        private void SetupSelectAllClientScript()
        {
            string ss = "<SCRIPT language='JavaScript'>" + "\r\n";
            ss += "<!--" + "\r\n";
            ss += "function OnSelectAll()" + "\r\n";
            ss += "{" + "\r\n";
            ss += "var checkBoxAll = document.getElementById('SelectAll');" + "\r\n";
            ss += "var checkBoxSingle;" + "\r\n";
            ss += "var t = document.getElementById('gvResult');" + "\r\n";
            ss += "var c;" + "\r\n";
            ss += "if (checkBoxAll.checked == true)" + "\r\n";
            ss += "{" + "\r\n";
            ss += "c = true;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "else" + "\r\n";
            ss += "{" + "\r\n";
            ss += "c = false;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "for (i = 1; i < t.rows.length; i++)" + "\r\n";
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

        #endregion

        protected void SetupRemarkDDL()
        {
            this.RemarkDDL.Items.Add("");
            this.RemarkDDL.Items.Add("Advance Pick Up");
            this.RemarkDDL.Items.Add("Advance Shipment");
            this.RemarkDDL.Items.Add("Charge Back");
            this.RemarkDDL.Items.Add("Duplicate Transaction");
            this.RemarkDDL.Items.Add("From OP to PP");
            this.RemarkDDL.Items.Add("Put on hold by RNF");
            this.RemarkDDL.Items.Add("Refund");
            this.RemarkDDL.Items.Add("Return draft");
            this.RemarkDDL.Items.Add("Others");
        }

        protected void gvResult_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        //Handles gvResult.PageIndexChanging
        {
            this.gvResult.PageIndex = e.NewPageIndex;
            this.gvResult.DataBind();
            this.SetupDataGrid(false);
        }

        protected void gvResult_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        //Handles gvResult.RowCommand
        {
            int RowIndex = int.Parse(e.CommandArgument.ToString().Trim());

            if (e.CommandName == "cmdOrderNo")
            {
                Session["rptOrderNo"] = ((Label)this.gvResult.Rows[RowIndex].FindControl("lnkOrderNo")).Text.Trim();
                Session["rptItemNo"] = Convert.ToInt32(((Label)this.gvResult.Rows[RowIndex].FindControl("lnkItemNo")).Text.Trim());

                //if (Session["rptOrderNo"].ToString() != "")
                //Response.Write(PopUp("OrderDetailsView.aspx", 760, 600).ToString());

            }

            if (e.CommandName == "cmdShip")
            {
                Session["MyShipNo"] = ((Label)this.gvResult.Rows[RowIndex].FindControl("lnkShip")).Text.Trim();

                //if (Session["MyShipNo"].ToString() != "" )
                //    Response.Write(PopUp("ShipmentDetail.aspx", 600, 400).ToString());

            }

            if (e.CommandName == "cmdStatus")
            {
                Session["MyShipNo"] = ((Label)this.gvResult.Rows[RowIndex].FindControl("lnkShip")).Text.Trim();

                //if (Session["MyShipNo"] != "" )
                //    Response.Write(PopUp("ShipmentHistoryView.aspx", 600, 300).ToString());

            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        //Handles btnExport.Click
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/vnd.ms-excel";
            Response.Charset = "";
            this.EnableViewState = false;
            System.IO.StringWriter sWriter = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataTable myExcel = ((DataView)Session["VerificationDB"]).Table;

            if (myExcel.Columns.Contains("StatusIdentifier"))
            {
                if (myExcel.Columns.CanRemove(myExcel.Columns["StatusIdentifier"]))
                {
                    myExcel.Columns.Remove("StatusIdentifier");
                    myExcel.Columns.Remove("DepartmentID");
                    myExcel.Columns.Remove("VStatusID");
                    myExcel.Columns.Remove("VRemark");
                    myExcel.Columns.Remove("Editable");
                }
            }

            GridView dgGrid = new GridView();
            dgGrid.DataSource = myExcel;
            dgGrid.DataBind();

            string strStyle;
            strStyle = "<style>.text { mso-number-format:\\@; } </style>";
            for (int intTemp = 0; intTemp <= myExcel.Rows.Count - 1; intTemp++)
            {
                dgGrid.Rows[intTemp].Cells[7].Attributes.Add("class", "text");
            }

            dgGrid.RenderControl(htWriter);

            string x = sWriter.ToString();

            x = "<head><meta http-equiv='Content-Language' content='en-us'>" +
                "<meta http-equiv='Content-Type' content='text/html; charset=big5'>" + strStyle + "</head>" + x;

            Response.Write(x);
            Response.End();
        }

        protected void SetupUIElements(int numberOfItem)
        {
            if (this.gvResult.PageIndex == 0)
                this.PrevBtn.Enabled = false;
            else
                this.PrevBtn.Enabled = true;


            if (this.gvResult.PageIndex == this.gvResult.PageCount - 1)
                this.NextBtn.Enabled = false;
            else
                this.NextBtn.Enabled = true;


            this.TotalLabel.Text = "Total Shipments: " + numberOfItem.ToString();
            this.PageNumTB.Text = (this.gvResult.PageIndex + 1).ToString();
            this.TotalPageLabel.Text = " of " + this.gvResult.PageCount.ToString();

            this.RemarkDDL.SelectedIndex = 0;
            this.SelectAll.Checked = false;
        }

        protected void SetupDataGrid(Boolean isFilterUsed)
        {
            int i;
            int numOfField;
            DataView transLog = new DataView();
            string verificationString;
            //string departmentString;
            string displayString = "";
            string shipNoHL;
            string ShipNo;

            QI.BLL.WMS.WarehouseSuppliment dtwarehouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(Session["WarehouseID"].ToString()));
            Session["Userwarehouseid"] = dtwarehouse.WarehouseID;

            if (isFilterUsed == true)
            {
                ArrayList param = new ArrayList();

                QI.BLL.WMS.User user = QI.BLL.WMS.User.GetUserByID(Convert.ToInt32(Session["UserID"].ToString()));
                param.Add(user.DepartmentID);
                param.Add(user.AccessLevelID);

                param.Add(user.UserName.ToString());
                param.AddRange(this.SearchControl1.GetAllParameters());
                transLog.Table = SOMSWebService.GetVerificaitonLog(param.ToArray(), Session["Userwarehouseid"].ToString()).Tables[0];
                this.ViewState["Filter"] = param.ToArray();
            }
            else
                transLog.Table = SOMSWebService.GetVerificaitonLog((object[])this.ViewState["Filter"], Session["Userwarehouseid"].ToString()).Tables[0];


            transLog.Sort = this.ViewState["SortExpression"].ToString();
            Session["VerificationDB"] = transLog;
            this.gvResult.DataSource = transLog;
            Session["Result"] = transLog;
            this.gvResult.DataBind();
            this.gvResult.Visible = true;

            this.SelectAll.Visible = true;
            this.PageTable.Visible = true;

            if (transLog.Count != 0)
            {
                this.lblError.Visible = false;
                this.plGvResult.Visible = true;

                numOfField = this.gvResult.Rows[0].Cells.Count;
                for (i = 0; i <= this.gvResult.Rows.Count - 1; i++)
                {
                    Label getlblShipNo = new Label();
                    getlblShipNo = ((Label)this.gvResult.Rows[i].FindControl("lnkShip"));

                    shipNoHL = getlblShipNo.Text;
                    verificationString = SOMSWebService.GetDepartmentVerification(Convert.ToDecimal(shipNoHL));

                    foreach (string departmentString in verificationString.Split(';'))
                        displayString += departmentString + "\r\n";

                    this.gvResult.Rows[i].Cells[1].Text = displayString;

                    displayString = "";

                    var cb = this.gvResult.Rows[i].FindControl("Select") as CheckBox;

                    if (cb == null)
                        continue;

                    Label getlblEditable = new Label();
                    getlblEditable = ((Label)this.gvResult.Rows[i].FindControl("lblEditable"));

                    if (getlblEditable.Text.ToUpper().Trim() != "TRUE")
                        cb.Enabled = false;
                    //else
                    //cb.Attributes.Add("onClick", "Select();");
                }
            }

            else  // - No Record Found - '
            {
                this.lblError.Visible = true;
                this.plGvResult.Visible = false;
            }

            this.SetupUIElements(transLog.Count);
        }

        public string ReverseOrder(int indexOfSpace, string currentSortExpression)
        {
            string order = currentSortExpression.Substring(indexOfSpace + 1);

            if (order == "ASC")
                return "DESC";
            else
                return "ASC";

        }

        protected void PrevBtn_Click(object sender, EventArgs e)
        //Handles PrevBtn.Click
        {
            if (this.gvResult.PageIndex == 0)
                return;


            this.gvResult.PageIndex = this.gvResult.PageIndex - 1;
            this.SetupDataGrid(false);
        }

        protected void NextBtn_Click(object sender, EventArgs e)
        //Handles NextBtn.Click
        {
            if (this.gvResult.PageIndex == this.gvResult.PageCount - 1)
                return;


            this.gvResult.PageIndex = this.gvResult.PageIndex + 1;
            this.SetupDataGrid(false);
        }

        protected void GoButton_Click(object sender, EventArgs e)
        //Handles GoBtn.Click
        {
            int pageNum;
            if (this.PageNumTB.Text == "")
                return;


            try
            {
                pageNum = Convert.ToInt32(this.PageNumTB.Text.ToString());
                if ((pageNum > this.gvResult.PageCount) || pageNum <= 0)
                    throw new Exception();

                this.gvResult.PageIndex = pageNum - 1;
            }
            catch (Exception ex) { }
            finally
            {
                this.SetupDataGrid(false);
            }

        }

        protected void VerificationBtn_Click(object sender, EventArgs e)
        //Handles AcceptBtn.Click, BanBtn.Click
        {
            //Dim ui As UserIdentity =this.Context.User.Identity
            ArrayList param = new ArrayList();
            string shipNo;
            string userID = Session["UserID"].ToString();
            QI.BLL.WMS.User user = QI.BLL.WMS.User.GetUserByID(Convert.ToInt32(userID));
            string departmentID = user.DepartmentID;
            int accessLevelID = Convert.ToInt32(user.AccessLevelID);
            string errorString;
            string summaryString;
            string newVerificationStatus;
            int i = 0;
            CheckBox cb = new CheckBox();

            bool selected = false;
            while (selected == false && i < this.gvResult.Rows.Count)
            {
                cb = ((CheckBox)this.gvResult.Rows[i].FindControl("Select"));
                if (cb.Checked == true)
                    selected = true;

                i = i + 1;
            }

            if (this.gvResult.Rows.Count == 0 ||
                (this.SelectAll.Checked == false && selected == false))
            {
                //this.Response.Write(this.CreateMessageBox("Please select at least one Shipment Case !"));
                PopupMsg("Please select at least one Shipment Case !");
                return;
            }

            if (((Button)sender).ID == "AcceptBtn")
                newVerificationStatus = "PAS";
            else
            {
                if (this.RemarkDDL.SelectedIndex == 0)
                {
                    PopupMsg("Remark can not be omitted when you DisApprove shipment(s)");
                    //this.Response.Write(this.CreateMessageBox("Remark can not be omitted when you DisApprove shipment(s)"));
                    return;
                }

                newVerificationStatus = "FAL";
            }

            summaryString = "";
            errorString = "";

            string MyMsg = "";

            if (this.SelectAll.Checked == true)
            {
                for (i = 0; i <= ((DataView)Session["VerificationDB"]).Count - 1; i++)
                {
                    shipNo = ((DataView)Session["VerificationDB"]).Table.Rows[i]["ShipNo"].ToString();

                    DataSet MyDt = SOMSWebService.GetLatestShipStatus(Convert.ToInt32(shipNo));

                    //Check if the Shipment is verified already or not
                    if (MyDt.Tables[0].Rows[0]["StatusID"].ToString() == "22" || MyDt.Tables[0].Rows[0]["StatusID"].ToString() == "23")
                        MyMsg = MyMsg + "You are not allowed to ReApprove Shipment Case No. " + shipNo + "\n";
                    else
                    {
                        //InValid TCType
                        if (SOMSWebService.CheckValidTCType(Convert.ToInt32(shipNo)) == "9")
                        {
                            MyMsg = MyMsg + "Shipment Case No. " +
                               shipNo + " had an Invalid TCType !" + "\n";

                            SOMSWebService.AddVerificationLog(Convert.ToInt32(shipNo), "MIS", "FAL",
                              "System", "Invalid TCType", 1);
                        }
                        else
                        {
                            //Valid TCType
                            param.Add(shipNo);
                            param.Add(departmentID);
                            param.Add(newVerificationStatus);
                            param.Add(user.UserName.ToString());
                            param.Add(this.RemarkDDL.SelectedItem.Text);
                            param.Add(accessLevelID);

                            errorString = "";
                            SOMSWebService.VServer_AddVerificationLog(param.ToArray(), ref errorString);
                            if (errorString != "")
                                summaryString = errorString + "\n";
                            param.Clear();
                        }
                    }
                }
            }
            else if (this.SelectAll.Checked == false)
            {
                for (i = 0; i <= this.gvResult.Rows.Count - 1; i++)
                {
                    cb = ((CheckBox)this.gvResult.Rows[i].FindControl("Select"));

                    if (cb.Checked == true && cb.Enabled == true)
                    {

                        Label getlblShipNo = new Label();
                        getlblShipNo = ((Label)this.gvResult.Rows[i].FindControl("lnkShip"));

                        shipNo = getlblShipNo.Text;

                        DataSet MyDt = SOMSWebService.GetLatestShipStatus(Convert.ToInt32(shipNo));

                        //Check if the Shipment is verified already or not
                        if (MyDt.Tables[0].Rows[0]["StatusID"].ToString() == "22" || MyDt.Tables[0].Rows[0]["StatusID"].ToString() == "23")
                            MyMsg = MyMsg + "You are not allowed to ReApprove Shipment Case No. " + shipNo + "\n";
                        else
                        {
                            //InValid TCType
                            if (SOMSWebService.CheckValidTCType(Convert.ToInt32(shipNo)) == "9")
                            {
                                MyMsg = MyMsg + "Shipment Case No. " +
                                   shipNo + " had an Invalid TCType !" + "\n";

                                SOMSWebService.AddVerificationLog(Convert.ToInt32(shipNo), "MIS", "FAL",
                                  "System", "Invalid TCType", 1);
                            }
                            else
                            {
                                //Valid TCType
                                param.Add(shipNo);
                                param.Add(departmentID);
                                param.Add(newVerificationStatus);
                                param.Add(user.UserName.ToString());
                                param.Add(this.RemarkDDL.SelectedItem.Text);
                                param.Add(accessLevelID);

                                errorString = "";
                                SOMSWebService.VServer_AddVerificationLog(param.ToArray(), ref errorString);
                                if (errorString != "")
                                    summaryString = errorString + "\n";
                                param.Clear();
                            }
                        }
                    }


                }
            }

            if (MyMsg != "")
                PopupMsg(MyMsg);
            //this.Response.Write(this.CreateMessageBox(MyMsg));


            if (summaryString == "")
            {
                this.gvResult.PageIndex = 0;
                this.SetupDataGrid(false);
            }
            else
                PopupMsg(summaryString);
            //this.Response.Write(this.CreateMessageBox(summaryString));

        }

        public string PopUp(string URL, int intwidth, int intheight)
        {

            string MyStr;
            MyStr = "<script language='javascript'>" +
                    "var popWin = null;" +
                    "{popWin = window.open('', 'myWin', 'scrollbars,resizable,width=" + intwidth + ",height=" + intheight + ",left=100,top=50');} " +
                    "if (popWin != null) {" +
                    "if (popWin.opener == null) {" +
                    "popWin.opener = self; " +
                    "}" +
                    "popWin.location.href = '" + URL + "';" +
                    "}" +
                   "</script>";
            return MyStr;
        }

        protected void gvResult_Sorting(object sender, System.Web.UI.WebControls.GridViewSortEventArgs e)
        //Handles gvResult.Sorting
        {
            int indexOfSpace = this.ViewState["SortExpression"].ToString().IndexOf(" ");
            string currentSort = this.ViewState["SortExpression"].ToString();

            if (string.Compare(e.SortExpression, currentSort.Substring(0, indexOfSpace), true) == 0)
                this.ViewState["SortExpression"] = e.SortExpression + " " + this.ReverseOrder(indexOfSpace, currentSort);
            else
                this.ViewState["SortExpression"] = e.SortExpression + " ASC";


            this.SetupDataGrid(false);
        }
    }
}
