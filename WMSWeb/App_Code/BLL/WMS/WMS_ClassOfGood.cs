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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public  partial class ClassOfGood : BaseWMS
    {
        #region ListClassOfGood custom collection
        public  partial class ListClassOfGood : List<ClassOfGood>
        {
            public   ListClassOfGood () { }

        }

        private static ListClassOfGood converter(ClassOfGood[] objects)
        {
            ListClassOfGood list = new ListClassOfGood();
            foreach (ClassOfGood obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }


        #endregion

        #region ClassOfGood


        public static ClassOfGood.ListClassOfGood GetClassOfGoods()
        {
            return GetClassOfGoods("", 0, MAXROWS);
        }


        public static  ClassOfGood.ListClassOfGood GetClassOfGoods(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter( WMSServiceProxy.GetClassOfGoods(sortExpression, startRowIndex, maximumRows));
        }

        
        public static  int GetClassOfGoodsCount()
        {
            return WMSServiceProxy.GetClassOfGoodsCount();
        }

        
        public static  ClassOfGood.ListClassOfGood GetClassOfGoodsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetClassOfGoodsUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        
        public static  int GetClassOfGoodsUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetClassOfGoodsUpdatedByCount(userID);
        }

        
        public static  ClassOfGood GetClassOfGoodByID(int classID)
        {
            return WMSServiceProxy.GetClassOfGoodByID(classID);
        }


        public static int InsertClassOfGood(string Class, int? updatedBy, DateTime? updatedDate, string description)
        {
            return WMSServiceProxy.InsertClassOfGood(Class, updatedBy, updatedDate, description);
        }

        public static bool UpdateClassOfGood(int classID, string Class, int? updatedBy, DateTime? updatedDate, string description)
        {
            ClassOfGood clas = new ClassOfGood();
            clas.ClassID = classID;
            clas.Class = Class;
            clas.UpdatedBy = updatedBy;
            clas.UpdatedDate = updatedDate;
            clas.Description = description;

            return UpdateClassOfGood(clas);
        }
        
        public static  bool UpdateClassOfGood(ClassOfGood classOfGood)
        {
            return WMSServiceProxy.UpdateClassOfGood(classOfGood);
        }


        
        public static  bool DeleteClassOfGood(int classID)
        {
            return WMSServiceProxy.DeleteClassOfGood(classID);
        }

        #endregion
    }
}