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
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class CourierDetails : DataAccess
    {
        #region ListCourierDetails custom collection
        public partial class ListCourierDetails : List<CourierDetails>
        {
            public ListCourierDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<CourierDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public CourierDetails() { }

        public CourierDetails(string iD, string isValid, string fullname, string trackURL, bool? autoAWB, bool needAWB, decimal? subCharge, decimal? markUp, Byte showCountryCode)
        {
            this.ID = iD;
            this.IsValid = isValid;
            this.Fullname = fullname;
            this.TrackURL = trackURL;
            this.AutoAWB = autoAWB;
            this.NeedAWB = needAWB;
            this.SubCharge = subCharge;
            this.MarkUp = markUp;
            this.ShowCountryCode = showCountryCode;
        }
        #endregion
        
        #region properties
        private string _iD;
        public string ID
        {
            get { return _iD; }
            set { _iD = value; }
        }

        private string _isValid;
        public string IsValid
        {
            get { return _isValid; }
            set { _isValid = value; }
        }

        private string _fullname;
        public string Fullname
        {
            get { return _fullname; }
            set { _fullname = value; }
        }

        private string _trackURL;
        public string TrackURL
        {
            get { return _trackURL; }
            set { _trackURL = value; }
        }

        private bool? _autoAWB;
        public bool? AutoAWB
        {
            get { return _autoAWB; }
            set { _autoAWB = value; }
        }

        private bool _needAWB;
        public bool NeedAWB
        {
            get { return _needAWB; }
            set { _needAWB = value; }
        }

        private decimal? _subCharge;
        public decimal? SubCharge
        {
            get { return _subCharge; }
            set { _subCharge = value; }
        }

        private decimal? _markUp;
        public decimal? MarkUp
        {
            get { return _markUp; }
            set { _markUp = value; }
        }

        private Byte _showCountryCode;
        public Byte ShowCountryCode
        {
            get { return _showCountryCode; }
            set { _showCountryCode = value; }
        }  
        # endregion    
    }
}