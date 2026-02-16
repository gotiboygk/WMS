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
    public partial class DNDetail : BaseInventory
    {
        #region ListDNDetail custom collection
        public partial class ListDNDetail : List<DNDetail>
        {
            public ListDNDetail () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<DNDetail> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public DNDetail() 
        {
        }

        public DNDetail(Int64 dNDetailID, Int64 dNID, string dNNo, string supplierID, int masterLotNo, decimal pONo, string prodCode, string subProdCode, Int64 prodQuantity, Int64 subProdQuantity, string userID, DateTime createDate)
        {
            this.DNDetailID = dNDetailID;
            this.DNID = dNID;
            this.DNNo = dNNo;
            this.SupplierID = supplierID;
            this.MasterLotNo = masterLotNo;
            this.PONo = pONo;
            this.ProdCode = prodCode;
            this.SubProdCode = subProdCode;
            this.ProdQuantity = prodQuantity;
            this.SubProdQuantity = subProdQuantity;
            this.UserID = userID;
            this.CreateDate = createDate;
        }

        public DNDetail Clone() 
        { 
            DNDetail newDNDetail = new DNDetail(
                this.DNDetailID,
                this.DNID,
                this.DNNo,
                this.SupplierID,
                this.MasterLotNo,
                this.PONo,
                this.ProdCode,
                this.SubProdCode,
                this.ProdQuantity,
                this.SubProdQuantity,
                this.UserID,
                this.CreateDate);
            return newDNDetail;
        }
        #endregion

        #region properties
        private Int64 _dNDetailID;
        public Int64 DNDetailID
        {
            get 
            { 
                return _dNDetailID;
            }
            set 
            { 
                _dNDetailID = value; 
            }
        }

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

        private int _masterLotNo;
        public int MasterLotNo
        {
            get 
            { 
                return _masterLotNo;
            }
            set 
            { 
                _masterLotNo = value; 
            }
        }

        private decimal _pONo;
        public decimal PONo
        {
            get 
            { 
                return _pONo;
            }
            set 
            { 
                _pONo = value; 
            }
        }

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

        private string _subProdCode;
        public string SubProdCode
        {
            get 
            { 
                return _subProdCode;
            }
            set 
            { 
                if (value != null && value.Length > 13)
                    throw new ArgumentOutOfRangeException("Invalid value for SubProdCode", value, value.ToString());
                _subProdCode = value; 
            }
        }

        private Int64 _prodQuantity;
        public Int64 ProdQuantity
        {
            get 
            { 
                return _prodQuantity;
            }
            set 
            { 
                _prodQuantity = value; 
            }
        }

        private Int64 _subProdQuantity;
        public Int64 SubProdQuantity
        {
            get 
            { 
                return _subProdQuantity;
            }
            set 
            { 
                _subProdQuantity = value; 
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

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all DNDetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListDNDetail GetDNDetails()
        {
            return DNDetail.GetDNDetails("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all DNDetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListDNDetail GetDNDetails(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListDNDetail list_DNDetail = null;
            string key = "Inventory_DNDetail_GetDNDetails_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_DNDetail = (ListDNDetail)data;
            }
            else
            {
                list_DNDetail = DNDetail.GetDNDetailListFromDNDetailDetailsList(SiteProvider.Inventory.GetDNDetails(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_DNDetail);
            }
            return list_DNDetail;
        }

        /// <summary>
        /// Returns the total number of DNDetail
        /// </summary>
        public static int GetDNDetailsCount()
        {
            int DNDetailCount = 0;
            string key = "Inventory_DNDetail_GetDNDetailsCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                DNDetailCount = (int)data;
            }
            else
            {
                DNDetailCount = SiteProvider.Inventory.GetDNDetailsCount();
                BaseInventory.CacheData(key, DNDetailCount);
            }
            return DNDetailCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of DNDetail filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DNDetail GetDNDetailByID(Int64 dNDetailID)
        {
            DNDetail dNDetailByID = null;
            string key = "Inventory_DNDetail_GetDNDetailByID_" + dNDetailID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                dNDetailByID = (DNDetail)data;
            }
            else
            {
                dNDetailByID = DNDetail.GetDNDetailFromDNDetailDetails(SiteProvider.Inventory.GetDNDetailByID(dNDetailID));
                BaseInventory.CacheData(key, dNDetailByID);
            }
            return dNDetailByID;
        }
        
        /// <summary>
        /// Insert a DNDetail and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertDNDetail(DNDetail dndetail)
        {
            int dndetailid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
                // insert the master DNDetail
                /* 
                   we plug the dndetailid variable into 
                   any child instance where DNDetailID is required
                */

                dndetailid = SiteProvider.Inventory.InsertDNDetail(new DNDetailDetails(
                0,
                dndetail.DNID,
                dndetail.DNNo,
                dndetail.SupplierID,
                dndetail.MasterLotNo,
                dndetail.PONo,
                dndetail.ProdCode,
                dndetail.SubProdCode,
                dndetail.ProdQuantity,
                dndetail.SubProdQuantity,
                dndetail.UserID,
                dndetail.CreateDate));
                
                BizObject.PurgeCacheItems("Inventory_DNDetail");
                /////scope.Complete();
                /////}
            return dndetailid;
        }
        
        /// <summary>
        /// Insert a DNDetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertDNDetail(Int64 dNID, string dNNo, string supplierID, int masterLotNo, decimal pONo, string prodCode, string subProdCode, Int64 prodQuantity, Int64 subProdQuantity, string userID, DateTime createDate)
        {
            int ret = SiteProvider.Inventory.InsertDNDetail(new DNDetailDetails(
                0,
                dNID,
                dNNo,
                supplierID,
                masterLotNo,
                pONo,
                prodCode,
                subProdCode,
                prodQuantity,
                subProdQuantity,
                userID,
                createDate));

            BizObject.PurgeCacheItems("Inventory_DNDetail");
            return ret;
        }
        
        /// <summary>
        /// Update a DNDetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateDNDetail(Int64 dNDetailID, Int64 dNID, string dNNo, string supplierID, int masterLotNo, decimal pONo, string prodCode, string subProdCode, Int64 prodQuantity, Int64 subProdQuantity, string userID, DateTime createDate)
        {
            return DNDetail.UpdateDNDetail(new DNDetail(
                dNDetailID,
                dNID,
                dNNo,
                supplierID,
                masterLotNo,
                pONo,
                prodCode,
                subProdCode,
                prodQuantity,
                subProdQuantity,
                userID,
                createDate));
        }

        /// <summary>
        /// Update a DNDetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateDNDetail(DNDetail dNDetail)
        {
            bool ret = SiteProvider.Inventory.UpdateDNDetail(new DNDetailDetails(
                dNDetail.DNDetailID,
                dNDetail.DNID,
                dNDetail.DNNo,
                dNDetail.SupplierID,
                dNDetail.MasterLotNo,
                dNDetail.PONo,
                dNDetail.ProdCode,
                dNDetail.SubProdCode,
                dNDetail.ProdQuantity,
                dNDetail.SubProdQuantity,
                dNDetail.UserID,
                dNDetail.CreateDate));

            BizObject.PurgeCacheItems("Inventory_DNDetail");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a DNDetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteDNDetail(Int64 dNDetailID)
        {
            bool ret = SiteProvider.Inventory.DeleteDNDetail(dNDetailID);

            BizObject.PurgeCacheItems("Inventory_DNDetail");
            return ret;
        }

        /// <summary>
        /// Returns a DNDetail object filled with the data taken from the input DNDetailDetails
        /// </summary>
        private static DNDetail GetDNDetailFromDNDetailDetails(DNDetailDetails dNDetail)
        {
            return dNDetail != null ? new DNDetail(
                dNDetail.DNDetailID,
                dNDetail.DNID,
                dNDetail.DNNo,
                dNDetail.SupplierID,
                dNDetail.MasterLotNo,
                dNDetail.PONo,
                dNDetail.ProdCode,
                dNDetail.SubProdCode,
                dNDetail.ProdQuantity,
                dNDetail.SubProdQuantity,
                dNDetail.UserID,
                dNDetail.CreateDate) : null;
        }

        /// <summary>
        /// Returns a list of DNDetail objects filled with the data taken from the input list of DNDetailDetails
        /// </summary>
        internal static ListDNDetail GetDNDetailListFromDNDetailDetailsList(DNDetailDetails.ListDNDetailDetails recordset)
        {
            ListDNDetail list_dNDetail = new ListDNDetail();
            recordset.ForEach(delegate(DNDetailDetails record)
            {
                list_dNDetail.Add(DNDetail.GetDNDetailFromDNDetailDetails(record));
            });
            return list_dNDetail;
        }
        #endregion
    }
}