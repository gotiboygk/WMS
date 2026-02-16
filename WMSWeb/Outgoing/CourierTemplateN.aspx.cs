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
using System.IO;
using System.Linq;
using System.Web;
using System.Data;
using System.Text;
using System.Net.Mail;
using System.Web.UI;
using System.Collections;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;

using QI.WS;
using QI.BLL.WMS;

using Excel;

namespace QI.UI.Admin
{
    public partial class OutGoing_CourierTemplate_packed : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnGetCourierTemplate.Visible = this.IsInRole(Modules.Courier_Template, AccessLevel.ReadAccess);
            btnAll.Visible = this.IsInRole(Modules.Courier_Template, AccessLevel.ReadAccess);

            if (!Page.IsPostBack)
            {
            }

            aceProduct.ServiceMethod = "wsGetProdList";
            base.Page_Load(sender, e);
        }

        #region Grid events

        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        #endregion

        //WMSWebService ws = new WMSWebService();
        WarehouseSuppliment warehouse = null;
        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label rowIndexLabel = (Label)e.Row.FindControl("RowIndex");
                rowIndexLabel.Text = (gvwOrderHeader.PageIndex * gvwOrderHeader.PageSize + e.Row.RowIndex + 1).ToString();
                if (warehouse == null)
                    warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                GridView gvwTemplate = (GridView)e.Row.FindControl("gvwTemplate");
                try
                {
                    DataSet ds = WMSWebService.wsGetCourierTemplate(ConfigurationManager.AppSettings["ISMPass"].ToString(), DataBinder.Eval(e.Row.DataItem, "CourierID").ToString(), DataBinder.Eval(e.Row.DataItem, "ProdCode").ToString(), DataBinder.Eval(e.Row.DataItem, "CountryCode").ToString(), Convert.ToInt32(warehouse.WarehouseID));

                    if (ds.Tables.Count > 0)
                    {
                        ///// ds.Tables[0].Columns.Add("ProductSupplement");
                        //ds.Tables[0].Columns.Add("ProductName");
                        ds.Tables[0].Columns.Add("TempShipNo");

                        Hashtable ht = new Hashtable();
                        string colname = "ShipNo";
                        if (ds.Tables[0].Columns.Contains("Shipno"))
                            colname = "Shipno";

                        ds.Tables[0].Columns.Add("IsDuplicateRow");

                        if (chkSplit.Checked)
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                row["IsDuplicateRow"] = false;
                                try
                                {
                                    row["TempShipNo"] = row[colname];
                                    string shiplist = OrderHeader.GetComboShipNoList(Convert.ToDecimal(row[colname]), this.CurrentWarehouseID);

                                    ////////OrderLine orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(row[colname]), null, ((int)OrderType.SO), null, this.CurrentWarehouseID);
                                    ////////if (orderline != null)
                                    ////////{
                                    ////////    row["ProductSupplement"] = orderline.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + orderline.ProductSupplimentBySubProductSupplimentID.ProductID + ")";
                                    ////////}

                                    if (!String.IsNullOrEmpty(shiplist))
                                    {
                                        if (ht.ContainsKey(shiplist))
                                        {
                                            row["IsDuplicateRow"] = true;
                                        }
                                        else
                                        {
                                            ht.Add(shiplist, "1");
                                            // row[colname] = shiplist;
                                            row["TempShipNo"] = shiplist;
                                            row["IsDuplicateRow"] = false;
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    string stsrsr = ex.Message;
                                }
                            }
                        }
                    }

                    gvwTemplate.DataSource = ds;
                    gvwTemplate.DataBind();

                }
                catch (Exception ex)
                {
                    ((Label)e.Row.FindControl("lblMsg")).Text = ex.Message;
                }
            }
        }

        protected void gvwTemplate_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                object obj = DataBinder.Eval(e.Row.DataItem, "IsDuplicateRow");
                if (obj != DBNull.Value)
                    e.Row.Visible = !Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsDuplicateRow"));
            }
        }


        protected void btnGetCourierTemplate_Click(object sender, EventArgs e)
        {
            if (ddlCourier.SelectedValue != "")
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CourierID");
                dt.Columns.Add("CourierName");
                dt.Columns.Add("ProdCode");
                dt.Columns.Add("CountryCode");

                DataRow dr = dt.NewRow();
                dr[0] = ddlCourier.SelectedValue;
                dr[1] = ddlCourier.SelectedItem.Text;
                if (txtProduct.Text != string.Empty)
                {
                    var productID = GetProductIDForNormal();
                    if (productID == string.Empty)
                    {
                        PopupMsg("Product input was not correct, please check it.");
                        return;
                    }
                    dr[2] = productID;
                }
                else
                {
                    dr[2] = string.Empty;
                }
                dr[3] = ddlCountry.SelectedValue;

                dt.Rows.Add(dr);
                gvwOrderHeader.DataSourceID = null;
                gvwOrderHeader.DataSource = dt;
                gvwOrderHeader.DataBind();
            }
            else
            {
                this.PopupMsg("Please select courier service provider.");
            }
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            try
            {
                ObjCourierOrder.SelectParameters.Clear();
                ObjCourierOrder.SelectParameters.Add("OrderLineStatus", OrderlineStatus.Packed.ToString());
                ObjCourierOrder.SelectParameters.Add("warehouseSupplimentID", DbType.Int64, this.CurrentWarehouseID.ToString());
                ObjCourierOrder.SelectParameters.Add("orderTypeID", DbType.Int32, Convert.ToInt32(OrderType.SO).ToString());

                this.gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["OutgoingCourierTemplateSize"]);
                gvwOrderHeader.DataSourceID = ObjCourierOrder.ID;
                gvwOrderHeader.DataBind();
            }
            catch (Exception ex)
            {
                PopupMsg(ex.Message);
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {

                GridViewExportUtil.Export("Courier Template", gvwOrderHeader);
            }
        }

        private string GetProductIDForNormal()
        {
            if (txtProduct.Text.Length >= 10)
            {
                return txtProduct.Text.Trim().Substring(0, 10);
            }
            return string.Empty;
        }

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
                    _qndbproxy.Timeout = 5 * 60 * 1000;
                }
                return _qndbproxy;
            }
        }
    }
}