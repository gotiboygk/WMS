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
using QI.BLL.Inventory;
using QI.BLL.WMS;
using QI;
using ProductSuppliment = QI.BLL.WMS.ProductSuppliment;

namespace QI.UI.Admin
{
    public partial class Admin_Product_New : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void objProduct_Inserted(object sender, System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs e)
        {
            if (this.IsValid)
            {
                ProductSuppliment.InsertProductSuppliment(ProdCode, "", null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, Globals.GetUniqueKey(12), null, null, null, null, null, null, null, null, Convert.ToBoolean(AccountStatus.Active), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null);
                Response.Redirect("~/Admin/Product/Default.aspx", true);
            }
        }

        protected void dtvProduct_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                Response.Redirect("~/Admin/Product/Default.aspx", true);
            }
        }
        string ProdCode = "";
        protected void dtvProduct_ItemInserting(object sender, DetailsViewInsertEventArgs e)
        {
            lblMsg.Text = "";
            TextBox txt = (TextBox)dtvProduct.FindControl("txtProdCode");
            if (txt.Text == "")
                e.Cancel = true;
            else
            {
                if (!Product.IsProductCodeAvailable(txt.Text))
                {
                    e.Cancel = true;
                    lblMsg.Text = "Product code exists already.";
                }
                ProdCode = txt.Text;
            }
        }
    }
}