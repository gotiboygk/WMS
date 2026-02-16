using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;

namespace Utilities
{
    /// <summary>
    /// Summary description for Utility
    /// Author James 2011-04-21
    /// </summary>
    public partial class Utility
    {
        public Utility()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public static List<Parameters.KeyValue<string, string>> Hashtable2List(System.Collections.Hashtable hashtable)
        {
            var list = new List<Parameters.KeyValue<string, string>>();

            foreach (System.Collections.DictionaryEntry item in hashtable)
            {
                var pickitem = new Parameters.KeyValue<string, string>();
                pickitem.Key = item.Key.ToString();
                pickitem.Value = item.Value.ToString();
                list.Add(pickitem);
            }
            return list;
        }
    }

    public static class StringHelper
    {
        public static string Null2Empty(this string value)
        {
            if (value == null)
                return string.Empty;
            return value;
        }
    }

    public static class CloneHelper
    {
        /// <summary>
        /// Generically clone an object's all properties into a new one
        /// </summary>
        /// <typeparam name="T">Generic type</typeparam>
        /// <param name="source">the source object to be cloned</param>
        /// <param name="target">the cloned new object</param>
        /// <returns>cloned new object</returns>
        public static T Clone<T>(this T source, T target) 
        {     
            var sourceProperties = source.GetType().GetProperties();
            var targetProperties = target.GetType().GetProperties();

            foreach (var NewProperty in targetProperties)
            {
                foreach (var OldProperty in sourceProperties)
                {
                    if (OldProperty.Name.Equals(NewProperty.Name))
                    {
                        var value = OldProperty.GetValue(source, null);
                        if (value != null)
                        {
                            NewProperty.SetValue(target, value, null);
                        }
                    }
                }
            }
            return target;
        }

    }
}