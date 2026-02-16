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
using System.Data;
using QI.DAL.Entity;

namespace QI.DAL.Provider
{
    internal abstract partial class InventoryProvider : DataAccess
    {
        #region user content
        // all your good stuff that you dont want to lose in re-generation goes here.
        // just rename this file to InventoryProvider.cs and you're away
        // this would probably contain abstract methods that would be overriden in your
        // SQL custom file.
        #endregion

        internal abstract ReturnListDetails.ListReturnDetails GetRptReturnList(string prodCode, string dayFr, string dayTo, string pType, int wareHouseId);
    }
}