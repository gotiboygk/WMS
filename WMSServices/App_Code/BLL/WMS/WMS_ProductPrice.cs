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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class ProductPrice : BaseWMS
    {
        #region ListProductSuppliment custom collection
        public partial class ListProductPrice : List<ProductPrice>
        {
            public ListProductPrice () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProductPrice> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public ProductPrice() 
        {           
        }

        public ProductPrice(Int64 productSupplimentID, string countryCode, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, string field1, string field2, string field3)
        {
            this.ProductSupplimentID = productSupplimentID;           
            this.Price1 = price1;
            this.Price2 = price2;
            this.Price3 = price3;
            this.Price4 = price4;
            this.Price5 = price5;
            this.Field1 = field1;
            this.Field2 = field2;
            this.Field3 = field3;
            this.CountryCode = countryCode;
        }

        public ProductPrice Clone() 
        {
            ProductPrice newProductSuppliment = new ProductPrice(
                this.ProductSupplimentID,
                this.CountryCode,
                this.Price1,
                this.Price2,
                this.Price3,
                this.Price4,
                this.Price5,
                this.Field1,
                this.Field2,
                this.Field3);
         
            return newProductSuppliment;
        }
        #endregion

        #region properties
        private Int64 _productSupplimentID;
        public Int64 ProductSupplimentID
        {
            get 
            { 
                return _productSupplimentID;
            }
            set 
            { 
                _productSupplimentID = value; 
            }
        }


        private string _countryCode;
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

       

        #endregion

  

        #region parent objects

        private QI.BLL.Inventory.ValidCountry _validCountryByCountryCode = null;
        public QI.BLL.Inventory.ValidCountry ValidCountryByCountryCode
        {
            get
            {
                if (_validCountryByCountryCode == null && this.CountryCode != null)
                    _validCountryByCountryCode = QI.BLL.Inventory.ValidCountry.GetValidCountryByID(this.CountryCode);
                return _validCountryByCountryCode;
            }
            set { }
        }

        private ProductSuppliment _productsupplimentProductSupplimentID = null;
        public ProductSuppliment ProductSupplimentByProductSupplimentID
        {
            get {
                if (_productsupplimentProductSupplimentID == null)
                    _productsupplimentProductSupplimentID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductSupplimentID);
                return _productsupplimentProductSupplimentID;
            }
            set { }
        }

       
        #endregion


        #region static methods
        
        /// <summary>
        /// Returns a collection with All ProductSupplement Price
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductPrice GetProductPrice(Int64 productSupplimentID, string CountryCode)
        {
            return ProductPrice.GetProductPrice(productSupplimentID, CountryCode,"", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with All ProductSupplement Price
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductPrice GetProductPrice(Int64 productSupplimentID, string CountryCode,string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductPrice list_ProductSuppliment = null;
            string key = "WMS_ProductPrice_GetProductPrice_" + productSupplimentID.ToString() + "_" + CountryCode +"_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_ProductSuppliment = (ListProductPrice)data;
            }
            else
            {
                list_ProductSuppliment = ProductPrice.GetProductPriceListFromProductPriceDetailsList(SiteProvider.WMS.GetProductPrice(productSupplimentID, CountryCode, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_ProductSuppliment);
            }
            return list_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductPrice
        /// </summary>
        public static int GetProductPriceCount(Int64 productSupplimentID, string CountryCode)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_WMS_ProductPrice_GetProductPriceCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductPriceCount(productSupplimentID, CountryCode);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }
             
        
    
        /// <summary>
        /// Insert a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertProductPrice(Int64 productSupplimentID, string countryCode, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, string field1, string field2, string field3)
        {
            int ret = SiteProvider.WMS.InsertProductPrice(new ProductPriceDetails(
                 productSupplimentID,
                countryCode,
                price1,
                price2,
                price3,
                price4,
                price5,
                field1,
                field2,
                field3));
            BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            BizObject.PurgeCacheItems("WMS_ProductPrice");
         
            return ret;
        }
        
        /// <summary>
        /// Update a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateProductPrice(Int64 productSupplimentID, string countryCode, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, string field1, string field2, string field3)
        {
            return ProductPrice.UpdateProductPrice(new ProductPrice(
                productSupplimentID,
                countryCode,
                price1,
                price2,
                price3,
                price4,
                price5,
                field1,
                field2,
                field3));
        }

        /// <summary>
        /// Update a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateProductPrice(ProductPrice  wMS_ProductSuppliment)
        {
            bool ret = SiteProvider.WMS.UpdateProductPrice(new ProductPriceDetails(
                  wMS_ProductSuppliment.ProductSupplimentID,
                wMS_ProductSuppliment.CountryCode,
                wMS_ProductSuppliment.Price1,
                wMS_ProductSuppliment.Price2,
                wMS_ProductSuppliment.Price3,
                wMS_ProductSuppliment.Price4,
                wMS_ProductSuppliment.Price5,
                wMS_ProductSuppliment.Field1,
                wMS_ProductSuppliment.Field2,
                wMS_ProductSuppliment.Field3));

            BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            BizObject.PurgeCacheItems("WMS_ProductPrice");       
            
            return ret;
        }
        
        
        /// <summary>
        /// Delete a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteProductPrice(Int64 productSupplimentID, string countryCode)
        {
            bool ret = SiteProvider.WMS.DeleteProductPrice(productSupplimentID, countryCode );

            BizObject.PurgeCacheItems("WMS_ProductPrice");
            BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            return ret;
        }
      

        /// <summary>
        /// Returns a ProductPrice object filled with the data taken from the input ProductPriceDetails
        /// </summary>
        private static ProductPrice GetProductPriceFromProductPriceDetails(ProductPriceDetails wMS_ProductSuppliment)
        {
            return wMS_ProductSuppliment != null ? new ProductPrice(
                wMS_ProductSuppliment.ProductSupplimentID,
                wMS_ProductSuppliment.CountryCode,
                wMS_ProductSuppliment.Price1,
                wMS_ProductSuppliment.Price2,
                wMS_ProductSuppliment.Price3,
                wMS_ProductSuppliment.Price4,
                wMS_ProductSuppliment.Price5,
                wMS_ProductSuppliment.Field1,
                wMS_ProductSuppliment.Field2,
                wMS_ProductSuppliment.Field3) : null;
        }

        /// <summary>
        /// Returns a list of ProductSuppliment objects filled with the data taken from the input list of ProductSupplimentDetails
        /// </summary>
        internal static ListProductPrice GetProductPriceListFromProductPriceDetailsList(ProductPriceDetails.ListProductPriceDetails recordset)
        {
            ListProductPrice list_wMS_ProductSuppliment = new ListProductPrice();
            recordset.ForEach(delegate(ProductPriceDetails record)
            {
                list_wMS_ProductSuppliment.Add(ProductPrice.GetProductPriceFromProductPriceDetails(record));
            });
            return list_wMS_ProductSuppliment;
        }
        #endregion
    }
}