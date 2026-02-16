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
    public partial class Admin_WMS_PO_line : AdminBasePage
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

                Session["AddKitting"] = null;

                if (Request.QueryString["edit"] != null)
                {
                    if (Request.QueryString["edit"].ToString() != "")
                    {
                        BOM.ListBOM polist = null;
                        if (Session["KittingList"] == null)
                            Session["KittingList"] = new BOM.ListBOM();
                        else
                            polist = (BOM.ListBOM)Session["KittingList"];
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
                            getBOMstructure();
                            gvwInventoryCombo.DataSource = bom.ChildBOM;


                            BOM.ListBOM tempBOM = new BOM.ListBOM();
                            foreach (BOM bom1 in bom.ChildBOM)
                            {
                                ListItem lt1 = ddlProductCode1.Items.FindByValue(bom1.ProductID.ToString());
                                ListItem lt2 = ddlProductName1.Items.FindByValue(bom1.ProductID.ToString());

                                ddlProductCode1.Items.Remove(lt1);
                                ddlProductName1.Items.Remove(lt2);
                                tempBOM.Add(bom1.Clone());
                            }
                            Session["AddKitting"] = tempBOM;
                        }
                    }
                }
                gvwInventoryCombo.DataBind();
            }            
        }
     
        BOM.ListBOM boms = new BOM.ListBOM();
        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["AddKitting"] = null;
            getBOMstructure();
        }

        private void getBOMstructure()
        {
            lblMsg.Text = "";
            if(ddlProductName.SelectedValue !="")
            {               
               boms = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
               if(boms.Count>0)
               {
                   tblBOM.Visible=true;

                   ddlProductCode1.Items.Clear();
                   ddlProductName1.Items.Clear();
                   ddlProductName1.Items.Add(new ListItem("Search Products(By Name)", ""));
                   ddlProductCode1.Items.Add(new ListItem("Search Products(By Code)", ""));
                   foreach(BOM bom in boms)
                   {
                       ddlProductName1.Items.Add(new ListItem(bom.ProductSupplimentByProductID.ProductName + " (Level:" + bom.Level.ToString() + ", Required Qty:" + bom.RootQty.ToString() +")", bom.ProductSupplimentByProductID.ProductSupplimentID.ToString()));
                       ddlProductCode1.Items.Add(new ListItem(bom.ProductSupplimentByProductID.ProductID + " (Level:" + bom.Level.ToString() + ", Required Qty:" + bom.RootQty.ToString() + ")", bom.ProductSupplimentByProductID.ProductSupplimentID.ToString()));
                   }
                   GenerateChart();
               }
               else
               {
                   ddlProductName1.Items.Clear();
                   ddlProductCode1.Items.Clear();
                   Session["AddKitting"] = null;
                   gvwInventoryCombo.DataBind();
                   tblBOM.Visible=false;
                   lblMsg.Text = "Kitting proccess can not be allowed for this product. Product should have Components to kit the product.";
               }
               gvwInventoryCombo.DataBind();
            }
            else
            {
                tblBOM.Visible=false;
            }

            impBOM.Visible = tblBOM.Visible;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

            if (ddlProductName.SelectedValue != "")
            {
                lblMsg.Text = "";
                boms = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
                if (ddlProductName1.SelectedValue != "")
                {
                    BOM.ListBOM bomlist = null;
                    if (Session["AddKitting"] == null)
                        bomlist = new BOM.ListBOM();
                    else
                        bomlist = (BOM.ListBOM)Session["AddKitting"];

                    foreach (BOM bom in boms)
                    {
                        if (ddlProductName1.SelectedValue == bom.ProductID.ToString())
                        {
                            bomlist.Add(bom);
                        }
                    }
                    Session["AddKitting"] = bomlist;
                    gvwInventoryCombo.DataSource = bomlist;
                    gvwInventoryCombo.DataBind();
                    ddlProductName1.Items.RemoveAt(ddlProductName1.SelectedIndex);
                    ddlProductCode1.Items.RemoveAt(ddlProductCode1.SelectedIndex);
                }
                GenerateChart();

            }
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
                hdnQtyMax.Value = MinQty.ToString();
                if(MinQty==0)
                    lblMsg.Text = "Insufficient component quantity. You can not kit the finished good with the following combinations.";                
                else
                    lblMsg.Text = "Maximum " + MinQty.ToString() + " items to be kitted.";                
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
             bool result = true;
            BOM.ListBOM bomlist = null;
            if (Session["AddKitting"] != null)
            {
                 boms = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
                 if (boms.Count > 0)
                 {
                     bomlist = (BOM.ListBOM)Session["AddKitting"];
                    
                     result = validateBOM(bomlist, boms, Convert.ToInt64(ddlProductName.SelectedValue), 1);
                     
                     if (result)
                     {
                         // validate any extra products are inluded.
                         foreach (BOM bom in bomlist)
                         {
                             if (bom.Path != "1")                             
                                 result = false;                             
                               bom.Path = "0";
                         }
                         if (!result)
                             PopupMsg("Extra products included. Please check with BOM.");
                         if (result)
                         {
                             if (Convert.ToInt32(txtComboQty.Text) == 0)
                             {
                                 result = false;
                                 PopupMsg("Kitting quantity should not be Zero.");
                             }
                             else if (Convert.ToInt32(hdnQtyMax.Value) < Convert.ToInt32(txtComboQty.Text))
                             {
                                 result = false;
                                 if(Convert.ToInt32(hdnQtyMax.Value)==0)
                                     PopupMsg("Insufficient inventory, You can not kit this product.");
                                 else
                                     PopupMsg("Insufficient inventory. Maximun " + hdnQtyMax.Value + " items to be kitted.");
                             }                             
                         }
                         
                     }
                     else
                     {
                         foreach (BOM bom in bomlist)
                         {
                             if (bom.Path == "1")
                                bom.Path = "0"; 
                         }
                         this.PopupMsg("please follow BOM structure.");
                     }
                     GenerateChart();
                 }
            }

            if (result)
            {
                 if (ddlProductName.SelectedValue != "")
                 {
                     /// adding Master PO list
                     BOM.ListBOM polist = null;
                     if (Session["KittingList"] == null)
                         Session["KittingList"] = new BOM.ListBOM();
                     else
                         polist = (BOM.ListBOM)Session["KittingList"];
                                          
                     if (Session["AddKitting"] == null)
                     {
                         PopupMsg("Kitting proccess can not be allowed for this product. Product should have Components to kit the product.");
                         #region code for individual products, but kitting not allowed for the Individual products.
                         //if (ddlProductName1.Items.Count == 0)
                         //{
                         //    if (Request.QueryString["edit"] != null)
                         //    {
                         //        if (Request.QueryString["edit"].ToString() != "")
                         //        {
                         //            polist.RemoveAt(Convert.ToInt32(Request.QueryString["edit"].ToString()));
                         //        }
                         //    }
                         //    polist.Add(new BOM(Convert.ToInt64(ddlProductName.SelectedValue), null, Convert.ToInt32(txtComboQty.Text), 1, 0, ""));

                         //    Session["KittingList"] = polist;
                         //    Session["AddKitting"] = null;
                         //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Refresh');parent.CloseParentModelPopup();", true);
                          
                         //}
                         //else
                         //{
                         //    PopupMsg("Please add BOM details before you add product to PO.");
                         //    boms = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
                         //    GenerateChart();
                         //}

                         #endregion
                     }
                     else
                     {
                         BOM poitem = new BOM(Convert.ToInt64(ddlProductName.SelectedValue), null, Convert.ToInt32(txtComboQty.Text), 1, 0, "", null);
                       if(bomlist.Count>0)
                           poitem.ChildBOM = bomlist;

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
                         Session["KittingList"] = polist;
                         Session["AddKitting"] = null;  
                         ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Refresh');parent.CloseParentModelPopup();", true);
                     }
                 }
                 else
                 {
                     PopupMsg("Please select the product to be added to the PO.");
                 }
            }
            
        }
       
        int MaxBOMLevel = -1;
        private bool validateBOM(BOM.ListBOM addedList, BOM.ListBOM Boms, Int64 ParentID, int level)
        {
            if (MaxBOMLevel == -1)
                MaxBOMLevel = BOM.GetMaxBOMLevelByAssemblyID(ParentID);

            if (MaxBOMLevel < level)
                return false;

            bool isValidCombo = false;
            foreach (BOM bom in Boms)
            {
                if (bom.AssemblyID == ParentID && bom.Level == level)
                {
                    bool isProdExist = false;
                    for (int k = 0; k < addedList.Count; k++)
                    {
                        if (addedList[k].Path != "1")
                        {                            
                            if (addedList[k].ProductID == bom.ProductID)
                            {
                                isValidCombo = true;
                                isProdExist = true;
                                addedList[k].Path = "1";
                                k = addedList.Count;
                            }
                        }
                    }

                    if (isProdExist)
                       isValidCombo = true;

                    if (!isProdExist)
                    {
                        isValidCombo = validateBOM(addedList, Boms, bom.ProductID, level + 1);
                    }
                   
                    if (!isValidCombo)
                    {
                        break;
                    }
                }
            }

            return isValidCombo;
        }


        protected void gvwInventoryCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            BOM.ListBOM bomlist = null;
            if (Session["AddKitting"] == null)
                bomlist = new BOM.ListBOM();
            else
                bomlist = (BOM.ListBOM)Session["AddKitting"];

            BOM bom = bomlist[gvwInventoryCombo.SelectedIndex];
            ddlProductName1.Items.Add(new ListItem(bom.ProductSupplimentByProductID.ProductName + " (Level:" + bom.Level.ToString() + ", Required Qty:" + bom.RootQty.ToString() + ")", bom.ProductSupplimentByProductID.ProductSupplimentID.ToString()));
            ddlProductCode1.Items.Add(new ListItem(bom.ProductSupplimentByProductID.ProductID + " (Level:" + bom.Level.ToString() + ", Required Qty:" + bom.RootQty.ToString() + ")", bom.ProductSupplimentByProductID.ProductSupplimentID.ToString()));

            bomlist.RemoveAt(gvwInventoryCombo.SelectedIndex);
            
            gvwInventoryCombo.DataSource = bomlist;
            gvwInventoryCombo.DataBind();
            gvwInventoryCombo.SelectedIndex = -1;
            boms = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
            GenerateChart();
            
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
                Result.AddTreeDataTableRow(bom.ProductID.ToString(), bom.AssemblyID.ToString(), bom.ProductSupplimentByProductID.DefaultLookUpText + "(Qty:" + bom.Qty.ToString() + ")", "Root Qty :" +  bom.RootQty.ToString() );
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
            impBOM.ImageUrl = "~/OrgChartImage.aspx?ID=" + nameOfImage;
            //remove all hotspots
            impBOM.HotSpots.Clear();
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