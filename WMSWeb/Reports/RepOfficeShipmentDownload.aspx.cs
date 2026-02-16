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
    public partial class Shipments_RepOfficeShipmentDownload : AdminBasePage
    {
        #region Utility

        private QI.BLL.SOMS.SOMSWebService _qServer;
        private QI.BLL.SOMS.SOMSWebService WSShipment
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

        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            this.btnConfirm.Enabled = false;
            this.dgresult.Visible = false;
            this.lblmsg.Text = "";

            DataSet myds = new DataSet();

            if (this.txtOrderNo.Text == "" || this.txtReceiptNo.Text == "")
            {
                this.lblmsg.Text = "Please input Order No and Receipt No.";
                this.lblmsg.Visible = true;
                return;
            }

            myds = WSShipment.RepOffice_SearchDownloadShipment(txtOrderNo.Text.Trim(), txtReceiptNo.Text.Trim());

            if (myds.Tables.Count > 0)
            {
                if (myds.Tables[0].Rows.Count > 0)
                {
                    this.dgresult.DataSource = myds;
                    this.dgresult.DataBind();
                    this.btnConfirm.Enabled = true;
                    this.dgresult.Visible = true;
                }
                else
                {
                    this.lblmsg.Text = "No record found.";
                    this.lblmsg.Visible = true;
                }
            }
            else
            {
                this.lblmsg.Text = "No record found.";
                this.lblmsg.Visible = true;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void Reset()
        {
            this.txtOrderNo.Text = "";
            this.txtReceiptNo.Text = "";
            this.lblmsg.Text = "";
            this.btnConfirm.Enabled = false;
            this.dgresult.Visible = false;
        }

        protected void btnupdate_Click(object sender, EventArgs e)
        {
            int i = 0;
            CheckBox cb = new CheckBox();
            Boolean check = false;

            this.lblmsg.Text = "";

            try
            {
                DataSet dsResult = new DataSet();
                dsResult = WSShipment.RepOffice_DownloadShipmentRealTime(txtOrderNo.Text.Trim(), txtReceiptNo.Text.Trim());

                if (dsResult != null)
                {
                    dgresult.DataSource = dsResult;
                    dgresult.DataBind();

                    this.lblmsg.Text = "Download Successful.";
                    btnConfirm.Enabled = false;
                    return;
                }
                else
                {
                    this.lblmsg.Text = "Download Fail.";
                }

            }
            catch (Exception ex)
            {
                this.lblmsg.Text = "Error occurred.";
                this.lblmsg.Visible = true;
            }

        }
    }
}
