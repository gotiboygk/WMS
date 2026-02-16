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
using System.Text;
using QI;
using QI.BLL.WMS;
using QI.UI.Admin;
using Microsoft.Web.Services3.Security.Tokens;


public partial class frmChangePass : AdminBasePage
{
    protected void btnLogin_Click(object sender, EventArgs e)
    {

        if (txtConfirmPassword.Text != "" && txtNewPassword.Text != "")
        {
            QI.BLL.WMS.User user = null;

            if (Session["user"] != null)
                user = (QI.BLL.WMS.User)Session["user"];

            if (user != null)
            {
                user.Password = DataEncryption.EncryptString(txtNewPassword.Text.Trim());

                QI.BLL.WMS.User.UpdateUser(user);

                #region Webservice client Credentials 

                WMSService proxy = new WMSService();
                // Set the ClientPolicy onto the proxy
                proxy.SetPolicy("ClientPolicy");
                proxy.SetClientCredential(new UsernameToken(user.UserID.ToString(), user.Password, PasswordOption.SendPlainText));
                //Store the WMS Proxy in Cache
                System.Web.HttpContext.Current.Cache["WMSProxy" + user.UserID] = proxy;

                // Webservice credentials
                QI.BLL.Inventory.WMSQNDBService WMSQNDBProxy = new QI.BLL.Inventory.WMSQNDBService();
                WMSQNDBProxy.SetClientCredential(new UsernameToken(user.UserID.ToString(), user.Password, PasswordOption.SendPlainText));

                // Set the ClientPolicy onto the proxy
                WMSQNDBProxy.SetPolicy("ClientPolicy");

                //Store the WMS QNDB Proxy in Cache
                System.Web.HttpContext.Current.Cache["WMSQNDBProxy" + user.UserID] = WMSQNDBProxy;

                #endregion

                Response.Redirect("?modatisari=1", true);
            }
            else
                Response.Redirect("Login.aspx", true);
        }
        else
        {
            PopupMsg("Please enter new password and confirm password.");
        }

    }  

    protected void Page_Load(object sender, EventArgs e)
    {
        //Response.Buffer = true;
        //Response.ExpiresAbsolute = DateTime.Now.AddDays(-1D);
        //Response.Expires = -1500;
        //Response.CacheControl = "no-cache";
        string strHTTPHost = HttpContext.Current.Request.ServerVariables["HTTP_HOST"];
        //if (strHTTPHost.IndexOf("globallifestyle.lk") >= 0)
        //{//true for L4 domain
        //    this.ImageLogo.ImageUrl = "images/Login/design_logo.gif";
        //    this.ImageLogo1.ImageUrl = "images/Login/design_logo1.gif";
        //}
        //else
        //{
        //    this.ImageLogo.ImageUrl = "images/Login/design_01.gif";
        //    this.ImageLogo1.ImageUrl = "images/Login/design_17.gif";
        //}
        this.ImageLogo.ImageUrl = "images/Login/design_01.gif";
        this.ImageLogo1.ImageUrl = "images/Login/design_17.gif";
    }
        
}
