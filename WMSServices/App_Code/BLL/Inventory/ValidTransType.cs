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
    public partial class ValidTransType : BaseInventory
    {
        #region ListValidTransType custom collection
        public partial class ListValidTransType : List<ValidTransType>
        {
            public ListValidTransType () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ValidTransType> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public ValidTransType() 
        {
        }

        public ValidTransType(int transType, string description, int inOutFlag, int reserveInOutFlag, int defectInOutFlag, DateTime dateCreated, Byte isActive, int pInOutFlag, int pReserveInOutFlag)
        {
            this.TransType = transType;
            this.Description = description;
            this.InOutFlag = inOutFlag;
            this.ReserveInOutFlag = reserveInOutFlag;
            this.DefectInOutFlag = defectInOutFlag;
            this.DateCreated = dateCreated;
            this.IsActive = isActive;
            this.PInOutFlag = pInOutFlag;
            this.PReserveInOutFlag = pReserveInOutFlag;
        }

        public ValidTransType Clone() 
        { 
            ValidTransType newValidTransType = new ValidTransType(
                this.TransType,
                this.Description,
                this.InOutFlag,
                this.ReserveInOutFlag,
                this.DefectInOutFlag,
                this.DateCreated,
                this.IsActive,
                this.PInOutFlag,
                this.PReserveInOutFlag);
            return newValidTransType;
        }
        #endregion

        #region properties
        private int _transType;
        public int TransType
        {
            get 
            { 
                return _transType;
            }
            set 
            { 
                _transType = value; 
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
                if (value != null && value.Length > 300)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
            }
        }

        private int _inOutFlag;
        public int InOutFlag
        {
            get 
            { 
                return _inOutFlag;
            }
            set 
            { 
                _inOutFlag = value; 
            }
        }

        private int _reserveInOutFlag;
        public int ReserveInOutFlag
        {
            get 
            { 
                return _reserveInOutFlag;
            }
            set 
            { 
                _reserveInOutFlag = value; 
            }
        }

        private int _defectInOutFlag;
        public int DefectInOutFlag
        {
            get 
            { 
                return _defectInOutFlag;
            }
            set 
            { 
                _defectInOutFlag = value; 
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

        private Byte _isActive;
        public Byte IsActive
        {
            get 
            { 
                return _isActive;
            }
            set 
            { 
                _isActive = value; 
            }
        }

        private int _pInOutFlag;
        public int PInOutFlag
        {
            get 
            { 
                return _pInOutFlag;
            }
            set 
            { 
                _pInOutFlag = value; 
            }
        }

        private int _pReserveInOutFlag;
        public int PReserveInOutFlag
        {
            get 
            { 
                return _pReserveInOutFlag;
            }
            set 
            { 
                _pReserveInOutFlag = value; 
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
        /// Returns a collection with all ValidTransType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListValidTransType GetValidTransTypes()
        {
            return ValidTransType.GetValidTransTypes("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ValidTransType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListValidTransType GetValidTransTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListValidTransType list_ValidTransType = null;
            string key = "Inventory_ValidTransType_GetValidTransTypes_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_ValidTransType = (ListValidTransType)data;
            }
            else
            {
                list_ValidTransType = ValidTransType.GetValidTransTypeListFromValidTransTypeDetailsList(SiteProvider.Inventory.GetValidTransTypes(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_ValidTransType);
            }
            return list_ValidTransType;
        }

        /// <summary>
        /// Returns the total number of ValidTransType
        /// </summary>
        public static int GetValidTransTypesCount()
        {
            int ValidTransTypeCount = 0;
            string key = "Inventory_ValidTransType_GetValidTransTypesCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                ValidTransTypeCount = (int)data;
            }
            else
            {
                ValidTransTypeCount = SiteProvider.Inventory.GetValidTransTypesCount();
                BaseInventory.CacheData(key, ValidTransTypeCount);
            }
            return ValidTransTypeCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of ValidTransType filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ValidTransType GetValidTransTypeByID(int transType)
        {
            ValidTransType validTransTypeByID = null;
            string key = "Inventory_ValidTransType_GetValidTransTypeByID_" + transType.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                validTransTypeByID = (ValidTransType)data;
            }
            else
            {
                validTransTypeByID = ValidTransType.GetValidTransTypeFromValidTransTypeDetails(SiteProvider.Inventory.GetValidTransTypeByID(transType));
                BaseInventory.CacheData(key, validTransTypeByID);
            }
            return validTransTypeByID;
        }
        
        
        /// <summary>
        /// Insert a ValidTransType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertValidTransType(int transType, string description, int inOutFlag, int reserveInOutFlag, int defectInOutFlag, DateTime dateCreated, Byte isActive, int pInOutFlag, int pReserveInOutFlag)
        {
            int ret = SiteProvider.Inventory.InsertValidTransType(new ValidTransTypeDetails(
                transType,
                description,
                inOutFlag,
                reserveInOutFlag,
                defectInOutFlag,
                dateCreated,
                isActive,
                pInOutFlag,
                pReserveInOutFlag));

            BizObject.PurgeCacheItems("Inventory_ValidTransType");
            return ret;
        }
        
        /// <summary>
        /// Update a ValidTransType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateValidTransType(int transType, string description, int inOutFlag, int reserveInOutFlag, int defectInOutFlag, DateTime dateCreated, Byte isActive, int pInOutFlag, int pReserveInOutFlag)
        {
            return ValidTransType.UpdateValidTransType(new ValidTransType(
                transType,
                description,
                inOutFlag,
                reserveInOutFlag,
                defectInOutFlag,
                dateCreated,
                isActive,
                pInOutFlag,
                pReserveInOutFlag));
        }

        /// <summary>
        /// Update a ValidTransType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateValidTransType(ValidTransType validTransType)
        {
            bool ret = SiteProvider.Inventory.UpdateValidTransType(new ValidTransTypeDetails(
                validTransType.TransType,
                validTransType.Description,
                validTransType.InOutFlag,
                validTransType.ReserveInOutFlag,
                validTransType.DefectInOutFlag,
                validTransType.DateCreated,
                validTransType.IsActive,
                validTransType.PInOutFlag,
                validTransType.PReserveInOutFlag));

            BizObject.PurgeCacheItems("Inventory_ValidTransType");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a ValidTransType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteValidTransType(int transType)
        {
            bool ret = SiteProvider.Inventory.DeleteValidTransType(transType);

            BizObject.PurgeCacheItems("Inventory_ValidTransType");
            return ret;
        }

        /// <summary>
        /// Returns a ValidTransType object filled with the data taken from the input ValidTransTypeDetails
        /// </summary>
        private static ValidTransType GetValidTransTypeFromValidTransTypeDetails(ValidTransTypeDetails validTransType)
        {
            return validTransType != null ? new ValidTransType(
                validTransType.TransType,
                validTransType.Description,
                validTransType.InOutFlag,
                validTransType.ReserveInOutFlag,
                validTransType.DefectInOutFlag,
                validTransType.DateCreated,
                validTransType.IsActive,
                validTransType.PInOutFlag,
                validTransType.PReserveInOutFlag) : null;
        }

        /// <summary>
        /// Returns a list of ValidTransType objects filled with the data taken from the input list of ValidTransTypeDetails
        /// </summary>
        internal static ListValidTransType GetValidTransTypeListFromValidTransTypeDetailsList(ValidTransTypeDetails.ListValidTransTypeDetails recordset)
        {
            ListValidTransType list_validTransType = new ListValidTransType();
            recordset.ForEach(delegate(ValidTransTypeDetails record)
            {
                list_validTransType.Add(ValidTransType.GetValidTransTypeFromValidTransTypeDetails(record));
            });
            return list_validTransType;
        }
        #endregion
    }
}