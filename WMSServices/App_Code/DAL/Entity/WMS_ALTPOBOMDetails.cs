using System;
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class ALTPOBOMDetails : DataAccess
    {
        #region ListBOMDetails custom collection
        public partial class ListALTPOBOMDetails : List<ALTPOBOMDetails>
        {
            public ListALTPOBOMDetails() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ALTPOBOMDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public ALTPOBOMDetails() { }

        public ALTPOBOMDetails(Int64 orderLineID, Int64 productID, Int64? altProductID, int altQty)
        {
            this.OrderLineID = orderLineID;
            this.ProductID = productID;
            this.AltProductID = altProductID;
            this.AltQty = altQty;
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
            get { return _productID; }
            set { _productID = value; }
        }

        private Int64? _altProductID;
        public Int64? AltProductID
        {
            get { return _altProductID; }
            set { _altProductID = value; }
        }

        private int _altqty;
        public int AltQty
        {
            get { return _altqty; }
            set { _altqty = value; }
        }

        

        # endregion
    }
}