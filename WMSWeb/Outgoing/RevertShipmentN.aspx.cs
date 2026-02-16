//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     30-May-2011   James               Update for Stock Transfer\Revert Shipment
//
// </Introduction>
//----------------------------------------------------------------------------------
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
using QI.BLL.Inventory;
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Excel;
using System.Net.Mail;
using Excel;
using System.Collections.Generic;
using System.Linq;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_RevertShipment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Server.ScriptTimeout = 1000;
            btnUnpack.Visible = this.IsInRole(Modules.RevertShipment, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
                //ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
                QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                var products = WMSService.GetProductInfoList();
                var productlist = new List<ProductSuppliments>();
                productlist.AddRange(products);

                ddlProductSupplimentProductSupplimentIDList.DataSource = productlist.OrderBy(x => x.ProductDesc);
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = productlist.OrderBy(x => x.ProductID);
                ddlProductCode.DataBind();
            }
        }

        private void showAll()
        {
            //Construct Search Parameters
            var parameter = new SearchParameters();
            parameter.courier = null;
            parameter.validCountryCode = "";
            parameter.currentWarehouseID = this.CurrentWarehouseID;
            parameter.productID = null;
            parameter.batchNo = null;
            //Call Search Function
            var WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
            var orderlines = WMSService.GetDataFromWebServiceSTUnpack(parameter);
            //Set grid view
            Session["STUnpack_List"] = orderlines;
            gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STUnpackSize"]);
            gvwOrderHeader.DataSource = orderlines;
            gvwOrderHeader.DataBind();
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            showAll();
        }

        public string ViewShip(string OrderheaderID)
        {
            return String.Format(@"return ViewShip('{0}');", OrderheaderID.ToString());
        }

        public string GetSummary(object orderslines)
        {
            StringBuilder str = new StringBuilder();

            if (orderslines != null)
            {
                OrderLine.ListOrderLine orders = (OrderLine.ListOrderLine)orderslines;
                foreach (OrderLine order in orders)
                {
                    str.Append("&nbsp;&nbsp;" + order.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + order.ProductSupplimentBySubProductSupplimentID.ProductID + ")<br>");

                }
            }
            return str.ToString();
        }


        #region Grid events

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

        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //if (lastSearch == "SearchByWMSSO")
                e.Row.Cells[11].Text = "To Warehouse";
                //else
                //    e.Row.Cells[11].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //OrderLine orderline = e.Row.DataItem as OrderLine;
                //if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                //    e.Row.Cells[11].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
                var row = e.Row.DataItem as STUnpackModel;
                if (row.SubOrderType.ToString() == ((int)SubOrderType.StockTransferOut).ToString())
                    e.Row.Cells[11].Text = row.WarehouseSuppliment;
            }
        }

        #endregion


        #region Search Area

        string lastSearch = "";

        private void GetDataFromWebservice(bool isBulkSearch)
        {

            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;

            if (lastSearch.Equals("SearchByWMSSO"))
                call2Ws = false;

            if (lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (!call2Ws)
            {
                var WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                var parameter = new SearchParameters();
                parameter.courier = ddlCourier.SelectedValue;
                parameter.validCountryCode = ddlValidCountryCountryCodeList.SelectedValue;
                parameter.currentWarehouseID = this.CurrentWarehouseID;
                parameter.productID = null;
                parameter.batchNo = txtBatchNo.Text;

                //OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

                if (ddlProductSupplimentProductSupplimentIDList.SelectedValue != "")
                    parameter.productID = Convert.ToInt64(ddlProductSupplimentProductSupplimentIDList.SelectedValue);

                //if (lastSearch != "SearchByReship")
                //{
                //    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                //    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                //    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Picking, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                //}
                //else
                //{
                //    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                //    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                //    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), ddlValidCountryCountryCodeList.SelectedValue, 0, 0, 0, 0, 0, "", OrderlineStatus.Picking, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, ddlCourier.SelectedValue, txtBatchNo.Text, null, null));
                //}
                var orderlines = WMSService.GetDataFromWebServiceSTUnpack(parameter);

                Session["STUnpack_List"] = orderlines;
                gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STUnpackSize"]);
                gvwOrderHeader.DataSource = orderlines;
                gvwOrderHeader.DataBind();
            }
        }


        protected void btnSearchTransfer_Click(object sender, EventArgs e)
        {
            if (ddlPOType.SelectedValue == "3")
                lastSearch = "SearchByWMSSO";
            else if (ddlPOType.SelectedValue == "2")
                lastSearch = "SearchByReship";
            GetDataFromWebservice(false);
        }



        #endregion

        private void HideAndSeek()
        {
            //if (ViewState["LastSearchBy"] != null)
            //{
            //    if (ViewState["LastSearchBy"].ToString() == "SearchByWMSSO")
            //    {
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""3"");',1000);", true);
            //    }
            //    else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
            //    {
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""2"")',1000);", true);
            //    }
            //}
            //else
            //{
            //    showAll();
            //}
        }


        #region Export to excel

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {
                GridViewExportUtil.Export("ShipmentsList", gvwOrderHeader);
            }
        }

        #endregion


        protected void btnDownload_Click(object sender, EventArgs e)
        {
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=AWBTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/AWBTemplate.xls"));
            Response.End();
        }





        #region Unpack shipments
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     30-May-2011   James               Move logic to WebService
        protected void btnUnpack_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string ErrMsg = "";
            var Parameter = new STUnpackParameter();
            var Rows = new List<STUnpackRowInfo>();

            try
            {
                if (gvwOrderHeader.Rows.Count > 0)
                {
                    foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                    {
                        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                        {
                            if (!is1Checked)
                                is1Checked = true;

                            var row = new STUnpackRowInfo();
                            row.RowIndex = gvrow.RowIndex;
                            row.OrderLineID = ((HiddenField)gvrow.FindControl("hdnOrderlineID")).Value;
                            Rows.Add(row);
                        }
                    }
                    if (!is1Checked)
                    {
                        PopupMsg("Please select items to be packed.");
                        return;
                    }

                    Parameter.Rows = Rows.ToArray();
                    Parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());
                    Parameter.CurrentWarehouseID = this.CurrentWarehouseID;

                    var WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                    ErrMsg = WMSService.STUnpack(ref Parameter);

                    if (string.IsNullOrEmpty(ErrMsg))
                    {
                        gvwOrderHeader.DataSource = null;
                        gvwOrderHeader.DataBind();
                        PopupMsg("Shipment(s) unpacked successfully.");
                    }
                    else
                    {
                        gvwOrderHeader.Rows[Parameter.ErrorRowIndex].ForeColor = System.Drawing.Color.Red;
                        gvwOrderHeader.Rows[Parameter.ErrorRowIndex].ToolTip = ErrMsg;
                        PopupMsg(ErrMsg);
                    }
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "btnUnpack_Click:" + ex.Message, Globals.LoggedinUserID(), ex.StackTrace);
            }
        }


        private string WsUnpackErrMsg(string errcode)
        {
            string res = "";

            if (errcode == "100")
                res = "Invalid Password";
            if (errcode == "101")
                res = "Invalid ShipNo";
            if (errcode == "102")
                res = "Different Product Code";
            if (errcode == "103")
                res = "Invalid status";
            if (errcode == "104")
                res = "Different warehouse";
            if (errcode == "105")
                res = "Invalid ShipOutDetail (empty or >100)";
            if (errcode == "106")
                res = "Duplicate ShipNo";
            if (errcode == "110")
                res = "Webservice Error";

            return res;
        }


        #endregion

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     30-May-2011   James               Add Paging for gridview
        protected void gvwOrderHeader_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["STUnpack_List"] == null)
                return;

            var invlist = Session["STUnpack_List"] as STUnpackModel[];
            if (invlist == null)
                return;

            gvwOrderHeader.PageIndex = e.NewPageIndex;
            gvwOrderHeader.DataSource = invlist;
            gvwOrderHeader.DataBind();
        }
    }
}