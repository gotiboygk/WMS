using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

/// <summary>
/// Summary description for AdminBasePageN
/// </summary>
namespace QI.UI.Admin
{
    public class AdminBasePageN : System.Web.UI.Page
    {
        #region Private Members

        private const string c_InvalidCharPattern = "[\\#\\$\\(\\)\\?\\`\\~\\!\\%\\^\\&\\*\\<\\>\\'\"\\;\\:\\[\\]\\{\\}]";
        private delegate void ProcessSaintize(Control value);

        #endregion

        #region Public Members

        private QNWebService.QNWebService _qnIvan;
        public QNWebService.QNWebService QNIvan
        {
            get
            {
                if (_qnIvan == null)
                {
                    _qnIvan = new QNWebService.QNWebService();
                }

                return _qnIvan;
            }
        }

        private wsLogin.wsUtility _wsLogin;
        public wsLogin.wsUtility wsLogin
        {
            get
            {
                if (_wsLogin == null)
                {
                    _wsLogin = new wsLogin.wsUtility();
                    _wsLogin.wsGetStaffAttributeCompleted += new wsLogin.wsGetStaffAttributeCompletedEventHandler(_wsLogin_wsGetStaffAttributeCompleted);
                    _wsLogin.wsGetUniqueIDForStaffCompleted += new wsLogin.wsGetUniqueIDForStaffCompletedEventHandler(_wsLogin_wsGetUniqueIDForStaffCompleted);
                }

                return _wsLogin;
            }
        }

        #endregion

        #region Public Property
        private long _currentarehouse = -1;
        public long WarehouseSuppID
        {
            get
            {
                if (Session["WarehouseID"] != null)
                    _currentarehouse = Convert.ToInt64(Session["WarehouseID"]);

                return _currentarehouse;
            }

            set
            {
                Session["WarehouseID"] = value;
            }
        }
        #endregion

        #region Constructor
        public AdminBasePageN()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        #endregion

        #region Page Events

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetAllowResponseInBrowserHistory(false);
        }

        #endregion

        #region Business Logic Handler

        private void SaintizeInput(Control value)
        {
            if (value == null)
                return;

            //to find out the textbox and modify the value
            if (value.GetType() == typeof(TextBox))
            {
                var txtTextBox = (TextBox)value;

                if (!txtTextBox.ID.ToString().ToUpper().Contains("PASSWORD"))
                    txtTextBox.Text = ReplaceValidInput(txtTextBox.Text);
            }

            ////loop through all child control
            foreach (Control ChildControl in value.Controls)
                SaintizeInput(ChildControl);
        }

        private string ReplaceValidInput(string value)
        {
            return System.Text.RegularExpressions.Regex.Replace(value, c_InvalidCharPattern, string.Empty);
        }

        public void ResetEditRow()
        {
            ViewState["isEditMode"] = false;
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

            if (Session["GUID"] != null)
            {
                wsLogin.wsGetStaffAttributeAsync(strTCO, "78", strTCO);
            }
            else
            {
                wsLogin.wsGetUniqueIDForStaffAsync(strTCO, 78, GetTrueIPAddress(HttpContext.Current.Request.ServerVariables["HTTP_HOST"], ref ipaddress2), 1);
            }
        }

        private string GetTrueIPAddress(string p, ref string ipaddress2)
        {
            if (string.IsNullOrEmpty(p))
                return string.Empty;

            string ipaddress1, returnIP;
            string strFlag = p + ": ";      //flag for test this function runs correctly for .my domain
            string AkamaiDomain = ConfigurationSettings.AppSettings["AkamaiDomain"].ToString();
            string[] AkamaiDomains = AkamaiDomain.Split(';');
            bool isAkamaiDomain = false;

            //to handle the special case for .my
            //If Not regex.Match(strDomain, "\.my").Success Then
            for (int i = 0; i <= AkamaiDomains.Length - 1; i++)
            {
                if (System.Text.RegularExpressions.Regex.Match(p, "(" + AkamaiDomains[i].Replace(".", "\\.").Replace(" ", "") + ")").Success)
                {
                    isAkamaiDomain = true;
                    break;
                }
            }

            if (isAkamaiDomain)
            {
                ipaddress2 = HttpContext.Current.Request.ServerVariables["remote_addr"];
                ipaddress1 = HttpContext.Current.Request.Headers["True-Client-IP"];
                returnIP = Convert.ToString(HttpContext.Current.Request.Headers["True-Client-IP"]);
            }
            else
            {
                ipaddress2 = HttpContext.Current.Request.Headers["True-Client-IP"];
                ipaddress1 = HttpContext.Current.Request.ServerVariables["remote_addr"];
                returnIP = Convert.ToString(HttpContext.Current.Request.ServerVariables["remote_addr"]);
            }

            if (string.IsNullOrEmpty(returnIP))
                returnIP = string.Empty;
            return returnIP;
        }

        private void _wsLogin_wsGetStaffAttributeCompleted(object sender, wsLogin.wsGetStaffAttributeCompletedEventArgs e)
        {
            if (e.Result.Tables.Count > 0 && e.Result.Tables[0].Rows.Count > 0)
            {
                string strValidID = e.Result.Tables[0].Rows[0]["TextValue"].ToString();
                if (Session["GUID"].ToString() != strValidID)
                {
                    //to log the detail to the errorlog
                    string ipaddress2 = string.Empty;
                    var strIPAddressNow = GetTrueIPAddress(HttpContext.Current.Request.ServerVariables["HTTP_HOST"], ref ipaddress2);
                    var strIPAddressDB = "";
                    if (e.Result.Tables[0].Rows[0]["Remarks"] != null)
                        strIPAddressDB = e.Result.Tables[0].Rows[0]["Remarks"].ToString();
                    QNIvan.AddErrorLog(e.UserState.ToString(), e.UserState.ToString(), "WMS.BasePage.CheckUniqueID", "MultiLogin Err: User GUID:" + Session["GUID"].ToString()
                        + " | DB GUID:" + strValidID + " | Current IP: " + strIPAddressNow + " | IP in DB: " + strIPAddressDB + " |");
                    Response.Redirect("~/ErrorMultiLogin.aspx");
                }
            }
        }

        private void _wsLogin_wsGetUniqueIDForStaffCompleted(object sender, wsLogin.wsGetUniqueIDForStaffCompletedEventArgs e)
        {
            Session["GUID"] = e.Result;
        }

        #endregion

        #region Grid Events

        protected void GridView_DataBound(object sender, EventArgs e)
        {
        }

        protected void GridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
        }

        protected void GridView_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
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
        }

        #endregion

        #region Utility

        /// <summary>
        /// Get dropdown value from HTTP Request
        /// </summary>
        /// <param name="ddl">Drop down list object</param>
        /// <returns>The selected value stored in HTTP Request</returns>
        public string GetDropDownListValue(DropDownList ddl)
        {
            return Request[ddl.UniqueID] == null ? string.Empty : Request[ddl.UniqueID];
        }

        /// <summary>
        /// Draw Popup message on the windows
        /// </summary>
        /// <param name="Msg"></param>
        public void PopupMsg(String Msg)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop", @"setTimeout(""popMsgDirect('" + Msg.Replace("'", "") + @"')"",10);", true);
        }

        #endregion
    }

}