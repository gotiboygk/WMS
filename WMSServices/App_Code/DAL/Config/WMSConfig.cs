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
        [ConfigurationProperty("wMS", IsRequired = true)]
        public WMSElement WMS
        {
            get { return (WMSElement)base["wMS"]; }
        }
    }

    #region wms element configuration
    public class WMSElement : BaseConfigElement
    {
        [ConfigurationProperty("connectionStringName")]
        public string ConnectionStringName
        {
            get { return (string)base["connectionStringName"]; }
            set { base["connectionStringName"] = value; }
        }

        public string ConnectionString
        {
            get
            {
                string connStringName = string.IsNullOrEmpty(this.ConnectionStringName) ? Globals.Settings.DefaultConnectionStringName : this.ConnectionStringName;
                return WebConfigurationManager.ConnectionStrings[connStringName].ConnectionString;
            }
        }

        [ConfigurationProperty("providerType", DefaultValue = "QI.DAL.SqlClient.WMS.DataProvider")]
        public string ProviderType
        {
            get { return (string)base["providerType"]; }
            set { base["providerType"] = value; }
        }

        [ConfigurationProperty("pageSize", DefaultValue = "10")]
        public int PageSize
        {
            get { return (int)base["pageSize"]; }
            set { base["pageSize"] = value; }
        }

        [ConfigurationProperty("enableChangelog", DefaultValue = "true")]
        public bool EnableChangelog
        {
            get { return (bool)base["enableChangelog"]; }
            set { base["enableChangelog"] = value; }
        }

        [ConfigurationProperty("enableCaching")]
        public bool EnableCaching
        {
            get { return Convert.ToBoolean(WebConfigurationManager.AppSettings["EnableCaching"]); }
        }

        [ConfigurationProperty("cacheDuration")]
        public int CacheDuration
        {
            get { return Convert.ToInt32(WebConfigurationManager.AppSettings["CacheDuration"]); }
        }
    }
    #endregion
}