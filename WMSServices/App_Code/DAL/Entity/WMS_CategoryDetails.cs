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
    internal partial class CategoryDetails : DataAccess
    {
        #region ListCategoryDetails custom collection
        public partial class ListCategoryDetails : List<CategoryDetails>
        {
            public ListCategoryDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<CategoryDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public CategoryDetails() { }

        public CategoryDetails(int categoryID, string category, int? updatedBy, DateTime? updatedDate, string description)
        {
            this.CategoryID = categoryID;
            this.CategoryProperty = category;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
        }
        #endregion
        
        #region properties
        private int _categoryID;
        public int CategoryID
        {
            get { return _categoryID; }
            set { _categoryID = value; }
        }

        private string _category;
        public string CategoryProperty
        {
            get { return _category; }
            set { _category = value; }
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