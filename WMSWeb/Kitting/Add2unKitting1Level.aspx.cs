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
                //var products = ProductSuppliment.GetProductSupplimentFilteredList();
                //ddlProductName.DataSource = products;
                //ddlProductName.DataBind();
                //ddlProductCode.DataSource = products;
                //ddlProductCode.DataBind();
                try
                {
                    WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value);

                    Session["AddKitting1Level"] = null;

                    if (Request.QueryString["edit"] != null)
                    {
                        if (Request.QueryString["edit"].ToString() != "")
                        {
                            BOM.ListBOM polist = null;
                            if (Session["KittingList1Level"] == null)
                                Session["KittingList1Level"] = new BOM.ListBOM();
                            else
                                polist = (BOM.ListBOM)Session["KittingList1Level"];
                            if (polist.Count > 0)
                            {
                                BOM bom = polist[Convert.ToInt32(Request.QueryString["edit"])];

                                ddlProductCode.DataBind();
                                ddlProductName.DataBind();
                                ddlProductName.SelectedValue = bom.ProductID.ToString();
                                ddlProductCode.SelectedValue = bom.ProductID.ToString();
                                ddlProductName.Enabled = false;
                                ddlProductCode.Enabled = false;

                                AvailableQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(ddlProductName.SelectedValue), this.CurrentWarehouseID, false);

                                gvwInventoryCombo.DataSource = bom.ChildBOM;
                                gvwInventoryCombo.DataBind();
                                txtComboQty.Text = bom.Qty.ToString();
                                Session["AddKitting1Level"] = bom.ChildBOM;
                                tblBOM.Visible = true;
                            }
                        }
                    }
                }
                catch (Exception ex) 
                {
                    PopupMsg(string.Format("Page_Loaded Error:{0}", ex.Message));
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, string.Empty, string.Format("Kitting/Add2Kitting1Level Page_Loaded Error:{0}", ex.Message), Convert.ToInt32(User.Identity.Name), ex.StackTrace);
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
                BOM.ListBOM temp = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
                if (temp.Count > 0)
                {
                    AvailableQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(ddlProductName.SelectedValue), this.CurrentWarehouseID, false);
                    tblBOM.Visible = true;
                    foreach (BOM bom in temp)
                    {
                        if (bom.Level == 1)
                            boms.Add(bom);
                    }
                    Session["AddKitting1Level"] = boms;
                    gvwInventoryCombo.DataSource = boms;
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
                boms = (BOM.ListBOM)Session["AddKitting1Level"];
                if (Convert.ToInt32(hdnQtyMax.Value) < Convert.ToInt32(txtComboQty.Text))
                {
                    if (Convert.ToInt32(hdnQtyMax.Value) == 0)
                        PopupMsg("Insufficient inventory, You can not Un-kit this product.");
                    else
                        PopupMsg("Insufficient inventory. Maximum " + hdnQtyMax.Value + " items to be Un-kitted.");
                }
                else
                {
                    BOM poitem = new BOM(Convert.ToInt64(ddlProductName.SelectedValue), null, Convert.ToInt32(txtComboQty.Text), 1, 0, "", null);
                    if (boms.Count > 0)
                        poitem.ChildBOM = boms;

                    BOM.ListBOM polist = null;
                    if (Session["KittingList1Level"] == null)
                        Session["KittingList1Level"] = new BOM.ListBOM();
                    else
                        polist = (BOM.ListBOM)Session["KittingList1Level"];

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
                    Session["KittingList1Level"] = polist;
                    Session["AddKitting1Level"] = null;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Refresh');parent.CloseParentModelPopup();", true);
                }
            }
        }

        int kitted = 0;
        protected void gvwInventoryCombo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Int64 productid = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "ProductID"));
                    int CurrentQty = Inventory.GetCurrentAvailableProductStock(productid, this.CurrentWarehouseID, false, true);

                    kitted = AvailableQty * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty"));

                    e.Row.Cells[6].Text = CurrentQty.ToString();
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
            catch (Exception ex) 
            {
                PopupMsg(string.Format("gvwInventoryCombo_RowDataBound Error:{0}", ex.Message));
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, string.Empty, string.Format("Kitting/Add2Kitting1Level gvwInventoryCombo_RowDataBound Error:{0}", ex.Message), Convert.ToInt32(User.Identity.Name), ex.StackTrace);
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
    }
}