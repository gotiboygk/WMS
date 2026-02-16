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
    public partial class Category : BaseWMS
    {
        #region ListCategory custom collection
        public partial class ListCategory : List<Category>
        {
            public ListCategory() { }
        }

        private static ListCategory converter(Category[] objects)
        {
            ListCategory list = new ListCategory();
            foreach (Category obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region Category


        public static Category.ListCategory GetCategories()
        {
            return GetCategories("", 0, MAXROWS);
        }

        public static Category.ListCategory GetCategories(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetCategories(sortExpression, startRowIndex, maximumRows));
        }


        public static int GetCategoriesCount()
        {
            return WMSServiceProxy.GetCategoriesCount();
        }


        public static Category.ListCategory GetCategoriesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetCategoriesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }


        public static int GetCategoriesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetCategoriesUpdatedByCount(userID);
        }


        public static Category GetCategoryByID(int categoryID)
        {
            return WMSServiceProxy.GetCategoryByID(categoryID);
        }

        /// <summary>
        /// Update a Category
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCategory(string categoryProperty, int? updatedBy, DateTime? updatedDate, string description)
        {
            Category category = new Category();
            category.CategoryID = 0;
            category.CategoryProperty = categoryProperty;
            category.UpdatedBy = updatedBy;
            category.UpdatedDate = updatedDate;
            category.Description = description;
            return InsertCategory(category);


        }


        public static int InsertCategory(Category category)
        {
            return WMSServiceProxy.InsertCategory(category);
        }

        /// <summary>
        /// Update a Category
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static bool UpdateCategory(int categoryID, string categoryProperty, int? updatedBy, DateTime? updatedDate, string description)
        {
            Category category = new Category();
            category.CategoryID = categoryID;
            category.CategoryProperty = categoryProperty;
            category.UpdatedBy = updatedBy;
            category.UpdatedDate = updatedDate;
            category.Description = description;

            return UpdateCategory(category);


        }

        public static bool UpdateCategory(Category category)
        {
            return WMSServiceProxy.UpdateCategory(category);
        }


        public static bool DeleteCategory(int categoryID)
        {
            return WMSServiceProxy.DeleteCategory(categoryID);
        }


        #endregion
    }
}