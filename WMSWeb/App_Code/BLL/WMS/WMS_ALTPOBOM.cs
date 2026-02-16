using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class ALTPOBOM : BaseWMS
    {
        #region ListALTPOBOM custom collection
        public partial class ListALTPOBOM : List<ALTPOBOM>
        {
            public ListALTPOBOM() { }
        }

        public static ListALTPOBOM converter(ALTPOBOM[] objects)
        {
            ListALTPOBOM list = new ListALTPOBOM();
            foreach (ALTPOBOM obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region constructors
        public ALTPOBOM()
        {
        }

        public ALTPOBOM(Int64 orderlineid, Int64 productID, Int64? altProductID, int altqty)
        {
            this.OrderLineID=orderlineid;
            this.ProductID=productID;
            this.AltProductID=altProductID;
            this.AltQty=altqty;
        }

        public ALTPOBOM Clone()
        {
            ALTPOBOM newALTPOBOM = new ALTPOBOM(
               this.OrderLineID,
               this.ProductID,
               this.AltProductID,
               this.AltQty);
            return newALTPOBOM;
        }
        #endregion
    }
}