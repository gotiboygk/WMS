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
using QI.UI.Admin;
using QI.BLL.WMS;
using QI;

public partial class Transmit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null || !User.Identity.IsAuthenticated)
            return;

        var user = (QI.BLL.WMS.User)Session["user"];
        var wsUtility = new wsLogin.wsUtility();
        var strTCO = Session["UserSession"].ToString();
        var loginAuditID = Session["LoginAuditID"].ToString();
        var ipaddress2 = string.Empty;

        wsUtility.wsUpdateAuditLoginEndTimeCompleted +=
            new wsLogin.wsUpdateAuditLoginEndTimeCompletedEventHandler(wsUtility_wsUpdateAuditLoginEndTimeCompleted);
        wsUtility.wsGetUniqueIDForStaffCompleted +=
            new wsLogin.wsGetUniqueIDForStaffCompletedEventHandler(wsUtility_wsGetUniqueIDForStaffCompleted);

        wsUtility.wsUpdateAuditLoginEndTimeAsync(loginAuditID, "Default.aZOspx", 1);
        wsUtility.wsGetUniqueIDForStaffAsync(strTCO, 78, GetTrueIPAddress(HttpContext.Current.Request.ServerVariables["HTTP_HOST"], ref ipaddress2), 2);

        string strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
        {
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];
        }

        Session["TokenVerified"] = true;
        Session["AuditID"] = Audit.InsertAudit(user.UserID, Globals.GetDate(), null, strIpAddress);

        Response.Redirect("Default.aspx", true);
    }

    void wsUtility_wsGetUniqueIDForStaffCompleted(object sender, wsLogin.wsGetUniqueIDForStaffCompletedEventArgs e)
    {
        Session["GUID"] = e.Result;
    }

    void wsUtility_wsUpdateAuditLoginEndTimeCompleted(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
    {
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

    //protected void Page_Load(object sender, EventArgs e)
    //{
    //    if (User.Identity.IsAuthenticated && Session["user"] != null)
    //    {
    //        string LoginAuditID = Session["LoginAuditID"].ToString();

    //        QI.BLL.WMS.User user = (QI.BLL.WMS.User)Session["user"];
    //        bool isLoggedIn = false, isfirstlogin = false;
    //        Audit.ListAudit lastLogins = Audit.GetAuditsUserID(user.UserID, " LOGINTIME DESC ", 0, 1);

    //        if (lastLogins.Count > 0)
    //        {
    //            if (!lastLogins[0].LogoutTime.HasValue)
    //            {
    //                //isLoggedIn = true;  /// comment this line to stop checking Multiple logins
    //            }

    //        }
    //        else
    //        {
    //            isfirstlogin = true;
    //        }
    //        if (!isLoggedIn)
    //        {

    //            string strIpAddress;
    //            strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
    //            if (strIpAddress == null)
    //            {
    //                strIpAddress = Request.ServerVariables["REMOTE_ADDR"];
    //            }

    //            Session["AuditID"] = Audit.InsertAudit(user.UserID, Globals.GetDate(), null, strIpAddress);
    //            wsLogin.wsUtility wsUtility = new wsLogin.wsUtility();
    //            Session["TokenVerified"] = true;
    //            if (isfirstlogin)
    //            {
    //                wsUtility.wsUpdateAuditLoginEndTime(LoginAuditID, "ChangePassword.aspx");
    //                Response.Redirect("ChangePassword.aspx", true);
    //            }
    //            else
    //            {
    //                wsUtility.wsUpdateAuditLoginEndTime(LoginAuditID, "Default.aspx");
    //                Response.Redirect("Default.aspx", true);
    //            }
    //        }
    //    }
    //}
}
