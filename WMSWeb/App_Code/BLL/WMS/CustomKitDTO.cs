using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    /// <summary>
    /// Summary description for CustomKit
    /// </summary>
    public class CustomKit
    {
        public CustomKit()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public string ProdName { get; set; }
        public string ProdCode { get; set; }
        public long ProdSuppID { get; set; }
        public int Quantity { get; set; }
        public long TransID { get; set; }
        public long BomLotID { get; set; }
        public List<CustomKitItem> CustomKitItems { get; set; }
    }

    /// <summary>
    /// Summary description for CustomKitItem
    /// </summary>
    public class CustomKitItem
    {
        public CustomKitItem()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public long TransID { get; set; }
        public long BOMLotID { get; set; }
        public string LMID { get; set; }
        public string Status { get; set; }
        public string ComponentID { get; set; }
        public string ParentID { get; set; }
        public decimal Ratio { get; set; }
        public string Component { get; set; }
        public string Parent { get; set; }
        public decimal FGQty { get; set; }
        public decimal CQty { get; set; }
        public decimal InvQty { get; set; }
        public decimal InvQty1 { get; set; }
    }
}