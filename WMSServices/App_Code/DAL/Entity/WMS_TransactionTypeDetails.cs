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
using QI;

namespace QI.DAL.Entity
{
    internal partial class TransactionTypeDetails : DataAccess
    {
        #region ListTransactionTypeDetails custom collection
        public partial class ListTransactionTypeDetails : List<TransactionTypeDetails>
        {
            public ListTransactionTypeDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<TransactionTypeDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public TransactionTypeDetails() { }

        public TransactionTypeDetails(int transID, string transactionName, string description, int? updatedBy, DateTime? updatedDate)
        {
            this.TransID = transID;
            this.TransactionName = transactionName;
            this.Description = description;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }
        #endregion
        
        #region properties
        private int _transID;
        public int TransID
        {
            get { return _transID; }
            set { _transID = value; }
        }

        private string _transactionName;
        public string TransactionName
        {
            get { return _transactionName; }
            set { _transactionName = value; }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get { return _updatedBy; }
            set { _updatedBy = value; }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }  
        # endregion    
    }
}