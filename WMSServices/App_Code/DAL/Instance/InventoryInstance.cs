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
using System.Configuration;
using QI;
using QI.DAL.Provider;

namespace QI.DAL.InstanceProvider
{
    internal static partial class SiteProvider
    {
        internal static InventoryProvider Inventory
        {
            get { return InventoryProvider.Instance; }
        }
    }
}