using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace QI.BLL.Inventory
{
    public partial class ReturnList : BaseInventory
    {
        public partial class ListReturn : List<ReturnList>
        {
            public ListReturn() { }
        }

        private static ListReturn converter(ReturnList[] objects)
        {
            ListReturn list = new ListReturn();
            foreach (ReturnList obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        public static DataSet GetRptReturnList()
        {
            return GetRptReturnList("", "", "", "", 0);
        }
        /// <summary>
        /// Returns a collection with all Product
        /// </summary>

        public static DataSet GetRptReturnList(string prodCode, string dayFr, string dayTo, string pType, int wareHouseId)
        {
            //return WMSQNDBServiceProxy.GetRptReturnList(prodCode, dayFr, dayTo, pType, wareHouseId);
            return null;
        }
    }
}
