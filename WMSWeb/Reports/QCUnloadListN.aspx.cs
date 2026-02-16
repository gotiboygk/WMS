//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     07/11/2011    Kerry               Modify gvwOrderLine datasource and move get inventory funtion to webservice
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
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Admin_Unload_list_QC : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Session["QCUnloadList"] != null)
                {
                    List<QCUnloadModel> QCUnLoadList = (List<QCUnloadModel>)Session["QCUnloadList"];
                    gvwOrderLine.DataSource = QCUnLoadList;
                    gvwOrderLine.DataBind();
                }
            }
            base.Page_Load(sender, e);
        }


        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var productUOM = (UnitOfMeasure[])(DataBinder.Eval(e.Row.DataItem, "ProductUOMList"));

                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "SubQuantity")));

                string _qty = "";
                int multiply = 1;
                for (int k = productUOM.Length - 1; k >= 0; k--)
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
               ((Label)e.Row.FindControl("lblSubQuantity")).Text = _qty;

               var orderline = e.Row.DataItem as QCUnloadModel;

               //Inventory.ListInventory invemtories = Inventory.GetInventoriesProductSupplimentID((Int64)orderline.SubProductSupplimentID, this.CurrentWarehouseID, true);

               string location = WMSServiceProxy.QCPutawayInventoryLocation(orderline.SubProductSupplimentID, this.CurrentWarehouseID, true);
               
                ((Label)e.Row.FindControl("lblTargetLocation")).Text = location;               
            }
        }

        protected static WMSService WMSServiceProxy
        {
            get
            {
                WMSService proxy = null;

                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name] != null)
                    {
                        proxy = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                    }
                    else
                        HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
                }
                else
                    HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");

                return proxy;
            }
        }
    }
}