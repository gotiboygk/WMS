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
    public partial class Admin_Incoming_SubContract_NewPOline : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.chkFinished.Checked = false;
            this.chkFinished.Enabled = false;
            if (!Page.IsPostBack)
            {
                //Product Binding
                //ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
                var tempproducts = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductName.DataSource = tempproducts;
                ddlProductName.DataBind();
                ddlProductCode.DataSource = tempproducts;
                ddlProductCode.DataBind();
                Session["AddPO"] = null;

                if (Request.QueryString["RefreshProd"] == "true")
                {
                    string selectprodid = "";
                    DataSet products = base.GetSelectProduct(((DataSet)Session["dt"]), ddlProductCode, ref selectprodid);
                    if (!isHasBoms(products))
                    {
                        ddlProductCode.SelectedValue = "";
                        ddlProductName.SelectedValue = "";
                        Session["dt"] = null;
                        PopupMsg("The Product you selected has no child boms and it cannot be used in SubContract! Please choose another one!");
                        return;
                    }
                    ddlProductName.DataSource = products;
                    ddlProductName.DataBind();
                    ddlProductName.SelectedValue = selectprodid;

                    ddlProductCode.DataSource = products;
                    ddlProductCode.DataBind();
                    ddlProductCode.SelectedValue = selectprodid;
                    Session["AddPO"] = null;
                    getBOMstructure();
                   
                }

                
                if (Request.QueryString["edit"] != null)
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
                            ProductSuppliment.ListProductSuppliment products = new ProductSuppliment.ListProductSuppliment();
                            ProductSuppliment oneproduct=ProductSuppliment.GetProductSupplimentByID(long.Parse(bom.ProductID.ToString()));
                            products.Add(oneproduct);
                            ddlProductName.DataSource = products;
                            ddlProductName.DataBind();
                            ddlProductCode.DataSource = products;
                            ddlProductCode.DataBind();
                            //ddlProductCode.DataBind();
                            //ddlProductName.DataBind();
                            ddlProductName.SelectedValue = bom.ProductID.ToString();
                            ddlProductCode.SelectedValue = bom.ProductID.ToString();
                            ddlProductName.Enabled = false;
                            ddlProductCode.Enabled = false;
                            //btnSearch.Enabled = false;
                            txtComboQty.Text = bom.Qty.ToString();
                            gvwInventoryCombo.DataSource = bom.ChildBOM;
                            gvwInventoryCombo.DataBind();
                            Session["AddPO"] = bom.ChildBOM;
                            tblBOM.Visible = true;

                            chkFinished.Visible = bom.ChildBOM.Count != 0;

                            chkFinished.Checked = bom.ChildBOM.Count == 0;
                        }
                    }
                }
            }
            base.Page_Load(sender, e);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect("~\\incoming\\prodsuppliment.aspx?ReturnUrl=~\\incoming\\SubContractNewPOLine.aspx&chld_id=" + Request.QueryString["chld_id"].ToString(), true);
        }

        BOM.ListBOM boms = new BOM.ListBOM();
        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["AddPO"] = null;
            getBOMstructure();
        }
        protected void ddlAltProduct_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = ((DropDownList)sender);
            GridViewRow gvr = ddl.NamingContainer as GridViewRow;
            if (ddl.SelectedValue != null && ddl.SelectedValue != "")
            {
                Int64 AltProductID = Convert.ToInt64(ddl.SelectedValue);
                Int64 ProductID = Convert.ToInt64(((HiddenField)gvr.FindControl("hdnAssemblyID")).Value.ToString());
                ALTBOM altbom1 = ALTBOM.GetALTBOMByID(AltProductID, ProductID);
                ((Label)gvr.FindControl("lblQtyPer")).Text = altbom1.Qty.ToString();
                int currentQty = Inventory.GetCurrentAvailableProductStock(AltProductID, this.CurrentWarehouseID, false, true);
                ((Label)gvr.FindControl("lblCurrentQty")).Text = currentQty.ToString();
                int rootQty = Convert.ToInt32(((Label)gvr.FindControl("lblRootQty")).Text);
                double tempkitted = currentQty * 1000 / (rootQty * altbom1.Qty);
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
        }

        public string GetjScript()
        {
            return String.Format(@"javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;");
        }

        private void getBOMstructure()
        {
            lblMsg.Text = "";
            if (ddlProductName.SelectedValue != "")
            {
                BOM.ListBOM temp = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
                chkFinished.Visible = temp.Count != 0;
                //chkFinished.Checked = true;

                if (temp.Count > 0)
                {
                    tblBOM.Visible = true;
                    foreach (BOM bom in temp)
                    {
                        if (bom.Level == 1)
                            boms.Add(bom);
                    }
                    Session["AddPO"] = boms;
                    gvwInventoryCombo.DataSource = boms;
                    gvwInventoryCombo.DataBind();
                }
                else
                {
                    ddlProductName.SelectedValue = "";
                    ddlProductCode.SelectedValue = "";
                    PopupMsg("The Product you selected has no child boms and it cannot be used in SubContract! Please choose another one!");
                    return;
                    //gvwInventoryCombo.DataSource = boms;
                    //gvwInventoryCombo.DataBind();
                    ////Session["AddPO"] = null;
                    ////gvwInventoryCombo.DataBind();
                    ////tblBOM.Visible=false;
                    ////lblMsg.Text = "Kitting proccess can not be allowed for this product. Product should have Components to kit the product.";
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
            if (Session["AddPO"] != null)
            {
                boms = (BOM.ListBOM)Session["AddPO"];
            }
            BOM poitem = new BOM(Convert.ToInt64(ddlProductName.SelectedValue), null, Convert.ToInt32(txtComboQty.Text), 1, 0, "", null);
            poitem.DefaultLookUpText = ddlProductName.SelectedItem.Text + " (" + ddlProductCode.SelectedItem.Text + ")";
            poitem.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlProductName.SelectedValue));
            // added by raymond chiu on 2010-03-24 for assigning alternative bom---------

            ALTPOBOM.ListALTPOBOM altpobom1 = new ALTPOBOM.ListALTPOBOM();
            foreach (GridViewRow gvrow in gvwInventoryCombo.Rows)
            {
                ALTPOBOM altpobom2 = new ALTPOBOM();
                Int64 assemblyid = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnAssemblyID")).Value.ToString());
                if (((DropDownList)gvrow.FindControl("ddlAltProduct")).SelectedValue != "")
                {
                    long newID = long.Parse(((DropDownList)gvrow.FindControl("ddlAltProduct")).SelectedValue.ToString());
                    ALTBOM getQtyBom = ALTBOM.GetALTBOMByID(newID, assemblyid);
                    altpobom2.ProductID = assemblyid;
                    altpobom2.AltProductID = newID;
                    altpobom2.AltQty = getQtyBom.Qty;
                    altpobom2.OrderLineID = 0;
                }
                else
                {
                    altpobom2.ProductID = assemblyid;
                    altpobom2.OrderLineID = 0;
                    altpobom2.AltProductID = null;
                    altpobom2.AltQty = 1;
                }

                altpobom1.Add(altpobom2);                
            }

            ALTORDBOM.ListALTORDBOM altordbom1 = new ALTORDBOM.ListALTORDBOM();
            foreach (BOM oBom in boms)
            {
                foreach (GridViewRow gvrow in gvwInventoryCombo.Rows)
                {
                    ALTORDBOM altordbom2 = new ALTORDBOM();
                    Int64 assemblyid = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnAssemblyID")).Value.ToString());
                    if (oBom.ProductID == assemblyid)
                    {
                        altordbom2.AssemblyID = oBom.AssemblyID;
                        altordbom2.ProductID = assemblyid;
                        altordbom2.Qty = oBom.Qty;
                        altordbom2.RootQty = oBom.RootQty;
                        altordbom2.Level = oBom.Level;
                        altordbom2.Path = oBom.Path;
                        altordbom2.UpdatedDate = oBom.UpdatedDate;
                        altordbom2.DefaultLookUpText = oBom.DefaultLookUpText;
                        altordbom2.ProductSupplimentByAssemblyID = oBom.ProductSupplimentByAssemblyID;
                        altordbom2.ProductSupplimentByProductID = oBom.ProductSupplimentByProductID;

                        if (((DropDownList)gvrow.FindControl("ddlAltProduct")).SelectedValue != "")
                        {
                            long newID = long.Parse(((DropDownList)gvrow.FindControl("ddlAltProduct")).SelectedValue.ToString());
                            ALTBOM getQtyBom = ALTBOM.GetALTBOMByID(newID, assemblyid);
                            altordbom2.AltProductID = newID;
                            altordbom2.AltQty = getQtyBom.Qty;
                            altordbom2.ProductSupplimentByAltProductID = ProductSuppliment.GetProductSupplimentByID(newID);
                        }
                        else
                        {
                            altordbom2.AltProductID = oBom.ProductID;
                            altordbom2.ProductSupplimentByAltProductID = oBom.ProductSupplimentByProductID;
                            altordbom2.AltQty = 1;
                        }

                        altordbom1.Add(altordbom2);
                    }
                }
            }

            //-----------------------------------------------------------------------
            
            if (boms.Count > 0)
            {
                if (!chkFinished.Checked)
                {
                    poitem.ChildBOM = boms;
                    poitem.AltBOM = altpobom1;
                    poitem.AltOrdBOM = altordbom1;
                }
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

                e.Row.Cells[6].Text = CurrentQty.ToString();
                // e.Row.Cells[7].Text = kitted.ToString();
                ALTBOM.ListALTBOM oAltBom = ALTBOM.GetALTBOMsAssemblyID(productid);
                if (oAltBom == null || oAltBom.Count == 0)
                {
                    ((DropDownList)e.Row.FindControl("ddlAltProduct")).Items[0].Text = "Not Available";
                }
                else
                {
                    ((DropDownList)e.Row.FindControl("ddlAltProduct")).DataSource = oAltBom;
                    ((DropDownList)e.Row.FindControl("ddlAltProduct")).DataBind();
                    if (Request.QueryString["edit"] != null)
                    {
                        if (Request.QueryString["edit"].ToString() != "")
                        {
                            BOM.ListBOM polist = null;
                            if (Session["POList"] == null)
                                Session["POList"] = new POBOM.ListPOBOM();
                            else
                                polist = (BOM.ListBOM)Session["POList"];
                            if (polist.Count > 0)
                            {
                                BOM bom = polist[Convert.ToInt32(Request.QueryString["edit"])];
                                ALTPOBOM.ListALTPOBOM altpobom1 = bom.AltBOM;
                                foreach (ALTPOBOM altpobom2 in altpobom1)
                                {
                                    if (altpobom2.ProductID == productid)
                                    {
                                        if (altpobom2.AltProductID != null)
                                        {
                                            ((DropDownList)e.Row.FindControl("ddlAltProduct")).SelectedValue = altpobom2.AltProductID.ToString();
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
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