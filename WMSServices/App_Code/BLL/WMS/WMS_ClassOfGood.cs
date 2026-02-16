//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class ClassOfGood : BaseWMS
    {
        #region ListClassOfGood custom collection
        public partial class ListClassOfGood : List<ClassOfGood>
        {
            public ListClassOfGood () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ClassOfGood> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public ClassOfGood() 
        {
            this.ProductSuppliments = new BLL.WMS.ProductSuppliment.ListProductSuppliment();
        }

        public ClassOfGood(int classID, string @class, int? updatedBy, DateTime? updatedDate, string description)
        {
            this.ClassID = classID;
            this.Class = @class;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
        }

        public ClassOfGood Clone() 
        { 
            ClassOfGood newClassOfGood = new ClassOfGood(
                this.ClassID,
                this.Class,
                this.UpdatedBy,
                this.UpdatedDate,
                this.Description);
            newClassOfGood.ProductSuppliments = this.ProductSuppliments;
            return newClassOfGood;
        }
        #endregion

        #region properties
        private int _classID;
        public int ClassID
        {
            get 
            { 
                return _classID;
            }
            set 
            { 
                _classID = value; 
            }
        }

        private string _class;
        public string Class
        {
            get 
            { 
                return _class;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for Class", value, value.ToString());
                _class = value; 
            }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get 
            { 
                return _updatedBy;
            }
            set 
            { 
                _updatedBy = value; 
            }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get 
            { 
                return _updatedDate;
            }
            set 
            { 
                _updatedDate = value; 
            }
        }

        private string _description;
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value;
            }
        }


        public string DefaultLookUpText
        {
            get { return this.Class; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSuppliments { get; set; }
        #endregion

        #region parent objects

        private User _userUpdatedBy = null;
        public User UserByUpdatedBy
        {
            get {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set { }
        }
        #endregion

        #region child collections

        private BLL.WMS.ProductSuppliment.ListProductSuppliment _productsupplimentsClassID = null;
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSupplimentsByClassID
        {
            get
            {
                if (_productsupplimentsClassID == null)
                    _productsupplimentsClassID = BLL.WMS.ProductSuppliment.GetProductSupplimentsClassID(this.ClassID);
                return _productsupplimentsClassID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all ClassOfGood
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListClassOfGood GetClassOfGoods()
        {
            return ClassOfGood.GetClassOfGoods("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ClassOfGood
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListClassOfGood GetClassOfGoods(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListClassOfGood list_ClassOfGood = null;
            string key = "WMS_ClassOfGood_GetClassOfGoods_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_ClassOfGood = (ListClassOfGood)data;
            }
            else
            {
                list_ClassOfGood = ClassOfGood.GetClassOfGoodListFromClassOfGoodDetailsList(SiteProvider.WMS.GetClassOfGoods(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_ClassOfGood);
            }
            return list_ClassOfGood;
        }

        /// <summary>
        /// Returns the total number of ClassOfGood
        /// </summary>
        public static int GetClassOfGoodsCount()
        {
            int ClassOfGoodCount = 0;
            string key = "WMS_ClassOfGood_GetClassOfGoodsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ClassOfGoodCount = (int)data;
            }
            else
            {
                ClassOfGoodCount = SiteProvider.WMS.GetClassOfGoodsCount();
                BaseWMS.CacheData(key, ClassOfGoodCount);
            }
            return ClassOfGoodCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all ClassOfGood by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListClassOfGood GetClassOfGoodsUpdatedBy(int userID)
        {
            return ClassOfGood.GetClassOfGoodsUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListClassOfGood GetClassOfGoodsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListClassOfGood list_WMS_ClassOfGood = null;

            string key = "WMS_ClassOfGoodGetClassOfGoodsUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ClassOfGood = (ListClassOfGood)data;
            }
            else
            {
                list_WMS_ClassOfGood = ClassOfGood.GetClassOfGoodListFromClassOfGoodDetailsList(SiteProvider.WMS.GetClassOfGoodsUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ClassOfGood);
            }
            return list_WMS_ClassOfGood;
        }

        /// <summary>
        /// Returns the total number of ClassOfGood
        /// </summary>
        public static int GetClassOfGoodsUpdatedByCount(int userID)
        {
            int ClassOfGoodCount = 0;
            string key = "WMS_ClassOfGoodGetClassOfGoodsUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ClassOfGoodCount = (int)data;
            }
            else
            {
                ClassOfGoodCount = SiteProvider.WMS.GetClassOfGoodsUpdatedByCount(userID);
                BaseWMS.CacheData(key, ClassOfGoodCount);
            }
            return ClassOfGoodCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of ClassOfGood filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ClassOfGood GetClassOfGoodByID(int classID)
        {
            ClassOfGood wMS_ClassOfGoodByID = null;
            string key = "WMS_ClassOfGood_GetClassOfGoodByID_" + classID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_ClassOfGoodByID = (ClassOfGood)data;
            }
            else
            {
                wMS_ClassOfGoodByID = ClassOfGood.GetClassOfGoodFromClassOfGoodDetails(SiteProvider.WMS.GetClassOfGoodByID(classID));
                BaseWMS.CacheData(key, wMS_ClassOfGoodByID);
            }
            return wMS_ClassOfGoodByID;
        }

        /// <summary>
        /// Insert a ClassOfGood and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertClassOfGood(ClassOfGood classofgood)
        {
            int classid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master ClassOfGood
            /* 
               we plug the classid variable into 
               any child instance where ClassID is required
            */
            try
            {
                TransManager.BeginTransaction();
                classid = SiteProvider.WMS.InsertClassOfGood(new ClassOfGoodDetails(
                0,
                classofgood.Class,
                classofgood.UpdatedBy,
                classofgood.UpdatedDate,
                classofgood.Description));

                // insert the child ProductSuppliment
                foreach (BLL.WMS.ProductSuppliment item in classofgood.ProductSuppliments)
                {
                    ProductSupplimentDetails productsuppliment = new ProductSupplimentDetails(
                        item.ProductSupplimentID,
                        item.ProductID,
                        item.ProductDesc,
                        item.CategoryID,
                        item.ProductTypeID,
                        classid,
                        item.ProductImage,
                        item.UOM,
                        item.Height,
                        item.Width,
                        item.Length,
                          item.Height1,
                        item.Width1,
                        item.Length1,
                        item.Height2,
                        item.Width2,
                        item.Length2,
                        item.Height3,
                        item.Width3,
                        item.Length3,
                        item.SUOM1,
                        item.SUOM2,
                        item.SUOM3,
                        item.Factor1,
                        item.Factor2,
                        item.Factor3,
                        item.GrossWeight,
                        item.GrossWeight1,
                        item.GrossWeight2,
                        item.GrossWeight3,
                        item.Price,
                        item.MovementType,
                        item.Attachment1,
                        item.Attachment2,
                        item.CountryOfOrigin,
                        item.Barcode,
                        item.Tariff,
                        item.Price1,
                        item.Price2,
                        item.Price3,
                        item.Price4,
                        item.Price5,
                        item.BufferLevel,
                        item.ChelanNo,
                        item.Status,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.CycleCountDays,
                        item.LastCountDate);
                    SiteProvider.WMS.InsertProductSuppliment(productsuppliment);
                }

                TransManager.CommitTransaction();
                BizObject.PurgeCacheItems("WMS_ProductSuppliment");
                BizObject.PurgeCacheItems("WMS_ClassOfGood");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////   scope.Complete();
            /////}
            return classid;
        }

        /// <summary>
        /// Insert a ClassOfGood
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertClassOfGood(string @class, int? updatedBy, DateTime? updatedDate, string description)
        {
            int ret = SiteProvider.WMS.InsertClassOfGood(new ClassOfGoodDetails(
                0,
                @class,
                updatedBy,
                updatedDate,
                description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Class_of_Goods),
                    updatedBy, "Class Of Goods", Actions.Add.ToString(),
                    "'" + @class + "' has been Added.");
            }

            BizObject.PurgeCacheItems("WMS_ClassOfGood");
            return ret;
        }

        /// <summary>
        /// Update a ClassOfGood
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateClassOfGood(int classID, string @class, int? updatedBy, DateTime? updatedDate, string description)
        {
            return ClassOfGood.UpdateClassOfGood(new ClassOfGood(
                classID,
                @class,
                updatedBy,
                updatedDate,
                description));
        }

        /// <summary>
        /// Update a ClassOfGood
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateClassOfGood(ClassOfGood wMS_ClassOfGood)
        {
            bool ret = SiteProvider.WMS.UpdateClassOfGood(new ClassOfGoodDetails(
                wMS_ClassOfGood.ClassID,
                wMS_ClassOfGood.Class,
                wMS_ClassOfGood.UpdatedBy,
                wMS_ClassOfGood.UpdatedDate,
                wMS_ClassOfGood.Description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Class_of_Goods),
                    wMS_ClassOfGood.UpdatedBy, "Class Of Goods", Actions.Update.ToString(),
                    "'" + wMS_ClassOfGood.Class + "' has been Updated.");
            }


            BizObject.PurgeCacheItems("WMS_ClassOfGood");
            return ret;
        }


        /// <summary>
        /// Delete a ClassOfGood
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteClassOfGood(int classID)
        {
            bool ret = SiteProvider.WMS.DeleteClassOfGood(classID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Class_of_Goods),
                    Globals.LoggedinUserID(), "Class Of Goods", Actions.Delete.ToString(),
                    string.Format("Class# " + classID.ToString() + " has been ", ret == true ? " Deleted." : " tried to delete."));
            }

            BizObject.PurgeCacheItems("WMS_ClassOfGood");
            return ret;
        }

        /// <summary>
        /// Returns a ClassOfGood object filled with the data taken from the input ClassOfGoodDetails
        /// </summary>
        private static ClassOfGood GetClassOfGoodFromClassOfGoodDetails(ClassOfGoodDetails wMS_ClassOfGood)
        {
            return wMS_ClassOfGood != null ? new ClassOfGood(
                wMS_ClassOfGood.ClassID,
                wMS_ClassOfGood.Class,
                wMS_ClassOfGood.UpdatedBy,
                wMS_ClassOfGood.UpdatedDate,
                wMS_ClassOfGood.Description) : null;
        }

        /// <summary>
        /// Returns a list of ClassOfGood objects filled with the data taken from the input list of ClassOfGoodDetails
        /// </summary>
        internal static ListClassOfGood GetClassOfGoodListFromClassOfGoodDetailsList(ClassOfGoodDetails.ListClassOfGoodDetails recordset)
        {
            ListClassOfGood list_wMS_ClassOfGood = new ListClassOfGood();
            recordset.ForEach(delegate(ClassOfGoodDetails record)
            {
                list_wMS_ClassOfGood.Add(ClassOfGood.GetClassOfGoodFromClassOfGoodDetails(record));
            });
            return list_wMS_ClassOfGood;
        }
        #endregion
    }
}