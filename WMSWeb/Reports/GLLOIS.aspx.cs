using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using QI.UI.Admin;
using QI.WS;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using QI;
using System.Threading;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.WMS;
using System.Data;

public partial class Reports_GLLOIS : AdminBasePage
{
    public int rowcounter { set; get; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["GLLID"] != null)
        {
            string trackingNo = Request.QueryString["GLLID"].ToString();

            
            DataSet finalResult = new DataSet();

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            var result = somsService.GenerateGLLTemplate(1, trackingNo, "", "", 0, Convert.ToInt32(this.CurrentWarehouseID));

            //foreach (var shipno in strShipno)
            //{
            //    var result = somsService.GetGLLForTemplate(1,"","",Convert.ToDecimal(strShipno),Convert.ToInt32(this.CurrentWarehouseID));
            //    finalResult.Merge(result);
            //}

            if (result == null || result.Tables.Count == 0 || result.Tables[0].Rows.Count == 0)
                return;

            rptList.DataSource = result;
            rptList.DataBind();

            this.ltlOISID.Text = result.Tables[0].Rows[0]["OISID"].ToString();
        }

    }

    public int GetRowCount()
    {
        rowcounter++;
        return rowcounter;
    }

}
