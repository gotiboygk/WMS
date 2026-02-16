//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday October 12, 2009  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     Jan-20-2012    Jason        Modify the logic of display the number
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Linq;
using System.Web;
using QI.BLL.WMS;
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class RepOffice_OutgoingSlip : AdminBasePage
    {
        static OrderLine.ListOrderLine GlobalOrders;
        //static int rowcounter = 0;

        //   Revisions -------------------------------
        //   Added by Jason on Jan-20-2012
        public int rowcounter { set; get; }
        //   End Revisions ---------------------------

        protected void Page_Load(object sender, EventArgs e)
        {
            //   Revisions --------------------------
            //   Added by Jason on Jan-20-2012
            rowcounter=0;
            //   End Revisions ----------------------

            if (Request.QueryString["vikatakavi"] != null)
            {

                if (this.CheckWarehouseGLL())
                {
                    this.LblHeader.Text = "GLL";
                }

                //OrderLine.ListOrderLine orders = OrderLine.GetSOList(1, Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToInt32(SubOrderType.RepOfficeOutgoing),
                //    Request.QueryString["vikatakavi"].ToString(), OrderlineStatus.Pending, this.CurrentWarehouseID);

                var orderlines = new OrderLine.ListOrderLine();
                var strShipno = Request.QueryString["vikatakavi"].Split(',');
                var user = QI.BLL.WMS.User.GetUserByID(Globals.LoggedinUserID().Value);

                litDepartment.Text = user.DepartmentID;

                foreach (var shipno in strShipno)
                {
                    var orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(shipno), null, Convert.ToInt32(OrderType.RepOfficeOutgoing), null, this.CurrentWarehouseID);

                    if (orderline == null)
                        continue;

                    orderlines.Add(orderline);
                }


                if (orderlines.Count > 0)
                {
                    if (orderlines[0].OrderHeaderByOrderHeaderID.OrderDate.HasValue)
                        ltlDate.Text = orderlines[0].OrderHeaderByOrderHeaderID.OrderDate.Value.ToString("dd/MM/yyyy");
                    if (orderlines[0].OrderHeaderByOrderHeaderID.ShipmentDate.HasValue)
                        ltlPickDate.Text = orderlines[0].OrderHeaderByOrderHeaderID.ShipmentDate.Value.ToString("dd/MM/yyyy");
                    if (orderlines[0].UpdatedDate.HasValue)
                        ltlDate.Text = orderlines[0].UpdatedDate.Value.ToString("dd/MM/yyyy");

                    if (orderlines[0].OrderHeaderByOrderHeaderID.DocumentReference != null)
                        ltlIRID.Text = orderlines[0].OrderHeaderByOrderHeaderID.DocumentReference;
                    if (orderlines[0].OrderHeaderByOrderHeaderID.ExternalReference != null)
                        ltlRecName.Text = orderlines[0].OrderHeaderByOrderHeaderID.ExternalReference;
                    if (orderlines[0].OrderHeaderByOrderHeaderID.ForwardOrderRef != null)
                        ltlRemarks.Text = orderlines[0].OrderHeaderByOrderHeaderID.ForwardOrderRef;
                    if (orderlines[0].BatchNo != null)
                        ltlRISNO.Text = orderlines[0].BatchNo;

                    if (orderlines[0].UserByUpdatedBy != null)
                    {
                        ltlIssuedName.Text = orderlines[0].UserByUpdatedBy.FullName;
                        ltlUserName.Text = orderlines[0].UserByUpdatedBy.FullName;
                    }

                    GlobalOrders = orderlines;
                    WMSQNDBServiceProxy.wsGetOutgoingIssuanceSlipAsync(Globals.LoggedinUserID(), orderlines.Select(t => t.ShipNo).ToArray());
                }
            }

            if (Page.IsPostBack)
                return;

            rowcounter = 0;
        }

        void WMSQNDBServiceProxy_wsGetOutgoingIssuanceSlipCompleted(object sender, QI.BLL.Inventory.wsGetOutgoingIssuanceSlipCompletedEventArgs e)
        {
            if (e.Result == null || e.Result.Tables.Count == 0 || e.Result.Tables[0].Rows.Count == 0)
                return;

            rptList.DataSource = e.Result;
            rptList.DataBind();
        }

        //public static string GetIRIDandName()
        //{
        //    return GlobalOrders[0].OrderHeaderByOrderHeaderID.DocumentReference + "-" + GlobalOrders[0].OrderHeaderByOrderHeaderID.ExternalReference;
        //}

        //public static int GetRowCount()
        //{
        //    rowcounter++;
        //    return rowcounter;
        //}

        //   Revisions -------------------------
        //   Added by Jason on Jan-20-2012
        public int GetRowCount()
        {
            rowcounter++;
            return rowcounter;
        }
        //   End Revisons ----------------------

        #region Utility

        private QI.BLL.Inventory.WMSQNDBService _qndbproxy;
        private QI.BLL.Inventory.WMSQNDBService WMSQNDBServiceProxy
        {
            get
            {
                if (_qndbproxy == null)
                {
                    _qndbproxy = new QI.BLL.Inventory.WMSQNDBService();
                    _qndbproxy.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                    _qndbproxy.SetPolicy("ClientPolicy");
                    _qndbproxy.wsGetOutgoingIssuanceSlipCompleted += new QI.BLL.Inventory.wsGetOutgoingIssuanceSlipCompletedEventHandler(WMSQNDBServiceProxy_wsGetOutgoingIssuanceSlipCompleted);
                }
                return _qndbproxy;
            }
        }

        private string wsError(string errorcode)
        {
            switch (errorcode)
            {
                case "100":
                    return "Invalid Password";
                case "101":
                    return "Invalid Warehouse";
                case "102":
                    return "Invalid UserID";
                case "103":
                    return "Invalid ShipStatus";
                case "104":
                    return "Invalid ShipNo";
                case "105":
                    return "No record found";
                case "106":
                    return "Invalid TCType";
                case "107":
                    return "Not Enough Stock";
                case "110":
                    return "Webservice Error";
                default:
                    return "Successful";
            }
        }

        #endregion

        private bool CheckWarehouseGLL()
        {
            try
            {
                bool isValid = false;

                var wmsService = new QI.BLL.WMS.WMSService();
                wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                wmsService.SetPolicy("ClientPolicy");
                WMSService.Timeout = 5 * 60 * 1000;

                isValid = wmsService.CheckWarehouseForGLL(Convert.ToInt32(this.CurrentWarehouseID));

                return isValid;
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "CheckWarehouseGLL: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
                PopupMsg("Internal Error Occurred");
                return false;
            }
        }
    }
}