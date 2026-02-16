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

namespace QI.BLL.WMS
{
    public partial class User : BaseWMS
    {
        #region ListUser custom collection extensions
        public partial class ListUser : List<User>
        {
        // your user cutom code for ListUser goes here
        }
        #endregion
        
        #region user content at User level
        // just rename this file to UserDetails.cs and you're away
        // this would probably contain collection and parent objects plus static methods and any
        // other custom business logic


        /// <summary>
        /// Returns an object of User filtered by Username and password
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static User GetUserByUsernameAndPassword(string username, string password)
        {
            User wMS_UserByID = null;
            string key = "WMS_User_GetUserByUsernameAndPassword_" + username;

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_UserByID = (User)data;
            }
            else
            {
                wMS_UserByID = User.GetUserFromUserDetails(SiteProvider.WMS.GetUserByUsernameAndPassword(username, password));
                BaseWMS.CacheData(key, wMS_UserByID);
            }
            return wMS_UserByID;
        }


        /// <summary>
        /// Returns returns true, if Username is available for new user.
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static bool GetIsUserNameAvailable(string username)
        {
           return  SiteProvider.WMS.GetIsUserNameAvailable(username);
        }
        
        

        #endregion
    }
}