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
    public class ReturnList : BaseInventory
    {

        #region ReturnList custom collection
        public partial class ListReturn : List<ReturnList>
        {
            public ListReturn() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ReturnList> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        public ReturnList()
        {
            
        }

        public ReturnList(string shipNo, string irID, string tCEXT, string orderNum, int itemNo, string canNo, string pType, string year, string week,
            DateTime returnDate, string remark, string prodCode, string prodName, string countryName, string awb, string contactNo_Home, string contactNo_Mobile,
            string contactNo_Office, string recipientName, string email)
        {
            this.ShipNo = shipNo;
            this.IRID = irID;
            this.TCEXT = tCEXT;
            this.OrderNum = orderNum;
            this.CanNo = canNo;
            this.ItemNo = itemNo;
            this.PType = pType;
            this.Year = year;
            this.Week = week;
            this.ReturnDate = returnDate;
            this.Remark = Remark;
            this.ProdName = prodName;
            this.ProdCode = prodCode;
            this.CountryName = countryName;
            this.AWB = awb;
            this.ContactNo_Home = contactNo_Home;
            this.ContactNo_Mobile = contactNo_Mobile;
            this.ContactNo_Office = contactNo_Office;
            this.RecipientName = recipientName;
            this.Email = Email;
        }

        public ReturnList Clone()
        {
            ReturnList newReturnList = new ReturnList(
            this.ShipNo,
            this.IRID,
            this.TCEXT,
            this.OrderNum,
            this.ItemNo,
            this.CanNo,
            this.PType,
            this.Year,
            this.Week,
            this.ReturnDate,
            this.Remark,
            this.ProdName,
            this.ProdCode,
            this.CountryName,
            this.AWB,
            this.ContactNo_Home,
            this.ContactNo_Mobile,
            this.ContactNo_Office,
            this.RecipientName,
            this.Email);
            return newReturnList;
        }

        private string _shipNo;
        public string ShipNo
        {
            get { return _shipNo; }
            set { _shipNo = value;  }
        }

        private string _irID;
        public string IRID
        {
            get { return _irID; }
            set { _irID = value; }
        }

        private string _tCEXT;
        public string TCEXT
        {
            get { return _tCEXT; }
            set { _tCEXT = value; }
        }

        private string _orderNum;
        public string OrderNum
        {
            get { return _orderNum; }
            set { _orderNum = value; }
        }

        private int _itemNo;
        public int ItemNo
        {
            get { return _itemNo; }
            set { _itemNo = value; }
        }

        private string _canNo;
        public string CanNo
        {
            get { return _canNo; }
            set { _canNo = value; }
        }

        private string _pType;
        public string PType
        {
            get { return _pType; }
            set { _pType = value; }
        }

        private string _year;
        public string Year
        {
            get { return _year; }
            set { _year = value; }
        }

        private string _week;
        public string Week
        {
            get { return _week; }
            set { _week = value; }
        }

        private DateTime _returnDate;
        public DateTime ReturnDate
        {
            get { return _returnDate; }
            set { _returnDate = value; }
        }

        private string _remark;
        public string Remark
        {
            get { return _remark; }
            set { _remark = value; }
        }

        private string _prodCode;
        public string ProdCode
        {
            get { return _prodCode; }
            set { _prodCode = value; }
        }

        private string _prodName;
        public string ProdName
        {
            get { return _prodName; }
            set { _prodName = value; }
        }

        private string _countryName;
        public string CountryName
        {
            get { return _countryName; }
            set { _countryName = value; }
        }

        private string _awb;
        public string AWB
        {
            get { return _awb; }
            set { _awb = value; }
        }

        private string _contactNo_Home;
        public string ContactNo_Home
        {
            get { return _contactNo_Home; }
            set { _contactNo_Home = value; }
        }

        private string _contactNo_Mobile;
        public string ContactNo_Mobile
        {
            get { return _contactNo_Mobile; }
            set { _contactNo_Mobile = value; }
        }

        private string _contactNo_Office;
        public string ContactNo_Office
        {
            get { return _contactNo_Office; }
            set { _contactNo_Office = value; }
        }

        private string _recipientName;
        public string RecipientName
        {
            get { return _recipientName; }
            set { _recipientName = value; }
        }

        private string _email;
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        /// <summary>
        /// Returns a Product object filled with the data taken from the input ProductDetails
        /// </summary>
        private static ReturnList GetReturnListFromReturnListDetails(ReturnListDetails returnList)
        {
            return returnList != null ? new ReturnList(
            returnList.ShipNo,
            returnList.IRID,
            returnList.TCEXT,
            returnList.OrderNum,
            returnList.ItemNo,
            returnList.CanNo,
            returnList.PType,
            returnList.Year,
            returnList.Week,
            returnList.ReturnDate,
            returnList.Remark,
            returnList.ProdName,
            returnList.ProdCode,
            returnList.CountryName,
            returnList.AWB,
            returnList.ContactNo_Home,
            returnList.ContactNo_Mobile,
            returnList.ContactNo_Office,
            returnList.RecipientName,
            returnList.Email) : null;
        }


        /// <summary>
        /// Returns a collection with all Product
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListReturn GetRptReturnList()
        {
            return ReturnList.GetRptReturnList("", "", "", "", 0);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListReturn GetRptReturnList(string prodCode, string dayFr, string dayTo, string pType, int wareHouseId)
        {
            ListReturn list_Return = null;
            string key = "Inventory_ReturnList_GetRptReturnList_" + prodCode + "_" + dayFr + "_" + dayTo + "_" + pType + "_" + wareHouseId.ToString();

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_Return = (ListReturn)data;
            }
            else
            {
                list_Return = ReturnList.GetReturnListFromReturnDetailsList(SiteProvider.Inventory.GetRptReturnList(prodCode, dayFr, dayTo, pType, wareHouseId));
                BaseInventory.CacheData(key, list_Return);
            }
            return list_Return;
        }

        /// <summary>
        /// Returns a list of ReturnList objects filled with the data taken from the input list of ProductDetails
        /// </summary>
        internal static ListReturn GetReturnListFromReturnDetailsList(ReturnListDetails.ListReturnDetails recordset)
        {
            ListReturn list_return = new ListReturn();
            recordset.ForEach(delegate(ReturnListDetails record)
            {
                list_return.Add(ReturnList.GetReturnListFromReturnListDetails(record));
            });
            return list_return;
        }
    }
}
