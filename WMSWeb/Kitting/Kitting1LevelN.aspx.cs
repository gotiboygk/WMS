//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     3-Aug-2011    James               Kitting Process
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
    public partial class Admin_Kitting_1Level : AdminBasePage
    {
        BOM.ListBOM polist = new BOM.ListBOM();
        Inventory.ListInventory InvUpdatedList = new Inventory.ListInventory();
        protected void Page_Load(object sender, EventArgs e)
        {
            btnAdd.Visible = this.IsInRole(Modules.Kitting, AccessLevel.WriteAccess);
            btnSave.Visible = this.IsInRole(Modules.Kitting, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                txtOrderDate.Text = Globals.GetDate().ToShortDateString();
                Session["KittingList1Level"] = new List<KittingModel>();
                Session["AddKitting1Level"] = null;

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        string script = String.Format(@"parent.GetParentModelPopup1('Kitting details','<iframe src=\'Kitting/PrintLMIDN.aspx?flag=11&vikatakavi={0}\' width=\'100%\' height=\'500px\' title=\'Kitting Details\' ></iframe>');", Request.QueryString["vikatakavi"].ToString());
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
            return String.Format(@"javascript:parent.GetParentModelPopup1('Kit a Product','<iframe src=\'Kitting/Add2Kitting1LevelN.aspx?chld_id='+ window.frameElement.id + '&edit={0}' +'\' width=\'100%\' height=\'500px\' title=\'Modify Kitting Details\' ></iframe>'); return false;", index);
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
                        PopupMsg("No product to Kit!");
                        return;
                    }
                    var errMsg = string.Empty;
                    var ht = new Hashtable();

                    //Check Total Quantity >= Request Quantity
                    foreach (var combo in combolist)
                    {
                        foreach (var inv in combo.SubProductList)
                        {
                            int CurrentStock = 0;
                            if (!ht.ContainsKey(inv.ProductID))
                            {
                                CurrentStock = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(inv.ProductID), this.CurrentWarehouseID, false, true);
                                ht.Add(inv.ProductID, CurrentStock);
                            }
                            else
                                CurrentStock = Convert.ToInt32(ht[inv.ProductID]);

                            CurrentStock = CurrentStock - Convert.ToInt32(inv.RootQty * combo.Qty);
                            ht[inv.ProductID] = CurrentStock;

                            if (CurrentStock < 0)
                            {
                                var prod = ProductSuppliment.GetProductSupplimentByID(combo.ProductID.Value);
                                var prodsub = ProductSuppliment.GetProductSupplimentByID(inv.ProductID.Value);
                                errMsg = prod.ProductName + " : Insufficient Inventory. Component:" + prodsub.ProductName + "(" + prodsub.ProductID + ") " + " Required Units:" + Convert.ToInt32(inv.RootQty * combo.Qty).ToString();
                                PopupMsg(errMsg);
                                return;
                            }
                        }
                    }

                    KittingParameter parameter = new KittingParameter();
                    parameter.AuditID = Convert.ToInt32(Session["AuditID"]);
                    parameter.KittingModelList = combolist.ToArray();
                    parameter.DocumnetReference = txtDocumentReference.Text;
                    parameter.ExternalReference = txtExternalReference.Text;
                    parameter.ForwardOrderRef = txtForwardOrderRef.Text;
                    parameter.KittingType = "Kitting";
                    parameter.LoginUserID = Convert.ToInt32(Globals.LoggedinUserID());
                    parameter.OrderDate = DateTime.Parse(txtOrderDate.Text);
                    parameter.UserID = Convert.ToInt32(User.Identity.Name);
                    parameter.WarehouseID = this.CurrentWarehouseID;

                    string errorMsg = WMSServiceProxy.KittingSaveClick(ref parameter);

                    if (string.IsNullOrEmpty(errorMsg))
                    {
                        var kittedList = new List<KittingPrint>();
                        kittedList.AddRange(parameter.KittingPrintList);

                        Session["KittedList"] = kittedList;
                        Session["KittingList1Level"] = null;
                        Response.Redirect("Kitting1LevelN.aspx?flag=11&vikatakavi=" + parameter.TransactionNo, false);
                    }
                    else
                    {
                        PopupMsg(errorMsg);
                    }
                }
                else
                {
                    this.PopupMsg("please add the combo products.");
                }
            }
            catch (Exception ex)
            {
                PopupMsg(ex.Message);
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Kitting:" + ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
            }
        }

        #region Not Need
        //private void DeductInventory(Int64 ProductID, Int64 ComboID, Int64 OrderID, int Qty, Int64 OrderLineID)
        //{
        //    int TemQty = Qty;
        //    Inventory.ListInventory inventory = null;
        //    int count = Inventory.GetInventoriesProductSupplimentIDCount(ProductID, this.CurrentWarehouseID, Qty, false, true);
        //    if (count == 0)
        //    {
        //        if ((Qty % 2) == 0)
        //            TemQty = Qty / 2;
        //        else
        //            TemQty = (Qty + 1) / 2;

        //        count = Inventory.GetInventoriesProductSupplimentIDCount(ProductID, this.CurrentWarehouseID, TemQty, false, true);
        //        if (count > 0)
        //            inventory = Inventory.GetInventoriesProductSupplimentID(ProductID, this.CurrentWarehouseID, TemQty, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, 3);
        //        else
        //            inventory = Inventory.GetInventoriesProductSupplimentID(ProductID, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, Convert.ToInt32(Int32.MaxValue / 2));
        //    }
        //    else
        //        inventory = Inventory.GetInventoriesProductSupplimentID(ProductID, this.CurrentWarehouseID, Qty, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, 1);

        //    if (inventory.Count > 0)
        //    {
        //        for (int k = 0; k < inventory.Count; k++)
        //        {
        //            if (inventory[k].Quantity >= Qty)
        //            {
        //                inventory[k].Quantity -= Qty;
        //                inventory[k].UpdatedBy = Convert.ToInt32(User.Identity.Name);
        //                inventory[k].Updatedate = Globals.GetDate();

        //                Inventory invtemp = new Inventory(inventory[k].LMID, ProductID, Qty, 0, inventory[k].UOM,
        //                    inventory[k].BatchNo, inventory[k].LocationID, inventory[k].StockTypeID, inventory[k].SubStockTypeID,
        //                    inventory[k].PutawayDate, inventory[k].Status,
        //                    this.CurrentWarehouseID, null, null, null, ComboID, null, inventory[k].ExpiryDate);

        //                invtemp.ProductSupplimentByProductSupplimentID = inventory[k].ProductSupplimentByProductSupplimentID;
        //                InvUpdatedList.Add(invtemp);

        //                Inventory.UpdateInventory(inventory[k]);
        //                UpdateOrderLineDesc(OrderLineID, inventory[k].LMID, Qty);

        //                // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
        //                ProductTransaction ProdTran = new ProductTransaction(0, inventory[k].LMID, -1 * Qty, Globals.GetDate(),
        //                    inventory[k].LocationID, null, Convert.ToInt32(TransactionType.Kitting), OrderID, this.CurrentWarehouseID,
        //                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
        //                ProdTran.OrderLineID = OrderLineID;
        //                ProdTran.Remark = "Normal Kit";
        //                WMSServiceProxy.AddProductTransaction(ProdTran, Convert.ToInt32(Globals.LoggedinUserID()));
        //                //ProductTransaction.InsertProductTransaction(ProdTran);
        //                // ------------------------------------- End Modify ------------------------------------- //

        //                //ProductTransaction.InsertProductTransaction(inventory[k].LMID, -1 * Qty, Globals.GetDate(),
        //                //    inventory[k].LocationID, null, Convert.ToInt32(TransactionType.Kitting), OrderID, this.CurrentWarehouseID,
        //                //    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);


        //                k = inventory.Count;
        //            }
        //            else
        //            {
        //                Qty = Qty - Convert.ToInt32(inventory[k].Quantity);
        //                inventory[k].UpdatedBy = Convert.ToInt32(User.Identity.Name);
        //                inventory[k].Updatedate = Globals.GetDate();

        //                Inventory invtemp = new Inventory(inventory[k].LMID, ProductID, inventory[k].Quantity, 0, inventory[k].UOM,
        //                    inventory[k].BatchNo, inventory[k].LocationID, inventory[k].StockTypeID, inventory[k].SubStockTypeID,
        //                    inventory[k].PutawayDate, inventory[k].Status,
        //                    this.CurrentWarehouseID, null, null, null, ComboID, null, inventory[k].ExpiryDate);

        //                invtemp.ProductSupplimentByProductSupplimentID = inventory[k].ProductSupplimentByProductSupplimentID;
        //                InvUpdatedList.Add(invtemp);

        //                UpdateOrderLineDesc(OrderLineID, inventory[k].LMID, Convert.ToInt32(inventory[k].Quantity));

        //                // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
        //                ProductTransaction ProdTran = new ProductTransaction(0, inventory[k].LMID, -1 * inventory[k].Quantity, Globals.GetDate(),
        //                 inventory[k].LocationID, null, Convert.ToInt32(TransactionType.Kitting), OrderID, this.CurrentWarehouseID,
        //                 Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
        //                ProdTran.OrderLineID = OrderLineID;
        //                ProdTran.Remark = "Normal Kit";
        //                WMSServiceProxy.AddProductTransaction(ProdTran, Convert.ToInt32(Globals.LoggedinUserID()));
        //                //ProductTransaction.InsertProductTransaction(ProdTran);
        //                // ------------------------------------- End Modify ------------------------------------- //

        //                //ProductTransaction.InsertProductTransaction(inventory[k].LMID, -1 * inventory[k].Quantity, Globals.GetDate(),
        //                // inventory[k].LocationID, null, Convert.ToInt32(TransactionType.Kitting), OrderID, this.CurrentWarehouseID,
        //                // Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

        //                inventory[k].Quantity = 0;
        //                Inventory.UpdateInventory(inventory[k]);



        //                if (Qty == 0)
        //                    k = inventory.Count;
        //            }
        //        }

        //    }
        //    else
        //        throw new ArgumentOutOfRangeException("Invalid Transaction", "Error at Stock level", "Error at Stock level");
        //}

        //private void UpdateOrderLineDesc(Int64 OrderLineID, string LMID, int Qty)
        //{
        //    OrderLine order = OrderLine.GetOrderLineByID(OrderLineID);
        //    if (order.Description != null)
        //    {
        //        if (order.Description.ToString() != "")
        //        {
        //            order.Description = order.Description.ToString() + "$" + LMID.ToString() + "#" + Qty.ToString();
        //        }
        //        else
        //        {
        //            order.Description = LMID.ToString() + "#" + Qty.ToString();
        //        }
        //    }
        //    else
        //    {
        //        order.Description = LMID.ToString() + "#" + Qty.ToString();
        //    }
        //    OrderLine.UpdateOrderLine(order);
        //}
        #endregion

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