//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
    public partial class ProductType : BaseWMS
    {
        #region ListProductType custom collection
        public partial class ListProductType : List<ProductType>
        {
            public ListProductType () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProductType> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public ProductType() 
        {
            this.ProductSuppliments = new BLL.WMS.ProductSuppliment.ListProductSuppliment();
        }

        public ProductType(int productTypeId, string productType, int? updatedBy, DateTime? updatedDate, string description)
        {
            this.ProductTypeId = productTypeId;
            this.ProductTypeProperty = productType;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
        }

        public ProductType Clone() 
        { 
            ProductType newProductType = new ProductType(
                this.ProductTypeId,
                this.ProductTypeProperty,
                this.UpdatedBy,
                this.UpdatedDate,
                this.Description);
            newProductType.ProductSuppliments = this.ProductSuppliments;
            return newProductType;
        }
        #endregion

        #region properties
        private int _productTypeId;
        public int ProductTypeId
        {
            get 
            { 
                return _productTypeId;
            }
            set 
            { 
                _productTypeId = value; 
            }
        }

        private string _productType;
        public string ProductTypeProperty
        {
            get 
            { 
                return _productType;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for ProductTypeProperty", value, value.ToString());
                _productType = value; 
            }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get 
            { 
                return _updatedBy;
            }
            set 
            { 
                _updatedBy = value; 
            }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get 
            { 
                return _updatedDate;
            }
            set 
            { 
                _updatedDate = value; 
            }
        }

        private string _description;
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value;
            }
        }


        public string DefaultLookUpText
        {
            get { return this.ProductTypeProperty; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSuppliments { get; set; }
        #endregion

        #region parent objects

        private ProductType _producttypeProductTypeId = null;
        [XmlIgnore]
        public ProductType ProductTypeByProductTypeId
        {
            get {
                if (_producttypeProductTypeId == null )
                    _producttypeProductTypeId = ProductType.GetProductTypeByID((int)this.ProductTypeId);
                return _producttypeProductTypeId;
            }
        }

        private BLL.WMS.ProductType.ListProductType _producttypesProductTypeId = null;
        [XmlIgnore]
        public BLL.WMS.ProductType.ListProductType ProductTypesByProductTypeId
        {
            get
            {
                if (_producttypesProductTypeId == null )
                    _producttypesProductTypeId = BLL.WMS.ProductType.GetProductTypesProductTypeId((int)this.ProductTypeId);
                return _producttypesProductTypeId;
            }
        }

        private User _userUpdatedBy = null;
        public User UserByUpdatedBy
        {
            get
            {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set { }
        }

        #endregion

        #region child collections

        private BLL.WMS.ProductSuppliment.ListProductSuppliment _productsupplimentsProductTypeID = null;
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSupplimentsByProductTypeID
        {
            get
            {
                if (_productsupplimentsProductTypeID == null)
                    _productsupplimentsProductTypeID = BLL.WMS.ProductSuppliment.GetProductSupplimentsProductTypeID(this.ProductTypeId);
                return _productsupplimentsProductTypeID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all ProductType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductType GetProductTypes()
        {
            return ProductType.GetProductTypes("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ProductType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductType GetProductTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductType list_ProductType = null;
            string key = "WMS_ProductType_GetProductType_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_ProductType = (ListProductType)data;
            }
            else
            {
                list_ProductType = ProductType.GetProductTypeListFromProductTypeDetailsList(SiteProvider.WMS.GetProductTypes(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_ProductType);
            }
            return list_ProductType;
        }

        /// <summary>
        /// Returns the total number of ProductType
        /// </summary>
        public static int GetProductTypesCount()
        {
            int ProductTypeCount = 0;
            string key = "WMS_ProductType_GetProductTypesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTypeCount = (int)data;
            }
            else
            {
                ProductTypeCount = SiteProvider.WMS.GetProductTypesCount();
                BaseWMS.CacheData(key, ProductTypeCount);
            }
            return ProductTypeCount;
        }


        /// <summary>
        ///  eturns a collection with all ProductType by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductType GetProductTypesUpdatedBy(int userID)
        {
            return ProductType.GetProductTypesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductType GetProductTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductType list_ProductType = null;

            string key = "WMS_ProductType_GetProductTypesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_ProductType = (ListProductType)data;
            }
            else
            {
                list_ProductType = ProductType.GetProductTypeListFromProductTypeDetailsList(SiteProvider.WMS.GetProductTypesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_ProductType);
            }
            return list_ProductType;
        }

        /// <summary>
        /// Returns the total number of Product Types
        /// </summary>
        public static int GetProductTypesUpdatedByCount(int userID)
        {
            int ProductTypeCount = 0;
            string key = "WMS_ProductType_GetProductTypesUpdatedBy_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTypeCount = (int)data;
            }
            else
            {
                ProductTypeCount = SiteProvider.WMS.GetProductTypesUpdatedByCount(userID);
                BaseWMS.CacheData(key, ProductTypeCount);
            }
            return ProductTypeCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all ProductType by ProductTypeId
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductType GetProductTypesProductTypeId(int productTypeId)
        {
            return ProductType.GetProductTypesProductTypeId(productTypeId, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductType GetProductTypesProductTypeId(int productTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductType list_WMS_ProductType = null;

            string key = "WMS_ProductTypeGetProductTypesProductTypeIdProductTypeId_" + productTypeId.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductType = (ListProductType)data;
            }
            else
            {
                list_WMS_ProductType = ProductType.GetProductTypeListFromProductTypeDetailsList(SiteProvider.WMS.GetProductTypesProductTypeId(productTypeId, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductType);
            }
            return list_WMS_ProductType;
        }

        /// <summary>
        /// Returns the total number of ProductType
        /// </summary>
        public static int GetProductTypesProductTypeIdCount(int productTypeId)
        {
            int ProductTypeCount = 0;
            string key = "WMS_ProductTypeGetProductTypesProductTypeIdProductTypeId_" + productTypeId.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTypeCount = (int)data;
            }
            else
            {
                ProductTypeCount = SiteProvider.WMS.GetProductTypesProductTypeIdCount(productTypeId);
                BaseWMS.CacheData(key, ProductTypeCount);
            }
            return ProductTypeCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of ProductType filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ProductType GetProductTypeByID(int productTypeId)
        {
            ProductType wMS_ProductTypeByID = null;
            string key = "WMS_ProductType_GetProductTypeByID_" + productTypeId.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_ProductTypeByID = (ProductType)data;
            }
            else
            {
                wMS_ProductTypeByID = ProductType.GetProductTypeFromProductTypeDetails(SiteProvider.WMS.GetProductTypeByID(productTypeId));
                BaseWMS.CacheData(key, wMS_ProductTypeByID);
            }
            return wMS_ProductTypeByID;
        }

        /// <summary>
        /// Insert a ProductType and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertProductType(ProductType producttype)
        {
            int producttypeid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master ProductType
            /* 
               we plug the producttypeid variable into 
               any child instance where ProductTypeId is required
            */
            try
            {
                TransManager.BeginTransaction();

                producttypeid = SiteProvider.WMS.InsertProductType(new ProductTypeDetails(
                0,
                producttype.ProductTypeProperty,
                producttype.UpdatedBy,
                producttype.UpdatedDate,
                producttype.Description));

                // insert the child ProductSuppliment
                foreach (BLL.WMS.ProductSuppliment item in producttype.ProductSuppliments)
                {
                    ProductSupplimentDetails productsuppliment = new ProductSupplimentDetails(
                        item.ProductSupplimentID,
                        item.ProductID,
                        item.ProductDesc,
                        item.CategoryID,
                        item.ProductTypeID,
                        item.ClassID,
                        item.ProductImage,
                        item.UOM,
                        item.Height,
                        item.Width,
                        item.Length,
                        item.Height1,
                        item.Width1,
                        item.Length1,
                        item.Height2,
                        item.Width2,
                        item.Length2,
                        item.Height3,
                        item.Width3,
                        item.Length3,
                        item.SUOM1,
                        item.SUOM2,
                        item.SUOM3,
                        item.Factor1,
                        item.Factor2,
                        item.Factor3,
                        item.GrossWeight,
                        item.GrossWeight1,
                        item.GrossWeight2,
                        item.GrossWeight3,
                        item.Price,
                        item.MovementType,
                        item.Attachment1,
                        item.Attachment2,
                        item.CountryOfOrigin,
                        item.Barcode,
                        item.Tariff,
                        item.Price1,
                        item.Price2,
                        item.Price3,
                        item.Price4,
                        item.Price5,
                        item.BufferLevel,
                        item.ChelanNo,
                        item.Status,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.CycleCountDays,
                        item.LastCountDate);
                    SiteProvider.WMS.InsertProductSuppliment(productsuppliment);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_ProductSuppliment");
                BizObject.PurgeCacheItems("WMS_ProductType");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////   scope.Complete();
            /////}
            return producttypeid;
        }

        /// <summary>
        /// Insert a ProductType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertProductType(string productTypeProperty, int? updatedBy, DateTime? updatedDate, string description)
        {
            int ret = SiteProvider.WMS.InsertProductType(new ProductTypeDetails(
                0,
                productTypeProperty,
                updatedBy,
                updatedDate,
                description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Product_Type),
                    updatedBy, "Product Type", Actions.Add.ToString(),
                    "Product Type: " + productTypeProperty + " has been Added.");
            }
            BizObject.PurgeCacheItems("WMS_ProductType");
            return ret;
        }

        /// <summary>
        /// Update a ProductType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateProductType(int productTypeId, string productTypeProperty, int? updatedBy, DateTime? updatedDate, string description)
        {
            return ProductType.UpdateProductType(new ProductType(
                productTypeId,
                productTypeProperty,
                updatedBy,
                updatedDate,
                description));
        }

        /// <summary>
        /// Update a ProductType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateProductType(ProductType wMS_ProductType)
        {
            bool ret = SiteProvider.WMS.UpdateProductType(new ProductTypeDetails(
                wMS_ProductType.ProductTypeId,
                wMS_ProductType.ProductTypeProperty,
                wMS_ProductType.UpdatedBy,
                wMS_ProductType.UpdatedDate,
                wMS_ProductType.Description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Product_Type),
                    wMS_ProductType.UpdatedBy, "Product Types", Actions.Update.ToString(),
                    "Product Type: " + wMS_ProductType.ProductTypeProperty + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_ProductType");
            return ret;
        }


        /// <summary>
        /// Delete a ProductType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteProductType(int productTypeId)
        {
            bool ret = SiteProvider.WMS.DeleteProductType(productTypeId);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Product_Division),
                    Globals.LoggedinUserID(), "Product Type", Actions.Delete.ToString(),
                    String.Format("ProductType # " + productTypeId.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }

            BizObject.PurgeCacheItems("WMS_ProductType");
            return ret;
        }

        /// <summary>
        /// Returns a ProductType object filled with the data taken from the input ProductTypeDetails
        /// </summary>
        private static ProductType GetProductTypeFromProductTypeDetails(ProductTypeDetails wMS_ProductType)
        {
            return wMS_ProductType != null ? new ProductType(
                wMS_ProductType.ProductTypeId,
                wMS_ProductType.ProductTypeProperty,
                wMS_ProductType.UpdatedBy,
                wMS_ProductType.UpdatedDate,
                wMS_ProductType.Description) : null;
        }

        /// <summary>
        /// Returns a list of ProductType objects filled with the data taken from the input list of ProductTypeDetails
        /// </summary>
        internal static ListProductType GetProductTypeListFromProductTypeDetailsList(ProductTypeDetails.ListProductTypeDetails recordset)
        {
            ListProductType list_wMS_ProductType = new ListProductType();
            recordset.ForEach(delegate(ProductTypeDetails record)
            {
                list_wMS_ProductType.Add(ProductType.GetProductTypeFromProductTypeDetails(record));
            });
            return list_wMS_ProductType;
        }
        #endregion
    }
}