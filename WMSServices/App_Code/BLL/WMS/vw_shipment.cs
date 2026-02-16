//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Thursday March 12, 2009  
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
    public partial class Shipment : BaseWMS
    {
        #region ListShipment custom collection
        public partial class ListShipment : List<Shipment>
        {
            public ListShipment () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Shipment> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Shipment() 
        {
        }

        public Shipment(decimal shipNo, string orderNum, string receiptNum, DateTime? orderDate, int? week, int? year, string recipientName, string contactNo, string contactNo_Home, string contactNo_Mobile, string contactNo_Office, string addr1, string zipCode, string addr2, string city, string state, decimal logNo, DateTime? transDate, string userID, string statusDesc, string countryName, string description)
        {
            this.ShipNo = shipNo;
            this.OrderNum = orderNum;
            this.ReceiptNum = receiptNum;
            this.OrderDate = orderDate;
            this.Week = week;
            this.Year = year;
            this.RecipientName = recipientName;
            this.ContactNo = contactNo;
            this.ContactNoHome = contactNo_Home;
            this.ContactNoMobile = contactNo_Mobile;
            this.ContactNoOffice = contactNo_Office;
            this.Addr1 = addr1;
            this.ZipCode = zipCode;
            this.Addr2 = addr2;
            this.City = city;
            this.State = state;
            this.LogNo = logNo;
            this.TransDate = transDate;
            this.UserID = userID;
            this.StatusDesc = statusDesc;
            this.CountryName = countryName;
            this.Description = description;
        }

        public Shipment Clone() 
        { 
            Shipment newShipment = new Shipment(
                this.ShipNo,
                this.OrderNum,
                this.ReceiptNum,
                this.OrderDate,
                this.Week,
                this.Year,
                this.RecipientName,
                this.ContactNo,
                this.ContactNoHome,
                this.ContactNoMobile,
                this.ContactNoOffice,
                this.Addr1,
                this.ZipCode,
                this.Addr2,
                this.City,
                this.State,
                this.LogNo,
                this.TransDate,
                this.UserID,
                this.StatusDesc,
                this.CountryName,
                this.Description);
            return newShipment;
        }
        #endregion

        #region properties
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

        private string _orderNum;
        public string OrderNum
        {
            get 
            { 
                return _orderNum;
            }
            set 
            { 
                if (value != null && value.Length > 20)
                    throw new ArgumentOutOfRangeException("Invalid value for OrderNum", value, value.ToString());
                _orderNum = value; 
            }
        }

        private string _receiptNum;
        public string ReceiptNum
        {
            get 
            { 
                return _receiptNum;
            }
            set 
            { 
                if (value != null && value.Length > 10)
                    throw new ArgumentOutOfRangeException("Invalid value for ReceiptNum", value, value.ToString());
                _receiptNum = value; 
            }
        }

        private DateTime? _orderDate;
        public DateTime? OrderDate
        {
            get 
            { 
                return _orderDate;
            }
            set 
            { 
                _orderDate = value; 
            }
        }

        private int? _week;
        public int? Week
        {
            get 
            { 
                return _week;
            }
            set 
            { 
                _week = value; 
            }
        }

        private int? _year;
        public int? Year
        {
            get 
            { 
                return _year;
            }
            set 
            { 
                _year = value; 
            }
        }

        private string _recipientName;
        public string RecipientName
        {
            get 
            { 
                return _recipientName;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for RecipientName", value, value.ToString());
                _recipientName = value; 
            }
        }

        private string _contactNo;
        public string ContactNo
        {
            get 
            { 
                return _contactNo;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for ContactNo", value, value.ToString());
                _contactNo = value; 
            }
        }

        private string _contactNo_Home;
        public string ContactNoHome
        {
            get 
            { 
                return _contactNo_Home;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for ContactNoHome", value, value.ToString());
                _contactNo_Home = value; 
            }
        }

        private string _contactNo_Mobile;
        public string ContactNoMobile
        {
            get 
            { 
                return _contactNo_Mobile;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for ContactNoMobile", value, value.ToString());
                _contactNo_Mobile = value; 
            }
        }

        private string _contactNo_Office;
        public string ContactNoOffice
        {
            get 
            { 
                return _contactNo_Office;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for ContactNoOffice", value, value.ToString());
                _contactNo_Office = value; 
            }
        }

        private string _addr1;
        public string Addr1
        {
            get 
            { 
                return _addr1;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for Addr1", value, value.ToString());
                _addr1 = value; 
            }
        }

        private string _zipCode;
        public string ZipCode
        {
            get 
            { 
                return _zipCode;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for ZipCode", value, value.ToString());
                _zipCode = value; 
            }
        }

        private string _addr2;
        public string Addr2
        {
            get 
            { 
                return _addr2;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for Addr2", value, value.ToString());
                _addr2 = value; 
            }
        }

        private string _city;
        public string City
        {
            get 
            { 
                return _city;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for City", value, value.ToString());
                _city = value; 
            }
        }

        private string _state;
        public string State
        {
            get 
            { 
                return _state;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for State", value, value.ToString());
                _state = value; 
            }
        }

        private decimal _logNo;
        public decimal LogNo
        {
            get 
            { 
                return _logNo;
            }
            set 
            { 
                _logNo = value; 
            }
        }

        private DateTime? _transDate;
        public DateTime? TransDate
        {
            get 
            { 
                return _transDate;
            }
            set 
            { 
                _transDate = value; 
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
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for UserID", value, value.ToString());
                _userID = value; 
            }
        }

        private string _statusDesc;
        public string StatusDesc
        {
            get 
            { 
                return _statusDesc;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for StatusDesc", value, value.ToString());
                _statusDesc = value; 
            }
        }

        private string _countryName;
        public string CountryName
        {
            get 
            { 
                return _countryName;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for CountryName", value, value.ToString());
                _countryName = value; 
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
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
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
        /// Returns a collection with all Shipment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListShipment GetShipments()
        {
            return Shipment.GetShipments("", 0, BizObject.MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all Shipment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListShipment GetShipmentsSearch(decimal? ShipNo, string OrderNum, string ReceiptNum, DateTime? OrderDate1, DateTime? OrderDate2)
        {
            ListShipment list_Shipment = null;
            list_Shipment = Shipment.GetShipmentListFromShipmentDetailsList(SiteProvider.WMS.GetShipmentsSearch(ShipNo, OrderNum, ReceiptNum, OrderDate1, OrderDate2));
              
            return list_Shipment;
        }

        /// <summary>
        /// Returns a Shipment Statistics.. like Total Ship to TCO Yeaterday, Last week, Last Month and Last Year
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListShipment GetShipmentStats(DateTime date, string Description)
        {
            ListShipment list_Shipment = null;
            list_Shipment = Shipment.GetShipmentListFromShipmentDetailsList(SiteProvider.WMS.GetShipmentStats(date, Description));
              
            return list_Shipment;
        }

        

        /// <summary>
        /// Returns a collection with all Shipment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListShipment GetShipments(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListShipment list_Shipment = null;
            string key = "WMS_Shipment_Getshipments_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Shipment = (ListShipment)data;
            }
            else
            {
                list_Shipment = Shipment.GetShipmentListFromShipmentDetailsList(SiteProvider.WMS.GetShipments(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                //BaseWMS.CacheData(key, list_Shipment);
            }
            return list_Shipment;
        }

        /// <summary>
        /// Returns the total number of Shipment
        /// </summary>
        public static int GetShipmentsCount()
        {
            int ShipmentCount = 0;
            string key = "WMS_Shipment_GetShipmentsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ShipmentCount = (int)data;
            }
            else
            {
                ShipmentCount = SiteProvider.WMS.GetShipmentsCount();
                //BaseWMS.CacheData(key, ShipmentCount);
            }
            return ShipmentCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of Shipment filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListShipment GetShipmentByID(decimal shipNo)
        {
            Shipment.ListShipment vw_shipmentByID = null;
            string key = "WMS_Shipment_GetShipmentByID_" + shipNo.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                vw_shipmentByID = (Shipment.ListShipment)data;
            }
            else
            {
                vw_shipmentByID = Shipment.GetShipmentListFromShipmentDetailsList(SiteProvider.WMS.GetShipmentByID(shipNo));
                //BaseWMS.CacheData(key, vw_shipmentByID);
            }
            return vw_shipmentByID;
        }
        
        
        /// <summary>
        /// Insert a Shipment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertShipment(decimal shipNo, string orderNum, string receiptNum, DateTime? orderDate, int? week, int? year, string recipientName, string contactNo, string contactNoHome, string contactNoMobile, string contactNoOffice, string addr1, string zipCode, string addr2, string city, string state, decimal logNo, DateTime? transDate, string userID, string statusDesc, string countryName, string description)
        {
            int ret = SiteProvider.WMS.InsertShipment(new ShipmentDetails(
                shipNo,
                orderNum,
                receiptNum,
                orderDate,
                week,
                year,
                recipientName,
                contactNo,
                contactNoHome,
                contactNoMobile,
                contactNoOffice,
                addr1,
                zipCode,
                addr2,
                city,
                state,
                logNo,
                transDate,
                userID,
                statusDesc,
                countryName,
                description));

            BizObject.PurgeCacheItems("WMS_Shipment");
            return ret;
        }
        
        /// <summary>
        /// Update a Shipment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateShipment(decimal shipNo, string orderNum, string receiptNum, DateTime? orderDate, int? week, int? year, string recipientName, string contactNo, string contactNoHome, string contactNoMobile, string contactNoOffice, string addr1, string zipCode, string addr2, string city, string state, decimal logNo, DateTime? transDate, string userID, string statusDesc, string countryName, string description)
        {
            return Shipment.UpdateShipment(new Shipment(
                shipNo,
                orderNum,
                receiptNum,
                orderDate,
                week,
                year,
                recipientName,
                contactNo,
                contactNoHome,
                contactNoMobile,
                contactNoOffice,
                addr1,
                zipCode,
                addr2,
                city,
                state,
                logNo,
                transDate,
                userID,
                statusDesc,
                countryName,
                description));
        }

        /// <summary>
        /// Update a Shipment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateShipment(Shipment vw_shipment)
        {
            bool ret = SiteProvider.WMS.UpdateShipment(new ShipmentDetails(
                vw_shipment.ShipNo,
                vw_shipment.OrderNum,
                vw_shipment.ReceiptNum,
                vw_shipment.OrderDate,
                vw_shipment.Week,
                vw_shipment.Year,
                vw_shipment.RecipientName,
                vw_shipment.ContactNo,
                vw_shipment.ContactNoHome,
                vw_shipment.ContactNoMobile,
                vw_shipment.ContactNoOffice,
                vw_shipment.Addr1,
                vw_shipment.ZipCode,
                vw_shipment.Addr2,
                vw_shipment.City,
                vw_shipment.State,
                vw_shipment.LogNo,
                vw_shipment.TransDate,
                vw_shipment.UserID,
                vw_shipment.StatusDesc,
                vw_shipment.CountryName,
                vw_shipment.Description));

            BizObject.PurgeCacheItems("WMS_Shipment");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a Shipment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteShipment(decimal shipNo)
        {
            bool ret = SiteProvider.WMS.DeleteShipment(shipNo);

            BizObject.PurgeCacheItems("WMS_Shipment");
            return ret;
        }

        /// <summary>
        /// Returns a Shipment object filled with the data taken from the input ShipmentDetails
        /// </summary>
        private static Shipment GetShipmentFromShipmentDetails(ShipmentDetails vw_shipment)
        {
            return vw_shipment != null ? new Shipment(
                vw_shipment.ShipNo,
                vw_shipment.OrderNum,
                vw_shipment.ReceiptNum,
                vw_shipment.OrderDate,
                vw_shipment.Week,
                vw_shipment.Year,
                vw_shipment.RecipientName,
                vw_shipment.ContactNo,
                vw_shipment.ContactNoHome,
                vw_shipment.ContactNoMobile,
                vw_shipment.ContactNoOffice,
                vw_shipment.Addr1,
                vw_shipment.ZipCode,
                vw_shipment.Addr2,
                vw_shipment.City,
                vw_shipment.State,
                vw_shipment.LogNo,
                vw_shipment.TransDate,
                vw_shipment.UserID,
                vw_shipment.StatusDesc,
                vw_shipment.CountryName,
                vw_shipment.Description) : null;
        }

        /// <summary>
        /// Returns a list of Shipment objects filled with the data taken from the input list of ShipmentDetails
        /// </summary>
        internal static ListShipment GetShipmentListFromShipmentDetailsList(ShipmentDetails.ListShipmentDetails recordset)
        {
            ListShipment list_vw_shipment = new ListShipment();
            recordset.ForEach(delegate(ShipmentDetails record)
            {
                list_vw_shipment.Add(Shipment.GetShipmentFromShipmentDetails(record));
            });
            return list_vw_shipment;
        }
        #endregion
    }
}