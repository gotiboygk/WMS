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
    public partial class AccountStatus : BaseWMS
    {
        #region ListAccountStatus custom collection
        public partial class ListAccountStatus : List<AccountStatus>
        {
            public ListAccountStatus() { }
        }
        #endregion


        private static ListAccountStatus converter(AccountStatus[] objects)
        {
            ListAccountStatus list = new ListAccountStatus();
            foreach (AccountStatus obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        /// <summary>
        /// Returns a collection with all AccountStatus
        /// </summary>
        public static ListAccountStatus GetAccountStatuses()
        {
            return GetAccountStatuses("", 0, BizObject.MAXROWS);
        }

        public static AccountStatus.ListAccountStatus GetAccountStatuses(string sortExpression, int startRowIndex, int maximumRows)
        {

            return converter(WMSServiceProxy.GetAccountStatuses(sortExpression, startRowIndex, maximumRows));
        }


        public static int GetAccountStatusesCount()
        {
            return WMSServiceProxy.GetAccountStatusesCount();
        }


        public static AccountStatus GetAccountStatusByID(string status)
        {
            return WMSServiceProxy.GetAccountStatusByID(status);
        }


        public static int InsertAccountStatus(string status, string description)
        {
            return WMSServiceProxy.InsertAccountStatus(status, description);
        }


        public static bool UpdateAccountStatus(AccountStatus accountStatus)
        {
            return WMSServiceProxy.UpdateAccountStatus(accountStatus);
        }


        public static bool DeleteAccountStatus(string status)
        {
            return WMSServiceProxy.DeleteAccountStatus(status);
        }

    }
}