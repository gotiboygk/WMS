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
    public class BaseConfigSection : ConfigurationSection
    {
          
    }

    public class BaseConfigElement : ConfigurationElement
    {
        // any site-wide config settings could go here
    }
}