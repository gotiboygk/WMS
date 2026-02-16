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
    internal partial class AuditDetails : DataAccess
    {
        #region ListAuditDetails custom collection
        public partial class ListAuditDetails : List<AuditDetails>
        {
            public ListAuditDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<AuditDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public AuditDetails() { }

        public AuditDetails(Int64 auditID, int? userID, DateTime? loginTime, DateTime? logoutTime, string iP)
        {
            this.AuditID = auditID;
            this.UserID = userID;
            this.LoginTime = loginTime;
            this.LogoutTime = logoutTime;
            this.IP = iP;
        }
        #endregion
        
        #region properties
        private Int64 _auditID;
        public Int64 AuditID
        {
            get { return _auditID; }
            set { _auditID = value; }
        }

        private int? _userID;
        public int? UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private DateTime? _loginTime;
        public DateTime? LoginTime
        {
            get { return _loginTime; }
            set { _loginTime = value; }
        }

        private DateTime? _logoutTime;
        public DateTime? LogoutTime
        {
            get { return _logoutTime; }
            set { _logoutTime = value; }
        }

        private string _iP;
        public string IP
        {
            get { return _iP; }
            set { _iP = value; }
        }  
        # endregion    
    }
}