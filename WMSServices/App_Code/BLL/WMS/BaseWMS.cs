//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using QI;
//using QI.DAL;

using System;
using System.Web.Caching;

namespace QI.BLL.WMS
{
    public abstract class BaseWMS : BizObject
    {
        protected internal static WMSElement Settings
        {
            get { return Globals.Settings.WMS; }
        }

        /// <summary>
        /// Cache the input data, if caching is enabled
        /// </summary>
        protected internal static void CacheData(string key, object data)
        {
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                //BizObject.Cache.Insert(key, data, null, DateTime.Now.AddSeconds(BaseWMS.Settings.CacheDuration), TimeSpan.Zero);
                BizObject.Cache.Insert(key, data, null, DateTime.UtcNow.AddSeconds(BaseWMS.Settings.CacheDuration), Cache.NoSlidingExpiration);
            }
        }
    }
}