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
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.BLL.WMS
{
    public partial class User : BaseWMS
    {
        #region ListUser custom collection
        public partial class ListUser : List<User>
        {
            public ListUser() { }
        }

        private static ListUser converter(User[] objects)
        {
            ListUser list = new ListUser();
            foreach (User obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }
        #endregion

        #region User

        /// <summary>
        /// Returns a collection with all User
        /// </summary>
        ///LOCAL
        public static User.ListUser GetUsers()
        {
            return GetUsers("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all User
        /// </summary>

        public static User.ListUser GetUsers(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetUsers(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of User
        /// </summary>

        public static int GetUsersCount()
        {
            return WMSServiceProxy.GetUsersCount();
        }

        #region parent methods

        /// <summary>
        ///  Returns a collection with all User by UpdatedBy
        /// </summary>
        ///LOCAL
        public static User.ListUser GetUsersUpdatedBy(int userID)
        {
            return GetUsersUpdatedBy(userID, "", 0, MAXROWS);
        }

        public static User.ListUser GetUsersUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetUsersUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of User
        /// </summary>

        public static int GetUsersUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetUsersUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all User by Status
        /// </summary>
        ///LOCAL
        public static User.ListUser GetUsersStatus(string status)
        {
            return GetUsersStatus(status, "", 0, MAXROWS);
        }

        public static User.ListUser GetUsersStatus(string status, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetUsersStatus(status, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of User
        /// </summary>

        public static int GetUsersStatusCount(string status)
        {
            return WMSServiceProxy.GetUsersStatusCount(status);
        }
        #endregion


        /// <summary>
        /// Returns an object of User filtered by id
        /// </summary>

        public static QI.BLL.WMS.User GetUserByID(int userID)
        {
            return WMSServiceProxy.GetUserByID(userID);
        }


        /// <summary>
        /// Insert a User
        /// </summary>

        public static int InsertUser(string userName, string fullName, string nRIC, string designation, string address, string contactNo, string email, DateTime? dOB, string status, string password, int? updatedBy, DateTime? updatedDate, string DepartmentID, int? AccessLevelID)
        {
            return WMSServiceProxy.InsertUser(userName, fullName, nRIC, designation, address, contactNo, email, dOB, status, password, updatedBy, updatedDate, DepartmentID, AccessLevelID, null, string.Empty, 0, 0);
        }

        /// <summary>
        /// Update a User
        /// </summary>
        ///LOCAL
        public static bool UpdateUser(int userID, string userName, string fullName, string nRIC, string designation, string address, string contactNo, string email, DateTime? dOB, string status, string password, int? updatedBy, DateTime? updatedDate, string DepartmentID, int? AccessLevelID)
        {
            User user = new User();
            user.UserID = userID;
            user.UserName = userName;
            user.FullName = fullName;
            user.NRIC = nRIC;
            user.Designation = designation;
            user.Address = address;
            user.ContactNo = contactNo;
            user.Email = email;
            user.DOB = dOB;
            user.Status = status;
            user.Password = password;
            user.UpdatedBy = updatedBy;
            user.UpdatedDate = updatedDate;
            user.DepartmentID = DepartmentID;
            user.AccessLevelID = AccessLevelID;

            return UpdateUser(user);

        }

        /// <summary>
        /// Update a User
        /// </summary>

        public static bool UpdateUser(User wMS_User)
        {
            return WMSServiceProxy.UpdateUser(wMS_User);
        }


        /// <summary>
        /// Delete a User
        /// </summary>

        public static bool DeleteUser(int userID)
        {
            return WMSServiceProxy.DeleteUser(userID);
        }


        /// <summary>
        /// Returns an object of User filtered by Username and password
        /// </summary>        
        public static User GetUserByUsernameAndPassword(string username, string password)
        {
            WMSService proxy = new WMSService();

            //init UsernameToken, password is the reverted 
            //string of username, the same logic in AuthenticateToken
            //  of ServiceUsernameTokenManager class.
            UsernameToken token = new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText);

            // Set the token onto the proxy
            proxy.SetClientCredential(token);

            // Set the ClientPolicy onto the proxy
            proxy.SetPolicy("ClientPolicy");
            proxy.UseDefaultCredentials = true;
            User user = proxy.GetUserByUsernameAndPassword(username, password);

            if (user != null)
            {
                //init UsernameToken, password is the reverted 
                //string of username, the same logic in AuthenticateToken
                //  of ServiceUsernameTokenManager class.
                proxy.SetClientCredential(new UsernameToken(user.UserID.ToString(), user.Password, PasswordOption.SendPlainText));
                proxy.Timeout = 1000 * 60 * 10;

                //Store the WMS Proxy in Session
                System.Web.HttpContext.Current.Cache["WMSProxy" + user.UserID.ToString()] = proxy;

                QI.BLL.Inventory.WMSQNDBService WMSQNDBProxy = new QI.BLL.Inventory.WMSQNDBService();
                WMSQNDBProxy.SetClientCredential(new UsernameToken(user.UserID.ToString(), user.Password, PasswordOption.SendPlainText));

                // Set the ClientPolicy onto the proxy
                WMSQNDBProxy.SetPolicy("ClientPolicy");

                //Store the WMS QNDB Proxy in Session
                System.Web.HttpContext.Current.Cache["WMSQNDBProxy" + user.UserID.ToString()] = WMSQNDBProxy;


                var SOMSProxy = new QI.BLL.SOMS.SOMSWebService();
                SOMSProxy.SetClientCredential(new UsernameToken(user.UserID.ToString(), user.Password, PasswordOption.SendPlainText));
                SOMSProxy.Timeout = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["WSProxyTimeout"].ToString());
                // Set the ClientPolicy onto the proxy
                SOMSProxy.SetPolicy("ClientPolicy");

                //Store the SOMS Proxy in Session
                System.Web.HttpContext.Current.Cache["SOMSWebServiceProxy" + user.UserID.ToString()] = SOMSProxy;

            }

            return user;
        }


        /// <summary>
        /// Returns returns true, if Username is available for new user.
        /// </summary>

        public static bool GetIsUserNameAvailable(string username)
        {
            return WMSServiceProxy.GetIsUserNameAvailable(username);
        }

        #endregion
    }
}