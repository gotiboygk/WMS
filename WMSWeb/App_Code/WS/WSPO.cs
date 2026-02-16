using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for WSPO
/// </summary>
namespace QI.WS
{
    public class WSPO
    {     
        private decimal _pONo;
        public decimal PONo
        {
            get { return _pONo; }
            set { _pONo =  value; }

        }

        private DateTime _createDate;
        public DateTime CreateDate
        {
            get { return _createDate; }
            set { _createDate = value; }
        }

        private string _supplierID;
        public string SupplierID
        {
            get { return _supplierID; }
            set { _supplierID = value; }
        }

        private string _supplierName;
        public string SupplierName
        {
            get { return _supplierName; }
            set { _supplierName = value; }
        }

        private string _prodCode;
        public string ProdCode
        {
            get { return _prodCode; }
            set { _prodCode = value; }
        }
        private int _prodQuantity;
        public int ProdQuantity
        {
            get { return _prodQuantity; }
            set { _prodQuantity = value; }
        }

        public string _SubProdCode;
        public string SubProdCode
        {
            get { return _SubProdCode; }
            set { _SubProdCode = value; }
        }

        private int _subProdQuantity;
        public int SubProdQuantity
        {
            get { return _subProdQuantity; }
            set { _subProdQuantity = value; }
        }

        public string _pOStatus;
        public string POStatus
        {
            get { return _pOStatus; }
            set { _pOStatus = value; }
        }

        public WSPO(decimal pONo, DateTime createDate, string supplierID, string supplierName, string prodCode,
                    int prodQuantity, string subProdCode, int subProdQuantity, string pOStatus)
        {
            this.PONo = pONo;
            this.CreateDate = createDate;
            this.SupplierID = supplierID;
            this.SupplierName = supplierName;
            this.ProdCode = prodCode;
            this.ProdQuantity = prodQuantity;
            this.SubProdCode = subProdCode;
            this.SubProdQuantity = subProdQuantity;
            this.POStatus = pOStatus;
        }
    }
}
