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
    public partial class TransactionType : BaseWMS
    {
        #region ListTransactionType custom collection
        public partial class ListTransactionType : List<TransactionType>
        {
            public ListTransactionType () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<TransactionType> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public TransactionType() 
        {
            this.ProductTransactions = new BLL.WMS.ProductTransaction.ListProductTransaction();
        }

        public TransactionType(int transID, string transactionName, string description, int? updatedBy, DateTime? updatedDate)
        {
            this.TransID = transID;
            this.TransactionName = transactionName;
            this.Description = description;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public TransactionType Clone() 
        { 
            TransactionType newTransactionType = new TransactionType(
                this.TransID,
                this.TransactionName,
                this.Description,
                this.UpdatedBy,
                this.UpdatedDate);
            newTransactionType.ProductTransactions = this.ProductTransactions;
            return newTransactionType;
        }
        #endregion

        #region properties
        private int _transID;
        public int TransID
        {
            get 
            { 
                return _transID;
            }
            set 
            { 
                _transID = value; 
            }
        }

        private string _transactionName;
        public string TransactionName
        {
            get 
            { 
                return _transactionName;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for TransactionName", value, value.ToString());
                _transactionName = value; 
            }
        }

        private string _description;
        public string Description
        {
            get 
            { 
                return _description;
            }
            set 
            { 
                if (value != null && value.Length > 255)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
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

        public string DefaultLookUpText
        {
            get { return this.TransactionName; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactions { get; set; }
        #endregion

        #region parent objects

        private User _userUpdatedBy = null;
        [XmlIgnore]
        public User UserByUpdatedBy
        {
            get {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
        }
        #endregion

        #region child collections

        private BLL.WMS.ProductTransaction.ListProductTransaction _producttransactionsTransTypeID = null;
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactionsByTransTypeID
        {
            get
            {
                if (_producttransactionsTransTypeID == null)
                    _producttransactionsTransTypeID = BLL.WMS.ProductTransaction.GetProductTransactionsTransTypeID(this.TransID);
                return _producttransactionsTransTypeID;
            }
        }
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all TransactionType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListTransactionType GetTransactionTypes()
        {
            return TransactionType.GetTransactionTypes("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all TransactionType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListTransactionType GetTransactionTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListTransactionType list_TransactionType = null;
            string key = "WMS_TransactionType_GetTransactionType_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_TransactionType = (ListTransactionType)data;
            }
            else
            {
                list_TransactionType = TransactionType.GetTransactionTypeListFromTransactionTypeDetailsList(SiteProvider.WMS.GetTransactionTypes(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_TransactionType);
            }
            return list_TransactionType;
        }

        /// <summary>
        /// Returns the total number of TransactionType
        /// </summary>
        public static int GetTransactionTypesCount()
        {
            int TransactionTypeCount = 0;
            string key = "WMS_TransactionType_GetTransactionTypesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                TransactionTypeCount = (int)data;
            }
            else
            {
                TransactionTypeCount = SiteProvider.WMS.GetTransactionTypesCount();
                BaseWMS.CacheData(key, TransactionTypeCount);
            }
            return TransactionTypeCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all TransactionType by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListTransactionType GetTransactionTypesUpdatedBy(int userID)
        {
            return TransactionType.GetTransactionTypesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListTransactionType GetTransactionTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListTransactionType list_WMS_TransactionType = null;

            string key = "WMS_TransactionTypeGetTransactionTypesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_TransactionType = (ListTransactionType)data;
            }
            else
            {
                list_WMS_TransactionType = TransactionType.GetTransactionTypeListFromTransactionTypeDetailsList(SiteProvider.WMS.GetTransactionTypesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_TransactionType);
            }
            return list_WMS_TransactionType;
        }

        /// <summary>
        /// Returns the total number of TransactionType
        /// </summary>
        public static int GetTransactionTypesUpdatedByCount(int userID)
        {
            int TransactionTypeCount = 0;
            string key = "WMS_TransactionTypeGetTransactionTypesUpdatedByUserID_" + userID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                TransactionTypeCount = (int)data;
            }
            else
            {
                TransactionTypeCount = SiteProvider.WMS.GetTransactionTypesUpdatedByCount(userID);
                BaseWMS.CacheData(key, TransactionTypeCount);
            }
            return TransactionTypeCount;
        }
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of TransactionType filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static TransactionType GetTransactionTypeByID(int transID)
        {
            TransactionType wMS_TransactionTypeByID = null;
            string key = "WMS_TransactionType_GetTransactionTypeByID_" + transID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_TransactionTypeByID = (TransactionType)data;
            }
            else
            {
                wMS_TransactionTypeByID = TransactionType.GetTransactionTypeFromTransactionTypeDetails(SiteProvider.WMS.GetTransactionTypeByID(transID));
                BaseWMS.CacheData(key, wMS_TransactionTypeByID);
            }
            return wMS_TransactionTypeByID;
        }
        
        /// <summary>
        /// Insert a TransactionType and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertTransactionType(TransactionType transactiontype)
        {
            int transid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
                // insert the master TransactionType
                /* 
                   we plug the transid variable into 
                   any child instance where TransID is required
                */
            try
            {
                TransManager.BeginTransaction();

                transid = SiteProvider.WMS.InsertTransactionType(new TransactionTypeDetails(
                0,
                transactiontype.TransactionName,
                transactiontype.Description,
                transactiontype.UpdatedBy,
                transactiontype.UpdatedDate));

                // insert the child ProductTransaction
                foreach (BLL.WMS.ProductTransaction item in transactiontype.ProductTransactions)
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

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_ProductTransaction");
                BizObject.PurgeCacheItems("WMS_TransactionType");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
                ///// scope.Complete();
            /////}
            return transid;
        }
        
        /// <summary>
        /// Insert a TransactionType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertTransactionType(string transactionName, string description, int? updatedBy, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertTransactionType(new TransactionTypeDetails(
                0,
                transactionName,
                description,
                updatedBy,
                updatedDate));

            BizObject.PurgeCacheItems("WMS_TransactionType");
            return ret;
        }
        
        /// <summary>
        /// Update a TransactionType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateTransactionType(int transID, string transactionName, string description, int? updatedBy, DateTime? updatedDate)
        {
            return TransactionType.UpdateTransactionType(new TransactionType(
                transID,
                transactionName,
                description,
                updatedBy,
                updatedDate));
        }

        /// <summary>
        /// Update a TransactionType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateTransactionType(TransactionType wMS_TransactionType)
        {
            bool ret = SiteProvider.WMS.UpdateTransactionType(new TransactionTypeDetails(
                wMS_TransactionType.TransID,
                wMS_TransactionType.TransactionName,
                wMS_TransactionType.Description,
                wMS_TransactionType.UpdatedBy,
                wMS_TransactionType.UpdatedDate));

            BizObject.PurgeCacheItems("WMS_TransactionType");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a TransactionType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteTransactionType(int transID)
        {
            bool ret = SiteProvider.WMS.DeleteTransactionType(transID);

            BizObject.PurgeCacheItems("WMS_TransactionType");
            return ret;
        }

        /// <summary>
        /// Returns a TransactionType object filled with the data taken from the input TransactionTypeDetails
        /// </summary>
        private static TransactionType GetTransactionTypeFromTransactionTypeDetails(TransactionTypeDetails wMS_TransactionType)
        {
            return wMS_TransactionType != null ? new TransactionType(
                wMS_TransactionType.TransID,
                wMS_TransactionType.TransactionName,
                wMS_TransactionType.Description,
                wMS_TransactionType.UpdatedBy,
                wMS_TransactionType.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of TransactionType objects filled with the data taken from the input list of TransactionTypeDetails
        /// </summary>
        internal static ListTransactionType GetTransactionTypeListFromTransactionTypeDetailsList(TransactionTypeDetails.ListTransactionTypeDetails recordset)
        {
            ListTransactionType list_wMS_TransactionType = new ListTransactionType();
            recordset.ForEach(delegate(TransactionTypeDetails record)
            {
                list_wMS_TransactionType.Add(TransactionType.GetTransactionTypeFromTransactionTypeDetails(record));
            });
            return list_wMS_TransactionType;
        }
        #endregion
    }
}