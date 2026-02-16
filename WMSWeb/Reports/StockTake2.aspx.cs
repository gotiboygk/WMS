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
using System.Collections.Generic;
using Excel;
using Microsoft.Web.Services3.Security.Tokens;

public partial class Reports_StockTake2 : AdminBasePage
{
    private QNWebService.QNWebService QNIvan = new QNWebService.QNWebService();

    protected void Page_Load(object sender, EventArgs e)
    {
        btnUpload.OnClientClick = "disableButtonOnClick(this);";
        base.Page_Load(sender, e);

        if (!Page.IsPostBack)
        {
            rdoFileUpload.Checked = true;

            var item = WMSQNDBServiceProxy.wsGetStockAdjBatchNo(Globals.LoggedinUserID().Value, CurrentWarehouseID);
            if (item != null)
            {
                ddlStockTakeBatch.DataSource = item;
                ddlStockTakeBatch.DataTextField = "DataText";
                ddlStockTakeBatch.DataValueField = "DataValue";
                ddlStockTakeBatch.DataBind();
            }
        }
    }

    protected void dgStockInfo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        // Check if row is data row, not header, footer etc.
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataTable dt = new DataTable();
            dt = (DataTable)Session["StockTakeList"];
            int diff = Convert.ToInt32(e.Row.Cells[8].Text);

            // Add () to the result if it is negative
            if (diff < 0)
            {
                string negdiff = (diff * (-1)).ToString();
                e.Row.Cells[8].Text = "(" + negdiff + ")";
            }
            else
            {
                e.Row.Cells[8].Text = diff.ToString();
            }

            // Bind LocationID if have LocationID input
            if (dt.Columns.Contains("LocationID"))
            {
                Label lbl = (Label)e.Row.FindControl("lblLocationId");
                lbl.Text = DataBinder.Eval(e.Row.DataItem, "LocationID").ToString();
            }

        }
    }

    protected void dgStockInfo_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    protected void dgStockInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        dgStockInfo.PageIndex = e.NewPageIndex;
        var tmp_list = Session["StockTakeList"];
        dgStockInfo.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["StockAdjustmentSize"].ToString());
        dgStockInfo.DataSource = tmp_list;
        dgStockInfo.DataBind();

        InitCheckBox();
    }

    // Read excel file to DataTable
    private DataTable ReadExcel()
    {
        ExcelDataReader excelReader = new ExcelDataReader(FUUploadExcel.FileContent, true);
        FUUploadExcel.FileContent.Close();
        DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
        DataTable dt = excelReader.WorkbookData.Tables[0];

        return dt;
    }

    /// <summary>
    /// Bind data to GridView
    /// </summary>
    /// <param name="dsStockIn"></param>
    /// <param name="dsPhyStock"></param>
    /// <returns></returns>
    private string DataBind(DataSet dsStockIn, DataSet dsPhyStock)
    {
        string ResultMsg = "";

        try
        {
            // Join physical stock data and DB stock data
            DataSet ResultDS = new DataSet();
            DataTable PhysicalStock = dsPhyStock.Tables["PhysicalStock"];
            DataTable StockIn = dsStockIn.Tables["StockTable"];
            DataTable StockAdj = new DataTable();

            if (Session["WithLocationId"].ToString() == "0")    // No LocationID input
            {
                var query = from phystock in PhysicalStock.AsEnumerable()
                            join stockin in StockIn.AsEnumerable()
                            on phystock.Field<string>("ProdCode") equals stockin.Field<string>("ProdCode")
                            orderby phystock.Field<string>("ProdCode") ascending
                            select new
                            {
                                ProdCode = stockin.Field<string>("ProdCode"),
                                StockIn = stockin.Field<int>("StockInQty"),
                                OtherStockInQty = stockin.Field<int>("OtherStockInQty"),
                                Other = stockin.Field<int>("OtherQty"),
                                Total = stockin.Field<int>("Total"),
                                PhysicalIn = phystock.Field<string>("PhysicalStockIn"),

                            };

                // Convert the result to DataTable
                StockAdj.Columns.Add("ProdCode", typeof(string));
                StockAdj.Columns.Add("StockIn", typeof(int));
                StockAdj.Columns.Add("OtherStockInQty", typeof(int));
                StockAdj.Columns.Add("Other", typeof(int));
                StockAdj.Columns.Add("Total", typeof(int));
                StockAdj.Columns.Add("PhysicalIn", typeof(string));
                StockAdj.Columns.Add("Difference", typeof(int));
                int phyin = 0;
                int diff = 0;

                foreach (var row in query)
                {
                    phyin = Convert.ToInt32(row.PhysicalIn);
                    diff = phyin - Convert.ToInt32(row.StockIn);  // Calculate the difference
                    StockAdj.Rows.Add(row.ProdCode, row.StockIn, row.OtherStockInQty, row.Other, row.Total, row.PhysicalIn, diff);
                }
                StockAdj.AcceptChanges();

                dgStockInfo.Columns[2].Visible = false; // Hide Location ID column
            }
            else if (Session["WithLocationId"].ToString() == "1")    // Have LocationID Input
            {
                var query = from phystock in PhysicalStock.AsEnumerable()
                            join stockin in StockIn.AsEnumerable()
                            on new { prodcode = phystock.Field<string>("ProdCode"), locationid = phystock.Field<string>("LocationID") }
                            equals new { prodcode = stockin.Field<string>("ProdCode"), locationid = stockin.Field<string>("LID") }
                            orderby phystock.Field<string>("ProdCode") ascending
                            select new
                            {
                                ProdCode = stockin.Field<string>("ProdCode"),
                                LocationID = stockin.Field<long>("LocationID"),
                                LID = stockin.Field<string>("LID"),
                                StockIn = stockin.Field<int>("StockInQty"),
                                OtherStockInQty = stockin.Field<int>("OtherStockInQty"),
                                Other = stockin.Field<int>("OtherQty"),
                                Total = stockin.Field<int>("Total"),
                                PhysicalIn = phystock.Field<string>("PhysicalStockIn"),

                            };

                // Convert the result to DataTable
                StockAdj.Columns.Add("ProdCode", typeof(string));
                StockAdj.Columns.Add("LocationID", typeof(long));
                StockAdj.Columns.Add("LID", typeof(string));
                StockAdj.Columns.Add("StockIn", typeof(int));
                StockAdj.Columns.Add("OtherStockInQty", typeof(int));
                StockAdj.Columns.Add("Other", typeof(int));
                StockAdj.Columns.Add("Total", typeof(int));
                StockAdj.Columns.Add("PhysicalIn", typeof(string));
                StockAdj.Columns.Add("Difference", typeof(int));
                int phyin = 0;
                int diff = 0;

                foreach (var row in query)
                {
                    phyin = Convert.ToInt32(row.PhysicalIn);
                    diff = phyin - Convert.ToInt32(row.StockIn);  // Calculate the difference
                    StockAdj.Rows.Add(row.ProdCode, row.LocationID, row.LID, row.StockIn, row.OtherStockInQty, row.Other, row.Total, row.PhysicalIn, diff);
                }
                StockAdj.AcceptChanges();

                dgStockInfo.Columns[2].Visible = true; // Show Location ID column
            }

            ResultDS.Tables.Add(StockAdj);
            Session["ResultDS"] = ResultDS;
            Session["StockTakeList"] = StockAdj;

            // Show No. of records
            lblTotalRecordVal.Text = StockAdj.Rows.Count.ToString();
            plTotalRecord.Visible = true;

            // Add Stock Adjustment Records
            if (Session["IsUpdated"].ToString() == "0")
            {
                if (rdoFileUpload.Checked)
                    AddStockAdjRecord(StockAdj);
            }

            dgStockInfo.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["StockAdjustmentSize"].ToString());
            dgStockInfo.DataSource = StockAdj;
            dgStockInfo.DataBind();

            ResultMsg = "";

            if (dgStockInfo.Rows.Count > 0)
            {
                InitCheckBox();
            }

            return ResultMsg;
        }
        catch (Exception ex)
        {
            string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
            QNIvan.AddErrorLog("", "", "StockTake::DataBind", ErrorDesc);
            Response.Redirect("~/Error.aspx");
            return null;
        }
    }

    /// <summary>
    /// Bind data to GridView
    /// </summary>
    /// <param name="dsStockIn"></param>
    /// <param name="dsPhyStock"></param>
    /// <returns></returns>
    private string DataBind(DataSet dsStockIn, DataSet dsPhyStock, bool isReload)
    {
        string ResultMsg = "";

        try
        {
            // Join physical stock data and DB stock data
            DataSet ResultDS = new DataSet();
            DataTable PhysicalStock = dsPhyStock.Tables["PhysicalStock"];
            DataTable StockIn = dsStockIn.Tables["StockTable"];
            DataTable StockAdj = new DataTable();

            if (Session["WithLocationId"].ToString() == "0")    // No LocationID input
            {
                var query = from phystock in PhysicalStock.AsEnumerable()
                            join stockin in StockIn.AsEnumerable()
                            on phystock.Field<string>("ProdCode") equals stockin.Field<string>("ProdCode")
                            orderby phystock.Field<string>("ProdCode") ascending
                            select new
                            {
                                ProdCode = stockin.Field<string>("ProdCode"),
                                StockIn = stockin.Field<int>("StockInQty"),
                                OtherStockInQty = stockin.Field<int>("OtherStockInQty"),
                                Other = stockin.Field<int>("OtherQty"),
                                Total = stockin.Field<int>("Total"),
                                PhysicalIn = phystock.Field<string>("PhysicalStockIn"),

                            };

                // Convert the result to DataTable
                StockAdj.Columns.Add("ProdCode", typeof(string));
                StockAdj.Columns.Add("StockIn", typeof(int));
                StockAdj.Columns.Add("OtherStockInQty", typeof(int));
                StockAdj.Columns.Add("Other", typeof(int));
                StockAdj.Columns.Add("Total", typeof(int));
                StockAdj.Columns.Add("PhysicalIn", typeof(string));
                StockAdj.Columns.Add("Difference", typeof(int));
                int phyin = 0;
                int diff = 0;

                foreach (var row in query)
                {
                    phyin = Convert.ToInt32(row.PhysicalIn);
                    diff = phyin - Convert.ToInt32(row.StockIn);  // Calculate the difference
                    StockAdj.Rows.Add(row.ProdCode, row.StockIn, row.OtherStockInQty, row.Other, row.Total, row.PhysicalIn, diff);
                }
                StockAdj.AcceptChanges();

                dgStockInfo.Columns[2].Visible = false; // Hide Location ID column
            }
            else if (Session["WithLocationId"].ToString() == "1")    // Have LocationID Input
            {
                var query = from phystock in PhysicalStock.AsEnumerable()
                            join stockin in StockIn.AsEnumerable()
                            on new { prodcode = phystock.Field<string>("ProdCode"), locationid = phystock.Field<string>("LocationID") }
                            equals new { prodcode = stockin.Field<string>("ProdCode"), locationid = stockin.Field<string>("LID") }
                            orderby phystock.Field<string>("ProdCode") ascending
                            select new
                            {
                                ProdCode = stockin.Field<string>("ProdCode"),
                                LocationID = stockin.Field<long>("LocationID"),
                                LID = stockin.Field<string>("LID"),
                                StockIn = stockin.Field<int>("StockInQty"),
                                OtherStockInQty = stockin.Field<int>("OtherStockInQty"),
                                Other = stockin.Field<int>("OtherQty"),
                                Total = stockin.Field<int>("Total"),
                                PhysicalIn = phystock.Field<string>("PhysicalStockIn"),

                            };

                // Convert the result to DataTable
                StockAdj.Columns.Add("ProdCode", typeof(string));
                StockAdj.Columns.Add("LocationID", typeof(long));
                StockAdj.Columns.Add("LID", typeof(string));
                StockAdj.Columns.Add("StockIn", typeof(int));
                StockAdj.Columns.Add("OtherStockInQty", typeof(int));
                StockAdj.Columns.Add("Other", typeof(int));
                StockAdj.Columns.Add("Total", typeof(int));
                StockAdj.Columns.Add("PhysicalIn", typeof(string));
                StockAdj.Columns.Add("Difference", typeof(int));
                int phyin = 0;
                int diff = 0;

                foreach (var row in query)
                {
                    phyin = Convert.ToInt32(row.PhysicalIn);
                    diff = phyin - Convert.ToInt32(row.StockIn);  // Calculate the difference
                    StockAdj.Rows.Add(row.ProdCode, row.LocationID, row.LID, row.StockIn, row.OtherStockInQty, row.Other, row.Total, row.PhysicalIn, diff);
                }
                StockAdj.AcceptChanges();

                dgStockInfo.Columns[2].Visible = true; // Show Location ID column
            }

            ResultDS.Tables.Add(StockAdj);
            Session["ResultDS"] = ResultDS;
            Session["StockTakeList"] = StockAdj;

            // Show No. of records
            lblTotalRecordVal.Text = StockAdj.Rows.Count.ToString();
            plTotalRecord.Visible = true;

            // Add Stock Adjustment Records
            if (Session["IsUpdated"].ToString() == "0")
            {
                if (rdoFileUpload.Checked && isReload)
                    AddStockAdjRecord(StockAdj);
            }

            dgStockInfo.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["StockAdjustmentSize"].ToString());
            dgStockInfo.DataSource = StockAdj;            
            dgStockInfo.DataBind();

            ResultMsg = "";

            if (dgStockInfo.Rows.Count > 0)
            {
                InitCheckBox();
            }

            return ResultMsg;
        }
        catch (Exception ex)
        {
            string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
            QNIvan.AddErrorLog("", "", "StockTake::DataBind", ErrorDesc);
            Response.Redirect("~/Error.aspx");
            return null;
        }
    }

    #region Business Logic Handler

    /// <summary>
    /// Change stock records according to the difference
    /// this logic should be on webservice instead of webpage.
    /// </summary>
    /// <returns></returns>
    private string StockChange()
    {
        var isValid = true;
        var result = string.Empty;
        var stocktakeItems = new List<QI.BLL.Inventory.StockTakeItem>();

        foreach (GridViewRow row in dgStockInfo.Rows)
        {
            // reset row color
            row.ForeColor = System.Drawing.Color.Black;
            row.ToolTip = string.Empty;

            var cb = row.FindControl("cbStockAdjSelector") as CheckBox;
            if (cb == null || !cb.Checked)
                continue;

            var stocktakeItem = new QI.BLL.Inventory.StockTakeItem();
            stocktakeItem.WarehouseSupplimentID = CurrentWarehouseID;
            stocktakeItem.BatchNo = Convert.ToInt32(Session["StockTakeBatchNo"]);

            var prodcode = string.Empty;
            prodcode = row.Cells[1].Text;

            var txtRemark = row.FindControl("txtRemark") as TextBox;
            if (string.IsNullOrEmpty(txtRemark.Text.Trim()))
            {
                isValid = false;
                result = "Please enter remarks and try again";
                row.ForeColor = System.Drawing.Color.Red;
                row.ToolTip = string.Format("Please enter remarks for the product: {0}", prodcode);
                continue;
            }

            if (Session["WithLocationId"].ToString() == "0")
            {
                // Location ID is not provided
                // Product Code
                stocktakeItem.ProdCode = prodcode;
                // Total - cal. stockin stock only, no need to consider other
                stocktakeItem.Quantity = Convert.ToInt32(row.Cells[3].Text);
                // Physical Stock
                stocktakeItem.PhysicalIn = Convert.ToInt32(row.Cells[7].Text);
            }
            else if (Session["WithLocationId"].ToString() == "1")
            {
                // Location ID is provided
                Label lblLocationId = (Label)row.FindControl("lblLocationId");
                // Product Code
                stocktakeItem.ProdCode = prodcode;
                // Storage ID
                stocktakeItem.LocationID = Convert.ToInt64(lblLocationId.Text);
                // Total - cal. stockin stock only, no need to consider other
                stocktakeItem.Quantity = Convert.ToInt32(row.Cells[3].Text);
                // Physical Stock
                stocktakeItem.PhysicalIn = Convert.ToInt32(row.Cells[7].Text);
            }

            stocktakeItem.Remark = txtRemark.Text;
            stocktakeItems.Add(stocktakeItem);
        }

        if (stocktakeItems.Count == 0 && string.IsNullOrEmpty(result))
            return "No selected item(s) to update!";

        if (isValid)
            result = WMSQNDBServiceProxy.wsProcessStockTake(Globals.LoggedinUserID().Value, stocktakeItems.ToArray());

        return result;
    }

    // Check All function of CheckBox at table header
    private void InitCheckBox()
    {
        //Add the CheckBox's ID to the client-side CheckBoxIDs array
        List<string> ArrayValue = new List<string>();
        CheckBox cbHeader = (CheckBox)dgStockInfo.HeaderRow.FindControl("cbCheckAll");
        //Add the CheckBox's ID to the client-side CheckBoxIDs array
        cbHeader.Attributes.Add("onclick", "ChangeAllCheckBoxStates(this.checked);");
        ArrayValue.Add(String.Concat("'", cbHeader.ClientID, "'"));

        // Get a array collection for the CheckBoxes in GridView
        foreach (GridViewRow row in dgStockInfo.Rows)
        {
            CheckBox cb = (CheckBox)row.FindControl("cbStockAdjSelector");
            //If the checkbox is unchecked, ensure that the Header CheckBox is unchecked
            cb.Attributes.Add("onclick", "ChangeHeaderAsNeeded();");

            if (cb != null)
            {
                ArrayValue.Add(String.Concat("'", cb.ClientID, "'"));
            }
        }

        // Write the array as javascript
        litArrayCheckBoxIDs.Text = "<script type='text/javascript'>\r\n" +
                                   String.Concat("var CheckBoxIDs = new Array(", String.Join(",", ArrayValue.ToArray()), ");\r\n") +
                                   "</script>";
    }

    // Add stock adjustment record to DB
    private void AddStockAdjRecord(DataTable StockAdj)
    {
        try
        {
            if (StockAdj == null || StockAdj.Rows.Count == 0)
                return;

            string StorageID = "";
            string result = "";
            string ProdCode = "";
            int UserID = QI.BLL.WMS.User.GetUserByID(Globals.LoggedinUserID().Value).UserID; // Get User ID
            int StockQty, Qty, Diff, Phyin;

            //int StockAdjBatchNo = Int32.Parse(WMSQNDBServiceProxy.wsGetBatchNoStockAdj());  // Get New Batch No. for Stock Adjustment Records

            //check string.empty or 0
            var batchno = WMSQNDBServiceProxy.wsGetBatchNoStockAdj(Globals.LoggedinUserID().Value, CurrentWarehouseID);
            if (string.IsNullOrEmpty(batchno))
            {
                batchno = "1";
            }

            int StockAdjBatchNo = Int32.Parse(batchno);
            Session["StockAdjBatchNo"] = StockAdjBatchNo;

            // Add stock adjustment record to DB
            foreach (DataRow dr in StockAdj.Rows)
            {
                ProdCode = dr["ProdCode"].ToString();
                StockQty = Convert.ToInt32(dr["Total"]);
                Qty = Convert.ToInt32(dr["Total"]);
                Phyin = Convert.ToInt32(dr["PhysicalIn"]);
                Diff = Convert.ToInt32(dr["Difference"]);

                if (Session["WithLocationId"].ToString() == "0")   // No Location ID provided
                {
                    result = WMSQNDBServiceProxy.wsInsertStockAdj(ProdCode, "", StockQty, Phyin, Diff, StockAdjBatchNo, UserID, CurrentWarehouseID);
                }
                else if (Session["WithLocationId"].ToString() == "1")  // Have Location ID provided
                {
                    StorageID = dr["LID"].ToString();
                    result = WMSQNDBServiceProxy.wsInsertStockAdj(ProdCode, StorageID, StockQty, Phyin, Diff, StockAdjBatchNo, UserID, CurrentWarehouseID);
                }

                if (result.Length > 0)
                    return;
            }

            lblBatchNoVal.Text = WMSQNDBServiceProxy.wsGetBatchNoDisplayValueByBatchNo(Globals.LoggedinUserID().Value, CurrentWarehouseID, StockAdjBatchNo.ToString());
            Session["StockTakeBatchNo"] = StockAdjBatchNo;
        }
        catch (Exception ex)
        {
            string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
            QNIvan.AddErrorLog("", "", "StockTake::AddStockAdjRecord", ErrorDesc);
            Response.Redirect("~/Error.aspx");
        }
    }

    #endregion

    #region Button Events

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            if (rdoFileUpload.Checked)
            {
                #region Search by upload excel file
                if (Page.IsValid == true)
                {
                    if (!FUUploadExcel.HasFile)
                    {
                        lblError.Text = "You did not specify a file to upload. Please try again.";
                        lblError.Visible = true;
                        return;
                    }

                    // Upload Excel file
                    DataSet dsPhyStock = new DataSet();
                    DataSet dsStockIn = new DataSet();
                    // Get physical stock in data from excel file
                    DataTable dt = ReadExcel();

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        // Check column name of the excel file
                        if (dt.Columns.Count > 2)   // Have Location ID
                        {
                            if (!dt.Columns.Contains("ProdCode") && !dt.Columns.Contains("LocationID") && !dt.Columns.Contains("PhysicalStockIn"))
                            {
                                lblError.Text = "Invalid colunm names. Column names should be 1:ProdCode, 2:LocationID, 3:PhysicalStockIn";
                                lblError.Visible = true;
                                return;
                            }
                            dt.TableName = "PhysicalStock";
                            dsPhyStock.Tables.Add(dt.Copy());
                            Session["WithLocationId"] = 1;
                        }
                        else if (dt.Columns.Count <= 2) // Without Location ID
                        {
                            if (!dt.Columns.Contains("ProdCode") && !dt.Columns.Contains("PhysicalStockIn"))
                            {
                                lblError.Text = "Invalid colunm names. Column names should be 1:ProdCode, 2:PhysicalStockIn";
                                lblError.Visible = true;
                                return;
                            }
                            dt.TableName = "PhysicalStock";
                            dsPhyStock.Tables.Add(dt.Copy());
                            Session["WithLocationId"] = 0;
                        }

                        // Get stock data in DB
                        if (Session["WithLocationId"].ToString() == "1")
                        {
                            dsStockIn = WMSQNDBServiceProxy.wsGetStock(CurrentWarehouseID.ToString(), 1);
                        }
                        else
                        {
                            dsStockIn = WMSQNDBServiceProxy.wsGetStock(CurrentWarehouseID.ToString(), 0);
                        }
                    }

                    // Show data on GridView
                    if (dsPhyStock != null && dsStockIn != null)
                    {
                        if (dsPhyStock.Tables.Count > 0 && dsStockIn.Tables.Count > 0)
                        {
                            if (dsPhyStock.Tables[0].Rows.Count > 0 && dsPhyStock.Tables[0].Rows.Count > 0)
                            {
                                Session["IsUpdated"] = 0;
                                Session["dsPhyStock"] = dsPhyStock;

                                string BindResult = DataBind(dsStockIn, dsPhyStock);
                                if (BindResult.Length > 0)
                                {
                                    lblError.Text = BindResult;
                                    lblError.Visible = true;
                                    return;
                                }
                            }
                        }
                    }

                    if (dgStockInfo.Rows.Count > 0)
                    {
                        btnExportExcel.Visible = true;  // Show Export To Excel
                        plConfirmChange.Visible = true; // Show confirm panel
                        FUUploadExcel.Enabled = false;  // Disable upload controls
                        btnUpload.Enabled = false;
                        lblError.Visible = false;
                    }
                    else
                    {
                        lblError.Text = "No Records Found.";
                        lblError.Visible = true;
                    }
                }
                #endregion
            }
            else
            {
                #region Search by batch no

                Session["StockTakeBatchNo"] = ddlStockTakeBatch.SelectedValue;
                var dsStockAdj = WMSQNDBServiceProxy.wsGetStockAdjByBatchNo(Globals.LoggedinUserID().Value, CurrentWarehouseID, ddlStockTakeBatch.SelectedValue);
                lblBatchNoVal.Text = WMSQNDBServiceProxy.wsGetBatchNoDisplayValueByBatchNo(Globals.LoggedinUserID().Value, CurrentWarehouseID, ddlStockTakeBatch.SelectedValue);

                DataSet dsPhyStock = new DataSet();
                DataSet dsStockIn = new DataSet();
                DataTable dt = new DataTable();
                dt.Columns.Add("ProdCode");
                dt.Columns.Add("PhysicalStockIn");
                dt.TableName = "PhysicalStock";
                foreach (DataRow drw in dsStockAdj.Tables[0].Rows)
                {
                    var storageid = drw.Field<string>("StorageID");

                    if (string.IsNullOrEmpty(storageid))
                    {
                        Session["WithLocationId"] = "0";
                        dt.Rows.Add(new object[] { drw.Field<string>("ProdCode"), drw.Field<int>("Qty") });
                    }
                    else
                    {
                        Session["WithLocationId"] = "1";

                        if (!dt.Columns.Contains("LocationID"))
                            dt.Columns.Add("LocationID");

                        dt.Rows.Add(new object[] { drw.Field<string>("ProdCode"), drw.Field<int>("Qty"), storageid });
                    }
                }
                dsPhyStock.Tables.Add(dt);

                // Get stock data in DB
                if (Session["WithLocationId"] != null)
                {
                    if (Session["WithLocationId"].ToString() == "1")
                    {
                        dsStockIn = WMSQNDBServiceProxy.wsGetStock(CurrentWarehouseID.ToString(), 1);
                    }
                    else
                    {
                        dsStockIn = WMSQNDBServiceProxy.wsGetStock(CurrentWarehouseID.ToString(), 0);
                    }
                }

                // Show data on GridView
                if (dsPhyStock != null && dsStockIn != null)
                {
                    if (dsPhyStock.Tables.Count > 0 && dsStockIn.Tables.Count > 0)
                    {
                        if (dsPhyStock.Tables[0].Rows.Count > 0 && dsPhyStock.Tables[0].Rows.Count > 0)
                        {
                            Session["IsUpdated"] = 0;
                            Session["dsPhyStock"] = dsPhyStock;

                            string BindResult = DataBind(dsStockIn, dsPhyStock);
                            if (BindResult.Length > 0)
                            {
                                lblError.Text = BindResult;
                                lblError.Visible = true;
                                return;
                            }
                        }
                    }
                }

                if (dgStockInfo.Rows.Count > 0)
                {
                    btnExportExcel.Visible = true;  // Show Export To Excel
                    plConfirmChange.Visible = true; // Show confirm panel
                    FUUploadExcel.Enabled = false;  // Disable upload controls
                    btnUpload.Enabled = false;
                    lblError.Visible = false;
                }
                else
                {
                    lblError.Text = "No Records Found.";
                    lblError.Visible = true;
                }

                #endregion
            }
        }
        catch (Exception ex)
        {
            string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
            QNIvan.AddErrorLog("", "", "StockTake::btnUpload_Click", ErrorDesc);
            Response.Redirect("~/Error.aspx");
        }

    }

    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        //DataSet ds = new DataSet();
        //ds.Tables.Add(dt);

        if (dgStockInfo.Rows.Count > 0)
        {
            var dt = Session["ResultDS"] as DataSet;
            var ds = dt.Clone();

            if (ds.Tables.Count == 0)
                return;

            var rowIndex = 0;
            ds.Tables[0].Columns.Add("Remarks");
            foreach (DataRow dr in dt.Tables[0].Rows)
            {
                var remarks = string.Empty;
                var txtRemark = dgStockInfo.Rows[rowIndex].FindControl("txtRemark") as TextBox;
                if (txtRemark != null)
                    remarks = txtRemark.Text;

                var items = dr.ItemArray.ToList();
                items.Add(remarks);

                ds.Tables[0].Rows.Add(items.ToArray());
                rowIndex += 1;
            }

            GridViewExportUtil.Export("StockAdjust", ds);
        }
    }

    protected void btnDownloadTemp_Click(object sender, EventArgs e)
    {
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.ClearContent();
        Response.ContentType = "application/ms-excel";
        Response.AppendHeader("Content-Disposition", "attachment; filename=stocktake.xls");
        Response.TransmitFile(Server.MapPath("~/Includes/Resources/stocktake.xls"));
        Response.End();
    }

    protected void btnDownloadLocTemp_Click(object sender, EventArgs e)
    {
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.ClearContent();
        Response.ContentType = "application/ms-excel";
        Response.AppendHeader("Content-Disposition", "attachment; filename=stocktake_location.xls");
        Response.TransmitFile(Server.MapPath("~/Includes/Resources/stocktake_location.xls"));
        Response.End();
    }

    protected void btnConfirmChange_Click(object sender, EventArgs e)
    {
        string StockChangeResult = StockChange();
        if (StockChangeResult.Length > 0)
        {
            lblMsg.Text = StockChangeResult;
            lblMsg.ForeColor = System.Drawing.Color.FromName("Red");
            lblMsg.Visible = true;

            PopupMsg(StockChangeResult);
            return;
        }

        // Get Warehouse ID
        string WarehouseID = Session["WarehouseID"].ToString();
        DataSet dsStockIn = new DataSet();
        DataSet dsPhyStock = new DataSet();
        dsPhyStock = (DataSet)Session["dsPhyStock"];

        // Get stock data in DB
        if (Session["WithLocationId"].ToString() == "1")
        {
            dsStockIn = WMSQNDBServiceProxy.wsGetStock(WarehouseID, 1);
        }
        else
        {
            dsStockIn = WMSQNDBServiceProxy.wsGetStock(WarehouseID, 0);
        }

        // Rebind the GridView to show the updated data
        string DataBindResult = DataBind(dsStockIn, dsPhyStock, false);
        if (StockChangeResult.Length > 0)
        {
            lblMsg.Text = StockChangeResult;
            lblMsg.ForeColor = System.Drawing.Color.FromName("Red");
            lblMsg.Visible = true;
        }
        else if (DataBindResult.Length > 0)
        {
            lblMsg.Text = DataBindResult;
            lblMsg.ForeColor = System.Drawing.Color.FromName("Red");
            lblMsg.Visible = true;
        }
        else
        {
            Session["IsUpdated"] = 1;
            lblMsg.Visible = true;
            PopupMsg("Stock adjustment completed!");
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Session["StockTakeList"] = null;
        Session["WithLocationId"] = null;
        Session["StockAdjBatchNo"] = null;
        dgStockInfo.DataSource = null;
        dgStockInfo.DataBind();
        lblError.Visible = false;
        plConfirmChange.Visible = false;
        FUUploadExcel.Enabled = true;
        btnUpload.Enabled = true;
        btnExportExcel.Visible = false;
        plTotalRecord.Visible = false;
    }

    #endregion

    #region Utility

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

    #endregion
}
