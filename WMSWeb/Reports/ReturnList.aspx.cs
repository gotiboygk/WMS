using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QI.BLL.WMS;
using QI;

public partial class Reports_ReturnList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Populate_Month();
        Populate_Year();

        this.lblmsg.Visible = false;
        this.lblheader.Visible = false;
        this.lbldate.Visible = false;
        this.btnExport.Visible = false;
    }
    protected void btnExport_Click(object sender, EventArgs e)
    {
        if (gvwReturnList.Rows.Count > 0)
        {
            GridViewExportUtil.Export("Return Shipment Summary", gvwReturnList);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string dtFrom, dtTo;
        dtFrom = Convert.ToDateTime(listmonfr.SelectedItem.Text + listdayfr.SelectedItem.Text + listyearfr.SelectedItem.Text).ToShortDateString();
        dtTo = Convert.ToDateTime(listmonto.SelectedItem.Text + listdayto.SelectedItem.Text + listyearto.SelectedItem.Text).ToShortDateString();
        gvwReturnList.DataSource = QI.BLL.Inventory.ReturnList.GetRptReturnList(listprodcode.SelectedItem.Text, dtFrom, dtTo, rdoselection.SelectedItem.Text, 0); ;
        gvwReturnList.DataBind();
    }

    public void Populate_Month()
    {
        string[] monthArray = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        ListItem[] liArray = new ListItem[12];
        for (int i = 1; i <= 12; i++)
        {
            string monthNum = i.ToString();
            if (i < 10)
                monthNum = '0' + i.ToString();

            ListItem li = new ListItem(monthArray[i - 1], monthNum);
            liArray[i - 1] = li;
            listmonfr.Items.Add(li);
            listmonto.Items.Add(li);
        }
    }

    public void Populate_Year()
    {

        for (int i = 1999; i < DateTime.Now.Year; i++)
        {
            listyearfr.Items.Add(i.ToString());
            listyearfr.SelectedItem.Text = i.ToString();
            listyearfr.SelectedItem.Value = i.ToString();

            listdayto.Items.Add(i.ToString());
            listdayto.SelectedItem.Text = i.ToString();
            listdayto.SelectedItem.Value = i.ToString();
        }
    }
}
