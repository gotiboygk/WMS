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
    internal partial class WarehouseSupplimentDetails : DataAccess
    {
        #region ListWarehouseSupplimentDetails custom collection
        public partial class ListWarehouseSupplimentDetails : List<WarehouseSupplimentDetails>
        {
            public ListWarehouseSupplimentDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WarehouseSupplimentDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public WarehouseSupplimentDetails() { }

        public WarehouseSupplimentDetails(Int64 warehouseSupplID, int? warehouseID, string contactNo1, 
            string contactNo2, string fax, string email, string address, int? personIncharge,
            int? updatedBy, DateTime? updatedDate, string memo1, string memo2, string memo3, int? warehouseTypeID)
        {
            this.WarehouseSupplID = warehouseSupplID;
            this.WarehouseID = warehouseID;
            this.ContactNo1 = contactNo1;
            this.ContactNo2 = contactNo2;
            this.Fax = fax;
            this.Email = email;
            this.Address = address;
            this.PersonIncharge = personIncharge;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Memo1 = memo1;
            this.Memo2 = memo2;
            this.Memo3 = memo3;
            this.WarehouseTypeID = warehouseTypeID;
        }
        #endregion
        
        #region properties
        private Int64 _warehouseSupplID;
        public Int64 WarehouseSupplID
        {
            get { return _warehouseSupplID; }
            set { _warehouseSupplID = value; }
        }

        private int? _warehouseID;
        public int? WarehouseID
        {
            get { return _warehouseID; }
            set { _warehouseID = value; }
        }

        private string _contactNo1;
        public string ContactNo1
        {
            get { return _contactNo1; }
            set { _contactNo1 = value; }
        }

        private string _contactNo2;
        public string ContactNo2
        {
            get { return _contactNo2; }
            set { _contactNo2 = value; }
        }

        private string _fax;
        public string Fax
        {
            get { return _fax; }
            set { _fax = value; }
        }

        private string _email;
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        private string _address;
        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        private int? _personIncharge;
        public int? PersonIncharge
        {
            get { return _personIncharge; }
            set { _personIncharge = value; }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get { return _updatedBy; }
            set { _updatedBy = value; }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }

        private string _memo1;
        public string Memo1
        {
            get { return _memo1; }
            set { _memo1 = value; }
        }

        private string _memo2;
        public string Memo2
        {
            get { return _memo2; }
            set { _memo2 = value; }
        }

        private string _memo3;
        public string Memo3
        {
            get { return _memo3; }
            set { _memo3 = value; }
        }

        private int? _warehouseTypeID;
        public int? WarehouseTypeID
        {
            get { return _warehouseTypeID; }
            set { _warehouseTypeID = value; }
        }

      
        # endregion    
    }
}