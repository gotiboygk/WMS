//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday October 13, 2009  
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
using QI;
using QI.BLL.WMS;

namespace QI.UI.Admin
{

    public partial class OrderProcessing_Default : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void gvwChangeLog_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwChangeLog_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwChangeLog_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtPONo.Text != "")
            {
                gvwChangeLog.DataSource = ChangeLog.GetChangeLogs("OrderProcessing", 0, Convert.ToInt32(txtPONo.Text));
                gvwChangeLog.DataBind();
            }
            else
            {
                gvwChangeLog.DataSource = ChangeLog.GetChangeLogs("OrderProcessing", 0, 0);
                gvwChangeLog.DataBind();
            }
        }
    }
}
