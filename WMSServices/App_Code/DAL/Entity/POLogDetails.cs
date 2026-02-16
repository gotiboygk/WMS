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
    internal partial class POLogDetails : DataAccess
    {
        #region ListPOLogDetails custom collection
        public partial class ListPOLogDetails : List<POLogDetails>
        {
            public ListPOLogDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<POLogDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public POLogDetails() { }

        public POLogDetails(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated, string userID, decimal refPONo, int refMasterLotNo, Int64 dNID, Byte status, string remark)
        {
            this.PONo = pONo;
            this.SupplierID = supplierID;
            this.MasterLotNo = masterLotNo;
            this.DateCreated = dateCreated;
            this.UserID = userID;
            this.RefPONo = refPONo;
            this.RefMasterLotNo = refMasterLotNo;
            this.DNID = dNID;
            this.Status = status;
            this.Remark = remark;
        }
        #endregion
        
        #region properties
        private decimal _pONo;
        public decimal PONo
        {
            get { return _pONo; }
            set { _pONo = value; }
        }

        private string _supplierID;
        public string SupplierID
        {
            get { return _supplierID; }
            set { _supplierID = value; }
        }

        private int _masterLotNo;
        public int MasterLotNo
        {
            get { return _masterLotNo; }
            set { _masterLotNo = value; }
        }

        private DateTime _dateCreated;
        public DateTime DateCreated
        {
            get { return _dateCreated; }
            set { _dateCreated = value; }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private decimal _refPONo;
        public decimal RefPONo
        {
            get { return _refPONo; }
            set { _refPONo = value; }
        }

        private int _refMasterLotNo;
        public int RefMasterLotNo
        {
            get { return _refMasterLotNo; }
            set { _refMasterLotNo = value; }
        }

        private Int64 _dNID;
        public Int64 DNID
        {
            get { return _dNID; }
            set { _dNID = value; }
        }

        private Byte _status;
        public Byte Status
        {
            get { return _status; }
            set { _status = value; }
        }

        private string _remark;
        public string Remark
        {
            get { return _remark; }
            set { _remark = value; }
        }  
        # endregion    
    }
}