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
using System.Collections;
using System.Collections.Generic;
using System.Data;
using QI.DAL.Entity;

namespace QI.DAL.Provider
{
    internal abstract partial class InventoryProvider : DataAccess
    {
        #region instancing
        #region Class Member Declarations
        private static readonly InventoryProvider _instance = 
            (InventoryProvider)Activator.CreateInstance(
                Type.GetType(Globals.Settings.Inventory.ProviderType));
        #endregion

        /// <summary>
        /// Dummy static constructor to make sure threadsafe initialization is performed.
        /// </summary>
        static InventoryProvider() { }
        
        /// <summary>
        /// internal constructor to prevent multiple instances of this class.
        /// </summary>
        internal InventoryProvider()
        {
            this.ConnectionString = Globals.Settings.Inventory.ConnectionString;
            this.WMSConnectionString = Globals.Settings.WMS.ConnectionString;
            this.EnableCaching = Globals.Settings.Inventory.EnableCaching;
            this.CacheDuration = Globals.Settings.Inventory.CacheDuration;
        }
        
        /// <summary>
        /// Gets the singleton instance of the InventoryProvider
        /// </summary>
        /// <returns>Instance of the InventoryProvider</returns>
        internal static InventoryProvider Instance
        {
            get
            {
                return _instance;
            }
        }
        #endregion

        #region methods for a w b
        
        // Methods that work with A W B
        internal abstract AWBDetails.ListAWBDetails GetAWBs(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetAWBsCount();
        internal abstract AWBDetails GetAWBByID(Int64 shipID, decimal shipNo, string aWB, string courierID);
        
        internal abstract int InsertAWB(AWBDetails aWB);
        internal abstract bool UpdateAWB(AWBDetails aWB);
        internal abstract bool DeleteAWB(Int64 shipID, decimal shipNo, string aWB, string courierID);


        protected virtual AWBDetails GetAWBFromReader(IDataReader reader)
        {
            return new AWBDetails(
                DataAccess.CastTo<Int64>(reader["ShipID"]),
                DataAccess.CastTo<decimal>(reader["ShipNo"]),
                DataAccess.CastTo<string>(reader["AWB"]),
                DataAccess.CastTo<string>(reader["CourierID"]),
                DataAccess.CastTo<decimal?>(reader["Amount"]),
                DataAccess.CastTo<string>(reader["courier"]));
        }

        protected virtual AWBDetails.ListAWBDetails GetAWBCollectionFromReader(IDataReader reader)
        {
            AWBDetails.ListAWBDetails aWB = new AWBDetails.ListAWBDetails();
        
            while (reader.Read())
            {
                aWB.Add(GetAWBFromReader(reader));
            }
            return aWB;
        }
        #endregion

        #region methods for courier
        
        // Methods that work with Courier
        internal abstract CourierDetails.ListCourierDetails GetCouriers(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetCouriersCount();
        internal abstract CourierDetails GetCourierByID(string iD);
        
        internal abstract int InsertCourier(CourierDetails courier);
        internal abstract bool UpdateCourier(CourierDetails courier);
        internal abstract bool DeleteCourier(string iD);


        protected virtual CourierDetails GetCourierFromReader(IDataReader reader)
        {
            //return new CourierDetails(
            //   DataAccess.CastTo<string>(reader["ID"]),
            //   DataAccess.CastTo<string>(reader["IsValid"]),
            //   DataAccess.CastTo<string>(reader["Fullname"]),
            //   DataAccess.CastTo<string>(reader["TrackURL"]),
            //   DataAccess.CastTo<bool?>(reader["AutoAWB"]),
            //   DataAccess.CastTo<bool>(reader["NeedAWB"]),
            //   DataAccess.CastTo<decimal?>(reader["SubCharge"]),
            //   DataAccess.CastTo<decimal?>(reader["MarkUp"]),
            //   DataAccess.CastTo<Byte>(reader["ShowCountryCode"]));

            return new CourierDetails(
                DataAccess.CastTo<string>(reader["ID"]),
                null,
                DataAccess.CastTo<string>(reader["Fullname"]),
                null,
                null,
                false,
                null,
                null,
                0);
        }

        protected virtual CourierDetails.ListCourierDetails GetCourierCollectionFromReader(IDataReader reader)
        {
            CourierDetails.ListCourierDetails courier = new CourierDetails.ListCourierDetails();
        
            while (reader.Read())
            {
                courier.Add(GetCourierFromReader(reader));
            }
            return courier;
        }
        #endregion

        #region methods for d n details
        
        // Methods that work with D N Details
        internal abstract DNDetailDetails.ListDNDetailDetails GetDNDetails(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetDNDetailsCount();
        internal abstract DNDetailDetails GetDNDetailByID(Int64 dNDetailID);
        
        internal abstract int InsertDNDetail(DNDetailDetails dNDetail);
        internal abstract bool UpdateDNDetail(DNDetailDetails dNDetail);
        internal abstract bool DeleteDNDetail(Int64 dNDetailID);


        protected virtual DNDetailDetails GetDNDetailFromReader(IDataReader reader)
        {
            return new DNDetailDetails(
                DataAccess.CastTo<Int64>(reader["DNDetailID"]),
                DataAccess.CastTo<Int64>(reader["DNID"]),
                DataAccess.CastTo<string>(reader["DNNo"]),
                DataAccess.CastTo<string>(reader["SupplierID"]),
                DataAccess.CastTo<int>(reader["MasterLotNo"]),
                DataAccess.CastTo<decimal>(reader["PONo"]),
                DataAccess.CastTo<string>(reader["ProdCode"]),
                DataAccess.CastTo<string>(reader["SubProdCode"]),
                DataAccess.CastTo<Int64>(reader["ProdQuantity"]),
                DataAccess.CastTo<Int64>(reader["SubProdQuantity"]),
                DataAccess.CastTo<string>(reader["UserID"]),
                DataAccess.CastTo<DateTime>(reader["CreateDate"]));
        }

        protected virtual DNDetailDetails.ListDNDetailDetails GetDNDetailCollectionFromReader(IDataReader reader)
        {
            DNDetailDetails.ListDNDetailDetails dNDetail = new DNDetailDetails.ListDNDetailDetails();
        
            while (reader.Read())
            {
                dNDetail.Add(GetDNDetailFromReader(reader));
            }
            return dNDetail;
        }
        #endregion

        #region methods for d n header
        
        // Methods that work with D N Header
        internal abstract DNHeaderDetails.ListDNHeaderDetails GetDNHeaders(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetDNHeadersCount();
        internal abstract DNHeaderDetails GetDNHeaderByID(Int64 dNID);
        
        internal abstract int InsertDNHeader(DNHeaderDetails dNHeader);
        internal abstract bool UpdateDNHeader(DNHeaderDetails dNHeader);
        internal abstract bool DeleteDNHeader(Int64 dNID);


        protected virtual DNHeaderDetails GetDNHeaderFromReader(IDataReader reader)
        {
            return new DNHeaderDetails(
                DataAccess.CastTo<Int64>(reader["DNID"]),
                DataAccess.CastTo<int?>(reader["WarehouseID"]),
                DataAccess.CastTo<string>(reader["DNNo"]),
                DataAccess.CastTo<string>(reader["SupplierID"]),
                DataAccess.CastTo<DateTime>(reader["ReceiveDate"]),
                DataAccess.CastTo<string>(reader["AWBNo"]),
                DataAccess.CastTo<string>(reader["UserID"]),
                DataAccess.CastTo<DateTime>(reader["CreateDate"]),
                DataAccess.CastTo<string>(reader["Remark"]));
        }

        protected virtual DNHeaderDetails.ListDNHeaderDetails GetDNHeaderCollectionFromReader(IDataReader reader)
        {
            DNHeaderDetails.ListDNHeaderDetails dNHeader = new DNHeaderDetails.ListDNHeaderDetails();
        
            while (reader.Read())
            {
                dNHeader.Add(GetDNHeaderFromReader(reader));
            }
            return dNHeader;
        }
        #endregion

        #region methods for p o details
        
        // Methods that work with P O Details
        internal abstract PODetailDetails.ListPODetailDetails GetPODetails(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetPODetailsCount();
        internal abstract PODetailDetails.ListPODetailDetails GetPODetailsPONoSupplierIDMasterLotNo(decimal pONo, string supplierID, int masterLotNo, string sortExpression, int pageIndex, int pageSize); 
        internal abstract int GetPODetailsPONoSupplierIDMasterLotNoCount(decimal pONo, string supplierID, int masterLotNo);
        internal abstract PODetailDetails GetPODetailByID(Int64 pODetailID);
        
        internal abstract int InsertPODetail(PODetailDetails pODetail);
        internal abstract bool UpdatePODetail(PODetailDetails pODetail);
        internal abstract bool DeletePODetail(Int64 pODetailID);


        protected virtual PODetailDetails GetPODetailFromReader(IDataReader reader)
        {
            return new PODetailDetails(
                DataAccess.CastTo<Int64>(reader["PODetailID"]),
                DataAccess.CastTo<decimal>(reader["PONo"]),
                DataAccess.CastTo<string>(reader["SupplierID"]),
                DataAccess.CastTo<int>(reader["MasterLotNo"]),
                DataAccess.CastTo<string>(reader["ProdCode"]),
                DataAccess.CastTo<string>(reader["SubProdCode"]),
                DataAccess.CastTo<Int64>(reader["ProdQuantity"]),
                DataAccess.CastTo<Int64>(reader["SubProdQuantity"]),
                DataAccess.CastTo<decimal>(reader["UnitPrice"]),
                DataAccess.CastTo<decimal>(reader["MintingCost"]),
                DataAccess.CastTo<string>(reader["UserID"]),
                DataAccess.CastTo<DateTime>(reader["CreateDate"]));
        }

        protected virtual PODetailDetails.ListPODetailDetails GetPODetailCollectionFromReader(IDataReader reader)
        {
            PODetailDetails.ListPODetailDetails pODetail = new PODetailDetails.ListPODetailDetails();
        
            while (reader.Read())
            {
                pODetail.Add(GetPODetailFromReader(reader));
            }
            return pODetail;
        }
        #endregion

        #region methods for p o header
        
        // Methods that work with P O Header
        internal abstract POHeaderDetails.ListPOHeaderDetails GetPOHeaders(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetPOHeadersCount();
        internal abstract POStatusDetails.ListPOStatusDetails GetPOStatusListFromPOHeader(decimal pONo, string supplierID, int masterLotNo, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetPOStatusListFromPOHeaderCount(decimal pONo, string supplierID, int masterLotNo);
        internal abstract POHeaderDetails GetPOHeaderByID(decimal pONo, string supplierID, int masterLotNo);
        
        internal abstract int InsertPOHeader(POHeaderDetails pOHeader);
        internal abstract bool UpdatePOHeader(POHeaderDetails pOHeader);
        internal abstract bool DeletePOHeader(decimal pONo, string supplierID, int masterLotNo);
        
        protected virtual POStatusDetails GetPOStatusFromReader(IDataReader reader)
        {
            return new POStatusDetails(
                DataAccess.CastTo<Byte>(reader["Status"]),
                DataAccess.CastTo<string>(reader["Description"]),
                DataAccess.CastTo<DateTime>(reader["DateCreated"]),
                DataAccess.CastTo<Byte>(reader["IsActive"]));
        }

        protected virtual POStatusDetails.ListPOStatusDetails GetPOStatusCollectionFromReader(IDataReader reader)
        {
            POStatusDetails.ListPOStatusDetails pOStatus = new POStatusDetails.ListPOStatusDetails();
        
            while (reader.Read())
            {
                pOStatus.Add(GetPOStatusFromReader(reader));
            }
            return pOStatus;
        }


        protected virtual POHeaderDetails GetPOHeaderFromReader(IDataReader reader)
        {
            return new POHeaderDetails(
                DataAccess.CastTo<decimal>(reader["PONo"]),
                DataAccess.CastTo<string>(reader["SupplierID"]),
                DataAccess.CastTo<int>(reader["MasterLotNo"]),
                DataAccess.CastTo<DateTime>(reader["PODate"]),
                DataAccess.CastTo<Byte>(reader["POPriority"]),
                DataAccess.CastTo<string>(reader["Currency"]),
                DataAccess.CastTo<double>(reader["ExRate"]),
                DataAccess.CastTo<string>(reader["UserID"]),
                DataAccess.CastTo<DateTime>(reader["CreateDate"]),
                DataAccess.CastTo<string>(reader["RefNo"]),
                DataAccess.CastTo<DateTime?>(reader["DeliveryDate"]),
                DataAccess.CastTo<int>(reader["warehouseid"]));
        }

        protected virtual POHeaderDetails.ListPOHeaderDetails GetPOHeaderCollectionFromReader(IDataReader reader)
        {
            POHeaderDetails.ListPOHeaderDetails pOHeader = new POHeaderDetails.ListPOHeaderDetails();
        
            while (reader.Read())
            {
                pOHeader.Add(GetPOHeaderFromReader(reader));
            }
            return pOHeader;
        }
        #endregion

        #region methods for p o log
        
        // Methods that work with P O Log
        internal abstract POLogDetails.ListPOLogDetails GetPOLogs(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetPOLogsCount();
        internal abstract POLogDetails.ListPOLogDetails GetPOLogsPONoSupplierIDMasterLotNo(decimal pONo, string supplierID, int masterLotNo, string sortExpression, int pageIndex, int pageSize); 
        internal abstract int GetPOLogsPONoSupplierIDMasterLotNoCount(decimal pONo, string supplierID, int masterLotNo);
        internal abstract POLogDetails.ListPOLogDetails GetPOLogsStatus(Byte status, string sortExpression, int pageIndex, int pageSize); 
        internal abstract int GetPOLogsStatusCount(Byte status);
        internal abstract POLogDetails GetPOLogByID(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated);
        
        internal abstract int InsertPOLog(POLogDetails pOLog);
        internal abstract bool UpdatePOLog(POLogDetails pOLog);
        internal abstract bool DeletePOLog(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated);


        protected virtual POLogDetails GetPOLogFromReader(IDataReader reader)
        {
            return new POLogDetails(
                DataAccess.CastTo<decimal>(reader["PONo"]),
                DataAccess.CastTo<string>(reader["SupplierID"]),
                DataAccess.CastTo<int>(reader["MasterLotNo"]),
                DataAccess.CastTo<DateTime>(reader["DateCreated"]),
                DataAccess.CastTo<string>(reader["UserID"]),
                DataAccess.CastTo<decimal>(reader["RefPONo"]),
                DataAccess.CastTo<int>(reader["RefMasterLotNo"]),
                DataAccess.CastTo<Int64>(reader["DNID"]),
                DataAccess.CastTo<Byte>(reader["Status"]),
                DataAccess.CastTo<string>(reader["Remark"]));
        }

        protected virtual POLogDetails.ListPOLogDetails GetPOLogCollectionFromReader(IDataReader reader)
        {
            POLogDetails.ListPOLogDetails pOLog = new POLogDetails.ListPOLogDetails();
        
            while (reader.Read())
            {
                pOLog.Add(GetPOLogFromReader(reader));
            }
            return pOLog;
        }
        #endregion

        #region methods for p o status
        
        // Methods that work with P O Statuss
        internal abstract POStatusDetails.ListPOStatusDetails GetPOStatuses(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetPOStatusesCount();
        internal abstract POStatusDetails GetPOStatusByID(Byte status);
        
        internal abstract int InsertPOStatus(POStatusDetails pOStatus);
        internal abstract bool UpdatePOStatus(POStatusDetails pOStatus);
        internal abstract bool DeletePOStatus(Byte status);

        //-----------------------------------------------------------------
        //    GetPOStatusCollectionFromReader already defined above
        //-----------------------------------------------------------------

        #endregion

        #region methods for prod combination
        
        // Methods that work with Prod Combination
        internal abstract ProdCombinationDetails.ListProdCombinationDetails GetProdCombinations(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProdCombinationsCount();
        internal abstract ProdCombinationDetails GetProdCombinationByID(string prodCode, string subProdCode, Byte prodType);
        internal abstract ProdCombinationDetails.ListProdCombinationDetails GetProdCombinationByMainProdCode(string prodCode, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProdCombinationByMainProdCodeCount(string prodCode);
        internal abstract int InsertProdCombination(ProdCombinationDetails prodCombination);
        internal abstract bool UpdateProdCombination(ProdCombinationDetails prodCombination);
        internal abstract bool DeleteProdCombination(string prodCode, string subProdCode, Byte prodType);


        protected virtual ProdCombinationDetails GetProdCombinationFromReader(IDataReader reader)
        {
            return new ProdCombinationDetails(
                DataAccess.CastTo<string>(reader["ProdCode"]),
                DataAccess.CastTo<string>(reader["SubProdCode"]),
                DataAccess.CastTo<decimal>(reader["Quantity"]),
                DataAccess.CastTo<Byte>(reader["ProdType"]),
                DataAccess.CastTo<DateTime>(reader["DateCreated"]),
                DataAccess.CastTo<string>(reader["UserID"]));
        }

        protected virtual ProdCombinationDetails.ListProdCombinationDetails GetProdCombinationCollectionFromReader(IDataReader reader)
        {
            ProdCombinationDetails.ListProdCombinationDetails prodCombination = new ProdCombinationDetails.ListProdCombinationDetails();
        
            while (reader.Read())
            {
                prodCombination.Add(GetProdCombinationFromReader(reader));
            }
            return prodCombination;
        }
        #endregion

        #region methods for product
        
        // Methods that work with Product
        internal abstract ProductDetails.ListProductDetails GetProducts(string sortExpression, int pageIndex, int pageSize);
        internal abstract ProductDetails.ListProductDetails GetProductsQNDB();
        internal abstract int GetProductsCount();
        internal abstract ProductDetails GetProductByID(string prodCode);
        internal abstract bool IsProductCodeAvailable(string prodCode);
        //add by raymond chiu on 2010-Jan-04
        internal abstract bool IsSupplierIDAvailable(string supplierID);
        internal abstract int InsertProduct(ProductDetails product);
        internal abstract bool UpdateProduct(ProductDetails product);
        internal abstract bool DeleteProduct(string prodCode);


        protected virtual ProductDetails GetProductFromReader(IDataReader reader)
        {
            return new ProductDetails(
                DataAccess.CastTo<string>(reader["ProdCode"]),
                DataAccess.CastTo<string>(reader["ProdName"]),
                DataAccess.CastTo<string>(reader["MintName"]),
                DataAccess.CastTo<string>(reader["Category"]),
                DataAccess.CastTo<bool?>(reader["Discontinued"]),
                DataAccess.CastTo<int>(reader["Availability"]),
                DataAccess.CastTo<string>(reader["AvailCode"]),
                DataAccess.CastTo<string>(reader["FinishDesc"]),
                DataAccess.CastTo<string>(reader["GoldContent"]),
                DataAccess.CastTo<string>(reader["SilverContent"]),
                DataAccess.CastTo<string>(reader["PlatinumContent"]),
                DataAccess.CastTo<decimal?>(reader["Denomination"]),
                DataAccess.CastTo<string>(reader["DenomUnit"]),
                DataAccess.CastTo<Int64>(reader["Mintage"]),
                DataAccess.CastTo<string>(reader["Designer"]),
                DataAccess.CastTo<DateTime?>(reader["IssueDate"]),
                DataAccess.CastTo<string>(reader["IssueAuth"]),
                DataAccess.CastTo<string>(reader["EndorseAuth"]),
                DataAccess.CastTo<byte[]>(reader["ProdTop"]),
                DataAccess.CastTo<byte[]>(reader["ProdSide"]),
                DataAccess.CastTo<bool>(reader["AvailCV"]),
                DataAccess.CastTo<bool>(reader["AvailforOrder"]),
                DataAccess.CastTo<string>(reader["ProdImageSide"]),
                DataAccess.CastTo<string>(reader["ProdImageTop"]),
                DataAccess.CastTo<string>(reader["ProdThumbNail"]),
                DataAccess.CastTo<string>(reader["Theme"]),
                DataAccess.CastTo<string>(reader["Edge"]),
                DataAccess.CastTo<Byte>(reader["SpecialFlag"]),
                DataAccess.CastTo<bool?>(reader["AvailforCan"]),
                DataAccess.CastTo<Byte?>(reader["OnPromo"]),
                DataAccess.CastTo<decimal?>(reader["UnitPrice"]),
                DataAccess.CastTo<decimal?>(reader["MintingCost"]),
                DataAccess.CastTo<string>(reader["Diameter"]),
                DataAccess.CastTo<string>(reader["Weight"]),
                DataAccess.CastTo<bool>(reader["AlertFlag"]),
                DataAccess.CastTo<int>(reader["AlertLevel"]),
                DataAccess.CastTo<Int64?>(reader["CurrentQuantity"]),
                DataAccess.CastTo<string>(reader["ProdGroup"]),
                DataAccess.CastTo<int>(reader["StockAlertlevel"]),
                DataAccess.CastTo<bool?>(reader["StockAlertFlag"]));
        }

        protected virtual ProductDetails.ListProductDetails GetProductCollectionFromReader(IDataReader reader)
        {
            ProductDetails.ListProductDetails product = new ProductDetails.ListProductDetails();
        
            while (reader.Read())
            {
                product.Add(GetProductFromReader(reader));
            }
            return product;
        }
        #endregion

        #region methods for sub prod inventory
        
        // Methods that work with Sub Prod Inventory
        internal abstract SubProdInventoryDetails.ListSubProdInventoryDetails GetSubProdInventories(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetSubProdInventoriesCount();
        internal abstract SubProdInventoryDetails GetSubProdInventoryByID(string subProdCode, int warehouseID);
        
        internal abstract int InsertSubProdInventory(SubProdInventoryDetails subProdInventory);
        internal abstract bool UpdateSubProdInventory(SubProdInventoryDetails subProdInventory);
        internal abstract bool DeleteSubProdInventory(string subProdCode, int warehouseID);


        protected virtual SubProdInventoryDetails GetSubProdInventoryFromReader(IDataReader reader)
        {
            return new SubProdInventoryDetails(
                DataAccess.CastTo<string>(reader["SubProdCode"]),
                DataAccess.CastTo<int>(reader["WarehouseID"]),
                DataAccess.CastTo<decimal>(reader["CurrentQuantity"]),
                DataAccess.CastTo<decimal>(reader["ReserveQuantity"]),
                DataAccess.CastTo<Int64?>(reader["DefectQuantity"]),
                DataAccess.CastTo<decimal?>(reader["RepairQuantity"]),
                DataAccess.CastTo<string>(reader["MeasureUnit"]),
                DataAccess.CastTo<DateTime?>(reader["DateCreated"]),
                DataAccess.CastTo<decimal?>(reader["PendingQty"]),
                DataAccess.CastTo<decimal?>(reader["RPendingQty"]));
        }

        protected virtual SubProdInventoryDetails.ListSubProdInventoryDetails GetSubProdInventoryCollectionFromReader(IDataReader reader)
        {
            SubProdInventoryDetails.ListSubProdInventoryDetails subProdInventory = new SubProdInventoryDetails.ListSubProdInventoryDetails();
        
            while (reader.Read())
            {
                subProdInventory.Add(GetSubProdInventoryFromReader(reader));
            }
            return subProdInventory;
        }
        #endregion

        #region methods for suppliers
        
        // Methods that work with Suppliers
        internal abstract SupplierDetails.ListSupplierDetails GetSuppliers(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetSuppliersCount();
        internal abstract SupplierDetails GetSupplierByID(string supplierID);
        
        internal abstract int InsertSupplier(SupplierDetails supplier);
        internal abstract bool UpdateSupplier(SupplierDetails supplier);
        internal abstract bool DeleteSupplier(string supplierID);


        protected virtual SupplierDetails GetSupplierFromReader(IDataReader reader)
        {
            // add by raymond chiu on 31-Dec-2009
            return new SupplierDetails(
                DataAccess.CastTo<string>(reader["SupplierID"]),
                DataAccess.CastTo<string>(reader["SupplierName"]),
                DataAccess.CastTo<int>(reader["LastPONo"]),
                DataAccess.CastTo<string>(reader["ContactPerson"]),
                DataAccess.CastTo<string>(reader["TelNo"]),
                DataAccess.CastTo<string>(reader["FaxNo"]),
                DataAccess.CastTo<string>(reader["Email"]),
                DataAccess.CastTo<string>(reader["Addr1"]),
                DataAccess.CastTo<string>(reader["Addr2"]),
                DataAccess.CastTo<string>(reader["City"]),
                DataAccess.CastTo<string>(reader["State"]),
                DataAccess.CastTo<string>(reader["CountryCode"]),
                DataAccess.CastTo<string>(reader["ZipCode"]),
                DataAccess.CastTo<string>(reader["Currency"]),
                DataAccess.CastTo<Byte>(reader["IsActive"])
                );
                //DataAccess.CastTo<Byte>(reader["IsMLAvailable"]),
                //DataAccess.CastTo<Byte>(reader["IsMInvAvailable"]),
                //DataAccess.CastTo<Byte?>(reader["IsDummy"]),
                //DataAccess.CastTo<Byte?>(reader["IsShowDetail"])

            //return new SupplierDetails(
            //   DataAccess.CastTo<string>(reader["SupplierID"]),
            //   DataAccess.CastTo<string>(reader["SupplierName"]),
            //   0,
            //   null,
            //  null,
            //  null,
            //  null,
            //  null,
            //  null,
            //  null,
            //  null,
            //  null,
            //  null,
            //  null,
            //  0,
            //  0,
            //  0,
            //  0,
            //  0);
        }

        protected virtual SupplierDetails.ListSupplierDetails GetSupplierCollectionFromReader(IDataReader reader)
        {
            SupplierDetails.ListSupplierDetails supplier = new SupplierDetails.ListSupplierDetails();
        
            while (reader.Read())
            {
                supplier.Add(GetSupplierFromReader(reader));
            }
            return supplier;
        }
        #endregion

        #region methods for transactions
        
        // Methods that work with Transactions
        internal abstract TransactionDetails.ListTransactionDetails GetTransactions(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetTransactionsCount();
        internal abstract TransactionDetails GetTransactionByID(Int64 transactionID);
        
        internal abstract int InsertTransaction(TransactionDetails transaction);
        internal abstract bool UpdateTransaction(TransactionDetails transaction);
        internal abstract bool DeleteTransaction(Int64 transactionID);


        protected virtual TransactionDetails GetTransactionFromReader(IDataReader reader)
        {
            return new TransactionDetails(
                DataAccess.CastTo<Int64>(reader["TransactionID"]),
                DataAccess.CastTo<int>(reader["WarehouseID"]),
                DataAccess.CastTo<int>(reader["TransType"]),
                DataAccess.CastTo<decimal?>(reader["ShipNo"]),
                DataAccess.CastTo<Int64?>(reader["InvID"]),
                DataAccess.CastTo<Int64?>(reader["DNID"]),
                DataAccess.CastTo<Int64?>(reader["SSEID"]),
                DataAccess.CastTo<string>(reader["SupplierID"]),
                DataAccess.CastTo<decimal?>(reader["PONo"]),
                DataAccess.CastTo<int?>(reader["MasterLotNo"]),
                DataAccess.CastTo<string>(reader["ProdCode"]),
                DataAccess.CastTo<string>(reader["SubProdCode"]),
                DataAccess.CastTo<Int64>(reader["ProdQuantity"]),
                DataAccess.CastTo<decimal>(reader["SubProdQuantity"]),
                DataAccess.CastTo<DateTime>(reader["TransDate"]),
                DataAccess.CastTo<DateTime>(reader["CreateDate"]),
                DataAccess.CastTo<string>(reader["UserID"]),
                DataAccess.CastTo<Byte>(reader["IsActive"]),
                DataAccess.CastTo<string>(reader["Remark"]),
                DataAccess.CastTo<Int64?>(reader["AvailableOB"]),
                DataAccess.CastTo<Int64?>(reader["ReserveOB"]));
        }

        protected virtual TransactionDetails.ListTransactionDetails GetTransactionCollectionFromReader(IDataReader reader)
        {
            TransactionDetails.ListTransactionDetails transaction = new TransactionDetails.ListTransactionDetails();
        
            while (reader.Read())
            {
                transaction.Add(GetTransactionFromReader(reader));
            }
            return transaction;
        }
        #endregion

        #region methods for valid country
        
        // Methods that work with Valid Country
        internal abstract ValidCountryDetails.ListValidCountryDetails GetValidCountries(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetValidCountriesCount();
        internal abstract ValidCountryDetails.ListValidCountryDetails GetValidCountries(string countryCode, string sortExpression, int pageIndex, int pageSize); 
        internal abstract int GetValidCountriesCount(string countryCode);
        internal abstract ValidCountryDetails GetValidCountryByID(string countryCode);

        internal abstract string GetCoutryCode(string countryName);
        
        internal abstract int InsertValidCountry(ValidCountryDetails validCountry);
        internal abstract bool UpdateValidCountry(ValidCountryDetails validCountry);
        internal abstract bool DeleteValidCountry(string countryCode);


        protected virtual ValidCountryDetails GetValidCountryFromReader(IDataReader reader)
        {
            //return new ValidCountryDetails(
            //    DataAccess.CastTo<string>(reader["CountryCode"]),
            //    DataAccess.CastTo<string>(reader["CountryName"]),
            //    DataAccess.CastTo<string>(reader["LongName"]),
            //    DataAccess.CastTo<string>(reader["ShortName"]),
            //    DataAccess.CastTo<Byte>(reader["CountryGroup"]),
            //    DataAccess.CastTo<string>(reader["ZipCodeFlag"]),
            //    DataAccess.CastTo<string>(reader["StatusFlag"]),
            //    DataAccess.CastTo<string>(reader["Nationality"]),
            //    DataAccess.CastTo<Byte>(reader["ShipFlag"]),
            //    DataAccess.CastTo<string>(reader["ISOCode"]),
            //    DataAccess.CastTo<string>(reader["PhoneCountryCode"]),
            //    DataAccess.CastTo<bool>(reader["OPFlag"]),
            //    DataAccess.CastTo<bool>(reader["UTCFlag"]),
            //    DataAccess.CastTo<Byte?>(reader["ZoneFlag"]),
            //    DataAccess.CastTo<Byte>(reader["ComChequeFlag"]),
            //    DataAccess.CastTo<string>(reader["Currency"]),
            //    DataAccess.CastTo<Byte?>(reader["IsCCAllowed"]));

            return new ValidCountryDetails(
                DataAccess.CastTo<string>(reader["CountryCode"]),
                DataAccess.CastTo<string>(reader["CountryName"]),
                null,
                null,
                0,
                null,
                null,
                null,
                0,
                null,
                null,
                false,
                false,
                null,
                0,
                null,
                null);
        }

        protected virtual ValidCountryDetails.ListValidCountryDetails GetValidCountryCollectionFromReader(IDataReader reader)
        {
            ValidCountryDetails.ListValidCountryDetails validCountry = new ValidCountryDetails.ListValidCountryDetails();
            //add by raymond chiu on 2010-Jan-05
            //validCountry.Add(new ValidCountryDetails(
            //    "   ",
            //    "Select Country",
            //    null,
            //    null,
            //    0,
            //    null,
            //    null,
            //    null,
            //    0,
            //    null,
            //    null,
            //    false,
            //    false,
            //    null,
            //    0,
            //    null,
            //    null));

            while (reader.Read())
            {
                validCountry.Add(GetValidCountryFromReader(reader));
            }
            
            return validCountry;
        }
        #endregion

        #region methods for valid trans types
        
        // Methods that work with Valid Trans Types
        internal abstract ValidTransTypeDetails.ListValidTransTypeDetails GetValidTransTypes(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetValidTransTypesCount();
        internal abstract ValidTransTypeDetails GetValidTransTypeByID(int transType);
        
        internal abstract int InsertValidTransType(ValidTransTypeDetails validTransType);
        internal abstract bool UpdateValidTransType(ValidTransTypeDetails validTransType);
        internal abstract bool DeleteValidTransType(int transType);


        protected virtual ValidTransTypeDetails GetValidTransTypeFromReader(IDataReader reader)
        {
            return new ValidTransTypeDetails(
                DataAccess.CastTo<int>(reader["TransType"]),
                DataAccess.CastTo<string>(reader["Description"]),
                DataAccess.CastTo<int>(reader["InOutFlag"]),
                DataAccess.CastTo<int>(reader["ReserveInOutFlag"]),
                DataAccess.CastTo<int>(reader["DefectInOutFlag"]),
                DataAccess.CastTo<DateTime>(reader["DateCreated"]),
                DataAccess.CastTo<Byte>(reader["IsActive"]),
                DataAccess.CastTo<int>(reader["PInOutFlag"]),
                DataAccess.CastTo<int>(reader["PReserveInOutFlag"]));
        }

        protected virtual ValidTransTypeDetails.ListValidTransTypeDetails GetValidTransTypeCollectionFromReader(IDataReader reader)
        {
            ValidTransTypeDetails.ListValidTransTypeDetails validTransType = new ValidTransTypeDetails.ListValidTransTypeDetails();
        
            while (reader.Read())
            {
                validTransType.Add(GetValidTransTypeFromReader(reader));
            }
            return validTransType;
        }
        #endregion

        #region methods for valid ware house
        
        // Methods that work with Valid Ware House
        internal abstract ValidWareHouseDetails.ListValidWareHouseDetails GetValidWareHouses(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetValidWareHousesCount();
        internal abstract ValidWareHouseDetails GetValidWareHouseByID(int wareHouseID);
        
        internal abstract int InsertValidWareHouse(ValidWareHouseDetails validWareHouse);
        internal abstract bool UpdateValidWareHouse(ValidWareHouseDetails validWareHouse);
        internal abstract bool DeleteValidWareHouse(int wareHouseID);


        protected virtual ValidWareHouseDetails GetValidWareHouseFromReader(IDataReader reader)
        {
            //return new ValidWareHouseDetails(
            //    DataAccess.CastTo<int>(reader["WareHouseID"]),
            //    DataAccess.CastTo<string>(reader["Description"]),
            //    DataAccess.CastTo<int?>(reader["IsActive"]),
            //    DataAccess.CastTo<string>(reader["CountryId"]),
            //    DataAccess.CastTo<int?>(reader["IsRepPickup"]),
            //    DataAccess.CastTo<int?>(reader["IsAllowShip"]));

            return new ValidWareHouseDetails(
               DataAccess.CastTo<int>(reader["WareHouseID"]),
               DataAccess.CastTo<string>(reader["Description"]),
               null,
               DataAccess.CastTo<string>(reader["CountryId"]),
               null,
               null);
        }

        protected virtual ValidWareHouseDetails.ListValidWareHouseDetails GetValidWareHouseCollectionFromReader(IDataReader reader)
        {
            ValidWareHouseDetails.ListValidWareHouseDetails validWareHouse = new ValidWareHouseDetails.ListValidWareHouseDetails();
        
            while (reader.Read())
            {
                validWareHouse.Add(GetValidWareHouseFromReader(reader));
            }
            return validWareHouse;
        }
        #endregion

        protected virtual ReturnListDetails GetReturnListFromReader(IDataReader reader)
        {
            return new ReturnListDetails(
                DataAccess.CastTo<string>(reader["ShipNo"]),
                DataAccess.CastTo<string>(reader["IRID"]),
                DataAccess.CastTo<string>(reader["TCEXT"]),
                DataAccess.CastTo<string>(reader["OrderNum"]),
                DataAccess.CastTo<int>(reader["ItemNo"]),
                DataAccess.CastTo<string>(reader["CanNo"]),
                DataAccess.CastTo<string>(reader["PType"]),
                DataAccess.CastTo<string>(reader["Year"]),
                DataAccess.CastTo<string>(reader["Week"]),
                DataAccess.CastTo<DateTime>(reader["ReturnDate"]),
                DataAccess.CastTo<string>(reader["Remark"]),
                DataAccess.CastTo<string>(reader["ProdName"]),
                DataAccess.CastTo<string>(reader["ProdCode"]),
                DataAccess.CastTo<string>(reader["CountryName"]),
                DataAccess.CastTo<string>(reader["AWB"]),
                DataAccess.CastTo<string>(reader["ContactNo_Home"]),
                DataAccess.CastTo<string>(reader["ContactNo_Mobile"]),
                DataAccess.CastTo<string>(reader["ContactNo_Office"]),
                DataAccess.CastTo<string>(reader["RecipientName"]),
                DataAccess.CastTo<string>(reader["Email"]));
        }

        protected virtual ReturnListDetails.ListReturnDetails GetReturnListCollectionFromReader(IDataReader reader)
        {
            ReturnListDetails.ListReturnDetails returnList = new ReturnListDetails.ListReturnDetails();

            while (reader.Read())
            {
                returnList.Add(GetReturnListFromReader(reader));
            }
            return returnList;
        }
    }
}