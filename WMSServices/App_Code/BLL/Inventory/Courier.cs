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
    public partial class Courier : BaseInventory
    {
        #region ListCourier custom collection
        public partial class ListCourier : List<Courier>
        {
            public ListCourier () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Courier> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Courier() 
        {
            this.OrderHeaders = new BLL.WMS.OrderHeader.ListOrderHeader();
        }

        public Courier(string iD, string isValid, string fullname, string trackURL, bool? autoAWB, bool needAWB, decimal? subCharge, decimal? markUp, Byte showCountryCode)
        {
            this.ID = iD;
            this.IsValid = isValid;
            this.Fullname = fullname;
            this.TrackURL = trackURL;
            this.AutoAWB = autoAWB;
            this.NeedAWB = needAWB;
            this.SubCharge = subCharge;
            this.MarkUp = markUp;
            this.ShowCountryCode = showCountryCode;
        }

        public Courier Clone() 
        { 
            Courier newCourier = new Courier(
                this.ID,
                this.IsValid,
                this.Fullname,
                this.TrackURL,
                this.AutoAWB,
                this.NeedAWB,
                this.SubCharge,
                this.MarkUp,
                this.ShowCountryCode);
            newCourier.OrderHeaders = this.OrderHeaders;
            return newCourier;
        }
        #endregion

        #region properties
        private string _iD;
        public string ID
        {
            get 
            { 
                return _iD;
            }
            set 
            { 
                if (value != null && value.Length > 3)
                    throw new ArgumentOutOfRangeException("Invalid value for ID", value, value.ToString());
                _iD = value; 
            }
        }

        private string _isValid;
        public string IsValid
        {
            get 
            { 
                return _isValid;
            }
            set 
            { 
                if (value != null && value.Length > 10)
                    throw new ArgumentOutOfRangeException("Invalid value for IsValid", value, value.ToString());
                _isValid = value; 
            }
        }

        private string _fullname;
        public string Fullname
        {
            get 
            { 
                return _fullname;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for Fullname", value, value.ToString());
                _fullname = value; 
            }
        }

        private string _trackURL;
        public string TrackURL
        {
            get 
            { 
                return _trackURL;
            }
            set 
            { 
                if (value != null && value.Length > 1000)
                    throw new ArgumentOutOfRangeException("Invalid value for TrackURL", value, value.ToString());
                _trackURL = value; 
            }
        }

        private bool? _autoAWB;
        public bool? AutoAWB
        {
            get 
            { 
                return _autoAWB;
            }
            set 
            { 
                _autoAWB = value; 
            }
        }

        private bool _needAWB;
        public bool NeedAWB
        {
            get 
            { 
                return _needAWB;
            }
            set 
            { 
                _needAWB = value; 
            }
        }

        private decimal? _subCharge;
        public decimal? SubCharge
        {
            get 
            { 
                return _subCharge;
            }
            set 
            { 
                _subCharge = value; 
            }
        }

        private decimal? _markUp;
        public decimal? MarkUp
        {
            get 
            { 
                return _markUp;
            }
            set 
            { 
                _markUp = value; 
            }
        }

        private Byte _showCountryCode;
        public Byte ShowCountryCode
        {
            get 
            { 
                return _showCountryCode;
            }
            set 
            { 
                _showCountryCode = value; 
            }
        }

        public string DefaultLookUpText
        {
            get { return this.Fullname; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.OrderHeader.ListOrderHeader OrderHeaders { get; set; }
        #endregion

        #region parent objects
        #endregion

        #region child collections

        private BLL.WMS.OrderHeader.ListOrderHeader _orderheadersCourierID = null;
        [XmlIgnore]
        public BLL.WMS.OrderHeader.ListOrderHeader OrderHeadersByCourierID
        {
            get
            {
                if (_orderheadersCourierID == null)
                    _orderheadersCourierID = BLL.WMS.OrderHeader.GetOrderHeadersCourierID(this.ID);
                return _orderheadersCourierID;
            }
        }
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all Courier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListCourier GetCouriers()
        {
            return Courier.GetCouriers("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Courier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListCourier GetCouriers(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListCourier list_Courier = null;
            string key = "Inventory_Courier_GetCourier_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_Courier = (ListCourier)data;
            }
            else
            {
                list_Courier = Courier.GetCourierListFromCourierDetailsList(SiteProvider.Inventory.GetCouriers(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_Courier);
            }
            return list_Courier;
        }

        /// <summary>
        /// Returns the total number of Courier
        /// </summary>
        public static int GetCouriersCount()
        {
            int CourierCount = 0;
            string key = "Inventory_Courier_GetCouriersCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                CourierCount = (int)data;
            }
            else
            {
                CourierCount = SiteProvider.Inventory.GetCouriersCount();
                BaseInventory.CacheData(key, CourierCount);
            }
            return CourierCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of Courier filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Courier GetCourierByID(string iD)
        {
            Courier courierByID = null;
            string key = "Inventory_Courier_GetCourierByID_" + iD.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                courierByID = (Courier)data;
            }
            else
            {
                courierByID = Courier.GetCourierFromCourierDetails(SiteProvider.Inventory.GetCourierByID(iD));
                BaseInventory.CacheData(key, courierByID);
            }
            return courierByID;
        }
        
        
        /// <summary>
        /// Insert a Courier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCourier(string iD, string isValid, string fullname, string trackURL, bool? autoAWB, bool needAWB, decimal? subCharge, decimal? markUp, Byte showCountryCode)
        {
            int ret = SiteProvider.Inventory.InsertCourier(new CourierDetails(
                iD,
                isValid,
                fullname,
                trackURL,
                autoAWB,
                needAWB,
                subCharge,
                markUp,
                showCountryCode));

            BizObject.PurgeCacheItems("Inventory_Courier");
            return ret;
        }
        
        /// <summary>
        /// Update a Courier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateCourier(string iD, string isValid, string fullname, string trackURL, bool? autoAWB, bool needAWB, decimal? subCharge, decimal? markUp, Byte showCountryCode)
        {
            return Courier.UpdateCourier(new Courier(
                iD,
                isValid,
                fullname,
                trackURL,
                autoAWB,
                needAWB,
                subCharge,
                markUp,
                showCountryCode));
        }

        /// <summary>
        /// Update a Courier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateCourier(Courier courier)
        {
            bool ret = SiteProvider.Inventory.UpdateCourier(new CourierDetails(
                courier.ID,
                courier.IsValid,
                courier.Fullname,
                courier.TrackURL,
                courier.AutoAWB,
                courier.NeedAWB,
                courier.SubCharge,
                courier.MarkUp,
                courier.ShowCountryCode));

            BizObject.PurgeCacheItems("Inventory_Courier");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a Courier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteCourier(string iD)
        {
            bool ret = SiteProvider.Inventory.DeleteCourier(iD);

            BizObject.PurgeCacheItems("Inventory_Courier");
            return ret;
        }

        /// <summary>
        /// Returns a Courier object filled with the data taken from the input CourierDetails
        /// </summary>
        private static Courier GetCourierFromCourierDetails(CourierDetails courier)
        {
            return courier != null ? new Courier(
                courier.ID,
                courier.IsValid,
                courier.Fullname,
                courier.TrackURL,
                courier.AutoAWB,
                courier.NeedAWB,
                courier.SubCharge,
                courier.MarkUp,
                courier.ShowCountryCode) : null;
        }

        /// <summary>
        /// Returns a list of Courier objects filled with the data taken from the input list of CourierDetails
        /// </summary>
        internal static ListCourier GetCourierListFromCourierDetailsList(CourierDetails.ListCourierDetails recordset)
        {
            ListCourier list_courier = new ListCourier();
            recordset.ForEach(delegate(CourierDetails record)
            {
                list_courier.Add(Courier.GetCourierFromCourierDetails(record));
            });
            return list_courier;
        }
        #endregion
    }
}