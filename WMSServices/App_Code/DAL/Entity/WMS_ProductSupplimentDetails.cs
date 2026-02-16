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
    internal partial class ProductSupplimentDetails : DataAccess
    {
        #region ListProductSupplimentDetails custom collection
        public partial class ListProductSupplimentDetails : List<ProductSupplimentDetails>
        {
            public ListProductSupplimentDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProductSupplimentDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ProductSupplimentDetails() { }

        public ProductSupplimentDetails(Int64 productSupplimentID, string productID, string productDesc, int? categoryID, int? productTypeID, int? classID, byte[] productImage, int? uOM, decimal? height, decimal? width, decimal? length, decimal? height1, decimal? width1, decimal? length1, decimal? height2, decimal? width2, decimal? length2, decimal? height3, decimal? width3, decimal? length3, int? sUOM1, int? sUOM2, int? sUOM3, int? factor1, int? factor2, int? factor3, decimal? grossWeight, decimal? grossWeight1, decimal? grossWeight2, decimal? grossWeight3, decimal? price, string movementType, string attachment1, string attachment2, string countryOfOrigin, string barcode, string tariff, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5,int? bufferLevel, string chelanNo, bool? status, int? updatedBy, DateTime? updatedDate, int? cycleCountDays, DateTime? lastCountDate)
        {
            this.ProductSupplimentID = productSupplimentID;
            this.ProductID = productID;
            this.ProductDesc = productDesc;
            this.CategoryID = categoryID;
            this.ProductTypeID = productTypeID;
            this.ClassID = classID;
            this.ProductImage = productImage;
            this.UOM = uOM;
            this.Height = height;
            this.Width = width;
            this.Length = length;
            this.Height1 = height1;
            this.Width1 = width1;
            this.Length1 = length1;
            this.Height2 = height2;
            this.Width2 = width2;
            this.Length2 = length2;
            this.Height3 = height3;
            this.Width3= width3;
            this.Length3 = length3;
            this.SUOM1 = sUOM1;
            this.SUOM2 = sUOM2;
            this.SUOM3 = sUOM3;
            this.Factor1 = factor1;
            this.Factor2 = factor2;
            this.Factor3 = factor3;
            this.GrossWeight = grossWeight;
            this.GrossWeight1 = grossWeight1;
            this.GrossWeight2 = grossWeight2;
            this.GrossWeight3 = grossWeight3;
            this.Price = price;
            this.MovementType = movementType;
            this.Attachment1 = attachment1;
            this.Attachment2 = attachment2;
            this.CountryOfOrigin = countryOfOrigin;
            this.Barcode = barcode;
            this.Tariff = tariff;
            this.Price1 = price1;
            this.Price2 = price2;
            this.Price3 = price3;
            this.Price4 = price4;
            this.Price5 = price5;
            this.ChelanNo = chelanNo;
            this.BufferLevel = bufferLevel;
            this.Status = status;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.CycleCountDays = cycleCountDays;
            this.LastCountDate = lastCountDate;
        }
        #endregion
        
        #region properties
        private Int64 _productSupplimentID;
        public Int64 ProductSupplimentID
        {
            get { return _productSupplimentID; }
            set { _productSupplimentID = value; }
        }

        private string _productID;
        public string ProductID
        {
            get { return _productID; }
            set { _productID = value; }
        }

        private string _productDesc;
        public string ProductDesc
        {
            get { return _productDesc; }
            set { _productDesc = value; }
        }
        private int? _categoryID;
        public int? CategoryID
        {
            get { return _categoryID; }
            set { _categoryID = value; }
        }

        private int? _productTypeID;
        public int? ProductTypeID
        {
            get { return _productTypeID; }
            set { _productTypeID = value; }
        }

        private int? _classID;
        public int? ClassID
        {
            get { return _classID; }
            set { _classID = value; }
        }

        private byte[] _productImage;
        public byte[] ProductImage
        {
            get { return _productImage; }
            set { _productImage = value; }
        }

        private int? _uOM;
        public int? UOM
        {
            get { return _uOM; }
            set { _uOM = value; }
        }

        private decimal? _height;
        public decimal? Height
        {
            get { return _height; }
            set { _height = value; }
        }

        private decimal? _height1;
        public decimal? Height1
        {
            get { return _height1; }
            set { _height1 = value; }
        }

        private decimal? _height2;
        public decimal? Height2
        {
            get { return _height2; }
            set { _height2 = value; }
        }

        private decimal? _height3;
        public decimal? Height3
        {
            get { return _height3; }
            set { _height3 = value; }
        }

        private decimal? _width;
        public decimal? Width
        {
            get { return _width; }
            set { _width = value; }
        }

        private decimal? _width1;
        public decimal? Width1
        {
            get { return _width1; }
            set { _width1 = value; }
        }

        private decimal? _width2;
        public decimal? Width2
        {
            get { return _width2; }
            set { _width2 = value; }
        }

        private decimal? _width3;
        public decimal? Width3
        {
            get { return _width3; }
            set { _width3 = value; }
        }

        private decimal? _length;
        public decimal? Length
        {
            get { return _length; }
            set { _length = value; }
        }
        private decimal? _length1;
        public decimal? Length1
        {
            get { return _length1; }
            set { _length1 = value; }
        }
        private decimal? _length2;
        public decimal? Length2
        {
            get { return _length2; }
            set { _length2 = value; }
        }
        private decimal? _length3;
        public decimal? Length3
        {
            get { return _length3; }
            set { _length3 = value; }
        }

        private int? _sUOM1;
        public int? SUOM1
        {
            get { return _sUOM1; }
            set { _sUOM1 = value; }
        }

        private int? _sUOM2;
        public int? SUOM2
        {
            get { return _sUOM2; }
            set { _sUOM2 = value; }
        }

        private int? _sUOM3;
        public int? SUOM3
        {
            get { return _sUOM3; }
            set { _sUOM3 = value; }
        }

        private int? _factor1;
        public int? Factor1
        {
            get { return _factor1; }
            set { _factor1 = value; }
        }

        private int? _factor2;
        public int? Factor2
        {
            get { return _factor2; }
            set { _factor2 = value; }
        }

        private int? _factor3;
        public int? Factor3
        {
            get { return _factor3; }
            set { _factor3 = value; }
        }

        private decimal? _grossWeight;
        public decimal? GrossWeight
        {
            get { return _grossWeight; }
            set { _grossWeight = value; }
        }

        private decimal? _grossWeight1;
        public decimal? GrossWeight1
        {
            get { return _grossWeight1; }
            set { _grossWeight1 = value; }
        }

        private decimal? _grossWeight2;
        public decimal? GrossWeight2
        {
            get { return _grossWeight2; }
            set { _grossWeight2 = value; }
        }

        private decimal? _grossWeight3;
        public decimal? GrossWeight3
        {
            get { return _grossWeight3; }
            set { _grossWeight3 = value; }
        }

        private decimal? _price;
        public decimal? Price
        {
            get { return _price; }
            set { _price = value; }
        }

        private string _movementType;
        public string MovementType
        {
            get { return _movementType; }
            set { _movementType = value; }
        }

        private string _attachment1;
        public string Attachment1
        {
            get { return _attachment1; }
            set { _attachment1 = value; }
        }

        private string _attachment2;
        public string Attachment2
        {
            get { return _attachment2; }
            set { _attachment2 = value; }
        }

        private string  _countryOfOrigin;
        public string CountryOfOrigin
        {
            get { return _countryOfOrigin; }
            set { _countryOfOrigin = value; }
        }

        private string _barcode;
        public string Barcode
        {
            get { return _barcode; }
            set { _barcode = value; }
        }

        private string  _tariff;
        public string  Tariff
        {
            get { return _tariff; }
            set { _tariff = value; }
        }

        private decimal? _price1;
        public decimal? Price1
        {
            get { return _price1; }
            set { _price1 = value; }
        }

        private decimal? _price2;
        public decimal? Price2
        {
            get { return _price2; }
            set { _price2 = value; }
        }

        private decimal? _price3;
        public decimal? Price3
        {
            get { return _price3; }
            set { _price3 = value; }
        }

        private decimal? _price4;
        public decimal? Price4
        {
            get { return _price4; }
            set { _price4 = value; }
        }

        private decimal? _price5;
        public decimal? Price5
        {
            get { return _price5; }
            set { _price5 = value; }
        }


        private int? _bufferLevel;
        public int? BufferLevel
        {
            get { return _bufferLevel; }
            set { _bufferLevel = value; }
        }

        private string _chelanNo;
        public string ChelanNo
        {
            get { return _chelanNo; }
            set { _chelanNo = value; }
        }

        private bool? _status;
        public bool? Status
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

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }

        private int? _cycleCountDays;
        public int? CycleCountDays
        {
            get { return _cycleCountDays; }
            set { _cycleCountDays = value; }
        }

        private DateTime? _lastCountDate;
        public DateTime? LastCountDate
        {
            get { return _lastCountDate; }
            set { _lastCountDate = value; }
        }  

        # endregion    
    }
}