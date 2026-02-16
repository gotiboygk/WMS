//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday November 24, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     2011-08-02    James               Kitting query enhancement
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
                                prodlist = WMSQNDBServiceProxy.wsGetProductSupplimentList(Globals.LoggedinUserID().Value);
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
                    WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value);
                    Session["AddKitting1Level"] = null;
                }
            }

            btnSave.Visible = (gvwInventoryCombo.Rows.Count > 0);
            base.Page_Load(sender, e);
        }

        BOM.ListBOM boms = new BOM.ListBOM();
        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            MinQty = Int32.MaxValue;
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
                var list = new List<KittingComponentModel>();
                list.AddRange(temp);

                if (list.Count > 0)
                {
                    tblBOM.Visible = true;

                    var KittingLevel1 = list.Where(x => x.Level == 1).ToList();
                    Session["AddKitting1Level"] = KittingLevel1;
                    gvwInventoryCombo.DataSource = KittingLevel1;
                    gvwInventoryCombo.DataBind();
                }
                else
                {
                    Session["AddKitting1Level"] = null;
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool result = true;
            if (Session["AddKitting1Level"] != null)
            {
                if (Convert.ToInt32(hdnQtyMax.Value) < Convert.ToInt32(txtComboQty.Text))
                {
                    result = false;
                    if (Convert.ToInt32(hdnQtyMax.Value) == 0)
                        PopupMsg("Insufficient inventory, You can not kit this product.");
                    else
                        PopupMsg("Insufficient inventory. Maximum " + hdnQtyMax.Value + " items to be kitted.");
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
                    poitem.DefaultLookUpText = ddlProductName.SelectedItem.Text + " (" + ddlProductCode.SelectedItem.Text + ")";
                    poitem.Qty = Convert.ToInt32(txtComboQty.Text);
                    //poitem.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlProductName.SelectedValue));

                    polist.Add(poitem);
                    Session["KittingList1Level"] = polist;
                    Session["AddKitting1Level"] = null;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Refresh');parent.CloseParentModelPopup();", true);
                }
            }
        }

        int MinQty = Int32.MaxValue;
        double kitted = 0;
        protected void gvwInventoryCombo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Int64 productid = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "ProductID"));
                int CurrentQty = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "AvailableQuantity"));//Inventory.GetCurrentAvailableProductStock(productid, this.CurrentWarehouseID, false, true);

                if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty")) > CurrentQty)
                    e.Row.ForeColor = System.Drawing.Color.Red;
                double tempkitted = CurrentQty * 1000 / Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty"));
                tempkitted = tempkitted * 0.001;
                kitted = Math.Truncate(tempkitted);
                if (kitted < MinQty)
                    MinQty = Convert.ToInt32(kitted);

                //e.Row.Cells[7].Text = CurrentQty.ToString();
                e.Row.Cells[8].Text = kitted.ToString();
                ((DropDownList)e.Row.FindControl("ddlAltProduct")).Items[0].Text = "Not Available";
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                txtComboQty.Text = MinQty.ToString();
                hdnQtyMax.Value = MinQty.ToString();
                if (MinQty == 0)
                    lblMsg.Text = "Insufficient component quantity. You can not kit the finished good with the following combinations.";
                else
                    lblMsg.Text = "Maximum " + MinQty.ToString() + " items to be kitted.";
            }
        }

        protected void ddlAltProduct_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = ((DropDownList)sender);
            GridViewRow gvr = ddl.NamingContainer as GridViewRow;
            if (ddl.SelectedValue != null && ddl.SelectedValue != "")
            {
                Int64 AltProductID = Convert.ToInt64(ddl.SelectedValue);
                Int64 ProductID = Convert.ToInt64(((HiddenField)gvr.FindControl("hdnAssemblyID")).Value.ToString());
                //ALTBOM altbom1 = ALTBOM.GetALTBOMByID(AltProductID, ProductID);

                //((Label)gvr.FindControl("lblQtyPer")).Text = altbom1.Qty.ToString();
                ((Label)gvr.FindControl("lblQtyPer")).Text = string.Empty;
                int currentQty = Inventory.GetCurrentAvailableProductStock(AltProductID, this.CurrentWarehouseID, false, true);
                ((Label)gvr.FindControl("lblCurrentQty")).Text = currentQty.ToString();
                int rootQty = Convert.ToInt32(((Label)gvr.FindControl("lblRootQty")).Text);
                double tempkitted = currentQty * 1000 / (rootQty * 1);
                tempkitted = tempkitted * 0.001;
                double kitted = Math.Truncate(tempkitted);
                ((Label)gvr.FindControl("lblPossibleQty")).Text = kitted.ToString();
            }
            else
            {
                ((Label)gvr.FindControl("lblQtyPer")).Text = "";
                ((Label)gvr.FindControl("lblCurrentQty")).Text = "";
                ((Label)gvr.FindControl("lblPossibleQty")).Text = "";
            }
            MaxKittedQty();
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

        protected BOM.ListBOM getAltBom(BOM.ListBOM oAltBom)
        {
            foreach (BOM oBom in oAltBom)
            {
                foreach (GridViewRow orow in this.gvwInventoryCombo.Rows)
                {
                    if (oBom.ProductID == long.Parse(((HiddenField)orow.FindControl("hdnAssemblyID")).Value.ToString()))
                    {
                        if (((DropDownList)orow.FindControl("ddlAltProduct")).SelectedValue != "")
                        {
                            long newID = long.Parse(((DropDownList)orow.FindControl("ddlAltProduct")).SelectedValue.ToString());
                            //ALTBOM getQtyBom = ALTBOM.GetALTBOMByID(newID, oBom.ProductID);
                            oBom.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(newID);
                            oBom.DefaultLookUpText = oBom.ProductSupplimentByProductID.DefaultLookUpText;
                            oBom.ProductID = newID;
                            //oBom.RootQty = oBom.RootQty * getQtyBom.Qty;
                            oBom.RootQty = oBom.RootQty;
                        }
                    }
                }
            }

            return oAltBom;
        }

        protected void MaxKittedQty()
        {
            MinQty = Int32.MaxValue;
            foreach (GridViewRow oRow in gvwInventoryCombo.Rows)
            {
                if (((DropDownList)oRow.FindControl("ddlAltProduct")).SelectedValue != "")
                {
                    Int32 altkitted = Convert.ToInt32(((Label)oRow.FindControl("lblPossibleQty")).Text);
                    if (altkitted < MinQty)
                    {
                        MinQty = altkitted;
                    }
                }
                else
                {
                    if (Convert.ToInt32(oRow.Cells[8].Text) < MinQty)
                    {
                        MinQty = Convert.ToInt32(oRow.Cells[8].Text);
                    }
                }

            }

            hdnQtyMax.Value = MinQty.ToString();
            if (MinQty == 0)
                lblMsg.Text = "Insufficient component quantity. You can not kit the finished good with the following combinations.";
            else
                lblMsg.Text = "Maximum " + MinQty.ToString() + " items to be kitted.";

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
            Session["Products"] = items;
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