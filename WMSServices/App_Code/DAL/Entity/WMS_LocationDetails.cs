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
    internal partial class LocationDetails : DataAccess
    {
        #region ListLocationDetails custom collection
        public partial class ListLocationDetails : List<LocationDetails>
        {
            public ListLocationDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<LocationDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public LocationDetails() { }

        public LocationDetails(Int64 locationID, Int64? warehouseID, string zone, short? aisle, short? bay, short? level, int? capacity, int? units, decimal? height, decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength, string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate)
        {
            this.LocationID = locationID;
            this.WarehouseID = warehouseID;
            this.Zone = zone;
            this.Aisle = aisle;
            this.Bay = bay;
            this.Level = level;
            this.Capacity = capacity;
            this.Units = units;
            this.Height = height;
            this.Length = length;
            this.Width = width;
            this.LabelWidth = labelWidth;
            this.LabelHeight = labelHeight;
            this.LabelLength = labelLength;
            this.BayType = bayType;
            this.Barcode = barcode;
            this.Status = status;
            this.StorageTypeID = storageTypeID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public LocationDetails(Int64 locationID, Int64? warehouseID, string zone, short? aisle, short? bay, short? level, int? capacity, int? units, decimal? height, decimal? length, decimal? width, decimal? labelWidth, decimal? labelHeight, decimal? labelLength, string bayType, string barcode, string status, int? storageTypeID, int? updatedBy, DateTime? updatedDate, decimal actualSpace, decimal usedSpace)
        {
            this.LocationID = locationID;
            this.WarehouseID = warehouseID;
            this.Zone = zone;
            this.Aisle = aisle;
            this.Bay = bay;
            this.Level = level;
            this.Capacity = capacity;
            this.Units = units;
            this.Height = height;
            this.Length = length;
            this.Width = width;
            this.LabelWidth = labelWidth;
            this.LabelHeight = labelHeight;
            this.LabelLength = labelLength;
            this.BayType = bayType;
            this.Barcode = barcode;
            this.Status = status;
            this.StorageTypeID = storageTypeID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.UsedSpace = usedSpace;
            this.ActualSpace = actualSpace;
        }
        #endregion
        
        #region properties
        private Int64 _locationID;
        public Int64 LocationID
        {
            get { return _locationID; }
            set { _locationID = value; }
        }

        private Int64? _warehouseID;
        public Int64? WarehouseID
        {
            get { return _warehouseID; }
            set { _warehouseID = value; }
        }

        private string _zone;
        public string Zone
        {
            get { return _zone; }
            set { _zone = value; }
        }

        private short? _aisle;
        public short? Aisle
        {
            get { return _aisle; }
            set { _aisle = value; }
        }

        private short? _bay;
        public short? Bay
        {
            get { return _bay; }
            set { _bay = value; }
        }

        private short? _level;
        public short? Level
        {
            get { return _level; }
            set { _level = value; }
        }

        private int? _capacity;
        public int? Capacity
        {
            get { return _capacity; }
            set { _capacity = value; }
        }

        private int? _units;
        public int? Units
        {
            get { return _units; }
            set { _units = value; }
        }

        private decimal? _height;
        public decimal? Height
        {
            get { return _height; }
            set { _height = value; }
        }

        private decimal? _length;
        public decimal? Length
        {
            get { return _length; }
            set { _length = value; }
        }

        private decimal? _width;
        public decimal? Width
        {
            get { return _width; }
            set { _width = value; }
        }

        private decimal _actualSpace = -1;
        public decimal ActualSpace
        {
            get
            {
                //if (_actualSpace == -1)
                //{
                //    _actualSpace = 0;

                //    if (this.Height.HasValue && this.Width.HasValue && this.Length.HasValue)
                //        _actualSpace = Convert.ToDecimal(this.Height) * Convert.ToDecimal(this.Width) * Convert.ToDecimal(this.Length);
                //}

                return _actualSpace;
            }
            set
            {
                _actualSpace = value;
            }
        }

        private decimal _usedSpace = 0;
        public decimal UsedSpace
        {
            get { return _usedSpace; }
            set { _usedSpace = value; }
        }

        private decimal? _labelWidth;
        public decimal? LabelWidth
        {
            get { return _labelWidth; }
            set { _labelWidth = value; }
        }

        private decimal? _labelHeight;
        public decimal? LabelHeight
        {
            get { return _labelHeight; }
            set { _labelHeight = value; }
        }

        private decimal? _labelLength;
        public decimal? LabelLength
        {
            get { return _labelLength; }
            set { _labelLength = value; }
        }

        private string _bayType;
        public string BayType
        {
            get { return _bayType; }
            set { _bayType = value; }
        }

        private string _barcode;
        public string Barcode
        {
            get { return _barcode; }
            set { _barcode = value; }
        }

        private string _status;
        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        private int? _storageTypeID;
        public int? StorageTypeID
        {
            get { return _storageTypeID; }
            set { _storageTypeID = value; }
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
        # endregion    
    }
}