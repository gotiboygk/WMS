//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     2011/9/30     James               Change the data loading methods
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
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_PackingLabel : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    var orderheaderIDlist = new List<long>();
                    if (Session["PrintPackingLabel"] != null)
                    {
                        orderheaderIDlist = (List<long>)Session["PrintPackingLabel"];
                    }
                    else
                    {
                        if (Request.QueryString["vikatakavi"] != null)
                        {
                            if (Globals.IsNumeric(Request.QueryString["vikatakavi"]))
                            {
                                orderheaderIDlist.Add(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                            }
                        }
                    }
                    if (orderheaderIDlist.Count > 0)
                    {
                        var orderPacking = WMSServiceProxy.GetPackingLabelList(orderheaderIDlist.ToArray());
                        gvwOrderHeader.DataSource = orderPacking;
                        gvwOrderHeader.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Globals.LoggedinUserID(), ex.StackTrace);
            }
        }


        #region Grid events 

        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
            e.Row.Style.Add("page-break-after", "always");
        }

        #endregion

        public string GetSummary(object orderslines)
        {
            StringBuilder str = new StringBuilder();

            if (orderslines != null)
            {
                OrderLine.ListOrderLine orders = (OrderLine.ListOrderLine)orderslines;
                foreach (OrderLine order in orders)
                {                    
                  str.Append("&nbsp;&nbsp;" + order.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + order.ProductSupplimentBySubProductSupplimentID.ProductID + ")<br>");
                }
            }
            return str.ToString();
        }


        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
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