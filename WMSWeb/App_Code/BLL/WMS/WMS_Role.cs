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
    public partial class Role : BaseWMS
    {
        #region ListRole custom collection
        public partial class ListRole : List<Role>
        {
            public ListRole() { }
        }

        private static ListRole converter(Role[] objects)
        {
            ListRole list = new ListRole();
            foreach (Role obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region Roles

        /// <summary>
        /// Returns a collection with all Role
        /// </summary>
        ///LOCAL
        public static Role.ListRole GetRoles()
        {            
            return GetRoles("", 0, MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all Role
        /// </summary>

        public static Role.ListRole GetRoles(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetRoles(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Role
        /// </summary>

        public static int GetRolesCount()
        {
            return WMSServiceProxy.GetRolesCount();
        }



        #region parent methods

        /// <summary>
        ///  Returns a collection with all Role by UpdatedBy
        /// </summary>
        ///LOCAL
        public static Role.ListRole GetRolesUpdatedBy(int userID)
        {
            return GetRolesUpdatedBy(userID, "", 0, MAXROWS);
        }

        public static Role.ListRole GetRolesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetRolesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Role
        /// </summary>

        public static int GetRolesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetRolesUpdatedByCount(userID);
        }
        #endregion

        /// <summary>
        /// Returns an object of Role filtered by id
        /// </summary>

        public static Role GetRoleByID(int roleID)
        {
            return WMSServiceProxy.GetRoleByID(roleID);
        }


        #region dummy functions
        public static Role.ListRole GetRolesByID(int roleID)
        {
            Role.ListRole roles = new ListRole();
            roles.Add(GetRoleByID(roleID));
            return roles;
        }

        public static Role.ListRole GetRolesByID(int roleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            Role.ListRole roles = new ListRole();
            roles.Add(GetRoleByID(roleID));
            return roles;
        }

        /// <summary>
        /// Returns the total number of Role
        /// </summary>

        public static int GetRolesByIDCount(int roleID)
        {
            return 1;
        }
        #endregion



        /// <summary>
        /// Insert a Role
        /// </summary>

        public static int InsertRole(string name, string description, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertRole(name, description, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a Role
        /// </summary>
        ///LOCAL
        public static bool UpdateRole(int roleID, string name, string description, int? updatedBy, DateTime? updatedDate)
        {
            Role role = new Role();
            role.RoleID = roleID;
            role.Name = name;
            role.Description = description;
            role.UpdatedBy = updatedBy;
            role.UpdatedDate = updatedDate;
            return UpdateRole(role);
        }

        /// <summary>
        /// Update a Role
        /// </summary>

        public static bool UpdateRole(Role wMS_Role)
        {
            return WMSServiceProxy.UpdateRole(wMS_Role);
        }


        /// <summary>
        /// Delete a Role
        /// </summary>

        public static bool DeleteRole(int roleID)
        {
            return WMSServiceProxy.DeleteRole(roleID);
        }

        #endregion

    }
}