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
    public partial class LMIDLink1 : BaseWMS
    {
        #region ListSubContract custom collection
        public partial class ListLMIDLink1 : List<LMIDLink1>
        {
            public ListLMIDLink1() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<LMIDLink1> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public LMIDLink1()
        {
        }

        public LMIDLink1(Int64 orderHeaderID, Int64 orderLineID, decimal? poNo, decimal? itemNoOfPO,
            string lmidParent, Int64 parentID, int parentQty, string lmidChild, Int64? childID, int? childQty, int? bomQty,
            string lmidAltChild, Int64? altChildID, int? altChildQty, int? altBomQty, DateTime createDate, int? cancelQty, long? id)
        {
            this.OrderHeaderID = orderHeaderID;
            this.OrderLineID = orderLineID;
            this.PONo = poNo;
            this.ItemNoOfPO = itemNoOfPO;
            this.LMIDParent = lmidParent;
            this.ParentID = parentID;
            this.ParentQty = parentQty;
            this.LMIDChild = lmidChild;
            this.ChildID = childID;
            this.ChildQty = childQty;
            this.BomQty = bomQty;
            this.LMIDAltChild = lmidAltChild;
            this.AltChildID = altChildID;
            this.AltChildQty = altChildQty;
            this.AltBomQty = altBomQty;
            this.CreateDate = createDate;
            this.CancelQty = cancelQty;
            this.ID = id;
        }

        public LMIDLink1 Clone()
        {
            LMIDLink1 newLMIDLink1 = new LMIDLink1(
                this.OrderHeaderID,
            this.OrderLineID,
            this.PONo,
            this.ItemNoOfPO,
            this.LMIDParent,
            this.ParentID,
            this.ParentQty,
            this.LMIDChild,
            this.ChildID,
            this.ChildQty,
            this.BomQty,
            this.LMIDAltChild,
            this.AltChildID,
            this.AltChildQty,
            this.AltBomQty, this.CreateDate, this.CancelQty, this.ID);
            return newLMIDLink1;
        }
        #endregion

        #region properties
        private long orderHeaderIDField;
        private long orderLineIDField;
        private decimal? poNOField;
        private decimal? itemNoOfPOField;
        private string lmidParentField;
        private long parentIDField;
        private int parentQtyField;
        private string lmidChildField;
        private long? childIDField;
        private int? childQtyField;
        private int? bomQtyField;
        private string lmidAltChildField;
        private long? AltChildIDField;
        private int? AltChildQtyField;
        private int? AltBomQtyField;
        private DateTime createDateField;
        private int? cancelQtyField;
        private long? idField;

        public DateTime CreateDate
        {
            get { return this.createDateField; }
            set { this.createDateField = value; }
        }
        public int? CancelQty
        {
            get { return this.cancelQtyField; }
            set { this.cancelQtyField = value; }
        }
        public long? ID
        {
            get { return this.idField; }
            set { this.idField = value; }
        }
        public long OrderHeaderID
        {
            get { return this.orderHeaderIDField; }
            set { this.orderHeaderIDField = value; }
        }
        public long OrderLineID
        {
            get { return this.orderLineIDField; }
            set { this.orderLineIDField = value; }
        }
        public decimal? PONo
        {
            get { return this.poNOField; }
            set { this.poNOField = value; }
        }
        public decimal? ItemNoOfPO
        {
            get { return this.itemNoOfPOField; }
            set { this.itemNoOfPOField = value; }
        }
        public string LMIDParent
        {
            get { return this.lmidParentField; }
            set { this.lmidParentField = value; }
        }
        public long ParentID
        {
            get { return this.parentIDField; }
            set { this.parentIDField = value; }
        }
        public int ParentQty
        {
            get { return this.parentQtyField; }
            set { this.parentQtyField = value; }
        }
        public string LMIDChild
        {
            get { return this.lmidChildField; }
            set { this.lmidChildField = value; }
        }
        public long? ChildID
        {
            get { return this.childIDField; }
            set { this.childIDField = value; }
        }
        public int? ChildQty
        {
            get { return this.childQtyField; }
            set { this.childQtyField = value; }
        }
        public int? BomQty
        {
            get { return this.bomQtyField; }
            set { this.bomQtyField = value; }
        }
        public string LMIDAltChild
        {
            get { return this.lmidAltChildField; }
            set { this.lmidAltChildField = value; }
        }
        public long? AltChildID
        {
            get { return this.AltChildIDField; }
            set { this.AltChildIDField = value; }
        }
        public int? AltChildQty
        {
            get { return this.AltChildQtyField; }
            set { this.AltChildQtyField = value; }
        }
        public int? AltBomQty
        {
            get { return this.AltBomQtyField; }
            set { this.AltBomQtyField = value; }
        }
        #endregion

        
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static LMIDLink1.ListLMIDLink1 GetLMIDLink1ByParentLMID(string LMIDParent, Int64 orderLineID)
        {
            LMIDLink1.ListLMIDLink1 wMS_LMIDLink1 = LMIDLink1.GetListLMIDLink1FromLMIDLink1DetailsList(SiteProvider.WMS.GetLMIDLink1ByParentLMID(LMIDParent, orderLineID));
            return wMS_LMIDLink1;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DataSet GetLMIDLink1ByBatchNo(string BatchNo)
        {
            return SiteProvider.WMS.GetLMIDLink1ByBatchNo(BatchNo);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DataSet GetLMIDLink1ByProduct(Int64 Product, DateTime datefrom, DateTime dateto)
        {
            return SiteProvider.WMS.GetLMIDLink1ByProduct(Product, datefrom, dateto);
        }

        /// <summary>
        /// Insert a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertLMIDLink1(Int64 orderHeaderID, Int64 orderLineID, decimal? poNo, decimal? itemNoOfPO,
            string lmidParent, Int64 parentID, int parentQty, string lmidChild, Int64? childID, int? childQty, int? bomQty,
            string lmidAltChild, Int64? altChildID, int? altChildQty, int? altBomQty)
        {
            int ret = SiteProvider.WMS.InsertLMIDLink1(new LMIDLink1Details(
                orderHeaderID,orderLineID,poNo,itemNoOfPO,
            lmidParent, parentID, parentQty, lmidChild, childID, childQty, bomQty,
            lmidAltChild, altChildID, altChildQty,altBomQty,DateTime.Now, 0, null));

            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static int UpdateCancelQty(Int64 ID, int CancelQty)
        {
            return SiteProvider.WMS.UpdateCancelQty(ID, CancelQty);
        }

        private static LMIDLink1 GetLMIDLink1FromLMIDLink1Details(LMIDLink1Details wMS_LMIDLink1)
        {
            return wMS_LMIDLink1 != null ? new LMIDLink1(
                wMS_LMIDLink1.OrderHeaderID,
            wMS_LMIDLink1.OrderLineID,
            wMS_LMIDLink1.PONo,
            wMS_LMIDLink1.ItemNoOfPO,
            wMS_LMIDLink1.LMIDParent,
            wMS_LMIDLink1.ParentID,
            wMS_LMIDLink1.ParentQty,
            wMS_LMIDLink1.LMIDChild,
            wMS_LMIDLink1.ChildID,
            wMS_LMIDLink1.ChildQty,
            wMS_LMIDLink1.BomQty,
            wMS_LMIDLink1.LMIDAltChild,
            wMS_LMIDLink1.AltChildID,
            wMS_LMIDLink1.AltChildQty,
            wMS_LMIDLink1.AltBomQty, wMS_LMIDLink1.CreateDate, wMS_LMIDLink1.CancelQty, wMS_LMIDLink1.ID) : null;
        }

        internal static LMIDLink1.ListLMIDLink1 GetListLMIDLink1FromLMIDLink1DetailsList(LMIDLink1Details.ListLMIDLink1Details recordset)
        {
            LMIDLink1.ListLMIDLink1 list_wMS_LMIDLink1 = new ListLMIDLink1();
            recordset.ForEach(delegate(LMIDLink1Details record)
            {
                list_wMS_LMIDLink1.Add(LMIDLink1.GetLMIDLink1FromLMIDLink1Details(record));
            });
            return list_wMS_LMIDLink1;
        }
    }
}