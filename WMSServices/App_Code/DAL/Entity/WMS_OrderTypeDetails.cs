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
    internal partial class OrderTypeDetails : DataAccess
    {
        #region ListOrderTypeDetails custom collection
        public partial class ListOrderTypeDetails : List<OrderTypeDetails>
        {
            public ListOrderTypeDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<OrderTypeDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public OrderTypeDetails() { }

        public OrderTypeDetails(int orderTypeID, string orderType, int? updatedBy, DateTime? updatedDate)
        {
            this.OrderTypeID = orderTypeID;
            this.OrderTypeProperty = orderType;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }
        #endregion
        
        #region properties
        private int _orderTypeID;
        public int OrderTypeID
        {
            get { return _orderTypeID; }
            set { _orderTypeID = value; }
        }

        private string _orderType;
        public string OrderTypeProperty
        {
            get { return _orderType; }
            set { _orderType = value; }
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