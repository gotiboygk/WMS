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
    internal partial class ModuleDetails : DataAccess
    {
        #region ListModuleDetails custom collection
        public partial class ListModuleDetails : List<ModuleDetails>
        {
            public ListModuleDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ModuleDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ModuleDetails() { }

        public ModuleDetails(int moduleID, string moduleName, int? updatedBy, DateTime? updatedDate, int groupId, string description)
        {
            this.ModuleID = moduleID;
            this.ModuleName = moduleName;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.GroupID = groupId;
            this.Description = description;
        }
        #endregion
        
        #region properties
        private int _moduleID;
        public int ModuleID
        {
            get { return _moduleID; }
            set { _moduleID = value; }
        }

        private string _moduleName;
        public string ModuleName
        {
            get { return _moduleName; }
            set { _moduleName = value; }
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

        private int _groupID;
        public int GroupID
        {
            get { return _groupID; }
            set { _groupID = value; }
        }


        string _Description;
        public string Description
        {
            get
            {
                return _Description;
            }
            set
            {
                _Description = value;
            }
        }


        # endregion    
    }
}