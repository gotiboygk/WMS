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
    public partial class AWB : BaseInventory
    {
        #region ListAWB custom collection
        public partial class ListAWB : List<AWB>
        {
            public ListAWB () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<AWB> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public AWB() 
        {
        }

        public AWB(Int64 shipID, decimal shipNo, string aWB, string courierID, decimal? amount, string courier)
        {
            this.ShipID = shipID;
            this.ShipNo = shipNo;
            this.AWBProperty = aWB;
            this.CourierID = courierID;
            this.Amount = amount;
            this.Courier = courier;
        }

        public AWB Clone() 
        { 
            AWB newAWB = new AWB(
                this.ShipID,
                this.ShipNo,
                this.AWBProperty,
                this.CourierID,
                this.Amount,
                this.Courier);
            return newAWB;
        }
        #endregion

        #region properties
        private Int64 _shipID;
        public Int64 ShipID
        {
            get 
            { 
                return _shipID;
            }
            set 
            { 
                _shipID = value; 
            }
        }

        private decimal _shipNo;
        public decimal ShipNo
        {
            get 
            { 
                return _shipNo;
            }
            set 
            { 
                _shipNo = value; 
            }
        }

        private string _aWB;
        public string AWBProperty
        {
            get 
            { 
                return _aWB;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for AWBProperty", value, value.ToString());
                _aWB = value; 
            }
        }

        private string _courierID;
        public string CourierID
        {
            get 
            { 
                return _courierID;
            }
            set 
            { 
                if (value != null && value.Length > 3)
                    throw new ArgumentOutOfRangeException("Invalid value for CourierID", value, value.ToString());
                _courierID = value; 
            }
        }

        private decimal? _amount;
        public decimal? Amount
        {
            get 
            { 
                return _amount;
            }
            set 
            { 
                _amount = value; 
            }
        }

        private string _courier;
        public string Courier
        {
            get 
            { 
                return _courier;
            }
            set 
            { 
                if (value != null && value.Length > 20)
                    throw new ArgumentOutOfRangeException("Invalid value for Courier", value, value.ToString());
                _courier = value; 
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
        /// Returns a collection with all AWB
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListAWB GetAWBs()
        {
            return AWB.GetAWBs("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all AWB
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListAWB GetAWBs(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListAWB list_AWB = null;
            string key = "Inventory_AWB_GetAWB_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_AWB = (ListAWB)data;
            }
            else
            {
                list_AWB = AWB.GetAWBListFromAWBDetailsList(SiteProvider.Inventory.GetAWBs(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_AWB);
            }
            return list_AWB;
        }

        /// <summary>
        /// Returns the total number of AWB
        /// </summary>
        public static int GetAWBsCount()
        {
            int AWBCount = 0;
            string key = "Inventory_AWB_GetAWBsCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                AWBCount = (int)data;
            }
            else
            {
                AWBCount = SiteProvider.Inventory.GetAWBsCount();
                BaseInventory.CacheData(key, AWBCount);
            }
            return AWBCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of AWB filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static AWB GetAWBByID(Int64 shipID, decimal shipNo, string aWBProperty, string courierID)
        {
            AWB aWBByID = null;
            string key = "Inventory_AWB_GetAWBByID_" + shipID.ToString() + "_" + shipNo.ToString() + "_" + aWBProperty.ToString() + "_" + courierID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                aWBByID = (AWB)data;
            }
            else
            {
                aWBByID = AWB.GetAWBFromAWBDetails(SiteProvider.Inventory.GetAWBByID(shipID, shipNo, aWBProperty, courierID));
                BaseInventory.CacheData(key, aWBByID);
            }
            return aWBByID;
        }
        
        
        /// <summary>
        /// Insert a AWB
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertAWB(Int64 shipID, decimal shipNo, string aWBProperty, string courierID, decimal? amount, string courier)
        {
            int ret = SiteProvider.Inventory.InsertAWB(new AWBDetails(
                shipID,
                shipNo,
                aWBProperty,
                courierID,
                amount,
                courier));

            BizObject.PurgeCacheItems("Inventory_AWB");
            return ret;
        }
        
        /// <summary>
        /// Update a AWB
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateAWB(Int64 shipID, decimal shipNo, string aWBProperty, string courierID, decimal? amount, string courier)
        {
            return AWB.UpdateAWB(new AWB(
                shipID,
                shipNo,
                aWBProperty,
                courierID,
                amount,
                courier));
        }

        /// <summary>
        /// Update a AWB
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateAWB(AWB aWB)
        {
            bool ret = SiteProvider.Inventory.UpdateAWB(new AWBDetails(
                aWB.ShipID,
                aWB.ShipNo,
                aWB.AWBProperty,
                aWB.CourierID,
                aWB.Amount,
                aWB.Courier));

            BizObject.PurgeCacheItems("Inventory_AWB");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a AWB
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteAWB(Int64 shipID, decimal shipNo, string aWBProperty, string courierID)
        {
            bool ret = SiteProvider.Inventory.DeleteAWB(shipID, shipNo, aWBProperty, courierID);

            BizObject.PurgeCacheItems("Inventory_AWB");
            return ret;
        }

        /// <summary>
        /// Returns a AWB object filled with the data taken from the input AWBDetails
        /// </summary>
        private static AWB GetAWBFromAWBDetails(AWBDetails aWB)
        {
            return aWB != null ? new AWB(
                aWB.ShipID,
                aWB.ShipNo,
                aWB.AWBProperty,
                aWB.CourierID,
                aWB.Amount,
                aWB.Courier) : null;
        }

        /// <summary>
        /// Returns a list of AWB objects filled with the data taken from the input list of AWBDetails
        /// </summary>
        internal static ListAWB GetAWBListFromAWBDetailsList(AWBDetails.ListAWBDetails recordset)
        {
            ListAWB list_aWB = new ListAWB();
            recordset.ForEach(delegate(AWBDetails record)
            {
                list_aWB.Add(AWB.GetAWBFromAWBDetails(record));
            });
            return list_aWB;
        }
        #endregion
    }
}