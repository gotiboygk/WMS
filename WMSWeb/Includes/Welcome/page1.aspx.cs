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
using System.Net.Mail;
using System.IO;
using QI;
using QI.UI;
using QI.BLL.WMS;
using System.Threading;

public partial class Includes_Welcome_page1 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)    
    {
        if (!Page.IsPostBack)
        {
            Int64? warehouseID = null;
            WarehouseSuppliment warehouse = null;
            string warehousename="";
            
            if (Session["WarehouseID"] != null)
            {
                if (Convert.ToInt64(Session["WarehouseID"]) != -2 && Convert.ToInt64(Session["WarehouseID"]) != -1)
                {
                    warehouseID = Convert.ToInt64(Session["WarehouseID"].ToString());
                    warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID((Int64)warehouseID);
                    if (warehouse != null)
                    {
                        warehousename = warehouse.DefaultLookUpText;
                    }
                }

            }

            // 1. Shipment counts

            Shipment.ListShipment shipStats = Shipment.GetShipmentStats(Globals.GetDate(), warehousename);
            if (shipStats.Count == 4)
            {
                ltlQYesterDay.Text = shipStats[0].ContactNo;
                ltlQLastweek.Text = shipStats[1].ContactNo;
                ltlQLastMonth.Text = shipStats[2].ContactNo;
                ltlQLasteYear.Text = shipStats[3].ContactNo;
            }

            

            ltlWYesterday.Text = OrderHeader.GetWMSShipmentCount(Globals.GetDate().AddDays(-1).Date, Globals.GetDate().Date, warehouseID).ToString();
            ltlWLastweek.Text = OrderHeader.GetWMSShipmentCount(Globals.GetDate().AddDays(-7).Date, Globals.GetDate().Date, warehouseID).ToString();
            ltlWLastMonth.Text = OrderHeader.GetWMSShipmentCount(Globals.GetDate().AddDays(-30).Date, Globals.GetDate().Date, warehouseID).ToString();
            ltlWLastYear.Text = OrderHeader.GetWMSShipmentCount(Globals.GetDate().AddDays(-365).Date, Globals.GetDate().Date, warehouseID).ToString();

            // 2. Stock Alert

            if(warehouseID.HasValue)
            {
                OrderHeader.ListOrderHeader orders = OrderHeader.GetOrderHeaders(warehouseID.Value, Convert.ToByte(QI.OrderStatus.Pending), Convert.ToInt32(QI.OrderType.Replenishment), Convert.ToInt32(SubOrderType.Replenishment), null, null, null, null, null, null, null, null);
                if(orders.Count>0)
                     Session["ReplenishStockAlertRaise"] = "true";
                else
                    Session["ReplenishStockAlertRaise"] = null;

                OrderHeader.ListOrderHeader orders1 =OrderHeader.GetOrderHeaders(warehouseID.Value, Convert.ToByte(QI.OrderStatus.Pending), Convert.ToInt32(QI.OrderType.Replenishment), Convert.ToInt32(SubOrderType.DamageReplenishment), null, null, null, null, null, null, null, null);
                if(orders1.Count>0)
                    Session["DamageReplenishStockAlertRaise"] = "true";
                else
                    Session["DamageReplenishStockAlertRaise"] = null;

                StockLevel.ListStockLevel stockAlert = StockLevel.GetStockLevelByWarehouse((long)warehouseID);
                if (stockAlert.Count > 0)
                {
                    Session["StockAlertRaise"] = "true";
                    rptStockLevel.DataSource = stockAlert ;
                    rptStockLevel.DataBind();

                    #region send mail
                        
                    if (warehouse != null)
                    {
                       
                            try
                            {
                                
                                string   tomail = warehouse.Email, welcome = "Dear  Administrator (" + warehouse.DefaultLookUpText + "),";
                                if (warehouse.UserByPersonIncharge != null)
                                {
                                    if (!String.IsNullOrEmpty(warehouse.UserByPersonIncharge.FullName))
                                        welcome = "Dear " + warehouse.UserByPersonIncharge.FullName + " (" + warehouse.DefaultLookUpText + "),";
                                    if (!String.IsNullOrEmpty(warehouse.UserByPersonIncharge.Email))
                                    {
                                         tomail=warehouse.UserByPersonIncharge.Email;
                                        if (!String.IsNullOrEmpty(warehouse.Email))
                                            tomail=warehouse.Email;
                                    }
                                    else if (!String.IsNullOrEmpty(warehouse.Email))
                                        tomail =warehouse.Email;
                                }
                                if (!String.IsNullOrEmpty(tomail))
                                {                                   
                                    
                                    using (StringWriter sw = new StringWriter())
                                    {
                                        using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                                        {
                                            //  render the repeater into the htmlwriter
                                            rptStockLevel.RenderControl(htw);
                                            welcome = welcome + "<br><br>Stock alert: the following products have reached alert level.<br>Your immediate action is required. <br><br>" + sw.ToString() + "<br><br><br><br> <div>Regards,</div><div>QEX WMS Team.</div>";
                                        }

                                    }

                                    // send the newsletters asynchronously
                                    object[] parameters = new object[] { "WMS Stock Alert ", welcome, ConfigurationManager.AppSettings["notifymail"], tomail };
                                    ParameterizedThreadStart pts = new ParameterizedThreadStart(Globals.SendMail);
                                    Thread thread = new Thread(pts);
                                    thread.Name = DateTime.Now.Ticks.ToString() + "_" + User.Identity.Name;
                                    thread.Priority = ThreadPriority.BelowNormal;
                                    thread.Start(parameters);
                                }
                            }
                            catch
                            {
                            }
                        
                    }

                    #endregion
                }
                else
                {
                    rptStockLevel.DataBind();
                }
            }
            else
            {
               rptStockLevel.DataBind();
            }

            // 3. AWB above 24 Hrs

            if (warehouseID.HasValue)
            {
                panelAWB.Visible = true;
                rptShipments.DataSource = OrderHeader.GetOrderHeadersByWaitingTimeAbove24Hrs((long)warehouseID, (byte)QI.OrderStatus.Ready_to_ship, Globals.GetDate().Date);
                rptShipments.DataBind();
                ltlAWBHeader.Text = "AWBs Above 24 Hrs. # " + rptShipments.Items.Count.ToString();
            }
            else
                panelAWB.Visible = false;


            //4. Normal Outstanding 
            if (warehouseID.HasValue)
                panelNO.Visible = true;
            else
                panelNO.Visible = false;

            //5. Products to stock count 4 next 7 days 
            //
            if (warehouseID.HasValue)
            {
                rptStockCount.DataSource = ProductSuppliment.GetProductSuppliments("Next7DayReport", 0, Convert.ToInt32(warehouseID.Value));
                rptStockCount.DataBind();
            }

        }
    }

   

    public string getTime(DateTime dt)
    {
        TimeSpan ts = Globals.GetDate().Subtract(dt);

        return ts.Days.ToString() + " Days " + ts.Hours.ToString() + " Hrs " + ts.Minutes.ToString() + " Min";
    }



   
}
