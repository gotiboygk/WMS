using System;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

using QI.WS;
using QI.BLL.WMS;

using Excel;
using System.Collections;
using System.Text;

namespace QI.UI.Admin
{
    public partial class StockScrapping : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Product Binding
                //var products = ProductSuppliment.GetProductSupplimentFilteredList();
                //this.ddlProductCode.DataSource = products;
                //this.ddlProductCode.DataBind();
                //this.ddlProducts.DataSource = products;
                //this.ddlProducts.DataBind();
            }

            //var items = Session["ProductDataSet"] as List<ProductXML>;

            //if (items == null)
            //{
            //    using (var sr = new StreamReader(Server.MapPath(ConfigurationManager.AppSettings["XMLFolder"] + @"WMS_ProductSuppliments.xml")))
            //    {
            //        var deserializer = new XmlSerializer(typeof(List<ProductXML>));
            //        items = (List<ProductXML>)deserializer.Deserialize(sr);
            //    }
            //}

            //ddlProducts.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProducts.DataBind();

            //ddlProductCode.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode.DataBind();
            var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductDesc") select product;
            ddlProducts.DataSource = productname.AsDataView();
            ddlProducts.DataTextField = "ProductDesc";
            ddlProducts.DataValueField = "ProductSupplimentID";
            ddlProducts.DataBind();
            ddlProductCode.DataSource = products.AsDataView();
            ddlProductCode.DataTextField = "ProductID";
            ddlProductCode.DataValueField = "ProductSupplimentID";
            ddlProductCode.DataBind();

            base.Page_Load(sender, e);

            ddlProducts.SelectedValue = GetDropDownListValue(ddlProducts);
            ddlProductCode.SelectedValue = GetDropDownListValue(ddlProductCode);
        }

        protected void btnPackedConfirm_Click(object sender, EventArgs e)
        {

            Hashtable ht = new Hashtable();
            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(GetddlProductsSelectedValue()));
            Int32 Qty = Convert.ToInt32(this.txtQty.Text.Trim());
            if (this.chkRepOffice.Checked == true)
                Session["isRepOffice"] = true;
            else
                Session["isRepOffice"] = false;
            ht.Add(product.ProductSupplimentID, Qty);
            Session["picklist2"] = ht;
            Session["picklist1"] = null;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_pickconfirm", "callConfirm();", true);
        }

        protected void btnPacked_Click(object sender, EventArgs e)
        {
            string batchno = null, lotno = null;
            bool isValid;
            string ErrMsg;

            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(GetddlProductsSelectedValue()));
            Int32 Qty = Convert.ToInt32(this.txtQty.Text.Trim());

            int isRepOffice;
            if (this.chkRepOffice.Checked == true)
                isRepOffice = -1;
            else
                isRepOffice = 1;
            if (Session["ManualPick1#" + product.ProductSupplimentID.ToString()] == null)
            {
                int AvailQty = Inventory.GetCurrentAvailableProductStock(product.ProductSupplimentID * isRepOffice, this.CurrentWarehouseID, false, true);
                if (AvailQty >= Qty)
                {
                    int reqQty = Qty;
                    Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(product.ProductSupplimentID * isRepOffice, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                    foreach (Inventory inventory in inventories)
                    {
                        Inventory tempInv = inventory;
                        if (Convert.ToInt32(inventory.Quantity) >= reqQty)
                        {
                            tempInv.Quantity = Convert.ToInt32(tempInv.Quantity) - reqQty;
                            tempInv.UpdatedBy = reqQty;
                            //tempInv.ReservedQuantity += reqQty;
                            reqQty = 0;
                        }
                        else if ((Convert.ToInt32(inventory.Quantity) < reqQty) && inventory.Quantity > 0)
                        {
                            //tempInv.ReservedQuantity += (int)tempInv.Quantity;
                            reqQty -= Convert.ToInt32(tempInv.Quantity);
                            tempInv.UpdatedBy = tempInv.Quantity;
                            tempInv.Quantity = 0;
                        }

                        inventoryList.Add(tempInv);
                        if (reqQty == 0)
                            break;
                    }
                }
                else
                {
                    isValid = false;
                    if (AvailQty >= 0)
                        ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " , Required :" + Qty.ToString();
                    else
                        ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required :" + Qty.ToString();
                    PopupMsg(ErrMsg);
                    this.btnConfirm.Visible = true;
                    return;
                }
            }
            else
            {
                inventoryList.AddRange((Inventory.ListInventory)Session["ManualPick1#" + product.ProductSupplimentID.ToString()]);
            }

            string TransactionNo = "";
            string StorageLoc = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
            Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Stock_Scrapping));

            OrderHeader newOrder = new OrderHeader(0, seq.SqnceNo.ToString(), seq.SqnceNo.ToString(), Globals.GetDate(), null, Convert.ToInt32(OrderType.Stock_Scrapping), null, null, null, txtExternal.Text, null,
                false, this.CurrentWarehouseID, null, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.Stock_Scrapping), null, null, null, null);

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            OrderLine temporder = new OrderLine(0, 0, product.ProductSupplimentID, product.ProductSupplimentID, Convert.ToInt32(this.txtQty.Text),
                                Convert.ToInt32(this.txtQty.Text), Convert.ToInt32(this.txtQty.Text),
                                product.StorageUOM, batchno, null, OrderlineStatus.Delivered.ToString(),
                                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null,
                                null, null, null, lotno, null,
                                null, null, null, null, null, null, null, StorageLoc, null);

            try
            {
                TransManager.BeginTransaction();
                ProductTransaction.ListProductTransaction translist = new ProductTransaction.ListProductTransaction();
                foreach (Inventory inv in inventoryList)
                {
                    int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

                    Inventory.UpdateInventory(inv.LMID, -QtyTaken, 0, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                    ProductTransaction trans = new ProductTransaction(0, inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                      Convert.ToInt32(TransactionType.Stock_out), null, this.CurrentWarehouseID,
                      Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                    translist.Add(trans);
                    inv.Quantity = QtyTaken;
                    inv.UpdatedBy = QtyTaken;

                }

                StringBuilder lmidList = new StringBuilder();
                bool isFirstLMID = true;
                int reqQty = Qty;

                for (int k = 0; k < inventoryList.Count; k++)
                {
                    if ((int)inventoryList[k].Quantity > 0 && (Int64)inventoryList[k].ProductSupplimentID == (Int64)product.ProductSupplimentID)
                    {
                        int QtyTaken = (int)inventoryList[k].Quantity;

                        if (QtyTaken >= reqQty)
                        {
                            if (isFirstLMID)
                            {
                                lmidList.Append(inventoryList[k].LMID + "#" + reqQty.ToString());
                                isFirstLMID = false;
                            }
                            else
                            {
                                lmidList.Append("$" + inventoryList[k].LMID + "#" + reqQty.ToString());
                            }

                            QtyTaken = QtyTaken - reqQty;
                            inventoryList[k].Quantity = QtyTaken;
                            k = inventoryList.Count;
                        }
                        else
                        {
                            if (isFirstLMID)
                            {
                                lmidList.Append(inventoryList[k].LMID + "#" + QtyTaken.ToString());
                                isFirstLMID = false;
                            }
                            else
                            {
                                lmidList.Append("$" + inventoryList[k].LMID + "#" + QtyTaken.ToString());
                            }

                            reqQty = reqQty - QtyTaken;
                            inventoryList[k].Quantity = 0;
                            if (reqQty == 0)
                                k = inventoryList.Count;
                        }
                    }
                }

                temporder.Description = lmidList.ToString();
                orderlines.Add(temporder);
                newOrder.OrderLines = orderlines;

                seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Stock_Scrapping));
                TransactionNo = seq.SqnceNo.ToString();
                seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                Sequenceno.UpdateSequenceno(seq);

                newOrder.OrderNo = TransactionNo;
                newOrder.QNDBOrderNo = TransactionNo;
                newOrder.Remarks = txtDocumentReference.Text;
                Int64 orderheaderid = OrderHeader.InsertOrderHeader(newOrder);

                foreach (ProductTransaction temp in translist)
                {
                    temp.OrderHeaderID = orderheaderid;
                    temp.TransactionNo = Convert.ToInt64(TransactionNo);
                    ProductTransaction.InsertProductTransaction(temp);
                }

                DataSet dsStockScrap = new DataSet();
                DataTable dtStockScrap = new DataTable();
                dtStockScrap.Columns.Add("OrderLineID", typeof(Int64));
                dtStockScrap.Columns.Add("MaterialCode", typeof(Int64));
                dtStockScrap.Columns.Add("Quantity", typeof(decimal));
                dtStockScrap.Columns.Add("StorageLoc", typeof(string));

                DataRow dr = dtStockScrap.NewRow();
                dr["OrderLineID"] = OrderLine.GetOrderLinesOrderHeaderID(orderheaderid)[0].OrderLineID;
                dr["MaterialCode"] = product.ProductID;
                dr["Quantity"] = Convert.ToInt32(this.txtQty.Text);
                dr["StorageLoc"] = StorageLoc;

                dtStockScrap.Rows.Add(dr);
                dsStockScrap.Tables.Add(dtStockScrap);

                try
                {
                    DataSet QNDS = new DataSet();
                    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                    if (dsStockScrap.Tables[0].Rows.Count > 0)
                    {
                        QNDS = wsSoms.wsProcessGIStockScrapping(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsStockScrap, Convert.ToInt64(Globals.LoggedinUserID()));
                        base.errorlogofSOMS(QNDS);
                    }
                }
                catch (Exception ex)
                {
                    PopupMsg(ex.Message);
                    base.ExceptionError(ex);
                }



                Session["CurrentPickList"] = inventoryList;

                TransManager.CommitTransaction();
            }
            catch (Exception ex)
            {
                PopupMsg(ex.Message);
                TransManager.RoleBackTransaction();
                this.btnConfirm.Visible = true;
                return;
            }

            this.ddlProductCode.SelectedValue = "";
            this.ddlProducts.SelectedValue = "";
            this.btnConfirm.Visible = true;
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", "callPickList();", true);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetActionBlockerModelPopupOFF();parent.GetParentModelPopup1('Print Pick List','<iframe src=""Outgoing/PrintPickingList.aspx?flag=111"" width=""100%"" height=""500px"" title=""Print Picklist"" ></iframe>');"), true);
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            string batchno = null, lotno = null;
            bool isValid = true;
            string ErrMsg = "";
            //if (txtBatchNo.Text != "")
            //    batchno = txtBatchNo.Text;
            //else
            //{
            //    txtBatchNo.Text = Globals.GetDate().ToString("ddMMyyyyHHmmss") + "_" + User.Identity.Name;
            //    if (txtBatchNo.Text.Length > 30)
            //        txtBatchNo.Text = txtBatchNo.Text.Substring(0, 30);
            //    batchno = txtBatchNo.Text;
            //}

            //if (txtLotNo.Text != "")
            //    lotno = txtLotNo.Text;
            int isRepOffice;
            if (this.chkRepOffice.Checked == true)
                isRepOffice = -1;
            else
                isRepOffice = 1;

            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(GetddlProductsSelectedValue()));
            Int32 Qty = Convert.ToInt32(this.txtQty.Text.Trim());
            int AvailQty = Inventory.GetCurrentAvailableProductStock(product.ProductSupplimentID * isRepOffice, this.CurrentWarehouseID, false, true);
            if (AvailQty >= Qty)
            {
                int reqQty = Qty;
                Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(product.ProductSupplimentID * isRepOffice, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                foreach (Inventory inventory in inventories)
                {
                    Inventory tempInv = inventory;
                    if (Convert.ToInt32(inventory.Quantity) >= reqQty)
                    {
                        tempInv.Quantity = Convert.ToInt32(tempInv.Quantity) - reqQty;
                        tempInv.UpdatedBy = reqQty;
                        //tempInv.ReservedQuantity += reqQty;
                        reqQty = 0;
                    }
                    else if ((Convert.ToInt32(inventory.Quantity) < reqQty) && inventory.Quantity > 0)
                    {
                        //tempInv.ReservedQuantity += (int)tempInv.Quantity;
                        reqQty -= Convert.ToInt32(tempInv.Quantity);
                        tempInv.UpdatedBy = tempInv.Quantity;
                        tempInv.Quantity = 0;
                    }

                    inventoryList.Add(tempInv);
                    if (reqQty == 0)
                        break;
                }
            }
            else
            {
                isValid = false;
                if (AvailQty >= 0)
                    ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " , Required :" + Qty.ToString();
                else
                    ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required :" + Qty.ToString();
                PopupMsg(ErrMsg);
                this.btnConfirm.Visible = true;
                return;
            }

            string TransactionNo = "";
            string StorageLoc = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
            Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Stock_Scrapping));

            OrderHeader newOrder = new OrderHeader(0, seq.SqnceNo.ToString(), seq.SqnceNo.ToString(), Globals.GetDate(), null, Convert.ToInt32(OrderType.Stock_Scrapping), null, null, null, txtExternal.Text, null,
                false, this.CurrentWarehouseID, null, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.Stock_Scrapping), null, null, null, null);

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            OrderLine temporder = new OrderLine(0, 0, product.ProductSupplimentID, product.ProductSupplimentID, Convert.ToInt32(this.txtQty.Text),
                                Convert.ToInt32(this.txtQty.Text), Convert.ToInt32(this.txtQty.Text),
                                product.StorageUOM, batchno, null, OrderlineStatus.Delivered.ToString(),
                                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null,
                                null, null, null, lotno, null,
                                null, null, null, null, null, null, null, StorageLoc, null);

            try
            {
                TransManager.BeginTransaction();
                ProductTransaction.ListProductTransaction translist = new ProductTransaction.ListProductTransaction();
                foreach (Inventory inv in inventoryList)
                {
                    int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

                    Inventory.UpdateInventory(inv.LMID, -QtyTaken, 0, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                    ProductTransaction trans = new ProductTransaction(0, inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                      Convert.ToInt32(TransactionType.Stock_out), null, this.CurrentWarehouseID,
                      Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                    translist.Add(trans);
                    inv.Quantity = QtyTaken;
                    inv.UpdatedBy = QtyTaken;

                }

                StringBuilder lmidList = new StringBuilder();
                bool isFirstLMID = true;
                int reqQty = Qty;

                for (int k = 0; k < inventoryList.Count; k++)
                {
                    if ((int)inventoryList[k].Quantity > 0 && (Int64)inventoryList[k].ProductSupplimentID == (Int64)product.ProductSupplimentID)
                    {
                        int QtyTaken = (int)inventoryList[k].Quantity;

                        if (QtyTaken >= reqQty)
                        {
                            if (isFirstLMID)
                            {
                                lmidList.Append(inventoryList[k].LMID + "#" + reqQty.ToString());
                                isFirstLMID = false;
                            }
                            else
                            {
                                lmidList.Append("$" + inventoryList[k].LMID + "#" + reqQty.ToString());
                            }

                            QtyTaken = QtyTaken - reqQty;
                            inventoryList[k].Quantity = QtyTaken;
                            k = inventoryList.Count;
                        }
                        else
                        {
                            if (isFirstLMID)
                            {
                                lmidList.Append(inventoryList[k].LMID + "#" + QtyTaken.ToString());
                                isFirstLMID = false;
                            }
                            else
                            {
                                lmidList.Append("$" + inventoryList[k].LMID + "#" + QtyTaken.ToString());
                            }

                            reqQty = reqQty - QtyTaken;
                            inventoryList[k].Quantity = 0;
                            if (reqQty == 0)
                                k = inventoryList.Count;
                        }
                    }
                }

                temporder.Description = lmidList.ToString();
                orderlines.Add(temporder);
                newOrder.OrderLines = orderlines;

                seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Stock_Scrapping));
                TransactionNo = seq.SqnceNo.ToString();
                seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                Sequenceno.UpdateSequenceno(seq);

                newOrder.OrderNo = TransactionNo;
                newOrder.QNDBOrderNo = TransactionNo;
                newOrder.Remarks = txtDocumentReference.Text;
                Int64 orderheaderid = OrderHeader.InsertOrderHeader(newOrder);

                foreach (ProductTransaction temp in translist)
                {
                    temp.OrderHeaderID = orderheaderid;
                    temp.TransactionNo = Convert.ToInt64(TransactionNo);
                    ProductTransaction.InsertProductTransaction(temp);
                }

                DataSet dsStockScrap = new DataSet();
                DataTable dtStockScrap = new DataTable();
                dtStockScrap.Columns.Add("OrderLineID", typeof(Int64));
                dtStockScrap.Columns.Add("MaterialCode", typeof(Int64));
                dtStockScrap.Columns.Add("Quantity", typeof(decimal));
                dtStockScrap.Columns.Add("StorageLoc", typeof(string));

                DataRow dr = dtStockScrap.NewRow();
                dr["OrderLineID"] = OrderLine.GetOrderLinesOrderHeaderID(orderheaderid)[0].OrderLineID;
                dr["MaterialCode"] = product.ProductID;
                dr["Quantity"] = Convert.ToInt32(this.txtQty.Text);
                dr["StorageLoc"] = StorageLoc;

                dtStockScrap.Rows.Add(dr);
                dsStockScrap.Tables.Add(dtStockScrap);

                try
                {
                    DataSet QNDS = new DataSet();
                    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                    if (dsStockScrap.Tables[0].Rows.Count > 0)
                    {
                        QNDS = wsSoms.wsProcessGIStockScrapping(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsStockScrap, Convert.ToInt64(Globals.LoggedinUserID()));
                        base.errorlogofSOMS(QNDS);
                    }
                }
                catch (Exception ex)
                {
                    PopupMsg(ex.Message);
                    base.ExceptionError(ex);
                }



                Session["CurrentPickList"] = inventoryList;

                TransManager.CommitTransaction();
            }
            catch (Exception ex)
            {
                PopupMsg(ex.Message);
                TransManager.RoleBackTransaction();
                this.btnConfirm.Visible = true;
                return;
            }

            this.ddlProductCode.SelectedValue = "";
            this.ddlProducts.SelectedValue = "";
            this.btnConfirm.Visible = true;
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", "callPickList();", true);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetActionBlockerModelPopupOFF();parent.GetParentModelPopup1('Print Pick List','<iframe src=""Outgoing/PrintPickingList.aspx?flag=111"" width=""100%"" height=""500px"" title=""Print Picklist"" ></iframe>');"), true);
        }

        private string GetProductCodeSelectedValue()
        {
            string item = Request[ddlProductCode.UniqueID];
            return item == null ? "0" : item;
        }

        private string GetddlProductsSelectedValue()
        {
            string item = Request[ddlProducts.UniqueID];
            return item == null ? "0" : item;
        }
    }
}