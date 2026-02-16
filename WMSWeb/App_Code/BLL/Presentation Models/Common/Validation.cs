using System;
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Web.Services.Protocols;


namespace QI.BLL.WMS
{
    public partial class Validation : BaseWMS
    {
        public static string CheckDateParameters(int YearFrom, int YearTo, int WeekFrom, int WeekTo)
        {
            if (YearFrom < 0 | YearTo < 0 | WeekFrom < 0 | WeekTo < 0 | YearFrom > YearTo | WeekFrom > WeekTo)
            {
                return "Invalid date range! Please check and try again.";
            }
            return string.Empty;
        }

        public static string GetProductCode(string input)
        {
            var errMsg = "Please Input a valid Product.";

            if (string.IsNullOrEmpty(input))
                return string.Empty;
            else if (input.Trim().Length >= 10)
            {
                var productCode = input.Trim().Substring(0, 10);
                if (!Globals.IsNumeric(productCode))
                {
                    return errMsg;
                }
                else if (!QI.BLL.Inventory.Product.IsProductCodeAvailable(productCode))
                {
                    return productCode;
                }
                else
                {
                    return errMsg;
                }
            }
            else
            {
                return errMsg;
            }
        }
    }
}

