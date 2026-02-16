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
    public partial class Admin_Supplier_New : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void objSupplier_Inserted(object sender, System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs e)
        {
            if (this.IsValid)
            {
              Response.Redirect("~/Admin/Supplier/", true);
            }
        }

        protected void dtvSupplier_ItemInserting(object sender, DetailsViewInsertEventArgs e)
        {
            lblMsg.Text = "";
            TextBox txt = (TextBox)dtvSupplier.FindControl("txtSupplierID");
            if (txt.Text == "")
                e.Cancel = true;
            else
            {
                if (!QI.BLL.Inventory.Supplier.IsSupplierIDAvailable(txt.Text))
                {
                    e.Cancel = true;
                    lblMsg.Text = "Supplier ID exists already.";
                }
            }
            
        }
      
        protected void dtvSupplier_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {                
                 Response.Redirect("~/Admin/Supplier/", true);
            }
        }
    }
}