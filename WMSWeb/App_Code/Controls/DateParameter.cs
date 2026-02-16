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
using QI;

namespace QI.UI.Controls
{

    /// <summary> 
    /// A custom declarative parameter that returns the current date (and, optionally, the time). 
    /// </summary> 
    /// <remarks></remarks> 
    public class DateParameter : Parameter
    {

        #region "Constructors"
        /// <summary> 
        /// The default constructor; creates a new instance of the TodayParameter object. 
        /// </summary> 
        public DateParameter()
        {

        }

        /// <summary> 
        /// A protected constructor that copies the value of <i>original</i>'s <see cref="IncludeTime" /> property. 
        /// </summary> 
        /// <remarks>Used by the <see cref="Clone" /> method to replicate the parameter object.</remarks> 
        protected DateParameter(DateParameter original)
            : base(original)
        {

            IncludeTime = original.IncludeTime;
        }
        #endregion

        #region "Properties"
        /// <summary> 
        /// Determines whether the current time is included in the date portion returned by the parameter 
        /// </summary> 
        /// <remarks> 
        /// Note that this property value is persisted to the view state collection. 
        /// </remarks> 
        [DefaultValue(true)]
        public bool IncludeTime
        {
            get
            {
                object o = ViewState["IncludeTime"];
                if (o == null)
                {
                    return true;
                    //value not set, return default 
                }
                else
                {
                    return (bool)o;
                }
            }
            set { ViewState["IncludeTime"] = value; }
        }
        #endregion

        #region "Methods"
        /// <summary> 
        /// Returns the value of the parameter. For TodayParameter, this is the current date (and, 
        /// optionally, the time). 
        /// </summary> 
        /// <returns>The current date, if <see cref="IncludeTime" /> is <b>False</b>; the current date 
        /// <i>and</i> time if <b>IncludeTime</b> is <b>True</b>.</returns> 
        protected override object Evaluate(System.Web.HttpContext context, System.Web.UI.Control control)
        {
            if (IncludeTime)
            {
                return Globals.GetDate();
            }
            else
            {
                return Globals.GetDate().Date;
            }
        }

        /// <summary> 
        /// Creates a clone of the parameter object 
        /// </summary> 
        /// <remarks></remarks> 
        protected override System.Web.UI.WebControls.Parameter Clone()
        {
            return new DateParameter(this);
        }
    }
        #endregion

}
