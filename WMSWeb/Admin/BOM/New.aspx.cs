//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Wednesday October 29, 2008  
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
using System.Text;
using QI.BLL.WMS;
using QI;
using TreeGenerator;
using System.Drawing;
using System.Web.Caching;
using System.Xml;

namespace QI.UI.Admin
{
    public partial class Admin_BOM_New : AdminBasePage
    {
        List<BOM> boms = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["dt"] = null;
                //forceaddlink.Visible = false;
                //QI.BLL.WMS.ProductSuppliment.ListProductSuppliment temp = QI.BLL.WMS.ProductSuppliment.GetProductSuppliments();
                //DataSet temp = null;
                var temp = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                //((DropDownList)ddlProductID).DataSource = temp;
                //((DropDownList)ddlProductID).DataBind();
                //((DropDownList)ddlProducts).DataSource = temp;
                //((DropDownList)ddlProducts).DataBind();
                if (Request.QueryString["vikatakavi"] != null)
                {
                    lblBOM.Text = " BOM :: " + Request.QueryString["vikatakavi1"].ToString();
                    reset();
                }
            }
            base.Page_Load(sender, e);
        }
        //Added by raymond chiu on 2010-01-25
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //string selectprodid = "";
            //DataSet products = base.GetSelectProduct(((DataSet)Session["dt"]), ddlProductID, ref selectprodid);


            //ddlProductID.DataSource = products;
            //ddlProductID.DataBind();
            //ddlProductID.SelectedValue = selectprodid;
            //ddlProducts.DataSource = products;
            //ddlProducts.DataBind();
            //ddlProducts.SelectedValue = selectprodid;

        }

        private void PopulateRootLevel()
        {
            tvBOM.Nodes.Clear();
            PopulateNodes(Convert.ToInt64(Request.QueryString["vikatakavi"]), tvBOM.Nodes);
        }

        private void PopulateSubLevel(Int64 parentid, TreeNode parentNode)
        {
            PopulateNodes(parentid, parentNode.ChildNodes);
        }


        protected void tvBOM_TreeNodePopulate(object sender, TreeNodeEventArgs e)
        {
            PopulateSubLevel(Int64.Parse(e.Node.Value), e.Node);
        }

        private void PopulateNodes(Int64 parentID, TreeNodeCollection nodes)
        {
            if (Session["BOMList"] == null)
                boms = new List<BOM>();
            else
            {
                if (boms == null)
                    boms = (List<BOM>)Session["BOMList"];
            }
            foreach (BOM bom in boms)
            {
                if (bom.AssemblyID == parentID)
                {
                    TreeNode tn = new TreeNode();
                    //string str = String.Format(@"{0} ({1}) ({5})  |</a><a href='javascript:Step(""{2}"",""{3}"",""ADD"",""{4}"");'>ADD</a>&nbsp;|&nbsp;<a href='javascript:Step(""{2}"",""{3}"",""DELETE"",""{4}"");'>DELETE</a>&nbsp;|&nbsp;<a href='javascript:Step(""{2}"",""{3}"",""EDIT"",""{4}"");'>EDIT</a>&nbsp;|&nbsp;{6}", bom.ProductSupplimentByProductID.DefaultLookUpText, bom.Qty.ToString(), bom.ProductID.ToString(), bom.AssemblyID.ToString(), bom.ProductSupplimentByProductID.DefaultLookUpText, bom.ProductSupplimentByProductID.ProductID, getaltbom(bom.ProductSupplimentByProductID.ProductSupplimentID));
                    //tn.Text = str; // bom.ProductSupplimentByProductID.DefaultLookUpText + " (" + bom.Qty.ToString() + ") </a>&nbsp;&nbsp;<a href='javascript:Step('" + bom.ProductID.ToString() + " ','" + bom.AssemblyID.ToString() + "','Add');'>ADD";
                    

                    
                    tn.Text = string.Format("{0}({1})", bom.ProductSupplimentByProductID.DefaultLookUpText, bom.ProductSupplimentByProductID.ProductID);
                    tn.Value = bom.ProductID.ToString();
                    nodes.Add(tn);

                    //If node has child nodes, then enable on-demand populating
                    tn.PopulateOnDemand = true;// ((int)(dr["childnodecount"]) > 0);
                }
            }
        }

        private string getaltbom(Int64 assemblyid)
        {
            //ALTBOM.ListALTBOM altbom1 = new ALTBOM.ListALTBOM();
            //altbom1 = ALTBOM.GetALTBOMsAssemblyID(assemblyid);
            //if (altbom1!=null && altbom1.Count > 0)
            //{
            //    string temp = "";
            //    int i = 1;
            //    foreach (ALTBOM altbom2 in altbom1)
            //    {
            //        if (i != 1)
            //            temp = temp + " / ";
            //        ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(altbom2.ProductID);
            //        temp = temp + prod.DefaultLookUpText.ToString() + " (" + altbom2.Qty.ToString() + ") (" + prod.ProductID.ToString() + ")";

            //        i = i + 1;
            //    }
            //    return temp;
            //}
            //else
            //{
            //    return "Not Available";
            //}
            return "";
        }
        protected void tvBOM_SelectedNodeChanged(object sender, EventArgs e)
        {

        }

        protected void lntPost_Click(object sender, EventArgs e)
        {

            if (hdnFunction.Value == "ADD")
            {
                //btnSearch.Enabled = true;
                //ddlProducts.SelectedValue = "";
                //ddlProductID.SelectedValue = "";
                //ddlProducts.Enabled = true;
                //ddlProductID.Enabled = true;
                //lblProduct.Text = "&nbsp;Subproduct of " + hdnItemName.Value + "&nbsp;";
                //btnAdd.Text = "ADD New Sub Level";
            }
            else if (hdnFunction.Value == "EDIT")
            {
                //btnAdd.Text = "Edit Sub Level";
                //ProductSuppliment tmpProd = ProductSuppliment.GetProductSupplimentByID(long.Parse(hdnParentid.Value.ToString()));
                //ProductSuppliment.ListProductSuppliment products = new ProductSuppliment.ListProductSuppliment();
                //products.Add(tmpProd);
                //ddlProducts.DataSource = products;
                //ddlProducts.DataBind();
                //ddlProductID.DataSource = products;
                //ddlProductID.DataBind();
                //ddlProducts.SelectedValue = hdnParentid.Value;
                //ddlProductID.SelectedValue = hdnParentid.Value;
                //ddlProducts.Enabled = false;
                //ddlProductID.Enabled = false;
                ////btnSearch.Enabled = false;
                //lblProduct.Text = "&nbsp;Subproduct &nbsp;";
            }
            else if (hdnFunction.Value == "DELETE")
            {
                if (OrderLine.GetOrderLinesProductSupplimentIDCount(Convert.ToInt64(hdnAssemblyid.Value)) > 0)
                {
                    PopupMsg("Cannot delete the bom due to product order transactions exist!!");
                }
                else
                {
                    BOM.DeleteBOMByProductAssemblyID(Convert.ToInt64(hdnParentid.Value), Convert.ToInt64(hdnAssemblyid.Value));
                }

                hdnFunction.Value = "";
                reset();
            }
            else
            {
                hdnFunction.Value = "";
                //btnAdd.Text = "Add New Level Item";
                //lblProduct.Text = "&nbsp;Subproduct of " + Request.QueryString["vikatakavi1"].ToString() + "&nbsp;";
            }
        }

        protected void ForceAdd(object sender, EventArgs e)
        {
            bool isValid = true;
            string[] result = null;

            #region MyRegion

            //if (btnAdd.Text == "Add New Level Item")
            //{
            //    #region MyRegion
            //    if (Convert.ToInt64(ddlProducts.SelectedValue) != Convert.ToInt64(Request.QueryString["vikatakavi"]))
            //    {
            //        if (BOM.GetBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(Request.QueryString["vikatakavi"])) != null)
            //            isValid = false;

            //        if (BOM.GetBOMByID(Convert.ToInt64(Request.QueryString["vikatakavi"]), Convert.ToInt64(ddlProducts.SelectedValue)) != null)
            //            isValid = false;
            //        //call Web Services to Check Invalid Bom
            //        result = BOM.GetCheckBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(Request.QueryString["vikatakavi"]));
            //        if (result[1].Contains("Duplicate Entries found"))
            //            isValid = false;
            //        if (result[0].Contains("Note") && chkforceupdate.Checked == false)
            //            isValid = false;
            //        if (result[2].Contains("Check the Bom of Parent Only") && chkforceupdate.Checked == false)
            //            isValid = false;
            //        if (result[3].ToString() != "")
            //            isValid = false;

            //    }
            //    else
            //        isValid = false;

            //    if (isValid)
            //    {
            //        if (BOM.GetBOMsProductIDCount(Convert.ToInt64(ddlProducts.SelectedValue)) == 0)
            //            BOM.InsertBOM(Convert.ToInt64(ddlProducts.SelectedValue), null, 1, Globals.GetDate());

            //        if (BOM.GetBOMsProductIDCount(Convert.ToInt64(Request.QueryString["vikatakavi"])) == 0)
            //            BOM.InsertBOM(Convert.ToInt64(Request.QueryString["vikatakavi"]), null, 1, Globals.GetDate());

            //        BOM.InsertBOM(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(Request.QueryString["vikatakavi"]), Convert.ToInt32(txtQty.Text), Globals.GetDate());
            //    }
            //    #endregion
            //}
            //else if (btnAdd.Text == "ADD New Sub Level")
            //{

            //    #region MyRegion
            //    if (Convert.ToInt64(ddlProducts.SelectedValue) != Convert.ToInt64(hdnParentid.Value))
            //    {
            //        if (BOM.GetBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnParentid.Value)) != null)
            //            isValid = false;

            //        if (BOM.GetBOMByID(Convert.ToInt64(hdnParentid.Value), Convert.ToInt64(ddlProducts.SelectedValue)) != null)
            //            isValid = false;

            //        //call Web Services to Check Invalid Bom
            //        result = BOM.GetCheckBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnParentid.Value));

            //        if (result[1].Contains("Duplicate Entries found"))
            //            isValid = false;
            //        if (result[0].Contains("Note") && chkforceupdate.Checked == false)
            //            isValid = false;
            //        if (result[2].Contains("Check the Bom of Parent Only") && chkforceupdate.Checked == false)
            //            isValid = false;
            //        if (result[3].ToString() != "")
            //            isValid = false;
            //    }
            //    else
            //        isValid = false;

            //    if (isValid)
            //    {
            //        if (BOM.GetBOMsProductIDCount(Convert.ToInt64(ddlProducts.SelectedValue)) == 0)
            //            BOM.InsertBOM(Convert.ToInt64(ddlProducts.SelectedValue), null, 1, Globals.GetDate());

            //        BOM.InsertBOM(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnParentid.Value), Convert.ToInt32(txtQty.Text), Globals.GetDate());
            //    }
            //    #endregion

            //}
            //else if (btnAdd.Text == "Edit Sub Level")
            //{
            //    #region MyRegion
            //    if (Convert.ToInt64(ddlProducts.SelectedValue) != Convert.ToInt64(hdnAssemblyid.Value))
            //    {
            //        //if (BOM.GetBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnAssemblyid.Value)) != null)
            //        //    isValid = false;

            //        if (BOM.GetBOMByID(Convert.ToInt64(hdnAssemblyid.Value), Convert.ToInt64(ddlProducts.SelectedValue)) != null)
            //            isValid = false;

            //        //call Web Services to Check Invalid Bom
            //        result = BOM.GetCheckBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnAssemblyid.Value));

            //        //if (result[1].Contains("Duplicate Entries found"))
            //        //    isValid = false;
            //        //if (result[0].Contains("Note") && chkforceupdate.Checked == false)
            //        //    isValid = false;
            //        //if (result[2].Contains("Check the Bom of Parent Only") && chkforceupdate.Checked == false)
            //        //    isValid = false;
            //        if (result[3].ToString() != "")
            //            isValid = false;
            //    }
            //    else
            //        isValid = false;
            //    if (isValid)
            //    {
            //        BOM.UpdateBOM(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnAssemblyid.Value), Convert.ToInt32(txtQty.Text), Globals.GetDate());
            //    }
            //    #endregion
            //}

            #endregion

            if (isValid)
            {
                reset();
                //chkforceupdate.Checked = false;
                //forceaddlink.Visible = false;
            }
            else
            {
                if (result != null && (result[0] + result[1] + result[2] + result[3]).ToString() != "")
                {
                    if (result[0] == "")
                    {
                        if (result[1] == "")
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[2]);
                            else
                                this.PopupMsg(result[2] + ".AND " + result[3]);
                        }
                        else if (result[2] == "")
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[1]);
                            else
                                this.PopupMsg(result[1] + ".AND " + result[3]);
                        }
                        else
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[1] + ".AND " + result[2]);
                            else
                                this.PopupMsg(result[1] + ".AND " + result[2] + ".AND " + result[3]);
                        }
                    }
                    else
                    {
                        if (result[1] == "")
                        {
                            if (result[2] == "")
                            {
                                if (result[3] == "")
                                    this.PopupMsg(result[0]);
                                else
                                    this.PopupMsg(result[0] + ".AND " + result[3]);
                            }
                            else
                            {
                                if (result[3] == "")
                                    this.PopupMsg(result[0] + ".AND " + result[2]);
                                else
                                    this.PopupMsg(result[0] + ".AND " + result[2] + ".AND " + result[3]);
                            }
                        }
                        else if (result[2] == "")
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[0] + ".AND " + result[1]);
                            else
                                this.PopupMsg(result[0] + ".AND " + result[1] + ".AND " + result[3]);
                        }
                        else
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[0] + ".AND " + result[1] + ".AND " + result[2]);
                            else
                                this.PopupMsg(result[0] + ".AND " + result[1] + ".AND " + result[2] + ".AND " + result[3]);
                        }
                    }

                }
                else
                    this.PopupMsg("Duplicate Entries are not allowed.");
            }

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            string[] result = null;

            //if (btnAdd.Text == "Add New Level Item")
            //{
            //    #region MyRegion
            //    if (Convert.ToInt64(ddlProducts.SelectedValue) != Convert.ToInt64(Request.QueryString["vikatakavi"]))
            //    {
            //        if (BOM.GetBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(Request.QueryString["vikatakavi"])) != null)
            //            isValid = false;

            //        if (BOM.GetBOMByID(Convert.ToInt64(Request.QueryString["vikatakavi"]), Convert.ToInt64(ddlProducts.SelectedValue)) != null)
            //            isValid = false;
            //        //call Web Services to Check Invalid Bom
            //        result = BOM.GetCheckBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(Request.QueryString["vikatakavi"]));

            //        if (result[1].Contains("Duplicate Entries found"))
            //        {
            //            chkforceupdate.Checked = false;
            //            forceaddlink.Visible = false;
            //            isValid = false;
            //        }
            //        else if (result[3].ToString() != "")
            //        {
            //            chkforceupdate.Checked = false;
            //            forceaddlink.Visible = false;
            //            isValid = false;
            //        }
            //        else if (result[0].Contains("Note"))
            //        {
            //            chkforceupdate.Checked = false;
            //            forceaddlink.Visible = true;
            //            isValid = false;
            //        }
            //        else if (result[2].Contains("Check the Bom of Parent Only"))
            //        {
            //            chkforceupdate.Checked = false;
            //            forceaddlink.Visible = true;
            //            isValid = false;
            //        }
            //    }
            //    else
            //        isValid = false; 
            //    #endregion

            //    if (isValid)
            //    {
            //        if (BOM.GetBOMsProductIDCount(Convert.ToInt64(ddlProducts.SelectedValue)) == 0)
            //            BOM.InsertBOM(Convert.ToInt64(ddlProducts.SelectedValue), null, 1, Globals.GetDate());

            //        if (BOM.GetBOMsProductIDCount(Convert.ToInt64(Request.QueryString["vikatakavi"])) == 0)
            //            BOM.InsertBOM(Convert.ToInt64(Request.QueryString["vikatakavi"]), null, 1, Globals.GetDate());

            //        BOM.InsertBOM(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(Request.QueryString["vikatakavi"]), Convert.ToInt32(txtQty.Text), Globals.GetDate());
            //    }
            //}
            //else if (btnAdd.Text == "ADD New Sub Level")
            //{
            //    #region
            //    if (Convert.ToInt64(ddlProducts.SelectedValue) != Convert.ToInt64(hdnParentid.Value))
            //    {
            //        if (BOM.GetBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnParentid.Value)) != null)
            //            isValid = false;

            //        if (BOM.GetBOMByID(Convert.ToInt64(hdnParentid.Value), Convert.ToInt64(ddlProducts.SelectedValue)) != null)
            //            isValid = false;

            //        //call Web Services to Check Invalid Bom
            //        result = BOM.GetCheckBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnParentid.Value));

            //        if (result[1].Contains("Duplicate Entries found"))
            //        {
            //            chkforceupdate.Checked = false;
            //            forceaddlink.Visible = false;
            //            isValid = false;
            //        }
            //        else if (result[3].ToString() != "")
            //        {
            //            chkforceupdate.Checked = false;
            //            forceaddlink.Visible = false;
            //            isValid = false;
            //        }
            //        else if (result[0].Contains("Note"))
            //        {
            //            chkforceupdate.Checked = false;
            //            forceaddlink.Visible = true;
            //            isValid = false;
            //        }
            //        else if (result[2].Contains("Check the Bom of Parent Only"))
            //        {
            //            chkforceupdate.Checked = false;
            //            forceaddlink.Visible = true;
            //            isValid = false;
            //        }
            //    }
            //    else
            //        isValid = false;
            //    #endregion

            //    if (isValid)
            //    {
            //        if (BOM.GetBOMsProductIDCount(Convert.ToInt64(ddlProducts.SelectedValue)) == 0)
            //            BOM.InsertBOM(Convert.ToInt64(ddlProducts.SelectedValue), null, 1, Globals.GetDate());

            //        BOM.InsertBOM(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnParentid.Value), Convert.ToInt32(txtQty.Text), Globals.GetDate());
            //    }

            //}
            //else if (btnAdd.Text == "Edit Sub Level")
            //{
            //    #region

            //    if (Convert.ToInt64(ddlProducts.SelectedValue) != Convert.ToInt64(hdnAssemblyid.Value))
            //    {
            //        //if (BOM.GetBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnAssemblyid.Value)) != null)
            //        //    isValid = false;

            //        if (BOM.GetBOMByID(Convert.ToInt64(hdnAssemblyid.Value), Convert.ToInt64(ddlProducts.SelectedValue)) != null)
            //            isValid = false;

            //        //call Web Services to Check Invalid Bom
            //        result = BOM.GetCheckBOMByID(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnAssemblyid.Value));

            //        //if (result[1].Contains("Duplicate Entries found"))
            //        //{
            //        //    chkforceupdate.Checked = false;
            //        //    forceaddlink.Visible = false;
            //        //    isValid = false;
            //        //}
            //        //else 
            //        if (result[3].ToString() != "")
            //        {
            //            chkforceupdate.Checked = false;
            //            forceaddlink.Visible = false;
            //            isValid = false;
            //        }
            //        //else if (result[0].Contains("Note"))
            //        //{
            //        //    chkforceupdate.Checked = false;
            //        //    forceaddlink.Visible = true;
            //        //    isValid = false;
            //        //}
            //        //else if (result[2].Contains("Check the Bom of Parent Only"))
            //        //{
            //        //    chkforceupdate.Checked = false;
            //        //    forceaddlink.Visible = true;
            //        //    isValid = false;
            //        //}
            //    }
            //    else
            //        isValid = false;
            //    if (isValid)
            //    {
            //        BOM.UpdateBOM(Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt64(hdnAssemblyid.Value), Convert.ToInt32(txtQty.Text), Globals.GetDate());
            //    }

            //    #endregion
            //}

            if (isValid)
            {
                reset();

                //chkforceupdate.Checked = false;
                //forceaddlink.Visible = false;
            }
            else
            {
                if (result != null && (result[0] + result[1] + result[2] + result[3]).ToString() != "")
                {
                    if (result[0] == "")
                    {
                        if (result[1] == "")
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[2]);
                            else
                                this.PopupMsg(result[2] + ".AND " + result[3]);
                        }
                        else if (result[2] == "")
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[1]);
                            else
                                this.PopupMsg(result[1] + ".AND " + result[3]);
                        }
                        else
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[1] + ".AND " + result[2]);
                            else
                                this.PopupMsg(result[1] + ".AND " + result[2] + ".AND " + result[3]);
                        }
                    }
                    else
                    {
                        if (result[1] == "")
                        {
                            if (result[2] == "")
                            {
                                if (result[3] == "")
                                    this.PopupMsg(result[0]);
                                else
                                    this.PopupMsg(result[0] + ".AND " + result[3]);
                            }
                            else
                            {
                                if (result[3] == "")
                                    this.PopupMsg(result[0] + ".AND " + result[2]);
                                else
                                    this.PopupMsg(result[0] + ".AND " + result[2] + ".AND " + result[3]);
                            }
                        }
                        else if (result[2] == "")
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[0] + ".AND " + result[1]);
                            else
                                this.PopupMsg(result[0] + ".AND " + result[1] + ".AND " + result[3]);
                        }
                        else
                        {
                            if (result[3] == "")
                                this.PopupMsg(result[0] + ".AND " + result[1] + ".AND " + result[2]);
                            else
                                this.PopupMsg(result[0] + ".AND " + result[1] + ".AND " + result[2] + ".AND " + result[3]);
                        }
                    }

                }
                else
                    this.PopupMsg("Duplicate Entries are not allowed.");
            }

        }

        private void reset()
        {
            Session["BOMList"] = null;
            boms = BOM.GetBOMsAssemblyID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
            Session["BOMList"] = boms;
            PopulateRootLevel();

            //GenerateChart();
            //<asp:ImageMap  ID="impBOM" runat="server" OnClick="impBOM_Click">

            tvBOM.ExpandAll();

            //ddlProducts.Enabled = true;
            //ddlProducts.SelectedValue = "";
            //ddlProductID.SelectedValue = "";
            //txtQty.Text = "";
            hdnFunction.Value = "";
            //btnAdd.Text = "Add New Level Item";
            //lblProduct.Text = "&nbsp;Subproduct of " + Request.QueryString["vikatakavi1"].ToString() + "&nbsp;";
            lblAltProduct.Text = "&nbsp;" + getaltbom(long.Parse(Request.QueryString["vikatakavi"].ToString()));
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Admin/BOM/", true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //ddlProducts.Enabled = true;
            //ddlProducts.SelectedValue = "";
            hdnFunction.Value = "";
            //btnAdd.Text = "Add New Level Item";
            //lblProduct.Text = "&nbsp;Subproduct of " + Request.QueryString["vikatakavi1"].ToString() + "&nbsp;";
        }



        /// <summary>
        /// In real life this function would be used to get the data from the DB.
        /// </summary>
        /// <param name="topID"></param>
        /// <returns></returns>
        private TreeGenerator.TreeData.TreeDataTableDataTable GetDT()
        {
            TreeGenerator.TreeData.TreeDataTableDataTable Result = new TreeData.TreeDataTableDataTable();
            //add the parent
            Result.AddTreeDataTableRow(boms[0].AssemblyID.ToString(), "", boms[0].ProductSupplimentByAssemblyID.DefaultLookUpText, "");

            foreach (BOM bom in boms)
            {
                Result.AddTreeDataTableRow(bom.ProductID.ToString(), bom.AssemblyID.ToString(), bom.ProductSupplimentByProductID.DefaultLookUpText + "(" + bom.Qty.ToString() + ")", "");
            }
            return Result;
        }

        /// <summary>
        /// Show the Tree based on what the user clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnShowBOM_Click(object sender, EventArgs e)
        {
            //if (txtItem.Text.Trim().Length > 0)
            //{
            //    GenerateChart(txtItem.Text);
            //}
        }
        /// <summary>
        /// This is called based on where the user clicked on the imagemap
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void impBOM_Click(object sender, ImageMapEventArgs e)
        {
            //GenerateChart(e.PostBackValue);
        }
        /// <summary>
        /// Generate the chart image and save it in the cache, to be used by the image.aspx
        /// </summary>
        private void GenerateChart()
        {
            //crate the chart object
            TreeGenerator.TreeBuilder currentBOM = new TreeGenerator.TreeBuilder(GetDT());

            //specify visual properties
            currentBOM.HorizontalSpace = 15;
            currentBOM.VerticalSpace = 15;
            currentBOM.FontSize = 7;
            currentBOM.BoxHeight = 50;
            currentBOM.BoxWidth = 120;
            currentBOM.LineColor = System.Drawing.Color.Black;   // System.Drawing.ColorTranslator.FromHtml("#BFBFC9");
            currentBOM.FontColor = System.Drawing.Color.Black;  //System.Drawing.ColorTranslator.FromHtml("#3B4164");
            System.Drawing.Image OC =
               System.Drawing.Image.FromStream(currentBOM.GenerateTree(boms[0].AssemblyID.ToString(),
                  System.Drawing.Imaging.ImageFormat.Bmp));

            string nameOfImage = Session.SessionID + "CurrentImage";
            //save in the cache, to be used by the page creating the image
            Cache.Insert(nameOfImage, OC, null, DateTime.MaxValue, TimeSpan.FromMinutes(1), CacheItemPriority.NotRemovable, null);
            //update the item image map
            //supply the image name by querystring
            ///////////impBOM.ImageUrl = "~/OrgChartImage.aspx?ID=" + nameOfImage;
            //remove all hotspots
            //////////////impBOM.HotSpots.Clear();
            //regenerate the hotspots.( for Postback)
            ////////////foreach (XmlNode oNode in currentBOM.xmlTree.SelectNodes("//Node"))
            ////////////{
            ////////////    RectangleHotSpot RectHS = new RectangleHotSpot();
            ////////////    RectHS.HotSpotMode = HotSpotMode.PostBack;
            ////////////    Rectangle currentRect = currentBOM.getRectangleFromNode(oNode);
            ////////////    RectHS.Top = currentRect.Top;
            ////////////    RectHS.Bottom = currentRect.Bottom;
            ////////////    RectHS.Left = currentRect.Left;
            ////////////    RectHS.Right = currentRect.Right;
            ////////////    RectHS.PostBackValue = oNode.Attributes["nodeID"].InnerText;
            ////////////    RectHS.AlternateText = oNode.Attributes["nodeDescription"].InnerText;
            ////////////    impBOM.HotSpots.Add(RectHS);
            ////////////    //SelectedEmployee = EmpRec.EmployeeData.EmployeeName;

            //}
        }


    }
}