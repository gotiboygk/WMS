using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using QI.DAL;
using System.Collections.Generic;

/// <summary>
/// Summary description for CustomBOMKitDetails
/// </summary>
namespace QI.DAL.Entity.CKit
{
    public class CustomBOMKitDetails : DataAccess
    {
        public CustomBOMKitDetails()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public CustomBOMKitDetails(decimal kitLogID, decimal bomLogID, decimal bomLotID, Int64 productID, Int64? assemblyID, int fg_qty, int combo_qty, string status, DateTime? updatedDate, Decimal shipNo)
        {

            this.KitLogID = kitLogID;
            this.BOMLogID = bomLogID;
            this.BOMLotID = bomLotID;
            this.ProductID = productID;
            this.AssemblyID = assemblyID;
            this.FG_Qty = fg_qty;
            this.Combo_Qty = combo_qty;
            this.Status = status;
            this.UpdatedDate = updatedDate;
            this.ShipNo = shipNo;
        }

        #region ListBOMKitDetails custom collection
        public partial class ListCustomBOMKitDetails : List<CustomBOMKitDetails>
        {
            public ListCustomBOMKitDetails() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<CustomBOMKitDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region properties
        private Decimal _kitLogID;
        public Decimal KitLogID
        {
            get { return _kitLogID; }
            set { _kitLogID = value; }
        }

        private Decimal _bomLogID;
        public Decimal BOMLogID
        {
            get { return _bomLogID; }
            set { _bomLogID = value; }
        }

        private Decimal _bomLotID;
        public Decimal BOMLotID
        {
            get { return _bomLotID; }
            set { _bomLotID = value; }
        }

        private Int64 _productID;
        public Int64 ProductID
        {
            get { return _productID; }
            set { _productID = value; }
        }

        private Int64? _assemblyID;
        public Int64? AssemblyID
        {
            get { return _assemblyID; }
            set { _assemblyID = value; }
        }

        private int _fg_qty;
        public int FG_Qty
        {
            get { return _fg_qty; }
            set { _fg_qty = value; }
        }

        private int _combo_qty;
        public int Combo_Qty
        {
            get { return _combo_qty; }
            set { _combo_qty = value; }
        }

        private string _status;
        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }

        }

        private Decimal _shipNo;
        public Decimal ShipNo
        {
            get { return _shipNo; }
            set { _shipNo = value; }

        }

        # endregion
    }
}