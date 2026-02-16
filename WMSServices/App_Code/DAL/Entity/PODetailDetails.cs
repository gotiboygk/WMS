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
    internal partial class PODetailDetails : DataAccess
    {
        #region ListPODetailDetails custom collection
        public partial class ListPODetailDetails : List<PODetailDetails>
        {
            public ListPODetailDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<PODetailDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public PODetailDetails() { }

        public PODetailDetails(Int64 pODetailID, decimal pONo, string supplierID, int masterLotNo, string prodCode, string subProdCode, Int64 prodQuantity, Int64 subProdQuantity, decimal unitPrice, decimal mintingCost, string userID, DateTime createDate)
        {
            this.PODetailID = pODetailID;
            this.PONo = pONo;
            this.SupplierID = supplierID;
            this.MasterLotNo = masterLotNo;
            this.ProdCode = prodCode;
            this.SubProdCode = subProdCode;
            this.ProdQuantity = prodQuantity;
            this.SubProdQuantity = subProdQuantity;
            this.UnitPrice = unitPrice;
            this.MintingCost = mintingCost;
            this.UserID = userID;
            this.CreateDate = createDate;
        }
        #endregion
        
        #region properties
        private Int64 _pODetailID;
        public Int64 PODetailID
        {
            get { return _pODetailID; }
            set { _pODetailID = value; }
        }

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

        private decimal _unitPrice;
        public decimal UnitPrice
        {
            get { return _unitPrice; }
            set { _unitPrice = value; }
        }

        private decimal _mintingCost;
        public decimal MintingCost
        {
            get { return _mintingCost; }
            set { _mintingCost = value; }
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