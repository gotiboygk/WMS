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
using System.Collections;
using System.Collections.Generic;
using QI;
using Microsoft.Web.Services3.Security.Tokens;
using System.Web;

namespace QI.BLL.Inventory
{
  
    public abstract partial class BaseInventory : BizObject
    {
        protected static WMSQNDBService WMSQNDBServiceProxy
        {
            get
            {
                WMSQNDBService proxy = null;
         
                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.Cache["WMSQNDBProxy" + HttpContext.Current.User.Identity.Name] != null)
                    {
                        proxy = (WMSQNDBService)HttpContext.Current.Cache["WMSQNDBProxy" + HttpContext.Current.User.Identity.Name];
                    }
                    else
                        HttpContext.Current.Response.Redirect("Login.aspx");
                }
                else
                    HttpContext.Current.Response.Redirect("Login.aspx");

                return proxy;
            }
        }

        protected const int MAXROWS = System.Int32.MaxValue / 2;
    }
}