//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Wednesday October 29, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class POBOM : BaseWMS
    {
        #region ListPOBOM custom collection
        public partial class ListPOBOM : List<POBOM>
        {
            public ListPOBOM() { }
        }

        private static ListPOBOM converter(POBOM[] objects)
        {
            ListPOBOM list = new ListPOBOM();
            foreach (POBOM obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region constructors
        public POBOM()
        {
        }

        public POBOM(Int64 productID, Int64? assemblyID, int qty, int rootQty, int level, string path, DateTime? updatedDate, string PONo, decimal ItemNoOfPO)
        {
            this.ProductID = productID;
            this.AssemblyID = assemblyID;
            this.Qty = qty;
            this.RootQty = rootQty;
            this.Level = level;
            this.Path = path;
            this.UpdatedDate = updatedDate;
            this.PONo = PONo;
            this.ItemNoOfPO = ItemNoOfPO;

        }

        public POBOM Clone()
        {
            POBOM newBOM = new POBOM(
                this.ProductID,
                this.AssemblyID,
                this.Qty,
                this.RootQty,
                this.Level,
                this.Path,
                this.UpdatedDate,
                this.PONo,
                this.ItemNoOfPO);
            return newBOM;
        }
        #endregion

        public long ProductID { get; set; }
        public long? AssemblyID { get; set; }
        public int Qty { get; set; }
        public int RootQty { get; set; }
        public int Level { get; set; }
        public string Path { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string PONo { get; set; }
        public decimal ItemNoOfPO { get; set; }
        public string DefaultLookUpText { get; set; }
        public ProductSuppliment ProductSupplimentByProductID { get; set; }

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

        private ALTPOBOM.ListALTPOBOM _altbomlist = null;
        public ALTPOBOM.ListALTPOBOM AltBOM
        {
            get
            {
                if (_altbomlist == null)
                    _altbomlist = new ALTPOBOM.ListALTPOBOM();
                return _altbomlist;
            }

            set { _altbomlist = value; }
        }

        private ALTORDBOM.ListALTORDBOM _altordbomlist = null;
        public ALTORDBOM.ListALTORDBOM AltOrdBOM
        {
            get
            {
                if (_altordbomlist == null)
                    _altordbomlist = new ALTORDBOM.ListALTORDBOM();
                return _altordbomlist;
            }
            set { _altordbomlist = value; }
        }

    }
}