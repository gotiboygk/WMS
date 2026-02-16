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
    internal partial class DNHeaderDetails : DataAccess
    {
        #region ListDNHeaderDetails custom collection
        public partial class ListDNHeaderDetails : List<DNHeaderDetails>
        {
            public ListDNHeaderDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<DNHeaderDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public DNHeaderDetails() { }

        public DNHeaderDetails(Int64 dNID, int? warehouseID, string dNNo, string supplierID, DateTime receiveDate, string aWBNo, string userID, DateTime createDate, string remark)
        {
            this.DNID = dNID;
            this.WarehouseID = warehouseID;
            this.DNNo = dNNo;
            this.SupplierID = supplierID;
            this.ReceiveDate = receiveDate;
            this.AWBNo = aWBNo;
            this.UserID = userID;
            this.CreateDate = createDate;
            this.Remark = remark;
        }
        #endregion
        
        #region properties
        private Int64 _dNID;
        public Int64 DNID
        {
            get { return _dNID; }
            set { _dNID = value; }
        }

        private int? _warehouseID;
        public int? WarehouseID
        {
            get { return _warehouseID; }
            set { _warehouseID = value; }
        }

        private string _dNNo;
        public string DNNo
        {
            get { return _dNNo; }
            set { _dNNo = value; }
        }

        private string _supplierID;
        public string SupplierID
        {
            get { return _supplierID; }
            set { _supplierID = value; }
        }

        private DateTime _receiveDate;
        public DateTime ReceiveDate
        {
            get { return _receiveDate; }
            set { _receiveDate = value; }
        }

        private string _aWBNo;
        public string AWBNo
        {
            get { return _aWBNo; }
            set { _aWBNo = value; }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private DateTime _createDate;
        public DateTime CreateDate
        {
            get { return _createDate; }
            set { _createDate = value; }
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