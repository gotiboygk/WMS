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
    public partial class Module : BaseWMS
    {
        #region ListModule custom collection
        public partial class ListModule : List<Module>
        {
            public ListModule() { }


        }

        private static ListModule converter(Module[] objects)
        {
            ListModule list = new ListModule();
            foreach (Module obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }
        #endregion

        #region Modules

        public Module()
        {
        }

        public Module(int moduleID, string moduleName, int? updatedBy, DateTime? updatedDate, int groupID, string description)
        {
            this.ModuleID = moduleID;
            this.ModuleName = moduleName;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.GroupID = groupID;
            this.Description = description;
        }


        public static ListModule GetModules()
        {
            return GetModules("", 0, BizObject.MAXROWS);
        }

        /// <summary>
        /// Returns a collection with all Module
        /// </summary>        
        public static Module.ListModule GetModules(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetModules(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Module
        /// </summary>

        public static int GetModulesCount()
        {
            return WMSServiceProxy.GetModulesCount();
        }


        /// <summary>
        ///  Returns a collection with all Module by UpdatedBy
        /// </summary>

        public static Module.ListModule GetModulesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetModulesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Module
        /// </summary>

        public static int GetModulesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetModulesUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all Module By GroupID
        /// </summary>
        public static Module.ListModule GetModulesGroupID(int groupID)
        {
            return GetModulesGroupID(groupID, "", 0, MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all Module By GroupID
        /// </summary>
        public static Module.ListModule GetModulesGroupID(int groupID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetModulesGroupID(groupID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Module
        /// </summary>
        public static int GetModulesGroupIDCount(int groupID)
        {
            return WMSServiceProxy.GetModulesGroupIDCount(groupID);
        }

        /// <summary>
        /// Returns an object of Module filtered by id
        /// </summary>

        public static Module GetModuleByID(int moduleID)
        {
            return WMSServiceProxy.GetModuleByID(moduleID);
        }


        /// <summary>
        /// Insert a Module
        /// </summary>

        public static int InsertModule(int moduleID, string moduleName, int? updatedBy, DateTime? updatedDate, int groupID, string description)
        {
            return WMSServiceProxy.InsertModule(moduleID, moduleName, updatedBy, updatedDate, groupID, description);
        }


        /// <summary>
        /// Update a Module
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateModule(int moduleID, string moduleName, int? updatedBy, DateTime? updatedDate, int groupID, string description)
        {
            return UpdateModule(new Module(
                moduleID,
                moduleName,
                updatedBy,
                updatedDate,
                groupID,
                description));
        }


        /// <summary>
        /// Update a Module
        /// </summary>        
        public static bool UpdateModule(Module wMS_Module)
        {
            return WMSServiceProxy.UpdateModule(wMS_Module);
        }


        /// <summary>
        /// Delete a Module
        /// </summary>

        public static bool DeleteModule(int moduleID)
        {
            return WMSServiceProxy.DeleteModule(moduleID);
        }

        #endregion
    }
}