using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using QI;
using QI.BLL.WMS;

namespace QI.UI.Admin
{

    public class CLSTool
    {
        public static string GetDomainCountryCode(string requestURL)
        {
            VOW_WS.WS VOWS = new VOW_WS.WS();

            string domainCountryCode = "";

            //select top 100 * from systemoptions where optioncode = 319
            if (VOWS.wsOnlineOtherFunctions_CheckDomain(314, requestURL) == true)
                //SysOptionsCode: 314 for M4
                domainCountryCode = "M4";
            else if (VOWS.wsOnlineOtherFunctions_CheckDomain(316, requestURL) == true)
                //SysOptionsCode: 316 for L4
                domainCountryCode = "L4";
            else if (VOWS.wsOnlineOtherFunctions_CheckDomain(317, requestURL) == true)
                //SysOptionsCode: 317 for P4
                domainCountryCode = "P4";
            //  ElseIf VOWS.wsOnlineOtherFunctions_CheckDomain(319, requestURL) = True Then
            //SysOptionsCode: 319 for IM
            //     domainCountryCode = "IM"
            else if (VOWS.wsOnlineOtherFunctions_CheckDomain(320, requestURL) == true)
                //SysOptionsCode: 320 for T4
                domainCountryCode = "T4";
            else
                //all others = world
                domainCountryCode = "";


            //testing -------------------
            //domainCountryCode = "IM"

            return domainCountryCode;
        }

        public static string TranslateText(string countryCode, string text)
        {
            DateTime receiptDate;
            receiptDate = DateTime.ParseExact("2010/1/1", "yyyy/M/d", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None);
            return TranslateText(countryCode, text, receiptDate);

        }
        public static string TranslateText(string countryCode, string text, DateTime receiptDate)
        {
            string tmpyear;
            tmpyear = DateTime.Now.Year.ToString();
            switch (countryCode)
            {
                case "M4":
                    if (text == "QuestNet") text = "QNet";
                    if (text == "http://www.quest.net") text = "http://quest.net.my/";
                    if (text == "QuestNet Customer Service") text = "QNet Customer Service"; ;
                    if (text == "network.support@quest.net") text = "network.support@quest.net.my";
                    if (text == "Tel: (852) 2263 9000") text = "Tel: (603) 7967 9800";
                    if (text == "Fax: (852) 2827 1833") text = "Fax: (603) 7967 9801";
                    if (text == "Copyright ©2004 - 2009 QuestNet Ltd.  All rights reserved.") text = "Copyright ©2004 - " + tmpyear + " QNet.  All rights reserved.";
                    if (text == "ecard") text = "QCard";
                    if (text == "Ecard") text = "QCard";
                    if (text == "eCard") text = "QCard";
                    if (text == "eCard No.") text = "QCard No.";
                    if (text == "(US$)") text = "(MYR)";
                    if (text == "QuestNet Information Portal") text = "QNet Information Portal";
                    if (text == "Ecard Serial No.") text = "QCard Serial No.";
                    if (text == "Remove Ecard") text = "Remove QCard";
                    if (text == "IR") text = "IR";
                    if (text == "TCEXT") text = "Payout Centre";
                    if (text == "ECARD Extension Admin Fee Transaction") text = "QCard Extension Admin Fee Transaction";
                    if (text == "(603) 7949 8288") text = "(603) 7949 8288";

                    //template
                    if (text == "[Template] QuestNet disclaimer") text = "QNet assumes no responsibility on the correctness, completeness or quality of the information, representation, statements or data (collectively the \"information\") provided herein and the contents contained on this website are accurate to the best of QNet's knowledge but however, QNet cannot guarantee they are error free. The customer will be personally responsible should they use the information herein for purposes whatsoever and he/she shall have no recourse against QNet for any losses suffered as a result of reliance on the Information.";

                    //control setting
                    if (text == "images/VO_banner_WD.jpg") text = "images/VO_banner_M4.jpg";
                    if (text == "images/VO_banner_WD_bg.jpg") text = "images/VO_banner_M4_bg.jpg";
                    if (text == "images/main01.gif") text = "images/main01_M4.gif";
                    if (text == "reqpass.shtml") text = "reqpass_M4.shtml";
                    if (text == "images/banner_white_WD.jpg") text = "images/banner_white_M4.jpg";
                    if (text == "images/header_PayForward_No11_WD.jpg") text = "images/header_PayForward_No11_M4.jpg";
                    if (text == "images/header_PayForward_No11_WD_bg.jpg") text = "images/header_PayForward_No11_M4_bg.jpg";
                    if (text == "#F3F3F3") text = "#F3F3F3";
                    if (text == "orangelarger") text = "orangelarger";
                    break;
                case "L4":
                    if (text == "http://www.quest.net") text = "https://portal.globallifestyle.lk";
                    if (text == "QuestNet Customer Service") text = "Global LifeStyle Lanka Customer Service";
                    if (text == "network.support@quest.net") text = "network.support@globallifestyle.lk";
                    if (text == "Tel: (852) 2263 9000") text = "Tel: (94) 11 2595695";
                    if (text == "Fax: (852) 2827 1833") text = "Fax: (94) 11 2594040";
                    if (text == "Copyright ©2004 - 2009 QuestNet Ltd.  All rights reserved.") text = "Copyright ©" + tmpyear + " Global LifeStyle Lanka Ltd.  All rights reserved.";
                    if (text == "Commission") text = "Bonus";
                    if (text == "Step") text = "Level";
                    if (text == "Steps") text = "Level";
                    if (text == "Extension Number") text = "Business Center Number";
                    if (text == "CV") text = "RV";
                    if (text == "QuestNet Information Portal") text = "Global LifeStyle Lanka Information Portal";
                    if (text == "QuestNet") text = "Global LifeStyle";
                    if (text == "IR") text = "BA";
                    if (text == "Independent Representative") text = "Business Associate";
                    if (text == "TCEXT") text = "Business Center Number";
                    if (text == "(603) 7949 8288") text = "(94) 11 2595695";
                    if (text == "our 24/7 NSG Multilingual Contact Centre at") text = "";
                    if (text == "First TC") text = "First BC";
                    if (text == "CUV") text = "CV";
                    if (text == "Sponsor ID") text = "Referrer BA";

                    //template
                    if (text == "[Template] QuestNet disclaimer") text = "Global LifeStyle Lanka Ltd (\"Global LifeStyle Lanka\") assumes no responsibility on the correctness, completeness or quality of the information, representation, statements or data (collectively the \"information\") provided herein and the contents contained on this website are accurate to the best of Global LifeStyle Lanka's knowledge but however, Global LifeStyle Lanka cannot guarantee they are error free. The customer will be personally responsible should they use the information herein for purposes whatsoever and he/she shall have no recourse against Global LifeStyle Lanka for any losses suffered as a result of reliance on the Information.";

                    //control setting
                    if (text == "images/VO_banner_WD.jpg") text = "images/VO_banner_L4.jpg";
                    if (text == "images/VO_banner_WD_bg.jpg") text = "images/VO_banner_L4_bg.jpg";
                    if (text == "images/main01.gif") text = "images/main01_L4.jpg";
                    if (text == "reqpass.shtml") text = "reqpass_L4.shtml";
                    if (text == "images/banner_white_WD.jpg") text = "images/banner_white_L4.jpg";
                    if (text == "images/header_PayForward_No11_WD.jpg") text = "images/header_PayForward_No11.jpg";
                    if (text == "images/header_PayForward_No11_WD_bg.jpg") text = "images/header_PayForward_No11_WD_bg.jpg";
                    if (text == "#F3F3F3") text = "#E5C4CB";
                    if (text == "orangelarger") text = "whitelarger";
                    break;
                case "P4":
                    if (text == "http://www.quest.net") text = "https://www.qplus.net";
                    if (text == "QuestNet Customer Service") text = "Qplus Customer Service";
                    if (text == "network.support@quest.net") text = "NSG@Qplus.net";
                    if (text == "Tel: (852) 2263 9000") text = "Tel: (632) 6262200";
                    if (text == "Fax: (852) 2827 1833") text = "Fax: (632) 6262201";
                    if (text == "Copyright ©2004 - 2009 QuestNet Ltd.  All rights reserved.") text = "Copyright ©" + tmpyear + " Qplus.  All rights reserved a <IMG src='images/qi_logo.gif'> Company";
                    if (text == "QuestNet Information Portal") text = "Qplus Information Portal";
                    if (text == "QuestNet") text = "Qplus";
                    if (text == "Product CUV") text = "Product BV";
                    if (text == "Earned CUV") text = "Earned BV";
                    if (text == "CUV") text = "BV";
                    if (text == "Earned CUV") text = "Earned BV";
                    if (text == "Running CUV") text = "Running BV";
                    if (text == "CUV%") text = "BV%";
                    if (text == "IR") text = "Distributor";
                    if (text == "Independent Representative") text = "Distributor";
                    if (text == "Commisson") text = "Bonus";
                    if (text == "E-Card") text = "PlusCard";
                    if (text == "(603) 7949 8288") text = "(632) 6262200";
                    if (text == "our 24/7 NSG Multilingual Contact Centre at") text = "";

                    //template
                    if (text == "[Template] QuestNet disclaimer") text = "Qplus assumes no responsibility on the correctness, completeness or quality of the information, representation, statements or data (collectively the \"information\") provided herein and the contents contained on this website are accurate to the best of Qplus' knowledge but however, Qplus cannot guarantee they are error free. The customer will be personally responsible should they use the information herein for purposes whatsoever and he/she shall have no recourse against Qplus for any losses suffered as a result of reliance on the Information.";

                    //control setting
                    if (text == "bgorangesmall") text = "bggreensmall";
                    if (text == "bglightorangesmall") text = "bglightgreensmall";
                    if (text == "images/VO_banner_WD.jpg") text = "images/VO_banner_P4.jpg";
                    if (text == "images/VO_banner_WD_bg.jpg") text = "images/VO_banner_P4_bg.jpg";
                    if (text == "images/main01.gif") text = "images/main01_P4.jpg";
                    if (text == "reqpass.shtml") text = "reqpass_P4.shtml";
                    if (text == "images/banner_white_WD.jpg") text = "images/banner_white_P4.jpg";
                    if (text == "images/header_PayForward_No11_WD.jpg") text = "images/header_PayForward_No11.jpg";
                    if (text == "images/header_PayForward_No11_WD_bg.jpg") text = "images/header_PayForward_No11_WD_bg.jpg";
                    if (text == "#F3F3F3") text = "#F3F3F3";
                    if (text == "orangelarger") text = "orangelarger";
                    break;
                case "IM":
                    if (text == "http://www.quest.net") text = "https://www.quest.net";
                    if (text == "QuestNet Customer Service") text = "QuestNet Customer Service";
                    if (text == "network.support@quest.net") text = "nsg@questnet-india.com";
                    if (text == "Copyright ©2004 - 2009 QuestNet Ltd.  All rights reserved.") text = "Copyright ©2004 - " + tmpyear + " QuestNet Ltd.  All rights reserved.";
                    if (text == "QuestNet Information Portal") text = "QuestNet Information Portal";
                    if (text == "QuestNet") text = "QuestNet";
                    if (text == "Quest Account") text = "Quest Account";
                    if (text == "quest.net") text = "quest.net";
                    if (text == "Quest Vacation") text = "Quest Vacation";

                    //template
                    if (text == "[Template] QuestNet disclaimer") text = "QuestNet Ltd (\"QuestNet\") assumes no responsibility on the correctness, completeness or quality of the information, representation, statements or data (collectively the \"information\") provided herein and the contents contained on this website are accurate to the best of QuestNet's knowledge but however, QuestNet cannot guarantee they are error free. The customer will be personally responsible should they use the information herein for purposes whatsoever and he/she shall have no recourse against QuestNet for any losses suffered as a result of reliance on the Information.";

                    //control setting
                    if (text == "images/VO_banner_WD.jpg") text = "images/VO_banner_IM.jpg";
                    if (text == "images/VO_banner_WD_bg.jpg") text = "images/VO_banner_IM_bg.jpg";
                    if (text == "images/main01.gif") text = "images/main01_IM.gif";
                    if (text == "reqpass.shtml") text = "reqpass_IM.shtml";
                    if (text == "images/banner_white_WD.jpg") text = "images/banner_white_IM.jpg";
                    if (text == "images/header_PayForward_No11_WD.jpg") text = "images/header_PayForward_No11.jpg";
                    if (text == "images/header_PayForward_No11_WD_bg.jpg") text = "images/header_PayForward_No11_WD_bg.jpg";
                    if (text == "#F3F3F3") text = "#F3F3F3";
                    if (text == "orangelarger") text = "orangelarger";
                    break;
                case "T4":
                    if (text == "Ltd") text = "";
                    if (text == "QuestNet") text = "QNet Promosyon, Pazarlama ve Turizm Ltd. Sti.";
                    if (text == "http://www.quest.net") text = "http://www.qnet.com.tr";
                    if (text == "QuestNet Customer Service") text = "QN Turkey Customer Service";
                    if (text == "network.support@quest.net") text = "network.destek@qnet.com.tr";
                    if (text == "Tel: (852) 2263 9000") text = "Tel: (90) 212 356 56 76";
                    if (text == "Fax: (852) 2827 1833") text = "Fax: (90) 212 356 56 51";
                    if (text == "Copyright ©2004 - 2009 QuestNet Ltd.  All rights reserved.") text = "Telif hakki " + tmpyear + " QNet Promosyon, Pazarlama ve Turizm Ltd. Sti. Tüm haklari saklidir.";
                    if (text == "ecard") text = "eCard";
                    if (text == "Ecard") text = "eCard";
                    if (text == "eCard") text = "eCard";
                    if (text == "eCard No.") text = "eCard No.";
                    if (text == "(US$)") text = "(TRY)";
                    if (text == "QuestNet Information Portal") text = "QN Turkey Information Portal";
                    if (text == "Ecard Serial No.") text = "eCard Serial No.";
                    if (text == "Remove Ecard") text = "Remove eCard";
                    if (text == "IR") text = "BT";
                    if (text == "TCEXT") text = "TCEXT";
                    if (text == "ECARD Extension Admin Fee Transaction") text = "ECard Extension Admin Fee Transaction";

                    //template
                    if (text == "[Template] QuestNet disclaimer") text = "QNet Promosyon, Pazarlama ve Turizm Ltd. Sti. assumes no responsibility on the correctness, completeness or quality of the information, representation, statements or data (collectively the \"information\") provided herein and the contents contained on this website are accurate to the best of QNet Promosyon, Pazarlama ve Turizm Ltd. Sti.'s knowledge but however, QNet Promosyon, Pazarlama ve Turizm Ltd. Sti. cannot guarantee they are error free. The customer will be personally responsible should they use the information herein for purposes whatsoever and he/she shall have no recourse against QNet Promosyon, Pazarlama ve Turizm Ltd. Sti. for any losses suffered as a result of reliance on the Information.";

                    //control setting
                    if (text == "images/VO_banner_WD.jpg") text = "images/VO_banner_T4.jpg";
                    if (text == "images/VO_banner_WD_bg.jpg") text = "images/VO_banner_T4_bg.jpg";
                    if (text == "images/main01.gif") text = "images/main01_T4.gif";
                    //if (text == "reqpass.shtml"  text = "reqpass_T4.shtml"
                    if (text == "images/banner_white_WD.jpg") text = "images/banner_white_M4.jpg";
                    if (text == "images/header_PayForward_No11_WD.jpg") text = "images/header_PayForward_No11_M4.jpg";
                    if (text == "images/header_PayForward_No11_WD_bg.jpg") text = "images/header_PayForward_No11_M4_bg.jpg";
                    if (text == "#F3F3F3") text = "#F3F3F3";
                    if (text == "orangelarger") text = "orangelarger";

                    break;
                default:
                    if (receiptDate < DateTime.ParseExact("2010/1/1", "yyyy/M/d", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None))
                    {
                        //old receipt format, < 2010
                        if (text == "http://www.quest.net") text = "https://www.quest.net";
                        if (text == "network.support@quest.net") text = "network.support@quest.net";
                        if (text == "eCard") text = "eCard";
                        if (text == "QuestNet") text = "QuestNet";
                        if (text == "ECARD Extension Admin Fee Transaction") text = "eCard Extension Admin Fee Transaction";

                        //control setting
                        if (text == "images/VO_banner_WD.jpg") text = "images/VO_banner_WD_2010Before.jpg";
                    }
                    else
                    {
                        //new receipt format, > 2010
                        if (text == "http://www.quest.net") text = "https://www.quest.net";
                        if (text == "QuestNet Customer Service") text = "QNet Customer Service";
                        if (text == "network.support@quest.net") text = "network.support@qnet.net";
                        if (text == "Copyright ©2004 - 2009 QuestNet Ltd.  All rights reserved.") text = "Copyright ©" + tmpyear + " QNet Ltd.  All rights reserved.";
                        if (text == "QuestNet Information Portal") text = "QNet Information Portal";
                        if (text == "QuestNet") text = "QNet";
                        if (text == "Quest Account") text = "QAccount";
                        if (text == "quest.net") text = "qnet.net";
                        if (text == "Quest Vacation") text = "QVacation";
                        if (text == "ECARD Extension Admin Fee Transaction") text = "eCard Extension Admin Fee Transaction";

                        //template
                        if (text == "[Template] QuestNet disclaimer") text = "QNet Ltd (\"QNet\") assumes no responsibility on the correctness, completeness or quality of the information, representation, statements or data (collectively the \"information\") provided herein and the contents contained on this website are accurate to the best of QNet's knowledge but however, QNet cannot guarantee they are error free. The customer will be personally responsible should they use the information herein for purposes whatsoever and he/she shall have no recourse against QNet for any losses suffered as a result of reliance on the Information.";

                        //control setting
                        if (text == "images/VO_banner_WD.jpg") text = "images/VO_banner_WD.jpg";
                        if (text == "images/VO_banner_WD_bg.jpg") text = "images/VO_banner_WD_bg.jpg";
                        if (text == "images/main01.gif") text = "images/main01_WD.gif";
                        if (text == "reqpass.shtml") text = "reqpass.shtml";
                        if (text == "images/banner_white_WD.jpg") text = "images/banner_white_WD.jpg"; //questnetlogo.JPG
                        if (text == "images/header_PayForward_No11_WD.jpg") text = "images/header_PayForward_No11_WD.jpg";
                        if (text == "images/header_PayForward_No11_WD_bg.jpg") text = "images/header_PayForward_No11_WD_bg.jpg";
                        if (text == "#F3F3F3") text = "#F3F3F3";
                        if (text == "orangelarger") text = "orangelarger";
                    }
                    break;
            }

            return text;
        }

        public static string GetTrueIPAddress(string strDomain, ref string IPAddress2)
        {
            try
            {
                if (string.IsNullOrEmpty(strDomain))
                    return "";

                string strFlag = strDomain + ": ";      //flag for test this function runs correctly for .my domain

                string AkamaiDomain = ConfigurationSettings.AppSettings["AkamaiDomain"].ToString();

                string[] AkamaiDomains = AkamaiDomain.Split(';');
                Boolean IsAkamaiDomain = false;

                //to handle the special case for .my
                //If Not regex.Match(strDomain, "\.my").Success 
                int i;

                for (i = 0; i <= AkamaiDomains.Length - 1; i++)
                {
                    if (System.Text.RegularExpressions.Regex.Match(strDomain, "(" + AkamaiDomains[i].Replace(".", "\\.").Replace(" ", "") + ")").Success)
                    {
                        IsAkamaiDomain = true;
                        break;
                    }
                }


                string IPAddress1;

                if (IsAkamaiDomain)
                {
                    IPAddress2 = HttpContext.Current.Request.ServerVariables["remote_addr"];
                    IPAddress1 = HttpContext.Current.Request.Headers["True-Client-IP"];
                }
                else
                {
                    IPAddress2 = HttpContext.Current.Request.Headers["True-Client-IP"];
                    IPAddress1 = HttpContext.Current.Request.ServerVariables["remote_addr"];
                }


                string ReturnIP = "";
                if (IsAkamaiDomain)
                {
                    ReturnIP = Convert.ToString(HttpContext.Current.Request.Headers["True-Client-IP"]);
                    if (string.IsNullOrEmpty(ReturnIP))
                        ReturnIP = "";
                    return ReturnIP;
                }
                else
                {
                    ReturnIP = Convert.ToString(HttpContext.Current.Request.ServerVariables["remote_addr"]);
                    if (string.IsNullOrEmpty(ReturnIP))
                        ReturnIP = "";

                    return ReturnIP;
                }

            }
            catch (Exception ex)
            {
                QNWebService.QNWebService QNIvan = new QNWebService.QNWebService();
                string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
                QNIvan.AddErrorLog("", "System", "VO::OtherFunctions::GetTrueIPAddress", ErrorDesc);
                return "";
            }

        }
        public static string GetBrowserVersion(string strUserAgent)
        {
            ArrayList RegexList = new ArrayList();

            RegexList.Add("(msie [\\d.]+)()");    //IE
            RegexList.Add("(firefox\\/[\\d.]+)()");    //firefox
            RegexList.Add("(chrome\\/[\\d.]+)()");    //chrome
            RegexList.Add("Version\\/([\\d.]+) (Safari\\/)");   //safari
            RegexList.Add("(opera.[\\d.]+)()");    //opera

            System.Text.RegularExpressions.Match RegMatch;
            int i;
            for (i = 0; i <= RegexList.Count - 1; i++)
            {
                RegMatch = System.Text.RegularExpressions.Regex.Match(strUserAgent, RegexList[i].ToString(), System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (RegMatch.Success)
                {
                    return RegMatch.Result("$2$1");
                }

            }

            return "Unknown: " + strUserAgent.Substring(0, Math.Min(200, strUserAgent.Length));

        }

        public static string GetPageCountryCode(string loginType, string staffAccessRightFunc,
            string tcoCountryCode, string domainCountryCode, string requestURL)
        {

            string tmp_countryCode = "";

            switch (loginType)
            {
                case "STAFF":
                    if (staffAccessRightFunc.Substring(172, 1) == "1") //accessright M4
                        tmp_countryCode = "M4";
                    else if (staffAccessRightFunc.Substring(205, 1) == "1") //accessright L4
                        tmp_countryCode = "L4";
                    else
                        tmp_countryCode = ""; //all world

                    break;
                case "CUSTOMER":
                    if (tcoCountryCode != "")
                        tmp_countryCode = tcoCountryCode; //from VO_CountryCode
                    else
                        tmp_countryCode = domainCountryCode; //from login.aspx

                    break;
                default:
                    tmp_countryCode = GetDomainCountryCode(requestURL).Trim(); //use domain
                    break;
            }

            return tmp_countryCode;
        }
    }

}
