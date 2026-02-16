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
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Caching;
using QI;

namespace QI.BLL.WMS
{
    public abstract partial class BizObject
    {
        protected const int MAXROWS = System.Int32.MaxValue / 2;

        protected static Cache Cache
        {
            get { return HttpContext.Current.Cache; }
        }
    }
}