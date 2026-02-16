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
using System.Linq;


namespace QI.UI.Admin
{
    public partial class Admin_Inventory_ManualPickup1 : AdminBasePage
    {               
        private const int MAXROWS = System.Int32.MaxValue / 2;
        List<ManualPickDTO> OldinvList = new List<ManualPickDTO>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                ResetEditRow();

                if (Request.QueryString["ProductID"] != null)
                {
                    bool showOldSelectedQty = false;
                    List<ManualPickDTO> manualList = new List<ManualPickDTO>();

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
                        manualList.AddRange(WMSServiceProxy.GetManualPickDTO(isRepOffice * Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS));
                    else if (Request.QueryString["Edit"].ToString() == "0")                        
                        manualList.AddRange(WMSServiceProxy.GetManualPickDTO(isRepOffice * Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS));
                    else if (Request.QueryString["Edit"].ToString() == "1")
                    {                        
                        manualList.AddRange(WMSServiceProxy.GetManualPickDTO(isRepOffice * Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS));                        
                        OldinvList = (List<ManualPickDTO>)Session["ManualPick1#" + Request.QueryString["ProductID"].ToString()];
                        showOldSelectedQty = true;
                    }

                    Session["ManualPickList#1"] = manualList;

                    gvwInventory.DataSource = manualList;
                    gvwInventory.DataBind();
                                                         
                }
                else
                    Response.Redirect("ViewPickListN.aspx?chld_id=" + Request.QueryString["chld_id"].ToString() + "");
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
            
            List<ManualPickDTO> manualList = new List<ManualPickDTO>();

            List<ManualPickDTO> originalList = new List<ManualPickDTO>();
            originalList = (List<ManualPickDTO>)Session["ManualPickList#1"];

            if (Request.QueryString["qty"] != null)
                reqQty = Convert.ToInt32(Request.QueryString["qty"]);

            int curQty = 0;
            bool warning = false;
            string errmsg = "";

            foreach (GridViewRow row in gvwInventory.Rows)
            {
                TextBox txt = (TextBox)row.FindControl("txtQty");
                if (!string.IsNullOrEmpty(txt.Text))
                {
                    curQty += Convert.ToInt32(txt.Text);
                    ManualPickDTO mpd = (from inv in originalList where inv.LMID == gvwInventory.DataKeys[row.RowIndex].Value.ToString() select inv).First();
                    mpd.PickQuantity = Convert.ToInt32(txt.Text);

                    if (Convert.ToInt32(txt.Text) > mpd.AvailableQuantity)
                    {
                        txt.Text = "";
                        txt.Enabled = false;
                        warning = true;
                        errmsg = "Stock in the location #" + mpd.Location + " has been moved, current available stock is #" + mpd.AvailableQuantity.ToString();
                        row.ForeColor = System.Drawing.Color.Red;
                        row.ToolTip = errmsg;
                        break;
                    }

                    manualList.Add(mpd);
                }
            }

            if (!warning)
            {

                if (reqQty > 0 && curQty > 0)
                {
                    if (reqQty == curQty)
                    {
                        Session["ManualPick1#" + Request.QueryString["ProductID"].ToString()] = manualList;
                        Response.Redirect("ViewPickListN.aspx?chld_id=" + Request.QueryString["chld_id"].ToString() + "&flag=0");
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
            Response.Redirect("ViewPickListN.aspx?chld_id=" + Request.QueryString["chld_id"].ToString() + "&flag=0");
        }

        protected void ddlLocationLocationIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLocationLocationIDList.SelectedValue == "0")                
                gvwInventory.DataSource = WMSServiceProxy.GetManualPickDTO(Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
            else                
                gvwInventory.DataSource = WMSServiceProxy.GetManualPickDTO(Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY_Location", 0, Convert.ToInt32(ddlLocationLocationIDList.SelectedValue));
                gvwInventory.DataBind();
        }

        protected void ddlStockTypeStockTypeIdList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStockTypeStockTypeIdList.SelectedValue == "0")                
                gvwInventory.DataSource = WMSServiceProxy.GetManualPickDTO(Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
            else                
                gvwInventory.DataSource = WMSServiceProxy.GetManualPickDTO(Convert.ToInt64(Request.QueryString["ProductID"]), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY_StockType", 0, Convert.ToInt32(ddlStockTypeStockTypeIdList.SelectedValue));
                gvwInventory.DataBind();
        }
        protected void gvwInventory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                bool isFound = false;                
                ManualPickDTO mpd = e.Row.DataItem as ManualPickDTO;

                foreach (ManualPickDTO invold in OldinvList)
                {
                    if (mpd.LMID == invold.LMID)
                    {
                        ((TextBox)e.Row.FindControl("txtQty")).Text = invold.PickQuantity == null ? string.Empty : invold.PickQuantity.Value.ToString();
                        isFound= true;
                        break;
                    }
                }
                if (!isFound)
                {
                    ((TextBox)e.Row.FindControl("txtQty")).Text = "";
                }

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