using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Web.Script.Services;
using System.Web.Services;
using System.Xml;
using QI.BLL.WMS;
using Parameters;
using QI.BLL.Services;
using System.Collections;

namespace QI.BLL.SOMS
{
    /// <summary>
    /// Summary description for WMSQNDBService
    /// </summary>
    [WebService(Namespace = "http://TSOL.QI.WMS.WS/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [Microsoft.Web.Services3.Policy("ServerPolicy")]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class SOMSWebService : System.Web.Services.WebService
    {
        public SOMSWebService()
        {

            //Uncomment the following line if using designed components 
            //InitializeComponent(); 
        }

        public enum ReturnedCode
        {
            OK = 1,
            VerifiedByOtherParty = 2,
            AWBAssigned = 3,
            NotValidShipNo = 4
        }

        public class ErrorString
        {
            // - VerificationServer - 
            public static readonly string OK = "OK";
            public static readonly string VerifiedByOtherParty = "You are not permitted to override the verification status of the shipment";
            public static readonly string AWB = "The shipment is already AWB assigned. Please contact IDC for any necessary changes";
            public static readonly string NotValidShipNo = " is not a valid ShipNo.";
        }

        [WebMethod()]
        public string AddVerificationLog(int prmShipNo, string prmDeptID, string prmStatusID, string prmStaffID, string prmRemark, int prmIsTC)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            if (myConn.State == ConnectionState.Open)
                myConn.Close();
            else
                myConn.Open();

            SqlTransaction myTransaction;
            myTransaction = myConn.BeginTransaction(IsolationLevel.ReadCommitted);

            try
            {
                SqlCommand myCmd = new SqlCommand("Inventory_VerificationLogAdd", myConn, myTransaction);
                myCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter myPara;
                myPara = new SqlParameter("@ShipNo", SqlDbType.Int);
                myPara.Value = prmShipNo;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@DepartmentID", SqlDbType.Char, 3);
                myPara.Value = prmDeptID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@StatusID", SqlDbType.Char, 3);
                myPara.Value = prmStatusID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@StaffID", SqlDbType.VarChar, 20);
                myPara.Value = prmStaffID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@Remark", SqlDbType.VarChar, 200);
                myPara.Value = prmRemark;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@IsTC", SqlDbType.TinyInt);
                myPara.Value = prmIsTC;
                myCmd.Parameters.Add(myPara);

                myCmd.ExecuteNonQuery();
                myTransaction.Commit();
                myConn.Dispose();
            }
            catch (Exception ex)
            {
                if (myConn.State == ConnectionState.Open)
                    myTransaction.Rollback();
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }

            return string.Empty;
        }

        [WebMethod()]
        public string CheckValidTCType(int prmShipNo)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            SqlCommand myCmd;
            SqlParameter myPara;

            //myCmd = New SqlCommand("jsp_CheckValidTCType", myConn)
            //myCmd.CommandType = CommandType.StoredProcedure
            //myCmd.Parameters.Clear()
            //myCmd.Parameters.Add("@ShipNo", prmShipNo)


            myCmd = new SqlCommand("jsp_CheckValidTCType", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myPara = new SqlParameter("@ShipNo", SqlDbType.Int);
            myPara.Value = prmShipNo;
            myCmd.Parameters.Add(myPara);

            if (myConn.State == ConnectionState.Closed)
                myConn.Open();


            String MyResult = "";
            if (myCmd.ExecuteScalar() != null)
                MyResult = myCmd.ExecuteScalar().ToString();


            myConn.Close();
            return MyResult;
  
        }

        [WebMethod()]
        public DataSet GetAllCountrys()
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_getAllCountry", con);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            da.SelectCommand = com;
            da.Fill(ds, "Country");

            return ds;
        }

        [WebMethod()]
        public DataSet GetAllRNFCases()
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            String SQL;
            SQL = "select * from verificationlog with(nolock) inner join (select max(logid) as MaxLog, ShipNo from verificationlog with(nolock)  where Departmentid = 'RNF' Group By ShipNo) as p1 on verificationlog.logid = p1.MaxLog WHERE StatusID = 'NYD' Order By VerificationLog.ShipNo";
            SqlCommand myCmd = new SqlCommand(SQL, myConn);
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            DataSet myDs = new DataSet();

            myDataAdapter.Fill(myDs);
            return myDs;
        }

        [WebMethod()]
        public DataSet GetAllShipTypes()
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_getAllShipType", con);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;

            da.SelectCommand = com;
            da.Fill(ds, "ShiptType");

            return ds;
        }

        [WebMethod()]
        public DataSet GetCourier(String Type)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            String mySQL;

            mySQL = "SELECT * FROM Courier  ORDER BY ID";
            SqlCommand myCmd = new SqlCommand(mySQL, myConn);
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            DataSet myDs = new DataSet();
            myDataAdapter.Fill(myDs);

            return myDs;
        }

        [WebMethod()]
        public string GetCourierTrackingURL(String courierID)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlDataReader reader;
            String url;
            SqlCommand myCmd;
            SqlParameter myPara;

            myCmd = new SqlCommand("jsp_getTrackingAddress", con);
            myCmd.CommandType = CommandType.StoredProcedure;
            myPara = new SqlParameter("@CourierID", SqlDbType.VarChar);
            myPara.Value = courierID;
            myCmd.Parameters.Add(myPara);

            con.Open();
            reader = myCmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                if (reader.Read())
                    url = (string)reader[0];
                else
                    url = "";
            }
            finally
            {
                reader.Close();
            }

            return url;
        }

        [WebMethod()]
        public String GetDepartmentVerification(decimal ShipNo)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand myCmd;
            String verificationString;
            SqlParameter myPara;

            myCmd = new SqlCommand("jsp_getDepartmentVerificationLog", con);
            myCmd.CommandType = CommandType.StoredProcedure;
            myPara = new SqlParameter("@ShipNo", SqlDbType.Int);
            myPara.Value = ShipNo;
            myCmd.Parameters.Add(myPara);

            try
            {
                con.Open();
                verificationString = (string)myCmd.ExecuteScalar();
            }
            finally
            {
                con.Close();
            }

            return verificationString;
        }

        [WebMethod()]
        public DataSet GetLatestShipStatus(int prmShipNo)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            String SQL;

            SQL = "SELECT * FROM Latestshiplog with(nolock) WHERE ShipNo =  @prmShipNo ";
            SqlCommand myCmd = new SqlCommand(SQL, myConn);

            myCmd.Parameters.Add("@prmShipNo", SqlDbType.Int);
            myCmd.Parameters["@prmShipNo"].Value = prmShipNo;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            DataSet myDs = new DataSet();

            myDataAdapter.Fill(myDs);
            return myDs;
        }

        [WebMethod()]
        public DataSet GetOrderDetails(String prmOrderNo)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            SqlCommand myCmd;
            SqlParameter myPara;
            String mySQL;

            mySQL = "SELECT OrderHeader.OrderNo, OrderHeader.OrderDate, OrderHeader.TCO, " +
                "OrderDetail.TCExt, OrderDetail.ProdCode, OrderDetail.FullPrice, OrderDetail.PartialPrice FROM OrderHeader " +
                "INNER JOIN OrderDetail with(nolock)  " +
                "ON OrderHeader.OrderNo = OrderDetail.OrderNo " +
                "WHERE OrderHeader.OrderNo = @prmOrderNo  ";

            myCmd = new SqlCommand(mySQL, myConn);
            myCmd.CommandType = CommandType.Text;

            myPara = new SqlParameter("@prmOrderNo", SqlDbType.VarChar);
            myPara.Value = prmOrderNo.Trim();
            myCmd.Parameters.Add(myPara);

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            DataSet myDs = new DataSet();

            myDataAdapter.Fill(myDs);
            return myDs;
        }

        [WebMethod()]
        public DataSet GetOSSearch(int SearchType, String ProdCode, String CountryCode)
        {
            //By Debbie on 2004/2/19
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlParameter myPara;
            SqlCommand myCmd;

            myCmd = new SqlCommand("Inventory_GetOSSearch", con);
            myCmd.CommandType = CommandType.StoredProcedure;

            myPara = new SqlParameter("@SearchType", SqlDbType.Int);
            myPara.Value = SearchType;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@ProdCode", SqlDbType.VarChar, 13);
            myPara.Value = ProdCode;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@CountryCode", SqlDbType.VarChar, 2);
            myPara.Value = CountryCode;
            myCmd.Parameters.Add(myPara);

            myCmd.CommandTimeout = 30000;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            DataSet myDs = new DataSet();

            myDataAdapter.Fill(myDs);
            return myDs;
        }

        [WebMethod()]
        public DataSet GetPaymentDetails(String prmOrderNo, int prmItemNo)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            String mySQL = "SELECT PayAccount = CASE WHEN PaymentDetailMode.PaymentMode = 'CC' THEN '' " +
                "ELSE PaymentDetailMode.PayAccount END, " +
                "PaymentDetailMode.PaymentMode, PaymentDetailMode.OrderNo, PaymentDetailMode.ReceiptNo, " +
                "PaymentDetailMode.PayBank_Type, PaymentDetailMode.Notes , PaymentHeader.ReceiptDate, " +
                "PaymentHeader.PaidStatus, PaymentDetail.ItemNo, PaymentDetail.TCExt, PaymentDetail.ProdCode, " +
                "PaymentDetail.PayAccount, PaymentDetail.PayAmount FROM PaymentHeader with(nolock) " +
                "INNER JOIN PaymentDetailMode with(nolock) " +
                "ON PaymentHeader.OrderNo = PaymentDetailMode.OrderNo " +
                "AND PaymentHeader.ReceiptNo = PaymentDetailMode.ReceiptNo " +
                "INNER JOIN PaymentDetail with(nolock) " +
                "ON PaymentHeader.OrderNo = PaymentDetail.OrderNo " +
                "AND PaymentHeader.ReceiptNo = PaymentDetail.ReceiptNo " +
                "WHERE PaymentHeader.OrderNo = @prmOrderNo AND PaymentDetail.ItemNo = @prmItemNo ";

            SqlCommand myCmd = new SqlCommand(mySQL, myConn);
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.Parameters.Add("@prmOrderNo", SqlDbType.VarChar, 20);
            myCmd.Parameters["@prmOrderNo"].Value = prmOrderNo.Trim();
            myCmd.Parameters.Add("@prmItemNo", SqlDbType.Int);
            myCmd.Parameters["@prmItemNo"].Value = prmItemNo;

            DataSet myDs = new DataSet();

            myDataAdapter.Fill(myDs);
            return myDs;
        }

        [WebMethod()]
        public DataSet GetShipLogByShipNo(decimal ShipNo)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_getShipLogByShipNo", con);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;

            com.Parameters.Add("@ShipNo", SqlDbType.Int);
            com.Parameters["@ShipNo"].Value = ShipNo;

            da.SelectCommand = com;
            da.Fill(ds, "Transaction");

            return ds;
        }

        [WebMethod()]
        public ArrayList GetShipmentDetail(decimal ShipNo)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            ArrayList shipDetail = new ArrayList();
            SqlDataReader reader;
            SqlCommand myCmd;
            SqlParameter myPara;

            myCmd = new SqlCommand("jsp_getShipmentDetail", con);
            myCmd.CommandType = CommandType.StoredProcedure;
            myPara = new SqlParameter("@ShipNo", SqlDbType.Int);
            myPara.Value = ShipNo;
            myCmd.Parameters.Add(myPara);

            con.Open();
            reader = myCmd.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                if (reader.Read())
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        if (reader[i] is System.DBNull)
                            shipDetail.Add("None");
                        else
                            shipDetail.Add(reader[i]);
                    }
                }
            }
            finally
            {
                reader.Close();
            }

            return shipDetail;
        }

        [WebMethod()]
        public DataSet GetTransactionView(object[] param)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            try
            {
                com.Connection = con;
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = "jsp_getTransaction";

                com.Parameters.Add("@TranType", param[0]);
                com.Parameters.Add("@StatusID", param[1]);
                com.Parameters.Add("@ProdCode", param[2]);
                com.Parameters.Add("@CountryCode", param[3]);
                com.Parameters.Add("@ShipNo", param[4]);
                com.Parameters.Add("@Week", param[5]);
                com.Parameters.Add("@Year", param[6]);
                com.Parameters.Add("@TCO", param[7]);
                com.Parameters.Add("@TCExt", param[8]);
                com.Parameters.Add("@AWB", param[9]);
                com.Parameters.Add("@StartWeek", param[10]);
                com.Parameters.Add("@StartYear", param[11]);
                com.Parameters.Add("@EndWeek", param[12]);
                com.Parameters.Add("@EndYear", param[13]);
                com.Parameters.Add("@PaymentMode", param[14]);
                com.Parameters.Add("@OnlineMode", param[15]);
                com.Parameters.Add("@Outstanding", param[16]);
                com.Parameters.Add("@OrderNo", param[17]);
                com.Parameters.Add("@ItemNo", param[18]);
                com.Parameters.Add("@RefNo", param[19]);
                com.Parameters.Add("@Warehouseid", param[20]);
                com.Parameters.Add("@StaffID", param[21]);
                com.CommandTimeout = 30000;

                da.SelectCommand = com;
                da.Fill(ds, "Transaction");

                return ds;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }

        /// <summary>
        /// Shipment View Report Select method
        /// </summary>
        /// <param name="param">Search Criteria</param>
        /// <param name="pageSize">Page Size for each page</param>
        /// <param name="pageIndex">page index</param>
        /// <returns></returns>
        [WebMethod()]
        public DataSet GetShipmentView(object[] param, int pageSize,int pageIndex)
        {
            var provider = new QI.DAL.SqlClient.WMS.SqlWMSProviderSP();
            return provider.GetShipmentViewReport(param, pageSize, pageIndex);
        }
        /// <summary>
        /// Shipment View Report Select Count method
        /// </summary>
        /// <param name="param">Search Criteria</param>
        /// <returns>Return the total Count</returns>
        [WebMethod()]
        public long GetShipmentViewCount(object[] param)
        {
            var provider = new QI.DAL.SqlClient.WMS.SqlWMSProviderSP();
            return provider.GetShipmentViewReportCount(param);
        }
        /// <summary>
        /// Shipment View Report Query ALL
        /// </summary>
        /// <param name="param">Search Criteria</param>
        /// <returns>Return Queried Result</returns>
        [WebMethod]
        public DataSet GetShipmentViewAll(object[] param)
        {
            var provider = new QI.DAL.SqlClient.WMS.SqlWMSProviderSP();
            return provider.GetShipmentViewReportAll(param);
        }

        [WebMethod()]
        public DataSet GetUserGroupStatus(String group)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_getUserGroupStatus", con);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.Add("@Group", SqlDbType.VarChar, 50);
            com.Parameters["@Group"].Value = group;

            da.SelectCommand = com;
            da.Fill(ds, "UserGroupStatus");

            return ds;
        }

        [WebMethod()]
        public object[] GetUserInfo(String username)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand();
            ArrayList roles = new ArrayList();
            SqlDataReader dr;
            com.CommandType = CommandType.StoredProcedure;
            com.Connection = con;

            com.CommandText = "jsp_getUserInfo";
            com.Parameters.Add("@UserID", SqlDbType.VarChar, 20);
            com.Parameters["@UserID"].Value = username;

            con.Open();
            dr = com.ExecuteReader(CommandBehavior.CloseConnection);

            try
            {
                if (dr.Read())
                {
                    for (int i = 0; i < dr.FieldCount; i++)
                    {
                        if (dr[i] is System.DBNull)
                            roles.Add("");
                        else
                            roles.Add(dr[i]);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                dr.Close();
            }
            return roles.ToArray();
        }

        [WebMethod()]
        public DataSet GetUserShipType(String userID)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_getUserShipType", con);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.Add("@UserID", SqlDbType.VarChar, 20);
            com.Parameters["@UserID"].Value = userID;

            da.SelectCommand = com;
            da.Fill(ds, "ShipType");

            return ds;
        }

        [WebMethod()]
        public DataSet GetUserStatusGroup(String staffID)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_getUserStatusGroup", con);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.Add("@StaffID", SqlDbType.VarChar, 20);
            com.Parameters["@StaffID"].Value = staffID;

            da.SelectCommand = com;
            da.Fill(ds, "UserStatusGroup");

            return ds;
        }

        [WebMethod()]
        public DataSet GetVerificaitonLog(Object[] param, String warehouseid)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            com.CommandText = "jsp_getVerificationLog";

            com.Parameters.Add("@DepartmentID", SqlDbType.VarChar, 3);
            com.Parameters["@DepartmentID"].Value = param[0];

            com.Parameters.Add("@AccessLevelID", SqlDbType.Int);
            com.Parameters["@AccessLevelID"].Value = param[1];

            com.Parameters.Add("@StaffID", SqlDbType.VarChar, 20);
            com.Parameters["@StaffID"].Value = param[2];

            com.Parameters.Add("@TranType", SqlDbType.VarChar, 3);
            com.Parameters["@TranType"].Value = param[3];

            com.Parameters.Add("@Group", SqlDbType.VarChar, 50);
            com.Parameters["@Group"].Value = param[4];

            com.Parameters.Add("@StatusID", SqlDbType.VarChar, 50);
            com.Parameters["@StatusID"].Value = param[5];

            com.Parameters.Add("@ProdCode", SqlDbType.VarChar, 13);
            com.Parameters["@ProdCode"].Value = param[6];

            com.Parameters.Add("@CountryCode", SqlDbType.VarChar, 13);
            com.Parameters["@CountryCode"].Value = param[7];

            com.Parameters.Add("@ShipNo", SqlDbType.VarChar, 20);
            com.Parameters["@ShipNo"].Value = param[8];

            com.Parameters.Add("@Week", SqlDbType.VarChar, 20);
            com.Parameters["@Week"].Value = param[9];

            com.Parameters.Add("@Year", SqlDbType.VarChar, 20);
            com.Parameters["@Year"].Value = param[10];

            com.Parameters.Add("@TCO", SqlDbType.VarChar, 20);
            com.Parameters["@TCO"].Value = param[11];

            com.Parameters.Add("@PaymentMode", SqlDbType.VarChar, 20);
            com.Parameters["@PaymentMode"].Value = param[12];

            com.Parameters.Add("@OnlineMode", SqlDbType.VarChar, 3);
            com.Parameters["@OnlineMode"].Value = param[13];

            com.Parameters.Add("@OrderNo", SqlDbType.VarChar, 10);
            com.Parameters["@OrderNo"].Value = param[14];

            com.Parameters.Add("@chkverify", SqlDbType.VarChar, 1);
            com.Parameters["@chkverify"].Value = param[15];

            if ((bool)param[16] == true)
            {
                com.Parameters.Add("@FromDate", SqlDbType.DateTime);
                com.Parameters["@FromDate"].Value = param[17];

                com.Parameters.Add("@ToDate", SqlDbType.DateTime);
                com.Parameters["@ToDate"].Value = param[18];
            }

            com.Parameters.Add("@warehouseid", SqlDbType.Int);
            com.Parameters["@warehouseid"].Value = warehouseid;

            //CR000265
            com.Parameters.Add("@GatewayCode", SqlDbType.Char, 2);
            com.Parameters["@GatewayCode"].Value = param[19];

            com.CommandTimeout = 30000;

            da.SelectCommand = com;
            da.Fill(ds, "Transaction");

            return ds;
        }

        [WebMethod()]
        public DataSet RepOffice_DownloadShipmentRealTime(String OrderNo, String ReceiptNo)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.AppSettings["Inventory"]);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("Order_Inventory_RealTimeDownload", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter myPara;
                myPara = new SqlParameter("@OrderNo", SqlDbType.VarChar, 10);
                myPara.Value = OrderNo;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@ReceiptNo", SqlDbType.VarChar, 10);
                myPara.Value = ReceiptNo;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@ErrorFlag", SqlDbType.Int);
                myPara.Direction = ParameterDirection.Output;
                myCmd.Parameters.Add(myPara);

                myCmd.CommandTimeout = 3000;

                myCmd.ExecuteNonQuery();

                if ((int)myCmd.Parameters["@ErrorFlag"].Value == 0)
                {
                    return null;
                }
                else
                {
                    SqlCommand myCmd2 = new SqlCommand("RepOffice_GetDownloadedShipmentResult", myConn);
                    myCmd2.CommandType = CommandType.StoredProcedure;
                    myCmd2.Parameters.AddWithValue("@OrderNo", OrderNo);

                    SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd2);
                    DataSet myDs = new DataSet();
                    myCmd2.CommandTimeout = 3000;
                    myDataAdapter.Fill(myDs);
                    SOMSService.SOMSService ws = new SOMSService.SOMSService();
                    ws.wsProcessSalesOrderExportByShipNo(ConfigurationManager.AppSettings["SOMSPassword"], myDs, 100);
                    return myDs;
                }
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                myConn.Close();
            }
        }

        [WebMethod()]
        public DataSet RepOffice_SearchDownloadShipment(String OrderNo, String ReceiptNo)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("RepOffice_SearchDownloadShipment", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter myPara;
                myPara = new SqlParameter("@OrderN", SqlDbType.VarChar, 10);
                myPara.Value = OrderNo;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@ReceiptN", SqlDbType.VarChar, 10);
                myPara.Value = ReceiptNo;
                myCmd.Parameters.Add(myPara);

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 3000;

                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            { }
        }

        [WebMethod()]
        public DataSet ShipExport(String ProdCode, String Country, String Courier, String Year, int FrWk, int ToWk, DateTime DateFrom, DateTime DateTo, int extype, String warehouseid)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            SqlCommand myCmd;

            myCmd = new SqlCommand("Inventory_ShipExportFormated", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            SqlParameter myPara;
            myPara = new SqlParameter("@ProdCode", SqlDbType.VarChar);
            myPara.Value = ProdCode;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@Country", SqlDbType.VarChar);
            myPara.Value = Country;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@Courier", SqlDbType.VarChar);
            myPara.Value = Courier;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@Year", SqlDbType.VarChar);
            myPara.Value = Year;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@FrWk", SqlDbType.Int);
            myPara.Value = FrWk;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@ToWk", SqlDbType.Int);
            myPara.Value = ToWk;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@DateFrom", SqlDbType.SmallDateTime);
            //myPara.Value = Format(DateFrom, "yyyy/MM/dd");
            myPara.Value = DateFrom;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@DateTo", SqlDbType.SmallDateTime);
            //myPara.Value = Format(DateTo, "yyyy/MM/dd");\
            myPara.Value = DateTo;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@AWBType", SqlDbType.Int);
            myPara.Value = extype;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@warehouseid", SqlDbType.Int);
            myPara.Value = warehouseid;
            myCmd.Parameters.Add(myPara);

            myCmd.CommandTimeout = 30000;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            DataSet myDs = new DataSet();

            myDataAdapter.Fill(myDs);
            return myDs;
        }

        [WebMethod()]
        public ReturnedCode AddVerificationLogOK(Object[] Parameters)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand();
            ReturnedCode code = new ReturnedCode();
            int rowCount;

            com.Connection = con;

            try
            {
                con.Open();
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = "jsp_isValidShipNo";
                com.Parameters.Add(new SqlParameter("@ShipNo", SqlDbType.Decimal));
                com.Parameters["@ShipNo"].Value = Parameters[0];
                rowCount = (int)com.ExecuteScalar();

                if (rowCount == 0)
                {
                    code = ReturnedCode.NotValidShipNo;
                }
                else
                {
                    com.CommandText = "jsp_getVerificationStaffInfo";
                    com.Parameters.Add(new SqlParameter("@DepartmentID", SqlDbType.VarChar, 3));
                    com.Parameters["@DepartmentID"].Value = Parameters[1];

                    com.Parameters.Add(new SqlParameter("@StaffID", SqlDbType.VarChar, 20));
                    com.Parameters["@StaffID"].Value = Parameters[3];

                    com.Parameters.Add(new SqlParameter("@AccessLevelID", SqlDbType.Int));
                    com.Parameters["@AccessLevelID"].Value = Parameters[5];

                    SqlDataReader dr = com.ExecuteReader(CommandBehavior.CloseConnection);
                    if (dr.Read())
                        if ((int)dr[0] == 3)
                            code = ReturnedCode.VerifiedByOtherParty;
                        else if ((int)dr[0] == 2)
                            code = ReturnedCode.AWBAssigned;
                        else
                            code = ReturnedCode.OK;
                    else
                        code = ReturnedCode.VerifiedByOtherParty;
                    dr.Close();
                }
            }
            catch (Exception ex)
            { }
            finally
            {
                con.Close();
            }
            return code;
        }

        [WebMethod()]
        public void VServer_AddVerificationLog(Object[] Parameters, ref String returnedString)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_addVerificationLog", con);
            SqlTransaction trans;

            ReturnedCode code = AddVerificationLogOK(Parameters);
            if (code == ReturnedCode.VerifiedByOtherParty)
            {
                returnedString = ErrorString.VerifiedByOtherParty;
                return;
            }
            else if (code == ReturnedCode.AWBAssigned)
            {
                returnedString = ErrorString.AWB;
                return;
            }
            else if (code == ReturnedCode.NotValidShipNo)
            {
                returnedString = Parameters[0] + ErrorString.NotValidShipNo;
                return;
            }
            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            trans = com.Transaction;

            com.Parameters.Add(new SqlParameter("@ShipNo", SqlDbType.Decimal));
            com.Parameters["@ShipNo"].Value = Parameters[0];

            com.Parameters.Add(new SqlParameter("@DepartmentID", SqlDbType.VarChar, 3));
            com.Parameters["@DepartmentID"].Value = Parameters[1];

            com.Parameters.Add(new SqlParameter("@StatusID", SqlDbType.VarChar, 3));
            com.Parameters["@StatusID"].Value = Parameters[2];

            com.Parameters.Add(new SqlParameter("@StaffID", SqlDbType.VarChar, 20));
            com.Parameters["@StaffID"].Value = Parameters[3];

            com.Parameters.Add(new SqlParameter("@Remark", SqlDbType.VarChar, 200));
            com.Parameters["@Remark"].Value = Parameters[4];

            try
            {
                con.Open();
                trans = con.BeginTransaction();
                com.Transaction = trans;
                trans.Save("Check Point");
                com.ExecuteNonQuery();
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback("Check Point");
                throw;
            }
            finally
            {
                con.Close();
            }
        }

        [WebMethod()]
        public DataSet GetDailyShipmentEStorePrice(decimal prmShipNo)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("GetDailyEStorePrice", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter myPara;
                myPara = new SqlParameter("@ShipNo", SqlDbType.Decimal);
                myPara.Value = prmShipNo;
                myCmd.Parameters.Add(myPara);

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 3000;

                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        [WebMethod]
        public DataSet GetBulkDailyShipmentEStorePrice(System.Xml.XmlDocument BulkShip)
        {
            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            myConn.Open();

            try
            {
                SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
                sqlStatement.CommandType = CommandType.Text;
                sqlStatement.ExecuteNonQuery();

                SqlCommand myCmd = new SqlCommand("GetBulkDailyEStorePrice", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.Add("@ShipNoList", BulkShip.InnerXml);

                myCmd.CommandTimeout = 6000;

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                myDataAdapter.Fill(myDs, "0");
                return myDs;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        [WebMethod()]
        public DataSet GetGatewayList()
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_getGatewayList", con);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;

            com.CommandTimeout = 6000;
            
            da.SelectCommand = com;
            da.Fill(ds, "GatewayList");

            return ds;
        }

        [WebMethod()]
        public DataSet GetActiveWarehouseByType(string typeofsloc)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("WMS_GetActiveWarehouseByType", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter myPara;
                myPara = new SqlParameter("@TypeOfSloc", SqlDbType.Char, 1);
                myPara.Value = typeofsloc;
                myCmd.Parameters.Add(myPara);                

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 3000;

                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        [WebMethod()]
        public DataSet GetReleaseUserlist()
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("WMS_GetReleaseUserlist", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 3000;

                myDataAdapter.Fill(myDs);
                myConn.Dispose();
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        

        [WebMethod()]
        public DataSet GetStockReleaseUser(string typeofsloc, int WH, int userid)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("WMS_GetStockReleaseUser", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter myPara;
                myPara = new SqlParameter("@TypeOfSloc", SqlDbType.Char, 1);
                myPara.Value = typeofsloc;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@WarehouseSupplID", SqlDbType.Int);
                myPara.Value = WH;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@UserID", SqlDbType.Int);
                myPara.Value = userid;
                myCmd.Parameters.Add(myPara);

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 3000;

                myDataAdapter.Fill(myDs);
                myConn.Dispose();
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        [WebMethod()]
        public string StockRelease(int userid, int createdby, int warehouseid)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd = new SqlCommand();

            try
            {
                myCmd = new SqlCommand("WMS_StockRelease", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.CommandTimeout = 3000;

                SqlParameter myPara;

                myPara = new SqlParameter("@UserID", SqlDbType.Int);
                myPara.Value = userid;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@CreatedBy", SqlDbType.Int);
                myPara.Value = createdby;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@WarehouseID", SqlDbType.Int);
                myPara.Value = warehouseid;
                myCmd.Parameters.Add(myPara);

                myCmd.ExecuteNonQuery();
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }

            return "OK";
        }

        [WebMethod()]
        public DataSet GetUserMatrix(int userID, int moduleID, int warehouseSuppID, int excludeIT, string departmentID, string status)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("WS_Report_UserMatrix", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;


                myCmd.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int));
                myCmd.Parameters["@UserID"].Value = userID;

                myCmd.Parameters.Add(new SqlParameter("@ModuleID", SqlDbType.Int));
                myCmd.Parameters["@ModuleID"].Value = moduleID;

                myCmd.Parameters.Add(new SqlParameter("@WarehouseSuppID", SqlDbType.Int));
                myCmd.Parameters["@WarehouseSuppID"].Value = warehouseSuppID;

                myCmd.Parameters.Add(new SqlParameter("@ExcludeIT", SqlDbType.Int));
                myCmd.Parameters["@ExcludeIT"].Value = excludeIT;

                myCmd.Parameters.Add(new SqlParameter("@DepartmentID", SqlDbType.VarChar));
                myCmd.Parameters["@DepartmentID"].Value = departmentID;

                myCmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.VarChar));
                myCmd.Parameters["@Status"].Value = status;


                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 6000;

                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        [WebMethod()]
        public DataSet GetWarehouseMatrix(string countryID, int categoryID, int warehouseSuppID)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("WS_Report_WarehouseMatrix", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;


                myCmd.Parameters.Add(new SqlParameter("@CountryID", SqlDbType.VarChar,2));
                myCmd.Parameters["@CountryID"].Value = countryID;

                myCmd.Parameters.Add(new SqlParameter("@categoryID", SqlDbType.Int));
                myCmd.Parameters["@categoryID"].Value = categoryID;

                myCmd.Parameters.Add(new SqlParameter("@WarehouseSuppID", SqlDbType.Int));
                myCmd.Parameters["@WarehouseSuppID"].Value = warehouseSuppID;


                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 6000;

                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        [WebMethod()]
        public DataSet GetAllProductCategory()
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_getAllProductCategory", con);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            da.SelectCommand = com;
            da.Fill(ds);

            return ds;
        }

        [WebMethod()]
        public DataSet GetProductMatrix(string prodCode, int categoryID)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("WS_Report_ProductMatrix", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;


                myCmd.Parameters.Add(new SqlParameter("@ProdCode", SqlDbType.VarChar, 10));
                myCmd.Parameters["@ProdCode"].Value = prodCode;

                myCmd.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.Int));
                myCmd.Parameters["@CategoryID"].Value = categoryID;

   
                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 6000;

                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        [WebMethod()]
        public DataSet GetAllUserDepartment()
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand com = new SqlCommand("jsp_getAllUserDepartment", con);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            da.SelectCommand = com;
            da.Fill(ds);

            return ds;
        }

        [WebMethod()]
        public DataSet GenerateGLLTemplate(int TemplateType, string OISID, string IRID, string OrderNo, decimal ShipNo, int warehouseSupplID)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("WS_GenerateGLLTemplate", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;


                myCmd.Parameters.Add(new SqlParameter("@TemplateType", SqlDbType.Int));
                myCmd.Parameters["@TemplateType"].Value = TemplateType;

                myCmd.Parameters.Add(new SqlParameter("@OISID", SqlDbType.VarChar, 20));
                myCmd.Parameters["@OISID"].Value = OISID;

                myCmd.Parameters.Add(new SqlParameter("@IRID", SqlDbType.VarChar, 10));
                myCmd.Parameters["@IRID"].Value = IRID;

                myCmd.Parameters.Add(new SqlParameter("@OrderNo", SqlDbType.VarChar, 10));
                myCmd.Parameters["@OrderNo"].Value = OrderNo;

                myCmd.Parameters.Add(new SqlParameter("@ShipNo", SqlDbType.Decimal));
                myCmd.Parameters["@ShipNo"].Value = ShipNo;

                myCmd.Parameters.Add(new SqlParameter("@WarehouseSuppliID", SqlDbType.Int));
                myCmd.Parameters["@WarehouseSuppliID"].Value = warehouseSupplID;


                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 6000;

                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        [WebMethod()]
        public string InsertGLLTemplate(GLLTemplate GLLTemplateList)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd = new SqlCommand();

            try
            {
                myCmd = new SqlCommand("WS_InsertGLLTemplate", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.CommandTimeout = 3000;

                SqlParameter myPara;

                myPara = new SqlParameter("@TemplateType", SqlDbType.Int);
                myPara.Value = GLLTemplateList.TemplateType;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@TrackingNo", SqlDbType.Text);
                myPara.Value = GLLTemplateList.TrackingNo;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@IRID", SqlDbType.Text);
                myPara.Value = GLLTemplateList.IRID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@IRName", SqlDbType.Text);
                myPara.Value = GLLTemplateList.IRName;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@OrderNo", SqlDbType.Text);
                myPara.Value = GLLTemplateList.OrderNo;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@ShipNo", SqlDbType.Decimal);
                myPara.Value = GLLTemplateList.ShipNo;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@ComboProdCode", SqlDbType.Text);
                myPara.Value = GLLTemplateList.ComboProdCode;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@ProdCode", SqlDbType.Text);
                myPara.Value = GLLTemplateList.ProdCode;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@ProdName", SqlDbType.Text);
                myPara.Value = GLLTemplateList.ProdName;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@QTY", SqlDbType.Int);
                myPara.Value = GLLTemplateList.Quantity;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@CourierID", SqlDbType.Text);
                myPara.Value = GLLTemplateList.CourierID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@UserID", SqlDbType.Int);
                myPara.Value = GLLTemplateList.UserID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@OISID", SqlDbType.Text);
                myPara.Value = GLLTemplateList.OISID;
                myCmd.Parameters.Add(myPara);

                myCmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }

            return "OK";
        }

        [WebMethod()]
        public DataSet GetGLLForTemplate(int templateType, string IRID, string OrderNo, decimal ShipNo, int warehouseSupplID)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("WS_GetGLLForTemplate", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.Add(new SqlParameter("@TemplateType", SqlDbType.Int));
                myCmd.Parameters["@TemplateType"].Value = templateType;

                myCmd.Parameters.Add(new SqlParameter("@IRID", SqlDbType.VarChar, 10));
                myCmd.Parameters["@IRID"].Value = IRID;

                myCmd.Parameters.Add(new SqlParameter("@OrderNo", SqlDbType.VarChar, 10));
                myCmd.Parameters["@OrderNo"].Value = OrderNo;

                myCmd.Parameters.Add(new SqlParameter("@ShipNo", SqlDbType.Decimal));
                myCmd.Parameters["@ShipNo"].Value = ShipNo;

                myCmd.Parameters.Add(new SqlParameter("@WarehouseSuppliID", SqlDbType.Int));
                myCmd.Parameters["@WarehouseSuppliID"].Value = warehouseSupplID;


                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 6000;

                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        [WebMethod()]
        public string UpdateGLLTemplate(int ID, int TemplateType, string OISID, decimal ShipNo)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd = new SqlCommand();

            try
            {
                myCmd = new SqlCommand("WS_UpdateGLLTemplate", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.CommandTimeout = 3000;

                SqlParameter myPara;

                myPara = new SqlParameter("@ID", SqlDbType.Int);
                myPara.Value = ID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@TemplateType", SqlDbType.Int);
                myPara.Value = TemplateType;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@OISID", SqlDbType.Text);
                myPara.Value = OISID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@ShipNo", SqlDbType.Decimal);
                myPara.Value = ShipNo;
                myCmd.Parameters.Add(myPara);

                myCmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }

            return "OK";
        }

        [WebMethod]
        public string UpdateUserCountryAccess(System.Xml.XmlDocument BulkCountry, int userID, int createdBy)
        {
            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();

            try
            {
                SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
                sqlStatement.CommandType = CommandType.Text;
                sqlStatement.ExecuteNonQuery();

                SqlCommand myCmd = new SqlCommand("WS_InsertCountryMatrix", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.Add("@UserID", userID);
                myCmd.Parameters.Add("@CountryIDList", BulkCountry.InnerXml);
                myCmd.Parameters.Add("@createdBy", createdBy);

                myCmd.CommandTimeout = 6000;

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                myDataAdapter.Fill(myDs, "0");
                return "OK";

            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                myConn.Close();
            }
        }

        [WebMethod()]
        public DataSet GetUserCountryAccess(int userID, string countryID)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("WS_SelectCountryMatrix", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int));
                myCmd.Parameters["@UserID"].Value = userID;

                myCmd.Parameters.Add(new SqlParameter("@CountryID", SqlDbType.VarChar, 2));
                myCmd.Parameters["@CountryID"].Value = countryID;

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myCmd.CommandTimeout = 6000;

                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }
    }
}
