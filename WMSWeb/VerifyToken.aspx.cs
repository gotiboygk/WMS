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
using System.Text;
using QI;
using QI.BLL.WMS;
using QI.UI.Admin;

public partial class VerifyToken : System.Web.UI.Page
{
    private const string sess_domainCountryCode = "login_domaincountrycode";
    private string pageCountryCode = "";

    EDPWS.EDPWebSerivce EDPWS = new EDPWS.EDPWebSerivce();
    QNEncryptWS.Coding QNEncrypt = new QNEncryptWS.Coding();
    wsLogin.wsUtility QNUtilityWS2 = new wsLogin.wsUtility();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null || Session["LoginAuditID"] == null)
            Response.Redirect("Login.aspx");

        if (!IsPostBack)
        {
            string requestURL = Request.Url.ToString();
            string domainCountryCode = (CLSTool.GetDomainCountryCode(requestURL)).ToString().Trim();
            Session[sess_domainCountryCode] = domainCountryCode;


            pageCountryCode = domainCountryCode;

            //set control
            //imgHeaderLogo.ImageUrl = TranslateText("images/main01.gif");            

            QNUtilityWS2.wsUpdateAuditLoginEndTime(Session["LoginAuditID"].ToString(), "VerifyToken.aspx");
            txtPassword.Attributes.Add("onkeydown", "if(event.which || event.keyCode){if ((event.which == 13) || (event.keyCode == 13)) {document.getElementById('" + btnsubmit.ClientID + "').click();return false;}} else {return true}; ");
        }
    }

    protected void btnclear_Click(object sender, EventArgs e)
    {
        txtPassword.Text = "";
        lblError.Visible = false;
    }

    protected void btnsubmit_Click(object sender, EventArgs e)
    {

        //string checkstatus1, password;

        //string checkstatus, email, checkname;
        //string encodepassword;
        //string tempvar, tco;

        string EnPwd = "";
        //string loginstatus, access_right_func, access_right_country;
        //string ecardname, description;
        //string Name, addr1, addr2, city, state, country, zipcode;
        //Boolean tmpevoucherstatus;

        string requestUserAgent = Request.UserAgent.Trim();
        string browserVersion = (CLSTool.GetBrowserVersion(requestUserAgent)).ToString().Trim();
        string requestURL = Request.Url.ToString();
        string ipaddress2 = "";
        string ipaddress = (CLSTool.GetTrueIPAddress(HttpContext.Current.Request.ServerVariables["HTTP_HOST"], ref ipaddress2)).ToString().Trim();
        if (string.IsNullOrEmpty(ipaddress2))
            ipaddress2 = "";
        else
            ipaddress2 = ipaddress2.ToString().Trim();


        Session["TokenTimes"] = Convert.ToInt32(Session["TokenTimes"]) + 1;

        if (txtPassword.Text.Trim() != "")
            EnPwd = QNEncrypt.Encrypt(txtPassword.Text);
        else
        {
            lblError.Visible = true;
            lblError.Text = "Security code cannot be blank!";
            return;
        }


        if (QNUtilityWS2.ws2FAValidateTokenCodeForStaff(Session["UserSession"].ToString(), txtPassword.Text, "PBO", (wsLogin.TwoFactorCheckType)Session["tmpcheck2fa"]) == true)
        {
            Session["LoginAuditID"] = QNUtilityWS2.wsInsertAuditLogins(Session["UserSession"].ToString(), EnPwd, ipaddress, ipaddress2, 3, requestURL, true, Session["UserSession"].ToString(), browserVersion, true);
            //FormsAuthentication.SetAuthCookie(Session["UserSession"].ToString(), false);
            InitialFormAuthentication((QI.BLL.WMS.User)Session["user"]);
            Response.Redirect("Transmit.aspx");
        }
        else
        {
            Session["LoginAuditID"] = QNUtilityWS2.wsInsertAuditLogins(Session["UserSession"].ToString(), EnPwd, ipaddress, ipaddress2, 0, requestURL, true, Session["UserSession"].ToString(), browserVersion, false);
            lblError.Visible = true;
            lblError.Text = "Invalid Token key,please try again";
            return;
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

    private string TranslateText(string text)
    {
        text = CLSTool.TranslateText(pageCountryCode, text);
        return text;
    }
}
