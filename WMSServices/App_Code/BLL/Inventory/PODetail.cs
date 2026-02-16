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
    public partial class PODetail : BaseInventory
    {
        #region ListPODetail custom collection
        public partial class ListPODetail : List<PODetail>
        {
            public ListPODetail () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<PODetail> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public PODetail() 
        {
        }

        public PODetail(Int64 pODetailID, decimal pONo, string supplierID, int masterLotNo, string prodCode, string subProdCode, Int64 prodQuantity, Int64 subProdQuantity, decimal unitPrice, decimal mintingCost, string userID, DateTime createDate)
        {
            this.PODetailID = pODetailID;
            this.PONo = pONo;
            this.SupplierID = supplierID;
            this.MasterLotNo = masterLotNo;
            this.ProdCode = prodCode;
            this.SubProdCode = subProdCode;
            this.ProdQuantity = prodQuantity;
            this.SubProdQuantity = subProdQuantity;
            this.UnitPrice = unitPrice;
            this.MintingCost = mintingCost;
            this.UserID = userID;
            this.CreateDate = createDate;
        }

        public PODetail Clone() 
        { 
            PODetail newPODetail = new PODetail(
                this.PODetailID,
                this.PONo,
                this.SupplierID,
                this.MasterLotNo,
                this.ProdCode,
                this.SubProdCode,
                this.ProdQuantity,
                this.SubProdQuantity,
                this.UnitPrice,
                this.MintingCost,
                this.UserID,
                this.CreateDate);
            return newPODetail;
        }
        #endregion

        #region properties
        private Int64 _pODetailID;
        public Int64 PODetailID
        {
            get 
            { 
                return _pODetailID;
            }
            set 
            { 
                _pODetailID = value; 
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

        private decimal _unitPrice;
        public decimal UnitPrice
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

        private decimal _mintingCost;
        public decimal MintingCost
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

        private POHeader _poheaderPONoSupplierIDMasterLotNo = null;
        [XmlIgnore]
        public POHeader POHeaderByPONoSupplierIDMasterLotNo
        {
            get {
                if (_poheaderPONoSupplierIDMasterLotNo == null )
                    _poheaderPONoSupplierIDMasterLotNo = POHeader.GetPOHeaderByID((decimal)this.PONo, (string)this.SupplierID, (int)this.MasterLotNo);
                return _poheaderPONoSupplierIDMasterLotNo;
            }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all PODetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPODetail GetPODetails()
        {
            return PODetail.GetPODetails("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all PODetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPODetail GetPODetails(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPODetail list_PODetail = null;
            string key = "Inventory_PODetail_GetPODetails_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_PODetail = (ListPODetail)data;
            }
            else
            {
                list_PODetail = PODetail.GetPODetailListFromPODetailDetailsList(SiteProvider.Inventory.GetPODetails(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_PODetail);
            }
            return list_PODetail;
        }

        /// <summary>
        /// Returns the total number of PODetail
        /// </summary>
        public static int GetPODetailsCount()
        {
            int PODetailCount = 0;
            string key = "Inventory_PODetail_GetPODetailsCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                PODetailCount = (int)data;
            }
            else
            {
                PODetailCount = SiteProvider.Inventory.GetPODetailsCount();
                BaseInventory.CacheData(key, PODetailCount);
            }
            return PODetailCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all PODetail by PONoSupplierIDMasterLotNo
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPODetail GetPODetailsPONoSupplierIDMasterLotNo(decimal pONo, string supplierID, int masterLotNo)
        {
            return PODetail.GetPODetailsPONoSupplierIDMasterLotNo(pONo, supplierID, masterLotNo, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPODetail GetPODetailsPONoSupplierIDMasterLotNo(decimal pONo, string supplierID, int masterLotNo, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPODetail list_PODetail = null;

            string key = "Inventory_PODetailGetPODetailsPONoSupplierIDMasterLotNoPONo_SupplierID_MasterLotNo_" + pONo.ToString() + "_" + supplierID.ToString() + "_" + masterLotNo.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_PODetail = (ListPODetail)data;
            }
            else
            {
                list_PODetail = PODetail.GetPODetailListFromPODetailDetailsList(SiteProvider.Inventory.GetPODetailsPONoSupplierIDMasterLotNo(pONo, supplierID, masterLotNo, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_PODetail);
            }
            return list_PODetail;
        }

        /// <summary>
        /// Returns the total number of PODetail
        /// </summary>
        public static int GetPODetailsPONoSupplierIDMasterLotNoCount(decimal pONo, string supplierID, int masterLotNo)
        {
            int PODetailCount = 0;
            string key = "Inventory_PODetailGetPODetailsPONoSupplierIDMasterLotNoPONo_SupplierID_MasterLotNo_" + pONo.ToString() + "_" + supplierID.ToString() + "_" + masterLotNo.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                PODetailCount = (int)data;
            }
            else
            {
                PODetailCount = SiteProvider.Inventory.GetPODetailsPONoSupplierIDMasterLotNoCount(pONo, supplierID, masterLotNo);
                BaseInventory.CacheData(key, PODetailCount);
            }
            return PODetailCount;
        }
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of PODetail filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static PODetail GetPODetailByID(Int64 pODetailID)
        {
            PODetail pODetailByID = null;
            string key = "Inventory_PODetail_GetPODetailByID_" + pODetailID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                pODetailByID = (PODetail)data;
            }
            else
            {
                pODetailByID = PODetail.GetPODetailFromPODetailDetails(SiteProvider.Inventory.GetPODetailByID(pODetailID));
                BaseInventory.CacheData(key, pODetailByID);
            }
            return pODetailByID;
        }
        
        /// <summary>
        /// Insert a PODetail and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertPODetail(PODetail podetail)
        {
            int podetailid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
                // insert the master PODetail
                /* 
                   we plug the podetailid variable into 
                   any child instance where PODetailID is required
                */
                podetailid = SiteProvider.Inventory.InsertPODetail(new PODetailDetails(
                0,
                podetail.PONo,
                podetail.SupplierID,
                podetail.MasterLotNo,
                podetail.ProdCode,
                podetail.SubProdCode,
                podetail.ProdQuantity,
                podetail.SubProdQuantity,
                podetail.UnitPrice,
                podetail.MintingCost,
                podetail.UserID,
                podetail.CreateDate));
                
                BizObject.PurgeCacheItems("Inventory_PODetail");
                /////scope.Complete();
            /////}
            return podetailid;
        }
        
        /// <summary>
        /// Insert a PODetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertPODetail(decimal pONo, string supplierID, int masterLotNo, string prodCode, string subProdCode, Int64 prodQuantity, Int64 subProdQuantity, decimal unitPrice, decimal mintingCost, string userID, DateTime createDate)
        {
            int ret = SiteProvider.Inventory.InsertPODetail(new PODetailDetails(
                0,
                pONo,
                supplierID,
                masterLotNo,
                prodCode,
                subProdCode,
                prodQuantity,
                subProdQuantity,
                unitPrice,
                mintingCost,
                userID,
                createDate));

            BizObject.PurgeCacheItems("Inventory_PODetail");
            return ret;
        }
        
        /// <summary>
        /// Update a PODetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdatePODetail(Int64 pODetailID, decimal pONo, string supplierID, int masterLotNo, string prodCode, string subProdCode, Int64 prodQuantity, Int64 subProdQuantity, decimal unitPrice, decimal mintingCost, string userID, DateTime createDate)
        {
            return PODetail.UpdatePODetail(new PODetail(
                pODetailID,
                pONo,
                supplierID,
                masterLotNo,
                prodCode,
                subProdCode,
                prodQuantity,
                subProdQuantity,
                unitPrice,
                mintingCost,
                userID,
                createDate));
        }

        /// <summary>
        /// Update a PODetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdatePODetail(PODetail pODetail)
        {
            bool ret = SiteProvider.Inventory.UpdatePODetail(new PODetailDetails(
                pODetail.PODetailID,
                pODetail.PONo,
                pODetail.SupplierID,
                pODetail.MasterLotNo,
                pODetail.ProdCode,
                pODetail.SubProdCode,
                pODetail.ProdQuantity,
                pODetail.SubProdQuantity,
                pODetail.UnitPrice,
                pODetail.MintingCost,
                pODetail.UserID,
                pODetail.CreateDate));

            BizObject.PurgeCacheItems("Inventory_PODetail");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a PODetail
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeletePODetail(Int64 pODetailID)
        {
            bool ret = SiteProvider.Inventory.DeletePODetail(pODetailID);

            BizObject.PurgeCacheItems("Inventory_PODetail");
            return ret;
        }

        /// <summary>
        /// Returns a PODetail object filled with the data taken from the input PODetailDetails
        /// </summary>
        private static PODetail GetPODetailFromPODetailDetails(PODetailDetails pODetail)
        {
            return pODetail != null ? new PODetail(
                pODetail.PODetailID,
                pODetail.PONo,
                pODetail.SupplierID,
                pODetail.MasterLotNo,
                pODetail.ProdCode,
                pODetail.SubProdCode,
                pODetail.ProdQuantity,
                pODetail.SubProdQuantity,
                pODetail.UnitPrice,
                pODetail.MintingCost,
                pODetail.UserID,
                pODetail.CreateDate) : null;
        }

        /// <summary>
        /// Returns a list of PODetail objects filled with the data taken from the input list of PODetailDetails
        /// </summary>
        internal static ListPODetail GetPODetailListFromPODetailDetailsList(PODetailDetails.ListPODetailDetails recordset)
        {
            ListPODetail list_pODetail = new ListPODetail();
            recordset.ForEach(delegate(PODetailDetails record)
            {
                list_pODetail.Add(PODetail.GetPODetailFromPODetailDetails(record));
            });
            return list_pODetail;
        }
        #endregion
    }
}