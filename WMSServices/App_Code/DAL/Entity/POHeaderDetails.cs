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
    internal partial class POHeaderDetails : DataAccess
    {
        #region ListPOHeaderDetails custom collection
        public partial class ListPOHeaderDetails : List<POHeaderDetails>
        {
            public ListPOHeaderDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<POHeaderDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public POHeaderDetails() { }

        public POHeaderDetails(decimal pONo, string supplierID, int masterLotNo, DateTime pODate, Byte pOPriority, string currency, double exRate, string userID, DateTime createDate, string refNo, DateTime? deliveryDate, int warehouseid)
        {
            this.PONo = pONo;
            this.SupplierID = supplierID;
            this.MasterLotNo = masterLotNo;
            this.PODate = pODate;
            this.POPriority = pOPriority;
            this.Currency = currency;
            this.ExRate = exRate;
            this.UserID = userID;
            this.CreateDate = createDate;
            this.RefNo = refNo;
            this.DeliveryDate = deliveryDate;
            this.Warehouseid = warehouseid;
        }
        #endregion
        
        #region properties
        private decimal _pONo;
        public decimal PONo
        {
            get { return _pONo; }
            set { _pONo = value; }
        }

        private string _supplierID;
        public string SupplierID
        {
            get { return _supplierID; }
            set { _supplierID = value; }
        }

        private int _masterLotNo;
        public int MasterLotNo
        {
            get { return _masterLotNo; }
            set { _masterLotNo = value; }
        }

        private DateTime _pODate;
        public DateTime PODate
        {
            get { return _pODate; }
            set { _pODate = value; }
        }

        private Byte _pOPriority;
        public Byte POPriority
        {
            get { return _pOPriority; }
            set { _pOPriority = value; }
        }

        private string _currency;
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }

        private double _exRate;
        public double ExRate
        {
            get { return _exRate; }
            set { _exRate = value; }
        }

        private string _userID;
        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private DateTime _createDate;
        public DateTime CreateDate
        {
            get { return _createDate; }
            set { _createDate = value; }
        }

        private string _refNo;
        public string RefNo
        {
            get { return _refNo; }
            set { _refNo = value; }
        }

        private DateTime? _deliveryDate;
        public DateTime? DeliveryDate
        {
            get { return _deliveryDate; }
            set { _deliveryDate = value; }
        }

        private int _warehouseid;
        public int Warehouseid
        {
            get { return _warehouseid; }
            set { _warehouseid = value; }
        }  
        # endregion    
    }
}