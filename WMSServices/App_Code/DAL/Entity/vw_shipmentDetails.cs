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
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class ShipmentDetails : DataAccess
    {
        #region ListShipmentDetails custom collection
        public partial class ListShipmentDetails : List<ShipmentDetails>
        {
            public ListShipmentDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ShipmentDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ShipmentDetails() { }

        public ShipmentDetails(decimal shipNo, string orderNum, string receiptNum, DateTime? orderDate, int? week, int? year, string recipientName, string contactNo, string contactNo_Home, string contactNo_Mobile, string contactNo_Office, string addr1, string zipCode, string addr2, string city, string state, decimal logNo, DateTime? transDate, string userID, string statusDesc, string countryName, string description)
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
        #endregion
        
        #region properties
        private decimal _shipNo;
        public decimal ShipNo
        {
            get { return _shipNo; }
            set { _shipNo = value; }
        }

        private string _orderNum;
        public string OrderNum
        {
            get { return _orderNum; }
            set { _orderNum = value; }
        }

        private string _receiptNum;
        public string ReceiptNum
        {
            get { return _receiptNum; }
            set { _receiptNum = value; }
        }

        private DateTime? _orderDate;
        public DateTime? OrderDate
        {
            get { return _orderDate; }
            set { _orderDate = value; }
        }

        private int? _week;
        public int? Week
        {
            get { return _week; }
            set { _week = value; }
        }

        private int? _year;
        public int? Year
        {
            get { return _year; }
            set { _year = value; }
        }

        private string _recipientName;
        public string RecipientName
        {
            get { return _recipientName; }
            set { _recipientName = value; }
        }

        private string _contactNo;
        public string ContactNo
        {
            get { return _contactNo; }
            set { _contactNo = value; }
        }

        private string _contactNo_Home;
        public string ContactNoHome
        {
            get { return _contactNo_Home; }
            set { _contactNo_Home = value; }
        }

        private string _contactNo_Mobile;
        public string ContactNoMobile
        {
            get { return _contactNo_Mobile; }
            set { _contactNo_Mobile = value; }
        }

        private string _contactNo_Office;
        public string ContactNoOffice
        {
            get { return _contactNo_Office; }
            set { _contactNo_Office = value; }
        }

        private string _addr1;
        public string Addr1
        {
            get { return _addr1; }
            set { _addr1 = value; }
        }

        private string _zipCode;
        public string ZipCode
        {
            get { return _zipCode; }
            set { _zipCode = value; }
        }

        private string _addr2;
        public string Addr2
        {
            get { return _addr2; }
            set { _addr2 = value; }
        }

        private string _city;
        public string City
        {
            get { return _city; }
            set { _city = value; }
        }

        private string _state;
        public string State
        {
            get { return _state; }
            set { _state = value; }
        }

        private decimal _logNo;
        public decimal LogNo
        {
            get { return _logNo; }
            set { _logNo = value; }
        }

        private DateTime? _transDate;
        public DateTime? TransDate
        {
            get { return _transDate; }
            set { _transDate = value; }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private string _statusDesc;
        public string StatusDesc
        {
            get { return _statusDesc; }
            set { _statusDesc = value; }
        }

        private string _countryName;
        public string CountryName
        {
            get { return _countryName; }
            set { _countryName = value; }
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