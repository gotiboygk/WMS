//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday Septembet 13,2009  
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
using System.Linq;

namespace QI.BLL.Inventory
{
    /// <remarks/>

    public partial class Supplier : BaseInventory
    {
        #region ListSupplier custom collection
        public partial class ListSupplier : List<Supplier>
        {
            public ListSupplier() { }
        }

        private static ListSupplier converter(Supplier[] objects)
        {
            ListSupplier list = new ListSupplier();
            foreach (Supplier obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }
        #endregion

        /// <summary>
        /// Returns a collection with all Supplier
        /// </summary>
        ///LOCAL
        public static ListSupplier GetSuppliers()
        {
            return GetSuppliers("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Supplier
        /// </summary>

        public static ListSupplier GetSuppliers(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSQNDBServiceProxy.GetSuppliers(sortExpression, startRowIndex, maximumRows).Where(t => t.IsActive == Convert.ToByte("1")).ToArray());
        }

        /// <summary>
        /// Returns the total number of Supplier
        /// </summary>

        public static int GetSuppliersCount()
        {
            return WMSQNDBServiceProxy.GetSuppliersCount();
        }

        /// <summary>
        /// Returns an object of Supplier filtered by id
        /// </summary>
        // add by raymond chiu on 31-Dec-2009
        public static Supplier GetSupplierByID(string supplierID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return WMSQNDBServiceProxy.GetSupplierByID(supplierID);
        }
        // add by raymond chiu on 31-Dec-2009
        public static Supplier GetSupplierByID(string supplierID)
        {
            return WMSQNDBServiceProxy.GetSupplierByID(supplierID);
        }
        // add by raymond chiu on 2010-Jan-04
        public static bool IsSupplierIDAvailable(string supplierID)
        {
            return WMSQNDBServiceProxy.IsSupplierIDAvailable(supplierID);
        }
        // add by raymond chiu on 31-Dec-2009
        public static bool UpdateSupplier(string supplierID, string supplierName, Int32 lastPONo, string contactPerson, string telNo, string faxNo, string email, string addr1, string addr2, string city, string state, string countryCode, string zipCode, string currency, byte isMLAvailable, byte isMInvAvailable, byte isActive, byte? isDummy, byte? isShowDetail)
        {
            Supplier supplier = new Supplier();
            supplier.SupplierID = supplierID;
            supplier.SupplierName = supplierName;
            supplier.LastPONo = lastPONo;
            supplier.ContactPerson = contactPerson;
            supplier.TelNo = telNo;
            supplier.FaxNo = faxNo;
            supplier.Email = email;
            supplier.Addr1 = addr1;
            supplier.Addr2 = addr2;
            supplier.City = city;
            supplier.State = state;
            supplier.CountryCode = countryCode;
            supplier.ZipCode = zipCode;
            supplier.Currency = currency;
            supplier.IsMLAvailable = isMLAvailable;
            supplier.IsMInvAvailable = isMInvAvailable;
            supplier.IsActive = isActive;
            supplier.IsDummy = isDummy;
            supplier.IsShowDetail = isShowDetail;

            return UpdateSupplier(supplier);
        }
        // add by raymond chiu on 31-Dec-2009
        public static bool UpdateSupplier(Supplier supplier)
        {
            return WMSQNDBServiceProxy.UpdateSupplier(supplier);
        }

        // add by raymond chiu on 04-Jan-2010
        public static int InsertSupplier(Supplier supplier)
        {
            return WMSQNDBServiceProxy.InsertSupplier(supplier);
        }

        // add by raymond chiu on 04-Jan-2010
        public static bool DeleteSupplier(String supplierID)
        {
            return WMSQNDBServiceProxy.DeleteSupplier(supplierID);
        }
        // add by raymond chiu on 04-Jan-2010
        public static int InsertSupplier(string supplierID, string supplierName, Int32 lastPONo, string contactPerson, string telNo, string faxNo, string email, string addr1, string addr2, string city, string state, string countryCode, string zipCode, string currency, byte isMLAvailable, byte isMInvAvailable, byte isActive, byte? isDummy, byte? isShowDetail)
        {
            Supplier supplier = new Supplier();
            supplier.SupplierID = supplierID;
            supplier.SupplierName = supplierName;
            supplier.LastPONo = lastPONo;
            supplier.ContactPerson = contactPerson;
            supplier.TelNo = telNo;
            supplier.FaxNo = faxNo;
            supplier.Email = email;
            supplier.Addr1 = addr1;
            supplier.Addr2 = addr2;
            supplier.City = city;
            supplier.State = state;
            supplier.CountryCode = countryCode;
            supplier.ZipCode = zipCode;
            supplier.Currency = currency;
            supplier.IsMLAvailable = isMLAvailable;
            supplier.IsMInvAvailable = isMInvAvailable;
            supplier.IsActive = isActive;
            supplier.IsDummy = isDummy;
            supplier.IsShowDetail = isShowDetail;
            return InsertSupplier(supplier);
        }
    }
}