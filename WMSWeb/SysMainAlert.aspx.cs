using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

public partial class frmSysMainAlert : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //this.lblStartDate.Text=  ConfigurationSettings.AppSettings["AppMainStart"].ToString();
        //this.lblEndDate.Text = ConfigurationSettings.AppSettings["AppMainEnd"].ToString();

        //string strHTTPHost = HttpContext.Current.Request.ServerVariables["HTTP_HOST"];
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

        // Added by Jay Chung(2011-3-14) for new maintenance method
        if ((bool)Session["Timeflag"] == false)
        {
            lblStartTime.Text = Convert.ToDateTime(Session["SOMSMainStart"].ToString()).ToString("yyyy-MM-dd HH:mm");
            lblEndTime.Text = Convert.ToDateTime(Session["SOMSMainEnd"].ToString()).ToString("yyyy-MM-dd HH:mm");
        }
        else
        {
            lblStartTime.Text = Convert.ToDateTime(Session["SOMSMainStart"]).ToString("yyyy-MM-dd HH:mm");
            lblEndTime.Text = Convert.ToDateTime(Session["SOMSMainEnd"]).ToString("yyyy-MM-dd HH:mm");
        }

        lblweekday.Text = DateTime.Now.DayOfWeek.ToString();

    }

    // Added by Jay Chung(2011-3-14)
    // Convert Day of Week
    //private string convertweekday(int myweekday)
    //{
    //    string convertweekday = "";

    //    switch (myweekday)
    //    {
    //        case 1:
    //            convertweekday = "Monday";
    //            break;
    //        case 2:
    //            convertweekday = "Tuesday";
    //            break;
    //        case 3:
    //            convertweekday = "Wednesday";
    //            break;
    //        case 4:
    //            convertweekday = "Thursday";
    //            break;
    //        case 5:
    //            convertweekday = "Friday";
    //            break;
    //        case 6:
    //            convertweekday = "Saturday";
    //            break;
    //        case 7:
    //            convertweekday = "Sunday";
    //            break;
    //        default:
    //            break;
    //    }

    //    return convertweekday;
    //}
}
