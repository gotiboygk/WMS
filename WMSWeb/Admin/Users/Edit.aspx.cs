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
    public partial class Admin_User_Test : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void objUser_Updated(object sender, System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs e)
        {
            if (this.IsValid)
            {
                Response.Redirect("~/Admin/Users/Default.aspx?flag=2", true);
            }
        }
      
        protected void dtvUser_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                Response.Redirect("~/Admin/Users/Default.aspx", true);
            }
        }

        protected void dtvUser_ItemUpdating(object sender, DetailsViewUpdateEventArgs e)
        {
            TextBox txtPassword = (TextBox)dtvUser.FindControl("txtPassword");
            if (!String.IsNullOrEmpty(txtPassword.Text))
            {
                e.NewValues["Password"] = DataEncryption.EncryptString(txtPassword.Text);
            }
        }

        protected string getcurrentpassword(object password)
        {
            return DataEncryption.DecryptString(password.ToString());
        }
}
}