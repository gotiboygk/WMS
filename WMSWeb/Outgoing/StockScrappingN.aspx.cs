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
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class StockScrapping : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.aceProduct.ServiceMethod = "wsGetProdList";
        }

        [System.Web.Services.WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string[] wsGetProdList(string prefixText, int count)
        {
            var service = new QI.BLL.Inventory.WMSQNDBService();
            service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            service.SetPolicy("ClientPolicy");
            return service.wsGetProdList(prefixText, count);
        }

        protected void btnPackedConfirm_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtProduct.Text.Trim()) && !string.IsNullOrEmpty(txtQty.Text))
            {

                var productCode = Validation.GetProductCode(txtProduct.Text.Trim());

                if (Globals.IsNumeric(productCode))
                {
                    Hashtable ht = new Hashtable();
                    ProductSuppliment product = ProductSuppliment.GetProductSupplimentByCode(productCode);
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
                else if (!string.IsNullOrEmpty(productCode))
                {
                    PopupMsg(productCode);
                    return;
                }
            }
            else 
            {
                PopupMsg("Please input valid Product.");
            }
        }

        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool isValid;
            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            Button btn = sender as Button;

            if (string.IsNullOrEmpty(txtProduct.Text.Trim())) 
            {
                PopupMsg("Please input valid Product.");
                return;
            }

            try
            {
                long productSupplimentID = 0;
                if (!string.IsNullOrEmpty(txtProduct.Text))
                {
                    productSupplimentID = GetddlProductsSelectedValue();
                    if (productSupplimentID == 0)
                        return;
                }

                StockScrappingParameter parameter = new StockScrappingParameter();
                parameter.ErrMsg = "";
                parameter.ProductSupplimentID = productSupplimentID;
                parameter.isRepOffice = this.chkRepOffice.Checked;
                parameter.WarehouseID = this.CurrentWarehouseID;
                parameter.ReqQty = Convert.ToInt32(this.txtQty.Text.Trim());
                parameter.Batchno = null;
                parameter.Lotno = null;
                parameter.UserName = Convert.ToInt32(User.Identity.Name);
                parameter.UserID = Convert.ToInt32(Globals.LoggedinUserID());
                parameter.ExternalRef = txtExternal.Text.Trim();
                parameter.DocumentRef = txtDocumentReference.Text.Trim();
                parameter.PrintList = inventoryList.ToArray();

                //btnConfirm was clicked.
                if (btn.ID == "btnConfirm")
                    parameter.ManualPickList = new List<ManualPickDTO>().ToArray();
                //btnPacked was click. User manually select the inventories to be packed.
                else if (Session["ManualPick1#" + productSupplimentID.ToString()] != null)
                {
                    var manualPickList = Session["ManualPick1#" + productSupplimentID.ToString()] as List<ManualPickDTO>;
                    parameter.ManualPickList = manualPickList.ToArray();
                }
                //btnPacked was click. The inventories to be packed was selected automatic by function
                else
                {
                    parameter.ManualPickList = new List<ManualPickDTO>().ToArray();
                }

                isValid = WMSServiceProxy.StockScrappingManualPacked(ref parameter);

                if (isValid)
                {
                    Session["CurrentPickList"] = parameter.PrintList;
                    //this.ddlProductCode.SelectedValue = "";
                    //this.ddlProducts.SelectedValue = "";
                    this.txtProduct.Text = "";
                    this.btnConfirm.Visible = true;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetActionBlockerModelPopupOFF();parent.GetParentModelPopup1('Print Pick List','<iframe src=""Outgoing/PrintPickingList.aspx?flag=111"" width=""100%"" height=""500px"" title=""Print Picklist"" ></iframe>');"), true);
                }
                else
                {
                    PopupMsg(parameter.ErrMsg);
                    btnConfirm.Visible = true;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Convert.ToInt32(Globals.LoggedinUserID()), ex.StackTrace);
                PopupMsg(ex.Message);
                this.btnConfirm.Visible = true;
            }
        }

        private Int64 GetddlProductsSelectedValue()
        {
            var productCode = Validation.GetProductCode(txtProduct.Text.Trim());
            if (Globals.IsNumeric(productCode))
            {
                var product = ProductSuppliment.GetProductSupplimentByCode(productCode);

                return product.ProductSupplimentID;
            }
            else 
            {
                PopupMsg(productCode);
                return 0;
            }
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