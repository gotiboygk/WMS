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

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_POline: AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductName.DataSource = products;
                ddlProductName.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();


                Session["AddPO"] = null;
             
                if(Request.QueryString["edit"] != null)
                {
                    if (Request.QueryString["edit"].ToString() != "")
                    {
                        BOM.ListBOM polist = null;
                        if (Session["POList"] == null)
                            Session["POList"] = new BOM.ListBOM();
                        else
                            polist = (BOM.ListBOM)Session["POList"];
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
                             Session["AddPO"] = bom.ChildBOM;
                             tblBOM.Visible = true;

                             //chkFinished.Visible = bom.ChildBOM.Count != 0;

                             //chkFinished.Checked = bom.ChildBOM.Count == 0;
                        }
                    }
                }
            }
            base.Page_Load(sender, e);
        }
     
        BOM.ListBOM boms = new BOM.ListBOM();
        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["AddPO"] = null;
            getBOMstructure();
        }
        public string GetjScript()
        {
            return String.Format(@"javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;");
        }

        private void getBOMstructure()
        {
            lblMsg.Text = "";
            if(ddlProductName.SelectedValue !="")
            {
               BOM.ListBOM temp = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
               //chkFinished.Visible = temp.Count != 0;
               //chkFinished.Checked = true;

               if (temp.Count > 0)
               {
                   tblBOM.Visible=true;
                   foreach(BOM bom in temp)
                   {
                      if(bom.Level ==1)
                          boms.Add(bom);
                   }
                   Session["AddPO"] = boms;
                   gvwInventoryCombo.DataSource = boms;
                   gvwInventoryCombo.DataBind();                 
               }
               else
               {
                   
                   gvwInventoryCombo.DataSource = boms;
                   gvwInventoryCombo.DataBind();   
                   //Session["AddPO"] = null;
                   //gvwInventoryCombo.DataBind();
                   //tblBOM.Visible=false;
                   //lblMsg.Text = "Kitting proccess can not be allowed for this product. Product should have Components to kit the product.";
               }
            }
            else
            {
                tblBOM.Visible=false;
            }          
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
                 bool result = true;          
            if (Session["AddPO"] != null)
            {
                boms = (BOM.ListBOM)Session["AddPO"];
            }
            BOM poitem = new BOM(Convert.ToInt64(ddlProductName.SelectedValue), null, Convert.ToInt32(txtComboQty.Text), 1, 0, "", null);
            poitem.DefaultLookUpText = ddlProductName.SelectedItem.Text + " (" + ddlProductCode.SelectedItem.Text + ")";
            poitem.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlProductName.SelectedValue));

            if (boms.Count > 0)
            {
                if(!chkFinished.Checked)
                    poitem.ChildBOM = boms;
            }

            BOM.ListBOM polist = null;
            if (Session["POList"] == null)
                Session["POList"] = new BOM.ListBOM();
            else
                polist = (BOM.ListBOM)Session["POList"];

            if (Request.QueryString["edit"] != null)
            {
                if (Request.QueryString["edit"].ToString() != "")
                {
                    polist.RemoveAt(Convert.ToInt32(Request.QueryString["edit"].ToString()));
                }
            }
            else
            {
                // added by raymond on 2010-02-01
                // Check the duplicate items in the PO and popup message for duplicate
                //BOM.ListBOM polistcheck = null;
                //if (Session["POList"] != null)
                //{
                //    polistcheck = (BOM.ListBOM)Session["POList"];
                //    foreach (BOM bom in polistcheck)
                //    {
                //        if (Convert.ToInt64(ddlProductName.SelectedValue) == Convert.ToInt64(bom.ProductID))
                //        {
                //            PopupMsg("Cannot insert duplicate po item! " + ddlProductName.SelectedItem.Text);
                //            return;
                //        }
                //        if (bom.ChildBOM.Count > 0)
                //        {
                //            foreach (BOM childBom in bom.ChildBOM)
                //            {
                //                if (poitem.ChildBOM.Count > 0)
                //                {
                //                    foreach (BOM pochildBom in poitem.ChildBOM)
                //                    {
                //                        if (Convert.ToInt64(pochildBom.ProductID) == Convert.ToInt64(childBom.ProductID))
                //                        {
                //                            PopupMsg("Cannot insert duplicate po child item! " + poitem.DefaultLookUpText.ToString());
                //                            return;
                //                        }
                //                        if (Convert.ToInt64(pochildBom.ProductID) == Convert.ToInt64(bom.ProductID))
                //                        {
                //                            PopupMsg("Cannot insert duplicate po item! " + ddlProductName.SelectedItem.Text);
                //                            return;
                //                        }
                //                    }
                //                    if (Convert.ToInt64(ddlProductName.SelectedValue) == Convert.ToInt64(childBom.ProductID))
                //                    {
                //                        PopupMsg("Cannot insert duplicate po item! " + ddlProductName.SelectedItem.Text);
                //                        return;
                //                    }
                //                }
                //                else
                //                {
                //                    if (Convert.ToInt64(ddlProductName.SelectedValue) == Convert.ToInt64(childBom.ProductID))
                //                    {
                //                        PopupMsg("Cannot insert duplicate po item! " + ddlProductName.SelectedItem.Text);
                //                        return;
                //                    }
                //                }
                //            }
                //        }
                //        else
                //        {
                //            if (poitem.ChildBOM.Count > 0)
                //            {
                //                foreach (BOM childBom in poitem.ChildBOM)
                //                {
                //                    if (Convert.ToInt64(childBom.ProductID) == Convert.ToInt64(bom.ProductID))
                //                    {
                //                        PopupMsg("Cannot insert duplicate po child item! " + poitem.DefaultLookUpText.ToString());
                //                        return;
                //                    }
                //                }
                                
                //            }
                //        }

                //    }
                //}

                // ----------------------------------------------
            
            }

            polist.Add(poitem);
            Session["POList"] = polist;
            Session["AddPO"] = null;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "CallChildAction('" + Request.QueryString["chld_id"].ToString() + "');", true);
        }

        //int MinQty = Int32.MaxValue;
        //int kitted = 0;
        protected void gvwInventoryCombo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Int64 productid = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "ProductID"));
                int CurrentQty = Inventory.GetCurrentAvailableProductStock(productid, this.CurrentWarehouseID, false);

                //if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty")) > CurrentQty)
                //    e.Row.ForeColor = System.Drawing.Color.Red;

                //kitted = CurrentQty / Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty"));
                //if (kitted < MinQty)
                //    MinQty = kitted;

                e.Row.Cells[5].Text = CurrentQty.ToString();
               // e.Row.Cells[7].Text = kitted.ToString();
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                //txtComboQty.Text = MinQty.ToString();
                //hdnQtyMax.Value = MinQty.ToString();
                //if (MinQty == 0)
                //    lblMsg.Text = "Insufficient component quantity. You can not kit the finished good with the following combinations.";
                //else
                //    lblMsg.Text = "Maximum " + MinQty.ToString() + " items to be kitted.";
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
    }
}