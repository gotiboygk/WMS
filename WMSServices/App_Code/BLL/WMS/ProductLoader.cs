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
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{

/// <summary>
/// Summary description for NewsLetter
/// </summary>
/// 
    public class QNDBProductLoader : BaseWMS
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
        public static int UpdateProductSupplimentFromQNDB()
        {
            Lock.AcquireWriterLock(Timeout.Infinite);
            QNDBProductLoader.IsProcessing = true;
            Lock.ReleaseWriterLock();


            // send the newsletters asynchronously
            ThreadStart pts = new ThreadStart(InsertProductSupplimentFromQNDB);
            Thread thread = new Thread(pts);
            thread.Name = "InsertProductSupplimentFromQNDB";
            thread.Priority = ThreadPriority.Highest;
            thread.Start();

            return 1;
        }

        /// <summary>
        /// Updates Product Suppliment from QNDB Product details
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        private static void InsertProductSupplimentFromQNDB()
        {
           
            QI.BLL.Inventory.Product.ListProduct products = QI.BLL.Inventory.Product.GetProductsFromQNDB();
           
            ///// using (TransactionScope scope = new TransactionScope())
            ///// {
            try
            {
                 foreach (QI.BLL.Inventory.Product product in products)
                {
                    SiteProvider.WMS.InsertProductSuppliment(new ProductSupplimentDetails(0, product.ProdCode, product.ProdName, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, Globals.GetUniqueKey(12), null,null, null,null,null,null,null,null, true, null, null, null, null));
                }
               
            }
            catch
            {
                
            }
            /////scope.Complete();
            ///// }  

            Lock.AcquireWriterLock(Timeout.Infinite);
            QNDBProductLoader.IsProcessing = false;
            Lock.ReleaseWriterLock();

           // BizObject.PurgeCacheItems("WMS_ProductSuppliment");
            
        }
               

    }
}
