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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.Inventory
{
    public partial class Product : BaseInventory
    {
        #region ListProduct custom collection
        public partial class ListProduct : List<Product>
        {
            public ListProduct() { }
        }

        private static ListProduct converter(Product[] objects)
        {
            ListProduct list = new ListProduct();
            foreach (Product obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }
        #endregion

        #region  Product

        /// <summary>
        /// Returns a collection with all Product
        /// </summary>
        ///LOCAL
        public static Product.ListProduct GetProducts()
        {
            return GetProducts("", 0, Int32.MaxValue);
        }
        /// <summary>
        /// Returns a collection with all Product
        /// </summary>

        public static Product.ListProduct GetProducts(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSQNDBServiceProxy.GetProducts(sortExpression, startRowIndex, maximumRows));
        }


        /// <summary>
        /// Returns the total number of Product
        /// </summary>

        public static int GetProductsCount()
        {
            return WMSQNDBServiceProxy.GetProductsCount();
        }

        /// <summary>
        /// Returns the total number of Product
        /// </summary>

        public static bool IsProductCodeAvailable(string prodCode)
        {
            return WMSQNDBServiceProxy.IsProductCodeAvailable(prodCode);
        }

        /// <summary>
        /// Returns a collection with all Product Which are not available in WMS database
        /// </summary>

        public static Product.ListProduct GetProductsFromQNDB()
        {
            return converter(WMSQNDBServiceProxy.GetProductsFromQNDB());
        }

        /// <summary>
        /// Returns an object of Product filtered by id
        /// </summary>

        public static Product GetProductByID(string prodCode)
        {
            return WMSQNDBServiceProxy.GetProductByID(prodCode);
        }


        /// <summary>
        /// Insert a Product
        /// </summary>

        public static int InsertProduct(string prodCode, string prodName, string mintName, string category, bool? discontinued, int availability, string availCode, string finishDesc, string goldContent, string silverContent, string platinumContent, decimal? denomination, string denomUnit, Int64 mintage, string designer, DateTime? issueDate, string issueAuth, string endorseAuth, byte[] prodTop, byte[] prodSide, bool availCV, bool availforOrder, string prodImageSide, string prodImageTop, string prodThumbNail, string theme, string edge, Byte specialFlag, bool? availforCan, Byte? onPromo, decimal? unitPrice, decimal? mintingCost, string diameter, string weight, bool alertFlag, int alertLevel, Int64? currentQuantity, string prodGroup, int stockAlertlevel, bool? stockAlertFlag)
        {
            return WMSQNDBServiceProxy.InsertProduct(prodCode, prodName, mintName, category, discontinued, availability, availCode, finishDesc, goldContent, silverContent, platinumContent, denomination, denomUnit, mintage, designer, issueDate, issueAuth, endorseAuth, prodTop, prodSide, availCV, availforOrder, prodImageSide, prodImageTop, prodThumbNail, theme, edge, specialFlag, availforCan, onPromo, unitPrice, mintingCost, diameter, weight, alertFlag, alertLevel, currentQuantity, prodGroup, stockAlertlevel, stockAlertFlag);
        }

        /// <summary>
        /// Update a Product
        /// </summary>
        ///LOCAL
        public static bool UpdateProduct(string prodCode, string prodName, string mintName, string category, bool? discontinued, int availability, string availCode, string finishDesc, string goldContent, string silverContent, string platinumContent, decimal? denomination, string denomUnit, Int64 mintage, string designer, DateTime? issueDate, string issueAuth, string endorseAuth, byte[] prodTop, byte[] prodSide, bool availCV, bool availforOrder, string prodImageSide, string prodImageTop, string prodThumbNail, string theme, string edge, Byte specialFlag, bool? availforCan, Byte? onPromo, decimal? unitPrice, decimal? mintingCost, string diameter, string weight, bool alertFlag, int alertLevel, Int64? currentQuantity, string prodGroup, int stockAlertlevel, bool? stockAlertFlag)
        {
            Product product = new Product();
            product.ProdCode = prodCode;
            product.ProdName = prodName;
            product.MintName = mintName;
            product.Category = category;
            product.Discontinued = discontinued;
            product.Availability = availability;
            product.AvailCode = availCode;
            product.FinishDesc = finishDesc;
            product.FinishDesc = finishDesc;
            product.GoldContent = goldContent;
            product.SilverContent = silverContent;
            product.PlatinumContent = platinumContent;
            product.Denomination = denomination;

            product.DenomUnit = denomUnit;
            product.Mintage = mintage;
            product.Designer = designer;
            product.IssueDate = issueDate;
            product.IssueAuth = issueAuth;
            product.EndorseAuth = endorseAuth;
            product.ProdTop = prodTop;
            product.ProdSide = prodSide;
            product.AvailCV = availCV;
            product.AvailforOrder = availforOrder;
            product.ProdImageSide = prodImageSide;
            product.ProdImageTop = prodImageTop;
            product.ProdThumbNail = prodThumbNail;
            product.Theme = theme;
            product.Edge = edge;
            product.SpecialFlag = specialFlag;
            product.AvailforCan = availforCan;

            product.OnPromo = onPromo;
            product.UnitPrice = unitPrice;
            product.MintingCost = mintingCost;
            product.Weight = weight;
            product.AlertFlag = alertFlag;
            product.AlertLevel = alertLevel;
            product.CurrentQuantity = currentQuantity;

            product.ProdGroup = prodGroup;
            product.StockAlertlevel = stockAlertlevel;
            product.StockAlertFlag = stockAlertFlag;

            return UpdateProduct(product);

        }

        /// <summary>
        /// Update a Product
        /// </summary>

        public static bool UpdateProduct(Product product)
        {
            return WMSQNDBServiceProxy.UpdateProduct(product);
        }


        /// <summary>
        /// Delete a Product
        /// </summary>

        public static bool DeleteProduct(string prodCode)
        {
            return WMSQNDBServiceProxy.DeleteProduct(prodCode);
        }


        #endregion


        public static System.Data.DataSet GetShipmentInfo(string statement)
        {
            return WMSQNDBServiceProxy.GetShipmentInfo(statement);
        }

        public static System.Data.DataSet GetShipmentInfobySP(string statement)
        {
            return WMSQNDBServiceProxy.GetShipmentInfobySP(statement);
        }

        public static int InsertWSTracking(string status, string desc, string remark, int userid)
        {
            return WMSQNDBServiceProxy.InsertWSTracking(status, desc, remark, userid);
        }
        public static System.Data.DataSet GetStockRelocTransaction(int warehouseID, string transactionNo, DateTime? date1, DateTime? date2)
        {
            return WMSQNDBServiceProxy.GetStockRelocTransaction(warehouseID, transactionNo, date1, date2);
        }

        public static System.Data.DataSet GetReportSOSummary(int warehouseID, string txtPONo, string txtBatchNo, DateTime? FromDate, DateTime? ToDate)
        {
            return WMSQNDBServiceProxy.GetReportSOSummary(warehouseID, txtPONo, txtBatchNo, FromDate, ToDate, string.Empty);
        }

        public static System.Data.DataSet GetOrderHeaderIDByOrderNo(string OrderNo)
        {
            return WMSQNDBServiceProxy.GetOrderHeaderIDByOrderNo(OrderNo);
        }

        public static System.Data.DataSet GetPutawayListTransaction(string query, string transactionNo)
        {
            return WMSQNDBServiceProxy.GetPutawayListTransaction(query, transactionNo);
        }

        public static System.Data.DataSet GetRepOfficeList(string query, string txtIRID, string txtShipNo)
        {
            return WMSQNDBServiceProxy.GetRepOfficeList(query, txtIRID, txtShipNo);
        }

    }
}