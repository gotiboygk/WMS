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
    internal abstract partial class WMSProvider : DataAccess
    {
        #region instancing
        #region Class Member Declarations
        private static readonly WMSProvider _instance =
            (WMSProvider)Activator.CreateInstance(
                Type.GetType(Globals.Settings.WMS.ProviderType));
        #endregion

        /// <summary>
        /// Dummy static constructor to make sure threadsafe initialization is performed.
        /// </summary>
        static WMSProvider() { }

        /// <summary>
        /// internal constructor to prevent multiple instances of this class.
        /// </summary>
        internal WMSProvider()
        {
            this.ConnectionString = Globals.Settings.WMS.ConnectionString;
            this.EnableCaching = Globals.Settings.WMS.EnableCaching;
            this.CacheDuration = Globals.Settings.WMS.CacheDuration;
        }

        /// <summary>
        /// Gets the singleton instance of the WMSProvider
        /// </summary>
        /// <returns>Instance of the WMSProvider</returns>
        internal static WMSProvider Instance
        {
            get
            {
                return _instance;
            }
        }
        #endregion

        #region methods for vw_ inventory_ combo

        // Methods that work with vw_ Inventory_ Combo
        internal abstract InventoryComboDetails.ListInventoryComboDetails GetInventoryCombos(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoryCombosCount();
        internal abstract InventoryComboDetails.ListInventoryComboDetails GetInventoryCombosProductSupplementID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoryCombosProductSupplementIDCount(Int64 productSupplimentID);
        internal abstract InventoryComboDetails.ListInventoryComboDetails GetInventoryCombosSubProductSupplementID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoryCombosSubProductSupplementIDCount(Int64 productSupplimentID);
        internal abstract InventoryComboDetails GetInventoryComboByID(string prodCode, string subProdCode, Byte prodType);

        internal abstract int InsertInventoryCombo(InventoryComboDetails vw_Inventory_Combo);
        internal abstract bool UpdateInventoryCombo(InventoryComboDetails vw_Inventory_Combo);
        internal abstract bool DeleteInventoryCombo(string prodCode, string subProdCode, Byte prodType);


        protected virtual InventoryComboDetails GetInventoryComboFromReader(IDataReader reader)
        {
            return new InventoryComboDetails(
                DataAccess.CastTo<string>(reader["ProdCode"]),
                DataAccess.CastTo<string>(reader["SubProdCode"]),
                DataAccess.CastTo<Byte>(reader["ProdType"]),
                DataAccess.CastTo<decimal>(reader["Quantity"]),
                DataAccess.CastTo<Int64?>(reader["ProductSupplementID"]),
                DataAccess.CastTo<Int64?>(reader["SubProductSupplementID"]),
                DataAccess.CastTo<string>(reader["ProdName"]),
                DataAccess.CastTo<string>(reader["SubProdName"]),
                DataAccess.CastTo<int?>(reader["AvailableQty"]),
                DataAccess.CastTo<decimal?>(reader["AvailableComboQty"]));
        }

        protected virtual InventoryComboDetails.ListInventoryComboDetails GetInventoryComboCollectionFromReader(IDataReader reader)
        {
            InventoryComboDetails.ListInventoryComboDetails vw_Inventory_Combo = new InventoryComboDetails.ListInventoryComboDetails();

            while (reader.Read())
            {
                vw_Inventory_Combo.Add(GetInventoryComboFromReader(reader));
            }
            return vw_Inventory_Combo;
        }
        #endregion

        #region methods for w m s_ account status

        // Methods that work with W M S_ Account Status
        internal abstract AccountStatusDetails.ListAccountStatusDetails GetAccountStatuses(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetAccountStatusesCount();
        internal abstract AccountStatusDetails GetAccountStatusByID(string status);

        internal abstract int InsertAccountStatus(AccountStatusDetails wMS_AccountStatus);
        internal abstract bool UpdateAccountStatus(AccountStatusDetails wMS_AccountStatus);
        internal abstract bool DeleteAccountStatus(string status);


        protected virtual AccountStatusDetails GetAccountStatusFromReader(IDataReader reader)
        {
            return new AccountStatusDetails(
                DataAccess.CastTo<string>(reader["Status"]),
                DataAccess.CastTo<string>(reader["Description"]));
        }

        protected virtual AccountStatusDetails.ListAccountStatusDetails GetAccountStatusCollectionFromReader(IDataReader reader)
        {
            AccountStatusDetails.ListAccountStatusDetails wMS_AccountStatus = new AccountStatusDetails.ListAccountStatusDetails();

            while (reader.Read())
            {
                wMS_AccountStatus.Add(GetAccountStatusFromReader(reader));
            }
            return wMS_AccountStatus;
        }
        #endregion

        #region methods for w m s_ alert type

        // Methods that work with W M S_ Alert Type
        internal abstract AlertTypeDetails.ListAlertTypeDetails GetAlertTypes(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetAlertTypesCount();
        internal abstract AlertTypeDetails.ListAlertTypeDetails GetAlertTypesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetAlertTypesUpdatedByCount(int userID);
        internal abstract AlertTypeDetails.ListAlertTypeDetails GetAlertTypesRoleID(int roleID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetAlertTypesRoleIDCount(int roleID);
        internal abstract AlertTypeDetails GetAlertTypeByID(int alertTypeID);

        internal abstract int InsertAlertType(AlertTypeDetails wMS_AlertType);
        internal abstract bool UpdateAlertType(AlertTypeDetails wMS_AlertType);
        internal abstract bool DeleteAlertType(int alertTypeID);


        protected virtual AlertTypeDetails GetAlertTypeFromReader(IDataReader reader)
        {
            return new AlertTypeDetails(
                DataAccess.CastTo<int>(reader["AlertTypeID"]),
                DataAccess.CastTo<string>(reader["AlertType"]),
                DataAccess.CastTo<string>(reader["Messege"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<int?>(reader["RoleID"]),
                DataAccess.CastTo<Byte?>(reader["flag"]));
        }

        protected virtual AlertTypeDetails.ListAlertTypeDetails GetAlertTypeCollectionFromReader(IDataReader reader)
        {
            AlertTypeDetails.ListAlertTypeDetails wMS_AlertType = new AlertTypeDetails.ListAlertTypeDetails();

            while (reader.Read())
            {
                wMS_AlertType.Add(GetAlertTypeFromReader(reader));
            }
            return wMS_AlertType;
        }
        #endregion

        #region methods for w m s_ audit

        // Methods that work with W M S_ Audit
        internal abstract AuditDetails.ListAuditDetails GetAudits(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetAuditsCount();
        internal abstract AuditDetails.ListAuditDetails GetAuditsUserID(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetAuditsUserIDCount(int userID);
        internal abstract AuditDetails GetAuditByID(Int64 auditID);

        internal abstract Int64 InsertAudit(AuditDetails wMS_Audit);
        internal abstract bool UpdateAudit(AuditDetails wMS_Audit);
        internal abstract bool UpdateAudit(Int64 auditID, DateTime logoutTime);
        internal abstract bool DeleteAudit(Int64 auditID);


        protected virtual AuditDetails GetAuditFromReader(IDataReader reader)
        {
            return new AuditDetails(
                DataAccess.CastTo<Int64>(reader["AuditID"]),
                DataAccess.CastTo<int?>(reader["UserID"]),
                DataAccess.CastTo<DateTime?>(reader["LoginTime"]),
                DataAccess.CastTo<DateTime?>(reader["LogoutTime"]),
                DataAccess.CastTo<string>(reader["IP"]));
        }

        protected virtual AuditDetails.ListAuditDetails GetAuditCollectionFromReader(IDataReader reader)
        {
            AuditDetails.ListAuditDetails wMS_Audit = new AuditDetails.ListAuditDetails();

            while (reader.Read())
            {
                wMS_Audit.Add(GetAuditFromReader(reader));
            }
            return wMS_Audit;
        }
        #endregion

        #region methods for WMS_StockRelease_Shipments
        internal abstract WMS_GetSRBatchno_Details.ListWMS_GetSRBatchno_Details GetSRBatchno(string courier, int? WarehouseID, string sortExpression, int pageIndex, int maximumRows);
        internal abstract bool InsertWMS_StockRelease_Shipments(WMS_StockRelease_Shipments_Details wMS_StockRelease_Shipments);
        internal abstract int GetSRBatchnoCount(string courier, int? WarehouseID);

        #endregion

        #region methods for w m s_ b o m

        // Methods that work with W M S_ B O M
        internal abstract BOMDetails.ListBOMDetails GetBOMs(string sortExpression, int pageIndex, int pageSize);


        internal abstract int GetBOMsCount();
        internal abstract BOMDetails.ListBOMDetails GetBOMs(Int64 productID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetBOMsCount(Int64 productID);
        internal abstract BOMDetails.ListBOMDetails GetBOMsAssemblyID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);

        internal abstract BOMDetails.ListBOMDetails GetBOMsAssemblyIDLevel1(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);

        internal abstract int GetBOMsAssemblyIDCount(Int64 productSupplimentID);
        internal abstract int GetMaxBOMLevelByAssemblyID(Int64 productSupplimentID);
        internal abstract BOMDetails.ListBOMDetails GetBOMsProductID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetBOMsProductIDCount(Int64 productSupplimentID);
        internal abstract BOMDetails GetBOMByID(Int64 productID, Int64 assemblyid);
        internal abstract string[] GetCheckBOMByID(Int64 productID, Int64 assemblyid);

        internal abstract BOMDetails.ListBOMDetails GetBOMbyComponent(Int64 ProductID);
        internal abstract BOMDetails.ListBOMDetails GetBOMsPOLevel1(long orderlineid);

        internal abstract int InsertBOM(BOMDetails wMS_BOM);

        internal abstract bool UpdateBOM(BOMDetails wMS_BOM);
        internal abstract bool DeleteBOM(Int64 productID);
        internal abstract bool DeleteBOM(Int64 productID, Int64 assemblyID);



        protected virtual BOMDetails GetBOMFromReader(IDataReader reader)
        {
            return new BOMDetails(
                DataAccess.CastTo<Int64>(reader["ProductID"]),
                DataAccess.CastTo<Int64?>(reader["AssemblyID"]),
                DataAccess.CastTo<int>(reader["Qty"]),
                DataAccess.CastTo<int>(reader["RootQty"]),
                DataAccess.CastTo<int>(reader["Level"]),
                DataAccess.CastTo<string>(reader["Path"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual BOMDetails.ListBOMDetails GetBOMCollectionFromReader(IDataReader reader)
        {
            BOMDetails.ListBOMDetails wMS_BOM = new BOMDetails.ListBOMDetails();

            while (reader.Read())
            {
                wMS_BOM.Add(GetBOMFromReader(reader));
            }
            return wMS_BOM;
        }
        #endregion

        #region methods for w m s_ change log

        // Methods that work with W M S_ Change Log
        internal abstract ChangeLogDetails.ListChangeLogDetails GetChangeLogs(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetChangeLogsCount();
        internal abstract ChangeLogDetails.ListChangeLogDetails GetChangeLogsModuleID(int moduleID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetChangeLogsModuleIDCount(int moduleID);
        internal abstract ChangeLogDetails.ListChangeLogDetails GetChangeLogsUserID(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetChangeLogsUserIDCount(int userID);
        internal abstract ChangeLogDetails GetChangeLogByID(Int64 logID);

        internal abstract int InsertChangeLog(ChangeLogDetails wMS_ChangeLog);
        internal abstract bool UpdateChangeLog(ChangeLogDetails wMS_ChangeLog);
        internal abstract bool DeleteChangeLog(Int64 logID);


        protected virtual ChangeLogDetails GetChangeLogFromReader(IDataReader reader)
        {
            return new ChangeLogDetails(
                DataAccess.CastTo<Int64>(reader["LogID"]),
                DataAccess.CastTo<DateTime?>(reader["LogDate"]),
                DataAccess.CastTo<int?>(reader["ModuleID"]),
                DataAccess.CastTo<int?>(reader["UserID"]),
                DataAccess.CastTo<string>(reader["Submodule"]),
                DataAccess.CastTo<string>(reader["Action"]),
                DataAccess.CastTo<string>(reader["Description"]));
        }

        protected virtual ChangeLogDetails.ListChangeLogDetails GetChangeLogCollectionFromReader(IDataReader reader)
        {
            ChangeLogDetails.ListChangeLogDetails wMS_ChangeLog = new ChangeLogDetails.ListChangeLogDetails();

            while (reader.Read())
            {
                wMS_ChangeLog.Add(GetChangeLogFromReader(reader));
            }
            return wMS_ChangeLog;
        }
        #endregion

        #region methods for w m s_ category

        // Methods that work with W M S_ Category
        internal abstract CategoryDetails.ListCategoryDetails GetCategories(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetCategoriesCount();
        internal abstract CategoryDetails.ListCategoryDetails GetCategoriesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetCategoriesUpdatedByCount(int userID);
        internal abstract CategoryDetails GetCategoryByID(int categoryID);

        internal abstract int InsertCategory(CategoryDetails wMS_Category);
        internal abstract bool UpdateCategory(CategoryDetails wMS_Category);
        internal abstract bool DeleteCategory(int categoryID);


        protected virtual CategoryDetails GetCategoryFromReader(IDataReader reader)
        {
            return new CategoryDetails(
                DataAccess.CastTo<int>(reader["CategoryID"]),
                DataAccess.CastTo<string>(reader["Category"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<string>(reader["Description"]));
        }

        protected virtual CategoryDetails.ListCategoryDetails GetCategoryCollectionFromReader(IDataReader reader)
        {
            CategoryDetails.ListCategoryDetails wMS_Category = new CategoryDetails.ListCategoryDetails();

            while (reader.Read())
            {
                wMS_Category.Add(GetCategoryFromReader(reader));
            }
            return wMS_Category;
        }
        #endregion

        #region methods for w m s_ class of goods

        // Methods that work with W M S_ Class Of Goods
        internal abstract ClassOfGoodDetails.ListClassOfGoodDetails GetClassOfGoods(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetClassOfGoodsCount();
        internal abstract ClassOfGoodDetails.ListClassOfGoodDetails GetClassOfGoodsUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetClassOfGoodsUpdatedByCount(int userID);
        internal abstract ClassOfGoodDetails GetClassOfGoodByID(int classID);

        internal abstract int InsertClassOfGood(ClassOfGoodDetails wMS_ClassOfGood);
        internal abstract bool UpdateClassOfGood(ClassOfGoodDetails wMS_ClassOfGood);
        internal abstract bool DeleteClassOfGood(int classID);


        protected virtual ClassOfGoodDetails GetClassOfGoodFromReader(IDataReader reader)
        {
            return new ClassOfGoodDetails(
                DataAccess.CastTo<int>(reader["ClassID"]),
                DataAccess.CastTo<string>(reader["Class"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<string>(reader["Description"]));
        }

        protected virtual ClassOfGoodDetails.ListClassOfGoodDetails GetClassOfGoodCollectionFromReader(IDataReader reader)
        {
            ClassOfGoodDetails.ListClassOfGoodDetails wMS_ClassOfGood = new ClassOfGoodDetails.ListClassOfGoodDetails();

            while (reader.Read())
            {
                wMS_ClassOfGood.Add(GetClassOfGoodFromReader(reader));
            }
            return wMS_ClassOfGood;
        }
        #endregion

        #region methods for w m s_ inventory

        // Methods that work with W M S_ Inventory
        internal abstract InventoryDetails.ListInventoryDetails GetInventories(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesCount();

        internal abstract InventoryDetails.ListInventoryDetails GetInventories(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesCount(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory);

        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesLocationID(Int64 locationID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesLocationIDCount(Int64 locationID, bool CheckOnlyAvailableInventory);

        internal abstract InventoryDetails.ListInventoryDetails GetInventories(Int64 locationFrom, Int64 locationTo, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesCount(Int64 locationFrom, Int64 locationTo, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory);

        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID);
        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentID(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory);
        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesStockTypeID(int stockTypeId, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesStockTypeIDCount(int stockTypeId);
        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesSubStockTypeID(int stockTypeId, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesSubStockTypeIDCount(int stockTypeId);
        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesUOM(int uOMID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesUOMCount(int uOMID);
        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesUpdatedByCount(int userID);



        internal abstract InventoryDetails.ListInventoryDetails GetInventoriesOrderlineID(Int64 orderlineID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetInventoriesOrderlineIDCount(Int64 orderlineID, bool CheckOnlyAvailableInventory);


        internal abstract InventoryDetails GetInventoryByID(string lMID);

        internal abstract int InsertInventory(InventoryDetails wMS_Inventory);
        internal abstract bool UpdateInventory(InventoryDetails wMS_Inventory);
        internal abstract bool UpdateInventory(int updatableQty, int updatableReservdQty, string LMID, int UserID, DateTime UpdateTime);
        internal abstract bool DeleteInventory(string lMID);


        protected virtual InventoryDetails GetInventoryFromReader(IDataReader reader)
        {
            return new InventoryDetails(
                DataAccess.CastTo<string>(reader["LMID"]),
                DataAccess.CastTo<Int64?>(reader["ProductSupplimentID"]),
                DataAccess.CastTo<int?>(reader["Quantity"]),
                DataAccess.CastTo<int?>(reader["ReservedQuantity"]),
                DataAccess.CastTo<int?>(reader["UOM"]),
                DataAccess.CastTo<string>(reader["BatchNo"]),
                DataAccess.CastTo<Int64?>(reader["LocationID"]),
                DataAccess.CastTo<int?>(reader["StockTypeID"]),
                DataAccess.CastTo<int?>(reader["SubStockTypeID"]),
                DataAccess.CastTo<DateTime?>(reader["PutawayDate"]),
                DataAccess.CastTo<string>(reader["Status"]),
                DataAccess.CastTo<Int64?>(reader["WarehouseSupplimentID"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["Updatedate"]),
                DataAccess.CastTo<Int64?>(reader["OrderlineID"]),
                DataAccess.CastTo<Int64?>(reader["AuditID"]),
                DataAccess.CastTo<string>(reader["LotNo"]),
                DataAccess.CastTo<DateTime?>(reader["ExpiryDate"]));
        }

        protected virtual InventoryDetails.ListInventoryDetails GetInventoryCollectionFromReader(IDataReader reader)
        {
            InventoryDetails.ListInventoryDetails wMS_Inventory = new InventoryDetails.ListInventoryDetails();

            while (reader.Read())
            {
                wMS_Inventory.Add(GetInventoryFromReader(reader));
            }

            return wMS_Inventory;
        }
        #endregion

        #region methods for w m s_ locations

        // Methods that work with W M S_ Locations
        internal abstract LocationDetails.ListLocationDetails GetLocations(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsCount();
        internal abstract LocationDetails.ListLocationDetails GetLocationsStorageTypeID(int storageTypeID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsStorageTypeIDCount(int storageTypeID);
        internal abstract LocationDetails.ListLocationDetails GetLocationsUnits(int uOMID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsUnitsCount(int uOMID);
        internal abstract LocationDetails.ListLocationDetails GetLocationsUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsUpdatedByCount(int userID);
        internal abstract LocationDetails.ListLocationDetails GetLocationsStatus(string status, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetLocationsStatusCount(string status);
        internal abstract LocationDetails GetLocationByID(Int64 locationID);

        internal abstract int InsertLocation(LocationDetails wMS_Location);
        internal abstract bool UpdateLocation(LocationDetails wMS_Location);
        internal abstract bool DeleteLocation(Int64 locationID);


        protected virtual LocationDetails GetLocationFromReader(IDataReader reader)
        {
            return new LocationDetails(
                DataAccess.CastTo<Int64>(reader["LocationID"]),
                DataAccess.CastTo<Int64?>(reader["WarehouseID"]),
                DataAccess.CastTo<string>(reader["Zone"]),
                DataAccess.CastTo<short?>(reader["Aisle"]),
                DataAccess.CastTo<short?>(reader["Bay"]),
                DataAccess.CastTo<short?>(reader["Level"]),
                DataAccess.CastTo<int?>(reader["Capacity"]),
                DataAccess.CastTo<int?>(reader["Units"]),
                DataAccess.CastTo<decimal?>(reader["Height"]),
                DataAccess.CastTo<decimal?>(reader["Length"]),
                DataAccess.CastTo<decimal?>(reader["Width"]),
                DataAccess.CastTo<decimal?>(reader["LabelWidth"]),
                DataAccess.CastTo<decimal?>(reader["LabelHeight"]),
                DataAccess.CastTo<decimal?>(reader["LabelLength"]),
                DataAccess.CastTo<string>(reader["BayType"]),
                DataAccess.CastTo<string>(reader["Barcode"]),
                DataAccess.CastTo<string>(reader["Status"]),
                DataAccess.CastTo<int?>(reader["StorageTypeID"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual LocationDetails.ListLocationDetails GetLocationCollectionFromReader(IDataReader reader)
        {
            LocationDetails.ListLocationDetails wMS_Location = new LocationDetails.ListLocationDetails();

            while (reader.Read())
            {
                wMS_Location.Add(GetLocationFromReader(reader));
            }
            return wMS_Location;
        }
        #endregion

        #region methods for w m s_ modules

        // Methods that work with W M S_ Modules
        internal abstract ModuleDetails.ListModuleDetails GetModules(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetModulesCount();
        internal abstract ModuleDetails.ListModuleDetails GetModulesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetModulesUpdatedByCount(int userID);
        internal abstract ModuleDetails GetModuleByID(int moduleID);

        internal abstract ModuleDetails.ListModuleDetails GetModulesGroupID(int groupID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetModulesGroupIDCount(int groupID);



        internal abstract int InsertModule(ModuleDetails wMS_Module);
        internal abstract bool UpdateModule(ModuleDetails wMS_Module);
        internal abstract bool DeleteModule(int moduleID);


        protected virtual ModuleDetails GetModuleFromReader(IDataReader reader)
        {
            return new ModuleDetails(
                DataAccess.CastTo<int>(reader["ModuleID"]),
                DataAccess.CastTo<string>(reader["ModuleName"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<int>(reader["GroupID"]),
                DataAccess.CastTo<string>(reader["Description"]));
        }

        protected virtual ModuleDetails.ListModuleDetails GetModuleCollectionFromReader(IDataReader reader)
        {
            ModuleDetails.ListModuleDetails wMS_Module = new ModuleDetails.ListModuleDetails();

            while (reader.Read())
            {
                wMS_Module.Add(GetModuleFromReader(reader));
            }
            return wMS_Module;
        }
        #endregion

        #region methods for w m s_ order header

        // Methods that work with W M S_ Order Header
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersCount();
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersParentID(Int64 orderHeaderID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersParentIDCount(Int64 orderHeaderID);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersOrderTypeID(int orderTypeID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersOrderTypeIDCount(int orderTypeID);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersUpdatedByCount(int userID);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersCourierID(string iD, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersCourierIDCount(string iD);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersOrderHeaderID(Int64 orderHeaderID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersOrderHeaderIDCount(Int64 orderHeaderID);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersToWarehouseID(Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersToWarehouseIDCount(Int64 warehouseSupplID);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersStatus(Byte statusID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersStatusCount(Byte statusID);
        internal abstract OrderHeaderDetails GetOrderHeaderByID(Int64 orderHeaderID);

        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders4Putaway(Int64 WarehouseSupplimentID);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersByWaitingTime(Int64 WarehouseSupplimentID, Byte status, DateTime compareDate);

        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersSubOrderType(int orderTypeID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersSubOrderTypeCount(int orderTypeID);

        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersCountryCode(string countryCode, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersCountryCodeCount(string countryCode);

        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersWarehouseSupplimentID(Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderHeadersWarehouseSupplimentIDCount(Int64 warehouseSupplID);
        internal abstract Int64 GetNewPONo();
        internal abstract int InsertOrderHeader(OrderHeaderDetails wMS_OrderHeader);
        internal abstract bool UpdateOrderHeader(OrderHeaderDetails wMS_OrderHeader);
        internal abstract bool DeleteOrderHeader(Int64 orderHeaderID);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOutStandingOrderHeaders4Reports(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersPO(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo);
        internal abstract OrderHeaderDetails.ListOrderHeaderDetails GetOutStandingOrderHeadersPO4Reports(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo);





        protected virtual OrderHeaderDetails GetOrderHeaderFromReader(IDataReader reader)
        {
            return new OrderHeaderDetails(
                DataAccess.CastTo<Int64>(reader["OrderHeaderID"]),
                DataAccess.CastTo<string>(reader["OrderNo"]),
                DataAccess.CastTo<string>(reader["QNDBOrderNo"]),
                DataAccess.CastTo<DateTime?>(reader["OrderDate"]),
                DataAccess.CastTo<DateTime?>(reader["ShipmentDate"]),
                DataAccess.CastTo<int?>(reader["OrderTypeID"]),
                DataAccess.CastTo<string>(reader["CourierID"]),
                DataAccess.CastTo<string>(reader["CustomerReference"]),
                DataAccess.CastTo<string>(reader["DocumentReference"]),
                DataAccess.CastTo<string>(reader["ExternalReference"]),
                DataAccess.CastTo<string>(reader["ForwardOrderRef"]),
                DataAccess.CastTo<bool?>(reader["IsBOM"]),
                DataAccess.CastTo<Int64?>(reader["WarehouseSupplimentID"]),
                DataAccess.CastTo<Int64?>(reader["ParentID"]),
                DataAccess.CastTo<Byte?>(reader["Status"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpatedDate"]),
                DataAccess.CastTo<Int64?>(reader["ToWarehouseID"]),
                DataAccess.CastTo<int?>(reader["ISMCounter"]),
                DataAccess.CastTo<string>(reader["CountryCode"]),
                DataAccess.CastTo<string>(reader["Remarks"]),
                DataAccess.CastTo<int?>(reader["SubOrderType"]),
                DataAccess.CastTo<short?>(reader["OrderYear"]),
                DataAccess.CastTo<short?>(reader["OrderWeek"]),
                 DataAccess.CastTo<decimal?>(reader["PONo"]),
                 DataAccess.CastTo<string>(reader["PODocType"])
                               );
        }

        protected virtual OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaderCollectionFromReader(IDataReader reader)
        {
            OrderHeaderDetails.ListOrderHeaderDetails wMS_OrderHeader = new OrderHeaderDetails.ListOrderHeaderDetails();

            while (reader.Read())
            {
                wMS_OrderHeader.Add(GetOrderHeaderFromReader(reader));
            }
            return wMS_OrderHeader;
        }
        #endregion

        #region methods for w m s_ order line

        // Methods that work with W M S_ Order Line
        internal abstract DataSet GetOrderLinesForQCPicking(string status, long warehouseSupplimentID);

        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLines(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesCount();
        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLinesOrderHeaderID(Int64 orderHeaderID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesOrderHeaderIDCount(Int64 orderHeaderID);

        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLinesOrderHeaderIDIgnoreCancel(Int64 orderheaderid, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesOrderHeaderIDIgnoreCancelCount(Int64 orderheaderid);

        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLinesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesUpdatedByCount(int userID);
        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLinesProductSupplimentID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesProductSupplimentIDCount(Int64 productSupplimentID);
        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLinesSUOM(int uOMID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesSUOMCount(int uOMID);
        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLinesParentID(Int64 orderLineID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesParentIDCount(Int64 orderLineID);


        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLinesSubProductSupplimentID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderLinesSubProductSupplimentIDCount(Int64 productSupplimentID);
        internal abstract OrderLineDetails GetOrderLineByID(Int64 orderLineID);
        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLineByOrderNo(string OrderNo);

        internal abstract int InsertOrderLine(OrderLineDetails wMS_OrderLine);
        internal abstract bool UpdateOrderLine(OrderLineDetails wMS_OrderLine);
        internal abstract bool DeleteOrderLine(Int64 orderLineID);

        // added by raymond chiu on 2010-03-02
        internal abstract int InsertSAP_GoodsIssue_NormalSO(string Movement_Type, Int64? SONo, Int64? OrderHeaderID
      , Int64? OrderLineID, Int64? MaterialNo, string MaterialDesc, Int64? ProductSupplimentID, Int64? Quantity
      , string StorageLoc);
        internal abstract int UpdateSAP_GoodsIssue_NormalSO(string AWBNo, string Remarks, Int64 OrderLineID);
        internal abstract int InsertSAP_ReverseGoodsIssue(Int64 OrderHeaderID, Int64 OrderLineID);
        // added by raymond chiu on 2010-02-23 for SAP Integration

        internal abstract int InsertSAP_GoodsIssue_Return(string Movement_Type, Int64? OrderHeaderID
            , Int64? OrderLineID, Int64? ReturnSONo, Int64? ProductSupplimentID, Int64? SO_MaterialNo
            , string Material_Code, Int64? Quantity, string Storage_Loc);
        internal abstract int InsertSAP_GoodsReceive_NormalPO(string Movement_Type, string Movement_Code, string Movement_Doc,
            Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? MaterialCode, Int64? SubProductSupplimentID,
            Int32? ItemNoOfPO, int? Quantity, string StorageLoc, DateTime? CreateDate, int? CreatedBy, string DocNo);
        internal abstract int InsertSAP_GoodsReceive_SubContractPO(string Movement_Type, string Movement_Code, string Movement_Doc,
            Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? FGMaterialCode, Int64? ProductSupplimentID,
            Int32? ItemNoOfPO, int? Quantity, string StorageLoc, Int64? ComponentCode, Int64? SubProductSupplimentID, string DocNo);
        internal abstract int InsertSAP_GoodsReceive_SubConIssue(string Movement_Type,
            Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? ComponentCode, Int64? SubProductSupplimentID,
            Int32? ItemNoOfPO, int? Quantity, string StorageLoc, string DocNo);
        //-------------------------------------------------------------
        internal abstract bool DeleteOrderLineItems(long orderlineid, int? UpdUser);
        internal abstract long? getOrderLineID(long orderheaderid, decimal ItemNoOfPO);
        internal abstract long? GetOrderLineIDByPONo(string PONo, decimal ItemNoOfPO);
        internal abstract bool getEnableSerialNum(string productid);

        internal abstract int GetReceivedSubContractOrderLinesQty(long orderLineID, string sortExpression, int pageIndex, int pageSize);
        internal abstract bool UpdateOrderLineLMID(Int64 orderLineID, string LMID);

        protected virtual OrderLineDetails GetOrderLineFromReader(IDataReader reader)
        {
            return new OrderLineDetails(
                DataAccess.CastTo<Int64>(reader["OrderLineID"]),
                DataAccess.CastTo<Int64?>(reader["OrderHeaderID"]),
                DataAccess.CastTo<Int64?>(reader["ProductSupplimentID"]),
                DataAccess.CastTo<Int64?>(reader["SubProductSupplimentID"]),
                DataAccess.CastTo<int?>(reader["Quantity"]),
                DataAccess.CastTo<int?>(reader["SubQuantity"]),
                DataAccess.CastTo<int?>(reader["PutAwayQuantity"]),
                DataAccess.CastTo<int?>(reader["SUOM"]),
                DataAccess.CastTo<string>(reader["BatchNo"]),
                DataAccess.CastTo<string>(reader["LineInfo"]),
                DataAccess.CastTo<string>(reader["Status"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<Int64?>(reader["ParentID"]),
                DataAccess.CastTo<string>(reader["Remarks"]),
                DataAccess.CastTo<decimal?>(reader["ShipNo"]),
                DataAccess.CastTo<int?>(reader["QCQty"]),
                DataAccess.CastTo<string>(reader["LotNo"]),
                DataAccess.CastTo<string>(reader["Description"]),
                DataAccess.CastTo<string>(reader["LMID"]),
                DataAccess.CastTo<string>(reader["LMID1"]),
                DataAccess.CastTo<decimal?>(reader["PONo"]),
                DataAccess.CastTo<decimal?>(reader["ItemNoOfPO"]),
                DataAccess.CastTo<string>(reader["isDelete"]),
                DataAccess.CastTo<string>(reader["ItemCat"]),
                DataAccess.CastTo<string>(reader["AccCategory"]),
                DataAccess.CastTo<string>(reader["StorageLoc"]),
                DataAccess.CastTo<string>(reader["SerialNum"]),
                DataAccess.CastTo<int?>(reader["IsChgProd"]),
                DataAccess.CastTo<int?>(reader["IsCusKit"])
                );
        }

        protected virtual OrderLineDetails.ListOrderLineDetails GetOrderLineCollectionFromReader(IDataReader reader)
        {
            OrderLineDetails.ListOrderLineDetails wMS_OrderLine = new OrderLineDetails.ListOrderLineDetails();

            while (reader.Read())
            {
                wMS_OrderLine.Add(GetOrderLineFromReader(reader));
            }
            return wMS_OrderLine;
        }
        #endregion

        #region methods for w m s_ order status

        // Methods that work with W M S_ Order Statuss
        internal abstract OrderStatusDetails.ListOrderStatusDetails GetOrderStatuses(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderStatusesCount();
        internal abstract OrderStatusDetails.ListOrderStatusDetails GetOrderStatussesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderStatussesUpdatedByCount(int userID);
        internal abstract OrderStatusDetails GetOrderStatusByID(Byte statusID);

        internal abstract int InsertOrderStatus(OrderStatusDetails wMS_OrderStatus);
        internal abstract bool UpdateOrderStatus(OrderStatusDetails wMS_OrderStatus);
        internal abstract bool DeleteOrderStatus(Byte statusID);


        protected virtual OrderStatusDetails GetOrderStatusFromReader(IDataReader reader)
        {
            return new OrderStatusDetails(
                DataAccess.CastTo<Byte>(reader["StatusID"]),
                DataAccess.CastTo<string>(reader["Status"]),
                DataAccess.CastTo<string>(reader["Description"]),
                DataAccess.CastTo<bool>(reader["IsActive"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]));
        }

        protected virtual OrderStatusDetails.ListOrderStatusDetails GetOrderStatusCollectionFromReader(IDataReader reader)
        {
            OrderStatusDetails.ListOrderStatusDetails wMS_OrderStatus = new OrderStatusDetails.ListOrderStatusDetails();

            while (reader.Read())
            {
                wMS_OrderStatus.Add(GetOrderStatusFromReader(reader));
            }
            return wMS_OrderStatus;
        }
        #endregion

        #region methods for w m s_ order type

        // Methods that work with W M S_ Order Type
        internal abstract OrderTypeDetails.ListOrderTypeDetails GetOrderTypes(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderTypesCount();
        internal abstract OrderTypeDetails.ListOrderTypeDetails GetOrderTypesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetOrderTypesUpdatedByCount(int userID);
        internal abstract OrderTypeDetails GetOrderTypeByID(int orderTypeID);

        internal abstract int InsertOrderType(OrderTypeDetails wMS_OrderType);
        internal abstract bool UpdateOrderType(OrderTypeDetails wMS_OrderType);
        internal abstract bool DeleteOrderType(int orderTypeID);


        protected virtual OrderTypeDetails GetOrderTypeFromReader(IDataReader reader)
        {
            return new OrderTypeDetails(
                DataAccess.CastTo<int>(reader["OrderTypeID"]),
                DataAccess.CastTo<string>(reader["OrderType"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual OrderTypeDetails.ListOrderTypeDetails GetOrderTypeCollectionFromReader(IDataReader reader)
        {
            OrderTypeDetails.ListOrderTypeDetails wMS_OrderType = new OrderTypeDetails.ListOrderTypeDetails();

            while (reader.Read())
            {
                wMS_OrderType.Add(GetOrderTypeFromReader(reader));
            }
            return wMS_OrderType;
        }
        #endregion

        #region methods for w m s_ privileges

        // Methods that work with W M S_ Privileges
        internal abstract PrivilegeDetails.ListPrivilegeDetails GetPrivileges(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetPrivilegesCount();
        internal abstract PrivilegeDetails.ListPrivilegeDetails GetPrivilegesModuleID(int moduleID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetPrivilegesModuleIDCount(int moduleID);
        internal abstract PrivilegeDetails.ListPrivilegeDetails GetPrivilegesRoleID(int roleID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetPrivilegesRoleIDCount(int roleID);
        internal abstract PrivilegeDetails.ListPrivilegeDetails GetPrivilegesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetPrivilegesUpdatedByCount(int userID);
        internal abstract PrivilegeDetails GetPrivilegeByID(Int64 privilegeID);

        internal abstract int InsertPrivilege(PrivilegeDetails wMS_Privilege);
        internal abstract bool UpdatePrivilege(PrivilegeDetails wMS_Privilege);
        internal abstract bool DeletePrivilege(Int64 privilegeID);
        internal abstract bool DeletePrivilegeByRole(int roleID);
        internal abstract bool DeletePrivilegeByRole(int roleID, int ModuleGroupID);


        protected virtual PrivilegeDetails GetPrivilegeFromReader(IDataReader reader)
        {
            return new PrivilegeDetails(
                DataAccess.CastTo<Int64>(reader["PrivilegeID"]),
                DataAccess.CastTo<int?>(reader["RoleID"]),
                DataAccess.CastTo<int?>(reader["ModuleID"]),
                DataAccess.CastTo<bool>(reader["ReadAccess"]),
                DataAccess.CastTo<bool>(reader["WriteAccess"]),
                DataAccess.CastTo<bool>(reader["DeleteAccess"]),
                DataAccess.CastTo<bool>(reader["UpdateAccess"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual PrivilegeDetails.ListPrivilegeDetails GetPrivilegeCollectionFromReader(IDataReader reader)
        {
            PrivilegeDetails.ListPrivilegeDetails wMS_Privilege = new PrivilegeDetails.ListPrivilegeDetails();

            while (reader.Read())
            {
                wMS_Privilege.Add(GetPrivilegeFromReader(reader));
            }
            return wMS_Privilege;
        }
        #endregion

        #region Product Price

        internal abstract ProductPriceDetails.ListProductPriceDetails GetProductPrice(Int64 productSupplimentID, string CountryCode, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductPriceCount(Int64 productSupplimentID, string CountryCode);
        internal abstract int InsertProductPrice(ProductPriceDetails wms_productprice);
        internal abstract bool UpdateProductPrice(ProductPriceDetails wms_productprice);
        internal abstract bool DeleteProductPrice(Int64 productSupplimentID, string CountryCode);


        protected virtual ProductPriceDetails GetProductPriceFromReader(IDataReader reader)
        {
            return new ProductPriceDetails(
                DataAccess.CastTo<Int64>(reader["ProductSupplimentID"]),
                DataAccess.CastTo<string>(reader["CountryCode"]),
                DataAccess.CastTo<decimal?>(reader["Price1"]),
                DataAccess.CastTo<decimal?>(reader["Price2"]),
                DataAccess.CastTo<decimal?>(reader["Price3"]),
                DataAccess.CastTo<decimal?>(reader["Price4"]),
                DataAccess.CastTo<decimal?>(reader["Price5"]),
                DataAccess.CastTo<string>(reader["Field1"]),
                DataAccess.CastTo<string>(reader["Field2"]),
                DataAccess.CastTo<string>(reader["Field3"]));
        }

        protected virtual ProductPriceDetails.ListProductPriceDetails GetProductPriceCollectionFromReader(IDataReader reader)
        {
            ProductPriceDetails.ListProductPriceDetails wMS_ProductSuppliment = new ProductPriceDetails.ListProductPriceDetails();

            while (reader.Read())
            {
                wMS_ProductSuppliment.Add(GetProductPriceFromReader(reader));
            }
            return wMS_ProductSuppliment;
        }

        #endregion

        #region methods for w m s_ product suppliment

        // Methods that work with W M S_ Product Suppliment
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSuppliments(string sortExpression, int pageIndex, int pageSize);
        // added by raymond chiu on 2010-01-25
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsByFilter(string productID, string productDesc, string sortExpression, int pageIndex, int pageSize);
        internal abstract DataSet GetProductSupplimentFilteredList();

        internal abstract int GetProductSupplimentsCount();
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsCategoryID(int categoryID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsCategoryIDCount(int categoryID);

        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsUpdatedByCount(int userID);

        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsClassID(int classID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsClassIDCount(int classID);
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsProductTypeID(int productTypeId, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsProductTypeIDCount(int productTypeId);
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsUOM(int uOMID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsUOMCount(int uOMID);
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsSUOM1(int uOMID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsSUOM1Count(int uOMID);
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsSUOM2(int uOMID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsSUOM2Count(int uOMID);
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsSUOM3(int uOMID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsSUOM3Count(int uOMID);
        internal abstract ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsProductSupplimentID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductSupplimentsProductSupplimentIDCount(Int64 productSupplimentID);
        internal abstract ProductSupplimentDetails GetProductSupplimentByID(Int64 productSupplimentID);
        internal abstract ProductSupplimentDetails GetProductSupplimentByCode(String productCode);
        internal abstract int GetInventory4ReportSubContract(long productSupplimentID, long warehouseSupplID, bool? isReservedQtyIncluded, string lotNo, string batchNo, string status, string stocktype);

        internal abstract int InsertProductSuppliment(ProductSupplimentDetails wMS_ProductSuppliment);
        internal abstract bool UpdateProductSuppliment(ProductSupplimentDetails wMS_ProductSuppliment);
        internal abstract bool DeleteProductSuppliment(Int64 productSupplimentID);
        internal abstract bool UploadProductImage(Int64 productSupplimentID, byte[] productImage);
        internal abstract bool UpdateProductLastCountDate(Int64 productSupplimentID, DateTime lastCountDate);
        internal abstract byte[] GetProductImage(Int64 productSupplimentID);
        internal abstract string GetProductNameByProductCode(string productCode);


        protected virtual ProductSupplimentDetails GetProductSupplimentFromReader(IDataReader reader)
        {
            return new ProductSupplimentDetails(
                DataAccess.CastTo<Int64>(reader["ProductSupplimentID"]),
                DataAccess.CastTo<string>(reader["ProductID"]),
                DataAccess.CastTo<string>(reader["ProductDesc"]),
                DataAccess.CastTo<int?>(reader["CategoryID"]),
                DataAccess.CastTo<int?>(reader["ProductTypeID"]),
                DataAccess.CastTo<int?>(reader["ClassID"]),
                null,   //DataAccess.CastTo<byte[]>(reader["ProductImage"])
                DataAccess.CastTo<int?>(reader["UOM"]),
                DataAccess.CastTo<decimal?>(reader["Height"]),
                DataAccess.CastTo<decimal?>(reader["Width"]),
                DataAccess.CastTo<decimal?>(reader["Length"]),
                DataAccess.CastTo<decimal?>(reader["Height1"]),
                DataAccess.CastTo<decimal?>(reader["Width1"]),
                DataAccess.CastTo<decimal?>(reader["Length1"]),
                DataAccess.CastTo<decimal?>(reader["Height2"]),
                DataAccess.CastTo<decimal?>(reader["Width2"]),
                DataAccess.CastTo<decimal?>(reader["Length2"]),
                DataAccess.CastTo<decimal?>(reader["Height3"]),
                DataAccess.CastTo<decimal?>(reader["Width3"]),
                DataAccess.CastTo<decimal?>(reader["Length3"]),
                DataAccess.CastTo<int?>(reader["SUOM1"]),
                DataAccess.CastTo<int?>(reader["SUOM2"]),
                DataAccess.CastTo<int?>(reader["SUOM3"]),
                DataAccess.CastTo<int?>(reader["Factor1"]),
                DataAccess.CastTo<int?>(reader["Factor2"]),
                DataAccess.CastTo<int?>(reader["Factor3"]),
                DataAccess.CastTo<decimal?>(reader["GrossWeight"]),
                DataAccess.CastTo<decimal?>(reader["GrossWeight1"]),
                DataAccess.CastTo<decimal?>(reader["GrossWeight2"]),
                DataAccess.CastTo<decimal?>(reader["GrossWeight3"]),
                DataAccess.CastTo<decimal?>(reader["Price"]),
                DataAccess.CastTo<string>(reader["MovementType"]),
                DataAccess.CastTo<string>(reader["Attachment1"]),
                DataAccess.CastTo<string>(reader["Attachment2"]),
                DataAccess.CastTo<string>(reader["CountryOfOrigin"]),
                DataAccess.CastTo<string>(reader["Barcode"]),
                DataAccess.CastTo<string>(reader["Tariff"]),
                DataAccess.CastTo<decimal?>(reader["Price1"]),
                DataAccess.CastTo<decimal?>(reader["Price2"]),
                DataAccess.CastTo<decimal?>(reader["Price3"]),
                DataAccess.CastTo<decimal?>(reader["Price4"]),
                DataAccess.CastTo<decimal?>(reader["Price5"]),
                DataAccess.CastTo<int?>(reader["BufferLevel"]),
                DataAccess.CastTo<string>(reader["ChelanNo"]),
                DataAccess.CastTo<bool?>(reader["Status"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<int?>(reader["CycleCountDays"]),
                DataAccess.CastTo<DateTime?>(reader["LastCountDate"]));
        }

        protected virtual ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentCollectionFromReader(IDataReader reader)
        {
            ProductSupplimentDetails.ListProductSupplimentDetails wMS_ProductSuppliment = new ProductSupplimentDetails.ListProductSupplimentDetails();

            while (reader.Read())
            {
                wMS_ProductSuppliment.Add(GetProductSupplimentFromReader(reader));
            }
            return wMS_ProductSuppliment;
        }
        #endregion

        #region methods for w m s_ product transaction

        // Methods that work with W M S_ Product Transaction
        internal abstract ProductTransactionDetails.ListProductTransactionDetails GetProductTransactions(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTransactionsCount();
        internal abstract ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsLMID(string lMID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTransactionsLMIDCount(string lMID);
        internal abstract ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsFromLocation(Int64 locationID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTransactionsFromLocationCount(Int64 locationID);
        internal abstract ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsToLocation(Int64 locationID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTransactionsToLocationCount(Int64 locationID);
        internal abstract ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsOrderHeaderID(Int64 orderHeaderID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTransactionsOrderHeaderIDCount(Int64 orderHeaderID);
        internal abstract ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsTransTypeID(int transID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTransactionsTransTypeIDCount(int transID);
        internal abstract ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTransactionsUpdatedByCount(int userID);
        internal abstract ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsWarehouseSupplimentID(Int64 warehouseSupplID, Int64? orderHeaderID, int? transID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTransactionsWarehouseSupplimentIDCount(Int64 warehouseSupplID, Int64? orderHeaderID, int? transID);
        internal abstract ProductTransactionDetails GetProductTransactionByID(Int64 transactionID);

        internal abstract int InsertProductTransaction(ProductTransactionDetails wMS_ProductTransaction);
        internal abstract bool UpdateProductTransaction(ProductTransactionDetails wMS_ProductTransaction);
        internal abstract bool DeleteProductTransaction(Int64 transactionID);


        protected virtual ProductTransactionDetails GetProductTransactionFromReader(IDataReader reader)
        {
            return new ProductTransactionDetails(
                DataAccess.CastTo<Int64>(reader["TransactionID"]),
                DataAccess.CastTo<string>(reader["LMID"]),
                DataAccess.CastTo<int?>(reader["Quantity"]),
                DataAccess.CastTo<DateTime?>(reader["TransactionDate"]),
                DataAccess.CastTo<Int64?>(reader["FromLocation"]),
                DataAccess.CastTo<Int64?>(reader["ToLocation"]),
                DataAccess.CastTo<int?>(reader["TransTypeID"]),
                DataAccess.CastTo<Int64?>(reader["OrderHeaderID"]),
                DataAccess.CastTo<Int64?>(reader["WarehouseSupplimentID"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<decimal?>(reader["TransactionNo"]));
        }

        protected virtual ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionCollectionFromReader(IDataReader reader)
        {
            ProductTransactionDetails.ListProductTransactionDetails wMS_ProductTransaction = new ProductTransactionDetails.ListProductTransactionDetails();

            while (reader.Read())
            {
                wMS_ProductTransaction.Add(GetProductTransactionFromReader(reader));
            }
            return wMS_ProductTransaction;
        }
        #endregion

        #region methods for w m s_ product type

        // Methods that work with W M S_ Product Type
        internal abstract ProductTypeDetails.ListProductTypeDetails GetProductTypes(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTypesCount();
        internal abstract ProductTypeDetails.ListProductTypeDetails GetProductTypesProductTypeId(int productTypeId, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTypesProductTypeIdCount(int productTypeId);
        internal abstract ProductTypeDetails GetProductTypeByID(int productTypeId);

        internal abstract ProductTypeDetails.ListProductTypeDetails GetProductTypesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetProductTypesUpdatedByCount(int userID);

        internal abstract int InsertProductType(ProductTypeDetails wMS_ProductType);
        internal abstract bool UpdateProductType(ProductTypeDetails wMS_ProductType);
        internal abstract bool DeleteProductType(int productTypeId);


        protected virtual ProductTypeDetails GetProductTypeFromReader(IDataReader reader)
        {
            return new ProductTypeDetails(
                DataAccess.CastTo<int>(reader["ProductTypeId"]),
                DataAccess.CastTo<string>(reader["ProductType"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<string>(reader["Description"]));
        }

        protected virtual ProductTypeDetails.ListProductTypeDetails GetProductTypeCollectionFromReader(IDataReader reader)
        {
            ProductTypeDetails.ListProductTypeDetails wMS_ProductType = new ProductTypeDetails.ListProductTypeDetails();

            while (reader.Read())
            {
                wMS_ProductType.Add(GetProductTypeFromReader(reader));
            }
            return wMS_ProductType;
        }
        #endregion

        #region methods for w m s_ roles

        // Methods that work with W M S_ Roles
        internal abstract RoleDetails.ListRoleDetails GetRoles(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetRolesCount();
        internal abstract RoleDetails.ListRoleDetails GetRolesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetRolesUpdatedByCount(int userID);
        internal abstract RoleDetails GetRoleByID(int roleID);

        internal abstract int InsertRole(RoleDetails wMS_Role);
        internal abstract bool UpdateRole(RoleDetails wMS_Role);
        internal abstract bool DeleteRole(int roleID);


        protected virtual RoleDetails GetRoleFromReader(IDataReader reader)
        {
            return new RoleDetails(
                DataAccess.CastTo<int>(reader["RoleID"]),
                DataAccess.CastTo<string>(reader["Name"]),
                DataAccess.CastTo<string>(reader["Description"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual RoleDetails.ListRoleDetails GetRoleCollectionFromReader(IDataReader reader)
        {
            RoleDetails.ListRoleDetails wMS_Role = new RoleDetails.ListRoleDetails();

            while (reader.Read())
            {
                wMS_Role.Add(GetRoleFromReader(reader));
            }
            return wMS_Role;
        }
        #endregion

        #region methods for w m s_ stock level

        // Methods that work with W M S_ Stock Level
        internal abstract StockLevelDetails.ListStockLevelDetails GetStockLevels(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockLevelsCount();
        internal abstract StockLevelDetails.ListStockLevelDetails GetStockLevelsAlertTypeID(int alertTypeID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockLevelsAlertTypeIDCount(int alertTypeID);

        internal abstract StockLevelDetails.ListStockLevelDetails GetStockLevelsUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockLevelsUpdatedByCount(int userID);

        internal abstract StockLevelDetails.ListStockLevelDetails GetStockLevelsWarehouseID(Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockLevelsWarehouseIDCount(Int64 warehouseSupplID);
        internal abstract StockLevelDetails.ListStockLevelDetails GetStockLevelsProductID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockLevelsProductIDCount(Int64 productSupplimentID);
        internal abstract StockLevelDetails GetStockLevelByID(Int64 productID, Int64 warehouseID);
        internal abstract StockLevelDetails.ListStockLevelDetails GetStockLevelByWarehouse(Int64 warehouseID);

        internal abstract int InsertStockLevel(StockLevelDetails wMS_StockLevel);
        internal abstract bool UpdateStockLevel(StockLevelDetails wMS_StockLevel);
        internal abstract bool DeleteStockLevel(Int64 productID, Int64 warehouseID);


        protected virtual StockLevelDetails GetStockLevelFromReader(IDataReader reader)
        {
            return new StockLevelDetails(
                DataAccess.CastTo<Int64>(reader["ProductID"]),
                DataAccess.CastTo<Int64>(reader["WarehouseID"]),
                DataAccess.CastTo<int>(reader["QtyLevel"]),
                DataAccess.CastTo<int?>(reader["AlertTypeID"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual StockLevelDetails.ListStockLevelDetails GetStockLevelCollectionFromReader(IDataReader reader)
        {
            StockLevelDetails.ListStockLevelDetails wMS_StockLevel = new StockLevelDetails.ListStockLevelDetails();

            while (reader.Read())
            {
                wMS_StockLevel.Add(GetStockLevelFromReader(reader));
            }
            return wMS_StockLevel;
        }
        #endregion

        #region methods for w m s_ stock type

        // Methods that work with W M S_ Stock Type
        internal abstract StockTypeDetails.ListStockTypeDetails GetStockTypes(string sortExpression, int pageIndex, int pageSize);
        internal abstract StockTypeDetails.ListStockTypeDetails GetStockTypesParentNotNull(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockTypesCount();
        internal abstract int GetStockTypesParentNotNullCount();
        internal abstract StockTypeDetails.ListStockTypeDetails GetStockTypesParentID(int stockTypeId, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockTypesParentIDCount(int stockTypeId);
        internal abstract StockTypeDetails.ListStockTypeDetails GetStockTypesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockTypesUpdatedByCount(int userID);
        internal abstract StockTypeDetails GetStockTypeByID(int stockTypeId);

        internal abstract int InsertStockType(StockTypeDetails wMS_StockType);
        internal abstract bool UpdateStockType(StockTypeDetails wMS_StockType);
        internal abstract bool DeleteStockType(int stockTypeId);


        protected virtual StockTypeDetails GetStockTypeFromReader(IDataReader reader)
        {
            return new StockTypeDetails(
                DataAccess.CastTo<int>(reader["StockTypeId"]),
                DataAccess.CastTo<string>(reader["StockType"]),
                DataAccess.CastTo<int?>(reader["ParentID"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<string>(reader["Description"]),
                DataAccess.CastTo<bool>(reader["IsAllowPicking"]));
        }

        protected virtual StockTypeDetails.ListStockTypeDetails GetStockTypeCollectionFromReader(IDataReader reader)
        {
            StockTypeDetails.ListStockTypeDetails wMS_StockType = new StockTypeDetails.ListStockTypeDetails();

            while (reader.Read())
            {
                wMS_StockType.Add(GetStockTypeFromReader(reader));
            }
            return wMS_StockType;
        }
        #endregion

        #region methods for w m s_ storage type

        // Methods that work with W M S_ Storage Type
        internal abstract StorageTypeDetails.ListStorageTypeDetails GetStorageTypes(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStorageTypesCount();
        internal abstract StorageTypeDetails.ListStorageTypeDetails GetStorageTypesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStorageTypesUpdatedByCount(int userID);
        internal abstract StorageTypeDetails GetStorageTypeByID(int storageTypeID);

        internal abstract int InsertStorageType(StorageTypeDetails wMS_StorageType);
        internal abstract bool UpdateStorageType(StorageTypeDetails wMS_StorageType);
        internal abstract bool DeleteStorageType(int storageTypeID);


        protected virtual StorageTypeDetails GetStorageTypeFromReader(IDataReader reader)
        {
            return new StorageTypeDetails(
                DataAccess.CastTo<int>(reader["StorageTypeID"]),
                DataAccess.CastTo<string>(reader["StorageType"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual StorageTypeDetails.ListStorageTypeDetails GetStorageTypeCollectionFromReader(IDataReader reader)
        {
            StorageTypeDetails.ListStorageTypeDetails wMS_StorageType = new StorageTypeDetails.ListStorageTypeDetails();

            while (reader.Read())
            {
                wMS_StorageType.Add(GetStorageTypeFromReader(reader));
            }
            return wMS_StorageType;
        }
        #endregion

        #region methods for w m s_ transaction type

        // Methods that work with W M S_ Transaction Type
        internal abstract TransactionTypeDetails.ListTransactionTypeDetails GetTransactionTypes(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetTransactionTypesCount();
        internal abstract TransactionTypeDetails.ListTransactionTypeDetails GetTransactionTypesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetTransactionTypesUpdatedByCount(int userID);
        internal abstract TransactionTypeDetails GetTransactionTypeByID(int transID);

        internal abstract int InsertTransactionType(TransactionTypeDetails wMS_TransactionType);
        internal abstract bool UpdateTransactionType(TransactionTypeDetails wMS_TransactionType);
        internal abstract bool DeleteTransactionType(int transID);


        protected virtual TransactionTypeDetails GetTransactionTypeFromReader(IDataReader reader)
        {
            return new TransactionTypeDetails(
                DataAccess.CastTo<int>(reader["TransID"]),
                DataAccess.CastTo<string>(reader["TransactionName"]),
                DataAccess.CastTo<string>(reader["Description"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual TransactionTypeDetails.ListTransactionTypeDetails GetTransactionTypeCollectionFromReader(IDataReader reader)
        {
            TransactionTypeDetails.ListTransactionTypeDetails wMS_TransactionType = new TransactionTypeDetails.ListTransactionTypeDetails();

            while (reader.Read())
            {
                wMS_TransactionType.Add(GetTransactionTypeFromReader(reader));
            }
            return wMS_TransactionType;
        }
        #endregion

        #region methods for w m s_ unit of measure

        // Methods that work with W M S_ Unit Of Measure
        internal abstract UnitOfMeasureDetails.ListUnitOfMeasureDetails GetUnitOfMeasures(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetUnitOfMeasuresCount();
        internal abstract UnitOfMeasureDetails.ListUnitOfMeasureDetails GetUnitOfMeasuresUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetUnitOfMeasuresUpdatedByCount(int userID);
        internal abstract UnitOfMeasureDetails GetUnitOfMeasureByID(int uOMID);

        internal abstract int InsertUnitOfMeasure(UnitOfMeasureDetails wMS_UnitOfMeasure);
        internal abstract bool UpdateUnitOfMeasure(UnitOfMeasureDetails wMS_UnitOfMeasure);
        internal abstract bool DeleteUnitOfMeasure(int uOMID);
        internal abstract string GetSAPUOMByID(int uOMID);


        protected virtual UnitOfMeasureDetails GetUnitOfMeasureFromReader(IDataReader reader)
        {
            return new UnitOfMeasureDetails(
                DataAccess.CastTo<int>(reader["UOMID"]),
                DataAccess.CastTo<string>(reader["UOM"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<string>(reader["Description"]));
        }

        protected virtual UnitOfMeasureDetails.ListUnitOfMeasureDetails GetUnitOfMeasureCollectionFromReader(IDataReader reader)
        {
            UnitOfMeasureDetails.ListUnitOfMeasureDetails wMS_UnitOfMeasure = new UnitOfMeasureDetails.ListUnitOfMeasureDetails();

            while (reader.Read())
            {
                wMS_UnitOfMeasure.Add(GetUnitOfMeasureFromReader(reader));
            }
            return wMS_UnitOfMeasure;
        }
        #endregion

        #region methods for w m s_ users

        // Methods that work with W M S_ Users
        internal abstract UserDetails.ListUserDetails GetUsers(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetUsersCount();
        internal abstract UserDetails.ListUserDetails GetUsersUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetUsersUpdatedByCount(int userID);
        internal abstract UserDetails.ListUserDetails GetUsersStatus(string status, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetUsersStatusCount(string status);
        internal abstract UserDetails GetUserByID(int userID);

        internal abstract int InsertUser(UserDetails wMS_User);
        internal abstract bool UpdateUser(UserDetails wMS_User);
        internal abstract bool DeleteUser(int userID);


        protected virtual UserDetails GetUserFromReader(IDataReader reader)
        {
            return new UserDetails(
                DataAccess.CastTo<int>(reader["UserID"]),
                DataAccess.CastTo<string>(reader["UserName"]),
                DataAccess.CastTo<string>(reader["FullName"]),
                DataAccess.CastTo<string>(reader["NRIC"]),
                DataAccess.CastTo<string>(reader["Designation"]),
                DataAccess.CastTo<string>(reader["Address"]),
                DataAccess.CastTo<string>(reader["ContactNo"]),
                DataAccess.CastTo<string>(reader["Email"]),
                DataAccess.CastTo<DateTime?>(reader["DOB"]),
                DataAccess.CastTo<string>(reader["Status"]),
                DataAccess.CastTo<string>(reader["Password"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<string>(reader["DepartmentID"]),
                DataAccess.CastTo<int?>(reader["AccessLevelID"]),
                DataAccess.CastTo<int?>(reader["ChangeWHID"]),
                DataAccess.CastTo<string>(reader["CountryCode"]),
                DataAccess.CastTo<int?>(reader["OPMultiWH"]),
                DataAccess.CastTo<int?>(reader["AllowBlockWH"])
                );
        }

        protected virtual UserDetails.ListUserDetails GetUserCollectionFromReader(IDataReader reader)
        {
            UserDetails.ListUserDetails wMS_User = new UserDetails.ListUserDetails();

            while (reader.Read())
            {
                wMS_User.Add(GetUserFromReader(reader));
            }
            return wMS_User;
        }
        #endregion

        #region methods for w m s_ warehouse suppliment

        // Methods that work with W M S_ Warehouse Suppliment
        internal abstract WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSuppliments(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseSupplimentsCount();
        internal abstract WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSupplimentsUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseSupplimentsUpdatedByCount(int userID);
        internal abstract WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSupplimentsPersonIncharge(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseSupplimentsPersonInchargeCount(int userID);
        internal abstract WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSupplimentsWarehouseID(int wareHouseID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseSupplimentsWarehouseIDCount(int wareHouseID);
        internal abstract WarehouseSupplimentDetails GetWarehouseSupplimentByID(Int64 warehouseSupplID);
        internal abstract WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSupplimentsWarehouseTypeID(int warehouseTypeID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseSupplimentsWarehouseTypeIDCount(int warehouseTypeID);

        internal abstract int InsertWarehouseSuppliment(WarehouseSupplimentDetails wMS_WarehouseSuppliment);
        internal abstract bool UpdateWarehouseSuppliment(WarehouseSupplimentDetails wMS_WarehouseSuppliment);
        internal abstract bool DeleteWarehouseSuppliment(Int64 warehouseSupplID);

        internal abstract string GetSAPLocation(Int64 WarehouseSupplimentID);

        protected virtual WarehouseSupplimentDetails GetWarehouseSupplimentFromReader(IDataReader reader)
        {
            return new WarehouseSupplimentDetails(
                DataAccess.CastTo<Int64>(reader["WarehouseSupplID"]),
                DataAccess.CastTo<int?>(reader["WarehouseID"]),
                DataAccess.CastTo<string>(reader["ContactNo1"]),
                DataAccess.CastTo<string>(reader["ContactNo2"]),
                DataAccess.CastTo<string>(reader["Fax"]),
                DataAccess.CastTo<string>(reader["Email"]),
                DataAccess.CastTo<string>(reader["Address"]),
                DataAccess.CastTo<int?>(reader["PersonIncharge"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<string>(reader["Memo1"]),
                DataAccess.CastTo<string>(reader["Memo2"]),
                DataAccess.CastTo<string>(reader["Memo3"]),
                DataAccess.CastTo<int?>(reader["WarehouseTypeID"]));
        }

        protected virtual WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSupplimentCollectionFromReader(IDataReader reader)
        {
            WarehouseSupplimentDetails.ListWarehouseSupplimentDetails wMS_WarehouseSuppliment = new WarehouseSupplimentDetails.ListWarehouseSupplimentDetails();

            while (reader.Read())
            {
                wMS_WarehouseSuppliment.Add(GetWarehouseSupplimentFromReader(reader));
            }
            return wMS_WarehouseSuppliment;
        }
        #endregion

        #region methods for w m s_ warehouse type

        // Methods that work with W M S_ Warehouse Type
        internal abstract WarehouseTypeDetails.ListWarehouseTypeDetails GetWarehouseTypes(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseTypesCount();
        internal abstract WarehouseTypeDetails.ListWarehouseTypeDetails GetWarehouseTypesWarehouseTypeID(int warehouseTypeID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseTypesWarehouseTypeIDCount(int warehouseTypeID);
        internal abstract WarehouseTypeDetails GetWarehouseTypeByID(int warehouseTypeID);

        internal abstract int InsertWarehouseType(WarehouseTypeDetails wMS_WarehouseType);
        internal abstract bool UpdateWarehouseType(WarehouseTypeDetails wMS_WarehouseType);
        internal abstract bool DeleteWarehouseType(int warehouseTypeID);


        protected virtual WarehouseTypeDetails GetWarehouseTypeFromReader(IDataReader reader)
        {
            return new WarehouseTypeDetails(
                DataAccess.CastTo<int>(reader["WarehouseTypeID"]),
                DataAccess.CastTo<string>(reader["WarehouseType"]),
                DataAccess.CastTo<string>(reader["Description"]));
        }

        protected virtual WarehouseTypeDetails.ListWarehouseTypeDetails GetWarehouseTypeCollectionFromReader(IDataReader reader)
        {
            WarehouseTypeDetails.ListWarehouseTypeDetails wMS_WarehouseType = new WarehouseTypeDetails.ListWarehouseTypeDetails();

            while (reader.Read())
            {
                wMS_WarehouseType.Add(GetWarehouseTypeFromReader(reader));
            }
            return wMS_WarehouseType;
        }
        #endregion

        #region methods for w m s_ warehouse users

        // Methods that work with W M S_ Warehouse Users
        internal abstract WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsers(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseUsersCount();
        internal abstract WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsersUserID(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseUsersUserIDCount(int userID);
        internal abstract WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsersUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseUsersUpdatedByCount(int userID);
        internal abstract WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsersWarehouseID(Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseUsersWarehouseIDCount(Int64 warehouseSupplID);
        internal abstract WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsersRoleID(int roleID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWarehouseUsersRoleIDCount(int roleID);
        internal abstract WarehouseUserDetails GetWarehouseUserByID(Int64 warehouseID, int userID);

        internal abstract int InsertWarehouseUser(WarehouseUserDetails wMS_WarehouseUser);
        internal abstract bool UpdateWarehouseUser(WarehouseUserDetails wMS_WarehouseUser);
        internal abstract bool DeleteWarehouseUser(Int64 warehouseID, int userID);


        protected virtual WarehouseUserDetails GetWarehouseUserFromReader(IDataReader reader)
        {
            return new WarehouseUserDetails(
                DataAccess.CastTo<Int64>(reader["WarehouseID"]),
                DataAccess.CastTo<int>(reader["UserID"]),
                DataAccess.CastTo<int?>(reader["RoleID"]),
                DataAccess.CastTo<bool>(reader["IsPopMsgAllowed"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUserCollectionFromReader(IDataReader reader)
        {
            WarehouseUserDetails.ListWarehouseUserDetails wMS_WarehouseUser = new WarehouseUserDetails.ListWarehouseUserDetails();

            while (reader.Read())
            {
                wMS_WarehouseUser.Add(GetWarehouseUserFromReader(reader));
            }
            return wMS_WarehouseUser;
        }
        #endregion

        #region methods for w m s_ stock count

        // Methods that work with W M S_ Stock Count
        internal abstract StockCountDetails.ListStockCountDetails GetStockCounts(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockCountsCount();
        internal abstract StockCountDetails.ListStockCountDetails GetStockCountsLocationID(Int64 locationID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockCountsLocationIDCount(Int64 locationID);

        internal abstract StockCountDetails.ListStockCountDetails GetStockCounts(Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockCountsCount(Int64 warehouseSupplID);

        internal abstract StockCountDetails.ListStockCountDetails GetStockCounts(DateTime fromDate, DateTime toDate, Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockCountsCount(DateTime fromDate, DateTime toDate, Int64 warehouseSupplID);

        internal abstract StockCountDetails.ListStockCountDetails GetStockCountsProductID(Int64 productSupplimentID, Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockCountsProductIDCount(Int64 productSupplimentID, Int64 warehouseSupplID);
        internal abstract StockCountDetails.ListStockCountDetails GetStockCountsProductID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockCountsProductIDCount(Int64 productSupplimentID);


        internal abstract StockCountDetails.ListStockCountDetails GetStockCountsUOM(int uOMID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockCountsUOMCount(int uOMID);
        internal abstract StockCountDetails.ListStockCountDetails GetStockCountsUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockCountsUpdatedByCount(int userID);
        internal abstract StockCountDetails.ListStockCountDetails GetStockCountsWarehouseID(Int64 warehouseSupplID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetStockCountsWarehouseIDCount(Int64 warehouseSupplID);
        internal abstract StockCountDetails GetStockCountByID(Int64 stockCountID);

        internal abstract int InsertStockCount(StockCountDetails wMS_StockCount);
        internal abstract bool UpdateStockCount(StockCountDetails wMS_StockCount);
        internal abstract bool DeleteStockCount(Int64 stockCountID);


        protected virtual StockCountDetails GetStockCountFromReader(IDataReader reader)
        {
            return new StockCountDetails(
                DataAccess.CastTo<Int64>(reader["StockCountID"]),
                DataAccess.CastTo<DateTime?>(reader["CountDate"]),
                DataAccess.CastTo<Int64?>(reader["ProductID"]),
                DataAccess.CastTo<int?>(reader["ActualQty"]),
                DataAccess.CastTo<int?>(reader["PhyQty"]),
                DataAccess.CastTo<int?>(reader["UOM"]),
                DataAccess.CastTo<Int64?>(reader["LocationID"]),
                DataAccess.CastTo<string>(reader["GropuID"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<Int64?>(reader["WarehouseID"]));
        }

        protected virtual StockCountDetails.ListStockCountDetails GetStockCountCollectionFromReader(IDataReader reader)
        {
            StockCountDetails.ListStockCountDetails wMS_StockCount = new StockCountDetails.ListStockCountDetails();

            while (reader.Read())
            {
                wMS_StockCount.Add(GetStockCountFromReader(reader));
            }
            return wMS_StockCount;
        }
        #endregion

        #region methods for w m s_ sequencenos

        // Methods that work with W M S_ Sequencenos
        internal abstract SequencenoDetails.ListSequencenoDetails GetSequencenos(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetSequencenosCount();
        internal abstract SequencenoDetails GetSequencenoByID(int transTypeID);

        internal abstract int InsertSequenceno(SequencenoDetails wMS_Sequenceno);
        internal abstract bool UpdateSequenceno(SequencenoDetails wMS_Sequenceno);
        internal abstract bool DeleteSequenceno(int transTypeID);


        protected virtual SequencenoDetails GetSequencenoFromReader(IDataReader reader)
        {
            return new SequencenoDetails(
                DataAccess.CastTo<int>(reader["TransTypeID"]),
                DataAccess.CastTo<decimal?>(reader["SqnceNo"]));
        }

        protected virtual SequencenoDetails.ListSequencenoDetails GetSequencenoCollectionFromReader(IDataReader reader)
        {
            SequencenoDetails.ListSequencenoDetails wMS_Sequenceno = new SequencenoDetails.ListSequencenoDetails();

            while (reader.Read())
            {
                wMS_Sequenceno.Add(GetSequencenoFromReader(reader));
            }
            return wMS_Sequenceno;
        }
        #endregion

        #region methods for w m s_ ware house

        // Methods that work with W M S_ Ware House
        internal abstract WareHouseDetails.ListWareHouseDetails GetWareHouses(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWareHousesCount();
        internal abstract WareHouseDetails.ListWareHouseDetails GetWareHousesUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWareHousesUpdatedByCount(int userID);
        internal abstract WareHouseDetails GetWareHouseByID(int wareHouseID);

        internal abstract int InsertWareHouse(WareHouseDetails wMS_WareHouse);
        internal abstract bool UpdateWareHouse(WareHouseDetails wMS_WareHouse);
        internal abstract bool DeleteWareHouse(int wareHouseID);


        protected virtual WareHouseDetails GetWareHouseFromReader(IDataReader reader)
        {
            return new WareHouseDetails(
                DataAccess.CastTo<int>(reader["WareHouseID"]),
                DataAccess.CastTo<string>(reader["Description"]),
                DataAccess.CastTo<int?>(reader["IsActive"]),
                DataAccess.CastTo<string>(reader["CountryId"]),
                DataAccess.CastTo<int?>(reader["IsRepPickup"]),
                DataAccess.CastTo<int?>(reader["IsAllowShip"]),
                DataAccess.CastTo<int?>(reader["UpdatedBy"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]));
        }

        protected virtual WareHouseDetails.ListWareHouseDetails GetWareHouseCollectionFromReader(IDataReader reader)
        {
            WareHouseDetails.ListWareHouseDetails wMS_WareHouse = new WareHouseDetails.ListWareHouseDetails();

            while (reader.Read())
            {
                wMS_WareHouse.Add(GetWareHouseFromReader(reader));
            }
            return wMS_WareHouse;
        }
        #endregion

        #region methods for vw_shipments

        // Methods that work with vw_shipments
        internal abstract ShipmentDetails.ListShipmentDetails GetShipments(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetShipmentsCount();
        internal abstract ShipmentDetails.ListShipmentDetails GetShipmentByID(decimal shipNo);
        internal abstract ShipmentDetails.ListShipmentDetails GetShipmentsSearch(decimal? ShipNo, string OrderNum, string ReceiptNum, DateTime? OrderDate1, DateTime? OrderDate2);
        internal abstract ShipmentDetails.ListShipmentDetails GetShipmentStats(DateTime date, string Description);

        internal abstract int InsertShipment(ShipmentDetails vw_shipment);
        internal abstract bool UpdateShipment(ShipmentDetails vw_shipment);
        internal abstract bool DeleteShipment(decimal shipNo);


        protected virtual ShipmentDetails GetShipmentFromReader(IDataReader reader)
        {
            return new ShipmentDetails(
                DataAccess.CastTo<decimal>(reader["ShipNo"]),
                DataAccess.CastTo<string>(reader["OrderNum"]),
                DataAccess.CastTo<string>(reader["ReceiptNum"]),
                DataAccess.CastTo<DateTime?>(reader["OrderDate"]),
                DataAccess.CastTo<int?>(reader["Week"]),
                DataAccess.CastTo<int?>(reader["Year"]),
                DataAccess.CastTo<string>(reader["RecipientName"]),
                DataAccess.CastTo<string>(reader["ContactNo"]),
                DataAccess.CastTo<string>(reader["ContactNo_Home"]),
                DataAccess.CastTo<string>(reader["ContactNo_Mobile"]),
                DataAccess.CastTo<string>(reader["ContactNo_Office"]),
                DataAccess.CastTo<string>(reader["Addr1"]),
                DataAccess.CastTo<string>(reader["ZipCode"]),
                DataAccess.CastTo<string>(reader["Addr2"]),
                DataAccess.CastTo<string>(reader["City"]),
                DataAccess.CastTo<string>(reader["State"]),
                DataAccess.CastTo<decimal>(reader["LogNo"]),
                DataAccess.CastTo<DateTime?>(reader["TransDate"]),
                DataAccess.CastTo<string>(reader["UserID"]),
                DataAccess.CastTo<string>(reader["StatusDesc"]),
                DataAccess.CastTo<string>(reader["CountryName"]),
                DataAccess.CastTo<string>(reader["Description"]));
        }

        protected virtual ShipmentDetails.ListShipmentDetails GetShipmentCollectionFromReader(IDataReader reader)
        {
            ShipmentDetails.ListShipmentDetails vw_shipment = new ShipmentDetails.ListShipmentDetails();

            while (reader.Read())
            {
                vw_shipment.Add(GetShipmentFromReader(reader));
            }
            return vw_shipment;
        }

        protected virtual ShipmentDetails GetShipmentFromReader1(IDataReader reader)
        {
            return new ShipmentDetails(0, null, null, null, null, null, null,
                Convert.ToString(reader["FIELD_1"]),
                DataAccess.CastTo<string>(reader["FIELD_2"]),
                DataAccess.CastTo<string>(reader["FIELD_3"]),
                null, null, null, null, null, null, 0, null, null, null, null, null);
        }

        protected virtual ShipmentDetails.ListShipmentDetails GetShipmentCollectionFromReader1(IDataReader reader)
        {
            ShipmentDetails.ListShipmentDetails vw_shipment = new ShipmentDetails.ListShipmentDetails();

            while (reader.Read())
            {
                vw_shipment.Add(GetShipmentFromReader1(reader));
            }
            return vw_shipment;
        }
        #endregion

        #region methods for w m s_ w s tracking

        // Methods that work with W M S_ W S Tracking
        internal abstract WSTrackingDetails.ListWSTrackingDetails GetWSTrackings(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWSTrackingsCount();
        internal abstract WSTrackingDetails.ListWSTrackingDetails GetWSTrackingsOrderlineID(Int64 orderLineID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWSTrackingsOrderlineIDCount(Int64 orderLineID);
        internal abstract WSTrackingDetails.ListWSTrackingDetails GetWSTrackingsUserID(int userID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetWSTrackingsUserIDCount(int userID);
        internal abstract WSTrackingDetails GetWSTrackingByID(Int64 trackID);

        internal abstract int InsertWSTracking(WSTrackingDetails wMS_WSTracking);
        internal abstract bool UpdateWSTracking(WSTrackingDetails wMS_WSTracking);
        internal abstract bool DeleteWSTracking(Int64 trackID);


        protected virtual WSTrackingDetails GetWSTrackingFromReader(IDataReader reader)
        {
            return new WSTrackingDetails(
                DataAccess.CastTo<Int64>(reader["TrackID"]),
                DataAccess.CastTo<Int64?>(reader["OrderlineID"]),
                DataAccess.CastTo<string>(reader["ShipNo"]),
                DataAccess.CastTo<DateTime?>(reader["TrackingDate"]),
                DataAccess.CastTo<string>(reader["StatusReceived"]),
                DataAccess.CastTo<string>(reader["Description"]),
                DataAccess.CastTo<int?>(reader["UserID"]),
                DataAccess.CastTo<string>(reader["Remarks"]));
        }

        protected virtual WSTrackingDetails.ListWSTrackingDetails GetWSTrackingCollectionFromReader(IDataReader reader)
        {
            WSTrackingDetails.ListWSTrackingDetails wMS_WSTracking = new WSTrackingDetails.ListWSTrackingDetails();

            while (reader.Read())
            {
                wMS_WSTracking.Add(GetWSTrackingFromReader(reader));
            }
            return wMS_WSTracking;
        }
        #endregion

        #region methods for india_Invoice
        internal abstract DataSet India_Export(DateTime DateReceive, int BatchNo);
        internal abstract Boolean India_BulkShipUpdate(DateTime DateReceive, int BatchNo, ref string ReturnMsg);
        internal abstract Boolean India_BulkShipAdd(DataSet BulkShip, string DateReceive, string UserID, ref int BatchNo, ref string ReturnMsg);
        internal abstract DataSet India_PrintBulkShipAdd(System.Xml.XmlDocument BulkShip, string type);
        internal abstract DataSet India_PrintBulkShipUpdate(DataSet myDs, System.Xml.XmlDocument BulkShip);
        internal abstract DataSet India_RePrintInvoice(System.Xml.XmlDocument BulkShip);
        #endregion

        #region RepOffice
        internal abstract string AddRHS(string RecipientName, string RecipientID, string remark, DateTime EPUDate, string UserID, string Country, DataSet OutTable, Int32 warehouseid);
        internal abstract string GetMaxRISNo(string CountryID);
        internal abstract string UpdateWMS_RopDetails_InActive(DataSet ds);
        #endregion


        #region methods for wms_SubContract
        internal abstract SubContractDetails.ListSubContractDetails GetSubContractOrderLines(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetSubContractOrderLinesCount();

        internal abstract SubContractDetails.ListSubContractDetails GetSubContractOrderLinesOrderHeaderID(Int64 orderheaderid, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetSubContractOrderLinesOrderHeaderIDCount(Int64 orderheaderid);

        internal abstract SubContractDetails GetSubContractOrderLineByID(Int64 orderLineID);


        internal abstract int InsertSubContractOrderLine(SubContractDetails wMS_OrderLine);


        internal abstract bool UpdateSubContractOrderLine(SubContractDetails wMS_OrderLine);

        internal abstract bool DeleteSubContractOrderHeaderID(long orderheaderid);

        protected virtual SubContractDetails GetSubContractOrderLineFromReader(IDataReader reader)
        {
            return new SubContractDetails(
                DataAccess.CastTo<Int64?>(reader["OrderLineID"]),
                DataAccess.CastTo<Int64?>(reader["OrderHeaderID"]),
                DataAccess.CastTo<string>(reader["PONo"]),
                DataAccess.CastTo<decimal?>(reader["ItemNoOfPO"]),
                DataAccess.CastTo<Int64?>(reader["ProductID"]),
            DataAccess.CastTo<decimal?>(reader["ProdReqQty"]),
            DataAccess.CastTo<decimal?>(reader["ProdRecIssueQty"]),
            DataAccess.CastTo<string>(reader["OutProdDesc"]),
            DataAccess.CastTo<Int64?>(reader["CreateUser"]),
            DataAccess.CastTo<DateTime?>(reader["CreateDate"]),
            DataAccess.CastTo<Int64?>(reader["UpdateUser"]),
            DataAccess.CastTo<DateTime?>(reader["UpdateDate"]),
            DataAccess.CastTo<int?>(reader["IsActive"]));
        }

        protected virtual SubContractDetails.ListSubContractDetails GetSubContractOrderLineCollectionFromReader(IDataReader reader)
        {
            SubContractDetails.ListSubContractDetails wMS_OrderLine = new SubContractDetails.ListSubContractDetails();

            while (reader.Read())
            {
                wMS_OrderLine.Add(GetSubContractOrderLineFromReader(reader));
            }
            return wMS_OrderLine;
        }
        #endregion


        #region methods for wms_SubContractSubProduct
        internal abstract SubContractSubProductDetails.ListSubContractSubProductDetails GetSubContractSubProductOrderLines(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetSubContractSubProductOrderLinesCount();

        internal abstract SubContractSubProductDetails.ListSubContractSubProductDetails GetSubContractSubProductOrderLinesOrderHeaderID(Int64 orderheaderid, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetSubContractSubProductOrderLinesOrderHeaderIDCount(Int64 orderheaderid);

        internal abstract SubContractSubProductDetails GetSubContractSubProductOrderLineByID(Int64 orderLineID, Int64 subProductID);


        internal abstract int InsertSubContractSubProductOrderLine(SubContractSubProductDetails wMS_OrderLine);

        internal abstract SubContractSubProductDetails.ListSubContractSubProductDetails GetSubContractSubProductOrderLinesOrderLineID(Int64 orderlineid, string sortExpression, int pageIndex, int pageSize);

        internal abstract bool UpdateSubContractSubProductOrderLine(SubContractSubProductDetails wMS_SubContractOrderLine);

        internal abstract bool DeleteSubContractSubProductOrderHeaderID(long orderheaderid);

        protected virtual SubContractSubProductDetails GetSubContractSubProductOrderLineFromReader(IDataReader reader)
        {
            return new SubContractSubProductDetails(
                DataAccess.CastTo<Int64?>(reader["OrderLineID"]),
                DataAccess.CastTo<Int64?>(reader["OrderHeaderID"]),
                DataAccess.CastTo<string>(reader["PONo"]),
                DataAccess.CastTo<decimal?>(reader["ItemNoOfPO"]),
            DataAccess.CastTo<Int64?>(reader["SubProductID"]),
             DataAccess.CastTo<decimal?>(reader["SubProdReqQty"]),
            DataAccess.CastTo<decimal?>(reader["SubProdRecIssueQty"]),
            DataAccess.CastTo<string>(reader["OutSubProdDesc"]),
            DataAccess.CastTo<Int64?>(reader["CreateUser"]),
            DataAccess.CastTo<DateTime?>(reader["CreateDate"]),
            DataAccess.CastTo<Int64?>(reader["UpdateUser"]),
            DataAccess.CastTo<DateTime?>(reader["UpdateDate"]),
            DataAccess.CastTo<int?>(reader["IsActive"]),
            DataAccess.CastTo<long?>(reader["AltProductID"]),
            DataAccess.CastTo<int>(reader["AltQty"])
            );
        }

        protected virtual SubContractSubProductDetails.ListSubContractSubProductDetails GetSubContractSubProductOrderLineCollectionFromReader(IDataReader reader)
        {
            SubContractSubProductDetails.ListSubContractSubProductDetails wMS_OrderLine = new SubContractSubProductDetails.ListSubContractSubProductDetails();

            while (reader.Read())
            {
                wMS_OrderLine.Add(GetSubContractSubProductOrderLineFromReader(reader));
            }
            return wMS_OrderLine;
        }
        #endregion



        internal abstract string getBatchNoFromRSID(Int32 RSID);
        internal abstract string Test(Int64 PONo);
        // added by raymond chiu on 2010-03-23

        protected virtual ALTBOMDetails.ListALTBOMDetails GetALTBOMCollectionFromReader(IDataReader reader)
        {
            ALTBOMDetails.ListALTBOMDetails wMS_BOM = new ALTBOMDetails.ListALTBOMDetails();

            while (reader.Read())
            {
                wMS_BOM.Add(GetALTBOMFromReader(reader));
            }
            return wMS_BOM;
        }

        protected virtual ALTBOMDetails GetALTBOMFromReader(IDataReader reader)
        {
            return new ALTBOMDetails(
                DataAccess.CastTo<Int64>(reader["ProductID"]),
                DataAccess.CastTo<Int64?>(reader["AssemblyID"]),
                DataAccess.CastTo<int>(reader["Qty"]),
                DataAccess.CastTo<int>(reader["RootQty"]),
                DataAccess.CastTo<int>(reader["Level"]),
                DataAccess.CastTo<string>(reader["Path"]),
                DataAccess.CastTo<DateTime?>(reader["UpdatedDate"]),
                DataAccess.CastTo<int>(reader["UserID"]));
        }
        internal abstract ALTBOMDetails.ListALTBOMDetails GetALTBOMs(string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetALTBOMsCount();
        internal abstract ALTBOMDetails.ListALTBOMDetails GetALTBOMsAssemblyID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize);
        internal abstract int GetALTBOMsAssemblyIDCount(Int64 assemblyid);
        internal abstract int InsertALTBOM(ALTBOMDetails wMS_BOM);
        internal abstract bool UpdateALTBOM(ALTBOMDetails wMS_BOM);
        internal abstract bool DeleteALTBOM(Int64 productID, Int64 assemblyID);
        internal abstract ALTBOMDetails GetALTBOMByID(Int64 productID, Int64 assemblyid);
        internal abstract ALTPOBOMDetails.ListALTPOBOMDetails GetAltBomByOrderlineID(long orderlineid);

        protected virtual ALTPOBOMDetails.ListALTPOBOMDetails GetALTPOBOMCollectionFromReader(IDataReader reader)
        {
            ALTPOBOMDetails.ListALTPOBOMDetails wMS_BOM = new ALTPOBOMDetails.ListALTPOBOMDetails();

            while (reader.Read())
            {
                wMS_BOM.Add(GetALTPOBOMFromReader(reader));
            }
            return wMS_BOM;
        }

        protected virtual ALTPOBOMDetails GetALTPOBOMFromReader(IDataReader reader)
        {
            return new ALTPOBOMDetails(
                DataAccess.CastTo<Int64>(reader["OrderLineID"]),
                DataAccess.CastTo<Int64>(reader["SubProductID"]),
                DataAccess.CastTo<Int64?>(reader["AltProductID"]),
                DataAccess.CastTo<int>(reader["AltQty"])
                );
        }
        internal abstract int GetAltProductIDCount(long altProductID);

        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLineBatchNoByProduct(Int32 productSupplimentID, DateTime datefrom, DateTime dateto);
        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLineBatchNoByBatchNo(string BatchNo);
        internal abstract OrderLineDetails.ListOrderLineDetails GetOrderLineBatchNoByShipNo(Int32 ShipNo);

        #region LMIDLink1,2

        internal abstract LMIDLink1Details.ListLMIDLink1Details GetLMIDLink1ByParentLMID(string LMIDParent, Int64 orderLineID);
        internal abstract LMIDLink2Details.ListLMIDLink2Details GetLMIDLink2ByParentLMID(int whichtable, string LMIDParent, Int64 orderLineID);
        internal abstract int InsertLMIDLink1(LMIDLink1Details temp);
        internal abstract int InsertLMIDLink2(int whichtable, LMIDLink2Details temp);
        internal abstract DataSet GetLMIDLink1ByBatchNo(string BatchNo);
        internal abstract DataSet GetLMIDLink1ByProduct(Int64 Product, DateTime datefrom, DateTime dateto);
        internal abstract int UpdateCancelQty(Int64 ID, int CancelQty);

        protected virtual LMIDLink1Details GetLMIDLink1FromReader(IDataReader reader)
        {
            return new LMIDLink1Details(
                DataAccess.CastTo<Int64>(reader["OrderHeaderID"]),
                DataAccess.CastTo<Int64>(reader["OrderLineID"]),
                DataAccess.CastTo<decimal?>(reader["PONo"]),
                DataAccess.CastTo<decimal?>(reader["ItemNoOfPO"]),
            DataAccess.CastTo<string>(reader["LMIDParent"]),
             DataAccess.CastTo<Int64>(reader["ParentID"]),
            DataAccess.CastTo<int>(reader["ParentQty"]),
            DataAccess.CastTo<string>(reader["LMIDChild"]),
            DataAccess.CastTo<Int64?>(reader["ChildID"]),
            DataAccess.CastTo<int?>(reader["ChildQty"]),
            DataAccess.CastTo<int?>(reader["BomQty"]),
            DataAccess.CastTo<string>(reader["LMIDAltChild"]),
            DataAccess.CastTo<Int64?>(reader["AltChildID"]),
            DataAccess.CastTo<int?>(reader["AltChildQty"]),
            DataAccess.CastTo<int?>(reader["AltBomQty"]),
            DataAccess.CastTo<DateTime>(reader["CreateDate"]),
            DataAccess.CastTo<int?>(reader["CancelQty"]),
            DataAccess.CastTo<long?>(reader["ID"])
            );
        }

        protected virtual LMIDLink1Details.ListLMIDLink1Details GetLMIDLink1CollectionFromReader(IDataReader reader)
        {
            LMIDLink1Details.ListLMIDLink1Details wMS_LMIDLink1 = new LMIDLink1Details.ListLMIDLink1Details();

            while (reader.Read())
            {
                wMS_LMIDLink1.Add(GetLMIDLink1FromReader(reader));
            }
            return wMS_LMIDLink1;
        }

        protected virtual LMIDLink2Details GetLMIDLink2FromReader(IDataReader reader)
        {
            return new LMIDLink2Details(
                DataAccess.CastTo<Int64>(reader["OrderHeaderID"]),
                DataAccess.CastTo<Int64>(reader["OrderLineID"]),
                DataAccess.CastTo<decimal?>(reader["PONo"]),
                DataAccess.CastTo<decimal?>(reader["ItemNoOfPO"]),
            DataAccess.CastTo<string>(reader["LMIDParent"]),
             DataAccess.CastTo<Int64>(reader["ParentID"]),
            DataAccess.CastTo<int>(reader["ParentQty"]),
            DataAccess.CastTo<string>(reader["LMIDChild"]),
            DataAccess.CastTo<Int64>(reader["ChildID"]),
            DataAccess.CastTo<int>(reader["ChildQty"])
            );
        }

        protected virtual LMIDLink2Details.ListLMIDLink2Details GetLMIDLink2CollectionFromReader(IDataReader reader)
        {
            LMIDLink2Details.ListLMIDLink2Details wMS_LMIDLink2 = new LMIDLink2Details.ListLMIDLink2Details();

            while (reader.Read())
            {
                wMS_LMIDLink2.Add(GetLMIDLink2FromReader(reader));
            }
            return wMS_LMIDLink2;
        }
        #endregion
    }
}
