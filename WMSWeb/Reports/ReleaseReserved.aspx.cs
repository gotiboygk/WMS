using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using QI.WS;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Release_Reserved : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.rboday.Checked = true;
                int i;
                for (i = 1999; i <= DateTime.Now.Year; i++)
                {
                    this.cboYr.Items.Add(new ListItem(i.ToString()));
                }
                for (i = 1; i <= 31; i++)
                {
                    this.cboDay.Items.Add(new ListItem(i.ToString()));
                }

                this.cboMon.Items.Add(new ListItem("January"));
                this.cboMon.Items.Add(new ListItem("February"));
                this.cboMon.Items.Add(new ListItem("March"));
                this.cboMon.Items.Add(new ListItem("April"));
                this.cboMon.Items.Add(new ListItem("May"));
                this.cboMon.Items.Add(new ListItem("June"));
                this.cboMon.Items.Add(new ListItem("July"));
                this.cboMon.Items.Add(new ListItem("August"));
                this.cboMon.Items.Add(new ListItem("September"));
                this.cboMon.Items.Add(new ListItem("October"));
                this.cboMon.Items.Add(new ListItem("November"));
                this.cboMon.Items.Add(new ListItem("December"));

                btnUpdate.Attributes.Add("OnClick", "return confirm ('Do you really want to release the reserved shipment ?');");

                Reset();
            }
            base.Page_Load(sender, e);
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            SetupSelectAllClientScript();
            SetupSelectSingleClientScript();
            SetupSynchronizeClientScript();
        }

        private void SetupSelectSingleClientScript()
        {
            string cs = "<SCRIPT language='JavaScript'>" + "\r\n";
            cs += "<!--" + "\r\n";
            cs += "function Select()" + "\r\n";
            cs += "{" + "\r\n";
            cs += "var checkBoxAll = document.getElementById('ctl00_MainContent_SelectAll');" + "\r\n";
            cs += "var checkBoxSingle;" + "\r\n";
            cs += "var t = document.getElementById('ctl00_MainContent_dgDetails');" + "\r\n";
            cs += "var ok = true;" + "\r\n";
            cs += "for (i = 1; i < t.rows.length - 1 && ok; i++)" + "\r\n";
            cs += "{" + "\r\n";
            cs += "checkBoxSingle = t.rows[i].cells[0].children[0];" + "\r\n";
            cs += "if (checkBoxSingle.checked != true)" + "\r\n";
            cs += "{" + "\r\n";
            cs += "ok = false;" + "\r\n";
            cs += "break;" + "\r\n";
            cs += "}" + "\r\n";
            cs += "else" + "\r\n";
            cs += "{" + "\r\n";
            cs += "ok = true;" + "\r\n";
            cs += "}" + "\r\n";
            cs += "}" + "\r\n";
            cs += "if (checkBoxAll.checked == true)" + "\r\n";
            cs += "checkBoxAll.checked = ok;" + "\r\n";
            cs += "}" + "\r\n";
            cs += "//-->" + "\r\n";
            cs += "</SCRIPT>" + "\r\n";

            if (!Page.IsClientScriptBlockRegistered("SelectSingle"))
                Page.RegisterClientScriptBlock("SelectSingle", cs);
        }


        private void SetupSelectAllClientScript()
        {
            string ss = "<SCRIPT language='JavaScript'>" + "\r\n";
            ss += "<!--" + "\r\n";
            ss += "function OnSelectAll()" + "\r\n";
            ss += "{" + "\r\n";
            ss += "var checkBoxAll = document.getElementById('ctl00_MainContent_SelectAll');" + "\r\n";
            ss += "var checkBoxSingle;" + "\r\n";
            ss += "var t = document.getElementById('ctl00_MainContent_dgDetails');" + "\r\n";
            ss += "var c;" + "\r\n";
            ss += "if (checkBoxAll.checked == true)" + "\r\n";
            ss += "{" + "\r\n";
            ss += "c = true;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "else" + "\r\n";
            ss += "{" + "\r\n";
            ss += "c = false;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "for (i = 1; i < t.rows.length - 1; i++)" + "\r\n";
            ss += "{" + "\r\n";
            ss += "checkBoxSingle = t.rows[i].cells[0].children[0];" + "\r\n";
            ss += "checkBoxSingle.checked = c;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "}" + "\r\n";
            ss += "//-->" + "\r\n";
            ss += "</SCRIPT>" + "\r\n";

            if (!Page.IsClientScriptBlockRegistered("SelectAll"))
                Page.RegisterClientScriptBlock("SelectAll", ss);


            this.SelectAll.Attributes.Add("onClick", "OnSelectAll();");
        }

        private void SetupSynchronizeClientScript()
        {
            string ss = "<SCRIPT language='JavaScript'>" + "\r\n";
            ss += "<!--" + "\r\n";
            ss += "function Synchronize()" + "\r\n";
            ss += "{" + "\r\n";
            ss += "var checkBoxAll = document.getElementById('ctl00_MainContent_SelectAll');" + "\r\n";
            ss += "var checkBoxSingle;" + "\r\n";
            ss += "var t = document.getElementById('ctl00_MainContent_dgDetails');" + "\r\n";
            ss += "var ok = true;" + "\r\n";
            ss += "for (i = 1; i < t.rows.length - 1 && ok; i++)" + "\r\n";
            ss += "{" + "\r\n";
            ss += "checkBoxSingle = t.rows[i].cells[0].children[0];" + "\r\n";
            ss += "if (checkBoxSingle.checked != true)" + "\r\n";
            ss += "{" + "\r\n";
            ss += "ok = false;" + "\r\n";
            ss += "break;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "else" + "\r\n";
            ss += "{" + "\r\n";
            ss += "ok = true;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "}" + "\r\n";
            ss += "if (checkBoxAll.checked == true)" + "\r\n";
            ss += "checkBoxAll.checked = ok;" + "\r\n";
            ss += "}" + "\r\n";
            ss += "//-->" + "\r\n";
            ss += "</SCRIPT>" + "\r\n";

            if (!Page.IsClientScriptBlockRegistered("SelectSyn"))
                Page.RegisterClientScriptBlock("SelectSyn", ss);

        }
        protected void Reset()
        {
            this.cboDay.SelectedIndex = DateTime.Now.Day - 1;
            this.cboMon.SelectedIndex = DateTime.Now.Month - 1;
            this.cboYr.SelectedIndex = DateTime.Now.Year - 1999;
            this.txtIRID.Text = "";
            this.txtShipNo.Text = "";

            this.SelectAll.Visible = false;
            this.btnUpdate.Visible = false;
            this.btnExport.Visible = false;
            this.dgDetails.Visible = false;
            dgDetails.CurrentPageIndex = 0;
            this.dgDetails1.Visible = false;
            dgDetails1.CurrentPageIndex = 0;
            this.lblErrMsg.Visible = false;
            this.lblTotal.Visible = false;
            this.rboIRID.Checked = false;
            this.rboShipNo.Checked = false;
            this.rboday.Checked = true;

            Session["ReleaseReserved_Export"] = CreateDataTable();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lblErrMsg.Text = string.Empty;
            dgDetails.CurrentPageIndex = 0;
            this.SelectAll.Checked = false;
            Session["ReleaseReserved_Export"] = CreateDataTable();
            this.dgDetails1.Visible = false;
            LoadData();
        }

        private DataTable CreateDataTable()
        {
            DataTable MyTable = new DataTable();
            MyTable.Columns.Add(new DataColumn("ShipNo", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("TCO", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Type", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Orderno", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Itemno", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("ProductCode", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("ProductName", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Week", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Year", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Status", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Remark", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("TransDate", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("RecipientName", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Addr1", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Addr2", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("City", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("ZipCode", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("State", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("Country", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("ContactNo_Home", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("ContactNo_Office", typeof(System.String)));
            MyTable.Columns.Add(new DataColumn("ContactNo_Mobile", typeof(System.String)));
            return MyTable;
        }

        private string ConvertText(string txt)
        {
            if (txt == "&nbsp;")
                return "";
            else
                return txt;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            CheckBox cb;
            Boolean selected = false;
            Decimal ShipNo;
            //User.Identity UI = this.Context.User.Identity;

            this.lblErrMsg.Visible = false;
            this.dgDetails1.Visible = false;
            dgDetails1.CurrentPageIndex = 0;

            int i;
            string msg = "";
            bool errmsg;
            int done = 0;


            if (this.SelectAll.Checked == true)
            {
                selected = true;
                DataTable myDt = ((DataTable)Session["ReleaseReserved_Result"]);
                //for (i = 0; i <= myDt.Rows.Count - 1; i++)

                foreach (DataRow myDtRow in myDt.Rows)
                {
                    //DataRow myDtRow = myDt.Rows[i];
                    ShipNo = Convert.ToDecimal(myDtRow[0].ToString());

                    //WMSWebService wmsweb = new WMSWebService();
                    errmsg = WMSWebService.ws_Reserved(ConfigurationManager.AppSettings["ISMPass"].ToString(), ShipNo, 1, Globals.LoggedinUserID().ToString(), (int)GetUserWarehouse());
                    string errormsg = Inv_Reserved(ShipNo.ToString());
                    if (errmsg == false)
                    {
                        msg = msg + "Ship No : " + ShipNo + " - " + "Error in Reserved" + "<br>";
                    }
                    else
                    {
                        done = done + 1;
                        DataRow MyRow;
                        MyRow = ((DataTable)Session["ReleaseReserved_Export"]).NewRow();
                        //MyRow["ShipNo"] = myDtRow["ShipNo"];
                        //MyRow["TCO"] = myDtRow["TCO"];
                        //MyRow["Type"] = myDtRow["Type"];
                        //MyRow["Orderno"] = myDtRow["Orderno"];
                        //MyRow["Itemno"] = myDtRow["Itemno"];
                        //MyRow["ProductCode"] = myDtRow["ProductCode"];
                        //MyRow["Week"] = myDtRow["Week"];
                        //MyRow["Year"] = myDtRow["Year"];
                        //MyRow["Status"] = myDtRow["Status"];
                        //MyRow["Remark"] = myDtRow["Remark"];
                        //MyRow["TransDate"] = myDtRow["TransDate"];
                        //MyRow["RecipientName"] = myDtRow["RecipientName"];
                        //MyRow["Addr1"] = myDtRow["Addr1"];
                        //MyRow["Addr2"] = myDtRow["Addr2"];
                        //MyRow["City"] = myDtRow["City"];
                        //MyRow["ZipCode"] = myDtRow["ZipCode"];
                        //MyRow["State"] = myDtRow["State"];
                        //MyRow["Country"] = myDtRow["Country"];
                        //MyRow["ContactNo_Home"] = myDtRow["ContactNo_Home"];
                        //MyRow["ContactNo_Office"] = myDtRow["ContactNo_Office"];
                        //MyRow["ContactNo_Mobile"] = myDtRow["ContactNo_Mobile"];
                        ((DataTable)Session["ReleaseReserved_Export"]).Rows.Add(myDtRow.ItemArray);
                    }
                }
            }
            else
            {
                //for (i = 0; i <= dgDetails.Items.Count - 1; i++)
                foreach (DataGridItem dgItem in dgDetails.Items)
                {
                    var chkSelect = dgItem.FindControl("Select") as CheckBox;
                    if (!chkSelect.Checked)
                        continue;

                    DataTable myDt = ((DataTable)Session["ReleaseReserved_Result"]);
                    DataRow myRow = myDt.Rows[dgItem.ItemIndex];
                    ShipNo = Convert.ToDecimal(myRow["ShipNo"].ToString());

                    //WMSWebService wmsweb = new WMSWebService();
                    errmsg = WMSWebService.ws_Reserved(ConfigurationManager.AppSettings["ISMPass"].ToString(), ShipNo, 1, Globals.LoggedinUserID().ToString(), (int)GetUserWarehouse());
                    string errormsg = Inv_Reserved(ShipNo.ToString());
                    if (errmsg == false)
                    {
                        msg = msg + "Ship No : " + ShipNo + " - " + "Error in Reserved" + "<br>";
                        return;
                    }

                    selected = true;
                    ((DataTable)Session["ReleaseReserved_Export"]).Rows.Add(myRow.ItemArray);

                    //cb = (CheckBox)dgItem.FindControl("Select");
                    //ShipNo = Convert.ToDecimal(dgItem.Cells[1].Text);

                    //if (cb.Checked == true)
                    //{
                    //    selected = true;

                    //    WMSWebService wmsweb = new WMSWebService();
                    //    errmsg = wmsweb.ws_Reserved(ConfigurationManager.AppSettings["ISMPass"].ToString(), ShipNo, 1, Globals.LoggedinUserID().ToString(), (int)GetUserWarehouse());
                    //    string errormsg = Inv_Reserved(ShipNo.ToString());
                    //    if (errmsg == false)
                    //    {
                    //        msg = msg + "Ship No : " + ShipNo + " - " + "Error in Reserved" + "<br>";
                    //    }
                    //    else
                    //    {
                    //        done = done + 1;
                    //        DataRow MyRow;
                    //        MyRow = ((DataTable)Session["ReleaseReserved_Export"]).NewRow();
                    //        MyRow["ShipNo"] = dgItem.Cells[1].Text;
                    //        MyRow["TCO"] = dgItem.Cells[2].Text;
                    //        MyRow["Type"] = dgItem.Cells[3].Text;
                    //        MyRow["Orderno"] = ConvertText(dgItem.Cells[4].Text);
                    //        MyRow["Itemno"] = ConvertText(dgItem.Cells[5].Text);
                    //        MyRow["ProductCode"] = dgItem.Cells[6].Text;
                    //        MyRow["Week"] = dgItem.Cells[8].Text;
                    //        MyRow["Year"] = dgItem.Cells[9].Text;
                    //        MyRow["Status"] = dgItem.Cells[10].Text;
                    //        MyRow["Remark"] = ConvertText(dgItem.Cells[11].Text);
                    //        MyRow["TransDate"] = ConvertText(dgItem.Cells[12].Text);
                    //        MyRow["RecipientName"] = ConvertText(dgItem.Cells[13].Text);
                    //        MyRow["Addr1"] = ConvertText(dgItem.Cells[14].Text);
                    //        MyRow["Addr2"] = ConvertText(dgItem.Cells[15].Text);
                    //        MyRow["City"] = ConvertText(dgItem.Cells[16].Text);
                    //        MyRow["ZipCode"] = ConvertText(dgItem.Cells[17].Text);
                    //        MyRow["State"] = ConvertText(dgItem.Cells[18].Text);
                    //        MyRow["Country"] = ConvertText(dgItem.Cells[19].Text);
                    //        MyRow["ContactNo_Home"] = ConvertText(dgItem.Cells[20].Text);
                    //        MyRow["ContactNo_Office"] = ConvertText(dgItem.Cells[21].Text);
                    //        MyRow["ContactNo_Mobile"] = ConvertText(dgItem.Cells[22].Text);
                    //        ((DataTable)Session["ReleaseReserved_Export"]).Rows.Add(MyRow);
                    //    }
                    //}
                }
            }

            if (selected == false)
            {
                this.lblErrMsg.Text = "Please choose at least one shipment.";
                this.lblErrMsg.Visible = true;
                return;
            }

            this.lblErrMsg.Text = msg;
            this.lblErrMsg.Visible = true;

            this.lblTotal.Text = "Total Released Shipment(s) : " + done;
            this.lblTotal.Visible = true;

            this.btnExport.Visible = true;
            this.SelectAll.Visible = false;
            this.btnUpdate.Visible = false;
            this.dgDetails.Visible = false;

            this.dgDetails1.DataSource = Session["ReleaseReserved_Export"];
            this.dgDetails1.DataBind();
            this.dgDetails1.Visible = true;
        }

        private string Inv_Reserved(string ShipNo)
        {

            try
            {
                Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                ProductTransaction.ListProductTransaction transactionList = new ProductTransaction.ListProductTransaction();

                bool isAllSuccess = true;
                OrderLine orderline;
                orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(ShipNo), null, Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Pending), long.Parse(Session["WarehouseID"].ToString()));

                inventoryList.Clear();
                transactionList.Clear();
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
                                            inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                            inventory.Quantity += Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                            inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                            inventoryList.Add(inventory);

                                            // Modified by Jay Chung(2011-3-14) for including OrderLineID in Product Transaction
                                            ProductTransaction ProdTran = new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_UnReserved), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                            ProdTran.OrderLineID = orderline.OrderLineID;
                                            transactionList.Add(ProdTran);
                                            // ------------------------- End Modfiy ------------------------- //

                                            //transactionList.Add(new ProductTransaction(0, inventory.LMID, Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.Stock_UnReserved), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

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
                    if (isAllSuccess)
                    {
                        foreach (Inventory inv in inventoryList)
                        {
                            //Inventory.UpdateInventory(inv);
                            Inventory.UpdateInventory(inv.LMID, (int)inv.UpdatedBy, -(int)inv.UpdatedBy, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                        }

                        foreach (ProductTransaction trans in transactionList)
                        {
                            ProductTransaction.InsertProductTransaction(trans.LMID, -1 * trans.Quantity, trans.TransactionDate,
                                trans.FromLocation, trans.ToLocation, trans.TransTypeID, trans.OrderHeaderID, trans.WarehouseSupplimentID,
                                trans.UpdatedBy, trans.UpdatedDate, null);
                        }


                        orderline.Status = OrderlineStatus.Reverted.ToString();
                        orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        orderline.UpdatedDate = Globals.GetDate();
                        //orderline.LotNo = txtCustIC.Text;
                        //orderline.LMID = txtCustomer.Text;
                        //orderline.Remarks = attchname;

                        OrderLine.UpdateOrderLine(orderline);
                        OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Cancelled), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                    }
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.ClearHeaders();
            Response.ClearContent();
            Response.ContentType = "application/vnd.ms-excel";
            Response.Charset = "";
            Response.AddHeader("content-disposition", "attachment;filename=ReleaseReservedReport.xls");

            this.EnableViewState = false;
            System.IO.StringWriter sWriter = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataTable myExcel = (DataTable)Session["ReleaseReserved_Export"];

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = myExcel;
            dgGrid.DataBind();


            string strStyle;
            strStyle = "<style>.text { mso-number-format:\\@; } </style>"; // mso-number-format:\@;
            for (int intTemp = 0; intTemp <= myExcel.Rows.Count - 1; intTemp++)
                dgGrid.Items[intTemp].Cells[5].Attributes.Add("class", "text");


            dgGrid.RenderControl(htWriter);

            string x = sWriter.ToString();

            x = "<head><meta http-equiv='Content-Language' content='en-us'>"
            + "<meta http-equiv='Content-Type' content='text/html; charset=big5'>" + strStyle + "</head>" + x;

            Response.Write(x);
            Response.End();
        }

        private void LoadData()
        {
            string RDate;
            DateTime DDate = DateTime.Now;
            if (this.rboday.Checked == true)
            {
                RDate = cboYr.SelectedItem.Text + "/" + (Convert.ToInt32(cboMon.SelectedIndex) + 1).ToString() + "/" + cboDay.SelectedItem.Text;
                System.Globalization.CultureInfo en_US = new System.Globalization.CultureInfo("en-US");

                if (!DateTime.TryParseExact(RDate, "yyyy/M/d", en_US, System.Globalization.DateTimeStyles.None, out DDate))
                {
                    this.lblErrMsg.Text = "Invalid Date.";
                    this.lblErrMsg.Visible = true;
                    return;
                }

                if (DDate > DateTime.Now.Date)
                {
                    this.lblErrMsg.Text = "Date should not be later than today.";
                    this.lblErrMsg.Visible = true;
                    return;
                }
            }
            else if (this.rboIRID.Checked == true)
            {
                if (this.txtIRID.Text.Trim() == "")
                {
                    this.lblErrMsg.Text = "IRID Cannot be Empty.";
                    this.lblErrMsg.Visible = true;
                    return;
                }
            }
            else if (this.rboShipNo.Checked == true)
            {
                if (this.txtShipNo.Text.Trim() == "")
                {
                    this.lblErrMsg.Text = "ShipNo Cannot be Empty.";
                    this.lblErrMsg.Visible = true;
                    return;
                }
            }
            int? userSuppWH = GetUserWarehouse();
            DataTable myDt;
            //WMSWebService wmsweb = new WMSWebService();
            if (this.rboday.Checked == true)
                myDt = WMSWebService.Ws_GetReserveRecord(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), this.txtShipNo.Text.Trim(), this.txtIRID.Text.Trim(), (int)userSuppWH, "2", string.Format("{0:yyyy/MM/dd}", DDate)).Tables[0];
            else
                myDt = WMSWebService.Ws_GetReserveRecord(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), this.txtShipNo.Text.Trim(), this.txtIRID.Text.Trim(), (int)userSuppWH, "1", string.Format("{0:yyyy/MM/dd}", DDate)).Tables[0];

            Session["ReleaseReserved_Result"] = myDt;
            if (myDt.Rows.Count > 0)
            {
                this.dgDetails.DataSource = myDt;
                this.dgDetails.DataBind();
                this.dgDetails.Visible = true;

                this.SelectAll.Visible = true;
                this.btnUpdate.Visible = true;
                this.lblTotal.Text = "Total Record(s) : " + myDt.Rows.Count.ToString();
                this.lblTotal.Visible = true;
                CheckBox cb;
                int i;
                for (i = 0; i < this.dgDetails.Items.Count; i++)
                {
                    cb = (CheckBox)this.dgDetails.Items[i].FindControl("Select");
                    cb.Attributes.Add("onClick", "Select();");
                }
            }
            else
            {
                this.lblErrMsg.Text = "No Record Found.";
                this.lblErrMsg.Visible = true;
            }

        }

        private int? GetUserWarehouse()
        {
            WarehouseUser.ListWarehouseUser dtwarehouse = QI.BLL.WMS.WarehouseUser.GetWarehouseUsersUserID(Convert.ToInt32(User.Identity.Name));
            string userWH = "0";
            foreach (WarehouseUser dtWH in dtwarehouse)
            {
                userWH = dtWH.WarehouseID.ToString();
                if (Session["WarehouseID"].ToString().Equals(dtWH.WarehouseID.ToString()))
                    break;
            }

            WarehouseSuppliment dtSuppWH = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt32(userWH));
            int? userSuppWH = dtSuppWH.WarehouseID;
            return userSuppWH;

        }

        protected void dgDetails_PageIndexChanged(object sender, DataGridPageChangedEventArgs e)
        {
            dgDetails.CurrentPageIndex = e.NewPageIndex;
            LoadData();
        }

        protected void dgDetails1_PageIndexChanged(object sender, DataGridPageChangedEventArgs e)
        {
            this.dgDetails1.CurrentPageIndex = e.NewPageIndex;

            this.SelectAll.Checked = false;
            this.dgDetails1.DataSource = Session["ReleaseReserved_Export"];
            this.dgDetails1.DataBind();
            this.dgDetails1.Visible = true;
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}
