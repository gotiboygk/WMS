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
    internal partial class AWBDetails : DataAccess
    {
        #region ListAWBDetails custom collection
        public partial class ListAWBDetails : List<AWBDetails>
        {
            public ListAWBDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<AWBDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public AWBDetails() { }

        public AWBDetails(Int64 shipID, decimal shipNo, string aWB, string courierID, decimal? amount, string courier)
        {
            this.ShipID = shipID;
            this.ShipNo = shipNo;
            this.AWBProperty = aWB;
            this.CourierID = courierID;
            this.Amount = amount;
            this.Courier = courier;
        }
        #endregion
        
        #region properties
        private Int64 _shipID;
        public Int64 ShipID
        {
            get { return _shipID; }
            set { _shipID = value; }
        }

        private decimal _shipNo;
        public decimal ShipNo
        {
            get { return _shipNo; }
            set { _shipNo = value; }
        }

        private string _aWB;
        public string AWBProperty
        {
            get { return _aWB; }
            set { _aWB = value; }
        }

        private string _courierID;
        public string CourierID
        {
            get { return _courierID; }
            set { _courierID = value; }
        }

        private decimal? _amount;
        public decimal? Amount
        {
            get { return _amount; }
            set { _amount = value; }
        }

        private string _courier;
        public string Courier
        {
            get { return _courier; }
            set { _courier = value; }
        }  
        # endregion    
    }
}