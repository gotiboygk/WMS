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
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;
using System.Collections.Generic;
namespace QI.UI.Admin
{

    public partial class OrderProcessing_AdvanceShipment : AdminBasePage
    {
        /// <summary>
        /// Page method for getting product list
        /// </summary>
        /// <param name="prefixText">User wording</param>
        /// <param name="count">Number of wording to fire the event</param>
        /// <returns>a result return by the webservice wsGetProdList</returns>
        [System.Web.Services.WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string[] wsGetProdList(string prefixText, int count)
        {
            var service = new QI.BLL.Inventory.WMSQNDBService();
            service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            service.SetPolicy("ClientPolicy");
            return service.wsGetProdList(prefixText, count);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                aceProduct.ServiceMethod = "wsGetProdList";
            }
            base.Page_Load(sender, e);
        }

        protected void btnShipment_Click(object sender, EventArgs e)
        {
            string result = "-1";
            string errMsg = string.Empty;

            #region Parameters
            Int64 currentWarehouseID=this.CurrentWarehouseID;
            string password=ConfigurationManager.AppSettings["ISMPass"].ToString();
            string userID=Globals.LoggedinUserName();
            string shipType=ddlShipmentType.SelectedValue;
            Int32 year=Convert.ToInt32(txtYear.Text.Trim());
            Int32 week=Convert.ToInt32(txtWeek.Text.Trim());
            string prodCode=GetProductCodeSelectedValue();
            Int32 qty=Convert.ToInt32(txtComboQty.Text.Trim());
            string remark=txtRemarks.Text;
            #endregion
            if (prodCode.Equals("Error"))
            {
                result = "104";
            }
            else
            {
                result = WMSService.OrderProcessingAdvanceShipment(currentWarehouseID, password, userID, shipType, year, week, prodCode, qty, remark, ref errMsg);
            }
            if (result.Equals("111"))
            {
                PopupMsg("Shipment created successfully.");
                txtProduct.Text = string.Empty;
                txtRemarks.Text = string.Empty;
                txtWeek.Text = string.Empty;
                txtYear.Text = string.Empty;
                txtComboQty.Text = "1";
            }
            else if (result.Equals("0"))
            {
                PopupMsg(errMsg);
            }
            else
            {
                PopupMsg(wsError(result));
            }
        }

        private string wsError( string errcode)
        {
            string res = string.Empty;

            if(errcode.Equals("100"))
                res ="Invalid password";
            else if(errcode.Equals("101"))
                res ="Invalid warehouse";
             else if(errcode.Equals("102"))
                res ="Invalid UserID ";
            else if (errcode.Equals("103"))
                res ="Invalid ShipType";
             else if(errcode.Equals("104"))
                res ="Invalid ProdCode";
             else if(errcode.Equals("105"))
                res ="Not Enough stock";
             else if(errcode.Equals("110"))
                res ="Webservice Error";
             else if(errcode.Equals("111"))
                res ="Successful";

            return res;
        }

        private string GetProductCodeSelectedValue()
        {
            string value = string.Empty;

            //if txtProduct.Text.length is larger than 10,excecute following code.
            if (txtProduct.Text.Trim().Length > 10)
            {
                //if value of the index 10 is Numeric,return "Error",else,return txtProduct.Text.Substring(0, 10)
                if (Globals.IsNumeric(txtProduct.Text.Trim().Substring(10, 1)))
                {
                    return "Error";
                }
                else
                {
                    value = txtProduct.Text.Trim().Substring(0, 10);
                }

                //if the input productcode is correct productcode,return the productcode,else,return "Error"
                if (!Product.IsProductCodeAvailable(value))
                {
                    return value;
                }
                else
                {
                    return "Error";
                }
            }

            //if txtProduct.Text.length is equal to 10,excecute following code.
            else if (txtProduct.Text.Trim().Length == 10)
            {
                //if the input productcode is correct productcode,return the productcode,else,return "Error"
                if (!Product.IsProductCodeAvailable(txtProduct.Text.Trim()))
                {
                    return txtProduct.Text.Trim();
                }
                else
                {
                    return "Error";
                }
            }

            //if txtProduct.Text.length is less than 10,return "Error";
            else
            {
                return "Error";
            }
        }
    }
}
