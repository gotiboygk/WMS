//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday October 11, 2009  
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
using QI.BLL.Inventory;
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
namespace QI.UI.Admin
{

    public partial class OrderProcessing_AdvanceShipment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                var products = ProductSuppliment.GetProductSupplimentFilteredList();

                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();

                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
            }
            base.Page_Load(sender, e);
        }

        protected void btnShipment_Click(object sender, EventArgs e)
        {
            string result = "-1";
            string msg = "";

            try
            {
                //WMSWebService ws = new WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                
                if (warehouse != null)
                {
                    result = WMSWebService.wsAdvanceShipment(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouse.WarehouseID.Value, Globals.LoggedinUserName(), ddlShipmentType.SelectedValue, Convert.ToInt32(txtYear.Text), Convert.ToInt32(txtWeek.Text), ddlProductCode.SelectedValue, Convert.ToInt32(txtComboQty.Text), txtRemarks.Text);                                          
                   //result =  ws.wsAdvanceShipment(ConfigurationManager.AppSettings["ISMPass"].ToString(), warehouse.WarehouseID.Value, Globals.LoggedinUserName(), ddlShipmentType.SelectedValue, Convert.ToInt32(txtYear.Text), Convert.ToInt32(txtWeek.Text), ddlProductCode.SelectedValue, Convert.ToInt32(txtComboQty.Text), txtRemarks.Text);                                          
                }

            }
            catch (Exception ex) {
                result = "0";
                PopupMsg(ex.Message);
            }

            if (result == "111")
            {
                PopupMsg("Shipment created successfully.");
                ddlProductCode.SelectedValue = "";
                ddlProductSupplimentProductSupplimentIDList.SelectedValue = "";
                txtRemarks.Text = "";
                txtWeek.Text = "";
                txtYear.Text = "";
            }
            else if (result == "0")
            {
                PopupMsg("Webservice Error");
            }
            else
            {
                PopupMsg(wsError(result));
            }
        }

        private string wsError( string errcode)
        {
            string res = "";

            if(errcode=="100")
                res ="Invalid password";
            else if(errcode=="101")
                res ="Invalid warehouse";
             else if(errcode=="102")
                res ="Invalid UserID ";
             else if(errcode=="103")
                res ="Invalid ShipType";
             else if(errcode=="104")
                res ="Invalid ProdCode";
             else if(errcode=="105")
                res ="Not Enough stock";
             else if(errcode=="110")
                res ="Webservice Error";
             else if(errcode=="111")
                res ="Successful";

            return res;
        }
}
}
