//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     13-May-2011   James               Update the Search and Pack confirm function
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
using QI.BLL.Inventory;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_packing_goods : AdminBasePage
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
       
        #region Private Member
        private const int MAXROWS = System.Int32.MaxValue / 2;

        Courier.ListCourier Couriers = new Courier.ListCourier();

        string lastSearch = "";

        bool isSearchByShip = true;

        List<string> SearchShipNos { get; set; }

        List<string> ValidShipNos { get; set; }

        decimal shipno { get; set; }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            btnPacked.Visible = this.IsInRole(Modules.Packing, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
                Couriers = Courier.GetCouriers();
                foreach (Courier courier in Couriers)
                {
                    ddlBulkCourier.Items.Add(new ListItem(courier.Fullname, courier.ID));
                }
                panelButton.Visible = false;

            }

            base.Page_Load(sender, e);

            aceProduct.ServiceMethod = "wsGetProdList";
            aceSProduct.ServiceMethod = "wsGetProdList";

            SearchShipNos = new List<string>();
            ValidShipNos = new List<string>();
            shipno = 0;
            lblInvalidShipNo.Text = String.Empty;
        }
        //protected void btnRefreshProd_Click(object sender, EventArgs e)
        //{
        //    string selectprodid = "";
        //    DataSet products = base.GetSelectProduct(((DataSet)Session["dt"]), ddlProductCode, ref selectprodid);

        //    ddlProductSupplimentProductSupplimentIDList.DataSource = products;
        //    ddlProductSupplimentProductSupplimentIDList.DataBind();
        //    ddlProductSupplimentProductSupplimentIDList.SelectedValue = selectprodid;

        //    ddlProductCode.DataSource = products;
        //    ddlProductCode.DataBind();
        //    ddlProductCode.SelectedValue = selectprodid;
        //    ddlProductName1.DataSource = products;
        //    ddlProductName1.DataBind();
        //    ddlProductName1.SelectedValue = selectprodid;
        //    ddlProductCode1.DataSource = products;
        //    ddlProductCode1.DataBind();
        //    ddlProductCode1.SelectedValue = selectprodid;
        //}
        private void showAll()
        {
            var mOrderType = new List<int>();
            var mSubOrderType = new List<int>();

            mOrderType.Add(Convert.ToInt32(OrderType.SO));
            mOrderType.Add(Convert.ToInt32(OrderType.Y105));
            mOrderType.Add(Convert.ToInt32(OrderType.NES));
            mOrderType.Add(Convert.ToInt32(OrderType.Y104));
            mOrderType.Add(Convert.ToInt32(OrderType.Y1F1));
            mOrderType.Add(Convert.ToInt32(OrderType.Y1F2));

            mSubOrderType.Add(Convert.ToInt32(SubOrderType.SO));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.Y105));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.NES));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.Y104));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.Y1F1));
            mSubOrderType.Add(Convert.ToInt32(SubOrderType.Y1F2));

            var parameter = new SearchParameters();
            parameter.validCountryCode = "";
            parameter.weekFrom = 0;
            parameter.weekTo = 0;
            parameter.yearFrom = 0;
            parameter.yearTo = 0;
            parameter.shipNo = 0;
            parameter.courier = null;
            parameter.IRID = "";
            parameter.currentWarehouseID = this.CurrentWarehouseID;

            var ds = WMSServiceProxy.GetDataFromWebServicePack("Mixed", false, parameter, (Byte)OrderStatus.Pending, OrderlineStatus.Packing, mOrderType.ToArray(), mSubOrderType.ToArray());

            Session["OutgoingPacking"] = ds;
            gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OutgoingPackingSize"].ToString());
            gvwOrderLine.DataSource = ds;
            gvwOrderLine.DataBind();

            if (gvwOrderLine.Rows.Count > 0)
            {
                btnPacked.Visible = true;
                btnPrint.Visible = true;
                //btnRevertShipment.Visible = true;
            }

            panelButton.Visible = gvwOrderLine.Rows.Count != 0;
            lblTotalShipments.Text = "Total shipments: " + ds.Count().ToString();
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
            List<string> InvalidShipNos = new List<string>();
            string ErrMsg = "";
            try
            {
                if (!fuExcel.HasFile)
                {
                    PopupMsg("Please select file to upload."); return;
                }
                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];
                var AllShipNos = new List<string>();

                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count == 1)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row[0] != DBNull.Value)
                            {
                                AllShipNos.Add(row[0].ToString());

                                if (Globals.IsNumeric(row[0]))
                                    SearchShipNos.Add(row[0].ToString());
                            }
                        }
                    }
                }
                else
                {
                    PopupMsg("There is no ShipNo in the Excel , please select a valid file to upload."); return;
                }

                lastSearch = "SearchByShip";
                isSearchByShip = true;
                GetDataFromWebservice(true);
                if (ValidShipNos.Count == 0)
                    InvalidShipNos = AllShipNos;
                else
                    InvalidShipNos = AllShipNos.Where(x => !ValidShipNos.Contains(x)).ToList();

                StringBuilder invalidShipNo = new StringBuilder();
                if (!ValidShipNos.Count.Equals(AllShipNos.Count))
                {
                    invalidShipNo.Append("Invalid Ship #: ");
                    foreach (string i in InvalidShipNos)
                    {
                        invalidShipNo.Append(i).Append(", ");
                    }
                    lblInvalidShipNo.Text = invalidShipNo.ToString().Substring(0, invalidShipNo.Length - 2);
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

       /// <summary>
       /// Modified by Kerry 2011-05-02
       /// Restructure this function
       /// WebService Function: OutgoingPackClick(ref Paramater)
       /// </summary>
       /// <param name="sender"></param>
       /// <param name="e"></param>
        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string ErrMsg = "";
            bool hasErrors = false;

            try
            {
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
                    Int64 currentWarehouseID = this.CurrentWarehouseID;
                    string userName = User.Identity.Name;
                    string loginUser = Globals.LoggedinUserName();

                    var paramater = new OutgoingPackingParameter();
                    paramater.UserID = Convert.ToInt32(userName);
                    paramater.UserName = loginUser;
                    paramater.currentWarehouseID = currentWarehouseID;

                    List<RowInfo> rowInfoList = new List<RowInfo>();
                    var orderheaderidlist = new List<long>();//For Print Packing Label Page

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

                                RowInfo rowInfo = new RowInfo();
                                rowInfo.orderlineID = orderlineID;
                                rowInfo.orderheaderID = orderheaderID;
                                rowInfo.shipNo = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2]);
                                rowInfo.courier = ddlCourier.SelectedValue;
                                rowInfoList.Add(rowInfo);                                

                                orderheaderidlist.Add(orderheaderID);//For Print Packing Label Page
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

                    paramater.rowList = rowInfoList.ToArray();

                    if (!is1Checked)
                    {
                        PopupMsg("Please select items to be packed.");
                        return;
                    }
                    else if (!isValid)
                    {
                        PopupMsg("Please select courier service provider.");
                        return;
                    }
                    //call webservice
                    string strErrorMsg = WMSServiceProxy.OutgoingPackClick(ref paramater);

                    if (strErrorMsg != "" && strErrorMsg.Length != 0)
                    {
                        foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                        {
                            if (Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2]) == paramater.errorRowShipNo)
                            {
                                if (!hasErrors)
                                    hasErrors = true;

                                gvrow.ForeColor = System.Drawing.Color.Red;
                                if (((Label)gvrow.FindControl("lblStatus")).Text != "Packed")
                                    gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not packed." + strErrorMsg;
                                else
                                    gvrow.ToolTip = "Shipment already packed.";

                                ErrMsg = gvrow.ToolTip;
                                breakall = true;
                                break;
                            }
                        }
                    }

                    if (breakall)
                    {
                        PopupMsg(ErrMsg);
                    }
                    else if (isValid && is1Checked)
                    {
                        if (!hasErrors)
                        {
                            gvwOrderLine.DataSource = null;
                            gvwOrderLine.DataBind();
                            lblTotalShipments.Text = string.Empty;

                            btnPacked.Visible = false;
                            btnPrint.Visible = false;
                            //btnRevertShipment.Visible = false;

                            if (ViewState["LastSearchBy"] != null)
                            {
                                if (ViewState["LastSearchBy"].ToString() == "Mixed")
                                {
                                    lastSearch = "Mixed";
                                }
                                else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                                {
                                    lastSearch = "SearchByShip";
                                    isSearchByShip = true;
                                }
                                else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                                {
                                    lastSearch = "SearchByProd";
                                    isSearchByShip = false;
                                }
                                else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                                {
                                    lastSearch = "SearchByReship";
                                }
                                else
                                {
                                    lastSearch = "SearchByWMSSO";
                                }
                            }                            

                            Session["PrintPackingLabel"] = orderheaderidlist;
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
            catch (Exception ex) 
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Outgoing Packing Click Occurs Error:" + ex.Message,Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(ex.Message);
            }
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
            RevertShipmentParameters parameters = new RevertShipmentParameters();
            List<ReverShipmentRowInfo> rowinfos = new List<ReverShipmentRowInfo>();

            bool is1Checked = false;

            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            {
                if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                {
                    if (!is1Checked)
                        is1Checked = true;

                    ReverShipmentRowInfo rowinfo = new ReverShipmentRowInfo();

                    rowinfo.OrderLineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[0]);
                    rowinfo.OrderHeaderID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[1]);
                    rowinfo.SubQty = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
                    rowinfo.RowIndex = gvrow.RowIndex;

                    rowinfos.Add(rowinfo);
                }
            }

            parameters.UserID = Convert.ToInt32(User.Identity.Name);
            parameters.WarehouseID = this.CurrentWarehouseID;
            parameters.RowInfo = rowinfos.ToArray();

            if (!is1Checked)
            {
                PopupMsg("Please select item/s to be unpack");
            }
            else
            {
                string errorMsg = WMSServiceProxy.OutgoingRevertShipment(ref parameters);

                if (string.IsNullOrEmpty(errorMsg))
                {
                    PopupMsg("Shipment have been successfully unpack");

                    //foreach (var index in parameters.UnpackIndexList) 
                    //{
                    //    GridViewRow gvrow = gvwOrderLine.Rows[index];

                    //    ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                    //    gvrow.ToolTip = "Shipment reverted successfully.";
                    //    gvrow.ForeColor = System.Drawing.Color.Green;
                    //}

                    if (ViewState["LastSearchBy"] != null)
                    {
                        if (ViewState["LastSearchBy"].ToString() == "Mixed")
                        {
                            lastSearch = "Mixed";
                            //GetDataFromWebservice(false);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                        {
                            lastSearch = "SearchByShip";
                            isSearchByShip = true;
                            //GetDataFromWebservice(true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                        {
                            lastSearch = "SearchByProd";
                            isSearchByShip = false;
                            //GetDataFromWebservice(true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                        {
                            lastSearch = "SearchByReship";
                            //GetDataFromWebservice(false);
                        }
                        else
                        {
                            lastSearch = "SearchByWMSSO";
                            //GetDataFromWebservice(false);
                        }
                    }

                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                    lblTotalShipments.Text = string.Empty;

                    btnPacked.Visible = false;
                    btnPrint.Visible = false;
                    //btnRevertShipment.Visible = false;
                }
                else
                {
                    GridViewRow gvrow = gvwOrderLine.Rows[parameters.errorRowIndex];
                    gvrow.ForeColor = System.Drawing.Color.Red;

                    PopupMsg(errorMsg);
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
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[12].Text = "To Warehouse";//James 2011-05-12 change index from 11 to 12
                else
                    e.Row.Cells[12].Text = "IRID";//James 2011-05-12 change index from 11 to 12

                if (Couriers.Count == 0)
                    Couriers = Courier.GetCouriers();
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //OrderLine orderline = e.Row.DataItem as OrderLine;
                //if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                //    e.Row.Cells[11].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
                //James 2011-05-12 Start
                var row = (PackingModel)e.Row.DataItem;
                if (row.SubOrderType.ToString() == SubOrderType.StockTransferOut.ToString())
                    e.Row.Cells[12].Text = row.WarehouseSuppliment == null ? string.Empty : row.WarehouseSuppliment.ToString();//James 2011-05-12 change index from 11 to 12
                else
                    e.Row.Cells[12].Text = row.IRID == null ? string.Empty : row.IRID.ToString();//James 2011-05-12 change index from 11 to 12


                var lblItemNo = e.Row.FindControl("lblItemNo") as Label;
                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;

                if (lblItemNo != null)
                {
                    lblItemNo.Text = string.Empty;
                    if (row.PutAwayQuantity != null & row.PutAwayQuantity.ToString() != "0")
                    {
                        lblItemNo.Text = row.PutAwayQuantity.ToString();
                    }
                    else if (row.ItemNoOfPO != null & row.ItemNoOfPO.ToString() != "0")
                    {
                        lblItemNo.Text = row.ItemNoOfPO.ToString();
                    }
                            //if (orderline.PutAwayQuantity.HasValue && orderline.PutAwayQuantity.Value != 0)
                            //    lblItemNo.Text = orderline.PutAwayQuantity.Value.ToString();
                            //else if (orderline.ItemNoOfPO.HasValue && orderline.ItemNoOfPO.Value != 0)
                            //    lblItemNo.Text = orderline.ItemNoOfPO.Value.ToString();
                            //else
                            //    lblItemNo.Text = string.Empty;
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
                    //ckbCusKit.Checked = (orderline.IsCusKit != 0);
                    if (row.IsCusKit == null)
                        ckbCusKit.Checked = false;
                    else
                        ckbCusKit.Checked = (row.IsCusKit != null & Convert.ToInt32(row.IsCusKit) != 0);
                }
                //James 2011-05-12 End
            }
        }




        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (txtProduct.Text == "" &&
                txtIRID.Text.Trim() == "" && txtShipNo.Text.Trim() == "" && ddlValidCountryCountryCodeList.SelectedValue == "" &&
                txtYearFrom.Text.Trim() == "" && txtYearTo.Text.Trim() == "" &&
                txtWeekFrom.Text.Trim() == "" && txtToWeek.Text.Trim() == "" && txtOrderDate.Text.Trim() == ""&& txtBatchNo.Text.Trim()=="")
            {
                PopupMsg("Please input valid parameters!");
                return;
            }
            if (txtShipNo.Text != "")
            {
                shipno = Convert.ToDecimal(txtShipNo.Text.Trim());
            }
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
        }



        protected void btnBultSearch_Click(object sender, EventArgs e)
        {
            //if (((Button)sender).ID == "btnSearchByShip")
            //{
            //    lastSearch = "SearchByShip";
            //    isSearchByShip = true;
            //    if (txtSShipNo.Text != "")
            //    {
            //        shipno = Convert.ToDecimal(txtSShipNo.Text.Trim());
            //    }
            //    GetDataFromWebservice(false);
            //    if (gvwOrderLine.Rows.Count > 0)
            //    {
            //        lblInvalidShipNo.Text = String.Empty;
            //    }
            //    else
            //    {
            //        lblInvalidShipNo.Text = String.Format("Invalid Ship No : {0}", txtSShipNo.Text);
            //    }
            //}
            //else
            //{
                lastSearch = "SearchByProd";
                isSearchByShip = false;
                GetDataFromWebservice(true);
            //}
        }
        /// <summary>
        /// Kerry 2011-05-11 GetDataFromWebService update
        /// </summary>
        /// <param name="isBulkSearch">Flag to indicate whether the search is bulk search</param>
        private void GetDataFromWebservice(bool isBulkSearch)
        {
            try
            {
                var parameter = new SearchParameters();
                var OrderTypes = new List<int>();
                var SubOrderTypes = new List<int>();
                var subOrderType = new SubOrderType();
                var searchList = new System.Text.StringBuilder();
                ViewState["LastSearchBy"] = lastSearch;

                if (lastSearch.Equals("SearchByWMSSO") || lastSearch.Equals("SearchByReship"))
                {
                    parameter.productID = null;
                }
                else if (isBulkSearch)//Contruct Bulk SearchList
                {
                    if (isSearchByShip)
                    {
                        parameter.searchType = 1;
                        foreach (String s in SearchShipNos)
                        {
                            searchList.Append(s).Append(",");
                        }
                    }
                    else
                    {
                        parameter.searchType = 2;
                        foreach (ListItem lt in lstProducts.Items)
                        {
                            searchList.Append(lt.Value).Append(",");
                        }
                    }
                    if (searchList.Length <= 0)
                    {
                        if (parameter.searchType == 1)
                            lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                        else
                            lblMsg.Text = "Please add list of Products  to search list  before you search.";

                        return;
                    }
                    parameter.searchList = searchList.ToString();
                }
                else//Not bulk Search
                {
                    var prosupplimentid = GetProductCodeSelectedValue();
                    if (prosupplimentid.Equals(0))
                    {
                        if (!String.IsNullOrEmpty(txtProduct.Text))
                        {
                            gvwOrderLine.DataSource = null;
                            gvwOrderLine.DataBind();
                            panelButton.Visible = false;
                            lblTotalShipments.Text = "Total shipments: 0";
                            PopupMsg(WsPackErrMsg("102"));
                            return;
                        }
                    }
                    parameter.yearFrom = 0;
                    if (!string.IsNullOrEmpty(txtYearFrom.Text.Trim()))
                        parameter.yearFrom = Convert.ToInt32(txtYearFrom.Text.Trim());
                    parameter.yearTo = 0;
                    if (!string.IsNullOrEmpty(txtYearTo.Text.Trim()))
                        parameter.yearTo = Convert.ToInt32(txtYearTo.Text.Trim());
                    parameter.weekFrom = 0;
                    if (!string.IsNullOrEmpty(txtWeekFrom.Text.Trim()))
                        parameter.weekFrom = Convert.ToInt32(txtWeekFrom.Text.Trim());
                    parameter.weekTo = 0;
                    if (!string.IsNullOrEmpty(txtToWeek.Text.Trim()))
                        parameter.weekTo = Convert.ToInt32(txtToWeek.Text.Trim());
                    parameter.shipNo = 0;
                    if (!string.IsNullOrEmpty(txtShipNo.Text.Trim()))
                        parameter.shipNo = Convert.ToDecimal(txtShipNo.Text.Trim());

                    var msg = Validation.CheckDateParameters(parameter.yearFrom, parameter.yearTo, parameter.weekFrom, parameter.weekTo);
                    if (!string.IsNullOrEmpty(msg))
                    {
                        PopupMsg(msg); return;
                    }

                    if (prosupplimentid != 0)
                        parameter.productID = prosupplimentid;

                    //if (ddlUserUserIDList.SelectedValue != "")
                    //parameter.userId = Convert.ToInt32(ddlUserUserIDList.SelectedValue);
                    parameter.orderDate = null;
                    if (!string.IsNullOrEmpty(txtOrderDate.Text.Trim()))
                        parameter.orderDate = Convert.ToDateTime(txtOrderDate.Text.Trim());

                    parameter.IRID = txtIRID.Text.Trim();
                    //parameter.courier = ddlCourier2.SelectedValue;
                    parameter.batchNo = txtBatchNo.Text.Trim();
                    parameter.lotNo = txtLotNo.Text.Trim();
                    parameter.validCountryCode = ddlValidCountryCountryCodeList.SelectedValue;
                }
                subOrderType = SubOrderType.SO;
                if (ddlPOType.SelectedValue == "1")
                    subOrderType = SubOrderType.SO;
                else if (ddlPOType.SelectedValue == "2")
                    subOrderType = SubOrderType.ReShipment;
                else if (ddlPOType.SelectedValue == "3")
                    subOrderType = SubOrderType.StockTransferOut;
                parameter.currentWarehouseID = this.CurrentWarehouseID;

                parameter.courier = null;
                parameter.onlyPickShipment = null;
                parameter.userId = null;

                //Search Ordertypes and subordertypes
                OrderTypes.Add(Convert.ToInt32(OrderType.SO));
                OrderTypes.Add(Convert.ToInt32(OrderType.Y105));
                OrderTypes.Add(Convert.ToInt32(OrderType.NES));
                OrderTypes.Add(Convert.ToInt32(OrderType.Y104));
                OrderTypes.Add(Convert.ToInt32(OrderType.Y1F1));
                OrderTypes.Add(Convert.ToInt32(OrderType.Y1F2));
                SubOrderTypes.Add(Convert.ToInt32(subOrderType));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y105));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.NES));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y104));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1F1));
                SubOrderTypes.Add(Convert.ToInt32(SubOrderType.Y1F2));

                //Search records where OrderHeader status = "Packed" and those OrderLine status = "Packed"

                var result = WMSServiceProxy.GetDataFromWebServicePack(lastSearch, isBulkSearch, parameter, (Byte)OrderStatus.Pending, OrderlineStatus.Packing, OrderTypes.ToArray(), SubOrderTypes.ToArray());

                Session["OutgoingPacking"] = result;
                gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OutgoingPackingSize"].ToString());
                gvwOrderLine.DataSource = result;
                gvwOrderLine.DataBind();

                //Record Down the valid shipnos
                ValidShipNos = result.Select(item => item.ShipNo).ToList();

                if (gvwOrderLine.Rows.Count > 0)
                {
                    btnPacked.Visible = true;
                    btnPrint.Visible = true;
                    //btnRevertShipment.Visible = true;
                }

                Couriers = Courier.GetCouriers();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;

                lblTotalShipments.Text = string.Format("Total shipments: {0}", result.Count());
            }
            catch (Exception ex)
            {
                var errmsg = "Packing Search Fail.";
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errmsg + "Outgoing-Ship No Process-Packing: " + ex.Message,
                    Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(errmsg);
            }
        }

        protected void btnAddSearch_Click(object sender, EventArgs e)
        {
            string ErrorMsg = lstProducts.AddSearchProduct(txtSProduct.Text, true);
            if (!String.IsNullOrEmpty(ErrorMsg))
            {
                PopupMsg(ErrorMsg);
                return;
            }
 
            if (lstProducts.Items.Count > 0)
            {
                lstProducts.Visible = true;
                btnRemoveSearchByProd.Visible = true;
                btnSearchByProd.Visible = true;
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
                res = "Please Input a valid Product.";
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

        private long GetProductCodeSelectedValue()
        {
            string value = string.Empty;

            value = Validation.GetProductCode(txtProduct.Text);

            if (!Globals.IsNumeric(value))
            {
                return 0;
            }

            var proSuppliment = WMSServiceProxy.GetProductSupplimentByCode(value);
            var proSupplimentID = proSuppliment == null ? 0 : proSuppliment.ProductSupplimentID;
            return proSupplimentID;
        }

        private string GetddlProductName1SelectedValue()
        {
            return string.Empty;
        }

        private string GetProductSupplimentProductSupplimentIDListSelectedValue()
        {
            return string.Empty;
        }

        #endregion

        /// <summary>
        /// Added for CustKit by James on 20110511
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

        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["OutgoingPacking"] == null)
                return;

            var invlist = Session["OutgoingPacking"] as PackingModel[];

            if (invlist == null)
                return;

            gvwOrderLine.PageIndex = e.NewPageIndex;
            gvwOrderLine.DataSource = invlist;
            gvwOrderLine.DataBind();
        }
    }
}