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
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Shipments_ExportFile : AdminBasePage
    {
        #region Utility

        private QI.BLL.SOMS.SOMSWebService _qServer;
        private QI.BLL.SOMS.SOMSWebService WSShipment
        {
            get
            {
                if (_qServer == null)
                {
                    _qServer = new QI.BLL.SOMS.SOMSWebService();
                    _qServer.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                    _qServer.SetPolicy("ClientPolicy");
                    _qServer.Timeout = 5 * 60 * 1000;
                }
                return _qServer;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                btnExport.Visible = false;
                Session["btnupdate"] = false;

                cboCourier.DataSource = WSShipment.GetCourier("0");
                cboCourier.DataTextField = "FullName";
                cboCourier.DataValueField = "ID";
                cboCourier.DataBind();



                cboCountry.DataSource = WSShipment.GetAllCountrys();
                cboCountry.DataTextField = "CountryName";
                cboCountry.DataValueField = "CountryCode";
                cboCountry.DataBind();
                cboCountry.Items.Insert(0, new ListItem("All", "%"));



                cboProduct.DataSource = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                cboProduct.DataTextField = "ProductName";
                cboProduct.DataValueField = "ProductID";
                cboProduct.DataBind();
                cboProduct.Items.Insert(0, new ListItem("All", "%"));


                Int32 i;
                for (i = 1999; i <= DateTime.Now.Year + 1; i++)
                    this.cboYr.Items.Add(i.ToString());

                this.cboYr.Items.Insert(0, new ListItem("Choose a Year", "%"));
                this.cboYr.SelectedIndex = 0;

                for (i = 1; i <= 53; i++)
                {
                    this.cboFrWk.Items.Add(i.ToString());
                    this.cboToWk.Items.Add(i.ToString());
                }
                this.cboFrWk.Items.Add("99");
                this.cboToWk.Items.Add("99");
                this.cboFrWk.Items.Insert(0, new ListItem("Choose a Week", "1"));
                this.cboFrWk.SelectedIndex = 0;
                this.cboToWk.Items.Insert(0, new ListItem("Choose a Week", "99"));
                this.cboToWk.SelectedIndex = 0;


                for (i = 1; i <= 31; i++)
                {
                    cboFrDay.Items.Add(i.ToString());
                    cboToDay.Items.Add(i.ToString());
                }
                for (i = 1999; i <= DateTime.Now.Year; i++)
                {
                    cboFrYr.Items.Add(i.ToString());
                    cboToYr.Items.Add(i.ToString());
                }


                cboFrMon.Items.Add("January");
                cboFrMon.Items.Add("February");
                cboFrMon.Items.Add("March");
                cboFrMon.Items.Add("April");
                cboFrMon.Items.Add("May");
                cboFrMon.Items.Add("June");
                cboFrMon.Items.Add("July");
                cboFrMon.Items.Add("August");
                cboFrMon.Items.Add("September");
                cboFrMon.Items.Add("October");
                cboFrMon.Items.Add("November");
                cboFrMon.Items.Add("December");

                cboToMon.Items.Add("January");
                cboToMon.Items.Add("February");
                cboToMon.Items.Add("March");
                cboToMon.Items.Add("April");
                cboToMon.Items.Add("May");
                cboToMon.Items.Add("June");
                cboToMon.Items.Add("July");
                cboToMon.Items.Add("August");
                cboToMon.Items.Add("September");
                cboToMon.Items.Add("October");
                cboToMon.Items.Add("November");
                cboToMon.Items.Add("December");

                Reset();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.cboCourier.SelectedIndex = 0;
            this.lblExType.Visible = true;
            this.cboExType.Visible = true;
            this.cboExType.SelectedIndex = 0;
            Reset();
        }

        private void Reset()
        {
            this.cboProduct.SelectedIndex = 0;
            this.cboCountry.SelectedIndex = 0;
            this.cboYr.SelectedIndex = 0;
            this.cboFrWk.SelectedIndex = 0;
            this.cboToWk.SelectedIndex = 0;
            this.dgExp.Visible = false;
            this.btnExport.Visible = false;
            this.lblErr_msg.Visible = false;
            this.lblTotal.Visible = false;
            this.lblErr_Wk.Visible = false;

            this.lblYear.Visible = true;
            this.cboYr.Visible = true;
            this.lblWeek.Visible = true;
            this.cboFrWk.Visible = true;
            this.cboToWk.Visible = true;
            this.lblWeekTo.Visible = true;

            this.lblDateFrom.Visible = false;
            this.cboFrDay.Visible = false;
            this.cboFrMon.Visible = false;
            this.cboFrYr.Visible = false;
            this.lblDateTo.Visible = false;
            this.cboToDay.Visible = false;
            this.cboToMon.Visible = false;
            this.cboToYr.Visible = false;

            this.cboFrDay.SelectedIndex = DateTime.Now.Day - 1;
            this.cboFrMon.SelectedIndex = DateTime.Now.Month - 1;
            this.cboFrYr.SelectedIndex = DateTime.Now.Year - 1999;
            this.cboToDay.SelectedIndex = DateTime.Now.Day - 1;
            this.cboToMon.SelectedIndex = DateTime.Now.Month - 1;
            this.cboToYr.SelectedIndex = DateTime.Now.Year - 1999;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DataTable MyDt;
            Int32 i;
            this.lblErr_msg.Visible = false;
            this.btnExport.Visible = false;
            this.lblTotal.Visible = false;
            this.lblErr_Wk.Visible = false;

            Session["Userwarehouseid"] = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(Session["WarehouseID"].ToString())).WarehouseID.ToString();


            if (Convert.ToInt32(cboFrWk.SelectedValue) > Convert.ToInt32(cboToWk.SelectedValue))
            {
                this.lblErr_Wk.Visible = true;
                return;
            }
            DateTime DateFrom, DateTo;
            if (!DateTime.TryParseExact(cboFrYr.SelectedItem.Text + "/" + (cboFrMon.SelectedIndex + 1).ToString() + "/" + cboFrDay.SelectedItem.Text, "yyyy/M/d", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out DateFrom))
            {
                this.lblErr_msg.Text = "Invalid Date From !";
                this.lblErr_msg.Visible = true;
                return;
            }

            if (!DateTime.TryParseExact(cboToYr.SelectedItem.Text + "/" + (cboToMon.SelectedIndex + 1).ToString() + "/" + cboToDay.SelectedItem.Text, "yyyy/M/d", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out DateTo))
            {
                this.lblErr_msg.Text = "Invalid Date To !";
                this.lblErr_msg.Visible = true;
                return;
            }

            if (DateFrom > DateTo)
            {
                this.lblErr_msg.Text = "Invalid Date Range !";
                this.lblErr_msg.Visible = true;
                return;
            }


            MyDt = WSShipment.ShipExport(cboProduct.SelectedValue,
                                            cboCountry.SelectedValue,
                                            cboCourier.SelectedValue,
                                            cboYr.SelectedValue,
                                            Convert.ToInt32(cboFrWk.SelectedValue),
                                            Convert.ToInt32(cboToWk.SelectedValue),
                                              DateFrom,
                                             DateTo,
                                               Convert.ToInt32(cboExType.SelectedValue),
                                               Session["Userwarehouseid"].ToString()).Tables[0];

            Session["tmp_courier"] = cboCourier.SelectedValue;
            if (MyDt.Rows.Count == 0)
            {
                this.lblErr_msg.Text = "No Record Found !";
                this.lblErr_msg.Visible = true;
                this.dgExp.Visible = false;
                this.btnExport.Visible = false;
                return;
            }

            this.dgExp.CurrentPageIndex = 0;
            this.dgExp.DataSource = MyDt;
            this.dgExp.DataBind();
            btnExport.Visible = true;

            this.dgExp.Visible = true;

            if (cboCourier.SelectedValue == "FED" && cboExType.SelectedValue == "4")
                this.btnExport.Visible = true;

            this.lblTotal.Text = "Total Records : " + MyDt.Rows.Count.ToString();
            this.lblTotal.Visible = true;

            Session["Export"] = MyDt;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Charset = "";
            string tmptitle, tmpstring;
            string tmpstring2 = "";
            Int32 i;
            tmpstring = string.Format("{0:MMddyyyy}", DateTime.Now);
            //for (i = 1 ;i< tmpstring.Length;i++)
            //{
            //    if Mid(tmpstring, i, 1) <> "/" Then
            //        tmpstring2 = tmpstring2 + Mid(tmpstring, i, 1)
            //    End If
            //}
            tmptitle = "shipexport" + Session["tmp_courier"] + tmpstring2 + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=" + tmptitle + " ");

            this.EnableViewState = false;
            System.IO.StringWriter sWriter = new System.IO.StringWriter();

            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataTable myExcel = (DataTable)Session["Export"];

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = myExcel;
            dgGrid.DataBind();
            dgGrid.RenderControl(htWriter);



            Response.Write(sWriter.ToString());
            Response.End();
        }

        protected void cboCourier_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reset();
            this.lblDateFrom.Visible = true;
            this.cboFrDay.Visible = true;
            this.cboFrMon.Visible = true;
            this.cboFrYr.Visible = true;
            this.lblDateTo.Visible = true;
            this.cboToDay.Visible = true;
            this.cboToMon.Visible = true;
            this.cboToYr.Visible = true;
            this.btnExport.Visible = false;
            this.lblTotal.Visible = false;

            if (cboCourier.SelectedValue == "PIC")
            {
                this.lblYear.Visible = false;
                this.cboYr.Visible = false;
                this.lblWeek.Visible = false;
                this.cboFrWk.Visible = false;
                this.cboToWk.Visible = false;
                this.lblWeekTo.Visible = false;
                this.lblErr_Wk.Visible = false;
                this.lblExType.Visible = false;
                this.cboExType.SelectedIndex = 0;
                this.cboExType.Visible = false;
            }
            else
            {
                this.lblExType.Visible = true;
                this.cboExType.Visible = true;
                if (cboExType.SelectedValue == "52")
                {
                    this.lblDateFrom.Visible = false;
                    this.cboFrDay.Visible = false;
                    this.cboFrMon.Visible = false;
                    this.cboFrYr.Visible = false;
                    this.lblDateTo.Visible = false;
                    this.cboToDay.Visible = false;
                    this.cboToMon.Visible = false;
                    this.cboToYr.Visible = false;
                }
                else if (cboExType.SelectedValue == "4")
                {
                    this.lblDateFrom.Visible = true;
                    this.cboFrDay.Visible = true;
                    this.cboFrMon.Visible = true;
                    this.cboFrYr.Visible = true;
                    this.lblDateTo.Visible = true;
                    this.cboToDay.Visible = true;
                    this.cboToMon.Visible = true;
                    this.cboToYr.Visible = true;
                }
            }
        }




        private string CreateMessageBox(string m)
        {
            string script;
            script = "<SCRIPT language='JavaScript'>";
            script += "<!--" + "\n";
            script += "alert('" + m + "');" + "\n";
            script += "//-->" + "\n";
            script += "</SCRIPT>" + "\n";

            return script;
        }




        protected void cboExType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboExType.SelectedValue == "52")
            {
                this.lblDateFrom.Visible = false;
                this.cboFrDay.Visible = false;
                this.cboFrMon.Visible = false;
                this.cboFrYr.Visible = false;
                this.lblDateTo.Visible = false;
                this.cboToDay.Visible = false;
                this.cboToMon.Visible = false;
                this.cboToYr.Visible = false;
            }
            else if (cboExType.SelectedValue == "4")
            {
                this.lblDateFrom.Visible = true;
                this.cboFrDay.Visible = true;
                this.cboFrMon.Visible = true;
                this.cboFrYr.Visible = true;
                this.lblDateTo.Visible = true;
                this.cboToDay.Visible = true;
                this.cboToMon.Visible = true;
                this.cboToYr.Visible = true;
            }
        }

        protected void dgExp_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
        {
            this.dgExp.CurrentPageIndex = e.NewPageIndex;

            this.dgExp.DataSource = Session["Export"];
            this.dgExp.DataBind();
            this.dgExp.Visible = true;
        }
    }
}
