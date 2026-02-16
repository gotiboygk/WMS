//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday December 3, 2008  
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
    public partial class Admin_Outgoing_PickView : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Hashtable ht = null;
                Hashtable ht1 = null;

                if (Session["picklist1"] != null)
                    ht = (Hashtable)Session["picklist1"];

                if (Session["picklist2"] != null)
                    ht1 = (Hashtable)Session["picklist2"];

                DataTable dt = new DataTable();
                dt.Columns.Add("Product");
                dt.Columns.Add("Quantity");
                dt.Columns.Add("OrderType");

                if (ht != null)
                {
                    if (ht.Count > 0)
                    {
                        foreach (DictionaryEntry item in ht)
                        {
                            DataRow dr = dt.NewRow();
                            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID((Convert.ToInt64(item.Key)));
                            if (product != null)
                            {
                                dr[0] = product.ProductName + " (" + product.ProductID + ")";
                            }
                            dr[1] = item.Value.ToString();
                            dr[2] = "QNDB SO";
                            dt.Rows.Add(dr);
                        }
                    }
                }

                if (ht1 != null)
                {
                    if (ht1.Count > 0)
                    {
                        foreach (DictionaryEntry item in ht1)
                        {
                            DataRow dr = dt.NewRow();
                            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID((Convert.ToInt64(item.Key)));
                            if (product != null)
                            {
                                dr[0] = product.ProductName + " (" + product.ProductID + ")";
                            }
                            dr[1] = item.Value.ToString();
                            dr[2] = "WMS SO";
                            dt.Rows.Add(dr);
                        }
                    }
                }

                gvwOrderHeader.DataSource = dt;
                gvwOrderHeader.DataBind();

                if (dt.Rows.Count > 0)
                {
                    btnGenerate.OnClientClick = "javascript:parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + @"','Call_eventPack');parent.CloseParentModelPopup();";
                    btnGenerate.Text = "Confirm Packing";
                }
                else
                {
                    btnGenerate.OnClientClick = "javascript:parent.CloseParentModelPopup();";
                    btnGenerate.Text = "Close";
                }


            }
            base.Page_Load(sender, e);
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
        }      

        #endregion
       
    }
}