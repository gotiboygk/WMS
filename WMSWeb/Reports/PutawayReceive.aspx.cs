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
    public partial class Admin_Putaway_receive_list : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void gvwOrderLine_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderLine_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        int total = 0;
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                
                string LMID = DataBinder.Eval(e.Row.DataItem, "LMID1").ToString();
                if (!String.IsNullOrEmpty(LMID))
                {
                    Inventory inventory = Inventory.GetInventoryByID(LMID);
                    if (inventory != null)
                    {
                        Label lbl = (Label)e.Row.FindControl("lblLocation");
                        lbl.Text = inventory.LocationByLocationID.DefaultLookUpText;

                        if (inventory.LocationByLocationID.StorageTypeByStorageTypeID != null)
                        {
                            ((Label)e.Row.FindControl("lblStorageType")).Text = inventory.LocationByLocationID.StorageTypeByStorageTypeID.DefaultLookUpText;
                        }
                    }
                }
                
                //Modified by Kerry 2011-11-14
                UnitOfMeasure.ListUnitOfMeasure productUOM = (UnitOfMeasure.ListUnitOfMeasure)DataBinder.Eval(e.Row.DataItem, "ProductSupplimentBySubProductSupplimentID.ProductUOMList");

                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "SubQuantity")));
                total += Qty;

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
                        _qty = String.Format("{0} {1}/ {2}", Qty / multiply, productUOM[k].DefaultLookUpText, _qty);
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                }


                e.Row.Cells[5].Text = _qty;
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                lblTotal.Text = "<strong>Total QTY. Pieces :</strong> " + total.ToString();
            }
        }
}
}