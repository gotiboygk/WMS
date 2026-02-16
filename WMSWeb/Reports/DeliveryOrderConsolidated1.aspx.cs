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
using Excel;

namespace QI.UI.Admin
{
    public partial class Outgoing_DeliveryOrderConsolidated1 : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string strHTTPHost = HttpContext.Current.Request.ServerVariables["HTTP_HOST"];
            if (strHTTPHost.IndexOf("globallifestyle.lk") >= 0)
                //true for L4 domain
                this.divquex.Visible = false;
            else
                this.divquex.Visible = true;
            
        }

        int noofrec = 1;
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            noofrec = 1;
            ltlInv.Text = Globals.GetDate().ToString("ddMMyyyyHHmm");
            if (ddlCourier.SelectedValue != "" && txtBatch.Text != "")
            {
                OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
                
                    ltlInv.Text = txtBatch.Text;
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, "", 0, 0, 0, 0, 0, "", OrderlineStatus.Delivered, this.CurrentWarehouseID, null, ddlCourier.SelectedValue, txtBatch.Text, null, null));
                    orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, null, ddlCourier.SelectedValue, txtBatch.Text, null, null));
                
                
                BindRpt(orders);

            }
            else
            {
                PopupMsg("Please select courier service provider and process no.");
            }
        }

        private void BindRpt(OrderLine.ListOrderLine orders)
        {

           
            Inventory.ListInventory invList = new Inventory.ListInventory();

            Inventory.ListInventory newinvList = new Inventory.ListInventory();

            foreach (OrderLine orderline in orders)
            {
                if (!String.IsNullOrEmpty(orderline.Description))
                {
                    string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
                    if (LMID_Qty.Length > 0)
                    {
                        foreach (string lmid_qty in LMID_Qty)
                        {
                            string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                            if (LMID_AND_Qty.Length == 2)
                            {
                                Inventory inventory1 = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                                if (inventory1 != null)
                                {
                                    inventory1.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                    inventory1.Status = HttpUtility.HtmlDecode(orderline.OrderHeaderByOrderHeaderID.Address);
                                    inventory1.BatchNo = "";

                                    if (inventory1.ProductSupplimentByProductSupplimentID.GrossWeight.HasValue)
                                        inventory1.BatchNo = inventory1.ProductSupplimentByProductSupplimentID.GrossWeight.Value.ToString("f2");
                                    if (inventory1.ProductSupplimentByProductSupplimentID.GrossWeight1.HasValue)
                                        inventory1.BatchNo = inventory1.ProductSupplimentByProductSupplimentID.GrossWeight1.Value.ToString("f2");
                                    if (inventory1.ProductSupplimentByProductSupplimentID.GrossWeight2.HasValue)
                                        inventory1.BatchNo = inventory1.ProductSupplimentByProductSupplimentID.GrossWeight2.Value.ToString("f2");
                                    if (inventory1.ProductSupplimentByProductSupplimentID.GrossWeight3.HasValue)
                                        inventory1.BatchNo = inventory1.ProductSupplimentByProductSupplimentID.GrossWeight3.Value.ToString("f2");

                                    invList.Add(inventory1);
                                }
                            }
                        }
                    }
                }
            }

            Hashtable ht = new Hashtable();

            
            foreach (Inventory inv in invList)
            {
                if (ht.ContainsKey(inv.ProductSupplimentID.ToString() + "_" + inv.LotNo))
                {
                    newinvList[Convert.ToInt32(ht[inv.ProductSupplimentID.ToString() + "_" + inv.LotNo])].UpdatedBy = newinvList[Convert.ToInt32(ht[inv.ProductSupplimentID.ToString() + "_" + inv.LotNo])].UpdatedBy.Value + inv.UpdatedBy.Value;
                }
                else
                {
                    newinvList.Add(inv);
                    ht.Add(inv.ProductSupplimentID.ToString() + "_" + inv.LotNo, newinvList.Count - 1);
                }
            }



            rptSub.DataSource = newinvList;
            //noofrec = orders.Count;
            rptSub.DataBind();

          

        }

       
        decimal tot = 0;
        decimal wht = 0;
        protected void rptSub_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Inventory inv = e.Item.DataItem as Inventory;
                wht += inv.UpdatedBy.Value;


            }

            if (e.Item.ItemType == ListItemType.Footer)
            {
                ((Literal)e.Item.FindControl("ltlTotal")).Text = wht.ToString("f0");
                ((Literal)e.Item.FindControl("ltlTotal1")).Text = wht.ToString("f0");
            }
        }

}
}