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
using Microsoft.Web.Services3.Security.Tokens;

public partial class ChangePasswordN : System.Web.UI.Page
{
    EDPWS.EDPWebSerivce EDPWS = new EDPWS.EDPWebSerivce();
    wsLogin.wsUtility wsUtility = new wsLogin.wsUtility();
    QNEncryptWS.Coding EncryptWS = new QNEncryptWS.Coding();
    //SOMSDataEncryption.DataEncryption SOMSEncrypDecrypt = new SOMSDataEncryption.DataEncryption();

    protected void Page_Load(object sender, EventArgs e)
    {
        QI.BLL.WMS.User user = (QI.BLL.WMS.User)Session["user"];
        DataSet PasswordInfo = new DataSet();

        if (Session["user"] == null || Session["LoginAuditID"] == null)
        {
            Response.Redirect("Login.aspx");
        }

        PasswordInfo = wsUtility.WSGetAllPInfo(user.UserName, 0, 1, "");

        // Show user account details
        if (PasswordInfo != null)
        {
            if (PasswordInfo.Tables.Count > 0)
            {
                if (PasswordInfo.Tables[0].Rows.Count > 0)
                {
                    lblName.Text = PasswordInfo.Tables[0].Rows[0]["username"].ToString();
                    lblDept.Text = PasswordInfo.Tables[0].Rows[0]["department"].ToString();
                    lblCountry.Text = PasswordInfo.Tables[0].Rows[0]["countryName"].ToString();

                    Session["pwduserid"] = PasswordInfo.Tables[0].Rows[0]["userid"].ToString();

                    gvAccDetail.DataSource = PasswordInfo;
                    gvAccDetail.DataBind();
                }
            }
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        DataSet PasswordInfoDS1 = new DataSet();
        DataSet PasswordInfoDS2 = new DataSet();
        QI.BLL.WMS.User user = (QI.BLL.WMS.User)Session["user"];
        bool CheckStatus = false;
        int cnt = 0;
        string encodePassword = string.Empty;
        string ipAddress2 = string.Empty;
        string ipAddress = GetTrueIPAddress(HttpContext.Current.Request.ServerVariables["HTTP_HOST"], ref ipAddress2).ToString();

        if (Page.IsValid)
        {
            PasswordInfoDS1 = wsUtility.WSGetAllPInfo(user.UserName, 0, 3, "");

            #region Compare with centre password
            PasswordInfoDS2 = wsUtility.WSGetAllPInfo(Session["pwduserid"].ToString(), 0, 4, "");
            if (PasswordInfoDS2 != null)
            {
                if (PasswordInfoDS2.Tables.Count > 0)
                {
                    if (PasswordInfoDS2.Tables[0].Rows.Count > 0)
                    {
                        CheckStatus = Convert.ToBoolean(EDPWS.WScomparepassword(EncryptWS.Encrypt(txtConfirmPassword.Text.Trim()), PasswordInfoDS2.Tables[0].Rows[0]["password"].ToString().Trim()));
                        if (CheckStatus)
                        {
                            cnt = cnt + 1;
                        }
                    }
                }
            }
            #endregion

            encodePassword = EDPWS.WSencodepass(txtConfirmPassword.Text.Trim());

            #region Compare with original password
            if (PasswordInfoDS1 != null)
            {
                if (PasswordInfoDS1.Tables.Count > 0)
                {
                    if (PasswordInfoDS1.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in PasswordInfoDS1.Tables[0].Rows)
                        {
                            #region Compare with EDP password
                            if (dr["Appcode"].ToString() == "0")
                            {
                                PasswordInfoDS2 = wsUtility.WSGetAllPInfo(dr["APPSID"].ToString(), 0, 5, "");
                                if (PasswordInfoDS2 != null)
                                {
                                    if (PasswordInfoDS2.Tables.Count > 0)
                                    {
                                        if (PasswordInfoDS2.Tables[0].Rows.Count > 0)
                                        {
                                            CheckStatus = Convert.ToBoolean(EDPWS.WScomparepassword(encodePassword, PasswordInfoDS2.Tables[0].Rows[0]["password"].ToString().Trim()));
                                            if (CheckStatus)
                                            {
                                                cnt = cnt + 1;
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Compare with PBO password
                            if (dr["Appcode"].ToString() == "1")
                            {
                                PasswordInfoDS2 = wsUtility.WSGetAllPInfo(dr["APPSID"].ToString(), 0, 6, "");
                                if (PasswordInfoDS2 != null)
                                {
                                    if (PasswordInfoDS2.Tables.Count > 0)
                                    {
                                        if (PasswordInfoDS2.Tables[0].Rows.Count > 0)
                                        {
                                            CheckStatus = Convert.ToBoolean(EDPWS.WScomparepassword(EncryptWS.Encrypt(txtConfirmPassword.Text.Trim()), PasswordInfoDS2.Tables[0].Rows[0]["password"].ToString().Trim()));
                                            if (CheckStatus)
                                            {
                                                cnt = cnt + 1;
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Compare with CRF password
                            if (dr["Appcode"].ToString() == "8")
                            {
                                PasswordInfoDS2 = wsUtility.WSGetAllPInfo(dr["APPSID"].ToString(), 0, 7, "");
                                if (PasswordInfoDS2 != null)
                                {
                                    if (PasswordInfoDS2.Tables.Count > 0)
                                    {
                                        if (PasswordInfoDS2.Tables[0].Rows.Count > 0)
                                        {
                                            CheckStatus = Convert.ToBoolean(EDPWS.WScomparepassword(wsUtility.wsGetCRFMD5(txtConfirmPassword.Text.Trim()).ToUpper(), PasswordInfoDS2.Tables[0].Rows[0]["password"].ToString().Trim()));
                                            if (CheckStatus)
                                            {
                                                cnt = cnt + 1;
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion

                            #region Compare with SOMS password
                            if (dr["Appcode"].ToString() == "10")
                            {
                                PasswordInfoDS2 = wsUtility.WSGetAllPInfo(dr["APPSID"].ToString(), 0, 8, "");
                                if (PasswordInfoDS2 != null)
                                {
                                    if (PasswordInfoDS2.Tables.Count > 0)
                                    {
                                        if (PasswordInfoDS2.Tables[0].Rows.Count > 0)
                                        {
                                            CheckStatus = Convert.ToBoolean(EDPWS.WScomparepassword(DataEncryption.EncryptString(txtConfirmPassword.Text.Trim()), PasswordInfoDS2.Tables[0].Rows[0]["password"].ToString().Trim()));
                                            //CheckStatus = Convert.ToBoolean(EDPWS.WScomparepassword(txtConfirmPassword.Text.Trim(), PasswordInfoDS2.Tables[0].Rows[0]["password"].ToString().Trim()));
                                            if (CheckStatus)
                                            {
                                                cnt = cnt + 1;
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                    }
                }
            }
            #endregion

            // Save new password
            if (cnt == 0)
            {
                #region Save Central password
                wsUtility.WSUpdateAllPInfo(Session["pwduserid"].ToString(), 0, 1, EncryptWS.Encrypt(txtConfirmPassword.Text.Trim()), ipAddress, ipAddress2, "Password Expiry - CentralPWD - From SOMS");
                #endregion

                foreach (DataRow dr in PasswordInfoDS1.Tables[0].Rows)
                {
                    #region Save EDPSite password
                    if (dr["Appcode"].ToString() == "0")
                    {
                        wsUtility.WSUpdateAllPInfo(dr["APPSID"].ToString().Trim(), Convert.ToInt32(dr["Appcode"]), 2, encodePassword, ipAddress, ipAddress2, "Password Expiry - EDPSITE - From SOMS");
                    }
                    #endregion

                    #region Save PBO password
                    if (dr["Appcode"].ToString() == "1")
                    {
                        wsUtility.WSUpdateAllPInfo(dr["APPSID"].ToString().Trim(), Convert.ToInt32(dr["Appcode"]), 3, EncryptWS.Encrypt(txtConfirmPassword.Text.Trim()), ipAddress, ipAddress2, "Password Expiry - PBO - From SOMS");
                    }
                    #endregion

                    #region Save CRF password
                    if (dr["Appcode"].ToString() == "8")
                    {
                        wsUtility.WSUpdateAllPInfo(dr["APPSID"].ToString().Trim(), Convert.ToInt32(dr["Appcode"]), 4, wsUtility.wsGetCRFMD5(txtConfirmPassword.Text.Trim()).ToUpper(), ipAddress, ipAddress2, "Password Expiry - CRF - From SOMS");
                    }
                    #endregion

                    #region Save SOMS password
                    if (dr["Appcode"].ToString() == "10")
                    {
                        wsUtility.WSUpdateAllPInfo(dr["APPSID"].ToString().Trim(), Convert.ToInt32(dr["Appcode"]), 5, DataEncryption.EncryptString(txtConfirmPassword.Text.Trim()), ipAddress, ipAddress2, "Password Expiry - SOMS - From SOMS");
                        //wsUtility.WSUpdateAllPInfo(dr["APPSID"].ToString().Trim(), Convert.ToInt32(dr["Appcode"]), 5, txtConfirmPassword.Text.Trim(), ipAddress, ipAddress2, "Password Expiry - SOMS - From SOMS");

                        //save soms password into DB
                        user.Password = DataEncryption.EncryptString(txtNewPassword.Text.Trim());
                        //QI.BLL.WMS.User.UpdateUser(user);
                        WMSServiceProxy.UpdateUser(user);
                    }
                    #endregion
                }

                // Update successful
                Response.Write("<script language='javascript'>alert('New password is updated successfully!');</script>");
                Session.Abandon();
                Server.Transfer("Login.aspx", true);
                //Response.Redirect("Login.aspx");
            }
            else
            {
                // New password same as old password
                Response.Write("<script language='javascript'>alert('New password and old password cannot be the same!');</script>");
            }


        }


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

            if (IPAddress2 == null)
            {
                IPAddress2 = string.Empty;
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
            QNIvan.AddErrorLog("", "System", "SOMS::ChangePasswordN::GetTrueIPAddress", ErrorDesc);
            return "";
        }

    }

    private QI.BLL.WMS.WMSService _wmsService;
    private WMSService WMSServiceProxy
    {
        get
        {
            if (_wmsService == null)
            {
                _wmsService = new QI.BLL.WMS.WMSService();
                _wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                _wmsService.SetPolicy("ClientPolicy");
            }
            return _wmsService;
        }
    }
}
