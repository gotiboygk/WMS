//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Friday November 14, 2008  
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
    public partial class InventoryCombo : BaseWMS
    {
        #region ListInventoryCombo custom collection
        public partial class ListInventoryCombo : List<InventoryCombo>
        {
            public ListInventoryCombo () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<InventoryCombo> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public InventoryCombo() 
        {
        }

        public InventoryCombo(string prodCode, string subProdCode, Byte prodType, decimal quantity, Int64? productSupplementID, Int64? subProductSupplementID, string prodName, string subProdName, int? availableQty, decimal? availableComboQty)
        {
            this.ProdCode = prodCode;
            this.SubProdCode = subProdCode;
            this.ProdType = prodType;
            this.Quantity = quantity;
            this.ProductSupplementID = productSupplementID;
            this.SubProductSupplementID = subProductSupplementID;
            this.ProdName = prodName;
            this.SubProdName = subProdName;
            this.AvailableQty = availableQty;
            this.AvailableComboQty = availableComboQty;
        }

        public InventoryCombo Clone() 
        { 
            InventoryCombo newInventoryCombo = new InventoryCombo(
                this.ProdCode,
                this.SubProdCode,
                this.ProdType,
                this.Quantity,
                this.ProductSupplementID,
                this.SubProductSupplementID,
                this.ProdName,
                this.SubProdName,
                this.AvailableQty,
                this.AvailableComboQty);
            return newInventoryCombo;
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

        private Int64? _productSupplementID;
        public Int64? ProductSupplementID
        {
            get 
            { 
                return _productSupplementID;
            }
            set 
            { 
                _productSupplementID = value; 
            }
        }

        private Int64? _subProductSupplementID;
        public Int64? SubProductSupplementID
        {
            get 
            { 
                return _subProductSupplementID;
            }
            set 
            { 
                _subProductSupplementID = value; 
            }
        }

        private string _prodName;
        public string ProdName
        {
            get 
            { 
                return _prodName;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdName", value, value.ToString());
                _prodName = value; 
            }
        }

        private string _subProdName;
        public string SubProdName
        {
            get 
            { 
                return _subProdName;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for SubProdName", value, value.ToString());
                _subProdName = value; 
            }
        }

        private int? _availableQty;
        public int? AvailableQty
        {
            get 
            { 
                return _availableQty;
            }
            set 
            { 
                _availableQty = value; 
            }
        }

        private decimal? _availableComboQty;
        public decimal? AvailableComboQty
        {
            get 
            { 
                return _availableComboQty;
            }
            set 
            { 
                _availableComboQty = value; 
            }
        }

        private InventoryCombo.ListInventoryCombo _customeCombo = null;
        public InventoryCombo.ListInventoryCombo CustomCombo
        {
            get
            {
                if (_customeCombo == null)
                    _customeCombo = new ListInventoryCombo();
                return _customeCombo;
            }
            set
            {
                _customeCombo = value;
            }
        }


        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects

        private ProductSuppliment _productsupplimentProductSupplementID = null;
        [XmlIgnore]
        public ProductSuppliment ProductSupplimentByProductSupplementID
        {
            get {
                if (_productsupplimentProductSupplementID == null && this.ProductSupplementID != null)
                    _productsupplimentProductSupplementID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductSupplementID);
                return _productsupplimentProductSupplementID;
            }
        }

        private ProductSuppliment _productsupplimentSubProductSupplementID = null;
        [XmlIgnore]
        public ProductSuppliment ProductSupplimentBySubProductSupplementID
        {
            get {
                if (_productsupplimentSubProductSupplementID == null && this.SubProductSupplementID != null)
                    _productsupplimentSubProductSupplementID = ProductSuppliment.GetProductSupplimentByID((Int64)this.SubProductSupplementID);
                return _productsupplimentSubProductSupplementID;
            }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all InventoryCombo
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventoryCombo GetInventoryCombos()
        {
            return InventoryCombo.GetInventoryCombos("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all InventoryCombo
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventoryCombo GetInventoryCombos(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventoryCombo list_InventoryCombo = null;
            string key = "WMS_InventoryCombo_GetInventory_Combo_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_InventoryCombo = (ListInventoryCombo)data;
            }
            else
            {
                list_InventoryCombo = InventoryCombo.GetInventoryComboListFromInventoryComboDetailsList(SiteProvider.WMS.GetInventoryCombos(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_InventoryCombo);
            }
            return list_InventoryCombo;
        }

        /// <summary>
        /// Returns the total number of InventoryCombo
        /// </summary>
        public static int GetInventoryCombosCount()
        {
            int InventoryComboCount = 0;
            string key = "WMS_InventoryCombo_GetInventoryCombosCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryComboCount = (int)data;
            }
            else
            {
                InventoryComboCount = SiteProvider.WMS.GetInventoryCombosCount();
                BaseWMS.CacheData(key, InventoryComboCount);
            }
            return InventoryComboCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all InventoryCombo by ProductSupplementID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventoryCombo GetInventoryCombosProductSupplementID(Int64 productSupplimentID)
        {
            return InventoryCombo.GetInventoryCombosProductSupplementID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventoryCombo GetInventoryCombosProductSupplementID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventoryCombo list_vw_Inventory_Combo = null;

            string key = "WMS_InventoryComboGetInventoryCombosProductSupplementIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_vw_Inventory_Combo = (ListInventoryCombo)data;
            }
            else
            {
                list_vw_Inventory_Combo = InventoryCombo.GetInventoryComboListFromInventoryComboDetailsList(SiteProvider.WMS.GetInventoryCombosProductSupplementID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_vw_Inventory_Combo);
            }
            return list_vw_Inventory_Combo;
        }

        /// <summary>
        /// Returns the total number of InventoryCombo
        /// </summary>
        public static int GetInventoryCombosProductSupplementIDCount(Int64 productSupplimentID)
        {
            int InventoryComboCount = 0;
            string key = "WMS_InventoryComboGetInventoryCombosProductSupplementIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryComboCount = (int)data;
            }
            else
            {
                InventoryComboCount = SiteProvider.WMS.GetInventoryCombosProductSupplementIDCount(productSupplimentID);
                BaseWMS.CacheData(key, InventoryComboCount);
            }
            return InventoryComboCount;
        }

        /// <summary>
        ///  Returns a collection with all InventoryCombo by SubProductSupplementID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventoryCombo GetInventoryCombosSubProductSupplementID(Int64 productSupplimentID)
        {
            return InventoryCombo.GetInventoryCombosSubProductSupplementID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventoryCombo GetInventoryCombosSubProductSupplementID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventoryCombo list_vw_Inventory_Combo = null;

            string key = "WMS_InventoryComboGetInventoryCombosSubProductSupplementIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_vw_Inventory_Combo = (ListInventoryCombo)data;
            }
            else
            {
                list_vw_Inventory_Combo = InventoryCombo.GetInventoryComboListFromInventoryComboDetailsList(SiteProvider.WMS.GetInventoryCombosSubProductSupplementID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_vw_Inventory_Combo);
            }
            return list_vw_Inventory_Combo;
        }

        /// <summary>
        /// Returns the total number of InventoryCombo
        /// </summary>
        public static int GetInventoryCombosSubProductSupplementIDCount(Int64 productSupplimentID)
        {
            int InventoryComboCount = 0;
            string key = "WMS_InventoryComboGetInventoryCombosSubProductSupplementIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryComboCount = (int)data;
            }
            else
            {
                InventoryComboCount = SiteProvider.WMS.GetInventoryCombosSubProductSupplementIDCount(productSupplimentID);
                BaseWMS.CacheData(key, InventoryComboCount);
            }
            return InventoryComboCount;
        }
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of InventoryCombo filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static InventoryCombo GetInventoryComboByID(string prodCode, string subProdCode, Byte prodType)
        {
            InventoryCombo vw_Inventory_ComboByID = null;
            string key = "WMS_InventoryCombo_GetInventoryComboByID_" + prodCode.ToString() + "_" + subProdCode.ToString() + "_" + prodType.ToString();
       
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                vw_Inventory_ComboByID = (InventoryCombo)data;
            }
            else
            {
                vw_Inventory_ComboByID = InventoryCombo.GetInventoryComboFromInventoryComboDetails(SiteProvider.WMS.GetInventoryComboByID(prodCode, subProdCode, prodType));
                BaseWMS.CacheData(key, vw_Inventory_ComboByID);
            }
            return vw_Inventory_ComboByID;
        }
        
        
        /// <summary>
        /// Insert a InventoryCombo
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertInventoryCombo(string prodCode, string subProdCode, Byte prodType, decimal quantity, Int64? productSupplementID, Int64? subProductSupplementID, string prodName, string subProdName, int? availableQty, decimal? availableComboQty)
        {
            int ret = SiteProvider.WMS.InsertInventoryCombo(new InventoryComboDetails(
                prodCode,
                subProdCode,
                prodType,
                quantity,
                productSupplementID,
                subProductSupplementID,
                prodName,
                subProdName,
                availableQty,
                availableComboQty));

            BizObject.PurgeCacheItems("WMS_InventoryCombo");
            return ret;
        }
        
        /// <summary>
        /// Update a InventoryCombo
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateInventoryCombo(string prodCode, string subProdCode, Byte prodType, decimal quantity, Int64? productSupplementID, Int64? subProductSupplementID, string prodName, string subProdName, int? availableQty, decimal? availableComboQty)
        {
            return InventoryCombo.UpdateInventoryCombo(new InventoryCombo(
                prodCode,
                subProdCode,
                prodType,
                quantity,
                productSupplementID,
                subProductSupplementID,
                prodName,
                subProdName,
                availableQty,
                availableComboQty));
        }

        /// <summary>
        /// Update a InventoryCombo
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateInventoryCombo(InventoryCombo vw_Inventory_Combo)
        {
            bool ret = SiteProvider.WMS.UpdateInventoryCombo(new InventoryComboDetails(
                vw_Inventory_Combo.ProdCode,
                vw_Inventory_Combo.SubProdCode,
                vw_Inventory_Combo.ProdType,
                vw_Inventory_Combo.Quantity,
                vw_Inventory_Combo.ProductSupplementID,
                vw_Inventory_Combo.SubProductSupplementID,
                vw_Inventory_Combo.ProdName,
                vw_Inventory_Combo.SubProdName,
                vw_Inventory_Combo.AvailableQty,
                vw_Inventory_Combo.AvailableComboQty));

            BizObject.PurgeCacheItems("WMS_InventoryCombo");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a InventoryCombo
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteInventoryCombo(string prodCode, string subProdCode, Byte prodType)
        {
            bool ret = SiteProvider.WMS.DeleteInventoryCombo(prodCode, subProdCode, prodType);

            BizObject.PurgeCacheItems("WMS_InventoryCombo");
            return ret;
        }

        /// <summary>
        /// Returns a InventoryCombo object filled with the data taken from the input InventoryComboDetails
        /// </summary>
        private static InventoryCombo GetInventoryComboFromInventoryComboDetails(InventoryComboDetails vw_Inventory_Combo)
        {
            return vw_Inventory_Combo != null ? new InventoryCombo(
                vw_Inventory_Combo.ProdCode,
                vw_Inventory_Combo.SubProdCode,
                vw_Inventory_Combo.ProdType,
                vw_Inventory_Combo.Quantity,
                vw_Inventory_Combo.ProductSupplementID,
                vw_Inventory_Combo.SubProductSupplementID,
                vw_Inventory_Combo.ProdName,
                vw_Inventory_Combo.SubProdName,
                vw_Inventory_Combo.AvailableQty,
                vw_Inventory_Combo.AvailableComboQty) : null;
        }

        /// <summary>
        /// Returns a list of InventoryCombo objects filled with the data taken from the input list of InventoryComboDetails
        /// </summary>
        internal static ListInventoryCombo GetInventoryComboListFromInventoryComboDetailsList(InventoryComboDetails.ListInventoryComboDetails recordset)
        {
            ListInventoryCombo list_vw_Inventory_Combo = new ListInventoryCombo();
            recordset.ForEach(delegate(InventoryComboDetails record)
            {
                list_vw_Inventory_Combo.Add(InventoryCombo.GetInventoryComboFromInventoryComboDetails(record));
            });
            return list_vw_Inventory_Combo;
        }
        #endregion
    }
}