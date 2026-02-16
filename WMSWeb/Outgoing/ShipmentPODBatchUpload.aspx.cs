using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.WMS;
using Excel;
using System.Data;
using System.Text;
using System.Configuration;
using System.Collections;

namespace QI.UI.Admin
{
    public partial class ShipmentPODBatchUpload : AdminBasePage
    {

        [System.Web.Services.WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string[] wsGetProdList(string prefixText, int count)
        {
            var service = new QI.BLL.Inventory.WMSQNDBService();
            service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            service.SetPolicy("ClientPolicy");
            return service.wsGetProdList(prefixText, count);
        }

        #region Private Member
        List<string> CheckShipNos { get; set; }

        List<string> ValidShipNos { get; set; }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);

            CheckShipNos = new List<string>();
            ValidShipNos = new List<string>();
            lblInvalidShipNo.Text = String.Empty;
            //panelButton.Visible = false;
            panelButton.Visible = gvwOrderHeader.Rows.Count != 0;
        }

        public string ViewShip(string OrderheaderID)
        {
            return String.Format(@"return ViewShip('{0}');", OrderheaderID.ToString());
        }

        protected void btnUploadConfirm_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string ErrMsg = "";
            bool breakall = false;

            try
            {
                if (gvwOrderHeader.Rows.Count > 0)
                {
                    WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                    DataTable dt = new DataTable();
                    dt.Columns.Add("ShipNo");
                    dt.Columns.Add("AWB");
                    dt.Columns.Add("RecipientName");
                    dt.Columns.Add("DeliveredDate");
                    dt.Columns.Add("DeliveredTime");

                    if (warehouse != null)
                    {
                        foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                        {

                            if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                            {
                                if (!is1Checked)
                                    is1Checked = true;

                                if (((TextBox)gvrow.FindControl("txtAWBNo")).Text != "" && ((TextBox)gvrow.FindControl("txtRecipientName")).Text != "" &&
                                    ((TextBox)gvrow.FindControl("txtDeliveredDate")).Text != "" && ((TextBox)gvrow.FindControl("txtDeliveredTime")).Text != "")
                                {
                                    DataRow dr = dt.NewRow();
                                    dr[0] = ((Label)gvrow.FindControl("lblShipNo")).Text;
                                    dr[1] = ((TextBox)gvrow.FindControl("txtAWBNo")).Text;
                                    dr[2] = ((TextBox)gvrow.FindControl("txtRecipientName")).Text;
                                    dr[3] = ((TextBox)gvrow.FindControl("txtDeliveredDate")).Text;
                                    dr[4] = ((TextBox)gvrow.FindControl("txtDeliveredTime")).Text;
                                    dt.Rows.Add(dr);

                                }
                                else
                                {
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Please enter the text field";
                                }

                            }
                        }

                        if (breakall)
                        {
                            PopupMsg(ErrMsg);
                        }
                        else if (!is1Checked)
                        {
                            PopupMsg("Please select items to be updated.");
                        }
                        else
                        {
                            if (dt.Rows.Count > 0)
                            {
                                //WMSWebService ws = new WMSWebService();
                                DataSet ds = new DataSet();
                                ds.Tables.Add(dt);

                                string result = WMSWebService.ProcessPOD(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouse.WarehouseID.Value, Convert.ToInt32(User.Identity.Name), Globals.LoggedinUserName(), ds);
                                if (String.IsNullOrEmpty(result))
                                    PopupMsg("Webservice Error.");
                                else if (result == "111")
                                {
                                    foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                                    {
                                        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                                        {
                                            if (gvrow.ForeColor != System.Drawing.Color.Red)
                                            {
                                                ((CheckBox)gvrow.FindControl("chkCheck")).Checked = false;
                                                ((TextBox)gvrow.FindControl("txtAWBNo")).Text = "";
                                            }
                                        }
                                    }
                                    PopupMsg("Shipment(s) Remarks Updated successfully.");
                                    gvwOrderHeader.DataSourceID = null;
                                    gvwOrderHeader.DataBind();
                                }
                                else
                                    PopupMsg(WsShipRemarksAmendErrMsg(result));
                            }
                            else
                            {
                                PopupMsg("Please enter remarks.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMsg = string.Format("ShipmentAmendN Error: {0}", ex.Message);
                PopupMsg(errorMsg);
                WMSService.InsertWSTracking(null, null, Globals.GetDate(), "Error", errorMsg, Convert.ToInt32(User.Identity.Name),
                    string.Format("ShipmentAmendN Exception: {0}", ex.StackTrace));
            }

        }

        #region Grid events

        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        #endregion

        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var awbdto = e.Row.DataItem as QI.BLL.WMS.AWBBatchUploadDTO;
                if (awbdto == null)
                    return;

                var chkCheck = e.Row.FindControl("chkCheck") as CheckBox;
                if (chkCheck != null && !String.IsNullOrEmpty(Convert.ToString((awbdto.Status))))
                    chkCheck.Visible = false;
            }
        }


        #region ShipNo search upload area

        protected bool CheckDate(string dateString)
        {
            var datetimeInfo = new System.Globalization.DateTimeFormatInfo();
            datetimeInfo.ShortDatePattern = "dd/MM/yyyy";

            DateTime inputdate;
            try
            {
                inputdate = Convert.ToDateTime(dateString, datetimeInfo);
            }

            catch (FormatException)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Invalid datetime value", Globals.LoggedinUserID().Value,
                    string.Format("User Input: {0}", dateString));
                PopupMsg("Date format is invalid.");
                return false;
            }
            return true;
        }

        protected ArrayList FilterInvalidShipment(List<string> InvalidShipNo2, ArrayList FullList)
        {
            ArrayList ListToBeUpload = new ArrayList();
            Hashtable checkShipment = new Hashtable();

            foreach(var item in InvalidShipNo2)
            {
                if (!checkShipment.ContainsKey(item))
                {
                    checkShipment.Add(item.ToString(), item);
                }
            }

            foreach (ArrayList item in FullList)
            {

                if (!checkShipment.ContainsKey(item[0].ToString()))
                {
                    ListToBeUpload.Add(item[0].ToString());
                }
            }

            return ListToBeUpload;
        }

        protected List<string> GetInvalidShipment(ArrayList list)
        {
            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

            DataTable dts = new DataTable();
            DataSet dss = new DataSet();
            dts.Columns.Add("ShipNo");
            dts.Columns.Add("AWB");

            foreach (ArrayList item in list)
            {
                DataRow drs = dts.NewRow();
                drs[0] = item[0].ToString();
                drs[1] = item[1].ToString();
                dts.Rows.Add(drs);
            }

            if (dts.Rows.Count > 0)
                dss.Tables.Add(dts);


            //to convert the dataset to xml format
            System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
            System.Xml.XmlNode xmlNodeRoot = default(System.Xml.XmlNode);

            xmlDoc.AppendChild(xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
            xmlNodeRoot = xmlDoc.FirstChild;

            foreach (DataRow dr in dss.Tables[0].Rows)
            {
                System.Xml.XmlNode xmlNewNode = default(System.Xml.XmlNode);
                xmlNewNode = xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");
                System.Xml.XmlAttribute xmlAttribute = default(System.Xml.XmlAttribute);
                xmlAttribute = xmlDoc.CreateAttribute("AWB");
                xmlAttribute.Value = (String)dr["AWB"];
                xmlNewNode.Attributes.Append(xmlAttribute);

                xmlNewNode.InnerText = dr["ShipNo"].ToString();
                xmlNodeRoot.AppendChild(xmlNewNode);

            }

            DataSet myErrorCheck = WMSWebService.CheckPOD(xmlDoc, warehouse.WarehouseID.Value);

            var InvalidShipNo2 = new List<string>();
            for (int i = 0; i < myErrorCheck.Tables[0].Rows.Count; i++)
            {
                InvalidShipNo2.Add(myErrorCheck.Tables[0].Rows[i].ItemArray[0].ToString().Trim());
            }

            return InvalidShipNo2;
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            List<string> InvalidShipNos = new List<string>();

            try
            {
                if (!fuExcel.HasFile)
                {
                    PopupMsg("Please select file to upload.");
                    return;
                }

                gvwOrderHeader.DataSource = null;
                gvwOrderHeader.DataBind();
                lblInvalidShipNo.Text = string.Empty;
                lblTotalShipments.Text = string.Empty;


                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];


                var AllShipNos = new List<string>();
                var ExcelList = new ArrayList();

                var parameter = new OutgoingSOAmendSearchParameter();
                var amendList = new List<OutgoingShipmentAmendModel>();

                //GET VALID DATA FROM EXCEL
                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count > 1)
                        dt.Columns.Add("Status");

                    foreach (DataRow dr in dt.Rows)
                    {
                        if (dr[0] != DBNull.Value)
                        {

                            AllShipNos.Add(dr[0].ToString());

                            if (Globals.IsNumeric(dr[0]))
                            {
                                if (string.IsNullOrEmpty(dr[1].ToString().Trim()))
                                {
                                    PopupMsg("Error: Ship#" + dr[0].ToString() + " - AWB field cannot be empty");
                                    return;
                                }

                                if (string.IsNullOrEmpty(dr[2].ToString().Trim()))
                                {
                                    PopupMsg("Error: Ship#" + dr[0].ToString() + " - Recipient Name field cannot be null");
                                    return;
                                }

                                if (string.IsNullOrEmpty(dr[3].ToString().Trim()))
                                {
                                    PopupMsg("Error: Ship#" + dr[0].ToString() + " - Delivered Date field cannot be null");
                                    return;
                                }

                                if (string.IsNullOrEmpty(dr[4].ToString().Trim()))
                                {
                                    PopupMsg("Error: Ship#" + dr[0].ToString() + " - Delivered Time field cannot be null");
                                    return;
                                }

                                if (!dr[4].ToString().Contains('.'))
                                {
                                    PopupMsg("Error: Ship#" + dr[0].ToString() + " - Invalid Delivered Time format HH.MM");
                                    return;
                                }

                                try
                                {
                                    DateTime a = new DateTime();
                                    a = Convert.ToDateTime(dr[3]);
                                }
                                catch
                                {
                                    PopupMsg("Error: Ship#" + dr[0].ToString() + " - Invalid Delivered Date format YYYY-MM-DD.");
                                    return;
                                }

                                try
                                {
                                    DateTime b = new DateTime();
                                    b = Convert.ToDateTime(dr[4].ToString().Replace('.',':'));
                                }
                                catch
                                {
                                    PopupMsg("Error: Ship#" + dr[0].ToString() + " - Invalid Delivered Time format HH.MM");
                                    return;
                                }

                                var arrayItem = new ArrayList();

                                arrayItem.Add(Convert.ToDecimal(dr[0].ToString()));
                                arrayItem.Add(dr[1].ToString().Trim());
                                arrayItem.Add(dr[2].ToString().Trim());
                                arrayItem.Add(dr[3].ToString().Trim());
                                arrayItem.Add(dr[4].ToString().Trim());
                                ExcelList.Add(arrayItem);
                            }
                        }
                    }
                }
                else
                {
                    PopupMsg("There is no ShipNo in the Excel , please select a valid file to upload."); return;
                }

                //CHECK DUPLICATE SHIPNO
                if (ExcelList.Count > 0)
                {
                    Hashtable hash = new Hashtable();
                    ArrayList duplicateShipNo = new ArrayList();

                    foreach (ArrayList item in ExcelList)
                    {
                        if (!hash.ContainsKey(item[0]))
                            //hash.Add(item[0], item[1].ToString());
                            hash.Add(item[0], item);
                        else
                        {
                            duplicateShipNo.Add(item[0]);
                        }
                    }

                    if (duplicateShipNo.Count > 0)
                    {
                        StringBuilder duplicateMsg = new StringBuilder();
                        StringBuilder duplicateNo = new StringBuilder();
                        duplicateMsg.Append("Duplicate Ship#");

                        foreach (var item in duplicateShipNo)
                        {
                            duplicateNo.Append(item).Append(", ");
                        }
                        duplicateMsg.Append(duplicateNo.ToString().Substring(0, duplicateNo.Length - 2));
                        duplicateMsg.Append(" found in the Excel, please exclude it before upload.");

                        PopupMsg(duplicateMsg.ToString());
                        return;
                    }
                    else
                    {
                        Session["UploadData"] = hash;
                    }
                }

                var FinalList = new ArrayList();
                var InvalidShipNo2 = new List<string>();

                //CHECK INVALID SHIPMENT FROM SP - INVALID SHIPLOG STATUS, UPDATE REMARK PREVIOUSLY, DUPLICATE SHIPNO
                if (ExcelList.Count > 0)
                {
                    InvalidShipNo2 = this.GetInvalidShipment(ExcelList);
                    FinalList = this.FilterInvalidShipment(InvalidShipNo2, ExcelList);
                }

                //USE FINAL LIST TO UPLOAD
                if (FinalList.Count > 0)
                {
                    parameter.isBulkSearch = true;
                    parameter.SubOrderType = Convert.ToInt32(SubOrderType.SO);
                    parameter.WarehouseID = this.CurrentWarehouseID;

                    StringBuilder Searchlist = new StringBuilder();
                    foreach (string item in FinalList)
                    {
                        Searchlist.Append(item + ",");
                    }

                    parameter.SearchType = 1;
                    parameter.SearchList = Searchlist.ToString();


                    Session["SOAmendSearchCriteria"] = parameter;
                    this.gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["PODBatchUploadSize"]);
                    this.gvwOrderHeader.DataSourceID = objOrderLine.ID;
                    this.gvwOrderHeader.DataBind();


                    ValidShipNos = OutgoingShipmentAmendModel.GetPODRecords(parameter, 0, FinalList.Count).Select(item => Convert.ToString(item.ShipNo)).ToList();
                    lblTotalShipments.Text = "Total shipments: " + ValidShipNos.Count();
                    panelButton.Visible = gvwOrderHeader.Rows.Count != 0;


                    if (ValidShipNos.Count == 0)
                        InvalidShipNos = AllShipNos;
                    else
                        InvalidShipNos = AllShipNos.Where(x => !ValidShipNos.Contains(x)).ToList();

                    StringBuilder invalidShipNo = new StringBuilder();
                    if (!ValidShipNos.Count.Equals(AllShipNos.Count))
                    {
                        invalidShipNo.Append("Invalid Ship #: ");
                        foreach (string i in InvalidShipNos)
                        {
                            invalidShipNo.Append(i).Append(", ");
                        }
                        lblInvalidShipNo.Text = invalidShipNo.ToString().Substring(0, invalidShipNo.Length - 2);
                    }
                }

                //DISPLAY INVALID SHIPMENT FOR ALL IS INVALID AND NO SHIPMENT TO BE UPLOAD
                if (ExcelList.Count > 0 && FinalList.Count == 0)
                {
                    StringBuilder invalidShipNo = new StringBuilder();
                    invalidShipNo.Append("Invalid Ship #: ");

                    foreach (string i in InvalidShipNo2)
                    {
                        invalidShipNo.Append(i).Append(", ");
                    }
                    lblInvalidShipNo.Text = invalidShipNo.ToString().Substring(0, invalidShipNo.Length - 2);
                }
            }

            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                this.PopupMsg(errorMessage);
            }
            btnUpload.Enabled = true;
        }
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=PODBatchUploadTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/PODBatchUploadTemplate.xls"));
            Response.End();
        }
        #endregion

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

        protected void gvwOrderHeader_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            var datasource = Session["DataSource"] as System.Collections.Generic.List<QI.BLL.WMS.AWBBatchUploadDTO>;

            if (datasource != null)
            {
                gvwOrderHeader.PageIndex = e.NewPageIndex;
                gvwOrderHeader.DataSource = datasource;
                gvwOrderHeader.DataBind();
            }
        }

        protected string GetDataOfShipment(object shipNo, int index)
        {
            Hashtable hash = new Hashtable();
            hash = (Hashtable)Session["UploadData"];
            ArrayList item =  (ArrayList)hash[Convert.ToDecimal(shipNo)];
            return item[index].ToString();

        }

        private string WsShipRemarksAmendErrMsg(string errcode)
        {
            string res = "";
            if (String.IsNullOrEmpty(errcode))
                res = "";
            else if (errcode == "100")
                res = "Webservice: Invalid Password";
            else if (errcode == "101")
                res = "Webservice: Invalid warehouse";
            else if (errcode == "102")
                res = "Webservice: Invalid UserID";
            else if (errcode == "103")
                res = "Webservice: No record found";
            else if (errcode == "104")
                res = "Invalid ShipOutDetail (empty or >100)";
            else if (errcode == "105")
                res = "Webservice: Duplicate ShipNo";
            else if (errcode == "110")
                res = "Webservice: Error";
            else if (errcode == "111")
                res = "Successful";

            return res;
        }
    }
}
