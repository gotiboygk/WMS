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

/// <summary>
/// Summary description for ProductXML
/// </summary>
public class ProductXML
{
    public long ProductSupplimentID { get; set; }
    public string ProductID { get; set; }
    public string ProductDesc { get; set; }
}
