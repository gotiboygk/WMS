//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday December 09, 2008  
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
    internal partial class SequencenoDetails : DataAccess
    {
        #region ListSequencenoDetails custom collection
        public partial class ListSequencenoDetails : List<SequencenoDetails>
        {
            public ListSequencenoDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<SequencenoDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public SequencenoDetails() { }

        public SequencenoDetails(int transTypeID, decimal? sqnceNo)
        {
            this.TransTypeID = transTypeID;
            this.SqnceNo = sqnceNo;
        }
        #endregion
        
        #region properties
        private int _transTypeID;
        public int TransTypeID
        {
            get { return _transTypeID; }
            set { _transTypeID = value; }
        }

        private decimal? _sqnceNo;
        public decimal? SqnceNo
        {
            get { return _sqnceNo; }
            set { _sqnceNo = value; }
        }  
        # endregion    
    }
}