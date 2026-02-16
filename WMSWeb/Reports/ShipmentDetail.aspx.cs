using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Shipments_ShipmentDetail : AdminBasePage
    {
        //SOMSWebService_Mandy.SOMSWebService SOMSWebService1 = new SOMSWebService_Mandy.SOMSWebService();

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
            if (!Page.IsPostBack)
            {
                Session["MyShipNo"] = Request.QueryString["MyShipNo"].ToString();

                ArrayList shipDetail = new ArrayList();

                shipDetail.AddRange(SOMSWebService.GetShipmentDetail(decimal.Parse(Session["MyShipNo"].ToString())));

                int i = 0;
                for (i = 0; i <= shipDetail.Count - 1; i++)
                {
                    if (i == 20)
                        ((HyperLink)this.ShipmentDetailTable.Rows[i].Cells[1].Controls[0]).Text = shipDetail[i].ToString();
                    else
                        ((Label)this.ShipmentDetailTable.Rows[i].Cells[1].Controls[0]).Text = shipDetail[i].ToString();
                }

                if (shipDetail.Count != 0)
                {
                    if (shipDetail[shipDetail.Count - 1] != "False")
                    {
                        ((HyperLink)this.ShipmentDetailTable.Rows[20].Cells[1].Controls[0]).Text = "Track the shipment";

                        string url = SOMSWebService.GetCourierTrackingURL(shipDetail[20].ToString());
                        ((HyperLink)this.ShipmentDetailTable.Rows[20].Cells[1].Controls[0]).NavigateUrl = url.Replace("<AWBHERE>", shipDetail[19].ToString());
                    }
                }

                //if (SOMSWebService1.CheckUserDept(Globals.LoggedinUserID().ToString()) == false)
                //    this.PanelRNF.Visible = false;

                //else
                //{

                #region CC Information

                //    this.PanelRNF.Visible = true;
                //    DataTable MyResultDT, TCODT, HotListDT;
                //    DataSet MyDt;
                //    DataRow MyRow;

                //    MyResultDT = CreateDataTable();
                //    TCODT = SOMSWebService1.GetTCODetails(Convert.ToInt32(Session["MyShipNo"])).Tables[0];

                //    if (TCODT.Rows.Count == 0)
                //    {
                //        this.PanelRNF.Visible = false;
                //        return;
                //    }

                //    MyDt = SOMSWebService1.CheckWatchListTCO(Convert.ToInt32(Session["MyShipNo"]));
                //    MyRow = MyResultDT.NewRow();
                //    MyRow["CaseType"] = "TCO";
                //    MyRow["Value"] = TCODT.Rows[0]["TCO"];

                //    if (MyDt.Tables[0].Rows.Count > 0)
                //    {
                //        MyRow["RNFMatching"] = "YES";
                //        MyRow["FraudLevel"] = MyDt.Tables[0].Rows[0]["FraudLevel"];
                //        MyRow["TCO"] = MyDt.Tables[0].Rows[0]["TCO"];

                //    }
                //    else
                //        MyRow["RNFMatching"] = "NO";


                //    //Check HotList
                //    // HotListDT = MyClsRNF.CheckHotList(2, TCODT.Rows(0).Item("TCO"))
                //    HotListDT = SOMSWebService1.CheckHotList(2, TCODT.Rows[0]["TCO"].ToString()).Tables[0];
                //    if (HotListDT.Rows.Count > 0)
                //        MyRow["HotListMatching"] = "YES";
                //    else
                //        MyRow["HotListMatching"] = "NO";


                //    MyResultDT.Rows.Add(MyRow);

                //    //Check TCOName
                //    string TCOName;
                //    TCOName = TCODT.Rows[0]["CheckName"].ToString();
                //    //MyDT = MyClsRNF.CheckWatchListName(TCOName)
                //    MyDt = SOMSWebService1.CheckWatchListName(TCOName);

                //    if (MyDt.Tables[0].Rows.Count > 0)
                //    {
                //        //TCOName VS WatchList CheckName
                //        MyRow = MyResultDT.NewRow();
                //        MyRow[0] = "TCOName verus CheckName";
                //        MyRow["Value"] = TCOName;
                //        if ((MyDt.Tables[0].Rows[0]["ChequeNameTCO"]) == null)
                //            MyRow["RNFMatching"] = "NO";
                //        else
                //        {
                //            MyRow["RNFMatching"] = "YES";
                //            MyRow["FraudLevel"] = MyDt.Tables[0].Rows[0]["ChequeNameFraudLevel"];
                //            MyRow["TCO"] = MyDt.Tables[0].Rows[0]["ChequeNameTCO"];
                //        }

                //        //Check HotList
                //        //  HotListDT = MyClsRNF.CheckHotList(3, TCOName)
                //        HotListDT = SOMSWebService1.CheckHotList(3, TCOName).Tables[0];
                //        if (HotListDT.Rows.Count > 0)
                //            MyRow["HotListMatching"] = "YES";
                //        else
                //            MyRow["HotListMatching"] = "NO";

                //        MyResultDT.Rows.Add(MyRow);

                //        //TCOName VS WatchList CardHolderName
                //        MyRow = MyResultDT.NewRow();
                //        MyRow[0] = "TCOName verus CardHolderName";
                //        MyRow["Value"] = TCOName;
                //        if ((MyDt.Tables[0].Rows[0]["CardHolderTCO"]) == null)
                //            MyRow["RNFMatching"] = "NO";
                //        else
                //        {
                //            MyRow["RNFMatching"] = "YES";
                //            MyRow["FraudLevel"] = MyDt.Tables[0].Rows[0]["CardHolderFraudLevel"];
                //            MyRow["TCO"] = MyDt.Tables[0].Rows[0]["CardHolderTCO"];
                //        }

                //        //Check HotList
                //        // HotListDT = MyClsRNF.CheckHotList(3, TCOName)
                //        HotListDT = SOMSWebService1.CheckHotList(3, TCOName).Tables[0];
                //        if (HotListDT.Rows.Count > 0)
                //            MyRow["HotListMatching"] = "YES";
                //        else
                //            MyRow["HotListMatching"] = "NO";

                //        MyResultDT.Rows.Add(MyRow);
                //    }
                //    else
                //    {
                //        MyRow = MyResultDT.NewRow();
                //        MyRow[0] = "TCOName verus CheckName";
                //        MyRow["Value"] = TCOName;
                //        MyRow["RNFMatching"] = "NO";
                //        MyRow["HotListMatching"] = "NO";
                //        MyResultDT.Rows.Add(MyRow);
                //        MyRow = MyResultDT.NewRow();
                //        MyRow[0] = "TCOName verus CardHolderName";
                //        MyRow["Value"] = TCOName;
                //        MyRow["RNFMatching"] = "NO";
                //        MyRow["HotListMatching"] = "NO";
                //        MyResultDT.Rows.Add(MyRow);
                //    }

                //    //Check Referrer
                //    MyDt = SOMSWebService1.CheckWatchListReferrer(Convert.ToInt32(Session["MyShipNo"]));

                //    MyRow = MyResultDT.NewRow();
                //    MyRow[0] = "TCO verus ReferrerID";
                //    MyRow["Value"] = TCODT.Rows[0]["TCO"];
                //    if (MyDt.Tables[0].Rows.Count > 0)
                //    {
                //        MyRow["RNFMatching"] = "YES";
                //        MyRow["FraudLevel"] = MyDt.Tables[0].Rows[0]["FraudLevel"];
                //        MyRow["TCO"] = MyDt.Tables[0].Rows[0]["TCO"];
                //        MyRow["Referrer"] = MyDt.Tables[0].Rows[0]["Referrer"];
                //    }
                //    else
                //        MyRow["RNFMatching"] = "NO";


                //    //Check HotList
                //    //   HotListDT = MyClsRNF.CheckHotList(2, TCODT.Rows(0).Item("TCO"))
                //    HotListDT = SOMSWebService1.CheckHotList(2, TCODT.Rows[0]["TCO"].ToString()).Tables[0];
                //    if (HotListDT.Rows.Count > 0)
                //        MyRow["HotListMatching"] = "YES";
                //    else
                //        MyRow["HotListMatching"] = "NO";

                //    MyResultDT.Rows.Add(MyRow);


                //    //Get CC Details
                //    DataTable CCDt;
                //    string CCNo, CCName;
                //    //   CCDt = MyClsRNF.GetCCDetails(Session("MyShipNo"))
                //    CCDt = SOMSWebService1.GetCCDetails(Convert.ToInt32(Session["MyShipNo"])).Tables[0];

                //    if (CCDt.Rows.Count > 0)
                //    {

                //        //Check CC
                //        MyRow = MyResultDT.NewRow();
                //        MyRow[0] = "Credit Card No.";
                //        var cardno = CCDt.Rows[0]["CardNo"].ToString();
                //        CCNo = SOMSWebService1.Decrypt(cardno);
                //        MyRow["Value"] = CCNo.Substring(0, 4) + "-xxxx-xxxx-" + CCNo.Substring(CCNo.Length - 5, 4);

                //        //MyDT = MyClsRNF.CheckWatchListCC(CCNo)
                //        MyDt = SOMSWebService1.CheckWatchListCC(CCNo);

                //        if (MyDt.Tables[0].Rows.Count == 0)
                //            MyRow["RNFMatching"] = "NO";
                //        else
                //        {
                //            MyRow["RNFMatching"] = "YES";
                //            MyRow["FraudLevel"] = MyDt.Tables[0].Rows[0]["FraudLevel"];
                //            MyRow["TCO"] = MyDt.Tables[0].Rows[0]["TCO"];
                //        }

                //        //Check HotList
                //        //  HotListDT = MyClsRNF.CheckHotList(1, CCNo)
                //        HotListDT = SOMSWebService1.CheckHotList(1, CCNo).Tables[0];
                //        if (HotListDT.Rows.Count > 0)
                //            MyRow["HotListMatching"] = "YES";
                //        else
                //            MyRow["HotListMatching"] = "NO";

                //        MyResultDT.Rows.Add(MyRow);

                //        //Check CCName
                //        //    CCName = MyClsRNF.Decrypt(CCDt.Rows(0).Item("CardName"))
                //        CCName = SOMSWebService1.Decrypt(CCDt.Rows[0]["CardName"].ToString());
                //        // MyDT = MyClsRNF.CheckWatchListName(CCName)
                //        MyDt = SOMSWebService1.CheckWatchListName(CCName);

                //        if (MyDt.Tables[0].Rows.Count > 0)
                //        {

                //            //CCName VS WatchList CheckName
                //            MyRow = MyResultDT.NewRow();
                //            MyRow[0] = "CCName verus CheckName";
                //            MyRow["Value"] = CCName;
                //            if ((MyDt.Tables[0].Rows[0]["ChequeNameTCO"]) == null)
                //                MyRow["RNFMatching"] = "NO";
                //            else
                //            {
                //                MyRow["RNFMatching"] = "YES";
                //                MyRow["FraudLevel"] = MyDt.Tables[0].Rows[0]["ChequeNameFraudLevel"];
                //                MyRow["TCO"] = MyDt.Tables[0].Rows[0]["ChequeNameTCO"];
                //            }

                //            //Check HotList
                //            //   HotListDT = MyClsRNF.CheckHotList(3, CCName)
                //            HotListDT = SOMSWebService1.CheckHotList(3, CCName).Tables[0];
                //            if (HotListDT.Rows.Count > 0)
                //                MyRow["HotListMatching"] = "YES";
                //            else
                //                MyRow["HotListMatching"] = "NO";

                //            MyResultDT.Rows.Add(MyRow);

                //            //CCName VS WatchList CardHolderName
                //            MyRow = MyResultDT.NewRow();
                //            MyRow[0] = "CCName verus CardHolderName";
                //            MyRow["Value"] = CCName;
                //            if ((MyDt.Tables[0].Rows[0]["CardHolderTCO"]) == null)
                //                MyRow["RNFMatching"] = "NO";
                //            else
                //            {
                //                MyRow["RNFMatching"] = "YES";
                //                MyRow["FraudLevel"] = MyDt.Tables[0].Rows[0]["CardHolderFraudLevel"];
                //                MyRow["TCO"] = MyDt.Tables[0].Rows[0]["CardHolderTCO"];
                //            }

                //            //Check HotList
                //            //    HotListDT = MyClsRNF.CheckHotList(3, CCName)
                //            HotListDT = SOMSWebService1.CheckHotList(3, CCName).Tables[0];
                //            if (HotListDT.Rows.Count > 0)
                //                MyRow["HotListMatching"] = "YES";
                //            else
                //                MyRow["HotListMatching"] = "NO";

                //            MyResultDT.Rows.Add(MyRow);
                //        }
                //        else
                //        {
                //            MyRow = MyResultDT.NewRow();
                //            MyRow[0] = "CCName verus CheckName";
                //            MyRow["Value"] = CCName;
                //            MyRow["RNFMatching"] = "NO";
                //            MyRow["HotListMatching"] = "NO";
                //            MyResultDT.Rows.Add(MyRow);
                //            MyRow = MyResultDT.NewRow();
                //            MyRow[0] = "CCName verus CardHolderName";
                //            MyRow["Value"] = CCName;
                //            MyRow["RNFMatching"] = "NO";
                //            MyRow["HotListMatching"] = "NO";
                //            MyResultDT.Rows.Add(MyRow);
                //        }
                //    }


                //    gvRNF.Visible = true;
                //    gvRNF.DataSource = MyResultDT;
                //    gvRNF.DataBind();


                //    //Set Up Verification Interface 
                //    this.btnApprove.Visible = false;
                //    this.btnDisApprove.Visible = false;
                //    this.cboReason.Visible = false;
                //    this.txtReason.Visible = false;
                //    this.btnNextCase.Visible = false;

                //    // MyDT = MyClsVerification.GetLatestShipStatus(Session("MyShipNo"))
                //    MyDt = SOMSWebService1.GetLatestShipStatus(Convert.ToInt32(Session["MyShipNo"]));

                //    if (MyDt.Tables[0].Rows[0]["StatusID"].ToString() == "21")
                //    //    If MyClsVerification.CheckVerificationStatus(Session("MyShipNo")) = True Then
                //    {
                //        //if (SOMSWebService1.CheckVerificationStatus(Convert.ToInt32(Session["MyShipNo"])) == true)
                //        //{
                //        this.btnApprove.Visible = true;
                //        this.btnDisApprove.Visible = true;
                //        this.cboReason.Visible = true;
                //        this.txtReason.Visible = true;
                //        this.btnNextCase.Visible = true;
                //        //Set up Disapprove Reason
                //        CreateDisapproveReason();
                //        //}
                //    }
                //    //}
                //}


                //var user = QI.BLL.WMS.User.GetUserByID(Globals.LoggedinUserID().Value);
                //PanelRNF.Visible = (user.DepartmentID == "RNF");
                #endregion
            }
        }

        private DataTable CreateDataTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add(new DataColumn("CaseType", typeof(string)));
            dt.Columns.Add(new DataColumn("Value", typeof(string)));
            dt.Columns.Add(new DataColumn("RNFMatching", typeof(string)));
            dt.Columns.Add(new DataColumn("HotListMatching", typeof(string)));
            dt.Columns.Add(new DataColumn("FraudLevel", typeof(string)));
            dt.Columns.Add(new DataColumn("TCO", typeof(string)));
            dt.Columns.Add(new DataColumn("Referrer", typeof(string)));
            dt.Columns.Add(new DataColumn("CardNo", typeof(string)));

            return dt;
        }

        //commnet to remove credit card info
        //private void CreateDisapproveReason()
        //{
        //    this.cboReason.Items.Add("");
        //    this.cboReason.Items.Add("Advance Pick Up");
        //    this.cboReason.Items.Add("Advance Shipment");
        //    this.cboReason.Items.Add("Charge Back");
        //    this.cboReason.Items.Add("Duplicate Transaction");
        //    this.cboReason.Items.Add("From OP to PP");
        //    this.cboReason.Items.Add("Put on hold by RNF");
        //    this.cboReason.Items.Add("Refund");
        //    this.cboReason.Items.Add("Return draft");
        //    this.cboReason.Items.Add("Others");
        //}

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

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            VerificationProcess("PAS");
        }

        protected void btnDisApprove_Click(object sender, EventArgs e)
        {
            //comment to remove credit card logic
            //if (cboReason.SelectedItem.Value == "")
            //{
            //    Response.Write(CreateMessageBox("You must select a Reason when you Disapprove !"));
            //    return;
            //}

            VerificationProcess("FAL");
        }

        private void VerificationProcess(string newVerificationStatus)
        {
            //DataSet ui = new DataSet();
            //ui = SOMSWebService1.GetUserInfoDataSet(Globals.LoggedinUserID().ToString());
            DataSet MyDt;
            string MyMsg = "";
            ArrayList param = new ArrayList();
            string errorString;
            //string departmentID = ui.Tables[0].Rows[0]["DepartmentID"].ToString();
            //string userID = Globals.LoggedinUserID().ToString();
            //int accessLevelID = Convert.ToInt32(ui.Tables[0].Rows[0]["AccessLevelID"]);

            string departmentID = "MIS";
            string userID = "System";
            int accessLevelID = 100;

            MyDt = SOMSWebService.GetLatestShipStatus(Convert.ToInt32(Session["MyShipNo"]));

            //Check if the Shipment is verified already or not
            if (MyDt.Tables[0].Rows[0]["StatusID"].ToString() == "22" ||
                MyDt.Tables[0].Rows[0]["StatusID"].ToString() == "23")
                MyMsg = MyMsg + "You are not allowed to ReApprove Shipment Case No. " + Session["MyShipNo"].ToString() + "\n";
            else
            {
                //InValid TCType
                if (SOMSWebService.CheckValidTCType(Convert.ToInt32(Session["MyShipNo"])) == "9")
                {
                    MyMsg = MyMsg + "Shipment Case No. " + Session["MyShipNo"].ToString() + " had an Invalid TCType !" + "\n";

                    //MyClsVerification.AddVerificationLog(Session("MyShipNo"), _
                    //    "MIS", "FAL", "System", "Invalid TCType", 1)
                    SOMSWebService.AddVerificationLog(Convert.ToInt32(Session["MyShipNo"]), "MIS", "FAL", "System", "Invalid TCType", 1);
                }
                else
                {
                    //Valid TCType
                    param.Add(Session["MyShipNo"]);
                    param.Add(departmentID);
                    param.Add(newVerificationStatus);
                    param.Add(userID);

                    string MyReason;
                    //MyReason = cboReason.SelectedItem.Text;
                    //if (txtReason.Text.Trim() != "")
                    //    MyReason = MyReason + " " + txtReason.Text.Trim();

                    //param.Add(MyReason);
                    param.Add(accessLevelID);

                    errorString = "";
                    SOMSWebService.VServer_AddVerificationLog(param.ToArray(), ref errorString);
                    if (errorString != "")
                    {
                        MyMsg = errorString + "\n";
                        //this.lblVerificationMsg.Visible = false;
                    }
                    //else
                    //    this.lblVerificationMsg.Visible = true;

                    param.Clear();
                }
            }

            if (MyMsg != "")
                Response.Write(CreateMessageBox(MyMsg));


            //Disable the Verification Interface
            //this.btnApprove.Visible = false;
            //this.btnDisApprove.Visible = false;
            //this.cboReason.Visible = false;
            //this.txtReason.Visible = false;
        }

        protected void btnNextCase_Click(object sender, EventArgs e)
        {
            DataTable RNFDt;
            int x, MyShipNo;

            RNFDt = SOMSWebService.GetAllRNFCases().Tables[0];
            RNFDt.DefaultView.Sort = "ShipNo";

            MyShipNo = Convert.ToInt32(Session["MyShipNo"]);
            MyShipNo = MyShipNo + 1;
            x = RNFDt.DefaultView.Find(MyShipNo);

            while (x == -1)
            {
                MyShipNo = MyShipNo + 1;
                x = RNFDt.DefaultView.Find(MyShipNo);
            }

            if (x < RNFDt.Rows.Count)
            {
                string URL;
                URL = "../Shipments/ShipmentDetail.aspx?ShipNo=" + RNFDt.Rows[x]["ShipNo"].ToString();
                Server.Transfer(URL);
            }
            else
                this.Response.Write(CreateMessageBox("This is the Last Case already !"));

        }
    }
}
