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
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class ProductTransaction : BaseWMS
    {
        #region ListProductTransaction custom collection
        public partial class ListProductTransaction : List<ProductTransaction>
        {
            public ListProductTransaction() { }

        }

        private static ListProductTransaction converter(ProductTransaction[] objects)
        {
            ListProductTransaction list = new ListProductTransaction();
            foreach (ProductTransaction obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }
        #endregion

        #region constructors
        public ProductTransaction()
        {
        }

        public ProductTransaction(Int64 transactionID, string lMID, int? quantity, DateTime? transactionDate, Int64? fromLocation, Int64? toLocation, int? transTypeID, Int64? orderHeaderID, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedDate, decimal? transactionNo)
        {
            this.TransactionID = transactionID;
            this.LMID = lMID;
            this.Quantity = quantity;
            this.TransactionDate = transactionDate;
            this.FromLocation = fromLocation;
            this.ToLocation = toLocation;
            this.TransTypeID = transTypeID;
            this.OrderHeaderID = orderHeaderID;
            this.WarehouseSupplimentID = warehouseSupplimentID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.TransactionNo = transactionNo;
        }

        public ProductTransaction Clone()
        {
            ProductTransaction newProductTransaction = new ProductTransaction(
                this.TransactionID,
                this.LMID,
                this.Quantity,
                this.TransactionDate,
                this.FromLocation,
                this.ToLocation,
                this.TransTypeID,
                this.OrderHeaderID,
                this.WarehouseSupplimentID,
                this.UpdatedBy,
                this.UpdatedDate,
                this.TransactionNo);
            return newProductTransaction;
        }
        #endregion

        #region  Product Transaction

        /// <summary>
        /// Returns a collection with all ProductTransaction
        /// </summary>

        public static ProductTransaction.ListProductTransaction GetProductTransactions(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTransactions(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>

        public static int GetProductTransactionsCount()
        {
            return WMSServiceProxy.GetProductTransactionsCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all ProductTransaction by LMID
        /// </summary>

        public static ProductTransaction.ListProductTransaction GetProductTransactionsLMID(string lMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTransactionsLMID(lMID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>

        public static int GetProductTransactionsLMIDCount(string lMID)
        {
            return WMSServiceProxy.GetProductTransactionsLMIDCount(lMID);
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by FromLocation
        /// </summary>

        public static ProductTransaction.ListProductTransaction GetProductTransactionsFromLocation(Int64 locationID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTransactionsFromLocation(locationID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>

        public static int GetProductTransactionsFromLocationCount(Int64 locationID)
        {
            return WMSServiceProxy.GetProductTransactionsFromLocationCount(locationID);
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by ToLocation
        /// </summary>

        public static ProductTransaction.ListProductTransaction GetProductTransactionsToLocation(Int64 locationID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTransactionsToLocation(locationID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>

        public static int GetProductTransactionsToLocationCount(Int64 locationID)
        {
            return WMSServiceProxy.GetProductTransactionsToLocationCount(locationID);
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by OrderHeaderID
        /// </summary>

        public static ProductTransaction.ListProductTransaction GetProductTransactionsOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTransactionsOrderHeaderID(orderHeaderID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>

        public static int GetProductTransactionsOrderHeaderIDCount(Int64 orderHeaderID)
        {
            return WMSServiceProxy.GetProductTransactionsOrderHeaderIDCount(orderHeaderID);
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by TransTypeID
        /// </summary>

        public static ProductTransaction.ListProductTransaction GetProductTransactionsTransTypeID(int transID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTransactionsTransTypeID(transID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>

        public static int GetProductTransactionsTransTypeIDCount(int transID)
        {
            return WMSServiceProxy.GetProductTransactionsTransTypeIDCount(transID);
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by UpdatedBy
        /// </summary>

        public static ProductTransaction.ListProductTransaction GetProductTransactionsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTransactionsUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>

        public static int GetProductTransactionsUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetProductTransactionsUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by WarehouseSupplimentID
        /// </summary>

        public static ProductTransaction.ListProductTransaction GetProductTransactionsWarehouseSupplimentID(Int64 warehouseSupplID, Int64? OrderHeaderID, int? transTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTransactionsWarehouseSupplimentID(warehouseSupplID, OrderHeaderID, transTypeID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>

        public static int GetProductTransactionsWarehouseSupplimentIDCount(Int64 warehouseSupplID, Int64? OrderHeaderID, int? transTypeID)
        {
            return WMSServiceProxy.GetProductTransactionsWarehouseSupplimentIDCount(warehouseSupplID, OrderHeaderID, transTypeID);
        }

        #endregion


        /// <summary>
        /// Returns an object of ProductTransaction filtered by id
        /// </summary>

        public static ProductTransaction GetProductTransactionByID(Int64 transactionID)
        {
            return WMSServiceProxy.GetProductTransactionByID(transactionID);
        }

        /// <summary>
        /// Insert a ProductTransaction
        /// </summary>
        ///lOCAL
        public static int InsertProductTransaction(string lMID, int? quantity, DateTime? transactionDate, Int64? fromLocation, Int64? toLocation, int? transTypeID, Int64? orderHeaderID, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedDate, decimal? transactionNo)
        {
            ProductTransaction prod = new ProductTransaction();

            prod.TransactionID = 0;
            prod.LMID = lMID;
            prod.Quantity = quantity;
            prod.TransactionDate = transactionDate;
            prod.FromLocation = fromLocation;
            prod.ToLocation = toLocation;
            prod.TransTypeID = transTypeID;
            prod.OrderHeaderID = orderHeaderID;
            prod.WarehouseSupplimentID = warehouseSupplimentID;
            prod.UpdatedBy = updatedBy;
            prod.UpdatedDate = updatedDate;
            prod.TransactionNo = transactionNo;
            return InsertProductTransaction(prod);

        }


        /// <summary>
        /// Insert a ProductTransaction
        /// </summary>

        public static int InsertProductTransaction(ProductTransaction productTransaction)
        {
            return WMSServiceProxy.InsertProductTransaction(productTransaction);
        }

        /// <summary>
        /// Update a ProductTransaction
        /// </summary>
        ///lOCAL
        public static bool UpdateProductTransaction(Int64 transactionID, string lMID, int? quantity, DateTime? transactionDate, Int64? fromLocation, Int64? toLocation, int? transTypeID, Int64? orderHeaderID, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedDate, decimal? transactionNo)
        {
            ProductTransaction prod = new ProductTransaction();
            prod.TransactionID = transactionID;
            prod.LMID = lMID;
            prod.Quantity = quantity;
            prod.TransactionDate = transactionDate;
            prod.FromLocation = fromLocation;
            prod.FromLocation = fromLocation;
            prod.ToLocation = toLocation;
            prod.TransTypeID = transTypeID;
            prod.OrderHeaderID = orderHeaderID;
            prod.WarehouseSupplimentID = warehouseSupplimentID;
            prod.UpdatedBy = updatedBy;
            prod.UpdatedDate = updatedDate;
            prod.TransactionNo = transactionNo;
            return UpdateProductTransaction(prod);
        }

        /// <summary>
        /// Update a ProductTransaction
        /// </summary>

        public static bool UpdateProductTransaction(ProductTransaction wMS_ProductTransaction)
        {
            return WMSServiceProxy.UpdateProductTransaction(wMS_ProductTransaction);
        }


        /// <summary>
        /// Delete a ProductTransaction
        /// </summary>

        public static bool DeleteProductTransaction(int userid, long transactionID)
        {
            return WMSServiceProxy.DeleteProductTransaction(transactionID);
        }

        #endregion


    }
}