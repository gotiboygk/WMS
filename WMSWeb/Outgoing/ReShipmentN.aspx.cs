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
using System.IO;
using System.Linq;
using System.Web;
using System.Data;
using System.Text;
using System.Net.Mail;
using System.Web.UI;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;

using QI.WS;
using QI.BLL.WMS;
using QI.BLL.Inventory;

using Excel;

namespace QI.UI.Admin
{
    public partial class Shipment_Reship_Outgoing : AdminBasePage
    {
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
        SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();

        #region Web service handler

        private SOMSWebService.SOMSService _somsservice;
        public SOMSWebService.SOMSService SOMSService
        {
            get
            {
                if (_somsservice == null)
                {
                    _somsservice = new SOMSWebService.SOMSService();
                    _somsservice.wsProcessReshipmentByOldShipNoCompleted += new SOMSWebService.wsProcessReshipmentByOldShipNoCompletedEventHandler(_somsservice_wsProcessReshipmentByOldShipNoCompleted);
                }

                return _somsservice;
            }
        }

        void _somsservice_wsProcessReshipmentByOldShipNoCompleted(object sender, SOMSWebService.wsProcessReshipmentByOldShipNoCompletedEventArgs e)
        {
            if (e.Result.Tables.Count > 0 && e.Result.Tables[0].Columns.Count == 3)
            {
                base.errorlogofSOMS(e.Result);
            }
        }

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
        #endregion

        string productCode = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);

            #region HardCode section for reshipment decision

            if (ddlShipAction.Items.Count == 0)
            {
                ddlShipAction.Items.Add(new ListItem("--- Please select ---"));
                ddlShipAction.Items.Add(new ListItem("Yes", "1"));
                ddlShipAction.Items.Add(new ListItem("No", "0"));
            }

            #endregion

            btnConfirm.Visible = this.IsInRole(Modules.Re_Shipments, AccessLevel.WriteAccess);

            if (Page.IsPostBack)
                return;

            //var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            //var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            //var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductDesc") select product;
            //ddlProducts.DataSource = productname.AsDataView();
            //ddlProducts.DataBind();
            //ddlProductCode.DataSource = products.AsDataView();
            //ddlProductCode.DataBind();

            //if (Request[ddlProductCode.UniqueID] != null)
            //    ddlProductCode.SelectedValue = Request[ddlProductCode.UniqueID];

            //if (Request[ddlProducts.UniqueID] != null)
            //    ddlProducts.SelectedValue = Request[ddlProducts.UniqueID];

            //var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();

            //foreach (var item in dataset.Tables[0].AsEnumerable().Where(t => string.IsNullOrEmpty(t.Field<string>("DefaultLookUpText"))))
            //{
            //    item["DefaultLookUpText"] = "Not Available";
            //}

            //var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            //var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("DefaultLookUpText") select product;

            //ddlProductCode.DataSource = products.AsDataView();
            //ddlProductCode.DataBind();

            //ddlProducts.DataSource = productname.AsDataView();
            //ddlProducts.DataBind();


            //var items = Session["WMS_ProductXML"] as List<ProductXML>;

            //if (items == null)
            //{
            //    using (var sr = new StreamReader(Server.MapPath(ConfigurationManager.AppSettings["XMLFolder"] + @"WMS_ProductSuppliments.xml")))
            //    {
            //        var deserializer = new XmlSerializer(typeof(List<ProductXML>));
            //        items = (List<ProductXML>)deserializer.Deserialize(sr);
            //    }
            //}

            //ddlProductCode.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode.DataBind();

            //ddlProducts.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProducts.DataBind();
            aceProduct.ServiceMethod = "wsGetProdList";
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string msg = "";
            bool popWMSmsg = true;
            productCode = GetProductCodeSelectedValue();
            var productsupplimentid = (long?)null;

            if (this.txtIRID.Text.ToString().Trim().ToUpper() == "ADV00001")
            {
                lblMsg.Text = "IRID for NES SO not allowed to process reship.";
                return;
            }
            if (!String.IsNullOrEmpty(productCode))
            {
                productsupplimentid = ProductSuppliment.GetProductSupplimentByCode(productCode).ProductSupplimentID;
            }
            if (txtPONo.Text != "")
            {
                // OrderLine orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Returned), this.CurrentWarehouseID);
                OrderLine orderline = null;
                orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), productsupplimentid,
                     Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Returned), this.txtIRID.Text, this.CurrentWarehouseID);

                //if (orderline == null)
                //    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), productsupplimentid,
                //        Convert.ToInt32(OrderType.Y105), Convert.ToByte(OrderStatus.Returned), this.txtIRID.Text, this.CurrentWarehouseID);

                //if (orderline == null)
                //    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), productsupplimentid,
                //        Convert.ToInt32(OrderType.NES), Convert.ToByte(OrderStatus.Returned), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), productsupplimentid,
                        Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Returned), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), productsupplimentid,
                        Convert.ToInt32(OrderType.Stockiest), Convert.ToByte(OrderStatus.Returned), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                {

                    if (chkISM.Checked)
                    {
                        if (GetShipInfoFromWS(out msg))
                        {
                            orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), productsupplimentid,
                                Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Returned), this.CurrentWarehouseID);
                        }
                        else
                            popWMSmsg = false;
                    }
                }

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
                    btnConfirm.Visible = true;
                    divRemarks.Visible = true;

                    //CR000318 to filter out all the NES SO
                    if (orderheader.CustomerReference.Trim().ToUpper() == "ADV00001")
                    {
                        btnConfirm.Visible = false;
                        divRemarks.Visible = false;
                        lblMsg.Text = "No shipment found to reship.";
                        return;
                    }

                    #region Add logic to reject sap sales order to process reship
                    if (orderheader.OrderTypeID.Value != 2 && orderheader.OrderTypeID.Value != 8)
                    {
                        btnConfirm.Visible = false;
                        divRemarks.Visible = false;
                        lblMsg.Text = "No shipment found to reship.";
                        return;
                    }
                    #endregion

                    if ((orderline.Description != "Returned Outstanding") && (orderline.Status == OrderlineStatus.Reship.ToString()))
                    {
                        btnConfirm.Visible = false;
                        divRemarks.Visible = false;
                        lblMsg.Text = "Re-shipment order already generated.";
                    }
                    else if ((orderline.Description == "Returned Outstanding") && (orderline.Status == OrderlineStatus.Reship.ToString()))
                    {
                        ////((orderline.Description == "Returned Outstanding") && (OrderHeader.GetOrderHeadersParentIDCount(Convert.ToInt64(orderline.OrderHeaderID)) >= 1))   
                        btnConfirm.Visible = false;
                        divRemarks.Visible = false;
                        lblMsg.Text = "Re-shipment order already generated.";
                    }
                    else if ((orderline.Description != "Returned Outstanding") && (OrderHeader.GetOrderHeadersParentIDCount(Convert.ToInt64(orderline.OrderHeaderID)) >= 2))
                    {
                        btnConfirm.Visible = false;
                        divRemarks.Visible = false;
                        lblMsg.Text = "Re-shipment order already generated.";
                    }
                    else if ((orderline.Description == "Returned Outstanding") && (OrderHeader.GetOrderHeadersParentIDCount(Convert.ToInt64(orderline.OrderHeaderID)) >= 1))
                    {
                        btnConfirm.Visible = false;
                        divRemarks.Visible = false;
                        lblMsg.Text = "Re-shipment order already generated.";
                    }

                }
                else
                {
                    gvwOrderHeader.DataSource = null;
                    gvwOrderHeader.DataBind();
                    btnConfirm.Visible = false;
                    divRemarks.Visible = false;
                    if (popWMSmsg)
                        lblMsg.Text = "No shipment found to reship.";
                    else
                        lblMsg.Text = msg;
                }
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            if (ddlShipAction.SelectedIndex == 0)
            {
                PopupMsg("Please decise this shipment will process 'change product' or not.");
                return;
            }

            bool isSuccess = true;
            var parameter = new OutgoingReshipmentParameter();

            if (gvwOrderHeader.Rows.Count > 0)
            {
                parameter.orderID = Convert.ToInt64(gvwOrderHeader.DataKeys[0].Value);
                parameter.shipAction = Convert.ToInt32(ddlShipAction.SelectedValue);
                parameter.password = ConfigurationManager.AppSettings["ISMPass"].ToString();
                parameter.remark = txtDocumentReference.Text;
                parameter.currentWarehouseID = this.CurrentWarehouseID;
                parameter.userName = Globals.LoggedinUserName();
                parameter.newShipnofromISM = "";
                parameter.userID = Convert.ToInt32(User.Identity.Name);


                isSuccess = WMSService.OutgoingReshipmentConfirmClick(ref parameter);
            }

            if (isSuccess)
            {
                gvwOrderHeader.DataBind();
                txtPONo.Text = "";
                txtDocumentReference.Text = "";

                btnConfirm.Visible = false;
                divRemarks.Visible = false;
                if (parameter.newShipnofromISM != "")
                    PopupMsg("Shipment updated successfully. New shipno is " + parameter.newShipnofromISM);
                else
                    PopupMsg("Shipment updated successfully.");
            }
            else
            {
                PopupMsg(parameter.errMsg);
            }

            //reset control
            if (ddlShipAction != null)
                ddlShipAction.SelectedIndex = 0;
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

        private bool GetShipInfoFromWS(out string msg)
        {
            var prodID = string.Empty;
            bool ret = false;
            msg = "";

            WarehouseSuppliment warehouseSuppliment = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

            DataSet ds = WMSWebService.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), productCode, "", 0, 0, 0, 0,
                Convert.ToDecimal(txtPONo.Text), "", "Returned Outstanding", Convert.ToInt32(warehouseSuppliment.WarehouseID), string.Empty);

            if (ds == null || ds.Tables.Count == 0)
            {
                msg = "Webservice: Outstanding return shipment details cannot be found.";
                return false;
            }

            try
            {
                // new code goes here                
                if (ds.Tables[0].Columns.Count > 1)
                {
                    OrderLine.ListOrderLine orderlineDS = new OrderLine.ListOrderLine();
                    /////using (TransactionScope scope = new TransactionScope())
                    /////{
                    TransManager.BeginTransaction();
                    int orderIndex = 1;
                    foreach (DataRow dataRow in ds.Tables[0].Rows)
                    {
                        ProductSuppliment productMain = null;
                        ProductSuppliment productSub = null;

                        if (dataRow["ComboProdCode"] != DBNull.Value && !String.IsNullOrEmpty(dataRow["ComboProdCode"].ToString()))
                        {
                            productMain = ProductSuppliment.GetProductSupplimentByCode(dataRow["ComboProdCode"].ToString());
                        }

                        productSub = ProductSuppliment.GetProductSupplimentByCode(dataRow["ProdCode"].ToString());
                        if (productSub == null)
                            continue;

                        if (!productSub.StorageUOM.HasValue)
                        {
                            msg = "Please set UOM for the Product : " + productSub.ProductName + "(" + productSub.ProductID + ").<br>** You can not receive SOs until you setup UOM for the products, which involved in SO.<br>You can view the result received from the ISM service at the bottom of this page.<br><br> Below SOs are displayed from Warehouse Management System.";
                            return false;
                        }

                        int Qty = 1;

                        if (dataRow["Quantity"] != DBNull.Value)
                            Qty = Convert.ToInt32(dataRow["Quantity"]);

                        string countryCode = null;
                        if (dataRow["Country"] != DBNull.Value)
                            if (dataRow["Country"] != null)
                                countryCode = QI.BLL.Inventory.ValidCountry.GetCountryCode(dataRow["Country"].ToString());
                        string IRID = null;
                        if (dataRow["IRID"] != DBNull.Value)
                            IRID = dataRow["IRID"].ToString();

                        StringBuilder address = new StringBuilder();
                        if (dataRow["IRName"] != DBNull.Value)
                            address.Append(dataRow["IRName"].ToString());

                        if (dataRow["IRID"] != DBNull.Value)
                            address.Append("(" + dataRow["IRID"].ToString() + ")");

                        if (dataRow["Addr1"] != DBNull.Value)
                            address.Append("<br> Address1: " + dataRow["Addr1"].ToString());

                        if (dataRow["Addr2"] != DBNull.Value)
                            address.Append("<br> Address2: " + dataRow["Addr2"].ToString());

                        if (dataRow["City"] != DBNull.Value)
                            address.Append("<br> City: " + dataRow["City"].ToString());

                        if (dataRow["ZipCode"] != DBNull.Value)
                            address.Append("<br> ZipCode: " + dataRow["ZipCode"].ToString());

                        if (dataRow["State"] != DBNull.Value)
                            address.Append("<br> State: " + dataRow["State"].ToString());

                        if (dataRow["Country"] != DBNull.Value)
                            address.Append("<br> Country: " + dataRow["Country"].ToString());

                        if (productMain != null)
                        {
                            //   ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
                            orderlineDS.Add(new OrderLine(orderIndex, 1, productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dataRow["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dataRow["Year"]).ToString(), Convert.ToInt16(dataRow["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dataRow["OrderNum"].ToString(), Convert.ToDecimal(dataRow["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null));
                            orderIndex = +1;
                        }
                        else
                        {
                            // ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
                            orderlineDS.Add(new OrderLine(orderIndex, 1, null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dataRow["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dataRow["Year"]).ToString(), Convert.ToInt16(dataRow["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dataRow["OrderNum"].ToString(), Convert.ToDecimal(dataRow["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null));
                            orderIndex = +1;
                        }
                    }
                    /////if (isSuccess)
                    /////    scope.Complete();
                    /////}

                    if (orderlineDS.Count > 0)
                    {
                        OrderLine order = orderlineDS[0];
                        OrderLine.InsertQNDBSO2WMS(order.Remarks, Globals.GetDate(), Convert.ToInt64(User.Identity.Name), order.SubProductSupplimentID, order.Quantity, order.SubQuantity, order.PutAwayQuantity, order.SUOM, OrderlineStatus.Returned.ToString(), order.ShipNo, this.CurrentWarehouseID, Convert.ToInt16(order.BatchNo), Convert.ToInt16(order.LineInfo), Convert.ToInt32(SubOrderType.SO), order.LMID, order.LMID1, order.Description, "Returned Outstanding", Convert.ToByte(OrderStatus.Returned), null, null, null, null);
                        TransManager.CommitTransaction();
                        ret = true;
                    }
                    else
                    {
                        TransManager.RoleBackTransaction();
                        msg = "Webservice : Shipment details not found.";
                    }
                }
                else
                {
                    msg = "Webservice :" + ds.Tables[0].Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                if (msg == "")
                    msg = ex.Message;
                TransManager.RoleBackTransaction();
            }

            return ret;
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

        #endregion

        //private string GetProductCodeSelectedValue()
        //{
        //    string item = Request[ddlProductCode.UniqueID];
        //    return item == null ? "0" : item;
        //}

        private string GetProductCodeSelectedValue()
        {
            //string item = Request[ddlProductCode.UniqueID];
            //return item == null ? "0" : item;
            //return string.Empty;

            return txtProduct.Text.Trim().Length >= 10 ? txtProduct.Text.Trim().Substring(0, 10) : string.Empty;
        }
    }
}
