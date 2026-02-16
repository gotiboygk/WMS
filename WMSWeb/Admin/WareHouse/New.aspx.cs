//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday December 23, 2008  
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
using QI;
using QI.BLL.Inventory;
using QI.BLL.WMS;

namespace QI.UI.Admin
{
    public partial class Admin_WareHouse_New : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void objWareHouse_Inserted(object sender, System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs e)
        {
            if (this.IsValid)
            {
                Response.Redirect("~/Admin/WareHouse/Default.aspx", true);
            }
        }
      
        protected void dtvWareHouse_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                Response.Redirect("~/Admin/WareHouse/Default.aspx", true);
            }
        }

        protected void dtvWareHouse_ItemInserting(object sender, DetailsViewInsertEventArgs e)
        {
            int warehouseID = Convert.ToInt32(e.Values["WareHouseID"]);

              QI.BLL.Inventory.ValidWareHouse warehouse = QI.BLL.Inventory.ValidWareHouse.GetValidWareHouseByID(warehouseID);

              if (warehouse != null)
              {
                  e.Cancel = true;
                  PopupMsg("WarehouseID is not available.");
              }             
        }
}
}