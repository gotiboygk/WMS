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
    internal partial class DNDetailDetails : DataAccess
    {
        #region ListDNDetailDetails custom collection
        public partial class ListDNDetailDetails : List<DNDetailDetails>
        {
            public ListDNDetailDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<DNDetailDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public DNDetailDetails() { }

        public DNDetailDetails(Int64 dNDetailID, Int64 dNID, string dNNo, string supplierID, int masterLotNo, decimal pONo, string prodCode, string subProdCode, Int64 prodQuantity, Int64 subProdQuantity, string userID, DateTime createDate)
        {
            this.DNDetailID = dNDetailID;
            this.DNID = dNID;
            this.DNNo = dNNo;
            this.SupplierID = supplierID;
            this.MasterLotNo = masterLotNo;
            this.PONo = pONo;
            this.ProdCode = prodCode;
            this.SubProdCode = subProdCode;
            this.ProdQuantity = prodQuantity;
            this.SubProdQuantity = subProdQuantity;
            this.UserID = userID;
            this.CreateDate = createDate;
        }
        #endregion
        
        #region properties
        private Int64 _dNDetailID;
        public Int64 DNDetailID
        {
            get { return _dNDetailID; }
            set { _dNDetailID = value; }
        }

        private Int64 _dNID;
        public Int64 DNID
        {
            get { return _dNID; }
            set { _dNID = value; }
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

        private int _masterLotNo;
        public int MasterLotNo
        {
            get { return _masterLotNo; }
            set { _masterLotNo = value; }
        }

        private decimal _pONo;
        public decimal PONo
        {
            get { return _pONo; }
            set { _pONo = value; }
        }

        private string _prodCode;
        public string ProdCode
        {
            get { return _prodCode; }
            set { _prodCode = value; }
        }

        private string _subProdCode;
        public string SubProdCode
        {
            get { return _subProdCode; }
            set { _subProdCode = value; }
        }

        private Int64 _prodQuantity;
        public Int64 ProdQuantity
        {
            get { return _prodQuantity; }
            set { _prodQuantity = value; }
        }

        private Int64 _subProdQuantity;
        public Int64 SubProdQuantity
        {
            get { return _subProdQuantity; }
            set { _subProdQuantity = value; }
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
        # endregion    
    }
}