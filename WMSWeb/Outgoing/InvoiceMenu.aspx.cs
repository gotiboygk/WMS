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
    public partial class Admin_Reports : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsInRole(Modules.Generic_Reports, AccessLevel.ReadAccess))
                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "previleges", @"<script language='javascript'>parent.Noprivilege('Generic Reports');</script>");
        }
    }
}