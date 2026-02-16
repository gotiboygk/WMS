using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class SubContract : BaseWMS
    {
        #region ListSubContract custom collection
        public partial class ListSubContract : List<SubContract>
        {
            public ListSubContract() { }
        }

        private static ListSubContract converter(SubContract[] objects)
        {
            ListSubContract list = new ListSubContract();
            foreach (SubContract obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }

        #endregion

        #region constructors
        public SubContract()
        {
        }

        public SubContract(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? ProductID, decimal? ProdReqQty, decimal? ProdRecQty, string OutProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive)
        {
            this.OrderLineID = orderLineID;
            this.OrderHeaderID = orderHeaderID;
            this.ProductID = ProductID;
            this.PONo = PONo;
            this.ItemNoOfPO = ItemNoOfPO;
            this.ProdRecQty = ProdRecQty;
            this.ProdReqQty = ProdReqQty;
            this.OutProdDesc = OutProdDesc;
            this.UpdateUser = updatedBy;
            this.UpdateDate = UpdateDate;
            this.CreateUser = createdBy;
            this.CreateDate = CreateDate;
            this.IsActive = IsActive;
        }

        public SubContract Clone()
        {
            SubContract newSubContract = new SubContract(
                this.OrderLineID,
                this.OrderHeaderID,
                this.PONo,
                this.ItemNoOfPO,
                this.ProductID ,
            this.ProdReqQty,
            this.ProdRecQty ,
            this.OutProdDesc,
            this.CreateUser,
            this.CreateDate,
            this.UpdateUser ,
            this.UpdateDate,
            this.IsActive);
            return newSubContract;
        }
        #endregion


        

        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>

        public static SubContract.ListSubContract GetSubContracts(string sortExpression, int startRowIndex, int maximumRows)
        {
            return null;
            //return converter(WMSServiceProxy.GetSubContracts(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetSubContractsCount()
        {
            return 0;
            //return WMSServiceProxy.GetSubContractsCount();
        }




        /// <summary>
        ///  Returns a collection with all OrderLine by OrderHeaderID
        /// </summary>        
        public static SubContract.ListSubContract GetSubContractsOrderHeaderID(Int64 orderHeaderID)
        {
            return GetSubContractsOrderHeaderID(orderHeaderID, "", 0, MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all OrderLine by OrderHeaderID
        /// </summary>        
        public static SubContract.ListSubContract GetSubContractsOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return null;
            //return converter(WMSServiceProxy.GetSubContractsOrderHeaderID(orderHeaderID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>

        public static int GetSubContractaOrderHeaderIDCount(Int64 orderHeaderID)
        {
            return 0;
            //return WMSServiceProxy.GetSubContractsOrderHeaderIDCount(orderHeaderID);
        }


        /// <summary>
        /// Returns an object of OrderLine filtered by id
        /// </summary>

        public static SubContract GetSubContractOrderLineByID(Int64 orderLineID)
        {
            return WMSServiceProxy.GetSubContractOrderLineByID(orderLineID);
        }


        /// <summary>
        /// Insert a OrderLine
        /// </summary>

        public static int InsertSubContractOrderLine1(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? ProductID, decimal? ProdReqQty, decimal? ProdRecQty, string OutProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive)
        {

            return WMSServiceProxy.InsertSubContractOrderLine1(orderLineID,
                orderHeaderID
                , PONo, ItemNoOfPO,
                ProductID,
            ProdReqQty,
            ProdRecQty,
            OutProdDesc,
           createdBy,
            createDate,
            updatedBy,
            updatedDate,
            IsActive);
        }

        public static int InsertSubContractOrderLine(SubContract wMS_SubContract)
        {
            return WMSServiceProxy.InsertSubContractOrderLine(wMS_SubContract);
        }
        /// <summary>
        /// Update a OrderLine
        /// </summary>

        public static bool UpdateSubContractOrderLine(SubContract wMS_SubContract)
        {
            return WMSServiceProxy.UpdateSubContractOrderLine(wMS_SubContract);
        }

        public static bool UpdateSubContractOrderLine1(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? ProductID, decimal? ProdReqQty, decimal? ProdRecQty, string OutProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive)
        {
            return WMSServiceProxy.UpdateSubContractOrderLine1(orderLineID,
                orderHeaderID
                , PONo, ItemNoOfPO,
                ProductID,
            ProdReqQty,
            ProdRecQty,
            OutProdDesc,
            createdBy,
            createDate,
            updatedBy,
            updatedDate,
            IsActive);
        }
        public static bool DeleteSubContractOrderHeaderID(long orderheaderid)
        {
            return WMSServiceProxy.DeleteSubContractOrderHeaderID(orderheaderid);
        }

        public static BOM.ListBOM GetBOMsPOLevel1(long orderlineid)
        {
            BOM[] bomarray=WMSServiceProxy.GetBOMsPOLevel1(orderlineid);
            BOM.ListBOM bomlist = new BOM.ListBOM();
            foreach (BOM oBom in bomarray)
            {
                bomlist.Add(oBom);
            }
            return bomlist;
        }
        #region custom methods
       #endregion
    }
}