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

namespace QI.BLL.Inventory
{
    public partial class Product : BaseInventory
    {
        #region ListProduct custom collection
        public partial class ListProduct : List<Product>
        {
            public ListProduct () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Product> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Product() 
        {
        }

        public Product(string prodCode, string prodName, string mintName, string category, bool? discontinued, int availability, string availCode, string finishDesc, string goldContent, string silverContent, string platinumContent, decimal? denomination, string denomUnit, Int64 mintage, string designer, DateTime? issueDate, string issueAuth, string endorseAuth, byte[] prodTop, byte[] prodSide, bool availCV, bool availforOrder, string prodImageSide, string prodImageTop, string prodThumbNail, string theme, string edge, Byte specialFlag, bool? availforCan, Byte? onPromo, decimal? unitPrice, decimal? mintingCost, string diameter, string weight, bool alertFlag, int alertLevel, Int64? currentQuantity, string prodGroup, int stockAlertlevel, bool? stockAlertFlag)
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

        public Product Clone() 
        { 
            Product newProduct = new Product(
                this.ProdCode,
                this.ProdName,
                this.MintName,
                this.Category,
                this.Discontinued,
                this.Availability,
                this.AvailCode,
                this.FinishDesc,
                this.GoldContent,
                this.SilverContent,
                this.PlatinumContent,
                this.Denomination,
                this.DenomUnit,
                this.Mintage,
                this.Designer,
                this.IssueDate,
                this.IssueAuth,
                this.EndorseAuth,
                this.ProdTop,
                this.ProdSide,
                this.AvailCV,
                this.AvailforOrder,
                this.ProdImageSide,
                this.ProdImageTop,
                this.ProdThumbNail,
                this.Theme,
                this.Edge,
                this.SpecialFlag,
                this.AvailforCan,
                this.OnPromo,
                this.UnitPrice,
                this.MintingCost,
                this.Diameter,
                this.Weight,
                this.AlertFlag,
                this.AlertLevel,
                this.CurrentQuantity,
                this.ProdGroup,
                this.StockAlertlevel,
                this.StockAlertFlag);
            return newProduct;
        }
        #endregion

        #region properties
        private string _prodCode;
        public string ProdCode
        {
            get 
            { 
                return _prodCode;
            }
            set 
            { 
                if (value != null && value.Length > 13)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdCode", value, value.ToString());
                _prodCode = value; 
            }
        }       

        private string _prodName;
        public string ProdName
        {
            get 
            { 
                return _prodName;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdName", value, value.ToString());
                _prodName = value; 
            }
        }

        private string _mintName;
        public string MintName
        {
            get 
            { 
                return _mintName;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for MintName", value, value.ToString());
                _mintName = value; 
            }
        }

        private string _category;
        public string Category
        {
            get 
            { 
                return _category;
            }
            set 
            { 
                if (value != null && value.Length > 2)
                    throw new ArgumentOutOfRangeException("Invalid value for Category", value, value.ToString());
                _category = value; 
            }
        }

        private bool? _discontinued;
        public bool? Discontinued
        {
            get 
            { 
                return _discontinued;
            }
            set 
            { 
                _discontinued = value; 
            }
        }

        private int _availability;
        public int Availability
        {
            get 
            { 
                return _availability;
            }
            set 
            { 
                _availability = value; 
            }
        }

        private string _availCode;
        public string AvailCode
        {
            get 
            { 
                return _availCode;
            }
            set 
            { 
                if (value != null && value.Length > 4)
                    throw new ArgumentOutOfRangeException("Invalid value for AvailCode", value, value.ToString());
                _availCode = value; 
            }
        }

        private string _finishDesc;
        public string FinishDesc
        {
            get 
            { 
                return _finishDesc;
            }
            set 
            { 
                if (value != null && value.Length > 500)
                    throw new ArgumentOutOfRangeException("Invalid value for FinishDesc", value, value.ToString());
                _finishDesc = value; 
            }
        }

        private string _goldContent;
        public string GoldContent
        {
            get 
            { 
                return _goldContent;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for GoldContent", value, value.ToString());
                _goldContent = value; 
            }
        }

        private string _silverContent;
        public string SilverContent
        {
            get 
            { 
                return _silverContent;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for SilverContent", value, value.ToString());
                _silverContent = value; 
            }
        }

        private string _platinumContent;
        public string PlatinumContent
        {
            get 
            { 
                return _platinumContent;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for PlatinumContent", value, value.ToString());
                _platinumContent = value; 
            }
        }

        private decimal? _denomination;
        public decimal? Denomination
        {
            get 
            { 
                return _denomination;
            }
            set 
            { 
                _denomination = value; 
            }
        }

        private string _denomUnit;
        public string DenomUnit
        {
            get 
            { 
                return _denomUnit;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for DenomUnit", value, value.ToString());
                _denomUnit = value; 
            }
        }

        private Int64 _mintage;
        public Int64 Mintage
        {
            get 
            { 
                return _mintage;
            }
            set 
            { 
                _mintage = value; 
            }
        }

        private string _designer;
        public string Designer
        {
            get 
            { 
                return _designer;
            }
            set 
            { 
                if (value != null && value.Length > 150)
                    throw new ArgumentOutOfRangeException("Invalid value for Designer", value, value.ToString());
                _designer = value; 
            }
        }

        private DateTime? _issueDate;
        public DateTime? IssueDate
        {
            get 
            { 
                return _issueDate;
            }
            set 
            { 
                _issueDate = value; 
            }
        }

        private string _issueAuth;
        public string IssueAuth
        {
            get 
            { 
                return _issueAuth;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for IssueAuth", value, value.ToString());
                _issueAuth = value; 
            }
        }

        private string _endorseAuth;
        public string EndorseAuth
        {
            get 
            { 
                return _endorseAuth;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for EndorseAuth", value, value.ToString());
                _endorseAuth = value; 
            }
        }

        private byte[] _prodTop;
        public byte[] ProdTop
        {
            get 
            { 
                return _prodTop;
            }
            set 
            { 
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdTop", value, value.ToString());
                _prodTop = value; 
            }
        }

        private byte[] _prodSide;
        public byte[] ProdSide
        {
            get 
            { 
                return _prodSide;
            }
            set 
            { 
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdSide", value, value.ToString());
                _prodSide = value; 
            }
        }

        private bool _availCV;
        public bool AvailCV
        {
            get 
            { 
                return _availCV;
            }
            set 
            { 
                _availCV = value; 
            }
        }

        private bool _availforOrder;
        public bool AvailforOrder
        {
            get 
            { 
                return _availforOrder;
            }
            set 
            { 
                _availforOrder = value; 
            }
        }

        private string _prodImageSide;
        public string ProdImageSide
        {
            get 
            { 
                return _prodImageSide;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdImageSide", value, value.ToString());
                _prodImageSide = value; 
            }
        }

        private string _prodImageTop;
        public string ProdImageTop
        {
            get 
            { 
                return _prodImageTop;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdImageTop", value, value.ToString());
                _prodImageTop = value; 
            }
        }

        private string _prodThumbNail;
        public string ProdThumbNail
        {
            get 
            { 
                return _prodThumbNail;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdThumbNail", value, value.ToString());
                _prodThumbNail = value; 
            }
        }

        private string _theme;
        public string Theme
        {
            get 
            { 
                return _theme;
            }
            set 
            { 
                if (value != null && value.Length > 500)
                    throw new ArgumentOutOfRangeException("Invalid value for Theme", value, value.ToString());
                _theme = value; 
            }
        }

        private string _edge;
        public string Edge
        {
            get 
            { 
                return _edge;
            }
            set 
            { 
                if (value != null && value.Length > 500)
                    throw new ArgumentOutOfRangeException("Invalid value for Edge", value, value.ToString());
                _edge = value; 
            }
        }

        private Byte _specialFlag;
        public Byte SpecialFlag
        {
            get 
            { 
                return _specialFlag;
            }
            set 
            { 
                _specialFlag = value; 
            }
        }

        private bool? _availforCan;
        public bool? AvailforCan
        {
            get 
            { 
                return _availforCan;
            }
            set 
            { 
                _availforCan = value; 
            }
        }

        private Byte? _onPromo;
        public Byte? OnPromo
        {
            get 
            { 
                return _onPromo;
            }
            set 
            { 
                _onPromo = value; 
            }
        }

        private decimal? _unitPrice;
        public decimal? UnitPrice
        {
            get 
            { 
                return _unitPrice;
            }
            set 
            { 
                _unitPrice = value; 
            }
        }

        private decimal? _mintingCost;
        public decimal? MintingCost
        {
            get 
            { 
                return _mintingCost;
            }
            set 
            { 
                _mintingCost = value; 
            }
        }

        private string _diameter;
        public string Diameter
        {
            get 
            { 
                return _diameter;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for Diameter", value, value.ToString());
                _diameter = value; 
            }
        }

        private string _weight;
        public string Weight
        {
            get 
            { 
                return _weight;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for Weight", value, value.ToString());
                _weight = value; 
            }
        }

        private bool _alertFlag;
        public bool AlertFlag
        {
            get 
            { 
                return _alertFlag;
            }
            set 
            { 
                _alertFlag = value; 
            }
        }

        private int _alertLevel;
        public int AlertLevel
        {
            get 
            { 
                return _alertLevel;
            }
            set 
            { 
                _alertLevel = value; 
            }
        }

        private Int64? _currentQuantity;
        public Int64? CurrentQuantity
        {
            get 
            { 
                return _currentQuantity;
            }
            set 
            { 
                _currentQuantity = value; 
            }
        }

        private string _prodGroup;
        public string ProdGroup
        {
            get 
            { 
                return _prodGroup;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for ProdGroup", value, value.ToString());
                _prodGroup = value; 
            }
        }

        private int _stockAlertlevel;
        public int StockAlertlevel
        {
            get 
            { 
                return _stockAlertlevel;
            }
            set 
            { 
                _stockAlertlevel = value; 
            }
        }

        private bool? _stockAlertFlag;
        public bool? StockAlertFlag
        {
            get 
            { 
                return _stockAlertFlag;
            }
            set 
            { 
                _stockAlertFlag = value; 
            }
        }

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all Product
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProduct GetProducts()
        {
            return Product.GetProducts("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Product
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProduct GetProducts(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProduct list_Product = null;
            string key = "Inventory_Product_GetProduct_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_Product = (ListProduct)data;
            }
            else
            {
                list_Product = Product.GetProductListFromProductDetailsList(SiteProvider.Inventory.GetProducts(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_Product);
            }
            return list_Product;
        }

        
        /// <summary>
        /// Returns the total number of Product
        /// </summary>
        public static int GetProductsCount()
        {
            int ProductCount = 0;
            string key = "Inventory_Product_GetProductsCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                ProductCount = (int)data;
            }
            else
            {
                ProductCount = SiteProvider.Inventory.GetProductsCount();
                BaseInventory.CacheData(key, ProductCount);
            }
            return ProductCount;
        }

        /// <summary>
        /// Returns the total number of Product
        /// </summary>
        public static bool IsProductCodeAvailable(string prodCode)
        {
           return SiteProvider.Inventory.IsProductCodeAvailable(prodCode);
        } 

        /// <summary>
        /// Returns a collection with all Product Which are not available in WMS database
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProduct GetProductsFromQNDB()
        {
            return Product.GetProductListFromProductDetailsList(SiteProvider.Inventory.GetProductsQNDB());
        }
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of Product filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Product GetProductByID(string prodCode)
        {
            Product productByID = null;
            string key = "Inventory_Product_GetProductByID_" + prodCode.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                productByID = (Product)data;
            }
            else
            {
                productByID = Product.GetProductFromProductDetails(SiteProvider.Inventory.GetProductByID(prodCode));
                BaseInventory.CacheData(key, productByID);
            }
            return productByID;
        }
        
        
        /// <summary>
        /// Insert a Product
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertProduct(string prodCode, string prodName, string mintName, string category, bool? discontinued, int availability, string availCode, string finishDesc, string goldContent, string silverContent, string platinumContent, decimal? denomination, string denomUnit, Int64 mintage, string designer, DateTime? issueDate, string issueAuth, string endorseAuth, byte[] prodTop, byte[] prodSide, bool availCV, bool availforOrder, string prodImageSide, string prodImageTop, string prodThumbNail, string theme, string edge, Byte specialFlag, bool? availforCan, Byte? onPromo, decimal? unitPrice, decimal? mintingCost, string diameter, string weight, bool alertFlag, int alertLevel, Int64? currentQuantity, string prodGroup, int stockAlertlevel, bool? stockAlertFlag)
        {
            int ret = SiteProvider.Inventory.InsertProduct(new ProductDetails(
                prodCode,
                prodName,
                mintName,
                category,
                discontinued,
                availability,
                availCode,
                finishDesc,
                goldContent,
                silverContent,
                platinumContent,
                denomination,
                denomUnit,
                mintage,
                designer,
                issueDate,
                issueAuth,
                endorseAuth,
                prodTop,
                prodSide,
                availCV,
                availforOrder,
                prodImageSide,
                prodImageTop,
                prodThumbNail,
                theme,
                edge,
                specialFlag,
                availforCan,
                onPromo,
                unitPrice,
                mintingCost,
                diameter,
                weight,
                alertFlag,
                alertLevel,
                currentQuantity,
                prodGroup,
                stockAlertlevel,
                stockAlertFlag));

            BizObject.PurgeCacheItems("Inventory_Product");
            BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }
        
        /// <summary>
        /// Update a Product
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateProduct(string prodCode, string prodName, string mintName, string category, bool? discontinued, int availability, string availCode, string finishDesc, string goldContent, string silverContent, string platinumContent, decimal? denomination, string denomUnit, Int64 mintage, string designer, DateTime? issueDate, string issueAuth, string endorseAuth, byte[] prodTop, byte[] prodSide, bool availCV, bool availforOrder, string prodImageSide, string prodImageTop, string prodThumbNail, string theme, string edge, Byte specialFlag, bool? availforCan, Byte? onPromo, decimal? unitPrice, decimal? mintingCost, string diameter, string weight, bool alertFlag, int alertLevel, Int64? currentQuantity, string prodGroup, int stockAlertlevel, bool? stockAlertFlag)
        {
            return Product.UpdateProduct(new Product(
                prodCode,
                prodName,
                mintName,
                category,
                discontinued,
                availability,
                availCode,
                finishDesc,
                goldContent,
                silverContent,
                platinumContent,
                denomination,
                denomUnit,
                mintage,
                designer,
                issueDate,
                issueAuth,
                endorseAuth,
                prodTop,
                prodSide,
                availCV,
                availforOrder,
                prodImageSide,
                prodImageTop,
                prodThumbNail,
                theme,
                edge,
                specialFlag,
                availforCan,
                onPromo,
                unitPrice,
                mintingCost,
                diameter,
                weight,
                alertFlag,
                alertLevel,
                currentQuantity,
                prodGroup,
                stockAlertlevel,
                stockAlertFlag));
        }

        /// <summary>
        /// Update a Product
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateProduct(Product product)
        {
            bool ret = SiteProvider.Inventory.UpdateProduct(new ProductDetails(
                product.ProdCode,
                product.ProdName,
                product.MintName,
                product.Category,
                product.Discontinued,
                product.Availability,
                product.AvailCode,
                product.FinishDesc,
                product.GoldContent,
                product.SilverContent,
                product.PlatinumContent,
                product.Denomination,
                product.DenomUnit,
                product.Mintage,
                product.Designer,
                product.IssueDate,
                product.IssueAuth,
                product.EndorseAuth,
                product.ProdTop,
                product.ProdSide,
                product.AvailCV,
                product.AvailforOrder,
                product.ProdImageSide,
                product.ProdImageTop,
                product.ProdThumbNail,
                product.Theme,
                product.Edge,
                product.SpecialFlag,
                product.AvailforCan,
                product.OnPromo,
                product.UnitPrice,
                product.MintingCost,
                product.Diameter,
                product.Weight,
                product.AlertFlag,
                product.AlertLevel,
                product.CurrentQuantity,
                product.ProdGroup,
                product.StockAlertlevel,
                product.StockAlertFlag));

            BizObject.PurgeCacheItems("Inventory_Product");
            BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            BizObject.PurgeCacheItems("WMS_OrderLine");
            BizObject.PurgeCacheItems("WMS_OrderHeader");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a Product
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteProduct(string prodCode)
        {
            bool ret = false;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            try
            {
                TransManager.BeginTransaction();

                QI.BLL.WMS.ProductSuppliment produstsupplement = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentByCode(prodCode);
                if (produstsupplement != null)
                    QI.BLL.WMS.ProductSuppliment.DeleteProductSuppliment(produstsupplement.ProductSupplimentID);

                ret = SiteProvider.Inventory.DeleteProduct(prodCode);

                /////scope.Complete();
                TransManager.CommitTransaction();
                BizObject.PurgeCacheItems("Inventory_Product");
                BizObject.PurgeCacheItems("WMS_ProductSuppliment");
                BizObject.PurgeCacheItems("WMS_OrderLine");
                BizObject.PurgeCacheItems("WMS_OrderHeader");

            }
            catch
            {
                TransManager.RoleBackTransaction();
            }

            /////}
            return ret;
        }

        /// <summary>
        /// Returns a Product object filled with the data taken from the input ProductDetails
        /// </summary>
        private static Product GetProductFromProductDetails(ProductDetails product)
        {
            return product != null ? new Product(
                product.ProdCode,
                product.ProdName,
                product.MintName,
                product.Category,
                product.Discontinued,
                product.Availability,
                product.AvailCode,
                product.FinishDesc,
                product.GoldContent,
                product.SilverContent,
                product.PlatinumContent,
                product.Denomination,
                product.DenomUnit,
                product.Mintage,
                product.Designer,
                product.IssueDate,
                product.IssueAuth,
                product.EndorseAuth,
                product.ProdTop,
                product.ProdSide,
                product.AvailCV,
                product.AvailforOrder,
                product.ProdImageSide,
                product.ProdImageTop,
                product.ProdThumbNail,
                product.Theme,
                product.Edge,
                product.SpecialFlag,
                product.AvailforCan,
                product.OnPromo,
                product.UnitPrice,
                product.MintingCost,
                product.Diameter,
                product.Weight,
                product.AlertFlag,
                product.AlertLevel,
                product.CurrentQuantity,
                product.ProdGroup,
                product.StockAlertlevel,
                product.StockAlertFlag) : null;
        }

        /// <summary>
        /// Returns a list of Product objects filled with the data taken from the input list of ProductDetails
        /// </summary>
        internal static ListProduct GetProductListFromProductDetailsList(ProductDetails.ListProductDetails recordset)
        {
            ListProduct list_product = new ListProduct();
            recordset.ForEach(delegate(ProductDetails record)
            {
                list_product.Add(Product.GetProductFromProductDetails(record));
            });
            return list_product;
        }
        #endregion
    }
}