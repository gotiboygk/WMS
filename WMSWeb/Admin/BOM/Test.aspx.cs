//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Wednesday October 29, 2008  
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
    public partial class Admin_BOM_Test : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //QI.BLL.WMS.ProductSuppliment.ListProductSuppliment temp = QI.BLL.WMS.ProductSuppliment.GetProductSuppliments();
                //DataSet temp = null;
                var temp = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                Session["dt"] = null;
                ddlProductCode.DataSource = temp;
                ddlProductCode.DataBind();
                ddlProducts.DataSource = temp;
                ddlProducts.DataBind();
            }
            base.Page_Load(sender, e);
        }

        //Added by raymond chiu on 2010-01-25
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            string selectprodid = "";
            DataSet products = base.GetSelectProduct(((DataSet)Session["dt"]), ddlProductCode, ref selectprodid);
            ddlProducts.DataSource = products;
            ddlProducts.DataBind();
            ddlProducts.SelectedValue = selectprodid;
            ddlProductCode.DataSource = products;
            ddlProductCode.DataBind();
            ddlProductCode.SelectedValue = selectprodid;
            
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("New.aspx?vikatakavi=" + ddlProducts.SelectedValue + "&vikatakavi1=" + ddlProducts.SelectedItem.Text , true);
        }
    }
}