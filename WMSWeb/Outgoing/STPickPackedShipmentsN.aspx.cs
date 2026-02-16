//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     1-Jun-2011    Steven 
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
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_PickingPacked : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;
        protected void Page_Load(object sender, EventArgs e)
        {
            //Server.ScriptTimeout = 1000;

            btnConfirm.Visible = this.IsInRole(Modules.ST_Picking, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
                ddlProductSupplimentProductSupplimentIDList.DataBind();

            }
            base.Page_Load(sender, e);
        }

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     1-Jun-2011    Steven              Put the search function into webservice. Add Paging for gridview
        private void showAll()
        {
            QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
            var dsResult = WMSService.ShowAllPickPackedSO(this.CurrentWarehouseID);

            gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STPickingSize"].ToString());
            gvwOrderHeader.DataSource = dsResult;
            gvwOrderHeader.DataBind();
            
            Session["STPicking_List"] = dsResult;
        }
        //     End Revisions -------------------------------------------------------------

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

        protected void btnScanner_Click(object sender, EventArgs e)
        {
            //if (txtAirwayBill.Text != "" && txtLMID.Text != "")
            if (txtAirwayBill.Text != "")
            {
                bool isMatched = false;
                //bool isProdMatched = true;

                foreach (GridViewRow row in gvwOrderHeader.Rows)
                {
                    CheckBox chk = (CheckBox)row.FindControl("chkCheck");
                    Label lbl = (Label)row.FindControl("lblAWB");
                    //TextBox txt = (TextBox)row.FindControl("txtProdLMID");
                    lblMsg.Text = "";
                    if (!chk.Checked && lbl.Text.Equals(txtAirwayBill.Text))
                    {
                        isMatched = true;
                        chk.Checked = true;
                        row.ForeColor = System.Drawing.Color.Green;
                        /*
                        Inventory inventory = Inventory.GetInventoryByID(txtLMID.Text);
                        if (inventory != null)
                        {
                            int Qty = Convert.ToInt32(((Label)row.FindControl("lblQty")).Text);
                            Int64 ProductID = Convert.ToInt32(((HiddenField)row.FindControl("hdnProdID")).Value);

                            if (Convert.ToInt64(inventory.ProductSupplimentID) == ProductID)
                            {
                                if ((int)inventory.ReservedQuantity >= Qty)
                                {
                                    chk.Checked = true;
                                    row.ForeColor = System.Drawing.Color.Green;
                                    txt.Text = txtLMID.Text;
                                    row.ToolTip = "Matched";
                                    lblMsg.Text = "  Done.";
                                }
                                else
                                {
                                    row.ForeColor = System.Drawing.Color.Red;
                                    row.ToolTip = "Insufficient Inventory at specified location.";
                                    lblMsg.Text = "Insufficient Inventory at specified location.";
                                }
                            }
                            else
                            {
                                row.ForeColor = System.Drawing.Color.Red;
                                row.ToolTip = "Product Not Matched.";
                                lblMsg.Text = "Product Not Matched."; 

                            }
                        }
                        else
                        {
                            row.ForeColor = System.Drawing.Color.Red;
                            row.ToolTip = "Invalid LMID.";
                            lblMsg.Text = "Invalid LMID.";
                        }
                         break;
                        */

                    }
                    //else
                    //    if(!chk.Checked)
                    //        row.ForeColor = System.Drawing.Color.White;


                }
                if (!isMatched)
                    lblMsg.Text = " Not Matched";
            }
            txtAirwayBill.Text = "";
            //txtLMID.Text = "";

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh_scannerWatcher", "StartWatcher();", true);

        }


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     31-May-2011   Steven              Put the business logic into WebService/STPickPackedShipments
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string errMsg = "";

            var packedRowList = new System.Collections.Generic.List<STPickPackedShipmentsRowInfo>();
            var manualPickList = new List<ManualPickDTO>();

            try
            {
                if (gvwOrderHeader.Rows.Count < 0)
                {
                    PopupMsg("No record found!");
                    return;
                }

                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    gvrow.ForeColor = System.Drawing.Color.Black;

                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        var subProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        decimal ShipNo = Convert.ToDecimal(((Label)gvrow.FindControl("lblShipNo")).Text);

                        //Get the attribute of each row and push it into the list
                        var packedRow = new STPickPackedShipmentsRowInfo();
                        packedRow.RowIndex = gvrow.RowIndex;
                        packedRow.OrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        packedRow.OrderLineID = Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value);
                        packedRow.SubProductSupplimentID = subProductSupplimentID;
                        packedRow.SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
                        packedRowList.Add(packedRow);

                        //Get manual pick list
                        if (Session[ string.Format("ManualPick2#{0}",subProductSupplimentID) ] != null)
                        {
                            if (!manualPickList.Exists(x => x.ProductSupplimentID == subProductSupplimentID))
                            {
                                var tempManualPickList = (List<ManualPickDTO>)Session[string.Format("ManualPick2#{0}", subProductSupplimentID)];
                                manualPickList.AddRange(tempManualPickList);
                            }
                        }
                    }
                }

                if (!is1Checked)
                {
                    PopupMsg("No rows were selected.");
                    return;
                }

                //Construct the parameter.
                var parameter = new STPickPackedShipmentsParameter();
                parameter.PackedShipmentList = packedRowList.ToArray();
                parameter.ManualPickList = manualPickList.ToArray();
                parameter.ErrMsg = "";
                parameter.CurrentWarehouseID = this.CurrentWarehouseID;
                parameter.userID = Convert.ToInt32(User.Identity.Name);
                parameter.MAXROWS = MAXROWS;
                parameter.returnedRow = -1;

                QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                isValid = WMSService.STPickPackedShipments(ref parameter);
                errMsg = parameter.ErrMsg;

                #region result handler
                if (!isValid)
                {
                    if (parameter.returnedRow != -1)
                        gvwOrderHeader.Rows[parameter.returnedRow].ForeColor = System.Drawing.Color.Red;

                    PopupMsg(errMsg);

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
                else
                {
                    Session["picklist21"] = null;
                    Session["picklist22"] = null;
                    Session["ManualPick2"] = null;
                    Session["WSSoList"] = null;
                    Session["CurrentPickList"] = new System.Collections.Generic.List<Inventory>(parameter.returnedInventoryList);

                    foreach (long item in parameter.noCusKitList)
                    {
                        if (Session["ManualPick2#" + item.ToString()] != null)
                        {
                            Session.Remove("ManualPick2#" + item.ToString());
                        }
                    }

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
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                        {
                            lastSearch = "SearchByReship";
                        }
                        else
                        {
                            lastSearch = "SearchByWMSSO";
                        }
                    }

                    gvwOrderHeader.DataSource = null;
                    gvwOrderHeader.DataBind();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);
                }
                #endregion
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                PopupMsg(ex.Message);
            }
        }
        //     End Revisions -------------------------------------------------------------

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


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     3-Jun-2011    Steven              Modify corresponding variable type according to GetDataFromWebService()
        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[11].Text = "To Warehouse";
                else
                    e.Row.Cells[11].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //OrderLine orderline = e.Row.DataItem as OrderLine;
                //if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                //    e.Row.Cells[11].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;

                //var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                //if (ckbCusKit != null)
                //{
                //    ckbCusKit.Checked = (orderline.IsCusKit != 0);
                //}

                STPickPackedShipmentsModel packedShipment = e.Row.DataItem as STPickPackedShipmentsModel;
                if (packedShipment.SubOrderType == (int)SubOrderType.StockTransferOut)
                    e.Row.Cells[11].Text = packedShipment.WarehouseSuppliment;

                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                if (ckbCusKit != null)
                {
                    ckbCusKit.Checked = (packedShipment.isCusKit != null & packedShipment.isCusKit != 0);
                }
            }
        }
        //     End Revisions -------------------------------------------------------------

        #endregion


        #region Search Area

        string lastSearch = "";

        bool isSearchByShip = true;


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     1-Jun-2011    Steven              Put the search function into webservice. Add Paging for gridview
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
                Int64? ProductID = null;

                if (!string.IsNullOrEmpty(Request[ddlProductSupplimentProductSupplimentIDList.UniqueID]))
                    ProductID = Convert.ToInt64(Request[ddlProductSupplimentProductSupplimentIDList.UniqueID]);

                QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                var dsResult = WMSService.GetDataFromWebServiceSTPickPackedSO(ProductID, ddlValidCountryCountryCodeList.SelectedValue, this.CurrentWarehouseID, ddlCourier.SelectedValue, txtBatchNo.Text.Trim(), lastSearch);
               
                Session["STPicking_List"] = dsResult;
                gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STPickingSize"].ToString());
                gvwOrderHeader.DataSource = dsResult;
                gvwOrderHeader.DataBind();
            }
        }
        //     End Revisions -------------------------------------------------------------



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

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            int k = 0;
            try
            {
                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count > 1)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (dr[0] != DBNull.Value && dr[1] != DBNull.Value)
                            {
                                if (Globals.IsNumeric(dr[0]) && !String.IsNullOrEmpty(dr[1].ToString()))
                                {
                                    foreach (GridViewRow row in gvwOrderHeader.Rows)
                                    {
                                        if (((Label)row.FindControl("lblShipNo")).Text != dr[0].ToString() && ((Label)row.FindControl("lblAWB")).Text != dr[1].ToString())
                                        {
                                            ((CheckBox)row.FindControl("chkCheck")).Checked = true;
                                            k += 1;
                                        }
                                    }
                                }
                                else
                                {
                                    ErrMsg = "Invalid data.";
                                }
                            }
                        }
                    }
                    else
                        ErrMsg = "Uploaded file is not in a specified format, please download the excel template, fill in the details and upload.";
                }
                else
                    ErrMsg = "Please enter the details, before you upload.";
            }
            catch (Exception ex)
            {
                // ErrMsg = "Incorrect format. Please check and upload again.";
                ErrMsg = ex.Message;
            }

            if (ErrMsg != "")
                PopupMsg(ErrMsg);

            if (k > 0)
                PopupMsg(k.ToString() + " record(s) matched.");

        }

        protected void btnConfirmPick_Click(object sender, EventArgs e)
        {

            bool is1Checked = false;
            Hashtable ht = new Hashtable();
            Hashtable ht1 = new Hashtable();
            Hashtable ht2 = new Hashtable();
            bool isConcurrent = false;
            if (gvwOrderHeader.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    bool isCustomKit = false;
                    gvrow.ForeColor = System.Drawing.Color.Black;


                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {

                        if (!is1Checked)
                            is1Checked = true;

                        ////use back for check
                        //OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value)).Clone();

                        ////since this is awb process, therefore description should be null or a num if bom
                        ////else error.
                        //isCustomKit = !string.IsNullOrEmpty(orderline.LMID);

                        isCustomKit = ((CheckBox)gvrow.FindControl("ckbCusKit")).Checked;

                        decimal ShipNo = Convert.ToDecimal(((Label)gvrow.FindControl("lblShipNo")).Text);

                        int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                        if (hdnOrderType != Convert.ToInt32(SubOrderType.SO))
                        {
                            if (isCustomKit)
                            {
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + 0;
                                else
                                    ht1.Add(SubProductSupplimentID, 0);

                                ht2.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                            }
                        }
                        else
                        {
                            if (isCustomKit)
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + 0;
                                else
                                    ht.Add(SubProductSupplimentID, 0);

                                ht2.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht.Add(SubProductSupplimentID, SubQuantity);
                            }
                        }

                        //if (hdnOrderType != Convert.ToInt32(SubOrderType.SO))
                        //{
                        //    if (ht1.ContainsKey(SubProductSupplimentID))
                        //        ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                        //    else
                        //        ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                        //}
                        //else
                        //{
                        //    if (ht.ContainsKey(SubProductSupplimentID))
                        //        ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + SubQuantity;
                        //    else
                        //        ht.Add(SubProductSupplimentID, SubQuantity);
                        //}

                    }
                }
            }
            if (ht.Count > 0 || ht1.Count > 0)
            {
                Session["picklist21"] = ht;
                Session["picklist22"] = ht1;
                Session["picklist23"] = ht2;

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_pickconfirm", "callConfirm();", true);
            }
            else
            {
                if (!is1Checked)
                    PopupMsg("Please select items to be picked.");
            }

            if (isConcurrent)
            {
                PopupMsg("Some of the shipments have been picked by another user.");
            }

        }


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     1-Jun-2011    Steven              Add Paging for gridview
        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["STPicking_List"] == null)
                return;

            var invlist = Session["STPicking_List"] as STPickPackedShipmentsModel[];
            if (invlist == null)
                return;

            gvwOrderHeader.PageIndex = e.NewPageIndex;
            gvwOrderHeader.DataSource = invlist;
            gvwOrderHeader.DataBind();
        }
        //     End Revisions -------------------------------------------------------------
    }
}