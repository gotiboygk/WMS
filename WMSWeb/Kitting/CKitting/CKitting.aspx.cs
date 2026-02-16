using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using QI.UI.Admin;
using QI;
using QI.BLL.WMS;
using System.Collections.Generic;

public partial class Kitting_CKitting : AdminBasePage
{
    DataSet polist = new DataSet();
    Inventory.ListInventory InvUpdatedList = new Inventory.ListInventory();
    protected void Page_Load(object sender, EventArgs e)
    {
        btnAdd.Visible = this.IsInRole(Modules.CustomKit, AccessLevel.WriteAccess);
        btnSave.Visible = this.IsInRole(Modules.CustomKit, AccessLevel.WriteAccess);

        if (!Page.IsPostBack)
        {
            txtOrderDate.Text = Globals.GetDate().ToShortDateString();
            Session["KittingListExtra"] = polist;
            Session["AddKittingExtra"] = null;

            if (Request.QueryString["flag"] != null)
            {
                if (Request.QueryString["flag"].ToString() == "11")
                {
                    string script = String.Format(@"parent.GetParentModelPopup1('Kitting details','<iframe src=\'Kitting/PrintLMID.aspx?flag=11&vikatakavi={0}\' width=\'100%\' height=\'500px\' title=\'Kitting Details\' ></iframe>');", Request.QueryString["vikatakavi"].ToString());
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_popkittedlist", script, true);
                }
            }

        }
    }

    int ComboQty = 0;
    protected void gvwCombo_RowDataBind(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{                
        //    GridView ctrl = e.Row.FindControl("gvwComponent") as GridView;
        //    if (ctrl != null && e.Row.DataItem != null)
        //    {
        //        BOM.ListBOM inv = (BOM.ListBOM)DataBinder.Eval(e.Row.DataItem, "ChildBOM");
        //        ctrl.DataSource = inv;
        //        ComboQty = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Qty"));
        //        ctrl.DataBind();
        //    }
        //}

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView ctrl = e.Row.FindControl("gvwComponent") as GridView;
            if (ctrl != null && e.Row.DataItem != null)
            {
                DataSet inv = (DataSet)Session["KittingListExtra"];
                ctrl.DataSource = inv.Tables[e.Row.DataItemIndex];
                //ComboQty = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Qty"));
                ctrl.DataBind();
            }
        }

    }

    public string GetjScript(int index)
    {
        return String.Format(@"javascript:parent.GetParentModelPopup1('Custom Kitting','<iframe src=\'Kitting/CKitting/AddCKitting.aspx?chld_id='+ window.frameElement.id + '&edit={0}' +'\' width=\'100%\' height=\'500px\' title=\'Modify Kitting Details\' ></iframe>'); return false;", index);
    }

    protected void gvwComponent_RowDataBind(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //   if (e.Row.DataItem != null)
        //    {
        //        BOM inv = (BOM)e.Row.DataItem as BOM;
        //        e.Row.Cells[3].Text = String.Format("{0:f0}", inv.RootQty * ComboQty);
        //    }
        //}
    }

    protected void gvwCombo_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (Session["KittingListExtra"] != null)
        //{
        //    BOM.ListBOM dt = (BOM.ListBOM)Session["KittingListExtra"];
        //    dt.RemoveAt(gvwCombo.SelectedIndex);
        //    gvwCombo.DataSource = dt;
        //    gvwCombo.DataBind();
        //}

        if (Session["KittingListExtra"] != null)
        {
            DataSet ds = (DataSet)Session["KittingListExtra"];
            ds.Tables.RemoveAt(gvwCombo.SelectedIndex);

            if (ds.Tables.Count > 0)
            {
                DataTable dtTmpMstKit = ds.Tables[0].Clone();
                dtTmpMstKit.Columns["Kit_fgQty"].Expression = "";

                foreach (DataTable dt in ds.Tables)
                    dtTmpMstKit.ImportRow(dt.Rows[0]);

                gvwCombo.DataSource = dtTmpMstKit;
            }
            else
                gvwCombo.DataSource = null;
            gvwCombo.DataBind();
        }
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        //if (Session["KittingListExtra"] != null)
        //{
        //    BOM.ListBOM dt = (BOM.ListBOM)Session["KittingListExtra"];
        //    gvwCombo.DataSource = dt;
        //    gvwCombo.DataBind();
        //}

        if (Session["KittingListExtra"] != null)
        {
            DataSet ds = (DataSet)Session["KittingListExtra"];
            DataTable dtTmpMstKit = ds.Tables[0].Clone();

            dtTmpMstKit.Columns["Kit_fgQty"].Expression = "";
            foreach (DataTable dt in ds.Tables)
                dtTmpMstKit.ImportRow(dt.Rows[0]);

            gvwCombo.DataSource = dtTmpMstKit;
            gvwCombo.DataBind();

        }
    }

    //protected void btnSave_Click(object sender, EventArgs e)
    //{
    //    if (Session["KittingListExtra"] != null)
    //    {
    //        bool isvalid = true;
    //        string errMsg = "";
    //        DataSet dsCustBom = (DataSet)Session["KittingListExtra"];

    //        //Hashtable ht = new Hashtable();

    //        if (dsCustBom.Tables.Count == 0)
    //        {
    //            PopupMsg("No product to Kit!");
    //            return;
    //        }

    //        //foreach (DataTable dtCustBom in dsCustBom.Tables)
    //        //{
    //        //    foreach (DataRow drCustBom in dtCustBom.Rows)
    //        //    {
    //        //        int CurrentStock = 0;
    //        //        if (!ht.ContainsKey(drCustBom["ProductID"].ToString()))
    //        //        {
    //        //            CurrentStock = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(drCustBom["ProductID"]), this.CurrentWarehouseID, false, true);
    //        //            ht.Add(drCustBom["ProductID"], CurrentStock);
    //        //        }
    //        //        else
    //        //            CurrentStock = Convert.ToInt32(ht[drCustBom["ProductID"]]);

    //        //        CurrentStock = CurrentStock - Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Qty"]);
    //        //        ht[drCustBom["ProductID"].ToString()] = CurrentStock;

    //        //        if (CurrentStock < 0)
    //        //        {
    //        //            isvalid = false;
    //        //            errMsg = drCustBom["ParentName"].ToString() + " : Insufficient Inventory. Component:" + drCustBom["ComboName"].ToString() + "(" + drCustBom["ComboID"].ToString() + ") " + " Required Units:" + Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]);
    //        //            break;
    //        //        }
    //        //    }
    //        //}

    //        if (!isvalid)
    //        {
    //            if (errMsg != "")
    //                this.PopupMsg(errMsg);
    //            return;
    //        }

    //        //ht = null;
    //        Hashtable ht = new Hashtable();
    //        bool isError = false;

    //        WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
    //        if (warehouse == null)
    //            return;

    //        Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Kitting));
    //        string TransactionNo = seq.SqnceNo.ToString();
    //        seq.SqnceNo = (decimal)seq.SqnceNo + 1;
    //        Sequenceno.UpdateSequenceno(seq);
    //        int orderheaderID = 0;
    //        int newTransID = 0; // By Paul Tam on 20101210
    //        try
    //        {
    //            orderheaderID = OrderHeader.InsertOrderHeader(TransactionNo, TransactionNo, DateTime.Parse(txtOrderDate.Text),
    //                null, Convert.ToInt32(QI.OrderType.Kitting), null, null, txtDocumentReference.Text, txtExternalReference.Text, txtForwardOrderRef.Text,
    //                true, this.CurrentWarehouseID, null, Convert.ToByte(QI.OrderStatus.Completed),
    //                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null);

    //            foreach (DataTable dtCustBom in dsCustBom.Tables)
    //            {
    //                foreach (DataRow drCustBom in dtCustBom.Rows)
    //                {
    //                    int CurrentStock = 0;
    //                    if (!ht.ContainsKey(drCustBom["ProductID"].ToString()))
    //                    {
    //                        CurrentStock = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(drCustBom["ProductID"]), this.CurrentWarehouseID, false, true);
    //                        ht.Add(drCustBom["ProductID"], CurrentStock);
    //                    }
    //                    else
    //                        CurrentStock = Convert.ToInt32(ht[drCustBom["ProductID"]]);

    //                    CurrentStock = CurrentStock - Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]);
    //                    ht[drCustBom["ProductID"].ToString()] = CurrentStock;

    //                    if (CurrentStock < 0)
    //                    {
    //                        isvalid = false;
    //                        //errMsg = drCustBom["ParentName"].ToString() + " : Insufficient Inventory. Component:" + drCustBom["ComboName"].ToString() + "(" + drCustBom["ComboID"].ToString() + ") " + " Required Units:" + Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]);
    //                        PopupMsg("Insufficient Component");
    //                        return;
    //                    }
    //                }

    //                newTransID = 0; // By Paul Tam on 20101210

    //                // Fixed By Paul on 20101209
    //                DataSet dsAdd = new DataSet();
    //                DataTable dtAdd = new DataTable();
    //                dtAdd.Columns.Add("OrderLineID", typeof(Int64));
    //                dtAdd.Columns.Add("MaterialCode", typeof(Int64));
    //                dtAdd.Columns.Add("Plant", typeof(string));
    //                dtAdd.Columns.Add("Quantity", typeof(decimal));
    //                dtAdd.Columns.Add("StorageLoc", typeof(string));
    //                dtAdd.Columns.Add("UnitOfMeasurement", typeof(string));
    //                dtAdd.Columns.Add("MovementType", typeof(string));
    //                // End Fix

    //                int orderlineID = 0;
    //                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]));
    //                string newLMID = Globals.GetUniqueKey();

    //                // Fix by Paul on 20101209
    //                orderlineID = OrderLine.InsertOrderLine(orderheaderID, Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]),
    //                    Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), null, ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"])).StorageUOM, null, null,
    //                    OrderlineStatus.Kitted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, newLMID);

    //                DataRow dr = dtAdd.NewRow();
    //                ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]));
    //                dr["OrderLineID"] = orderlineID;
    //                dr["MaterialCode"] = prod.ProductID;
    //                dr["Plant"] = "2010";
    //                dr["Quantity"] = Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]);
    //                dr["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
    //                dr["MovementType"] = "561";
    //                if (prod.UOM == null || prod.UOM == 0)
    //                    dr["UnitOfMeasurement"] = "PCS";
    //                else
    //                    dr["UnitOfMeasurement"] = UnitOfMeasure.GetSAPUOMByID(Convert.ToInt32(prod.UOM));
    //                dtAdd.Rows.Add(dr);
    //                // End Fix


    //                Inventory.InsertInventory(newLMID, Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), 0, product.StorageUOM, null,
    //                    null, null, null, Globals.GetDate(), InventoryStatus.Kitted.ToString(), this.CurrentWarehouseID,
    //                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderlineID, Convert.ToInt32(Session["AuditID"]), null, null);

    //                //ProductTransaction.InsertProductTransaction(newLMID, Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), Globals.GetDate(), null, null, Convert.ToInt32(QI.TransactionType.Kitting),
    //                //    orderheaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

    //                //mod by chris ay; insert orderheaderid and orderlineid
    //                var prodtran = new ProductTransaction();
    //                prodtran.LMID = newLMID;
    //                prodtran.OrderHeaderID = orderheaderID;
    //                prodtran.OrderLineID = orderlineID;
    //                prodtran.Quantity = Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]);
    //                prodtran.Remark = "Custom Kit (new module add inventory)";
    //                prodtran.TransactionDate = DateTime.Now;
    //                //prodtran.TransactionID = 0L;
    //                //prodtran.TransactionNo = 0M;
    //                prodtran.TransTypeID = Convert.ToInt32(QI.TransactionType.Kitting);
    //                prodtran.UpdatedBy = Globals.LoggedinUserID().Value;
    //                prodtran.UpdatedDate = DateTime.Now;
    //                prodtran.WarehouseSupplimentID = CurrentWarehouseID;
    //                WMSServiceProxy.AddProductTransaction(prodtran, Globals.LoggedinUserID().Value);

    //                Inventory invtemp = new Inventory(newLMID, Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), 1, product.StorageUOM,
    //                null, null, null, null, null, null, null, null, null, null, null, null, null);

    //                invtemp.ProductSupplimentByProductSupplimentID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"])); ;
    //                InvUpdatedList.Add(invtemp);

    //                // Added By Paul for CustomKit on 20101203
    //                int currentBOMLogID = 0; // Added by Paul for CustomKit on 20101203
    //                int newBomLotID = Convert.ToInt32(WMSServiceProxy.GetCustomBOMsMstMaxLotID()) + 1; // Added by Paul for CustomKit on 20101203                                            

    //                WMSServiceProxy.InsertCustomKitFGTrans(Globals.LoggedinUserID().Value, orderlineID, 0, newBomLotID,
    //                    Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), newLMID, 1,
    //                    string.Empty, string.Empty, string.Empty, Globals.GetDate(), true, Globals.LoggedinUserID().Value); // Status = 1 : Kitted
    //                newTransID = Convert.ToInt32(WMSServiceProxy.GetCustomKitFGMaxTransID());

    //                foreach (DataRow drCustBom in dtCustBom.Rows)
    //                {
    //                    var cOrderLine = OrderLine.InsertOrderLine(orderheaderID, Convert.ToInt64(drCustBom["AssemblyID"]), Convert.ToInt64(drCustBom["ProductID"]), Convert.ToInt32(drCustBom["Kit_fgQty"]),
    //                        Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]), null, ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(drCustBom["ProductID"])).StorageUOM, null, null,
    //                        OrderlineStatus.Kitted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, null);

    //                    // Fix by Paul on 20101209
    //                    var dataRow = dtAdd.NewRow();
    //                    var cProductSuppliment = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(drCustBom["ProductID"]));
    //                    dataRow["OrderLineID"] = cOrderLine;
    //                    dataRow["MaterialCode"] = cProductSuppliment.ProductID;
    //                    dataRow["Plant"] = "2010";
    //                    dataRow["MovementType"] = "201";
    //                    dataRow["Quantity"] = Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]);
    //                    dataRow["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
    //                    if (prod.UOM == null || prod.UOM == 0)
    //                        dataRow["UnitOfMeasurement"] = "PCS";
    //                    else
    //                        dataRow["UnitOfMeasurement"] = UnitOfMeasure.GetSAPUOMByID(Convert.ToInt32(prod.UOM));
    //                    dtAdd.Rows.Add(dataRow);
    //                    DeductInventory(Convert.ToInt64(drCustBom["ProductID"]), Convert.ToInt64(drCustBom["AssemblyID"]), orderheaderID, cOrderLine, Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]));
    //                    WMSServiceProxy.InsertCustomBOMmst(newBomLotID, Convert.ToInt64(drCustBom["ProductID"]), Convert.ToInt64(drCustBom["AssemblyID"]), Convert.ToInt32(drCustBom["RootQty"]), Globals.GetDate());
    //                    currentBOMLogID = Convert.ToInt32(WMSServiceProxy.GetCustomBOMsMstMaxLogID());
    //                    WMSServiceProxy.InsertCustomKitDetails(Globals.LoggedinUserID().Value, cOrderLine, currentBOMLogID, newBomLotID, newTransID, Convert.ToInt32(drCustBom["Kit_fgQty"]), Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]), 1, Globals.GetDate()); // Status = 1 : Kitted   
    //                }

    //                // Fix by Paul on 20101209
    //                dsAdd.Tables.Add(dtAdd);

    //                try
    //                {
    //                    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
    //                    if (dsAdd.Tables[0].Rows.Count > 0)
    //                    {
    //                        DataSet QNDS1 = wsSoms.wsProcessKitting(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsAdd, Convert.ToInt64(Globals.LoggedinUserID()));
    //                        base.errorlogofSOMS(QNDS1);
    //                    }
    //                }
    //                catch (Exception ex)
    //                {
    //                    PopupMsg(ex.Message);
    //                    base.ExceptionError(ex);
    //                }
    //            }

    //        loopbreaker:
    //            {

    //            }

    //            if (!isError)
    //            {
    //                ///// scope.Complete();
    //                TransManager.CommitTransaction();
    //                Session["KittedList"] = InvUpdatedList;
    //                Session["KittingListExtra"] = null;
    //                Response.Redirect("CKitting.aspx?flag=11&vikatakavi=" + TransactionNo, false);
    //            }
    //            else
    //            {
    //                foreach (Inventory tempInv in InvUpdatedList)
    //                {
    //                    if ((int)tempInv.ReservedQuantity == 0)
    //                    {
    //                        //ws.wsUpdateParent(ConfigurationManager.AppSettings["ISMPass"].ToString(), tempInv.ProductSupplimentByProductSupplimentID.ProductID, Convert.ToInt32(tempInv.Quantity), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());

    //                        Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
    //                        inventory.Quantity = (int)inventory.Quantity + (int)tempInv.Quantity;
    //                        Inventory.UpdateInventory(inventory);
    //                    }
    //                    if ((int)tempInv.ReservedQuantity == 1)
    //                    {
    //                        //ws.wsUpdateComponent(ConfigurationManager.AppSettings["ISMPass"].ToString(), tempInv.ProductSupplimentByProductSupplimentID.ProductID, Convert.ToInt32(tempInv.Quantity), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());

    //                        Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
    //                        inventory.Quantity = 0;
    //                        inventory.ReservedQuantity = 0;
    //                        Inventory.UpdateInventory(inventory);
    //                    }
    //                }
    //                OrderHeader orderprocess = OrderHeader.GetOrderHeaderByID(orderheaderID);
    //                if (orderprocess != null)
    //                {
    //                    orderprocess.Status = (byte)QI.OrderStatus.Cancelled;
    //                    orderprocess.Remarks = errMsg;
    //                    OrderHeader.UpdateOrderHeader(orderprocess);
    //                }

    //                // For CustomKit by Paul Tam (Delete records)
    //                WMSServiceProxy.UpdateCustomKitDetailsStatus(newTransID, 0, Globals.GetDate());
    //                WMSServiceProxy.UpdateCustomKitFGTransStatus(newTransID, 0, Globals.GetDate(), false);

    //                TransManager.RoleBackTransaction();
    //                PopupMsg(errMsg);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            foreach (Inventory tempInv in InvUpdatedList)
    //            {
    //                if ((int)tempInv.ReservedQuantity == 0)
    //                {
    //                    Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
    //                    inventory.Quantity = (int)inventory.Quantity + (int)tempInv.Quantity;
    //                    Inventory.UpdateInventory(inventory);
    //                }
    //                if ((int)tempInv.ReservedQuantity == 1)
    //                {
    //                    Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
    //                    inventory.Quantity = 0;
    //                    inventory.ReservedQuantity = 0;
    //                    Inventory.UpdateInventory(inventory);
    //                }
    //            }
    //            OrderHeader orderprocess = OrderHeader.GetOrderHeaderByID(orderheaderID);
    //            if (orderprocess != null)
    //            {
    //                orderprocess.Status = (byte)QI.OrderStatus.Cancelled;
    //                orderprocess.Remarks = errMsg + ":" + ex.Message;
    //                OrderHeader.UpdateOrderHeader(orderprocess);
    //            }

    //            // For CustomKit by Paul Tam (Delete records)
    //            WMSServiceProxy.UpdateCustomKitDetailsStatus(newTransID, 0, Globals.GetDate());
    //            WMSServiceProxy.UpdateCustomKitFGTransStatus(newTransID, 0, Globals.GetDate(), false);
    //            if (String.IsNullOrEmpty(errMsg))
    //                PopupMsg("Insufficient inventory! Please check Components/Raw Material stock level.");
    //            else
    //                PopupMsg(errMsg);
    //        }
    //    }
    //    else
    //    {
    //        this.PopupMsg("please add the combo products.");
    //    }
    //}

    /// <summary>
    /// Existing Custom Kitting Logic, no db transaction is now active 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnSave_Click(object sender, EventArgs e)
    {
        var dsCustBom = Session["KittingListExtra"] as DataSet;
        if (dsCustBom == null || dsCustBom.Tables.Count == 0)
        {
            PopupMsg("No product to Kit!");
            return;
        }

        var isvalid = true;
        var errorMessage = string.Empty;
        var ht = new Hashtable();
        var isError = false;

        var warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(CurrentWarehouseID);
        if (warehouse == null)
            return;

        Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Kitting));
        string TransactionNo = seq.SqnceNo.ToString();
        seq.SqnceNo = (decimal)seq.SqnceNo + 1;
        Sequenceno.UpdateSequenceno(seq);

        var prodtrans = new List<ProductTransaction>();
        var orderheaderID = 0;
        var newTransID = 0;

        try
        {
            newTransID = 0; // By Paul Tam on 20101210
            orderheaderID = OrderHeader.InsertOrderHeader(TransactionNo, TransactionNo, DateTime.Parse(txtOrderDate.Text),
               null, Convert.ToInt32(QI.OrderType.Kitting), null, null, txtDocumentReference.Text, txtExternalReference.Text, txtForwardOrderRef.Text,
               true, this.CurrentWarehouseID, null, Convert.ToByte(QI.OrderStatus.Completed),
               Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null);

            foreach (DataTable dtCustBom in dsCustBom.Tables)
            {
                foreach (DataRow drCustBom in dtCustBom.Rows)
                {
                    int CurrentStock = 0;

                    if (ht.ContainsKey(drCustBom["ProductID"].ToString()))
                    {
                        CurrentStock = Convert.ToInt32(ht[drCustBom["ProductID"]]);
                    }
                    else
                    {
                        CurrentStock = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(drCustBom["ProductID"]), this.CurrentWarehouseID, false, true);
                        ht.Add(drCustBom["ProductID"], CurrentStock);
                    }

                    CurrentStock = CurrentStock - Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]);
                    ht[drCustBom["ProductID"].ToString()] = CurrentStock;

                    if (CurrentStock < 0)
                    {
                        isvalid = false;
                        PopupMsg("Insufficient inventory! Please check Components/Raw Material stock level.");
                        return;
                    }
                }

                newTransID = 0; // By Paul Tam on 20101210

                // Fixed By Paul on 20101209
                DataSet dsAdd = new DataSet();
                DataTable dtAdd = new DataTable();
                dtAdd.Columns.Add("OrderLineID", typeof(Int64));
                dtAdd.Columns.Add("MaterialCode", typeof(Int64));
                dtAdd.Columns.Add("Plant", typeof(string));
                dtAdd.Columns.Add("Quantity", typeof(decimal));
                dtAdd.Columns.Add("StorageLoc", typeof(string));
                dtAdd.Columns.Add("UnitOfMeasurement", typeof(string));
                dtAdd.Columns.Add("MovementType", typeof(string));
                // End Fix

                int orderlineID = 0;
                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]));
                string newLMID = Globals.GetUniqueKey();

                // Fix by Paul on 20101209
                orderlineID = OrderLine.InsertOrderLine(orderheaderID, Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]),
                    Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), null, ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"])).StorageUOM, null, null,
                    OrderlineStatus.Kitted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, newLMID);

                DataRow dr = dtAdd.NewRow();
                ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]));
                dr["OrderLineID"] = orderlineID;
                dr["MaterialCode"] = prod.ProductID;
                dr["Plant"] = "2010";
                dr["Quantity"] = Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]);
                dr["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
                dr["MovementType"] = "561";
                if (prod.UOM == null || prod.UOM == 0)
                    dr["UnitOfMeasurement"] = "PCS";
                else
                    dr["UnitOfMeasurement"] = UnitOfMeasure.GetSAPUOMByID(Convert.ToInt32(prod.UOM));
                dtAdd.Rows.Add(dr);
                // End Fix


                Inventory.InsertInventory(newLMID, Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), 0, product.StorageUOM, null,
                    null, null, null, Globals.GetDate(), InventoryStatus.Kitted.ToString(), this.CurrentWarehouseID,
                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderlineID, Convert.ToInt32(Session["AuditID"]), null, null);

                //ProductTransaction.InsertProductTransaction(newLMID, Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), Globals.GetDate(), null, null, Convert.ToInt32(QI.TransactionType.Kitting),
                //    orderheaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                //mod by chris ay; insert orderheaderid and orderlineid
                var prodtran = new ProductTransaction();
                prodtran.LMID = newLMID;
                prodtran.OrderHeaderID = orderheaderID;
                prodtran.OrderLineID = orderlineID;
                prodtran.Quantity = Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]);
                prodtran.Remark = "Custom Kit (new module add inventory)";
                prodtran.TransactionDate = DateTime.Now;
                //prodtran.TransactionID = 0L;
                //prodtran.TransactionNo = 0M;
                prodtran.TransTypeID = Convert.ToInt32(QI.TransactionType.Kitting);
                prodtran.UpdatedBy = Globals.LoggedinUserID().Value;
                prodtran.UpdatedDate = DateTime.Now;
                prodtran.WarehouseSupplimentID = CurrentWarehouseID;
                prodtrans.Add(prodtran);

                prodtran.TransactionID = WMSServiceProxy.AddProductTransaction(prodtran, Globals.LoggedinUserID().Value);

                Inventory invtemp = new Inventory(newLMID, Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), 1, product.StorageUOM,
                null, null, null, null, null, null, null, null, null, null, null, null, null);

                invtemp.ProductSupplimentByProductSupplimentID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"])); ;
                InvUpdatedList.Add(invtemp);

                // Added By Paul for CustomKit on 20101203
                int currentBOMLogID = 0; // Added by Paul for CustomKit on 20101203
                int newBomLotID = Convert.ToInt32(WMSServiceProxy.GetCustomBOMsMstMaxLotID()) + 1; // Added by Paul for CustomKit on 20101203                                            

                foreach (DataRow drCustBom in dtCustBom.Rows)
                {
                    var cOrderLine = OrderLine.InsertOrderLine(orderheaderID, Convert.ToInt64(drCustBom["AssemblyID"]), Convert.ToInt64(drCustBom["ProductID"]), Convert.ToInt32(drCustBom["Kit_fgQty"]),
                        Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]), null, ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(drCustBom["ProductID"])).StorageUOM, null, null,
                        OrderlineStatus.Kitted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, null);

                    // Fix by Paul on 20101209
                    var dataRow = dtAdd.NewRow();
                    var cProductSuppliment = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(drCustBom["ProductID"]));
                    dataRow["OrderLineID"] = cOrderLine;
                    dataRow["MaterialCode"] = cProductSuppliment.ProductID;
                    dataRow["Plant"] = "2010";
                    dataRow["MovementType"] = "201";
                    dataRow["Quantity"] = Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]);
                    dataRow["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
                    if (prod.UOM == null || prod.UOM == 0)
                        dataRow["UnitOfMeasurement"] = "PCS";
                    else
                        dataRow["UnitOfMeasurement"] = UnitOfMeasure.GetSAPUOMByID(Convert.ToInt32(prod.UOM));
                    dtAdd.Rows.Add(dataRow);
                    DeductInventory(Convert.ToInt64(drCustBom["ProductID"]), Convert.ToInt64(drCustBom["AssemblyID"]), orderheaderID, cOrderLine, Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]), ref prodtrans);
                    WMSServiceProxy.InsertCustomBOMmst(newBomLotID, Convert.ToInt64(drCustBom["ProductID"]), Convert.ToInt64(drCustBom["AssemblyID"]), Convert.ToInt32(drCustBom["RootQty"]), Globals.GetDate());
                    currentBOMLogID = Convert.ToInt32(WMSServiceProxy.GetCustomBOMsMstMaxLogID());
                    WMSServiceProxy.InsertCustomKitDetails(Globals.LoggedinUserID().Value, cOrderLine, currentBOMLogID, newBomLotID, newTransID, Convert.ToInt32(drCustBom["Kit_fgQty"]), Convert.ToInt32(drCustBom["RootQty"]) * Convert.ToInt32(drCustBom["Kit_fgQty"]), 1, Globals.GetDate()); // Status = 1 : Kitted   
                }

                // Fix by Paul on 20101209
                dsAdd.Tables.Add(dtAdd);

                SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                DataSet QNDS1 = wsSoms.wsProcessKitting(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsAdd, Convert.ToInt64(Globals.LoggedinUserID()));
                base.errorlogofSOMS(QNDS1);


                WMSServiceProxy.InsertCustomKitFGTrans(Globals.LoggedinUserID().Value, orderlineID, 0, newBomLotID,
                    Convert.ToInt64(dtCustBom.Rows[0]["AssemblyID"]), Convert.ToInt32(dtCustBom.Rows[0]["Kit_fgQty"]), newLMID, 1,
                    string.Empty, string.Empty, string.Empty, Globals.GetDate(), true, Globals.LoggedinUserID().Value); // Status = 1 : Kitted
                newTransID = Convert.ToInt32(WMSServiceProxy.GetCustomKitFGMaxTransID());

                //try
                //{
                //    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                //    if (dsAdd.Tables[0].Rows.Count > 0)
                //    {
                //        DataSet QNDS1 = wsSoms.wsProcessKitting(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsAdd, Convert.ToInt64(Globals.LoggedinUserID()));
                //        base.errorlogofSOMS(QNDS1);
                //    }
                //}
                //catch (Exception ex)
                //{
                //    PopupMsg(ex.Message);
                //    base.ExceptionError(ex);
                //}
            }


            if (!isError)
            {
                ///// scope.Complete();
                TransManager.CommitTransaction();
                Session["KittedList"] = InvUpdatedList;
                Session["KittingListExtra"] = null;
                Response.Redirect("CKitting.aspx?flag=11&vikatakavi=" + TransactionNo, false);
            }
            else
            {
                foreach (Inventory tempInv in InvUpdatedList)
                {
                    if ((int)tempInv.ReservedQuantity == 0)
                    {
                        //ws.wsUpdateParent(ConfigurationManager.AppSettings["ISMPass"].ToString(), tempInv.ProductSupplimentByProductSupplimentID.ProductID, Convert.ToInt32(tempInv.Quantity), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());

                        Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
                        inventory.Quantity = (int)inventory.Quantity + (int)tempInv.Quantity;
                        Inventory.UpdateInventory(inventory);
                    }
                    if ((int)tempInv.ReservedQuantity == 1)
                    {
                        //ws.wsUpdateComponent(ConfigurationManager.AppSettings["ISMPass"].ToString(), tempInv.ProductSupplimentByProductSupplimentID.ProductID, Convert.ToInt32(tempInv.Quantity), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());

                        Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
                        inventory.Quantity = 0;
                        inventory.ReservedQuantity = 0;
                        Inventory.UpdateInventory(inventory);
                    }
                }
                OrderHeader orderprocess = OrderHeader.GetOrderHeaderByID(orderheaderID);
                if (orderprocess != null)
                {
                    orderprocess.Status = (byte)QI.OrderStatus.Cancelled;
                    orderprocess.Remarks = errorMessage;
                    OrderHeader.UpdateOrderHeader(orderprocess);
                }

                foreach (var prodtran in prodtrans)
                {
                    ProductTransaction.DeleteProductTransaction(Globals.LoggedinUserID().Value, prodtran.TransactionID);
                }
                // For CustomKit by Paul Tam (Delete records)
                WMSServiceProxy.UpdateCustomKitDetailsStatus(newTransID, 0, Globals.GetDate());
                WMSServiceProxy.UpdateCustomKitFGTransStatus(newTransID, 0, Globals.GetDate(), false);

                TransManager.RoleBackTransaction();
                PopupMsg(errorMessage);
            }
        }
        catch (Exception ex)
        {
            foreach (Inventory tempInv in InvUpdatedList)
            {
                if ((int)tempInv.ReservedQuantity == 0)
                {
                    Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
                    inventory.Quantity = (int)inventory.Quantity + (int)tempInv.Quantity;
                    Inventory.UpdateInventory(inventory);
                }
                if ((int)tempInv.ReservedQuantity == 1)
                {
                    Inventory inventory = Inventory.GetInventoryByID(tempInv.LMID);
                    inventory.Quantity = 0;
                    inventory.ReservedQuantity = 0;
                    Inventory.UpdateInventory(inventory);
                }
            }
            OrderHeader orderprocess = OrderHeader.GetOrderHeaderByID(orderheaderID);
            if (orderprocess != null)
            {
                orderprocess.Status = (byte)QI.OrderStatus.Cancelled;
                orderprocess.Remarks = errorMessage + ":" + ex.Message;
                OrderHeader.UpdateOrderHeader(orderprocess);
            }

            foreach (var prodtran in prodtrans)
            {
                ProductTransaction.DeleteProductTransaction(Globals.LoggedinUserID().Value, prodtran.TransactionID);
            }

            // For CustomKit by Paul Tam (Delete records)
            WMSServiceProxy.UpdateCustomKitDetailsStatus(newTransID, 0, Globals.GetDate());
            WMSServiceProxy.UpdateCustomKitFGTransStatus(newTransID, 0, Globals.GetDate(), false);
            if (String.IsNullOrEmpty(errorMessage))
                PopupMsg("Insufficient inventory! Please check Components/Raw Material stock level.");
            else
                PopupMsg(errorMessage);
        }
    }

    private void DeductInventory(long prodsuppid, Int64 assemblyid, long orderheaderID, long orderlineID, int quantity, ref List<ProductTransaction> prodtrans)
    {
        int TemQty = quantity;
        //Inventory.ListInventory inventory = null;
        //int count = Inventory.GetInventoriesProductSupplimentIDCount(prodsuppid, CurrentWarehouseID, quantity, false, true);
        //if (count == 0)
        //{
        //    if ((quantity % 2) == 0)
        //        TemQty = quantity / 2;
        //    else
        //        TemQty = (quantity + 1) / 2;

        //    count = Inventory.GetInventoriesProductSupplimentIDCount(prodsuppid, this.CurrentWarehouseID, TemQty, false, true);
        //    if (count > 0)
        //        inventories = Inventory.GetInventoriesProductSupplimentID(prodsuppid, this.CurrentWarehouseID, TemQty, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, 3);
        //    else
        //        inventories = Inventory.GetInventoriesProductSupplimentID(prodsuppid, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, Convert.ToInt32(Int32.MaxValue / 2));
        //}
        //else
        //    inventories = Inventory.GetInventoriesProductSupplimentID(prodsuppid, this.CurrentWarehouseID, quantity, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, 1);

        var inventories = Inventory.GetInventoriesProductSupplimentID(prodsuppid, CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, System.Int32.MaxValue / 2);

        if (inventories.Count == 0)
            throw new Exception("Insufficient inventory! Please check Components/Raw Material stock Level.");

        var totalQuantity = inventories.Sum(t => t.Quantity);
        if (quantity > totalQuantity)
            throw new Exception("Insufficient inventory! Please check Components/Raw Material stock Level.");

        foreach (var inventory in inventories)
        {
            if (quantity == 0)
                break;

            var currQty = inventory.Quantity >= quantity ? quantity : inventory.Quantity.Value;
            inventory.Quantity = inventory.Quantity - currQty;
            inventory.UpdatedBy = Convert.ToInt32(User.Identity.Name);
            inventory.Updatedate = Globals.GetDate();
            Inventory.UpdateInventory(inventory);

            Inventory invtemp = new Inventory(inventory.LMID, prodsuppid, currQty, 0, inventory.UOM,
                inventory.BatchNo, inventory.LocationID, inventory.StockTypeID, inventory.SubStockTypeID,
                inventory.PutawayDate, inventory.Status,
                this.CurrentWarehouseID, null, null, null, assemblyid, null, inventory.ExpiryDate);
            invtemp.ProductSupplimentByProductSupplimentID = inventory.ProductSupplimentByProductSupplimentID;
            InvUpdatedList.Add(invtemp);

            //mod by chris ay; insert orderheaderid and orderlineid
            var prodtran = new ProductTransaction();
            prodtran.LMID = inventory.LMID;
            prodtran.OrderHeaderID = orderheaderID;
            prodtran.OrderLineID = orderlineID;
            prodtran.Quantity = -1 * currQty;
            prodtran.Remark = "Custom Kit (new module deduct inventory)";
            prodtran.TransactionDate = DateTime.Now;
            //prodtran.TransactionID = 0L;
            //prodtran.TransactionNo = 0M;
            prodtran.TransTypeID = Convert.ToInt32(QI.TransactionType.Kitting);
            prodtran.UpdatedBy = Globals.LoggedinUserID().Value;
            prodtran.UpdatedDate = DateTime.Now;
            prodtran.WarehouseSupplimentID = CurrentWarehouseID;
            prodtrans.Add(prodtran);

            prodtran.TransactionID = WMSServiceProxy.AddProductTransaction(prodtran, Globals.LoggedinUserID().Value);

            quantity = quantity - currQty;
            //if (inventory.Quantity >= quantity)
            //{
            //    inventory.Quantity = quantity;
            //    inventory.UpdatedBy = Convert.ToInt32(User.Identity.Name);
            //    inventory.Updatedate = Globals.GetDate();
            //    Inventory.UpdateInventory(inventory);

            //    Inventory invtemp = new Inventory(inventory.LMID, prodsuppid, quantity, 0, inventory.UOM,
            //        inventory.BatchNo, inventory.LocationID, inventory.StockTypeID, inventory.SubStockTypeID,
            //        inventory.PutawayDate, inventory.Status,
            //        this.CurrentWarehouseID, null, null, null, assemblyid, null, inventory.ExpiryDate);
            //    invtemp.ProductSupplimentByProductSupplimentID = inventory.ProductSupplimentByProductSupplimentID;
            //    InvUpdatedList.Add(invtemp);

            //    //mod by chris ay; insert orderheaderid and orderlineid
            //    var prodtran = new ProductTransaction();
            //    prodtran.LMID = inventory.LMID;
            //    prodtran.OrderHeaderID = orderheaderID;
            //    prodtran.OrderLineID = orderlineID;
            //    prodtran.Quantity = -1 * quantity;
            //    prodtran.Remark = "Custom Kit (new module deduct inventory)";
            //    prodtran.TransactionDate = DateTime.Now;
            //    //prodtran.TransactionID = 0L;
            //    //prodtran.TransactionNo = 0M;
            //    prodtran.TransTypeID = Convert.ToInt32(QI.TransactionType.Kitting);
            //    prodtran.UpdatedBy = Globals.LoggedinUserID().Value;
            //    prodtran.UpdatedDate = DateTime.Now;
            //    prodtran.WarehouseSupplimentID = CurrentWarehouseID;
            //    WMSServiceProxy.AddProductTransaction(prodtran, Globals.LoggedinUserID().Value);

            //    quantity = 0;
            //}
            //else
            //{
            //    inventory.UpdatedBy = Convert.ToInt32(User.Identity.Name);
            //    inventory.Updatedate = Globals.GetDate();
            //    inventory.Quantity = 0;
            //    Inventory.UpdateInventory(inventory);

            //    Inventory invtemp = new Inventory(inventory.LMID, prodsuppid, quantity, 0, inventory.UOM,
            //        inventory.BatchNo, inventory.LocationID, inventory.StockTypeID, inventory.SubStockTypeID,
            //        inventory.PutawayDate, inventory.Status,
            //        this.CurrentWarehouseID, null, null, null, assemblyid, null, inventory.ExpiryDate);
            //    invtemp.ProductSupplimentByProductSupplimentID = inventory.ProductSupplimentByProductSupplimentID;
            //    InvUpdatedList.Add(invtemp);

            //    //ProductTransaction.InsertProductTransaction(inventory[k].LMID, inventory[k].Quantity, Globals.GetDate(),
            //    // inventory[k].LocationID, null, Convert.ToInt32(QI.TransactionType.Kitting), OrderID, this.CurrentWarehouseID,
            //    // Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
            //    //mod by chris ay; insert orderheaderid and orderlineid
            //    var prodtran = new ProductTransaction();
            //    prodtran.LMID = inventory.LMID;
            //    prodtran.OrderHeaderID = orderheaderID;
            //    prodtran.OrderLineID = orderlineID;
            //    prodtran.Quantity = -1 * inventory.Quantity.Value;
            //    prodtran.Remark = "Custom Kit (new module deduct inventory)";
            //    prodtran.TransactionDate = DateTime.Now;
            //    //prodtran.TransactionID = 0L;
            //    //prodtran.TransactionNo = 0M;
            //    prodtran.TransTypeID = Convert.ToInt32(QI.TransactionType.Kitting);
            //    prodtran.UpdatedBy = Globals.LoggedinUserID().Value;
            //    prodtran.UpdatedDate = DateTime.Now;
            //    prodtran.WarehouseSupplimentID = CurrentWarehouseID;
            //    WMSServiceProxy.AddProductTransaction(prodtran, Globals.LoggedinUserID().Value);

            //    quantity = quantity - inventory.Quantity.Value;
            //}
        }
        //if (inventory.Count > 0)
        //{
        //    for (int k = 0; k < inventory.Count; k++)
        //    {
        //        if (inventory[k].Quantity >= quantity)
        //        {
        //            inventory[k].Quantity -= quantity;
        //            inventory[k].UpdatedBy = Convert.ToInt32(User.Identity.Name);
        //            inventory[k].Updatedate = Globals.GetDate();

        //            Inventory invtemp = new Inventory(inventory[k].LMID, prodsuppid, quantity, 0, inventory[k].UOM,
        //                inventory[k].BatchNo, inventory[k].LocationID, inventory[k].StockTypeID, inventory[k].SubStockTypeID,
        //                inventory[k].PutawayDate, inventory[k].Status,
        //                this.CurrentWarehouseID, null, null, null, assemblyid, null, inventory[k].ExpiryDate);

        //            invtemp.ProductSupplimentByProductSupplimentID = inventory[k].ProductSupplimentByProductSupplimentID;
        //            InvUpdatedList.Add(invtemp);

        //            Inventory.UpdateInventory(inventory[k]);

        //            //ProductTransaction.InsertProductTransaction(inventory[k].LMID, Qty, Globals.GetDate(),
        //            //    inventory[k].LocationID, null, Convert.ToInt32(QI.TransactionType.Kitting), OrderID, this.CurrentWarehouseID,
        //            //    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

        //            //mod by chris ay; insert orderheaderid and orderlineid
        //            var prodtran = new ProductTransaction();
        //            prodtran.LMID = inventory[k].LMID;
        //            prodtran.OrderHeaderID = orderheaderID;
        //            prodtran.OrderLineID = orderlineID;
        //            prodtran.Quantity = -1 * quantity;
        //            prodtran.Remark = "Custom Kit (new module deduct inventory)";
        //            prodtran.TransactionDate = DateTime.Now;
        //            //prodtran.TransactionID = 0L;
        //            //prodtran.TransactionNo = 0M;
        //            prodtran.TransTypeID = Convert.ToInt32(QI.TransactionType.Kitting);
        //            prodtran.UpdatedBy = Globals.LoggedinUserID().Value;
        //            prodtran.UpdatedDate = DateTime.Now;
        //            prodtran.WarehouseSupplimentID = CurrentWarehouseID;
        //            WMSServiceProxy.AddProductTransaction(prodtran, Globals.LoggedinUserID().Value);

        //            k = inventory.Count;
        //        }
        //        else
        //        {
        //            quantity = quantity - Convert.ToInt32(inventory[k].Quantity);
        //            inventory[k].UpdatedBy = Convert.ToInt32(User.Identity.Name);
        //            inventory[k].Updatedate = Globals.GetDate();

        //            Inventory invtemp = new Inventory(inventory[k].LMID, prodsuppid, inventory[k].Quantity, 0, inventory[k].UOM,
        //                inventory[k].BatchNo, inventory[k].LocationID, inventory[k].StockTypeID, inventory[k].SubStockTypeID,
        //                inventory[k].PutawayDate, inventory[k].Status,
        //                this.CurrentWarehouseID, null, null, null, assemblyid, null, inventory[k].ExpiryDate);

        //            invtemp.ProductSupplimentByProductSupplimentID = inventory[k].ProductSupplimentByProductSupplimentID;
        //            InvUpdatedList.Add(invtemp);

        //            //ProductTransaction.InsertProductTransaction(inventory[k].LMID, inventory[k].Quantity, Globals.GetDate(),
        //            // inventory[k].LocationID, null, Convert.ToInt32(QI.TransactionType.Kitting), OrderID, this.CurrentWarehouseID,
        //            // Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
        //            //mod by chris ay; insert orderheaderid and orderlineid
        //            var prodtran = new ProductTransaction();
        //            prodtran.LMID = inventory[k].LMID;
        //            prodtran.OrderHeaderID = orderheaderID;
        //            prodtran.OrderLineID = orderlineID;
        //            prodtran.Quantity = -1 * quantity;
        //            prodtran.Remark = "Custom Kit (new module deduct inventory)";
        //            prodtran.TransactionDate = DateTime.Now;
        //            //prodtran.TransactionID = 0L;
        //            //prodtran.TransactionNo = 0M;
        //            prodtran.TransTypeID = Convert.ToInt32(QI.TransactionType.Kitting);
        //            prodtran.UpdatedBy = Globals.LoggedinUserID().Value;
        //            prodtran.UpdatedDate = DateTime.Now;
        //            prodtran.WarehouseSupplimentID = CurrentWarehouseID;
        //            WMSServiceProxy.AddProductTransaction(prodtran, Globals.LoggedinUserID().Value);

        //            inventory[k].Quantity = 0;
        //            Inventory.UpdateInventory(inventory[k]);

        //            if (quantity == 0)
        //                k = inventory.Count;
        //        }
        //    }
        //}
        //else
        //    throw new ArgumentOutOfRangeException("Invalid Transaction", "Insufficient inventory! Please check Components/Raw Material stock level.", "Insufficient inventory! Please check Components/Raw Material stock level.");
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

    // Added for CustKit by Paul on 20101203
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
