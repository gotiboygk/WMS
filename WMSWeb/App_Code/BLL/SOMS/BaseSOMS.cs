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
using System.Web;
using System.Web.Caching;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Web.Services3.Security.Tokens;
using System.Configuration;

namespace QI.BLL.SOMS
{
    public abstract partial class BaseSOMS : QI.BLL.WMS.BizObject
    {
        protected static SOMSWebService SOMSWebServiceProxy
        {
            get
            {
                SOMSWebService proxy = null;

                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.Cache["SOMSWebServiceProxy" + HttpContext.Current.User.Identity.Name] != null)
                    {
                        proxy = (SOMSWebService)HttpContext.Current.Cache["SOMSWebServiceProxy" + HttpContext.Current.User.Identity.Name];
                    }
                    else
                        HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
                }
                else
                    HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");

                return proxy;
            }
        }

        protected const int MAXROWS = System.Int32.MaxValue / 2;

        protected internal static void Insert(string key, object data)
        {
            bool enableCache = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableCaching"]);
            if (enableCache && data != null)
            {
                int CacheDuration = Convert.ToInt32(ConfigurationManager.AppSettings["CacheDuration"]);
                Cache.Insert(key, data, null, DateTime.UtcNow.AddSeconds(CacheDuration), Cache.NoSlidingExpiration);
            }
        }
    }
}