using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class ALTORDBOM : BaseWMS
    {
        #region ListPOBOM custom collection
        public partial class ListALTORDBOM : List<ALTORDBOM>
        {
            public ListALTORDBOM() { }
        }

        private static ListALTORDBOM converter(ALTORDBOM[] objects)
        {
            ListALTORDBOM list = new ListALTORDBOM();
            foreach (ALTORDBOM obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region constructors

        public long ProductID { get; set; }
        public long? AssemblyID { get; set; }
        public int Qty { get; set; }
        public int RootQty { get; set; }
        public int Level { get; set; }
        public string Path { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? AltProductID { get; set; }
        public int AltQty { get; set; }
        public string DefaultLookUpText { get; set; }
        public ProductSuppliment ProductSupplimentByAssemblyID { get; set; }
        public ProductSuppliment ProductSupplimentByProductID { get; set; }
        public ProductSuppliment ProductSupplimentByAltProductID { get; set; }

        public ALTORDBOM()
        {
        }

        public ALTORDBOM(Int64 productID, Int64? assemblyID, int qty, int rootQty, int level, string path, DateTime? updatedDate, Int64? altProductID, int altqty)
        {
            this.ProductID = productID;
            this.AssemblyID = assemblyID;
            this.Qty = qty;
            this.RootQty = rootQty;
            this.Level = level;
            this.Path = path;
            this.UpdatedDate = updatedDate;
            this.AltProductID = altProductID;
            this.AltQty = altqty;

        }

        public ALTORDBOM Clone()
        {
            ALTORDBOM newBOM = new ALTORDBOM(
                this.ProductID,
                this.AssemblyID,
                this.Qty,
                this.RootQty,
                this.Level,
                this.Path,
                this.UpdatedDate,
                this.AltProductID,
                this.AltQty);
            return newBOM;
        }
        #endregion

        private BOM.ListBOM _bomlist = null;
        /// <summary>
        ///  Nothing fetch from Database, ita a temparary Property for Presentation Purpose.
        /// </summary>
        public BOM.ListBOM ChildBOM
        {
            get
            {
                if (_bomlist == null)
                    _bomlist = new BOM.ListBOM();

                return _bomlist;
            }
            set
            {
                _bomlist = value;
            }
        }


    }
}