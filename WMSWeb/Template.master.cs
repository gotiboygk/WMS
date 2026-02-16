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
using QI.WMS;

namespace QI.WMS.UI.Admin
{
    public partial class TemplateMaster : System.Web.UI.MasterPage
    {

        public string BodyOnLoad
        {
            get { return body.Attributes["onload"]; }
            set { body.Attributes["onload"] += value; }
        }

        protected void ScriptMgr1_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
        {
            
            if (e.Exception.Data["ExtraInfo"] != null)
            {
                ScriptMgr1.AsyncPostBackErrorMessage =
                    e.Exception.Message +
                    e.Exception.Data["ExtraInfo"].ToString();
            }
            else if (e.Exception.InnerException != null)
            {
                ScriptMgr1.AsyncPostBackErrorMessage = e.Exception.InnerException.Message;
            }           
            else
            {
                ScriptMgr1.AsyncPostBackErrorMessage = "An unspecified error occurred.";
            }

            #region ErrorInfo log
            try
            {
                if (e.Exception != null)
                {
                    QI.BLL.Inventory.Product.InsertWSTracking("ERROR", e.Exception.Message.Replace("'", "").ToString(), e.Exception.StackTrace.Replace("'", "").ToString(), Convert.ToInt32(Globals.LoggedinUserID()));
                }
                if (e.Exception.InnerException != null)
                {
                    QI.BLL.Inventory.Product.InsertWSTracking("ERROR",e.Exception.InnerException.Message.Replace("'", ""), e.Exception.InnerException.StackTrace.Replace("'", ""), Convert.ToInt32(Globals.LoggedinUserID()));
                }
            }
            catch { }
            #endregion
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Server.ScriptTimeout = 1000;
            if (Session["TokenVerified"] == null || Convert.ToBoolean(Session["TokenVerified"]) == false)
                Response.Redirect("~/login.aspx");
          
           // int k = 0 / 5;
              
        }

        public string BaseUrl()
        {

            string url = this.Request.ApplicationPath;
            if (url.EndsWith("/"))
                return url;
            else
                return url + "/";           
        }

        //private int startTime;
        //protected void Page_Init(object sender, EventArgs e)
        //{
        //    startTime = Environment.TickCount;
        //}

        //protected void Page_PreRender(object sender, EventArgs e)
        //{
        //    int endTime = Environment.TickCount;
        //    double executionTime = (double)(endTime - startTime) ;/// 1000.0;

        //    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exectime", String.Format(@"setTimeout(""parent.SetExecTime('{0}')"",100);", executionTime), true);
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exectime", String.Format(@"setTimeout(""alert('{0}')"",100);", executionTime), true);
        //}

}
}