using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using QI.WS;
using QI.BLL.WMS;
using QI;
using System.Data.OleDb;

namespace QI.UI.Admin
{
    public partial class BatchNoEnquiry : AdminBasePage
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

        protected void btnProduct_Click(object sender, EventArgs e)
        {
            if (this.ddlProductSupplimentProductSupplimentIDList.SelectedValue == "" ||
                this.ddlProductCode.SelectedValue == "" ||
                this.txtFromDate.Text == "" ||
                this.txtToDate.Text == "")
            {
                this.lblmsg.Text = "Product and Date cannot be empty!";
                EnableAfterFinish();
                return;
            }
            else
                this.lblmsg.Text = "";

            DateTime datefr = Convert.ToDateTime(this.txtFromDate.Text);
                //DateTime.ParseExact(this.txtFromDate.Text, "dd/MM/yyyy", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None);
            DateTime dateto = Convert.ToDateTime(this.txtToDate.Text);
                //DateTime.ParseExact(this.txtToDate.Text, "dd/MM/yyyy", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None);

            DataSet ds4SubContract=LMIDLink1.GetLMIDLink1ByProduct(Convert.ToInt64(this.ddlProductCode.SelectedValue), datefr, dateto);

            DataSet dsResult = converter(OrderLine.GetOrderLineBatchNoByProduct(Convert.ToInt32(this.ddlProductCode.SelectedValue), datefr, dateto), ds4SubContract);
            Session["BatchNoEnquiry_Export"] = dsResult;
            this.gvwOrderLine.DataSource = dsResult;
            this.gvwOrderLine.DataBind(); 
            
            if (dsResult.Tables[0].Rows.Count > 0)
            {
                this.lblmsg.Text = "";
            }
            else
                this.lblmsg.Text = "No Record Found!";
            EnableAfterFinish();
        }

        protected void btnShipNo_Click(object sender, EventArgs e)
        {
            if (this.txtShipNo.Text.Trim() == "")
            {
                this.lblmsg.Text = "Ship No cannot be empty!";
                EnableAfterFinish();
                return;
            }
            else
                this.lblmsg.Text = "";
            
            DataSet dsResult = converter(OrderLine.GetOrderLineBatchNoByShipNo(Convert.ToInt32(this.txtShipNo.Text)), null);
            Session["BatchNoEnquiry_Export"] = dsResult;
            this.gvwOrderLine.DataSource = dsResult;
            this.gvwOrderLine.DataBind();

            if (dsResult.Tables[0].Rows.Count > 0)
            {
                this.lblmsg.Text = "";
            }
            else
                this.lblmsg.Text = "No Record Found!";
            EnableAfterFinish();
        }

        protected void btnBatchNo_Click(object sender, EventArgs e)
        {
            if (this.txtBatchno.Text.Trim() == "")
            {
                this.lblmsg.Text = "Batch No. cannot be empty!";
                EnableAfterFinish();
                return;
            }
            else
                this.lblmsg.Text = "";
            DataSet ds4SubContract = LMIDLink1.GetLMIDLink1ByBatchNo(this.txtBatchno.Text.Trim());

            DataSet dsResult = converter(OrderLine.GetOrderLineBatchNoByBatchNo(this.txtBatchno.Text.Trim()), ds4SubContract);
            Session["BatchNoEnquiry_Export"] = dsResult;
            this.gvwOrderLine.DataSource = dsResult;
            this.gvwOrderLine.DataBind();

            if (dsResult.Tables[0].Rows.Count > 0)
            {
                this.lblmsg.Text = "";
            }
            else
                this.lblmsg.Text = "No Record Found!";
            EnableAfterFinish();
        }

        private DataSet converter(OrderLine.ListOrderLine orderlist, DataSet ds4SubContract)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("OrderType", typeof(string)));
            dt.Columns.Add(new DataColumn("IssueDate", typeof(string)));
            dt.Columns.Add(new DataColumn("ShipNo/PONo", typeof(string)));
            dt.Columns.Add(new DataColumn("Product", typeof(string)));
            dt.Columns.Add(new DataColumn("IssueQty", typeof(string)));
            dt.Columns.Add(new DataColumn("BatchNo", typeof(string)));

            foreach (OrderLine temp in orderlist)
            {
                DataRow dr = dt.NewRow();
                string strOrderType = "";
                string strShipPONo = "";
                OrderHeader ordhdr=OrderHeader.GetOrderHeaderByID(Convert.ToInt64(temp.OrderHeaderID.ToString()));
                if (ordhdr.SubOrderType == 2)
                {
                    strOrderType = OrderType.SO.ToString();
                    strShipPONo = temp.ShipNo.ToString();
                }
                else if (ordhdr.SubOrderType == 7)
                {
                    strOrderType = OrderType.RepOfficeOutgoing.ToString();
                    strShipPONo = temp.ShipNo.ToString();
                }
                else if (ordhdr.SubOrderType == 8)
                {
                    strOrderType = OrderType.Stockiest.ToString();
                    strShipPONo = temp.ShipNo.ToString();
                }
                else if (ordhdr.SubOrderType == 14)
                {
                    strOrderType = "SO Transfer Out";
                    strShipPONo=temp.ShipNo.ToString();
                }
                else if (ordhdr.SubOrderType == 18)
                {
                    strOrderType = "Return PO";
                    strShipPONo = temp.PONo.ToString();
                }

                if (ordhdr.OrderTypeID == 3)
                {
                    strOrderType = "Kitted Issue";
                    strShipPONo = "";
                }
                else if (ordhdr.OrderTypeID == 4)
                {
                    strOrderType = "UnKitted Issue";
                    strShipPONo = "";
                }

                dr["OrderType"] = strOrderType;

                dr["IssueDate"] = string.Format("{0:yyyy-MM-dd}", temp.UpdatedDate);
                dr["ShipNo/PONo"] = strShipPONo; 
                ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.SubProductSupplimentID.ToString()));
                string ProductDesc = prod.DefaultLookUpText.ToString() + "(" + prod.ProductID.ToString() +")";
                dr["Product"] = ProductDesc;
                dr["IssueQty"] = temp.SubQuantity.ToString();
                string BatchNo="";
                if (!String.IsNullOrEmpty(temp.Description))
                {
                    string[] LMID_Qty = temp.Description.Split(new char[] { '$' });
                    if (LMID_Qty.Length > 0)
                    {
                        foreach (string lmid_qty in LMID_Qty)
                        {
                            string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                            if (LMID_AND_Qty.Length == 2)
                            {
                                Inventory inventory = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                                if (inventory != null)
                                {
                                    BatchNo = BatchNo + inventory.BatchNo.ToString() + "#" + LMID_AND_Qty.GetValue(1).ToString() + "; ";
                                }
                            }
                        }
                    }
                }
                                                   
                dr["BatchNo"] = BatchNo;
                dt.Rows.Add(dr);
            }

            if (ds4SubContract != null && ds4SubContract.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds4SubContract.Tables[0].Rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["OrderType"] = "SubContract PO";
                    dr["IssueDate"] = ds4SubContract.Tables[0].Rows[i]["IssueDate"].ToString();
                    dr["ShipNo/PONo"] = ds4SubContract.Tables[0].Rows[i]["PONo"].ToString();
                    dr["Product"] = ds4SubContract.Tables[0].Rows[i]["Product"].ToString();
                    dr["IssueQty"] = ds4SubContract.Tables[0].Rows[i]["IssueQty"].ToString();
                    dr["BatchNo"] = ds4SubContract.Tables[0].Rows[i]["BatchNo"].ToString();
                    dt.Rows.Add(dr);
                }
            }

            DataSet ds = new DataSet();
            ds.Tables.Add(dt);
            return ds;

        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Charset = "";
            string tmptitle;

            tmptitle = "BatchNoEnquiry.xls";

            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=" + tmptitle + " ");

            this.EnableViewState = false;
            System.IO.StringWriter sWriter = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataSet myExcel = (DataSet)Session["BatchNoEnquiry_Export"];

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = myExcel;
            dgGrid.DataBind();
            dgGrid.RenderControl(htWriter);


            Response.Write(sWriter.ToString());
            Response.End();
        }

        protected void EnableAfterFinish()
        {
            this.Progressdiv.Disabled = false;
            this.btnProduct.Enabled = true;
            this.btnProduct.Text = "Search";
            this.btnShipNo.Enabled = true;
            this.btnShipNo.Text = "Search";
            this.btnBatchNo.Enabled = true;
            this.btnBatchNo.Text = "Search";
        }
    }

}