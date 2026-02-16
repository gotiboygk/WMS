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
using QI.BLL.WMS;
using QI.UI.Admin;
using QI;
using System.Collections.Generic;
using Microsoft.Web.Services3.Security.Tokens;

public partial class Kitting_CKitting_CUKitting : AdminBasePage
{
    Inventory.ListInventory InvUpdatedList = new Inventory.ListInventory();

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);
        btnAdd.Visible = this.IsInRole(Modules.CustomUnKit, AccessLevel.WriteAccess);
        btnSave.Visible = this.IsInRole(Modules.CustomUnKit, AccessLevel.WriteAccess);

        if (Page.IsPostBack)
            return;

        txtOrderDate.Text = Globals.GetDate().ToShortDateString();
        Session["UnCustomKits"] = new List<QI.BLL.WMS.CustomKit>();

        if (Request.QueryString["flag"] != null && Request.QueryString["flag"].ToString() == "11")
        {
            string script = String.Format(@"parent.GetParentModelPopup1('Kitting details','<iframe src=\'Kitting/PrintLMID1.aspx?flag=111&vikatakavi={0}\' width=\'100%\' height=\'500px\' title=\'Un-kitting Details\' ></iframe>');", Request.QueryString["vikatakavi"].ToString());
            // string script = String.Format(@"parent.GetParentModelPopup1('Kitting details','<iframe src=""Kitting/PrintLMID1.aspx?flag=11&vikatakavi={0}\' width=\'100%\' height=\'500px\' title=\'Un-kitting Details\' ></iframe>');", Request.QueryString["vikatakavi"].ToString());
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_popkittedlist", script, true);
        }
    }

    #endregion

    #region Button Events

    protected void btnSave_Click(object sender, EventArgs e)
    {
        //1. Get data from session. Give up if no data exist
        var uCustomKits = Session["UnCustomKits"] as List<QI.BLL.WMS.CustomKit>;
        if (uCustomKits == null)
        {
            PopupMsg("Please add product(s) to unkit.");
            return;
        }

        var isError = false;
        var errMsg = string.Empty;
        WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
        if (warehouse == null)
            return;

        var seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Kitting));
        var transactionNo = seq.SqnceNo.ToString();
        seq.SqnceNo = seq.SqnceNo.Value + 1;
        Sequenceno.UpdateSequenceno(seq);

        try
        {
            //1. structure
            //--- each row of custom kitting = 1 orderheader
            // -- parent and component under the orderheader
            foreach (CustomKit uCustomKit in uCustomKits)
            {
                #region declare dataset for processing
                DataSet dsAdd = new DataSet();
                DataTable dtAdd = new DataTable();
                dtAdd.Columns.Add("OrderLineID", typeof(Int64));
                dtAdd.Columns.Add("MaterialCode", typeof(Int64));
                dtAdd.Columns.Add("Plant", typeof(string));
                dtAdd.Columns.Add("Quantity", typeof(decimal));
                dtAdd.Columns.Add("MovementType", typeof(string));
                dtAdd.Columns.Add("StorageLoc", typeof(string));
                dtAdd.Columns.Add("UnitOfMeasurement", typeof(string));
                #endregion

                #region get data
                var newTransID = 0; // By Paul Tam for UnCustomKit on 20101210

                //1. create orderheader for alll items under this bom
                var orderHeaderID = OrderHeader.InsertOrderHeader(transactionNo, transactionNo, DateTime.Parse(txtOrderDate.Text),
                    null, Convert.ToInt32(QI.OrderType.Unkitting), null, null, txtDocumentReference.Text, txtExternalReference.Text, txtForwardOrderRef.Text,
                    true, this.CurrentWarehouseID, null, Convert.ToByte(QI.OrderStatus.Completed),
                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null);

                //2. get bom stucture from db
                var cusBom = WMSServiceProxy.GetCustomBOMDetailsInfo(uCustomKit.TransID);

                //3 get parent item by its prodsupp id
                var pProductSuppliment = ProductSuppliment.GetProductSupplimentByID(uCustomKit.ProdSuppID);

                //parent lmid
                var lmid = string.Empty;

                //4. add orderline (parent)
                long pOrderlineID = OrderLine.InsertOrderLine(orderHeaderID, pProductSuppliment.ProductSupplimentID,
                        pProductSuppliment.ProductSupplimentID, uCustomKit.Quantity, uCustomKit.Quantity, null, pProductSuppliment.StorageUOM, null, null,
                        OrderlineStatus.Unkitted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, null);
                #endregion

                //5. add custom kit transaction for unkit
                WMSServiceProxy.InsertCustomKitFGTrans(Globals.LoggedinUserID().Value, pOrderlineID, 0, uCustomKit.BomLotID, uCustomKit.ProdSuppID, uCustomKit.Quantity, string.Empty, 2, string.Empty, string.Empty, txtDocumentReference.Text,
                    Globals.GetDate(), true, Globals.LoggedinUserID().Value);
                newTransID = Convert.ToInt32(WMSServiceProxy.GetCustomKitFGMaxTransID());

                #region 6. foreach the dataset from bom structure from db
                foreach (DataRow drCustBom in cusBom.Tables[0].Rows)
                {
                    lmid = (string)drCustBom["LMID"];
                    var cProdCode = (string)drCustBom["ComponentID"];
                    var ratio = (decimal)drCustBom["Ratio"];
                    var bomlogID = (long)drCustBom["BOMLogID"];
                    var bomLotID = (long)drCustBom["BOMLotID"];

                    var cProductSuppliment = ProductSuppliment.GetProductSupplimentByCode(cProdCode);

                    string newLMID = Globals.GetUniqueKey();

                    //add orderline (component)
                    long orderlineID = OrderLine.InsertOrderLine(orderHeaderID, pProductSuppliment.ProductSupplimentID,
                        cProductSuppliment.ProductSupplimentID, uCustomKit.Quantity, (int)ratio * uCustomKit.Quantity, null, pProductSuppliment.StorageUOM, null, null,
                        OrderlineStatus.Unkitted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, newLMID);

                    #region SOMS for Child
                    DataRow dr = dtAdd.NewRow();
                    dr["OrderLineID"] = orderlineID;
                    dr["MaterialCode"] = cProductSuppliment.ProductID;
                    dr["Plant"] = "2010";
                    dr["MovementType"] = "561";
                    dr["Quantity"] = ratio * uCustomKit.Quantity;
                    dr["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
                    if (cProductSuppliment.UOM == null || cProductSuppliment.UOM == 0)
                        dr["UnitOfMeasurement"] = "PCS";
                    else
                        dr["UnitOfMeasurement"] = UnitOfMeasure.GetSAPUOMByID(cProductSuppliment.UOM.Value);
                    dtAdd.Rows.Add(dr);
                    #endregion

                    //add inventory (component)
                    Inventory.InsertInventory(newLMID, cProductSuppliment.ProductSupplimentID,
                        (int)ratio * uCustomKit.Quantity, 0, cProductSuppliment.StorageUOM, null,
                        null, null, null, Globals.GetDate(), InventoryStatus.Unkitted.ToString(), this.CurrentWarehouseID,
                        Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderlineID, Convert.ToInt32(Session["AuditID"]), null, null);

                    //add prod transaction (component)
                    ProductTransaction.InsertProductTransaction(newLMID, (int)ratio * uCustomKit.Quantity, Globals.GetDate(), null, null, Convert.ToInt32(QI.TransactionType.Unkitting),
                        orderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                    //add prod transaction for display
                    Inventory invt = new Inventory(newLMID, cProductSuppliment.ProductSupplimentID, (int)ratio * uCustomKit.Quantity, 1,
                        cProductSuppliment.StorageUOM, null, null, null, null, null, null, null, null, null, null, null, null, null);
                    invt.ProductSupplimentByProductSupplimentID = cProductSuppliment;
                    InvUpdatedList.Add(invt);

                    //add custom kit detail table (indicate unkit for component)
                    WMSServiceProxy.InsertCustomKitDetails(Globals.LoggedinUserID().Value, orderlineID, bomlogID, bomLotID, newTransID,
                        uCustomKit.Quantity, ratio * uCustomKit.Quantity, 2, Globals.GetDate());
                }
                #endregion

                #region SOMS for Parent
                var drwSOMSParent = dtAdd.NewRow();
                drwSOMSParent["OrderLineID"] = pOrderlineID;
                drwSOMSParent["MaterialCode"] = pProductSuppliment.ProductID;
                drwSOMSParent["Plant"] = "2010";
                drwSOMSParent["MovementType"] = "201";
                drwSOMSParent["Quantity"] = uCustomKit.Quantity;
                drwSOMSParent["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(this.CurrentWarehouseID));
                if (pProductSuppliment.UOM == null || pProductSuppliment.UOM == 0)
                    drwSOMSParent["UnitOfMeasurement"] = "PCS";
                else
                    drwSOMSParent["UnitOfMeasurement"] = UnitOfMeasure.GetSAPUOMByID(Convert.ToInt32(pProductSuppliment.UOM));
                dtAdd.Rows.Add(drwSOMSParent);
                #endregion

                #region 7. process un kitting
                // Get LMID from FGTrans (By Paul Tam on 20101215)
                var inventory = Inventory.GetInventoryByID(lmid);
                inventory.Quantity -= uCustomKit.Quantity;
                inventory.Updatedate = DateTime.Now;
                inventory.UpdatedBy = Globals.LoggedinUserID().Value;
                Inventory.UpdateInventory(inventory);

                //add prod transaction (parent)
                ProductTransaction.InsertProductTransaction(lmid, -1 * uCustomKit.Quantity, Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(QI.TransactionType.Unkitting),
                    orderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                //add prod transaction for display
                Inventory pInvt = new Inventory(inventory.LMID, pProductSuppliment.ProductSupplimentID, uCustomKit.Quantity, 0,
                    pProductSuppliment.StorageUOM, null, null, null, null, null, null, null, null, null, null, null, null, null);
                pInvt.ProductSupplimentByProductSupplimentID = pProductSuppliment;
                InvUpdatedList.Add(pInvt);

                dsAdd.Tables.Add(dtAdd);
                SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                if (dsAdd.Tables[0].Rows.Count > 0)
                {
                    DataSet QNDS1 = wsSoms.wsProcessKitting(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsAdd, Convert.ToInt64(Globals.LoggedinUserID()));
                    base.errorlogofSOMS(QNDS1);
                }
                #endregion
            }

            if (!isError)
            {
                TransManager.CommitTransaction();
                Session["KittedList"] = InvUpdatedList;
                Session["UnCustomKits"] = null;
                Response.Redirect("CUKitting.aspx?flag=11&vikatakavi=" + transactionNo, false);
            }
        }
        catch (Exception ex)
        {
            PopupMsg(ex.Message);
        }
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        if (Session["UnCustomKits"] != null)
        {
            var unCustomKits = Session["UnCustomKits"] as List<QI.BLL.WMS.CustomKit>;
            gvwCombo.DataSource = unCustomKits;
            gvwCombo.DataBind();
        }
    }

    #endregion

    #region Grid Events

    protected void gvwCombo_SelectedIndexChanged(object sender, EventArgs e)
    {
        //1. Get data from session. Give up if no data exist
        var uCustomKits = Session["UnCustomKits"] as List<QI.BLL.WMS.CustomKit>;
        if (uCustomKits == null)
        {
            return;
        }

        uCustomKits.RemoveAt(gvwCombo.SelectedIndex);
        gvwCombo.DataSource = uCustomKits;
        gvwCombo.DataBind();

        //if (Session["UnKittingListExtra"] != null)
        //{
        //    DataSet ds = (DataSet)Session["UnKittingListExtra"];
        //    ds.Tables.RemoveAt(gvwCombo.SelectedIndex);

        //    if (ds.Tables.Count > 0)
        //    {
        //        DataTable dtTmpMstKit = ds.Tables[0].Clone();
        //        dtTmpMstKit.Columns["Unkit_fgQty"].Expression = "";

        //        foreach (DataTable dt in ds.Tables)
        //            dtTmpMstKit.ImportRow(dt.Rows[0]);

        //        gvwCombo.DataSource = dtTmpMstKit;
        //    }
        //    else
        //        gvwCombo.DataSource = null;
        //    gvwCombo.DataBind();
        //}
    }

    protected void gvwCombo_RowDataBind(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        var gvwComponent = e.Row.FindControl("gvwComponent") as GridView;
        if (gvwComponent == null)
            return;

        var dateitem = e.Row.DataItem as CustomKit;
        gvwComponent.DataSource = dateitem.CustomKitItems;
        gvwComponent.DataBind();
    }

    #endregion

    #region Utility

    // Added for CustKit by Paul on 20101203
    private QI.BLL.WMS.WMSService _wmsproxy;
    private QI.BLL.WMS.WMSService WMSServiceProxy
    {
        get
        {
            if (_wmsproxy == null)
            {
                _wmsproxy = new QI.BLL.WMS.WMSService();
                _wmsproxy.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                _wmsproxy.SetPolicy("ClientPolicy");
            }
            return _wmsproxy;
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

    public string GetjScript(int index)
    {
        return String.Format(@"javascript:parent.GetParentModelPopup1('Custom un-kitting','<iframe src=\'Kitting/CKitting/CUKitting.aspx?chld_id='+ window.frameElement.id + '&edit={0}' +'\' width=\'100%\' height=\'500px\' title=\'Modify Un-kitting Details\' ></iframe>'); return false;", index);
    }
}
