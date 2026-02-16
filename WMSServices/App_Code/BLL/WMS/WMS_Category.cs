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
    public partial class Category : BaseWMS
    {
        #region ListCategory custom collection
        public partial class ListCategory : List<Category>
        {
            public ListCategory () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Category> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Category() 
        {
            this.ProductSuppliments = new BLL.WMS.ProductSuppliment.ListProductSuppliment();
        }

        public Category(int categoryID, string category, int? updatedBy, DateTime? updatedDate, string description)
        {
            this.CategoryID = categoryID;
            this.CategoryProperty = category;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
        }

        public Category Clone() 
        { 
            Category newCategory = new Category(
                this.CategoryID,
                this.CategoryProperty,
                this.UpdatedBy,
                this.UpdatedDate,
                this.Description);
            newCategory.ProductSuppliments = this.ProductSuppliments;
            return newCategory;
        }
        #endregion

        #region properties
        private int _categoryID;
        public int CategoryID
        {
            get 
            { 
                return _categoryID;
            }
            set 
            { 
                _categoryID = value; 
            }
        }

        private string _category;
        public string CategoryProperty
        {
            get 
            { 
                return _category;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for CategoryProperty", value, value.ToString());
                _category = value; 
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
            get { return this.CategoryProperty; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSuppliments { get; set; }
        #endregion

        #region parent objects

        private User _userUpdatedBy = null;
        public User UserByUpdatedBy
        {
            get {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set { }
        }
        #endregion

        #region child collections

        private BLL.WMS.ProductSuppliment.ListProductSuppliment _productsupplimentsCategoryID = null;
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSupplimentsByCategoryID
        {
            get
            {
                if (_productsupplimentsCategoryID == null)
                    _productsupplimentsCategoryID = BLL.WMS.ProductSuppliment.GetProductSupplimentsCategoryID(this.CategoryID);
                return _productsupplimentsCategoryID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all Category
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListCategory GetCategories()
        {
            return Category.GetCategories("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Category
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListCategory GetCategories(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListCategory list_Category = null;
            string key = "WMS_Category_GetCategory_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Category = (ListCategory)data;
            }
            else
            {
                list_Category = Category.GetCategoryListFromCategoryDetailsList(SiteProvider.WMS.GetCategories(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Category);
            }
            return list_Category;
        }

        /// <summary>
        /// Returns the total number of Category
        /// </summary>
        public static int GetCategoriesCount()
        {
            int CategoryCount = 0;
            string key = "WMS_Category_GetCategoriesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                CategoryCount = (int)data;
            }
            else
            {
                CategoryCount = SiteProvider.WMS.GetCategoriesCount();
                BaseWMS.CacheData(key, CategoryCount);
            }
            return CategoryCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all Category by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListCategory GetCategoriesUpdatedBy(int userID)
        {
            return Category.GetCategoriesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListCategory GetCategoriesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListCategory list_WMS_Category = null;

            string key = "WMS_CategoryGetCategoriesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Category = (ListCategory)data;
            }
            else
            {
                list_WMS_Category = Category.GetCategoryListFromCategoryDetailsList(SiteProvider.WMS.GetCategoriesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Category);
            }
            return list_WMS_Category;
        }

        /// <summary>
        /// Returns the total number of Category
        /// </summary>
        public static int GetCategoriesUpdatedByCount(int userID)
        {
            int CategoryCount = 0;
            string key = "WMS_CategoryGetCategoriesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                CategoryCount = (int)data;
            }
            else
            {
                CategoryCount = SiteProvider.WMS.GetCategoriesUpdatedByCount(userID);
                BaseWMS.CacheData(key, CategoryCount);
            }
            return CategoryCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of Category filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Category GetCategoryByID(int categoryID)
        {
            Category wMS_CategoryByID = null;
            string key = "WMS_Category_GetCategoryByID_" + categoryID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_CategoryByID = (Category)data;
            }
            else
            {
                wMS_CategoryByID = Category.GetCategoryFromCategoryDetails(SiteProvider.WMS.GetCategoryByID(categoryID));
                BaseWMS.CacheData(key, wMS_CategoryByID);
            }
            return wMS_CategoryByID;
        }

        /// <summary>
        /// Insert a Category and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertCategory(Category category)
        {
            int categoryid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master Category
            /* 
               we plug the categoryid variable into 
               any child instance where CategoryID is required
            */
            try
            {
                TransManager.BeginTransaction();
                categoryid = SiteProvider.WMS.InsertCategory(new CategoryDetails(
                0,
                category.CategoryProperty,
                category.UpdatedBy,
                category.UpdatedDate,
                category.Description));

                // insert the child ProductSuppliment
                foreach (BLL.WMS.ProductSuppliment item in category.ProductSuppliments)
                {
                    ProductSupplimentDetails productsuppliment = new ProductSupplimentDetails(
                        item.ProductSupplimentID,
                        item.ProductID,
                        item.ProductDesc,
                        categoryid,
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
                BizObject.PurgeCacheItems("WMS_Category");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////  scope.Complete();
            /////}
            return categoryid;
        }

        /// <summary>
        /// Insert a Category
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCategory(string categoryProperty, int? updatedBy, DateTime? updatedDate, string description)
        {
            int ret = SiteProvider.WMS.InsertCategory(new CategoryDetails(
                0,
                categoryProperty,
                updatedBy,
                updatedDate,
                description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Product_Division),
                    updatedBy, "Product Category", Actions.Add.ToString(),
                    "'" + categoryProperty + "' has been Added.");
            }

            BizObject.PurgeCacheItems("WMS_Category");
            return ret;
        }

        /// <summary>
        /// Update a Category
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateCategory(int categoryID, string categoryProperty, int? updatedBy, DateTime? updatedDate, string description)
        {
            return Category.UpdateCategory(new Category(
                categoryID,
                categoryProperty,
                updatedBy,
                updatedDate,
                description));
        }

        /// <summary>
        /// Update a Category
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateCategory(Category wMS_Category)
        {
            bool ret = SiteProvider.WMS.UpdateCategory(new CategoryDetails(
                wMS_Category.CategoryID,
                wMS_Category.CategoryProperty,
                wMS_Category.UpdatedBy,
                wMS_Category.UpdatedDate,
                wMS_Category.Description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Product_Division),
                    wMS_Category.UpdatedBy, "Product Category", Actions.Add.ToString(),
                    "'" + wMS_Category.CategoryProperty + "' has been Added.");
            }

            BizObject.PurgeCacheItems("WMS_Category");
            return ret;
        }


        /// <summary>
        /// Delete a Category
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteCategory(int categoryID)
        {
            bool ret = SiteProvider.WMS.DeleteCategory(categoryID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Product_Division),
                    Globals.LoggedinUserID(), "Product Category", Actions.Delete.ToString(),
                    String.Format("Product Category #" + categoryID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }

            BizObject.PurgeCacheItems("WMS_Category");
            return ret;
        }

        /// <summary>
        /// Returns a Category object filled with the data taken from the input CategoryDetails
        /// </summary>
        private static Category GetCategoryFromCategoryDetails(CategoryDetails wMS_Category)
        {
            return wMS_Category != null ? new Category(
                wMS_Category.CategoryID,
                wMS_Category.CategoryProperty,
                wMS_Category.UpdatedBy,
                wMS_Category.UpdatedDate,
                wMS_Category.Description) : null;
        }

        /// <summary>
        /// Returns a list of Category objects filled with the data taken from the input list of CategoryDetails
        /// </summary>
        internal static ListCategory GetCategoryListFromCategoryDetailsList(CategoryDetails.ListCategoryDetails recordset)
        {
            ListCategory list_wMS_Category = new ListCategory();
            recordset.ForEach(delegate(CategoryDetails record)
            {
                list_wMS_Category.Add(Category.GetCategoryFromCategoryDetails(record));
            });
            return list_wMS_Category;
        }
        #endregion
    }
}