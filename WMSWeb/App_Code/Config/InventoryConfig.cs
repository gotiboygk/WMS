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
using System.Web.Configuration;
using System.Data;

namespace QI
{
    public partial class MyAppSection : BaseConfigSection
    {
        [ConfigurationProperty("inventory", IsRequired = true)]
        public InventoryElement Inventory
        {
            get { return (InventoryElement)base["inventory"]; }
        }
    }

    #region inventory element configuration
    public class InventoryElement : BaseConfigElement
    {
       
        
        [ConfigurationProperty("pageSize", DefaultValue = "25")]
        public int PageSize
        {
            get { return (int)base["pageSize"]; }
            set { base["pageSize"] = value; }
        }

    }
    #endregion
}