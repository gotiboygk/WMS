//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     3-Aug-2011    James               Unkitting process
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
using System.Collections.Generic;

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
                Session["KittingList1Level"] = new List<KittingModel>();
                Session["AddKitting1Level"] = null;

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        string script = String.Format(@"parent.GetParentModelPopup1('Un-Kitting details','<iframe src=\'Kitting/PrintLMID1N.aspx?flag=111&vikatakavi={0}\' width=\'100%\' height=\'500px\' title=\'Un-kitting Details\' ></iframe>');", Request.QueryString["vikatakavi"].ToString());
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
                    var inv = (KittingComponentModel[])DataBinder.Eval(e.Row.DataItem, "SubProductList");
                    ctrl.DataSource = inv;
                    ComboQty = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Qty"));
                    ctrl.DataBind();
                }
            }
        }

        public string GetjScript(int index)
        {
            return String.Format(@"javascript:parent.GetParentModelPopup1('Unkit a Product','<iframe src=\'Kitting/Add2unKitting1LevelN.aspx?chld_id='+ window.frameElement.id + '&edit={0}' +'\' width=\'100%\' height=\'500px\' title=\'Modify Un-kitting Details\' ></iframe>'); return false;", index);
        }

        protected void gvwComponent_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.DataItem != null)
                {
                    var inv = e.Row.DataItem as KittingComponentModel;
                    e.Row.Cells[3].Text = String.Format("{0:f0}", inv.RootQty * ComboQty);
                }
            }
        }

        protected void gvwCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["KittingList1Level"] != null)
            {
                var dt = (List<KittingModel>)Session["KittingList1Level"];
                dt.RemoveAt(gvwCombo.SelectedIndex);
                gvwCombo.DataSource = dt;
                gvwCombo.DataBind();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            if (Session["KittingList1Level"] != null)
            {
                var dt = (List<KittingModel>)Session["KittingList1Level"];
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
                    var combolist = (List<KittingModel>)Session["KittingList1Level"];

                    if (combolist.Count == 0)
                    {
                        PopupMsg("No product to UnKit!");
                        return;
                    }
                    var errMsg = string.Empty;
                    var ht = new Hashtable();

                    foreach (var combo in combolist)
                    {
                        int CurrentStock = 0;
                        if (!ht.ContainsKey(combo.ProductID))
                        {
                            CurrentStock = WMSServiceProxy.GetCurrentDeductableProductStock(Convert.ToInt64(combo.ProductID), this.CurrentWarehouseID);
                            ht.Add(combo.ProductID, CurrentStock);
                        }
                        else
                            CurrentStock = Convert.ToInt32(ht[combo.ProductID]);

                        CurrentStock = CurrentStock - Convert.ToInt32(combo.Qty);
                        ht[combo.ProductID] = CurrentStock;

                        if (CurrentStock < 0)
                        {
                            var prod = ProductSuppliment.GetProductSupplimentByID(combo.ProductID.Value);
                            errMsg = prod.ProductName + " : Insufficient Inventory. " + prod.ProductName + "(" + prod.ProductID + ") " + " Required Units:" + Convert.ToInt32(combo.Qty).ToString();
                            PopupMsg(errMsg);
                            return;
                        }
                    }

                    KittingParameter parameter = new KittingParameter();
                    parameter.AuditID = Convert.ToInt32(Session["AuditID"]);
                    parameter.KittingModelList = combolist.ToArray();
                    parameter.DocumnetReference = txtDocumentReference.Text;
                    parameter.ExternalReference = txtExternalReference.Text;
                    parameter.ForwardOrderRef = txtForwardOrderRef.Text;
                    parameter.KittingType = "UnKitting";
                    parameter.LoginUserID = Convert.ToInt32(Globals.LoggedinUserID());
                    parameter.OrderDate = DateTime.Parse(txtOrderDate.Text);
                    parameter.UserID = Convert.ToInt32(User.Identity.Name);
                    parameter.WarehouseID = this.CurrentWarehouseID;

                    string errorMsg = WMSServiceProxy.UnKittingSaveClick(ref parameter);

                    if (string.IsNullOrEmpty(errorMsg))
                    {
                        var kittedList = new List<KittingPrint>();
                        kittedList.AddRange(parameter.KittingPrintList);

                        Session["KittedList"] = kittedList;
                        Session["KittingList1Level"] = null;
                        Response.Redirect("UnKitting1LevelN.aspx?flag=11&vikatakavi=" + parameter.TransactionNo, false);
                    }
                    else
                    {
                        PopupMsg(errorMsg);
                    }

                }
                else
                {
                    this.PopupMsg("please add the Finished products.");
                }
            }
            catch (Exception ex)
            {
                PopupMsg(ex.Message);
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Un-Kitting:" + ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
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