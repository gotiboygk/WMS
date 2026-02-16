//--------------------------------------------------------------------------------
// <Customization> 
//     Created: Tuesday October 21, 2008  
//
//     This file can be used to save custom user code and 
//     won't be over-written in subsequent runs if renamed 
//     from SqlInventoryProvider.txt 
//
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//
// </Customization>  
//--------------------------------------------------------------------------------
using System;
using System.Collections;
using System.Collections.Generic;
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    public partial class WarehouseSuppliment : BaseWMS
    {
        #region ListWarehouseSuppliment custom collection extensions
        public partial class ListWarehouseSuppliment : List<WarehouseSuppliment>
        {
        // your user cutom code for ListWarehouseSuppliment goes here
        }
        #endregion
        
        #region user content at WarehouseSuppliment level
        // just rename this file to WarehouseSupplimentDetails.cs and you're away
        // this would probably contain collection and parent objects plus static methods and any
        // other custom business logic

        /// <summary>
        /// Updates Warehouse Suppliment from QNDB Warehouse
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static int UpdateWarehouseSupplimentFromQNDB()
        {
            int ret = SiteProvider.WMS.UpdateWarehouseSupplimentFromQNDB();

            BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            return ret;
        }


        #endregion
    }
}