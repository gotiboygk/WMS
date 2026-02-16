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


public partial class Incoming_WordTemplate1 : QI.UI.Admin.AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ////////if (!Page.IsPostBack)
        ////////{
        ////////    HttpContext.Current.Response.Clear();
        ////////    Response.ContentType = "application/ms-word";

        ////////    using (StringWriter sw = new StringWriter())
        ////////    {
        ////////        using (HtmlTextWriter htw = new HtmlTextWriter(sw))
        ////////        {
        ////////            if (Request.QueryString["vikatakavi"] != null)
        ////////            {
        ////////                OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));

        ////////                if (orderline != null)
        ////////                {
        ////////                    try
        ////////                    {
        ////////                        Response.AppendHeader("Content-Disposition", "attachment; filename=" + orderline.ProductSupplimentBySubProductSupplimentID.ProductID + "_REPLENISHMENT.doc");
        ////////                        Literal1.Text = ((DateTime)orderline.OrderHeaderByOrderHeaderID.OrderDate).ToString("d");
        ////////                        Literal2.Text = orderline.OrderHeaderByOrderHeaderID.OrderNo;
        ////////                        Literal3.Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByWarehouseSupplimentID.DefaultLookUpText;
        ////////                        //lblRep2.Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByWarehouseSupplimentID.DefaultLookUpText;

        ////////                        Literal6.Text = orderline.SubQuantity.ToString();
        ////////                        Literal8.Text = orderline.SubQuantity.ToString();
        ////////                        Literal4.Text = orderline.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + orderline.ProductSupplimentBySubProductSupplimentID.ProductID + ")";
        ////////                        Literal7.Text = orderline.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + orderline.ProductSupplimentBySubProductSupplimentID.ProductID + ")";

        ////////                        Literal5.Text = ProductSuppliment.GetProductCurrentStock((Int64)orderline.ProductSupplimentID, this.CurrentWarehouseID, false).ToString();
        ////////                       // lblExistQty2.Text = ProductSuppliment.GetProductCurrentStock((Int64)orderline.ProductSupplimentID, this.CurrentWarehouseID, false).ToString();
        ////////                    }
        ////////                    catch
        ////////                    {
        ////////                    }
        ////////                }

                       

        ////////            }
                   
        ////////            //  render the table into the htmlwriter
        ////////            divWord.RenderControl(htw);

        ////////            //  render the htmlwriter into the response
        ////////            HttpContext.Current.Response.Write(sw.ToString());
        ////////            HttpContext.Current.Response.End();
        ////////        }
        ////////    }
        ////////}


        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.ClearContent();
        Response.ContentType = "application/ms-excel";
        Response.AppendHeader("Content-Disposition", "attachment; filename=Shipment.doc");
        Response.TransmitFile(Server.MapPath("~/Includes/Resources/Shipment.doc"));
        Response.End();
    }
}
