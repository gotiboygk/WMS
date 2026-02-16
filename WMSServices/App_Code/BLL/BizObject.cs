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
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Caching;
using QI;
using QI.DAL;

namespace QI.BLL
{
    public abstract class BizObject
    {
        protected const int MAXROWS = System.Int32.MaxValue / 2;

        protected static Cache Cache
        {
            get { return HttpContext.Current.Cache; }
        }

        protected static int GetPageIndex(int startRowIndex, int maximumRows)
        {
           if (maximumRows <= 0)
              return 0;
           else
              return (int)Math.Floor((double)startRowIndex / (double)maximumRows);
        } 

        /// <summary>
        /// Remove from the ASP.NET cache all items whose key starts with the input prefix
        /// </summary>
        protected static void PurgeCacheItems(string prefix)
        {
            prefix = prefix.ToLower();
            List<string> itemsToRemove = new List<string>();
            IDictionaryEnumerator enumerator = BizObject.Cache.GetEnumerator();

            while (enumerator.MoveNext())
            {
                if (enumerator.Key.ToString().ToLower().StartsWith(prefix))
                {
                    itemsToRemove.Add(enumerator.Key.ToString());
                }
            }

            foreach (string itemToRemove in itemsToRemove)
            {
                BizObject.Cache.Remove(itemToRemove);
            }
        }
        
        #region xml serialisation methods
        protected static bool SaveAsXml<T>(string path, List<T> objectList)
        {
            bool result = true;
            FileStream fs = new FileStream(path, FileMode.Create);
            try
            {
                System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(typeof(List<T>));
                x.Serialize(fs, objectList);
            }
            catch { result = false; } // do something here if error occurs
            finally { fs.Close(); }

            return result;
        }

        protected static List<T> LoadFromXml<T>(string path, List<T> objectList)
        {
            if (System.IO.File.Exists(path))
            {
                FileStream fo = new FileStream(path, FileMode.Open);
                try
                {
                    System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(typeof(List<T>));
                    objectList = (List<T>)x.Deserialize(fo);
                    fo.Close();
                }
                catch { } // we'd put error handling code in here
                finally { fo.Close(); }
            }
            return objectList;
        }
        #endregion
    }
}