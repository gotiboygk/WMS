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
        /// <summary>
        /// Convert Key
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static System.Collections.Hashtable List2HashTable<T>(T[] list)
        {
            var hashtable = new System.Collections.Hashtable();
            if (list.Count() == 0)
                return hashtable;

            var Key = Convert.ToInt64(0);
            var Value = new object();
            foreach (var item in list)
            {
                var properties = item.GetType().GetProperties();

                foreach (var property in properties)
                {
                    if (property.Name.Equals("Key"))
                        Key = property.GetValue(item, null) == null ? Convert.ToInt64(0) : Convert.ToInt64( property.GetValue(item, null));
                    else
                        Value = property.GetValue(item, null);
                }
                hashtable.Add(Key, Value);
            }
            return hashtable;
        }

        public static System.Collections.Hashtable List2HashTable(QI.BLL.WMS.KeyValueOfStringString[] list)
        {
            var hashtable = new System.Collections.Hashtable();
            if (list.Count() == 0)
                return hashtable;

            foreach (var item in list)
            {
                hashtable.Add(item.Key.ToString(), item.Value.ToString());
            }
            return hashtable;
        }
    }
}
