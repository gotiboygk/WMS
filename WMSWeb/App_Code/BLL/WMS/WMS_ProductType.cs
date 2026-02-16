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
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class ProductType : BaseWMS
    {
        #region ListProductType custom collection
        public partial class ListProductType : List<ProductType>
        {
            public ListProductType() { }
        }

        private static ListProductType converter(ProductType[] objects)
        {
            ListProductType list = new ListProductType();
            foreach (ProductType obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion


        #region  ProductType

        /// <summary>
        /// Returns a collection with all ProductType
        /// </summary>
        ///LOCAL
        public static ProductType.ListProductType GetProductTypes()
        {
            return GetProductTypes("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ProductType
        /// </summary>

        public static ProductType.ListProductType GetProductTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTypes(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductType
        /// </summary>

        public static int GetProductTypesCount()
        {
            return WMSServiceProxy.GetProductTypesCount();
        }


        /// <summary>
        ///  eturns a collection with all ProductType by UpdatedBy
        /// </summary>
        ///LOCAL
        public static ProductType.ListProductType GetProductTypesUpdatedBy(int userID)
        {
            return GetProductTypesUpdatedBy(userID, "", 0, MAXROWS);
        }


        public static ProductType.ListProductType GetProductTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTypesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Product Types
        /// </summary>

        public static int GetProductTypesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetProductTypesUpdatedByCount(userID);
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all ProductType by ProductTypeId
        /// </summary>
        ///LOCAL
        public static ProductType.ListProductType GetProductTypesProductTypeId(int productTypeId)
        {
            return GetProductTypesProductTypeId(productTypeId, "", 0, MAXROWS);
        }


        public static ProductType.ListProductType GetProductTypesProductTypeId(int productTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductTypesProductTypeId(productTypeId, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductType
        /// </summary>

        public static int GetProductTypesProductTypeIdCount(int productTypeId)
        {
            return WMSServiceProxy.GetProductTypesProductTypeIdCount(productTypeId);
        }
        #endregion


        /// <summary>
        /// Returns an object of ProductType filtered by id
        /// </summary>

        public static ProductType GetProductTypeByID(int productTypeId)
        {
            return WMSServiceProxy.GetProductTypeByID(productTypeId);
        }


        /// <summary>
        /// Insert a ProductType
        /// </summary>

        public static int InsertProductType(string productTypeProperty, int? updatedBy, DateTime? updatedDate, string description)
        {
            return WMSServiceProxy.InsertProductType(productTypeProperty, updatedBy, updatedDate, description);
        }

        /// <summary>
        /// Update a ProductType
        /// </summary>
        ///LOCAL
        public static bool UpdateProductType(int productTypeId, string productTypeProperty, int? updatedBy, DateTime? updatedDate, string description)
        {
            ProductType productType = new ProductType();
            productType.ProductTypeId = productTypeId;
            productType.ProductTypeProperty = productTypeProperty;
            productType.UpdatedBy = updatedBy;
            productType.UpdatedDate = updatedDate;
            productType.Description = description;

            return UpdateProductType(productType);
        }

        /// <summary>
        /// Update a ProductType
        /// </summary>

        public static bool UpdateProductType(ProductType wMS_ProductType)
        {
            return WMSServiceProxy.UpdateProductType(wMS_ProductType);
        }


        /// <summary>
        /// Delete a ProductType
        /// </summary>

        public static bool DeleteProductType(int productTypeId)
        {
            return WMSServiceProxy.DeleteProductType(productTypeId);
        }


        #endregion

    }
}