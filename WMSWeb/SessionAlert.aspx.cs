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
using QI.WS;

public partial class Default2 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Session["user"] == null)
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.__doPostBack('lnkLogout','');", true);

            if (!User.Identity.IsAuthenticated)
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.__doPostBack('lnkLogout','');", true);

        }
    }

    protected void btnContinue_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.ContinueSession();", true);

    }
    public string BaseUrl()
    {

        string url = this.Request.ApplicationPath;
        if (url.EndsWith("/"))
            return url;
        else
            return url + "/";

        return url;
    }
}
