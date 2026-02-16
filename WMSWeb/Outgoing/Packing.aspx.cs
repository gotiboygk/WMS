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
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Excel;
using QI.BLL.Inventory;
using QI.BLL.WMS;
using QI.WS;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_packing_goods : AdminBasePage
    {
        #region Button Events

        //protected void btnPacked_Click(object sender, EventArgs e)
        //{
        //    var orderPacking = new OrderHeader.ListOrderHeader();
        //    var packShipments = new List<QI.BLL.Inventory.PackShipment>();
        //    string errorMessage = string.Empty;
        //    if (ddlPackingType.SelectedValue == "2" && string.IsNullOrEmpty(ddlBulkCourier.SelectedValue))
        //    {
        //        errorMessage = "Please Select Courier";
        //        PopupMsg(errorMessage);
        //        return;
        //    }

        //    foreach (GridViewRow gvrow in gvwOrderLine.Rows)
        //    {
        //        var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
        //        if (chkCheck == null || chkCheck.Checked == false || chkCheck.Enabled == false)
        //            continue;

        //        var packShipment = new QI.BLL.Inventory.PackShipment();
        //        var orderlineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[0]);
        //        var orderheaderID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[1]);
        //        var orderheader = OrderHeader.GetOrderHeaderByID(orderheaderID);
        //        var ddlCourier = ddlPackingType.SelectedValue == "1" ? ((DropDownList)gvrow.FindControl("ddlCourier")) : ddlBulkCourier;

        //        if (string.IsNullOrEmpty(ddlCourier.SelectedValue))
        //        {
        //            PopupMsg("Please select courier service provider.");
        //            return;
        //        }

        //        packShipment.Courier = string.Empty;
        //        packShipment.OrderHeaderID = orderheaderID;
        //        packShipment.OrderLineID = orderlineID;
        //        packShipment.ShipNo = Convert.ToDecimal(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2]);
        //        packShipments.Add(packShipment);
        //        orderPacking.Add(orderheader.Clone());
        //    }

        //    if (packShipments.Count == 0)
        //    {
        //        PopupMsg("Please select items to be packed.");
        //        return;
        //    }

        //    var wsResult = WMSQNDBServiceProxy.wsProcessShipmentPack(Globals.LoggedinUserID().Value, packShipments.ToArray(), out errorMessage);
        //    if (string.IsNullOrEmpty(errorMessage))
        //    {
        //        Session["PrintPackingLabel"] = orderPacking;
        //        PopupMsg("Packing Completed for selected items.");
        //        return;
        //    }

        //    PopupMsg(errorMessage);


        //    //bool breakall = false;

        //    //if (gvwOrderLine.Rows.Count > 0)
        //    //{
        //    //    WMSWebService ws = new WMSWebService();
        //    //    WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
        //    //    OrderHeader.ListOrderHeader orderPacking = new OrderHeader.ListOrderHeader();
        //    //    foreach (GridViewRow gvrow in gvwOrderLine.Rows)
        //    //    {
        //    //        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
        //    //        {
        //    //            if (!is1Checked)
        //    //                is1Checked = true;

        //    //            DropDownList ddlCourier = null;
        //    //            if (ddlPackingType.SelectedValue == "1")
        //    //                ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
        //    //            else
        //    //                ddlCourier = ddlBulkCourier;

        //    //            if (ddlCourier.SelectedValue != "")
        //    //            {
        //    //                Int64 orderlineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[0]);
        //    //                Int64 orderheaderID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[1]);
        //    //                Int32 SubQty = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

        //    //                OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(orderheaderID);


        //    //                //bool res = OrderLine.UpdateOrderLine(orderlineID, null, OrderlineStatus.Packed.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

        //    //                //if (!res)
        //    //                //    OrderLine.UpdateOrderLine(orderlineID, null, OrderlineStatus.Packed.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

        //    //                //orderheader.CourierID = ddlCourier.SelectedValue;
        //    //                ////orderheader.Status = Convert.ToByte(OrderStatus.Packed);
        //    //                ////orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
        //    //                ////orderheader.UpatedDate = Globals.GetDate();
        //    //                //bool res1 = OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Packed), ddlCourier.SelectedValue, "", Convert.ToInt32(User.Identity.Name), Globals.GetDate()); //OrderHeader.UpdateOrderHeader(orderheader);

        //    //                //if (!res1)
        //    //                //    OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Packed), ddlCourier.SelectedValue, "", Convert.ToInt32(User.Identity.Name), Globals.GetDate());


        //    //                DataSet ds = GetShipDataset();
        //    //                DataRow dr = ds.Tables[0].NewRow();
        //    //                dr[0] = Convert.ToDecimal(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2]); ;
        //    //                dr[1] = orderheader.OrderLinesByOrderHeaderID[0].ProductSupplimentBySubProductSupplimentID.ProductID;
        //    //                ds.Tables[0].Rows.Add(dr);

        //    //                orderheader.CourierID = ddlCourier.SelectedValue;

        //    //                //call web service
        //    //                QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
        //    //                string strErrmsg = WMSService.wsProcessPacking(orderlineID, orderheader, warehouse, ds, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), User.Identity.Name, Globals.LoggedinUserName(), Globals.GetDate());

        //    //                bool isValidTrans = true;
        //    //                if (strErrmsg != "Success")
        //    //                    isValidTrans = false;

        //    //                //if (Convert.ToInt32(orderheader.SubOrderType) != Convert.ToInt32(SubOrderType.StockTransferOut))
        //    //                //{
        //    //                //    if (warehouse != null)
        //    //                //    {
        //    //                //        //DataSet ds = GetShipDataset();
        //    //                //        //DataRow dr = ds.Tables[0].NewRow();
        //    //                //        //dr[0] = Convert.ToDecimal(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2]); ;
        //    //                //        //dr[1] = orderheader.OrderLinesByOrderHeaderID[0].ProductSupplimentBySubProductSupplimentID.ProductID;
        //    //                //        //ds.Tables[0].Rows.Add(dr);
        //    //                //        DataSet dsResult = ws.wsShipPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), ddlCourier.SelectedValue, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);

        //    //                //        isValidTrans = false;
        //    //                //        if (dsResult.Tables.Count > 0)
        //    //                //        {
        //    //                //            if (dsResult.Tables[0].Columns.Count == 3)
        //    //                //            {
        //    //                //                WSTracking.InsertWSTracking(orderlineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), WsPackErrMsg(dsResult.Tables[0].Rows[0][2].ToString()), "Packing", Convert.ToInt32(User.Identity.Name), "");

        //    //                //                if (Convert.ToInt32(dsResult.Tables[0].Rows[0][2]) == 111)
        //    //                //                {
        //    //                //                    isValidTrans = true;
        //    //                //                }
        //    //                //                else
        //    //                //                {
        //    //                //                    ErrMsg = WsPackErrMsg(dsResult.Tables[0].Rows[0][2].ToString());

        //    //                //                    //PopupMsg("ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not packed." + ErrMsg);
        //    //                //                    //return;
        //    //                //                }

        //    //                //            }
        //    //                //            else
        //    //                //            {
        //    //                //                ErrMsg = "Invalid dataset returned by webservice.";
        //    //                //                if (dsResult.Tables[0].Rows.Count > 0)
        //    //                //                    WSTracking.InsertWSTracking(orderlineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), dsResult.Tables[0].Rows[0][0].ToString(), "Packing : failure case", Convert.ToInt32(User.Identity.Name), "");
        //    //                //                else
        //    //                //                    WSTracking.InsertWSTracking(orderlineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), "an error or no record match", "Packing : failure case", Convert.ToInt32(User.Identity.Name), "");

        //    //                //            }
        //    //                //        }
        //    //                //        else
        //    //                //            ErrMsg = "Invalid dataset returned by webservice.";

        //    //                //    }
        //    //                //    else
        //    //                //    {
        //    //                //        isValidTrans = false;
        //    //                //        ErrMsg = "Warehouse detailes are not available.";

        //    //                //    }
        //    //                //}

        //    //                if (((byte)orderheader.Status == (byte)OrderStatus.Packed) || ((byte)orderheader.Status == (byte)OrderStatus.Ready_to_ship) || ((byte)orderheader.Status == (byte)OrderStatus.Delivered))
        //    //                {
        //    //                    isValidTrans = false;
        //    //                    ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //    //                    gvrow.ToolTip = "Shipment already packed.";
        //    //                    gvrow.ForeColor = System.Drawing.Color.Red;
        //    //                    ((Label)gvrow.FindControl("lblStatus")).Text = "Packed";

        //    //                    // PopupMsg(gvrow.ToolTip);
        //    //                    // return;

        //    //                }


        //    //                if (isValidTrans)
        //    //                {
        //    //                    orderPacking.Add(orderheader.Clone());

        //    //                    ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
        //    //                    ddlCourier.Enabled = false;
        //    //                    gvrow.ForeColor = System.Drawing.Color.Green;
        //    //                    gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " packed successfully.";
        //    //                    ((Label)gvrow.FindControl("lblStatus")).Text = "Packed";

        //    //                }
        //    //                else
        //    //                {
        //    //                    if (!hasErrors)
        //    //                        hasErrors = true;

        //    //                    gvrow.ForeColor = System.Drawing.Color.Red;
        //    //                    if (((Label)gvrow.FindControl("lblStatus")).Text != "Packed")
        //    //                        gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not packed." + errorMessage;
        //    //                    else
        //    //                        gvrow.ToolTip = "Shipment already packed.";

        //    //                    //PopupMsg(gvrow.ToolTip);
        //    //                    //return;

        //    //                    errorMessage = gvrow.ToolTip;
        //    //                    breakall = true;
        //    //                    break;
        //    //                }
        //    //            }
        //    //            else
        //    //            {
        //    //                if (isValid)
        //    //                    isValid = false;

        //    //                //PopupMsg("Please select courier service provider.");
        //    //                //return;
        //    //                gvrow.ForeColor = System.Drawing.Color.Red;
        //    //                gvrow.ToolTip = "Please select courier service provider.";
        //    //                errorMessage = "Please select courier service provider.";
        //    //                breakall = true;
        //    //                break;
        //    //            }
        //    //        }
        //    //    }


        //    //    if (breakall)
        //    //    {
        //    //        PopupMsg(errorMessage);
        //    //    }
        //    //    else if (!is1Checked)
        //    //    {
        //    //        PopupMsg("Please select items to be packed.");
        //    //    }
        //    //    else if (!isValid)
        //    //    {
        //    //        PopupMsg("Please select courier service provider.");
        //    //    }
        //    //    else if (isValid && is1Checked)
        //    //    {
        //    //        if (!hasErrors)
        //    //        {
        //    //            if (ViewState["LastSearchBy"] != null)
        //    //            {
        //    //                if (ViewState["LastSearchBy"].ToString() == "Mixed")
        //    //                {
        //    //                    lastSearch = "Mixed";
        //    //                    GetDataFromWebservice(false);
        //    //                }
        //    //                else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
        //    //                {
        //    //                    lastSearch = "SearchByShip";
        //    //                    isSearchByShip = true;
        //    //                    GetDataFromWebservice(true);
        //    //                }
        //    //                else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
        //    //                {
        //    //                    lastSearch = "SearchByProd";
        //    //                    isSearchByShip = false;
        //    //                    GetDataFromWebservice(true);
        //    //                }
        //    //                else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
        //    //                {
        //    //                    lastSearch = "SearchByReship";
        //    //                    GetDataFromWebservice(false);
        //    //                }
        //    //                else
        //    //                {
        //    //                    lastSearch = "SearchByWMSSO";
        //    //                    GetDataFromWebservice(false);
        //    //                }
        //    //            }
        //    //            else
        //    //                showAll();

        //    //            Session["PrintPackingLabel"] = orderPacking;
        //    //            this.PopupMsg("Packing Completed for selected items.");
        //    //        }
        //    //        else
        //    //        {
        //    //            this.PopupMsg("Some Items, which are marked with RED color, are not packed.");
        //    //        }
        //    //    }

        //    //    HideAndSeek();
        //    //}
        //}

        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string ErrMsg = "";
            bool hasErrors = false;

            if (ddlPackingType.SelectedValue == "2")
                if (ddlBulkCourier.SelectedValue == "")
                {
                    ErrMsg = "Please Select Courier";
                    PopupMsg(ErrMsg);
                    return;
                }

            bool breakall = false;

            if (gvwOrderLine.Rows.Count > 0)
            {
                //WMSWebService ws = new WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                OrderHeader.ListOrderHeader orderPacking = new OrderHeader.ListOrderHeader();
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        DropDownList ddlCourier = null;
                        if (ddlPackingType.SelectedValue == "1")
                            ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
                        else
                            ddlCourier = ddlBulkCourier;

                        if (ddlCourier.SelectedValue != "")
                        {
                            Int64 orderlineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[0]);
                            Int64 orderheaderID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[1]);
                            Int32 SubQty = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                            OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(orderheaderID);


                            //bool res = OrderLine.UpdateOrderLine(orderlineID, null, OrderlineStatus.Packed.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            //if (!res)
                            //    OrderLine.UpdateOrderLine(orderlineID, null, OrderlineStatus.Packed.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            //orderheader.CourierID = ddlCourier.SelectedValue;
                            ////orderheader.Status = Convert.ToByte(OrderStatus.Packed);
                            ////orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            ////orderheader.UpatedDate = Globals.GetDate();
                            //bool res1 = OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Packed), ddlCourier.SelectedValue, "", Convert.ToInt32(User.Identity.Name), Globals.GetDate()); //OrderHeader.UpdateOrderHeader(orderheader);

                            //if (!res1)
                            //    OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Packed), ddlCourier.SelectedValue, "", Convert.ToInt32(User.Identity.Name), Globals.GetDate());


                            DataSet ds = GetShipDataset();
                            DataRow dr = ds.Tables[0].NewRow();
                            dr[0] = Convert.ToDecimal(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2]); ;
                            dr[1] = orderheader.OrderLinesByOrderHeaderID[0].ProductSupplimentBySubProductSupplimentID.ProductID;
                            ds.Tables[0].Rows.Add(dr);

                            orderheader.CourierID = ddlCourier.SelectedValue;

                            //call web service
                            QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                            string strErrmsg = WMSService.wsProcessPacking(orderlineID, orderheader, warehouse, ds, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), User.Identity.Name, Globals.LoggedinUserName(), Globals.GetDate());

                            bool isValidTrans = true;
                            if (strErrmsg != "Success")
                                isValidTrans = false;

                            //if (Convert.ToInt32(orderheader.SubOrderType) != Convert.ToInt32(SubOrderType.StockTransferOut))
                            //{
                            //    if (warehouse != null)
                            //    {
                            //        //DataSet ds = GetShipDataset();
                            //        //DataRow dr = ds.Tables[0].NewRow();
                            //        //dr[0] = Convert.ToDecimal(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2]); ;
                            //        //dr[1] = orderheader.OrderLinesByOrderHeaderID[0].ProductSupplimentBySubProductSupplimentID.ProductID;
                            //        //ds.Tables[0].Rows.Add(dr);
                            //        DataSet dsResult = ws.wsShipPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), ddlCourier.SelectedValue, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);

                            //        isValidTrans = false;
                            //        if (dsResult.Tables.Count > 0)
                            //        {
                            //            if (dsResult.Tables[0].Columns.Count == 3)
                            //            {
                            //                WSTracking.InsertWSTracking(orderlineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), WsPackErrMsg(dsResult.Tables[0].Rows[0][2].ToString()), "Packing", Convert.ToInt32(User.Identity.Name), "");

                            //                if (Convert.ToInt32(dsResult.Tables[0].Rows[0][2]) == 111)
                            //                {
                            //                    isValidTrans = true;
                            //                }
                            //                else
                            //                {
                            //                    ErrMsg = WsPackErrMsg(dsResult.Tables[0].Rows[0][2].ToString());

                            //                    //PopupMsg("ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not packed." + ErrMsg);
                            //                    //return;
                            //                }

                            //            }
                            //            else
                            //            {
                            //                ErrMsg = "Invalid dataset returned by webservice.";
                            //                if (dsResult.Tables[0].Rows.Count > 0)
                            //                    WSTracking.InsertWSTracking(orderlineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), dsResult.Tables[0].Rows[0][0].ToString(), "Packing : failure case", Convert.ToInt32(User.Identity.Name), "");
                            //                else
                            //                    WSTracking.InsertWSTracking(orderlineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), "an error or no record match", "Packing : failure case", Convert.ToInt32(User.Identity.Name), "");

                            //            }
                            //        }
                            //        else
                            //            ErrMsg = "Invalid dataset returned by webservice.";

                            //    }
                            //    else
                            //    {
                            //        isValidTrans = false;
                            //        ErrMsg = "Warehouse detailes are not available.";

                            //    }
                            //}

                            if (((byte)orderheader.Status == (byte)OrderStatus.Packed) || ((byte)orderheader.Status == (byte)OrderStatus.Ready_to_ship) || ((byte)orderheader.Status == (byte)OrderStatus.Delivered))
                            {
                                isValidTrans = false;
                                ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                gvrow.ToolTip = "Shipment already packed.";
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                ((Label)gvrow.FindControl("lblStatus")).Text = "Packed";

                                // PopupMsg(gvrow.ToolTip);
                                // return;

                            }


                            if (isValidTrans)
                            {

                                orderPacking.Add(orderheader.Clone());

                                ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                ddlCourier.Enabled = false;
                                gvrow.ForeColor = System.Drawing.Color.Green;
                                gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " packed successfully.";
                                ((Label)gvrow.FindControl("lblStatus")).Text = "Packed";

                            }
                            else
                            {
                                if (!hasErrors)
                                    hasErrors = true;

                                gvrow.ForeColor = System.Drawing.Color.Red;
                                if (((Label)gvrow.FindControl("lblStatus")).Text != "Packed")
                                    gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not packed." + ErrMsg;
                                else
                                    gvrow.ToolTip = "Shipment already packed.";

                                //PopupMsg(gvrow.ToolTip);
                                //return;

                                ErrMsg = gvrow.ToolTip;
                                breakall = true;
                                break;
                            }
                        }
                        else
                        {
                            if (isValid)
                                isValid = false;

                            //PopupMsg("Please select courier service provider.");
                            //return;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Please select courier service provider.";
                            ErrMsg = "Please select courier service provider.";
                            breakall = true;
                            break;
                        }
                    }
                }


                if (breakall)
                {
                    PopupMsg(ErrMsg);
                }
                else if (!is1Checked)
                {
                    PopupMsg("Please select items to be packed.");
                }
                else if (!isValid)
                {
                    PopupMsg("Please select courier service provider.");
                }
                else if (isValid && is1Checked)
                {
                    if (!hasErrors)
                    {
                        if (ViewState["LastSearchBy"] != null)
                        {
                            if (ViewState["LastSearchBy"].ToString() == "Mixed")
                            {
                                lastSearch = "Mixed";
                                GetDataFromWebservice(false);
                            }
                            else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                            {
                                lastSearch = "SearchByShip";
                                isSearchByShip = true;
                                GetDataFromWebservice(true);
                            }
                            else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                            {
                                lastSearch = "SearchByProd";
                                isSearchByShip = false;
                                GetDataFromWebservice(true);
                            }
                            else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                            {
                                lastSearch = "SearchByReship";
                                GetDataFromWebservice(false);
                            }
                            else
                            {
                                lastSearch = "SearchByWMSSO";
                                GetDataFromWebservice(false);
                            }
                        }
                        else
                            showAll();

                        Session["PrintPackingLabel"] = orderPacking;
                        this.PopupMsg("Packing Completed for selected items.");
                    }
                    else
                    {
                        this.PopupMsg("Some Items, which are marked with RED color, are not packed.");
                    }
                }

                HideAndSeek();
            }
        }

        #endregion

        private const int MAXROWS = System.Int32.MaxValue / 2;
        Courier.ListCourier Couriers = new Courier.ListCourier();

        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            btnPacked.Visible = this.IsInRole(Modules.Packing, AccessLevel.WriteAccess);
            if (Page.IsPostBack)
                return;

            Couriers = Courier.GetCouriers();
            foreach (Courier courier in Couriers)
            {
                ddlBulkCourier.Items.Add(new ListItem(courier.Fullname, courier.ID));
            }

            var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductDesc") select product;
            ddlProductSupplimentProductSupplimentIDList.DataSource = productname.AsDataView();
            ddlProductSupplimentProductSupplimentIDList.DataBind();
            ddlProductName1.DataSource = productname.AsDataView();
            ddlProductName1.DataBind();
            ddlProductCode.DataSource = products.AsDataView();
            ddlProductCode.DataBind();
            ddlProductCode1.DataSource = products.AsDataView();
            ddlProductCode1.DataBind();

            ////Product Binding
            //var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();

            //foreach (var item in dataset.Tables[0].AsEnumerable().Where(t => string.IsNullOrEmpty(t.Field<string>("DefaultLookUpText"))))
            //{
            //    item["DefaultLookUpText"] = "Not Available";
            //}

            //Session["ProductDataSet"] = dataset;

            //panelButton.Visible = false;


            //var productDataSet = Session["ProductDataSet"] as DataSet;

            //if (productDataSet != null)
            //{
            //    var products = (from product in productDataSet.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product);
            //    var productname = (from product in productDataSet.Tables[0].AsEnumerable() orderby product.Field<string>("DefaultLookUpText") select product);

            //    ddlProductSupplimentProductSupplimentIDList.DataSource = productname.AsDataView();
            //    ddlProductSupplimentProductSupplimentIDList.DataBind();

            //    ddlProductCode.DataSource = products.AsDataView();
            //    ddlProductCode.DataBind();

            //    ddlProductName1.DataSource = productname.AsDataView();
            //    ddlProductName1.DataBind();

            //    ddlProductCode1.DataSource = products.AsDataView();
            //    ddlProductCode1.DataBind();
            //}

            //var items = Session["WMS_ProductXML"] as List<ProductXML>;

            //if (items == null)
            //{
            //    using (var sr = new StreamReader(Server.MapPath(ConfigurationManager.AppSettings["XMLFolder"] + @"WMS_ProductSuppliments.xml")))
            //    {
            //        var deserializer = new XmlSerializer(typeof(List<ProductXML>));
            //        items = (List<ProductXML>)deserializer.Deserialize(sr);
            //    }
            //}

            //ddlProductSupplimentProductSupplimentIDList.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProductSupplimentProductSupplimentIDList.DataBind();

            //ddlProductCode.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode.DataBind();

            //ddlProductName1.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProductName1.DataBind();

            //ddlProductCode1.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode1.DataBind();

            //var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            //var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            //var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductDesc") select product;
            //ddlProductSupplimentProductSupplimentIDList.DataSource = productname.AsDataView();
            //ddlProductSupplimentProductSupplimentIDList.DataBind();
            //ddlProductName1.DataSource = productname.AsDataView();
            //ddlProductName1.DataBind();
            //ddlProductCode.DataSource = products.AsDataView();
            //ddlProductCode.DataBind();
            //ddlProductCode1.DataSource = products.AsDataView();
            //ddlProductCode1.DataBind();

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

            //ddlProductSupplimentProductSupplimentIDList.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProductSupplimentProductSupplimentIDList.DataBind();

            //ddlProductCode1.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode1.DataBind();

            //ddlProductName1.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProductName1.DataBind();
        }

        protected void btnRefreshProd_Click(object sender, EventArgs e)
        {
            string selectprodid = "";
            DataSet products = base.GetSelectProduct(((DataSet)Session["dt"]), ddlProductCode, ref selectprodid);

            ddlProductSupplimentProductSupplimentIDList.DataSource = products;
            ddlProductSupplimentProductSupplimentIDList.DataBind();
            ddlProductSupplimentProductSupplimentIDList.SelectedValue = selectprodid;

            ddlProductCode.DataSource = products;
            ddlProductCode.DataBind();
            ddlProductCode.SelectedValue = selectprodid;
            ddlProductName1.DataSource = products;
            ddlProductName1.DataBind();
            ddlProductName1.SelectedValue = selectprodid;
            ddlProductCode1.DataSource = products;
            ddlProductCode1.DataBind();
            ddlProductCode1.SelectedValue = selectprodid;
        }
        private void showAll()
        {
            var orderlines = new OrderLine.ListOrderLine();
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1R4), Convert.ToInt32(SubOrderType.Y1R4), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null));

            gvwOrderLine.DataSource = orderlines;
            gvwOrderLine.DataBind();
            panelButton.Visible = gvwOrderLine.Rows.Count != 0;
            lblTotalShipments.Text = "Total shipments: " + gvwOrderLine.Rows.Count.ToString();
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            showAll();
        }


        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=ShipSearchTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipSearchTemplate.xls"));
            Response.End();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            try
            {
                bool istrue = false;
                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count == 1)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row[0] != DBNull.Value)
                            {
                                if (Globals.IsNumeric(row[0]))
                                {
                                    lstSearchValues.Items.Add(new ListItem(row[0].ToString()));
                                }
                            }
                        }
                    }
                }

                if (lstSearchValues.Items.Count > 0)
                {
                    lstSearchValues.Visible = true;
                    btnRemoveSearchByShip.Visible = true;
                    btnSearchByShip.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrMsg = ex.Message;
                this.PopupMsg(ErrMsg);
            }
        }


        protected void gvwOrderLine_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderLine_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        #region  commented Packing code

        //protected void btnPacked_Click(object sender, EventArgs e)
        //{
        //    bool isValid = true;
        //    bool is1Checked = false;
        //    string ErrMsg = "";
        //    Hashtable ht = new Hashtable();


        //    Inventory.ListInventory inventoryList = new Inventory.ListInventory();
        //    OrderLine.ListOrderLine orderlineList = new OrderLine.ListOrderLine();

        //    if (gvwOrderLine.Rows.Count > 0)
        //    {             
        //        foreach (GridViewRow gvrow in gvwOrderLine.Rows)
        //        {
        //            if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
        //            {
        //                if (!is1Checked)
        //                    is1Checked = true;

        //                DropDownList ddlLocation = ((DropDownList)gvrow.FindControl("ddlLocation"));
        //                if (ddlLocation.SelectedValue != "")
        //                {

        //                    Inventory inventory = Inventory.GetInventoryByID(ddlLocation.SelectedValue);
        //                    if (inventory.Quantity >= Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text))
        //                    {
        //                        if (!inventory.ReservedQuantity.HasValue)
        //                            inventory.ReservedQuantity = 0;
        //                        inventory.ReservedQuantity = inventory.ReservedQuantity + Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
        //                        inventory.Quantity = inventory.Quantity - Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
        //                        inventoryList.Add(inventory.Clone());

        //                        OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
        //                        orderline.LineInfo = ddlLocation.SelectedValue;
        //                        orderline.Status = OrderlineStatus.Packing.ToString();
        //                        orderlineList.Add(orderline.Clone());
        //                        ht.Add(orderline.OrderLineID, inventory.LocationID);
        //                    }
        //                    else
        //                    {
        //                        gvrow.ForeColor = System.Drawing.Color.Red;
        //                        if (isValid)
        //                            isValid = false;
        //                        ErrMsg = "Insufficient Inventory at selected Location.";
        //                        break;
        //                    }
        //                }
        //                else
        //                {
        //                     gvrow.ForeColor = System.Drawing.Color.Red;
        //                     if (isValid)
        //                        isValid = false;

        //                    if (ddlLocation.Items.Count > 1)
        //                        ErrMsg = "Location not specified for picking";
        //                    else
        //                        ErrMsg = "Stock not available for the selected Product.";

        //                    break;
        //                }
        //            }                    
        //        }

        //        if (!isValid)
        //        {
        //            PopupMsg(ErrMsg);
        //        }
        //         else if(!is1Checked)
        //        {
        //            PopupMsg("Please select Items to be picked.");
        //        }
        //        else if (isValid && is1Checked)
        //        {
        //            using (TransactionScope scope = new TransactionScope())
        //            {
        //                foreach (Inventory inv in inventoryList)
        //                {
        //                    Inventory.UpdateInventory(inv);
        //                }

        //                foreach (OrderLine order in orderlineList)
        //                {
        //                    ProductTransaction.InsertProductTransaction(order.LineInfo, order.SubQuantity, Globals.GetDate(), Convert.ToInt64(ht[order.OrderLineID]), null,
        //                        Convert.ToInt32(TransactionType.Stock_Reserve), order.OrderHeaderID, this.CurrentWarehouseID,
        //                        Convert.ToInt32(User.Identity.Name), Globals.GetDate());

        //                    OrderLine.UpdateOrderLine(order);
        //                }
        //               scope.Complete();
        //            }
        //            gvwOrderLine.DataBind();
        //            btnPacked.Visible = gvwOrderLine.Rows.Count != 0;
        //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPicklist.aspx?flag=1\' width=\'900px\' height=\'500px\' title=\'Print Picklist\' ></iframe>');',1000);"), true);
        //        }
        //    } 
        //}

        //string orderno = "";

        #endregion


        protected void btnScanner_Click(object sender, EventArgs e)
        {
            string LMID = "";
            if (txtScanner.Text != "")
            {
                LMID = txtScanner.Text;
                if (LMID.Length == 12)
                {
                    Inventory inventory = Inventory.GetInventoryByID(LMID);
                    if (inventory != null)
                    {
                        int ReservedQty = 0;
                        if (inventory.ReservedQuantity.HasValue)
                            ReservedQty = Convert.ToInt32(inventory.ReservedQuantity);

                        foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                        {
                            if (ReservedQty > 0)
                            {
                                string rowLMID = ((HiddenField)gvrow.FindControl("hdnLMID")).Value;

                                if (LMID.Equals(rowLMID))
                                {
                                    CheckBox chk = ((CheckBox)gvrow.FindControl("chkCheck"));
                                    int rowQty = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
                                    if (chk.Checked)
                                        ReservedQty = ReservedQty - rowQty;
                                    else
                                    {
                                        if (rowQty <= ReservedQty)
                                        {
                                            chk.Checked = true;
                                            ReservedQty = ReservedQty - rowQty;
                                        }
                                    }

                                }
                            }
                            else
                            {
                                break;
                            }

                        }

                    }
                }
                else
                {
                    txtScanner.Text = "";
                }
            }

            txtScanner.Text = "";
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_watcher", "setTimeout('ScannerDetector();',1000);document.getElementById('ctl00_MainContent_txtScanner').focus();", true);
        }


        private void HideAndSeek()
        {
            if (ViewState["LastSearchBy"] != null)
            {
                if (ViewState["LastSearchBy"].ToString() == "SearchByWMSSO")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""3"");',1000);", true);
                }
                else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""2"")',1000);", true);
                }
            }
        }

        protected void btnRevertShipments_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            bool isSuccess = false;
            bool isPartial = false;

            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            {
                if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                {
                    if (!is1Checked)
                        is1Checked = true;

                    Int64 orderlineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[0]);
                    Int64 orderheaderID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[1]);
                    Int32 SubQty = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
                    Inventory.ListInventory inventoryList = new Inventory.ListInventory();

                    bool isAllSuccess = true;

                    OrderLine orderline = OrderLine.GetOrderLineByID(orderlineID);
                    if (orderline != null)
                    {
                        if (!String.IsNullOrEmpty(orderline.Description))
                        {
                            string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
                            if (LMID_Qty.Length > 0)
                            {
                                foreach (string lmid_qty in LMID_Qty)
                                {
                                    string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                                    if (LMID_AND_Qty.Length == 2)
                                    {
                                        Inventory inventory = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                                        if (inventory != null)
                                        {
                                            if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                            {
                                                //inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                //inventory.Quantity = (int)inventory.Quantity +  Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                inventoryList.Add(inventory);
                                            }
                                            else
                                                isAllSuccess = false;
                                        }
                                        else
                                            isAllSuccess = false;
                                    }
                                    else
                                        isAllSuccess = false;
                                }
                            }
                            else
                                isAllSuccess = false;
                        }
                        else
                            isAllSuccess = false;
                    }

                    if (!isAllSuccess)
                    {
                        isAllSuccess = true;
                        isPartial = true;
                    }

                    if (!isAllSuccess)
                    {
                        isPartial = true;
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not cancelled, some of the Inventory Items can not be found.";
                    }
                    else
                    {
                        foreach (Inventory inv in inventoryList)
                        {
                            Inventory.UpdateInventory(inv.LMID, inv.UpdatedBy.Value, -inv.UpdatedBy.Value, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            //if (orderline.OrderHeaderByOrderHeaderID.SubOrderType.Value == (int)SubOrderType.SO)
                            //    Inventory.InsertInventory(Globals.GetUniqueKey(), inv.ProductSupplimentID, inv.UpdatedBy.Value, 0, inv.UOM, inv.BatchNo, null, inv.StockTypeID, inv.SubStockTypeID, inv.PutawayDate, InventoryStatus.Unpacked.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), inv.OrderLineID, inv.AuditID, inv.LotNo, inv.ExpiryDate);
                            //else
                            //    Inventory.InsertInventory(Globals.GetUniqueKey(), inv.ProductSupplimentID, inv.UpdatedBy.Value, 0, inv.UOM, inv.BatchNo, null, inv.StockTypeID, inv.SubStockTypeID, inv.PutawayDate, InventoryStatus.Reverted_StockTransfer.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), inv.OrderLineID, inv.AuditID, inv.LotNo, inv.ExpiryDate);

                            //Inventory.UpdateInventory(inv.LMID, 0, -inv.UpdatedBy.Value, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                        }

                        if (orderline.OrderHeaderByOrderHeaderID.SubOrderType.Value == (int)SubOrderType.SO)
                        {
                            OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                        }
                        else
                        {
                            OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Reverted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                            OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(QI.OrderStatus.Cancelled), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                        }

                        ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                        gvrow.ToolTip = "Shipment reverted successfully.";
                        gvrow.ForeColor = System.Drawing.Color.Green;

                        isSuccess = true;
                        gvrow.ForeColor = System.Drawing.Color.Green;
                        ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                        gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " has been  successfully unpack";


                        //update custom kit if contains shipno
                        var wmsservice = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                        if (orderline.ShipNo.HasValue)
                        {
                            var shipno = Convert.ToDecimal(orderline.ShipNo);
                            wmsservice.UpdateCustomKitFGTransActiveStatus(shipno, 3, false, Globals.LoggedinUserID().Value);
                        }

                        OrderLine.DeleteOrderLine(orderlineID);
                        OrderHeader.DeleteOrderHeader(orderheaderID);

                        PopupMsg("Shipment have been successfully unpack");
                    }
                }
            }
            if (!is1Checked)
            {
                PopupMsg("Please select item/s to be unpack");
            }
            else
            {
                if (isSuccess)
                {
                    if (isPartial)
                    {
                        PopupMsg("Some of selected item/s have been unpacked");
                    }
                    else
                    {
                        PopupMsg("Selected item/s have been unpacked.");
                    }

                    if (ViewState["LastSearchBy"] != null)
                    {
                        if (ViewState["LastSearchBy"].ToString() == "Mixed")
                        {
                            lastSearch = "Mixed";
                            GetDataFromWebservice(false);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                        {
                            lastSearch = "SearchByShip";
                            isSearchByShip = true;
                            GetDataFromWebservice(true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                        {
                            lastSearch = "SearchByProd";
                            isSearchByShip = false;
                            GetDataFromWebservice(true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                        {
                            lastSearch = "SearchByReship";
                            GetDataFromWebservice(false);
                        }
                        else
                        {
                            lastSearch = "SearchByWMSSO";
                            GetDataFromWebservice(false);
                        }
                    }
                }
            }
        }

        private DataSet GetShipDataset()
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");
            dt.Columns.Add("ProdCode");
            ds.Tables.Add(dt);

            return ds;
        }

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //if (lastSearch == "SearchByWMSSO")
                //    e.Row.Cells[11].Text = "To Warehouse";
                //else
                //    e.Row.Cells[11].Text = "IRID";

                if (Couriers.Count == 0)
                    Couriers = Courier.GetCouriers();
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderLine orderline = e.Row.DataItem as OrderLine;
                if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                    e.Row.Cells[11].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;

                var lblItemNo = e.Row.FindControl("lblItemNo") as Label;
                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;

                if (lblItemNo != null)
                {
                    if (orderline.PutAwayQuantity.HasValue && orderline.PutAwayQuantity.Value != 0)
                        lblItemNo.Text = orderline.PutAwayQuantity.Value.ToString();
                    else if (orderline.ItemNoOfPO.HasValue && orderline.ItemNoOfPO.Value != 0)
                        lblItemNo.Text = orderline.ItemNoOfPO.Value.ToString();
                    else
                        lblItemNo.Text = string.Empty;
                }

                if (Couriers.Count > 0)
                {
                    DropDownList ddl = ((DropDownList)e.Row.FindControl("ddlCourier"));
                    foreach (Courier courier in Couriers)
                    {
                        ddl.Items.Add(new ListItem(courier.Fullname, courier.ID));
                    }
                    ddl.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
                }

                if (ckbCusKit != null)
                {
                    ckbCusKit.Checked = (orderline.IsCusKit.HasValue && orderline.IsCusKit.Value != 0);
                }
            }
        }



        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
            lblTotalShipments.Text = "Total shipments: " + gvwOrderLine.Rows.Count.ToString();
        }


        bool isSearchByShip = true;
        protected void btnBultSearch_Click(object sender, EventArgs e)
        {
            if (((Button)sender).ID == "btnSearchByShip")
            {
                lastSearch = "SearchByShip";
                isSearchByShip = true;
            }
            else
            {
                lastSearch = "SearchByProd";
                isSearchByShip = false;
            }
            GetDataFromWebservice(true);
            lblTotalShipments.Text = "Total shipments: " + gvwOrderLine.Rows.Count.ToString();
        }

        private void GetDataFromWebservice(bool isBulkSearch)
        {

            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;

            if (lastSearch.Equals("SearchByWMSSO"))
                call2Ws = false;

            if (lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (call2Ws)
            {

                #region Normal search

                int YearFrom = 0;
                if (txtYearFrom.Text != "")
                    YearFrom = Convert.ToInt32(txtYearFrom.Text);

                int YearTo = 0;
                if (txtYearTo.Text != "")
                    YearTo = Convert.ToInt32(txtYearTo.Text);
                int WeekFrom = 0;
                if (txtWeekFrom.Text != "")
                    WeekFrom = Convert.ToInt32(txtWeekFrom.Text);
                int weekTo = 0;
                if (txtToWeek.Text != "")
                    weekTo = Convert.ToInt32(txtToWeek.Text);

                decimal shipno = 0;
                if (txtShipNo.Text != "")
                {
                    shipno = Convert.ToDecimal(txtShipNo.Text);
                }


                string Status = "Normal Outstanding";


                if (ddlPOType.SelectedValue == "1")
                    Status = "Normal Outstanding";
                else if (ddlPOType.SelectedValue == "2")
                    Status = "Re-Shipment";
                else
                    Status = OrderStatus.Pending.ToString();


                #endregion

                #region Bulk Search

                int SearchType = 1;
                StringBuilder Searchlist = new StringBuilder();

                if (isSearchByShip)
                {
                    SearchType = 1;
                    foreach (ListItem lt in lstSearchValues.Items)
                    {
                        Searchlist.Append(lt.Value + ",");
                    }
                }
                else
                {
                    SearchType = 2;
                    foreach (ListItem lt in lstProducts.Items)
                    {
                        Searchlist.Append(lt.Value + ",");
                    }
                }

                if (isBulkSearch)
                {
                    if (Searchlist.Length <= 0)
                    {
                        if (SearchType == 1)
                            lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                        else
                            lblMsg.Text = "Please add list of Products  to search list  before you search.";

                        return;
                    }
                }

                #endregion

                // Get Data from WMS
                SubOrderType subOrderType = SubOrderType.SO;
                if (ddlPOType.SelectedValue == "1")
                    subOrderType = SubOrderType.SO;
                else if (ddlPOType.SelectedValue == "2")
                    subOrderType = SubOrderType.ReShipment;
                else if (ddlPOType.SelectedValue == "3")
                    subOrderType = SubOrderType.StockTransferOut;

                OrderLine.ListOrderLine result = new OrderLine.ListOrderLine();

                if (isBulkSearch)
                {
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1R4), Convert.ToInt32(SubOrderType.Y1R4), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null));

                    gvwOrderLine.DataSource = result;
                    Couriers = Courier.GetCouriers();
                    gvwOrderLine.DataBind();
                    panelButton.Visible = gvwOrderLine.Rows.Count != 0;
                }
                else
                {
                    Int64? ProductID = null;

                    if (GetProductCodeSelectedValue() != "")
                        ProductID = Convert.ToInt64(GetProductCodeSelectedValue());

                    //if (ddlProductCode.SelectedValue != "")
                    //    ProductID = Convert.ToInt64(ddlProductCode.SelectedValue);

                    DateTime? orderdate = null;
                    int? userid = null;

                    //if (ddlUserUserIDList.SelectedValue != "")
                    //    userid = Convert.ToInt32(ddlUserUserIDList.SelectedValue);

                    if (txtOrderDate.Text != "")
                        orderdate = Convert.ToDateTime(txtOrderDate.Text);

                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1R4), Convert.ToInt32(SubOrderType.Y1R4), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));

                    gvwOrderLine.DataSource = result;
                    Couriers = Courier.GetCouriers();
                    gvwOrderLine.DataBind();
                    panelButton.Visible = gvwOrderLine.Rows.Count != 0;
                }
            }
            else
            {
                Int64? ProductID = null;
                if (lastSearch != "SearchByReship")
                {
                    gvwOrderLine.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, null, null, null);
                }
                else
                {
                    gvwOrderLine.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, null, null, null);
                }

                Couriers = Courier.GetCouriers();
                gvwOrderLine.DataBind();

                panelButton.Visible = gvwOrderLine.Rows.Count != 0;
            }

            // lblMsg.Text = ErrorMsg;
            lblTotalShipments.Text = "Total shipments: " + gvwOrderLine.Rows.Count.ToString();
        }

        protected void btnAddSearch_Click(object sender, EventArgs e)
        {
            if (((Button)sender).ID == "btnAddSearchByShip")
            {
                if (txtSearchValue.Text != "")
                {
                    if (lstSearchValues.Items.FindByText(txtSearchValue.Text) == null)
                        lstSearchValues.Items.Add(new ListItem(txtSearchValue.Text));
                }

                if (lstSearchValues.Items.Count > 0)
                {
                    lstSearchValues.Visible = true;
                    btnRemoveSearchByShip.Visible = true;
                    btnSearchByShip.Visible = true;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(GetProductCode1SelectedValue()))
                {
                    var productSupplimentID = Convert.ToInt64(GetProductCode1SelectedValue());
                    var productSuppliment = ProductSuppliment.GetProductSupplimentByID(productSupplimentID);

                    if (lstProducts.Items.FindByText(productSuppliment.DefaultLookUpText.ToString()) == null)
                        lstProducts.Items.Add(new ListItem(productSuppliment.DefaultLookUpText.ToString(), productSuppliment.ProductSupplimentID.ToString()));
                }

                if (lstProducts.Items.Count > 0)
                {
                    lstProducts.Visible = true;
                    btnRemoveSearchByProd.Visible = true;
                    btnSearchByProd.Visible = true;
                }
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

        protected void btnBultSearchRomove_Click(object sender, EventArgs e)
        {
            if (lstSearchValues.Items.Count > 0)
            {
                if (lstSearchValues.SelectedIndex > -1)
                    lstSearchValues.Items.RemoveAt(lstSearchValues.SelectedIndex);
            }

            if (lstSearchValues.Items.Count == 0)
            {
                lstSearchValues.Visible = false;
                btnRemoveSearchByShip.Visible = false;
                btnSearchByShip.Visible = false;
            }


            if (lstProducts.Items.Count > 0)
            {
                if (lstProducts.SelectedIndex > -1)
                    lstProducts.Items.RemoveAt(lstProducts.SelectedIndex);
            }

            if (lstProducts.Items.Count == 0)
            {
                lstProducts.Visible = false;
                btnRemoveSearchByProd.Visible = false;
                btnSearchByProd.Visible = false;
            }
        }

        protected void ddlPackingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlBulkCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 2;

            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            {
                DropDownList ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
                ddlCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
            }
        }


        private string WsPackErrMsg(string errcode)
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
                res = "Different courier";
            if (errcode == "105")
                res = "Different warehouse";
            if (errcode == "106")
                res = "Invalid TCType";
            if (errcode == "107")
                res = "Invalid ShipOutDetail";
            if (errcode == "108")
                res = "Duplicate ShipNo";
            if (errcode == "109")
                res = "Not enough stock";
            if (errcode == "110")
                res = "Webservice Error";
            if (errcode == "111")
                res = "Success";

            return res;
        }

        #region Business Logic Handler

        private string GetBulkCourierSelectedValue()
        {
            string item = Request[ddlBulkCourier.UniqueID];

            return item == null ? "0" : item;
        }

        private string GetPackingTypeSelectedValue()
        {
            string item = Request[ddlPackingType.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetPOTypeSelectedValue()
        {
            string item = Request[ddlPOType.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetProductCodeSelectedValue()
        {
            string item = Request[ddlProductCode.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetProductCode1SelectedValue()
        {
            string item = Request[ddlProductCode1.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetddlProductName1SelectedValue()
        {
            string item = Request[ddlProductName1.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetProductSupplimentProductSupplimentIDListSelectedValue()
        {
            string item = Request[ddlProductSupplimentProductSupplimentIDList.UniqueID];
            return item == null ? "0" : item;
        }

        #endregion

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
                    _qndbproxy.Timeout = 5 * 60 * 1000;
                }
                return _qndbproxy;
            }
        }

        private string wsError(string errorcode)
        {
            switch (errorcode)
            {
                case "100":
                    return "Invalid Password";
                case "101":
                    return "Invalid Warehouse";
                case "102":
                    return "Invalid UserID";
                case "103":
                    return "Invalid ShipStatus";
                case "104":
                    return "Invalid ShipNo";
                case "105":
                    return "No record found";
                case "106":
                    return "Invalid TCType";
                case "107":
                    return "Not Enough Stock";
                case "110":
                    return "Webservice Error";
                default:
                    return "Successful";
            }
        }

        #endregion
    }
}