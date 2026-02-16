//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Thursday November 13, 2008  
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
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class WarehouseTypeDetails : DataAccess
    {
        #region ListWarehouseTypeDetails custom collection
        public partial class ListWarehouseTypeDetails : List<WarehouseTypeDetails>
        {
            public ListWarehouseTypeDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WarehouseTypeDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public WarehouseTypeDetails() { }

        public WarehouseTypeDetails(int warehouseTypeID, string warehouseType, string description)
        {
            this.WarehouseTypeID = warehouseTypeID;
            this.WarehouseTypeProperty = warehouseType;
            this.Description = description;
        }
        #endregion
        
        #region properties
        private int _warehouseTypeID;
        public int WarehouseTypeID
        {
            get { return _warehouseTypeID; }
            set { _warehouseTypeID = value; }
        }

        private string _warehouseType;
        public string WarehouseTypeProperty
        {
            get { return _warehouseType; }
            set { _warehouseType = value; }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }  
        # endregion    
    }
}