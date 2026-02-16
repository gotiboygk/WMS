//--------------------------------------------------------------------------------
// <Customization> 
//     Created: Tuesday October 21, 2008  
//
//     This file can be used to save custom user code and 
//     won't be over-written in subsequent runs if renamed 
//     from SqlInventoryProvider.txt 
//
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//
// </Customization>  
//--------------------------------------------------------------------------------
using System;
using System.Collections;
using System.Collections.Generic;
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.Inventory
{
    public partial class ProdCombination : BaseInventory
    {
        #region ListProdCombination custom collection extensions
        public partial class ListProdCombination : List<ProdCombination>
        {
        // your user cutom code for ListProdCombination goes here
        }
        #endregion
        
        #region user content at ProdCombination level
        // just rename this file to ProdCombinationDetails.cs and you're away
        // this would probably contain collection and parent objects plus static methods and any
        // other custom business logic
        #endregion


        /// <summary>
        /// Returns a collection with all ProdCombination
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProdCombination GetProdCombinationByMainProdCode(string prodCode)
        {
            return ProdCombination.GetProdCombinationByMainProdCode(prodCode,"", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ProdCombination
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProdCombination GetProdCombinationByMainProdCode(string prodCode,string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProdCombination list_ProdCombination = null;
            string key = "Inventory_ProdCombination_GetProdCombinationByMainProdCode_" + prodCode + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_ProdCombination = (ListProdCombination)data;
            }
            else
            {
                list_ProdCombination = ProdCombination.GetProdCombinationListFromProdCombinationDetailsList(SiteProvider.Inventory.GetProdCombinationByMainProdCode(prodCode, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_ProdCombination);
            }
            return list_ProdCombination;
        }

        /// <summary>
        /// Returns the total number of ProdCombination
        /// </summary>
        public static int GetProdCombinationByMainProdCodeCount(string prodCode)
        {
            int ProdCombinationCount = 0;
            string key = "Inventory_ProdCombination_GetProdCombinationByMainProdCode_" + prodCode + "_Count";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                ProdCombinationCount = (int)data;
            }
            else
            {
                ProdCombinationCount = SiteProvider.Inventory.GetProdCombinationByMainProdCodeCount(prodCode);
                BaseInventory.CacheData(key, ProdCombinationCount);
            }
            return ProdCombinationCount;
        } 
        
    }
}