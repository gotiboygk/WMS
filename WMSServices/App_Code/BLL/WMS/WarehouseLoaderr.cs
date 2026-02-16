using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Threading;
using System.Text.RegularExpressions;
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{

/// <summary>
/// Summary description for NewsLetter
/// </summary>
/// 
    public class QNDBWarehouseLoader
    {
        /***********************************
         * Static properties
         ************************************/
        public static ReaderWriterLock Lock = new ReaderWriterLock();

        private static bool _isProcessing = false;
        public static bool IsProcessing
        {
            get { return _isProcessing; }
            private set { _isProcessing = value; }
        }

        
        /// <summary>
        /// Sends a newsletter
        /// </summary>
        public static int UpdateWarehouseSupplimentFromQNDB()
        {
            Lock.AcquireWriterLock(Timeout.Infinite);
            QNDBWarehouseLoader.IsProcessing = true;
            Lock.ReleaseWriterLock();


            // send the newsletters asynchronously
            ThreadStart pts = new ThreadStart(InsertWarehouseSupplimentFromQNDB);
            Thread thread = new Thread(pts);
            thread.Name = "InsertWarehouseSupplimentFromQNDB";
            thread.Priority = ThreadPriority.Highest;
            thread.Start();

            return 1;
        }

        /// <summary>
        /// Updates Product Suppliment from QNDB Product details
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        private static void InsertWarehouseSupplimentFromQNDB()
        {
            SiteProvider.WMS.UpdateWarehouseSupplimentFromQNDB();

            Lock.AcquireWriterLock(Timeout.Infinite);
            QNDBWarehouseLoader.IsProcessing = false;
            Lock.ReleaseWriterLock();
           
        }
               

    }
}
