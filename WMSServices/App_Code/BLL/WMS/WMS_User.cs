//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class User : BaseWMS
    {
        #region ListUser custom collection
        public partial class ListUser : List<User>
        {
            public ListUser() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<User> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public User()
        {
            this.AlertTypes = new BLL.WMS.AlertType.ListAlertType();
            this.Audits = new BLL.WMS.Audit.ListAudit();
            this.Categories = new BLL.WMS.Category.ListCategory();
            this.ClassOfGoods = new BLL.WMS.ClassOfGood.ListClassOfGood();
            this.Inventories = new BLL.WMS.Inventory.ListInventory();
            this.Locations = new BLL.WMS.Location.ListLocation();
            this.Modules = new BLL.WMS.Module.ListModule();
            this.OrderHeaders = new BLL.WMS.OrderHeader.ListOrderHeader();
            this.OrderLines = new BLL.WMS.OrderLine.ListOrderLine();
            this.OrderStatusses = new BLL.WMS.OrderStatus.ListOrderStatus();
            this.OrderTypes = new BLL.WMS.OrderType.ListOrderType();
            this.Privileges = new BLL.WMS.Privilege.ListPrivilege();
            this.ProductTransactions = new BLL.WMS.ProductTransaction.ListProductTransaction();
            this.Roles = new BLL.WMS.Role.ListRole();
            this.StockTypes = new BLL.WMS.StockType.ListStockType();
            this.StorageTypes = new BLL.WMS.StorageType.ListStorageType();
            this.TransactionTypes = new BLL.WMS.TransactionType.ListTransactionType();
            this.UnitOfMeasures = new BLL.WMS.UnitOfMeasure.ListUnitOfMeasure();
            this.WarehouseSuppliments = new BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment();
            this.WarehouseUsers = new BLL.WMS.WarehouseUser.ListWarehouseUser();
        }

        public User(int userID, string userName, string fullName, string nRIC, string designation, string address, string contactNo, string email, DateTime? dOB, string status, string password,
            int? updatedBy, DateTime? updatedDate, string departmentID, int? accessLevelID, int? changeWHID, string countryCode, int? opMultiWH, int? superuser)
        {
            this.UserID = userID;
            this.UserName = userName;
            this.FullName = fullName;
            this.NRIC = nRIC;
            this.Designation = designation;
            this.Address = address;
            this.ContactNo = contactNo;
            this.Email = email;
            this.DOB = dOB;
            this.Status = status;
            this.Password = password;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.DepartmentID = departmentID;
            this.AccessLevelID = accessLevelID;
            this.ChangeWHID = changeWHID;
            this.CountryCode = countryCode;
            this.OPMultiWH = opMultiWH;
            this.SuperUser = superuser;
        }

        public User Clone()
        {
            User newUser = new User(
                this.UserID,
                this.UserName,
                this.FullName,
                this.NRIC,
                this.Designation,
                this.Address,
                this.ContactNo,
                this.Email,
                this.DOB,
                this.Status,
                this.Password,
                this.UpdatedBy,
                this.UpdatedDate, this.DepartmentID, this.AccessLevelID, this.ChangeWHID, this.CountryCode, this.OPMultiWH, this.SuperUser);
            newUser.AlertTypes = this.AlertTypes;
            newUser.Audits = this.Audits;
            newUser.Categories = this.Categories;
            newUser.ClassOfGoods = this.ClassOfGoods;
            newUser.Inventories = this.Inventories;
            newUser.Locations = this.Locations;
            newUser.Modules = this.Modules;
            newUser.OrderHeaders = this.OrderHeaders;
            newUser.OrderLines = this.OrderLines;
            newUser.OrderStatusses = this.OrderStatusses;
            newUser.OrderTypes = this.OrderTypes;
            newUser.Privileges = this.Privileges;
            newUser.ProductTransactions = this.ProductTransactions;
            newUser.Roles = this.Roles;
            newUser.StockTypes = this.StockTypes;
            newUser.StorageTypes = this.StorageTypes;
            newUser.TransactionTypes = this.TransactionTypes;
            newUser.UnitOfMeasures = this.UnitOfMeasures;
            newUser.WarehouseSuppliments = this.WarehouseSuppliments;
            newUser.WarehouseUsers = this.WarehouseUsers;
            return newUser;
        }
        #endregion

        #region properties
        private int _userID;
        public int UserID
        {
            get
            {
                return _userID;
            }
            set
            {
                _userID = value;
            }
        }

        private string _userName;
        public string UserName
        {
            get
            {
                return _userName;
            }
            set
            {
                if ((value != null && value.Length > 30) || (value == null))
                    throw new ArgumentOutOfRangeException("Invalid value for UserName", value, value.ToString());
                _userName = value;
            }
        }

        private string _fullName;
        public string FullName
        {
            get
            {
                return _fullName;
            }
            set
            {
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for FullName", value, value.ToString());
                _fullName = value;
            }
        }

        private string _nRIC;
        public string NRIC
        {
            get
            {
                return _nRIC;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for NRIC", value, value.ToString());
                _nRIC = value;
            }
        }

        private string _designation;
        public string Designation
        {
            get
            {
                return _designation;
            }
            set
            {
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for Designation", value, value.ToString());
                _designation = value;
            }
        }

        private string _address;
        public string Address
        {
            get
            {
                return _address;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Address", value, value.ToString());
                _address = value;
            }
        }

        private string _contactNo;
        public string ContactNo
        {
            get
            {
                return _contactNo;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for ContactNo", value, value.ToString());
                _contactNo = value;
            }
        }

        private string _email;
        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for Email", value, value.ToString());
                _email = value;
            }
        }

        private string _departmentID;
        public string DepartmentID
        {
            get { return this._departmentID; }
            set { this._departmentID = value; }
        }

        private int? _accessLevelID;
        public int? AccessLevelID
        {
            get { return this._accessLevelID; }
            set { this._accessLevelID = value; }
        }

        private int? _changeWHID;
        public int? ChangeWHID
        {
            get { return this._changeWHID; }
            set { this._changeWHID = value; }
        }

        private DateTime? _dOB;
        public DateTime? DOB
        {
            get
            {
                return _dOB;
            }
            set
            {
                _dOB = value;
            }
        }

        private string _status;
        public string Status
        {
            get
            {
                return _status;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for Status", value, value.ToString());
                _status = value;
            }
        }

        private string _password;
        public string Password
        {
            get
            {
                return _password;
            }
            set
            {
                if (value != null && value.Length > 130)
                    throw new ArgumentOutOfRangeException("Invalid value for Password", value, value.ToString());
                _password = value;
            }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get
            {
                return _updatedBy;
            }
            set
            {
                _updatedBy = value;
            }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get
            {
                return _updatedDate;
            }
            set
            {
                _updatedDate = value;
            }
        }

        private string _countryCode;
        public string CountryCode
        {
            get { return _countryCode; }
            set { _countryCode = value; }
        }

        public string DefaultLookUpText
        {
            get { return this.FullName; }
            set { }
        }

        public int? OPMultiWH { get; set; }

        public int? SuperUser { get; set; }
        #endregion

        #region child property collections
        public BLL.WMS.AlertType.ListAlertType AlertTypes { get; set; }
        public BLL.WMS.Audit.ListAudit Audits { get; set; }
        public BLL.WMS.Category.ListCategory Categories { get; set; }
        public BLL.WMS.ClassOfGood.ListClassOfGood ClassOfGoods { get; set; }
        public BLL.WMS.Inventory.ListInventory Inventories { get; set; }
        public BLL.WMS.Location.ListLocation Locations { get; set; }
        public BLL.WMS.Module.ListModule Modules { get; set; }
        public BLL.WMS.OrderHeader.ListOrderHeader OrderHeaders { get; set; }
        public BLL.WMS.OrderLine.ListOrderLine OrderLines { get; set; }
        public BLL.WMS.OrderStatus.ListOrderStatus OrderStatusses { get; set; }
        public BLL.WMS.OrderType.ListOrderType OrderTypes { get; set; }
        public BLL.WMS.Privilege.ListPrivilege Privileges { get; set; }
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactions { get; set; }
        public BLL.WMS.Role.ListRole Roles { get; set; }
        public BLL.WMS.StockType.ListStockType StockTypes { get; set; }
        public BLL.WMS.StorageType.ListStorageType StorageTypes { get; set; }
        public BLL.WMS.TransactionType.ListTransactionType TransactionTypes { get; set; }
        public BLL.WMS.UnitOfMeasure.ListUnitOfMeasure UnitOfMeasures { get; set; }
        public BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment WarehouseSuppliments { get; set; }
        public BLL.WMS.WarehouseUser.ListWarehouseUser WarehouseUsers { get; set; }
        #endregion

        #region parent objects

        private User _userUpdatedBy = null;
        [XmlIgnore]
        public User UserByUpdatedBy
        {
            get
            {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
        }

        private AccountStatus _accountstatusStatus = null;
        public AccountStatus AccountStatusByStatus
        {
            get
            {
                if (_accountstatusStatus == null && this.Status != null)
                    _accountstatusStatus = AccountStatus.GetAccountStatusByID((string)this.Status);
                return _accountstatusStatus;
            }
            set { }
        }

        private BLL.WMS.User.ListUser _usersUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.User.ListUser UsersByUpdatedBy
        {
            get
            {
                if (_usersUpdatedBy == null && this.UpdatedBy != null)
                    _usersUpdatedBy = BLL.WMS.User.GetUsersUpdatedBy((int)this.UpdatedBy);
                return _usersUpdatedBy;
            }
        }
        #endregion

        #region child collections

        private BLL.WMS.AlertType.ListAlertType _alerttypesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.AlertType.ListAlertType AlertTypesByUpdatedBy
        {
            get
            {
                if (_alerttypesUpdatedBy == null)
                    _alerttypesUpdatedBy = BLL.WMS.AlertType.GetAlertTypesUpdatedBy(this.UserID);
                return _alerttypesUpdatedBy;
            }
        }

        private BLL.WMS.Audit.ListAudit _auditsUserID = null;
        [XmlIgnore]
        public BLL.WMS.Audit.ListAudit AuditsByUserID
        {
            get
            {
                if (_auditsUserID == null)
                    _auditsUserID = BLL.WMS.Audit.GetAuditsUserID(this.UserID);
                return _auditsUserID;
            }
        }

        private BLL.WMS.Category.ListCategory _categoriesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.Category.ListCategory CategoriesByUpdatedBy
        {
            get
            {
                if (_categoriesUpdatedBy == null)
                    _categoriesUpdatedBy = BLL.WMS.Category.GetCategoriesUpdatedBy(this.UserID);
                return _categoriesUpdatedBy;
            }
        }

        private BLL.WMS.ClassOfGood.ListClassOfGood _classofgoodsUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.ClassOfGood.ListClassOfGood ClassOfGoodsByUpdatedBy
        {
            get
            {
                if (_classofgoodsUpdatedBy == null)
                    _classofgoodsUpdatedBy = BLL.WMS.ClassOfGood.GetClassOfGoodsUpdatedBy(this.UserID);
                return _classofgoodsUpdatedBy;
            }
        }

        private BLL.WMS.Inventory.ListInventory _inventoriesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory InventoriesByUpdatedBy
        {
            get
            {
                if (_inventoriesUpdatedBy == null)
                    _inventoriesUpdatedBy = BLL.WMS.Inventory.GetInventoriesUpdatedBy(this.UserID);
                return _inventoriesUpdatedBy;
            }
        }

        private BLL.WMS.Location.ListLocation _locationsUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.Location.ListLocation LocationsByUpdatedBy
        {
            get
            {
                if (_locationsUpdatedBy == null)
                    _locationsUpdatedBy = BLL.WMS.Location.GetLocationsUpdatedBy(this.UserID);
                return _locationsUpdatedBy;
            }
        }

        private BLL.WMS.Module.ListModule _modulesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.Module.ListModule ModulesByUpdatedBy
        {
            get
            {
                if (_modulesUpdatedBy == null)
                    _modulesUpdatedBy = BLL.WMS.Module.GetModulesUpdatedBy(this.UserID);
                return _modulesUpdatedBy;
            }
        }

        private BLL.WMS.OrderHeader.ListOrderHeader _orderheadersUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.OrderHeader.ListOrderHeader OrderHeadersByUpdatedBy
        {
            get
            {
                if (_orderheadersUpdatedBy == null)
                    _orderheadersUpdatedBy = BLL.WMS.OrderHeader.GetOrderHeadersUpdatedBy(this.UserID);
                return _orderheadersUpdatedBy;
            }
        }

        private BLL.WMS.OrderLine.ListOrderLine _orderlinesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.OrderLine.ListOrderLine OrderLinesByUpdatedBy
        {
            get
            {
                if (_orderlinesUpdatedBy == null)
                    _orderlinesUpdatedBy = BLL.WMS.OrderLine.GetOrderLinesUpdatedBy(this.UserID);
                return _orderlinesUpdatedBy;
            }
        }

        private BLL.WMS.OrderStatus.ListOrderStatus _orderstatussesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.OrderStatus.ListOrderStatus OrderStatussesByUpdatedBy
        {
            get
            {
                if (_orderstatussesUpdatedBy == null)
                    _orderstatussesUpdatedBy = BLL.WMS.OrderStatus.GetOrderStatussesUpdatedBy(this.UserID);
                return _orderstatussesUpdatedBy;
            }
        }

        private BLL.WMS.OrderType.ListOrderType _ordertypesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.OrderType.ListOrderType OrderTypesByUpdatedBy
        {
            get
            {
                if (_ordertypesUpdatedBy == null)
                    _ordertypesUpdatedBy = BLL.WMS.OrderType.GetOrderTypesUpdatedBy(this.UserID);
                return _ordertypesUpdatedBy;
            }
        }

        private BLL.WMS.Privilege.ListPrivilege _privilegesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.Privilege.ListPrivilege PrivilegesByUpdatedBy
        {
            get
            {
                if (_privilegesUpdatedBy == null)
                    _privilegesUpdatedBy = BLL.WMS.Privilege.GetPrivilegesUpdatedBy(this.UserID);
                return _privilegesUpdatedBy;
            }
        }

        private BLL.WMS.ProductTransaction.ListProductTransaction _producttransactionsUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactionsByUpdatedBy
        {
            get
            {
                if (_producttransactionsUpdatedBy == null)
                    _producttransactionsUpdatedBy = BLL.WMS.ProductTransaction.GetProductTransactionsUpdatedBy(this.UserID);
                return _producttransactionsUpdatedBy;
            }
        }

        private BLL.WMS.Role.ListRole _rolesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.Role.ListRole RolesByUpdatedBy
        {
            get
            {
                if (_rolesUpdatedBy == null)
                    _rolesUpdatedBy = BLL.WMS.Role.GetRolesUpdatedBy(this.UserID);
                return _rolesUpdatedBy;
            }
        }

        private BLL.WMS.StockType.ListStockType _stocktypesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.StockType.ListStockType StockTypesByUpdatedBy
        {
            get
            {
                if (_stocktypesUpdatedBy == null)
                    _stocktypesUpdatedBy = BLL.WMS.StockType.GetStockTypesUpdatedBy(this.UserID);
                return _stocktypesUpdatedBy;
            }
        }

        private BLL.WMS.StorageType.ListStorageType _storagetypesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.StorageType.ListStorageType StorageTypesByUpdatedBy
        {
            get
            {
                if (_storagetypesUpdatedBy == null)
                    _storagetypesUpdatedBy = BLL.WMS.StorageType.GetStorageTypesUpdatedBy(this.UserID);
                return _storagetypesUpdatedBy;
            }
        }

        private BLL.WMS.TransactionType.ListTransactionType _transactiontypesUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.TransactionType.ListTransactionType TransactionTypesByUpdatedBy
        {
            get
            {
                if (_transactiontypesUpdatedBy == null)
                    _transactiontypesUpdatedBy = BLL.WMS.TransactionType.GetTransactionTypesUpdatedBy(this.UserID);
                return _transactiontypesUpdatedBy;
            }
        }

        private BLL.WMS.UnitOfMeasure.ListUnitOfMeasure _unitofmeasuresUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.UnitOfMeasure.ListUnitOfMeasure UnitOfMeasuresByUpdatedBy
        {
            get
            {
                if (_unitofmeasuresUpdatedBy == null)
                    _unitofmeasuresUpdatedBy = BLL.WMS.UnitOfMeasure.GetUnitOfMeasuresUpdatedBy(this.UserID);
                return _unitofmeasuresUpdatedBy;
            }
        }

        private BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment _warehousesupplimentsPersonIncharge = null;
        [XmlIgnore]
        public BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment WarehouseSupplimentsByPersonIncharge
        {
            get
            {
                if (_warehousesupplimentsPersonIncharge == null)
                    _warehousesupplimentsPersonIncharge = BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentsPersonIncharge(this.UserID);
                return _warehousesupplimentsPersonIncharge;
            }
        }

        private BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment _warehousesupplimentsUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment WarehouseSupplimentsByUpdatedBy
        {
            get
            {
                if (_warehousesupplimentsUpdatedBy == null)
                    _warehousesupplimentsUpdatedBy = BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentsUpdatedBy(this.UserID);
                return _warehousesupplimentsUpdatedBy;
            }
        }

        private BLL.WMS.WarehouseUser.ListWarehouseUser _warehouseusersUpdatedBy = null;
        [XmlIgnore]
        public BLL.WMS.WarehouseUser.ListWarehouseUser WarehouseUsersByUpdatedBy
        {
            get
            {
                if (_warehouseusersUpdatedBy == null)
                    _warehouseusersUpdatedBy = BLL.WMS.WarehouseUser.GetWarehouseUsersUpdatedBy(this.UserID);
                return _warehouseusersUpdatedBy;
            }
        }

        private BLL.WMS.WarehouseUser.ListWarehouseUser _warehouseusersUserID = null;
        [XmlIgnore]
        public BLL.WMS.WarehouseUser.ListWarehouseUser WarehouseUsersByUserID
        {
            get
            {
                if (_warehouseusersUserID == null)
                    _warehouseusersUserID = BLL.WMS.WarehouseUser.GetWarehouseUsersUserID(this.UserID);
                return _warehouseusersUserID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all User
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListUser GetUsers()
        {
            return User.GetUsers("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all User
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListUser GetUsers(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListUser list_User = null;
            string key = "WMS_User_GetUsers_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_User = (ListUser)data;
            }
            else
            {
                list_User = User.GetUserListFromUserDetailsList(SiteProvider.WMS.GetUsers(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_User);
            }
            return list_User;
        }

        /// <summary>
        /// Returns the total number of User
        /// </summary>
        public static int GetUsersCount()
        {
            int UserCount = 0;
            string key = "WMS_User_GetUsersCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                UserCount = (int)data;
            }
            else
            {
                UserCount = SiteProvider.WMS.GetUsersCount();
                BaseWMS.CacheData(key, UserCount);
            }
            return UserCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all User by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListUser GetUsersUpdatedBy(int userID)
        {
            return User.GetUsersUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListUser GetUsersUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListUser list_WMS_User = null;

            string key = "WMS_UserGetUsersUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_User = (ListUser)data;
            }
            else
            {
                list_WMS_User = User.GetUserListFromUserDetailsList(SiteProvider.WMS.GetUsersUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_User);
            }
            return list_WMS_User;
        }

        /// <summary>
        /// Returns the total number of User
        /// </summary>
        public static int GetUsersUpdatedByCount(int userID)
        {
            int UserCount = 0;
            string key = "WMS_UserGetUsersUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                UserCount = (int)data;
            }
            else
            {
                UserCount = SiteProvider.WMS.GetUsersUpdatedByCount(userID);
                BaseWMS.CacheData(key, UserCount);
            }
            return UserCount;
        }

        /// <summary>
        ///  Returns a collection with all User by Status
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListUser GetUsersStatus(string status)
        {
            return User.GetUsersStatus(status, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListUser GetUsersStatus(string status, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListUser list_WMS_User = null;

            string key = "WMS_UserGetUsersStatusStatus_" + status.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_User = (ListUser)data;
            }
            else
            {
                list_WMS_User = User.GetUserListFromUserDetailsList(SiteProvider.WMS.GetUsersStatus(status, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_User);
            }
            return list_WMS_User;
        }

        /// <summary>
        /// Returns the total number of User
        /// </summary>
        public static int GetUsersStatusCount(string status)
        {
            int UserCount = 0;
            string key = "WMS_UserGetUsersStatusStatus_" + status.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                UserCount = (int)data;
            }
            else
            {
                UserCount = SiteProvider.WMS.GetUsersStatusCount(status);
                BaseWMS.CacheData(key, UserCount);
            }
            return UserCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of User filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static User GetUserByID(int userID)
        {
            User wMS_UserByID = null;
            string key = "WMS_User_GetUserByID_" + userID.ToString();

            object data = BizObject.Cache[key];
            if (data != null)
            {
                wMS_UserByID = (User)data;
            }
            else
            {
                wMS_UserByID = User.GetUserFromUserDetails(SiteProvider.WMS.GetUserByID(userID));
                BaseWMS.CacheData(key, wMS_UserByID);
            }
            return wMS_UserByID;
        }


        /// <summary>
        /// Insert a User and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertUser(User user)
        {
            int userid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master User
            /* 
               we plug the userid variable into 
               any child instance where UserID is required
            */
            try
            {
                TransManager.BeginTransaction();

                userid = SiteProvider.WMS.InsertUser(new UserDetails(
                0,
                user.UserName,
                user.FullName,
                user.NRIC,
                user.Designation,
                user.Address,
                user.ContactNo,
                user.Email,
                user.DOB,
                user.Status,
                user.Password,
                user.UpdatedBy,
                user.UpdatedDate, user.DepartmentID, user.AccessLevelID, user.ChangeWHID, user.CountryCode, user.OPMultiWH, user.SuperUser));

                // insert the child AlertType
                foreach (BLL.WMS.AlertType item in user.AlertTypes)
                {
                    AlertTypeDetails alerttype = new AlertTypeDetails(
                        item.AlertTypeID,
                        item.AlertTypeProperty,
                        item.Messege,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.RoleID,
                        item.Flag);
                    SiteProvider.WMS.InsertAlertType(alerttype);
                }

                // insert the child Audit
                foreach (BLL.WMS.Audit item in user.Audits)
                {
                    AuditDetails audit = new AuditDetails(
                        item.AuditID,
                        userid,
                        item.LoginTime,
                        item.LogoutTime,
                        item.IP);
                    SiteProvider.WMS.InsertAudit(audit);
                }

                // insert the child Category
                foreach (BLL.WMS.Category item in user.Categories)
                {
                    CategoryDetails category = new CategoryDetails(
                        item.CategoryID,
                        item.CategoryProperty,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.Description);
                    SiteProvider.WMS.InsertCategory(category);
                }

                // insert the child ClassOfGood
                foreach (BLL.WMS.ClassOfGood item in user.ClassOfGoods)
                {
                    ClassOfGoodDetails classofgood = new ClassOfGoodDetails(
                        item.ClassID,
                        item.Class,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.Description);
                    SiteProvider.WMS.InsertClassOfGood(classofgood);
                }

                // insert the child Inventory
                foreach (BLL.WMS.Inventory item in user.Inventories)
                {
                    InventoryDetails inventory = new InventoryDetails(
                        item.LMID,
                        item.ProductSupplimentID,
                        item.Quantity,
                        item.ReservedQuantity,
                        item.UOM,
                        item.BatchNo,
                        item.LocationID,
                        item.StockTypeID,
                        item.SubStockTypeID,
                        item.PutawayDate,
                        item.Status,
                        item.WarehouseSupplimentID,
                        item.UpdatedBy,
                        item.Updatedate,
                        item.OrderLineID,
                        item.AuditID,
                        item.LotNo,
                        item.ExpiryDate);
                    SiteProvider.WMS.InsertInventory(inventory);
                }

                // insert the child Location
                foreach (BLL.WMS.Location item in user.Locations)
                {
                    LocationDetails location = new LocationDetails(
                        item.LocationID,
                        item.WarehouseID,
                        item.Zone,
                        item.Aisle,
                        item.Bay,
                        item.Level,
                        item.Capacity,
                        item.Units,
                        item.Height,
                        item.Length,
                        item.Width,
                        item.LabelWidth,
                        item.LabelHeight,
                        item.LabelLength,
                        item.BayType,
                        item.Barcode,
                        item.Status,
                        item.StorageTypeID,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertLocation(location);
                }

                // insert the child Module
                foreach (BLL.WMS.Module item in user.Modules)
                {
                    ModuleDetails module = new ModuleDetails(
                        item.ModuleID,
                        item.ModuleName,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.GroupID,
                        item.Description);
                    SiteProvider.WMS.InsertModule(module);
                }

                // insert the child OrderHeader
                foreach (BLL.WMS.OrderHeader item in user.OrderHeaders)
                {
                    OrderHeaderDetails orderheader = new OrderHeaderDetails(
                        item.OrderHeaderID,
                        item.OrderNo,
                        item.QNDBOrderNo,
                        item.OrderDate,
                        item.ShipmentDate,
                        item.OrderTypeID,
                        item.CourierID,
                        item.CustomerReference,
                        item.DocumentReference,
                        item.ExternalReference,
                        item.ForwardOrderRef,
                        item.IsBOM,
                        item.WarehouseSupplimentID,
                        item.ParentID,
                        item.Status,
                        item.UpdatedBy,
                        item.UpatedDate,
                        item.ToWarehouseID,
                        item.ISMCounter,
                        item.CountryCode,
                        item.Remarks,
                        item.SubOrderType,
                        item.OrderYear,
                        item.OrderWeek, item.PONo, item.PODocType);
                    SiteProvider.WMS.InsertOrderHeader(orderheader);
                }

                // insert the child OrderLine
                foreach (BLL.WMS.OrderLine item in user.OrderLines)
                {
                    OrderLineDetails orderline = new OrderLineDetails(
                        item.OrderLineID,
                        item.OrderHeaderID,
                        item.ProductSupplimentID,
                        item.SubProductSupplimentID,
                        item.Quantity,
                        item.SubQuantity,
                        item.PutAwayQuantity,
                        item.SUOM,
                        item.BatchNo,
                        item.LineInfo,
                        item.Status,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.ParentID,
                        item.Remarks,
                        item.ShipNo,
                        item.QCQty,
                        item.LotNo,
                        item.Description,
                        item.LMID,
                        item.LMID1,
                        item.PONo, item.ItemNoOfPO, item.IsDelete, item.ItemCat, item.AccCategory, item.StorageLoc, item.SerialNum, item.IsChgProd, item.IsCusKit);
                    SiteProvider.WMS.InsertOrderLine(orderline);
                }

                // insert the child OrderStatus
                foreach (BLL.WMS.OrderStatus item in user.OrderStatusses)
                {
                    OrderStatusDetails orderstatus = new OrderStatusDetails(
                        item.StatusID,
                        item.Status,
                        item.Description,
                        item.IsActive,
                        item.UpdatedDate,
                        item.UpdatedBy);
                    SiteProvider.WMS.InsertOrderStatus(orderstatus);
                }

                // insert the child OrderType
                foreach (BLL.WMS.OrderType item in user.OrderTypes)
                {
                    OrderTypeDetails ordertype = new OrderTypeDetails(
                        item.OrderTypeID,
                        item.OrderTypeProperty,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertOrderType(ordertype);
                }

                // insert the child Privilege
                foreach (BLL.WMS.Privilege item in user.Privileges)
                {
                    PrivilegeDetails privilege = new PrivilegeDetails(
                        item.PrivilegeID,
                        item.RoleID,
                        item.ModuleID,
                        item.ReadAccess,
                        item.WriteAccess,
                        item.DeleteAccess,
                        item.UpdateAccess,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertPrivilege(privilege);
                }

                // insert the child ProductTransaction
                foreach (BLL.WMS.ProductTransaction item in user.ProductTransactions)
                {
                    ProductTransactionDetails producttransaction = new ProductTransactionDetails(
                        item.TransactionID,
                        item.LMID,
                        item.Quantity,
                        item.TransactionDate,
                        item.FromLocation,
                        item.ToLocation,
                        item.TransTypeID,
                        item.OrderHeaderID,
                        item.WarehouseSupplimentID,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.TransactionNo);
                    SiteProvider.WMS.InsertProductTransaction(producttransaction);
                }

                // insert the child Role
                foreach (BLL.WMS.Role item in user.Roles)
                {
                    RoleDetails role = new RoleDetails(
                        item.RoleID,
                        item.Name,
                        item.Description,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertRole(role);
                }

                // insert the child StockType
                foreach (BLL.WMS.StockType item in user.StockTypes)
                {
                    StockTypeDetails stocktype = new StockTypeDetails(
                        item.StockTypeId,
                        item.StockTypeProperty,
                        item.ParentID,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.Description,
                        item.IsAllowPicking);
                    SiteProvider.WMS.InsertStockType(stocktype);
                }

                // insert the child StorageType
                foreach (BLL.WMS.StorageType item in user.StorageTypes)
                {
                    StorageTypeDetails storagetype = new StorageTypeDetails(
                        item.StorageTypeID,
                        item.StorageTypeProperty,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertStorageType(storagetype);
                }

                // insert the child TransactionType
                foreach (BLL.WMS.TransactionType item in user.TransactionTypes)
                {
                    TransactionTypeDetails transactiontype = new TransactionTypeDetails(
                        item.TransID,
                        item.TransactionName,
                        item.Description,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertTransactionType(transactiontype);
                }

                // insert the child UnitOfMeasure
                foreach (BLL.WMS.UnitOfMeasure item in user.UnitOfMeasures)
                {
                    UnitOfMeasureDetails unitofmeasure = new UnitOfMeasureDetails(
                        item.UOMID,
                        item.UOM,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.Description);
                    SiteProvider.WMS.InsertUnitOfMeasure(unitofmeasure);
                }

                // insert the child WarehouseSuppliment
                foreach (BLL.WMS.WarehouseSuppliment item in user.WarehouseSuppliments)
                {
                    WarehouseSupplimentDetails warehousesuppliment = new WarehouseSupplimentDetails(
                        item.WarehouseSupplID,
                        item.WarehouseID,
                        item.ContactNo1,
                        item.ContactNo2,
                        item.Fax,
                        item.Email,
                        item.Address,
                        item.PersonIncharge,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.Memo1,
                        item.Memo2,
                        item.Memo3,
                        item.WarehouseTypeID);
                    SiteProvider.WMS.InsertWarehouseSuppliment(warehousesuppliment);
                }

                // insert the child WarehouseUser
                foreach (BLL.WMS.WarehouseUser item in user.WarehouseUsers)
                {
                    WarehouseUserDetails warehouseuser = new WarehouseUserDetails(
                        item.WarehouseID,
                        userid,
                        item.RoleID,
                        item.IsPopMsgAllowed,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertWarehouseUser(warehouseuser);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_AlertType");
                BizObject.PurgeCacheItems("WMS_Audit");
                BizObject.PurgeCacheItems("WMS_Category");
                BizObject.PurgeCacheItems("WMS_ClassOfGood");
                BizObject.PurgeCacheItems("WMS_Inventory");
                BizObject.PurgeCacheItems("WMS_Location");
                BizObject.PurgeCacheItems("WMS_Module");
                BizObject.PurgeCacheItems("WMS_OrderHeader");
                BizObject.PurgeCacheItems("WMS_OrderLine");
                BizObject.PurgeCacheItems("WMS_OrderStatus");
                BizObject.PurgeCacheItems("WMS_OrderType");
                BizObject.PurgeCacheItems("WMS_Privilege");
                BizObject.PurgeCacheItems("WMS_ProductTransaction");
                BizObject.PurgeCacheItems("WMS_Role");
                BizObject.PurgeCacheItems("WMS_StockType");
                BizObject.PurgeCacheItems("WMS_StorageType");
                BizObject.PurgeCacheItems("WMS_TransactionType");
                BizObject.PurgeCacheItems("WMS_UnitOfMeasure");
                BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
                BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
                BizObject.PurgeCacheItems("WMS_WarehouseUser");
                BizObject.PurgeCacheItems("WMS_WarehouseUser");

                BizObject.PurgeCacheItems("WMS_User");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////scope.Complete();
            /////}
            return userid;
        }

        /// <summary>
        /// Insert a User
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertUser(string userName, string fullName, string nRIC, string designation, string address, string contactNo,
            string email, DateTime? dOB, string status, string password, int? updatedBy, DateTime? updatedDate, string departmentID, int? accessLevelID, int? changeWHID, string countryCode, int? opMultiWH, int? superUser)
        {
            if (userName == null || userName.Length > 30)
                throw new ArgumentOutOfRangeException("Invalid value for UserName", userName, userName.ToString());

            int ret = SiteProvider.WMS.InsertUser(new UserDetails(
                0,
                userName,
                fullName,
                nRIC,
                designation,
                address,
                contactNo,
                email,
                dOB,
                status,
                password,
                updatedBy,
                updatedDate, departmentID, accessLevelID, changeWHID, countryCode, opMultiWH, superUser));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(QI.Modules.Users),
                    updatedBy, "Users", Actions.Add.ToString(),
                    "User: " + userName + " has been Added.");
            }
            BizObject.PurgeCacheItems("WMS_User");
            return ret;
        }

        /// <summary>
        /// Update a User
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateUser(int userID, string userName, string fullName,
            string nRIC, string designation, string address, string contactNo, string email, DateTime? dOB, string status, string password,
            int? updatedBy, DateTime? updatedDate, string departmentID, int? accessLevelID, int? changeWHID, string countryCode, int opMultiWH, int? superuser)
        {
            return User.UpdateUser(new User(
                userID,
                userName,
                fullName,
                nRIC,
                designation,
                address,
                contactNo,
                email,
                dOB,
                status,
                password,
                updatedBy,
                updatedDate, departmentID, accessLevelID, changeWHID, countryCode, opMultiWH, superuser));
        }

        /// <summary>
        /// Update a User
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateUser(User user)
        {
            bool ret = SiteProvider.WMS.UpdateUser(new UserDetails(
                user.UserID,
                user.UserName,
                user.FullName,
                user.NRIC,
                user.Designation,
                user.Address,
                user.ContactNo,
                user.Email,
                user.DOB,
                user.Status,
                user.Password,
                user.UpdatedBy,
                user.UpdatedDate, user.DepartmentID, user.AccessLevelID, user.ChangeWHID, user.CountryCode, user.OPMultiWH, user.SuperUser));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(QI.Modules.Users),
                    user.UpdatedBy, "Users", Actions.Update.ToString(),
                    "User: " + user.UserName + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_User");
            return ret;
        }


        /// <summary>
        /// Delete a User
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteUser(int userID)
        {
            bool ret = SiteProvider.WMS.DeleteUser(userID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(QI.Modules.Users),
                    Globals.LoggedinUserID(), "Users", Actions.Delete.ToString(),
                    String.Format("User # " + userID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }

            BizObject.PurgeCacheItems("WMS_User");
            return ret;
        }

        /// <summary>
        /// Returns a User object filled with the data taken from the input UserDetails
        /// </summary>
        private static User GetUserFromUserDetails(UserDetails wMS_User)
        {
            return wMS_User != null ? new User(
                wMS_User.UserID,
                wMS_User.UserName,
                wMS_User.FullName,
                wMS_User.NRIC,
                wMS_User.Designation,
                wMS_User.Address,
                wMS_User.ContactNo,
                wMS_User.Email,
                wMS_User.DOB,
                wMS_User.Status,
                wMS_User.Password,
                wMS_User.UpdatedBy,
                wMS_User.UpdatedDate, wMS_User.DepartmentID, wMS_User.AccessLevelID, wMS_User.ChangeWHID, wMS_User.CountryCode, wMS_User.OPMultiWH, wMS_User.SuperUser) : null;
        }

        /// <summary>
        /// Returns a list of User objects filled with the data taken from the input list of UserDetails
        /// </summary>
        internal static ListUser GetUserListFromUserDetailsList(UserDetails.ListUserDetails recordset)
        {
            ListUser list_wMS_User = new ListUser();
            recordset.ForEach(delegate(UserDetails record)
            {
                list_wMS_User.Add(User.GetUserFromUserDetails(record));
            });
            return list_wMS_User;
        }
        #endregion
    }
}