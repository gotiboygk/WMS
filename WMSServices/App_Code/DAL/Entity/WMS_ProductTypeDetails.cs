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
    internal partial class ProductTypeDetails : DataAccess
    {
        #region ListProductTypeDetails custom collection
        public partial class ListProductTypeDetails : List<ProductTypeDetails>
        {
            public ListProductTypeDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProductTypeDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ProductTypeDetails() { }

        public ProductTypeDetails(int productTypeId, string productType, int? updatedBy, DateTime? updatedDate, string description)
        {
            this.ProductTypeId = productTypeId;
            this.ProductTypeProperty = productType;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
        }
        #endregion
        
        #region properties
        private int _productTypeId;
        public int ProductTypeId
        {
            get { return _productTypeId; }
            set { _productTypeId = value; }
        }

        private string _productType;
        public string ProductTypeProperty
        {
            get { return _productType; }
            set { _productType = value; }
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

        private string _description;
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }
        # endregion    
    }
}