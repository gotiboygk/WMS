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

namespace QI.BLL.WMS
{
    public partial class ProductPrice : BaseWMS
    {
        #region ListProductSuppliment custom collection
        public partial class ListProductPrice : List<ProductPrice>
        {
            public ListProductPrice () { }
        }


        private static ListProductPrice converter(ProductPrice[] objects)
        {
            ListProductPrice list = new ListProductPrice();
            foreach (ProductPrice obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion
    
        #region static methods
        
        /// <summary>
        /// Returns a collection with All ProductSupplement Price
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductPrice GetProductPrice(Int64 productSupplimentID, string CountryCode)
        {
            return GetProductPrice(productSupplimentID, CountryCode,"", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with All ProductSupplement Price
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductPrice GetProductPrice(Int64 productSupplimentID, string CountryCode,string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductPrice(productSupplimentID, CountryCode, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductPrice
        /// </summary>
        public static int GetProductPriceCount(Int64 productSupplimentID, string CountryCode)
        {
            return WMSServiceProxy.GetProductPriceCount(productSupplimentID, CountryCode);
        }
             
        
    
        /// <summary>
        /// Insert a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertProductSuppliment(Int64 productSupplimentID, string countryCode, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, string field1, string field2, string field3)
        {
             return WMSServiceProxy.InsertProductPrice(
                    productSupplimentID,
                    countryCode,
                    price1,
                    price2,
                    price3,
                    price4,
                    price5,
                    field1,
                    field2,
                    field3);
        }
        
        /// <summary>
        /// Update a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateProductPrice(Int64 productSupplimentID, string countryCode, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, string field1, string field2, string field3)
        {
            return WMSServiceProxy.UpdateProductPrice(
                productSupplimentID,
                countryCode,
                price1,
                price2,
                price3,
                price4,
                price5,
                field1,
                field2,
                field3);
        }

        /// <summary>
        /// Update a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateProductPrice(ProductPrice  wMS_ProductSuppliment)
        {
           return  WMSServiceProxy.UpdateProductPrice(
                    wMS_ProductSuppliment.ProductSupplimentID,
                    wMS_ProductSuppliment.CountryCode,
                    wMS_ProductSuppliment.Price1,
                    wMS_ProductSuppliment.Price2,
                    wMS_ProductSuppliment.Price3,
                    wMS_ProductSuppliment.Price4,
                    wMS_ProductSuppliment.Price5,
                    wMS_ProductSuppliment.Field1,
                    wMS_ProductSuppliment.Field2,
                    wMS_ProductSuppliment.Field3);


        }
        
        
        /// <summary>
        /// Delete a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteProductPrice(Int64 productSupplimentID, string countryCode)
        {
           return WMSServiceProxy.DeleteProductPrice(productSupplimentID, countryCode);
        }
      

   
        #endregion
    }
}