using System;
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class ALTBOMDetails : DataAccess
    {
        #region ListBOMDetails custom collection
        public partial class ListALTBOMDetails : List<ALTBOMDetails>
        {
            public ListALTBOMDetails() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ALTBOMDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public ALTBOMDetails() { }

        public ALTBOMDetails(Int64 productID, Int64? assemblyID, int qty, int rootQty, int level, string path, DateTime? updatedDate, int userid)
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
        #endregion

        #region properties

        private int _userID;
        public int UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }
        private Int64 _productID;
        public Int64 ProductID
        {
            get { return _productID; }
            set { _productID = value; }
        }

        private Int64? _assemblyID;
        public Int64? AssemblyID
        {
            get { return _assemblyID; }
            set { _assemblyID = value; }
        }

        private int _qty;
        public int Qty
        {
            get { return _qty; }
            set { _qty = value; }
        }

        private int _rootqty;
        public int RootQty
        {
            get { return _rootqty; }
            set { _rootqty = value; }
        }

        private int _level;
        public int Level
        {
            get { return _level; }
            set { _level = value; }
        }

        private string _path;
        public string Path
        {
            get { return _path; }
            set { _path = value; }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }

        # endregion
    }
}