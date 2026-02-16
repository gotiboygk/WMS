//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Friday October 31, 2008  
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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QI.BLL.WMS
{
    public partial class OrderLine : BaseWMS
    {
        #region ListOrderLine custom collection
        public partial class ListOrderLine : List<OrderLine>
        {
            public ListOrderLine() { }
        }

        public static ListOrderLine converter(OrderLine[] objects)
        {
            ListOrderLine list = new ListOrderLine();
            foreach (OrderLine obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }

        #endregion

        #region constructors
        public OrderLine()
        {
        }

        public OrderLine(Int64 orderLineID, Int64? orderHeaderID, Int64? productSupplimentID, Int64? subProductSupplimentID, int? quantity, int? subQuantity, int? putAwayQuantity, int? sUOM, string batchNo, string lineInfo, string status, int? updatedBy, DateTime? updatedDate, Int64? parentID, string remarks, decimal? shipNo, int? qCQty, string lotNo, string description, string lMID, string lMID1, decimal? PONo, decimal? ItemNoOfPO, string isDelete, string ItemCat, string AccCategory, string StorageLoc, string SerialNum)
        {
            this.OrderLineID = orderLineID;
            this.OrderHeaderID = orderHeaderID;
            this.ProductSupplimentID = productSupplimentID;
            this.SubProductSupplimentID = subProductSupplimentID;
            this.Quantity = quantity;
            this.SubQuantity = subQuantity;
            this.PutAwayQuantity = putAwayQuantity;
            this.SUOM = sUOM;
            this.BatchNo = batchNo;
            this.LineInfo = lineInfo;
            this.Status = status;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.ParentID = parentID;
            this.Remarks = remarks;
            this.ShipNo = shipNo;
            this.QCQty = qCQty;
            this.LotNo = lotNo;
            this.Description = description;
            this.LMID = lMID;
            this.LMID1 = lMID1;
            this.PONo = PONo;
            this.ItemNoOfPO = ItemNoOfPO;
            this.IsDelete = isDelete;
            this.ItemCat = ItemCat;
            this.AccCategory = AccCategory;
            this.StorageLoc = StorageLoc;
            this.SerialNum = SerialNum;
        }

        public OrderLine Clone()
        {
            OrderLine newOrderLine = new OrderLine(
                this.OrderLineID,
                this.OrderHeaderID,
                this.ProductSupplimentID,
                this.SubProductSupplimentID,
                this.Quantity,
                this.SubQuantity,
                this.PutAwayQuantity,
                this.SUOM,
                this.BatchNo,
                this.LineInfo,
                this.Status,
                this.UpdatedBy,
                this.UpdatedDate,
                this.ParentID,
                this.Remarks,
                this.ShipNo,
                this.QCQty,
                this.LotNo,
                this.Description,
                this.LMID,
                this.LMID1,
                this.PONo,
                this.ItemNoOfPO,
                this.IsDelete,
                this.ItemCat,
                this.AccCategory,
                this.StorageLoc, this.SerialNum);
            return newOrderLine;
        }
        #endregion

        #region Property for display only, will not use for busines logic

        public string CompanyName { get; set; }

        public string OrderNoFromWS { get; set; }

        #endregion

        #region Orderlines

        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>

        public static DataSet GetOrderLinesForQCPick(string status, long warehouseSupplimentID)
        {
            return WMSServiceProxy.GetOrderLinesForQCPicking(status, warehouseSupplimentID);
        }

        public static OrderLine.ListOrderLine GetOrderLines(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLines(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetOrderLinesCount()
        {
            return WMSServiceProxy.GetOrderLinesCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all OrderLine by OrderHeaderID
        /// </summary>        
        public static OrderLine.ListOrderLine GetOrderLinesOrderHeaderID(Int64 orderHeaderID)
        {
            return GetOrderLinesOrderHeaderID(orderHeaderID, "", 0, MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by OrderHeaderID
        /// </summary>        
        public static OrderLine.ListOrderLine GetOrderLinesOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLinesOrderHeaderID(orderHeaderID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetOrderLinesOrderHeaderIDCount(Int64 orderHeaderID)
        {
            return WMSServiceProxy.GetOrderLinesOrderHeaderIDCount(orderHeaderID);
        }

        public static OrderLine.ListOrderLine GetOrderLinesOrderHeaderIDIgnoreCancel(Int64 orderHeaderID)
        {
            return GetOrderLinesOrderHeaderIDIgnoreCancel(orderHeaderID, "", 0, MAXROWS);
        }
        public static OrderLine.ListOrderLine GetOrderLinesOrderHeaderIDIgnoreCancel(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLinesOrderHeaderIDIgnoreCancel(orderHeaderID, sortExpression, startRowIndex, maximumRows));
        }
        public static int GetOrderLinesOrderHeaderIDIgnoreCancelCount(Int64 orderHeaderID)
        {
            return WMSServiceProxy.GetOrderLinesOrderHeaderIDIgnoreCancelCount(orderHeaderID);
        }
        /// <summary>
        ///  Returns a collection with all OrderLine by UpdatedBy
        /// </summary>

        public static OrderLine.ListOrderLine GetOrderLinesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLinesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetOrderLinesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetOrderLinesUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by ProductSupplimentID
        /// </summary>

        public static OrderLine.ListOrderLine GetOrderLinesProductSupplimentID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLinesProductSupplimentID(productSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetOrderLinesProductSupplimentIDCount(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetOrderLinesProductSupplimentIDCount(productSupplimentID);
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by SUOM
        /// </summary>

        public static OrderLine.ListOrderLine GetOrderLinesSUOM(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLinesSUOM(uOMID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetOrderLinesSUOMCount(int uOMID)
        {
            return WMSServiceProxy.GetOrderLinesSUOMCount(uOMID);
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by ParentID
        /// </summary>        
        public static OrderLine.ListOrderLine GetOrderLinesParentID(Int64 orderLineID)
        {
            return GetOrderLinesParentID(orderLineID, "", 0, MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by ParentID
        /// </summary>        
        public static OrderLine.ListOrderLine GetOrderLinesParentID(Int64 orderLineID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLinesParentID(orderLineID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetOrderLinesParentIDCount(Int64 orderLineID)
        {
            return WMSServiceProxy.GetOrderLinesParentIDCount(orderLineID);
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by SubProductSupplimentID
        /// </summary>

        public static OrderLine.ListOrderLine GetOrderLinesSubProductSupplimentID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLinesSubProductSupplimentID(productSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetOrderLinesSubProductSupplimentIDCount(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetOrderLinesSubProductSupplimentIDCount(productSupplimentID);
        }

        #endregion


        /// <summary>
        /// Returns an object of OrderLine filtered by id
        /// </summary>

        public static OrderLine GetOrderLineByID(Int64 orderLineID)
        {
            return WMSServiceProxy.GetOrderLineByID(orderLineID);
        }

        public static bool getEnableSerialNum(string productid)
        {
            return WMSServiceProxy.getEnableSerialNum(productid);
        }
        public static long GetOrderLineID(long orderheaderid, decimal ItemNoOfPO)
        {
            long? orderlineid;
            long orderlineid1;
            orderlineid = WMSServiceProxy.getOrderLineID(orderheaderid, ItemNoOfPO);
            if (orderlineid == null)
                orderlineid1 = 0;
            else
                orderlineid1 = (long)orderlineid;

            return orderlineid1;
        }

        public static long GetOrderLineIDByPONo(string PONo, decimal ItemNoOfPO)
        {
            long? orderlineid;
            long orderlineid1;
            orderlineid = WMSServiceProxy.GetOrderLineIDByPONo(PONo, ItemNoOfPO);
            if (orderlineid == null)
                orderlineid1 = 0;
            else
                orderlineid1 = (long)orderlineid;

            return orderlineid1;
        }

        /// <summary>
        /// Insert a OrderLine
        /// </summary>
        public static int InsertOrderLine(Int64? orderHeaderID, Int64? productSupplimentID, Int64? subProductSupplimentID, int? quantity, int? subQuantity, int? putAwayQuantity, int? sUOM, string batchNo, string lineInfo, string status, int? updatedBy, DateTime? updatedDate, Int64? parentID, string remarks, decimal? shipNo, int? qCQty, string lotNo, string description, string lMID, string lMID1, decimal? PONo, decimal? ItemNoOfPO, string isDelete, string ItemCat, string AccCategory, string StorageLoc, string SerialNum, int isChgProd, int isCusKit)
        {
            return WMSServiceProxy.InsertOrderLine(orderHeaderID, productSupplimentID, subProductSupplimentID, quantity, subQuantity, putAwayQuantity, sUOM, batchNo, lineInfo, status, updatedBy, updatedDate, parentID, remarks, shipNo, qCQty, lotNo, description, lMID, lMID1, PONo, ItemNoOfPO, isDelete, ItemCat, AccCategory, StorageLoc, SerialNum, isChgProd, isCusKit);
        }
        public static int InsertOrderLine(Int64? orderHeaderID, Int64? productSupplimentID, Int64? subProductSupplimentID, int? quantity, int? subQuantity, int? putAwayQuantity, int? sUOM, string batchNo, string lineInfo, string status, int? updatedBy, DateTime? updatedDate, Int64? parentID, string remarks, decimal? shipNo, int? qCQty, string lotNo, string description, string lMID, string lMID1, decimal? PONo, decimal? ItemNoOfPO, string isDelete, string ItemCat, string AccCategory, string StorageLoc, string SerialNum)
        {
            return WMSServiceProxy.InsertOrderLine(orderHeaderID, productSupplimentID, subProductSupplimentID, quantity, subQuantity, putAwayQuantity, sUOM, batchNo, lineInfo, status, updatedBy, updatedDate, parentID, remarks, shipNo, qCQty, lotNo, description, lMID, lMID1, PONo, ItemNoOfPO, isDelete, ItemCat, AccCategory, StorageLoc, SerialNum, 0, 0);
        }
        public static int InsertOrderLine(Int64? orderHeaderID, Int64? productSupplimentID, Int64? subProductSupplimentID, int? quantity, int? subQuantity, int? putAwayQuantity, int? sUOM, string batchNo, string lineInfo, string status, int? updatedBy, DateTime? updatedDate, Int64? parentID, string remarks, decimal? shipNo, int? qCQty, string lotNo, string description, string lMID, string lMID1, decimal? PONo, decimal? ItemNoOfPO, string isDelete, string ItemCat, string AccCategory, string StorageLoc)
        {
            return WMSServiceProxy.InsertOrderLine(orderHeaderID, productSupplimentID, subProductSupplimentID, quantity, subQuantity, putAwayQuantity, sUOM, batchNo, lineInfo, status, updatedBy, updatedDate, parentID, remarks, shipNo, qCQty, lotNo, description, lMID, lMID1, PONo, ItemNoOfPO, isDelete, ItemCat, AccCategory, StorageLoc, null, 0, 0);
        }
        public static int InsertOrderLine(Int64? orderHeaderID, Int64? productSupplimentID, Int64? subProductSupplimentID, int? quantity, int? subQuantity, int? putAwayQuantity, int? sUOM, string batchNo, string lineInfo, string status, int? updatedBy, DateTime? updatedDate, Int64? parentID, string remarks, decimal? shipNo, int? qCQty, string lotNo, string description, string lMID, string lMID1)
        {
            return WMSServiceProxy.InsertOrderLine(orderHeaderID, productSupplimentID, subProductSupplimentID, quantity, subQuantity, putAwayQuantity, sUOM, batchNo, lineInfo, status, updatedBy, updatedDate, parentID, remarks, shipNo, qCQty, lotNo, description, lMID, lMID1, null, null, null, null, null, null, null, 0, 0);
        }


        /// <summary>
        /// Update a OrderLine
        /// </summary>

        public static bool UpdateOrderLine(OrderLine wMS_OrderLine)
        {
            return WMSServiceProxy.UpdateOrderLine(wMS_OrderLine);
        }

        public static bool DeleteOrderLineItems(long OrderLineID, int? UpdUser)
        {
            return WMSServiceProxy.DeleteOrderLineItems(OrderLineID, UpdUser);
        }

        /// <summary>
        /// Delete a OrderLine
        /// </summary>

        public static bool DeleteOrderLine(Int64 orderLineID)
        {
            return WMSServiceProxy.DeleteOrderLine(orderLineID);
        }
        // added by raymond chiu on 2010-04-08
        public static OrderLine.ListOrderLine GetOrderLineBatchNoByProduct(Int32 productSupplimentID, DateTime datefrom, DateTime dateto)
        {
            return converter(WMSServiceProxy.GetOrderLineBatchNoByProduct(productSupplimentID, datefrom, dateto));
        }

        public static OrderLine.ListOrderLine GetOrderLineBatchNoByShipNo(Int32 ShipNo)
        {
            return converter(WMSServiceProxy.GetOrderLineBatchNoByShipNo(ShipNo));
        }

        public static OrderLine.ListOrderLine GetOrderLineBatchNoByBatchNo(string BatchNo)
        {
            return converter(WMSServiceProxy.GetOrderLineBatchNoByBatchNo(BatchNo));
        }
        //---------------------------------------------------------
        #region custom methods

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetReceivedOrderLinesQty(Int64 orderLineID)
        {
            return WMSServiceProxy.GetReceivedOrderLinesQty(orderLineID);
        }

        /// <summary>
        /// Returns an object of OrderLine filtered by Passed in Variables
        /// </summary>

        public static OrderLine GetOrderLineByShipNo(decimal ShipNo, Int64? ProductSupplementID, Int32 orderTypeID, Byte? statusID, Int64 warehouseSupplimentID)
        {
            return WMSServiceProxy.GetOrderLineByShipNo(ShipNo, ProductSupplementID, orderTypeID, statusID, warehouseSupplimentID);
        }

        //Added by Greg Reyes to accomodate IRID in Searching Ship Nos in Incoming>Return Shipment
        public static OrderLine GetOrderLineByShipNo(decimal ShipNo, Int64? ProductSupplementID, Int32 orderTypeID, Byte? statusID, string iRID, Int64 warehouseSupplimentID)
        {
            return WMSServiceProxy.GetOrderLineByShipNoiRID(ShipNo, ProductSupplementID, orderTypeID, statusID, iRID, warehouseSupplimentID);
        }

        public static DataSet GetOrderLineByiRID(Int32 orderTypeID, Byte? statusID, string iRID, Int64 warehouseSupplimentID)
        {
            return WMSServiceProxy.GetOrderLineByiRID(orderTypeID, statusID, iRID, warehouseSupplimentID);
        }

        public static OrderLine GetOrderLineByShipNo(decimal ShipNo, Int64? ProductSupplementID, Int32 orderTypeID, Byte? statusID, Int64 warehouseSupplimentID, string type)
        {
            return WMSServiceProxy.GetOrderLineByShipNoIgnoreCancel(ShipNo, ProductSupplementID, orderTypeID, statusID, warehouseSupplimentID, type);
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>

        public static bool UpdateOrderLine(Int64 orderLineID, string status, int updatedBy, DateTime updatedDate)
        {
            return WMSServiceProxy.UpdateOrderLineStatus(orderLineID, status, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>

        public static bool UpdateOrderLine(Int64 orderLineID, string lineInfo, string status, int updatedBy, DateTime updatedDate)
        {
            return WMSServiceProxy.UpdateOrderLineLineinfoStatus(orderLineID, lineInfo, status, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>

        public static bool UpdateOrderLine(Int64 orderLineID, int putAwayQuantity, int updatedBy, DateTime updatedDate)
        {
            return WMSServiceProxy.UpdateOrderLinePutaway(orderLineID, putAwayQuantity, updatedBy, updatedDate);
        }

        public static bool UpdateOrderLineLMID(Int64 orderID, string LMID)
        {
            return WMSServiceProxy.UpdateOrderLineLMID(orderID, LMID);
        }

        /// <summary>
        /// Inserts OrderHeader if not exist and  OrderLine
        /// </summary>
        /// <param name="OrderNo"></param>
        /// <param name="OrderDate"></param>
        /// <param name="ProductSupplID">Enter UserID</param>
        /// <param name="SubProductSupplID"></param>
        /// <param name="Quantity"></param>
        /// <param name="SubQuantity"></param>
        /// <param name="PutAwayQty"></param>
        /// <param name="SUOM"></param>
        /// <param name="OrderlineStatus"></param>
        /// <param name="ShipNo"></param>
        /// <param name="WarehouseID"></param>
        /// <param name="OrderYear"></param>
        /// <param name="OrderWeek"></param>
        /// <param name="SubOrderType"></param>
        /// <param name="CountryCode"></param>
        /// <param name="IRID"></param>
        /// <param name="Remarks"></param>
        /// <param name="LMID"></param>
        /// <param name="statusID"></param>
        /// <param name="batchNo"></param>
        /// <param name="lotNo"></param>
        /// <param name="CourierID"></param>
        /// <returns></returns>

        public static bool InsertQNDBSO2WMS(string OrderNo, DateTime OrderDate, long? ProductSupplID, long? SubProductSupplID, int? Quantity, int? SubQuantity, int? PutAwayQty, int? SUOM, string OrderlineStatus, decimal? ShipNo, long? WarehouseID, short? OrderYear, short? OrderWeek, int? SubOrderType, string CountryCode, string IRID, string Remarks, string LMID, byte? statusID, string batchNo, string lotNo, string CourierID, string serialnum)
        {
            return WMSServiceProxy.InsertQNDBSO2WMS(OrderNo, OrderDate.Date, ProductSupplID, SubProductSupplID, Quantity, SubQuantity, PutAwayQty, SUOM, OrderlineStatus, ShipNo, WarehouseID, OrderYear, OrderWeek, SubOrderType, CountryCode, IRID, Remarks, LMID, statusID, batchNo, lotNo, CourierID, serialnum);
        }

        // added by raymond chiu on 2010-03-15 for SAP Integration
        public static int InsertSAP_GoodsIssue_Return(string Movement_Type, Int64? SONo, Int64? OrderHeaderID
            , Int64? OrderLineID, Int64? MaterialNo, string MaterialDesc, Int64? ProductSupplimentID, Int64? Quantity
            , string StorageLoc)
        {
            int ret = WMSServiceProxy.InsertSAP_GoodsIssue_Return(Movement_Type, SONo, OrderHeaderID
                , OrderLineID, MaterialNo, MaterialDesc, ProductSupplimentID, Quantity, StorageLoc);

            return ret;
        }
        // added by raymond chiu on 2010-03-02 for SAP Integration
        public static int InsertSAP_GoodsIssue_NormalSO(string Movement_Type, Int64? SONo, Int64? OrderHeaderID
            , Int64? OrderLineID, Int64? MaterialNo, string MaterialDesc, Int64? ProductSupplimentID, Int64? Quantity
            , string StorageLoc)
        {
            int ret = WMSServiceProxy.InsertSAP_GoodsIssue_NormalSO(Movement_Type, SONo, OrderHeaderID
                , OrderLineID, MaterialNo, MaterialDesc, ProductSupplimentID, Quantity, StorageLoc);

            return ret;
        }

        public static int UpdateSAP_GoodsIssue_NormalSO(string AWBNo, string Remarks, Int64 OrderLineID)
        {
            int ret = WMSServiceProxy.UpdateSAP_GoodsIssue_NormalSO(AWBNo, Remarks, OrderLineID);

            return ret;
        }
        public static int InsertSAP_ReverseGoodsIssue(Int64 OrderHeaderID, Int64 OrderLineID)
        {
            int ret = WMSServiceProxy.InsertSAP_ReverseGoodsIssue(OrderHeaderID, OrderLineID);

            return ret;
        }


        // added by raymond chiu on 2010-02-23 for SAP Integration
        public static int InsertSAP_GoodsReceive_SubConIssue(string Movement_Type,
         Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? ComponentCode, Int64? SubProductSupplimentID,
         Int32? ItemNoOfPO, int? Quantity, string StorageLoc, string DocNo)
        {
            return WMSServiceProxy.InsertSAP_GoodsReceive_SubConIssue(Movement_Type, PONo, OrderheaderID, OrderlineID, ComponentCode, SubProductSupplimentID,
             ItemNoOfPO, Quantity, StorageLoc, DocNo);
        }
        public static int InsertSAP_GoodsReceive_SubContractPO(string Movement_Type, string Movement_Code, string Movement_Doc,
        Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? FGMaterialCode, Int64? ProductSupplimentID,
        Int32? ItemNoOfPO, int? Quantity, string StorageLoc, Int64? ComponentCode, Int64? SubProductSupplimentID, string DocNo)
        {
            return WMSServiceProxy.InsertSAP_GoodsReceive_SubContractPO(Movement_Type, Movement_Code, Movement_Doc,
             PONo, OrderheaderID, OrderlineID, FGMaterialCode, ProductSupplimentID,
             ItemNoOfPO, Quantity, StorageLoc, ComponentCode, SubProductSupplimentID, DocNo);
        }

        public static int InsertSAP_GoodsReceive_NormalPO(string Movement_Type, string Movement_Code, string Movement_Doc,
         Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? MaterialCode, Int64? SubProductSupplimentID,
         Int32? ItemNoOfPO, int? Quantity, string StorageLoc, DateTime? CreateDate, int? CreatedBy, string DocNo)
        {
            return WMSServiceProxy.InsertSAP_GoodsReceive_NormalPO(Movement_Type, Movement_Code, Movement_Doc,
             PONo, OrderheaderID, OrderlineID, MaterialCode, SubProductSupplimentID,
             ItemNoOfPO, Quantity, StorageLoc, CreateDate, CreatedBy, DocNo);
        }


        //--------------------------------------------------------------------


        /// <summary>
        /// Update a OrderLine
        /// </summary>

        public static bool UpdateOrderLineInfo(string lineInfo, Int64 orderLineID, int updatedBy, DateTime updatedDate)
        {
            return WMSServiceProxy.UpdateOrderLineInfo(lineInfo, orderLineID, updatedBy, updatedDate);
        }

        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>        
        public static OrderLine.ListOrderLine GetOrderLines(string status, Int64 warehouseSupplimentID)
        {
            return GetOrderLines(status, warehouseSupplimentID, "", 0, MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>        
        public static OrderLine.ListOrderLine GetOrderLines(string status, Int64 warehouseSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLinesStatusWarehouse(status, warehouseSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetOrderLinesStatusWarehouseCount(string status, Int64 warehouseSupplimentID)
        {
            return WMSServiceProxy.GetOrderLinesStatusWarehouseCount(status, warehouseSupplimentID);
        }


        /// <summary>
        /// Returns the total number of Unloaded Products
        /// </summary>
        public static int GetOrderLinesUnloadedProductCount(Int64 ProductSupplimentID, string status, Int64 warehouseSupplimentID)
        {
            return WMSServiceProxy.GetOrderLinesUnloadedProductCount(ProductSupplimentID, status, warehouseSupplimentID);
        }





        public static OrderLine.ListOrderLine GetPutawayList(Int64 warehouseSupplimentID, Int64 OrderHeaderID)
        {
            return converter(WMSServiceProxy.GetPutawayList(warehouseSupplimentID, OrderHeaderID));
        }


        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>
        public static OrderLine.ListOrderLine GetOrderLinesHeaderIDStatus(Int64 orderHeaderID, string status, Int64 warehouseSupplimentID)
        {
            return GetOrderLinesHeaderIDStatus(orderHeaderID, status, warehouseSupplimentID, "", 0, BizObject.MAXROWS);
        }
        public static OrderLine.ListOrderLine GetOrderLinesHeaderIDStatus(Int64 orderHeaderID, string status, Int64 warehouseSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderLinesHeaderIDStatus(orderHeaderID, status, warehouseSupplimentID, sortExpression, startRowIndex, maximumRows));
        }


        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>        
        public static int GetOrderLinesHeaderIDStatusCount(Int64 orderHeaderID, string status, Int64 warehouseSupplimentID)
        {
            return WMSServiceProxy.GetOrderLinesHeaderIDStatusCount(orderHeaderID, status, warehouseSupplimentID);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID)
        {
            return GetSOList(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, null, "", null, null, null, null, null);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus)
        {
            return GetSOList(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, OrderHeaderStatus, "", null, null, null, null, null);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, string CourierID)
        {
            return GetSOList(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, OrderHeaderStatus, CourierID, null, null, null, null, null);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, string CourierID, bool? onlyPickedShipments)
        {
            return GetSOList(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, OrderHeaderStatus, CourierID, null, null, onlyPickedShipments, null, null);
        }

        /// <summary>
        /// Returns a collection with all OrderLine based on specified search criteria
        /// </summary>
        public static OrderLine.ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, string CourierID, string batchNo, string lotNo, bool? onlyPickedShipments)
        {
            return GetSOList(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, OrderHeaderStatus, CourierID, batchNo, lotNo, onlyPickedShipments, null, null);
        }

        public static OrderLine.ListOrderLine GetOrderLineByOrderNo(string OrderNo)
        {
            return converter(WMSServiceProxy.GetOrderLineByOrderNo(OrderNo));
        }
        /// <summary>
        /// Returns a collection with all OrderLine based on specified search criteria
        /// </summary>
        public static OrderLine.ListOrderLine GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, string CourierID, string batchNo, string lotNo, bool? onlyPickedShipments, int? userID, DateTime? updatedBy)
        {
            return converter(WMSServiceProxy.GetSOListBySearch(ProductSupplID, OrderType, SubOrderType, Country, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, orderlineStatus, WarehouseID, OrderHeaderStatus, CourierID, batchNo, lotNo, onlyPickedShipments, userID, updatedBy));
        }

        /// <summary>
        /// Returns a collection with all OrderLine based on specified search criteria
        /// </summary>
        /// <param name="SearchType">1- ShipNo, 2- ProductID</param>
        /// <param name="CommaSeperatedSearchList">Comma Seperated Search Values</param>
        /// <param name="GroupStatus"></param>
        /// <param name="WarehouseID">Warehouse ID</param>
        /// <returns></returns>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(int SearchType, int? OrderType, int? SubOrderType, string CommaSeperatedSearchList, OrderlineStatus orderlineStatus, long WarehouseID)
        {
            return GetSOList(SearchType, OrderType, SubOrderType, CommaSeperatedSearchList, orderlineStatus, WarehouseID, null, null, null, null);
        }

        /// <summary>
        /// Returns a collection with all OrderLine based on specified search criteria
        /// </summary>
        /// <param name="SearchType">1- ShipNo, 2- ProductID</param>
        /// <param name="CommaSeperatedSearchList">Comma Seperated Search Values</param>
        /// <param name="GroupStatus"></param>
        /// <param name="WarehouseID">Warehouse ID</param>
        /// <returns></returns>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderLine GetSOList(int SearchType, int? OrderType, int? SubOrderType, string CommaSeperatedSearchList, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, bool? onlyPickedShipments)
        {
            return GetSOList(SearchType, OrderType, SubOrderType, CommaSeperatedSearchList, orderlineStatus, WarehouseID, OrderHeaderStatus, onlyPickedShipments, null, null);
        }

        /// <summary>
        /// Returns a collection with all OrderLine based on specified search criteria
        /// </summary>
        /// <param name="SearchType">1- ShipNo, 2- ProductID</param>
        /// <param name="CommaSeperatedSearchList">Comma Seperated Search Values</param>
        /// <param name="GroupStatus"></param>
        /// <param name="WarehouseID">Warehouse ID</param>
        /// <returns></returns>
        public static OrderLine.ListOrderLine GetSOList(int SearchType, int? OrderType, int? SubOrderType, string CommaSeperatedSearchList, OrderlineStatus orderlineStatus, long WarehouseID, Byte? OrderHeaderStatus, bool? onlyPickedShipments, int? userID, DateTime? updatedBy)
        {
            return converter(WMSServiceProxy.GetSOListByHeader(SearchType, OrderType, SubOrderType, CommaSeperatedSearchList, orderlineStatus, WarehouseID, OrderHeaderStatus, onlyPickedShipments, userID, updatedBy));
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Returns an object of OrderLine filtered by Passed in Variables (Test Method)
        /// </summary>        
        public static OrderLine GetOrderLineByShipNo4Test(decimal ShipNo, Int64? ProductSupplementID, Int32 orderTypeID, Byte? statusID, Int64 warehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                string sql = "SELECT WMS_OrderLine.*  FROM WMS_OrderLine WITH(NOLOCK) INNER JOIN WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE ShipNo = @ShipNo AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID AND WMS_OrderHeader.OrderTypeID=@OrderTypeID ";

                if (ProductSupplementID.HasValue)
                {
                    sql = sql + " AND WMS_OrderLine.SubProductSupplimentID = @ProductSupplimentID ";
                    cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplementID;
                }

                if (statusID.HasValue)
                {
                    sql = sql + " AND WMS_OrderHeader.Status=@StatusID  ";
                    cmd.Parameters.Add("@StatusID", SqlDbType.TinyInt).Value = statusID;
                }

                cmd.CommandText = sql;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = ShipNo;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;

                cn.Open();
                IDataReader reader = cmd.ExecuteReader(CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return GetOrderLineFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }


        /// <summary>
        /// Update a OrderLine for Testing
        /// </summary>

        public static bool UpdateOrderLine4Test(Int64 orderLineID, string status, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                cn.Open();
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }


        internal static OrderLine GetOrderLineFromReader(IDataReader reader)
        {
            return new OrderLine(
                CastTo<Int64>(reader["OrderLineID"]),
                CastTo<Int64?>(reader["OrderHeaderID"]),
                CastTo<Int64?>(reader["ProductSupplimentID"]),
                CastTo<Int64?>(reader["SubProductSupplimentID"]),
                CastTo<int?>(reader["Quantity"]),
                CastTo<int?>(reader["SubQuantity"]),
                CastTo<int?>(reader["PutAwayQuantity"]),
                CastTo<int?>(reader["SUOM"]),
                CastTo<string>(reader["BatchNo"]),
                CastTo<string>(reader["LineInfo"]),
                CastTo<string>(reader["Status"]),
                CastTo<int?>(reader["UpdatedBy"]),
                CastTo<DateTime?>(reader["UpdatedDate"]),
                CastTo<Int64?>(reader["ParentID"]),
                CastTo<string>(reader["Remarks"]),
                CastTo<decimal?>(reader["ShipNo"]),
                CastTo<int?>(reader["QCQty"]),
                CastTo<string>(reader["LotNo"]),
                CastTo<string>(reader["Description"]),
                CastTo<string>(reader["LMID"]),
                CastTo<string>(reader["LMID1"]),
                CastTo<decimal?>(reader["PONo"]),
                CastTo<decimal?>(reader["ItemNoOfPO"]),
                CastTo<string>(reader["IsDelete"]),
                CastTo<string>(reader["ItemCat"]),
                CastTo<string>(reader["AccCategory"]),
                CastTo<string>(reader["StorageLoc"]),
                CastTo<string>(reader["SerialNum"])
                 );
        }

        /// <summary>
        /// Cast DBNull using generics
        /// </summary>
        internal static T CastTo<T>(object value)
        {
            return value != DBNull.Value ? (T)value : default(T);
        }

        #endregion
        #endregion
    }
}
