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
    internal partial class ProductDetails : DataAccess
    {
        #region ListProductDetails custom collection
        public partial class ListProductDetails : List<ProductDetails>
        {
            public ListProductDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProductDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ProductDetails() { }

        public ProductDetails(string prodCode, string prodName, string mintName, string category, bool? discontinued, int availability, string availCode, string finishDesc, string goldContent, string silverContent, string platinumContent, decimal? denomination, string denomUnit, Int64 mintage, string designer, DateTime? issueDate, string issueAuth, string endorseAuth, byte[] prodTop, byte[] prodSide, bool availCV, bool availforOrder, string prodImageSide, string prodImageTop, string prodThumbNail, string theme, string edge, Byte specialFlag, bool? availforCan, Byte? onPromo, decimal? unitPrice, decimal? mintingCost, string diameter, string weight, bool alertFlag, int alertLevel, Int64? currentQuantity, string prodGroup, int stockAlertlevel, bool? stockAlertFlag)
        {
            this.ProdCode = prodCode;
            this.ProdName = prodName;
            this.MintName = mintName;
            this.Category = category;
            this.Discontinued = discontinued;
            this.Availability = availability;
            this.AvailCode = availCode;
            this.FinishDesc = finishDesc;
            this.GoldContent = goldContent;
            this.SilverContent = silverContent;
            this.PlatinumContent = platinumContent;
            this.Denomination = denomination;
            this.DenomUnit = denomUnit;
            this.Mintage = mintage;
            this.Designer = designer;
            this.IssueDate = issueDate;
            this.IssueAuth = issueAuth;
            this.EndorseAuth = endorseAuth;
            this.ProdTop = prodTop;
            this.ProdSide = prodSide;
            this.AvailCV = availCV;
            this.AvailforOrder = availforOrder;
            this.ProdImageSide = prodImageSide;
            this.ProdImageTop = prodImageTop;
            this.ProdThumbNail = prodThumbNail;
            this.Theme = theme;
            this.Edge = edge;
            this.SpecialFlag = specialFlag;
            this.AvailforCan = availforCan;
            this.OnPromo = onPromo;
            this.UnitPrice = unitPrice;
            this.MintingCost = mintingCost;
            this.Diameter = diameter;
            this.Weight = weight;
            this.AlertFlag = alertFlag;
            this.AlertLevel = alertLevel;
            this.CurrentQuantity = currentQuantity;
            this.ProdGroup = prodGroup;
            this.StockAlertlevel = stockAlertlevel;
            this.StockAlertFlag = stockAlertFlag;
        }
        #endregion
        
        #region properties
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

        private string _mintName;
        public string MintName
        {
            get { return _mintName; }
            set { _mintName = value; }
        }

        private string _category;
        public string Category
        {
            get { return _category; }
            set { _category = value; }
        }

        private bool? _discontinued;
        public bool? Discontinued
        {
            get { return _discontinued; }
            set { _discontinued = value; }
        }

        private int _availability;
        public int Availability
        {
            get { return _availability; }
            set { _availability = value; }
        }

        private string _availCode;
        public string AvailCode
        {
            get { return _availCode; }
            set { _availCode = value; }
        }

        private string _finishDesc;
        public string FinishDesc
        {
            get { return _finishDesc; }
            set { _finishDesc = value; }
        }

        private string _goldContent;
        public string GoldContent
        {
            get { return _goldContent; }
            set { _goldContent = value; }
        }

        private string _silverContent;
        public string SilverContent
        {
            get { return _silverContent; }
            set { _silverContent = value; }
        }

        private string _platinumContent;
        public string PlatinumContent
        {
            get { return _platinumContent; }
            set { _platinumContent = value; }
        }

        private decimal? _denomination;
        public decimal? Denomination
        {
            get { return _denomination; }
            set { _denomination = value; }
        }

        private string _denomUnit;
        public string DenomUnit
        {
            get { return _denomUnit; }
            set { _denomUnit = value; }
        }

        private Int64 _mintage;
        public Int64 Mintage
        {
            get { return _mintage; }
            set { _mintage = value; }
        }

        private string _designer;
        public string Designer
        {
            get { return _designer; }
            set { _designer = value; }
        }

        private DateTime? _issueDate;
        public DateTime? IssueDate
        {
            get { return _issueDate; }
            set { _issueDate = value; }
        }

        private string _issueAuth;
        public string IssueAuth
        {
            get { return _issueAuth; }
            set { _issueAuth = value; }
        }

        private string _endorseAuth;
        public string EndorseAuth
        {
            get { return _endorseAuth; }
            set { _endorseAuth = value; }
        }

        private byte[] _prodTop;
        public byte[] ProdTop
        {
            get { return _prodTop; }
            set { _prodTop = value; }
        }

        private byte[] _prodSide;
        public byte[] ProdSide
        {
            get { return _prodSide; }
            set { _prodSide = value; }
        }

        private bool _availCV;
        public bool AvailCV
        {
            get { return _availCV; }
            set { _availCV = value; }
        }

        private bool _availforOrder;
        public bool AvailforOrder
        {
            get { return _availforOrder; }
            set { _availforOrder = value; }
        }

        private string _prodImageSide;
        public string ProdImageSide
        {
            get { return _prodImageSide; }
            set { _prodImageSide = value; }
        }

        private string _prodImageTop;
        public string ProdImageTop
        {
            get { return _prodImageTop; }
            set { _prodImageTop = value; }
        }

        private string _prodThumbNail;
        public string ProdThumbNail
        {
            get { return _prodThumbNail; }
            set { _prodThumbNail = value; }
        }

        private string _theme;
        public string Theme
        {
            get { return _theme; }
            set { _theme = value; }
        }

        private string _edge;
        public string Edge
        {
            get { return _edge; }
            set { _edge = value; }
        }

        private Byte _specialFlag;
        public Byte SpecialFlag
        {
            get { return _specialFlag; }
            set { _specialFlag = value; }
        }

        private bool? _availforCan;
        public bool? AvailforCan
        {
            get { return _availforCan; }
            set { _availforCan = value; }
        }

        private Byte? _onPromo;
        public Byte? OnPromo
        {
            get { return _onPromo; }
            set { _onPromo = value; }
        }

        private decimal? _unitPrice;
        public decimal? UnitPrice
        {
            get { return _unitPrice; }
            set { _unitPrice = value; }
        }

        private decimal? _mintingCost;
        public decimal? MintingCost
        {
            get { return _mintingCost; }
            set { _mintingCost = value; }
        }

        private string _diameter;
        public string Diameter
        {
            get { return _diameter; }
            set { _diameter = value; }
        }

        private string _weight;
        public string Weight
        {
            get { return _weight; }
            set { _weight = value; }
        }

        private bool _alertFlag;
        public bool AlertFlag
        {
            get { return _alertFlag; }
            set { _alertFlag = value; }
        }

        private int _alertLevel;
        public int AlertLevel
        {
            get { return _alertLevel; }
            set { _alertLevel = value; }
        }

        private Int64? _currentQuantity;
        public Int64? CurrentQuantity
        {
            get { return _currentQuantity; }
            set { _currentQuantity = value; }
        }

        private string _prodGroup;
        public string ProdGroup
        {
            get { return _prodGroup; }
            set { _prodGroup = value; }
        }

        private int _stockAlertlevel;
        public int StockAlertlevel
        {
            get { return _stockAlertlevel; }
            set { _stockAlertlevel = value; }
        }

        private bool? _stockAlertFlag;
        public bool? StockAlertFlag
        {
            get { return _stockAlertFlag; }
            set { _stockAlertFlag = value; }
        }  
        # endregion    
    }
}