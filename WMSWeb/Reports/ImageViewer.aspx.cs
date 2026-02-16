//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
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
using QI;

namespace QI.UI.Admin
{
    public partial class Report_KPI1 : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                pImage.ImageUrl = @"~\ImageFetch.ashx?vikatakavi=" + Request.QueryString["vikatakavi"].ToString();
                //<asp:Image  Width="100" Height="100" ImageUrl = '<%# @"~\ImageFetch.ashx?vikatakavi=" + Eval("ProductSupplimentID").ToString() %>'  ID="pImage" runat="server" />   
            }
            base.Page_Load(sender, e);
        }

}
}