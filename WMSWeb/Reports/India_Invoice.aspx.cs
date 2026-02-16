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
using System.Data.OleDb;
using Excel;

namespace QI.UI.Admin
{
    public partial class India_Invoice : AdminBasePage
    {
        string strPath = ConfigurationSettings.AppSettings["FolderPath"].ToString();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Reportlink.Visible = false;
            }
            base.Page_Load(sender, e);
        }

        private string getInvDeChain(string CompanyName, string CompanyAddr, string ChallanNo, string IRName, string Addr1, string Addr2, string City, string Zipcode, string state, string Country, string Homeno, string Prodcode, string Prodname, string Qty)
        {
            string strInv;
            strInv = "<HTML><HEAD><TITLE>IndiaInvoice_Print</TITLE></HEAD><BODY>" +
            "<P><TABLE cellSpacing=1 cellPadding=1  width=80% border=0><TR><TD ><P align=center><STRONG><FONT face=Verdana size=5>" + CompanyName + "</FONT></STRONG></P></TD><TR>" +
            "<TD><P align=center><FONT face=Verdana size=4><STRONG>" + CompanyAddr + "</STRONG></FONT></P></TD></TR><TR></TR>" +
            "<TR><TD vAlign=bottom height=50><P align=center><STRONG><FONT face=Verdana size=2>DELIVERY CHALLAN</FONT></STRONG></P></TD></TR><TR>" +
            "<TD></TD></TR><TR><TD>______________________________________________________________________________________________________</TD></TR>" +
            "</TABLE></P><P><TABLE cellSpacing=1 cellPadding=1 width = 100% border=0><TR><TD width= 10%><STRONG><FONT face=Verdana size=1>To</FONT></STRONG></TD>" +
            "<TD><FONT face=Verdana size=1>" + IRName + "</FONT></TD><TD height = 20><FONT face=Verdana size=1><STRONG>Delivery Challan No</STRONG></FONT></TD>" +
            "<TD height = 20><FONT face=Verdana size=1>" + ChallanNo + "</FONT></TD></TR><TR><TD></TD><TD><FONT  face='Verdana' color=#000000 size=1>" +
                //amend ""
            Addr1 + "</FONT></TD><TD height = 20><FONT face=Verdana size=1><STRONG>Date</STRONG></FONT></TD><TD height = 20><FONT face=Verdana size=1>" + DateTime.Now.ToShortDateString() + "</FONT></TD></TR><TR><TD><FONT face=Verdana size=1></FONT></TD>" +
            "<TD><FONT FONT-SIZE: 7pt face='Verdana' color=#000000 size=1>" + Addr2 + "</FONT></STRONG></TD><TD height = 20><FONT face=Verdana size=1><STRONG>Area Code</STRONG></FONT></TD><TD height = 20><FONT face=Verdana size=1>" + Zipcode + "</FONT></TD>" +
            "</TR><TR><TD><FONT face=Verdana size=1></FONT></TD><TD><FONT FONT face=Verdana color=#000000 size=1>" +
                //amend ""
            City + "</FONT></TD><TD height = 20><FONT face=Verdana size=1><STRONG>CST No</STRONG></FONT></TD><TD height=20><FONT face=Verdana size=1>27680099290</FONT></TD>" +
            "</TR><TR><TD><FONT face=Verdana size=1></FONT></TD><TD><FONT FONT face=Verdana color=#000000 size=1>" + Zipcode + "</FONT></TD><TD height =20><FONT face=Verdana size=1><STRONG>VAT TIN No</STRONG></FONT></TD>" +
            "<TD height = 20><FONT face=Verdana size=1>27680099290</FONT></TD></TR><TR><TD><FONT face=Verdana size=1></FONT></TD><TD><FONT FONT face=Verdana color=#000000 size=1>" +
                //amend ""
            state + "</FONT></TD><TD><FONT face=Verdana size=1></FONT></TD><TD><FONT face=Verdana size=1></FONT></TD></TR><TR><TD><FONT face=Verdana size=1></FONT></TD>" +
            "<TD><FONT face=Verdana color=#000000 size=1>" + Country + "</FONT></TD><TR><TD><FONT face=Verdana size=1></FONT></TD><TD></TD></TR>" +
            "<TD><FONT face=Verdana size=1></FONT></TD><TD><FONT face=Verdana size=1></FONT></TD></TR><TR><TD><FONT face=Verdana size=1></FONT></TD>" +
            "<TD><FONT face=Verdana color=#000000 size=1>" + Homeno + "</FONT></TD><TR><TD><FONT face=Verdana size=1></FONT></TD><TD></TD></TR>" +
            "<TR><TD></TD><TD height=20></TD><TD></TD><TD></TD></TR></TABLE>" +
            "</P><P><TABLE borderColor=#000000 cellSpacing=0 cellPadding=0 width=90% border=1>" +
            "<TR><TD><FONT size=1><FONT face=Verdana><STRONG>No</STRONG></FONT></FONT>" +
            "</TD><TD><B><FONT face=Verdana color=#000000 size=1>Particulars</FONT></B></TD><TD><FONT face=Verdana size=1>&nbsp;</FONT></TD>" +
            "<TD><P align=right><B><FONT FONT face=Verdana color=#000000 size=1>Quantity</FONT></B></P></TD>" +
            "</TR><TR><TD vAlign=top><FONT FONT  face=Verdana color=#000000 size=1>1</FONT></TD><TD valign = top height = 300><FONT face=Verdana color=#000000 size=1>" +
                // amend ""
            Prodcode + "        " + Prodname + "</FONT></TD><TD width = 200><FONT  face=Verdana color=#000000 size=1>&nbsp;</FONT></TD>" +
            "<TD  vAlign=top><P align=right><FONT  face=Verdana color=#000000 size=1>" + Qty + "</FONT></P></TD></TR></TABLE></P>" +
            "<P><TABLE  height=16 cellSpacing=1 cellPadding=1 width=100% border=0><TR><TD><FONT FONT face=Verdana color=#000000 size=1>Received the above goods in Good Condition.</FONT></TD>" +
            "<TD></TD><TD width = 250></TD><TD><FONT FONT face=Verdana color=#000000 size=1>For QUESTNET ENTERPRISES INDIA PVT.LTD.</FONT></TD></TR><br><br><br><TR><TD></TD><TD></TD></TR><TR>" +
            "<TD></TD><TD></TD><TD></TD><TD vAlign=bottom height=50><P align=left>_______________________________</P></TD></TR></TABLE></P><P></P></FONT></BODY></HTML>";

            //  "<TD><P align=right><FONT FONT face=Verdana color=#000000 size=1>For QUESTNET ENTERPRISES INDIA PVT.LTD.</FONT></P></TD></TR><br><TR><TD></TD><TD><IMG height=80 src=../images/Sign.jpg  width=350 align=right></TD></TR><TR>"  +
            return strInv;
        }
        private string getInvoice(string CompanyName, string CompanyAddr, string ChallanNo, string IRName, string Addr1, string Addr2, string City, string Zipcode, string state, string Country, string Homeno, string Prodcode, string Prodname, string Qty, string InvoiceNo, string Orderno, string Courier, Decimal SellPrice, Decimal ShipFee, string TaxRate, Decimal Taxamount, Decimal TaxTotal, Decimal Total, string TotalName, string AWB)
        {

            string strInvoice;
            strInvoice = "<HTML><HEAD><TITLE>Invoice_Print</TITLE></HEAD><BODY><P><TABLE  height=75 cellSpacing=0 cellPadding=0 width=80% border=0><TR><TD>" +
            "<P align=center><FONT FONT-SIZE: 7pt face=Verdana color=#000000 size=5><STRONG>" + CompanyName + "</STRONG></FONT></P></TD></TR><TR><TD noWrap = True>" +
            "<P align=center><FONT FONT-SIZE: 7pt face=Verdana color=#000000 size=4><STRONG>" + CompanyAddr + "</STRONG></FONT></P>" +
            "</TD></TR><TR><TD vAlign=bottom height= 50><P align=center><STRONG><FONT face=Verdana size=2>INVOICE</FONT></STRONG></P></TD></TR>" +
            "<TR><TD>______________________________________________________________________________________________________</TD></TR></TABLE></P><P>" +
            "<TABLE  cellSpacing=1 cellPadding=0 width=80% border=0><TR><TD width=10%><B><FONT face=Verdana color=#000000 size=1>TO</FONT></B></TD>" +
            "<TD><FONT face=Verdana color=#000000 size=1 >" + IRName + "</FONT></TD><TD ><FONT face=Verdana size=1></FONT></TD>" +
            "<TD height = 20 ><B><FONT face=Verdana color=#000000 size=1 >Invoice No /Date </FONT></B></TD><TD><FONT face=Verdana color=#000000 size=1>" + InvoiceNo + " " + DateTime.Now.ToShortDateString() + "</FONT></TD></TR>" +
            "<TR><TD><FONT face=Verdana size=1></FONT></TD><TD><FONT face=Verdana color=#000000 size=1 >" + Addr1 + "</FONT></TD>" +
            "<TD height = 20 ><FONT face=Verdana size=1></FONT></TD><TD><B><FONT face=Verdana color=#000000 size=1>Order No </FONT></B></TD>" +
            "<TD height = 20 ><FONT face=Verdana color=#000000 size=1 >" + Orderno + "</FONT></TD></TR><TR><TD><FONT face=Verdana size=1></FONT></TD>" +
            "<TD><FONT face=Verdana color=#000000 size=1 >" + Addr2 + "</FONT></TD><TD><FONT face=Verdana size=1></FONT></TD><TD height = 20 ><B>" +
            "<FONT face=Verdana color=#000000 size=1 >Dispatch Through </FONT></B></TD><TD><FONT face=Verdana color=#000000 size=1 >" + Courier + "</FONT></TD></TR>" +
            "<TR><TD></TD><TD></TD><TD></TD><TD><FONT face=Verdana color=#000000 size=1 ><B>AWB No : </FONT></B></TD></TR><TR><TD><FONT face=Verdana size=1></FONT></TD><TD><FONT face=Verdana color=#000000 size=1 >" + City + "</FONT></TD>" +
            "<TD width = 25%><FONT face=Verdana size=1>" + state + "</FONT></TD><TD height = 20><B><FONT face=Verdana color=#000000 size=1>Destination </FONT></B></TD>" +
            "<TD height = 20><FONT face=Verdana color=#000000 size=1 >" + state + "</FONT></TD></TR><TR>" +
            "<TD></TD><TD ><FONT face=Verdana color=#000000 size=1 >" + Country + "</FONT></TD><TD width = 25%><FONT face=Verdana color=#000000 size=1 >" + Zipcode + "</FONT></TD>" +
            "<TD height = 20><B><FONT face=Verdana color=#000000 size=1 >Challan No</FONT></B></TD><TD height = 20><FONT face=Verdana color=#000000 size=1>" + ChallanNo + "</FONT></TD></TR>" +
            "<TR><TD></TD><TD><FONT face=Verdana size=1>" + Homeno + "</FONT></TD><TD><FONT face=Verdana size=1></FONT></TD><TD><B>" +
            "<FONT face=Verdana color=#000000 size=1 >Date</FONT></B></TD><TD><FONT face=Verdana color=#000000 size=1 >" + DateTime.Now.ToShortDateString() + "</FONT></TD></TR><TR></TR><TR><TR></TR><TD></TD><TD><FONT face=Verdana size=1>received by</Font></TD><TD><FONT face=Verdana size=3>" + AWB + "</FONT></TD></TR></TABLE></P><P><br><br><br><br>" +
            "<TABLE borderColor=#000000 height=100 cellSpacing=0 cellPadding=0 width=90% border=1><TR><TD width=50 height=20><B><FONT face=Verdana color=#000000 size=1>SI No</FONT></B></TD>" +
            "<TD width=500 height=20><B><FONT face=Verdana color=#000000 size=1 >Particulars</FONT></B></TD><TD width=70 height=20><P align=center><B><FONT face=Verdana color=#000000 size=1>Quantity</FONT></B></P></TD>" +
            "<TD width=60 height=20><P align=center><B><FONT face=Verdana color=#000000 size=1>Rate(Rs)</FONT></B></P></TD><TD height=20><P align=left><B><FONT face=Verdana color=#000000 size=1 FONT-SIZE: 8pt>Amount (RS)</FONT></B></P></TD></TR>" +
            "<TR><TD  vAlign=top width=50 height=280><P align=center><FONT color=#000000 ><FONT face=Verdana color=#000000 size=1 >1</FONT></FONT></P></TD><TD vAlign=top width=450 height=280>" +
            "<FONT face=Verdana color=#000000 size=1 7pt  FONT-SIZE:>" + Prodcode + "   " + Prodname + "</FONT></TD><TD  vAlign=top width=72 height=284><P align=center><FONT face=Verdana color=#000000 size=1 7pt FONT-SIZE:>" + Qty + "</FONT></P></TD>" +
            "<TD  vAlign=top width=66 height=284><P align=center><FONT face=Verdana color=#000000 size=1 7pt FONT-SIZE:>" + SellPrice + "</FONT></P></TD><TD  vAlign=top height=284><P align=left><FONT face=Verdana color=#000000 size=1 7pt FONT-SIZE:>" + SellPrice + "</FONT></P></TD></TR>" +
            "<TR><TD  width=49 height=18><FONT face=Verdana size=1>&nbsp;&nbsp;</FONT></TD><TD  height=18><P align=right><FONT face=Verdana color=#000000 size=1>Shipping , Handlling , Coolie , Cartage</FONT></P></TD>" +
            "<TD width=72 height=18><FONT face=Verdana size=1>&nbsp;</FONT></TD><TD width=66 height=18><FONT face=Verdana size=1>&nbsp;&nbsp;</FONT></TD><TD height=18><FONT face=Verdana color=#000000 size=1>" + ShipFee + "</FONT></TD>" +
            "</TR><TR><TD width=60><FONT face=Verdana size=1>&nbsp;&nbsp;</FONT></TD><TD vAlign=bottom width=50%><P align=right><FONT color=#000000 7pt FONT-SIZE:><FONT face=Verdana size=1>" +
            "</FONT></FONT><P align=right><FONT color=#000000 ><FONT face=Verdana size=1></FONT></FONT><P align=right><FONT color=#000000><FONT face=Verdana size=1>" + TaxRate + "</FONT></FONT></P></TD>" +
            "<TD width=72><FONT face=Verdana size=1>&nbsp;</FONT></TD><TD height = 50 vAlign=top ><FONT face=Verdana size=1><STRONG>Total :&nbsp;&nbsp;</FONT></STRONG></TD><TD vAlign=top><p><FONT face=Verdana color=#000000 size=1 ></FONT></P><FONT face=Verdana color=#000000 size=1></FONT>" +
            "<P><FONT face=Verdana color=#000000 size=1 7pt>" + TaxTotal + "</FONT></P><P><FONT face=Verdana color=#000000 size=1 7pt>" + Taxamount + "</FONT></P></TD></TR><TR><TD width=485 colSpan=2><P align=right><FONT face=Verdana color=#000000 size=1 7pt FONT-SIZE:>" + TotalName + "</FONT></P></TD>" +
            "<TD></TD><TD width=66><FONT face=Verdana size=1><STRONG>Total Amount :</STRONG></FONT></TD><TD><FONT face=Verdana size=1>" + Total + "</FONT></TD>" +
            "</TR></TABLE></P><P><br><br><TABLE height=70 cellSpacing=0 cellPadding=0 width=100 border=0><TR><TD height=11><FONT face=Verdana color=#000000 size=1 FONT-SIZE: 8pt>Remarks</FONT></TD></TR>" +
            "<TR><TD><FONT face=Verdana color=#000000 size=1 FONT-SIZE: 8pt>Should you have any discrepancies in the delivery please conduct our nearest office immediately.<BR><BR></FONT></TD></TR><P><TR><TD noWrap><FONT face=Verdana size=1><FONT  color=#000000 8pt>I/We hereby Certify that my/our registration certificate" +
            "under Maharastra Value </FONT><br><FONT color=#000000 8pt>Added Tax Act,2002 is in force on the date on which the sale of the goods </FONT><br><FONT color=#000000 8pt>specified in this Tax Invoice is made by me/us and that the transaction of sales&nbsp; </FONT><br><FONT color=#000000 FONT-SIZE: 8pt>covered by this Tax Invoice has been effected by me/us and it shall be" +
            "accounted </FONT><br><FONT color=#000000 8pt>for in the turnover of sales while filling of return and due tax if any payable on the </FONT><br><FONT color=#000000 8pt>sales has been paid or shall be paid.</FONT></FONT></FONT></TD></TR></P><TR><TD><FONT face=Verdana size=1></FONT></TD></TR></TABLE></P><br><br><br><br>" +
            "<P><TABLE height=136 cellSpacing=0 cellPadding=0 width=817 border=0><TR><TD width=84 height=10><FONT face=Verdana size=1></FONT></TD><TD width=125 height=10><FONT face=Verdana size=1></FONT></TD><TD height=10><FONT face=Verdana size=1>Prepared by</FONT></TD><TD height=10><P align=right><FONT face=Verdana size=1>For QUESTNET ENTERPRISES INDIA PVT.LTD.</FONT></P></TD></TR>" +
            "<TR><TD width=84><FONT face=Verdana size=1>TIN No</FONT></TD><TD width=125><FONT face=Verdana size=1>27680099290</FONT></T<TD><FONT face=Verdana size=1></FONT></TD><TD><FONT face=Verdana size=1></FONT></TD></TR>" +
            "<TR><TD width=84><FONT face=Verdana size=1>CST NO</FONT></TD><TD width=125><FONT face=Verdana size=1>27680099290</FONT></TD><TD><FONT face=Verdana size=1></FONT></TD><TD></TD></TR>" +
            "<TR><TD width=84><FONT face=Verdana size=1>AT TIN NO</FONT></TD><TD width=125><FONT face=Verdana size=1>27680099290</FONT></TD><TD><FONT face=Verdana size=1></FONT></TD><TD></TD></TR><TR><TD></TD><TD width=250></TD><TD></TD><TD><FONT face=Verdana size=1>This is a computer generated invoice and does not require a signature</FONT></TD></TR>" +
            "<TR><TD width=84></TD><TD width=125></TD><TD><P align=right></P></TD><TD><P align=right></P></TD></TR></TABLE></P><FONT face=Calibri>" +
            "<FONT FONT-SIZE: 8pt face='Calibri' color=#000000></FONT></FONT><P>&nbsp;</P></BODY></HTML>";

            return strInvoice;
        }

        private void getInvoiceForm(DataSet mydt)
        {
            this.lblmsg.Text = "";

            string PageBreaker, FormatBegin, FormatEnd;
            string ListOfTickets = "";

            PageBreaker = "<P style=" + Convert.ToChar(34) + "page-break-after:always;" + Convert.ToChar(34) + ">";

            FormatBegin = "<pre>";
            FormatEnd = "</pre>";

            int i;
            string strInv, strInvoice;

            for (i = 0; i <= mydt.Tables[0].Rows.Count - 1; i++)
            {
                DataRow mydtRow = mydt.Tables[0].Rows[i];
                strInv = getInvDeChain(mydtRow["Description"].ToString(), mydtRow["TextValue"].ToString(), mydtRow["ChallanNo"].ToString(), mydtRow["IRNAME"].ToString(), mydtRow["Addr1"].ToString(), mydtRow["Addr2"].ToString(), mydtRow["City"].ToString(), mydtRow["Zipcode"].ToString(), mydtRow["state"].ToString(), mydtRow["CountryName"].ToString(), mydtRow["HomeNo"].ToString(), mydtRow["ProdCode"].ToString(), mydtRow["ProdName"].ToString(), mydtRow["Quantity"].ToString());

                ListOfTickets += FormatBegin + strInv + FormatEnd + PageBreaker;
                strInv = "";
                strInvoice = getInvoice(mydtRow["Description"].ToString(), mydtRow["TextValue"].ToString(), mydtRow["ChallanNo"].ToString(), mydtRow["IRNAME"].ToString(), mydtRow["Addr1"].ToString(), mydtRow["Addr2"].ToString(), mydtRow["City"].ToString(), mydtRow["Zipcode"].ToString(), mydtRow["state"].ToString(), mydtRow["CountryName"].ToString(), mydtRow["HomeNo"].ToString(), mydtRow["ProdCode"].ToString(), mydtRow["ProdName"].ToString(), mydtRow["Quantity"].ToString(), mydtRow["InvoiceNo"].ToString(), mydtRow["OrderNo"].ToString(), mydtRow["Courier"].ToString(), Convert.ToDecimal(mydtRow["SellPrice"].ToString()), Convert.ToDecimal(mydtRow["ShipFee"].ToString()), mydtRow["TaxRate"].ToString(), Convert.ToDecimal(mydtRow["TaxAmount"].ToString()), Convert.ToDecimal(mydtRow["TaxTotal"].ToString()), Convert.ToDecimal(mydtRow["Total"].ToString()), mydtRow["TOTALNAME"].ToString(), mydtRow["AWB"].ToString());
                ListOfTickets += FormatBegin + strInvoice + FormatEnd + PageBreaker;
            }

            ListOfTickets = ListOfTickets.Substring(0, ListOfTickets.Length - 36);

            string jsString;
            jsString = "<script language='javascript'>" +
                        "window.print();" +
                        "</script>";

            Session["viewedTicket"] = jsString + ListOfTickets;

            this.Reportlink.Visible = true;
            Response.Write("<script language='javascript'>window.open('IndiaInvoiceView.aspx', 'IndiaInvoiceView', 'toolbar=no, menubar=no, resizable=no, scrollbars=yes, status=no, height=600, width=900')</script>");

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.Reportlink.Visible = false;
            this.lblmsg.Text = "";
            this.DataGrid1.Visible = false;
            this.btnupload.Enabled = true;
            Session["IndiaInvoice_Export"] = "";
            this.rdoselect.SelectedValue = "0";
            this.btnexport.Enabled = false;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Charset = "";
            string tmptitle;

            tmptitle = "DL_template.xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=" + tmptitle + " ");

            this.EnableViewState = false;
            System.IO.StringWriter sWriter = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataSet myExcel = (DataSet)Session["IndiaInvoice_Export"];

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = myExcel;
            dgGrid.DataBind();
            dgGrid.RenderControl(htWriter);


            Response.Write(sWriter.ToString());
            Response.End();
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            HttpPostedFile tmpfile = Fileup.PostedFile;
            string tmpstring, ReturnString;
            DataSet mydsError1 = new DataSet();
            DataSet mydsError3 = new DataSet();
            DataSet mydsError = new DataSet();

            System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
            System.Xml.XmlNode xmlNodeRoot;
            try
            {
                this.btnupload.Enabled = false;
                this.btnexport.Enabled = false;

                this.lblmsg.Visible = false;
                ReturnString = "";
                Session["IndiaInvoice_Export"] = "";
                mydsError1.Clear();
                mydsError.Clear();
                mydsError3.Clear();

                if (tmpfile.ContentLength != 0)
                {
                    if (tmpfile.ContentType == "application/vnd.ms-excel")
                    {
                        string[] FileSplit = tmpfile.FileName.Split('\\');
                        string FileName = FileSplit[FileSplit.Length - 1];
                        //tmpstring = strPath + FileName;

                        //Session["filename"] = tmpstring;
                        //tmpfile.SaveAs(tmpstring);

                        //// Create connection string variable. Modify the "Data Source" parameter as
                        ////appropriate for your environment.
                        //string sConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;"
                        //            + "Data Source=" + Session["filename"]
                        //            + ";" + "Extended Properties=Excel 8.0;";

                        //// Create the connection object by using the preceding connection string.
                        //OleDbConnection objConn = new OleDbConnection(sConnectionString);

                        //// Open connection with the database.
                        //objConn.Open();

                        //// The code to follow uses a SQL SELECT command to display the data from the worksheet.

                        //// Create new OleDbCommand to return data from worksheet.
                        //string sheetname = "[" + FileName.Substring(0, FileName.Length - 4) + "$]";
                        //OleDbCommand objCmdSelect = new OleDbCommand("SELECT * FROM " + sheetname, objConn);

                        //// Create new OleDbDataAdapter that is used to build a DataSet 
                        //// based on the preceding SQL SELECT statement.
                        //OleDbDataAdapter objAdapter1 = new OleDbDataAdapter();

                        //// Pass the Select command to the adapter.
                        //objAdapter1.SelectCommand = objCmdSelect;

                        //// Create new DataSet to hold information from the worksheet.
                        DataSet objDataset1 = new DataSet();

                        //// Fill the DataSet with the information from the worksheet.
                        try
                        {
                            ExcelDataReader excelReader = new ExcelDataReader(Fileup.FileContent, true);
                            Fileup.FileContent.Close();
                            DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                            DataTable dt = excelReader.WorkbookData.Tables[0];
                            if (dt.Rows.Count > 0)
                            {
                                if (dt.Columns.Count >= 1)
                                {
                                    objDataset1.Tables.Add(dt.Copy());
                                }
                            }
                            //objAdapter1.Fill(objDataset1, "XLData");
                        }
                        catch (Exception ex)
                        {
                            //objAdapter1.Dispose();
                            //objConn.Close();
                            this.lblmsg.Text = "You are uploading a wrong file! Please try again.";
                            this.lblmsg.Visible = true;
                            return;
                        }

                        //objAdapter1.Dispose();
                        //objConn.Close();
                        int i;

                        string DateReceived = string.Format("{0:yyyy/MM/dd}", DateTime.Now);
                        int BatchNo = 0;
                        DataSet myDs = new DataSet();

                        DataRow myrow;
                        //WMSWebService wmsweb = new WMSWebService();

                        //Import Shipment number only 
                        if (this.rdoselect.SelectedValue == "0")
                        {//check error 
                            if (FileName != "india_import.xls")
                            {
                                lblmsg.Text = "You are uploading a wrong file! Please try again.";
                                lblmsg.Visible = true;
                                return;
                            }

                            if (objDataset1.Tables[0].Rows.Count > 0)
                            {
                                xmlDoc.AppendChild(xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
                                xmlNodeRoot = xmlDoc.FirstChild;

                                foreach (DataRow dr in objDataset1.Tables[0].Rows)
                                {
                                    System.Xml.XmlNode xmlNewNode;
                                    xmlNewNode = xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");
                                    xmlNewNode.InnerText = dr["Shipno"].ToString();
                                    xmlNodeRoot.AppendChild(xmlNewNode);
                                }

                            }

                            mydsError1 = QI.BLL.WMS.India_Invoice.India_PrintBulkShipAdd(xmlDoc, "1");


                            if (mydsError1.Tables[0].Rows.Count > 0)
                            {
                                this.DataGrid1.DataSource = mydsError1;
                                this.DataGrid1.DataBind();
                                this.DataGrid1.Visible = true;
                                this.btnexport.Enabled = true;
                                Session["IndiaInvoice_Export"] = mydsError1;
                            }
                            else
                            {
                                //Successful import
                                if (QI.BLL.WMS.India_Invoice.India_BulkShipAdd(objDataset1, DateReceived, Globals.LoggedinUserName().ToString(), ref BatchNo, ref ReturnString) == true)
                                {
                                    if (objDataset1.Tables[0].Rows.Count > 0)
                                    {
                                        if (QI.BLL.WMS.India_Invoice.India_BulkShipUpdate(DateTime.ParseExact(DateReceived, "yyyy/MM/dd", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None), BatchNo, ref ReturnString) == true)
                                        {
                                            myDs = QI.BLL.WMS.India_Invoice.India_Export(DateTime.ParseExact(DateReceived, "yyyy/MM/dd", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None), BatchNo);
                                            if (myDs.Tables[0].Rows.Count > 0)
                                            {
                                                this.DataGrid1.DataSource = myDs;
                                                this.DataGrid1.DataBind();
                                                this.DataGrid1.Visible = true;
                                                this.btnexport.Enabled = true;
                                                Session["IndiaInvoice_Export"] = myDs;
                                            }
                                            else
                                            {
                                                lblmsg.Text = "You are uploading a wrong file! Please try again.";
                                                lblmsg.Visible = true;
                                            }
                                        }
                                        else
                                        {
                                            lblmsg.Text = "You are uploading a wrong file! Please try again.";
                                            lblmsg.Visible = true;
                                            this.btnupload.Enabled = true;
                                        }
                                    }
                                    else
                                    {
                                        lblmsg.Text = ReturnString;
                                        lblmsg.Visible = true;
                                    }
                                }

                            }
                        }
                        else if (this.rdoselect.SelectedValue == "1")
                        {

                            //Print Invoice 

                            if (FileName != "IndiaPrint.xls")
                            {
                                lblmsg.Text = "You are uploading a wrong file! Please try again.";
                                lblmsg.Visible = true;
                                return;
                            }

                            if (objDataset1.Tables[0].Rows.Count > 0)
                            {

                                xmlDoc.AppendChild(xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
                                xmlNodeRoot = xmlDoc.FirstChild;

                                foreach (DataRow dr in objDataset1.Tables[0].Rows)
                                {
                                    if (dr["TaxType"] == DBNull.Value || string.IsNullOrEmpty(dr["TaxType"].ToString()))
                                        continue;

                                    System.Xml.XmlNode xmlNewNode;
                                    xmlNewNode = xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");
                                    System.Xml.XmlAttribute xmlAttribute;
                                    xmlAttribute = xmlDoc.CreateAttribute("ProductPrice");
                                    xmlAttribute.Value = dr["ProductPrice"].ToString();
                                    xmlNewNode.Attributes.Append(xmlAttribute);
                                    xmlAttribute = xmlDoc.CreateAttribute("ShipFee");
                                    xmlAttribute.Value = dr["ShipFee"].ToString();
                                    xmlNewNode.Attributes.Append(xmlAttribute);
                                    xmlAttribute = xmlDoc.CreateAttribute("TaxPrice");
                                    xmlAttribute.Value = dr["TaxPrice"].ToString();
                                    xmlNewNode.Attributes.Append(xmlAttribute);
                                    xmlAttribute = xmlDoc.CreateAttribute("TaxType");
                                    xmlAttribute.Value = dr["TaxType"].ToString();
                                    xmlNewNode.Attributes.Append(xmlAttribute);
                                    decimal outtaxtype;
                                    if (!decimal.TryParse(dr["TaxType"].ToString().Trim().Substring(dr["TaxType"].ToString().IndexOf('@', 0) + 1, dr["TaxType"].ToString().IndexOf('%', 0) - dr["TaxType"].ToString().IndexOf('@', 0) - 1), out outtaxtype))
                                    {
                                        lblmsg.Text = "You are uploading a wrong file! Please try again.";
                                        lblmsg.Visible = true;
                                        return;
                                    }
                                    if (outtaxtype < 0 || outtaxtype > 100)
                                    {
                                        lblmsg.Text = "You are uploading a wrong file! Please try again.";
                                        lblmsg.Visible = true;
                                        return;
                                    }

                                    xmlAttribute = xmlDoc.CreateAttribute("Courier");
                                    if (dr["Courier"] == null)
                                        xmlAttribute.Value = "";
                                    else
                                        xmlAttribute.Value = dr["Courier"].ToString();
                                    xmlNewNode.Attributes.Append(xmlAttribute);
                                    xmlAttribute = xmlDoc.CreateAttribute("AWBDate");
                                    if (dr["AWBDate"] == null)
                                        xmlAttribute.Value = "1900-01-01";
                                    else
                                        xmlAttribute.Value = string.Format("{0:yyyy-MM-dd}", DateTime.FromOADate(Convert.ToInt64(dr["AWBDate"])));
                                    xmlNewNode.Attributes.Append(xmlAttribute);
                                    xmlAttribute = xmlDoc.CreateAttribute("AWB");
                                    if (dr["AWB"] == null)
                                        xmlAttribute.Value = "";
                                    else
                                        xmlAttribute.Value = dr["AWB"].ToString();
                                    xmlNewNode.Attributes.Append(xmlAttribute);
                                    xmlNewNode.InnerText = dr["Shipno"].ToString();
                                    xmlNodeRoot.AppendChild(xmlNewNode);
                                }
                            }
                            else
                            {
                                lblmsg.Text = "You are uploading a wrong file! Please try again.";
                                lblmsg.Visible = true;
                                return;
                            }



                            mydsError = QI.BLL.WMS.India_Invoice.India_PrintBulkShipAdd(xmlDoc, "2");

                            //check error 
                            if (mydsError.Tables[0].Rows.Count > 0)
                            {
                                this.DataGrid1.DataSource = mydsError;
                                this.DataGrid1.DataBind();
                                this.DataGrid1.Visible = true;
                                this.btnexport.Enabled = true;
                                Session["IndiaInvoice_Export"] = mydsError;
                            }
                            else
                            {
                                //Success Printing

                                DataSet myDsPrint1;
                                myDsPrint1 = WMSWebService.ws_IndiaSearch(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(), xmlDoc);
                                //myDsPrint1 = wmsweb.ws_IndiaSearch(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName().ToString(), xmlDoc);
                                DataSet myDsPrint;
                                myDsPrint = QI.BLL.WMS.India_Invoice.India_PrintBulkShipUpdate(myDsPrint1, xmlDoc);
                                if (myDsPrint != null && myDsPrint.Tables[0].Rows.Count > 0)
                                {
                                    getInvoiceForm(myDsPrint);
                                    Session["IndiaInvoice_Export"] = myDsPrint;
                                }
                            }
                        }
                        else if (this.rdoselect.SelectedValue == "3")
                        {
                            if (FileName != "IndiaRePrint.xls")
                            {
                                lblmsg.Text = "You are uploading a wrong file! Please try again.";
                                lblmsg.Visible = true;
                                return;
                            }

                            if (objDataset1.Tables[0].Rows.Count > 0)
                            {
                                xmlDoc.AppendChild(xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
                                xmlNodeRoot = xmlDoc.FirstChild;

                                foreach (DataRow dr in objDataset1.Tables[0].Rows)
                                {
                                    System.Xml.XmlNode xmlNewNode;
                                    xmlNewNode = xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");
                                    xmlNewNode.InnerText = dr["Shipno"].ToString();
                                    xmlNodeRoot.AppendChild(xmlNewNode);
                                }
                            }

                            mydsError3 = QI.BLL.WMS.India_Invoice.India_PrintBulkShipAdd(xmlDoc, "3");

                            //check error 
                            if (mydsError3.Tables[0].Rows.Count > 0)
                            {
                                this.DataGrid1.DataSource = mydsError3;
                                this.DataGrid1.DataBind();
                                this.DataGrid1.Visible = true;
                                this.btnexport.Enabled = true;
                                Session["IndiaInvoice_Export"] = mydsError3;
                            }
                            else
                            {
                                DataSet myDsPrint2;
                                myDsPrint2 = QI.BLL.WMS.India_Invoice.India_RePrintInvoice(xmlDoc);
                                if (myDsPrint2 != null && myDsPrint2.Tables[0].Rows.Count > 0)
                                {
                                    getInvoiceForm(myDsPrint2);
                                    Session["IndiaInvoice_Export"] = myDsPrint2;
                                }
                            }
                        }

                        // Clean up objects.
                        //objConn.Close();

                        //if (File.Exists(tmpstring))
                        //    File.Delete(tmpstring);
                    }
                }
                else
                {
                    this.lblmsg.Text = "No file to upload. Please select a file and try again.";
                    this.lblmsg.Visible = true;
                }

            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", ex.Message, Globals.LoggedinUserID(), ex.InnerException.Message);
                lblmsg.Text = "Error !  Please contact MIS ! error details:" + ex.Message;
                lblmsg.Visible = true;

            }
        }
    }
}
