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
    internal partial class AccountStatusDetails : DataAccess
    {
        #region ListAccountStatusDetails custom collection
        public partial class ListAccountStatusDetails : List<AccountStatusDetails>
        {
            public ListAccountStatusDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<AccountStatusDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public AccountStatusDetails() { }

        public AccountStatusDetails(string status, string description)
        {
            this.Status = status;
            this.Description = description;
        }
        #endregion
        
        #region properties
        private string _status;
        public string Status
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
        # endregion    
    }
}