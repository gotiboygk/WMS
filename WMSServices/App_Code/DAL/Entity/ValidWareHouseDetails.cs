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
    internal partial class ValidWareHouseDetails : DataAccess
    {
        #region ListValidWareHouseDetails custom collection
        public partial class ListValidWareHouseDetails : List<ValidWareHouseDetails>
        {
            public ListValidWareHouseDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ValidWareHouseDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ValidWareHouseDetails() { }

        public ValidWareHouseDetails(int wareHouseID, string description, int? isActive, string countryId, int? isRepPickup, int? isAllowShip)
        {
            this.WareHouseID = wareHouseID;
            this.Description = description;
            this.IsActive = isActive;
            this.CountryId = countryId;
            this.IsRepPickup = isRepPickup;
            this.IsAllowShip = isAllowShip;
        }
        #endregion
        
        #region properties
        private int _wareHouseID;
        public int WareHouseID
        {
            get { return _wareHouseID; }
            set { _wareHouseID = value; }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        private int? _isActive;
        public int? IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        private string _countryId;
        public string CountryId
        {
            get { return _countryId; }
            set { _countryId = value; }
        }

        private int? _isRepPickup;
        public int? IsRepPickup
        {
            get { return _isRepPickup; }
            set { _isRepPickup = value; }
        }

        private int? _isAllowShip;
        public int? IsAllowShip
        {
            get { return _isAllowShip; }
            set { _isAllowShip = value; }
        }  
        # endregion    
    }
}