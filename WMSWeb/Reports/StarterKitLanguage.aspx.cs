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
    public partial class StarterKitLanguage : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            if (this.TextBox1.Text.Trim() == "")
            {
                this.lblErr_msg.Text = "IRID Cannot be Empty.";
                this.lblErr_msg.Visible = true;
                return;
            }
            System.Xml.XmlNode xmlNodeRoot;
            System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();
            DataSet SearchDetail = new DataSet();

            // Use Array method to get a set of input of TCO
            string TCO;
            int i;
            TCO = this.TextBox1.Text;
            string[] SerialArray = TCO.Split('\n');
            DataSet myDs = new DataSet();

            try
            {
                if (SerialArray[0].ToString().Trim() != "")
                {
                    XmlDoc.AppendChild(XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
                    xmlNodeRoot = XmlDoc.FirstChild;

                    for (i = 0; i <= SerialArray.GetUpperBound(0); i++)
                    {
                        System.Xml.XmlNode xmlNewNode;
                        xmlNewNode = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "TCO", "");
                        xmlNewNode.InnerText = SerialArray[i].ToString().Trim();
                        xmlNodeRoot.AppendChild(xmlNewNode);
                    }

                    //WMSWebService wmsweb = new WMSWebService();
                    myDs = WMSWebService.WS_StarterKitLang(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), XmlDoc);
                    //myDs = wmsweb.WS_StarterKitLang(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserID().ToString(), XmlDoc);
                    Session["StarterKitLanguage_Export"] = myDs;

                    // Show the datagrid in web page
                    if (myDs.Tables[0].Rows.Count > 0)
                    {
                        this.DataGrid1.DataSource = myDs;
                        Session["StarterKitLanguage_Export"] = myDs;
                        this.DataGrid1.DataBind();
                        this.DataGrid1.Visible = true;
                        this.btnExport.Visible = true;
                        this.lblErr_msg.Text = "";
                        this.lblErr_msg.Visible = false;
                    }
                    else
                    {
                        this.lblErr_msg.Text = "NO record found.";
                        this.lblErr_msg.Visible = true;
                        this.DataGrid1.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=StarterKitLang.xls");

            this.EnableViewState = false;
            System.IO.StringWriter sWriter = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataSet myExcel = (DataSet)Session["StarterKitLanguage_Export"];

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = myExcel;
            dgGrid.DataBind();
            dgGrid.RenderControl(htWriter);

            Response.Write(sWriter.ToString());
            Response.End();
        }
    }
}
