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
    internal partial class RoleDetails : DataAccess
    {
        #region ListRoleDetails custom collection
        public partial class ListRoleDetails : List<RoleDetails>
        {
            public ListRoleDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<RoleDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public RoleDetails() { }

        public RoleDetails(int roleID, string name, string description, int? updatedBy, DateTime? updatedDate)
        {
            this.RoleID = roleID;
            this.Name = name;
            this.Description = description;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }
        #endregion
        
        #region properties
        private int _roleID;
        public int RoleID
        {
            get { return _roleID; }
            set { _roleID = value; }
        }

        private string _name;
        public string Name
        {
            get { return _name; }
            set { _name = value; }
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