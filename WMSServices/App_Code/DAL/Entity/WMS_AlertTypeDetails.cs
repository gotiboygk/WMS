//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Friday November 28, 2008  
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
    internal partial class AlertTypeDetails : DataAccess
    {
        #region ListAlertTypeDetails custom collection
        public partial class ListAlertTypeDetails : List<AlertTypeDetails>
        {
            public ListAlertTypeDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<AlertTypeDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public AlertTypeDetails() { }

        public AlertTypeDetails(int alertTypeID, string alertType, string messege, int? updatedBy, DateTime? updatedDate, int? roleID, Byte? flag)
        {
            this.AlertTypeID = alertTypeID;
            this.AlertTypeProperty = alertType;
            this.Messege = messege;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.RoleID = roleID;
            this.Flag = flag;
        }
        #endregion
        
        #region properties
        private int _alertTypeID;
        public int AlertTypeID
        {
            get { return _alertTypeID; }
            set { _alertTypeID = value; }
        }

        private string _alertType;
        public string AlertTypeProperty
        {
            get { return _alertType; }
            set { _alertType = value; }
        }

        private string _messege;
        public string Messege
        {
            get { return _messege; }
            set { _messege = value; }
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

        private int? _roleID;
        public int? RoleID
        {
            get { return _roleID; }
            set { _roleID = value; }
        }

        private Byte? _flag;
        public Byte? Flag
        {
            get { return _flag; }
            set { _flag = value; }
        }  
        # endregion    
    }
}