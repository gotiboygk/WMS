//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday October 10, 2009  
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
using QI.BLL.Inventory;
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Excel;
using System.Net.Mail;
using Excel;
using System.Threading;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_UnpackShipment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {          
            if (!Page.IsPostBack)
            {
                StockLevel.ListStockLevel stockAlert = StockLevel.GetStockLevelByWarehouse(this.CurrentWarehouseID);
                if (stockAlert.Count > 0)
                {
                    rptStockLevel.DataSource = stockAlert;
                    rptStockLevel.DataBind();                   
                }
                else
                {
                    rptStockLevel.DataBind();
                }

                if (Session["user"] != null)
                {
                    QI.BLL.WMS.User user = (QI.BLL.WMS.User)Session["user"];
                    if (user != null)
                    {
                        ltlReqName.Text = user.FullName;
                    }
                }

                //WarehouseSuppliment ware = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                //if (ware != null)
                //{
                //    ltlWarename.Text = ware.WarehouseName;
                //    ltlAddress.Text = ware.Address;

                //    if (ware.ValidWareHouseByWarehouseID != null)
                //    {
                //        if (!String.IsNullOrEmpty(ware.ValidWareHouseByWarehouseID.CountryId))
                //        {
                //            QI.BLL.Inventory.ValidCountry country = QI.BLL.Inventory.ValidCountry.GetValidCountryByID(ware.ValidWareHouseByWarehouseID.CountryId);
                //            if (country != null)
                //                ltlCountry.Text = country.CountryName;
                //        }

                //    }
                //}

               
            
            }
            base.Page_Load(sender, e);
        }
        protected void btnSendReq_Click(object sender, EventArgs e)
        {
            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            int k=0;
            foreach(RepeaterItem rpt in rptStockLevel.Items)
            {
                if (((HiddenField)rpt.FindControl("hdnProduct")).Value != "" && ((TextBox)rpt.FindControl("txtComboQty")).Text != "" && ((CheckBox)rpt.FindControl("chkCheck")).Checked)
                {
                    k+=1;
                    orderlines.Add(new OrderLine(0, 0, null, Convert.ToInt64(((HiddenField)rpt.FindControl("hdnProduct")).Value), null, Convert.ToInt32(((TextBox)rpt.FindControl("txtComboQty")).Text), k, null, null, null, OrderlineStatus.Pending.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, null, null, null, null, null, null, null,null));
                    ((TextBox)rpt.FindControl("txtComboQty")).Text = "";
                    ((CheckBox)rpt.FindControl("chkCheck")).Checked = false;
                }
            }

            if (orderlines.Count > 0)
            {
                Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(QI.TransactionNos.Relenishment));
                OrderHeader order = new OrderHeader(0, seq.SqnceNo.Value.ToString(), seq.SqnceNo.Value.ToString(), Globals.GetDate(), null, Convert.ToInt32(OrderType.Replenishment), null, null, null, null, null, null, Convert.ToInt64(ddlWarehouses.SelectedValue), null, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), this.CurrentWarehouseID, null, null, null, Convert.ToInt32(SubOrderType.Replenishment), null, null,null,null);
                seq.SqnceNo = seq.SqnceNo.Value + 1;
                Sequenceno.UpdateSequenceno(seq);

                order.OrderLines = orderlines;

                OrderHeader.InsertOrderHeader(order);
                
                btnSendReq.Enabled = false;

                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(ddlWarehouses.SelectedValue));
                WarehouseSuppliment warehouse1 = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                if (warehouse != null)
                {
                   
                        try
                        {
                            string tomail = warehouse.Email, welcome = "Dear  Administrator (" + warehouse.DefaultLookUpText + "),";
                            if (warehouse.UserByPersonIncharge != null)
                            {
                                if (!String.IsNullOrEmpty(warehouse.UserByPersonIncharge.FullName))
                                    welcome = "Dear " + warehouse.UserByPersonIncharge.FullName + " (" + warehouse.DefaultLookUpText + "),";
                                if (!String.IsNullOrEmpty(warehouse.UserByPersonIncharge.Email))
                                    tomail = warehouse.UserByPersonIncharge.Email;
                                else
                                    tomail = warehouse.Email;
                            }

                            welcome = welcome + "<br><br>Replenishment Request : Replenishment have been received from " + warehouse1.WarehouseName + "  <br>Your immediate action is required. <div><br><br><br><br></div> <div>Regards,</div><br><div>QEX WMS Team.</div>";

                            // send the newsletters asynchronously
                            object[] parameters = new object[] { "Replenishment Request from  " + warehouse1.WarehouseName, welcome, ConfigurationManager.AppSettings["notifymail"], tomail };
                            ParameterizedThreadStart pts = new ParameterizedThreadStart(Globals.SendMail);
                            Thread thread = new Thread(pts);
                            thread.Name = DateTime.Now.Ticks.ToString() + "_" + User.Identity.Name;
                            thread.Priority = ThreadPriority.BelowNormal;
                            thread.Start(parameters);
                        }
                        catch
                        {
                        }
                    
                }

                PopupMsg("Replenishment has been sent successfully.");

            }
            else
            {
                if(rptStockLevel.Items.Count == 0)
                    PopupMsg("No Products reached buffer level, so you can not proceed.");
                else
                    PopupMsg("Please enter the details before you proceed.");
            }
        }
}
}