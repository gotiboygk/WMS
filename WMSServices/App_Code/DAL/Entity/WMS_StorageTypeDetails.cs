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
    internal partial class StorageTypeDetails : DataAccess
    {
        #region ListStorageTypeDetails custom collection
        public partial class ListStorageTypeDetails : List<StorageTypeDetails>
        {
            public ListStorageTypeDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<StorageTypeDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public StorageTypeDetails() { }

        public StorageTypeDetails(int storageTypeID, string storageType, int? updatedBy, DateTime? updatedDate)
        {
            this.StorageTypeID = storageTypeID;
            this.StorageTypeProperty = storageType;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }
        #endregion
        
        #region properties
        private int _storageTypeID;
        public int StorageTypeID
        {
            get { return _storageTypeID; }
            set { _storageTypeID = value; }
        }

        private string _storageType;
        public string StorageTypeProperty
        {
            get { return _storageType; }
            set { _storageType = value; }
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