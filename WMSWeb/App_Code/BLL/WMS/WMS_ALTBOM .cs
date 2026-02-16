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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class ALTBOM : BaseWMS
    {
        #region ListALTBOM custom collection
        public partial class ListALTBOM : List<ALTBOM>
        {
            public ListALTBOM() { }
        }

        private static ListALTBOM converter(ALTBOM[] objects)
        {
            ListALTBOM list = new ListALTBOM();
            foreach (ALTBOM obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region constructors
        public ALTBOM()
        {
        }

        public ALTBOM(Int64 productID, Int64? assemblyID, int qty, int rootQty, int level, string path, DateTime? updatedDate, int userid)
        {
            this.ProductID = productID;
            this.AssemblyID = assemblyID;
            this.Qty = qty;
            this.RootQty = rootQty;
            this.Level = level;
            this.Path = path;
            this.UpdatedDate = updatedDate;
            this.UserID = userid;

        }

        public ALTBOM Clone()
        {
            ALTBOM newALTBOM = new ALTBOM(
                this.ProductID,
                this.AssemblyID,
                this.Qty,
                this.RootQty,
                this.Level,
                this.Path,
                this.UpdatedDate,
                this.UserID);
            return newALTBOM;
        }
        #endregion

        private ALTBOM.ListALTBOM _altbomlist = null;
        /// <summary>
        ///  Nothing fetch from Database, ita a temparary Property for Presentation Purpose.
        /// </summary>
        public ALTBOM.ListALTBOM ChildALTBOM
        {
            get
            {
                if (_altbomlist == null)
                    _altbomlist = new ListALTBOM();

                return _altbomlist;
            }
            set
            {
                _altbomlist = value;
            }
        }

        public ProductSuppliment ProductSupplimentByAltProductID { get; set; }

        #region ALTBOM
        public static ALTBOM.ListALTBOM GetALTBOMs()
        {
            return GetALTBOMs("", 0, MAXROWS);
        }

        public static ALTBOM.ListALTBOM GetALTBOMs(string sortExpression, int startRowIndex, int maximumRows1)
        {
            return converter(WMSServiceProxy.GetALTBOMs(sortExpression, startRowIndex, maximumRows1));
        }


        public static int GetALTBOMsCount()
        {
            return WMSServiceProxy.GetALTBOMsCount();
        }

        public static ALTBOM.ListALTBOM GetALTBOMsAssemblyID(Int64 productSupplimentID)
        {
            return GetALTBOMsAssemblyID(productSupplimentID, "", 0, MAXROWS);
        }

        public static ALTBOM.ListALTBOM GetALTBOMsAssemblyID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ALTBOM[] objects = WMSServiceProxy.GetALTBOMsAssemblyID(productSupplimentID, sortExpression, startRowIndex, MAXROWS);

            if (objects == null)
                return null;

            return converter(objects);
        }

        public static int GetALTBOMsAssemblyIDCount(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetALTBOMsAssemblyIDCount(productSupplimentID);
        }


        public static ALTBOM GetALTBOMByID(Int64 productID, Int64 AssemblyID)
        {
            return WMSServiceProxy.GetALTBOMByID(productID, AssemblyID);

        }
        public static int InsertALTBOM(Int64 productID, Int64? assemblyID, int qty, DateTime? updatedDate, int userid)
        {
            return WMSServiceProxy.InsertALTBOM(productID, assemblyID, qty, updatedDate, userid);
        }

        public static bool UpdateALTBOM(Int64 productID, Int64? assemblyID, int qty, DateTime? updatedDate, int userid)
        {
            return WMSServiceProxy.UpdateALTBOM(productID, assemblyID, qty, updatedDate, userid);

        }

        public static bool DeleteALTBOMByProductAssemblyID(Int64 productID, Int64 assemblyID)
        {
            return WMSServiceProxy.DeleteALTBOMByProductAssemblyID(productID, assemblyID);
        }

        #endregion
    }
}