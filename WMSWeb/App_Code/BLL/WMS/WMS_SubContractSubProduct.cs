using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class SubContractSubProduct : BaseWMS
    {
        #region ListSubContract custom collection
        public partial class ListSubContractSubProduct : List<SubContractSubProduct>
        {
            public ListSubContractSubProduct() { }
        }

        private static ListSubContractSubProduct converter(SubContractSubProduct[] objects)
        {
            ListSubContractSubProduct list = new ListSubContractSubProduct();
            foreach (SubContractSubProduct obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }

        #endregion

        #region constructors
        public SubContractSubProduct()
        {
        }

        public SubContractSubProduct(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? SubProductID, decimal? SubProdReqQty, decimal? SubProdRecQty, string OutSubProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive, long? AltProductID, int AltQty)
        {
            this.OrderLineID = orderLineID;
            this.OrderHeaderID = orderHeaderID;
            this.ItemNoOfPO = ItemNoOfPO;
            this.SubProductID = SubProductID;
            this.PONo = PONo;
            this.SubProdRecQty = SubProdRecQty;
            this.SubProdReqQty = SubProdReqQty;
            this.OutSubProdDesc = OutSubProdDesc;
            this.UpdateUser = updatedBy;
            this.UpdateDate = UpdateDate;
            this.CreateUser = createdBy;
            this.CreateDate = CreateDate;
            this.IsActive = IsActive;
            this.AltProductID = AltProductID;
            this.AltQty = AltQty;
        }

        public SubContractSubProduct Clone()
        {
            SubContractSubProduct newSubContract = new SubContractSubProduct(
                this.OrderLineID,
                this.OrderHeaderID,
                this.PONo,
                this.ItemNoOfPO,
            this.SubProductID,
            this.SubProdReqQty,
            this.SubProdRecQty,
            this.OutSubProdDesc,
            this.CreateUser,
            this.CreateDate,
            this.UpdateUser,
            this.UpdateDate,
            this.IsActive,
            this.AltProductID, this.AltQty);
            return newSubContract;
        }
        #endregion




        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>

        public static SubContractSubProduct.ListSubContractSubProduct GetSubContractsSubProduct(string sortExpression, int startRowIndex, int maximumRows)
        {
            return null;
            //return converter(WMSServiceProxy.GetSubContractsSubProduct(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetSubContractsSubProductCount()
        {
            return 0;
            //return WMSServiceProxy.GetSubContractsSubProductCount();
        }




        /// <summary>
        ///  Returns a collection with all OrderLine by OrderHeaderID
        /// </summary>        
        public static SubContractSubProduct.ListSubContractSubProduct GetSubContractsSubProductOrderHeaderID(Int64 orderHeaderID)
        {
            return GetSubContractsSubProductOrderHeaderID(orderHeaderID, "", 0, MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by OrderHeaderID
        /// </summary>        
        public static SubContractSubProduct.ListSubContractSubProduct GetSubContractsSubProductOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return null;
            //return converter(WMSServiceProxy.GetSubContractsSubProductOrderHeaderID(orderHeaderID, sortExpression, startRowIndex, maximumRows));
        }

        public static SubContractSubProduct.ListSubContractSubProduct GetSubContractSubProductOrderLinesOrderLineID(Int64 orderLineid)
        {
            return GetSubContractSubProductOrderLinesOrderLineID(orderLineid, "", 0, MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by OrderHeaderID
        /// </summary>        
        public static SubContractSubProduct.ListSubContractSubProduct GetSubContractSubProductOrderLinesOrderLineID(Int64 orderLineid, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetSubContractSubProductOrderLinesOrderLineID(orderLineid, sortExpression, startRowIndex, MAXROWS));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetSubContractaSubProductOrderHeaderIDCount(Int64 orderHeaderID)
        {
            return 0;
            //return WMSServiceProxy.GetSubContractsSubProductOrderHeaderIDCount(orderHeaderID);
        }


        /// <summary>
        /// Returns an object of OrderLine filtered by id
        /// </summary>

        public static SubContractSubProduct GetSubContractSubProductOrderLineByID(Int64 orderLineID, Int64 subProductID)
        {
            return WMSServiceProxy.GetSubContractSubProductOrderLineByID(orderLineID, subProductID);
        }


        /// <summary>
        /// Insert a OrderLine
        /// </summary>

        public static int InsertSubContractSubProductOrderLine1(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? SubProductID, decimal? SubProdReqQty, decimal? SubProdRecQty, string OutSubProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive, long? AltProductID, int AltQty)
        {

            return WMSServiceProxy.InsertSubContractSubProductOrderLine1(orderLineID,
                orderHeaderID
                , PONo, ItemNoOfPO,
                  SubProductID,
                SubProdReqQty,
            SubProdRecQty,
            OutSubProdDesc,
            createdBy,
            createDate,
            updatedBy,
            updatedDate,
            IsActive, AltProductID, AltQty);
        }

        public static int InsertSubContractSubProductOrderLine(SubContractSubProduct wMS_SubContract)
        {
            return WMSServiceProxy.InsertSubContractSubProductOrderLine(wMS_SubContract);
        }
        /// <summary>
        /// Update a OrderLine
        /// </summary>

        public static bool UpdateSubContractSubProductOrderLine(SubContractSubProduct wMS_SubContract)
        {
            return WMSServiceProxy.UpdateSubContractSubProductOrderLine(wMS_SubContract);
        }

        public static bool UpdateSubContractSubProductOrderLine1(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? SubProductID, decimal? SubProdReqQty, decimal? SubProdRecQty, string OutSubProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive, long? AltProductID, int AltQty)
        {
            return WMSServiceProxy.UpdateSubContractSubProductOrderLine1(orderLineID,
                orderHeaderID
                , PONo,
                ItemNoOfPO,
            SubProductID,
            SubProdReqQty,
            SubProdRecQty,
            OutSubProdDesc,
            createdBy,
            createDate,
            updatedBy,
            updatedDate,
            IsActive, AltProductID, AltQty);
        }
        public static bool DeleteSubContractSubProductOrderHeaderID(long orderheaderid)
        {
            return WMSServiceProxy.DeleteSubContractSubProductOrderHeaderID(orderheaderid);
        }

        public static ALTPOBOM.ListALTPOBOM GetAltBomByOrderlineID(long orderlineid)
        {
            return ALTPOBOM.converter(WMSServiceProxy.GetAltBomByOrderlineID(orderlineid));
        }

        public static int GetAltProductIDCount(long altProductID)
        {
            return WMSServiceProxy.GetAltProductIDCount(altProductID);
        }

        #region custom methods
        #endregion
    }
}