using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;
using System.Web;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class ALTPOBOM : BaseWMS
    {
        #region ListALTPOBOM custom collection
        public partial class ListALTPOBOM : List<ALTPOBOM>
        {
            public ListALTPOBOM() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ALTPOBOM> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public ALTPOBOM()
        {
        }

        public ALTPOBOM(Int64 orderlineid, Int64 ProductID, Int64? AltProductID, int AltQty)
        {
            this.OrderLineID = orderlineid;
            this.ProductID = ProductID;
            this.AltProductID = AltProductID;
            this.AltQty = AltQty;
        }

        public ALTPOBOM Clone()
        {
            ALTPOBOM newBOM = new ALTPOBOM(
                this.OrderLineID, this.ProductID, this.AltProductID, this.AltQty);
            return newBOM;
        }
        #endregion

        #region properties

        private Int64 _orderlineID;
        public Int64 OrderLineID
        {
            get { return this._orderlineID; }
            set { this._orderlineID = value; }

        }
        private Int64 _productID;
        public Int64 ProductID
        {
            get { return this._productID; }
            set { this._productID = value; }
        }
        private Int64? _altProductID;
        public Int64? AltProductID
        {
            get { return this._altProductID; }
            set { this._altProductID = value; }
        }
        private int _altQty;
        public int AltQty
        {
            get { return this._altQty; }
            set { this._altQty = value; }
        }
        #endregion

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListALTPOBOM GetAltBomByOrderlineID(long orderlineid)
        {
            ListALTPOBOM list_BOM = null;
            list_BOM = ALTPOBOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetAltBomByOrderlineID(orderlineid));
            return list_BOM;
        }


        internal static ListALTPOBOM GetBOMListFromBOMDetailsList(ALTPOBOMDetails.ListALTPOBOMDetails recordset)
        {
            ListALTPOBOM list_wMS_BOM = new ListALTPOBOM();
            recordset.ForEach(delegate(ALTPOBOMDetails record)
            {
                list_wMS_BOM.Add(ALTPOBOM.GetBOMFromBOMDetails(record));
            });
            return list_wMS_BOM;
        }

        private static ALTPOBOM GetBOMFromBOMDetails(ALTPOBOMDetails wMS_BOM)
        {
            return wMS_BOM != null ? new ALTPOBOM(
                wMS_BOM.OrderLineID ,wMS_BOM.ProductID , wMS_BOM.AltProductID ,wMS_BOM.AltQty
                ) : null;
        }
    }
}
