using System;
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QI.BLL.WMS
{
    public static class UIHelper
    {
        /// <summary>
        /// Add Product into product search list, Product Code - Product Name
        /// </summary>
        /// <param name="listBox">List box to add product</param>
        /// <param name="ProductCode">Input product code</param>
        /// <returns>return empty if successful, else error msg</returns>
        public static string AddSearchProduct(this ListBox listBox, string ProductCode, bool isValueProductSupplimentID)
        {
            var productCode = Validation.GetProductCode(ProductCode);
            if (Globals.IsNumeric(productCode))
            {
                var product = ProductSuppliment.GetProductSupplimentByCode(productCode);
                var text = string.Format("{0} - {1}", productCode, product.DefaultLookUpText);
                if (listBox.Items.FindByText(text) == null)
                    if (isValueProductSupplimentID)
                        listBox.Items.Add(new ListItem(text, product.ProductSupplimentID.ToString()));
                    else
                        listBox.Items.Add(new ListItem(text, productCode));
            }
            else if (!string.IsNullOrEmpty(productCode))
            {
                return productCode;
            }
            return string.Empty;
        }
    }
}