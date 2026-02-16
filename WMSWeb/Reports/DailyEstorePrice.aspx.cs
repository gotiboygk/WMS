using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.WMS;
using Excel;
using System.Data;
using System.Text;
using System.Configuration;
using System.Collections;
using QI.UI.Admin;
using QI;
using System.Data.OleDb;

public partial class Reports_DailyEstorePrice : AdminBasePage
{
    #region Private Member
    List<string> CheckShipNos { get; set; }

    List<string> ValidShipNos { get; set; }

    List<string> ValidShipNo2 { get; set; }

    decimal shipno { get; set; }

    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);

        CheckShipNos = new List<string>();
        ValidShipNos = new List<string>();
        //lblInvalidShipNo.Text = String.Empty;
        panelButton.Visible = gvwOrderHeader.Rows.Count != 0;
    }


    protected void btnUpload_Click(object sender, EventArgs e)
    {
        List<string> InvalidShipNos = new List<string>();
        var ExcelList = new ArrayList();

        try
        {
            if (!fuExcel.HasFile)
            {
                PopupMsg("Please select file to upload."); return;
            }

            ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
            fuExcel.FileContent.Close();
            DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
            DataTable dt = excelReader.WorkbookData.Tables[0];

            if (dt.Rows.Count > 0)
            {
                var arrayItem = new ArrayList();
                foreach (DataRow dr in dt.Rows)
                {
                    arrayItem = new ArrayList();
                    if (dr[0].ToString() != String.Empty)
                    {
                        arrayItem.Add(Convert.ToDecimal(dr[0].ToString()));
                        //arrayItem.Add(dr[0].ToString());
                        ExcelList.Add(arrayItem);
                    }
                    
                }
                GetShipment(ExcelList);
            }
        }

        catch (Exception ex)
        {
            string errorMessage = ex.Message;
            this.PopupMsg(errorMessage);
        }
        btnUpload.Enabled = true;
    }

    protected List<string> GetShipment(ArrayList list)
    {
        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;

        DataTable dts = new DataTable();
        DataSet dss = new DataSet();
        dts.Columns.Add("ShipNo");


        foreach (ArrayList item in list)
        {
            DataRow drs = dts.NewRow();
            //drs[0] = item[0].ToString();
            drs[0] = Convert.ToDecimal(item[0].ToString());

            dts.Rows.Add(drs);
        }

        if (dts.Rows.Count > 0)
            dss.Tables.Add(dts);

        //to convert the dataset to xml format
        System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
        System.Xml.XmlNode xmlNodeRoot = default(System.Xml.XmlNode);

        xmlDoc.AppendChild(xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
        xmlNodeRoot = xmlDoc.FirstChild;

        foreach (DataRow dr in dss.Tables[0].Rows)
        {
            var a = dr["ShipNo"];
            System.Xml.XmlNode xmlNewNode = default(System.Xml.XmlNode);
            xmlNewNode = xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");

            xmlNewNode.InnerText = dr["ShipNo"].ToString();
            xmlNodeRoot.AppendChild(xmlNewNode);
        }

        DataSet resultDS2 = somsService.GetBulkDailyShipmentEStorePrice(xmlDoc);
        gvwOrderHeader.DataSource = resultDS2;
        gvwOrderHeader.DataBind();
        int RowCount = resultDS2.Tables[0].Rows.Count;
        lblTotalShipments.Text = "Total shipment(s): " + Convert.ToString(RowCount);

        var ValidShipNo2 = new List<string>();
        for (int i = 0; i < resultDS2.Tables[0].Rows.Count; i++)
        {
            ValidShipNo2.Add(resultDS2.Tables[0].Rows[i].ItemArray[0].ToString().Trim());
        }

        return ValidShipNo2;
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.ClearContent();
        Response.ContentType = "application/ms-excel";
        Response.AppendHeader("Content-Disposition", "attachment; filename=ShipSearchTemplate.xls");
        Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipSearchTemplate.xls"));
        Response.End();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        int number2;
        if (txtShipNo.Text != "")
        {
            if (int.TryParse(txtShipNo.Text, out number2))
            {
                shipno = Convert.ToDecimal(txtShipNo.Text.Trim());
            }
            else
            {
                PopupMsg("Please enter a valid Integer Value."); return;
            }
        }
        GetDailyShipmentEStorePrice(shipno);
    }

    public string GetDailyShipmentEStorePrice(decimal shipNo)
    {
        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;
        DataSet resultDS = somsService.GetDailyShipmentEStorePrice(shipNo);

        gvwOrderHeader.DataSource = resultDS;
        gvwOrderHeader.DataBind();
        int RowCount = resultDS.Tables[0].Rows.Count;
        lblTotalShipments.Text = "Total shipment(s): " + Convert.ToString(RowCount);

        return "Success";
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

    protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
    
    protected void btnExport_Click(object sender, EventArgs e)
    {

        if (this.gvwOrderHeader.Rows.Count > 0)
        {
            GridViewExportUtil.Export("DailyEStorePrice", this.gvwOrderHeader);
        }
    }
}

