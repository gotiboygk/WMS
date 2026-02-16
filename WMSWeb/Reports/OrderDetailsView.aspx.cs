using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Reports_OrderDetailsView : AdminBasePage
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
            try
            {
                //var SOMSWebService = new SOMSWebService_Mandy.SOMSWebService();

                //Session["rptOrderNo"] = Session["rptOrderNo"].ToString().Replace("'", "`");
                Session["rptOrderNo"] = Request.QueryString["OrderNum"];
                Session["rptItemNo"] = Request.QueryString["ItemNo"];

                DataSet gvOrder_Result = new DataSet();
                gvOrder_Result = SOMSWebService.GetOrderDetails(Session["rptOrderNo"].ToString());

                gvOrder.DataSource = gvOrder_Result;
                gvOrder.DataBind();
                gvOrder.Visible = true;

                DataSet gvPaymentDetails_Result = new DataSet();
                gvPaymentDetails_Result = SOMSWebService.GetPaymentDetails(Session["rptOrderNo"].ToString(), Convert.ToInt32(Session["rptItemNo"]));

                gvPaymentDetails.DataSource = gvPaymentDetails_Result;
                gvPaymentDetails.DataBind();
                gvOrder.Visible = true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void Menu1_MenuItemClick(object sender, System.Web.UI.WebControls.MenuEventArgs e)
        {
            //this.MultiView1.ActiveViewIndex = Int32.Parse(e.Item.Value);
        }
    }
}
