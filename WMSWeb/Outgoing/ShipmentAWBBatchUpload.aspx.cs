//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by Qi 
//     Created: May 14, 2012  
//  
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description//     
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Excel;
using QI.BLL.WMS;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.Inventory;
using System.Text;


namespace QI.UI.Admin
{
    public partial class ShipmentAWBBatchUpload : AdminBasePage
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
            bool isProcessed = false;
            bool IsDataValid = true;
            var ErrorMsg = string.Empty;

            try
            {
                if (gvwOrderHeader.Rows.Count <= 0)
                {
                    this.PopupMsg("No Shipments available.");
                    return;
                }

                List<AWBBatchUploadConfirmRowInfo> RowInfoList = new List<AWBBatchUploadConfirmRowInfo>();
                AWBBatchUploadConfirmRowParameter parameter = new AWBBatchUploadConfirmRowParameter();

                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    CheckBox chk = (CheckBox)gvrow.FindControl("chkCheck");
                    TextBox txtPODRemark = (TextBox)gvrow.FindControl("txtPODRemark");

                    //Ignore unchecked row
                    if (!(chk.Checked && chk.Enabled))
                        continue;

                    //Set flag, if any record selected for process, then isProcessed = true
                    if (!isProcessed)
                        isProcessed = true;

                    //If AWBill is blank, then end loop
                    if (txtPODRemark.Text == "")
                    {
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Please enter POD Remark.";
                        if (IsDataValid)
                            IsDataValid = false;
                        break;    
                    }


                    AWBBatchUploadConfirmRowInfo gRowInfo = new AWBBatchUploadConfirmRowInfo();
                    string AWBNo = Convert.ToString(((Label)gvrow.FindControl("lblAWBNo")).Text);
                    string Courier = Convert.ToString(((Label)gvrow.FindControl("lblCourier")).Text);
                    decimal ShipNo = Convert.ToDecimal(((Label)gvrow.FindControl("lblShipNo")).Text);
                    string AWBDate = Convert.ToString(((Label)gvrow.FindControl("lblAWBDate")).Text);

                    gRowInfo.PODRemark = txtPODRemark.Text;
                    gRowInfo.OrderHeaderID = Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value);
                    gRowInfo.RowIndex = gvrow.RowIndex;
                    gRowInfo.AWBNo = AWBNo;
                    gRowInfo.ShipNo = ShipNo;
                    gRowInfo.Courier = Courier;
                    gRowInfo.AWBDate = AWBDate;

                    RowInfoList.Add(gRowInfo);
                }
                //Popup error message.
                if (!isProcessed)
                {
                    PopupMsg("Please select shipments to Upload.");
                    return;
                }
                else if (!IsDataValid)
                {
                    PopupMsg("Please Enter POD Remark.");
                    return;
                }

                parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());
                parameter.UserName = Globals.LoggedinUserName();
                parameter.warehouseID = this.CurrentWarehouseID;
                parameter.TransactionType = Convert.ToInt32(TransactionType.Stock_out);
                parameter.AWBRowInfo = RowInfoList.ToArray();

                ErrorMsg = WMSService.OutgoingUpdateAWBBatchUpload(ref parameter);

                if (ErrorMsg == "" && ErrorMsg.Length == 0)
                {
                    gvwOrderHeader.DataSource = null;
                    gvwOrderHeader.DataBind();
                    lblTotalShipments.Text = string.Empty;
                    //panelButton.Visible = false;
                    panelButton.Visible = gvwOrderHeader.Rows.Count != 0;
                    PopupMsg("All of the shipment have been uploaded.");
                }
                else
                {
                    GridViewRow gvrow = gvwOrderHeader.Rows[parameter.errorRowIndex];
                    gvrow.ForeColor = System.Drawing.Color.Red;
                    gvrow.ToolTip = ErrorMsg;
                    PopupMsg(ErrorMsg);
                    return;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, String.Empty, DateTime.Now, "ERROR", String.Format("Outgoing->AWB Batch Upload fail. {0}", ex.Message), Convert.ToInt32(User.Identity.Name), String.Empty);
                PopupMsg("Error! " + ex.Message);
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

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            //var btnUpload = sender as Button;

            //if (btnUpload == null)
            //    return;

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

                var ValidDate = true;
                var AllShipNos = new List<string>();
                var RowList = new List<QI.BLL.WMS.AWBBatchUploadRow>();
                var Parameter = new QI.BLL.WMS.AWBBatchUploadRowParameters();

                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count > 1)
                        dt.Columns.Add("Status");

                    foreach (DataRow dr in dt.Rows)
                    {
                        if (dr[1] != DBNull.Value)
                        {
                            AllShipNos.Add(dr[1].ToString());

                            if (Globals.IsNumeric(dr[1]))
                            {
                                var Row = new QI.BLL.WMS.AWBBatchUploadRow();
                                Row.OrderNo = dr[0].ToString();
                                Row.ShipNo = Convert.ToDecimal(dr[1].ToString());
                                Row.AWBNo = dr[2].ToString();

                                // Check Date Format
                                if (!CheckDate(dr[3].ToString()))
                                {
                                    ValidDate = false;
                                    break;
                                }
                                else
                                {
                                    Row.AWBDate = Convert.ToDateTime(dr[3].ToString());
                                }                                             
                                Row.Courier = dr[4].ToString();
                                Row.Remark = dr[5].ToString();
                                Row.UserID = Convert.ToInt32(User.Identity.Name);
                                
                                RowList.Add(Row);
                            }
                        }
                    }
                }
                else
                {
                    PopupMsg("There is no ShipNo in the Excel , please select a valid file to upload."); return;
                }

                if (ValidDate)
                {
                    Parameter.RowList = RowList.ToArray<AWBBatchUploadRow>();
                    Parameter.CurrentWarehouseID = this.CurrentWarehouseID;
                    Parameter.UserID = Convert.ToInt32(User.Identity.Name);

                    var ds = WMSServiceProxy.GetDataFromWebServiceAWBBatchUpload(ref Parameter);

                    var datasource = Parameter.AWBList.ToList<QI.BLL.WMS.AWBBatchUploadDTO>();

                    Session["DataSource"] = datasource;

                    gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["AWBBatchUploadSize"].ToString());
                    gvwOrderHeader.DataSource = datasource;
                    gvwOrderHeader.DataBind();

                    //Record Down the valid shipnos
                    ValidShipNos = datasource.Select(item => Convert.ToString(item.ShipNo)).ToList();

                    lblTotalShipments.Text = "Total shipments: " + Parameter.AWBList.Count();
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
            Response.AppendHeader("Content-Disposition", "attachment; filename=AWBBatchUploadTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/AWBBatchUploadTemplate.xls"));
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
    }
}
