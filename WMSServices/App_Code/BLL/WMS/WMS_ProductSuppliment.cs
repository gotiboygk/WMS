//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;
using System.Data;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class ProductSuppliment : BaseWMS
    {
        #region ListProductSuppliment custom collection
        public partial class ListProductSuppliment : List<ProductSuppliment>
        {
            public ListProductSuppliment() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProductSuppliment> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public ProductSuppliment()
        {
            this.BOMs = new BLL.WMS.BOM.ListBOM();
            this.Inventories = new BLL.WMS.Inventory.ListInventory();
            this.OrderLines = new BLL.WMS.OrderLine.ListOrderLine();
            this.StockLevels = new BLL.WMS.StockLevel.ListStockLevel();
        }

        public ProductSuppliment(Int64 productSupplimentID, string productID, string productDesc, int? categoryID, int? productTypeID, int? classID, byte[] productImage, int? uOM, decimal? height, decimal? width, decimal? length, decimal? height1, decimal? width1, decimal? length1, decimal? height2, decimal? width2, decimal? length2, decimal? height3, decimal? width3, decimal? length3, int? sUOM1, int? sUOM2, int? sUOM3, int? factor1, int? factor2, int? factor3, decimal? grossWeight, decimal? grossWeight1, decimal? grossWeight2, decimal? grossWeight3, decimal? price, string movementType, string attachment1, string attachment2, string countryOfOrigin, string barcode, string tariff, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, int? bufferLevel, string chelanNo, bool? status, int? updatedBy, DateTime? updatedDate, int? cycleCountDays, DateTime? lastCountDate)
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
            this.SUOM1 = sUOM1;
            this.SUOM2 = sUOM2;
            this.SUOM3 = sUOM3;
            this.Factor1 = factor1;
            this.Factor2 = factor2;
            this.Factor3 = factor3;
            this.Height1 = height1;
            this.Width1 = width1;
            this.Length1 = length1;
            this.Height2 = height2;
            this.Width2 = width2;
            this.Length2 = length2;
            this.Height3 = height3;
            this.Width3 = width3;
            this.Length3 = length3;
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

        public ProductSuppliment Clone()
        {
            ProductSuppliment newProductSuppliment = new ProductSuppliment(
                this.ProductSupplimentID,
                this.ProductID,
                this.ProductDesc,
                this.CategoryID,
                this.ProductTypeID,
                this.ClassID,
                this.ProductImage,
                this.UOM,
                this.Height,
                this.Width,
                this.Length,
                this.Height1,
                this.Width1,
                this.Length1,
                this.Height2,
                this.Width2,
                this.Length2,
                this.Height3,
                this.Width3,
                this.Length3,
                this.SUOM1,
                this.SUOM2,
                this.SUOM3,
                this.Factor1,
                this.Factor2,
                this.Factor3,
                this.GrossWeight,
                this.GrossWeight1,
                this.GrossWeight2,
                this.GrossWeight3,
                this.Price,
                this.MovementType,
                this.Attachment1,
                this.Attachment2,
                this.CountryOfOrigin,
                this.Barcode,
                this.Tariff,
                this.Price1,
                this.Price2,
                this.Price3,
                this.Price4,
                this.Price5,
                this.BufferLevel,
                this.ChelanNo,
                this.Status,
                this.UpdatedBy,
                this.UpdatedDate,
                this.CycleCountDays,
                this.LastCountDate);
            newProductSuppliment.BOMs = this.BOMs;
            newProductSuppliment.Inventories = this.Inventories;
            newProductSuppliment.OrderLines = this.OrderLines;
            newProductSuppliment.StockLevels = this.StockLevels;
            return newProductSuppliment;
        }
        #endregion

        #region properties
        private Int64 _productSupplimentID;
        public Int64 ProductSupplimentID
        {
            get
            {
                return _productSupplimentID;
            }
            set
            {
                _productSupplimentID = value;
            }
        }

        private string _productID;
        public string ProductID
        {
            get
            {
                return _productID;
            }
            set
            {
                if (value != null && value.Length > 13)
                    throw new ArgumentOutOfRangeException("Invalid value for ProductID", value, value.ToString());
                _productID = value;
            }
        }

        private string _productDesc;
        public string ProductDesc
        {
            get
            {
                return _productDesc;
            }
            set
            {
                _productDesc = value;
            }
        }

        private int? _categoryID;
        public int? CategoryID
        {
            get
            {
                return _categoryID;
            }
            set
            {
                _categoryID = value;
            }
        }

        private int? _productTypeID;
        public int? ProductTypeID
        {
            get
            {
                return _productTypeID;
            }
            set
            {
                _productTypeID = value;
            }
        }

        private int? _classID;
        public int? ClassID
        {
            get
            {
                return _classID;
            }
            set
            {
                _classID = value;
            }
        }

        private byte[] _productImage;
        public byte[] ProductImage
        {
            get
            {
                //if (_productImage == null)
                //    _productImage = ProductSuppliment.GetProductImage(this.ProductSupplimentID);

                return _productImage;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for ProductImage", value, value.ToString());
                _productImage = value;
            }
        }

        private int? _uOM;
        public int? UOM
        {
            get
            {
                return _uOM;
            }
            set
            {
                _uOM = value;
            }
        }

        private decimal? _height;
        public decimal? Height
        {
            get
            {
                return _height;
            }
            set
            {
                _height = value;
            }
        }

        private decimal? _width;
        public decimal? Width
        {
            get
            {
                return _width;
            }
            set
            {
                _width = value;
            }
        }

        private decimal? _length;
        public decimal? Length
        {
            get
            {
                return _length;
            }
            set
            {
                _length = value;
            }
        }

        private int? _sUOM1;
        public int? SUOM1
        {
            get
            {
                return _sUOM1;
            }
            set
            {
                _sUOM1 = value;
            }
        }

        private int? _sUOM2;
        public int? SUOM2
        {
            get
            {
                return _sUOM2;
            }
            set
            {
                _sUOM2 = value;
            }
        }

        private int? _sUOM3;
        public int? SUOM3
        {
            get
            {
                return _sUOM3;
            }
            set
            {
                _sUOM3 = value;
            }
        }

        private int? _factor1;
        public int? Factor1
        {
            get
            {
                return _factor1;
            }
            set
            {
                _factor1 = value;
            }
        }

        private int? _factor2;
        public int? Factor2
        {
            get
            {
                return _factor2;
            }
            set
            {
                _factor2 = value;
            }
        }

        private int? _factor3;
        public int? Factor3
        {
            get
            {
                return _factor3;
            }
            set
            {
                _factor3 = value;
            }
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
            get
            {
                if (!_price.HasValue)
                    _price = 0m;
                return _price;
            }
            set { _price = value; }
        }

        private string _movementType;
        public string MovementType
        {
            get { return _movementType; }
            set
            {
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for Movement Type", value, value.ToString());
                _movementType = value;
            }
        }

        private string _attachment1;
        public string Attachment1
        {
            get { return _attachment1; }
            set
            {
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for Attachment1", value, value.ToString());
                _attachment1 = value;
            }
        }

        private string _attachment2;
        public string Attachment2
        {
            get { return _attachment2; }
            set
            {
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for Attachment2", value, value.ToString());
                _attachment2 = value;
            }
        }


        private string _countryOfOrigin;
        public string CountryOfOrigin
        {
            get
            {
                return _countryOfOrigin;
            }
            set
            {
                if (value != null && value.Length > 3)
                    throw new ArgumentOutOfRangeException("Invalid value for Country code", value, value.ToString());
                _countryOfOrigin = value;
            }
        }

        private string _barcode;
        public string Barcode
        {
            get
            {
                return _barcode;
            }
            set
            {
                if (value != null && value.Length > 12)
                    throw new ArgumentOutOfRangeException("Invalid value for Barcode", value, value.ToString());
                _barcode = value;
            }
        }

        private string _tariff;
        public string Tariff
        {
            get
            {
                return _tariff;
            }
            set
            {
                _tariff = value;
            }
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
            set
            {
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for _chelanNo", value, value.ToString());

                _chelanNo = value;
            }
        }


        private bool? _status;
        public bool? Status
        {
            get
            {
                return _status;
            }
            set
            {
                _status = value;
            }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get
            {
                return _updatedBy;
            }
            set
            {
                _updatedBy = value;
            }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get
            {
                return _updatedDate;
            }
            set
            {
                _updatedDate = value;
            }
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

        private string _productName = null;
        public string ProductName
        {
            get
            {
                if (_productDesc == null || _productDesc.ToString().Trim() == "")
                    _productName = "NOT AVAILABLE";
                else
                    _productName = _productDesc;

                return _productName;
            }
            set { }
        }


        public string DefaultLookUpText
        {
            get
            {
                // amend by raymond chiu on 2010-JAn-05
                if (_productDesc == null || _productDesc.ToString().Trim() == "")
                    return "NOT AVAILABLE";
                else
                    return this.ProductDesc;
            }
            set { }
        }

        #region Custom Properties

        #region these properties for Current Stock Report

        int _nonresvqty = 0;
        public int NonReservedQty
        {
            get
            {
                return _nonresvqty;
            }
            set
            {
                _nonresvqty = value;
            }
        }


        int _QCZone = 0;
        public int QCZoneQty
        {
            get
            {
                return _QCZone;
            }
            set
            {
                _QCZone = value;
            }
        }

        int _SubContractQty = 0;
        public int SubContractQty
        {
            get { return _SubContractQty; }
            set { _SubContractQty = value; }

        }


        int _Outgoing = 0;
        public int OutgoingQty
        {
            get
            {
                return _Outgoing;
            }
            set
            {
                _Outgoing = value;
            }
        }

        int _unloaded = 0;
        public int UnloadedQty
        {
            get
            {
                return _unloaded;
            }
            set
            {
                _unloaded = value;
            }
        }

        int _stockistResv = 0;
        public int StockiestReserve
        {
            get
            {
                return _stockistResv;
            }
            set
            {
                _stockistResv = value;
            }
        }

        #endregion

        /// <summary>
        ///  Gets the Space required to store this product per unit
        /// </summary>
        public decimal StorageSpace
        {
            get
            {
                decimal _spacerequired = 0;

                if (this.Height.HasValue && this.Width.HasValue && this.Length.HasValue)
                    _spacerequired = Convert.ToDecimal(this.Height) * Convert.ToDecimal(this.Width) * Convert.ToDecimal(this.Length);

                return _spacerequired;
            }
            set { }
        }


        /// <summary>
        /// Bottom Level UOM to store in Inventory.
        /// </summary>
        public int? StorageUOM
        {
            get
            {
                int? _storageid = null;

                if (this.UOM.HasValue)
                    _storageid = this.UOM;

                if (this.SUOM1.HasValue)
                    _storageid = this.SUOM1;

                if (this.SUOM2.HasValue)
                    _storageid = this.SUOM2;

                if (this.SUOM3.HasValue)
                    _storageid = this.SUOM3;

                return _storageid;
            }
            set { }
        }

        /// <summary>
        ///  Bottom level no of units to store in inInventory per 1 UOM
        /// </summary>
        public int StorageUnits
        {
            get
            {
                int _storageunits = 1;

                if (this.Factor1.HasValue)
                    _storageunits = Convert.ToInt32(this.Factor1) * 1;
                if (this.Factor2.HasValue && this.Factor1.HasValue)
                    _storageunits = Convert.ToInt32(this.Factor2) * Convert.ToInt32(this.Factor1);

                if (this.Factor2.HasValue && this.Factor1.HasValue && this.Factor3.HasValue)
                    _storageunits = Convert.ToInt32(this.Factor3) * Convert.ToInt32(this.Factor2) * Convert.ToInt32(this.Factor1);

                return _storageunits;
            }
            set { }
        }

        private UnitOfMeasure.ListUnitOfMeasure _productUOMS = null;
        /// <summary>
        /// Gets UOM list that attached to this product
        /// </summary>
        public UnitOfMeasure.ListUnitOfMeasure ProductUOMList
        {
            get
            {
                _productUOMS = new UnitOfMeasure.ListUnitOfMeasure();

                if (this.UOM.HasValue)
                {
                    UnitOfMeasure _uom1 = UnitOfMeasure.GetUnitOfMeasureByID(Convert.ToInt32(this.UOM)).Clone();
                    if (_uom1 != null)
                    {
                        _uom1.UpdatedBy = 1;
                        _productUOMS.Add(_uom1);
                    }
                }

                if (this.SUOM1.HasValue)
                {
                    UnitOfMeasure _uom2 = UnitOfMeasure.GetUnitOfMeasureByID(Convert.ToInt32(this.SUOM1)).Clone();
                    if (_uom2 != null)
                    {
                        _uom2.UpdatedBy = this.Factor1;
                        _productUOMS.Add(_uom2);
                    }
                }

                if (this.SUOM2.HasValue)
                {
                    UnitOfMeasure _uom3 = UnitOfMeasure.GetUnitOfMeasureByID(Convert.ToInt32(this.SUOM2)).Clone();
                    if (_uom3 != null)
                    {
                        _uom3.UpdatedBy = this.Factor2;
                        _productUOMS.Add(_uom3);
                    }
                }

                if (this.SUOM3.HasValue)
                {
                    UnitOfMeasure _uom4 = UnitOfMeasure.GetUnitOfMeasureByID(Convert.ToInt32(this.SUOM3)).Clone();
                    if (_uom4 != null)
                    {
                        _uom4.UpdatedBy = this.Factor3;
                        _productUOMS.Add(_uom4);
                    }
                }

                return _productUOMS;
            }
            set
            {

            }
        }



        #endregion

        #endregion

        #region child property collections
        [XmlIgnore]
        public BLL.WMS.BOM.ListBOM BOMs { get; set; }
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory Inventories { get; set; }
        [XmlIgnore]
        public BLL.WMS.OrderLine.ListOrderLine OrderLines { get; set; }
        [XmlIgnore]
        public BLL.WMS.StockLevel.ListStockLevel StockLevels { get; set; }
        #endregion

        #region parent objects

        private Category _categoryCategoryID = null;
        public Category CategoryByCategoryID
        {
            get
            {
                if (_categoryCategoryID == null && this.CategoryID != null)
                    _categoryCategoryID = Category.GetCategoryByID((int)this.CategoryID);
                return _categoryCategoryID;
            }
            set { }
        }

        private User _userUpdatedBy = null;
        public User UserByUpdatedBy
        {
            get
            {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set
            {
            }
        }

        private ClassOfGood _classofgoodClassID = null;
        public ClassOfGood ClassOfGoodByClassID
        {
            get
            {
                if (_classofgoodClassID == null && this.ClassID != null)
                    _classofgoodClassID = ClassOfGood.GetClassOfGoodByID((int)this.ClassID);
                return _classofgoodClassID;
            }
            set { }
        }

        private ProductType _producttypeProductTypeID = null;
        public ProductType ProductTypeByProductTypeID
        {
            get
            {
                if (_producttypeProductTypeID == null && this.ProductTypeID != null)
                    _producttypeProductTypeID = ProductType.GetProductTypeByID((int)this.ProductTypeID);
                return _producttypeProductTypeID;
            }
            set { }
        }

        private UnitOfMeasure _unitofmeasureUOM = null;
        public UnitOfMeasure UnitOfMeasureByUOM
        {
            get
            {
                if (_unitofmeasureUOM == null && this.UOM != null)
                    _unitofmeasureUOM = UnitOfMeasure.GetUnitOfMeasureByID((int)this.UOM);
                return _unitofmeasureUOM;
            }
            set { }
        }

        private UnitOfMeasure _unitofmeasureSUOM1 = null;
        public UnitOfMeasure UnitOfMeasureBySUOM1
        {
            get
            {
                if (_unitofmeasureSUOM1 == null && this.SUOM1 != null)
                    _unitofmeasureSUOM1 = UnitOfMeasure.GetUnitOfMeasureByID((int)this.SUOM1);
                return _unitofmeasureSUOM1;
            }
            set { }
        }

        private UnitOfMeasure _unitofmeasureSUOM2 = null;
        public UnitOfMeasure UnitOfMeasureBySUOM2
        {
            get
            {
                if (_unitofmeasureSUOM2 == null && this.SUOM2 != null)
                    _unitofmeasureSUOM2 = UnitOfMeasure.GetUnitOfMeasureByID((int)this.SUOM2);
                return _unitofmeasureSUOM2;
            }
            set { }
        }

        private UnitOfMeasure _unitofmeasureSUOM3 = null;
        public UnitOfMeasure UnitOfMeasureBySUOM3
        {
            get
            {
                if (_unitofmeasureSUOM3 == null && this.SUOM3 != null)
                    _unitofmeasureSUOM3 = UnitOfMeasure.GetUnitOfMeasureByID((int)this.SUOM3);
                return _unitofmeasureSUOM3;
            }
            set { }
        }

        private UnitOfMeasure _unitofmeasureStorageUOM = null;
        public UnitOfMeasure UnitOfMeasureByStorageUOM
        {
            get
            {
                if (_unitofmeasureStorageUOM == null && this.StorageUOM != null)
                    _unitofmeasureStorageUOM = UnitOfMeasure.GetUnitOfMeasureByID((int)this.StorageUOM);
                return _unitofmeasureStorageUOM;
            }
            set { }
        }

        private QI.BLL.Inventory.ValidCountry _validCountryByCountryOfOrigin = null;
        public QI.BLL.Inventory.ValidCountry ValidCountryByCountryOfOrigin
        {
            get
            {
                if (_validCountryByCountryOfOrigin == null && this.CountryOfOrigin != null)
                    _validCountryByCountryOfOrigin = QI.BLL.Inventory.ValidCountry.GetValidCountryByID(this.CountryOfOrigin);
                return _validCountryByCountryOfOrigin;
            }
            set { }
        }

        private ProductSuppliment _productsupplimentProductSupplimentID = null;
        [XmlIgnore]
        public ProductSuppliment ProductSupplimentByProductSupplimentID
        {
            get
            {
                if (_productsupplimentProductSupplimentID == null)
                    _productsupplimentProductSupplimentID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductSupplimentID);
                return _productsupplimentProductSupplimentID;
            }
        }

        private BLL.WMS.ProductSuppliment.ListProductSuppliment _productsupplimentsProductSupplimentID = null;
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSupplimentsByProductSupplimentID
        {
            get
            {
                if (_productsupplimentsProductSupplimentID == null)
                    _productsupplimentsProductSupplimentID = BLL.WMS.ProductSuppliment.GetProductSupplimentsProductSupplimentID((Int64)this.ProductSupplimentID);
                return _productsupplimentsProductSupplimentID;
            }
        }
        #endregion

        #region child collections

        private BLL.WMS.BOM.ListBOM _bomsProductID = null;
        [XmlIgnore]
        public BLL.WMS.BOM.ListBOM GetBOMsProductID
        {
            get
            {
                if (_bomsProductID == null)
                    _bomsProductID = BLL.WMS.BOM.GetBOMsProductID(this.ProductSupplimentID);
                return _bomsProductID;
            }
        }


        private BLL.WMS.BOM.ListBOM _bomsBOMAssemblyID = null;
        [XmlIgnore]
        public BLL.WMS.BOM.ListBOM BOMsByBOMAssemblyID
        {
            get
            {
                if (_bomsBOMAssemblyID == null)
                    _bomsBOMAssemblyID = BLL.WMS.BOM.GetBOMsAssemblyID(this.ProductSupplimentID);
                return _bomsBOMAssemblyID;
            }
        }

        private BLL.WMS.Inventory.ListInventory _inventoriesProductSupplimentID = null;
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory InventoriesByProductSupplimentID
        {
            get
            {
                if (_inventoriesProductSupplimentID == null)
                    _inventoriesProductSupplimentID = BLL.WMS.Inventory.GetInventoriesProductSupplimentID(this.ProductSupplimentID);
                return _inventoriesProductSupplimentID;
            }
        }

        private BLL.WMS.OrderLine.ListOrderLine _orderlinesProductSupplimentID = null;
        [XmlIgnore]
        public BLL.WMS.OrderLine.ListOrderLine OrderLinesByProductSupplimentID
        {
            get
            {
                if (_orderlinesProductSupplimentID == null)
                    _orderlinesProductSupplimentID = BLL.WMS.OrderLine.GetOrderLinesProductSupplimentID(this.ProductSupplimentID);
                return _orderlinesProductSupplimentID;
            }
        }

        private BLL.WMS.OrderLine.ListOrderLine _orderlinesSubProductSupplimentID = null;
        [XmlIgnore]
        public BLL.WMS.OrderLine.ListOrderLine OrderLinesBySubProductSupplimentID
        {
            get
            {
                if (_orderlinesSubProductSupplimentID == null)
                    _orderlinesSubProductSupplimentID = BLL.WMS.OrderLine.GetOrderLinesSubProductSupplimentID(this.ProductSupplimentID);
                return _orderlinesSubProductSupplimentID;
            }
        }

        private BLL.WMS.StockLevel.ListStockLevel _stocklevelsProductID = null;
        [XmlIgnore]
        public BLL.WMS.StockLevel.ListStockLevel StockLevelsByProductID
        {
            get
            {
                if (_stocklevelsProductID == null)
                    _stocklevelsProductID = BLL.WMS.StockLevel.GetStockLevelsProductID(this.ProductSupplimentID);
                return _stocklevelsProductID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with All ProductSupplement
        /// </summary>
        /// 

        public static DataSet GetProductSupplimentFilteredList()
        {
            return SiteProvider.WMS.GetProductSupplimentFilteredList();
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSuppliments()
        {
            return ProductSuppliment.GetProductSuppliments("", 0, BizObject.MAXROWS);
        }

        // added by raymond chiu on 2010-01-25
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsByFilter(string productID, string productDesc)
        {
            ListProductSuppliment list_ProductSuppliment = null;
            list_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsByFilter(productID, productDesc, "", GetPageIndex(0, BizObject.MAXROWS), BizObject.MAXROWS));

            return list_ProductSuppliment;
        }
        /// <summary>
        /// Returns a collection with All ProductSupplement
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSuppliments(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_ProductSuppliment = null;
            string key = "WMS_ProductSuppliment_GetProductSuppliment_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            //BaseWMS.Settings.EnableCaching &&
            if (data != null)
            {
                list_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSuppliments(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_ProductSuppliment);
            }
            return list_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsCount()
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSuppliment_GetProductSupplimentsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsCount();
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }

        /// <summary>
        /// Returns the ProductName By ProductID
        /// </summary>
        public static string GetProductNameByProductID(string ProductID)
        {
            string productname = "";
            string key = "WMS_ProductSuppliment_GetProductNameByProductID_" + ProductID;

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                productname = data.ToString();
            }
            else
            {
                productname = SiteProvider.WMS.GetProductNameByProductCode(ProductID);
                BaseWMS.CacheData(key, productname);
            }
            return productname;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with All ProductSupplement by CategoryID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsCategoryID(int categoryID)
        {
            return ProductSuppliment.GetProductSupplimentsCategoryID(categoryID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsCategoryID(int categoryID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsCategoryIDCategoryID_" + categoryID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsCategoryID(categoryID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsCategoryIDCount(int categoryID)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsCategoryIDCategoryID_" + categoryID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsCategoryIDCount(categoryID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }


        /// <summary>
        ///  Returns a collection with All ProductSupplement by Updated user
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsUpdatedBy(int userID)
        {
            return ProductSuppliment.GetProductSupplimentsUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsUpdatedByCount(int userID)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsUpdatedByCount(userID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }


        /// <summary>
        ///  Returns a collection with All ProductSupplement by ClassID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsClassID(int classID)
        {
            return ProductSuppliment.GetProductSupplimentsClassID(classID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsClassID(int classID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsClassIDClassID_" + classID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsClassID(classID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsClassIDCount(int classID)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsClassIDClassID_" + classID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsClassIDCount(classID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by ProductTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsProductTypeID(int productTypeId)
        {
            return ProductSuppliment.GetProductSupplimentsProductTypeID(productTypeId, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsProductTypeID(int productTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsProductTypeIDProductTypeId_" + productTypeId.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsProductTypeID(productTypeId, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsProductTypeIDCount(int productTypeId)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsProductTypeIDProductTypeId_" + productTypeId.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsProductTypeIDCount(productTypeId);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by UOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsUOM(int uOMID)
        {
            return ProductSuppliment.GetProductSupplimentsUOM(uOMID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsUOM(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsUOMUOMID_" + uOMID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsUOM(uOMID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsUOMCount(int uOMID)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsUOMUOMID_" + uOMID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsUOMCount(uOMID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by SUOM1
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsSUOM1(int uOMID)
        {
            return ProductSuppliment.GetProductSupplimentsSUOM1(uOMID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsSUOM1(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsSUOM1UOMID_" + uOMID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsSUOM1(uOMID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsSUOM1Count(int uOMID)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsSUOM1UOMID_" + uOMID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsSUOM1Count(uOMID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by SUOM2
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsSUOM2(int uOMID)
        {
            return ProductSuppliment.GetProductSupplimentsSUOM2(uOMID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsSUOM2(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsSUOM2UOMID_" + uOMID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsSUOM2(uOMID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsSUOM2Count(int uOMID)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsSUOM2UOMID_" + uOMID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsSUOM2Count(uOMID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplement by SUOM3
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsSUOM3(int uOMID)
        {
            return ProductSuppliment.GetProductSupplimentsSUOM3(uOMID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsSUOM3(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsSUOM3UOMID_" + uOMID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsSUOM3(uOMID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsSUOM3Count(int uOMID)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsSUOM3UOMID_" + uOMID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsSUOM3Count(uOMID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }


        /// <summary>
        ///  Returns a collection with All ProductSupplement by CountryOfOrigin
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsCountryOfOrigin(string countryCode)
        {
            return ProductSuppliment.GetProductSupplimentsCountryOfOrigin(countryCode, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsCountryOfOrigin(string countryCode, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsCountryOfOriginCountryCode_" + countryCode.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsCountryOfOrigin(countryCode, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsCountryOfOriginCount(string countryCode)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsCountryOfOriginCountryCode_" + countryCode.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsCountryOfOriginCount(countryCode);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }




        /// <summary>
        ///  Returns a collection with All ProductSupplement by ProductSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductSuppliment GetProductSupplimentsProductSupplimentID(Int64 productSupplimentID)
        {
            return ProductSuppliment.GetProductSupplimentsProductSupplimentID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductSuppliment GetProductSupplimentsProductSupplimentID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductSuppliment list_WMS_ProductSuppliment = null;

            string key = "WMS_ProductSupplimentGetProductSupplimentsProductSupplimentIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductSuppliment = (ListProductSuppliment)data;
            }
            else
            {
                list_WMS_ProductSuppliment = ProductSuppliment.GetProductSupplimentListFromProductSupplimentDetailsList(SiteProvider.WMS.GetProductSupplimentsProductSupplimentID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductSuppliment);
            }
            return list_WMS_ProductSuppliment;
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        public static int GetProductSupplimentsProductSupplimentIDCount(Int64 productSupplimentID)
        {
            int ProductSupplimentCount = 0;
            string key = "WMS_ProductSupplimentGetProductSupplimentsProductSupplimentIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductSupplimentCount = (int)data;
            }
            else
            {
                ProductSupplimentCount = SiteProvider.WMS.GetProductSupplimentsProductSupplimentIDCount(productSupplimentID);
                BaseWMS.CacheData(key, ProductSupplimentCount);
            }
            return ProductSupplimentCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of ProductSuppliment filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ProductSuppliment GetProductSupplimentByID(Int64 productSupplimentID)
        {
            ProductSuppliment wMS_ProductSupplimentByID = null;
            string key = "WMS_ProductSuppliment_GetProductSupplimentByID_" + productSupplimentID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_ProductSupplimentByID = (ProductSuppliment)data;
            }
            else
            {
                wMS_ProductSupplimentByID = ProductSuppliment.GetProductSupplimentFromProductSupplimentDetails(SiteProvider.WMS.GetProductSupplimentByID(productSupplimentID));
                BaseWMS.CacheData(key, wMS_ProductSupplimentByID);
            }
            return wMS_ProductSupplimentByID;
        }

        /// <summary>
        /// Insert a ProductSuppliment and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertProductSuppliment(ProductSuppliment productsuppliment)
        {
            int productsupplimentid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master ProductSuppliment
            /* 
               we plug the productsupplimentid variable into 
               any child instance where ProductSupplimentID is required
            */
            try
            {
                TransManager.BeginTransaction();

                productsupplimentid = SiteProvider.WMS.InsertProductSuppliment(new ProductSupplimentDetails(
                0,
                productsuppliment.ProductID,
                productsuppliment.ProductDesc,
                productsuppliment.CategoryID,
                productsuppliment.ProductTypeID,
                productsuppliment.ClassID,
                productsuppliment.ProductImage,
                productsuppliment.UOM,
                productsuppliment.Height,
                productsuppliment.Width,
                productsuppliment.Length,
                productsuppliment.Height1,
                productsuppliment.Width1,
                productsuppliment.Length1,
                productsuppliment.Height2,
                productsuppliment.Width2,
                productsuppliment.Length2,
                productsuppliment.Height3,
                productsuppliment.Width3,
                productsuppliment.Length3,
                productsuppliment.SUOM1,
                productsuppliment.SUOM2,
                productsuppliment.SUOM3,
                productsuppliment.Factor1,
                productsuppliment.Factor2,
                productsuppliment.Factor3,
                productsuppliment.GrossWeight,
                productsuppliment.GrossWeight1,
                productsuppliment.GrossWeight2,
                productsuppliment.GrossWeight3,
                productsuppliment.Price,
                productsuppliment.MovementType,
                productsuppliment.Attachment1,
                productsuppliment.Attachment2,
                productsuppliment.CountryOfOrigin,
                productsuppliment.Barcode,
                productsuppliment.Tariff,
                productsuppliment.Price1,
                productsuppliment.Price2,
                productsuppliment.Price3,
                productsuppliment.Price4,
                productsuppliment.Price5,
                productsuppliment.BufferLevel,
                productsuppliment.ChelanNo,
                productsuppliment.Status,
                productsuppliment.UpdatedBy,
                productsuppliment.UpdatedDate,
                productsuppliment.CycleCountDays,
                productsuppliment.LastCountDate));


                // insert the child Inventory
                foreach (BLL.WMS.Inventory item in productsuppliment.Inventories)
                {
                    InventoryDetails inventory = new InventoryDetails(
                        item.LMID,
                        productsupplimentid,
                        item.Quantity,
                        item.ReservedQuantity,
                        item.UOM,
                        item.BatchNo,
                        item.LocationID,
                        item.StockTypeID,
                        item.SubStockTypeID,
                        item.PutawayDate,
                        item.Status,
                        item.WarehouseSupplimentID,
                        item.UpdatedBy,
                        item.Updatedate,
                        item.OrderLineID,
                        item.AuditID,
                        item.LotNo,
                        item.ExpiryDate);
                    SiteProvider.WMS.InsertInventory(inventory);
                }

                // insert the child OrderLine
                foreach (BLL.WMS.OrderLine item in productsuppliment.OrderLines)
                {
                    OrderLineDetails orderline = new OrderLineDetails(
                        item.OrderLineID,
                        item.OrderHeaderID,
                        productsupplimentid,
                        item.SubProductSupplimentID,
                        item.Quantity,
                        item.SubQuantity,
                        item.PutAwayQuantity,
                        item.SUOM,
                        item.BatchNo,
                        item.LineInfo,
                        item.Status,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.ParentID,
                        item.Remarks,
                        item.ShipNo,
                        item.QCQty,
                        item.LotNo,
                        item.Description,
                        item.LMID,
                        item.LMID1, item.PONo, item.ItemNoOfPO, item.IsDelete, item.ItemCat, item.AccCategory, item.StorageLoc, item.SerialNum,
                        item.IsChgProd, item.IsCusKit);
                    SiteProvider.WMS.InsertOrderLine(orderline);
                }

                // insert the child StockLevel
                foreach (BLL.WMS.StockLevel item in productsuppliment.StockLevels)
                {
                    StockLevelDetails stocklevel = new StockLevelDetails(
                        item.ProductID,
                        item.WarehouseID,
                        item.QtyLevel,
                        item.AlertTypeID,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertStockLevel(stocklevel);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_BOM");
                BizObject.PurgeCacheItems("WMS_Inventory");
                BizObject.PurgeCacheItems("WMS_OrderLine");
                BizObject.PurgeCacheItems("WMS_StockLevel");

                BizObject.PurgeCacheItems("WMS_ProductSuppliment");
                BizObject.PurgeCacheItems("WMS_OrderHeader");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            ///// scope.Complete();
            /////}
            return productsupplimentid;
        }

        /// <summary>
        /// Insert a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertProductSuppliment(string productID, string productDesc, int? categoryID, int? productTypeID, int? classID, byte[] productImage, int? uOM, decimal? height, decimal? width, decimal? length, decimal? height1, decimal? width1, decimal? length1, decimal? height2, decimal? width2, decimal? length2, decimal? height3, decimal? width3, decimal? length3, int? sUOM1, int? sUOM2, int? sUOM3, int? factor1, int? factor2, int? factor3, decimal? grossWeight, decimal? grossWeight1, decimal? grossWeight2, decimal? grossWeight3, decimal? price, string movementType, string attachment1, string attachment2, string countryOfOrigin, string barcode, string tariff, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, int? bufferLevel, string chelanNo, bool? status, int? updatedBy, DateTime? updatedDate, int? cycleCountDays, DateTime? lastCountDate)
        {
            int ret = SiteProvider.WMS.InsertProductSuppliment(new ProductSupplimentDetails(
                0,
                productID,
                productDesc,
                categoryID,
                productTypeID,
                classID,
                productImage,
                uOM,
                height,
                width,
                length,
                length1,
                height1,
                width1,
                length2,
                height2,
                width2,
                length3,
                height3,
                width3,
                sUOM1,
                sUOM2,
                sUOM3,
                factor1,
                factor2,
                factor3,
                grossWeight,
                grossWeight1,
                grossWeight2,
                grossWeight3,
                price,
                movementType,
                attachment1,
                attachment2,
                countryOfOrigin,
                barcode,
                tariff,
                price1,
                price2,
                price3,
                price4,
                price5,
                bufferLevel,
                chelanNo,
                status,
                updatedBy,
                updatedDate,
                cycleCountDays,
                lastCountDate));


            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Product_Supplement),
                    updatedBy, "Product Suppliment", Actions.Add.ToString(),
                    "Product Supliment to the Product#" + productID + " has been added.");
            }

            BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }

        /// <summary>
        /// Update a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateProductSuppliment(Int64 productSupplimentID, string productID, string productDesc, int? categoryID, int? productTypeID, int? classID, byte[] productImage, int? uOM, decimal? height, decimal? width, decimal? length, decimal? height1, decimal? width1, decimal? length1, decimal? height2, decimal? width2, decimal? length2, decimal? height3, decimal? width3, decimal? length3, int? sUOM1, int? sUOM2, int? sUOM3, int? factor1, int? factor2, int? factor3, decimal? grossWeight, decimal? grossWeight1, decimal? grossWeight2, decimal? grossWeight3, decimal? price, string movementType, string attachment1, string attachment2, string countryOfOrigin, string barcode, string tariff, decimal? price1, decimal? price2, decimal? price3, decimal? price4, decimal? price5, int? bufferLevel, string chelanNo, bool? status, int? updatedBy, DateTime? updatedDate, int? cycleCountDays)
        {
            return ProductSuppliment.UpdateProductSuppliment(new ProductSuppliment(
                productSupplimentID,
                productID,
                productDesc,
                categoryID,
                productTypeID,
                classID,
                productImage,
                uOM,
                height,
                width,
                length,
                length1,
                height1,
                width1,
                length2,
                height2,
                width2,
                length3,
                height3,
                width3,
                sUOM1,
                sUOM2,
                sUOM3,
                factor1,
                factor2,
                factor3,
                grossWeight,
                grossWeight1,
                grossWeight2,
                grossWeight3,
                price,
                movementType,
                attachment1,
                attachment2,
                countryOfOrigin,
                barcode,
                tariff,
                price1,
                price2,
                price3,
                price4,
                price5,
                bufferLevel,
                chelanNo,
                status,
                updatedBy,
                updatedDate,
                cycleCountDays,
                null)); // LastCount Date will be updated thru transactions only
        }

        /// <summary>
        /// Update a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateProductSuppliment(ProductSuppliment wMS_ProductSuppliment)
        {
            bool ret = SiteProvider.WMS.UpdateProductSuppliment(new ProductSupplimentDetails(
                wMS_ProductSuppliment.ProductSupplimentID,
                wMS_ProductSuppliment.ProductID,
                wMS_ProductSuppliment.ProductDesc,
                wMS_ProductSuppliment.CategoryID,
                wMS_ProductSuppliment.ProductTypeID,
                wMS_ProductSuppliment.ClassID,
                wMS_ProductSuppliment.ProductImage,
                wMS_ProductSuppliment.UOM,
                wMS_ProductSuppliment.Height,
                wMS_ProductSuppliment.Width,
                wMS_ProductSuppliment.Length,
                 wMS_ProductSuppliment.Height1,
                wMS_ProductSuppliment.Width1,
                wMS_ProductSuppliment.Length1,
                wMS_ProductSuppliment.Height2,
                wMS_ProductSuppliment.Width2,
                wMS_ProductSuppliment.Length2,
                wMS_ProductSuppliment.Height3,
                wMS_ProductSuppliment.Width3,
                wMS_ProductSuppliment.Length3,
                wMS_ProductSuppliment.SUOM1,
                wMS_ProductSuppliment.SUOM2,
                wMS_ProductSuppliment.SUOM3,
                wMS_ProductSuppliment.Factor1,
                wMS_ProductSuppliment.Factor2,
                wMS_ProductSuppliment.Factor3,
                wMS_ProductSuppliment.GrossWeight,
                wMS_ProductSuppliment.GrossWeight1,
                wMS_ProductSuppliment.GrossWeight2,
                wMS_ProductSuppliment.GrossWeight3,
                wMS_ProductSuppliment.Price,
                wMS_ProductSuppliment.MovementType,
                wMS_ProductSuppliment.Attachment1,
                wMS_ProductSuppliment.Attachment2,
                wMS_ProductSuppliment.CountryOfOrigin,
                wMS_ProductSuppliment.Barcode,
                wMS_ProductSuppliment.Tariff,
                wMS_ProductSuppliment.Price1,
                wMS_ProductSuppliment.Price2,
                wMS_ProductSuppliment.Price3,
                wMS_ProductSuppliment.Price4,
                wMS_ProductSuppliment.Price5,
                wMS_ProductSuppliment.BufferLevel,
                wMS_ProductSuppliment.ChelanNo,
                wMS_ProductSuppliment.Status,
                wMS_ProductSuppliment.UpdatedBy,
                wMS_ProductSuppliment.UpdatedDate,
                wMS_ProductSuppliment.CycleCountDays,
                wMS_ProductSuppliment.LastCountDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Product_Supplement),
                    wMS_ProductSuppliment.UpdatedBy, "Product Suppliment", Actions.Add.ToString(),
                    "Product Supliment to the Product#" + wMS_ProductSuppliment.ProductID + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");

            return ret;
        }


        /// <summary>
        /// Delete a ProductSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteProductSuppliment(Int64 productSupplimentID)
        {
            bool ret = SiteProvider.WMS.DeleteProductSuppliment(productSupplimentID);

            BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }

        /// <summary>
        /// Get The Product Image
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static byte[] GetProductImage(Int64 productSupplimentID)
        {
            byte[] image = null;
            string key = "WMS_ProductSuppliment_GetProductImage_" + productSupplimentID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                image = (byte[])data;
            }
            else
            {
                image = SiteProvider.WMS.GetProductImage(productSupplimentID);
                BaseWMS.CacheData(key, image);
            }

            return image;
        }


        /// <summary>
        /// Get The Product Image
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static bool UploadProductImage(Int64 productSupplimentID, byte[] ProductImage)
        {
            string key = "WMS_ProductSuppliment_GetProductImage_" + productSupplimentID.ToString();
            bool ret = SiteProvider.WMS.UploadProductImage(productSupplimentID, ProductImage);

            BizObject.PurgeCacheItems(key);
            return ret;
        }


        /// <summary>
        /// Returns a ProductSuppliment object filled with the data taken from the input ProductSupplimentDetails
        /// </summary>
        private static ProductSuppliment GetProductSupplimentFromProductSupplimentDetails(ProductSupplimentDetails wMS_ProductSuppliment)
        {
            return wMS_ProductSuppliment != null ? new ProductSuppliment(
                wMS_ProductSuppliment.ProductSupplimentID,
                wMS_ProductSuppliment.ProductID,
                wMS_ProductSuppliment.ProductDesc,
                wMS_ProductSuppliment.CategoryID,
                wMS_ProductSuppliment.ProductTypeID,
                wMS_ProductSuppliment.ClassID,
                wMS_ProductSuppliment.ProductImage,
                wMS_ProductSuppliment.UOM,
                wMS_ProductSuppliment.Height,
                wMS_ProductSuppliment.Width,
                wMS_ProductSuppliment.Length,
                wMS_ProductSuppliment.Height1,
                wMS_ProductSuppliment.Width1,
                wMS_ProductSuppliment.Length1,
                wMS_ProductSuppliment.Height2,
                wMS_ProductSuppliment.Width2,
                wMS_ProductSuppliment.Length2,
                wMS_ProductSuppliment.Height3,
                wMS_ProductSuppliment.Width3,
                wMS_ProductSuppliment.Length3,
                wMS_ProductSuppliment.SUOM1,
                wMS_ProductSuppliment.SUOM2,
                wMS_ProductSuppliment.SUOM3,
                wMS_ProductSuppliment.Factor1,
                wMS_ProductSuppliment.Factor2,
                wMS_ProductSuppliment.Factor3,
                 wMS_ProductSuppliment.GrossWeight,
                wMS_ProductSuppliment.GrossWeight1,
                wMS_ProductSuppliment.GrossWeight2,
                wMS_ProductSuppliment.GrossWeight3,
                wMS_ProductSuppliment.Price,
                wMS_ProductSuppliment.MovementType,
                wMS_ProductSuppliment.Attachment1,
                wMS_ProductSuppliment.Attachment2,
                wMS_ProductSuppliment.CountryOfOrigin,
                wMS_ProductSuppliment.Barcode,
                wMS_ProductSuppliment.Tariff,
                wMS_ProductSuppliment.Price1,
                wMS_ProductSuppliment.Price2,
                wMS_ProductSuppliment.Price3,
                wMS_ProductSuppliment.Price4,
                wMS_ProductSuppliment.Price5,
                wMS_ProductSuppliment.BufferLevel,
                wMS_ProductSuppliment.ChelanNo,
                wMS_ProductSuppliment.Status,
                wMS_ProductSuppliment.UpdatedBy,
                wMS_ProductSuppliment.UpdatedDate,
                wMS_ProductSuppliment.CycleCountDays,
                wMS_ProductSuppliment.LastCountDate) : null;
        }

        /// <summary>
        /// Returns a list of ProductSuppliment objects filled with the data taken from the input list of ProductSupplimentDetails
        /// </summary>
        internal static ListProductSuppliment GetProductSupplimentListFromProductSupplimentDetailsList(ProductSupplimentDetails.ListProductSupplimentDetails recordset)
        {
            ListProductSuppliment list_wMS_ProductSuppliment = new ListProductSuppliment();
            recordset.ForEach(delegate(ProductSupplimentDetails record)
            {
                list_wMS_ProductSuppliment.Add(ProductSuppliment.GetProductSupplimentFromProductSupplimentDetails(record));
            });
            return list_wMS_ProductSuppliment;
        }
        #endregion
    }
}