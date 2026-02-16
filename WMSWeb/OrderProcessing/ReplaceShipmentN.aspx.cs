//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Linq;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Transactions;
using System.Text;
using QI.BLL.WMS;
using QI.WS;
using QI;
using Microsoft.Web.Services3.Security.Tokens;
using System.Web.Script.Services;

namespace QI.UI.Admin
{
    public partial class Shipment_returns_Incoming : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnConfirm.Visible = this.IsInRole(Modules.ReplaceShipment, AccessLevel.WriteAccess);
            lblMsg.Text = "";

            if (!Page.IsPostBack)
            {
            }
            base.Page_Load(sender, e);

            aceProduct.ServiceMethod = "wsGetProdList";
        }
        
        /// <summary>
        /// Page method for getting product list
        /// </summary>
        /// <param name="prefixText">User wording</param>
        /// <param name="count">Number of wording to fire the event</param>
        /// <returns>a result return by the webservice wsGetProdList</returns>
        [System.Web.Services.WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string[] wsGetProdList(string prefixText, int count)
        {
            var service = new QI.BLL.Inventory.WMSQNDBService();
            service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            service.SetPolicy("ClientPolicy");
            return service.wsGetProdList(prefixText, count);
        }

        protected long GetddlProductsSelectedValue() 
        {
            var txtValue = txtProduct.Text.Trim();
            var proCode = txtValue.Length >= 10 ? txtValue.Substring(0, 10) : string.Empty;
            var proSuppliment = WMSServiceProxy.GetProductSupplimentByCode(proCode);
            var proSupplimentID = proSuppliment == null ? 0 : proSuppliment.ProductSupplimentID;
            return proSupplimentID;
        }        

        protected void gvwOrderHeader_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.DataItem != null)
                {
                    OrderHeader order = (OrderHeader)e.Row.DataItem as OrderHeader;
                    GridView gdv = (GridView)e.Row.FindControl("gvwOrderLine");
                    gdv.DataSource = order.OrderLinesByOrderHeaderID;
                    gdv.DataBind();
                }
            }            
        }


        protected void btnGo_Click(object sender, EventArgs e)
        {
            var proSuppliment = GetddlProductsSelectedValue();

            if (txtPONo.Text.Trim() != "" && proSuppliment != 0)
            {
                ReplaceShipmentSearchParameters parameters = new ReplaceShipmentSearchParameters();

                parameters.ShipNo = txtPONo.Text.Trim();
                parameters.WareHouseID = this.CurrentWarehouseID;
                parameters.ProductSupplimentID = proSuppliment;
                parameters.LoggedinUserID = Globals.LoggedinUserID().Value;
                parameters.ISMCheck = chkISM.Checked;
                parameters.IsAllowMultiWareHouse = ConfigurationManager.AppSettings["IsAllowMultiWarehouse"].ToString();
                parameters.IsError = true;
                parameters.ProductCode = txtProduct.Text.Trim().Length >= 10 ? txtProduct.Text.Trim().Substring(0, 10) : string.Empty; 

                OrderLine orderline = WMSServiceProxy.OrderProcReplaceShipmentSearch(ref parameters);

                if (orderline != null)
                {
                    OrderHeader.ListOrderHeader orders = new OrderHeader.ListOrderHeader();
                    OrderHeader orderheader = orderline.OrderHeaderByOrderHeaderID;
                    OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
                    orderlines.Add(orderline);
                    orderheader.OrderLinesByOrderHeaderID = orderlines;
                    orders.Add(orderheader);

                    gvwOrderHeader.DataSource = orders;
                    gvwOrderHeader.DataBind();
                    divPanel.Visible = true;
                }
                else
                {
                    divPanel.Visible = false;
                    gvwOrderHeader.DataSource = null;
                    gvwOrderHeader.DataBind();
                    if (parameters.IsError)
                        PopupMsg("Shipment #" + txtPONo.Text + " not available / Delivered.");
                    else
                        PopupMsg(parameters.ErrorMessage);

                }
            }
            else 
            {
                PopupMsg("Please enter valid ShipNo / ProductName.");
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isSuccess = false;
            decimal RetNewShipNo = 0;
            string msg = string.Empty;
            if (gvwOrderHeader.Rows.Count > 0)
            {
                ReplaceShipmentParameters parameters = new ReplaceShipmentParameters();
                parameters.LoggedinUserName = Globals.LoggedinUserName();
                parameters.OrderHeaderID = Convert.ToInt64(gvwOrderHeader.DataKeys[0].Value);
                parameters.Remarks = txtRemarks.Text.Trim();
                parameters.UserID = Convert.ToInt32(User.Identity.Name);
                parameters.WareHouseID = this.CurrentWarehouseID;

                msg = WMSServiceProxy.OrderProcReplaceShipment(ref parameters);

                if (string.IsNullOrEmpty(msg)) 
                {
                    isSuccess = true;
                    RetNewShipNo = parameters.RetNewShipNo;
                }
            }


            if (isSuccess)
            {
                gvwOrderHeader.DataBind();
                txtPONo.Text = "";
                txtProduct.Text = "";
                txtRemarks.Text = "";
                divPanel.Visible = false;

                lblMsg.Text = "Shipment has been cancelled successfully and created new Shipment #" + RetNewShipNo.ToString();
                PopupMsg("Shipment has been cancelled successfully and created new Shipment #" + RetNewShipNo.ToString());
            }
            else
                PopupMsg(msg);
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {

                GridViewExportUtil.Export("PO List", gvwOrderHeader);
            }
        }

        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        #region Utility


        private QI.BLL.Inventory.WMSQNDBService _qndbproxy;
        private QI.BLL.Inventory.WMSQNDBService WMSQNDBServiceProxy
        {
            get
            {
                if (_qndbproxy == null)
                {
                    _qndbproxy = new QI.BLL.Inventory.WMSQNDBService();
                    _qndbproxy.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                    _qndbproxy.SetPolicy("ClientPolicy");
                }
                return _qndbproxy;
            }
        }


        private string WsError(string errcode)
        {
            string res = "";

            if (errcode == "100")
                res = "Invalid Password";
            else if (errcode == "101")
                res = "IInvalid UserID";
            else if (errcode == "102")
                res = "Invalid warehouse";
            else if (errcode == "103")
                res = "No record found";
            else if (errcode == "104")
                res = "Invalid Ship Status";
            else if (errcode == "105")
                res = "Invalid ShipOutDetail (empty or >100)";
            else if (errcode == "106")
                res = "Duplicate ShipNo";
            else if (errcode == "107")
                res = "Webservice Error";
            else if (errcode == "108")
                res = "Successful";

            return res;

        }

        #endregion

        /// <summary>
        /// Added by Kerry on 20111202
        /// </summary>
        protected static WMSService WMSServiceProxy
        {
            get
            {
                WMSService proxy = null;

                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name] != null)
                    {
                        proxy = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                    }
                    else
                        HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
                }
                else
                    HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");

                return proxy;
            }
        }
    }
}