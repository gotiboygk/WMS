using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class LMIDLink2 : BaseWMS
    {
        #region ListSubContract custom collection
        public partial class ListLMIDLink2 : List<LMIDLink2>
        {
            public ListLMIDLink2() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<LMIDLink2> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public LMIDLink2()
        {
        }

        public LMIDLink2(Int64 orderHeaderID, Int64 orderLineID, decimal? poNo, decimal? itemNoOfPO,
            string lmidParent, Int64 parentID, int parentQty, string lmidChild, Int64 childID, int childQty)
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
            
        }

        public LMIDLink2 Clone()
        {
            LMIDLink2 newLMIDLink2 = new LMIDLink2(
                this.OrderHeaderID,
            this.OrderLineID,
            this.PONo,
            this.ItemNoOfPO,
            this.LMIDParent,
            this.ParentID,
            this.ParentQty,
            this.LMIDChild,
            this.ChildID,
            this.ChildQty);
            return newLMIDLink2;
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
        private long childIDField;
        private int childQtyField;
        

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
        public long ChildID
        {
            get { return this.childIDField; }
            set { this.childIDField = value; }
        }
        public int ChildQty
        {
            get { return this.childQtyField; }
            set { this.childQtyField = value; }
        }
        
        #endregion


        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static LMIDLink2.ListLMIDLink2 GetLMIDLink2ByParentLMID(int whichtable, string LMIDParent, Int64 orderLineID)
        {
            LMIDLink2.ListLMIDLink2 wMS_LMIDLink2 = LMIDLink2.GetListLMIDLink2FromLMIDLink2DetailsList(SiteProvider.WMS.GetLMIDLink2ByParentLMID(whichtable, LMIDParent, orderLineID));
            return wMS_LMIDLink2;
        }


        /// <summary>
        /// Insert a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertLMIDLink2(int whichtable, Int64 orderHeaderID, Int64 orderLineID, decimal? poNo, decimal? itemNoOfPO,
            string lmidParent, Int64 parentID, int parentQty, string lmidChild, Int64 childID, int childQty)
        {
            int ret = SiteProvider.WMS.InsertLMIDLink2(whichtable, new LMIDLink2Details(
                orderHeaderID, orderLineID, poNo, itemNoOfPO,
            lmidParent, parentID, parentQty, lmidChild, childID, childQty));

            return ret;
        }


        private static LMIDLink2 GetLMIDLink2FromLMIDLink2Details(LMIDLink2Details wMS_LMIDLink2)
        {
            return wMS_LMIDLink2 != null ? new LMIDLink2(
                wMS_LMIDLink2.OrderHeaderID,
            wMS_LMIDLink2.OrderLineID,
            wMS_LMIDLink2.PONo,
            wMS_LMIDLink2.ItemNoOfPO,
            wMS_LMIDLink2.LMIDParent,
            wMS_LMIDLink2.ParentID,
            wMS_LMIDLink2.ParentQty,
            wMS_LMIDLink2.LMIDChild,
            wMS_LMIDLink2.ChildID,
            wMS_LMIDLink2.ChildQty) : null;
        }

        internal static LMIDLink2.ListLMIDLink2 GetListLMIDLink2FromLMIDLink2DetailsList(LMIDLink2Details.ListLMIDLink2Details recordset)
        {
            LMIDLink2.ListLMIDLink2 list_wMS_LMIDLink2 = new ListLMIDLink2();
            recordset.ForEach(delegate(LMIDLink2Details record)
            {
                list_wMS_LMIDLink2.Add(LMIDLink2.GetLMIDLink2FromLMIDLink2Details(record));
            });
            return list_wMS_LMIDLink2;
        }
    }
}