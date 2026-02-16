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
    public   partial class BOM : BaseWMS
    {
        #region ListBOM custom collection
        public   partial class ListBOM : List<BOM>
        {
            public   ListBOM () { }           
        }

        private static ListBOM converter(BOM[] objects)
        {
            ListBOM list = new ListBOM();
            foreach (BOM obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion    

        #region constructors
        public BOM()
        {
        }

        public BOM(Int64 productID, Int64? assemblyID, int qty, int rootQty, int level, string path, DateTime? updatedDate)
        {
            this.ProductID = productID;
            this.AssemblyID = assemblyID;
            this.Qty = qty;
            this.RootQty = rootQty;
            this.Level = level;
            this.Path = path;
            this.UpdatedDate = updatedDate;
           
        }

        public BOM Clone()
        {
            BOM newBOM = new BOM(
                this.ProductID,
                this.AssemblyID,
                this.Qty,
                this.RootQty,
                this.Level,
                this.Path,
                this.UpdatedDate);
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
                    _bomlist = new ListBOM();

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
        #region BOM

        public static BOM.ListBOM GetBOMs()
        {
            return GetBOMs("", 0, MAXROWS);
        }

        public static  BOM.ListBOM GetBOMs(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetBOMs(sortExpression, startRowIndex, maximumRows));
        }

        
        public static  int GetBOMsCount()
        {
            return WMSServiceProxy.GetBOMsCount();
        }



        
        public static  BOM.ListBOM GetBOMByProductID(Int64 ProductID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetBOMByProductID(ProductID, sortExpression, startRowIndex, maximumRows));
        }

        
        public static  int GetBOMByProductIDCount(Int64 ProductID)
        {
            return WMSServiceProxy.GetBOMByProductIDCount(ProductID);
        }


        public static BOM.ListBOM GetBOMsAssemblyID(Int64 productSupplimentID)
        {
            return GetBOMsAssemblyID(productSupplimentID, "", 0, MAXROWS);
        }

        public static BOM.ListBOM GetBOMsAssemblyIDLevel1(Int64 productSupplimentID)
        {
            return GetBOMsAssemblyIDLevel1(productSupplimentID, "", 0, MAXROWS);
        }

        public static  BOM.ListBOM GetBOMsAssemblyID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return  converter(WMSServiceProxy.GetBOMsAssemblyID(productSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        public static BOM.ListBOM GetBOMsAssemblyIDLevel1(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetBOMsAssemblyIDLevel1(productSupplimentID, sortExpression, startRowIndex, maximumRows));
        }
        public static  int GetBOMsAssemblyIDCount(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetBOMsAssemblyIDCount(productSupplimentID);
        }


        
        public static  int GetMaxBOMLevelByAssemblyID(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetMaxBOMLevelByAssemblyID(productSupplimentID);
        }

        
        public static  BOM.ListBOM GetBOMsProductID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetBOMsProductID(productSupplimentID, sortExpression, startRowIndex, maximumRows));
        }

        
        public static  BOM.ListBOM GetBOMsByComponent(Int64 productSupplimentID)
        {
            return  converter(WMSServiceProxy.GetBOMsByComponent(productSupplimentID));
        }


        
        public static  int GetBOMsProductIDCount(Int64 productSupplimentID)
        {
            return WMSServiceProxy.GetBOMsProductIDCount(productSupplimentID);
        }


        
        public static  BOM GetBOMByID(Int64 productID, Int64 AssemblyID)
        {
            return WMSServiceProxy.GetBOMByID(productID, AssemblyID);

        }

        public static string[] GetCheckBOMByID(Int64 productID, Int64 AssemblyID)
        {
            return WMSServiceProxy.GetCheckBOMByID(productID, AssemblyID);

        }
        public static  int InsertBOM(Int64 productID, Int64? assemblyID, int qty, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertBOM(productID, assemblyID, qty, updatedDate);
        }

        public static bool UpdateBOM(Int64 productID, Int64? assemblyID, int qty, DateTime? updatedDate)
        {
           BOM bom = new BOM();
             bom.ProductID =productID;
             bom.AssemblyID = assemblyID;
             bom.Qty = qty;
             bom.RootQty =0;
             bom.Level =0;
             bom.Path="";
             bom.UpdatedDate =updatedDate;

             return UpdateBOM(bom);
        }
        
        public static  bool UpdateBOM(BOM bom)
        {
            return WMSServiceProxy.UpdateBOM(bom);
        }


        
        public static  bool DeleteBOM(Int64 productID)
        {
            return WMSServiceProxy.DeleteBOM(productID);
        }
        
        public static  bool DeleteBOMByProductAssemblyID(Int64 productID, Int64 assemblyID)
        {
            return WMSServiceProxy.DeleteBOMByProductAssemblyID(productID, assemblyID);
        }
        #endregion
    }
}