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
    internal partial class ProdCombinationDetails : DataAccess
    {
        #region ListProdCombinationDetails custom collection
        public partial class ListProdCombinationDetails : List<ProdCombinationDetails>
        {
            public ListProdCombinationDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProdCombinationDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ProdCombinationDetails() { }

        public ProdCombinationDetails(string prodCode, string subProdCode, decimal quantity, Byte prodType, DateTime dateCreated, string userID)
        {
            this.ProdCode = prodCode;
            this.SubProdCode = subProdCode;
            this.Quantity = quantity;
            this.ProdType = prodType;
            this.DateCreated = dateCreated;
            this.UserID = userID;
        }
        #endregion
        
        #region properties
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

        private decimal _quantity;
        public decimal Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }

        private Byte _prodType;
        public Byte ProdType
        {
            get { return _prodType; }
            set { _prodType = value; }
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
        # endregion    
    }
}