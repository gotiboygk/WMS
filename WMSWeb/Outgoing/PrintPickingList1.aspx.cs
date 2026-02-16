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
using System.Collections.Generic;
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
    public partial class Admin_Print_PickList_v2 : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                BindGrid();
            }
            else
            {
               
            }
            base.Page_Load(sender, e);
        }

        private void BindGrid()
        {
            if (Session["CurrentPickList"] != null)
            {
                Inventory.ListInventory invList = (Inventory.ListInventory)Session["CurrentPickList"];
                gvwInventory.DataSource = invList;
                gvwInventory.DataBind();
            }
            else
            {
                gvwInventory.DataBind();
            }
        }

        protected void gvwInventory_rowdatabind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                UnitOfMeasure.ListUnitOfMeasure productUOM = (UnitOfMeasure.ListUnitOfMeasure)(DataBinder.Eval(e.Row.DataItem, "ProductSupplimentByProductSupplimentID.ProductUOMList"));

                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "UpdatedBy")));

                string _qty = "";
                int multiply = 1;
                for (int k = productUOM.Count - 1; k >= 0; k--)
                {
                    if (_qty == "")
                    {
                        _qty = "<strong>" + Qty.ToString() + " " + productUOM[k].DefaultLookUpText + "</strong>";
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                    else
                    {
                        _qty = String.Format("{0} {1}</br> {2}", Qty / multiply, productUOM[k].DefaultLookUpText, _qty);
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                }


                ((Label)e.Row.FindControl("lblQuantity")).Text = _qty;              
            }

        }


        public string GetImagePath(object src)
        {
            string result = "";
            if (src != null)
            {
                if (!string.IsNullOrEmpty(src.ToString()))
                {
                    result = @"~/BarcodeFetch.ashx?vikatakavi=" + src.ToString();
                }
            }
            return result;
        }
           
}
}