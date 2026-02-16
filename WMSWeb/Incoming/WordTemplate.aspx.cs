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
using System.IO;

public partial class Incoming_WordTemplate : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-word";

            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                {
                    if (Request.QueryString["vikatakavi"] != null)
                    {
                        OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));

                        lbldate.Text = DateTime.Now.ToString("d");
                        lblInspectiondate.Text = DateTime.Now.ToString("d");

                        if (orderline != null)
                        {
                            try
                            {
                                Response.AppendHeader("Content-Disposition", "attachment; filename=" + orderline.ProductSupplimentBySubProductSupplimentID.ProductID + "_QC.doc");
                                lblCode.Text = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                                lblName.Text = orderline.ProductSupplimentBySubProductSupplimentID.ProductName;

                                lblReceivedQty.Text = orderline.OrderLineByParentID.SubQuantity.ToString();
                                lblInspection.Text = orderline.SubQuantity.ToString();

                                lblSupplier.Text = orderline.OrderLineByParentID.OrderHeaderByOrderHeaderID.SupplierBySupplierID.DefaultLookUpText;
                                lblPONo.Text = orderline.OrderLineByParentID.OrderHeaderByOrderHeaderID.QNDBOrderNo;
                                lblPOdate.Text = orderline.OrderLineByParentID.OrderHeaderByOrderHeaderID.OrderDate.ToString();
                                lblPOQty.Text = orderline.OrderLineByParentID.OrderLineByParentID.SubQuantity.ToString();
                                lblTransID.Text = orderline.OrderHeaderByOrderHeaderID.OrderNo;
                            }
                            catch
                            {
                            }
                        }

                       

                    }
                   
                    //  render the table into the htmlwriter
                    divWord.RenderControl(htw);

                    //  render the htmlwriter into the response
                    HttpContext.Current.Response.Write(sw.ToString());
                    HttpContext.Current.Response.End();
                }
            }
        }
    }
}
