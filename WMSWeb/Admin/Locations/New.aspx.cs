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
using System.Transactions;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Location_New : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void objLocation_Inserted(object sender, System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs e)
        {
            if (this.IsValid)
            {
                Response.Redirect("~/Admin/Locations/Default.aspx?flag=1", true);
            }
        }
      
        protected void dtvLocation_ItemCommand(object sender, DetailsViewCommandEventArgs e)
        {
            if (e.CommandName == "Cancel")
            {
                Response.Redirect("~/Admin/Locations/Default.aspx", true);
            }
        }

        protected void dtvLocation_ItemInserting(object sender, DetailsViewInsertEventArgs e)
        {
            string startpoint = Convert.ToInt16(e.Values["Aisle1"]).ToString("00") + Convert.ToInt16(e.Values["Bay1"]).ToString("00") + Convert.ToInt16(e.Values["Level1"]).ToString("00");
            string endpoint = Convert.ToInt16(e.Values["Aisle2"]).ToString("00") + Convert.ToInt16(e.Values["Bay2"]).ToString("00") + Convert.ToInt16(e.Values["Level2"]).ToString("00");

            int startloc, endloc;

            startloc = Convert.ToInt32(startpoint);
            endloc = Convert.ToInt32(endpoint);

            if (startloc > endloc)
            {
                e.Cancel = true;
                this.PopupMsg("Start Location should not be greater than End Location.");
            }
            else
            {
                if ((endloc - startloc) > 1000)
                {
                    e.Cancel = true;
                    this.PopupMsg("Sorry, you can not create more than 1000 locations at a time.");
                }
                else
                {

                    short Aisle, Bay, Level;

                    Aisle = Convert.ToInt16(e.Values["Aisle1"]);
                    Bay = Convert.ToInt16(e.Values["Bay1"]);
                    Level = Convert.ToInt16(e.Values["Level1"]);

                    int? Units = null;
                    if (e.Values["Units"] != null)
                        Units = Convert.ToInt32(e.Values["Units"]);

                    int? StorageTypeID = null;
                    if (e.Values["StorageTypeID"] != null)
                        StorageTypeID = Convert.ToInt32(e.Values["StorageTypeID"]);

                    bool isSuccess = false;
                    /////using (TransactionScope scope = new TransactionScope())
                    ///// {
                    try
                    {
                        TransManager.BeginTransaction();
                        while (startloc <= endloc)
                        {
                            if (Level == 100)
                            {
                                Bay = (short)(Bay + 1);
                                Level = 0;
                            }
                            if (Bay == 100)
                            {
                                Aisle = (short)(Aisle + 1);
                                Bay = 0;
                            }

                            Location.InsertLocation(Convert.ToInt64(e.Values["WarehouseID"]), e.Values["Zone"].ToString(), Aisle, Bay, Level, Convert.ToInt32(e.Values["Capacity"]),
                                Units, Convert.ToDecimal(e.Values["Height"]), Convert.ToDecimal(e.Values["Length"]), Convert.ToDecimal(e.Values["Width"]), Convert.ToDecimal(e.Values["LabelWidth"]),
                                Convert.ToDecimal(e.Values["LabelHeight"]), Convert.ToDecimal(e.Values["LabelLength"]), e.Values["BayType"].ToString(), Globals.GetUniqueKey(12), e.Values["Status"].ToString(),
                                 StorageTypeID, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            startloc = startloc + 1;
                            Level = (short)(Level + 1);
                        }
                        /////  scope.Complete();
                        isSuccess = true;
                        TransManager.CommitTransaction();
                    }
                    catch
                    {
                        TransManager.RoleBackTransaction();
                    }
                    /////}

                    if (isSuccess)
                    {
                        Response.Redirect("~/Admin/Locations/Default.aspx?flag=1", true);
                    }

                }
            }
        }
}
}