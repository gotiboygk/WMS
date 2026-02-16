//----------------------------------------------------------------------------------
// <Introduction>
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//      10-Aug-2011     ChrisAY         Change custom kit flag from non nullable to nullable
//     13-May-2011   James               Functions in this class is to filter uneccessary fields of the business object when displaying the search result
//     24-May-2011   Kerry               ST \Packing  \Search
//     1-June-2011   Steven              ST \ PickPackedShipments \GetDataFromWebService
//     01-Jun-2011   Kerry               Stock Transfer \ ConfirmShipment
//     31-Aug-2011   Steven              Inventory \ FinishedProductStats
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;
using Parameters;
using Utilities;

namespace QI.BLL.WMS
{
    /// <summary>
    /// Convert the business objects to model object for gridview display
    /// </summary>
    public class Conversion
    {
        public Conversion()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     13-May-2011   James               Outgoing\Packing & UpdateAWB
        /// <summary>
        /// Select nessary fields from Orderline.ListOrderLine list. this function is for Outgoing \ ShipNo Process \ Pack
        /// </summary>
        /// <param name="list">Orderline list</param>
        /// <returns>return the list object for gridview display</returns>
        public static List<PackingModel> Packing(OrderLine.ListOrderLine list)
        {
            var result = from x in list
                         select new PackingModel
                         {
                             OrderHeaderID = x.OrderHeaderID.ToString(),
                             OrderLineID = x.OrderLineID == null ? string.Empty : x.OrderLineID.ToString(),
                             OrderNo = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderNo,
                             ShipNo = x.ShipNo == null ? string.Empty : x.ShipNo.ToString(),
                             ProductSupplimentByProductSupplimentID = x.ProductSupplimentByProductSupplimentID == null? string.Empty: x.ProductSupplimentByProductSupplimentID.DefaultLookUpText,
                             ProductSupplimentBySubProductSupplimentID = x.ProductSupplimentBySubProductSupplimentID == null? string.Empty: x.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText,
                             OrderDate = x.OrderHeaderByOrderHeaderID.OrderDate == null ? new DateTime() : Convert.ToDateTime(x.OrderHeaderByOrderHeaderID.OrderDate),
                             SubProductSupplimentID = x.SubProductSupplimentID == null? string.Empty: x.SubProductSupplimentID.ToString(),
                             ProductSupplimentID = x.ProductSupplimentID == null ? string.Empty : x.ProductSupplimentID.ToString(),
                             SubQuantity = x.SubQuantity == null ? 0 : Convert.ToInt32(x.SubQuantity),
                             Status = x.Status,
                             Country = x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText,
                             IRID = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CustomerReference,
                             Year = x.OrderHeaderByOrderHeaderID.OrderYear == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderYear.ToString(),
                             Week = x.OrderHeaderByOrderHeaderID.OrderWeek == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderWeek.ToString(),
                             Courier = x.OrderHeaderByOrderHeaderID.CourierByCourierID == null? string.Empty: x.OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText,
                             SubOrderType = x.OrderHeaderByOrderHeaderID.SubOrderType == null ? string.Empty : x.OrderHeaderByOrderHeaderID.SubOrderType.ToString(),
                             WarehouseSuppliment = x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText,
                             IsCusKit = x.IsCusKit,
                             PutAwayQuantity = x.PutAwayQuantity == null ? 0 : Convert.ToInt32(x.PutAwayQuantity),
                             ItemNoOfPO = x.ItemNoOfPO == null ? 0 : Convert.ToInt32(x.ItemNoOfPO),
                             UOM =x.UnitOfMeasureBySUOM == null? string.Empty: x.UnitOfMeasureBySUOM.DefaultLookUpText
                         };

            return result.ToList<PackingModel>();
        }
        /// <summary>
        /// Select nessary fields from Orderline.ListOrderLine list. this function is for Outgoing \ Update AWB
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static List<UpdateAWBModel> UpdateAWB(OrderLine.ListOrderLine list)
        {
            var result = from x in list
                         select new UpdateAWBModel
                         {
                             OrderHeaderID = x.OrderHeaderID.ToString(),
                             OrderNo = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderNo,
                             ShipNo = x.ShipNo == null ? string.Empty : x.ShipNo.ToString(),
                             OrderLineID = x.OrderLineID == null? string.Empty: x.OrderLineID.ToString(),
                             OrderDate = x.OrderHeaderByOrderHeaderID.OrderDate == null ? new DateTime() : Convert.ToDateTime(x.OrderHeaderByOrderHeaderID.OrderDate),
                             SubProductSupplimentID = x.SubProductSupplimentID == null ? string.Empty : x.SubProductSupplimentID.ToString(),
                             ProductName = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductName,
                             ProductID = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductID,
                             Status = x.OrderHeaderByOrderHeaderID.OrderStatusByStatus == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText,
                             Country = x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText,
                             IRID = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CustomerReference,
                             Year = x.OrderHeaderByOrderHeaderID.OrderYear == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderYear.ToString(),
                             Week = x.OrderHeaderByOrderHeaderID.OrderWeek == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderWeek.ToString(),
                             Courier = x.OrderHeaderByOrderHeaderID.CourierByCourierID == null?string.Empty: x.OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText,
                             SubOrderType = x.OrderHeaderByOrderHeaderID.SubOrderType == null ? string.Empty : x.OrderHeaderByOrderHeaderID.SubOrderType.ToString(),
                             WarehouseSuppliment = x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText,
                             IsCusKit = x.IsCusKit
                         };

            return result.ToList<UpdateAWBModel>();
        }
        //     End Revisions -------------------------------------------------------------


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     13-May-2011   Kerry               Outgoing\Confirm Shipment
        /// <summary>
        /// Select nessary fields from Orderline.ListOrderLine list. This function is for Outgoing \ confrim
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static List<ConfirmModel> Confirm(OrderLine.ListOrderLine list) 
        {
            var result = from x in list
                         select new ConfirmModel
                         {
                             OrderHeaderID = x.OrderHeaderID.ToString(),
                             OrderNo = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderNo,
                             ShipNo = x.ShipNo == null ? string.Empty : x.ShipNo.ToString(),
                             OrderLineID = x.OrderLineID == null ? string.Empty : x.OrderLineID.ToString(),
                             OrderDate = x.OrderHeaderByOrderHeaderID.OrderDate == null ? new DateTime() : Convert.ToDateTime(x.OrderHeaderByOrderHeaderID.OrderDate),
                             SubProductSupplimentID = x.SubProductSupplimentID == null ? string.Empty : x.SubProductSupplimentID.ToString(),
                             ProductName = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductName,
                             ProductID = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductID,
                             SubQuantity = x.SubQuantity == null ? 0 : Convert.ToInt32(x.SubQuantity),
                             Status = x.OrderHeaderByOrderHeaderID.OrderStatusByStatus == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText,
                             Country = x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText,
                             Courier = x.OrderHeaderByOrderHeaderID.CourierByCourierID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText,
                             ForwardOrderRef = x.OrderHeaderByOrderHeaderID.ForwardOrderRef == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ForwardOrderRef,
                             CustomerReference = x.OrderHeaderByOrderHeaderID.CustomerReference == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CustomerReference,
                             Year = x.OrderHeaderByOrderHeaderID.OrderYear == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderYear.ToString(),
                             Week = x.OrderHeaderByOrderHeaderID.OrderWeek == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderWeek.ToString(),
                             IsCusKit = x.IsCusKit
                         };
            return result.ToList<ConfirmModel>();
        }
        //     End Revisions -------------------------------------------------------------


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     24-May-2011   James               ST \Update AWB \Search
        public static List<STUpdateAWBModel> STUpdateAWB(OrderLine.ListOrderLine list)
        {
            var result = from x in list
                         select new STUpdateAWBModel
                         {
                             OrderHeaderID = x.OrderHeaderID.ToString(),
                             OrderNo = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderNo,
                             ShipNo = x.ShipNo == null ? string.Empty : x.ShipNo.ToString(),
                             OrderLineID = x.OrderLineID == null ? string.Empty : x.OrderLineID.ToString(),
                             OrderDate = x.OrderHeaderByOrderHeaderID.OrderDate == null ? new DateTime() : Convert.ToDateTime(x.OrderHeaderByOrderHeaderID.OrderDate),
                             SubProductSupplimentID = x.SubProductSupplimentID == null ? string.Empty : x.SubProductSupplimentID.ToString(),
                             ProductName = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductName,
                             ProductID = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductID,
                             Status = x.OrderHeaderByOrderHeaderID.OrderStatusByStatus == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText,
                             Country = x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText,
                             IRID = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CustomerReference,
                             Year = x.OrderHeaderByOrderHeaderID.OrderYear == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderYear.ToString(),
                             Week = x.OrderHeaderByOrderHeaderID.OrderWeek == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderWeek.ToString(),
                             Courier = x.OrderHeaderByOrderHeaderID.CourierByCourierID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText,
                             SubOrderType = x.OrderHeaderByOrderHeaderID.SubOrderType == null ? string.Empty : x.OrderHeaderByOrderHeaderID.SubOrderType.ToString(),
                             WarehouseSuppliment = x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText,
                             IsCusKit = x.IsCusKit,
                             IsBOM = x.OrderHeaderByOrderHeaderID.IsBOM == null ? false : Convert.ToBoolean( x.OrderHeaderByOrderHeaderID.IsBOM)
                         };

            return result.ToList();
        }
        //     End Revisions -------------------------------------------------------------


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     30-May-2011   James               ST \Unpack \ Product ID, Product Suppliment, Product Desc
        public static List<STUnpackModel> STUnpack(OrderLine.ListOrderLine list)
        {
            var result = from x in list
                         select new STUnpackModel
                         {
                             OrderHeaderID = x.OrderHeaderID.ToString(),
                             OrderNo = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderNo,
                             ShipNo = x.ShipNo == null ? string.Empty : x.ShipNo.ToString(),
                             OrderLineID = x.OrderLineID == null ? string.Empty : x.OrderLineID.ToString(),
                             OrderDate = x.OrderHeaderByOrderHeaderID.OrderDate == null ? new DateTime() : Convert.ToDateTime(x.OrderHeaderByOrderHeaderID.OrderDate),
                             SubProductSupplimentID = x.SubProductSupplimentID == null ? string.Empty : x.SubProductSupplimentID.ToString(),
                             ProductName = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductName,
                             ProductID = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductID,
                             Status = x.OrderHeaderByOrderHeaderID.Status.ToString(),
                             StatusText = x.OrderHeaderByOrderHeaderID.OrderStatusByStatus == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText,
                             SubQuantity = Convert.ToInt32(x.SubQuantity),
                             Country = x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText,
                             IRID = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CustomerReference,
                             Year = x.OrderHeaderByOrderHeaderID.OrderYear == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderYear.ToString(),
                             Week = x.OrderHeaderByOrderHeaderID.OrderWeek == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderWeek.ToString(),
                             Courier = x.OrderHeaderByOrderHeaderID.CourierByCourierID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText,
                             SubOrderType = x.OrderHeaderByOrderHeaderID.SubOrderType == null ? string.Empty : x.OrderHeaderByOrderHeaderID.SubOrderType.ToString(),
                             ForwardOrderRef = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ForwardOrderRef,
                             WarehouseSuppliment = x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText,
                         };

            return result.ToList<STUnpackModel>();
        }

        //     End Revisions -------------------------------------------------------------

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     24-May-2011   Kerry               ST \Packing \Search
        public static List<STPackingModel> STPacking(OrderLine.ListOrderLine list)
        {
            var result = from x in list
                         select new STPackingModel
                         {
                             OrderHeaderID = x.OrderHeaderID.ToString(),
                             OrderLineID = x.OrderLineID == null ? string.Empty : x.OrderLineID.ToString(),
                             OrderNo = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderNo,
                             ShipNo = x.ShipNo,
                             SubProductSupplimentID = x.SubProductSupplimentID,
                             Product = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText,
                             SubQuantity = x.SubQuantity,
                             ProductSupplimentID = x.ProductSupplimentID == null ? string.Empty : x.ProductSupplimentByProductSupplimentID.DefaultLookUpText,
                             PutAwayQuantity = x.PutAwayQuantity == null ? 0 : Convert.ToInt32(x.PutAwayQuantity),
                             UOM = x.UnitOfMeasureBySUOM == null ? string.Empty : x.UnitOfMeasureBySUOM.DefaultLookUpText,
                             OrderDate = x.OrderHeaderByOrderHeaderID == null ? new DateTime() : 
                                         x.OrderHeaderByOrderHeaderID.OrderDate == null ? new DateTime() : Convert.ToDateTime(x.OrderHeaderByOrderHeaderID.OrderDate),
                             Status = x.Status == null ? string.Empty : x.Status.ToString(),
                             Country = x.OrderHeaderByOrderHeaderID == null ? string.Empty : 
                                       x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText,
                             IRID = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CustomerReference,
                             Year = x.OrderHeaderByOrderHeaderID == null ? 0:x.OrderHeaderByOrderHeaderID.OrderYear,
                             Week = x.OrderHeaderByOrderHeaderID == null ? 0:x.OrderHeaderByOrderHeaderID.OrderWeek,
                             SubOrderType = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.SubOrderType == null ? string.Empty : x.OrderHeaderByOrderHeaderID.SubOrderType.ToString(),
                             WarehouseSuppliment = x.OrderHeaderByOrderHeaderID == null ? string.Empty:
                                    x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText,
                             IsCusKit = x.IsCusKit
                         };
            return result.ToList<STPackingModel>();
        }
        //      End Revision---------------------------------------------------------------

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     1-June-2011   Steven              ST \ PickPackedShipments \GetDataFromWebService
        /// <summary>
        /// Select nessary fields from Orderline.ListOrderLine list. This function is for ST \ PickPackedShipments
        /// </summary>
        /// <param name="list"></param>
        /// <returns>A list of record</returns>
        public static List<STPickPackedShipmentsModel> STPickPackedShipments(OrderLine.ListOrderLine list)
        {
            var pickpacklist = new List<STPickPackedShipmentsModel>();

            foreach (var orderline in list)
            {
                var pickpack = new STPickPackedShipmentsModel();
                var orderheader = orderline.OrderHeaderByOrderHeaderID;
                var prodsup = orderline.ProductSupplimentBySubProductSupplimentID;
                var orderstatus = orderheader == null ? null : orderheader.OrderStatusByStatus;
                var validcountry = orderheader == null ? null : orderheader.ValidCountryByCountryCode;
                var courier = orderheader == null ? null : orderheader.CourierByCourierID;
                var warehouseSuppliment = orderheader == null ? null : orderheader.WarehouseSupplimentByToWarehouseSupplimentID;

                pickpack.OrderHeaderID = orderline.OrderHeaderID;
                pickpack.ShipNo = orderline.ShipNo;
                pickpack.OrderLineID = orderline.OrderLineID;
                pickpack.SubProductSupplimentID = orderline.SubProductSupplimentID;
                pickpack.SubQuantity = orderline.SubQuantity;
                pickpack.isCusKit = orderline.IsCusKit;

                if (orderheader == null)
                {
                    pickpack.OrderNo = string.Empty;
                    pickpack.OrderTypeID = 0;
                    pickpack.OrderDate = new DateTime();
                    pickpack.IRID = string.Empty;
                    pickpack.Year = 0;
                    pickpack.Week = 0;
                    pickpack.SubOrderType = 0;
                    pickpack.ForwardOrderRef = string.Empty;
                }
                else
                {
                    pickpack.OrderNo = orderheader.OrderNo;
                    pickpack.OrderTypeID = orderheader.OrderTypeID;
                    pickpack.OrderDate = orderheader.OrderDate == null ? new DateTime() : Convert.ToDateTime(orderheader.OrderDate);
                    pickpack.IRID = orderheader.CustomerReference;
                    pickpack.Year = orderheader.OrderYear; 
                    pickpack.Week = orderheader.OrderWeek;
                    pickpack.SubOrderType = orderheader.SubOrderType;
                    pickpack.ForwardOrderRef = orderheader.ForwardOrderRef;
                }

                pickpack.ProductName = prodsup == null? string.Empty: prodsup.ProductName;
                pickpack.ProductID = prodsup == null ? string.Empty : prodsup.ProductID;
                pickpack.Status = orderstatus == null ? string.Empty : orderstatus.DefaultLookUpText;
                pickpack.Country = validcountry == null ? string.Empty : validcountry.DefaultLookUpText;
                pickpack.Courier = courier == null? string.Empty: courier.DefaultLookUpText;
                pickpack.WarehouseSuppliment = warehouseSuppliment == null ? string.Empty : warehouseSuppliment.DefaultLookUpText;

                pickpacklist.Add(pickpack);
            }
            return pickpacklist;
        }
        //     End Revisions -------------------------------------------------------------

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     01-Jun-2011   Kerry               Stock Transfer \ ConfirmShipment
        public static List<STConfirmShipmentModel> STConfirmShipment(OrderLine.ListOrderLine list)
        {
            var result = from x in list
                         select new STConfirmShipmentModel
                         {
                             OrderHeaderID = x.OrderHeaderID.ToString(),
                             OrderLineID = x.OrderLineID == null ? string.Empty : x.OrderLineID.ToString(),
                             OrderNo = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderNo,
                             ShipNo = x.ShipNo == null ? string.Empty : x.ShipNo.ToString(),
                             OrderDate = x.OrderHeaderByOrderHeaderID.OrderDate == null ? new DateTime() : Convert.ToDateTime(x.OrderHeaderByOrderHeaderID.OrderDate),
                             SubProductSupplimentID = x.SubProductSupplimentID == null ? string.Empty : x.SubProductSupplimentID.ToString(),
                             ProductName = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductName,
                             ProductID = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductID,
                             SubQuantity = x.SubQuantity == null ? 0 : Convert.ToInt32(x.SubQuantity),
                             Status = x.OrderHeaderByOrderHeaderID.OrderStatusByStatus == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText,
                             Country = x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText,
                             Courier = x.OrderHeaderByOrderHeaderID.CourierByCourierID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText,
                             ForwardOrderRef = x.OrderHeaderByOrderHeaderID.ForwardOrderRef == null ? string.Empty : x.OrderHeaderByOrderHeaderID.ForwardOrderRef,
                             IRID = x.OrderHeaderByOrderHeaderID.CustomerReference == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CustomerReference,
                             Year = x.OrderHeaderByOrderHeaderID.OrderYear == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderYear.ToString(),
                             Week = x.OrderHeaderByOrderHeaderID.OrderWeek == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderWeek.ToString(),
                             SubOrderType = x.OrderHeaderByOrderHeaderID.SubOrderType == null ? string.Empty : x.OrderHeaderByOrderHeaderID.SubOrderType.ToString(),
                             WarehouseSuppliment = x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText,
                             IsCusKit = x.IsCusKit
                         };
            return result.ToList<STConfirmShipmentModel>();
        }
        //      End Revision---------------------------------------------------------------

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     13-Jun-2011   Kerry               Order Processing \ Transfer Shipment
        public static List<OrderProcessingDTO> OPTransferShipment(OrderLine.ListOrderLine list) 
        {
            var result = from x in list
                         select new OrderProcessingDTO
                         {
                             TransNo = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderNo,
                             ShipNo = x.ShipNo == null ? string.Empty : x.ShipNo.ToString(),
                             Product = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty :string.Format(@"{0}({1})", x.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText,x.ProductSupplimentBySubProductSupplimentID.ProductID),
                             ProductID = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductID,
                             ProductSupplimentID = x.SubProductSupplimentID == null ? 0 : Convert.ToInt64(x.SubProductSupplimentID),
                             Quantity = x.SubQuantity == null ? 0 : Convert.ToInt32(x.SubQuantity),
                             ComboProd = x.ProductSupplimentByProductSupplimentID == null ? string.Empty :
                                    string.Format(@"{0}({1})", x.ProductSupplimentByProductSupplimentID.DefaultLookUpText, x.ProductSupplimentByProductSupplimentID.ProductID),
                             ComboProdSupplimentID = x.ProductSupplimentID == null ? 0 : x.ProductSupplimentID,
                             //OrderNo = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderNo,
                             ItemNo = x.PutAwayQuantity == null ? string.Empty : x.PutAwayQuantity.ToString(),
                             UOM = x.UnitOfMeasureBySUOM == null ? string.Empty : x.UnitOfMeasureBySUOM.DefaultLookUpText,
                             AvailableQty = x.ReceivedQty == null ? 0 : Convert.ToInt32(x.ReceivedQty),
                             IRID = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.CustomerReference,
                             Year = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderYear.ToString(),
                             Week = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.OrderWeek.ToString(),
                             Address = x.OrderHeaderByOrderHeaderID == null ? string.Empty : x.OrderHeaderByOrderHeaderID.Address
                         };
            var dat = result.ToList<OrderProcessingDTO>();

            foreach (var item in dat)
            {
                if (!string.IsNullOrEmpty(item.Address)) 
                {
                    string[] stringSeparators = new string[] { "&lt;br&gt;" };
                    string[] address = item.Address.Split(stringSeparators, StringSplitOptions.None);

                    if (address.Length == 7)
                    {
                        item.Address1 = address.GetValue(1).ToString().Replace("Address1: ", "");
                        item.Address2 = address.GetValue(2).ToString().Replace("Address2: ", "");
                        item.City = address.GetValue(3).ToString().Replace("City: ", "");
                        item.ZipCode = address.GetValue(4).ToString().Replace("ZipCode: ", "");
                        item.State = address.GetValue(5).ToString().Replace("State: ", "");
                        item.Country = address.GetValue(6).ToString().Replace("Country: ", "");
                    }

                    item.Address = null;
                }   
            }

            return dat;

        }
        //     End Revision---------------------------------------------------------------

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     07-July-2011   Kerry              Quality Control \ Putaway
        public static List<QualityControlPutawayModel> QuantityControlPutaway(OrderLine.ListOrderLine list) 
        {
            var result = from x in list
                         select new QualityControlPutawayModel
                         {
                             OrderLineID = x.OrderLineID == null ? string.Empty : x.OrderLineID.ToString(),
                             ProductSupplimentID = x.ProductSupplimentID,
                             Product = x.ProductSupplimentByProductSupplimentID == null ? string.Empty : x.ProductSupplimentByProductSupplimentID.DefaultLookUpText,
                             SubProductSupplimentID = x.SubProductSupplimentID,
                             SubProduct = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText,
                             Quantity = x.Quantity == null ? 0 : x.Quantity.Value,//Convert.ToInt32(x.Quantity),
                             SubQuantity = x.SubQuantity == null ? 0 : x.SubQuantity.Value,//Convert.ToInt32(x.SubQuantity),
                             PutAwayQuantity = x.PutAwayQuantity == null ? 0 : x.PutAwayQuantity.Value, //Convert.ToInt32(x.PutAwayQuantity),
                             ProductUOMListLength = x.ProductSupplimentBySubProductSupplimentID == null ? 0 : (x.ProductSupplimentBySubProductSupplimentID.ProductUOMList == null ? 0 : x.ProductSupplimentBySubProductSupplimentID.ProductUOMList.Count),
                             StorageUOM = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.StorageUOM.ToString(),
                             DefaultLookUpText = x.DefaultLookUpText,
                             UpdateBy= x.UpdatedBy == null ? string.Empty : x.UpdatedBy.ToString(),
                             BatchNo = x.BatchNo,
                             LotNo = x.LotNo,
                             Description = x.Description,
                             ShipNo = x.ShipNo == null ? string.Empty : x.ShipNo.ToString(),
                             UOMList = x.ProductSupplimentID == null ? (x.ProductSupplimentBySubProductSupplimentID == null ? null : x.ProductSupplimentBySubProductSupplimentID.ProductUOMList) : x.ProductSupplimentByProductSupplimentID.ProductUOMList
                         };

            return result.ToList<QualityControlPutawayModel>();
        }
        //     End Revision---------------------------------------------------------------

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     07-July-2011   Kerry              Quality Control \ Putaway
        public static List<QCUnloadModel> GetQCUnloadList(OrderLine.ListOrderLine list) 
        {
            var result = from x in list
                         select new QCUnloadModel
                         {
                             OrderLineID = x.OrderLineID == null ? string.Empty : x.OrderLineID.ToString(),
                             Product = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText,
                             ProductID = x.ProductSupplimentBySubProductSupplimentID == null ? string.Empty : x.ProductSupplimentBySubProductSupplimentID.ProductID,
                             SubQuantity = Convert.ToInt32( x.SubQuantity),
                             SubProductSupplimentID = Convert.ToInt64(x.SubProductSupplimentID),
                             ProductUOMList = x.ProductSupplimentBySubProductSupplimentID == null ? null : x.ProductSupplimentBySubProductSupplimentID.ProductUOMList
                         };

            //List<QCUnloadUOMModel> UomList = new List<QCUnloadUOMModel>();            

            //foreach (OrderLine order in list) 
            //{
            //    UnitOfMeasure[] ProductUOM = order.ProductSupplimentBySubProductSupplimentID.ProductUOMList.ToArray();

            //    for (int k = order.ProductSupplimentBySubProductSupplimentID.ProductUOMList.Count - 1; k >= 0; k--) 
            //    {
            //        QCUnloadUOMModel uom = new QCUnloadUOMModel();
            //        uom.UomDefaultLookUp = 
            //    }
            //}

            return result.ToList<QCUnloadModel>();
        }
        //     End Revision---------------------------------------------------------------

        //public static List<QCCheckListDTO> GetQCCheckListDTOTest(OrderLine.ListOrderLine orderlines)
        //{
        //    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE5", null, "");
        //    List<QCCheckListDTO> checkList = new List<QCCheckListDTO>();
        //    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE6", null, "");
        //    var prodSupList = from orderline in orderlines
        //                      select new
        //                      {
        //                          ProductSupplimentID = orderline.ProductSupplimentID,
        //                          SubProductSupplimentID = orderline.SubProductSupplimentID
        //                      };
        //    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE7", null, "");
        //    var prodSupIDs = prodSupList.Select(x => x.ProductSupplimentID).Union(prodSupList.Select(x => x.SubProductSupplimentID)).Distinct();
        //    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE8", null, "");
        //    using (var DC = new WMSDatabaseDataContext())
        //    {
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE9", null, "");
        //        var productSuppliments = DC.WMS_ProductSuppliments.Where(prodsup => prodSupIDs.Contains(prodsup.ProductSupplimentID));
        //        var prodDict = productSuppliments.ToDictionary(x => x.ProductSupplimentID, x => x);
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE10", null, "");
        //        var UOM = prodDict.Values.Select(x => x.UOM).ToList();
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE10.1", null, "");
        //        var UOM1 = prodDict.Values.Select(x => x.SUOM1).ToList();
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE10.2", null, "");
        //        var UOM2 = prodDict.Values.Select(x => x.SUOM2).ToList();
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE10.3", null, "");
        //        var UOM3 = prodDict.Values.Select(x => x.SUOM3).ToList();
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE10.4", null, "");
        //        var UOMIDs = UOM.Union(UOM1).Union(UOM2).Union(UOM3).Distinct();
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE10.5", null, "");
        //        var UOMs = DC.WMS_UnitOfMeasures.Where(uom => UOMIDs.Contains(uom.UOMID));
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE10.6", null, "");
        //        if (UOMs == null)
        //        {
        //            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING-UOMS IS NULL", "STAGE10.7.1", null, "");
        //        }
        //        else
        //        {
        //            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING-UOMS IS NOT", "STAGE10.7.2", null, "");
        //            //var a = UOMs.Select(x => x.UOMID).Distinct();
        //            int i = 0;
        //            foreach (var a in UOMs)
        //            {
        //                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING-UOMID before get b", "STAGE10.7.2." + i++, null, "");
        //                var b = a.UOMID;
        //                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING-UOMID" + b, "STAGE10.7.2."+i++, null, "");
        //            }
        //        }
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE10.8", null, "");
        //        var UOMDict = UOMs.ToDictionary(x => x.UOMID, x => x);
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE11", null, "");
        //        var orderheaderIDs = orderlines.Select(x => x.OrderHeaderID).Distinct();
        //        var OrderHeaders = DC.WMS_OrderHeaders.Where(header => orderheaderIDs.Contains(header.OrderHeaderID));
        //        var OrderHeaderDict = OrderHeaders.ToDictionary(x => x.OrderHeaderID, x => x);
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE12", null, "");
        //        foreach (var orderline in orderlines)
        //        {
        //            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE13", null, "");
        //            QCCheckListDTO checkdto = new QCCheckListDTO();
        //            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE14", null, "");
        //            checkdto.OrderLineID = orderline.OrderLineID;
        //            checkdto.OrderHeaderID = orderline.OrderHeaderID;
        //            checkdto.ShipNo = orderline.ShipNo;
        //            checkdto.SubQuantity = orderline.SubQuantity;
        //            checkdto.UserID = orderline.UpdatedBy;
        //            checkdto.Date = orderline.UpdatedDate;
        //            checkdto.LotNo = orderline.LotNo;
        //            checkdto.BatchNo = orderline.BatchNo;
        //            checkdto.QCQty = orderline.QCQty;
        //            checkdto.LineInfo = orderline.LineInfo;
        //            checkdto.ProductUOMList = new List<ProductUOM>();
        //            checkdto.ProductSupplimentID = orderline.ProductSupplimentID;
        //            checkdto.Quantity = orderline.Quantity;
        //            checkdto.SubProductSupplimentID = orderline.SubProductSupplimentID;
        //            checkdto.TransNo = string.Empty;
        //            checkdto.ProductCode = string.Empty;
        //            checkdto.ProductName = string.Empty;
        //            checkdto.UnitOfMeasure = string.Empty;
        //            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE15", null, "");//ok
        //            if (orderline.OrderHeaderID != null)
        //            {
        //                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE15.1", null, "");
        //                var a = orderline.OrderHeaderID.Value;
        //                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING" + a, "STAGE15.1.1", null, "");
        //                foreach (var b in OrderHeaderDict)
        //                {
        //                    if (b.Key == a)
        //                    {
        //                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING" + a, "STAGE15.1.1.1", null, "");
        //                        break;
        //                    }
        //                    else
        //                    {
        //                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING" + a, "STAGE15.1.1.2", null, "");
        //                    }
        //                }
        //                //if (OrderHeaderDict.Keys.Contains(a))
        //                //{
        //                //    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING-contain" + a, "STAGE15.1.2", null, "");
        //                //}
        //                //else
        //                //{
        //                //    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING-not contain" + a, "STAGE15.1.3", null, "");
        //                //}
        //                if (OrderHeaderDict.ContainsKey(orderline.OrderHeaderID.Value))
        //                {
        //                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING-not contain" + a, "STAGE15.1.4", null, "");
        //                }
        //                if (OrderHeaderDict.ContainsKey(orderline.OrderHeaderID.Value))//error
        //                //if (OrderHeaderDict.Keys.Contains(orderline.OrderHeaderID.Value))//error
        //                {
        //                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE15.2", null, "");
        //                    checkdto.TransNo = OrderHeaderDict[orderline.OrderHeaderID.Value].OrderNo;
        //                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE15.3", null, "");
        //                }
        //            }
        //            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE16", null, "");
        //            if (orderline.ProductSupplimentID != null)
        //            {
        //                if (prodDict.ContainsKey(orderline.ProductSupplimentID.Value))
        //                //if (prodDict.Keys.Contains(orderline.ProductSupplimentID.Value))
        //                {
        //                    var prod = prodDict[orderline.ProductSupplimentID.Value];

        //                    checkdto.ProductCode = prod.ProductID;
        //                    checkdto.ProductName = string.IsNullOrEmpty(prod.ProductDesc) ? "Not Available" : prod.ProductDesc.Trim();
        //                }
        //            }
        //            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE17", null, "");
        //            if (orderline.SubProductSupplimentID != null)
        //            {
        //                if (prodDict.ContainsKey(orderline.SubProductSupplimentID.Value))
        //                //if (prodDict.Keys.Contains(orderline.SubProductSupplimentID.Value))
        //                {
        //                    var prod = prodDict[orderline.SubProductSupplimentID.Value];
        //                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE18", null, "");
        //                    checkdto.SubProductName = string.IsNullOrEmpty(prod.ProductDesc) ? "Not Available" : prod.ProductDesc.Trim();

        //                    var prodUOMlist = new List<ProductUOM>();
        //                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE19", null, "");
        //                    if (prod.UOM.HasValue)
        //                    {
        //                        if (UOMDict.ContainsKey(prod.UOM.Value))
        //                        //if (UOMDict.Keys.Contains(prod.UOM.Value))
        //                        {
        //                            prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.UOM.Value].UOM, UpdatedBy = 1 });
        //                            checkdto.UnitOfMeasure = UOMDict[prod.UOM.Value].UOM;
        //                        }
        //                    }
        //                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE20", null, "");
        //                    if (prod.SUOM1.HasValue)
        //                    {
        //                        if (UOMDict.ContainsKey(prod.SUOM1.Value))
        //                        //if (UOMDict.Keys.Contains(prod.SUOM1.Value))
        //                        {
        //                            prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.SUOM1.Value].UOM, UpdatedBy = prod.Factor1 });
        //                            checkdto.UnitOfMeasure = UOMDict[prod.SUOM1.Value].UOM;
        //                        }
        //                    }
        //                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE21", null, "");
        //                    if (prod.SUOM2.HasValue)
        //                    {
        //                        if (UOMDict.ContainsKey(prod.SUOM2.Value))
        //                        //if (UOMDict.Keys.Contains(prod.SUOM2.Value))
        //                        {
        //                            prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.SUOM2.Value].UOM, UpdatedBy = prod.Factor2 });
        //                            checkdto.UnitOfMeasure = UOMDict[prod.SUOM2.Value].UOM;
        //                        }
        //                    }
        //                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE22", null, "");
        //                    if (prod.SUOM3.HasValue)
        //                    {
        //                        if (UOMDict.ContainsKey(prod.SUOM3.Value))
        //                        //if (UOMDict.Keys.Contains(prod.SUOM3.Value))
        //                        {
        //                            prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.SUOM3.Value].UOM, UpdatedBy = prod.Factor3 });
        //                            checkdto.UnitOfMeasure = UOMDict[prod.SUOM3.Value].UOM;
        //                        }
        //                    }
        //                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE23", null, "");
        //                    checkdto.ProductUOMList = prodUOMlist;
        //                }
        //            }
        //            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE24", null, "");
        //            checkList.Add(checkdto);
        //            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE25", null, "");
        //        }
        //    }
        //    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "TESTING", "STAGE26", null, "");
        //    return checkList;
        //}

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     08-Nov-2011   Kerry               QCCheckList Conversion Function
        //     22-Nov-2011   James               High performance search all function
        public static List<QCCheckListDTO> GetQCCheckListDTO(OrderLine.ListOrderLine orderlines)
        {
            List<QCCheckListDTO> checkList = new List<QCCheckListDTO>();

            var prodSupList = from orderline in orderlines
                              select new
                              {
                                  ProductSupplimentID = orderline.ProductSupplimentID,
                                  SubProductSupplimentID = orderline.SubProductSupplimentID
                              };

            var prodSupIDs = prodSupList.Select(x => x.ProductSupplimentID).Union(prodSupList.Select(x => x.SubProductSupplimentID)).Distinct();

            using (var DC = new WMSDatabaseDataContext())
            {
                var productSuppliments = DC.WMS_ProductSuppliments.Where(prodsup => prodSupIDs.Contains(prodsup.ProductSupplimentID));
                var prodDict = productSuppliments.ToDictionary(x => x.ProductSupplimentID, x => x);

                var UOM = prodDict.Values.Select(x => x.UOM).ToList();
                var UOM1 = prodDict.Values.Select(x => x.SUOM1).ToList();
                var UOM2 = prodDict.Values.Select(x => x.SUOM2).ToList();
                var UOM3 = prodDict.Values.Select(x => x.SUOM3).ToList();
                var UOMIDs = UOM.Union(UOM1).Union(UOM2).Union(UOM3).Distinct();
                var UOMs = DC.WMS_UnitOfMeasures.Where(uom => UOMIDs.Contains(uom.UOMID));
                var UOMDict = UOMs.ToDictionary(x => x.UOMID, x => x);

                var orderheaderIDs = orderlines.Select(x => x.OrderHeaderID).Distinct();
                var OrderHeaders = DC.WMS_OrderHeaders.Where(header => orderheaderIDs.Contains(header.OrderHeaderID));
                var OrderHeaderDict = OrderHeaders.ToDictionary(x => x.OrderHeaderID, x => x);

                foreach (var orderline in orderlines)
                {
                    QCCheckListDTO checkdto = new QCCheckListDTO();

                    checkdto.OrderLineID = orderline.OrderLineID;
                    checkdto.OrderHeaderID = orderline.OrderHeaderID;
                    checkdto.ShipNo = orderline.ShipNo;
                    checkdto.SubQuantity = orderline.SubQuantity;
                    checkdto.UserID = orderline.UpdatedBy;
                    checkdto.Date = orderline.UpdatedDate;
                    checkdto.LotNo = orderline.LotNo;
                    checkdto.BatchNo = orderline.BatchNo;
                    checkdto.QCQty = orderline.QCQty;
                    checkdto.LineInfo = orderline.LineInfo;
                    checkdto.ProductUOMList = new List<ProductUOM>();
                    checkdto.ProductSupplimentID = orderline.ProductSupplimentID;
                    checkdto.Quantity = orderline.Quantity;
                    checkdto.SubProductSupplimentID = orderline.SubProductSupplimentID;
                    checkdto.TransNo = string.Empty;
                    checkdto.ProductCode = string.Empty;
                    checkdto.ProductName = string.Empty;
                    checkdto.UnitOfMeasure = string.Empty;

                    if (orderline.OrderHeaderID != null)
                        if (OrderHeaderDict.ContainsKey(orderline.OrderHeaderID.Value))
                        //if (OrderHeaderDict.Keys.Contains(orderline.OrderHeaderID.Value))
                            checkdto.TransNo = OrderHeaderDict[orderline.OrderHeaderID.Value].OrderNo;

                    if (orderline.ProductSupplimentID != null)
                        if (prodDict.ContainsKey(orderline.ProductSupplimentID.Value))
                        //if (prodDict.Keys.Contains(orderline.ProductSupplimentID.Value))
                        {
                            var prod = prodDict[orderline.ProductSupplimentID.Value];

                            checkdto.ProductCode = prod.ProductID;
                            checkdto.ProductName = string.IsNullOrEmpty(prod.ProductDesc) ? "Not Available" : prod.ProductDesc.Trim();
                        }

                    if (orderline.SubProductSupplimentID != null)
                        if (prodDict.ContainsKey(orderline.SubProductSupplimentID.Value))
                        //if (prodDict.Keys.Contains(orderline.SubProductSupplimentID.Value))
                        {
                            var prod = prodDict[orderline.SubProductSupplimentID.Value];

                            checkdto.SubProductName = string.IsNullOrEmpty(prod.ProductDesc) ? "Not Available" : prod.ProductDesc.Trim();

                            var prodUOMlist = new List<ProductUOM>();

                            if (prod.UOM.HasValue)
                                if (UOMDict.ContainsKey(prod.UOM.Value))
                                //if (UOMDict.Keys.Contains(prod.UOM.Value))
                                {
                                    prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.UOM.Value].UOM, UpdatedBy = 1 });
                                    checkdto.UnitOfMeasure = UOMDict[prod.UOM.Value].UOM;
                                }

                            if (prod.SUOM1.HasValue)
                                if (UOMDict.ContainsKey(prod.SUOM1.Value))
                                //if (UOMDict.Keys.Contains(prod.SUOM1.Value))
                                {
                                    prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.SUOM1.Value].UOM, UpdatedBy = prod.Factor1 });
                                    checkdto.UnitOfMeasure = UOMDict[prod.SUOM1.Value].UOM;
                                }

                            if (prod.SUOM2.HasValue)
                                if (UOMDict.ContainsKey(prod.SUOM2.Value))
                                //if (UOMDict.Keys.Contains(prod.SUOM2.Value))
                                {
                                    prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.SUOM2.Value].UOM, UpdatedBy = prod.Factor2 });
                                    checkdto.UnitOfMeasure = UOMDict[prod.SUOM2.Value].UOM;
                                }

                            if (prod.SUOM3.HasValue)
                                if (UOMDict.ContainsKey(prod.SUOM3.Value))
                                //if (UOMDict.Keys.Contains(prod.SUOM3.Value))
                                {
                                    prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.SUOM3.Value].UOM, UpdatedBy = prod.Factor3 });
                                    checkdto.UnitOfMeasure = UOMDict[prod.SUOM3.Value].UOM;
                                }

                            checkdto.ProductUOMList = prodUOMlist;
                        }
                    checkList.Add(checkdto);
                }
            }
            return checkList;
        }
        //     End Revision

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     29-Dec-2011   Kerry               Outgoing / Unpack Putaway Search Conversion
        public static List<OutgoingPutawayModel> GetOutgoingPutawayModelList(Inventory.ListInventory invList)
        {
            List<OutgoingPutawayModel> outputList = new List<OutgoingPutawayModel>();

            var prodSupIDs = invList.Select(x => x.ProductSupplimentID);

            using (var DC = new WMSDatabaseDataContext())
            {
                var productSuppliments = from prod in DC.WMS_ProductSuppliments.Where(prodsup => prodSupIDs.Contains(prodsup.ProductSupplimentID)) select new 
                {
                    ProductSupplimentID = prod.ProductSupplimentID,
                    UOM = prod.UOM,
                    SUOM1 = prod.SUOM1,
                    SUOM2 = prod.SUOM2,
                    SUOM3 = prod.SUOM3,
                    ProductID = prod.ProductID,
                    ProductDesc = prod.ProductDesc,
                    Factor1 = prod.Factor1,
                    Factor2 = prod.Factor2,
                    Factor3 = prod.Factor3
                };
                var prodDict = productSuppliments.ToDictionary(x => x.ProductSupplimentID, x => x);

                var UOM = prodDict.Values.Select(x => x.UOM).ToList();
                var UOM1 = prodDict.Values.Select(x => x.SUOM1).ToList();
                var UOM2 = prodDict.Values.Select(x => x.SUOM2).ToList();
                var UOM3 = prodDict.Values.Select(x => x.SUOM3).ToList();
                var UOMIDs = UOM.Union(UOM1).Union(UOM2).Union(UOM3).Distinct();
                var UOMs = DC.WMS_UnitOfMeasures.Where(uom => UOMIDs.Contains(uom.UOMID));
                var UOMDict = UOMs.ToDictionary(x => x.UOMID, x => x);

                var orderlineIDs = invList.Select(x => x.OrderLineID).Distinct();
                var OrderLines = from line in DC.WMS_OrderLines.Where(orderline => orderlineIDs.Contains(orderline.OrderLineID)) select new { OrderHeaderID = line.OrderHeaderID, OrderLineID = line.OrderLineID };
                var OrderLineDict = OrderLines.ToDictionary(x => x.OrderLineID, x => x);

                var orderheaderIDs = OrderLines.Select(x => x.OrderHeaderID).Distinct().ToList();
                var OrderNos = from order in DC.WMS_OrderHeaders.Where(header => orderheaderIDs.Contains(header.OrderHeaderID)) select new { OrderHeaderID = order.OrderHeaderID, OrderNo = order.OrderNo };
                var OrderNosDict = OrderNos.ToDictionary(x => x.OrderHeaderID, x => x.OrderNo);

                var locationIDs = invList.Select(x => x.LocationID).Distinct();
                var Locations = from location in DC.WMS_Locations.Where(location => locationIDs.Contains(location.LocationID)) select new 
                {
                    LocationID = location.LocationID,
                    DefaultLookUpText = string.Format("{0}.{1:D2}.{2:D2}.{3:D2}",location.Zone,location.Aisle,location.Bay,location.Level)
                };
                var LocationDict = Locations.ToDictionary(x => x.LocationID, x => x);

                foreach (var inv in invList)
                {
                    OutgoingPutawayModel outputaway = new OutgoingPutawayModel();

                    outputaway.BatchNo = inv.BatchNo;
                    outputaway.DefaultLookUpText = inv.DefaultLookUpText;
                    outputaway.ExpiryDate = inv.ExpiryDate;
                    outputaway.LMID = inv.LMID;
                    outputaway.LotNo = inv.LotNo;
                    outputaway.OrderlineID = inv.OrderLineID;
                    outputaway.ProductSupplimentID = inv.ProductSupplimentID;
                    outputaway.ProductUOMList = new List<ProductUOM>();
                    outputaway.Quantity = inv.Quantity;
                    outputaway.UpdatedBy = inv.UpdatedBy;

                    if (inv.LocationID != null)
                        if (LocationDict.ContainsKey(inv.LocationID.Value))
                        //if (LocationDict.Keys.Contains(inv.LocationID.Value))
                            outputaway.LocationDefaultLookUpText = LocationDict[inv.LocationID.Value].DefaultLookUpText;

                    if(inv.OrderLineID != null)
                        if (OrderLineDict.ContainsKey(inv.OrderLineID.Value))
                        //if(OrderLineDict.Keys.Contains(inv.OrderLineID.Value))
                            outputaway.OrderNo = OrderNosDict[OrderLineDict[inv.OrderLineID.Value].OrderHeaderID.Value];

                    if(inv.ProductSupplimentID != null)
                    {
                        if (prodDict.ContainsKey(inv.ProductSupplimentID.Value))
                        //if(prodDict.Keys.Contains(inv.ProductSupplimentID.Value))
                        {
                            var prod = prodDict[inv.ProductSupplimentID.Value];

                            outputaway.ProductID = prod.ProductID;
                            outputaway.ProductDesc = prod.ProductDesc;

                            var prodUOMlist = new List<ProductUOM>();

                            if (prod.UOM.HasValue)
                                if (UOMDict.ContainsKey(prod.UOM.Value))
                                //if (UOMDict.Keys.Contains(prod.UOM.Value))
                                {
                                    prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.UOM.Value].UOM, UpdatedBy = 1 });
                                    outputaway.StorageUOM = prod.UOM.Value;
                                }

                            if (prod.SUOM1.HasValue)
                                if (UOMDict.ContainsKey(prod.SUOM1.Value))
                                //if (UOMDict.Keys.Contains(prod.SUOM1.Value))
                                {
                                    prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.SUOM1.Value].UOM, UpdatedBy = prod.Factor1 });
                                    outputaway.StorageUOM = prod.SUOM1.Value;
                                }

                            if (prod.SUOM2.HasValue)
                                if (UOMDict.ContainsKey(prod.SUOM2.Value))
                                //if (UOMDict.Keys.Contains(prod.SUOM2.Value))
                                {
                                    prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.SUOM2.Value].UOM, UpdatedBy = prod.Factor2 });
                                    outputaway.StorageUOM = prod.SUOM2.Value;
                                }

                            if (prod.SUOM3.HasValue)
                                if (UOMDict.ContainsKey(prod.SUOM3.Value))
                                //if (UOMDict.Keys.Contains(prod.SUOM3.Value))
                                {
                                    prodUOMlist.Add(new ProductUOM { DefaultLookUpText = UOMDict[prod.SUOM3.Value].UOM, UpdatedBy = prod.Factor3 });
                                    outputaway.StorageUOM = prod.SUOM3.Value;
                                }

                            outputaway.ProductUOMList = prodUOMlist;
                            outputaway.ProductUOMListLength = prodUOMlist.Count;
                        }
                    }
                    outputList.Add(outputaway);
                }
            }
            return outputList;
        }       
        //     End Revision

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     08-Nov-2011   Kerry               QCCheckList Conversion Function
        //     22-Nov-2011   James               High performance search all function
        public static List<OutgoingShipmentAmendModel> OutgoingShipmentAmend(List<OrderLine> orderlines)
        {
            var shipmentAmendList = new List<OutgoingShipmentAmendModel>();

            foreach (var orderline in orderlines)
            {
                var item = new OutgoingShipmentAmendModel();

                item.OrderHeaderID = orderline.OrderHeaderID;               
                item.ShipNo = orderline.ShipNo;
                item.OrderLineID = orderline.OrderLineID;
                item.SubProductSupplimentID = orderline.SubProductSupplimentID;
                item.SubProductName = orderline.ProductSupplimentBySubProductSupplimentID.ProductName;
                item.SubProductID = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                item.subQuantity = orderline.SubQuantity;

                OrderHeader orderheader = orderline.OrderHeaderByOrderHeaderID;
                if (orderheader != null)
                {
                    item.OrderNo = orderheader.OrderNo;
                    item.OrderDate = orderheader.OrderDate;
                    item.OrderStatus = orderheader.OrderStatusByStatus == null ? string.Empty : orderheader.OrderStatusByStatus.DefaultLookUpText;
                    item.ValidCountry = orderheader.ValidCountryByCountryCode == null ? string.Empty : orderheader.ValidCountryByCountryCode.DefaultLookUpText;
                    item.CourierName = orderheader.CourierByCourierID == null ? string.Empty : orderheader.CourierByCourierID.DefaultLookUpText;
                    item.ForwardOrderRef = orderheader.ForwardOrderRef;
                    item.CustomerReference = orderheader.CustomerReference;
                    item.OrderYear = orderheader.OrderYear;
                    item.OrderWeek = orderheader.OrderWeek;
                    item.SubOrderType = orderheader.SubOrderType;
                    item.WarehouseName = orderheader.WarehouseSupplimentByToWarehouseSupplimentID == null ? string.Empty : orderheader.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
                }

                shipmentAmendList.Add(item);
            }

            return shipmentAmendList;
        }
        //     End Revision
    }

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     13-May-2011   James               Outgoing\Packing & UpdateAWB
    /// <summary>
    /// Model object for Outgoing \ ShipNo Process \ Pack
    /// </summary>
    [Serializable]
    public class PackingModel
    {
        public string OrderHeaderID { get; set; }
        public string OrderLineID { get; set; }
        public string OrderNo { get; set; }
        public string ShipNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string SubProductSupplimentID { get; set; }
        public string ProductSupplimentByProductSupplimentID {get;set;}
        public string ProductSupplimentBySubProductSupplimentID { get; set; }
        public int SubQuantity { get; set; }
        public string ProductSupplimentID { get; set; }
        public string UOM { get; set; }
        public string Status { get; set; }
        public string Country { get; set; }
        public string IRID { get; set; }
        public string Year { get; set; }
        public string Week { get; set; }
        public string Courier { get; set; }
        public string SubOrderType { get; set; }
        public string WarehouseSuppliment { get; set; }
        public int? IsCusKit { get; set; }
        public int PutAwayQuantity { get; set; }
        public decimal ItemNoOfPO { get; set; }

    }
    /// <summary>
    /// Model object for Outgoing \ Update AWB
    /// </summary>
    [Serializable]
    public class UpdateAWBModel 
    {
        public string OrderHeaderID { get; set; }
        public string OrderNo { get; set; }
        public string ShipNo { get; set; }
        public string OrderLineID { get; set; }
        public DateTime OrderDate { get; set; }
        public string SubProductSupplimentID { get; set; }
        public string ProductName { get; set; }
        public string ProductID { get; set; }
        public string Status { get; set; }
        public string Country { get; set; }
        public string IRID { get; set; }
        public string Year { get; set; }
        public string Week { get; set; }
        public string Courier { get; set; }
        public string SubOrderType { get; set; }
        public string WarehouseSuppliment { get; set; }
        public int? IsCusKit { get; set; }
    }
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     13-May-2011   Kerry               Outgoing\Confirm Shipment
    /// <summary>
    /// Model object for Outgoing \ Confirm
    /// </summary>
    [Serializable]
    public class ConfirmModel 
    {
        public string OrderHeaderID { get; set; }
        public string OrderNo { get; set; }
        public string ShipNo { get; set; }
        public string OrderLineID { get; set; }
        public DateTime OrderDate { get; set; }
        public string SubProductSupplimentID { get; set; }
        public string ProductName { get; set; }
        public string ProductID { get; set; }
        public int SubQuantity { get; set; }
        public string Status { get; set; }
        public string Country { get; set; }
        public string Courier { get; set; }
        public string ForwardOrderRef { get; set; }
        public string CustomerReference { get; set; }
        public string Year { get; set; }
        public string Week { get; set; }
        public int? IsCusKit { get; set; }
    }
    //     End Revisions -------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     24-May-2011   James               ST \Update AWB \Search
    public class STUpdateAWBModel
    {
        public string OrderHeaderID { get; set; }
        public string OrderNo { get; set; }
        public string ShipNo { get; set; }
        public string OrderLineID { get; set; }
        public DateTime OrderDate { get; set; }
        public string SubProductSupplimentID { get; set; }
        public string ProductName { get; set; }
        public string ProductID { get; set; }
        public string Status { get; set; }
        public string Country { get; set; }
        public string IRID { get; set; }
        public string Year { get; set; }
        public string Week { get; set; }
        public string Courier { get; set; }
        public string SubOrderType { get; set; }
        public string WarehouseSuppliment { get; set; }
        public int? IsCusKit { get; set; }
        public bool IsBOM { get; set; }
    }
    //     End Revisions -------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     30-May-2011   James               ST \Unpack & Putaway \ Product ID, Product Suppliment, Product Desc
    //     8-July-2011   James               Change STPutawayModel, add ProductSupplimentID, change UnitofUOM to UOM, add UOM model
    public class ProductSuppliments
    {
        public long ProductSupplimentID { get; set; }
        public string ProductDesc { get; set; }
        public string ProductID { get; set; }
    }
    public class STUnpackModel
    {
        public string OrderHeaderID { get; set; }
        public string OrderNo { get; set; }
        public string ShipNo { get; set; }
        public string OrderLineID { get; set; }
        public DateTime OrderDate { get; set; }
        public string SubProductSupplimentID { get; set; }
        public string ProductName { get; set; }
        public string ProductID { get; set; }
        public int SubQuantity { get; set; }
        public string Status { get; set; }
        public string StatusText { get; set; }
        public string Country { get; set; }
        public string IRID { get; set; }
        public string Year { get; set; }
        public string Week { get; set; }
        public string Courier { get; set; }
        public string SubOrderType { get; set; }
        public string ForwardOrderRef { get; set; }
        public string WarehouseSuppliment { get; set; }
        //public bool IsBOM { get; set; }
    }

    public class STPutawayModel
    {
        public string LMID { get; set; }
        public string ProductID { get; set; }
        public string ProductDesc { get; set; }
        public long? OrderlineID { get; set; }
        public int? Quantity { get; set; }
        public int? ProductUOMListLength { get; set; }
        public int? StorageUOM { get; set; }
        public int? UpdatedBy { get; set; }
        public string DefaultLookUpText { get; set; }
        public string LocationDefaultLookUpText { get; set; }
        public string BatchNo { get; set; }
        public string OrderNo { get; set; }
        public string LotNo { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public List<UOM> ProductUOMList { get; set; }
        public long? ProductSupplimentID { get; set; }
    }
    public class UOM
    {
        public string DefaultLookUpText { get; set; }
        public int? UpdatedBy { get; set; }
    }

    //Added for the returned value of Outgoing\UnpackPutaway. By Steven on 14-Sep-2011
    public class OutgoingPutawayModel
    {
        public string LMID { get; set; }
        public string ProductID { get; set; }
        public string ProductDesc { get; set; }
        public long? OrderlineID { get; set; }
        public int? Quantity { get; set; }
        public int? ProductUOMListLength { get; set; }
        public int? StorageUOM { get; set; }
        public int? UpdatedBy { get; set; }
        public string DefaultLookUpText { get; set; }
        public string LocationDefaultLookUpText { get; set; }
        public string BatchNo { get; set; }
        public string OrderNo { get; set; }
        public string LotNo { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public List<ProductUOM> ProductUOMList { get; set; }
        public long? ProductSupplimentID { get; set; }
    }


    public class PutawayInventory
    {
        public string ProductDesc { get; set; }
        public string ProductID { get; set; }
        public int? Quantity {get;set;}
        public string StorageType {get;set;}
        public string LocationID {get;set;}
        public string LotNo { get; set; }
        public string BatchNo { get; set; }
    }
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     24-May-2011   Kerry               ST \Packing  \Search
    [Serializable]
    public class STPackingModel
    {
        public string OrderHeaderID { get; set; }
        public string OrderLineID { get; set; }
        public string OrderNo { get; set; }
        public decimal? ShipNo { get; set; }
        public long? SubProductSupplimentID { get; set; }
        public string Product { get; set; }
        public int? SubQuantity { get; set; }
        public string ProductSupplimentID { get; set; }
        public string ComboProd { get; set; }
        public int? PutAwayQuantity { get; set; }
        public string UOM { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public string Country { get; set; }
        public string IRID { get; set; }
        public int? Year { get; set; }
        public int? Week { get; set; }
        public string SubOrderType { get; set; }
        public string WarehouseSuppliment { get; set; }
        public int? IsCusKit { get; set; }
        //public string Courier { get; set; }
    }
    //     End Revision--------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     1-June-2011   Steven              ST \ PickPackedShipments \GetDataFromWebService
    public class STPickPackedShipmentsModel
    {
        public long? OrderHeaderID { get; set; }
        public string OrderNo { get; set; }
        public int? OrderTypeID { get; set; }
        public decimal? ShipNo { get; set; }
        public long? OrderLineID { get; set; }
        public DateTime OrderDate { get; set; }
        public long? SubProductSupplimentID { get; set; }
        public string ProductName { get; set; }
        public string ProductID { get; set; }
        public int? SubQuantity { get; set; }
        public string Status { get; set; }
        public string Country { get; set; }
        public int? Year { get; set; }
        public int? Week { get; set; }
        public string IRID { get; set; }    //OrderHeaderByOrderHeaderID.CustomerReference
        public string Courier { get; set; }
        public string ForwardOrderRef { get; set; }
        public int? SubOrderType { get; set; }
        public string WarehouseSuppliment { get; set; }
        public int? isCusKit { get; set; }
    }
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     01-Jun-2011   Kerry               Stock Transfer \ ConfirmShipment
    [Serializable]
    public class STConfirmShipmentModel
    {
        public string OrderHeaderID { get; set; }
        public string OrderLineID { get; set; }
        public string OrderNo { get; set; }
        public string ShipNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string SubProductSupplimentID { get; set; }
        public string ProductName { get; set; }
        public string ProductID { get; set; }
        public int SubQuantity { get; set; }
        public string Status { get; set; }
        public string Country { get; set; }
        public string Courier { get; set; }
        public string ForwardOrderRef { get; set; }
        public string IRID { get; set; }
        public string Year { get; set; }
        public string Week { get; set; }
        public string SubOrderType { get; set; }
        public int? IsCusKit { get; set; }
        public string WarehouseSuppliment { get; set; }
    }
    //    End Revision-------------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     8-June-2011   James               Order Processing \ Cancel Shipment
    public class OrderProcessCancelModel
    {
        public string OrderNoFromWS { get; set; }
        public int OrderIndex { get; set; }
        public long? ProdMainProductSupplimentID { get; set; }
        public long? ProdSubProductSupplimentID { get; set; }
        public int Qty { get; set; }
        public int ItemNo { get; set; }
        public int? StorageUOM { get; set; }
        public int? Year { get; set; }
        public int? Week { get; set; }
        public long? ShipNo { get; set; }
        public string Address { get; set; }
        public string CountryCode { get; set; }
        public string IRID { get; set; }
    }
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     7-July-2011   Kerry               Quality Control \ Putaway
    public class QualityControlPutawayModel 
    {
        public string OrderLineID { get; set; }
        public long? ProductSupplimentID { get; set; }
        public string Product { get; set; }
        public long? SubProductSupplimentID { get; set; }
        public string SubProduct { get; set; }
        public int Quantity { get; set; }
        public int SubQuantity { get; set; }
        public int PutAwayQuantity { get; set; }
        public int ProductUOMListLength { get; set; }
        public string StorageUOM { get; set; }
        public string DefaultLookUpText { get; set; }
        public string UpdateBy{get;set;}
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
        public string Description { get; set; }
        public string ShipNo { get; set; }
        public List<UnitOfMeasure> UOMList { get; set; }
    }
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     11-July-2011   Kerry               Quality Control \ Putaway
    public class QCUnloadModel 
    {
        public string OrderLineID { get; set; }
        public string ProductID { get; set; }
        public string Product { get; set; }
        public int SubQuantity { get; set; }
        public long SubProductSupplimentID { get; set; }
        public List<UnitOfMeasure> ProductUOMList { get; set; }
    }

    public class QCUnloadUOMModel
    {
        public string UpdatedBy{get;set;}
        public string UomDefaultLookUp{get;set;}
    }
    //     End Revisions -------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     2-Aug-2011    James               Kitting
    public class KittingComponentModel
    {
        public long? ProductID { get; set; }
        public string ComponentProductID { get; set; }
        public string AssemblyProductID { get; set; }
        public string ComponentProductName { get; set; }
        public string AssemblyProductName { get; set; }
        public long? ProductSupplimentID { get; set; }
        public int? Qty { get; set; }
        public int? RootQty { get; set; }
        public int? Level { get; set; }
        public int? AvailableQuantity { get; set; }
        public decimal? PossibleKitting { get; set; }
    }
    [Serializable]
    public class KittingModel
    {
        public string DefaultLookUpText { get; set; }
        public int? Qty { get; set; }
        public long? ProductID { get; set; }
        public List<KittingComponentModel> SubProductList { get; set; }
    }

    public class PrintLMIDModel
    {
        public string ProductName { get; set; }
        public string ProductID { get; set; }
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
        public int? ReservedQuantity { get; set; }
        public int? Quantity { get; set; }
        public string Location { get; set; }
        public string StorageType { get; set; }
        public string OrderNo { get; set; }
        public UnitOfMeasure[] ProductUOMList { get; set; }
    }
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     31-Aug-2011   Steven              Inventory \ FinishedProductStats
    public class FinishedProductStatsModel
    {
        public long ProductSupplimentID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public int NonReservedQty { get; set; }
        public int UnloadedQty { get; set; }
        public int QCZoneQty { get; set; }
        public int OutgoingQty { get; set; }
        public decimal? Price2 { get; set; }
        public decimal? Price3 { get; set; }
        public decimal? Price4 { get; set; }
        public decimal? Price5 { get; set; }
        public bool? Status { get; set; }
    }
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     29-Sep-2011   James               Packing Label Page model
    public class PackingLabelModel
    {
        public decimal ShipNo { get; set; }
        public string OrderNo { get; set; }
        public long OrderHeaderID { get; set; }
        public bool IsBOM { get; set; }
        public string Summary { get; set; }
        public string IRID { get; set; }
    }
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     1-Nov-2011     Kerry               Class for Outing\ManualPick
    [Serializable]
    public struct ManualPickDTO
    {
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public long? ProductSupplimentID { get; set; }
        public string Location { get; set; }
        public long? LocationID { get; set; }
        public int? AvailableQuantity { get; set; }
        public int? PickQuantity { get; set; }
        public string UnitOfMeasure { get; set; }
        public string LMID { get; set; }
    }
    //    End Revesions----------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     8-Nov-2011    Kerry               QCCheckList Conversion Model
    [Serializable]
    public class QCCheckListDTO
    {
        public long OrderLineID { get; set; }
        public long? OrderHeaderID { get; set; }
        public decimal? ShipNo { get; set; }
        public string TransNo { get; set; }
        public string ProductCode { get; set; }
        public long? ProductSupplimentID { get; set; }
        public string ProductName { get; set; }
        public int? Quantity { get; set; }
        public long? SubProductSupplimentID { get; set; }
        public string SubProductName { get; set; }
        public int? SubQuantity { get; set; }
        public int? UserID { get; set; }
        public DateTime? Date { get; set; }
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
        public int? QCQty { get; set; }
        public string UnitOfMeasure { get; set; }
        public string LineInfo { get; set; }
        public List<ProductUOM> ProductUOMList { get; set; }
    }

    public struct ProductUOM
    {
        public string DefaultLookUpText { get; set; }
        public int? UpdatedBy { get; set; }
    }
    //     End Revisions -------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     24-Nov-2011   Steven              Outgoing \ ShipmentAmendN
    public class OutgoingShipmentAmendModel
    {
        public long? OrderHeaderID { get; set; }
        public string OrderNo { get; set; }
        public decimal? ShipNo { get; set; }
        public long OrderLineID { get; set; }
        public DateTime? OrderDate { get; set; }
        public long? SubProductSupplimentID { get; set; }
        public string SubProductName { get; set; }
        public string SubProductID { get; set; }
        public int? subQuantity { get; set; }
        public string OrderStatus { get; set; }
        public string ValidCountry { get; set; }
        public string CourierName { get; set; }
        public string ForwardOrderRef { get; set; }
        public string CustomerReference { get; set; }
        public short? OrderYear { get; set; }
        public short? OrderWeek { get; set; }
        public int? SubOrderType { get; set; }
        public string WarehouseName { get; set; }
    }
    //     End Revisions -------------------------------------------------------------
}
