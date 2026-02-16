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
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Reports_PossibleKitting_By_Components : AdminBasePage
    {
        int InvQty = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Product Binding
                ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
                ddlProductName.DataSource = products;
                ddlProductName.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
            }
            base.Page_Load(sender, e);
        }

        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductName.SelectedValue != "")
            {
                BOM.ListBOM boms = BOM.GetBOMsByComponent(Convert.ToInt64(ddlProductName.SelectedValue));
                InvQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(ddlProductName.SelectedValue), this.CurrentWarehouseID, false);                
                gvwBOM.DataSource = boms;
                gvwBOM.DataBind();
            }
        }

        protected void gvwBOM_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwBOM_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwBOM_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwBOM.Rows.Count > 0)
            {
                GridViewExportUtil.Export("Possible Kittings By Components", gvwBOM);
            }
        }


        protected void gvwBOM_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                BOM bom = e.Row.DataItem as BOM;
                int tempQty = InvQty / bom.Qty;
                e.Row.Cells[3].Text = bom.ProductSupplimentByProductID.DefaultLookUpText;
                e.Row.Cells[4].Text = bom.ProductSupplimentByProductID.ProductID;
                e.Row.Cells[5].Text = InvQty.ToString();
                e.Row.Cells[7].Text = tempQty.ToString();
                InvQty = InvQty - (tempQty * bom.Qty);
            }
        }
}
}