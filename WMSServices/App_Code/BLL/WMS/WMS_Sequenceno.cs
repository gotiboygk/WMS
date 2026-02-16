//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class Sequenceno : BaseWMS
    {
        #region ListSequenceno custom collection
        public partial class ListSequenceno : List<Sequenceno>
        {
            public ListSequenceno () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Sequenceno> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Sequenceno() 
        {
        }

        public Sequenceno(int transTypeID, decimal? sqnceNo)
        {
            this.TransTypeID = transTypeID;
            this.SqnceNo = sqnceNo;
        }

        public Sequenceno Clone() 
        { 
            Sequenceno newSequenceno = new Sequenceno(
                this.TransTypeID,
                this.SqnceNo);
            return newSequenceno;
        }
        #endregion

        #region properties
        private int _transTypeID;
        public int TransTypeID
        {
            get 
            { 
                return _transTypeID;
            }
            set 
            { 
                _transTypeID = value; 
            }
        }

        private decimal? _sqnceNo;
        public decimal? SqnceNo
        {
            get 
            { 
                return _sqnceNo;
            }
            set 
            { 
                _sqnceNo = value; 
            }
        }

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all Sequenceno
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListSequenceno GetSequencenos()
        {
            return Sequenceno.GetSequencenos("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Sequenceno
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListSequenceno GetSequencenos(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListSequenceno list_Sequenceno = null;
            string key = "WMS_Sequenceno_GetSequencenos_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Sequenceno = (ListSequenceno)data;
            }
            else
            {
                list_Sequenceno = Sequenceno.GetSequencenoListFromSequencenoDetailsList(SiteProvider.WMS.GetSequencenos(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Sequenceno);
            }
            return list_Sequenceno;
        }

        /// <summary>
        /// Returns the total number of Sequenceno
        /// </summary>
        public static int GetSequencenosCount()
        {
            int SequencenoCount = 0;
            string key = "WMS_Sequenceno_GetSequencenosCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                SequencenoCount = (int)data;
            }
            else
            {
                SequencenoCount = SiteProvider.WMS.GetSequencenosCount();
                BaseWMS.CacheData(key, SequencenoCount);
            }
            return SequencenoCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of Sequenceno filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Sequenceno GetSequencenoByID(int transTypeID)
        {
            Sequenceno wMS_SequencenoByID = null;
            string key = "WMS_Sequenceno_GetSequencenoByID_" + transTypeID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_SequencenoByID = (Sequenceno)data;
            }
            else
            {
                wMS_SequencenoByID = Sequenceno.GetSequencenoFromSequencenoDetails(SiteProvider.WMS.GetSequencenoByID(transTypeID));
                BaseWMS.CacheData(key, wMS_SequencenoByID);
            }
            return wMS_SequencenoByID;
        }
        
        
        /// <summary>
        /// Insert a Sequenceno
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSequenceno(int transTypeID, decimal? sqnceNo)
        {
            int ret = SiteProvider.WMS.InsertSequenceno(new SequencenoDetails(
                transTypeID,
                sqnceNo));

            BizObject.PurgeCacheItems("WMS_Sequenceno");
            return ret;
        }
        
        /// <summary>
        /// Update a Sequenceno
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateSequenceno(int transTypeID, decimal? sqnceNo)
        {
            return Sequenceno.UpdateSequenceno(new Sequenceno(
                transTypeID,
                sqnceNo));
        }

        /// <summary>
        /// Update a Sequenceno
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateSequenceno(Sequenceno wMS_Sequenceno)
        {
            bool ret = SiteProvider.WMS.UpdateSequenceno(new SequencenoDetails(
                wMS_Sequenceno.TransTypeID,
                wMS_Sequenceno.SqnceNo));

            BizObject.PurgeCacheItems("WMS_Sequenceno");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a Sequenceno
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteSequenceno(int transTypeID)
        {
            bool ret = SiteProvider.WMS.DeleteSequenceno(transTypeID);

            BizObject.PurgeCacheItems("WMS_Sequenceno");
            return ret;
        }

        /// <summary>
        /// Returns a Sequenceno object filled with the data taken from the input SequencenoDetails
        /// </summary>
        private static Sequenceno GetSequencenoFromSequencenoDetails(SequencenoDetails wMS_Sequenceno)
        {
            return wMS_Sequenceno != null ? new Sequenceno(
                wMS_Sequenceno.TransTypeID,
                wMS_Sequenceno.SqnceNo) : null;
        }

        /// <summary>
        /// Returns a list of Sequenceno objects filled with the data taken from the input list of SequencenoDetails
        /// </summary>
        internal static ListSequenceno GetSequencenoListFromSequencenoDetailsList(SequencenoDetails.ListSequencenoDetails recordset)
        {
            ListSequenceno list_wMS_Sequenceno = new ListSequenceno();
            recordset.ForEach(delegate(SequencenoDetails record)
            {
                list_wMS_Sequenceno.Add(Sequenceno.GetSequencenoFromSequencenoDetails(record));
            });
            return list_wMS_Sequenceno;
        }
        #endregion
    }
}