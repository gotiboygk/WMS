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
using System.Data;
using System.Data.Common;
using System.Web;
using System.Web.Caching;
using QI;

namespace QI.DAL
{
    public abstract class DataAccess
    {
        #region properties
        private string _connectionString = "";
        private string _WMSconnectionString = "";
        private bool _enableCaching = true;
        private int _cacheDuration = 0;

        protected string ConnectionString
        {
            get { return _connectionString; }
            set { _connectionString = value; }
        }

        protected string WMSConnectionString
        {
            get { return _WMSconnectionString; }
            set { _WMSconnectionString = value; }
        }
        protected bool EnableCaching
        {
            get { return _enableCaching; }
            set { _enableCaching = value; }
        }

        protected int CacheDuration
        {
            get { return _cacheDuration; }
            set { _cacheDuration = value; }
        }
        #endregion

        #region methods
        protected int ExecuteNonQuery(DbCommand cmd)
        {
            try
            {
                return cmd.ExecuteNonQuery();
            }
            catch (DbException ex)
            {
                if (ex.ErrorCode != 0) // Assume the interesting stuff is in the first error   
                {
                    switch (ex.ErrorCode)
                    {
                        case -2146232060: // Foreign Key violation                
                            throw new InvalidOperationException("You can not delete this record, because dependent records are exist.", ex);
                                             
                        //case 2601: // Primary key violation 
                        //    throw new Exception("Some other helpful description", ex);
                        //   break;
                        
                        default:
                            throw new InvalidOperationException("An unspecified error accured.",ex);
                    }
                }
            }
            return 0;
        }

        protected IDataReader ExecuteReader(DbCommand cmd)
        {
            return this.ExecuteReader(cmd, CommandBehavior.Default);
        }

        protected IDataReader ExecuteReader(DbCommand cmd, CommandBehavior behavior)
        {
                return cmd.ExecuteReader(behavior);
        }

        protected object ExecuteScalar(DbCommand cmd)
        {
            return cmd.ExecuteScalar();
        }

        /// <summary>
        /// Cast DBNull using generics
        /// </summary>
        internal static T CastTo<T>(object value)
        {
            return value != DBNull.Value ? (T)value : default(T);
        }
        #endregion

        #region DAL cache (for ODBC paging only!!)
        internal protected static Cache DALCache
        {
            get { return HttpRuntime.Cache; }
        }

        internal void DALCacheData(string key, object data)
        {
            if (data != null)
            {
                DALCache.Insert(key, data, null, DateTime.Now.AddSeconds(300), TimeSpan.Zero);
            }
        }
        #endregion
        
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