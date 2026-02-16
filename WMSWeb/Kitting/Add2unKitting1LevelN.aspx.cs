//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday November 24, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     2011-08-02    James               unKitting query enhancement     
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Linq;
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
using TreeGenerator;
using System.Drawing;
using System.Web.Caching;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Admin_Kitting_Add2Kitting_1level : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (!Page.IsPostBack)
            {
                //Product Binding
                // var products = ProductSuppliment.GetProductSupplimentFilteredList();



                Session["AddKitting1Level"] = null;

                if (Request.QueryString["edit"] != null)
                {
                    if (Request.QueryString["edit"].ToString() != "")
                    {
                        List<KittingModel> polist = null;
                        if (Session["KittingList1Level"] == null)
                            Session["KittingList1Level"] = new List<KittingModel>();
                        else
                            polist = (List<KittingModel>)Session["KittingList1Level"];
                        if (polist.Count > 0)
                        {
                            var bom = polist[Convert.ToInt32(Request.QueryString["edit"])];

                            QI.BLL.Inventory.ProductInfo[] prodlist = null;
                            if (Session["Products"] == null)
                            {
                                prodlist = WMSQNDBServiceProxy.wsGetProductSupplimentList(Globals.LoggedinUserID().Value).OrderBy(x => x.ProdCode).ToArray();
                                Session["Products"] = prodlist;
                            }
                            else
                                prodlist = Session["Products"] as QI.BLL.Inventory.ProductInfo[];

                            ddlProductName.DataSource = prodlist;
                            ddlProductCode.DataSource = prodlist;
                            ddlProductCode.DataBind();
                            ddlProductName.DataBind();
                            ddlProductName.SelectedValue = bom.ProductID.ToString();
                            ddlProductCode.SelectedValue = bom.ProductID.ToString();
                            ddlProductName.Enabled = false;
                            ddlProductCode.Enabled = false;

                            AvailableQty = WMSServiceProxy.GetCurrentDeductableProductStock(Convert.ToInt64(ddlProductName.SelectedValue), this.CurrentWarehouseID);

                            gvwInventoryCombo.DataSource = bom.SubProductList;
                            gvwInventoryCombo.DataBind();
                            txtComboQty.Text = bom.Qty.ToString();
                            Session["AddKitting1Level"] = bom.SubProductList.ToList();
                            tblBOM.Visible = true;
                        }
                    }
                }
                else
                {

                    var products = WMSQNDBServiceProxy.wsGetProductSupplimentList(Globals.LoggedinUserID().Value).OrderBy(x => x.ProdCode).ToArray();
                    ddlProductName.DataSource = products;
                    ddlProductName.DataBind();
                    ddlProductCode.DataSource = products;
                    ddlProductCode.DataBind();

                    Session["Products"] = products;
                }
            }
            btnSave.Visible = (gvwInventoryCombo.Rows.Count > 0);
            base.Page_Load(sender, e);
        }

        BOM.ListBOM boms = new BOM.ListBOM();
        int AvailableQty = 0;
        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["AddKitting1Level"] = null;
            getBOMstructure();
            btnSave.Visible = (gvwInventoryCombo.Rows.Count > 0);
        }

        private void getBOMstructure()
        {
            lblMsg.Text = "";
            if (ddlProductName.SelectedValue != "")
            {
                var temp = WMSServiceProxy.GetBOMList(Convert.ToInt64(ddlProductName.SelectedValue), this.CurrentWarehouseID);
                AvailableQty = WMSServiceProxy.GetCurrentDeductableProductStock(Convert.ToInt64(ddlProductName.SelectedValue), this.CurrentWarehouseID);
                if (temp.Length > 0)
                {
                    tblBOM.Visible = true;

                    var list = temp.Where(x => x.Level == 1).ToList();
                    Session["AddKitting1Level"] = list;
                    gvwInventoryCombo.DataSource = list;
                    gvwInventoryCombo.DataBind();
                }
                else
                {
                    Session["AddKitting1Level"] = null;
                    gvwInventoryCombo.DataBind();
                    tblBOM.Visible = false;
                    lblMsg.Text = "Un-kitting proccess can not be allowed for this product. Product should have Components to un-kit the product.";
                }
            }
            else
            {
                tblBOM.Visible = false;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Session["AddKitting1Level"] != null)
            {
                if (Convert.ToInt32(hdnQtyMax.Value) < Convert.ToInt32(txtComboQty.Text))
                {
                    if (Convert.ToInt32(hdnQtyMax.Value) == 0)
                        PopupMsg("Insufficient inventory, You can not Un-kit this product.");
                    else
                        PopupMsg("Insufficient inventory. Maximum " + hdnQtyMax.Value + " items to be Un-kitted.");
                }
                else
                {
                    var poitem = new KittingModel();
                    var subproductlist = (List<KittingComponentModel>)Session["AddKitting1Level"];
                    if (subproductlist.Count > 0)
                        poitem.SubProductList = subproductlist.ToArray();

                    List<KittingModel> polist = null;
                    if (Session["KittingList1Level"] == null)
                        Session["KittingList1Level"] = new List<KittingModel>();
                    else
                        polist = (List<KittingModel>)Session["KittingList1Level"];

                    if (Request.QueryString["edit"] != null)
                    {
                        if (Request.QueryString["edit"].ToString() != "")
                        {
                            polist.RemoveAt(Convert.ToInt32(Request.QueryString["edit"].ToString()));
                        }
                    }
                    poitem.ProductID = Convert.ToInt64(ddlProductName.SelectedValue);
                    poitem.Qty = Convert.ToInt32(txtComboQty.Text);
                    poitem.DefaultLookUpText = ddlProductName.SelectedItem.Text + " (" + ddlProductCode.SelectedItem.Text + ")";
                    //poitem.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlProductName.SelectedValue));

                    polist.Add(poitem);
                    Session["KittingList1Level"] = polist;
                    Session["AddKitting1Level"] = null;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Refresh');parent.CloseParentModelPopup();", true);
                }
            }
        }

        int kitted = 0;
        protected void gvwInventoryCombo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Int64 productid = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "ProductID"));
                int CurrentQty = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "AvailableQuantity"));

                kitted = AvailableQty * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty"));

                //e.Row.Cells[6].Text = CurrentQty.ToString();
                e.Row.Cells[7].Text = kitted.ToString();
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                txtComboQty.Text = AvailableQty.ToString();
                hdnQtyMax.Value = AvailableQty.ToString();
                if (AvailableQty == 0)
                    lblMsg.Text = "Insufficient component quantity. You can not un-kit the finished good.";
                else
                    lblMsg.Text = "Maximum " + AvailableQty.ToString() + " items to be Un-kitted.";
            }
        }


        protected void gvwInventoryCombo_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwInventoryCombo_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwInventoryCombo_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        #region Utility

        private QI.BLL.Inventory.WMSQNDBService _qndbproxy;
        private QI.BLL.Inventory.WMSQNDBService WMSQNDBServiceProxy
        {
            get
            {
                if (_qndbproxy == null)
                {
                    _qndbproxy = new QI.BLL.Inventory.WMSQNDBService();
                    _qndbproxy.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                    _qndbproxy.SetPolicy("ClientPolicy");
                    _qndbproxy.wsGetProductSupplimentListCompleted += new QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventHandler(_qndbproxy_wsGetProductSupplimentListCompleted);
                }
                return _qndbproxy;
            }
        }

        void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
        {
            var items = e.Result;
            ddlProductName.DataSource = e.Result;
            ddlProductName.DataBind();
            ddlProductCode.DataSource = e.Result.OrderBy(t => t.ProdCode);
            ddlProductCode.DataBind();
        }

        private string wsError(string errorcode)
        {
            switch (errorcode)
            {
                case "100":
                    return "Invalid Password";
                case "101":
                    return "Invalid Warehouse";
                case "102":
                    return "Invalid UserID";
                case "103":
                    return "Invalid ShipStatus";
                case "104":
                    return "Invalid ShipNo";
                case "105":
                    return "No record found";
                case "106":
                    return "Invalid TCType";
                case "107":
                    return "Not Enough Stock";
                case "110":
                    return "Webservice Error";
                default:
                    return "Successful";
            }
        }

        #endregion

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