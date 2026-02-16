using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

public partial class UserControls_WeekCalendar : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!Page.IsPostBack)
            SetupWeekCalendar();
    }

    public void SetupWeekCalendar()
    {
        int week = GQCalendar.Week;
        int year = GQCalendar.Year;
        int i;

        this.WeekDDL.Items.Clear();
        this.YearDDL.Items.Clear();

        for(i = 1999;i<=year; i++)
        {
            this.YearDDL.Items.Add(i.ToString());
        }
        this.YearDDL.Items.Insert(0, "Choose a year");
        this.YearDDL.SelectedIndex = 0;

        for(i = 1 ;i<= 53;i++)
            this.WeekDDL.Items.Add(i.ToString());
        
        this.WeekDDL.Items.Add("99");
        this.WeekDDL.Items.Insert(0, "Choose a week");
        this.WeekDDL.SelectedIndex = 0;
    }

    public string Week(Boolean isStart)
    {
        if (this.WeekDDL.SelectedIndex > 0)
        { return this.WeekDDL.SelectedItem.Text; }
        else
        {
            if (isStart == true)
                return "1";
            else
                return "53";
        }

    }

    public string Week()
    {
        if (this.WeekDDL.SelectedIndex > 0)
            return this.WeekDDL.SelectedItem.Text;
        else
            return "%";

    }

    public string Year(Boolean isStart)
    {

        if (this.YearDDL.SelectedIndex > 0)
            return this.YearDDL.SelectedItem.Text;
        else
        {
            if (isStart == true)
                return "-10000";
            else
                return "10000";

        }
    }

    public string Year()
    {

        if (this.YearDDL.SelectedIndex > 0)
            return this.YearDDL.SelectedItem.Text;
        else
            return "%";

    }

    public string YearClientID()
    {

        return this.YearDDL.ClientID;
    }

    public string WeekClientID()
    {
        return this.WeekDDL.ClientID;
    }

    public Boolean Enable
    {
        get
        {
            return this.YearDDL.Enabled;
        }
        set
        {
            this.WeekDDL.Enabled = value;
            this.YearDDL.Enabled = value;
        }
    }
}
