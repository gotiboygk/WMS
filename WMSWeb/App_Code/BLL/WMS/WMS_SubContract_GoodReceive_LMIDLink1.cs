using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Data;

namespace QI.BLL.WMS
{
    public partial class LMIDLink1 : BaseWMS
    {
        #region ListLMIDLink1 custom collection
        public partial class ListLMIDLink1 : List<LMIDLink1>
        {
            public ListLMIDLink1() { }
        }

        private static ListLMIDLink1 converter(LMIDLink1[] objects)
        {
            ListLMIDLink1 list = new ListLMIDLink1();
            foreach (LMIDLink1 obj in objects)
            {
                list.Add(obj);
            }
            return list;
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
                this.OrderHeaderID ,
            this.OrderLineID ,
            this.PONo ,
            this.ItemNoOfPO ,
            this.LMIDParent ,
            this.ParentID ,
            this.ParentQty ,
            this.LMIDChild ,
            this.ChildID ,
            this.ChildQty ,
            this.BomQty ,
            this.LMIDAltChild ,
            this.AltChildID ,
            this.AltChildQty ,
            this.AltBomQty, this.CreateDate, this.CancelQty, this.ID);
            return newLMIDLink1;
            
        }
        #endregion

        public static int InsertLMIDLink1(LMIDLink1 temp)
        {
            return WMSServiceProxy.InsertLMIDLink1(temp.OrderHeaderID, temp.OrderLineID, temp.PONo, temp.ItemNoOfPO,
                temp.LMIDParent, temp.ParentID, temp.ParentQty, temp.LMIDChild, temp.ChildID, temp.ChildQty, temp.BomQty,
                temp.LMIDAltChild, temp.AltChildID, temp.AltChildQty, temp.AltBomQty);
        }

        public static LMIDLink1.ListLMIDLink1 GetLMIDLink1ByParentLMID(string LMIDParent, Int64 orderLineID)
        {
            return converter(WMSServiceProxy.GetLMIDLink1ByParentLMID(LMIDParent, orderLineID));
        }
        public static DataSet GetLMIDLink1ByBatchNo(string batchno)
        {
            return WMSServiceProxy.GetLMIDLink1ByBatchNo(batchno);
        }

        public static DataSet GetLMIDLink1ByProduct(Int64 Product, DateTime datefrom, DateTime dateto)
        {
            return WMSServiceProxy.GetLMIDLink1ByProduct(Product, datefrom, dateto);
        }
        public static int UpdateCancelQty(Int64 ID, int CancelQty)
        {
            return WMSServiceProxy.UpdateCancelQty(ID, CancelQty);
        }
    }
}