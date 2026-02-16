using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.ComponentModel;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;


namespace QI.UI.Controls
{
    /// <summary>
    /// A custom declarative parameter that returns the current Logged in UserID. 
    /// </summary>
    public class UserIDParameter : Parameter
    {

        #region "Constructors"
        /// <summary> 
        /// The default constructor; creates a new instance of the MembershipUserIdParameter object. 
        /// </summary> 
        public UserIDParameter()
        {

        }

        /// <remarks>Used by the <see cref="Clone" /> method to replicate the parameter object.</remarks> 
        protected UserIDParameter(UserIDParameter original)
        {
            //If you add any properties to MembershipUserIdParameter, add code here to copy them from original to Me 
        }
        #endregion

        #region "Methods"
        /// <summary> 
        /// Returns the value of the parameter. For UserIDParameter, this is the currently logged 
        /// on user's UserId. If the current visitor is anonymous, a value of <b>Nothing</b> (<b>null</b> in C#) 
        /// is returned. 
        /// </summary> 
        protected override object Evaluate(System.Web.HttpContext context, System.Web.UI.Control control)
        {
            object UserID = null;
            if (context.User.Identity.IsAuthenticated)
                UserID = context.User.Identity.Name;
            if (UserID == null)
            {
                //Either User is not logged in or the visitor to this page is anonymous 
                return null;
            }
            else
            {
                //Return the currently logged on user's UserId 
                return UserID;
            }
        }

        /// <summary> 
        /// Creates a clone of the parameter object 
        /// </summary> 
        /// <remarks></remarks> 
        protected override System.Web.UI.WebControls.Parameter Clone()
        {
            return new UserIDParameter(this);
        }
        #endregion

    }
}