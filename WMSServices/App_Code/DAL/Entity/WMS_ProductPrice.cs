using System.Collections.Generic;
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
     internal partial class ProductPriceDetails : DataAccess
    {
        #region ListProductSupplimentDetails custom collection
        public partial class ListProductPriceDetails : List<ProductPriceDetails>
        {
            public ListProductPriceDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProductPriceDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ProductPriceDetails() { }

        public ProductPriceDetails(Int64 productSupplimentID, string countryCode, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, string field1, string field2, string field3)
        {
            this.ProductSupplimentID = productSupplimentID;            
            this.CountryCode = countryCode;
            this.Price1 = price1;
            this.Price2 = price2;
            this.Price3 = price3;
            this.Price4 = price4;
            this.Price5 = price5;
            this.Field1 = field1;
            this.Field2 = field2;
            this.Field3 = field3;
         
        }
        #endregion
        
        #region properties
        private Int64 _productSupplimentID;
        public Int64 ProductSupplimentID
        {
            get { return _productSupplimentID; }
            set { _productSupplimentID = value; }
        }
               

        private string  _countryCode;
        public string CountryCode
        {
            get { return _countryCode; }
            set { _countryCode = value; }
        }


        private decimal? _price1;
        public decimal? Price1
        {
            get { return _price1; }
            set { _price1 = value; }
        }

        private decimal? _price2;
        public decimal? Price2
        {
            get { return _price2; }
            set { _price2 = value; }
        }

        private decimal? _price3;
        public decimal? Price3
        {
            get { return _price3; }
            set { _price3 = value; }
        }

        private decimal? _price4;
        public decimal? Price4
        {
            get { return _price4; }
            set { _price4 = value; }
        }

        private decimal? _price5;
        public decimal? Price5
        {
            get { return _price5; }
            set { _price5 = value; }
        }


        private string _field1;
        public string Field1
        {
            get { return _field1; }
            set { _field1 = value; }
        }

         private string _field2;
        public string Field2
        {
            get { return _field2; }
            set { _field2 = value; }
        }

         private string _field3;
        public string Field3
        {
            get { return _field3; }
            set { _field3 = value; }
        }


        # endregion    
    }
}
