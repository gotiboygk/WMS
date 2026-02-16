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
using System.IO;
using QI.BLL.Inventory;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_ProductSuppliment_New : AdminBasePage
    {
        string msg = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                pImage.Visible = false;
                //if (Request.QueryString["vikatakavi"] != null)
                //{
                //    pImage.ImageUrl = @"~\ImageFetch.ashx?vikatakavi=" + Request.QueryString["vikatakavi"].ToString();

                //    ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                //    if (product != null)
                //    {
                //        btnDownloadAttach1.Visible = !String.IsNullOrEmpty(product.Attachment1);
                //        btnDownloadAttach2.Visible = !String.IsNullOrEmpty(product.Attachment2);
                //    }
                //}
            }
            base.Page_Load(sender, e);
        }

        protected void objProductSuppliment_Inserted(object sender, System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs e)
        {
            if (this.IsValid)
            {
                Response.Redirect("~/Admin/ProductSuppliment/Default.aspx?flag=2", true);
            }
        }

        protected void dtvProductSuppliment_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                Response.Redirect("~/Admin/ProductSuppliment/Default.aspx", true);
            }
        }


        private bool UploadImage(long ProductID, FileUpload filUpload)
        {
            bool ret = false;

            // If file field isn’t empty
            if (filUpload.PostedFile != null)
            {
                try
                {
                    // Check file size (mustn’t be 0)
                    HttpPostedFile myFile = filUpload.PostedFile;
                    int nFileLen = myFile.ContentLength;
                    if (nFileLen == 0)
                    {
                        msg = "There wasn't any file uploaded.";
                        return false;
                    }

                    string sFileExtension = Path.GetExtension(myFile.FileName).ToLower();

                    // Check file extension (must be JPG)
                    if (!CheckExtension(sFileExtension))
                    {
                        msg = "Invalid Image file extension";
                        return false;
                    }

                    if (System.IO.File.Exists(Server.MapPath("~/ProdImages/" + ProductID.ToString() + ".gif")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/ProdImages/" + ProductID.ToString() + ".gif"));
                    }

                    // Read file into a data stream
                    //byte[] myData = new Byte[nFileLen];
                    // myFile.InputStream.Read(myData, 0, nFileLen);

                    // Save the stream to disk
                    System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(myFile.InputStream);
                    bmp.Save(Server.MapPath("~/ProdImages/" + ProductID.ToString() + ".gif"), System.Drawing.Imaging.ImageFormat.Gif);
                    //System.IO.FileStream newFile = new System.IO.FileStream(Server.MapPath("~/ProdImages/" + ProductID.ToString() + "Image"), System.IO.FileMode.Create);
                    //newFile.Write(myData, 0, myData.Length);
                    //newFile.Close();

                    //ret = ProductSuppliment.UploadProductImage(ProductID, myData);
                    return true;
                }
                catch
                {
                }
            }

            return ret;
        }

        private bool CheckExtension(string extension)
        {
            extension = extension.ToLower();
            bool result = false;

            switch (extension)
            {
                case ".jpg":
                    result = true;
                    break;
                case ".jpeg":
                    result = true;
                    break;
                case ".jpe":
                    result = true;
                    break;
                case ".gif":
                    result = true;
                    break;
                case ".png":
                    result = true;
                    break;

                default:
                    result = false;
                    break;
            }

            return result;
        }


        protected void dtvProductSuppliment_ItemInserting(object sender, DetailsViewInsertEventArgs e)
        {
            foreach (DetailsViewRow dr in dtvProductSuppliment.Rows)
            {
                objProductSuppliment.InsertParameters["productID"].DefaultValue = ((TextBox)dr.FindControl("txtProductID")).Text.Trim();
                if (!Product.IsProductCodeAvailable(((TextBox)dr.FindControl("txtProductID")).Text.Trim()))
                {
                    e.Cancel = true;
                    lblMsg.Text = "Product code exists already.";
                    return;
                }
                
                objProductSuppliment.InsertParameters["productDesc"].DefaultValue = ((TextBox)dr.FindControl("txtProductDesc")).Text.Trim();
                objProductSuppliment.InsertParameters["categoryID"].DefaultValue = ((DropDownList)dr.FindControl("ddlEditCategoryCategoryIDList")).SelectedValue;
                objProductSuppliment.InsertParameters["productTypeID"].DefaultValue = ((DropDownList)dr.FindControl("ddlEditProductTypeProductTypeIDList")).SelectedValue;
                objProductSuppliment.InsertParameters["classID"].DefaultValue = ((DropDownList)dr.FindControl("ddlEditClassOfGoodClassIDList")).SelectedValue;
                objProductSuppliment.InsertParameters["uOM"].DefaultValue = ((DropDownList)dr.FindControl("ddlEditUnitOfMeasureUOMList")).SelectedValue;
                objProductSuppliment.InsertParameters["sUOM1"].DefaultValue = ((DropDownList)dr.FindControl("ddlEditUnitOfMeasureSUOM1List")).SelectedValue;
                objProductSuppliment.InsertParameters["factor1"].DefaultValue = ((TextBox)dr.FindControl("txtFactor1")).Text.Trim();
                objProductSuppliment.InsertParameters["sUOM2"].DefaultValue = ((DropDownList)dr.FindControl("ddlEditUnitOfMeasureSUOM2List")).SelectedValue;
                objProductSuppliment.InsertParameters["factor2"].DefaultValue = ((TextBox)dr.FindControl("txtFactor2")).Text.Trim();
                objProductSuppliment.InsertParameters["sUOM3"].DefaultValue = ((DropDownList)dr.FindControl("ddlEditUnitOfMeasureSUOM3List")).SelectedValue;
                objProductSuppliment.InsertParameters["factor3"].DefaultValue = ((TextBox)dr.FindControl("txtFactor3")).Text.Trim();
                objProductSuppliment.InsertParameters["height"].DefaultValue = ((TextBox)dr.FindControl("txtHeight")).Text.Trim();
                objProductSuppliment.InsertParameters["width"].DefaultValue = ((TextBox)dr.FindControl("txtWidth")).Text.Trim();
                objProductSuppliment.InsertParameters["length"].DefaultValue = ((TextBox)dr.FindControl("txtLength")).Text.Trim();
                objProductSuppliment.InsertParameters["grossWeight"].DefaultValue = ((TextBox)dr.FindControl("txtGrossWeight")).Text.Trim();
                objProductSuppliment.InsertParameters["grossWeight1"].DefaultValue = ((TextBox)dr.FindControl("txtGrossWeight1")).Text.Trim();
                objProductSuppliment.InsertParameters["grossWeight2"].DefaultValue = ((TextBox)dr.FindControl("txtGrossWeight2")).Text.Trim();
                objProductSuppliment.InsertParameters["grossWeight3"].DefaultValue = ((TextBox)dr.FindControl("txtGrossWeight3")).Text.Trim();
                objProductSuppliment.InsertParameters["price"].DefaultValue = ((TextBox)dr.FindControl("txtPrice")).Text.Trim();
                objProductSuppliment.InsertParameters["price1"].DefaultValue = ((TextBox)dr.FindControl("txtPrice1")).Text.Trim();
                objProductSuppliment.InsertParameters["price2"].DefaultValue = ((TextBox)dr.FindControl("txtPrice2")).Text.Trim();
                objProductSuppliment.InsertParameters["price3"].DefaultValue = ((TextBox)dr.FindControl("txtPrice3")).Text.Trim();
                objProductSuppliment.InsertParameters["price4"].DefaultValue = ((TextBox)dr.FindControl("txtPrice4")).Text.Trim();
                objProductSuppliment.InsertParameters["price5"].DefaultValue = ((TextBox)dr.FindControl("txtPrice5")).Text.Trim();
                objProductSuppliment.InsertParameters["movementType"].DefaultValue = ((DropDownList)dr.FindControl("ddlMovemnetType")).SelectedValue;
                objProductSuppliment.InsertParameters["cycleCountDays"].DefaultValue = ((TextBox)dr.FindControl("txtCycleCount")).Text.Trim();
                objProductSuppliment.InsertParameters["attachment2"].DefaultValue = ((HiddenField)dr.FindControl("hdnAttachment")).Value;
                objProductSuppliment.InsertParameters["attachment1"].DefaultValue = ((HiddenField)dr.FindControl("hdnAttachment1")).Value;
                objProductSuppliment.InsertParameters["countryOfOrigin"].DefaultValue = ((DropDownList)dr.FindControl("ddlEditValidCountryCountryOfOriginList")).SelectedValue;
                objProductSuppliment.InsertParameters["tariff"].DefaultValue = ((TextBox)dr.FindControl("txtTariff")).Text.Trim();
                objProductSuppliment.InsertParameters["chelanNo"].DefaultValue = ((TextBox)dr.FindControl("txtChelanNo")).Text.Trim();
                objProductSuppliment.InsertParameters["productImage"].DefaultValue = null;
                               
                
                objProductSuppliment.Insert();
            }
        }

        protected void dtvProductSuppliment_ItemInserted(object sender, DetailsViewInsertedEventArgs e)
        {
            bool result = true;
            //FileUpload fu = (FileUpload)dtvProductSuppliment.FindControl("fuImageupload");
            //if (!String.IsNullOrEmpty(fu.FileName) && fu.PostedFile != null)
            //    result = UploadImage(Convert.ToInt64(Request.QueryString["vikatakavi"]), fu);

            if (result)
                Response.Redirect("~/Admin/ProductSuppliment/Default.aspx", true);
            else
                this.PopupMsg(msg);
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Admin/ProductSuppliment/", true);
        }

        protected void btnUploadImage_Click(object sender, EventArgs e)
        {
            bool result = true;
            if (!String.IsNullOrEmpty(fuImageupload.FileName) && fuImageupload.PostedFile != null)
                result = UploadImage(Convert.ToInt64(Request.QueryString["vikatakavi"]), fuImageupload);

            if (result)
            {
                pImage.ImageUrl = @"~\ImageFetch.ashx?vikatakavi=" + Request.QueryString["vikatakavi"].ToString();
                pImage.Visible = true;
            }
        }

        


        private bool AttchmentUpload(FileUpload filUpload, string refFileName, string oldfilename, out string outFileName)
        {

            long ProductID = Convert.ToInt64(Request.QueryString["vikatakavi"].ToString());
            bool ret = false;

            outFileName = "";

            // If file field isn’t empty
            if (filUpload.PostedFile != null)
            {
                try
                {
                    // Check file size (mustn’t be 0)
                    HttpPostedFile myFile = filUpload.PostedFile;
                    int nFileLen = myFile.ContentLength;
                    if (nFileLen == 0)
                    {
                        msg = "There wasn't any file uploaded.";
                        return false;
                    }

                    string sFileExtension = Path.GetExtension(myFile.FileName).ToLower();

                    // Check file extension (must be JPG)
                    if (!CheckAttachmentExtension(sFileExtension))
                    {
                        msg = "Invalid Image file extension";
                        return false;
                    }

                    string sFilename = ProductID.ToString() + refFileName + sFileExtension;

                    if (oldfilename != "")
                    {
                        System.IO.File.Delete(Server.MapPath("~/Attachments/" + oldfilename));
                    }

                    // Read file into a data stream
                    byte[] myData = new Byte[nFileLen];
                    myFile.InputStream.Read(myData, 0, nFileLen);

                    //Save the stream to disk
                    System.IO.FileStream newFile = new System.IO.FileStream(Server.MapPath("~/Attachments/" + sFilename), System.IO.FileMode.Create);
                    newFile.Write(myData, 0, myData.Length);
                    newFile.Close();

                    outFileName = sFilename;
                    ret = true;
                }
                catch
                {
                    ret = false;
                }
            }

            return ret;
        }

        private bool CheckAttachmentExtension(string extension)
        {
            extension = extension.ToLower();
            bool result = false;

            switch (extension)
            {
                case ".txt":
                    result = true;
                    break;
                case ".doc":
                    result = true;
                    break;
                case ".docx":
                    result = true;
                    break;
                case ".pdf":
                    result = true;
                    break;
                case ".xls":
                    result = true;
                    break;
                case ".xlsx":
                    result = true;
                    break;

                default:
                    result = false;
                    break;
            }

            return result;
        }

        protected void btnAttch1_Click(object sender, EventArgs e)
        {
            if (fuAttachment1.HasFile)
            {
                string fileAttach1 = "";
                ProductSuppliment prodSuppl = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                string oldfile1 = "";
                if (!String.IsNullOrEmpty(prodSuppl.Attachment1))
                {
                    oldfile1 = prodSuppl.Attachment1;
                }

                if (AttchmentUpload(fuAttachment1, "Attachment_1", oldfile1, out fileAttach1))
                {
                    prodSuppl.Attachment1 = fileAttach1;
                    ProductSuppliment.UpdateProductSuppliment(prodSuppl);

                    btnDownloadAttach1.Visible = !String.IsNullOrEmpty(prodSuppl.Attachment1);
                }
            }
        }

        protected void btnDownloadAttach1_Click(object sender, EventArgs e)
        {

            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
            if (product != null)
            {
                if (!String.IsNullOrEmpty(product.Attachment1))
                {
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + product.Attachment1.Replace(product.ProductSupplimentID.ToString(), product.ProductID + "_"));
                    Response.TransmitFile(Server.MapPath("~/Attachments/" + product.Attachment1));
                    Response.End();
                }
            }

        }

        protected void btnDownloadAttach2_Click(object sender, EventArgs e)
        {
            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
            if (product != null)
            {
                if (!String.IsNullOrEmpty(product.Attachment2))
                {
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + product.Attachment2.Replace(product.ProductSupplimentID.ToString(), product.ProductID + "_"));
                    Response.TransmitFile(Server.MapPath("~/Attachments/" + product.Attachment2));
                    Response.End();
                }
            }
        }

        protected void btnAttch2_Click(object sender, EventArgs e)
        {
            if (fuAttachment2.HasFile)
            {
                string fileAttach1 = "";
                ProductSuppliment prodSuppl = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                string oldfile1 = "";
                if (!String.IsNullOrEmpty(prodSuppl.Attachment2))
                {
                    oldfile1 = prodSuppl.Attachment2;
                }

                if (AttchmentUpload(fuAttachment2, "Attachment_2", oldfile1, out fileAttach1))
                {
                    prodSuppl.Attachment2 = fileAttach1;
                    ProductSuppliment.UpdateProductSuppliment(prodSuppl);
                    btnDownloadAttach2.Visible = !String.IsNullOrEmpty(prodSuppl.Attachment2);
                }
            }
        }
    }
}