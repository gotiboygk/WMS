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
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.Inventory
{
    /// <remarks/>
    public partial class ValidCountry : BaseInventory
    {

        #region ListValidCountry custom collection
        public partial class ListValidCountry : List<ValidCountry>
        {
            public ListValidCountry() { }
        }

        private static ListValidCountry converter(ValidCountry[] objects)
        {
            ListValidCountry list = new ListValidCountry();
            foreach (ValidCountry obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }
        #endregion

        #region ValidCoutry

        /// <summary>
        /// Returns a collection with all ValidCountry
        /// </summary>
        ///LOCAL
        public static ListValidCountry GetValidCountries()
        {
            return GetValidCountries("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ValidCountry
        /// </summary>

        public static ListValidCountry GetValidCountries(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSQNDBServiceProxy.GetValidCountries(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of ValidCountry
        /// </summary>

        public static int GetValidCountriesCount()
        {
            return WMSQNDBServiceProxy.GetValidCountriesCount();
        }

        /// <summary>
        /// Returns the total number of ValidCountry
        /// </summary>

        public static string GetCountryCode(String countryName)
        {
            return WMSQNDBServiceProxy.GetCountryCode(countryName);
        }

        /// <summary>
        /// Returns an object of ValidCountry filtered by id
        /// </summary>

        public static ValidCountry GetValidCountryByID(string countryCode)
        {
            return WMSQNDBServiceProxy.GetValidCountryByID(countryCode);
        }


        #endregion
    }
}