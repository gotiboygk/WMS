///
///This Class is to create the parameter classes between UI and the WMSService function.
///Parameter classes will be created and value will be assigned to it in UI, then WMSService function will get the parameter information and process function.
///
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     24-May-2011   Kerry               Parameters class for ST Packing function
//     30-May-2011   Steven Zhang        Parameters class for ST PickPackedShipments function
//     27-Jun-2011   Steven              Parameters class for Order Processing\Release Shipment function   
//     05-Jul-2011   Steven              Parameters class for STSearchPickPack\GetDataFromWebservice function
//     12-Jul-2011   Steven              Parameters class for Incoming\Putaway\Putaway_Click function
//     21-Jul-2011   Steven              Add ProductCode and ProductName for class sodto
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
using QI.BLL.WMS;

namespace Parameters
{
    /// <summary>
    /// Summary description for KeyValue
    /// </summary>
    [Serializable]
    public class KeyValue<T, S>
    {
        public T Key { get; set; }
        public S Value { get; set; }

        public KeyValue(T key, S value)
        {
            this.Key = key;
            this.Value = value;
        }
        public KeyValue(){}
    }

    [Serializable]
    public class SOListParameters
    {
        public List<SOListRow> RowList { get; set; }
        public List<KeyValue<string, string>> Picklist1 { get; set; }
        public List<KeyValue<string, string>> Picklist2 { get; set; }
        public List<KeyValue<string, string>> Picklist3 { get; set; }
        public List<KeyValue<string, string>> RowErrorMsg { get; set; }
        public long CurrentWarehouseID { get; set; }
        public int UserID { get; set; }
    }

    [Serializable]
    public class SOListRow
    {
        public bool CustomeKit { get; set; }
        public decimal ShipNo { get; set; }
        public int OrderType { get; set; }
        public Int64 SubProductSupplimentID { get; set; }
        public int SubQuantity { get; set; }

    }

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     15-May-2011   Cathy               Outgiong \ AWB Batch Upload
    [Serializable]
    public class AWBBatchUploadRow
    {
        public String OrderNo { get; set; }
        public decimal ShipNo { get; set; }
        public string AWBNo { get; set; }
        public DateTime AWBDate { get; set; }
        public string ShipType { get; set; }
        public string Courier { get; set; }
        public string Remark { get; set; }
        public int UserID { get; set; }
    }

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     15-May-2011   Cathy               Outgiong \ AWB Batch Upload
    [Serializable]
    public class AWBBatchUploadRowParameters
    {
        public List<AWBBatchUploadRow> RowList { get; set; }
        public List<KeyValue<string, string>> RowErrorMsg { get; set; }
        public long CurrentWarehouseID { get; set; }
        public int UserID { get; set; }
        public List<AWBBatchUploadDTO> AWBList { get; set; }
    }


    [Serializable]
    public class RepOfficeUpdateParameter
    {
        public string txtLineInfo { get; set; }
        public string txtNewAWB { get; set; }
        public string txtCustIC { get; set; }
        public string txtCustomer { get; set; }
        public string ShipTypeStatus { get; set; }
        public string ShipTypeStatus_SelectedValue { get; set; }
        public string AttachName { get; set; }
        public long CurrentWarehouseID { get; set; }
        public int RecordCount { get; set; }

        public String LoggedinUserName { get; set; }

        public DataSet dsResult { get; set; }
        public int cnt { get; set; }
        public int UserID { get; set; }

        public List<QI.BLL.Inventory.WMSQNDBService.ShipmentInfo> ShipmentList { get; set; }
        public String ErrorRowID { get; set; }
        public String ErrorRowMsg { get; set; }

        public bool isSuccess { get; set; }
        public bool isFailure { get; set; }
    }    

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     22-Apr-2011   James               Outgiong \ New Shipment\Get Data from Webservice
    //     26-May-2011   James               Move Bulk search logic into webservice
    [Serializable]
    public class SOListSearchParameters
    {
        public bool isClientSearch { get; set; }
        public bool isBulkSearch { get; set; }
        public bool isSearchByShip { get; set; }
        public long CurrentWarehouseID { get; set; }
        public String GroupStatus { get; set; }
        public String ProductCodeSelected { get; set; }
        public String SearchList { get; set; }
        public String IRID { get; set; }
        public String CountryCode { get; set; }
        public String OrderNo { get; set; }
        public int SearchType { get; set; }
        public int YearFrom { get; set; }
        public int YearTo { get; set; }
        public int WeekFrom { get; set; }
        public int WeekTo {get;set;}
        public int UserID { get; set; }
        public List<string> BulkShipNoList { get; set; }//James 2011-05-26
        public List<string> BulkProdCodeList { get; set; }//James 2011-05-26
        public long ProductSupplimentID { get; set; }//James 2011-05-26

        public decimal ShipNo {get;set;}
        public List<SODTO> SOList{get;set;}
        //public List<OrderLine> WSSoList { get; set; }//James 2011-05-26 this is info for new orderline, cannot be ignore
        //public DataSet dsSearchDetail { get; set; }
        public DataSet ISMResult { get; set; }
    }


    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     15-May-2011   Cathy               Outgiong \ AWB Batch Upload
    [Serializable]
    public class AWBBatchUploadDTO
    {
        public Int64 OrderHeaderID { get; set; }
        public string OrderNo { get; set; }
        public decimal ShipNo { get; set; }
        public string IRID { get; set; }
        public string IRName { get; set; }
        public string Remark { get; set; }
        public string ShipType { get; set; }
        public string AWBNo { get; set; }
        public DateTime? AWBDate { get; set; }
        public string Courier { get; set; }
        public string Status { get; set;}
    }

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     27-May-2011   James               Outgiong \ New Shipment\Get Data from Webservice. add 4 fields:StorageUOM, Address, OrderIndex, CountryCode
    [Serializable]
    public class SODTO
    {
        public string OrderType { get; set; }
        public string TransNo { get; set; }
        public string ShipNo { get; set; }
        public string Product { get; set; }
        public string ProductCode { get; set; }//Steven added on 21-Jul-2011
        public string ProductName { get; set; }//Steven added on 21-Jul-2011
        public long ProductSupplimentID { get; set; }
        public string displayQuantity { get; set; }
        public int Quantity { get; set; }
        public string ComboProd { get; set; }
        public long? ComboProdSupplimentID { get; set; }
        public string OrderNo { get; set; }
        public string ItemNo { get; set; }
        public string UOM { get; set; }
        public string Ageing { get; set; }
        public int AvailableQty { get; set; }
        public string IRID { get; set; }
        public string Year { get; set; }
        public string Week { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ContactNoHome { get; set; }
        public string ContactNoOffice { get; set; }
        public string ContactNoMobile { get; set; }
        public string CompanyName { get; set; }
        public string Courier { get; set; }
        public string Form { get; set; }
        public string SAPNo { get; set; }

        public int? StorageUOM { get; set; }//James 2011-05-27 added
        public string Address { get; set; }//James 2011-05-27 added
        public int OrderIndex { get; set; }//James 2011-05-27 added
        public string CountryCode { get; set; }//James 2011-05-27 added
        public bool IsProdMainNull { get; set; }//James 2011-05-27 added
    }

    [Serializable]
    public class SOlistPackOrderLine
    {
        public bool CustomeKit { get; set; }
        public decimal ShipNo { get; set; }
        public int OrderType { get; set; }
        public Int64 SubProductSupplimentID { get; set; }
        public int SubQuantity { get; set; }
        public String BomLotID { get; set; }
        public int BomLotIDInt { get; set; }//James 2011-05-18
        public int hdnOrderType { get; set; }
    }

    [Serializable]
    public class SOlistPackParamater
    {
        public string errorMsg { get; set; }
        public bool isconCurrent { get; set; }
        public bool islChecked { get; set; }
        public bool isValid { get; set; }
        public long currentWarehouseID { get; set; }
        public int MAXROWS { get; set; }
        public int UserID { get; set; }
        public string ErrorRowID { get; set; }
        public string batchno { get; set; }
        public string lotno { get; set; }

        //Value from Session["WSSolist"]
        public QI.BLL.WMS.OrderLine.ListOrderLine WSSOlist { get; set; }
        //Value from Session["MannualPick1#"]
        public List<ManualPickDTO> MannualPickList { get; set; }
        //gridview list
        public List<SOlistPackOrderLine> orderLineList { get; set; }
        //For return and saved in Session["CurrentPickList"]
        public QI.BLL.WMS.Inventory.ListInventory CurrentPickList { get; set; }
        
        public void InitializeParameters()
        {
            this.WSSOlist = null;
            this.MannualPickList = null;
            this.orderLineList = null;
        }
    }


    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     22-Apr-2011   Steven              Outgiong \ New Shipment\Packed4Packing
    #region Outgoing New Shipment Packed4Packing
    [Serializable]
    public class Packed4PackingRow
    {
        public Decimal shipNo { get; set; }
        public Int64 subProductSupplimentID { get; set; }
        public string LMID { get; set; }
        public string BOMLotIDInt { get; set; }//James 2011-05-19
        public string courier { get; set; }
        public int rowIndex { get; set; }
    }


    [Serializable]
    public class Packed4PackingParameter
    {
        public List<Packed4PackingRow> PackedRowList { get; set; }
        //public OrderHeader.ListOrderHeader orderPacking { get; set; }
        public List<long> OrderHeaderIDList { get; set; }
        public long CurrentWarehouseID { get; set; }
        public string batchno { get; set; }
        public string lotno { get; set; }
        public string courier { get; set; }
        public bool isValid { get; set; }
        public OrderLine.ListOrderLine WSSoList { get; set; }
        public int errRow { get; set; }
        public string UserName { get; set; }
        public int UserID { get; set; }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------



    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     4-May-2011    James              Outgiong \ Update AWB
    #region Outgoing Update AWB
    [Serializable]
    public class UpdateAWBRow
    {
        public string OrderHeaderID { get; set; }
        public string AWBill { get; set; }
    }

    [Serializable]
    public class UpdateAWBParameter
    {
        public List<UpdateAWBRow> Rows { get; set; }
        public int UserID { get; set; }
        public string ErrorRowID { get; set; }

        public void InitializeParameters()
        {
            this.Rows = null;
        }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     16-May-2011   Cathy               Outgiong \ AWB Batch Upload
    #region Outgoing AWB Batch Upload
    [Serializable]
    public class AWBBatchUploadConfirmRowInfo
    {
        public Int64 OrderHeaderID { get; set; }
        public int RowIndex { get; set; }
        public string RowToolTip { get; set; }
        public decimal ShipNo { get; set; }
        public string PODRemark { get; set; }
        public string AWBNo { get; set; }
        public string Courier { get; set; }
        public string AWBDate { get; set; }
    }
 
    [Serializable]
    public class AWBBatchUploadConfirmRowParameter
    {
        public Int64 warehouseID { get; set; }
        public Int32 UserID { get; set; }
        public string UserName { get; set; }
        public int TransactionType { get; set; }
        public int errorRowIndex { get; set; }
        public string toolTip { get; set; }

        public List<AWBBatchUploadConfirmRowInfo> AWBRowInfo { get; set; }
    }

    #endregion
    //     End Revisions -------------------------------------------------------------



    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     4-May-2011    Steven              Outgiong \ Packing \btnConfirm function
    #region Outgiong 1.PickPackedShipments btnConfirm
    [Serializable]
    public class PickPackedShipmentsParameter
    {
        public List<PickPackedShipmentInfo> PackedShipmentList { get; set; }
        public string ErrMsg { get; set; }
        public long CurrentWarehouseID { get; set; }
        public int? userID { get; set; }
        public int MAXROWS { get; set; }
        public List<ManualPickDTO> ManualPickList { get; set; }
        public int returnedRow { get; set; }
        public Inventory.ListInventory returnedInventoryList { get; set; }

        public PickPackedShipmentsParameter()
        {
            this.returnedRow = -1;
            this.returnedInventoryList = null;
        }

        public void InitializeParameters()
        {
            this.PackedShipmentList = null;
            this.ManualPickList = null;
        }
    }

    [Serializable]
    public class PickPackedShipmentInfo
    {
        public int RowIndex { get; set; }
        public int OrderType { get; set; }
        public long OrderLineID { get; set; }
        public long SubProductSupplimentID { get; set; }
        public int SubQuantity { get; set; }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     4-May-2011    Steven              Outgiong \ Packing \GetDataFromWebservice
    #region Outgoing Packing GetDataFromWebservice
    [Serializable]
    public class PickShipmentsSearchParameters
    {
        public long currentWarehouseID { get; set; }
        public string lastSearch { get; set; }

        // if isCall2Ws = false, only use productID, currentWarehouseID, courier 
        // if isCall2Ws = true && isBulkSearch = true
        public int searchType { get; set; }
        public string searchList { get; set; }

        // if isCall2Ws = true && isBulkSearch = false
        public long? productID { get; set; }
        public string validCountryCode { get; set; }
        public int yearFrom { get; set; }
        public int yearTo { get; set; }
        public int weekFrom { get; set; }
        public int weekTo { get; set; }
        public decimal shipNo { get; set; }
        public string IRID { get; set; }
        public string courier { get; set; }
        public string batchNo { get; set; }
        public string lotNo { get; set; }
        public int? userId { get; set; }
        public DateTime? orderDate { get; set; }

        public PickShipmentsSearchParameters()
        {
            this.productID = null;
            this.searchType = 1;
            this.yearFrom = 0;
            this.yearTo = 0;
            this.weekFrom = 0;
            this.weekTo = 0;
            this.shipNo = 0;
            this.userId = null;
            this.orderDate = null;
        }
    }

    [Serializable]
    public class SearchParameters
    {
        public long currentWarehouseID { get; set; }
        public string lastSearch { get; set; }

        // if isCall2Ws = false, only use productID, currentWarehouseID, courier 
        // if isCall2Ws = true && isBulkSearch = true
        public int searchType { get; set; }
        public string searchList { get; set; }

        // if isCall2Ws = true && isBulkSearch = false
        public long? productID { get; set; }
        public string validCountryCode { get; set; }
        public int yearFrom { get; set; }
        public int yearTo { get; set; }
        public int weekFrom { get; set; }
        public int weekTo { get; set; }
        public decimal shipNo { get; set; }
        public string IRID { get; set; }
        public string courier { get; set; }
        public string batchNo { get; set; }
        public string lotNo { get; set; }
        public int? userId { get; set; }
        public DateTime? orderDate { get; set; }
        public bool? onlyPickShipment { get; set; }
        public int UserID { get; set; }

        public SearchParameters()
        {
            this.productID = null;
            this.searchType = 1;
            this.yearFrom = 0;
            this.yearTo = 0;
            this.weekFrom = 0;
            this.weekTo = 0;
            this.shipNo = 0;
            this.userId = null;
            this.orderDate = null;
        }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //Kerry Guo 2011-05-10
    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     10-May-2011   Kerry Guo           Outgiong \ Picking \btnConfirm
    #region Outgoing Picking
    [Serializable]
    public class RowInfo
    {
        public Int64 orderlineID { get; set; }
        public Int64 orderheaderID { get; set; }
        public Int64 shipNo { get; set; }
        public string courier { get; set; }
    }

    [Serializable]
    public class OutgoingPackingParameter
    {
        public Int64 currentWarehouseID { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }

        public Int64 errorRowShipNo { get; set; }
        public List<RowInfo> rowList { get; set; }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     17-May-2011   James Zhan          Parameters class for Outgiong unpackputaway function
    #region Outgoing UnpackPutaway
    [Serializable]
    public class RowInfoUnpackPutaway
    {
        public long SelectedLocation { get; set; }
        public int UOM { get; set; }
        public int ReceiveQuantity { get; set; }
        public string LMID { get; set; }
        public string LMIDNew { get; set; }
        public int? StockType { get; set; }
        public int? SubStockType { get; set; }
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int RowIndex { get; set; }
    }
    [Serializable]
    public class ParameterUnpackPutaway
    {
        public int UserID { get; set; }
        public long CurrentWareHouseID { get; set; }
        public int ErrorRowIndex { get; set; }
        public long AuditID { get; set; }
        public List<RowInfoUnpackPutaway> RowInfo { get; set; }
        //public Inventory.ListInventory newInventories { get; set; }
        public List<PutawayInventory> PrintInvList { get; set; }
        public void InitializeParameters()
        {
            this.RowInfo = null;
        }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     12-May-2011   Kerry               Parameters class for Outgiong Confirmshipment function
    #region Outgoing Confirm Shipment
    [Serializable]
    public class OutgoingConfirmParamater
    {
        public Int64 warehouseID { get; set; }
        //public string AWB { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string toolTip { get; set; }
        public int TransactionType { get; set; }
        public int errorRowIndex { get; set; }

        public List<OutgoingConfirmShipmentGridviewRowInfo> ConfirmRowInfo { get; set; }
    }

    [Serializable]
    public class OutgoingConfirmShipmentGridviewRowInfo
    {
        public string AWB { get; set; }
        public Int64 OrderHeaderID { get; set; }
        public int RowIndex { get; set; }
        public string RowToolTip { get; set; }

    }
    #endregion
    //     End Revisions -------------------------------------------------------------

 
    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     20-May-2011   Steven              Parameter for STSearchPickPack/Packed
    //     27-May-2011   Steven              Custom kit batch select function
    #region ST New Shipment PickPack
    [Serializable]
    public class RowInfoSTSearchPickPackPacked
    {
        public bool CustomeKit { get; set; }
        public decimal ShipNo { get; set; }
        public Int64 SubProductSupplimentID { get; set; }
        public int SubQuantity { get; set; }
        public String BomLotID { get; set; }
        public int hdnOrderType { get; set; }
        public int RowIndex { get; set; }
        public long OrderLineID { get; set; }
    }

    [Serializable]
    public class ParameterSTSearchPickPackPacked
    {
        public string errorMsg { get; set; }
        public bool isconCurrent { get; set; }
        public bool isValid { get; set; }
        public long currentWarehouseID { get; set; }
        public int MAXROWS { get; set; }
        public int UserID { get; set; }
        public string ErrorRowID { get; set; }
        public string batchno { get; set; }
        public string lotno { get; set; }
        public string customKitBatch { get; set; }  //Added 05.27.2011 by Steven. Using for customKit batch value. If = "", then ckbCustomKitBatch not checked.
        public List<ManualPickDTO> MannualPickList { get; set; }
        //gridview list
        public List<RowInfoSTSearchPickPackPacked> orderLineList { get; set; }
        //For return and saved in Session["CurrentPickList"]
        public QI.BLL.WMS.Inventory.ListInventory CurrentPickList { get; set; }

        public void InitializeParameters()
        {
            //this.WSSOlist = null;
            this.MannualPickList = null;
            this.orderLineList = null;
        }
    }
    #endregion

    #region ST New Shipment Pack
    //Steven 2011-05-20 Parameter for STSearchPickPack/Packed4Packing
    [Serializable]
    public class RowInfoSTSearchPickPackPacked4Packing : Packed4PackingRow
    {
        public long orderLineID { get; set; }
        public int orderType { get; set; }
    }


    [Serializable]
    public class ParameterSTSearchPickPackPacked4Packing
    {
        public List<RowInfoSTSearchPickPackPacked4Packing> PackedRowList { get; set; }
        //public OrderHeader.ListOrderHeader orderPacking { get; set; }
        public List<long> OrderHeaderIDList { get; set; }
        public long CurrentWarehouseID { get; set; }
        public string batchno { get; set; }
        public string lotno { get; set; }
        public string courier { get; set; }
        public bool isValid { get; set; }
        public OrderLine.ListOrderLine WSSoList { get; set; }
        public int errRow { get; set; }
        public string UserName { get; set; }
        public int UserID { get; set; }
        public string customKitBatch { get; set; }  //Added 05.27.2011 by Steven. Using for customKit batch value. If = "", then ckbCustomKitBatch not checked.
        public void ClearParameter()
        {
            PackedRowList = null;
            WSSoList = null;
        }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------



    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     24-May-2011   James Zhan          Parameters class for ST UpdateAWB function

    #region ST Update AWB
    [Serializable]
    public class STUpdateAWBRowInfo
    {
        public string OrderHeaderID { get; set; }
        public string AWBill { get; set; }
        public int RowIndex { get; set; }
    }

    [Serializable]
    public class STUpdateAWBParameter
    {
        public List<STUpdateAWBRowInfo> Rows { get; set; }
        public int UserID { get; set; }
        public int ErrorRowIndex { get; set; }

        public void InitializeParameters()
        {
            this.Rows = null;
        }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------



    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     31-May-2011   James Zhan          Parameters class for ST Unpack function
    #region ST Unpack
    [Serializable]
    public class STUnpackRowInfo
    {
        public string OrderLineID { get; set; }
        public int RowIndex { get; set; }
    }


    [Serializable]
    public class STUnpackParameter
    {
        public List<STUnpackRowInfo> Rows { get; set; }
        public int UserID { get; set; }
        public int ErrorRowIndex { get; set; }
        public long CurrentWarehouseID { get; set; }

        public void InitializeParameters()
        {
            this.Rows = null;
        }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     24-May-2011   Kerry               Parameters class for ST Packing function    
    #region ST Packing
    [Serializable]
    public class StockTransferPackedParameter
    {
        public Int64 WarehouseID { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public int errorRowIndex { get; set; }
        public bool HasError { get; set; }
        public bool BreakAll { get; set; }
        public bool IsValid { get; set; }

        public List<StockTransferRowInfo> StockTransferGVRowInfer { get; set; }
        public List<Int64> PackingOrderHeaderID { get; set; }
    }

    [Serializable]
    public class StockTransferRowInfo
    {
        public Int64 OrderLineID { get; set; }
        public Int64 OrderHeaderID { get; set; }
        public Decimal ShipNo { get; set; }
        public Int32 SubQty { get; set; }
        public int rowIndex { get; set; }
        public string Courier { get; set; }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     30-May-2011   Steven Zhang        Parameters class for ST PickPackedShipments function
    #region ST Pick PackedShipments
    [Serializable]
    public class STPickPackedShipmentsRowInfo : PickPackedShipmentInfo
    {

    }

    [Serializable]
    public class STPickPackedShipmentsParameter
    {
        public List<STPickPackedShipmentsRowInfo> PackedShipmentList { get; set; }
        public string ErrMsg { get; set; }
        public long CurrentWarehouseID { get; set; }
        public int? userID { get; set; }
        public int MAXROWS { get; set; }
        //public List<KeyValue<string, Inventory.ListInventory>> ManualPickList { get; set; }
        public List<ManualPickDTO> ManualPickList { get; set; }
        public int returnedRow { get; set; }
        public Inventory.ListInventory returnedInventoryList { get; set; }
        public List<long> noCusKitList { get; set; }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     30-May-2011   Kerry               Parameters class for ST Packing function    
    #region ST Confirm Shipment
    [Serializable]
    public class STConfirmShipmentParameter
    {
        public Int32 UserID { get; set; }
        public string UserName { get; set; }
        public Int64 WareHouseID { get; set; }
        public int ErrorRowIndex { get; set; }

        public List<STConfirmShipmentRowInfo> STRowInfo { get; set; }
    }

    [Serializable]
    public class STConfirmShipmentRowInfo
    {
        public Int64 OrderHeaderid { get; set; }
        public string AWB { get; set; }
        public int RowIndex { get; set; }
    }
    #endregion
    //     End Revision----------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     04-July-2011  Steven              Parameters class for ST Search function
    #region STSearchPickPack GetDataFromWebservice
    [Serializable]
    public class ParameterSearch4STSearchPickPack
    {
        public string lastSearch { get; set; }
        public Int64? productid { get; set; }
        public long CurrentWarehouseID { get; set; }
        public string errMsg { get; set; }
        public List<STSearchPickPackDTO> searchResult { get; set; }
    }

    [Serializable]
    public class STSearchPickPackDTO
    {
        public long OrderLineID { get; set; }
        public bool OrderHeaderExist { get; set; }
        public string OrderNo { get; set; }
        public decimal? ShipNo { get; set; }
        public long? SubProductSupplimentID { get; set; }
        public string SubProductName { get; set; }
        public string ProductName { get; set; }
        public int? SubQuantity { get; set; }
        public long? ProductSupplimentID { get; set; }
        public int? PutAwayQuantity { get; set; }
        public string UnitOfMeasureBySUOMName { get; set; }
        public int CurrentQty { get; set; }
        public string ToWarehouse { get; set; }
        public string Address { get; set; }
        public int Ageing { get; set; }
        public string Year { get; set; }
        public string Week { get; set; }
        public string StrOrderType { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
    }
    #endregion
    //     End Revision----------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     10-June-2011  Steven Zhang        Parameters class for the btnPacked_Click of OrderProcessing HoldShipment
    #region OrderProcessing HoldShipment
    [Serializable]
    public class OrderProHoldSOPackedParameter
    {
        public long warehouseID { get; set; }
        public string userName { get; set; }    //Globals.LoggedinUserName()
        public int userID { get; set; }     //Convert.ToInt32(User.Identity.Name)
        public string errMsg { get; set; }
        public List<OrderProHoldSOPackedRowInfo> packedRows { get; set; }
        public List<KeyValue<decimal, int>> errRowList { get; set; }
    }

    [Serializable]
    public class OrderProHoldSOPackedRowInfo
    {
        public decimal shipNo { get; set; }
        public string statusID { get; set; }
        public string remark { get; set; }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     8-June-2011   James               Parameters class for Order Processing \ Cancel Shipment
    #region OrderProcessing Cancel Shipment
    [Serializable]
    public class OrderProcSearchParameters
    {
        public bool isClientSearch { get; set; }
        public bool isBulkSearch { get; set; }
        public bool isSearchByShip { get; set; }
        public long CurrentWarehouseID { get; set; }
        public String GroupStatus { get; set; }
        public String ProductCodeSelected { get; set; }
        public String SearchList { get; set; }
        public String IRID { get; set; }
        public String CountryCode { get; set; }
        public String OrderNo { get; set; }
        public int SearchType { get; set; }
        public int YearFrom { get; set; }
        public int YearTo { get; set; }
        public int WeekFrom { get; set; }
        public int WeekTo { get; set; }
        public int UserID { get; set; }
        public long ProductSupplimentID { get; set; }
        public long ShipNo { get; set; }

        public List<string> BulkShipNoList { get; set; }
        public List<string> BulkProdCodeList { get; set; }
        public List<OrderProcessingDTO> DTOList { get; set; }
        public DataSet ISMResult { get; set; }
        public string GatewayCode { get; set; } //2016-06-21 Add by Jason 
        public string GatewayDesc { get; set; } //2016-06-21 Add by Jason 
    }
    [Serializable]
    public class OrderProcessingDTO
    {
        //public string OrderType { get; set; }
        public string TransNo { get; set; }
        public string ShipNo { get; set; }
        public string Product { get; set; }
        public long ProductSupplimentID { get; set; }
        public string displayQuantity { get; set; }
        public int Quantity { get; set; }
        public string ComboProd { get; set; }
        public long? ComboProdSupplimentID { get; set; }
        public string OrderNo { get; set; }
        public string ItemNo { get; set; }
        public string UOM { get; set; }
        public string Ageing { get; set; }
        public int AvailableQty { get; set; }
        public string IRID { get; set; }
        public string Year { get; set; }
        public string Week { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        //public string ContactNoHome { get; set; }
        //public string ContactNoOffice { get; set; }
        //public string ContactNoMobile { get; set; }
        //public string CompanyName { get; set; }
        //public string Courier { get; set; }
        //public string Form { get; set; }
        public string SAPNo { get; set; }
        public int? StorageUOM { get; set; }
        //public string Address { get; set; }
        //public int OrderIndex { get; set; }
        public string CountryCode { get; set; }
        public bool IsProdMainNull { get; set; }
        public string OrderLineID { get; set; }
        public string ProductID { get; set; } // 2011-06-13 Add by Kerry
        public string Address { get; set; } // 2011-06-29
        public string GatewayCode { get; set; } //2016-06-21 Add by Jason 
        public string GatewayDesc { get; set; } //2016-06-21 Add by Jason 

    }

    [Serializable]
    public class OrderProcessingCancelParameter
    {
        public string UserName { get; set; }
        public int UserID { get; set; }
        public long CurrentWarehouseID { get; set; }
        public int ErrorRowIndex { get; set; }
        public List<RowInfoOrderProcessing> RowInfo { get; set; }
    }
    [Serializable]
    public class RowInfoOrderProcessing
    {
        public long ShipNo {get;set;}
        public int RowIndex { get; set; }
        public string LineInfo {get;set;}
    }
    #endregion
    //     End Revisions -------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     27-June-2011  Steven              Parameters class for Order Processing \ Release Shipment
    #region OrderProcessing Release Shipment
    [Serializable]
    public class ParameterOrderProcRelease
    {
        public long currentWarehouseID { get; set; }
        public string userName { get; set; }
        public int userID { get; set; }
        public string errMsg { get; set; }
        public List<RowInfoOrderProcRelease> releaseRows { get; set; }
        public List<KeyValue<decimal, int>> errRowList { get; set; }
    }

    [Serializable]
    public class RowInfoOrderProcRelease
    {
        public decimal shipNo { get; set; }
        public string remark { get; set; }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     13-June-2011   Kerry               Parameters class for Order Processing \ Transfer Shipment
    #region Order Processing \ Transfer Shipment \ Pack Parameters
    [Serializable]
    public class OPTransferShipmentPackParameter
    {
        public Int64 WarehouseListID { get; set; }
        public Int64 WarehouseID { get; set; }
        public Int64 CurrentWarehouseID { get; set; }
        public Int32 UserID { get; set; }
        public int? LoginUserID { get; set; }
        public string LoginUserName { get; set; }
        public int ErrorRowIndex { get; set; }

        public List<OPTransferShipmentPackRowInfo> RowInfoList { get; set; }
    }

    [Serializable]
    public class OPTransferShipmentPackRowInfo
    {
        public int RowIndex { get; set; }
        public string Remark { get; set; }
        public decimal ShipNo { get; set; }
        public string hdnShipNo { get; set; }
        public Int64 hdnProductid { get; set; }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     6-Dec-2011     Steven              Parameters class for Order Processing \ Advance Transfer Shipment
    #region Order Processing \ Adv. Transfer Shipment \ Packed Parameters
    [Serializable]
    public class OPAdvTransShipmentPackedParameter
    {
        public List<decimal> ShipNoList { get; set; }
        public long FromWarehouseID { get; set; }
        public long ToWarehouseID { get; set; }
        public string UserName { get; set; }
        public int UserID { get; set; }
        public string Remarks { get; set; }
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     28-Nov-2011    James               Parameters class for Order Processing \ Create Stock Transfer Orders
    #region Order Processing \ Create Stock Transfer Orders
    public struct OrderProcNewSTParameter
    {
        public string ProductID;
        public int Quantity;
        public DateTime Date;
        public string DocumentRef;
        public string Country;
        public long Warehouse;
    }
    #endregion
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     08-July-2011   James               Parameters class for Dropdown list
    [Serializable]
    public class DropdownListModelInt
    {
        public string DataText { get; set; }
        public int? DataValue { get; set; }
    }
    [Serializable]
    public class DropdownListModelLong
    {
        public string DataText { get; set; }
        public long? DataValue { get; set; }
    }
    [Serializable]
    public class DropdownListModelString
    {
        public string DataText { get; set; }
        public string DataValue { get; set; }
    }
    //     End Revisions -------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     13-July-2011   Kerry               Parameters class for Quality Control \ Putaway
    [Serializable]
    public class OrderHeaderSearchParameter
    {
        public long WarehouseSupplimentID { get; set; }
        public byte? StatusID { get; set; }
        public int? OrderTypeID { get; set; }
        public int? SubOrderTypeID { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string QNDBOrderNo { get; set; }
        public string OrderNo { get; set; }
        public string CustomerReference { get; set; }
        public string DocumentReference { get; set; }
        public string ExternalReference { get; set; }
        public string ForwardOrderRef { get; set; }
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
    }

    [Serializable]
    public class QCUnloadParameter 
    {
        public List<QCUnload> QuUnloadList { get; set; }
    }

    [Serializable]
    public class QCUnload 
    {
        public Int64 OrderlineID { get; set; }
        public int SubQuantity { get; set; }
    }
    //     End Revisions--------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     12-July-2011   Steven              Parameters class for Incoming \ Putaway \ putaway_Click
    #region Incoming \ Putaway update parameter
    [Serializable]
    public class IncomingPutawayParameter
    {
        public string errMsg { get; set; }
        public long currentWarehouseID { get; set; }
        public int? loggedInUserID { get; set; }
        public int userIdentityName { get; set; }
        public long auditID { get; set; }
        public List<RowInfoIncomingPutaway> putawayRows { get; set; }
        public List<string> inventoryLMID { get; set; } //used to return the LMID of the new inventory
    }

    [Serializable]
    public class RowInfoIncomingPutaway
    {
        public long orderlineID { get; set; }
        public Int32 putaway { get; set; }
        public Int32 UOM { get; set; }
        public Int64 locationSelected { get; set; }
        public int? stockType { get; set; }
        public int? subStockType { get; set; }
    }
    #endregion
    //     End Revision--------------------------------------------------------------


    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     12-July-2011   Steven              Parameters class for Incoming \ Putaway \ putaway_Click
    [Serializable]
    public class KittingPrint
    {
        public string LMID { get; set; }
        public int? ReservedQuantity { get; set; }
        public int? Quantity { get; set; }
    }
    //     End Revision--------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     12-July-2011   Steven              Parameters class for Incoming \ Putaway \ putaway_Click
    [Serializable]
    public class KittingParameter 
    {
        public Int64 WarehouseID { get; set; }
        public DateTime OrderDate { get; set; }
        public string DocumnetReference { get; set; }
        public string ExternalReference { get; set; }
        public string ForwardOrderRef { get; set; }
        public int UserID { get; set; }
        public int AuditID { get; set; }
        public int LoginUserID { get; set; }
        public string TransactionNo { get; set; }
        public string KittingType { get; set; }

        public List<KittingModel> KittingModelList { get; set; }
        public List<KittingPrint> KittingPrintList { get; set; }
    }

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     03-Nov-2011    Steven              Parameters class for Outgoing \ StockScrapping
    [Serializable]
    public class StockScrappingParameter
    {
        public string ErrMsg { get; set; }
        public long ProductSupplimentID { get; set; }
        public bool isRepOffice { get; set; }
        public long WarehouseID { get; set; }
        public int ReqQty { get; set; }
        public string Batchno { get; set; }
        public string Lotno { get; set; }
        public int UserName { get; set; }
        public int UserID { get; set; }
        public string ExternalRef { get; set; }
        public string DocumentRef { get; set; }
        public List<ManualPickDTO> ManualPickList { get; set; }
        public Inventory.ListInventory PrintList { get; set; }
    }

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     08-Nov-2011    Kerry               QCCheckList Search Parameters
    //     24-Nov-2011    James               Quality Control \ QC Picking
    [Serializable]
    public class QCCheckLsitSearchParameter 
    {
        public SearchParameters GeneralParameter { get; set; }
        public string QNDBOrderNo { get; set; }
        public string OrderNo { get; set; }
        public string DocumentReference { get; set; }
        public string ExternalReference { get; set; }
        public string ForwardOrderRef { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
    public struct QCPickingParameter
    {
        public long OrderLineID;
        public int RequestQty;
        public string LineInfo;
    }
    //     End Revision--------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     23-Nov-2011    Kerry               Outgoing Packing RevertShipment Parameters
    [Serializable]
    public class RevertShipmentParameters 
    {        
        public int UserID { get; set; }
        public long WarehouseID { get; set; }
        public List<int> UnpackIndexList { get; set; }
        public int errorRowIndex { get; set; }
        public List<ReverShipmentRowInfo> RowInfo { get; set; }
    }

    public class ReverShipmentRowInfo 
    {
        public Int64 OrderLineID { get; set; }
        public Int64 OrderHeaderID { get; set; }
        public Int32 RowIndex { get; set; }
        public int SubQty { get; set; }
    }
    //     End Revision--------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     23-Nov-2011    Steven              Parameter for Outgoing \ ShipmentAmendN search function
    [Serializable]
    public class OutgoingSOAmendSearchParameter
    {
        public bool isBulkSearch { get; set; }
        //For normal search
        public long? ProductID { get; set; }
        public string ValidCountryCode { get; set; }
        public int YearFrom { get; set; }
        public int YearTo { get; set; }
        public int WeekFrom { get; set; }
        public int WeekTo { get; set; }
        public decimal Shipno { get; set; }
        public string IRID { get; set; }
        public long WarehouseID { get; set; }
        public string CourierID { get; set; }
        public string BatchNo { get; set; }
        public string LotNo { get; set; }
        public int? UserID { get; set; }
        public DateTime? OrderDate { get; set; }
        //For bulk search
        public int SearchType { get; set; }
        public string SearchList { get; set; }
        public int SubOrderType { get; set; }
    }
    //     End Revision--------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     28-Nov-2011    Jason               Parameters class for Outgoing \ Reshipment \ btnConfirm_Click
    #region Outgoing \ Reshipment parameter
    [Serializable]
    public class OutgoingReshipmentParameter
    {
        public Int64 orderID { get; set; }
        public Int32 shipAction { get; set; }
        public string password { get; set; }
        public string remark { get; set; }
        public long currentWarehouseID { get; set; }
        public string userName { get; set; }
        public string newShipnofromISM { get; set; }
        public Int32 userID { get; set; }
        public string errMsg { get; set; }
    }
    #endregion
    //     End Revision--------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     30-Nov-2011    Kerry               Order Processing ReplaceShipment Search Parameters
    [Serializable]
    public class ReplaceShipmentSearchParameters 
    {
        public string ShipNo { get; set; }
        public Int64 ProductSupplimentID { get; set; }
        public Int64 WareHouseID { get; set; }
        public int LoggedinUserID { get; set; }
        public string IsAllowMultiWareHouse { get; set; }
        public bool ISMCheck { get; set; }
        public bool IsError { get; set; }
        public string ErrorMessage { get; set; }
        public string ProductCode { get; set; }
    }

    [Serializable]
    public class ReplaceShipmentParameters 
    {
        public Int64 OrderHeaderID { get; set; }
        public Int64 WareHouseID { get; set; }
        public string LoggedinUserName { get; set; }
        public int UserID { get; set; }
        public string Remarks { get; set; }
        public decimal RetNewShipNo { get; set; }
    }
    //     End Revision--------------------------------------------------------------

    //     Revisions -----------------------------------------------------------------
    //     Date           Name                Description
    //     20-Jan-2012    Kerry               Stock Transfer DropdownList of Courier and Country
    [Serializable]
    public class CourierLite 
    {
        public string CourierName { get; set; }
        public string CourierID { get; set; }
    }

    public class CountryLite 
    {
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
    }
    //     End Revision--------------------------------------------------------------

    [Serializable]
    public class OSAllotmentParameter
    {
        public string orderNo { get; set; }
        public Int64 shipNo { get; set; }
        public DateTime receiptDate { get; set; }
        public string receiptNum { get; set; }
        public int year { get; set; }
        public int week { get; set; }
        public string prodCode { get; set; }
        public string prodName { get; set; }
        public int availableQty { get; set; }
        public decimal fullPrice { get; set; }
        public decimal vat_5 { get; set; }
        public decimal vat_5_5 { get; set; }
        public decimal vat_14 { get; set; }
        public decimal vat_14_5 { get; set; }
        public decimal shipFee { get; set; }
        public decimal paidAmount { get; set; }
        public decimal octroi { get; set; }
        public string currency { get; set; }
        public string paymentMode { get; set; }
        public int qty { get; set; }
        public decimal bv { get; set; }
        public decimal evPoint { get; set; }
        public decimal demandDraftValue { get; set; }
        public string irid { get; set; }
        public string irName { get; set; }
        public string add1 { get; set; }
        public string add2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string zipCode { get; set; }
        public string country { get; set; }
        public string contactHome { get; set; }
        public string contactMobile { get; set; }
        public string email { get; set; }
        public DateTime timeDeliery { get; set; }
        public DateTime datePassed { get; set; }
        public string status { get; set; }
        public int warehouseID { get; set; }
        public int createdBy { get; set; }
    }

    [Serializable]
    public class GLLTemplate
    {
        public int TemplateType { get; set; }
        public string TrackingNo { get; set; }
        public string IRID { get; set; }
        public string IRName { get; set; }
        public string OrderNo { get; set; }
        public decimal ShipNo { get; set; }
        public string ComboProdCode { get; set; }
        public string ProdCode { get; set; }
        public string ProdName { get; set; }
        public int Quantity { get; set; }
        public string CourierID { get; set; }
        public int UserID { get; set; }
        public string OISID { get; set; }
    }
}
