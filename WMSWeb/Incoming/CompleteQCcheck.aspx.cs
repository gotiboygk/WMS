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
    public partial class Admin_Incoming_Complete_QC : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                gvwOrderLine.DataBind();
                btnCompleteQC.Visible = gvwOrderLine.Rows.Count > 0;               
            }
            base.Page_Load(sender, e);
        }

        protected void gvwOrderLine_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderLine_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void btnComplete_Click(object sender, EventArgs e)
        {
            bool isValid = false;
            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                    {
                        OrderLine.UpdateOrderLine(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value), ((TextBox)gvrow.FindControl("txtLineInfo")).Text, OrderlineStatus.QCCompleted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                        if (!isValid)
                            isValid = true;
                    }
                }
            }

            if (isValid)
            {
                gvwOrderLine.DataBind();
                btnCompleteQC.Visible = gvwOrderLine.Rows.Count > 0;                
            }
            else
            {
                this.PopupMsg("Please select the Items to complete The Quality Check.");
            }
        }
    }
}