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
    internal partial class WarehouseUserDetails : DataAccess
    {
        #region ListWarehouseUserDetails custom collection
        public partial class ListWarehouseUserDetails : List<WarehouseUserDetails>
        {
            public ListWarehouseUserDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WarehouseUserDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public WarehouseUserDetails() { }

        public WarehouseUserDetails(Int64 warehouseID, int userID, int? roleID, bool isPopMsgAllowed, int? updatedBy, DateTime? updatedDate)
        {
            this.WarehouseID = warehouseID;
            this.UserID = userID;
            this.RoleID = roleID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.IsPopMsgAllowed = isPopMsgAllowed;
        }
        #endregion
        
        #region properties
        private Int64 _warehouseID;
        public Int64 WarehouseID
        {
            get { return _warehouseID; }
            set { _warehouseID = value; }
        }

        private int _userID;
        public int UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private int? _roleID;
        public int? RoleID
        {
            get { return _roleID; }
            set { _roleID = value; }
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

        private bool _isPopMsgAllowed;
        public bool IsPopMsgAllowed
        {
            get { return _isPopMsgAllowed; }
            set { _isPopMsgAllowed = value; }
        }

        # endregion    
    }
}