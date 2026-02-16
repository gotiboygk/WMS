//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Friday October 31, 2008  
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
    internal partial class ChangeLogDetails : DataAccess
    {
        #region ListChangeLogDetails custom collection
        public partial class ListChangeLogDetails : List<ChangeLogDetails>
        {
            public ListChangeLogDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ChangeLogDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ChangeLogDetails() { }

        public ChangeLogDetails(Int64 logID, DateTime? logDate, int? moduleID, int? userID, string submodule, string action, string description)
        {
            this.LogID = logID;
            this.LogDate = logDate;
            this.ModuleID = moduleID;
            this.UserID = userID;
            this.Submodule = submodule;
            this.Action = action;
            this.Description = description;
        }
        #endregion
        
        #region properties
        private Int64 _logID;
        public Int64 LogID
        {
            get { return _logID; }
            set { _logID = value; }
        }

        private DateTime? _logDate;
        public DateTime? LogDate
        {
            get { return _logDate; }
            set { _logDate = value; }
        }

        private int? _moduleID;
        public int? ModuleID
        {
            get { return _moduleID; }
            set { _moduleID = value; }
        }

        private int? _userID;
        public int? UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private string _submodule;
        public string Submodule
        {
            get { return _submodule; }
            set { _submodule = value; }
        }

        private string _action;
        public string Action
        {
            get { return _action; }
            set { _action = value; }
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