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
    internal partial class PrivilegeDetails : DataAccess
    {
        #region ListPrivilegeDetails custom collection
        public partial class ListPrivilegeDetails : List<PrivilegeDetails>
        {
            public ListPrivilegeDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<PrivilegeDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public PrivilegeDetails() { }

        public PrivilegeDetails(Int64 privilegeID, int? roleID, int? moduleID, bool readAccess, bool writeAccess, bool deleteAccess, bool updateAccess, int? updatedBy, DateTime? updatedDate)
        {
            this.PrivilegeID = privilegeID;
            this.RoleID = roleID;
            this.ModuleID = moduleID;
            this.ReadAccess = readAccess;
            this.WriteAccess = writeAccess;
            this.DeleteAccess = deleteAccess;
            this.UpdateAccess = updateAccess;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }
        #endregion
        
        #region properties
        private Int64 _privilegeID;
        public Int64 PrivilegeID
        {
            get { return _privilegeID; }
            set { _privilegeID = value; }
        }

        private int? _roleID;
        public int? RoleID
        {
            get { return _roleID; }
            set { _roleID = value; }
        }

        private int? _moduleID;
        public int? ModuleID
        {
            get { return _moduleID; }
            set { _moduleID = value; }
        }

        private bool _readAccess;
        public bool ReadAccess
        {
            get { return _readAccess; }
            set { _readAccess = value; }
        }

        private bool _writeAccess;
        public bool WriteAccess
        {
            get { return _writeAccess; }
            set { _writeAccess = value; }
        }

        private bool _deleteAccess;
        public bool DeleteAccess
        {
            get { return _deleteAccess; }
            set { _deleteAccess = value; }
        }

        private bool _updateAccess;
        public bool UpdateAccess
        {
            get { return _updateAccess; }
            set { _updateAccess = value; }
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