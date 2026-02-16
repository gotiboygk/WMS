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
    public partial class DNHeader : BaseInventory
    {
        #region ListDNHeader custom collection
        public partial class ListDNHeader : List<DNHeader>
        {
            public ListDNHeader () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<DNHeader> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public DNHeader() 
        {
        }

        public DNHeader(Int64 dNID, int? warehouseID, string dNNo, string supplierID, DateTime receiveDate, string aWBNo, string userID, DateTime createDate, string remark)
        {
            this.DNID = dNID;
            this.WarehouseID = warehouseID;
            this.DNNo = dNNo;
            this.SupplierID = supplierID;
            this.ReceiveDate = receiveDate;
            this.AWBNo = aWBNo;
            this.UserID = userID;
            this.CreateDate = createDate;
            this.Remark = remark;
        }

        public DNHeader Clone() 
        { 
            DNHeader newDNHeader = new DNHeader(
                this.DNID,
                this.WarehouseID,
                this.DNNo,
                this.SupplierID,
                this.ReceiveDate,
                this.AWBNo,
                this.UserID,
                this.CreateDate,
                this.Remark);
            return newDNHeader;
        }
        #endregion

        #region properties
        private Int64 _dNID;
        public Int64 DNID
        {
            get 
            { 
                return _dNID;
            }
            set 
            { 
                _dNID = value; 
            }
        }

        private int? _warehouseID;
        public int? WarehouseID
        {
            get 
            { 
                return _warehouseID;
            }
            set 
            { 
                _warehouseID = value; 
            }
        }

        private string _dNNo;
        public string DNNo
        {
            get 
            { 
                return _dNNo;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for DNNo", value, value.ToString());
                _dNNo = value; 
            }
        }

        private string _supplierID;
        public string SupplierID
        {
            get 
            { 
                return _supplierID;
            }
            set 
            { 
                if (value != null && value.Length > 5)
                    throw new ArgumentOutOfRangeException("Invalid value for SupplierID", value, value.ToString());
                _supplierID = value; 
            }
        }

        private DateTime _receiveDate;
        public DateTime ReceiveDate
        {
            get 
            { 
                return _receiveDate;
            }
            set 
            { 
                _receiveDate = value; 
            }
        }

        private string _aWBNo;
        public string AWBNo
        {
            get 
            { 
                return _aWBNo;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for AWBNo", value, value.ToString());
                _aWBNo = value; 
            }
        }

        private string _userID;
        public string UserID
        {
            get 
            { 
                return _userID;
            }
            set 
            { 
                if (value != null && value.Length > 10)
                    throw new ArgumentOutOfRangeException("Invalid value for UserID", value, value.ToString());
                _userID = value; 
            }
        }

        private DateTime _createDate;
        public DateTime CreateDate
        {
            get 
            { 
                return _createDate;
            }
            set 
            { 
                _createDate = value; 
            }
        }

        private string _remark;
        public string Remark
        {
            get 
            { 
                return _remark;
            }
            set 
            { 
                if (value != null && value.Length > 8000)
                    throw new ArgumentOutOfRangeException("Invalid value for Remark", value, value.ToString());
                _remark = value; 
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
        /// Returns a collection with all DNHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListDNHeader GetDNHeaders()
        {
            return DNHeader.GetDNHeaders("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all DNHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListDNHeader GetDNHeaders(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListDNHeader list_DNHeader = null;
            string key = "Inventory_DNHeader_GetDNHeader_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_DNHeader = (ListDNHeader)data;
            }
            else
            {
                list_DNHeader = DNHeader.GetDNHeaderListFromDNHeaderDetailsList(SiteProvider.Inventory.GetDNHeaders(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_DNHeader);
            }
            return list_DNHeader;
        }

        /// <summary>
        /// Returns the total number of DNHeader
        /// </summary>
        public static int GetDNHeadersCount()
        {
            int DNHeaderCount = 0;
            string key = "Inventory_DNHeader_GetDNHeadersCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                DNHeaderCount = (int)data;
            }
            else
            {
                DNHeaderCount = SiteProvider.Inventory.GetDNHeadersCount();
                BaseInventory.CacheData(key, DNHeaderCount);
            }
            return DNHeaderCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of DNHeader filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DNHeader GetDNHeaderByID(Int64 dNID)
        {
            DNHeader dNHeaderByID = null;
            string key = "Inventory_DNHeader_GetDNHeaderByID_" + dNID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                dNHeaderByID = (DNHeader)data;
            }
            else
            {
                dNHeaderByID = DNHeader.GetDNHeaderFromDNHeaderDetails(SiteProvider.Inventory.GetDNHeaderByID(dNID));
                BaseInventory.CacheData(key, dNHeaderByID);
            }
            return dNHeaderByID;
        }
        
        /// <summary>
        /// Insert a DNHeader and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertDNHeader(DNHeader dnheader)
        {
            int dnid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
                // insert the master DNHeader
                /* 
                   we plug the dnid variable into 
                   any child instance where DNID is required
                */
                dnid = SiteProvider.Inventory.InsertDNHeader(new DNHeaderDetails(
                0,
                dnheader.WarehouseID,
                dnheader.DNNo,
                dnheader.SupplierID,
                dnheader.ReceiveDate,
                dnheader.AWBNo,
                dnheader.UserID,
                dnheader.CreateDate,
                dnheader.Remark));
                
                BizObject.PurgeCacheItems("Inventory_DNHeader");
                ///// scope.Complete();
            /////}
            return dnid;
        }
        
        /// <summary>
        /// Insert a DNHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertDNHeader(int? warehouseID, string dNNo, string supplierID, DateTime receiveDate, string aWBNo, string userID, DateTime createDate, string remark)
        {
            int ret = SiteProvider.Inventory.InsertDNHeader(new DNHeaderDetails(
                0,
                warehouseID,
                dNNo,
                supplierID,
                receiveDate,
                aWBNo,
                userID,
                createDate,
                remark));

            BizObject.PurgeCacheItems("Inventory_DNHeader");
            return ret;
        }
        
        /// <summary>
        /// Update a DNHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateDNHeader(Int64 dNID, int? warehouseID, string dNNo, string supplierID, DateTime receiveDate, string aWBNo, string userID, DateTime createDate, string remark)
        {
            return DNHeader.UpdateDNHeader(new DNHeader(
                dNID,
                warehouseID,
                dNNo,
                supplierID,
                receiveDate,
                aWBNo,
                userID,
                createDate,
                remark));
        }

        /// <summary>
        /// Update a DNHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateDNHeader(DNHeader dNHeader)
        {
            bool ret = SiteProvider.Inventory.UpdateDNHeader(new DNHeaderDetails(
                dNHeader.DNID,
                dNHeader.WarehouseID,
                dNHeader.DNNo,
                dNHeader.SupplierID,
                dNHeader.ReceiveDate,
                dNHeader.AWBNo,
                dNHeader.UserID,
                dNHeader.CreateDate,
                dNHeader.Remark));

            BizObject.PurgeCacheItems("Inventory_DNHeader");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a DNHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteDNHeader(Int64 dNID)
        {
            bool ret = SiteProvider.Inventory.DeleteDNHeader(dNID);

            BizObject.PurgeCacheItems("Inventory_DNHeader");
            return ret;
        }

        /// <summary>
        /// Returns a DNHeader object filled with the data taken from the input DNHeaderDetails
        /// </summary>
        private static DNHeader GetDNHeaderFromDNHeaderDetails(DNHeaderDetails dNHeader)
        {
            return dNHeader != null ? new DNHeader(
                dNHeader.DNID,
                dNHeader.WarehouseID,
                dNHeader.DNNo,
                dNHeader.SupplierID,
                dNHeader.ReceiveDate,
                dNHeader.AWBNo,
                dNHeader.UserID,
                dNHeader.CreateDate,
                dNHeader.Remark) : null;
        }

        /// <summary>
        /// Returns a list of DNHeader objects filled with the data taken from the input list of DNHeaderDetails
        /// </summary>
        internal static ListDNHeader GetDNHeaderListFromDNHeaderDetailsList(DNHeaderDetails.ListDNHeaderDetails recordset)
        {
            ListDNHeader list_dNHeader = new ListDNHeader();
            recordset.ForEach(delegate(DNHeaderDetails record)
            {
                list_dNHeader.Add(DNHeader.GetDNHeaderFromDNHeaderDetails(record));
            });
            return list_dNHeader;
        }
        #endregion
    }
}