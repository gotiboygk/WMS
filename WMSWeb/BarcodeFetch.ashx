<%@ WebHandler Language="C#" Class="BarcodeFetch" %>

using System;
using System.Web;
using System.Drawing;
using System.Drawing.Imaging;


public class BarcodeFetch : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {

        // Get the Requested code to be created.
        string Code = context.Request["vikatakavi"].ToString();
        
        BarcodeLib.Barcode b = new BarcodeLib.Barcode();
        b.RawData = Code;

        BarcodeLib.TYPE type = BarcodeLib.TYPE.UNSPECIFIED;
        type = BarcodeLib.TYPE.CODE39Extended;
        
        try
        {
            if (type != BarcodeLib.TYPE.UNSPECIFIED)
            {
                Image img = b.Encode(type, System.Drawing.Color.Black, System.Drawing.Color.White);
                //generate the label with the data below the image
                try
                {
                    img = b.Generate_Labels(img);
                }//try
                catch { }
            }
        }
        catch { }

        BarcodeLib.SaveTypes savetype = BarcodeLib.SaveTypes.JPG;
        context.Response.ContentType = "image/jpeg";
        b.SaveImage(context.Response.OutputStream, savetype);

    }
 
    public bool IsReusable {
        get {
            return true;
        }
    }

}