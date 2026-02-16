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
    public partial class Admin_Incoming_SubnContract_POline_Edit : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["POEditChld"] = Request.QueryString["chld_id"].ToString();
            this.chkFinished.Checked = false;
            this.chkFinished.Enabled = false;
            if (!Page.IsPostBack)
            {
                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductName.DataSource = products;
                ddlProductName.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();


                Session["AddPO"] = null;

                if (Request.QueryString["edit"] != null)
                {
                    if (Request.QueryString["edit"].ToString() != "")
                    {
                        POBOM.ListPOBOM polist = null;
                        if (Session["POList"] == null)
                            Session["POList"] = new POBOM.ListPOBOM();
                        else
                            polist = (POBOM.ListPOBOM)Session["POList"];
                        if (polist.Count > 0)
                        {
                            POBOM bom = polist[Convert.ToInt32(Request.QueryString["edit"])];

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

                            chkFinished.Visible = bom.ChildBOM.Count != 0;

                            chkFinished.Checked = bom.ChildBOM.Count == 0;
                        }
                        btnSave.Text = "Update PO Item";
                    }
                }
                else
                {
                    btnSave.Text = "Add to PO";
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
        protected void ddlAltProduct_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = ((DropDownList)sender);
            GridViewRow gvr = ddl.NamingContainer as GridViewRow;
            if (ddl.SelectedValue != null && ddl.SelectedValue !="" )
            {
                Int64 AltProductID = Convert.ToInt64(ddl.SelectedValue);
                Int64 ProductID = Convert.ToInt64(((HiddenField)gvr.FindControl("hdnAssemblyID")).Value.ToString());
                ALTBOM altbom1 = ALTBOM.GetALTBOMByID(AltProductID, ProductID);
                ((Label)gvr.FindControl("lblQtyPer")).Text = altbom1.Qty.ToString();
                int currentQty = Inventory.GetCurrentAvailableProductStock(AltProductID, this.CurrentWarehouseID, false, true);
                ((Label)gvr.FindControl("lblCurrentQty")).Text = currentQty.ToString();
                int rootQty = Convert.ToInt32(((Label)gvr.FindControl("lblRootQty")).Text);
                double tempkitted = currentQty *1000 / (rootQty * altbom1.Qty);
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

        private void getBOMstructure()
        {
            lblMsg.Text = "";
            if (ddlProductName.SelectedValue != "")
            {
                BOM.ListBOM temp = SubContract.GetBOMsPOLevel1(long.Parse(Request.QueryString["orderlineid"].ToString()));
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
                    btnSave.Enabled = true;
                }
                else
                {
                    ddlProductName.SelectedValue = "";
                    //ddlProductName.DataBind();
                    ddlProductCode.SelectedValue = "";
                    //ddlProductCode.DataBind();
                    btnSave.Enabled = false;
                    gvwInventoryCombo.DataSource = boms;
                    gvwInventoryCombo.DataBind();
                    PopupMsg("The Product you selected has no child boms and it cannot be used in SubContract! Please choose another one!");
                    return;

                    ////Session["AddPO"] = null;
                    ////gvwInventoryCombo.DataBind();
                    ////tblBOM.Visible=false;
                    ////lblMsg.Text = "Kitting proccess can not be allowed for this product. Product should have Components to kit the product.";
                }
            }
            else
            {
                btnSave.Enabled = false;
                tblBOM.Visible = false;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool result = true;
            int index = Convert.ToInt32(Request.QueryString["edit"].ToString());

            POBOM.ListPOBOM polist = null;
            if (Session["POList"] == null)
                Session["POList"] = new POBOM.ListPOBOM();
            else
                polist = (POBOM.ListPOBOM)Session["POList"];


            if (Session["AddPO"] != null)
            {
                boms = (BOM.ListBOM)Session["AddPO"];
            }
            POBOM poitem = new POBOM(Convert.ToInt64(ddlProductName.SelectedValue), null, Convert.ToInt32(txtComboQty.Text), 1, 0, "", null, polist[index].PONo.ToString(), polist[index].ItemNoOfPO);
            poitem.DefaultLookUpText = ddlProductName.SelectedItem.Text + " (" + ddlProductCode.SelectedItem.Text + ")";
            poitem.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlProductName.SelectedValue));
            ALTPOBOM.ListALTPOBOM altpobom1 = polist[index].AltBOM;
            foreach (ALTPOBOM altpobom2 in altpobom1)
            {
                foreach (GridViewRow gvrow in gvwInventoryCombo.Rows)
                {
                    if (altpobom2.ProductID.ToString() == ((HiddenField)gvrow.FindControl("hdnAssemblyID")).Value.ToString())
                    {
                        if (((DropDownList)gvrow.FindControl("ddlAltProduct")).SelectedValue != "")
                        {
                            long newID = long.Parse(((DropDownList)gvrow.FindControl("ddlAltProduct")).SelectedValue.ToString());
                            ALTBOM getQtyBom = ALTBOM.GetALTBOMByID(newID, altpobom2.ProductID);
                            altpobom2.AltProductID = newID;
                            altpobom2.AltQty=getQtyBom.Qty;
                        }
                        else
                        {
                            altpobom2.AltProductID = null;
                            altpobom2.AltQty = 1;
                        }
                    }
                }
            }
            ALTORDBOM.ListALTORDBOM altordbom1 = polist[index].AltOrdBOM;

            foreach (ALTORDBOM altordbom2 in altordbom1)
            {
                foreach (GridViewRow gvrow in gvwInventoryCombo.Rows)
                {
                    if (altordbom2.ProductID.ToString() == ((HiddenField)gvrow.FindControl("hdnAssemblyID")).Value.ToString())
                    {
                        if (((DropDownList)gvrow.FindControl("ddlAltProduct")).SelectedValue != "")
                        {
                            long newID = long.Parse(((DropDownList)gvrow.FindControl("ddlAltProduct")).SelectedValue.ToString());
                            ALTBOM getQtyBom = ALTBOM.GetALTBOMByID(newID, altordbom2.ProductID);
                            altordbom2.AltProductID = newID;
                            altordbom2.ProductSupplimentByAltProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(newID));
                            altordbom2.AltQty = getQtyBom.Qty;
                        }
                        else
                        {
                            altordbom2.AltProductID = altordbom2.ProductID;
                            altordbom2.ProductSupplimentByAltProductID = altordbom2.ProductSupplimentByProductID;
                            altordbom2.AltQty = 1;
                        }
                    }
                }
            }
            if (boms.Count > 0)
            {
                if (!chkFinished.Checked)
                {
                    poitem.ChildBOM = boms;
                    poitem.AltBOM = altpobom1;
                    poitem.AltOrdBOM = altordbom1;
                }
            }

            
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
                            POBOM.ListPOBOM polist = null;
                            if (Session["POList"] == null)
                                Session["POList"] = new POBOM.ListPOBOM();
                            else
                                polist = (POBOM.ListPOBOM)Session["POList"];
                            if (polist.Count > 0)
                            {
                                POBOM bom = polist[Convert.ToInt32(Request.QueryString["edit"])];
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