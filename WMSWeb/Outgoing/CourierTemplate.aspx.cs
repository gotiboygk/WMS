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
                #region Loading All Courier Templates : Uncomment to Load Details on page load

                /* OrderHeader.ListOrderHeader orders = OrderHeader.GetOrderHeadersByOrderlineStatus(OrderlineStatus.Packed.ToString(), this.CurrentWarehouseID, Convert.ToInt32(OrderType.SO));
                if (orders.Count > 0)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("CourierID");
                    dt.Columns.Add("CourierName");
                    dt.Columns.Add("ProdCode");
                    dt.Columns.Add("CountryCode");

                    foreach (OrderHeader order in orders)
                    {
                        if (((DataRow[])dt.Select("CourierID='" + order.CourierID + "'")).Length == 0)
                        {
                            DataRow dr = dt.NewRow();
                            dr[0] = order.CourierID;
                            dr[1] = order.CourierByCourierID.DefaultLookUpText;
                            dr[2] = "";
                            dr[3] = "";

                            dt.Rows.Add(dr);
                        }
                    }

                    gvwOrderHeader.DataSource = dt;
                    gvwOrderHeader.DataBind();
                }
                */

                #endregion
            }


            //var items = Session["ProductDataSet"] as List<ProductXML>;

            //if (items == null)
            //{
            //    //Server.MapPath("~/Attachments/" + oldfilename)                    
            //    using (var sr = new StreamReader(Server.MapPath(ConfigurationManager.AppSettings["XMLFolder"] + @"WMS_ProductSuppliments.xml")))
            //    {
            //        var deserializer = new XmlSerializer(typeof(List<ProductXML>));
            //        items = (List<ProductXML>)deserializer.Deserialize(sr);
            //    }
            //}

            //ddlProductCode.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode.DataBind();
            var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
            var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductDesc") select product;
            ddlProductCode.DataSource = products.AsDataView();
            ddlProductCode.DataBind();

            if (Request[ddlProductCode.UniqueID] != null)
                ddlProductCode.SelectedValue = Request[ddlProductCode.UniqueID];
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
                if (warehouse == null)
                    warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                GridView gvwTemplate = (GridView)e.Row.FindControl("gvwTemplate");
                try
                {
                    DataSet ds = WMSWebService.wsGetCourierTemplate(ConfigurationManager.AppSettings["ISMPass"].ToString(), DataBinder.Eval(e.Row.DataItem, "CourierID").ToString(), DataBinder.Eval(e.Row.DataItem, "ProdCode").ToString(), DataBinder.Eval(e.Row.DataItem, "CountryCode").ToString(), Convert.ToInt32(warehouse.WarehouseID));
                    //DataSet ds = ws.wsGetCourierTemplate(ConfigurationManager.AppSettings["ISMPass"].ToString(), DataBinder.Eval(e.Row.DataItem, "CourierID").ToString(), DataBinder.Eval(e.Row.DataItem, "ProdCode").ToString(), DataBinder.Eval(e.Row.DataItem, "CountryCode").ToString(), Convert.ToInt32(warehouse.WarehouseID));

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
                dr[2] = GetProductCodeSelectedValue();
                dr[3] = ddlCountry.SelectedValue;

                dt.Rows.Add(dr);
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
            OrderHeader.ListOrderHeader orders = OrderHeader.GetOrderHeadersByOrderlineStatus(OrderlineStatus.Packed.ToString(), this.CurrentWarehouseID, Convert.ToInt32(OrderType.SO));
            if (orders.Count > 0)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CourierID");
                dt.Columns.Add("CourierName");
                dt.Columns.Add("ProdCode");
                dt.Columns.Add("CountryCode");

                foreach (OrderHeader order in orders)
                {
                    if (((DataRow[])dt.Select("CourierID='" + order.CourierID + "'")).Length == 0)
                    {
                        DataRow dr = dt.NewRow();
                        if (!String.IsNullOrEmpty(order.CourierID))
                        {
                            dr[0] = order.CourierID;
                            BLL.Inventory.Courier courier = BLL.Inventory.Courier.GetCourierByID(order.CourierID);
                            if (courier != null)
                                dr[1] = courier.DefaultLookUpText;
                            else
                                dr[1] = "";
                        }
                        dr[2] = "";
                        dr[3] = "";
                        dt.Rows.Add(dr);
                    }
                }

                gvwOrderHeader.DataSource = dt;
                gvwOrderHeader.DataBind();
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

        protected string GetProductCodeSelectedValue()
        {
            if (Request[ddlProductCode.UniqueID] == null)
                throw new ArgumentNullException("ddlProductCode");


            return Request[ddlProductCode.UniqueID];
        }
    }
}