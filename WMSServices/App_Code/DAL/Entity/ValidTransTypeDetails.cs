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
    internal partial class ValidTransTypeDetails : DataAccess
    {
        #region ListValidTransTypeDetails custom collection
        public partial class ListValidTransTypeDetails : List<ValidTransTypeDetails>
        {
            public ListValidTransTypeDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ValidTransTypeDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ValidTransTypeDetails() { }

        public ValidTransTypeDetails(int transType, string description, int inOutFlag, int reserveInOutFlag, int defectInOutFlag, DateTime dateCreated, Byte isActive, int pInOutFlag, int pReserveInOutFlag)
        {
            this.TransType = transType;
            this.Description = description;
            this.InOutFlag = inOutFlag;
            this.ReserveInOutFlag = reserveInOutFlag;
            this.DefectInOutFlag = defectInOutFlag;
            this.DateCreated = dateCreated;
            this.IsActive = isActive;
            this.PInOutFlag = pInOutFlag;
            this.PReserveInOutFlag = pReserveInOutFlag;
        }
        #endregion
        
        #region properties
        private int _transType;
        public int TransType
        {
            get { return _transType; }
            set { _transType = value; }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        private int _inOutFlag;
        public int InOutFlag
        {
            get { return _inOutFlag; }
            set { _inOutFlag = value; }
        }

        private int _reserveInOutFlag;
        public int ReserveInOutFlag
        {
            get { return _reserveInOutFlag; }
            set { _reserveInOutFlag = value; }
        }

        private int _defectInOutFlag;
        public int DefectInOutFlag
        {
            get { return _defectInOutFlag; }
            set { _defectInOutFlag = value; }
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

        private int _pInOutFlag;
        public int PInOutFlag
        {
            get { return _pInOutFlag; }
            set { _pInOutFlag = value; }
        }

        private int _pReserveInOutFlag;
        public int PReserveInOutFlag
        {
            get { return _pReserveInOutFlag; }
            set { _pReserveInOutFlag = value; }
        }  
        # endregion    
    }
}