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

namespace QI.BLL.Inventory
{
    public partial class ProdCombination : BaseInventory
    {
        #region ListProdCombination custom collection
        public partial class ListProdCombination : List<ProdCombination>
        {
            public ListProdCombination () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProdCombination> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public ProdCombination() 
        {
        }

        public ProdCombination(string prodCode, string subProdCode, decimal quantity, Byte prodType, DateTime dateCreated, string userID)
        {
            this.ProdCode = prodCode;
            this.SubProdCode = subProdCode;
            this.Quantity = quantity;
            this.ProdType = prodType;
            this.DateCreated = dateCreated;
            this.UserID = userID;
        }

        public ProdCombination Clone() 
        { 
            ProdCombination newProdCombination = new ProdCombination(
                this.ProdCode,
                this.SubProdCode,
                this.Quantity,
                this.ProdType,
                this.DateCreated,
                this.UserID);
            return newProdCombination;
        }
        #endregion

        #region properties
        private string _prodCode;
        public string ProdCode
        {
            get 
            { 
                return _prodCode;
            }
            set 
            { 
                if (value != null && value.Length > 13)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdCode", value, value.ToString());
                _prodCode = value; 
            }
        }

        private string _subProdCode;
        public string SubProdCode
        {
            get 
            { 
                return _subProdCode;
            }
            set 
            { 
                if (value != null && value.Length > 13)
                    throw new ArgumentOutOfRangeException("Invalid value for SubProdCode", value, value.ToString());
                _subProdCode = value; 
            }
        }

        private decimal _quantity;
        public decimal Quantity
        {
            get 
            { 
                return _quantity;
            }
            set 
            { 
                _quantity = value; 
            }
        }

        private Byte _prodType;
        public Byte ProdType
        {
            get 
            { 
                return _prodType;
            }
            set 
            { 
                _prodType = value; 
            }
        }

        private DateTime _dateCreated;
        public DateTime DateCreated
        {
            get 
            { 
                return _dateCreated;
            }
            set 
            { 
                _dateCreated = value; 
            }
        }

        private string _userID;
        public string UserID
        {
            get 
            { 
                return _userID;
            }
            set 
            { 
                if (value != null && value.Length > 10)
                    throw new ArgumentOutOfRangeException("Invalid value for UserID", value, value.ToString());
                _userID = value; 
            }
        }

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all ProdCombination
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProdCombination GetProdCombinations()
        {
            return ProdCombination.GetProdCombinations("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ProdCombination
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProdCombination GetProdCombinations(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProdCombination list_ProdCombination = null;
            string key = "Inventory_ProdCombination_GetProdCombination_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_ProdCombination = (ListProdCombination)data;
            }
            else
            {
                list_ProdCombination = ProdCombination.GetProdCombinationListFromProdCombinationDetailsList(SiteProvider.Inventory.GetProdCombinations(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_ProdCombination);
            }
            return list_ProdCombination;
        }

        /// <summary>
        /// Returns the total number of ProdCombination
        /// </summary>
        public static int GetProdCombinationsCount()
        {
            int ProdCombinationCount = 0;
            string key = "Inventory_ProdCombination_GetProdCombinationsCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                ProdCombinationCount = (int)data;
            }
            else
            {
                ProdCombinationCount = SiteProvider.Inventory.GetProdCombinationsCount();
                BaseInventory.CacheData(key, ProdCombinationCount);
            }
            return ProdCombinationCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of ProdCombination filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ProdCombination GetProdCombinationByID(string prodCode, string subProdCode, Byte prodType)
        {
            ProdCombination prodCombinationByID = null;
            string key = "Inventory_ProdCombination_GetProdCombinationByID_" + prodCode.ToString() + "_" + subProdCode.ToString() + "_" + prodType.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                prodCombinationByID = (ProdCombination)data;
            }
            else
            {
                prodCombinationByID = ProdCombination.GetProdCombinationFromProdCombinationDetails(SiteProvider.Inventory.GetProdCombinationByID(prodCode, subProdCode, prodType));
                BaseInventory.CacheData(key, prodCombinationByID);
            }
            return prodCombinationByID;
        }
        
        
        /// <summary>
        /// Insert a ProdCombination
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertProdCombination(string prodCode, string subProdCode, decimal quantity, Byte prodType, DateTime dateCreated, string userID)
        {
            int ret = SiteProvider.Inventory.InsertProdCombination(new ProdCombinationDetails(
                prodCode,
                subProdCode,
                quantity,
                prodType,
                dateCreated,
                userID));

            BizObject.PurgeCacheItems("Inventory_ProdCombination");
            return ret;
        }
        
        /// <summary>
        /// Update a ProdCombination
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateProdCombination(string prodCode, string subProdCode, decimal quantity, Byte prodType, DateTime dateCreated, string userID)
        {
            return ProdCombination.UpdateProdCombination(new ProdCombination(
                prodCode,
                subProdCode,
                quantity,
                prodType,
                dateCreated,
                userID));
        }

        /// <summary>
        /// Update a ProdCombination
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateProdCombination(ProdCombination prodCombination)
        {
            bool ret = SiteProvider.Inventory.UpdateProdCombination(new ProdCombinationDetails(
                prodCombination.ProdCode,
                prodCombination.SubProdCode,
                prodCombination.Quantity,
                prodCombination.ProdType,
                prodCombination.DateCreated,
                prodCombination.UserID));

            BizObject.PurgeCacheItems("Inventory_ProdCombination");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a ProdCombination
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteProdCombination(string prodCode, string subProdCode, Byte prodType)
        {
            bool ret = SiteProvider.Inventory.DeleteProdCombination(prodCode, subProdCode, prodType);

            BizObject.PurgeCacheItems("Inventory_ProdCombination");
            return ret;
        }

        /// <summary>
        /// Returns a ProdCombination object filled with the data taken from the input ProdCombinationDetails
        /// </summary>
        private static ProdCombination GetProdCombinationFromProdCombinationDetails(ProdCombinationDetails prodCombination)
        {
            return prodCombination != null ? new ProdCombination(
                prodCombination.ProdCode,
                prodCombination.SubProdCode,
                prodCombination.Quantity,
                prodCombination.ProdType,
                prodCombination.DateCreated,
                prodCombination.UserID) : null;
        }

        /// <summary>
        /// Returns a list of ProdCombination objects filled with the data taken from the input list of ProdCombinationDetails
        /// </summary>
        internal static ListProdCombination GetProdCombinationListFromProdCombinationDetailsList(ProdCombinationDetails.ListProdCombinationDetails recordset)
        {
            ListProdCombination list_prodCombination = new ListProdCombination();
            recordset.ForEach(delegate(ProdCombinationDetails record)
            {
                list_prodCombination.Add(ProdCombination.GetProdCombinationFromProdCombinationDetails(record));
            });
            return list_prodCombination;
        }
        #endregion
    }
}