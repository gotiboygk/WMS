//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using QI.BLL.WMS;
using QI;
using System.Data.SqlClient;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public class AdminBasePage : System.Web.UI.Page
    {
        private TableCell _actionsCell;
        private string _commandName;
        private bool _addButtonClicked = false;
        private static int _lastEditRow = -1;
        private static string _lastCssRowBackground = null;
        private static string _editCssRowBackground = "grid_view_hilite";

        //@, #, $, (, )
        public const string c_InvalidCharPattern = "[\\#\\$\\(\\)\\?\\`\\~\\!\\%\\^\\&\\*\\<\\>\\'\"\\;\\:\\[\\]\\{\\}]";
        protected Boolean strpage = true;

        public void Page_Load(object sender, EventArgs e)
        {
            CheckUniqueID();
            if (strpage == true)
                Response.Cache.SetCacheability(HttpCacheability.NoCache);

            Response.Cache.SetAllowResponseInBrowserHistory(false);

            if (Page.IsPostBack)
                SaintizeInput(this.Page);

        }


        protected Boolean IsInputValid(string strInput)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(strInput, c_InvalidCharPattern))
                return false;
            else
                return true;
        }

        protected string ReplaceValidInput(string strInput)
        {
            return System.Text.RegularExpressions.Regex.Replace(strInput, c_InvalidCharPattern, "");
        }

        //to loop through all control in the page to remove invalid char
        protected void SaintizeInput(Control objControl)
        {
            if (objControl == null)
                return;

            //to find out the textbox and modify the value
            if (objControl.GetType() == typeof(TextBox))
            {
                if (!((TextBox)objControl).ID.ToString().ToUpper().Contains("PASSWORD"))
                    ((TextBox)objControl).Text = ReplaceValidInput(((TextBox)objControl).Text);
            }

            ////loop through all child control
            foreach (Control ChildControl in objControl.Controls)
                SaintizeInput(ChildControl);


        }

        private string GetTrueIPAddress(string strDomain, ref string IPAddress2)
        {
            try
            {
                if (string.IsNullOrEmpty(strDomain))
                    return "";

                string strFlag = strDomain + ": ";      //flag for test this function runs correctly for .my domain

                string AkamaiDomain = ConfigurationSettings.AppSettings["AkamaiDomain"].ToString();

                string[] AkamaiDomains = AkamaiDomain.Split(';');
                Boolean IsAkamaiDomain = false;

                //to handle the special case for .my
                //If Not regex.Match(strDomain, "\.my").Success Then
                int i;

                for (i = 0; i <= AkamaiDomains.Length - 1; i++)
                {
                    if (System.Text.RegularExpressions.Regex.Match(strDomain, "(" + AkamaiDomains[i].Replace(".", "\\.").Replace(" ", "") + ")").Success)
                    {
                        IsAkamaiDomain = true;
                        break;
                    }
                }


                string IPAddress1;

                if (IsAkamaiDomain)
                {
                    IPAddress2 = HttpContext.Current.Request.ServerVariables["remote_addr"];
                    IPAddress1 = HttpContext.Current.Request.Headers["True-Client-IP"];
                }
                else
                {
                    IPAddress2 = HttpContext.Current.Request.Headers["True-Client-IP"];
                    IPAddress1 = HttpContext.Current.Request.ServerVariables["remote_addr"];
                }


                string ReturnIP = "";
                if (IsAkamaiDomain)
                {
                    ReturnIP = Convert.ToString(HttpContext.Current.Request.Headers["True-Client-IP"]);
                    if (string.IsNullOrEmpty(ReturnIP))
                        ReturnIP = "";
                    return ReturnIP;
                }
                else
                {
                    ReturnIP = Convert.ToString(HttpContext.Current.Request.ServerVariables["remote_addr"]);
                    if (string.IsNullOrEmpty(ReturnIP))
                        ReturnIP = "";

                    return ReturnIP;
                }

            }
            catch (Exception ex)
            {
                QNWebService.QNWebService QNIvan = new QNWebService.QNWebService();
                string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
                QNIvan.AddErrorLog("", "System", "VO::OtherFunctions::GetTrueIPAddress", ErrorDesc);
                return "";
            }

        }

        private void CheckUniqueID()
        {
            if (Session["UserSession"] == null)
                return;

            string strTCO = Session["UserSession"].ToString();
            string strExcludeID = System.Configuration.ConfigurationSettings.AppSettings["CheckMultiLoginExcludeList"];
            string ipaddress2 = "";

            //eric 20100120, this part is for testing which exclude some IR ID for the multi-login Checking
            if (strExcludeID.ToUpper().IndexOf("ALL", 0) >= 0 || strExcludeID.ToUpper().IndexOf(strTCO.ToUpper(), 0) >= 0)
                return;

            if (strTCO == string.Empty)
                return;

            //if the GUID is assigned, compare the 2 id
            //otherwise assign a new id from the webservice
            if (Session["GUID"] != null)
            {
                QNWebService.QNWebService QNIvan = new QNWebService.QNWebService();

                var ws = new wsLogin.wsUtility();
                DataSet ds = ws.wsGetStaffAttribute(strTCO, "78");

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    string strValidID = ds.Tables[0].Rows[0]["TextValue"].ToString();
                    if (Session["GUID"].ToString() != strValidID)
                    {
                        //to log the detail to the errorlog
                        string strIPAddressNow = GetTrueIPAddress(HttpContext.Current.Request.ServerVariables["HTTP_HOST"], ref ipaddress2);
                        string strIPAddressDB = "";
                        if (ds.Tables[0].Rows[0]["Remarks"] != null)
                            strIPAddressDB = ds.Tables[0].Rows[0]["Remarks"].ToString();
                        QNIvan.AddErrorLog(strTCO, strTCO, "WMS.BasePage.CheckUniqueID", "MultiLogin Err: User GUID:" + Session["GUID"].ToString()
                            + " | DB GUID:" + strValidID + " | Current IP: " + strIPAddressNow + " | IP in DB: " + strIPAddressDB + " |");
                        Response.Redirect("~/ErrorMultiLogin.aspx");
                    }
                }
            }
            else
            {
                wsLogin.wsUtility wsLogin = new wsLogin.wsUtility();
                Session["GUID"] = wsLogin.wsGetUniqueIDForStaff(strTCO, 78, GetTrueIPAddress(HttpContext.Current.Request.ServerVariables["HTTP_HOST"], ref ipaddress2));
            }
        }

        protected override void InitializeCulture()
        {
            string culture = "en-GB"; ;
            this.Culture = culture;
            this.UICulture = culture;
        }

        public bool isHasBoms(DataSet products)
        {
            DataSet ds = products;
            DataTable dt = ds.Tables[0].Copy();
            for (int i = 0; i <= dt.Rows.Count - 1; i++)
            {
                BOM.ListBOM tmpBom = BOM.GetBOMsAssemblyID(long.Parse(dt.Rows[i]["ProductSupplimentID"].ToString()));
                if (tmpBom == null || tmpBom.Count == 0)
                    return false;
            }
            return true;
        }

        public DataSet GetSelectProduct(DataSet dstemp, DropDownList ddlProductCode, ref string selectprodid)
        {
            DataSet ds = dstemp;
            DataTable dt = ds.Tables[0].Copy();
            for (int i = 0; i <= ddlProductCode.Items.Count - 1; i++)
            {
                for (int j = 0; j <= dt.Rows.Count - 1; j++)
                {
                    DataRow dr = dt.Rows[j];
                    if (dr["ProductID"].ToString() == ddlProductCode.Items[i].Text.Trim().ToString())
                        dt.Rows.RemoveAt(j);
                }
            }

            for (int i = 0; i <= dt.Rows.Count - 1; i++)
            {
                if (dt.Rows[i]["isDefault"].ToString() == "1")
                    selectprodid = dt.Rows[i]["ProductSupplimentID"].ToString();
            }
            DataSet ds1 = new DataSet();
            ds1.Tables.Add(dt);
            return ds1;
        }

        public Int64 CurrentWarehouseID
        {
            get
            {
                Int64 _currentarehouse = -1;
                if (Session["WarehouseID"] != null)
                    _currentarehouse = Convert.ToInt64(Session["WarehouseID"]);

                return _currentarehouse;
            }

            set
            {
                Session["WarehouseID"] = value;
            }
        }

        public int MaxPagingSize
        {
            get
            {
                return Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaxPagingSize"]);
            }
        }

        public void errorlogofSOMS(DataSet ds)
        {
            if (!ds.Tables[0].Columns.Contains("ErrorCode"))
            {
                return;
            }

            string str = "SOMS Error: (";
            bool iserror = false;
            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
            {
                if (i == 0 && ds.Tables[0].Rows[0][0] is DataSet)
                {
                    str += " (";
                    DataSet ds1 = ((DataSet)ds.Tables[0].Rows[0][0]);
                    for (int k = 0; k < ds1.Tables[0].Rows.Count; k++)
                    {
                        str += ds1.Tables[0].Columns[i].ColumnName.ToString() + ", ";
                    }
                    str += ") {";
                }
                else
                {
                    str += ds.Tables[0].Columns[i].ColumnName.ToString() + ", ";
                }
            }
            str += ")";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                if (ds.Tables[0].Rows[i]["ErrorCode"].ToString() != "0")
                {
                    str += " (";
                    if (ds.Tables[0].Rows[i][0] is DataSet)
                    {
                        DataSet ds1 = ((DataSet)ds.Tables[0].Rows[i][0]);
                        str += " (";
                        for (int k = 0; k < ds1.Tables[0].Rows.Count; k++)
                        {
                            if (ds.Tables[0].Rows[i][k] == null)
                                str += "null,";
                            else
                                str += ds.Tables[0].Rows[i][k].ToString() + ",";
                        }
                        str += ") (";
                    }
                    else
                    {
                        if (ds.Tables[0].Rows[i][0] == null)
                            str += "null,";
                        else
                            str += ds.Tables[0].Rows[i][0].ToString() + ",";
                    }

                    for (int j = 1; j < ds.Tables[0].Columns.Count; j++)
                    {
                        if (ds.Tables[0].Rows[i][j] == null)
                            str += "null,";
                        else
                            str += ds.Tables[0].Rows[i][j].ToString() + ",";
                    }
                    str += ")";
                    iserror = true;
                }
            }

            if (iserror)
            {
                //QNWebService.QNWebService ws = new QNWebService.QNWebService();
                //ws.AddErrorLog(string.Format("{0:yyyy-MM-dd hh24:mm:ss}", DateTime.Now), Page.User.Identity.Name, "SOMS Error", str);
                QI.BLL.Inventory.Product.InsertWSTracking("SOMS ERROR", str.Replace("'", ""), "", Convert.ToInt32(Globals.LoggedinUserID()));

            }

        }

        public void ExceptionError(Exception ex)
        {
            QI.BLL.Inventory.Product.InsertWSTracking("ERROR", ex.Message.Replace("'", ""), ex.StackTrace.Replace("'", ""), Convert.ToInt32(Globals.LoggedinUserID()));
        }

        protected override void OnError(EventArgs e)
        {
            base.OnError(e);
                                                                                                                                                                                                  
            Exception ex = Server.GetLastError();

            #region ErrorInfo Log
            try
            {
                if (ex != null)
                {
                    QI.BLL.Inventory.Product.InsertWSTracking("ERROR", ex.Message.Replace("'", ""), ex.StackTrace.Replace("'", ""), Convert.ToInt32(Globals.LoggedinUserID()));
                }
                if (ex.InnerException != null)
                {
                    QI.BLL.Inventory.Product.InsertWSTracking("ERROR", ex.InnerException.Message.Replace("'", ""), ex.InnerException.StackTrace.Replace("'", ""), Convert.ToInt32(Globals.LoggedinUserID()));
                }
            }
            catch { }
            #endregion

            Server.ClearError();
            Response.Redirect("~/Error.aspx");
        }


        protected override void OnLoad(EventArgs e)
        {
            if (!Page.User.Identity.IsAuthenticated)
            {
                if (!this.Request.Url.PathAndQuery.Contains("Reports") && !this.Request.Url.PathAndQuery.Contains("Error.aspx"))
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popSession", "try { parent.refreshme();} catch(e) {parent.parent.refreshme(); }", true);
                else
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popSession", "parent.refreshme();", true);
            }

            if (this.CurrentWarehouseID == -1)
            {
                FormsAuthentication.SignOut();

                if (!this.Request.Url.PathAndQuery.Contains("Reports"))
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popSession", "try { parent.refreshme();} catch(e) {parent.parent.refreshme(); }", true);
                else
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popSession", "parent.refreshme();", true);
            }


            base.OnLoad(e);
            Response.Buffer = true;
            Response.ExpiresAbsolute = DateTime.Now.AddDays(-1D);
            Response.Expires = -1500;
            Response.CacheControl = "no-cache";

            if (!Page.IsPostBack)
            {
                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "1")
                        this.PopupMsg("Record was added sucessfully");
                    if (Request.QueryString["flag"].ToString() == "2")
                        this.PopupMsg("Record was updated sucessfully");
                }
            }

            if (!this.Request.Url.PathAndQuery.Contains("Reports"))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "___sessioncounter", @"CheckParent('" + this.BaseUrl + "');try { parent.count = 0; } catch(e) { parent.parent.count = 0;}", true);
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "__setheight", @"setTimeout(""setHeight();"", 100);", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "___sessioncounter", @"parent.count = 0;", true);
            }

        }

        //protected override void OnError(EventArgs e)
        //{
        //    base.OnError(e);
        //    PopupMsg("An unspecified error occurred.");
        //}



        public void ResetEditRow()
        {
            _lastEditRow = -1;
            ViewState["isEditMode"] = false;
        }

        public void Sort(GridView grid, GridViewRow r)
        {
            int index = 0;

            if (grid.SortExpression == "")
            {
                r.Cells[index].CssClass = "tableHeaderDown";
            }
            else
            {
                foreach (DataControlField field in grid.Columns)
                {
                    if (field.SortExpression == grid.SortExpression)
                    {
                        index = grid.Columns.IndexOf(field);
                        break;
                    }
                }

                if (grid.SortDirection == SortDirection.Ascending)
                {
                    r.Cells[index].CssClass = "tableHeaderDown";
                }
                else
                {
                    r.Cells[index].CssClass = "tableHeaderUp";
                }
            }
        }

        private void ShowButton(string id, bool visible)
        {
            Button btn = (Button)_actionsCell.FindControl(id);
            btn.Visible = visible;
        }

        protected void GridView_DataBound(object sender, EventArgs e)
        {
            ResetEditRow();
        }

        protected void GridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            _commandName = e.CommandName;
            string cmdType = e.CommandSource.GetType().ToString();
            if (cmdType == "System.Web.UI.WebControls.Button")
            {
                GridViewRow grdRow = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                _lastEditRow = grdRow.RowIndex;
                if (_lastEditRow > -1)
                {
                    if (((Button)e.CommandSource).Text != "Cancel")
                    {
                        if (Request.Url.PathAndQuery.Contains("Admin"))
                        {
                            _lastCssRowBackground = grdRow.CssClass;
                            _editCssRowBackground = "grid_view_hilite";
                        }
                        else
                        {
                            ViewState["isEditMode"] = false;
                            _editCssRowBackground = _lastCssRowBackground;
                        }
                    }
                    else
                    {
                        ViewState["isEditMode"] = false;
                        _editCssRowBackground = _lastCssRowBackground;
                    }

                    if (((Button)e.CommandSource).Text != "Update")
                    {
                        ViewState["isEditMode"] = false;
                    }
                }
            }
            else
            {
                _lastEditRow = -1;
            }
        }

        bool isEditMode = false;
        protected void GridView_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                this.Sort((GridView)sender, e.Row);
            }
            if (e.Row.RowType == DataControlRowType.Header)
                e.Row.CssClass = "header";

            //Add CSS class on normal row.
            if (e.Row.RowType == DataControlRowType.DataRow &&
                      e.Row.RowState == DataControlRowState.Normal)
                e.Row.CssClass = "normal";

            //Add CSS class on alternate row.
            if (e.Row.RowType == DataControlRowType.DataRow &&
                      e.Row.RowState == DataControlRowState.Alternate)
                e.Row.CssClass = "alternate";

            //Add CSS class on alternate row.
            if (e.Row.RowType == DataControlRowType.Pager)
                e.Row.CssClass = "paging";



            if (e.Row.RowIndex == _lastEditRow && _lastEditRow > -1)
            {
                e.Row.CssClass = _editCssRowBackground;
            }
            GridViewRow row = e.Row;
            if ((row.RowState & DataControlRowState.Edit) == DataControlRowState.Edit)
            {
                if (!String.IsNullOrEmpty(_commandName))
                {
                    _actionsCell = row.Cells[row.Cells.Count - 1];

                    bool isEditMode = (_commandName == "Edit");

                    // Retrieve the row that contains the button clicked 
                    // by the user from the Rows collection.
                    ShowButton("btnUpdate", (!isEditMode));
                    ShowButton("btnDelete", (!isEditMode));
                    ShowButton("btnSave", isEditMode);
                    ShowButton("btnCancel", isEditMode);
                    ViewState["isEditMode"] = true;

                    //Set label of save
                    Button btnSave = (Button)_actionsCell.FindControl("btnSave");
                    if (_addButtonClicked)
                        btnSave.Text = "Save New";
                    else
                        btnSave.Text = "Save";

                }
            }
        }

        public void PopupMsg(String Msg)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop", @"setTimeout(""popMsgDirect('" + Msg.Replace("'", "") + @"')"",10);", true);
        }

        public string PopUp(string URL, int intwidth, int intheight)
        {
            string MyStr;
            MyStr = "<script language='javascript'>" +
                    "var popWin = null;" +
                    "{popWin = window.open('" + URL + "', 'myWin', 'scrollbars=yes,location=no, resizable=1,width=" + intwidth + ",height=" + intheight + ",left=100,top=50');parent.count = 0;} " +
                //"if (popWin != null) {" +
                //"if (popWin.opener == null) {" +
                //"popWin.opener = self; " +
                //"}" +
                //"popWin.location.href = '" + URL + "';" +
                //"}" +
                   "</script>";
            return MyStr;
        }

        public void AddChangeLog(Modules module, Actions action, string Submodule, string Description)
        {
            //ChangeLog changelog = new ChangeLog();

            ////ChangeLog.InsertChangeLog(Globals.GetDate(), 
            ////                          Convert.ToInt32(module),
            ////                          Convert.ToInt32(HttpContext.Current.User.Identity.Name),
            ////                          Submodule,
            ////                          action.ToString() ,
            ////                          Description);
        }

        int stopcount = 0;
        public bool IsInRole(Modules module, AccessLevel acces)
        {
            string warehouse = "-1";
            if (Session["WarehouseID"] != null)
                warehouse = Session["WarehouseID"].ToString();
            if (ViewState["isEditMode"] == null)
                isEditMode = false;
            else
                isEditMode = (Boolean)ViewState["isEditMode"];

            bool ret = false;
            if (isEditMode)
            {
                stopcount += 1;
            }
            else
                ret = Page.User.IsInRole(warehouse + Convert.ToInt32(module).ToString() + Convert.ToInt32(acces).ToString());

            if (stopcount == 2)
                ViewState["isEditMode"] = false;

            return ret;
        }

        public string BaseUrl
        {
            get
            {
                string url = this.Request.ApplicationPath;
                if (url.EndsWith("/"))
                    return url;
                else
                    return url + "/";
            }
        }

        public string FullBaseUrl
        {
            get
            {
                return this.Request.Url.AbsoluteUri.Replace(
                   this.Request.Url.PathAndQuery, "") + this.BaseUrl;
            }
        }

        /// <summary>
        /// Get dropdown value from HTTP Request
        /// </summary>
        /// <param name="ddl">Drop down list object</param>
        /// <returns>The selected value stored in HTTP Request</returns>
        public string GetDropDownListValue(DropDownList ddl)
        {
            return Request[ddl.UniqueID] == null ? string.Empty : Request[ddl.UniqueID];
        }

        private QI.BLL.SOMS.WMSMWebService _wmsWebSerivce;
        public QI.BLL.SOMS.WMSMWebService WMSWebService
        {
            get
            {
                if (_wmsWebSerivce == null)
                {
                    _wmsWebSerivce = new QI.BLL.SOMS.WMSMWebService();
                    _wmsWebSerivce.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                    _wmsWebSerivce.SetPolicy("ClientPolicy");
                }
                return _wmsWebSerivce;
            }
        }

        /// <summary>
        /// Common attributes for all pages
        /// </summary>
        protected static WMSService WMSService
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
    }
}