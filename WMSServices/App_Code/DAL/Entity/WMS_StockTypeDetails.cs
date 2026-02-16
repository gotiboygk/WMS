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
    internal partial class StockTypeDetails : DataAccess
    {
        #region ListStockTypeDetails custom collection
        public partial class ListStockTypeDetails : List<StockTypeDetails>
        {
            public ListStockTypeDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<StockTypeDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public StockTypeDetails() { }

        public StockTypeDetails(int stockTypeId, string stockType, int? parentID, int? updatedBy, DateTime? updatedDate, string description, bool isAllowPicking)
        {
            this.StockTypeId = stockTypeId;
            this.StockTypeProperty = stockType;
            this.ParentID = parentID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
            this.IsAllowPicking = isAllowPicking;
        }
        #endregion
        
        #region properties
        private int _stockTypeId;
        public int StockTypeId
        {
            get { return _stockTypeId; }
            set { _stockTypeId = value; }
        }

        private string _stockType;
        public string StockTypeProperty
        {
            get { return _stockType; }
            set { _stockType = value; }
        }

        private int? _parentID;
        public int? ParentID
        {
            get { return _parentID; }
            set { _parentID = value; }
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

        private bool _isAllowPicking = false;
        public bool IsAllowPicking
        {
            get { return _isAllowPicking; }
            set { _isAllowPicking = value; }
        }
 
        # endregion    
    }
}