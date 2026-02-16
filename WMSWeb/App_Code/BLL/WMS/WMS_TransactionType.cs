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
    public partial class TransactionType : BaseWMS
    {
        #region ListTransactionType custom collection
        public partial class ListTransactionType : List<TransactionType>
        {
            public ListTransactionType() { }
        }

        private static ListTransactionType converter(TransactionType[] objects)
        {
            ListTransactionType list = new ListTransactionType();
            foreach (TransactionType obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region  Transaction Type

        /// <summary>
        /// Returns a collection with all TransactionType
        /// </summary>
        ///LOCAL
        public static TransactionType.ListTransactionType GetTransactionTypes()
        {
            return GetTransactionTypes("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all TransactionType
        /// </summary>

        public static TransactionType.ListTransactionType GetTransactionTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetTransactionTypes(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of TransactionType
        /// </summary>

        public static int GetTransactionTypesCount()
        {
            return WMSServiceProxy.GetTransactionTypesCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all TransactionType by UpdatedBy
        /// </summary>
        ///LOCAL
        public static TransactionType.ListTransactionType GetTransactionTypesUpdatedBy(int userID)
        {
            return GetTransactionTypesUpdatedBy(userID, "", 0, MAXROWS);
        }

        public static TransactionType.ListTransactionType GetTransactionTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetTransactionTypesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of TransactionType
        /// </summary>

        public static int GetTransactionTypesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetTransactionTypesUpdatedByCount(userID);
        }
        #endregion



        /// <summary>
        /// Returns an object of TransactionType filtered by id
        /// </summary>

        public static TransactionType GetTransactionTypeByID(int transID)
        {
            return WMSServiceProxy.GetTransactionTypeByID(transID);
        }


        /// <summary>
        /// Insert a TransactionType
        /// </summary>

        public static int InsertTransactionType(string transactionName, string description, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertTransactionType(transactionName, description, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a TransactionType
        /// </summary>
        ///LOCAL
        public static bool UpdateTransactionType(int transID, string transactionName, string description, int? updatedBy, DateTime? updatedDate)
        {
            TransactionType ttype = new TransactionType();
            ttype.TransID = transID;
            ttype.TransactionName = transactionName;
            ttype.Description = description;
            ttype.UpdatedBy = updatedBy;
            ttype.UpdatedDate = updatedDate;

            return UpdateTransactionType(ttype);
        }

        /// <summary>
        /// Update a TransactionType
        /// </summary>

        public static bool UpdateTransactionType(TransactionType wMS_TransactionType)
        {
            return WMSServiceProxy.UpdateTransactionType(wMS_TransactionType);
        }


        /// <summary>
        /// Delete a TransactionType
        /// </summary>

        public static bool DeleteTransactionType(int transID)
        {
            return WMSServiceProxy.DeleteTransactionType(transID);
        }


        #endregion
    }
}