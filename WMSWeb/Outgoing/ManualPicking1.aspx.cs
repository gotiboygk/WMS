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
using System.Transactions;
using System.IO;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Inventory_ManualPickup1 : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;
        Inventory.ListInventory OldinvList = new Inventory.ListInventory();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!this.Page.IsPostBack)
            {
                ResetEditRow();

                if (Request.QueryString["ProductID"] != null)
                {
                    bool showOldSelectedQty = false;
                    Inventory.ListInventory invList = new Inventory.ListInventory();
                    int isRepOffice = 1;

                    if (Session["isRepOffice"] == null)
                        isRepOffice = 1;
                    else
                        if (Convert.ToBoolean(Session["isRepOffice"]) == true)
                            isRepOffice = -1;
                        else
                            isRepOffice = 1;
                    Session["isRepOffice"] = null;

                    if (Request.QueryString["Edit"] == null)
                        invList = Inventory.GetInventoriesProductSupplimentID(isRepOffice * Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                    else if (Request.QueryString["Edit"].ToString() == "0")
                        invList = Inventory.GetInventoriesProductSupplimentID(isRepOffice * Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                    else if (Request.QueryString["Edit"].ToString() == "1")
                    {
                        invList = Inventory.GetInventoriesProductSupplimentID(isRepOffice * Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                        OldinvList = (Inventory.ListInventory)Session["ManualPick1#" + Request.QueryString["ProductID"].ToString()];
                        showOldSelectedQty = true;
                    }


                    gvwInventory.DataSource = invList;
                    gvwInventory.DataBind();

                }
                else
                    Response.Redirect("ViewPickList.aspx?chld_id=" + Request.QueryString["chld_id"].ToString() + "");
            }
            base.Page_Load(sender, e);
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




        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            int reqQty = 0;

            Inventory.ListInventory invList = new Inventory.ListInventory();

            if (Request.QueryString["qty"] != null)
                reqQty = Convert.ToInt32(Request.QueryString["qty"]);

            int curQty = 0;
            bool warning = false;
            string errmsg = "";
            foreach (GridViewRow row in gvwInventory.Rows)
            {
                TextBox txt = (TextBox)row.FindControl("txtQty");
                if (txt.Text != "")
                {
                    curQty += Convert.ToInt32(txt.Text);
                    Inventory inv = Inventory.GetInventoryByID(gvwInventory.DataKeys[row.RowIndex].Value.ToString());
                    inv.UpdatedBy = Convert.ToInt32(txt.Text);

                    if (Convert.ToInt32(txt.Text) > inv.Quantity)
                    {
                        txt.Text = "";
                        txt.Enabled = false;
                        warning = true;
                        errmsg = "Stock in the location #" + inv.LocationByLocationID.DefaultLookUpText + " has been moved, current available stock is #" + inv.Quantity.ToString();
                        row.ForeColor = System.Drawing.Color.Red;
                        row.ToolTip = errmsg;
                        break;
                    }

                    invList.Add(inv);
                }
            }

            if (!warning)
            {

                if (reqQty > 0 && curQty > 0)
                {
                    if (reqQty == curQty)
                    {
                        Session["ManualPick1#" + Request.QueryString["ProductID"].ToString()] = invList;
                        Response.Redirect("ViewPickList.aspx?chld_id=" + Request.QueryString["chld_id"].ToString() + "&flag=0");
                    }
                    else
                        PopupMsg("Please pick  " + reqQty.ToString() + " units only.");
                }
                else
                    PopupMsg("Please pick  " + reqQty.ToString() + " units only.");


            }
            else
            {
                PopupMsg(errmsg);
            }

        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewPickList.aspx?chld_id=" + Request.QueryString["chld_id"].ToString() + "&flag=0");
        }

        protected void ddlLocationLocationIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLocationLocationIDList.SelectedValue == "0")
                gvwInventory.DataSource = Inventory.GetInventoriesProductSupplimentID(Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
            else
                gvwInventory.DataSource = Inventory.GetInventoriesProductSupplimentID(Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY_Location", 0, Convert.ToInt32(ddlLocationLocationIDList.SelectedValue));

            gvwInventory.DataBind();
        }

        protected void ddlStockTypeStockTypeIdList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStockTypeStockTypeIdList.SelectedValue == "0")
                gvwInventory.DataSource = Inventory.GetInventoriesProductSupplimentID(Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
            else
                gvwInventory.DataSource = Inventory.GetInventoriesProductSupplimentID(Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY_StockType", 0, Convert.ToInt32(ddlStockTypeStockTypeIdList.SelectedValue));

            gvwInventory.DataBind();
        }
        protected void gvwInventory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                bool isFound = false;
                Inventory inv = e.Row.DataItem as Inventory;

                foreach (Inventory invold in OldinvList)
                {
                    if (inv.LMID == invold.LMID)
                    {
                        ((TextBox)e.Row.FindControl("txtQty")).Text = invold.UpdatedBy.Value.ToString();
                        isFound = true;
                        break;
                    }
                }
                if (!isFound)
                {
                    ((TextBox)e.Row.FindControl("txtQty")).Text = "";
                }

            }
        }
    }
}