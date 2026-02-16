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
    internal partial class POStatusDetails : DataAccess
    {
        #region ListPOStatusDetails custom collection
        public partial class ListPOStatusDetails : List<POStatusDetails>
        {
            public ListPOStatusDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<POStatusDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public POStatusDetails() { }

        public POStatusDetails(Byte status, string description, DateTime dateCreated, Byte isActive)
        {
            this.Status = status;
            this.Description = description;
            this.DateCreated = dateCreated;
            this.IsActive = isActive;
        }
        #endregion
        
        #region properties
        private Byte _status;
        public Byte Status
        {
            get { return _status; }
            set { _status = value; }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        private DateTime _dateCreated;
        public DateTime DateCreated
        {
            get { return _dateCreated; }
            set { _dateCreated = value; }
        }

        private Byte _isActive;
        public Byte IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }  
        # endregion    
    }
}