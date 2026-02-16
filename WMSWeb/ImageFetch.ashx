<%@ WebHandler Language="C#" Class="QI.ImageFetch" %>

using System;
using System.Web;
using QI.BLL.WMS;

namespace QI
{
    public class ImageFetch : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            //context.Response.ContentType = "image/jpeg";
            //context.Response.Cache.SetCacheability(HttpCacheability.Public);
            //context.Response.BufferOutput = false;

            //byte[] image = ProductSuppliment.GetProductImage(Convert.ToInt64(context.Request.QueryString["vikatakavi"]));

            //if (image == null)
            //{
            //    context.Response.ContentType = @"image/gif";
            //    context.Response.TransmitFile(context.Server.MapPath("~/Images") + "/nophoto.gif");
            //}
            //else
            //{
            //    context.Response.OutputStream.Write(image, 0, image.Length);
            //}

            if (System.IO.File.Exists(context.Server.MapPath("~/ProdImages/" + context.Request.QueryString["vikatakavi"].ToString() + ".gif")))
            {
                context.Response.TransmitFile("~/ProdImages/" + context.Request.QueryString["vikatakavi"].ToString() + ".gif");
            }
            else
                context.Response.TransmitFile(context.Server.MapPath("~/Images") + "/nophoto.gif");
            
            context.Response.End();
        }

        public bool IsReusable
        {
            get
            {
                return true;
            }
        }
    }
}