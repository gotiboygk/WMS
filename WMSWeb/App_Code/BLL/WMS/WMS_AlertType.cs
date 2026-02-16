//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Friday November 28, 2008  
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
    public partial class AlertType : BaseWMS
    {
        #region ListAlertType custom collection
        public partial class ListAlertType : List<AlertType>
        {
            public ListAlertType() { }
        }
        #endregion

        private static ListAlertType converter(AlertType[] objects)
        {
            ListAlertType list = new ListAlertType();
            foreach (AlertType obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }


        public static AlertType.ListAlertType GetAlertTypes()
        {
            return GetAlertTypes("", 0, MAXROWS);
        }


        public static AlertType.ListAlertType GetAlertTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetAlertTypes(sortExpression, startRowIndex, maximumRows));
        }


        public static int GetAlertTypesCount()
        {
            return WMSServiceProxy.GetAlertTypesCount();
        }


        public static AlertType.ListAlertType GetAlertTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetAlertTypesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }


        public static int GetAlertTypesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetAlertTypesUpdatedByCount(userID);
        }


        public static AlertType.ListAlertType GetAlertTypesRoleID(int roleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetAlertTypesRoleID(roleID, sortExpression, startRowIndex, maximumRows));
        }


        public static int GetAlertTypesRoleIDCount(int roleID)
        {
            return GetAlertTypesRoleIDCount(roleID);
        }


        public static AlertType GetAlertTypeByID(int alertTypeID)
        {
            return WMSServiceProxy.GetAlertTypeByID(alertTypeID);
        }


        public static int InsertAlertType(AlertType alerttype)
        {
            return WMSServiceProxy.InsertAlertType(alerttype);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateAlertType(int alertTypeID, string alertTypeProperty, string messege, int? updatedBy, DateTime? updatedDate, int? roleID, Byte? flag)
        {
            AlertType alert = new AlertType();
            alert.AlertTypeID = alertTypeID;
            alert.AlertTypeProperty = alertTypeProperty;
            alert.Messege = messege;
            alert.UpdatedBy = updatedBy;
            alert.UpdatedDate = updatedDate;
            alert.RoleID = roleID;
            alert.Flag = flag;

            return UpdateAlertType(alert);
        }

        public static bool UpdateAlertType(AlertType alerttype)
        {
            return WMSServiceProxy.UpdateAlertType(alerttype);
        }



        public static bool DeleteAlertType(int alertTypeID)
        {
            return WMSServiceProxy.DeleteAlertType(alertTypeID);
        }


    }
}