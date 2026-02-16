using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Microsoft.Web.Services3.Security.Tokens;
using System.Configuration;
using System.Collections;
using QI.BLL.SOMS;

/// <summary>
/// Summary description for OutstandingByWarehouse
/// </summary>
namespace QI.BLL.WMS
{
    public class ShipmentViewModel : BaseSOMS
    {
        /// <summary>
        /// Query shipment View report
        /// </summary>
        /// <param name="param">Criteria</param>
        /// <param name="startRowIndex">StartRow Index</param>
        /// <param name="maximumRows">Page Size</param>
        /// <returns>Return the result of a page</returns>
        public DataSet GetShipmentView(object[] param, int startRowIndex, int maximumRows) 
        {
            return SOMSWebServiceProxy.GetShipmentView(param, startRowIndex, maximumRows);
        }
        /// <summary>
        /// Query the total Count, and Cache the result
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public int GetShipmentViewCount(object[] param) 
        {
            var count = 0;
            var Key = GetKey(param);
            if (BaseSOMS.Cache.Get(Key) == null | Convert.ToInt32(BaseSOMS.Cache.Get(Key)) == 0)
            {
                count = Convert.ToInt32(SOMSWebServiceProxy.GetShipmentViewCount(param));
                BaseSOMS.Insert(Key, count);
            }
            else
            {
                count = Convert.ToInt32(BaseSOMS.Cache.Get(Key));
            }
            return count;
        }
        /// <summary>
        /// Query shipment View report
        /// </summary>
        /// <param name="param">Criteria</param>
        /// <returns>Return the result</returns>
        public DataSet GetShipmentViewAll(object[] param)
        {
            return SOMSWebServiceProxy.GetShipmentViewAll(param);
        }

        /// <summary>
        /// Get the Key for the cache, seperated by "_" among Criteria items 
        /// </summary>
        /// <param name="param">Criteria</param>
        /// <returns>Return the Key</returns>
        public static string GetKey(object[] param)
        {
            var Key = new System.Text.StringBuilder();
            foreach (var item in param)
            {
                Key.Append(item.ToString()).Append("_");
            }
            return Key.ToString();
        }
        /// <summary>
        /// Clear the Cache for Total Count, Whenever Search is clicked, it is called
        /// </summary>
        /// <param name="param">Criteria</param>
        /// <returns>True if successful, False if failed</returns>
        public static bool ClearCache(object[] param)
        {
            try
            {
                BaseSOMS.Insert(GetKey(param), 0);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}