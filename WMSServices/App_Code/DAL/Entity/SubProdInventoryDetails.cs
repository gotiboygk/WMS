//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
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
    internal partial class SubProdInventoryDetails : DataAccess
    {
        #region ListSubProdInventoryDetails custom collection
        public partial class ListSubProdInventoryDetails : List<SubProdInventoryDetails>
        {
            public ListSubProdInventoryDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<SubProdInventoryDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public SubProdInventoryDetails() { }

        public SubProdInventoryDetails(string subProdCode, int warehouseID, decimal currentQuantity, decimal reserveQuantity, Int64? defectQuantity, decimal? repairQuantity, string measureUnit, DateTime? dateCreated, decimal? pendingQty, decimal? rPendingQty)
        {
            this.SubProdCode = subProdCode;
            this.WarehouseID = warehouseID;
            this.CurrentQuantity = currentQuantity;
            this.ReserveQuantity = reserveQuantity;
            this.DefectQuantity = defectQuantity;
            this.RepairQuantity = repairQuantity;
            this.MeasureUnit = measureUnit;
            this.DateCreated = dateCreated;
            this.PendingQty = pendingQty;
            this.RPendingQty = rPendingQty;
        }
        #endregion
        
        #region properties
        private string _subProdCode;
        public string SubProdCode
        {
            get { return _subProdCode; }
            set { _subProdCode = value; }
        }

        private int _warehouseID;
        public int WarehouseID
        {
            get { return _warehouseID; }
            set { _warehouseID = value; }
        }

        private decimal _currentQuantity;
        public decimal CurrentQuantity
        {
            get { return _currentQuantity; }
            set { _currentQuantity = value; }
        }

        private decimal _reserveQuantity;
        public decimal ReserveQuantity
        {
            get { return _reserveQuantity; }
            set { _reserveQuantity = value; }
        }

        private Int64? _defectQuantity;
        public Int64? DefectQuantity
        {
            get { return _defectQuantity; }
            set { _defectQuantity = value; }
        }

        private decimal? _repairQuantity;
        public decimal? RepairQuantity
        {
            get { return _repairQuantity; }
            set { _repairQuantity = value; }
        }

        private string _measureUnit;
        public string MeasureUnit
        {
            get { return _measureUnit; }
            set { _measureUnit = value; }
        }

        private DateTime? _dateCreated;
        public DateTime? DateCreated
        {
            get { return _dateCreated; }
            set { _dateCreated = value; }
        }

        private decimal? _pendingQty;
        public decimal? PendingQty
        {
            get { return _pendingQty; }
            set { _pendingQty = value; }
        }

        private decimal? _rPendingQty;
        public decimal? RPendingQty
        {
            get { return _rPendingQty; }
            set { _rPendingQty = value; }
        }  
        # endregion    
    }
}