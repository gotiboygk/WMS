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
    internal partial class OrderHeaderDetails : DataAccess
    {
        #region ListOrderHeaderDetails custom collection
        public partial class ListOrderHeaderDetails : List<OrderHeaderDetails>
        {
            public ListOrderHeaderDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<OrderHeaderDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public OrderHeaderDetails() { }

        public OrderHeaderDetails(Int64 orderHeaderID, string orderNo, string qNDBOrderNo, DateTime? orderDate, DateTime? shipmentDate, int? orderTypeID, string courierID, string customerReference, string documentReference, string externalReference, string forwardOrderRef, bool? isBOM, Int64? warehouseSupplimentID, Int64? parentID, Byte? status, int? updatedBy, DateTime? upatedDate, Int64? toWarehouseID, int? iSMCounter, string countryCode, string remarks, int? subOrderType, short? orderYear, short? orderWeek, decimal? PONo, string PODocType)
        {
            this.OrderHeaderID = orderHeaderID;
            this.OrderNo = orderNo;
            this.QNDBOrderNo = qNDBOrderNo;
            this.OrderDate = orderDate;
            this.ShipmentDate = shipmentDate;
            this.OrderTypeID = orderTypeID;
            this.CourierID = courierID;
            this.CustomerReference = customerReference;
            this.DocumentReference = documentReference;
            this.ExternalReference = externalReference;
            this.ForwardOrderRef = forwardOrderRef;
            this.IsBOM = isBOM;
            this.WarehouseSupplimentID = warehouseSupplimentID;
            this.ParentID = parentID;
            this.Status = status;
            this.UpdatedBy = updatedBy;
            this.UpatedDate = upatedDate;
            this.ToWarehouseID = toWarehouseID;
            this.ISMCounter = iSMCounter;
            this.CountryCode = countryCode;
            this.Remarks = remarks;
            this.SubOrderType = subOrderType;
            this.OrderYear = orderYear;
            this.OrderWeek = orderWeek;
            this.PONo = PONo;
            this.PODocType = PODocType;
            
        }
        #endregion
        
        #region properties
        private Int64 _orderHeaderID;
        public Int64 OrderHeaderID
        {
            get { return _orderHeaderID; }
            set { _orderHeaderID = value; }
        }

        private string _orderNo;
        public string OrderNo
        {
            get { return _orderNo; }
            set { _orderNo = value; }
        }

        private string _qNDBOrderNo;
        public string QNDBOrderNo
        {
            get { return _qNDBOrderNo; }
            set { _qNDBOrderNo = value; }
        }

        private DateTime? _orderDate;
        public DateTime? OrderDate
        {
            get { return _orderDate; }
            set { _orderDate = value; }
        }

        private DateTime? _shipmentDate;
        public DateTime? ShipmentDate
        {
            get { return _shipmentDate; }
            set { _shipmentDate = value; }
        }

        private int? _orderTypeID;
        public int? OrderTypeID
        {
            get { return _orderTypeID; }
            set { _orderTypeID = value; }
        }

        private string _courierID;
        public string CourierID
        {
            get { return _courierID; }
            set { _courierID = value; }
        }

        private string _customerReference;
        public string CustomerReference
        {
            get { return _customerReference; }
            set { _customerReference = value; }
        }

        private string _documentReference;
        public string DocumentReference
        {
            get { return _documentReference; }
            set { _documentReference = value; }
        }

        private string _externalReference;
        public string ExternalReference
        {
            get { return _externalReference; }
            set { _externalReference = value; }
        }

        private string _forwardOrderRef;
        public string ForwardOrderRef
        {
            get { return _forwardOrderRef; }
            set { _forwardOrderRef = value; }
        }

        private bool? _isBOM;
        public bool? IsBOM
        {
            get { return _isBOM; }
            set { _isBOM = value; }
        }

        private Int64? _warehouseSupplimentID;
        public Int64? WarehouseSupplimentID
        {
            get { return _warehouseSupplimentID; }
            set { _warehouseSupplimentID = value; }
        }

        private Int64? _parentID;
        public Int64? ParentID
        {
            get { return _parentID; }
            set { _parentID = value; }
        }

        private Byte? _status;
        public Byte? Status
        {
            get { return _status; }
            set { _status = value; }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get { return _updatedBy; }
            set { _updatedBy = value; }
        }

        private DateTime? _upatedDate;
        public DateTime? UpatedDate
        {
            get { return _upatedDate; }
            set { _upatedDate = value; }
        }

        private Int64? _toWarehouseID;
        public Int64? ToWarehouseID
        {
            get { return _toWarehouseID; }
            set { _toWarehouseID = value; }
        }

        private int? _iSMCounter;
        public int? ISMCounter
        {
            get { return _iSMCounter; }
            set { _iSMCounter = value; }
        }


        private string _countryCode;
        public string CountryCode
        {
            get { return _countryCode; }
            set { _countryCode = value; }
        }

        private string _remarks;
        public string Remarks
        {
            get { return _remarks; }
            set { _remarks = value; }
        }


        private int? _subOrderType;
        public int? SubOrderType
        {
            get { return _subOrderType; }
            set { _subOrderType = value; }
        }

        private short? _orderYear;
        public short? OrderYear
        {
            get { return _orderYear; }
            set { _orderYear = value; }
        }

        private short? _orderWeek;
        public short? OrderWeek
        {
            get { return _orderWeek; }
            set { _orderWeek = value; }
        }
        private decimal? _PONo;
        public decimal? PONo
        {
            get { return _PONo; }
            set { _PONo = value; }
        }

        private string _poDocType;
        public string PODocType
        {
            get { return _poDocType; }
            set { _poDocType = value; }
        }
        # endregion    
    }
}