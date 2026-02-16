using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using QI;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Shipments_ShipmentHistory : AdminBasePage
    {
        #region Utility

        private QI.BLL.SOMS.SOMSWebService _qServer;
        private QI.BLL.SOMS.SOMSWebService SOMSWebService
        {
            get
            {
                if (_qServer == null)
                {
                    _qServer = new QI.BLL.SOMS.SOMSWebService();
                    _qServer.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                    _qServer.SetPolicy("ClientPolicy");
                    _qServer.Timeout = 5 * 60 * 1000;
                }
                return _qServer;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["MyShipNo"] = Request.QueryString["MyShipNo"].ToString();

            if (Session["MyShipNo"] == "")
                Response.Write("alert('You have not choose a shipment yet!')");
            else
            {
                DataSet dsResult = new DataSet();
                dsResult = SOMSWebService.GetShipLogByShipNo(decimal.Parse(Session["MyShipNo"].ToString()));

                if (dsResult.Tables[0].Rows.Count > 0)
                {
                    this.gvResult.DataSource = dsResult;
                    this.gvResult.DataBind();
                }
                else
                    Response.Write("alert('No Record Found!')");
            }
            
        }
    }
}
