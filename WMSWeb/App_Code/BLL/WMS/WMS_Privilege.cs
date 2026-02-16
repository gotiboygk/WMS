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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public   partial class Privilege : BaseWMS
    {
        #region ListPrivilege custom collection
        public   partial class ListPrivilege : List<Privilege>
        {
            public   ListPrivilege () { }

        }

        private static ListPrivilege converter(Privilege[] objects)
        {
            ListPrivilege list = new ListPrivilege();
            foreach (Privilege obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }


        #endregion

        #region  Privileges


        /// <summary>
        /// Returns a collection with all Privilege
        /// </summary>
       
        public static  Privilege.ListPrivilege GetPrivileges(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetPrivileges(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Privilege
        /// </summary>
        public static  int GetPrivilegesCount()
        {
            return WMSServiceProxy.GetPrivilegesCount();
        }



        #region parent methods

        /// <summary>
        ///  Returns a collection with all Privilege by ModuleID
        /// </summary>
       
        public static  Privilege.ListPrivilege GetPrivilegesModuleID(int moduleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return  converter(WMSServiceProxy.GetPrivilegesModuleID(moduleID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Privilege
        /// </summary>
       
        public static  int GetPrivilegesModuleIDCount(int moduleID)
        {
            return WMSServiceProxy.GetPrivilegesModuleIDCount(moduleID);
        }

        /// <summary>
        ///  Returns a collection with all Privilege by RoleID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPrivilege GetPrivilegesRoleID(int roleID)
        {
            return GetPrivilegesRoleID(roleID, "", 0, BizObject.MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all Privilege by RoleID
        /// </summary>       
        public static  Privilege.ListPrivilege GetPrivilegesRoleID(int roleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return  converter(WMSServiceProxy.GetPrivilegesRoleID(roleID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Privilege
        /// </summary>
       
        public static  int GetPrivilegesRoleIDCount(int roleID)
        {
            return WMSServiceProxy.GetPrivilegesRoleIDCount(roleID);
        }

        /// <summary>
        ///  Returns a collection with all Privilege by UpdatedBy
        /// </summary>
       
        public static  Privilege.ListPrivilege GetPrivilegesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return  converter(WMSServiceProxy.GetPrivilegesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Privilege
        /// </summary>
       
        public static  int GetPrivilegesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetPrivilegesUpdatedByCount(userID);
        }
        #endregion



        /// <summary>
        /// Returns an object of Privilege filtered by id
        /// </summary>
       
        public static  Privilege GetPrivilegeByID(Int64 privilegeID)
        {
            return WMSServiceProxy.GetPrivilegeByID(privilegeID);
        }


        /// <summary>
        /// Insert a Privilege
        /// </summary>
        public static int InsertPrivilege(int? roleID, int? moduleID, bool readAccess, bool writeAccess, bool deleteAccess, bool updateAccess, int? updatedBy, DateTime? updatedDate)
        {
            Privilege privilage =new Privilege();
            privilage.PrivilegeID = 0;
            privilage.RoleID = roleID;
            privilage.ModuleID =  moduleID;
            privilage.ReadAccess = readAccess;
            privilage.WriteAccess = writeAccess;
            privilage.DeleteAccess =  deleteAccess;
            privilage.UpdateAccess = updateAccess;
            privilage.UpdatedBy = updatedBy;
            privilage.UpdatedDate = updatedDate;

            return  InsertPrivilege(privilage);
        }


        /// <summary>
        /// Insert a Privilege and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>       
        public static  int InsertPrivilege(Privilege privilege)
        {
            return WMSServiceProxy.InsertPrivilege(privilege);
        }

        /// <summary>
        /// Insert a Privilege and all child objects 
        /// </summary>       
        public static int InsertPrivileges(Privilege.ListPrivilege privilege)
        {
            return WMSServiceProxy.InsertPrivileges(privilege.ToArray());
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdatePrivilege(Int64 privilegeID, int? roleID, int? moduleID, bool readAccess, bool writeAccess, bool deleteAccess, bool updateAccess, int? updatedBy, DateTime? updatedDate)
        {
            Privilege privilage = new Privilege();
            privilage.PrivilegeID =   privilegeID;
            privilage.RoleID = roleID;
            privilage.ModuleID =  moduleID;
            privilage.ReadAccess = readAccess;
            privilage.WriteAccess = writeAccess;
            privilage.DeleteAccess = deleteAccess;
            privilage.UpdateAccess = updateAccess;
            privilage.UpdatedBy = updatedBy;
            privilage.UpdatedDate = updatedDate;

            return Privilege.UpdatePrivilege(privilage);
        }

        /// <summary>
        /// Update a Privilege
        /// </summary>       
        public static  bool UpdatePrivilege(Privilege wMS_Privilege)
        {
            return WMSServiceProxy.UpdatePrivilege(wMS_Privilege);
        }


        /// <summary>
        /// Delete a Privilege
        /// </summary>
       
        public static  bool DeletePrivilege(Int64 privilegeID)
        {
            return WMSServiceProxy.DeletePrivilege(privilegeID);
        }


        /// <summary>
        /// Delete a Privilege
        /// </summary>
       
        public static  bool DeletePrivilegeByRole(int roleID)
        {
            return WMSServiceProxy.DeletePrivilegeByRole(roleID);
        }

        public static bool DeletePrivilegeByRole(int roleID, int groupID)
        {
            return WMSServiceProxy.DeletePrivilegeByRoleGroup(roleID, groupID);
        }

        #endregion
    }
}