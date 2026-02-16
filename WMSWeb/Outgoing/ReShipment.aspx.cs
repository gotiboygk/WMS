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

using QI.WS;
using QI.BLL.WMS;

using Excel;

namespace QI.UI.Admin
{
    public partial class Shipment_Reship_Outgoing : AdminBasePage
    {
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

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            #region HardCode section for reshipment decision

            if (ddlShipAction.Items.Count == 0)
            {
                ddlShipAction.Items.Add(new ListItem("--- Please select ---"));
                ddlShipAction.Items.Add(new ListItem("Yes", "1"));
                ddlShipAction.Items.Add(new ListItem("No", "0"));
            }

            #endregion

            btnConfirm.Visible = this.IsInRole(Modules.Re_Shipments, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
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
            }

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

            var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductDesc") select product;
            ddlProducts.DataSource = productname.AsDataView();
            ddlProducts.DataBind();
            ddlProductCode.DataSource = products.AsDataView();
            ddlProductCode.DataBind();

            if (Request[ddlProductCode.UniqueID] != null)
                ddlProductCode.SelectedValue = Request[ddlProductCode.UniqueID];

            if (Request[ddlProducts.UniqueID] != null)
                ddlProducts.SelectedValue = Request[ddlProducts.UniqueID];

            base.Page_Load(sender, e);
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string msg = "";
            bool popWMSmsg = true;
            var productsupplimentid = (GetDropDownListValue(ddlProducts) == string.Empty ||
                GetDropDownListValue(ddlProducts) == "0")
                ? (long?)null : Convert.ToInt64(GetDropDownListValue(ddlProducts));
            //   if (txtPONo.Text != "" && ddlProducts.SelectedValue!="")
            //ADDED BY NLT Nov 24, 2010 Task Number 5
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

            string newShipnofromISM = "";
            bool isSuccess = true;

            if (gvwOrderHeader.Rows.Count > 0)
            {
                Int64 orderid = Convert.ToInt64(gvwOrderHeader.DataKeys[0].Value);
                OrderHeader order = OrderHeader.GetOrderHeaderByID(orderid);

                //SubOrderType newSubOrderType = SubOrderType.ReShipment;

                //if (Convert.ToInt32(order.SubOrderType) != Convert.ToInt32(SubOrderType.StockTransferOut))
                //    newSubOrderType = SubOrderType.StockTransferOut;                             

                #region Commented by sudhakar on 19/04/2009. Reship order not required to generate.

                /* 
                 OrderHeader newOrder = new OrderHeader(0, "", order.QNDBOrderNo, Globals.GetDate(), null, Convert.ToInt32(OrderType.SO), null, order.CustomerReference, order.DocumentReference, null, order.ForwardOrderRef,
                   order.IsBOM, this.CurrentWarehouseID, order.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), order.ToWarehouseID, null, order.CountryCode, order.Remarks, Convert.ToInt32(SubOrderType.ReShipment), order.OrderYear, order.OrderWeek);

               OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
                  
                * */
                #endregion

                //WMSWebService ws = new WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                foreach (OrderLine orderline in order.OrderLinesByOrderHeaderID)
                {
                    int newShipNo = WMSWebService.wsReship(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(orderline.ShipNo), orderline.ProductSupplimentBySubProductSupplimentID.ProductID, txtDocumentReference.Text, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                    //int newShipNo = ws.wsReship(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(orderline.ShipNo), orderline.ProductSupplimentBySubProductSupplimentID.ProductID, txtDocumentReference.Text, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());

                    if (newShipNo != -1 && !(newShipNo >= 100 && newShipNo <= 104))
                    {
                        //Format data
                        orderline.IsChgProd = Convert.ToInt32(ddlShipAction.SelectedValue);
                        orderline.Status = OrderlineStatus.Reship.ToString();
                        orderline.LMID = newShipNo.ToString();
                        orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        orderline.UpdatedDate = Globals.GetDate();

                        if (orderline.IsChgProd == 0)
                        {
                            #region SOMS action

                            #region SOMS dataset

                            DataSet dsReShip = new DataSet();
                            DataTable dtReShip = new DataTable();
                            dtReShip.Columns.Add("ShipNo", typeof(string));

                            #endregion

                            DataRow dr = dtReShip.NewRow();
                            dr["ShipNo"] = orderline.ShipNo.ToString();
                            dtReShip.Rows.Add(dr);
                            dsReShip.Tables.Add(dtReShip);
                            SOMSService.wsProcessReshipmentByOldShipNoAsync(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsReShip, Convert.ToInt64(Globals.LoggedinUserID()));

                            #endregion
                        }

                        #region Commented by sudhakar on 19/04/2009. Reship order not required to generate.

                        // orderlines.Add(new OrderLine(0, 0, orderline.ProductSupplimentID, orderline.SubProductSupplimentID, orderline.Quantity, orderline.SubQuantity,
                        // orderline.PutAwayQuantity, orderline.SUOM, orderline.BatchNo, null, OrderlineStatus.Pending.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, null, Convert.ToDecimal(newShipNo), null, null, null, null, null));

                        #endregion

                        OrderLine.UpdateOrderLine(orderline);

                        newShipnofromISM = newShipNo.ToString();
                    }
                    else
                    {
                        if (isSuccess)
                            isSuccess = false;
                    }
                }



                #region Commented by sudhakar on 19/04/2009. Reship order not required to generate.

                /*
                
                newOrder.OrderLines = orderlines;

                if (isSuccess)
                {
                    /////using (TransactionScope scope = new TransactionScope())
                    /////{
                    try
                    {
                        TransManager.BeginTransaction();
                        Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.ReShipment));
                        string TransactionNo = seq.SqnceNo.ToString();
                        seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                        Sequenceno.UpdateSequenceno(seq);

                        newOrder.OrderNo = TransactionNo;

                        //newOrder.Remarks = txtDocumentReference.Text;
                        OrderHeader.InsertOrderHeader(newOrder);
                        TransManager.CommitTransaction();
                        isSuccess = true;
                    }
                    catch
                    {
                        TransManager.RoleBackTransaction();
                    }
                       ///// scope.Complete();
                       
                   ///// }
                }
                */

                #endregion
            }

            if (isSuccess)
            {
                gvwOrderHeader.DataBind();
                txtPONo.Text = "";
                txtDocumentReference.Text = "";
                //ddlProducts.SelectedValue = "";

                btnConfirm.Visible = false;
                divRemarks.Visible = false;
                if (newShipnofromISM != "")
                    PopupMsg("Shipment updated successfully. New shipno is " + newShipnofromISM);
                else
                    PopupMsg("Shipment updated successfully.");
            }
            else
                PopupMsg("Returned shipment not received, please receive the Return shipment before proceeding to Reshipment.");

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
            if (GetDropDownListValue(ddlProductCode) != string.Empty)
            {
                ProductSuppliment productSuppliment = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(GetDropDownListValue(ddlProductCode)));
                prodID = productSuppliment.ProductID;
            }

            DataSet ds = WMSWebService.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), prodID, "", 0, 0, 0, 0,
                Convert.ToDecimal(txtPONo.Text), "", "Returned Outstanding", Convert.ToInt32(warehouseSuppliment.WarehouseID), string.Empty);
            //DataSet ds = (new WMSWebService()).wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), prodID, "", 0, 0, 0, 0,
            //    Convert.ToDecimal(txtPONo.Text), "", "Returned Outstanding", Convert.ToInt32(warehouseSuppliment.WarehouseID), string.Empty);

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

        private string GetProductCodeSelectedValue()
        {
            string item = Request[ddlProductCode.UniqueID];
            return item == null ? "0" : item;
        }
    }
}
