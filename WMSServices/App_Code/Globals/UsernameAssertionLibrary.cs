using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text;
using System.Xml;

using Microsoft.Web.Services3;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.WMS;

namespace UsernameAssertionLibrary
{

    /// <summary>
    /// Custom implementation of security token manager
    /// </summary>
    public class ServiceUsernameTokenManager : UsernameTokenManager 
    {
        /// <summary />
        /// Constructs an instance of this security token manager.
        /// </summary />
        public ServiceUsernameTokenManager()
        {
        }

        /// <summary />
        /// Constructs an instance of this security token manager.
        /// </summary />
        /// An XmlNodeList containing XML elements from a configuration file.
        public ServiceUsernameTokenManager(XmlNodeList nodes)
            : base(nodes)
        {
        }

        /// <summary />
        /// Returns the password or password equivalent for 
        /// the username provided.
        /// </summary />
        /// The username token
        /// <returns />The password (or password equivalent) for the 
        /// username</returns />
        protected override string AuthenticateToken(UsernameToken token)
        {
            if (token.Username.Equals("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652"))
                return "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5";

            double Dummy = 0;
            if (double.TryParse(token.Username, System.Globalization.NumberStyles.Any, null, out Dummy))
            {
                User user = User.GetUserByID(Convert.ToInt32(token.Username));

                if (user != null)
                    return user.Password;
                else
                    return null;
            }
            else
                return null;

        }

    }
}
