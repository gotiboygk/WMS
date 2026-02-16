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
                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
                ddlProducts.DataSource = products;
                ddlProducts.DataBind();
            }
            base.Page_Load(sender, e);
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
            string msg = "";
            bool popWMSmsg = true;

            if (txtPONo.Text != "" && ddlProducts.SelectedValue != "")
            {
                OrderLine orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);
                if (orderline == null)
                {
                    if (chkISM.Checked)
                    {
                        if (GetShipInfoFromWS(out msg))
                        {
                            orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), Convert.ToInt64(ddlProducts.SelectedValue), Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);
                        }
                        else
                            popWMSmsg = false;
                    }

                }
                else
                {
                    if (Convert.ToInt32(orderline.OrderHeaderByOrderHeaderID.SubOrderType) == Convert.ToInt32(SubOrderType.StockTransferOut))
                        orderline = null;
                    else if (Convert.ToByte(orderline.OrderHeaderByOrderHeaderID.Status) != Convert.ToByte(OrderStatus.Delivered))
                        orderline = null;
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
                    divPanel.Visible = true;

                }
                else
                {
                    divPanel.Visible = false;
                    if (popWMSmsg)
                        PopupMsg("Shipment #" + txtPONo.Text + " not available / Delivered.");
                    else
                        PopupMsg(msg);

                }
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isSuccess = false;
            decimal RetNewShipNo = 0;
            string msg = "Shipment not returned.";
            if (gvwOrderHeader.Rows.Count > 0)
            {
                isSuccess = false;

                Int64 orderid = Convert.ToInt64(gvwOrderHeader.DataKeys[0].Value);
                OrderHeader order = OrderHeader.GetOrderHeaderByID(orderid);

                if ((byte)order.Status != (byte)OrderStatus.Cancelled)
                {

                    WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);


                    //QI.WS.WMSWebService ws = new QI.WS.WMSWebService();

                    foreach (OrderLine order1 in order.OrderLinesByOrderHeaderID)
                    {
                        DataSet ds = new DataSet();
                        DataTable dt = new DataTable();
                        dt.Columns.Add("ShipNo");
                        dt.Columns.Add("Remark");
                        DataRow dr = dt.NewRow();
                        dr[0] = order1.ShipNo;
                        dr[1] = txtRemarks.Text;

                        dt.Rows.Add(dr);
                        ds.Tables.Add(dt);

                        DataSet dsResult = WMSWebService.wsReplaceShipment(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName(), ds);

                        if (dsResult.Tables.Count > 0)
                        {
                            if (dsResult.Tables[0].Columns.Count == 2)
                            {
                                if (Convert.ToInt32(dsResult.Tables[0].Rows[0][1]) == 111)
                                {
                                    isSuccess = true;
                                    RetNewShipNo = Convert.ToDecimal(dsResult.Tables[0].Rows[0][1]);
                                }
                                else
                                {
                                    msg = "Webservice : " + ErrMsg(Convert.ToInt32(dsResult.Tables[0].Rows[0][1].ToString()));
                                }

                            }
                            else
                                msg = "Invalid dataset returned by webservice.";
                        }
                        else
                            msg = "Invalid dataset returned by webservice.";
                    }

                    if (isSuccess)
                    {
                        foreach (OrderLine orderline in order.OrderLinesByOrderHeaderID)
                        {
                            OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Cancelled.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                        }

                        order.DocumentReference = RetNewShipNo.ToString();
                        order.ExternalReference = txtRemarks.Text;
                        order.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        order.UpatedDate = Globals.GetDate();

                        OrderHeader.UpdateOrderHeader(order);

                    }
                    else
                    {
                        isSuccess = false;

                    }
                }
                else
                {
                    isSuccess = false;
                    msg = "Shipment already cancelled by another user.";
                }
            }


            if (isSuccess)
            {
                gvwOrderHeader.DataBind();
                txtPONo.Text = "";
                ddlProducts.SelectedValue = "";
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

        private string ErrMsg(int retValue)
        {
            string emsg = "Success";
            if (retValue == 100)
                emsg = "Invalid Password";
            else if (retValue == 101)
                emsg = "Invalid  Userid";
            else if (retValue == 102)
                emsg = "Invalid warehouse";
            else if (retValue == 103)
                emsg = "No record found";
            else if (retValue == 104)
                emsg = "Invalid ShipOutDetail (empty or >100)";
            else if (retValue == 105)
                emsg = "Duplicate ShipNo";
            else if (retValue == 110)
                emsg = "Webservice Error";
            else if (retValue == 111)
                emsg = "Successful";

            return emsg;



        }

        private bool GetShipInfoFromWS(out string msg)
        {
            bool ret = false;
            DataSet ds = new DataSet();
            msg = "";

            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
            //WMSWebService wmsservice = new WMSWebService();

            ProductSuppliment productSuppl = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(ddlProducts.SelectedValue));

            int? warehosueid = null;
            var currentUser = QI.BLL.WMS.User.GetUserByID(Globals.LoggedinUserID().Value);
            var allowMultiWarehouse = ConfigurationManager.AppSettings["IsAllowMultiWarehouse"].ToString();

            if (productSuppl != null)
            {
                //if (allowMultiWarehouse.Count(t => t == currentUser.DepartmentID) > 0)
                if (allowMultiWarehouse == "Y" && Convert.ToBoolean(currentUser.OPMultiWH))
                {
                    ds = WMSQNDBServiceProxy.wsGetShipmentInfo(Globals.LoggedinUserID().Value, productSuppl.ProductID, "", 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), string.Empty, "Shipments To TCO", warehosueid, string.Empty, 0);
                }
                else
                {
                    ds = WMSQNDBServiceProxy.wsGetShipmentInfo(Globals.LoggedinUserID().Value, productSuppl.ProductID, "", 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), string.Empty, "Shipments To TCO", Convert.ToInt32(warehouse.WarehouseID), string.Empty, 0);
                }
            }


            if (ds != null)
            {
                try
                {
                    // new code goes here                
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Columns.Count > 1)
                        {
                            OrderLine.ListOrderLine orderlineDS = new OrderLine.ListOrderLine();
                            /////using (TransactionScope scope = new TransactionScope())
                            /////{
                            TransManager.BeginTransaction();
                            int orderIndex = 1;
                            ds.Tables[0].DefaultView.Sort = "OrderNum";
                            DataView dv = ds.Tables[0].DefaultView;
                            foreach (DataRowView dr in dv) // foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                ProductSuppliment productMain = null;
                                ProductSuppliment productSub = null;

                                if (dr["ComboProdCode"] != DBNull.Value)
                                {
                                    if (!String.IsNullOrEmpty(dr["ComboProdCode"].ToString()))
                                    {
                                        productMain = ProductSuppliment.GetProductSupplimentByCode(dr["ComboProdCode"].ToString());
                                    }
                                }

                                productSub = ProductSuppliment.GetProductSupplimentByCode(dr["ProdCode"].ToString());

                                if (productSub != null)
                                {
                                    if (!productSub.StorageUOM.HasValue)
                                    {
                                        msg = "Please set UOM for the Product : " + productSub.ProductName + "(" + productSub.ProductID + ").<br>** You can not receive SOs until you setup UOM for the products, which involved in SO.<br>You can view the result received from the ISM service at the bottom of this page.<br><br> Below SOs are displayed from Warehouse Management System.";
                                        return false;
                                    }
                                    else
                                    {
                                        int Qty = 1;

                                        if (dr["Quantity"] != DBNull.Value)
                                            Qty = Convert.ToInt32(dr["Quantity"]);

                                        string countryCode = null;
                                        if (dr["Country"] != DBNull.Value)
                                            if (dr["Country"] != null)
                                                countryCode = QI.BLL.Inventory.ValidCountry.GetCountryCode(dr["Country"].ToString());
                                        string IRID = null;
                                        if (dr["IRID"] != DBNull.Value)
                                            IRID = dr["IRID"].ToString();

                                        StringBuilder address = new StringBuilder();
                                        if (dr["IRName"] != DBNull.Value)
                                            address.Append(dr["IRName"].ToString());

                                        if (dr["IRID"] != DBNull.Value)
                                            address.Append("(" + dr["IRID"].ToString() + ")");

                                        if (dr["Addr1"] != DBNull.Value)
                                            address.Append("<br> Address1: " + dr["Addr1"].ToString());

                                        if (dr["Addr2"] != DBNull.Value)
                                            address.Append("<br> Address2: " + dr["Addr2"].ToString());

                                        if (dr["City"] != DBNull.Value)
                                            address.Append("<br> City: " + dr["City"].ToString());

                                        if (dr["ZipCode"] != DBNull.Value)
                                            address.Append("<br> ZipCode: " + dr["ZipCode"].ToString());

                                        if (dr["State"] != DBNull.Value)
                                            address.Append("<br> State: " + dr["State"].ToString());

                                        if (dr["Country"] != DBNull.Value)
                                            address.Append("<br> Country: " + dr["Country"].ToString());

                                        if (productMain != null)
                                        {
                                            //   ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
                                            orderlineDS.Add(new OrderLine(orderIndex, 1, productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dr["Year"]).ToString(), Convert.ToInt16(dr["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dr["OrderNum"].ToString(), Convert.ToDecimal(dr["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null));
                                            orderIndex = +1;
                                        }
                                        else
                                        {
                                            // ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
                                            orderlineDS.Add(new OrderLine(orderIndex, 1, null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dr["Year"]).ToString(), Convert.ToInt16(dr["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dr["OrderNum"].ToString(), Convert.ToDecimal(dr["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null));
                                            orderIndex = +1;
                                        }
                                    }
                                }
                            }
                            /////if (isSuccess)
                            /////    scope.Complete();
                            /////}

                            if (orderlineDS.Count > 0)
                            {
                                OrderLine order = orderlineDS[0];
                                OrderLine.InsertQNDBSO2WMS(order.Remarks, Globals.GetDate(), Convert.ToInt64(User.Identity.Name), order.SubProductSupplimentID, order.Quantity, order.SubQuantity, order.PutAwayQuantity, order.SUOM, OrderlineStatus.Delivered.ToString(), order.ShipNo, this.CurrentWarehouseID, Convert.ToInt16(order.BatchNo), Convert.ToInt16(order.LineInfo), Convert.ToInt32(SubOrderType.SO), order.LMID, order.LMID1, order.Description, "Shipments To TCO", Convert.ToByte(OrderStatus.Delivered), null, null, null, null);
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
                    else
                        msg = "Webservice : Shipment details not found.";
                }
                catch (Exception ex)
                {
                    if (msg == "")
                        msg = ex.Message;
                    TransManager.RoleBackTransaction();
                }
            }
            else
                msg = "Webservice : Shipment details not found.";

            return ret;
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
    }
}