using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class LMIDLink2 : BaseWMS
    {
        #region ListLMIDLink2 custom collection
        public partial class ListLMIDLink2 : List<LMIDLink2>
        {
            public ListLMIDLink2() { }
        }

        private static ListLMIDLink2 converter(LMIDLink2[] objects)
        {
            ListLMIDLink2 list = new ListLMIDLink2();
            foreach (LMIDLink2 obj in objects)
            {
                list.Add(obj);
            }
            return list;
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

        public static int InsertLMIDLink2(int whichtable, LMIDLink2 temp)
        {
            return WMSServiceProxy.InsertLMIDLink2(whichtable, temp.OrderHeaderID, temp.OrderLineID, temp.PONo, temp.ItemNoOfPO,
                temp.LMIDParent, temp.ParentID, temp.ParentQty, temp.LMIDChild, temp.ChildID, temp.ChildQty);
        }

        public static LMIDLink2.ListLMIDLink2 GetLMIDLink2ByParentLMID(int whichtable, string LMIDParent, Int64 orderLineID)
        {
            return converter(WMSServiceProxy.GetLMIDLink2ByParentLMID(whichtable, LMIDParent, orderLineID));
        }
    }
}