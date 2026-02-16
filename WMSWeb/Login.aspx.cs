using System;
using System.Web;
using System.Web.UI;
using System.Web.Security;
using System.Configuration;
using System.Collections;
using QI;

public partial class frmLogin : System.Web.UI.Page
{
    #region Page Load Events

    protected void Page_Load(object sender, EventArgs e)
    {
        //Gar
        string LMID = Globals.GetUniqueKey();
        //Gar
        //Response.Buffer = true;
        //Response.ExpiresAbsolute = DateTime.Now.AddDays(-1D);
        //Response.Expires = -1500;
        //Response.CacheControl = "no-cache";
        // add by raymond chiu on 2010-Jan-05
        string strHTTPHost = HttpContext.Current.Request.ServerVariables["HTTP_HOST"];
        //if (strHTTPHost.IndexOf("globallifestyle.lk") >= 0)
        //{
        //    //true for L4 domain
        //    imgLogo.ImageUrl = "images/Login/design_logo.gif";
        //    imgLogo1.ImageUrl = "images/Login/design_logo1.gif";
        //}
        //else
        //{
        //    imgLogo.ImageUrl = "images/Login/design_01.gif";
        //    imgLogo1.ImageUrl = "images/Login/design_17.gif";
        //}
        imgLogo.ImageUrl = "images/Login/design_01.gif";
        imgLogo1.ImageUrl = "images/Login/design_17.gif";
        chkMain();
        txtuserName.Focus();
    }

    #endregion

    #region Page Button Events

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        // Initialize FormsAuthentication (reads the configuration and gets 
        // the cookie values and encryption keys for the given application        
        if (txtuserName.Text == "" || txtPassword.Text == "")
        {
            this.PopupMsg("Please Enter Username and password.");
        }

        AuthenticateUser();
    }

    #endregion

    #region Business Logic Handler

    // Modified by Jay Chung(2011-3-14) for new maintenance method
    private void chkMain()
    {
        if (IsMaintenancePeriod())
        {
            Server.Transfer("SysMainAlert.aspx");
        }

        //DateTime MainStart;
        //DateTime MainEnd;
        //DateTime GetNow;
        //String HaveMain;

        //HaveMain = ConfigurationSettings.AppSettings["AppHaveMain"].ToString();
        //if (HaveMain == "Y")
        //{
        //    MainStart = Convert.ToDateTime(ConfigurationSettings.AppSettings["AppMainStart"].ToString());
        //    MainEnd = Convert.ToDateTime(ConfigurationSettings.AppSettings["AppMainEnd"].ToString());
        //    GetNow = DateTime.Now;

        //    if (GetNow > MainStart && GetNow < MainEnd)
        //    {
        //        Server.Transfer("SysMainAlert.aspx");

        //    }

        //}
    }

    private void PopupMsg(String Msg)
    {
        string script = "<script language='javascript' type='text/javascript'>alert('" + Msg + "')</script>";
        Type type = this.GetType();
        Page.ClientScript.RegisterClientScriptBlock(type, "Pop", script);

    }

    private void AuthenticateUser()
    {
        var wsUtility = new wsLogin.wsUtility();
        var edpWS = new EDPWS.EDPWebSerivce();
        var user = QI.BLL.WMS.User.GetUserByUsernameAndPassword(txtuserName.Text, DataEncryption.EncryptString(txtPassword.Text));

        string recordURL = Request.Url.ToString();
        string enPassword = DataEncryption.EncryptString(txtPassword.Text.Trim());
     //   string sdf = DataEncryption.DecryptString(txtPassword.Text.Trim());
        string ipAddress2 = string.Empty;
        string ipAddress = GetTrueIPAddress(HttpContext.Current.Request.ServerVariables["HTTP_HOST"], ref ipAddress2).ToString();
        string browserType = GetBrowserVersion(HttpContext.Current.Request.UserAgent);
        string loginAuditID = string.Empty;
        bool isLoggedIn = false;
        Session["TokenVerified"] = false;

        if (user == null)
        {
            //  Username and or password not found in our database...
            loginAuditID = wsUtility.wsInsertAuditLogins(txtuserName.Text.Trim(), enPassword, ipAddress, ipAddress2, 3, recordURL, false, "", browserType, false).ToString();
            PopupMsg("Username / password incorrect. Please try again.");
            return;
        }

        if (user.Status != QI.AccountStatus.Active.ToString())
        {
            //wsUtility.wsInsertAuditLogins(txtuserName.Text.Trim(), enPassword, ipAddress, ipAddress2, 3, recordURL, true, "", browserType, false);
            loginAuditID = wsUtility.wsInsertAuditLogins(txtuserName.Text.Trim(), enPassword, ipAddress, ipAddress2, 3, recordURL, false, "", browserType, false).ToString();
            PopupMsg("Your account has disabled, please contact your Administrator.");
            return;
        }
        //LoginAuditID = wsUtility.wsInsertAuditLogins(txtuserName.Text.Trim(), enPassword, IPAddress, IPAddress2, 3, RecordURL, true, "", BrowserType, true).ToString();

        if (ConfigurationSettings.AppSettings["IPRestrictionFlag"].ToString() == "Y")
        {
            string msg = "";
            bool result;
            if (ipAddress.Trim() != "")
            {
                result = edpWS.WSCheckIPRestriction(ref msg, txtuserName.Text.Trim(), 10, ipAddress);
                Session["Session_IPAddress"] = ipAddress;
            }
            else
            {
                result = edpWS.WSCheckIPRestriction(ref msg, txtuserName.Text.Trim(), 10, ipAddress2);
                Session["Session_IPAddress"] = ipAddress2;
            }

            if (result == false)
            {
                loginAuditID = wsUtility.wsInsertAuditLogins(txtuserName.Text.Trim(), enPassword, ipAddress, ipAddress2, 3, recordURL, false, "", browserType, false).ToString();
                PopupMsg("Sorry, you are not allowed to access this site from your current location.");
                return;
            }

            loginAuditID = wsUtility.wsInsertAuditLogins(txtuserName.Text.Trim(), enPassword, ipAddress, ipAddress2, 0, recordURL, true, "", browserType, result).ToString();
        }
        else
        {
            loginAuditID = wsUtility.wsInsertAuditLogins(txtuserName.Text.Trim(), enPassword, ipAddress, ipAddress2, 3, recordURL, true, "", browserType, true).ToString();
        }

        // Redirect to requested URL, or homepage if no previous page requested

        /////string returnUrl = Request.QueryString["ReturnUrl"];
        /////if (returnUrl == null) returnUrl = "Default.aspx";

        // Don't call the FormsAuthentication.RedirectFromLoginPage since it could
        // replace the authentication ticket we just added
        FormsAuthentication.Initialize();
        FormsAuthentication.HashPasswordForStoringInConfigFile(txtPassword.Text, "sha1");

        Session["user"] = user;
        Session["LoginAuditID"] = loginAuditID.ToString();
        Session["UserSession"] = txtuserName.Text.Trim();
        Session["WarehouseID"] = -2;
        Session["UserID"] = user.UserID.ToString();

        // Added by Jay Chung(2011-3-22) for checking password expiry
        if (ConfigurationSettings.AppSettings["PasswordExpiryFlag"].ToString() == "Y")
        {
            if (!CheckPasswordExpiry(user.UserName))
            {
                //InitialFormAuthentication(user);
                Response.Redirect("ChangePasswordN.aspx");
            }
        }

        if (ConfigurationSettings.AppSettings["2FAFlag"].ToString() == "Y")
        {
            //call 2FA check
            var tmpcheck2fa = wsUtility.ws2FACheckRequire2FAForStaff(txtuserName.Text.Trim(), "WMS");

            if (tmpcheck2fa == wsLogin.TwoFactorCheckType.Hard ||
                tmpcheck2fa == wsLogin.TwoFactorCheckType.SMS ||
                tmpcheck2fa == wsLogin.TwoFactorCheckType.Soft)
            {
                Session["tmpcheck2fa"] = tmpcheck2fa;
                Session["TokenTimes"] = 1;
                HttpContext.Current.Response.Redirect("VerifyToken.aspx");
                //Response.Redirect("VerifyToken.aspx")
                //Response.Write(PopUpNew("VerifyToken.aspx", 770, 530, "VerifyToken").ToString)

            }
            else
            {
                InitialFormAuthentication(user);
                HttpContext.Current.Response.Redirect("Transmit.aspx");
                //PopupMsg("Login failed due to 2FA Logic failed");
                //return;
            }
        }
        else
        {
            InitialFormAuthentication(user);
            HttpContext.Current.Response.Redirect("Transmit.aspx");
        }

        if (isLoggedIn)
            this.PopupMsg("You are already logged in / Last session was not closed properly, Please try again later.");
        else
            this.PopupMsg("Username / password incorrect. Please try again.");
    }

    private string GetBrowserVersion(string strUserAgent)
    {
        ArrayList RegexList = new ArrayList();

        RegexList.Add("(msie [\\d.]+)()");    //IE
        RegexList.Add("(firefox\\/[\\d.]+)()");    //firefox
        RegexList.Add("(chrome\\/[\\d.]+)()");    //chrome
        RegexList.Add("Version\\/([\\d.]+) (Safari\\/)");   //safari
        RegexList.Add("(opera.[\\d.]+)()");    //opera

        System.Text.RegularExpressions.Match RegMatch;
        int i;
        for (i = 0; i <= RegexList.Count - 1; i++)
        {
            RegMatch = System.Text.RegularExpressions.Regex.Match(strUserAgent, RegexList[i].ToString(), System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (RegMatch.Success)
            {
                return RegMatch.Result("$2$1");
            }

        }

        return "Unknown: " + strUserAgent.Substring(0, Math.Min(200, strUserAgent.Length));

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

    private void InitialFormAuthentication(QI.BLL.WMS.User user)
    {
        // Create a new ticket used for authentication
        FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
            1, // Ticket version
            user.UserID.ToString(),  //txtuserName.Text, // Username to be associated with this ticket
            DateTime.Now, // Date/time issued
            DateTime.Now.AddMinutes(Session.Timeout), // Date/time to expire
            false, // "true" for a persistent user cookie (could be a checkbox on form)
            string.Empty, // User-data  (the roles from the user record)
            FormsAuthentication.FormsCookiePath); // Path cookie is valid for

        // Hash the cookie for transport over the wire
        string hash = FormsAuthentication.Encrypt(ticket);
        HttpCookie cookie = new HttpCookie(
            FormsAuthentication.FormsCookieName, // Name of auth cookie
            hash); // Hashed ticket

        // Add the cookie to the list for outbound response
        Response.Cookies.Add(cookie);
    }

    #endregion

    // Added by Jay Chung(2011-3-14) for new maintenance method
    private bool IsMaintenancePeriod()
    {
        bool IsSpecialMaintenanceSetup = false;

        if (ConfigurationManager.AppSettings["SpecialMaintenanceSetup"].ToString().ToUpper() == "Y")
        {
            IsSpecialMaintenanceSetup = true;
        }
        else if (ConfigurationManager.AppSettings["SpecialMaintenanceSetup"].ToString().ToUpper() == "N")
        {
            IsSpecialMaintenanceSetup = false;
        }

        DateTime TimeNow = DateTime.Now;

        if (IsSpecialMaintenanceSetup)
        {
            //Special maintenance
            string strSpecialMaintenance = ConfigurationManager.AppSettings["SpecialMaintenanceTimePeriod"].ToString();

            string[] strTimeSlot = strSpecialMaintenance.Split(',');
            if (TimeNow > Convert.ToDateTime(strTimeSlot[0].Trim()) && TimeNow < Convert.ToDateTime(strTimeSlot[1].Trim()))
            {
                Session["Timeflag"] = true;
                Session["SOMSMainStart"] = strTimeSlot[0];
                Session["SOMSMainEnd"] = strTimeSlot[1];
                return true;
            }
        }
        else
        {
            //Regular maintenance
            string strRegularMaintenance = ConfigurationManager.AppSettings["RegularMaintenanceTimePeriod"].ToString();

            string[] strTimeSlot = strRegularMaintenance.Split(';');
            foreach (string timeSlot in strTimeSlot)
            {
                string[] timePeriod = timeSlot.Split(',');

                if (timePeriod[0].TrimStart().ToUpper() == TimeNow.DayOfWeek.ToString().ToUpper().Substring(0, 3))
                {
                    DateTime TimeNowWithoutDate = Convert.ToDateTime(TimeNow.ToString("HH:mm:ss"));
                    if (TimeNowWithoutDate > Convert.ToDateTime(timePeriod[1].Trim()) && TimeNowWithoutDate < Convert.ToDateTime(timePeriod[2].Trim()))
                    {
                        Session["Timeflag"] = false;
                        Session["SOMSMainStart"] = Convert.ToDateTime(timePeriod[1].Trim());
                        Session["SOMSMainEnd"] = Convert.ToDateTime(timePeriod[2].Trim());
                        return true;
                    }
                }
            }
        }

        return false;
    }

    // Added by Jay Chung(2011-3-22)
    /// <summary>
    ///     Check Passowrd Expiry
    /// </summary>
    /// <param name="UserID">string</param>
    /// <returns>bool</returns>
    private bool CheckPasswordExpiry(string UserID)
    {
        QNWSBackOffice.QNWebServiceBackOffice QNWSBackOffice = new QNWSBackOffice.QNWebServiceBackOffice();
        bool result = false;

        if (!string.IsNullOrEmpty(UserID))
        {
            result = QNWSBackOffice.WSCompareExpiryPwd(UserID, 10);
        }

        return result;
    }
}