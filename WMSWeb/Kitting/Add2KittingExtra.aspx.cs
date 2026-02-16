//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday November 24, 2008  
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
using TreeGenerator;
using System.Drawing;
using System.Web.Caching;
using System.Xml;
using System.Linq;
using Microsoft.Web.Services3.Security.Tokens;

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
                ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
                ddlProductName.DataSource = products;
                ddlProductName.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
                ddlProductName1.DataSource = products;
                ddlProductName1.DataBind();
                ddlProductCode1.DataSource = products;
                ddlProductCode1.DataBind();


                Session["AddKittingExtra"] = null;


                if (Request.QueryString["edit"] != null)
                {
                    if (Request.QueryString["edit"].ToString() != "")
                    {
                        BOM.ListBOM polist = null;
                        if (Session["KittingListExtra"] == null)
                            Session["KittingListExtra"] = new BOM.ListBOM();
                        else
                            polist = (BOM.ListBOM)Session["KittingListExtra"];
                        if (polist.Count > 0)
                        {
                            BOM bom = polist[Convert.ToInt32(Request.QueryString["edit"])];

                            ddlProductCode.DataBind();
                            ddlProductName.DataBind();
                            ddlProductName.SelectedValue = bom.ProductID.ToString();
                            ddlProductCode.SelectedValue = bom.ProductID.ToString();
                            ddlProductName.Enabled = false;
                            ddlProductCode.Enabled = false;
                            txtComboQty.Text = bom.Qty.ToString();
                            gvwInventoryCombo.DataSource = bom.ChildBOM;
                            gvwInventoryCombo.DataBind();
                            Session["AddKittingExtra"] = bom.ChildBOM;
                            tblBOM.Visible = true;
                        }
                    }
                }
            }           
        }

        BOM.ListBOM boms = new BOM.ListBOM();
        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["AddKittingExtra"] = null;
            getBOMstructure();
        }

        private void getBOMstructure()
        {
            lblMsg.Text = "";
            if (ddlProductName.SelectedValue != "")
            {
                BOM.ListBOM temp = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
                if (temp.Count > 0)
                {
                    tblBOM.Visible = true;
                    foreach (BOM bom in temp)
                    {
                        if (bom.Level == 1)
                            boms.Add(bom);
                    }
                    Session["AddKittingExtra"] = boms;
                    gvwInventoryCombo.DataSource = boms;
                    gvwInventoryCombo.DataBind();
                }
                else
                {
                    Session["AddKittingExtra"] = null;
                    gvwInventoryCombo.DataBind();
                    tblBOM.Visible = false;
                    lblMsg.Text = "Kitting proccess can not be allowed for this product. Product should have Components to kit the product.";
                }
            }
            else
            {
                tblBOM.Visible = false;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ddlProductName.SelectedValue != "")
            {
                if (txtComponentQty.Text != "")
                {
                    if (Session["AddKittingExtra"] != null)
                        boms = (BOM.ListBOM)Session["AddKittingExtra"];

                    bool isAlreadyExist = false;
                    foreach (BOM bom in boms)
                    {
                        if (bom.ProductID.ToString() == ddlProductName1.SelectedValue)
                        {
                            isAlreadyExist = true;
                        }
                    }
                    if (!isAlreadyExist)
                    {
                        BOM temp = new BOM(Convert.ToInt64(ddlProductName1.SelectedValue), Convert.ToInt64(ddlProductName.SelectedValue), Convert.ToInt32(txtComponentQty.Text), Convert.ToInt32(txtComponentQty.Text), 1, "", null);
                        temp.DefaultLookUpText = ddlProductName1.SelectedItem.Text.ToString();
                        temp.ProductSupplimentByAssemblyID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.AssemblyID));
                        temp.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductID));

                        boms.Add(temp);

                        gvwInventoryCombo.DataSource = boms;
                        gvwInventoryCombo.DataBind();
                    }
                }
                else
                    this.PopupMsg("Please enter Component Quantity for each finished good.");
            }
            else
                this.PopupMsg("Please Select finished good.");

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Session["AddKittingExtra"] != null)
            {
                boms = (BOM.ListBOM)Session["AddKittingExtra"];
                if (Convert.ToInt32(hdnQtyMax.Text) < Convert.ToInt32(txtComboQty.Text))
                {
                    if (Convert.ToInt32(hdnQtyMax.Text) == 0)
                        PopupMsg("Insufficient inventory, You can not kit this product.");
                    else
                        PopupMsg("Insufficient inventory. Maximum " + hdnQtyMax.Text + " items to be kitted.");
                }
                else
                {
                    BOM poitem = new BOM(Convert.ToInt64(ddlProductName.SelectedValue), null, Convert.ToInt32(txtComboQty.Text), 1, 0, "", null);
                    if (boms.Count > 0)
                        poitem.ChildBOM = boms;

                    BOM.ListBOM polist = null;
                    if (Session["KittingListExtra"] == null)
                        Session["KittingListExtra"] = new BOM.ListBOM();
                    else
                        polist = (BOM.ListBOM)Session["KittingListExtra"];

                    if (Request.QueryString["edit"] != null)
                    {
                        if (Request.QueryString["edit"].ToString() != "")
                        {
                            polist.RemoveAt(Convert.ToInt32(Request.QueryString["edit"].ToString()));
                        }
                    }

                    poitem.DefaultLookUpText = ddlProductName.SelectedItem.Text + " (" + ddlProductCode.SelectedItem.Text + ")";
                    poitem.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlProductName.SelectedValue));

                    polist.Add(poitem);
                    Session["KittingListExtra"] = polist;
                    Session["AddKittingExtra"] = null;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Refresh');parent.CloseParentModelPopup();", true);
                }
            }
        }

        protected void gvwInventoryCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["AddKittingExtra"] != null)
                boms = (BOM.ListBOM)Session["AddKittingExtra"];

            boms.RemoveAt(gvwInventoryCombo.SelectedIndex);

            gvwInventoryCombo.DataSource = boms;
            gvwInventoryCombo.DataBind();
            gvwInventoryCombo.SelectedIndex = -1;
        }



        int MinQty = Int32.MaxValue;
        int kitted = 0;
        protected void gvwInventoryCombo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Int64 productid = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "ProductID"));
                //int CurrentQty = Inventory.GetCurrentAvailableProductStock(productid, this.CurrentWarehouseID, false, true);
                int CurrentQty = WMSServiceProxy.GetCurrentDeductableProductStock(productid, this.CurrentWarehouseID);

                if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty")) > CurrentQty)
                    e.Row.ForeColor = System.Drawing.Color.Red;

                kitted = CurrentQty / Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty"));
                if (kitted < MinQty)
                    MinQty = kitted;

                e.Row.Cells[7].Text = CurrentQty.ToString();
                e.Row.Cells[8].Text = kitted.ToString();
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                txtComboQty.Text = MinQty.ToString();
                hdnQtyMax.Text = MinQty.ToString();
                if (MinQty == 0)
                    lblMsg.Text = "Insufficient component quantity. You can not kit the finished good with the following combinations.";
                else
                    lblMsg.Text = "Maximum " + MinQty.ToString() + " items to be kitted.";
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

                proxy.Timeout = -1;

                return proxy;
            }
        }        
    }
}