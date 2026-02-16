//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description    
//     14-June-2011  Kerry               Send Mail / Add by Kerry   
//     15-June-2011  James               Order Processing \ add modules
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Configuration;
using System.Web.Configuration;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using System.Web;
using System.Net.Mail;

namespace QI
{
    public enum Modules
    {
        Alert_Master = 1001,
        Users = 1002,
        Privileges = 1003,
        Roles = 1005,
        Warehouse_Type = 1006,
        Storage_Type = 1007,
        Storage_Locations = 1008,
        New_Warehouse = 1009,
        Warehouse_Supplement = 1010,
        Product_Type = 1011,
        Product_Division = 1012,
        Class_of_Goods = 1013,
        Stock_Type = 1014,
        Damage_Code = 1015,
        Units_of_Measurements = 1016,
        Bill_of_Material = 1017,
        Stock_Level = 1018,
        New_Product = 1019,
        Product_Supplement = 1020,
        Stock_Count = 1021,
        Stock_Relocation = 1022,
        Stock_Movement = 1023,
        Current_Stock = 1024,
        Create_PO = 1025,
        Search_PO = 1026,
        Unloaded_PO = 1027,
        Return_Shipment = 1028,
        QC_Picking = 1029,
        QC_Putaway = 1030,
        QC_Picklist = 1031,
        Create_SO = 1032,
        New_Shipments = 1033,
        Packing = 1034,
        Courier_Template = 1035,
        Update_AWB = 1036,
        Confirm_Shipment = 1037,
        Re_Shipments = 1038,
        Invoice = 1039,
        DO_Print = 1040,
        SO_Picklist = 1041,
        Kitting = 1042,
        Kitting_Custom = 1043,
        Kitting_Multi_Level = 1044,
        Putaway_Kitting = 1045,
        Un_kitting = 1046,
        Generic_Reports = 1047,
        KPI_Reports = 1048,
        //PickPackedShipments = 1049,
        Unpack = 1050,
        RevertShipment = 1051,
        Unpack_Putaway = 1052,
        Reverted_Putaway = 1053,
        HoldShipment = 1054,
        ReleaseShipment = 1055,
        WMS_StockRelease_Shipments=1081,
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description    
        //     15-June-2011  James               Order Processing \ add modules
        SO_Picking = 1049,
        ST_New_Shipments = 1060,
        ST_Packing = 1061,
        ST_Update_AWB = 1062,
        ST_Confirm_Shipment = 1063,
        ST_Invoice = 1064,
        ST_DO_Print = 1065,
        ST_SO_Picklist = 1066,
        ST_Picking = 1067,
        ReplaceShipment = 1056,
        RepOfficeOutgoingFormAdd = 1057,
        RepOfficeOutgoingFormUpdate = 1058,
        StockiestPickup = 1059,
        Replenishment = 1068,
        DamageReplenishment = 1069,
        TransferShipment = 1070,
        AdvanceShipment = 1071,
        UpdateStockType = 1072,
        Modules = 1073,
        ViewIncomingReplenishmentDocs = 1074,
        WMS_Stock_Movement = 1075,
        Stockiest_Repoffice_Incoming = 1076,
        AdvanceTransferShipment = 1077,
        Admin_Suppliers = 1078,
        CancelShipment = 1079,
        RepOfficeAmend = 1080,
        //WMS_StockRelease_Shipments = 1081,
        Amend_PO = 1082,
        SubContractPO_Issue = 1083,
        SubContractPO_Receive = 1084,
        SubContractPO_New = 1085,
        SubContractPO_Edit = 1086,
        SubContractPO_Cancel = 1097,

        Cancel_GoodsReceive = 1087,
        Search_ReturnPO = 1088,
        Stock_Receive_WO_Refs = 1089,
        Stock_Scrapping = 1090,

        StockReports = 1091,
        OperationReports = 1092,
        AccountReports = 1093,
        OutgoingReports = 1094,
        KittingReports = 1095,
        Verification = 1096,

        ViewRepOfficeOutgoing = 1099,
        RepOfficeDownloadShipment = 1100,
        StockistReports = 1101,
        ShipmentViewReports = 1102,
        ShipmentOutstandingWarehouse = 1103,
        ShipmentStatusCheck = 1104,
        CustomKit = 1105,
        CustomUnKit = 1106,
        StockTake = 1107,
        StockiestPickupBulk = 1108,
        RepOfficeOutgoingFormAddBulk = 1109
        //     End Revisions -----------------------------------------------------------------
    }


    public enum Actions
    {
        Read = 1,
        Add = 2,
        Delete = 3,
        Update = 4
    }
    public enum AccessLevel
    {
        ReadAccess = 1,
        WriteAccess = 2,
        DeleteAccess = 3,
        UpdateAccess = 4
    }

    public enum OrderStatus
    {
        Pending =1,
        Ready_to_ship =2,
        Completed =3,
        In_Storage_Location = 4,
        Packed = 5,
        Delivered =6,
        Received =7,
        Returned =8,
        QCCompleted =9,
        Cancelled = 10
    }

    public enum OrderlineStatus
    {
        Pending = 1,
        Unloaded =2,
        Received =3,
        UnderQC=4,
        QCCompleted = 5,
        Putaway=6,
        Picking=7,
        Packing = 8,
        Packed = 9,
        Delivered = 10,
        Kitted =11,
        Returned =12,
        Unkitted =13,
        Reship =14,
        Reverted=15,
        OnHold =16,
        Cancelled =17
    }

    public enum InventoryStatus
    {
        StockIn=1,
        ReadyToShip =2,
        StockOut=3,
        ReturnedStockIn =4,
        Received_QCZone =5,
        Kitted =6,
        Unkitted =7,
        Unpacked = 8 //Added by Kerry 2011-06-16
    }

    //     Revisions -----------------------------------------------------------------
    //     Date          Name                Description
    //     17-May-2011   James Zhan          Parameters class for Outgiong unpackputaway function
    //public enum TransactionType
    //{
    //    Relocation = 1,
    //    Stock_In =2,
    //    Stock_Reserve =3,
    //    Stock_out = 4,
    //    Kitting =5,
    //    Unkitting =6,
    //    Stock_Received =7,
    //    Stock_Unloaded =8
    //}
    public enum TransactionType
    {
        Relocation = 1,
        Stock_In = 2,
        Stock_Reserve = 3,
        Stock_out = 4,
        Kitting = 5,
        Unkitting = 6,
        Stock_Received = 7,
        Stock_Unloaded = 8,
        Stock_UnReserved = 9,
        Stock_Returned = 10,
        Stock_Issue = 11,
        UnPackShipment = 12,
        UnPackPutaway = 13,
        RevertShipment = 14,
        RevertPutaway = 15,
        POReturned = 16,
        Stock_Cancelled = 17
    }
    //     End Revisions -----------------------------------------------------------------

    /// <summary>
    /// Update ordertype to sync with existing logic
    /// </summary>
    public enum OrderType
    {
        PO = 1,
        SO = 2,
        Kitting = 3,
        Unkitting = 4,
        QualityControl = 5,
        StockRelocation = 6,
        RepOfficeOutgoing = 7,
        Stockiest = 8,
        Replenishment = 9,
        DamageReplenishment = 10,
        WMS_PO = 11,
        StockTransferIn = 12,
        WMS_SO = 13,
        StockTransferOut = 14,
        ReShipment = 15,
        ReturnShipment = 16,
        SubContractPO = 17,
        ReturnPO = 18,
        StockReceiveWORefs = 19,
        Stock_Scrapping = 20,
        SAP = 21,
        Y1F1 = 22,
        Y1F2 = 23,
        Y104 = 24,
        Y105 = 25,
        Y101 = 26,
        Y102 = 27,
        Y103 = 28,
        Y1R1 = 29,
        Y1R2 = 30,
        Y106 = 31,
        Y107 = 32,
        Y109 = 33,
        Y500 = 34,
        Y501 = 35,
        YNE1 = 36,
        StockTake = 37,
        Y1R4 = 38
    }


    //public enum OrderType
    //{
    //    PO = 1,
    //    SO = 2,
    //    Kitting =3,
    //    Unkitting =4,
    //    QC = 5,
    //    Relocation =6,
    //    RepOfficeOutgoing = 7,
    //    Stockiest = 8,
    //    Replenishment = 9,
    //    ReturnPO = 18,
    //    StockReceiveWORefs = 19,
    //    Stock_Scrapping = 20,
    //    SAPSO = 21,
    //    Y1F1 = 22,
    //    Y1F2 = 23,
    //    Y104 = 24,
    //    Y105 = 25,
    //    NES = 36//James 2011-04-22 SOList GetDataFromWebService
    //}

    public enum TransactionNos
    {
        PO =1,
        Putaway =2,
        QC =3,
        Kitting =4,
        Shipping =5,
        ReShipment =6,
        ReturnShipment =7,
        Relocation =8,
        Relenishment = 9,
        Stock_Receive_WO_Refs = 10,
        Stock_Scrapping = 11
    }

    public enum SubOrderType
    {
        PO = 1,
        SO = 2,
        WMS_PO = 11,
        StockTransferIn = 12,
        WMS_SO = 13,
        StockTransferOut = 14,
        ReShipment = 15,
        ShipmentReturn = 16,
        QC = 5,
        //James 2011-04-22 SOList GetDataFromWebService start
        RepOfficeOutgoing = 7,
        Stockiest = 8,
        Replenishment = 9,
        DamageReplenishment = 10,
        SubContractPO = 17,
        ReturnPO = 18,
        StockReceive_WO_Refs = 19,
        Stock_Scrapping = 20,
        SAPSO = 21,
        Y1F1 = 22,
        Y1F2 = 23,
        Y104 = 24,
        Y105 = 25,
        NES = 36,
        Y1R4 = 38
        //James 2011-04-22 SOList GetDataFromWebService end
    }

    public enum AccountStatus
    {
        Active =1,
        Inactive =2
    }

    public enum AlertTypeFlag
    {
        Email = 1,
        Popup = 2
    }
  

    public static class Globals
    {
        public readonly static MyAppSection Settings = (MyAppSection)WebConfigurationManager.GetSection("appCustomSettings");

        /// <summary>
        ///  Returns  Actual date
        /// </summary>
        public static DateTime GetDate()
        {
            return DateTime.Now;
        }

        /// <summary>
        ///  Checks whether values is numeric
        /// </summary>
        public static bool IsNumeric(object ValueToCheck)
        {
            double Dummy = 0;
            return double.TryParse(ValueToCheck.ToString(), System.Globalization.NumberStyles.Any, null, out Dummy);
        }

        /// <summary>
        ///  Returns  12 digit alpha-numeric Unique key
        /// </summary>
        public static string GetUniqueKey()
        {
            int maxSize = 20;
            //int minSize = 12;
            char[] chars = new char[62];
            string a;
            a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            chars = a.ToCharArray();
            int size = maxSize;
            byte[] data = new byte[1];
            RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
            crypto.GetNonZeroBytes(data);
            size = maxSize;
            data = new byte[size];
            crypto.GetNonZeroBytes(data);
            StringBuilder result = new StringBuilder(size);
            foreach (byte b in data)
            { result.Append(chars[b % (chars.Length - 1)]); }
            return result.ToString();
        }

        /// <summary>
        ///  Returns  12 digit alpha-numeric Unique key
        /// </summary>
        public static string GetUniqueKey(int noofcharacters)
        {
            int maxSize = noofcharacters;
            //int minSize = 12;
            char[] chars = new char[62];
            string a;
            a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            chars = a.ToCharArray();
            int size = maxSize;
            byte[] data = new byte[1];
            RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
            crypto.GetNonZeroBytes(data);
            size = maxSize;
            data = new byte[size];
            crypto.GetNonZeroBytes(data);
            StringBuilder result = new StringBuilder(size);
            foreach (byte b in data)
            { result.Append(chars[b % (chars.Length - 1)]); }
            return result.ToString();
        }

        public static int? LoggedinUserID()
        {
            int? userid = null;
            if (HttpContext.Current.User != null)
            {
                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.User.Identity.Name != null)
                        userid = Convert.ToInt32(HttpContext.Current.User.Identity.Name);
                }
            }
            return userid;
        }

        public static string LoggedinUserName()
        {
            int? userid = null;
            string username = "";
            if (HttpContext.Current.User != null)
            {
                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.User.Identity.Name != null)
                    {
                        userid = Convert.ToInt32(HttpContext.Current.User.Identity.Name);
                        QI.BLL.WMS.User userObj = QI.BLL.WMS.User.GetUserByID((int)userid);
                        if (userObj != null)
                        {
                            username = userObj.UserName;
                        }
                    }
                }
            }

            return username;
        }
        //     Revisions -----------------------------------------------------------------
        //     Date           Name                Description
        //     14-June-2011   Kerry               Send Mail / Add by Kerry
        /// <summary>
        /// Send Mail function
        /// </summary>
        /// <param name="data"></param>
        public static void SendMail(object data)
        {
            object[] parameters = (object[])data;
            string subject = (string)parameters[0];
            string htmlBody = (string)parameters[1];
            string fromaddress = (string)parameters[2];
            string toaddress = (string)parameters[3];

            if (!String.IsNullOrEmpty(fromaddress) && !String.IsNullOrEmpty(toaddress))
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromaddress, "WMS Alert");
                mail.To.Add(toaddress);
                mail.Subject = subject;
                mail.Body = htmlBody;
                mail.IsBodyHtml = true;
                SmtpClient smtpClient = new SmtpClient();
                try
                {
                    smtpClient.Send(mail);
                }
                catch { }
            }
        }
        //     End Revision---------------------------------------------------------------------

        /// <summary>
        ///  This static method returns Output of a Webpage as a text
        /// </summary>
        /// <param name="TemplatePageAndQueryString">Page name and QueryStrings, if required </param>
        /// <returns>Page out put as string</returns>
        public static string PageOutputAsString(string TemplatePageAndQueryString)
        {
            string MergedText = "";

            // *** Save the current request information
            HttpContext Context = HttpContext.Current;


            // *** Fix up the path to point at the templates directory
            TemplatePageAndQueryString = Context.Request.ApplicationPath +
                "/Includes/Welcome/" + TemplatePageAndQueryString;

            // *** Now call the other page and load into StringWriter 
            using (StringWriter sw = new StringWriter())
            {
                try
                {

                    // *** IMPORTANT: Child page's FilePath still points at current page

                    // QueryString provided is mapped into new page and then reset

                    Context.Server.Execute(TemplatePageAndQueryString, sw);

                    MergedText = sw.ToString();

                }

                catch (Exception ex)
                {

                    //System.Diagnostics.Debug.Assert(false, ex.Message);
                    MergedText = "";

                }
            }
            return MergedText;

        }
        /// <summary>
        /// Return the Database name from connection string
        /// </summary>
        /// <param name="ConnectionString">Pass in the connection string</param>
        /// <returns>Return Database Name if success and error message if fail</returns>
        public static string GetDBName(string ConnectionString)
        {
            if (string.IsNullOrEmpty(ConnectionString))
                return "Connection String is null.";

            if (!ConnectionString.Contains("Initial Catalog="))
                return "Invalid Connection String format. Initial Catalog Missing";

            var listRight = ConnectionString.Split(new string[] { "Initial Catalog=" }, StringSplitOptions.RemoveEmptyEntries);

            if (listRight.Length != 2)
                return "Invalid Connection String format.";

            var listComma = listRight[1];

            if (!listComma.Contains(";"))
                return @"Invalid Connection String format.';' missing";

            var DBName = listComma.Split(new char[] { ';' }, StringSplitOptions.None);

            if (string.IsNullOrEmpty(DBName[0]))
                return "Invalid Connection String format.";

            return DBName[0];
        }
             
    }
}