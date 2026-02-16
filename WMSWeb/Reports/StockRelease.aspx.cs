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
    public partial class Stock_Release : AdminBasePage
    {
        string strPath = ConfigurationSettings.AppSettings["FolderPath"].ToString();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                InitialCourierComboBox();
                InitialCourierComboBox2();
            }
            base.Page_Load(sender, e);
                       
        }

        protected void DataGrid1_ItemDataBound(object sender, DataGridItemEventArgs e)
        {
            int interimTotal;
            int b;
            if (e.Item.Cells[0].Text.ToString().Trim() == "ZZZZZ")
                e.Item.Cells[0].Text = "Total";
            

            interimTotal = ((DataSet)Session["StockRelease_Export"]).Tables[0].Columns.Count - 1;
            if (e.Item.Cells[interimTotal].Text != "Total")
            {
                if (e.Item.Cells[interimTotal].Text != "&nbsp;" )
                    Session["StockRelease_total"] = Convert.ToInt32(Session["StockRelease_total"]) + Convert.ToInt32(e.Item.Cells[interimTotal].Text);
                else
                    e.Item.Cells[interimTotal].Text = Session["StockRelease_total"].ToString();
            }  
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Charset = "";

            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=StockReleaseReport.xls");

            this.EnableViewState = false;
            System.IO.StringWriter sWriter =new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataSet myExcel  = (DataSet)Session["StockRelease_Export"];

            Label lblHeader =new Label();
            lblHeader.Text = "Stock Release Report : " + this.cboCourier.SelectedItem.Text + " " + this.cboBatchNo.SelectedItem.Text + "<P>";
            lblHeader.RenderControl(htWriter);


            string strStyle;
            strStyle = "<style>.text { mso-number-format:\\@; } </style>";
            for( int intTemp = 0 ; intTemp<= myExcel.Tables[0].Rows.Count - 1; intTemp++)
                DataGrid1.Items[intTemp].Cells[0].Attributes.Add("class", "text");

            DataGrid1.RenderControl(htWriter);

            Label lbl = new Label();
            lbl.Text = "<p>";
            lbl.RenderControl(htWriter);


            string x = sWriter.ToString();
            
            lbl.Text = "<p><br><br>Released by : ________________________<br><p>Received by: ________________________<br><br><p>Date:________________________";
            lbl.RenderControl(htWriter);


            x = "<head><meta http-equiv='Content-Language' content='en-us'>" 
                + "<meta http-equiv='Content-Type' content='text/html; charset=big5'>" + strStyle + "</head>" + x;



            DataGrid1.RenderControl(htWriter);


            Response.Write(x);
            Response.End();
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            DataSet myds;
            DataTable mydt;
            int BatchNo;
            int Count;
            DateTime SRDate;

            if( this.cboBatchNo.SelectedValue != "")
            {
                SRDate = DateTime.ParseExact(this.cboBatchNo.SelectedItem.Text.ToString().Substring(0,10), "MM/dd/yyyy", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None);
                BatchNo = Convert.ToInt32(cboBatchNo.SelectedValue.ToString().Substring(cboBatchNo.SelectedValue.ToString().IndexOf('-') + 1, cboBatchNo.SelectedValue.ToString().Length - cboBatchNo.SelectedValue.ToString().IndexOf('-')-1));

                string sCourier;
                if(this.cboCourier.SelectedValue == "ALL")
                    sCourier="%";
                else
                    sCourier=this.cboCourier.SelectedValue;

                int userSuppWH = (int)GetUserWarehouse();

                //WMSWebService wmsweb = new WMSWebService();
                //myds = wmsweb.Ws_GetStockRelease(ConfigurationManager.AppSettings["ISMPass"].ToString(), sCourier, string.Format("{0:yyyy/MM/dd}", SRDate), BatchNo.ToString(), userSuppWH);
                myds = WMSWebService.Ws_GetStockRelease(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName(), sCourier, string.Format("{0:yyyy/MM/dd}", SRDate), BatchNo.ToString(), userSuppWH);
                //myds = wmsweb.Ws_GetStockRelease(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName(), sCourier, string.Format("{0:yyyy/MM/dd}", SRDate), BatchNo.ToString(), userSuppWH);

                if (myds.Tables.Count >0 && myds.Tables[0].Rows.Count > 0)
                {
                    this.DataGrid1.DataSource = myds;
                    Session["StockRelease_total"] = 0;
                    Session["StockRelease_Export"] = myds;

                    this.DataGrid1.DataBind();

                    //this.lblTotal.Text = "Total   Records : " + " " + Session["StockRelease_total"];
                    this.DataGrid1.Visible = true;
                    this.lblTotal.Visible = true;
                    this.btnExport.Visible = true;
                    this.lblErr_msg.Visible = false;
                }
                else
                {
                    this.lblErr_msg.Text = "NO Record could be found!";
                    this.lblErr_msg.Visible = true;
                    this.lblTotal.Visible = false;
                    this.DataGrid1.Visible = false;
                    this.btnExport.Visible = false;
                }
            }
            else
            {
                this.btnExport.Visible = false;
                DataGrid1.Visible = false;
                lblTotal.Visible = false;
                lblTotal.Text = "";
                this.lblErr_msg.Visible = true;
                this.lblErr_msg.Text = "NO Record could be found!";
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            this.btnUpload.Enabled = false;
            HttpPostedFile tmpfile = Fileup.PostedFile;
            string tmpstring;
            try
            {

                this.lblErr_msg.Visible = false;

                if (tmpfile.ContentLength != 0)
                {
                    if (tmpfile.ContentType == "application/vnd.ms-excel")
                    {
                        string[] FileSplit = tmpfile.FileName.ToString().Split('\\');
                        string FileName = FileSplit[FileSplit.Length - 1];

                        //tmpstring = strPath + FileName;
                        //Session["filename"] = tmpstring;
                        //tmpfile.SaveAs(tmpstring);

                        //// Create connection string variable. Modify the "Data Source" parameter as
                        //// appropriate for your environment.
                        //string sConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;"
                        //            + "Data Source=" + Session["filename"]
                        //            + ";" + "Extended Properties=Excel 8.0;";

                        //// Create the connection object by using the preceding connection string.
                        //OleDbConnection objConn = new OleDbConnection(sConnectionString);

                        //// Open connection with the database.
                        //objConn.Open();

                        //// The code to follow uses a SQL SELECT command to display the data from the worksheet.

                        //// Create new OleDbCommand to return data from worksheet.
                        //OleDbCommand objCmdSelect = new OleDbCommand("SELECT * FROM [Sheet1$]", objConn);

                        //// Create new OleDbDataAdapter that is used to build a DataSet 
                        //// based on the preceding SQL SELECT statement.
                        //OleDbDataAdapter objAdapter1 = new OleDbDataAdapter();

                        //// Pass the Select command to the adapter.
                        //objAdapter1.SelectCommand = objCmdSelect;

                        // Create new DataSet to hold information from the worksheet.
                        DataSet objDataset1 = new DataSet();

                        // Fill the DataSet with the information from the worksheet.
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
                            this.lblErr_msg.Text = "Error in Excel format or sheetname should be 'Sheet1'!";
                            this.lblErr_msg.Visible = true;
                            this.btnUpload.Enabled = true;
                            return;
                        }
                        DateTime? DateReceived = DateTime.Now;
                        int? BatchNo=1;
                        DataSet myDs = new DataSet();


                        int? userSuppWH = GetUserWarehouse();

                        if (WMS_StockRelease_Shipments.InsertWMS_StockRelease_Shipments(objDataset1, DateReceived, BatchNo,"", userSuppWH) == true)
                        {
                            lblErr_msg.Text = "Import Sucessfully !";
                        }
                        else
                        {
                            lblErr_msg.Text = "Error Occurred ! No record has been added !";
                            lblTotal.Text = "";
                        }

                        // Clean up objects.
                        //objConn.Close();

                        //if (File.Exists(tmpstring))
                        //    File.Delete(tmpstring);

                        InitialCourierComboBox2();
                        
                    }
                    else
                    {

                        lblErr_msg.Text = "Cannot Upload it, Invalid excel Format !";
                    }
                }
                else
                {
                    lblErr_msg.Text = "Empty File or Have not selected a file!";
                }

                this.lblErr_msg.Visible = true;
                this.lblTotal.Visible = false;

            }
            catch (Exception ex)
            {
                this.lblErr_msg.Text = ex.Message.ToString();
                this.lblErr_msg.Visible = true;
                this.btnUpload.Enabled = true;

            }
            this.btnUpload.Enabled = true;
        }
        
        protected void cboCourier_SelectedIndexChanged(object sender, EventArgs e)
        {
            InitialCourierComboBox2();
        }

        public void InitialCourierComboBox()
        {
            this.cboCourier.DataSource = QI.BLL.Inventory.Courier.GetCouriers();
            this.cboCourier.DataTextField = "FullName";
            this.cboCourier.DataValueField = "ID";
            this.cboCourier.DataBind();
            this.cboCourier.Items.Insert(0, "ALL");
        }

        public void InitialCourierComboBox2()
        {
            int? userSuppWH = GetUserWarehouse();
            this.cboBatchNo.DataSource = WMS_GetSRBatchno.GetSRBatchno(this.cboCourier.SelectedValue.Trim(), userSuppWH);
            this.cboBatchNo.DataTextField = "SRBatchno";
            this.cboBatchNo.DataValueField = "SRBatchno";
            this.cboBatchNo.DataBind();
        }

        private int? GetUserWarehouse()
        {
            WarehouseUser.ListWarehouseUser dtwarehouse = QI.BLL.WMS.WarehouseUser.GetWarehouseUsersUserID(Convert.ToInt32(User.Identity.Name));
            string userWH = "0";
            foreach (WarehouseUser dtWH in dtwarehouse)
            {
                userWH = dtWH.WarehouseID.ToString();
                if (Session["WarehouseID"].ToString().Equals(dtWH.WarehouseID.ToString()))
                    break;
            }

            WarehouseSuppliment dtSuppWH = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt32(userWH));
            int? userSuppWH = dtSuppWH.WarehouseID;
            return userSuppWH;

        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=StockRelease.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/StockRelease.xls"));
            Response.End();
        }
    }
}
