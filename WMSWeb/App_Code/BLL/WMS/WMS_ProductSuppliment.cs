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
using System.Data;

namespace QI.BLL.WMS
{
    public partial class ProductSuppliment : BaseWMS
    {
        #region ListProductSuppliment custom collection
        public partial class ListProductSuppliment : List<ProductSuppliment>
        {
            public ListProductSuppliment() { }
        }


        private static ListProductSuppliment converter(ProductSuppliment[] objects)
        {
            ListProductSuppliment list = new ListProductSuppliment();
            foreach (ProductSuppliment obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }


        #endregion

        #region  Product Supplement

        private UnitOfMeasure.ListUnitOfMeasure _productUOMS = null;
        public UnitOfMeasure.ListUnitOfMeasure ProductUOMList
        {
            get { return _productUOMS; }
            set { _productUOMS = value; }
        }

        /// <summary>
        /// Returns a collection with All ProductSupplement
        /// </summary>
        public static ProductSuppliment.ListProductSuppliment GetProductSuppliments()
        {
            return GetProductSuppliments("", 0, MAXROWS);
        }

        //Added by raymond chiu on 2010-01-25
        //Moded by chris for sorting purpose
        public static DataSet GetProductSupplimentFilteredList()
        {
            var dataset = WMSServiceProxy.GetProductSupplimentFilteredList();

            if (dataset.Tables.Count == 0)
                throw new Exception("Invaild return from wms webservice during processing GetProductSupplimentFilteredList");

            return WMSServiceProxy.GetProductSupplimentFilteredList();
        }

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsByFilter(string productID, string productDesc)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsByFilter(productID, productDesc));
        }

        public static ProductSuppliment.ListProductSuppliment GetProductSuppliments(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSuppliments(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment 
        /// </summary>       
        public static int GetProductSupplimentsCount()
        {
            return WMSServiceProxy.GetProductSupplimentsCount();
        }


        #region Product suppliment with current stock details

        /// <summary>
        /// Returns a collection with All ProductSupplement With Current Qty details
        /// </summary>
        public static ProductSuppliment.ListProductSuppliment GetProductSuppliments4CurrentStock(Int64 WarehouseSupplID)
        {
            return GetProductSuppliments4CurrentStock(WarehouseSupplID, "", 0, MAXROWS);
        }

        /// <summary>
        /// Returns a collection with All ProductSupplement With Current Qty details
        /// </summary>
        public static ProductSuppliment.ListProductSuppliment GetProductSuppliments4CurrentStock(Int64 WarehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSuppliments4CurrentStock(WarehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns an object of ProductSuppliment with Current stock details filtered by id 
        /// </summary>       
        public static ProductSuppliment GetProductSupplimentByID4CurrentStock(Int64 productSupplimentID, Int64 WarehouseSupplID)
        {
            return WMSServiceProxy.GetProductSupplimentByID4CurrentStock(productSupplimentID, WarehouseSupplID);
        }

        #endregion

        /// <summary>
        /// Returns the ProductName By ProductID
        /// </summary>

        public static string GetProductNameByProductID(string ProductID)
        {
            return WMSServiceProxy.GetProductNameByProductID(ProductID);
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with All ProductSupplement by CategoryID
        /// </summary>

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsCategoryID(int categoryID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsCategoryID(categoryID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsCategoryIDCount(int categoryID)
        {
            return WMSServiceProxy.GetProductSupplimentsCategoryIDCount(categoryID);
        }


        /// <summary>
        ///  Returns a collection with All ProductSupplement by Updated user
        /// </summary>

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetProductSupplimentsUpdatedByCount(userID);
        }


        /// <summary>
        ///  Returns a collection with All ProductSupplement by ClassID
        /// </summary>

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsClassID(int classID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsClassID(classID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsClassIDCount(int classID)
        {
            return WMSServiceProxy.GetProductSupplimentsClassIDCount(classID);
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by ProductTypeID
        /// </summary>

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsProductTypeID(int productTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsProductTypeID(productTypeId, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsProductTypeIDCount(int productTypeId)
        {
            return WMSServiceProxy.GetProductSupplimentsProductTypeIDCount(productTypeId);
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by UOM
        /// </summary>

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsUOM(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsUOM(uOMID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsUOMCount(int uOMID)
        {
            return WMSServiceProxy.GetProductSupplimentsUOMCount(uOMID);
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by SUOM1
        /// </summary>

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsSUOM1(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsSUOM1(uOMID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsSUOM1Count(int uOMID)
        {
            return WMSServiceProxy.GetProductSupplimentsSUOM1Count(uOMID);
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by SUOM2
        /// </summary>

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsSUOM2(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsSUOM2(uOMID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsSUOM2Count(int uOMID)
        {
            return WMSServiceProxy.GetProductSupplimentsSUOM2Count(uOMID);
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by SUOM3
        /// </summary>

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsSUOM3(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsSUOM3(uOMID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsSUOM3Count(int uOMID)
        {
            return WMSServiceProxy.GetProductSupplimentsSUOM3Count(uOMID);
        }


        /// <summary>
        ///  Returns a collection with All ProductSupplement by CountryOfOrigin
        /// </summary>

        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsCountryOfOrigin(string countryCode, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsCountryOfOrigin(countryCode, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsCountryOfOriginCount(string countryCode)
        {
            return WMSServiceProxy.GetProductSupplimentsCountryOfOriginCount(countryCode);
        }




        /// <summary>
        ///  Returns a collection with All ProductSupplement by ProductSupplimentID
        /// </summary>
        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsProductSupplimentID(Int64 productSupplimentID)
        {
            return GetProductSupplimentsProductSupplimentID(productSupplimentID, "", 0, MAXROWS);
        }


        public static ProductSuppliment.ListProductSuppliment GetProductSupplimentsProductSupplimentID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetProductSupplimentsProductSupplimentID(productSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>

        public static int GetProductSupplimentsProductSupplimentIDCount(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetProductSupplimentsProductSupplimentIDCount(productSupplimentID);
        }
        #endregion

        /// <summary>
        /// Returns an object of ProductSuppliment filtered by id
        /// </summary>       
        public static ProductSuppliment GetProductSupplimentByID(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetProductSupplimentByID(productSupplimentID);
        }

        /// <summary>
        /// Insert a ProductSuppliment and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>

        public static int InsertProductSupplimentWithChild(ProductSuppliment productsuppliment)
        {
            return WMSServiceProxy.InsertProductSupplimentWithChild(productsuppliment);
        }

        /// <summary>
        /// Insert a ProductSuppliment
        /// </summary>

        public static int InsertProductSuppliment(string productID, string productDesc, int? categoryID, int? productTypeID, int? classID, byte[] productImage, int? uOM, decimal? height, decimal? width, decimal? length, decimal? height1, decimal? width1, decimal? length1, decimal? height2, decimal? width2, decimal? length2, decimal? height3, decimal? width3, decimal? length3, int? sUOM1, int? sUOM2, int? sUOM3, int? factor1, int? factor2, int? factor3, decimal? grossWeight, decimal? grossWeight1, decimal? grossWeight2, decimal? grossWeight3, decimal? price, string movementType, string attachment1, string attachment2, string countryOfOrigin, string barcode, string tariff, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, int? bufferLevel, string chelanNo, bool? status, int? updatedBy, DateTime? updatedDate, int? cycleCountDays, DateTime? lastCountDate)
        {
            return WMSServiceProxy.InsertProductSuppliment(productID, productDesc, categoryID, productTypeID, classID, productImage, uOM, height, width, length, height1, width1, length1, height2, width2, length2, height3, width3, length3, sUOM1, sUOM2, sUOM3, factor1, factor2, factor3, grossWeight, grossWeight1, grossWeight2, grossWeight3, price, movementType, attachment1, attachment2, countryOfOrigin, Globals.GetUniqueKey(12), tariff, price1, price2, price3, price4, price5, bufferLevel, chelanNo, status, updatedBy, updatedDate, cycleCountDays, lastCountDate);
        }

        public static int InsertProductSuppliment(string productID, string productDesc, int? categoryID, int? productTypeID, int? classID, byte[] productImage, int? uOM, decimal? height, decimal? width, decimal? length, int? sUOM1, int? sUOM2, int? sUOM3, int? factor1, int? factor2, int? factor3, decimal? grossWeight, decimal? grossWeight1, decimal? grossWeight2, decimal? grossWeight3, decimal? price, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, int? bufferLevel, string movementType, string attachment1, string attachment2, string countryOfOrigin, string tariff, string chelanNo, int? updatedBy, DateTime? updatedDate, int? cycleCountDays)
        {
            return WMSServiceProxy.InsertProductSuppliment(productID, productDesc, categoryID, productTypeID, classID, productImage, uOM, height, width, length, 0, 0, 0, 0, 0, 0, 0, 0, 0, sUOM1, sUOM2, sUOM3, factor1, factor2, factor3, grossWeight, grossWeight1, grossWeight2, grossWeight3, price, movementType, attachment1, attachment2, countryOfOrigin, Globals.GetUniqueKey(12), tariff, price1, price2, price3, price4, price5, bufferLevel, chelanNo, null, updatedBy, updatedDate, cycleCountDays, null);
        }

        public static bool UpdateProductSuppliment(Int64 productSupplimentID, string productID, string productDesc, int? categoryID, int? productTypeID, int? classID, byte[] productImage, int? uOM, decimal? height, decimal? width, decimal? length, decimal? height1, decimal? width1, decimal? length1, decimal? height2, decimal? width2, decimal? length2, decimal? height3, decimal? width3, decimal? length3, int? sUOM1, int? sUOM2, int? sUOM3, int? factor1, int? factor2, int? factor3, decimal? grossWeight, decimal? grossWeight1, decimal? grossWeight2, decimal? grossWeight3, decimal? price, string movementType, string attachment1, string attachment2, string countryOfOrigin, string barcode, string tariff, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, int? bufferLevel, string chelanNo, bool? status, int? updatedBy, DateTime? updatedDate, int? cycleCountDays)
        {
            ProductSuppliment product = new ProductSuppliment();
            product.ProductSupplimentID = productSupplimentID;
            product.ProductID = productID;
            product.ProductDesc = productDesc;
            product.CategoryID = categoryID;
            product.ProductTypeID = productTypeID;
            product.ClassID = classID;
            product.ProductImage = productImage;
            product.UOM = uOM;
            product.Height = height;
            product.Width = width;
            product.Length = length;
            product.Length1 = length1;
            product.Height1 = height1;
            product.Width1 = width1;
            product.Length2 = length2;
            product.Height2 = height2;
            product.Width2 = width2;
            product.Length3 = length3;
            product.Height3 = height3;
            product.Width3 = width3;
            product.SUOM1 = sUOM1;
            product.SUOM2 = sUOM2;
            product.SUOM3 = sUOM3;
            product.Factor1 = factor1;
            product.Factor2 = factor2;
            product.Factor3 = factor3;
            product.GrossWeight = grossWeight;
            product.GrossWeight1 = grossWeight1;
            product.GrossWeight2 = grossWeight2;
            product.GrossWeight3 = grossWeight3;
            product.Price = price;
            product.MovementType = movementType;
            product.Attachment1 = attachment1;
            product.Attachment2 = attachment2;
            product.CountryOfOrigin = countryOfOrigin;
            product.Barcode = barcode;
            product.Tariff = tariff;
            product.Price1 = price1;
            product.Price2 = price2;
            product.Price3 = price3;
            product.Price4 = price4;
            product.Price5 = price5;
            product.BufferLevel = bufferLevel;
            product.ChelanNo = chelanNo;
            product.Status = status;
            product.UpdatedBy = updatedBy;
            product.UpdatedDate = updatedDate;
            product.CycleCountDays = cycleCountDays;

            return UpdateProductSuppliment(product);

        }


        /// <summary>
        /// Update a ProductSuppliment
        /// </summary>

        public static bool UpdateProductSuppliment(ProductSuppliment wMS_ProductSuppliment)
        {
            return WMSServiceProxy.UpdateProductSuppliment(wMS_ProductSuppliment);
        }


        /// <summary>
        /// Delete a ProductSuppliment
        /// </summary>

        public static bool DeleteProductSuppliment(Int64 productSupplimentID)
        {
            return WMSServiceProxy.DeleteProductSuppliment(productSupplimentID);
        }

        /// <summary>
        /// Get The Product Image
        /// </summary>

        public static byte[] GetProductImage(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetProductImage(productSupplimentID);
        }


        /// <summary>
        /// Get The Product Image
        /// </summary>

        public static bool UploadProductImage(Int64 productSupplimentID, byte[] ProductImage)
        {
            return WMSServiceProxy.UploadProductImage(productSupplimentID, ProductImage);
        }



        #region Custom Methods

        /// <summary>
        /// Updates Product Suppliment from QNDB Product details
        /// </summary>

        public static int UpdateProductSupplimentFromQNDB()
        {
            return WMSServiceProxy.UpdateProductSupplimentFromQNDB();
        }



        /// <summary>
        /// Returns an object of ProductSuppliment filtered by code
        /// </summary>

        public static ProductSuppliment GetProductSupplimentByCode(string ProductCode)
        {
            return WMSServiceProxy.GetProductSupplimentByCode(ProductCode);
        }



        /// <summary>
        /// Returns the total number of Inventory based on specified product and warehouse
        /// </summary>

        public static int GetProductCurrentStock(Int64 ProductSupplementID, Int64 WarehouseSupplementID, bool IsReservedStockIncluded)
        {
            return WMSServiceProxy.GetProductCurrentStock(ProductSupplementID, WarehouseSupplementID, IsReservedStockIncluded);
        }

        /// <summary>
        /// Returns the total number of Inventory based on specified product and warehouse
        /// </summary>

        public static int GetProductCurrentReservedStock(Int64 ProductSupplementID, Int64 WarehouseSupplementID)
        {
            return WMSServiceProxy.GetProductCurrentReservedStock(ProductSupplementID, WarehouseSupplementID);
        }

        #endregion

        #endregion
    }
}