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
    internal partial class OrderStatusDetails : DataAccess
    {
        #region ListOrderStatusDetails custom collection
        public partial class ListOrderStatusDetails : List<OrderStatusDetails>
        {
            public ListOrderStatusDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<OrderStatusDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public OrderStatusDetails() { }

        public OrderStatusDetails(Byte statusID, string status, string description, bool isActive, DateTime? updatedDate, int? updatedBy)
        {
            this.StatusID = statusID;
            this.Status = status;
            this.Description = description;
            this.IsActive = isActive;
            this.UpdatedDate = updatedDate;
            this.UpdatedBy = updatedBy;
        }
        #endregion
        
        #region properties
        private Byte _statusID;
        public Byte StatusID
        {
            get { return _statusID; }
            set { _statusID = value; }
        }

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

        private bool _isActive;
        public bool IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get { return _updatedBy; }
            set { _updatedBy = value; }
        }  
        # endregion    
    }
}