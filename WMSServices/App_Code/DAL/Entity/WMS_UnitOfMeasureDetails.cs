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
    internal partial class UnitOfMeasureDetails : DataAccess
    {
        #region ListUnitOfMeasureDetails custom collection
        public partial class ListUnitOfMeasureDetails : List<UnitOfMeasureDetails>
        {
            public ListUnitOfMeasureDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<UnitOfMeasureDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public UnitOfMeasureDetails() { }

        public UnitOfMeasureDetails(int uOMID, string uOM, int? updatedBy, DateTime? updatedDate, string description)
        {
            this.UOMID = uOMID;
            this.UOM = uOM;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
        }
        #endregion
        
        #region properties
        private int _uOMID;
        public int UOMID
        {
            get { return _uOMID; }
            set { _uOMID = value; }
        }

        private string _uOM;
        public string UOM
        {
            get { return _uOM; }
            set { _uOM = value; }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get { return _updatedBy; }
            set { _updatedBy = value; }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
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