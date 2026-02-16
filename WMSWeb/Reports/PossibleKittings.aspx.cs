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
    public partial class Admin_WMS_SO : AdminBasePage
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
            }
            base.Page_Load(sender, e);
        }

        BOM.ListBOM boms = new BOM.ListBOM();
        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
             getBOMstructure();
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwInventoryCombo.Rows.Count > 0)
            {
                GridViewExportUtil.Export("Possible Kittings", gvwInventoryCombo);
            }
        }

        private void getBOMstructure()
        {
            if (ddlProductName.SelectedValue != "")
            {
                boms = BOM.GetBOMsAssemblyID(Convert.ToInt64(ddlProductName.SelectedValue));
                if (boms.Count > 0)
                {
                    
                    gvwInventoryCombo.DataSource = boms;
                    gvwInventoryCombo.DataBind();
                    impBOM.Visible = true;
                    GenerateChart();
                }
                else
                {
                    impBOM.Visible = false;
                    gvwInventoryCombo.DataBind();                   
                }
                
            }
            else
            {
                impBOM.Visible = false;
            }

            
        }

        int MinQty = Int32.MaxValue;
        int kitted = 0;
        protected void gvwInventoryCombo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Int64 productid = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "ProductID"));
                int CurrentQty = Inventory.GetCurrentAvailableProductStock(productid, this.CurrentWarehouseID, false);

                if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty")) > CurrentQty)
                    e.Row.ForeColor = System.Drawing.Color.Red;

                kitted = CurrentQty / Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RootQty"));
                if (kitted < MinQty)
                    MinQty = kitted;

                e.Row.Cells[6].Text = CurrentQty.ToString();
                e.Row.Cells[7].Text = kitted.ToString();
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {

                if (MinQty == 0)
                    lblMsg.Text = "Insufficient component quantity. You can not kit the finished good with the following combinations.";
                else
                    lblMsg.Text = "Maximum " + MinQty.ToString() + " items to be kitted.";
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
                Result.AddTreeDataTableRow(bom.ProductID.ToString(), bom.AssemblyID.ToString(), bom.ProductSupplimentByProductID.DefaultLookUpText + "(Qty:" + bom.Qty.ToString() + ")", "Root Qty :" + bom.RootQty.ToString());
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

            string nameOfImage = Session.SessionID + "CurrentImage";
            Cache.Remove(nameOfImage);
            
            System.Drawing.Image OC =
               System.Drawing.Image.FromStream(currentBOM.GenerateTree(boms[0].AssemblyID.ToString(),
                  System.Drawing.Imaging.ImageFormat.Bmp));

           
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

    }
}