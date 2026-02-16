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

namespace QI.BLL.WMS
{
    public  partial class Sequenceno : BaseWMS
    {
        #region ListSequenceno custom collection
        public   partial class ListSequenceno : List<Sequenceno>
        {
            public   ListSequenceno () { }

        }


        private static ListSequenceno converter(Sequenceno[] objects)
        {
            ListSequenceno list = new ListSequenceno();
            foreach (Sequenceno obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }

        #endregion

        #region Sequenceno

        /// <summary>
        /// Returns a collection with all Sequenceno
        /// </summary>
        ///LOCAL
        public static  Sequenceno.ListSequenceno GetSequencenos()
        {
            return GetSequencenos("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Sequenceno
        /// </summary>
       
        public static  Sequenceno.ListSequenceno GetSequencenos(string sortExpression, int startRowIndex, int maximumRows)
        {
            return  converter(WMSServiceProxy.GetSequencenos(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Sequenceno
        /// </summary>
       
        public static  int GetSequencenosCount()
        {
            return WMSServiceProxy.GetSequencenosCount();
        }



        /// <summary>
        /// Returns an object of Sequenceno filtered by id
        /// </summary>
       
        public static  Sequenceno GetSequencenoByID(int transTypeID)
        {
            return WMSServiceProxy.GetSequencenoByID(transTypeID);
        }


        /// <summary>
        /// Insert a Sequenceno
        /// </summary>       
        public static  int InsertSequenceno(int transTypeID, decimal? sqnceNo)
        {
            return WMSServiceProxy.InsertSequenceno(transTypeID, sqnceNo);
        }

        /// <summary>
        /// Update a Sequenceno
        /// </summary>
        ///LOCAL
        public static  bool UpdateSequenceno(int transTypeID, decimal? sqnceNo)
        {
            Sequenceno seq = new Sequenceno();
            seq.TransTypeID = transTypeID;
            seq.SqnceNo = sqnceNo;
            return UpdateSequenceno(seq);
        }

        /// <summary>
        /// Update a Sequenceno
        /// </summary>
       
        public static  bool UpdateSequenceno(Sequenceno wMS_Sequenceno)
        {
            return WMSServiceProxy.UpdateSequenceno(wMS_Sequenceno);
        }


        /// <summary>
        /// Delete a Sequenceno
        /// </summary>
       
        public static  bool DeleteSequenceno(int transTypeID)
        {
            return WMSServiceProxy.DeleteSequenceno(transTypeID);
        }


        #endregion
    }
}