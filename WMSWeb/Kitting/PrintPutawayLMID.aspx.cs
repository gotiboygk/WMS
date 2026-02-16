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
using System.Collections.Generic;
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
    public partial class Admin_Kitting_putaway_Print_LMID : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                BindGrid();

                if(Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        PopupMsg("Kitting - putaway proccess completed successfully.");
                    }
                }
            }
            base.Page_Load(sender, e);
        }

        private void BindGrid()
        {
            if (Session["KittedList"] != null)
            {
                Inventory.ListInventory inventories = (Inventory.ListInventory)Session["KittedList"];

                Inventory.ListInventory invList = new Inventory.ListInventory();
                if (inventories.Count > 0)
                {
                    foreach (Inventory inventory in inventories)
                    {
                        Inventory temp = Inventory.GetInventoryByID(inventory.LMID);
                        if (temp != null)
                        {
                            temp.ReservedQuantity = inventory.ReservedQuantity;
                            temp.Quantity = inventory.Quantity;
                            invList.Add(temp);
                        }

                    }
                }
                gvwInventory.DataSource = invList;
                gvwInventory.DataBind();
             
            }
        }

}
}