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
        private const int MAXROWS = System.Int32.MaxValue / 2;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                DataTable dt = new DataTable();
                if (Request.QueryString["isRep"] == null)
                    Session["isRepOffice"] = null;

                if (Request.QueryString["flag"] == null)
                {

                    Hashtable ht = null;
                    Hashtable ht1 = null;
                    Hashtable ht2 = null;

                    if (Session["picklist1"] != null)
                        ht = (Hashtable)Session["picklist1"];

                    if (Session["picklist2"] != null)
                        ht1 = (Hashtable)Session["picklist2"];

                    if (Session["picklist3"] != null)
                        ht2 = (Hashtable)Session["picklist3"];

                    dt.Columns.Add("Product");
                    dt.Columns.Add("Quantity");
                    dt.Columns.Add("OrderType");
                    dt.Columns.Add("ProductSupplimetID");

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


                                var qty = Convert.ToInt32(item.Value);

                                if (ht2.ContainsKey(product.ProductSupplimentID))
                                    qty += Convert.ToInt32(ht2[product.ProductSupplimentID]);

                                dr[1] = qty.ToString();
                                dr[2] = "QNDB SO";
                                dr[3] = product.ProductSupplimentID.ToString();
                                dt.Rows.Add(dr);

                                if (Session["ManualPick1#" + item.Key.ToString()] != null)
                                    Session.Remove("ManualPick1#" + item.Key.ToString());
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
                                dr[3] = product.ProductSupplimentID.ToString();
                                dt.Rows.Add(dr);

                                if (Session["ManualPick1#" + item.Key.ToString()] != null)
                                    Session.Remove("ManualPick1#" + item.Key.ToString());
                            }
                        }
                    }
                }
                else
                {
                    dt = (DataTable)Session["ManualPick1"];
                }

                Session["ManualPick1"] = dt;
                gvwOrderHeader.DataSource = dt;
                gvwOrderHeader.DataBind();

                if (dt.Rows.Count > 0)
                {
                    btnGenerate.OnClientClick = "javascript:parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Call_eventPick');parent.CloseParentModelPopup();";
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
            // this.GridView_RowCommand(sender, e);

            string cmdType = e.CommandSource.GetType().ToString();
            if (cmdType == "System.Web.UI.WebControls.Button")
            {
                GridViewRow grdRow = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                if (e.CommandName == "EditPicking")
                {
                    DataTable dt = (DataTable)Session["ManualPick1"];
                    Response.Redirect("ManualPicking1N.aspx?chld_id=" + Request.QueryString["chld_id"].ToString() + "&ProductID=" + gvwOrderHeader.DataKeys[Convert.ToInt32(e.CommandArgument)].Value.ToString() + "&qty=" + dt.Rows[Convert.ToInt32(e.CommandArgument)][1].ToString() + "&Edit=1");
                }

                if (e.CommandName == "CancelPicking")
                {
                    Session["ManualPick1#" + gvwOrderHeader.DataKeys[Convert.ToInt32(e.CommandArgument)].Value.ToString()] = null;

                    ((Control)e.CommandSource).Parent.Visible = false;

                    ((Button)((Control)e.CommandSource).Parent.Parent.FindControl("btnManualPick")).OnClientClick = "";
                }
            }
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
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


        #endregion

        protected void gvwOrderHeader_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)Session["ManualPick1"];
            Response.Redirect("ManualPicking1.aspx?chld_id=" + Request.QueryString["chld_id"].ToString() + "&ProductID=" + gvwOrderHeader.SelectedValue.ToString() + "&qty=" + dt.Rows[gvwOrderHeader.SelectedIndex][1].ToString() + "&Edit=0");

        }

        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string productid = DataBinder.Eval(e.Row.DataItem, "ProductSupplimetID").ToString();

                if (Request.QueryString["flag"] != null)
                {
                    var inventories = Session["ManualPick1#" + productid] as Inventory.ListInventory;
                    var gvwInventory = e.Row.FindControl("gvwInventory") as GridView;

                    if (gvwInventory == null)
                        return;

                    gvwInventory.DataSource = inventories;
                    gvwInventory.DataBind();

                    var panelGrid = e.Row.FindControl("panelGrid") as Panel;
                    if (panelGrid == null) return;
                    var btnManualPick = e.Row.FindControl("btnManualPick") as Button;
                    if (btnManualPick == null) return;
                    btnManualPick.OnClientClick += "return HideShow('" + ((Panel)e.Row.FindControl("panelGrid")).ClientID + "')";
                }

                //let a product used by custom kit is picklist3 ( a Hashtable)
                //if there is any prod in this session
                //no pick is allows
                var picklist3 = Session["picklist3"] as Hashtable;

                //if picklist is null, nth to do as may no integration with custom kit
                if (picklist3 == null)
                    return;

                //if prod code in the list, disable button
                var prodsuppID = Convert.ToInt64(productid);
                if (picklist3.ContainsKey(prodsuppID))
                {
                    var btnRowManualPick = e.Row.FindControl("btnManualPick") as Button;
                    if (btnRowManualPick != null)
                    {
                        btnRowManualPick.Visible = false;
                        btnRowManualPick.Enabled = false;
                    }
                }

                //if (Session["ManualPick1#" + productid] != null)
                //{
                //    ((GridView)e.Row.FindControl("gvwInventory")).DataSource = (Inventory.ListInventory)Session["ManualPick1#" + productid];
                //    ((GridView)e.Row.FindControl("gvwInventory")).DataBind();

                //    ((Panel)e.Row.FindControl("panelGrid")).Visible = ((GridView)e.Row.FindControl("gvwInventory")).Rows.Count > 0;

                //    if (((GridView)e.Row.FindControl("gvwInventory")).Rows.Count > 0)
                //    {
                //        ((Button)e.Row.FindControl("btnManualPick")).OnClientClick = "return HideShow('" + ((Panel)e.Row.FindControl("panelGrid")).ClientID + "')";
                //    }
                //}

            }
        }
    }
}