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
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class Audit : BaseWMS
    {
        #region ListAudit custom collection
        public partial class ListAudit : List<Audit>
        {
            public ListAudit() { }
        }

        private static ListAudit converter(Audit[] objects)
        {
            ListAudit list = new ListAudit();
            foreach (Audit obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }
        #endregion

        #region Audit

        /// <summary>
        /// Returns a collection with all Audit
        /// </summary>
        ///LOCAL
        public static Audit.ListAudit GetAudits()
        {
            return GetAudits("", 0, Int32.MaxValue);
        }
        /// <summary>
        /// Returns a collection with all Audit
        /// </summary>

        public static Audit.ListAudit GetAudits(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetAudits(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Audit
        /// </summary>

        public static int GetAuditsCount()
        {
            return WMSServiceProxy.GetAuditsCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all Audit by UserID
        /// </summary>
        ///LOCAL
        public static Audit.ListAudit GetAuditsUserID(int userID)
        {
            return GetAuditsUserID(userID, "", 0, Int32.MaxValue);
        }


        public static Audit.ListAudit GetAuditsUserID(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return (Audit.ListAudit)converter(WMSServiceProxy.GetAuditsUserID(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Audit
        /// </summary>

        public static int GetAuditsUserIDCount(int userID)
        {
            return WMSServiceProxy.GetAuditsUserIDCount(userID);
        }
        #endregion



        /// <summary>
        /// Returns an object of Audit filtered by id
        /// </summary>

        public static Audit GetAuditByID(Int64 auditID)
        {
            return WMSServiceProxy.GetAuditByID(auditID);
        }


        /// <summary>
        /// Insert a Audit
        /// </summary>

        public static Int64 InsertAudit(int? userID, DateTime? loginTime, DateTime? logoutTime, string iP)
        {
            return WMSServiceProxy.InsertAudit(userID, loginTime, logoutTime, iP);
        }

        ///// <summary>
        ///// Update a Audit
        ///// </summary>
        /////Local
        //public static  bool UpdateAudit(Int64 auditID, int? userID, DateTime? loginTime, DateTime? logoutTime, string iP)
        //{
        //    return UpdateAudit(new Audit(
        //        auditID,
        //        userID,
        //        loginTime,
        //        logoutTime,
        //        iP));
        //}

        /// <summary>
        /// Update a Audit
        /// </summary>

        public static bool UpdateAuditLogOut(Int64 auditID, DateTime logoutTime)
        {
            if (WMSServiceProxy != null)
                return WMSServiceProxy.UpdateAuditLogOut(auditID, logoutTime);

            return false;
        }

        /// <summary>
        /// Update a Audit
        /// </summary>

        public static bool UpdateAudit(Audit wMS_Audit)
        {
            return WMSServiceProxy.UpdateAudit(wMS_Audit);
        }


        /// <summary>
        /// Delete a Audit
        /// </summary>

        public static bool DeleteAudit(Int64 auditID)
        {
            return WMSServiceProxy.DeleteAudit(auditID);
        }

        #endregion
    }
}