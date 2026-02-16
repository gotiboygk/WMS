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
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Transactions;
using QI.BLL.WMS;
using QI.WS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_UNKitting_1Level : AdminBasePage
    {
        BOM.ListBOM polist = new BOM.ListBOM();
        Inventory.ListInventory InvUpdatedList = new Inventory.ListInventory();
        protected void Page_Load(object sender, EventArgs e)
        {
            btnAdd.Visible = this.IsInRole(Modules.Un_kitting, AccessLevel.WriteAccess);
            btnSave.Visible = this.IsInRole(Modules.Un_kitting, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                txtOrderDate.Text = Globals.GetDate().ToShortDateString();
                Session["KittingList1Level"] = new BOM.ListBOM();
                Session["AddKitting1Level"] = null;

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        string script = String.Format(@"parent.GetParentModelPopup1('Kitting details','<iframe src=\'Kitting/PrintLMID1.aspx?flag=111&vikatakavi={0}\' width=\'100%\' height=\'500px\' title=\'Un-kitting Details\' ></iframe>');", Request.QueryString["vikatakavi"].ToString());
                        // string script = String.Format(@"parent.GetParentModelPopup1('Kitting details','<iframe src=""Kitting/PrintLMID1.aspx?flag=11&vikatakavi={0}\' width=\'100%\' height=\'500px\' title=\'Un-kitting Details\' ></iframe>');", Request.QueryString["vikatakavi"].ToString());
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_popkittedlist", script, true);
                    }
                }

            }
            base.Page_Load(sender, e);
        }

        int ComboQty = 0;
        protected void gvwCombo_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridView ctrl = e.Row.FindControl("gvwComponent") as GridView;
                if (ctrl != null && e.Row.DataItem != null)
                {
                    BOM.ListBOM inv = (BOM.ListBOM)DataBinder.Eval(e.Row.DataItem, "ChildBOM");
                    ctrl.DataSource = inv;
                    ComboQty = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Qty"));
                    ctrl.DataBind();
                }
            }
        }

        public string GetjScript(int index)
        {
            return String.Format(@"javascript:parent.GetParentModelPopup1('Unkit a Product','<iframe src=\'Kitting/Add2unKitting1Level.aspx?chld_id='+ window.frameElement.id + '&edit={0}' +'\' width=\'100%\' height=\'500px\' title=\'Modify Un-kitting Details\' ></iframe>'); return false;", index);
        }

        protected void gvwComponent_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.DataItem != null)
                {
                    BOM inv = (BOM)e.Row.DataItem as BOM;
                    e.Row.Cells[3].Text = String.Format("{0:f0}", inv.RootQty * ComboQty);
                }
            }
        }

        protected void gvwCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["KittingList1Level"] != null)
            {
                BOM.ListBOM dt = (BOM.ListBOM)Session["KittingList1Level"];
                dt.RemoveAt(gvwCombo.SelectedIndex);
                gvwCombo.DataSource = dt;
                gvwCombo.DataBind();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            if (Session["KittingList1Level"] != null)
            {
                BOM.ListBOM dt = (BOM.ListBOM)Session["KittingList1Level"];
                gvwCombo.DataSource = dt;
                gvwCombo.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["KittingList1Level"] != null)
                {
                    bool isvalid = true;
                    string errMsg = "";
                    BOM.ListBOM combolist = (BOM.ListBOM)Session["KittingList1Level"];

                    if (combolist.Count == 0)
                    {
                        PopupMsg("No product to UnKit!");
                        return;
                    }
                    if (isvalid)
                    {
                        bool isError = false;

                        WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                        if (warehouse != null)
                        {
                            //WMSWebService ws = new WMSWebService();
                            /////using (TransactionScope scope = new TransactionScope())
                            /////{
                            TransManager.BeginTransaction();

                            Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Kitting));
                            string TransactionNo = seq.SqnceNo.ToString();
                            seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                            Sequenceno.UpdateSequenceno(seq);
                            int OrderID = 0;
                            bool isAllCorrect = true;
                            try
                            {
                                OrderID = OrderHeader.InsertOrderHeader(TransactionNo, TransactionNo, DateTime.Parse(txtOrderDate.Text),
                                    null, Convert.ToInt32(OrderType.Unkitting), null, null, txtDocumentReference.Text, txtExternalReference.Text, txtForwardOrderRef.Text,
                                    true, this.CurrentWarehouseID, null, Convert.ToByte(OrderStatus.Completed),
                                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null);

                                foreach (BOM combo in combolist)
                                {
                                    DataSet dsAdd = new DataSet();
                                    DataTable dtAdd = new DataTable();

                                    dtAdd.Columns.Add("OrderLineID", typeof(Int64));
                                    dtAdd.Columns.Add("MaterialCode", typeof(Int64));
                                    dtAdd.Columns.Add("Plant", typeof(string));
                                    dtAdd.Columns.Add("Quantity", typeof(decimal));
                                    dtAdd.Columns.Add("MovementType", typeof(string));
                                    dtAdd.Columns.Add("StorageLoc", typeof(string));
                                    dtAdd.Columns.Add("UnitOfMeasurement", typeof(string));

                                    //foreach (BOM inv in combo.ChildBOM)
                                    //{
                                    //   Int64 locid = getLocation(inv.ProductSupplimentByProductID, Convert.ToInt32(inv.RootQty * combo.Qty));
                                    //   if (locid == -1)
                                    //       isAllCorrect = false;
                                    //   else
                                    //       inv.Path = locid.ToString();
                                    //}

                                    if (isAllCorrect)
                                    {

                                        foreach (BOM inv in combo.ChildBOM)
                                        {
                                            Int64 OrderlineID = 0;
                                            string result = "0";
                                            //ws.wsUpdateParent(ConfigurationManager.AppSettings["ISMPass"].ToString(), inv.ProductSupplimentByProductID.ProductID, Convert.ToInt32(inv.RootQty * combo.Qty), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                                            if (result == "0")
                                            {
                                                string newLMID = Globals.GetUniqueKey();

                                                OrderlineID = OrderLine.InsertOrderLine(OrderID, combo.ProductID, inv.ProductID, Convert.ToInt32(combo.Qty),
                                                    Convert.ToInt32(inv.RootQty * combo.Qty), null, inv.ProductSupplimentByProductID.StorageUOM, null, null,
                                                    OrderlineStatus.Unkitted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, newLMID);

                                                DataRow dr = dtAdd.NewRow();
                                                ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(inv.ProductID));
                                                dr["OrderLineID"] = OrderlineID;
                                                dr["MaterialCode"] = prod.ProductID;
                                                dr["Plant"] = "2010";
                                                dr["MovementType"] = "561";
                                                dr["Quantity"] = Convert.ToInt32(inv.RootQty * combo.Qty);
                                                dr["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
                                                if (prod.UOM == null || prod.UOM == 0)
                                                    dr["UnitOfMeasurement"] = "PCS";
                                                else
                                                    dr["UnitOfMeasurement"] = UnitOfMeasure.GetSAPUOMByID(Convert.ToInt32(prod.UOM));
                                                dtAdd.Rows.Add(dr);


                                                Inventory.InsertInventory(newLMID, inv.ProductID, Convert.ToInt32(inv.RootQty * combo.Qty), 0, inv.ProductSupplimentByProductID.StorageUOM, null,
                                                    null, null, null, Globals.GetDate(), InventoryStatus.Unkitted.ToString(), this.CurrentWarehouseID,
                                                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), OrderlineID, Convert.ToInt32(Session["AuditID"]), null, null);


                                                // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                                ProductTransaction ProdTran = new ProductTransaction(0, newLMID, Convert.ToInt32(inv.RootQty * combo.Qty), Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Unkitting),
                                                    OrderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                                ProdTran.OrderLineID = OrderlineID;

                                                WMSServiceProxy.AddProductTransaction(ProdTran, Convert.ToInt32(Globals.LoggedinUserID()));
                                                //ProductTransaction.InsertProductTransaction(ProdTran);
                                                // ------------------------------------- End Modify ------------------------------------- //

                                                //ProductTransaction.InsertProductTransaction(newLMID, Convert.ToInt32(inv.RootQty * combo.Qty), Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Unkitting),
                                                //    OrderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                                                Inventory invt = new Inventory(newLMID, inv.ProductID, Convert.ToInt32(inv.RootQty * combo.Qty), 1, inv.ProductSupplimentByProductID.StorageUOM,
                                                null, null, null, null, null, null, null, null, null, null, null, null, null);
                                                invt.ProductSupplimentByProductSupplimentID = inv.ProductSupplimentByProductID;
                                                InvUpdatedList.Add(invt);
                                            }
                                            else
                                            {
                                                errMsg = getWebServiceErrorMsg(result) + ", While updating the components.";
                                                isError = true;
                                                goto loopbreaker;
                                                /////throw new ArgumentOutOfRangeException("Invalid Transaction", "Error at Parent Update", "Error at Parent Update");
                                            }
                                        }

                                        string reslt = "0";
                                        //ws.wsUpdateComponent(ConfigurationManager.AppSettings["ISMPass"].ToString(), combo.ProductSupplimentByProductID.ProductID, Convert.ToInt32(combo.Qty), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                                        if (reslt == "0")
                                        {
                                            Int64 OrderlineID = OrderLine.InsertOrderLine(OrderID, combo.ProductID, combo.ProductID, Convert.ToInt32(combo.Qty),
                                                    Convert.ToInt32(combo.Qty), null, combo.ProductSupplimentByProductID.StorageUOM, null, null,
                                                    OrderlineStatus.Unkitted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, null);

                                            DataRow dr = dtAdd.NewRow();
                                            ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(combo.ProductID));
                                            dr["OrderLineID"] = OrderlineID;
                                            dr["MaterialCode"] = prod.ProductID;
                                            dr["Plant"] = "2010";
                                            dr["MovementType"] = "201";
                                            dr["Quantity"] = Convert.ToInt32(combo.Qty);
                                            dr["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
                                            if (prod.UOM == null || prod.UOM == 0)
                                                dr["UnitOfMeasurement"] = "PCS";
                                            else
                                                dr["UnitOfMeasurement"] = UnitOfMeasure.GetSAPUOMByID(Convert.ToInt32(prod.UOM));
                                            dtAdd.Rows.Add(dr);


                                            DeductInventory(combo.ProductID, combo.ProductID, OrderID, combo.Qty, OrderlineID);
                                        }
                                        else
                                        {
                                            errMsg = getWebServiceErrorMsg(reslt) + ", While updating the parent.";
                                            isError = true;
                                            goto loopbreaker;
                                        }
                                    }
                                    dsAdd.Tables.Add(dtAdd);
                                    try
                                    {
                                        SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                                        if (dsAdd.Tables[0].Rows.Count > 0)
                                        {
                                            DataSet QNDS1 = wsSoms.wsProcessKitting(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsAdd, Convert.ToInt64(Globals.LoggedinUserID()));
                                            base.errorlogofSOMS(QNDS1);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        PopupMsg(ex.Message);
                                        base.ExceptionError(ex);
                                    }
                                }

                            loopbreaker:
                                {

                                }

                                if (!isError)
                                {
                                    /////    scope.Complete();
                                    TransManager.CommitTransaction();
                                    Session["KittedList"] = InvUpdatedList;
                                    Session["KittingList1Level"] = null;
                                    Response.Redirect("UnKitting1Level.aspx?flag=11&vikatakavi=" + TransactionNo, false);
                                }
                                else
                                {
                                    foreach (Inventory tempInv in InvUpdatedList)
                                    {
                                        if ((int)tempInv.ReservedQuantity == 1)
                                        {
                                            //ws.wsUpdateComponent(ConfigurationManager.AppSettings["ISMPass"].ToString(), tempInv.ProductSupplimentByProductSupplimentID.ProductID, Convert.ToInt32(tempInv.Quantity), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());

                                            Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
                                            inventory.Quantity = 0;
                                            inventory.ReservedQuantity = 0;
                                            Inventory.UpdateInventory(inventory);
                                        }

                                        if ((int)tempInv.ReservedQuantity == 0)
                                        {
                                            //ws.wsUpdateParent(ConfigurationManager.AppSettings["ISMPass"].ToString(), tempInv.ProductSupplimentByProductSupplimentID.ProductID, Convert.ToInt32(tempInv.Quantity), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                                            Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
                                            inventory.Quantity = (int)inventory.Quantity + (int)tempInv.Quantity;
                                            Inventory.UpdateInventory(inventory);
                                        }
                                    }
                                    OrderHeader orderprocess = OrderHeader.GetOrderHeaderByID(OrderID);
                                    if (orderprocess != null)
                                    {
                                        orderprocess.Status = (byte)OrderStatus.Cancelled;
                                        orderprocess.Remarks = errMsg;
                                        OrderHeader.UpdateOrderHeader(orderprocess);
                                    }
                                    TransManager.RoleBackTransaction();
                                    PopupMsg(errMsg);
                                }
                            }
                            catch (Exception ex)
                            {
                                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "UnKitting Save error. Detail" + ex.Message, Globals.LoggedinUserID(), ex.StackTrace);
                                foreach (Inventory tempInv in InvUpdatedList)
                                {
                                    if ((int)tempInv.ReservedQuantity == 1)
                                    {
                                        //ws.wsUpdateComponent(ConfigurationManager.AppSettings["ISMPass"].ToString(), tempInv.ProductSupplimentByProductSupplimentID.ProductID, Convert.ToInt32(tempInv.Quantity), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());

                                        Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
                                        inventory.Quantity = 0;
                                        inventory.ReservedQuantity = 0;
                                        Inventory.UpdateInventory(inventory);
                                    }

                                    if ((int)tempInv.ReservedQuantity == 0)
                                    {
                                        //ws.wsUpdateParent(ConfigurationManager.AppSettings["ISMPass"].ToString(), tempInv.ProductSupplimentByProductSupplimentID.ProductID, Convert.ToInt32(tempInv.Quantity), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                                        Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
                                        inventory.Quantity = (int)inventory.Quantity + (int)tempInv.Quantity;
                                        Inventory.UpdateInventory(inventory);

                                    }
                                }
                                OrderHeader orderprocess = OrderHeader.GetOrderHeaderByID(OrderID);
                                if (orderprocess != null)
                                {
                                    orderprocess.Status = (byte)OrderStatus.Cancelled;
                                    orderprocess.Remarks = errMsg + ":" + ex.Message;
                                    OrderHeader.UpdateOrderHeader(orderprocess);
                                }

                                TransManager.RoleBackTransaction();

                                if (String.IsNullOrEmpty(errMsg))
                                    PopupMsg(ex.Message);
                                else
                                    PopupMsg(errMsg);
                            }
                            /////}
                        }
                    }
                    else
                    {
                        if (errMsg != "")
                            this.PopupMsg(errMsg);
                    }
                }
                else
                {
                    this.PopupMsg("please add the Finished products.");
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "UnKitting Save error. Detail" + ex.Message, Globals.LoggedinUserID(), ex.StackTrace);
            }
        }

        private Int64 getLocation(ProductSuppliment product, int Qty)
        {
            decimal PL = 0;
            decimal PW = 0;
            decimal PH = 0;

            int _productMultiple = 1;

            #region Select UOM and Product Multiple

            bool isUOMfound = false;
            if (product.UOM.HasValue)
            {
                if (product.UOM.ToString() == product.StorageUOM.ToString())
                {
                    _productMultiple = 1;
                    isUOMfound = true;

                    PL = product.Length.HasValue ? (decimal)product.Length : 0;
                    PW = product.Width.HasValue ? (decimal)product.Width : 0;
                    PH = product.Height.HasValue ? (decimal)product.Height : 0;
                }

                if (product.SUOM1.HasValue)
                {
                    if (isUOMfound)
                        if (product.Factor1.HasValue)
                            _productMultiple = _productMultiple * Convert.ToInt32(product.Factor1);

                    if (product.SUOM1.ToString() == product.StorageUOM.ToString())
                    {
                        isUOMfound = true;

                        PL = product.Length1.HasValue ? (decimal)product.Length1 : 0;
                        PW = product.Width1.HasValue ? (decimal)product.Width1 : 0;
                        PH = product.Height1.HasValue ? (decimal)product.Height1 : 0;
                    }


                    if (product.SUOM2.HasValue)
                    {
                        if (isUOMfound)
                            if (product.Factor2.HasValue)
                                _productMultiple = _productMultiple * Convert.ToInt32(product.Factor2);


                        if (product.SUOM2.ToString() == product.StorageUOM.ToString())
                        {
                            isUOMfound = true;

                            PL = product.Length2.HasValue ? (decimal)product.Length2 : 0;
                            PW = product.Width2.HasValue ? (decimal)product.Width2 : 0;
                            PH = product.Height2.HasValue ? (decimal)product.Height2 : 0;
                        }

                        if (product.SUOM3.HasValue)
                        {
                            if (isUOMfound)
                                if (product.Factor3.HasValue)
                                    _productMultiple = _productMultiple * Convert.ToInt32(product.Factor3);

                            if (product.SUOM3.ToString() == product.StorageUOM.ToString())
                            {
                                isUOMfound = true;

                                PL = product.Length3.HasValue ? (decimal)product.Length3 : 0;
                                PW = product.Width3.HasValue ? (decimal)product.Width3 : 0;
                                PH = product.Height3.HasValue ? (decimal)product.Height3 : 0;
                            }

                        }
                    }
                }
            }

            #endregion

            return Location.GetLocationWithSpecifiedSpace(Convert.ToInt32(Qty), PH, PW, PL, this.CurrentWarehouseID);

        }

        private void DeductInventory(Int64 ProductID, Int64 ComboID, Int64 OrderID, int Qty, Int64 OrderLineID)
        {
            int TemQty = Qty;
            Inventory.ListInventory inventory = null;
            int count = Inventory.GetInventoriesProductSupplimentIDCount(ProductID, this.CurrentWarehouseID, Qty, false, true);
            if (count == 0)
            {
                if ((Qty % 2) == 0)
                    TemQty = Qty / 2;
                else
                    TemQty = (Qty + 1) / 2;

                count = Inventory.GetInventoriesProductSupplimentIDCount(ProductID, this.CurrentWarehouseID, TemQty, false, true);
                if (count > 0)
                    inventory = Inventory.GetInventoriesProductSupplimentID(ProductID, this.CurrentWarehouseID, TemQty, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, 3);
                else
                    inventory = Inventory.GetInventoriesProductSupplimentID(ProductID, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, Convert.ToInt32(Int32.MaxValue / 2));
            }
            else
                inventory = Inventory.GetInventoriesProductSupplimentID(ProductID, this.CurrentWarehouseID, Qty, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, 1);

            if (inventory.Count > 0)
            {
                for (int k = 0; k < inventory.Count; k++)
                {
                    if (inventory[k].Quantity >= Qty)
                    {
                        inventory[k].Quantity -= Qty;
                        inventory[k].UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        inventory[k].Updatedate = Globals.GetDate();

                        Inventory invtemp = new Inventory(inventory[k].LMID, ProductID, Qty, 0, inventory[k].UOM,
                           inventory[k].BatchNo, inventory[k].LocationID, inventory[k].StockTypeID, inventory[k].SubStockTypeID,
                           inventory[k].PutawayDate, inventory[k].Status,
                           this.CurrentWarehouseID, null, null, null, ComboID, null, inventory[k].ExpiryDate);

                        invtemp.ProductSupplimentByProductSupplimentID = inventory[k].ProductSupplimentByProductSupplimentID;
                        InvUpdatedList.Add(invtemp);

                        Inventory.UpdateInventory(inventory[k]);
                        UpdateOrderLineDesc(OrderLineID, inventory[k].LMID, Qty);


                        // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                        ProductTransaction ProdTran = new ProductTransaction(0, inventory[k].LMID, -1 * Qty, Globals.GetDate(),
                            inventory[k].LocationID, null, Convert.ToInt32(TransactionType.Unkitting), OrderID, this.CurrentWarehouseID,
                            Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                        ProdTran.OrderLineID = OrderLineID;

                        WMSServiceProxy.AddProductTransaction(ProdTran, Convert.ToInt32(Globals.LoggedinUserID()));
                        //ProductTransaction.InsertProductTransaction(ProdTran);
                        // --------------------------------- End Modify --------------------------------- //


                        //ProductTransaction.InsertProductTransaction(inventory[k].LMID, -1 * Qty, Globals.GetDate(),
                        //    inventory[k].LocationID, null, Convert.ToInt32(TransactionType.Unkitting), OrderID, this.CurrentWarehouseID,
                        //    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);


                        k = inventory.Count;
                    }
                    else
                    {
                        Qty = Qty - Convert.ToInt32(inventory[k].Quantity);
                        inventory[k].UpdatedBy = Convert.ToInt32(User.Identity.Name);
                        inventory[k].Updatedate = Globals.GetDate();

                        Inventory invtemp = new Inventory(inventory[k].LMID, ProductID, inventory[k].Quantity, 0, inventory[k].UOM,
                            inventory[k].BatchNo, inventory[k].LocationID, inventory[k].StockTypeID, inventory[k].SubStockTypeID,
                            inventory[k].PutawayDate, inventory[k].Status,
                            this.CurrentWarehouseID, null, null, null, ComboID, null, inventory[k].ExpiryDate);

                        invtemp.ProductSupplimentByProductSupplimentID = inventory[k].ProductSupplimentByProductSupplimentID;
                        InvUpdatedList.Add(invtemp);

                        UpdateOrderLineDesc(OrderLineID, inventory[k].LMID, Convert.ToInt32(inventory[k].Quantity));


                        // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                        ProductTransaction ProdTran = new ProductTransaction(0, inventory[k].LMID, -1 * inventory[k].Quantity, Globals.GetDate(),
                         inventory[k].LocationID, null, Convert.ToInt32(TransactionType.Unkitting), OrderID, this.CurrentWarehouseID,
                         Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                        ProdTran.OrderLineID = OrderLineID;

                        WMSServiceProxy.AddProductTransaction(ProdTran, Convert.ToInt32(Globals.LoggedinUserID()));
                        //ProductTransaction.InsertProductTransaction(ProdTran);
                        // ------------------------------------ End Modify ------------------------------------ //

                        //ProductTransaction.InsertProductTransaction(inventory[k].LMID, -1 * inventory[k].Quantity, Globals.GetDate(),
                        // inventory[k].LocationID, null, Convert.ToInt32(TransactionType.Unkitting), OrderID, this.CurrentWarehouseID,
                        // Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                        inventory[k].Quantity = 0;
                        Inventory.UpdateInventory(inventory[k]);



                        if (Qty == 0)
                            k = inventory.Count;
                    }
                }

            }
            else
                throw new ArgumentOutOfRangeException("Invalid Transaction", "Error at Stock level", "Error at Stock level");
        }

        private void UpdateOrderLineDesc(Int64 OrderLineID, string LMID, int Qty)
        {
            OrderLine order = OrderLine.GetOrderLineByID(OrderLineID);
            if (order.Description != null)
            {
                if (order.Description.ToString() != "")
                {
                    order.Description = order.Description.ToString() + "$" + LMID.ToString() + "#" + Qty.ToString();
                }
                else
                {
                    order.Description = LMID.ToString() + "#" + Qty.ToString();
                }
            }
            else
            {
                order.Description = LMID.ToString() + "#" + Qty.ToString();
            }
            OrderLine.UpdateOrderLine(order);
        }
        private string getWebServiceErrorMsg(string ErrCode)
        {
            string err = "";
            if (ErrCode == "1")
                err = "Webservice: Fail, error occurred";

            if (ErrCode == "100")
                err = "Webservice: Invalid Password";

            if (ErrCode == "101")
                err = "Webservice: Invalid ProdCode";

            if (ErrCode == "102")
                err = "Webservice: Invalid Quantity";

            return err;
        }

        // Added by Jay Chung(2011-3-15)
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