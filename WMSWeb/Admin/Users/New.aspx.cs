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
    public partial class Admin_User_New : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void objUser_Inserted(object sender, System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs e)
        {
            if (this.IsValid)
            {
                Response.Redirect("~/Admin/Users/Default.aspx?flag=1", true);
            }
        }
      
        protected void dtvUser_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                Response.Redirect("~/Admin/Users/Default.aspx", true);
            }
        }

        protected void dtvUser_ItemInserting(object sender, DetailsViewInsertEventArgs e)
        {
            e.Cancel = !QI.BLL.WMS.User.GetIsUserNameAvailable(e.Values["UserName"].ToString());
            if (!e.Cancel)
                e.Values["Password"] = DataEncryption.EncryptString(e.Values["Password"].ToString());
            else
            {
                this.PopupMsg("User name is not available, Try another name.");               
            }

        }
}
}