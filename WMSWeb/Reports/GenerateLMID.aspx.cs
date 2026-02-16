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
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Reports_GenerateLMID : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            int total = Convert.ToInt32(this.TxtNo.Text.ToString().Trim());
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("sLMID", typeof(string));
            for (int i = 0; i < total; i++)
            {
                DataRow dr = dt.NewRow();
                dr["sLMID"] = Globals.GetUniqueKey();
                dt.Rows.Add(dr);
            }
            if (dt.Rows.Count > 0)
            {
                ds.Tables.Add(dt);
                this.gvwLMID.DataSource = ds;
                this.gvwLMID.DataBind();
            }

        }
    }
}
