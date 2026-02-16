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
    internal partial class ClassOfGoodDetails : DataAccess
    {
        #region ListClassOfGoodDetails custom collection
        public partial class ListClassOfGoodDetails : List<ClassOfGoodDetails>
        {
            public ListClassOfGoodDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ClassOfGoodDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ClassOfGoodDetails() { }

        public ClassOfGoodDetails(int classID, string @class, int? updatedBy, DateTime? updatedDate, string description)
        {
            this.ClassID = classID;
            this.Class = @class;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
        }
        #endregion
        
        #region properties
        private int _classID;
        public int ClassID
        {
            get { return _classID; }
            set { _classID = value; }
        }

        private string _class;
        public string Class
        {
            get { return _class; }
            set { _class = value; }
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