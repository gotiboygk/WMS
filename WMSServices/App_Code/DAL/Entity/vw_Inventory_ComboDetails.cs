//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Friday November 14, 2008  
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
    internal partial class InventoryComboDetails : DataAccess
    {
        #region ListInventoryComboDetails custom collection
        public partial class ListInventoryComboDetails : List<InventoryComboDetails>
        {
            public ListInventoryComboDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<InventoryComboDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public InventoryComboDetails() { }

        public InventoryComboDetails(string prodCode, string subProdCode, Byte prodType, decimal quantity, Int64? productSupplementID, Int64? subProductSupplementID, string prodName, string subProdName, int? availableQty, decimal? availableComboQty)
        {
            this.ProdCode = prodCode;
            this.SubProdCode = subProdCode;
            this.ProdType = prodType;
            this.Quantity = quantity;
            this.ProductSupplementID = productSupplementID;
            this.SubProductSupplementID = subProductSupplementID;
            this.ProdName = prodName;
            this.SubProdName = subProdName;
            this.AvailableQty = availableQty;
            this.AvailableComboQty = availableComboQty;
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

        private Byte _prodType;
        public Byte ProdType
        {
            get { return _prodType; }
            set { _prodType = value; }
        }

        private decimal _quantity;
        public decimal Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }

        private Int64? _productSupplementID;
        public Int64? ProductSupplementID
        {
            get { return _productSupplementID; }
            set { _productSupplementID = value; }
        }

        private Int64? _subProductSupplementID;
        public Int64? SubProductSupplementID
        {
            get { return _subProductSupplementID; }
            set { _subProductSupplementID = value; }
        }

        private string _prodName;
        public string ProdName
        {
            get { return _prodName; }
            set { _prodName = value; }
        }

        private string _subProdName;
        public string SubProdName
        {
            get { return _subProdName; }
            set { _subProdName = value; }
        }

        private int? _availableQty;
        public int? AvailableQty
        {
            get { return _availableQty; }
            set { _availableQty = value; }
        }

        private decimal? _availableComboQty;
        public decimal? AvailableComboQty
        {
            get { return _availableComboQty; }
            set { _availableComboQty = value; }
        }  
        # endregion    
    }
}