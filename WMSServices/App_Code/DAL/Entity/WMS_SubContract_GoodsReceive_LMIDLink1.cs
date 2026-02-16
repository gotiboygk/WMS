/// <summary>
/// Summary description for WMS_SubContractDetails
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class LMIDLink1Details : DataAccess
    {
        #region ListLMIDLink1Details custom collection
        public partial class ListLMIDLink1Details : List<LMIDLink1Details>
        {
            public ListLMIDLink1Details() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<LMIDLink1Details> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public LMIDLink1Details()
        {
        }

        public LMIDLink1Details(Int64 orderHeaderID, Int64 orderLineID, decimal? poNo, decimal? itemNoOfPO,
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

        #region Custom properties
        #endregion

        #region child property collections
        #endregion


    }

}
