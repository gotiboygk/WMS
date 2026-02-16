//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     4-Aug-2011    James               unkitting PrintLMID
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
    public partial class Admin_Print_LMID_unkitting : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                BindGrid();

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        PopupMsg("Kitting proccess completed successfully.");
                    }

                    if (Request.QueryString["flag"].ToString() == "111")
                    {
                        PopupMsg("Un-kitting process successfully completed.");
                    }


                    if (Request.QueryString["vikatakavi"] != null)
                    {
                        lblTransID.Text = Request.QueryString["vikatakavi"].ToString();
                        lblDate.Text = Globals.GetDate().ToShortDateString();
                    }
                }
            }
            base.Page_Load(sender, e);
        }

        private void BindGrid()
        {
            if (Session["KittedList"] != null)
            {
                var printlist = Session["KittedList"] as List<KittingPrint>;

                var invList = WMSServiceProxy.GetPrintLMIDModel(printlist.ToArray());
                gvwInventory.DataSource = invList;
                gvwInventory.DataBind();
            }
        }

        protected void gvwInventory_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwInventory_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwInventory_Rowdatabound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var productUOM = DataBinder.Eval(e.Row.DataItem, "ProductUOMList") as QI.BLL.WMS.UnitOfMeasure[];

                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "Quantity")));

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
                        _qty = String.Format("{0} {1}</br> {2}", Qty / multiply, productUOM[k].DefaultLookUpText, _qty);
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                }

                e.Row.Cells[4].Text = _qty;

                if (!string.IsNullOrEmpty(DataBinder.Eval(e.Row.DataItem, "OrderNo").ToString()))
                    e.Row.Cells[1].Text = DataBinder.Eval(e.Row.DataItem, "OrderNo").ToString();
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