using System;
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class LMIDLink2Details : DataAccess
    {
        #region ListLMIDLink2Details custom collection
        public partial class ListLMIDLink2Details : List<LMIDLink2Details>
        {
            public ListLMIDLink2Details() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<LMIDLink2Details> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public LMIDLink2Details()
        {
        }

        public LMIDLink2Details(Int64 orderHeaderID, Int64 orderLineID, decimal? poNo, decimal? itemNoOfPO,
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

        #region Custom properties
        #endregion

        #region child property collections
        #endregion


    }

}
