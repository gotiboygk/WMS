using System;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Xml;
using QI.BLL.WMS;

/// <summary>
/// Summary description for WMSMWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class WMSMWebService : System.Web.Services.WebService
{
    public WMSMWebService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod()]
    public void UpdateTimeStamp(int prmShipNo)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        try
        {
            var sql = "UPDATE ShipHeader SET LastModified = GETDATE() WHERE ShipNo = @ShipNo";
            var myCmd = new SqlCommand(sql, myConn);
            myCmd.Parameters.AddWithValue("@ShipNo", prmShipNo);

            var myDataAdapter = new SqlDataAdapter(myCmd);
            if (myConn.State == ConnectionState.Closed)
                myConn.Open();

            myCmd.ExecuteScalar();
            myCmd.Parameters.Clear();
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public string ws_CheckTimeStamp(string Password, string UserID, decimal prmShipNo, string prmTimeStamp)
    {

        var myConnection = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);

        //if(!IsPasswordValid(Password))
        //{
        //return "100";
        //}

        if (UserID == "")
        {
            return "101";
        }
        try
        {

            var SQL = "SELECT * FROM ShipHeader with(nolock) WHERE ShipNo = @ShipNo AND CONVERT(VARCHAR, LastModified, 121) = @TimeStamp";
            var myCommand = new SqlCommand(SQL, myConnection);
            myCommand.Parameters.AddWithValue("@ShipNo", prmShipNo);

            myCommand.Parameters.Add("@TimeStamp", prmTimeStamp);
            myCommand.CommandType = CommandType.Text;
            myConnection.Open();
            var result = myCommand.ExecuteReader(CommandBehavior.CloseConnection);

            return result.Read() ? "111" : "110";
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            myConnection.Close();
        }
    }

    [WebMethod()]
    public DataSet ws_GetAutoEmailHistory(string Password, string UserID, int SearchType, DataSet SearchDetail, string EmailType, String Day)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand myCmd;
        DataSet myDs = new DataSet();
        System.Xml.XmlNode xmlNodeRoot;
        System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();

        if (UserID == "")
            return myDs;

        if (SearchType == 1)
        {
            XmlDoc.AppendChild(XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
            xmlNodeRoot = XmlDoc.FirstChild;

            foreach (DataRow dr in SearchDetail.Tables[0].Rows)
            {
                System.Xml.XmlNode xmlNewNode = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "IRID", "");
                xmlNewNode.InnerText = dr["IRID"].ToString();
                xmlNodeRoot.AppendChild(xmlNewNode);
            }
        }

        try
        {
            myConn.Open();

            var sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            myCmd = new SqlCommand("WMS_GetAutoEmailHistory", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@Type", SearchType);
            myCmd.Parameters.Add("@IRList", XmlDoc.InnerXml);
            myCmd.Parameters.Add("@EmailType", EmailType);
            myCmd.Parameters.Add("@Date", Day);

            var myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;
            myDataAdapter.Fill(myDs);

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - ws_GetAutoEmailHistory : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet ws_GetAutoEmailList(String Password, String UserID, int SearchType, DataSet SearchDetail, String EmailType, String Day)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        System.Xml.XmlNode xmlNodeRoot;
        System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();

        if (UserID == string.Empty)
            return myDs;

        if (SearchType == 1)
        {
            XmlDoc.AppendChild(XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
            xmlNodeRoot = XmlDoc.FirstChild;

            foreach (DataRow dr in SearchDetail.Tables[0].Rows)
            {
                System.Xml.XmlNode xmlNewNode = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");
                xmlNewNode.InnerText = dr["Shipno"].ToString();
                xmlNodeRoot.AppendChild(xmlNewNode);
            }
        }

        try
        {
            myConn.Open();

            var sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            myCmd = new SqlCommand("WMS_GetAutoEmailList", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@Type", SearchType);
            myCmd.Parameters.Add("@ShipList", XmlDoc.InnerXml);
            myCmd.Parameters.Add("@EmailType", EmailType);
            myCmd.Parameters.Add("@Date", Day);

            var myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;
            myDataAdapter.Fill(myDs);

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - ws_GetAutoEmailList : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet ws_GetAutoEmailSummary(String Password, String UserID, int SearchType, DataSet SearchDetail, String EmailType, String Day)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        System.Xml.XmlNode xmlNodeRoot;
        System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();

        if (UserID == string.Empty)
            return myDs;

        if (SearchType == 1)
        {
            XmlDoc.AppendChild(XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
            xmlNodeRoot = XmlDoc.FirstChild;

            foreach (DataRow dr in SearchDetail.Tables[0].Rows)
            {
                System.Xml.XmlNode xmlNewNode = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "IRID", "");
                xmlNewNode.InnerText = dr["IRID"].ToString();
                xmlNodeRoot.AppendChild(xmlNewNode);
            }
        }

        try
        {
            myConn.Open();

            var sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            myCmd = new SqlCommand("WMS_GetAutoEmailSummary", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@Type", SearchType);
            myCmd.Parameters.Add("@IRList", XmlDoc.InnerXml);
            myCmd.Parameters.Add("@EmailType", EmailType);
            myCmd.Parameters.Add("@Date", Day);

            var myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;
            myDataAdapter.Fill(myDs);

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - ws_GetAutoEmailSummary : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet ws_GetEmailType(String Password, String userid)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        if (!IsPasswordValid(Password))
        {
            return myDs;
        }

        if (userid == "")
            return myDs;

        try
        {
            String SQL = "SELECT Type, EmailDesc FROM AutoEmail_Info with(nolock) where Category <> 'WH' ORDER BY Type";
            SqlCommand myCmd = new SqlCommand(SQL, myConn);
            myCmd.CommandTimeout = 6000;
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs, "0");
            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - ws_GetEmailType : " + ex.Message);
            myConn.Close();
            return myDs;
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public DataSet WS_GetRepOfficeAmend(String Password, String UserID, String TCO, String RSIDNO, int warehouseid, int SearchType)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        System.Xml.XmlNode xmlNodeRoot;
        System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();

        if (!IsPasswordValid(Password))
            return myDs;

        if (UserID == string.Empty)
            return myDs;

        try
        {
            myConn.Open();

            myCmd = new SqlCommand("WMS_GetRepOfficeAmend", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@TCO", TCO);
            myCmd.Parameters.Add("@OISNo", RSIDNO);
            myCmd.Parameters.Add("@WarehouseID", warehouseid);
            myCmd.Parameters.Add("@SearchType", SearchType);

            var myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;
            myDataAdapter.Fill(myDs);

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - WS_GetRepOfficeAmend : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet Ws_GetReserveRecord(String Password, String UserID, String Shipno, String TCO, int warehouseid, String Type, String Day)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        System.Xml.XmlNode xmlNodeRoot;
        System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();

        if (!IsPasswordValid(Password))
            return myDs;

        if (UserID == string.Empty)
            return myDs;

        try
        {
            myConn.Open();

            myCmd = new SqlCommand("wms_GetReserveRecord", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@Type", Type);
            myCmd.Parameters.Add("@Shipno", Shipno == "" ? "%" : Shipno);
            myCmd.Parameters.Add("@TCO", TCO == "" ? "%" : TCO);
            myCmd.Parameters.Add("@WarehouseID", warehouseid);
            myCmd.Parameters.Add("@Date", Day);

            var myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;
            myDataAdapter.Fill(myDs);

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "Ws_GetReserveRecord", "Internal WS Err Msg - Ws_GetReserveRecord : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet Ws_GetStockRelease(String Password, String UserID, String Courier, String SRDate, String SRNo, int warehouseid)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        System.Xml.XmlNode xmlNodeRoot;
        System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();

        if (!IsPasswordValid(Password))
            return myDs;

        if (UserID == string.Empty)
            return myDs;

        try
        {
            myConn.Open();

            myCmd = new SqlCommand("WMS_rptStockRelease", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@Courier", Courier);
            myCmd.Parameters.Add("@SRDate", SRDate);
            myCmd.Parameters.Add("@Batchno", SRNo);
            myCmd.Parameters.Add("@WarehouseID", warehouseid);

            var myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;
            myDataAdapter.Fill(myDs);

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "Ws_GetStockRelease", "Internal WS Err Msg - Ws_GetStockRelease : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet ws_IndiaSearch(String Password, String UserID, System.Xml.XmlDocument SearchDetail)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        System.Xml.XmlNode xmlNodeRoot;
        System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();

        if (!IsPasswordValid(Password))
            return myDs;

        if (UserID == string.Empty)
            return myDs;

        try
        {
            myConn.Open();

            SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            myCmd = new SqlCommand("WMS_IndiaSearch", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;
            myCmd.Parameters.Add("@ShipList", SearchDetail.InnerXml);

            var myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 6000;
            myDataAdapter.Fill(myDs, "0");

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "ws_IndiaSearch", "Internal WS Err Msg - ws_IndiaSearch : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public string WS_RepOfficePickAmend_Update(String Password, String UserID, DataSet UpdateDetail, String Type)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        int returncode;
        String SQL;

        if (!IsPasswordValid(Password))
            return "100";

        if (UserID == "")
            return "101";

        try
        {
            var DBName = QI.Globals.GetDBName(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            var Query = new System.Text.StringBuilder();
            Query.Append("SELECT a.ProdCode, a.Quantity, a.FromInventory , a.Shipno , RSID")
                .Append(" FROM shipdetail a with(nolock) INNER JOIN ")
                .Append(DBName).Append(".dbo.WMS_ROPDetails  b with(nolock) ON a.shipno = b.shipno")
                .Append(" WHERE isactive = 1 AND a.shipno = @ShipNo ");

            for (int i = 0; i < UpdateDetail.Tables[0].Rows.Count; i++)
            {
                myCmd.Parameters.Clear();
                SQL = Query.ToString();

                myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                myCmd.CommandType = CommandType.Text;
                myCmd.CommandText = SQL;

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet ds = new DataSet();
                myCmd.CommandTimeout = 3000;
                myDataAdapter.Fill(ds);

                //Release
                if (Type == "1")
                {
                    myCmd.CommandType = CommandType.Text;
                    myCmd.CommandText = "Update ShipDetail Set FromInventory = 1 Where shipno = @ShipNo";
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();

                    //insert shiplog (update status)
                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)  VALUES(@ShipNo, @StatusID, @TransDate , @UserID, @Remark)";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.Parameters.Add("@StatusID", 23);
                    myCmd.Parameters.Add("@TransDate", DateTime.Now);
                    myCmd.Parameters.Add("@UserID", UserID);
                    myCmd.Parameters.Add("@Remark", UpdateDetail.Tables[0].Rows[i]["Remark"]);
                    myCmd.ExecuteNonQuery();
                }
                else if (Type == "2")
                {
                    myCmd.CommandType = CommandType.Text;
                    myCmd.CommandText = "Update ShipDetail Set FromInventory = 1 Where shipno = @ShipNo";
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();

                    //insert shiplog (update status)
                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark) VALUES(@ShipNo, @StatusID, @TransDate , @UserID, @Remark)";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();

                    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.Parameters.Add("@StatusID", 102);
                    myCmd.Parameters.Add("@TransDate", DateTime.Now);
                    myCmd.Parameters.Add("@UserID", UserID);
                    myCmd.Parameters.Add("@Remark", UpdateDetail.Tables[0].Rows[i]["Remark"]);
                    myCmd.ExecuteNonQuery();


                    myCmd.CommandType = CommandType.Text;
                    myCmd.CommandText = "Update ShipDetail SET FromInventory = 1 Where shipno = @ShipNo";
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();
                }
                else if (Type == "3")
                {
                    //ReShip
                    //    'insert shiplog (update status)
                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark) VALUES(@ShipNo, @StatusID, @TransDate , @UserID, @Remark)";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();

                    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.Parameters.Add("@StatusID", 101);
                    myCmd.Parameters.Add("@TransDate", DateTime.Now);
                    myCmd.Parameters.Add("@UserID", UserID);
                    myCmd.Parameters.Add("@Remark", UpdateDetail.Tables[0].Rows[i]["Remark"]);
                    myCmd.ExecuteNonQuery();


                    myCmd.CommandText = "jsp_createReshipShipment";
                    myCmd.CommandType = CommandType.StoredProcedure;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();
                }


                //'Reship
                //If Type = 3 Then
                //    ' Reship()
                //    'insert shiplog (update status)
                //    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" & _
                //    " VALUES(@ShipNo, @StatusID, @TransDate , @UserID, @Remark)"
                //    myCmd.CommandText = SQL
                //    myCmd.CommandType = CommandType.Text
                //    myCmd.Parameters.Clear()


                //    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables(0).Rows(i).Item("ShipNo"))
                //    myCmd.Parameters.Add("@StatusID", 101)
                //    myCmd.Parameters.Add("@TransDate", Date.Now)
                //    myCmd.Parameters.Add("@UserID", userid)
                //    myCmd.Parameters.Add("@Remark", UpdateDetail.Tables(0).Rows(i).Item("Remark"))
                //    myCmd.ExecuteNonQuery()

                //    myCmd.CommandText = "jsp_createReshipShipment"
                //    myCmd.CommandType = CommandType.StoredProcedure
                //    myCmd.Parameters.Clear()
                //    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables(0).Rows(i).Item("ShipNo"))
                //    myCmd.ExecuteNonQuery()

                //End If
            }

            myTrans.Commit();
            return "111";
        }
        catch (Exception ex)
        {
            myTrans.Rollback();
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - RepOfficePickAmend_Update : " + ex.Message);
            return "101";
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public bool ws_Reserved(String Password, decimal ShipNo, int ReservedStatus, String UserID, int warehouseid)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        try
        {
            if (!IsPasswordValid(Password))
                return false;

            if (UserID == "")
                return false;

            if (CheckvalidWarehouse(warehouseid) == false)
                return false;

            myCmd.CommandType = CommandType.Text;
            myCmd.CommandText = "Update ShipDetail Set FromInventory = @FromInventory Where shipno = @ShipNo";
            myCmd.Parameters.Clear();
            myCmd.Parameters.Add("@FromInventory", ReservedStatus);
            myCmd.Parameters.Add("@ShipNo", ShipNo);
            myCmd.ExecuteNonQuery();

            myTrans.Commit();
            return true;
        }
        catch (Exception ex)
        {
            myTrans.Rollback();
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - ws_Reserved : " + ex.Message);
            return false;
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet ws_rptPreCall(String Password, String UserID, DateTime DateFrom, DateTime DateTo, int Type)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand myCmd;
        DataSet myDs = new DataSet();
        System.Xml.XmlNode xmlNodeRoot;
        System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();

        if (!IsPasswordValid(Password))
            return myDs;

        if (UserID == "")
            return myDs;

        try
        {
            myConn.Open();

            myCmd = new SqlCommand("wms_rptPrecall", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;
            myCmd.Parameters.Add("@DateFrom", DateFrom.ToString("yyyy/MM/dd"));
            myCmd.Parameters.Add("@DateTo", DateFrom.ToString("yyyy/MM/dd"));
            myCmd.Parameters.Add("@rptType", Type);

            myCmd.CommandTimeout = 6000;
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs, "0");
            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - ws_rptPreCall : " + ex.Message);
            return myDs;
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet WS_StarterKitLang(String Password, String UserID, System.Xml.XmlDocument SearchDetail)
    {
        String tmpstring;
        String input;
        SqlCommand myCmd;
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);


        try
        {
            if (!IsPasswordValid(Password))
                return myDs;

            if (UserID == "")
                return myDs;

            myConn.Open();
            SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            // Store Prod
            myCmd = new SqlCommand("wms_StarterKitLang", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;
            myCmd.Parameters.Add("@TCO", SearchDetail.InnerXml);

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs);

            myCmd.CommandTimeout = 3000;
            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - WS_StarterKitLang : " + ex.Message);
            return myDs;
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public String ws_Update_AutoEmailSendFlag(String Password, String UserID, int ID)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        if (!IsPasswordValid(Password))
            return "100";

        if (UserID == "")
            return "101";

        //change userid 
        UserID = "W_" + UserID;

        try
        {

            String SQL = "UPDATE AutoEmail_Send SET SendFlag = 0, UserID = @UserID  WHERE [ID] = @ID ";

            SqlCommand myCmd = new SqlCommand(SQL, myConn);

            myCmd.Parameters.Add("@UserID", SqlDbType.VarChar, 20);
            myCmd.Parameters["@UserID"].Value = UserID;

            myCmd.Parameters.Add("@ID", SqlDbType.Int);
            myCmd.Parameters["@ID"].Value = ID;

            myCmd.CommandType = CommandType.Text;
            myConn.Open();
            myCmd.ExecuteNonQuery();
            return "111";
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - ws_Update_AutoEmailSendFlag : " + ex.Message);
            return "110";
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public String ws_UpdateTimeStamp(String Password, String UserID, Decimal ShipNo)
    {
        if (!IsPasswordValid(Password))
            return "100";

        if (UserID == "")
            return "101";

        //change userid 
        UserID = "W_" + UserID;

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);

        try
        {
            String SQL = "UPDATE ShipHeader SET LastModified = GETDATE() WHERE ShipNo = @ShipNo";

            SqlCommand myCmd = new SqlCommand(SQL, myConn);
            myCmd.Parameters.Add("@ShipNo", SqlDbType.Int);
            myCmd.Parameters["@Shipno"].Value = ShipNo;

            myCmd.CommandType = CommandType.Text;
            myConn.Open();
            myCmd.ExecuteNonQuery();
            return "111";
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - ws_UpdateTimeStamp : " + ex.Message);
            return "110";
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public String wsAdvanceShipment(String Password, int WarehouseID, String UserID, String ShipType, int Year, int Week, String ProdCode, int Qty, String Remark)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            if (!IsPasswordValid(Password))
                return "100";

            if (CheckvalidWarehouse(WarehouseID) == false)
                return "101";

            if (UserID.Trim() == "")
                return "102";

            //-- Check the Ship Type --'
            if (ShipType.Trim() != "DIR" && ShipType.Trim() != "OTH" && ShipType.Trim() != "DIS" && ShipType.Trim() != "SIT")
                return "103";

            //String SQL = "UPDATE ShipHeader SET LastModified = GETDATE() WHERE ShipNo = @ShipNo";

            String TCO = string.Empty;
            String OrderNum = string.Empty;

            //-- Get dummy TCO and Order number --'
            GetDummyTCOrder(ref TCO, ref OrderNum);

            if (AddAdvShipment(TCO.ToUpper(), "0", ShipType, "", Week.ToString(), Year.ToString(), ProdCode, Qty, Remark, UserID, OrderNum, 1, WarehouseID.ToString()))
                return "111";
            else
                return "110";
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - ws_UpdateTimeStamp : " + ex.Message);
            return "110";
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsCancelShipment(String Password, String UserID, DataSet ShipCancelTable)
    {
        DataSet myDs = new DataSet();
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("ShipNo", typeof(String)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(String)));
        myDs.Tables.Add(Dt);

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();

        try
        {
            if (!IsPasswordValid(Password))
            {
                myTrans.Rollback();
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "100";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            if (UserID.Trim() == "")
            {
                myTrans.Rollback();
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "101";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            if (ShipCancelTable.Tables[0].Rows.Count > 100 || ShipCancelTable.Tables[0].Rows.Count == 0)
            {
                myTrans.Rollback();
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "104";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            foreach (DataRow row in ShipCancelTable.Tables[0].Rows)
            {
                //-- Check the shipno warehouse --'
                // If CheckShipNoWarehouse(CInt(row["ShipNo"]), UserID.Trim) = False Then
                if (CheckShipNoWarehouse(Convert.ToInt32(row["ShipNo"])) == false)
                {
                    myTrans.Rollback();
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "102";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }

                if (CheckShipCancelRec(Convert.ToInt32(row["ShipNo"])) == false)
                {
                    myTrans.Rollback();
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "103";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
            }

            if (myDs.Tables[0].Rows.Count > 0)
            {
                myTrans.Rollback();
                return myDs;
            }

            //-- Check duplicate number in the shipno list --'
            // -- Modified by Tim @ 2009/09/23 --'
            DataSet chkDupShipNo = CheckDuplicateShipNo(ShipCancelTable);
            if (chkDupShipNo.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow rowchk in chkDupShipNo.Tables[0].Rows)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "105";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
                return myDs;
            }

            UserID = "W_" + UserID;

            foreach (DataRow rowupdate in ShipCancelTable.Tables[0].Rows)
            {
                String returnString = string.Empty;
                UpdateStatus(Convert.ToDecimal(rowupdate["ShipNo"]), UserID, 101, rowupdate["Remark"].ToString(), ref returnString);

                //-- No Error, Update Success --'
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "111";
                myDs.Tables[0].Rows.Add(tmpRow);
            }

            myTrans.Commit();
            return myDs;
        }
        catch (Exception ex)
        {
            myTrans.Rollback();
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsCancelShipment: " + ex.Message);

            DataRow tmpRow = Dt.NewRow();
            tmpRow["ShipNo"] = "";
            tmpRow["ErrorCode"] = "110";
            myDs.Tables[0].Rows.Add(tmpRow);
            return myDs;
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public DataSet wsGetCourier(String Password, String CourierID)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        if (!IsPasswordValid(Password))
            return myDs;

        try
        {
            myConn.Open();

            myCmd = new SqlCommand("WMS_Courier", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;
            myCmd.Parameters.Add("@CourierID", CourierID.ToUpper());

            var myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;
            myDataAdapter.Fill(myDs, "0");

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "ws_IndiaSearch", "Internal WS Err Msg - wsGetCourier : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsGetCourierTemplate(String Password, String CourierID, String ProdCode, String Country, int WarehouseID)
    {
        var myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ToString());
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        if (CheckvalidWarehouse(WarehouseID) == false)
            return GetErrorDetailDataSet("Invalid warehouse");

        if (!IsPasswordValid(Password))
            return myDs;

        try
        {
            myConn.Open();

            myCmd = new SqlCommand("WMS_GetCourierTemplate", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;
            myCmd.Parameters.Add("@ProdCode", ProdCode);
            myCmd.Parameters.Add("@Country", Country);
            //change warehouse 
            //myCmd.Parameters.Add("@WarehouseID", WarehouseID)
            myCmd.Parameters.Add("@WarehouseID", WarehouseID);
            myCmd.Parameters.Add("@Courier", CourierID);

            var myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;
            myDataAdapter.Fill(myDs, "0");

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "wsGetCourierTemplate", "Internal WS Err Msg - wsGetCourierTemplate : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsGetProductChangeReport(String Password, String ProdCode, DateTime DayFr, DateTime DayTo, int WarehouseID)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        if (CheckvalidWarehouse(WarehouseID) == false)
            return myDs;

        if (!IsPasswordValid(Password))
            return myDs;

        try
        {
            myCmd = new SqlCommand("rpt_ProductChange_SAP", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@prod", ProdCode);
            myCmd.Parameters.Add("@Dayfr", DayFr);
            myCmd.Parameters.Add("@Dayto", DayTo);
            myCmd.Parameters.Add("@warehouseid", WarehouseID);

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;

            myDataAdapter.Fill(myDs);
            return myDs;

        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "wsGetProductChangeReport", "Internal WS Err Msg - wsGetProductChangeReport : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsGetReShipReport(String Password, String ProdCode, DateTime DayFr, DateTime DayTo, int WarehouseID)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        if (CheckvalidWarehouse(WarehouseID) == false)
            return myDs;

        if (!IsPasswordValid(Password))
            return myDs;

        try
        {
            myCmd = new SqlCommand("rpt_ReShip_SAP", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@prod", ProdCode);
            myCmd.Parameters.Add("@Dayfr", DayFr);
            myCmd.Parameters.Add("@Dayto", DayTo);
            myCmd.Parameters.Add("@warehouseid", WarehouseID);

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;

            myDataAdapter.Fill(myDs);
            return myDs;

        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "wsGetReShipReport", "Internal WS Err Msg - wsGetReShipReport : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsGetShipmentInfo(String Password, String ProdCode, String Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo,
        Decimal ShipNo, String IRID, String GroupStatus, int WarehouseID, String OrderNo)
    {
        var myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        var myCmd = new SqlCommand();
        var myDs = new DataSet();

        if (CheckvalidWarehouse(WarehouseID) == false)
            return myDs;

        if (!IsPasswordValid(Password))
            return myDs;

        try
        {
            if (!((YearFrom != 0 & YearTo != 0) | (YearFrom == 0 & YearTo == 0)) | !((WeekFrom != 0 & WeekTo != 0) | (WeekFrom == 0 & WeekTo == 0)))
            {
                return GetErrorDetailDataSet("Invalid Date Range");
            }


            if ((YearFrom > YearTo & YearFrom != 0 & YearTo != 0) | (YearFrom == YearTo & WeekFrom > WeekTo & YearFrom != 0 & YearTo != 0 & WeekFrom != 0 & WeekTo != 0))
            {
                return GetErrorDetailDataSet("Invalid Date Range");
            }

            myCmd = new SqlCommand("WMS_GetShipmentInfo", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@ProdCode", ProdCode);
            myCmd.Parameters.Add("@CountryCode", Country);
            myCmd.Parameters.Add("@StartYear", YearFrom);
            myCmd.Parameters.Add("@EndYear", YearTo);
            myCmd.Parameters.Add("@StartWeek", WeekFrom);
            myCmd.Parameters.Add("@EndWeek", WeekTo);
            myCmd.Parameters.Add("@ShipNo", ShipNo);
            myCmd.Parameters.Add("@TCO", IRID);
            myCmd.Parameters.Add("@GroupStatus", GroupStatus);
            //change warehouse
            // myCmd.Parameters.Add("@WarehouseID", WarehouseID)
            myCmd.Parameters.Add("@WarehouseID", WarehouseID);
            myCmd.Parameters.Add("@OrderNo", OrderNo);

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);


            myCmd.CommandTimeout = 3000;

            myDataAdapter.Fill(myDs);
            return myDs;

        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "wsGetShipmentInfo", "Internal WS Err Msg - wsGetShipmentInfo : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsGetShipmentInfo_bulk(String Password, int SearchType, DataSet SearchDetail, String GroupStatus, int WarehouseID)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand myCmd = default(SqlCommand);
        DataSet myDs = new DataSet();


        if (!IsPasswordValid(Password))
        {
            return myDs;
        }


        if (CheckvalidWarehouse(WarehouseID) == false)
        {
            return myDs;
        }

        //to convert the dataset to xml format
        System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();
        System.Xml.XmlNode XmlNodeParent = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "root", "");
        foreach (DataRow dr in SearchDetail.Tables[0].Rows)
        {
            System.Xml.XmlNode xmlNode = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "node", "");
            System.Xml.XmlAttribute xmlAttribute = XmlDoc.CreateAttribute("value");
            xmlAttribute.Value = dr["SearchValue"].ToString();

            xmlNode.Attributes.Append(xmlAttribute);
            XmlNodeParent.AppendChild(xmlNode);
        }
        XmlDoc.AppendChild(XmlNodeParent);

        try
        {
            myConn.Open();

            //for allow passing xml in
            SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            myCmd = new SqlCommand("WMS_GetShipmentInfoByXML", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@GroupStatus", GroupStatus);

            //change warehouse 
            // myCmd.Parameters.Add("@WarehouseID", WarehouseID)
            myCmd.Parameters.Add("@WarehouseID", WarehouseID);

            myCmd.Parameters.Add("@SearchType", SearchType);
            myCmd.Parameters.Add("@SearchDetail", XmlDoc.InnerXml);

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myCmd.CommandTimeout = 3000;
            myDataAdapter.Fill(myDs);

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "wsGetShipmentInfo", "Internal WS Err Msg - wsGetShipmentInfo_bulk : " + ex.Message);
            return GetErrorDetailDataSet(ex.Message);
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsHoldShipment(string Password, string UserID, DataSet ShipHoldTable)
    {

        SqlConnection myConnection = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        string SQL = null;
        string mySQL = null;
        SqlParameter myPara = default(SqlParameter);
        DataSet myShipNoDS = default(DataSet);
        SqlDataAdapter myDataAdapter = new SqlDataAdapter();
        SqlCommand myCommand = new SqlCommand();
        myCommand.Connection = myConnection;

        DataSet chkNoRecordDS = new DataSet();
        DataSet chkDS = new DataSet();

        // - Create ErrorCode Table - '
        DataSet myDs = new DataSet();
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        myDs.Tables.Add(Dt);

        myConnection.Open();

        try
        {
            // ---------------------------------------------------------
            // - Check Password - '
            if (!IsPasswordValid(Password))
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "0";
                tmpRow["ErrorCode"] = "100";
                myDs.Tables[0].Rows.Add(tmpRow);
                return myDs;
            }


            // - Check UserID - '
            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "0";
                tmpRow["ErrorCode"] = "101";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }


            // --------------------------------------------------------
            for (int ShipHoldTbCount = 0; ShipHoldTbCount <= ShipHoldTable.Tables[0].Rows.Count - 1; ShipHoldTbCount++)
            {
                int ShipNo = Convert.ToInt32(ShipHoldTable.Tables[0].Rows[ShipHoldTbCount]["ShipNo"]);
                string statusid = ShipHoldTable.Tables[0].Rows[ShipHoldTbCount]["StatusID"].ToString();

                // --------------------------------------------------------
                // - Check if Record(s) exists in Dataset ShipHoldTable - '
                if (ShipHoldTable.Tables.Count > 0)
                {
                    if (ShipHoldTable.Tables[0].Rows.Count > 0)
                    {
                        if (ShipHoldTable.Tables[0].Rows.Count > 100)
                        {
                            DataRow tmpRow = Dt.NewRow();
                            tmpRow["ShipNo"] = "0";
                            tmpRow["ErrorCode"] = "105";
                            myDs.Tables[0].Rows.Add(tmpRow);

                            return myDs;
                        }
                    }
                    else
                    {
                        DataRow tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = "0";
                        tmpRow["ErrorCode"] = "105";
                        myDs.Tables[0].Rows.Add(tmpRow);

                        return myDs;
                    }
                }


                // - No Record Found - '
                mySQL = "select * from Latestshiplog where statusid in (Select statusid from Shipstatus where statusid " + "in (select statusid from statusmapping where [Group] = 'Normal Outstanding')) and shipno = @ShipNo";

                myCommand = new SqlCommand(mySQL, myConnection);
                myCommand.CommandType = CommandType.Text;

                myPara = new SqlParameter("@ShipNo", SqlDbType.VarChar);
                myPara.Value = ShipHoldTable.Tables[0].Rows[ShipHoldTbCount]["ShipNo"];
                myCommand.Parameters.Add(myPara);

                myDataAdapter = new SqlDataAdapter(myCommand);
                chkNoRecordDS = new DataSet();
                myDataAdapter.Fill(chkNoRecordDS);

                bool chkNoRecordID = false;
                for (int ShipStatusCount = 0; ShipStatusCount <= chkNoRecordDS.Tables[0].Rows.Count - 1; ShipStatusCount++)
                {
                    //Dim statusid As String = ShipHoldTable.Tables[0].Rows(ShipHoldTbCount)["StatusID")

                    //If chkNoRecordDS.Tables(0).Rows(ShipStatusCount).Item("Shipno") <> 0 Then
                    //    chkNoRecordID = True
                    //    Exit For
                    //End If

                    if (Convert.ToInt32(chkNoRecordDS.Tables[0].Rows[ShipStatusCount]["Shipno"]) != 0)
                    {
                        chkNoRecordID = true;
                        break; // TODO: might not be correct. Was : Exit For
                    }
                }
                if (chkNoRecordID == false)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipNo;
                    tmpRow["ErrorCode"] = "103";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }


                // - Check Warehouse - '
                // If CheckShipNoWarehouse(ShipNo, UserID.Trim) = False Then
                if (CheckShipNoWarehouse(ShipNo) == false)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipNo;
                    tmpRow["ErrorCode"] = "102";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }


                // - Get Normal Outstanding (Checking for Invalid ShipStatus) - '
                SQL = "Select * from Shipstatus where statusid in (select statusid from statusmapping where [Group] = 'Held Shipments')";

                myCommand = new SqlCommand(SQL, myConnection);
                myCommand.CommandType = CommandType.Text;

                myDataAdapter = new SqlDataAdapter(myCommand);
                chkDS = new DataSet();
                myDataAdapter.Fill(chkDS);


                bool chkID = false;
                for (int ShipStatusCount = 0; ShipStatusCount <= chkDS.Tables[0].Rows.Count - 1; ShipStatusCount++)
                {
                    //Dim statusid As String = ShipHoldTable.Tables[0].Rows(ShipHoldTbCount)["StatusID")

                    if (statusid == chkDS.Tables[0].Rows[ShipStatusCount]["StatusID"].ToString())
                    {
                        chkID = true;
                        break; // TODO: might not be correct. Was : Exit For
                    }
                }
                if (chkID == false)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipNo;
                    tmpRow["ErrorCode"] = "102";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
            }
            if (myDs.Tables[0].Rows.Count > 0)
            {
                return myDs;
            }

            //' --------------------------------------------------------
            //' - Check if Record(s) exists in Dataset ShipHoldTable - '
            //If ShipHoldTable.Tables.Count > 0 Then
            //    If ShipHoldTable.Tables[0].Rows.Count > 0 Then
            //        If ShipHoldTable.Tables[0].Rows.Count > 100 Then
            //            Dim tmpRow As DataRow
            //            tmpRow = Dt.NewRow
            //            tmpRow["ShipNo"] = ""
            //            tmpRow["ErrorCode"] = "105"
            //            myDs.Tables[0].Rows.Add(tmpRow)

            //            Return myDs
            //            Exit Function
            //        End If
            //    Else
            //        Dim tmpRow As DataRow
            //        tmpRow = Dt.NewRow
            //        tmpRow["ShipNo"] = ""
            //        tmpRow["ErrorCode"] = "105"
            //        myDs.Tables[0].Rows.Add(tmpRow)

            //        Return myDs
            //        Exit Function
            //    End If
            //End If

            // ---------------------------------------------------------
            // - Check duplicate number in the shipno list - '

            // -- Modified by Tim @ 2009/09/23 --'
            DataSet chkDupShipNo = CheckDuplicateShipNo(ShipHoldTable);
            if (chkDupShipNo.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow rowchk in chkDupShipNo.Tables[0].Rows)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowchk["Shipno"];
                    tmpRow["ErrorCode"] = "106";
                    myDs.Tables[0].Rows.Add(tmpRow);

                }
                return myDs;
            }

            // ----------------------------------------------------------
            // - Update Hold - '

            for (int i = 0; i <= ShipHoldTable.Tables[0].Rows.Count - 1; i++)
            {
                int StatusID = Convert.ToInt32(ShipHoldTable.Tables[0].Rows[i]["StatusID"]);
                string getShipNo = ShipHoldTable.Tables[0].Rows[i]["ShipNo"].ToString();
                string Remark = ShipHoldTable.Tables[0].Rows[i]["Remark"].ToString();
                string returnString = null;

                UpdateStatus(Convert.ToDecimal(getShipNo), UserID, StatusID, Remark, ref returnString);
            }

            // ----------------------------------------------------------
            // - Add ShipLog - '
            for (int i = 0; i <= ShipHoldTable.Tables[0].Rows.Count - 1; i++)
            {
                int StatusID = Convert.ToInt32(ShipHoldTable.Tables[0].Rows[i]["StatusID"]);

                myCommand.CommandText = "jsp_addShipLog";
                myCommand.CommandType = CommandType.StoredProcedure;
                myCommand.Parameters.Clear();

                myPara = new SqlParameter("@ShipNo", SqlDbType.VarChar);
                myPara.Value = ShipHoldTable.Tables[0].Rows[i]["ShipNo"];
                myCommand.Parameters.Add(myPara);

                myPara = new SqlParameter("@StatusID", SqlDbType.Int);
                myPara.Value = StatusID;
                myCommand.Parameters.Add(myPara);

                myPara = new SqlParameter("@UserID", SqlDbType.VarChar);
                myPara.Value = UserID;
                myCommand.Parameters.Add(myPara);



            }

            // - Successful - '
            bool check = false;
            for (int errorCount = 0; errorCount <= ShipHoldTable.Tables[0].Rows.Count - 1; errorCount++)
            {
                int ErrorShipNo = Convert.ToInt32(ShipHoldTable.Tables[0].Rows[errorCount]["ShipNo"]);

                check = true;
            }

            if (check == true)
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = 0;
                tmpRow["ErrorCode"] = "108";
                myDs.Tables[0].Rows.Add(tmpRow);
            }

            //WMSShipment_Insert(ShipHoldTable, UserID, 5);

            return myDs;

            // ----------------------------------------------------------
        }
        catch (Exception ex)
        {
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsHoldShipment: " + ex.Message);

            // - Internal Error - '
            for (int errorCount = 0; errorCount <= ShipHoldTable.Tables[0].Rows.Count - 1; errorCount++)
            {
                int ErrorShipNo = Convert.ToInt32(ShipHoldTable.Tables[0].Rows[errorCount]["ShipNo"]);
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = ErrorShipNo;
                tmpRow["ErrorCode"] = "107";
                myDs.Tables[0].Rows.Add(tmpRow);
            }
            return myDs;

        }
        finally
        {
            myConnection.Close();
        }
    }

    [WebMethod()]
    public DataSet wsOutstandingbyWarehouse(string Password, int WarehouseID, string UserID, string Country, string Prodcode, string GroupStatus, int Year, int WeekFrom, int WeekTo)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            if (!IsPasswordValid(Password))
                return myDs;

            if (CheckvalidWarehouse(WarehouseID) == false)
                return myDs;

            SqlCommand myCmd = new SqlCommand("rpt_ShipmentInfo", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@warehouseid", WarehouseID);
            myCmd.Parameters.Add("@Country", (string.IsNullOrEmpty(Country) ? "%" : Country));
            myCmd.Parameters.Add("@Prodcode", (string.IsNullOrEmpty(Prodcode) ? "%" : Prodcode));
            myCmd.Parameters.Add("@Status", GroupStatus);
            myCmd.Parameters.Add("@Year", Year);
            myCmd.Parameters.Add("@FromWeek", WeekFrom);
            myCmd.Parameters.Add("@ToWeek", WeekTo);

            myCmd.CommandTimeout = 6000;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs, "0");
            return myDs;

        }
        catch (Exception ex)
        {
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsOutstandingbyWarehouse: " + ex.Message);
            return myDs;
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public DataSet wsOutstandingPickUp_Report(string Password, int WarehouseID, string UserID, string IRID, int Year, int WeekFr, int WeekTo)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            if (!IsPasswordValid(Password))
                return myDs;

            if (CheckvalidWarehouse(WarehouseID) == false)
                return myDs;

            if (string.IsNullOrEmpty(UserID.Trim()))
                return myDs;

            myDs = GetRepOffice_OutstandingPickUpReport(IRID.Trim(), UserID.Trim(), Year, WeekFr, WeekTo, WarehouseID);
            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsOutstandingPickUp_Report: " + ex.Message);
            return null;
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public DataSet wsReleaseHoldShipment(string Password, string UserID, DataSet ShipReleaseTable)
    {
        DataSet myDs = new DataSet();
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        myDs.Tables.Add(Dt);

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlTransaction myTrans = default(SqlTransaction);
        myConn.Open();

        try
        {
            myTrans = myConn.BeginTransaction();

            //-- Check Password --'
            if (!IsPasswordValid(Password))
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "0";
                tmpRow["ErrorCode"] = "100";
                myDs.Tables[0].Rows.Add(tmpRow);
                return myDs;
            }

            //-- Check User id --'
            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "0";
                tmpRow["ErrorCode"] = "101";
                myDs.Tables[0].Rows.Add(tmpRow);
                return myDs;
            }

            //-- Check invalid ShipOutDetail --'
            if (ShipReleaseTable.Tables[0].Rows.Count > 100 | ShipReleaseTable.Tables[0].Rows.Count == 0)
            {
                myTrans.Rollback();

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "0";
                tmpRow["ErrorCode"] = "104";
                myDs.Tables[0].Rows.Add(tmpRow);
                return myDs;
            }

            //-- Loop through the shipno dateset for checking record exist and valid warehouse--'		
            foreach (DataRow row in ShipReleaseTable.Tables[0].Rows)
            {
                //-- Check the shipno warehouse --'
                // If CheckShipNoWarehouse(CInt(row["ShipNo"]), UserID.Trim) = False Then
                if (CheckShipNoWarehouse(Convert.ToInt32(row["ShipNo"])) == false)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "102";
                    myDs.Tables[0].Rows.Add(tmpRow);
                    return myDs;
                }
                //-- Check hold record --'
                if (CheckShipHoldRec(Convert.ToInt32(row["ShipNo"])) == false)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "103";
                    myDs.Tables[0].Rows.Add(tmpRow);
                    return myDs;
                }
            }
            if (myDs.Tables[0].Rows.Count > 0)
            {
                myTrans.Rollback();
                return myDs;
            }

            //-- Check duplicate number in the shipno list --'
            // -- Modified by Tim @ 2009/09/23 --'
            DataSet chkDupShipNo = CheckDuplicateShipNo(ShipReleaseTable);
            if (chkDupShipNo.Tables[0].Rows.Count > 0)
            {

                foreach (DataRow rowchk in chkDupShipNo.Tables[0].Rows)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowchk["ShipNo"];
                    tmpRow["ErrorCode"] = "105";
                    myDs.Tables[0].Rows.Add(tmpRow);


                }
                return myDs;
            }

            UserID = "W_" + UserID;

            foreach (DataRow rowupdate in ShipReleaseTable.Tables[0].Rows)
            {
                string chkStr = null;
                if (UpdateStatus(Convert.ToDecimal(rowupdate["ShipNo"]), UserID, 23, (string)rowupdate["Remark"], ref chkStr) == false)
                {
                    //-- Update Error --'
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowupdate["ShipNo"];
                    tmpRow["ErrorCode"] = "100";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
                else
                {
                    //-- No Error, Update Success --'
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowupdate["ShipNo"];
                    tmpRow["ErrorCode"] = "111";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
            }

            //WMSShipment_Insert(ShipReleaseTable, UserID, 6);

            myTrans.Commit();
            return myDs;
        }
        catch (Exception ex)
        {
            myTrans.Rollback();
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsReleaseHoldShipment: " + ex.Message);
            //-- Exception Error --'

            DataRow tmpRow = Dt.NewRow();
            tmpRow["ShipNo"] = "";
            tmpRow["ErrorCode"] = "110";
            myDs.Tables[0].Rows.Add(tmpRow);
            return myDs;

            //
            //DataRow tmpRow = Dt.NewRow();
            //tmpRow["ShipNo"] = "";
            //tmpRow["ErrorCode"] = "110";
            //myDs.Tables[0].Rows.Add(tmpRow);
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public DataSet wsReplaceShipment(string Password, string UserID, DataSet ShipReplaceTable)
    {
        DataSet myDs = new DataSet();
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        myDs.Tables.Add(Dt);

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlTransaction myTrans = default(SqlTransaction);
        myConn.Open();

        try
        {
            myTrans = myConn.BeginTransaction();

            //-- Check Password --'
            if (!IsPasswordValid(Password))
            {
                myTrans.Rollback();
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "100";
                myDs.Tables[0].Rows.Add(tmpRow);
                return myDs;
            }

            //-- Check User id --'
            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                myTrans.Rollback();

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "101";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            //-- Check invalid ShipOutDetail --'
            if (ShipReplaceTable.Tables[0].Rows.Count > 100 | ShipReplaceTable.Tables[0].Rows.Count == 0)
            {
                myTrans.Rollback();

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "104";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            //-- Loop through the shipno dateset for checking record exist and valid TC Type--'
            //DataRow row = ShipReplaceTable.Tables[0].Rows[0];
            foreach (DataRow row in ShipReplaceTable.Tables[0].Rows)
            {
                //-- Check the shipno warehouse --'
                // If CheckShipNoWarehouse(CInt(row["ShipNo"]), UserID.Trim) = False Then
                if (CheckShipNoWarehouse(Convert.ToInt32(row["ShipNo"])) == false)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "102";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }

                //-- Check lost record --'
                if (CheckShipLostRec(Convert.ToInt32(row["ShipNo"])) == false)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "103";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
            }
            if (myDs.Tables[0].Rows.Count > 0)
            {
                myTrans.Rollback();
                return myDs;
            }

            //-- Check duplicate number in the shipno list --'
            // -- Modified by Tim @ 2009/09/23 --'
            DataSet chkDupShipNo = CheckDuplicateShipNo(ShipReplaceTable);
            if (chkDupShipNo.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow rowchk in chkDupShipNo.Tables[0].Rows)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowchk["Shipno"];
                    tmpRow["ErrorCode"] = "105";
                    myDs.Tables[0].Rows.Add(tmpRow);

                }
                return myDs;
            }


            UserID = "W_" + UserID;

            foreach (DataRow rowupdate in ShipReplaceTable.Tables[0].Rows)
            {
                decimal newShipNo = default(decimal);
                newShipNo = Reship(Convert.ToDecimal(rowupdate["ShipNo"]), UserID, rowupdate["Remark"] + " - Replace");

                //-- No Error, Update Success --'

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = newShipNo.ToString();
                tmpRow["ErrorCode"] = "111";
                myDs.Tables[0].Rows.Add(tmpRow);
            }

            myTrans.Commit();
            return myDs;
        }
        catch (Exception ex)
        {
            myTrans.Rollback();
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsReplaceShipment: " + ex.Message);
            //-- Exception Error --'

            DataRow tmpRow = Dt.NewRow();
            tmpRow["ShipNo"] = "";
            tmpRow["ErrorCode"] = "110";
            myDs.Tables[0].Rows.Add(tmpRow);
            return myDs;

        }
        finally
        {
            myConn.Close();
        }
    }

    public DataSet wsReplaceShipmentWithTrans(string Password, string UserID, DataSet ShipReplaceTable,SqlConnection conn, SqlTransaction trans)
    {
        DataSet myDs = new DataSet();
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        myDs.Tables.Add(Dt);

        try
        {
            //-- Check Password --'
            if (!IsPasswordValid(Password))
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "100";
                myDs.Tables[0].Rows.Add(tmpRow);
                return myDs;
            }

            //-- Check User id --'
            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "101";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            //-- Check invalid ShipOutDetail --'
            if (ShipReplaceTable.Tables[0].Rows.Count > 100 | ShipReplaceTable.Tables[0].Rows.Count == 0)
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "104";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            //-- Loop through the shipno dateset for checking record exist and valid TC Type--'
            //DataRow row = ShipReplaceTable.Tables[0].Rows[0];
            foreach (DataRow row in ShipReplaceTable.Tables[0].Rows)
            {
                //-- Check the shipno warehouse --'
                // If CheckShipNoWarehouse(CInt(row["ShipNo"]), UserID.Trim) = False Then
                if (CheckShipNoWarehouse(Convert.ToInt32(row["ShipNo"])) == false)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "102";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }

                //-- Check lost record --'
                if (CheckShipLostRec(Convert.ToInt32(row["ShipNo"])) == false)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "103";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
            }
            if (myDs.Tables[0].Rows.Count > 0)
            {
                return myDs;
            }

            //-- Check duplicate number in the shipno list --'
            // -- Modified by Tim @ 2009/09/23 --'
            DataSet chkDupShipNo = CheckDuplicateShipNo(ShipReplaceTable);
            if (chkDupShipNo.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow rowchk in chkDupShipNo.Tables[0].Rows)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowchk["Shipno"];
                    tmpRow["ErrorCode"] = "105";
                    myDs.Tables[0].Rows.Add(tmpRow);

                }
                return myDs;
            }


            UserID = "W_" + UserID;

            foreach (DataRow rowupdate in ShipReplaceTable.Tables[0].Rows)
            {
                decimal newShipNo = default(decimal);
                newShipNo = ReshipWithTran(Convert.ToDecimal(rowupdate["ShipNo"]), UserID, rowupdate["Remark"] + " - Replace",conn,trans);

                //-- No Error, Update Success --'

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = newShipNo.ToString();
                tmpRow["ErrorCode"] = "111";
                myDs.Tables[0].Rows.Add(tmpRow);
            }

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsReplaceShipment: " + ex.Message);
            //-- Exception Error --'

            DataRow tmpRow = Dt.NewRow();
            tmpRow["ShipNo"] = "";
            tmpRow["ErrorCode"] = "110";
            myDs.Tables[0].Rows.Add(tmpRow);
            return myDs;
        }
    }

    [WebMethod()]
    public DataSet wsRepOffice_Update(string Password, int WarehouseID, string UserID, DataSet ShipRepTable, string Remark, string AWB, string Type)
    {
        // 0 - shipped , 1 - Pick up 
        DataSet myDs = new DataSet();
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        myDs.Tables.Add(Dt);

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            //-- Check Password --'
            if (!IsPasswordValid(Password))
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "100";
                myDs.Tables[0].Rows.Add(tmpRow);
                return myDs;
            }

            //-- Check Warehouse --'
            if (CheckvalidWarehouse(WarehouseID) == false)
            {
                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "101";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            //check awb is empty or not 

            if (Type == "0")
            {
                if (string.IsNullOrEmpty(AWB))
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "106";
                    myDs.Tables[0].Rows.Add(tmpRow);

                    return myDs;
                }
            }

            //-- Check User id --'
            //If checkUserWH(UserID.Trim) = False Then
            if (string.IsNullOrEmpty(UserID))
            {

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "102";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            //-- Loop through the shipno dateset for checking record exist and valid TC Type--'
            foreach (DataRow row in ShipRepTable.Tables[0].Rows)
            {
                //-- Check the shipment record --'
                int chkShipRec = CheckShipRec(WarehouseID, Convert.ToInt32(row["ShipNo"]));
                if (chkShipRec == 0)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "103";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
                //-- Check the valid TC Type --'
                var chkTCType = CheckValidTCType(Convert.ToInt32(row["ShipNo"]));
                if (chkTCType == "9")
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "104";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
            }

            if (myDs.Tables[0].Rows.Count > 0)
            {
                return myDs;
            }

            UserID = "W_" + UserID;
            //-- Check stock and update --'

            string chkupdate = AddRepOfficePickUpUpdate(ShipRepTable, UserID, Remark, Type, AWB);

            if (!string.IsNullOrEmpty(chkupdate))
            {

                foreach (DataRow rowinsert in ShipRepTable.Tables[0].Rows)
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowinsert["ShipNo"];
                    tmpRow["ErrorCode"] = "105";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
                return myDs;
            }
            else
            {
                //-- No Error, Update Success --'

                foreach (DataRow rowinsert in ShipRepTable.Tables[0].Rows)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowinsert["ShipNo"];
                    tmpRow["ErrorCode"] = "111";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
            }

            return myDs;


        }
        catch (Exception ex)
        {
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsRepOffice_Update: " + ex.Message);
            //-- Exception Error --'

            foreach (DataRow rowinsert in ShipRepTable.Tables[0].Rows)
            {

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = rowinsert["ShipNo"];
                tmpRow["ErrorCode"] = "110";
                myDs.Tables[0].Rows.Add(tmpRow);
            }
            return myDs;

        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public int wsReship(string Password, decimal ShipNo, string Prodcode, string Remark, int warehouseid, string UserID)
    {

        //Return new shipment number  successful
        //1 fail
        //error
        //100 Invalid password
        //101 Invalid ShipNo
        //102 Invalid status
        //103 Different Prodcode
        //104 Invalid warehouse


        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTransaction = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTransaction;

        //change warehouse 
        //  warehouseid = 1
        if (CheckvalidWarehouse(warehouseid) == false)
        {
            return 1;
        }

        if (!IsPasswordValid(Password))
        {
            return 100;
        }

        if (string.IsNullOrEmpty(UserID.Trim()))
        {
            return 1;
        }

        //change userid on 2009.02.02
        UserID = "W_" + UserID;

        try
        {
            string SQL = null;
            DataSet myDs = new DataSet();
            SQL = "SELECT Latestshiplog.Shipno , Statusid , Prodcode , warehouseid , Quantity , FromInventory from Latestshiplog with(nolock) " + " INNER JOIN ShipDetail with(nolock) ON Latestshiplog.ShipNo = ShipDetail.ShipNo" + " INNER JOIN ShipHeader with(nolock) ON Latestshiplog.ShipNo = ShipHeader.ShipNo" + " WHERE Latestshiplog.ShipNo = @ShipNo";

            myCmd.Parameters.Add("@ShipNo", ShipNo);
            myCmd.CommandText = SQL;
            myCmd.CommandType = CommandType.Text;
            myCmd.ExecuteNonQuery();

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs);

            if (myDs.Tables[0].Rows.Count == 0)
            {
                //check shipno
                return 101;
            }
            else
            {
                //check shipment status
                if (Convert.ToInt32(myDs.Tables[0].Rows[0]["StatusID"]) != 102)
                {
                    return 102;
                }

                //check prodcode
                //if (String.Trim(myDs.Tables[0].Rows[0]["ProdCode"]) != Prodcode)
                if (myDs.Tables[0].Rows[0]["ProdCode"].ToString().Trim() != Prodcode)
                {
                    return 103;
                }

                //check warehouse 
                if (Convert.ToInt32(myDs.Tables[0].Rows[0]["WarehouseID"]) != warehouseid)
                {
                    return 104;
                }

                decimal NewShipno = default(decimal);
                NewShipno = Reship(ShipNo, UserID, Remark);

                myTransaction.Commit();

                return NewShipno == 0 ? 1 : Convert.ToInt32(NewShipno);
                //if (NewShipno == 0)
                //{
                //    return 1;
                //}
                //else
                //{
                //    return NewShipno;
                //}                
            }

        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - wsShipReShip : " + ex.Message);


            if (myConn.State == ConnectionState.Open)
            {
                myTransaction.Rollback();
            }

            return 1;
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    //[WebMethod()]
    public int wsReshipWithTran(string Password, decimal ShipNo, string Prodcode, string Remark, int warehouseid, string UserID,SqlConnection InvConn,SqlTransaction InvTran)
    {

        //Return new shipment number  successful
        //1 fail
        //error
        //100 Invalid password
        //101 Invalid ShipNo
        //102 Invalid status
        //103 Different Prodcode
        //104 Invalid warehouse


        SqlConnection myConn = InvConn;
        //myConn.Open();
        SqlTransaction myTransaction = InvTran;
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = InvConn;
        myCmd.Transaction = myTransaction;

        //change warehouse 
        //  warehouseid = 1
        if (CheckvalidWarehouse(warehouseid) == false)
        {
            return 1;
        }

        if (!IsPasswordValid(Password))
        {
            return 100;
        }

        if (string.IsNullOrEmpty(UserID.Trim()))
        {
            return 1;
        }

        //change userid on 2009.02.02
        UserID = "W_" + UserID;

        try
        {
            string SQL = null;
            DataSet myDs = new DataSet();
            SQL = "SELECT Latestshiplog.Shipno , Statusid , Prodcode , warehouseid , Quantity , FromInventory from Latestshiplog with(nolock) " + " INNER JOIN ShipDetail with(nolock) ON Latestshiplog.ShipNo = ShipDetail.ShipNo" + " INNER JOIN ShipHeader with(nolock) ON Latestshiplog.ShipNo = ShipHeader.ShipNo" + " WHERE Latestshiplog.ShipNo = @ShipNo";

            myCmd.Parameters.Add("@ShipNo", ShipNo);
            myCmd.CommandText = SQL;
            myCmd.CommandType = CommandType.Text;
            myCmd.ExecuteNonQuery();

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs);

            if (myDs.Tables[0].Rows.Count == 0)
            {
                //check shipno
                return 101;
            }
            else
            {
                //check shipment status
                if (Convert.ToInt32(myDs.Tables[0].Rows[0]["StatusID"]) != 102)
                {
                    return 102;
                }

                //check prodcode
                //if (String.Trim(myDs.Tables[0].Rows[0]["ProdCode"]) != Prodcode)
                if (myDs.Tables[0].Rows[0]["ProdCode"].ToString().Trim() != Prodcode)
                {
                    return 103;
                }

                //check warehouse 
                if (Convert.ToInt32(myDs.Tables[0].Rows[0]["WarehouseID"]) != warehouseid)
                {
                    return 104;
                }

                decimal NewShipno = default(decimal);
                NewShipno = ReshipWithTran(ShipNo, UserID, Remark,myConn,myTransaction);

                return NewShipno == 0 ? 1 : Convert.ToInt32(NewShipno);
                //if (NewShipno == 0)
                //{
                //    return 1;
                //}
                //else
                //{
                //    return NewShipno;
                //}                
            }

        }
        catch (Exception ex)
        {
            throw ex;
            //AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - wsShipReShip : " + ex.Message);


            //if (myConn.State == ConnectionState.Open)
            //{
            //    throw ex;
            //}

            //return 1;
        }
        //finally
        //{
        //    myConn.Close();
        //    myConn.Dispose();
        //}
    }

    [WebMethod()]
    public DataSet wsShipmentCheckStatus(string Password, int WarehouseID, string UserID, int RptType, int ChkType, int Status, DataSet SearchDetail)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            if (!IsPasswordValid(Password))
                return myDs;

            if (CheckvalidWarehouse(WarehouseID) == false)
                return myDs;

            SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            //to convert the dataset to xml format
            System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();
            System.Xml.XmlNode xmlNodeRoot = default(System.Xml.XmlNode);
            XmlDoc.AppendChild(XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
            xmlNodeRoot = XmlDoc.FirstChild;

            if (ChkType == 1)
            {

                foreach (DataRow dr in SearchDetail.Tables[0].Rows)
                {
                    System.Xml.XmlNode xmlNewNode = default(System.Xml.XmlNode);
                    xmlNewNode = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "IR", "");
                    xmlNewNode.InnerText = dr["IRID"].ToString();
                    xmlNodeRoot.AppendChild(xmlNewNode);
                }
            }
            else if (ChkType == 2)
            {

                foreach (DataRow dr in SearchDetail.Tables[0].Rows)
                {
                    System.Xml.XmlNode xmlNewNode = default(System.Xml.XmlNode);
                    xmlNewNode = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "ShipNo", "");
                    xmlNewNode.InnerText = dr["ShipNo"].ToString();
                    xmlNodeRoot.AppendChild(xmlNewNode);
                }
            }

            string StatusChk = GetShipmentCheckStatus(Status);

            SqlCommand myCmd = new SqlCommand("Inventory_ShipmentCheck", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@IRList", XmlDoc.InnerXml);
            myCmd.Parameters.Add("@Status", StatusChk);
            myCmd.Parameters.Add("@RptType", RptType);
            myCmd.Parameters.Add("@ChkType", ChkType);

            myCmd.CommandTimeout = 6000;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs, "0");
            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsShipmentCheckStatus: " + ex.Message);
            return null;
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public DataSet wsShipOut(string Password, string CourierID, int WarehouseID, string UserID, DataSet ShipOutDetail)
    {

        //error
        //100 Invalid password
        //101 Invalid ShipNo
        //102 Different Product Code
        //103 Invalid status
        //104 Different courier
        //105 Different warehouse
        //106 Invalid TCType
        //107 Invalid ShipOutDetail (empty or >100)
        //108 Duplicate ShipNo
        //109 Not enough stock
        //110 Error

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTransaction = default(SqlTransaction);
        SqlCommand myCmd = new SqlCommand();

        string Checkpt = null;

        //change warehouse 
        // WarehouseID = 1

        DataRow dr;
        DataSet myDs = new DataSet();
        DataTable myDt = new DataTable();
        myDt.Columns.Add("ShipNo");
        myDt.Columns.Add("ProdCode");
        myDt.Columns.Add("ErrorCode");

        if (CheckvalidWarehouse(WarehouseID) == false)
        {
            dr = myDt.NewRow();
            dr["ShipNo"] = 0;
            dr["ProdCode"] = "";
            dr["ErrorCode"] = 105;
            myDt.Rows.Add(dr);
            myDs.Tables.Add(myDt);
            return myDs;
        }

        if (!IsPasswordValid(Password))
        {
            Checkpt = "1";
            dr = myDt.NewRow();
            dr["ShipNo"] = 0;
            dr["ProdCode"] = "";
            dr["ErrorCode"] = 100;
            myDt.Rows.Add(dr);
            myDs.Tables.Add(myDt);
            return myDs;
        }

        if (string.IsNullOrEmpty(UserID.Trim()))
        {
            Checkpt = "2";
            dr = myDt.NewRow();
            dr["ShipNo"] = 0;
            dr["ProdCode"] = "";
            dr["ErrorCode"] = 110;
            myDt.Rows.Add(dr);
            myDs.Tables.Add(myDt);
            return myDs;
        }


        //change userid on 2009.02.02
        UserID = "W_" + UserID;

        //check if empty dataset or dataset have more than 100 records
        if (ShipOutDetail.Tables[0].Rows.Count == 0 | ShipOutDetail.Tables[0].Rows.Count > 100)
        {
            Checkpt = "3";
            dr = myDt.NewRow();
            dr["ShipNo"] = 0;
            dr["ProdCode"] = "";
            dr["ErrorCode"] = 107;
            myDt.Rows.Add(dr);
            myDs.Tables.Add(myDt);
            return myDs;
        }

        try
        {
            int i = 0;
            int x = 0;
            string SQL = null;
            int BatchNo = 0;

            string chkDate = null;
            //chkDate = String.Format(System.DateTime.Now, "yyyy/MM/dd");
            chkDate = System.DateTime.Now.ToString("yyyy/MM/dd");

            DataSet chkDs = default(DataSet);
            SqlDataAdapter myDataAdapter = default(SqlDataAdapter);

            myTransaction = myConn.BeginTransaction();
            myCmd.Connection = myConn;
            myCmd.Transaction = myTransaction;

            //get batchno
            SQL = "SELECT ISNULL(MAX(BatchNo), 0) AS BatchNo FROM WMS_Shipment with(nolock)" + " WHERE CONVERT(varchar(10), CreateDate, 111) = @chkDate" + " AND Type = 2";

            myCmd.CommandText = SQL;
            myCmd.CommandType = CommandType.Text;
            myCmd.Parameters.Clear();
            myCmd.Parameters.Add("@chkDate", chkDate);

            BatchNo = myCmd.ExecuteScalar() == DBNull.Value ? 0 : Convert.ToInt32(myCmd.ExecuteScalar()) + 1;
            //BatchNo = (Information.IsDBNull(myCmd.ExecuteScalar) ? 0 : myCmd.ExecuteScalar) + 1;                        
            Checkpt = "4";

            //  add to WMS_Shipment
            for (i = 0; i <= ShipOutDetail.Tables[0].Rows.Count - 1; i++)
            {
                myCmd.CommandText = "WMS_BulkShipAdd";
                myCmd.CommandType = CommandType.StoredProcedure;
                myCmd.Parameters.Clear();

                DataRow drw = ShipOutDetail.Tables[0].Rows[i];

                myCmd.Parameters.Add("@ShipNo", drw["ShipNo"]);
                myCmd.Parameters.Add("@ProdCode", drw["ProdCode"]);
                myCmd.Parameters.Add("@AWB", drw["AWB"]);
                myCmd.Parameters.Add("@CourierID", CourierID.ToUpper());
                myCmd.Parameters.Add("@WarehouseID", WarehouseID);
                myCmd.Parameters.Add("@BatchNo", BatchNo);
                myCmd.Parameters.Add("@UserID", UserID.ToUpper());
                myCmd.Parameters.Add("@Type", 2);

                myCmd.ExecuteNonQuery();

                Checkpt = "5";
            }

            myTransaction.Commit();
            myConn.Close();

            if (myConn.State == ConnectionState.Closed)
            {
                myConn.Open();
            }
            myTransaction = myConn.BeginTransaction();
            myCmd.Connection = myConn;
            myCmd.Transaction = myTransaction;

            //check duplicate shipno
            int chkDuplicate = 0;
            SQL = "SELECT ISNULL(Count(Total), 0) FROM (SELECT Count(*) AS Total" + " FROM WMS_Shipment with(nolock)" + " WHERE CONVERT(varchar(10), CreateDate, 111) = @chkDate" + " AND BatchNo = @BatchNo AND UpdateFlag = 0 AND Type = 2" + " GROUP BY ShipNo Having Count(*) > 1) AS a";

            myCmd.CommandText = SQL;
            myCmd.CommandType = CommandType.Text;
            myCmd.Parameters.Clear();
            myCmd.Parameters.Add("@chkDate", chkDate);
            myCmd.Parameters.Add("@BatchNo", BatchNo);
            chkDuplicate = Convert.ToInt32(myCmd.ExecuteScalar());

            Checkpt = "6";

            if (chkDuplicate != 0)
            {
                dr = myDt.NewRow();
                dr["ShipNo"] = 0;
                dr["ProdCode"] = "";
                dr["ErrorCode"] = 108;
                myDt.Rows.Add(dr);
                myDs.Tables.Add(myDt);
                return myDs;
                Checkpt = "7";
            }

            int flag = 0;
            ShipOutDetail.Tables[0].Columns.Add("FromInventory");
            ShipOutDetail.Tables[0].Columns.Add("Quantity");

            for (i = 0; i <= ShipOutDetail.Tables[0].Rows.Count - 1; i++)
            {
                SQL = "SELECT CourierID, StatusID, ProdCode, WarehouseID, FromInventory, Quantity" + " FROM AWB with(nolock)" + " INNER JOIN LatestShipLog with(nolock) ON AWB.ShipNo = LatestShipLog.ShipNo" + " INNER JOIN ShipDetail with(nolock) ON AWB.ShipNo = ShipDetail.ShipNo" + " INNER JOIN ShipHeader with(nolock) ON AWB.ShipNo = ShipHeader.ShipNo" + " WHERE AWB.ShipNo = @ShipNo";

                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", ShipOutDetail.Tables[0].Rows[i]["ShipNo"]);
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;

                chkDs = new DataSet();
                myDataAdapter = new SqlDataAdapter(myCmd);
                myDataAdapter.Fill(chkDs);

                Checkpt = "8";

                if (chkDs.Tables[0].Rows.Count == 0)
                {
                    //check shipno
                    Checkpt = "9";
                    dr = myDt.NewRow();
                    dr["ShipNo"] = ShipOutDetail.Tables[0].Rows[i]["ShipNo"];
                    dr["ProdCode"] = ShipOutDetail.Tables[0].Rows[i]["ProdCode"];
                    dr["ErrorCode"] = 101;
                    myDt.Rows.Add(dr);
                    flag = 1;


                }
                else
                {
                    //check if the same prodcode
                    if (chkDs.Tables[0].Rows[0]["ProdCode"].ToString() != ShipOutDetail.Tables[0].Rows[i]["ProdCode"].ToString())
                    {
                        Checkpt = "10";
                        dr = myDt.NewRow();
                        dr["ShipNo"] = ShipOutDetail.Tables[0].Rows[i]["ShipNo"];
                        dr["ProdCode"] = ShipOutDetail.Tables[0].Rows[i]["ProdCode"];
                        dr["ErrorCode"] = 102;
                        myDt.Rows.Add(dr);
                        flag = 1;

                    }

                    //check if packed status
                    if (Convert.ToInt32(chkDs.Tables[0].Rows[0]["StatusID"]) != 52)
                    {
                        Checkpt = "11";
                        dr = myDt.NewRow();
                        dr["ShipNo"] = ShipOutDetail.Tables[0].Rows[i]["ShipNo"];
                        dr["ProdCode"] = ShipOutDetail.Tables[0].Rows[i]["ProdCode"];
                        dr["ErrorCode"] = 103;
                        myDt.Rows.Add(dr);
                        flag = 1;

                    }

                    //check if the same courier
                    if (chkDs.Tables[0].Rows[0]["CourierID"].ToString() != CourierID.ToUpper())
                    {
                        Checkpt = "12";
                        dr = myDt.NewRow();
                        dr["ShipNo"] = ShipOutDetail.Tables[0].Rows[i]["ShipNo"];
                        dr["ProdCode"] = ShipOutDetail.Tables[0].Rows[i]["ProdCode"];
                        dr["ErrorCode"] = 104;
                        myDt.Rows.Add(dr);
                        flag = 1;

                    }

                    //check if the same courier
                    if (Convert.ToInt32(chkDs.Tables[0].Rows[0]["WarehouseID"]) != WarehouseID)
                    {
                        Checkpt = "13";
                        dr = myDt.NewRow();
                        dr["ShipNo"] = ShipOutDetail.Tables[0].Rows[i]["ShipNo"];
                        dr["ProdCode"] = ShipOutDetail.Tables[0].Rows[i]["ProdCode"];
                        dr["ErrorCode"] = 105;
                        myDt.Rows.Add(dr);
                        flag = 1;

                    }

                    //check if valid tctype
                    if (CheckValidTCType(Convert.ToInt32(ShipOutDetail.Tables[0].Rows[i]["ShipNo"])) == "9")
                    {
                        Checkpt = "14";
                        dr = myDt.NewRow();
                        dr["ShipNo"] = ShipOutDetail.Tables[0].Rows[i]["ShipNo"];
                        dr["ProdCode"] = ShipOutDetail.Tables[0].Rows[i]["ProdCode"];
                        dr["ErrorCode"] = 106;
                        myDt.Rows.Add(dr);
                        flag = 1;

                    }

                    ShipOutDetail.Tables[0].Rows[i]["FromInventory"] = chkDs.Tables[0].Rows[0]["FromInventory"];
                    ShipOutDetail.Tables[0].Rows[i]["Quantity"] = chkDs.Tables[0].Rows[0]["Quantity"];
                }
            }

            if (flag == 1)
            {
                myDs.Tables.Add(myDt);
            }

            if (myDt.Rows.Count == 0)
            {
                SQL = "SELECT ShipDetail.ProdCode, CASE WHEN FromInventory = 0 THEN 0 ELSE 1 END AS FromInventory," + " SUM(Quantity) AS Total FROM WMS_Shipment with(nolock)" + " INNER JOIN ShipDetail with(nolock) ON WMS_Shipment.ShipNo = ShipDetail.ShipNo" + " WHERE CONVERT(varchar(10), CreateDate, 111) = @chkDate" + " AND BatchNo = @BatchNo AND UpdateFlag = 0 AND Type = 2" + " GROUP BY ShipDetail.ProdCode, FromInventory";

                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@chkDate", chkDate);
                myCmd.Parameters.Add("@BatchNo", BatchNo);

                chkDs = new DataSet();
                myDataAdapter = new SqlDataAdapter(myCmd);
                myDataAdapter.Fill(chkDs);
                Checkpt = "15";
                //For x = 0 To chkDs.Tables[0].Rows.Count - 1
                //    'check if enough pending quantity
                //    If wsShip.CheckStockOut(chkDs.Tables[0].Rows(x)["ProdCode"), _
                //                            chkDs.Tables[0].Rows(x)["Total"), _
                //                            chkDs.Tables[0].Rows(x)["FromInventory"), WarehouseID) = 9 Then
                //        dr = myDt.NewRow()
                //        dr["ShipNo"] = 0
                //        dr["ProdCode"] = chkDs.Tables[0].Rows(x)["ProdCode")
                //        dr["ErrorCode"] = 109
                //        myDt.Rows.Add(dr)
                //        myDs.Tables.Add(myDt)
                //        Exit For
                //    End If
                //Next
                Checkpt = "16";
            }

            if (myDt.Rows.Count == 0)
            {
                string returnmsg = "";
                returnmsg = AddTransactionAWB(ShipOutDetail.Tables[0], UserID.ToUpper(), System.DateTime.Now, CourierID.ToUpper(), chkDate, BatchNo);

                if (!string.IsNullOrEmpty(returnmsg))
                {
                    Checkpt = "17";
                    dr = myDt.NewRow();
                    dr["ShipNo"] = 0;
                    dr["ProdCode"] = "";
                    dr["ErrorCode"] = 110;
                    myDt.Rows.Add(dr);
                    myDs.Tables.Add(myDt);
                }
                else
                {
                    Checkpt = "18";
                    dr = myDt.NewRow();
                    dr["ShipNo"] = 0;
                    dr["ProdCode"] = "";
                    dr["ErrorCode"] = 111;
                    myDt.Rows.Add(dr);
                    myDs.Tables.Add(myDt);
                }
            }

            myTransaction.Commit();
            return myDs;

        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - wsShipOut : " + ex.Message + "_" + Checkpt);

            if (myConn.State == ConnectionState.Open)
            {
                myTransaction.Rollback();
            }

            dr = myDt.NewRow();
            dr["ShipNo"] = 0;
            dr["ProdCode"] = "";
            dr["ErrorCode"] = 110;
            myDt.Rows.Add(dr);
            myDs.Tables.Add(myDt);
            return myDs;
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsShipPack(string Password, string CourierID, int warehouseid, string UserID, DataSet ShipPackTable)
    {

        //error
        //100 Invalid password
        //101 Invalid ShipNo
        //102 Different Product Code
        //103 Invalid status
        //104 Different courier
        //105 Different warehouse
        //106 Invalid TCType
        //107 Invalid ShipOutDetail (empty or >100)
        //108 Duplicate ShipNo
        //109 Not enough stock
        //110 Error


        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        CheckResult result = new CheckResult();
        int i = 0;
        DataSet returnData = default(DataSet);
        DataSet returnData1 = default(DataSet);
        DataSet returnData2 = default(DataSet);
        DataSet returnData3 = default(DataSet);

        bool chk = false;
        int Batchno = 0;




        DataSet Ds = new DataSet();
        DataSet rtnDs = new DataSet();

        DataTable Dt = new DataTable();



        try
        {

            //change warehouse 
            // warehouseid = 1



            if (CheckvalidWarehouse(warehouseid) == false)
            {
                returnData = CreateBulkTable(105);
                return returnData;
            }

            //check password
            if (!IsPasswordValid(Password))
            {
                returnData = CreateBulkTable(100);
                return returnData;
            }
            //check userid
            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                returnData = CreateBulkTable(110);
                return returnData;
            }

            //change userid on 2009.02.02
            UserID = "W_" + UserID;


            //check excess and empty record
            if (ShipPackTable.Tables[0].Rows.Count == 0 | ShipPackTable.Tables[0].Rows.Count > 101)
            {
                returnData = CreateBulkTable(107);
                return returnData;
            }

            //check courier 
            if (CheckBulkDuplicate(0, CourierID, "2") == true)
            {
                returnData = CreateBulkTable(104);
                return returnData;
            }


            //Insert record
            var bno = Batchno.ToString();
            if (BulkShipInsert(ShipPackTable, warehouseid.ToString(), ref bno, UserID.ToString(), "1") == true)
            {
                Batchno = Convert.ToInt32(bno);

                //check Duplicate record
                if (CheckBulkDuplicate(Convert.ToInt32(bno), CourierID, "1") == false)
                {
                    returnData = CreateBulkTable(108);
                    return returnData;
                }

                returnData1 = CheckBulkData(ShipPackTable, warehouseid.ToString());

                if (returnData1.Tables[0].Rows.Count > 0)
                {
                    //Error record
                    return returnData1;
                }
                else
                {
                    //IF OK check stock
                    returnData2 = BulkUpdateList(Batchno.ToString(), "1");

                    //'check if enough  quantity
                    //If QueryService.CheckBulkStock(returnData2.Tables[0].Rows[0]["ProdCode"), _
                    //                        returnData2.Tables[0].Rows[0]["Total"), _
                    //                    returnData2.Tables[0].Rows[0]["FromInventory"), warehouseid) = 9 Then
                    Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
                    Dt.Columns.Add(new DataColumn("Prodcode", typeof(string)));
                    Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));

                    rtnDs.Tables.Add(Dt);
                    //Commented CheckBulkStock by raymond chiu on 2010-03-11 
                    //For i = 0 To returnData2.Tables[0].Rows.Count - 1
                    //    If QueryService.CheckBulkStock(returnData2.Tables[0].Rows[i]["ProdCode"), _
                    //                    returnData2.Tables[0].Rows[i]["Total"), _
                    //                returnData2.Tables[0].Rows[i]["FromInventory"), warehouseid) = 9 Then
                    //        tmpRow = Dt.NewRow
                    //        tmpRow["ShipNo"] = 0
                    //        tmpRow["Prodcode") = returnData2.Tables[0].Rows[i]["Prodcode")
                    //        tmpRow["ErrorCode"] = "109"
                    //        rtnDs.Tables[0].Rows.Add(tmpRow)
                    //    End If
                    //Next


                    if (rtnDs.Tables[0].Rows.Count > 0)
                    {
                        return rtnDs;
                    }
                    else
                    {
                        // process update
                        returnData3 = BulkUpdateList(Batchno.ToString(), "2");

                        if ((AddBulkTrans(returnData3, UserID, CourierID, Batchno)) == "9")
                        {
                            returnData = CreateBulkTable(110);
                            return returnData;
                        }
                        else
                        {
                            returnData = CreateBulkTable(111);
                            return returnData;
                        }
                    }

                }

            }
            else
            {
                //Cannot insert in the table
                returnData = CreateBulkTable(110);
                return returnData;
            }

            myTrans.Commit();

        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - wsShipPack : " + ex.Message);


            returnData = CreateBulkTable(110);
            return returnData;

        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public string wsShipRemarkAmend(string Password, int WarehouseID, string UserID, DataSet ShipReturnTable)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlTransaction myTrans = default(SqlTransaction);
        myConn.Open();

        try
        {
            myTrans = myConn.BeginTransaction();

            //-- Check Password --'
            if (!IsPasswordValid(Password))
            {
                return "100";
            }

            if (CheckvalidWarehouse(WarehouseID) == false)
            {
                return "101";
            }

            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                return "102";
            }

            //to convert the dataset to xml format
            System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
            System.Xml.XmlNode xmlNodeRoot = default(System.Xml.XmlNode);

            xmlDoc.AppendChild(xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
            xmlNodeRoot = xmlDoc.FirstChild;

            foreach (DataRow dr in ShipReturnTable.Tables[0].Rows)
            {
                System.Xml.XmlNode xmlNewNode = default(System.Xml.XmlNode);
                xmlNewNode = xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");
                System.Xml.XmlAttribute xmlAttribute = default(System.Xml.XmlAttribute);
                xmlAttribute = xmlDoc.CreateAttribute("remark");
                xmlAttribute.Value = (String)dr["remark"];
                xmlNewNode.Attributes.Append(xmlAttribute);

                xmlNewNode.InnerText = dr["ShipNo"].ToString();
                xmlNodeRoot.AppendChild(xmlNewNode);

            }

            DataSet myErrorCheck = ShipmentAmendCheck(xmlDoc, WarehouseID);

            if (myErrorCheck.Tables[0].Rows.Count > 0)
            {
                return "103";
            }

            //-- Check invalid ShipDetail --'
            if (ShipReturnTable.Tables[0].Rows.Count > 100 | ShipReturnTable.Tables[0].Rows.Count == 0)
            {
                return "104";
            }

            //-- Check duplicate number in the shipno list --'
            DataSet chkDupShipNo = CheckDuplicateShipNo(ShipReturnTable);

            if (chkDupShipNo.Tables[0].Rows.Count > 0)
            {
                return "105";
            }

            UserID = "W_" + UserID;

            //-- Update Remarks --'
            DataSet chkupdate = ShipmentAmendUpdate(xmlDoc, UserID);
            if (chkupdate.Tables[0].Rows.Count > 0)
            {
                myTrans.Commit();
                return "111";
            }
            else
            {
                return "110";
            }
        }
        catch (Exception ex)
        {
            myTrans.Rollback();
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsShipRemarkAmend: " + ex.Message);
            //-- Exception Error --'
            return "110";
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public int wsShipReturn(string Password, decimal ShipNo, string Prodcode, string Remark, int warehouseid, string UserID)
    {

        //0 successful
        //1 fail
        //error
        //100 Invalid password
        //101 Invalid ShipNo
        //102 Invalid status
        //103 Different Prodcode
        //104 Invalid warehouse


        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTransaction = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTransaction;

        //change warehouse 
        //warehouseid = 1 
        if (CheckvalidWarehouse(warehouseid) == false)
        {
            return 1;
        }


        if (!IsPasswordValid(Password))
        {
            return 100;
        }

        if (string.IsNullOrEmpty(UserID.Trim()))
        {
            return 1;
        }

        //change userid on 2009.02.02
        UserID = "W_" + UserID;


        try
        {
            string SQL = null;
            DataSet myDs = new DataSet();
            SQL = "SELECT Latestshiplog.Shipno , Statusid , Prodcode , warehouseid , Quantity , FromInventory from Latestshiplog with(nolock) " + " INNER JOIN ShipDetail with(nolock) ON Latestshiplog.ShipNo = ShipDetail.ShipNo" + " INNER JOIN ShipHeader with(nolock) ON Latestshiplog.ShipNo = ShipHeader.ShipNo" + " WHERE Latestshiplog.ShipNo = @ShipNo";

            myCmd.Parameters.Add("@ShipNo", ShipNo);
            myCmd.CommandText = SQL;
            myCmd.CommandType = CommandType.Text;
            myCmd.ExecuteNonQuery();

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs);


            if (myDs.Tables[0].Rows.Count == 0)
            {
                //check shipno
                return 101;
            }
            else
            {
                //check shipment status
                var statusid = Convert.ToInt32(myDs.Tables[0].Rows[0]["StatusID"]);

                if (statusid != 50 && statusid != 53)
                {
                    return 102;
                }

                //check prodcode
                if (myDs.Tables[0].Rows[0]["ProdCode"].ToString() != Prodcode)
                {
                    return 103;
                }

                //check warehouse 
                if (Convert.ToInt32(myDs.Tables[0].Rows[0]["WarehouseID"]) != warehouseid)
                {
                    return 104;
                }

                string returnString = string.Empty;
                string stockRemarks = string.Empty;

                if (UpdateInventoryAndLog(ShipNo, UserID, 102, Remark, false, true, ref returnString, ref stockRemarks, ""))
                {
                    return 0;
                }
                else
                {
                    return 1;

                }

                myTransaction.Commit();

            }

        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - wsShipReturn : " + ex.Message);


            if (myConn.State == ConnectionState.Open)
            {
                myTransaction.Rollback();
            }

            return 1;
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsShipUnPack(string Password, int warehouseid, string UserID, DataSet ShipPackTable)
    {

        //error
        //100 Invalid password
        //101 Invalid ShipNo
        //102 Different Product Code
        //103 Invalid status
        //104 Different warehouse
        //105 Invalid ShipOutDetail (empty or >100)
        //106 Duplicate ShipNo

        //110 Error


        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;


        int i = 0;
        DataSet returnData = default(DataSet);

        bool chk = false;
        int Batchno = 0;




        DataSet Ds = new DataSet();
        DataSet rtnDs = new DataSet();
        DataSet checkdataset = default(DataSet);
        DataSet checkvaliddata = default(DataSet);

        DataTable Dt = new DataTable();


        try
        {
            //check warehouse
            if (CheckvalidWarehouse(warehouseid) == false)
            {
                returnData = CreateBulkTable(104);
                return returnData;
            }

            //check password
            if (!IsPasswordValid(Password))
            {
                returnData = CreateBulkTable(100);
                return returnData;
            }
            //check userid
            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                returnData = CreateBulkTable(110);
                return returnData;
            }

            //change userid on 2009.02.02
            UserID = "W_" + UserID;


            //check excess and empty record
            if (ShipPackTable.Tables[0].Rows.Count == 0 | ShipPackTable.Tables[0].Rows.Count > 101)
            {
                returnData = CreateBulkTable(105);
                return returnData;
            }

            //Default insert warehouse = 1 
            // warehouseid = 1
            //Insert Bulk unpack record
            //  If BulkShipInsert(ShipPackTable, warehouseid, Batchno, UserID, 3) = True Then
            var bno = Batchno.ToString();

            if (ShipInsert(ShipPackTable, 0, 0, ref bno, UserID, "", "3") == true)
            {
                if (CheckBulkUnpackDuplicate(Convert.ToInt32(bno), "3") == false)
                {
                    returnData = CreateBulkTable(106);
                    return returnData;
                }

                //  check warehouse , statusid , prodcode 
                checkvaliddata = CheckUnPackBulkData(BulkUpdateList(Batchno.ToString(), "3"));
                if (checkvaliddata.Tables[0].Rows.Count > 0)
                {
                    return checkvaliddata;
                }

                //Process update 
                if ((BulkUnpackAdd(BulkUpdateList(Batchno.ToString(), "3"), UserID, Batchno)) == "9")
                {
                    returnData = CreateBulkTable(110);
                    return returnData;
                }
                else
                {
                    returnData = CreateBulkTable(111);
                    return returnData;
                }
            }
            else
            {
                //Error Insert 
                returnData = CreateBulkTable(110);
                return returnData;
            }



            myTrans.Commit();

        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - wsShipunPack : " + ex.Message);


            returnData = CreateBulkTable(110);
            return returnData;

        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod()]
    public DataSet wsStockCard(string Password, int WarehouseID, string UserID, string SubProdcode, System.DateTime DateFrom, System.DateTime Dateto)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            if (!IsPasswordValid(Password))
            {
                return myDs;
            }

            if (CheckvalidWarehouse(WarehouseID) == false)
            {
                return myDs;
            }

            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                return myDs;
            }

            myDs = GetStockCard(SubProdcode, DateFrom, Dateto, WarehouseID.ToString());
            return myDs;

        }
        catch (Exception ex)
        {
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsStockCard: " + ex.Message);
            return null;
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public DataSet wsStockistPickUp_info(string Password, int WarehouseID, string UserID, string IRID)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            if (!IsPasswordValid(Password))
            {
                return myDs;
            }

            if (CheckvalidWarehouse(WarehouseID) == false)
            {
                return myDs;
            }


            //  If checkUserWH(UserID.Trim) = False Then
            if (string.IsNullOrEmpty(UserID))
            {
                return myDs;
            }

            if (string.IsNullOrEmpty(IRID.Trim()))
            {
                return myDs;
            }

            SqlCommand myCmd = new SqlCommand("WMS_RepOffPickUpSelect", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            SqlParameter myPara = default(SqlParameter);
            myPara = new SqlParameter("@TCO", SqlDbType.VarChar, 8);
            myPara.Value = IRID;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@warehouseid", SqlDbType.Int);
            myPara.Value = WarehouseID;
            myCmd.Parameters.Add(myPara);

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs, "0");

            return myDs;
        }
        catch (Exception ex)
        {
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsStockistPickUp_info: " + ex.Message);
            return null;
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public DataSet wsStockistPicUp_Update(string Password, string UserID, string Remark, DataSet ShipStockist, int StatusID, int warehouseid)
    {
        DataSet myDs = new DataSet();
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        myDs.Tables.Add(Dt);

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlTransaction myTrans = default(SqlTransaction);
        myConn.Open();

        try
        {
            myTrans = myConn.BeginTransaction();

            //-- Check Password --'
            if (!IsPasswordValid(Password))
            {

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "100";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            //'-- Check Warehouse --'
            //Dim dsWH As New DataSet
            //dsWH = wsShip.Chkstaffwarehouseid(UserID)
            //Dim Userwarehouseid As Integer = dsWH.Tables[0].Rows[0]["warehouseid")

            //If CheckvalidWarehouse(Userwarehouseid) = False Then
            //    Dim tmpRow As DataRow
            //    tmpRow = Dt.NewRow
            //    tmpRow["ShipNo"] = ""
            //    tmpRow["ErrorCode"] = "101"
            //    myDs.Tables[0].Rows.Add(tmpRow)
            //    Return myDs
            //    Exit Function
            //End If

            //-- Check User id --'
            //  If checkUserWH(UserID.Trim) = False Then
            if (string.IsNullOrEmpty(UserID))
            {

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "102";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }

            if (StatusID != 50 & StatusID != 53)
            {

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "103";
                myDs.Tables[0].Rows.Add(tmpRow);

                return myDs;
            }


            // -- Modified by Tim @ 2009/09/23 --'
            DataSet chkDupShipNo = CheckDuplicateShipNo(ShipStockist);
            if (chkDupShipNo.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow rowchk in chkDupShipNo.Tables[0].Rows)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowchk["Shipno"];
                    tmpRow["ErrorCode"] = "104";
                    myDs.Tables[0].Rows.Add(tmpRow);

                }
                return myDs;
            }



            //-- Loop through the shipno dateset for checking record exist and valid TC Type--'
            foreach (DataRow row in ShipStockist.Tables[0].Rows)
            {

                //-- Check the shipment record --'
                bool chkShipStock = CheckShipNormalOS(Convert.ToInt32(row["ShipNo"]));
                if (chkShipStock == false)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "105";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }


                //-- Check the shipno warehouse --'
                //   If CheckShipNoWarehouse(CInt(row["ShipNo"]), UserID.Trim) = False Then
                if (CheckShipNoWarehouse(Convert.ToInt32(row["ShipNo"])) == false)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "101";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }


                //-- check shipment vaildwarehouse 			
                DataSet ds = checkshipinfo(Convert.ToInt32(row["ShipNo"]));

                if (Convert.ToInt32(ds.Tables[0].Rows[0]["warehouseid"]) != warehouseid)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "101";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }

                //-- Check the valid TC Type --'
                var chkTCType = CheckValidTCType(Convert.ToInt32(row["ShipNo"]));
                if (chkTCType == "9")
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = row["ShipNo"];
                    tmpRow["ErrorCode"] = "106";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
            }
            if (myDs.Tables[0].Rows.Count > 0)
            {
                return myDs;
            }

            UserID = "W_" + UserID;
            //-- Check stock and update --'
            string chkupdate = AddRepOfficePickUpOrShippedUpdateByDataSet(ShipStockist, UserID, Remark, StatusID);
            if (!string.IsNullOrEmpty(chkupdate))
            {
                foreach (DataRow rowinsert in ShipStockist.Tables[0].Rows)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowinsert["ShipNo"];
                    tmpRow["ErrorCode"] = "107";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
                return myDs;

            }
            else
            {
                //-- No Error, Update Success --'			
                foreach (DataRow rowinsert in ShipStockist.Tables[0].Rows)
                {

                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowinsert["ShipNo"];
                    tmpRow["ErrorCode"] = "111";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
            }


            myTrans.Commit();

            return myDs;


        }
        catch (Exception ex)
        {
            myTrans.Rollback();
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsStockistPicUp_Update: " + ex.Message);
            //-- Exception Error --'
            foreach (DataRow rowinsert in ShipStockist.Tables[0].Rows)
            {

                DataRow tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = rowinsert["ShipNo"];
                tmpRow["ErrorCode"] = "110";
                myDs.Tables[0].Rows.Add(tmpRow);
            }
            return myDs;

        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod()]
    public DataSet wsTransferSalesOrder(string Password, string UserID, DataSet ShipPackTable, int Fromwarehouse, int Towarehouse, string remark)
    {


        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;


        int i = 0;
        DataSet returnData = default(DataSet);

        bool chk = false;
        int Batchno = 0;




        DataSet Ds = new DataSet();
        DataSet rtnDs = new DataSet();
        DataSet checkdataset = default(DataSet);
        DataSet checkvaliddata = default(DataSet);

        DataTable Dt = new DataTable();


        try
        {
            // check(Password)
            if (!IsPasswordValid(Password))
            {
                returnData = CreateBulkTable(100);
                return returnData;
            }
            //check userid
            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                returnData = CreateBulkTable(101);
                return returnData;
            }

            //'check excess and empty record
            if (ShipPackTable.Tables[0].Rows.Count == 0 | ShipPackTable.Tables[0].Rows.Count > 101)
            {
                returnData = CreateBulkTable(104);
                return returnData;
            }


            DataSet chkDupShipNo = CheckDuplicateShipNo(ShipPackTable);
            if (chkDupShipNo.Tables[0].Rows.Count > 0)
            {
                returnData = CreateBulkTable(105);
                return returnData;
            }


            //check towarehouse 
            //If Fromwarehouse <> 1 Then
            //    returnData = CreateBulkTable(106)
            //    Return returnData
            //    Exit Function

            //End If


            //  check warehouse , statusid  
            checkvaliddata = CheckUpdateWarehouseData(ShipPackTable, Fromwarehouse, Towarehouse);
            if (checkvaliddata.Tables[0].Rows.Count > 0)
            {
                return checkvaliddata;
            }

            //Process update 


            //'change userid on 2009.02.02
            UserID = "W_" + UserID;
            myTrans.Commit();

            if ((UpdateWarehouse(ShipPackTable, UserID, Towarehouse, remark)) == "9")
            {
                returnData = CreateBulkTable(110);
            }
            else
            {
                returnData = CreateBulkTable(111);

            }

            return returnData;
        }
        catch (Exception ex)
        {
            AddErrorLog(DateTime.Now.ToString("yyyyMMdd"), "", "WMSWebService", "Internal WS Err Msg - wsTransferSalesOrder: " + ex.Message);


            returnData = CreateBulkTable(110);
            return returnData;

        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    [WebMethod]
    public DataSet ShipmentAmendCheck(System.Xml.XmlDocument BulkShip, int warehouseid)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            SqlCommand myCmd = new SqlCommand("Inventory_ShipmentAmendCheck", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@ShipList", BulkShip.InnerXml);
            myCmd.Parameters.Add("@warehouseid", warehouseid);

            myCmd.CommandTimeout = 6000;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs, "0");
            return myDs;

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

    private int CheckShipRec(int WarehouseID, int Shipno)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            var DBName = QI.Globals.GetDBName(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            var Query = new System.Text.StringBuilder();
            Query.Append("SELECT Count(*) As Result FROM ").Append(DBName).Append(".dbo.WMS_ROPHeader a with(nolock) ")
                .Append("INNER JOIN ").Append(DBName).Append(".dbo.WMS_ROPDetails b with(nolock) ON a.RSID = b.RSID ")
                .Append("INNER JOIN Latestshiplog c with(nolock) ON b.shipno = c.shipno ")
                .Append("WHERE(statusid = 197 AND isactive = 1) AND warehouseid = @warehouseid AND b.shipno = @Shipno");
            SqlCommand myCmd = new SqlCommand(Query.ToString(), myConn);
            myCmd.CommandType = CommandType.Text;

            myCmd.Parameters.Add("@warehouseid", WarehouseID);
            myCmd.Parameters.Add("@Shipno", Shipno);

            SqlDataReader DBResult = default(SqlDataReader);
            int Result = 0;

            DBResult = myCmd.ExecuteReader(CommandBehavior.CloseConnection);
            DBResult.Read();
            Result = Convert.ToInt32(DBResult["Result"]);
            DBResult.Close();
            myCmd.Parameters.Clear();

            return Result;

        }
        catch (Exception ex)
        {
            AddErrorLog("", "", "WMSWebService", "Internal WS Err Msg - CheckShipRec: " + ex.Message);
            throw;
        }
        finally
        {
            myConn.Close();
        }
    }

    public string CheckValidTCType(int prmShipNo)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand myCmd;

        try
        {
            myCmd = new SqlCommand("jsp_CheckValidTCType", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Clear();
            myCmd.Parameters.Add("@ShipNo", prmShipNo);
            if (myConn.State == ConnectionState.Closed)
            {
                myConn.Open();
            }

            string MyResult = null;
            MyResult = (string)myCmd.ExecuteScalar();
            myConn.Close();
            return MyResult;

        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    public DataSet CheckBulkData(DataSet ShipPackTable, string warehouseid)
    {
        CheckResult result = new CheckResult();
        int i = 0;
        DataSet mydt = default(DataSet);

        DataSet Ds = new DataSet();
        DataSet rtnDs = new DataSet();
        DataTable Dt = new DataTable();

        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("Prodcode", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        DataRow tmpRow = default(DataRow);

        rtnDs.Tables.Add(Dt);

        for (i = 0; i <= ShipPackTable.Tables[0].Rows.Count - 1; i++)
        {
            var shipno = Convert.ToDecimal(ShipPackTable.Tables[0].Rows[i]["ShipNo"]);
            result = ChkBulkDetail(shipno);
            //result = ChkBulkDetail((decimal)ShipPackTable.Tables[0].Rows[i]["ShipNo"]);

            string ReturnStatus = result.ReturnStatus;


            if (string.IsNullOrEmpty(ReturnStatus))
            {
                tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = ShipPackTable.Tables[0].Rows[i]["ShipNo"];
                tmpRow["Prodcode"] = ShipPackTable.Tables[0].Rows[i]["Prodcode"];
                tmpRow["ErrorCode"] = "101";
                rtnDs.Tables[0].Rows.Add(tmpRow);
            }
            else
            {

                string ReturnProdCode = result.ReturnProdCode;

                //check if normal outstanding status
                int j = 0;
                bool chk = false;
                mydt = GetUserGroupStatus("Normal Outstanding");
                for (j = 0; j <= mydt.Tables[0].Rows.Count - 1; j++)
                {
                    if (ReturnStatus == mydt.Tables[0].Rows[j]["StatusID"].ToString())
                    {
                        chk = true;
                    }
                }
                if (chk == false)
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["Prodcode"] = ShipPackTable.Tables[0].Rows[i]["Prodcode"];
                    tmpRow["ErrorCode"] = "103";
                    rtnDs.Tables[0].Rows.Add(tmpRow);

                }


                //check if the same prodcode
                if (ReturnProdCode != ShipPackTable.Tables[0].Rows[i]["ProdCode"].ToString())
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["Prodcode"] = ShipPackTable.Tables[0].Rows[i]["Prodcode"];
                    tmpRow["ErrorCode"] = "102";
                    rtnDs.Tables[0].Rows.Add(tmpRow);

                }


                //'check if valid tctype
                if (CheckValidTCType(Convert.ToInt32(shipno)) == "9")
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["Prodcode"] = ShipPackTable.Tables[0].Rows[i]["Prodcode"];
                    tmpRow["ErrorCode"] = "106";
                    rtnDs.Tables[0].Rows.Add(tmpRow);

                }


                //check the warehouseid 
                DataSet ds1 = Checkwarehouseid(ShipPackTable.Tables[0].Rows[i]["ShipNo"].ToString());
                if (ds1.Tables[0].Rows[0]["warehouseid"].ToString() != warehouseid.ToString())
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["Prodcode"] = ShipPackTable.Tables[0].Rows[i]["Prodcode"];
                    tmpRow["ErrorCode"] = "105";
                    rtnDs.Tables[0].Rows.Add(tmpRow);

                }

            }

        }

        return rtnDs;

    }

    private bool BulkShipInsert(DataSet BulkShip, string warehouseid, ref string BatchNo, string UserID, string Type)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlCommand myCmd = new SqlCommand();
        SqlTransaction myTrans = myConn.BeginTransaction();
        int i = 0;
        string SQL = null;

        System.DateTime DateNow = DateTime.Now;

        //change userid on 2009.02.02
        // UserID = "W_" + UserID


        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        try
        {
            SQL = "SELECT MAX(Batchno) FROM WMS_Shipment with(Nolock)" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate3 and [Type] = Type ";
            myCmd.CommandText = SQL;
            myCmd.Parameters.Add("@NDate3", DateNow.ToString("yyyy/MM/dd"));
            myCmd.CommandType = CommandType.Text;
            BatchNo = myCmd.ExecuteScalar() == DBNull.Value ? "0" : (Convert.ToInt32(myCmd.ExecuteScalar()) + 1).ToString();
            myCmd.Parameters.Clear();


            for (i = 0; i <= BulkShip.Tables[0].Rows.Count - 1; i++)
            {
                myCmd.CommandText = "WMS_BulkShipAdd";
                myCmd.CommandType = CommandType.StoredProcedure;
                myCmd.Parameters.Add("@ShipNo", BulkShip.Tables[0].Rows[i]["ShipNo"]);
                myCmd.Parameters.Add("@ProdCode", BulkShip.Tables[0].Rows[i]["ProdCode"]);
                myCmd.Parameters.Add("@WarehouseID", warehouseid);
                myCmd.Parameters.Add("@BatchNo", BatchNo);
                myCmd.Parameters.Add("@UserID", UserID);
                myCmd.Parameters.Add("@Type", Type);
                myCmd.ExecuteNonQuery();
                myCmd.Parameters.Clear();
            }

            myTrans.Commit();
            return true;
        }
        catch (Exception ex)
        {
            try
            {
                myTrans.Rollback();
            }
            catch (SqlException e)
            {
                if ((myTrans.Connection != null))
                {
                    return false;
                }
            }
            return false;
        }
        finally
        {
            if (myConn.State != ConnectionState.Closed)
            {
                myConn.Close();
            }
        }

    }

    private bool CheckBulkDuplicate(int Batchno, string CourierID, string Type)
    {
        SqlConnection myConnection = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        string SQL = null;
        System.DateTime DateNow = DateTime.Now;

        if (Type == "1")
        {
            SQL = "SELECT ShipNo, Count(*) AS Total FROM WMS_Shipment with(nolock)" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate AND BatchNo = @BatchNo " + "AND UpdateFlag = 0 and [Type] = 1 GROUP BY ShipNo HAVING Count(*) > 1 ";
        }
        else if (Type == "2")
        {
            SQL = "SELECT  ID  FROM Courier with(nolock) where ID = @CourierID ";

        }

        SqlCommand myCommand = new SqlCommand(SQL, myConnection);

        myCommand.Parameters.Add("@BatchNo", Batchno);
        myCommand.Parameters.Add("@CourierID", CourierID);
        myCommand.Parameters.Add("@NDate", DateTime.Now.ToString("yyyy/MM/dd"));
        myCommand.CommandType = CommandType.Text;

        myConnection.Open();
        SqlDataReader result = myCommand.ExecuteReader(CommandBehavior.CloseConnection);

        if (result.Read())
        {
            result.Close();
            return false;
        }
        else
        {
            result.Close();
            return true;
        }
    }

    private string AddRepOfficePickUpOrShippedUpdateByDataSet(DataSet UpdateDetail, string UserID, string Remark, int NewStatusID)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        int i = 0;
        int returncode = 0;
        string SQL = null;

        try
        {
            for (i = 0; i <= UpdateDetail.Tables[0].Rows.Count - 1; i++)
            {
                myCmd.Parameters.Clear();

                SQL = "Select ProdCode, Quantity, FromInventory From ShipDetail Where ShipNo = @ShipNo";
                myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);

                myCmd.CommandText = SQL;

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet ds = new DataSet();

                myCmd.CommandTimeout = 3000;
                myDataAdapter.Fill(ds);

                myCmd.Parameters.Clear();

                //update shipheader
                SQL = "Update ShipHeader " + "Set Addr1 = B.Addr1, " + "Addr2 = B.Addr2, " + "City = B.City, " + "ZipCode = B.ZipCode, " + "State = B.State, " + "CountryCode = IsNull(B.CountryCode, ''), " + "ContactNo_Home = Case when IsNull(Y.ContactNo, '') = '' then Isnull(C.ContactNo, '') Else IsNull(Y.ContactNo, '') End,  " + "ContactNo_Mobile = Case when IsNull(I.ContactNo, '')= '' Then Isnull(E.ContactNo, '') Else IsNull(I.ContactNo, '') End, " + "ContactNo_Office = IsNull(D.ContactNo, '')," + "RecipientName = " + "Case  When F.Nature = 'I' Then " + "         IsNull(G.CheckName, '') " + "Else " + "         IsNull(H.CompanyName, '') " + "End, " + "LastModified = GETDATE() " + "From ShipHeader A " + "Left outer join (Select tco,addrtype,addr1,addr2,city,zipcode,state,countrycode From  gqnet.dbo.TCOAddress with(index(PK_TCOAddress), NOLOCK) Where AddrType = 2) B " + "On A.TCO = B.TCO " + "Left outer join (Select tco,contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 0) C " + "On A.TCO = C.TCO " + "Left outer join (Select tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 2) D " + "On A.TCO = D.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 1) E " + "On A.TCO = E.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 4) Y  " + "ON A.TCO = Y.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 5) I " + "ON A.TCO = I.TCO " + "Left outer join TCOwner F " + "On A.TCO = F.TCO " + "Left outer join (Select  tco, checkname From gqnet.dbo.TCONameIndividual with(index(PK_TCONameIndividual), NOLOCK)) G " + "On A.TCO = G.TCO " + "Left outer join (Select tco, companyname From gqnet.dbo.TCONameCorporate  with(index(PK_TCONameCorporate), NOLOCK)) H " + "On A.TCO = H.TCO " + "Where A.ShipNo = @ShipNo And " + "A.CountryCode = ''";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                myCmd.ExecuteNonQuery();

                //insert shiplog (update status)
                SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, @StatusID, @TransDate , @UserID, @Remark)";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                myCmd.Parameters.Add("@StatusID", NewStatusID);
                myCmd.Parameters.Add("@TransDate", System.DateTime.Now);
                myCmd.Parameters.Add("@UserID", UserID);

                //Eric 20080515
                string UpdateRemark = null;
                if (!string.IsNullOrEmpty(Remark))
                {
                    UpdateRemark = Remark;
                }
                else
                {
                    UpdateRemark = (string)UpdateDetail.Tables[0].Rows[i]["Remarks"];
                }

                if (UpdateDetail.Tables[0].Columns.Contains("OISNo"))
                {
                    UpdateRemark = UpdateDetail.Tables[0].Rows[i]["OISNo"] + " " + UpdateRemark;
                }

                myCmd.Parameters.Add("@Remark", UpdateRemark);
                myCmd.ExecuteNonQuery();
            }

            myTrans.Commit();

            //update timestamp
            for (i = 0; i <= UpdateDetail.Tables[0].Rows.Count - 1; i++)
            {
                if (!string.IsNullOrEmpty(UpdateDetail.Tables[0].Rows[i]["ShipNo"].ToString()))
                {
                    int ShipNoForTS = 0;
                    ShipNoForTS = Convert.ToInt32(UpdateDetail.Tables[0].Rows[i]["ShipNo"]);

                    UpdateTimeStamp(ShipNoForTS);
                }
            }

            return "";

        }
        catch (Exception e)
        {
            myTrans.Rollback();
            return "Error occurred.";
        }
        finally
        {
            if (myConn.State != ConnectionState.Closed)
            {
                myConn.Close();
            }
        }

    }

    public bool CheckShipLostRec(int Shipno)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            SqlCommand myCmd = new SqlCommand("select * from Latestshiplog a with(nolock) " + "where statusid in (select statusid from statusmapping with(nolock) " + "where [Group] = 'Lost Shipments') and a.shipno = @shipno ", myConn);
            myCmd.CommandType = CommandType.Text;

            myCmd.Parameters.Add("@Shipno", Shipno);

            SqlDataReader Result = default(SqlDataReader);

            Result = myCmd.ExecuteReader(CommandBehavior.CloseConnection);

            if (Result.Read())
            {
                Result.Close();
                return true;
            }
            else
            {
                Result.Close();
                return false;
            }

        }
        catch (Exception ex)
        {
            AddErrorLog("", "", "WMSWebService", "Internal WS Err Msg - CheckShipHoldRec: " + ex.Message);
            return false;
        }
        finally
        {
            myConn.Close();
        }
    }

    private bool CheckShipHoldRec(int Shipno)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            SqlCommand myCmd = new SqlCommand("select * from Latestshiplog a with(nolock) " + "where statusid in (select statusid from statusmapping with(nolock) " + "where [Group] = 'Held Shipments') and a.shipno = @shipno ", myConn);
            myCmd.CommandType = CommandType.Text;

            myCmd.Parameters.Add("@Shipno", Shipno);

            SqlDataReader Result = default(SqlDataReader);

            Result = myCmd.ExecuteReader(CommandBehavior.CloseConnection);

            if (Result.Read())
            {
                Result.Close();
                return true;
            }
            else
            {
                Result.Close();
                return false;
            }

        }
        catch (Exception ex)
        {
            AddErrorLog("", "", "WMSWebService", "Internal WS Err Msg - CheckShipHoldRec: " + ex.Message);
            return false;
        }
        finally
        {
            myConn.Close();
        }
    }

    private bool UpdateStatus(decimal shipno, string userid, int newstatus, string remark, ref string returnString)
    {
        SqlConnection con = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand com = new SqlCommand();
        bool hasError = false;
        SqlTransaction tran = default(SqlTransaction);
        bool isFromInventory = false;
        string prodcode = null;
        int quantity = 0;
        SqlDataReader dr = default(SqlDataReader);
        int returnCode = 0;

        com.Connection = con;
        try
        {
            con.Open();
            tran = con.BeginTransaction(IsolationLevel.ReadCommitted);
            com.Transaction = tran;
            tran.Save("CheckPoint");

            com.CommandType = CommandType.Text;
            com.CommandText = "Select FromInventory, ProdCode, Quantity From ShipDetail Where ShipNo = @ShipNo";
            com.Parameters.Add("@ShipNo", shipno);
            dr = com.ExecuteReader();

            try
            {
                if (dr.Read())
                {
                    isFromInventory = Convert.ToBoolean(dr[0]);
                    prodcode = Convert.ToString(dr[1]);
                    quantity = Convert.ToInt32(dr[2]);
                }
                else
                {
                    throw new Exception("Shipment Detail Not Found. Please contact MIS for help");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error on reading data from database. Check the connection to database.");
            }
            dr.Close();


            //Created by mandy 0n 2005.7
            if (newstatus == 101)
            {
                if (isFromInventory == false)
                {

                }
            }

            com.Parameters.Clear();
            com.CommandType = CommandType.StoredProcedure;
            com.CommandText = "jsp_addShipLog";
            com.Parameters.Add("@ShipNo", shipno);
            com.Parameters.Add("@StatusID", newstatus);
            com.Parameters.Add("@UserID", userid);
            if (newstatus == 53)
            {
                remark = remark + " picked up the product";
            }
            com.Parameters.Add("@Remark", remark);

            com.ExecuteNonQuery();



            tran.Commit();
        }
        catch (Exception ex)
        {
            if (con.State == ConnectionState.Open)
            {
                tran.Rollback("CheckPoint");
            }
            hasError = true;
            returnString = ex.Message;
        }
        finally
        {
            //dr.Close()
            if (con.State != ConnectionState.Closed)
            {
                con.Close();
            }
        }

        if (hasError == true)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    private DataSet CheckDuplicateShipNo(DataSet Shipno)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            //to convert the dataset to xml format
            System.Xml.XmlDocument XmlDoc = new System.Xml.XmlDocument();
            System.Xml.XmlNode xmlNodeRoot = default(System.Xml.XmlNode);
            XmlDoc.AppendChild(XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
            xmlNodeRoot = XmlDoc.FirstChild;

            foreach (DataRow dr in Shipno.Tables[0].Rows)
            {
                System.Xml.XmlNode xmlNewNode = default(System.Xml.XmlNode);
                xmlNewNode = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");
                xmlNewNode.InnerText = dr["ShipNo"].ToString();
                xmlNodeRoot.AppendChild(xmlNewNode);

            }

            SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            SqlCommand myCmd = new SqlCommand("WMS_DuplicatCheck", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@ShipList", XmlDoc.InnerXml);

            myCmd.CommandTimeout = 6000;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter();
            DataSet ds = new DataSet();
            myDataAdapter.SelectCommand = myCmd;
            myDataAdapter.Fill(ds, "0");

            return ds;

        }
        catch (Exception ex)
        {
            AddErrorLog("", "", "WMSWebService", "Internal WS Err Msg - CheckDuplicateShipNo: " + ex.Message);
            return null;
        }
        finally
        {
            myConn.Close();
        }
    }

    private bool CheckShipCancelRec(int Shipno)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            SqlCommand myCmd = new SqlCommand("select * from Latestshiplog a with(nolock) " + "where statusid in (select statusid from statusmapping with(nolock) " + "where [Group] in ('Normal Outstanding' , 'Returned Outstanding' ) ) and a.shipno = @shipno ", myConn);
            myCmd.CommandType = CommandType.Text;

            myCmd.Parameters.Add("@Shipno", Shipno);

            SqlDataReader Result = default(SqlDataReader);

            Result = myCmd.ExecuteReader(CommandBehavior.CloseConnection);

            if (Result.Read())
            {
                Result.Close();
                return true;
            }
            else
            {
                Result.Close();
                return false;
            }

        }
        catch (Exception ex)
        {
            AddErrorLog("", "", "WMSWebService", "Internal WS Err Msg - CheckShipHoldRec: " + ex.Message);
            return false;
        }
        finally
        {
            myConn.Close();
        }
    }

    private bool CheckShipNoWarehouse(int Shipno)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            SqlCommand myCmd = new SqlCommand("select * from shipheader a with(nolock) " + "inner join validwarehouse b with(nolock) on a.warehouseid = b.warehouseid " + "where (isAllow_WMS = 1) and a.shipno = @shipno ", myConn);
            myCmd.CommandType = CommandType.Text;
            myCmd.Parameters.Add("@Shipno", Shipno);
            SqlDataReader Result = default(SqlDataReader);

            Result = myCmd.ExecuteReader(CommandBehavior.CloseConnection);

            if (Result.Read())
            {
                Result.Close();
                return true;
            }
            else
            {
                Result.Close();
                return false;
            }

        }
        catch (Exception ex)
        {
            AddErrorLog("", "", "WMSWebService", "Internal WS Err Msg - CheckShipNoWarehouse: " + ex.Message);
            return false;
        }
        finally
        {
            myConn.Close();
        }
    }

    private void GetDummyTCOrder(ref string prmTCO, ref string prmOrderNo)
    {
        SqlConnection myConnection = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        string SQL = null;
        SQL = "SELECT TCO, OrderNum FROM ShipHeader with(nolock)" + "INNER JOIN ShipDetail with(nolock) ON ShipHeader.ShipNo = ShipDetail.ShipNo " + "WHERE ShipHeader.ShipNo = " + "(SELECT MAX(ShipNo) FROM ShipHeader  with(nolock) WHERE TCO Like 'ADV%')";
        SqlCommand myCommand = new SqlCommand(SQL, myConnection);

        myCommand.CommandType = CommandType.Text;
        myConnection.Open();
        SqlDataReader result = myCommand.ExecuteReader(CommandBehavior.CloseConnection);

        if (result.Read())
        {
            //DummyTCO Exist !
            if (result["OrderNum"] == DBNull.Value)
            {
                prmTCO = "ADV00001";
                prmOrderNo = "AD00000001";
            }
            else
            {
                if (result["OrderNum"] == "AD99999999")
                {
                    int tcoNo = 0;
                    //tcoNo = Convert.ToInt32(result["TCO"].ToString().PadRight(5)) + 1;
                    var tco = result["TCO"].ToString();
                    tcoNo = Convert.ToInt32(tco.Substring(tco.Length-5,5)) + 1;
                    prmTCO = "ADV" + tcoNo.ToString("00000");
                    prmOrderNo = "AD00000001";
                }
                else
                {
                    prmTCO = result["TCO"].ToString();

                    string tmpOrderNo = null;
                    int OrderNo = 0;

                    tmpOrderNo = result["OrderNum"].ToString().Trim();
                    tmpOrderNo = tmpOrderNo == "" ? "0" : tmpOrderNo;



                    if (tmpOrderNo.Length == 10)
                    {
                        OrderNo = Convert.ToInt32(tmpOrderNo.Substring(tmpOrderNo.Length-8,8)) + 1;
                    }
                    else
                    {
                        prmOrderNo = "AD00000001";
                        return;
                    }
                    prmOrderNo = "AD" + OrderNo.ToString("00000000");
                }
            }
        }
        else
        {
            prmTCO = "ADV00001";
            prmOrderNo = "AD00000001";
        }
        result.Close();
    }

    private bool CheckvalidWarehouse(int warehouseid)
    {
        SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ToString());
        string SQL = null;
        try
        {
            SQL = "Select * from validwarehouse with(Nolock)  where warehouseid =  @warehouseid and isAllow_WMS = 1";
            SqlCommand myCommand = new SqlCommand(SQL, myConnection);
            myCommand.Parameters.Add("@warehouseid", warehouseid);

            myCommand.CommandType = CommandType.Text;
            myConnection.Open();

            SqlDataReader result = myCommand.ExecuteReader(CommandBehavior.CloseConnection);


            if (result.Read())
            {
                result.Close();
                return true;
            }
            else
            {
                result.Close();
                return false;
            }

        }
        catch (Exception ex)
        {
            myConnection.Close();
            return false;
        }
    }

    private bool IsPasswordValid(string Password)
    {
        return true;
        //string pwd = System.Configuration.ConfigurationSettings.AppSettings.Get("Password");
        //if (pwd != Password)
        //{
        //    return false;
        //}
        //else
        //{
        //    return true;
        //}
    }

    private DataSet GetErrorDetailDataSet(string ErrDetail)
    {
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        dt.Columns.Add("ErrorDetail");

        DataRow dr = dt.NewRow();
        dr["ErrorDetail"] = ErrDetail;
        dt.Rows.Add(dr);
        ds.Tables.Add(dt);

        return ds;
    }

    private void AddErrorLog(String TCOID, String UserID, String ErrorCode, String ErrorDesc)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["GQNet"].ConnectionString);

        ErrorCode.Replace("'", "`");
        ErrorDesc.Replace("'", "`");

        //'change userid on 2009.02.02
        UserID = "W_" + UserID;

        try
        {
            String MySQL;
            MySQL = "INSERT INTO AuditErrors (TCOID, UserID, TranDate, " + "ErrorCode, ErrorDesc) " +
                    "VALUES (@TCO, null, GETDate(), @ErrorCode, @ErrorDesc)";

            SqlCommand myCom = new SqlCommand(MySQL, myConn);
            var tcoid = TCOID.ToUpper();
            if (TCOID.Length > 8)
                TCOID.ToUpper().Substring(0, 8);

            var errorcode = ErrorCode;
            if (ErrorCode.Length > 50)
                errorcode = ErrorCode.Substring(0, 50);

            var errordesc = ErrorDesc;
            if (ErrorDesc.Length > 500)
                ErrorDesc.Substring(0, 500);

            myCom.Parameters.AddWithValue("@TCO", tcoid);
            myCom.Parameters.AddWithValue("@ErrorCode", errorcode);
            myCom.Parameters.AddWithValue("@ErrorDesc", errordesc);

            myCom.CommandType = CommandType.Text;
            myConn.Open();
            myCom.ExecuteNonQuery();
        }
        catch (Exception ex)
        { }
        finally
        {
            myConn.Close();
            myConn.Dispose();
        }
    }

    private bool AddAdvShipment(string TCO, string TCExt, string ShipType, string SupplierID, string ShipWeek, string ShipYear, string ProdCode, int Quantity, string Remarks, string UserID,
        string OrderNo, int ItemNo, string warehouseid)
    {

        int ShipNo = 0;

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        try
        {
            myCmd.CommandText = "Inventory_AdvShipmentAdd";
            myCmd.CommandType = CommandType.StoredProcedure;

            SqlParameter ParaShipNo = new SqlParameter("@ShipNo", SqlDbType.Int);
            ParaShipNo.Direction = ParameterDirection.Output;
            myCmd.Parameters.Add(ParaShipNo);

            SqlParameter myPara = default(SqlParameter);
            myPara = new SqlParameter("@TCO", SqlDbType.VarChar, 8);
            myPara.Value = TCO.ToUpper();
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@EarnType", SqlDbType.Char, 3);
            myPara.Value = ShipType;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@Week", SqlDbType.Int);
            myPara.Value = ShipWeek;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@Year", SqlDbType.Int);
            myPara.Value = ShipYear;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@SupplierID", SqlDbType.Char, 5);
            myPara.Value = SupplierID;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@UserID", SqlDbType.VarChar, 10);
            myPara.Value = UserID;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@OrderNo", SqlDbType.VarChar, 10);
            myPara.Value = OrderNo;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@warehouseid", SqlDbType.Int);
            myPara.Value = warehouseid;
            myCmd.Parameters.Add(myPara);

            myCmd.ExecuteNonQuery();
            ShipNo = Convert.ToInt32(ParaShipNo.Value);
            myCmd.Parameters.Clear();

            myCmd.CommandText = "Inventory_ShipDetailAdd";
            myCmd.CommandType = CommandType.StoredProcedure;

            myPara = new SqlParameter("@ShipNo", SqlDbType.Int);
            myPara.Value = ShipNo;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@TCExt", SqlDbType.Char, 3);
            myPara.Value = TCExt;
            myCmd.Parameters.Add(myPara);

            //myPara = New SqlParameter("@ProdCode", SqlDbType.Char, 5)
            //myPara.Value = ProdCode
            //myCmd.Parameters.Add(myPara) change by mandy on 2007.06

            myPara = new SqlParameter("@ProdCode", SqlDbType.VarChar, 13);
            myPara.Value = ProdCode;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@Quantity", SqlDbType.Int);
            myPara.Value = Quantity;
            myCmd.Parameters.Add(myPara);

            myCmd.ExecuteNonQuery();
            myCmd.Parameters.Clear();

            myCmd.CommandText = "Inventory_OtherShipmentAdd";
            myCmd.CommandType = CommandType.StoredProcedure;

            myPara = new SqlParameter("@ShipNo", SqlDbType.Int);
            myPara.Value = ShipNo;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@TCO", SqlDbType.Char, 8);
            myPara.Value = TCO;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@TCExt", SqlDbType.Char, 3);
            myPara.Value = TCExt;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@ShipType", SqlDbType.Char, 3);
            myPara.Value = ShipType;
            myCmd.Parameters.Add(myPara);

            //myPara = New SqlParameter("@ProdCode", SqlDbType.Char, 5)
            //myPara.Value = ProdCode
            //myCmd.Parameters.Add(myPara)

            myPara = new SqlParameter("@ProdCode", SqlDbType.VarChar, 13);
            myPara.Value = ProdCode;
            myCmd.Parameters.Add(myPara);


            myPara = new SqlParameter("@Quantity", SqlDbType.Int);
            myPara.Value = Quantity;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@SupplierID", SqlDbType.Char, 5);
            myPara.Value = SupplierID;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@Remarks", SqlDbType.VarChar, 100);
            myPara.Value = Remarks;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@UserID", SqlDbType.VarChar, 10);
            myPara.Value = UserID;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@OrderNo", SqlDbType.VarChar, 10);
            myPara.Value = OrderNo;
            myCmd.Parameters.Add(myPara);

            myPara = new SqlParameter("@ItemNo", SqlDbType.Int);
            myPara.Value = ItemNo;
            myCmd.Parameters.Add(myPara);

            myCmd.ExecuteNonQuery();

            //throw (new Exception());
            myTrans.Commit();
            return true;

        }
        catch (Exception e)
        {
            try
            {
                myTrans.Rollback();
                string b = null;
                b = e.Message;
                b = e.Source.ToString();
            }
            catch (SqlException ex)
            {
                if ((myTrans.Connection != null))
                {
                    //An error was occurred while attempting to roll back the transaction !"
                }
            }
            //msg = "An error was occurred. Neither record was written to database !"
            return false;
        }
        finally
        {
            myConn.Close();
        }
    }

    private DataSet CreateBulkTable(string ErrorCode)
    {

        DataSet Ds = new DataSet();
        DataSet rtnDs = new DataSet();
        DataSet dummyDs = new DataSet();
        DataTable Dt = new DataTable();


        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("Prodcode", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        DataRow tmpRow = default(DataRow);

        rtnDs.Tables.Add(Dt);

        dummyDs = new DataSet();

        tmpRow = Dt.NewRow();
        tmpRow["ShipNo"] = 0;
        tmpRow["Prodcode"] = 0;
        tmpRow["ErrorCode"] = ErrorCode;
        rtnDs.Tables[0].Rows.Add(tmpRow);

        return rtnDs;
    }

    private DataSet CreateBulkTable(int ErrorCode)
    {

        DataSet Ds = new DataSet();
        DataSet rtnDs = new DataSet();
        DataSet dummyDs = new DataSet();
        DataTable Dt = new DataTable();


        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("Prodcode", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        DataRow tmpRow = default(DataRow);

        rtnDs.Tables.Add(Dt);

        dummyDs = new DataSet();

        tmpRow = Dt.NewRow();
        tmpRow["ShipNo"] = 0;
        tmpRow["Prodcode"] = 0;
        tmpRow["ErrorCode"] = ErrorCode.ToString();
        rtnDs.Tables[0].Rows.Add(tmpRow);

        return rtnDs;
    }

    private DataSet GetUserGroupStatus(string group)
    {
        SqlConnection con = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand com = new SqlCommand("jsp_getUserGroupStatus", con);
        SqlDataAdapter da = new SqlDataAdapter();
        DataSet ds = new DataSet();

        com.Connection = con;
        com.CommandType = CommandType.StoredProcedure;
        com.Parameters.Add("@Group", @group);

        da.SelectCommand = com;
        da.Fill(ds, "UserGroupStatus");

        return ds;
    }

    private CheckResult ChkBulkDetail(decimal ShipNo)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand myCmd = default(SqlCommand);
        CheckResult result = new CheckResult();

        string SQL = null;
        SQL = "SELECT StatusID, ProdCode, FromInventory, Quantity" + " FROM LatestShipLog with(nolock) " + " INNER JOIN ShipDetail with(nolock) ON LatestShipLog.ShipNo = ShipDetail.ShipNo" + " WHERE LatestShipLog.ShipNo = @ShipNo";

        myCmd = new SqlCommand(SQL, myConn);
        // myCmd.Parameters.Add("@ShipNo", ShipNo)

        myCmd.Parameters.Add("@Shipno", SqlDbType.Int);
        myCmd.Parameters["@Shipno"].Value = ShipNo;


        myConn.Open();
        SqlDataReader myDataReader = myCmd.ExecuteReader(CommandBehavior.CloseConnection);
        result.ReturnStatus = "";
        result.ReturnProdCode = "";

        if (myDataReader.Read())
        {
            result.ReturnStatus = myDataReader["StatusID"].ToString();
            result.ReturnProdCode = myDataReader["ProdCode"].ToString();
            myDataReader.Close();
        }
        return result;
        myDataReader.Close();

    }

    private DataSet GetRepOffice_OutstandingPickUpReport(string TCO, string StaffID, int Year, int FromWeek, int ToWeek, int warehouseid)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand myCmd = new SqlCommand("WMS_OutstandingPickUpReport", myConn);
        myCmd.CommandType = CommandType.StoredProcedure;

        SqlParameter myPara = default(SqlParameter);

        myPara = new SqlParameter("@TCO", SqlDbType.VarChar);
        myPara.Value = TCO;
        myCmd.Parameters.Add(myPara);

        myPara = new SqlParameter("@StaffID", SqlDbType.VarChar);
        myPara.Value = StaffID;
        myCmd.Parameters.Add(myPara);

        myPara = new SqlParameter("@Year", SqlDbType.Int);
        myPara.Value = Year;
        myCmd.Parameters.Add(myPara);

        myPara = new SqlParameter("@FromWeek", SqlDbType.Int);
        myPara.Value = FromWeek;
        myCmd.Parameters.Add(myPara);

        myPara = new SqlParameter("@ToWeek", SqlDbType.Int);
        myPara.Value = ToWeek;
        myCmd.Parameters.Add(myPara);

        myPara = new SqlParameter("@warehouseid", SqlDbType.Int);
        myPara.Value = warehouseid;
        myCmd.Parameters.Add(myPara);

        myCmd.CommandTimeout = 3000;

        SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
        DataSet myDs = new DataSet();

        myDataAdapter.Fill(myDs);
        return myDs;

    }

    private DataSet BulkUpdateList(string Batchno, string Type)
    {
        System.DateTime DateNow = DateTime.Now;

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        string SQL = null;
        if (Type == "1")
        {
            SQL = "SELECT ShipDetail.ProdCode, CASE WHEN FromInventory = 0 THEN 0 ELSE 1 END AS FromInventory," + " SUM(Quantity) AS Total FROM WMS_Shipment with(nolock)" + " INNER JOIN ShipDetail with(nolock) ON WMS_Shipment.ShipNo = ShipDetail.ShipNo" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate " + " AND BatchNo = @BatchNo AND UpdateFlag = 0 and [Type] = 1 " + " GROUP BY ShipDetail.ProdCode, FromInventory";
        }
        else if (Type == "2")
        {
            SQL = "SELECT ShipDetail.shipno , ShipDetail.ProdCode, CASE WHEN FromInventory = 0 THEN 0 ELSE 1 END AS FromInventory," + " Shipdetail.Quantity AS Quantity FROM WMS_Shipment with(nolock)" + " INNER JOIN ShipDetail with(nolock)  ON WMS_Shipment.ShipNo = ShipDetail.ShipNo" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate " + " AND BatchNo = @BatchNo AND UpdateFlag = 0 and [Type] = 1 ";
        }
        else if (Type == "3")
        {
            SQL = "SELECT ShipDetail.shipno , ShipDetail.ProdCode, WMS_Shipment.Prodcode as WProdcode  , WMS_Shipment.remark as Wremark ,   WMS_Shipment.Shipno as WShipno , CASE WHEN FromInventory = 0 THEN 0 ELSE 1 END AS FromInventory," + " Shipdetail.Quantity AS Quantity  , shipheader.warehouseid as warehouseid  , Latestshiplog.statusid FROM WMS_Shipment with(nolock)" + " LEFT OUTER JOIN ShipDetail with(nolock) ON WMS_Shipment.ShipNo = ShipDetail.ShipNo" + " LEFT Outer JOIN Latestshiplog with(Nolock) on WMS_Shipment.ShipNo  = Latestshiplog.Shipno" + " LEFT OUTER JOIN Shipheader with(Nolock) on WMS_Shipment.ShipNo  = Shipheader.Shipno" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate " + " AND BatchNo = @BatchNo AND UpdateFlag = 0 and [Type] = 3 ";
        }
        else if (Type == "4")
        {
            SQL = "SELECT ShipDetail.shipno ,WMS_Shipment.Shipno as WShipno , " + " shipheader.warehouseid as warehouseid  ,  Latestshiplog.statusid , validwarehouse.description as Fromwarehouse , " + " Latestshiplog.remark , Latestshiplog.logno  FROM WMS_Shipment with(nolock)" + " LEFT OUTER JOIN ShipDetail with(nolock) ON WMS_Shipment.ShipNo = ShipDetail.ShipNo" + " LEFT Outer JOIN Latestshiplog with(Nolock) on WMS_Shipment.ShipNo  = Latestshiplog.Shipno" + " LEFT OUTER JOIN Shipheader with(Nolock) on WMS_Shipment.ShipNo  = Shipheader.Shipno" + " Left outer join validwarehouse with(nolock) on validwarehouse.warehouseid = shipheader.warehouseid" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate " + " AND BatchNo = @BatchNo AND UpdateFlag = 0 and [Type] = 4 ";
        }


        SqlCommand myCmd = new SqlCommand(SQL, myConn);
        myCmd.CommandTimeout = 30000;
        myCmd.Parameters.Add("@BatchNo", Batchno);
        myCmd.Parameters.Add("@NDate", System.DateTime.Now.ToString("yyyy/MM/dd"));
        SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
        DataSet myDs = new DataSet();

        myDataAdapter.Fill(myDs);
        return myDs;
    }

    private decimal Reship(decimal shipNo, string userid, string userRemark)
    {
        SqlConnection con = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand com = new SqlCommand();
        bool hasError = false;
        SqlTransaction tran = default(SqlTransaction);
        decimal NewShipmentNo = default(decimal);

        //change userid on 2009.02.02
        //   userid = "W_" + userid


        //Cancel the original shipment
        com.Connection = con;
        com.CommandType = CommandType.StoredProcedure;
        com.CommandText = "jsp_addShipLog";

        com.Parameters.Add("@ShipNo", shipNo);
        com.Parameters.Add("@UserID", userid);
        com.Parameters.Add("@Remark", userRemark);
        com.Parameters.Add("@StatusID", 101);


        try
        {

            con.Open();
            tran = con.BeginTransaction(IsolationLevel.ReadCommitted);
            com.Transaction = tran;
            tran.Save("CheckPoint");
            com.ExecuteNonQuery();

            //duplicate a new shipment for reship
            com.Parameters.Clear();
            com.CommandType = CommandType.StoredProcedure;
            com.CommandText = "jsp_createReshipShipment";
            com.Parameters.Add("@ShipNo", shipNo);
            NewShipmentNo = Convert.ToDecimal(com.ExecuteScalar());

            tran.Commit();
        }
        catch (Exception ex)
        {
            if (con.State == ConnectionState.Open)
            {
                tran.Rollback("CheckPoint");
            }

            NewShipmentNo = -1;
        }
        finally
        {
            if (con.State != ConnectionState.Closed)
            {
                con.Close();
            }
        }

        return NewShipmentNo;
    }

    private decimal ReshipWithTran(decimal shipNo, string userid, string userRemark,SqlConnection InvConn,SqlTransaction InvTran)
    {
        SqlConnection con = InvConn;
        SqlCommand com = new SqlCommand();
        SqlTransaction tran = InvTran;
        decimal NewShipmentNo = default(decimal);

        //change userid on 2009.02.02
        //   userid = "W_" + userid


        //Cancel the original shipment
        com.Connection = con;
        com.CommandType = CommandType.StoredProcedure;
        com.CommandText = "jsp_addShipLog";

        com.Parameters.Add("@ShipNo", shipNo);
        com.Parameters.Add("@UserID", userid);
        com.Parameters.Add("@Remark", userRemark);
        com.Parameters.Add("@StatusID", 101);


        try
        {
            //con.Open();
            //tran = con.BeginTransaction(IsolationLevel.ReadCommitted);
            com.Transaction = tran;
            tran.Save("CheckPoint");
            com.ExecuteNonQuery();

            //duplicate a new shipment for reship
            com.Parameters.Clear();
            com.CommandType = CommandType.StoredProcedure;
            com.CommandText = "jsp_createReshipShipment";
            com.Parameters.Add("@ShipNo", shipNo);
            NewShipmentNo = Convert.ToDecimal(com.ExecuteScalar());
            //throw (new Exception());
        }
        catch (Exception ex)
        {
            throw ex;
        }
        //finally
        //{
        //    if (con.State != ConnectionState.Closed)
        //    {
        //        con.Close();
        //    }
        //}

        return NewShipmentNo;
    }

    public string AddRepOfficePickUpUpdate(DataSet UpdateDetail, string UserID, string Remark, string Type, string AWB)
    {
        // 0 - Shipped , 1 - Pick up

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        int i = 0;
        int returncode = 0;
        string SQL = null;

        try
        {
            for (i = 0; i <= UpdateDetail.Tables[0].Rows.Count - 1; i++)
            {
                //update shipheader
                SQL = "Update ShipHeader " + "Set Addr1 = B.Addr1, " + "Addr2 = B.Addr2, " + "City = B.City, " + "ZipCode = B.ZipCode, " + "State = B.State, " + "CountryCode = IsNull(B.CountryCode, ''), " + "ContactNo_Home = Case when IsNull(Y.ContactNo, '') = '' then Isnull(C.ContactNo, '') Else IsNull(Y.ContactNo, '') End,  " + "ContactNo_Mobile = Case when IsNull(I.ContactNo, '')= '' Then Isnull(E.ContactNo, '') Else IsNull(I.ContactNo, '') End, " + "ContactNo_Office = IsNull(D.ContactNo, '')," + "RecipientName = " + "Case  When F.Nature = 'I' Then " + "         IsNull(G.CheckName, '') " + "Else " + "         IsNull(H.CompanyName, '') " + "End " + "From ShipHeader A " + "Left outer join (Select tco,addrtype,addr1,addr2,city,zipcode,state,countrycode From  gqnet.dbo.TCOAddress with(index(PK_TCOAddress), NOLOCK) Where AddrType = 2) B " + "On A.TCO = B.TCO " + "Left outer join (Select tco,contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 0) C " + "On A.TCO = C.TCO " + "Left outer join (Select tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 2) D " + "On A.TCO = D.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 1) E " + "On A.TCO = E.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 4) Y  " + "ON A.TCO = Y.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 5) I " + "ON A.TCO = I.TCO " + "Left outer join TCOwner F " + "On A.TCO = F.TCO " + "Left outer join (Select  tco, checkname From gqnet.dbo.TCONameIndividual with(index(PK_TCONameIndividual), NOLOCK)) G " + "On A.TCO = G.TCO " + "Left outer join (Select tco, companyname From gqnet.dbo.TCONameCorporate  with(index(PK_TCONameCorporate), NOLOCK)) H " + "On A.TCO = H.TCO " + "Where A.ShipNo = @ShipNo And " + "A.CountryCode = ''";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                myCmd.ExecuteNonQuery();

                //insert shiplog (update status)
                SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, @StatusID, @TransDate , @UserID, @Remark)";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                if (Type == "0")
                {
                    myCmd.Parameters.Add("@statusid", 50);
                }
                else
                {
                    myCmd.Parameters.Add("@statusid", 53);
                }
                myCmd.Parameters.Add("@TransDate", System.DateTime.Now);
                myCmd.Parameters.Add("@UserID", UserID);

                //Eric 20080515
                string UpdateRemark = Remark;
                if (UpdateDetail.Tables[0].Columns.Contains("OISNo"))
                {
                    UpdateRemark = UpdateDetail.Tables[0].Rows[i]["OISNo"] + " " + UpdateRemark;
                }

                if (Type == "0")
                {
                    UpdateRemark = UpdateRemark + " AWB : " + AWB;
                }

                myCmd.Parameters.Add("@Remark", UpdateRemark);
                myCmd.ExecuteNonQuery();
            }

            myTrans.Commit();

            //update timestamp
            for (i = 0; i <= UpdateDetail.Tables[0].Rows.Count - 1; i++)
            {
                if (!string.IsNullOrEmpty(UpdateDetail.Tables[0].Rows[i]["ShipNo"].ToString()))
                {
                    int ShipNoForTS = 0;
                    //ShipNoForTS = (int)UpdateDetail.Tables[0].Rows[i]["ShipNo"];

                    ShipNoForTS = Convert.ToInt32(UpdateDetail.Tables[0].Rows[i]["ShipNo"]);

                    UpdateTimeStamp(ShipNoForTS);
                }
            }
            return "";

        }
        catch (Exception e)
        {
            myTrans.Rollback();
            QI.BLL.WMS.WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("{0} - {1}", "AddRepOfficePickUpUpdate", e.Message), 100, e.StackTrace);
            return "Error occurred.";
        }
        finally
        {
            if (myConn.State != ConnectionState.Closed)
            {
                myConn.Close();
            }
        }

    }

    private string GetShipmentCheckStatus(int Type)
    {
        string functionReturnValue = null;

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            SqlCommand myCmd = new SqlCommand("Inventory_GetShipmentCheckStatus", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;


            myCmd.Parameters.Add("@Type", Type);
            functionReturnValue = (string)myCmd.ExecuteScalar();

        }
        catch (Exception ex)
        {
            myConn.Close();
        }
        finally
        {
            myConn.Close();
        }
        return functionReturnValue;
    }

    private string AddBulkTrans(DataSet UpdateDetails, string UserID, string Courier, int Batchno)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        int i = 0;
        int returncode = 0;
        string SQL = null;

        try
        {
            for (i = 0; i <= UpdateDetails.Tables[0].Rows.Count - 1; i++)
            {
                //check to see wheather the shipment is allow to pack or not
                SqlCommand myCkCmd = new SqlCommand();
                myCkCmd.CommandText = "SELECT StatusID FROM dbo.latestshiplog with(nolock) where shipno = @ShipNo";
                myCkCmd.CommandType = CommandType.Text;
                myCkCmd.Connection = myConn;
                myCkCmd.Transaction = myTrans;
                myCkCmd.Parameters.Add("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                string shipstatus = myCkCmd.ExecuteScalar().ToString();


                if (((shipstatus == "23") | (shipstatus == "51") | (shipstatus == "54")))
                {
                    //update shipheader
                    SQL = "Update ShipHeader " + "Set Addr1 = B.Addr1, " + "Addr2 = B.Addr2, " + "City = B.City, " + "ZipCode = B.ZipCode, " + "State = B.State, " + "CountryCode = IsNull(B.CountryCode, ''), " + "ContactNo_Home = Case when IsNull(Y.ContactNo, '') = '' then Isnull(C.ContactNo, '') Else IsNull(Y.ContactNo, '') End,  " + "ContactNo_Mobile = Case when IsNull(I.ContactNo, '')= '' Then Isnull(E.ContactNo, '') Else IsNull(I.ContactNo, '') End, " + "ContactNo_Office = IsNull(D.ContactNo, '')," + "RecipientName = " + "Case  When F.Nature = 'I' Then " + "         IsNull(G.CheckName, '') " + "Else " + "         IsNull(H.CompanyName, '') " + "End " + "From ShipHeader A " + "Left outer join (Select tco,addrtype,addr1,addr2,city,zipcode,state,countrycode From  gqnet.dbo.TCOAddress with(index(PK_TCOAddress), NOLOCK) Where AddrType = 2) B " + "On A.TCO = B.TCO " + "Left outer join (Select tco,contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 0) C " + "On A.TCO = C.TCO " + "Left outer join (Select tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 2) D " + "On A.TCO = D.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 1) E " + "On A.TCO = E.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 4) Y  " + "ON A.TCO = Y.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 5) I " + "ON A.TCO = I.TCO " + "Left outer join TCOwner F " + "On A.TCO = F.TCO " + "Left outer join (Select  tco, checkname From gqnet.dbo.TCONameIndividual with(index(PK_TCONameIndividual), NOLOCK)) G " + "On A.TCO = G.TCO " + "Left outer join (Select tco, companyname From gqnet.dbo.TCONameCorporate  with(index(PK_TCONameCorporate), NOLOCK)) H " + "On A.TCO = H.TCO " + "Where A.ShipNo = @ShipNo And " + "A.CountryCode = ''";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();

                    //update awb
                    myCmd.CommandText = "jsp_addNewAWB";
                    myCmd.CommandType = CommandType.StoredProcedure;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.Parameters.Add("@CourierID", Courier);
                    myCmd.ExecuteNonQuery();

                    //insert shiplog (update status)
                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(" + UpdateDetails.Tables[0].Rows[i]["ShipNo"] + ", 52, @NDate , @NUserID ," + " 'Package Ready. Waiting for courier to pick up.')";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Add("@NDate", System.DateTime.Now);
                    myCmd.Parameters.Add("@NUserID", UserID);
                    myCmd.ExecuteNonQuery();

                    //update updateflag for done in bulkshipment
                    //  SQL = "UPDATE WMS_Shipment SET UpdateFlag = 1," & _
                    //    " UpdateDate = getdate() WHERE ShipNo = " & UpdateDetails.Tables[0].Rows[i]("ShipNo") & " and Type = 1 and UpdateFlag = 0 "
                    SQL = "UPDATE WMS_Shipment SET UpdateFlag = 1," + " UpdateDate = getdate() WHERE ShipNo = " + UpdateDetails.Tables[0].Rows[i]["ShipNo"] + " " + " and CONVERT(VARCHAR, CreateDate, 111) = @NDate2  " + " AND BatchNo = @NBatchno2  and UpdateFlag = 0 and [Type] = 1";

                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Add("@NDate2", System.DateTime.Now.ToString("yyyy/MM/dd"));
                    myCmd.Parameters.Add("@NBatchno2", Batchno);
                    myCmd.ExecuteNonQuery();
                }
            }


            myTrans.Commit();
            return "0";

        }
        catch (Exception e)
        {
            try
            {
                myTrans.Rollback();

            }
            catch (SqlException ex)
            {
                if ((myTrans.Connection != null))
                {
                    return "9";
                }
            }
            return "9";
        }
        finally
        {
            if (myConn.State != ConnectionState.Closed)
            {
                myConn.Close();
            }
        }

    }

    public string AddTransactionAWB(DataTable UpdateDetails, string UserID, System.DateTime LogDate, string Courier, string chkDate, int BatchNo)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        int i = 0;
        int returncode = 0;
        string SQL = null;


        try
        {
            //change userid on 2009.02.02
            //    UserID = "W_" + UserID


            for (i = 0; i <= UpdateDetails.Rows.Count - 1; i++)
            {
                // comment by chris 12-MAR-2010
                //update stock
                //myCmd.CommandText = "Inventory_Trans"
                //myCmd.CommandType = CommandType.StoredProcedure

                //Dim myPara As SqlParameter
                //myPara = New SqlParameter("@TransType", SqlDbType.Int)
                //myPara.Value = IIf(UpdateDetails.Rows[i].Item("FromInventory") = True, 2, 12)
                //myCmd.Parameters.Add(myPara)

                //myPara = New SqlParameter("@ShipNo", SqlDbType.Int)
                //myPara.Value = UpdateDetails.Rows[i].Item("ShipNo")
                //myCmd.Parameters.Add(myPara)

                //myPara = New SqlParameter("@ProdCode", SqlDbType.VarChar, 13)
                //myPara.Value = UpdateDetails.Rows[i].Item("ProdCode")
                //myCmd.Parameters.Add(myPara)

                //myPara = New SqlParameter("@Quantity", SqlDbType.Int)
                //myPara.Value = UpdateDetails.Rows[i].Item("Quantity")
                //myCmd.Parameters.Add(myPara)

                //myPara = New SqlParameter("@UserID", SqlDbType.VarChar, 10)
                //myPara.Value = UserID
                //myCmd.Parameters.Add(myPara)

                //returncode = myCmd.ExecuteScalar()
                //myCmd.Parameters.Clear()

                //If returncode = 9 Then
                //    myTrans.Rollback()
                //    Return "Not enough stock ! No record is updated !"
                //End If

                //update awb
                SQL = "Update AWB SET AWB = @AWB" + " WHERE ShipNo = @ShipNo";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@AWB", UpdateDetails.Rows[i]["AWB"]);
                myCmd.Parameters.Add("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                myCmd.ExecuteNonQuery();

                //insert shiplog (update status)
                string txtAWB = null;
                if (Courier == "KFI" & UpdateDetails.Rows[i]["AWB"] == "BULK")
                {
                    txtAWB = "Received By Courier on " + LogDate.ToString("yyyy/MM/dd") + " AWB: BULK";
                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, 65, @LogDate, 'System', @AWB)";
                }
                else
                {
                    txtAWB = "Received By Courier on " + LogDate.ToString("yyyy/MM/dd") + " AWB: " + UpdateDetails.Rows[i]["AWB"].ToString();
                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, 50, @LogDate, 'System', @AWB)";
                }

                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                myCmd.Parameters.Add("@LogDate", LogDate);
                myCmd.Parameters.Add("@AWB", txtAWB);
                myCmd.ExecuteNonQuery();

                //update LastModified in shipheader
                SQL = "UPDATE ShipHeader SET LastModified = getdate()" + " WHERE ShipNo = @ShipNo";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                myCmd.ExecuteNonQuery();

                //update updateflag for done in WMS_Shipment
                SQL = "UPDATE WMS_Shipment SET UpdateFlag = 1, UpdateDate = getdate()" + " WHERE ShipNo = @ShipNo AND CONVERT(varchar(10), CreateDate, 111) = @chkDate" + " AND BatchNo = @BatchNo AND [Type] = 2";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                myCmd.Parameters.Add("@chkDate", chkDate);
                myCmd.Parameters.Add("@BatchNo", BatchNo);
                myCmd.ExecuteNonQuery();

                myCmd.Parameters.Clear();
            }

            myTrans.Commit();
            return "";

        }
        catch (Exception e)
        {
            myTrans.Rollback();
            return "Error occurred !";
        }
        finally
        {
            if (myConn.State != ConnectionState.Closed)
            {
                myConn.Close();
            }
        }

    }

    private string BulkUnpackAdd(DataSet UpdateDetails, string UserID, int Batchno)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        int i = 0;
        int returncode = 0;
        string SQL = null;


        try
        {


            for (i = 0; i <= UpdateDetails.Tables[0].Rows.Count - 1; i++)
            {
                //'comment by chris 12-MAR-2010
                //update stock
                //myCmd.CommandText = "Inventory_TransPending"
                //myCmd.CommandType = CommandType.StoredProcedure
                //myCmd.Parameters.Clear()

                //Dim myPara As SqlParameter
                //myPara = New SqlParameter("@TransType", SqlDbType.Int)
                //myPara.Value = IIf(UpdateDetails.Tables[0].Rows[i]("FromInventory") = 1, 52, 54)
                //myCmd.Parameters.Add(myPara)

                //myPara = New SqlParameter("@ShipNo", SqlDbType.Int)
                //myPara.Value = UpdateDetails.Tables[0].Rows[i]("ShipNo")
                //myCmd.Parameters.Add(myPara)


                //myPara = New SqlParameter("@ProdCode", SqlDbType.VarChar, 13)
                //myPara.Value = UpdateDetails.Tables[0].Rows[i]("ProdCode")
                //myCmd.Parameters.Add(myPara)

                //myPara = New SqlParameter("@Quantity", SqlDbType.Int)
                //myPara.Value = UpdateDetails.Tables[0].Rows[i]("Quantity")

                //myCmd.Parameters.Add(myPara)

                //myPara = New SqlParameter("@UserID", SqlDbType.VarChar, 10)
                //myPara.Value = UserID
                //myCmd.Parameters.Add(myPara)

                //returncode = myCmd.ExecuteScalar()
                //myCmd.Parameters.Clear()

                //If returncode = 9 Then
                //    myTrans.Rollback()
                //    Return 9

                //End If

                //update shipheader
                SQL = "Update ShipHeader Set Countrycode = '' " + "Where ShipNo = @ShipNo And " + "CountryCode <>  '' ";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                myCmd.ExecuteNonQuery();



                //insert shiplog (update status)
                SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, 23, @NDate , @UserID," + " @remark )";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;

                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                myCmd.Parameters.Add("@UserID", UserID);
                myCmd.Parameters.Add("@remark", UpdateDetails.Tables[0].Rows[i]["Wremark"]);
                myCmd.Parameters.Add("@NDate", System.DateTime.Now);
                myCmd.ExecuteNonQuery();


                //update updateflag for done in unpack bulkshipment

                SQL = "UPDATE WMS_Shipment SET UpdateFlag = 1," + " UpdateDate = getdate() WHERE ShipNo = @NShipno " + " and CONVERT(VARCHAR, CreateDate, 111) = @NDate2 " + " AND BatchNo = " + Batchno + " and UpdateFlag = 0 and [Type] = 3";

                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Add("@NShipno", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                myCmd.ExecuteNonQuery();


            }

            myTrans.Commit();
            return "0";
        }
        catch (Exception e)
        {
            try
            {
                myTrans.Rollback();

            }
            catch (SqlException ex)
            {
                if ((myTrans.Connection != null))
                {
                    return "9";
                }
            }
            return "9";
        }
        finally
        {
            if (myConn.State != ConnectionState.Closed)
            {
                myConn.Close();
            }
        }

    }

    private bool UpdateInventoryAndLog(decimal shipno, string userid, int newStatus, string userRemark, bool isOut, bool backToInventory, ref string returnString, ref string StockRemark, string status)
    {
        bool hasError = false;
        SqlConnection con = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand com = new SqlCommand();
        SqlDataReader dr = default(SqlDataReader);
        SqlTransaction tran = default(SqlTransaction);
        bool isFromInventory = false;
        string oldShipNo = null;
        int returncode = 0;
        string remark = null;
        int i = 0;
        ArrayList ProductList = new ArrayList();
        string prodcode = null;
        SqlCommand tempCmd = new SqlCommand();
        string courierID = null;

        //Check the shipment's product code and check if the product should 
        //be taken or restocked to inventory or reserved inventory
        try
        {
            com.Connection = con;
            com.CommandText = "Select ProdCode, Quantity, FromInventory From ShipDetail Where ShipNo = @ShipNo";
            com.Parameters.Add("@ShipNo", shipno);
            con.Open();

            //dr = com.ExecuteReader(CommandBehavior.CloseConnection)
            dr = com.ExecuteReader();
            if (dr.Read() == true)
            {
                isFromInventory = (bool)dr[2];
                prodcode = (string)dr[0];
            }
            else
            {
                throw new Exception("Shipment detail not found in database. No update will be made. Please contact MIS.");
            }
            dr.Close();

            //Check if the shipment is a reship shipment
            if (isFromInventory == false)
            {
                com.CommandText = "Select OldShipNo From ShipChange Where NewShipNo = @ShipNo";
                com.Parameters.Clear();
                com.Parameters.Add("@ShipNo", shipno);
                //dr = com.ExecuteReader(CommandBehavior.CloseConnection);
                dr = com.ExecuteReader();
                if (dr.Read() == true)
                {
                    //oldShipNo = (string)dr[0];
                    oldShipNo = dr[0].ToString();
                }
                else
                {
                    oldShipNo = "";
                }
            }

            dr.Close();

        }
        catch (Exception ex)
        {
            hasError = true;
            returnString = ex.Message;
        }
        finally
        {
            if (con.State != ConnectionState.Closed)
            {
                con.Close();
            }
        }

        if (hasError == true)
        {
            return false;
        }

        try
        {
            con = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            con.Open();

            tran = con.BeginTransaction(IsolationLevel.ReadCommitted);
            com.Transaction = tran;
            tran.Save("CheckPoint");

            if (returncode == 9 & status != "52")
            {
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = "jsp_addShipLog";

                com.Parameters.Clear();
                com.Parameters.Add("@ShipNo", shipno);
                com.Parameters.Add("@UserID", userid);
                com.Parameters.Add("@StatusID", 109);

                remark = "Invalid TC Type";

            }
            else
            {
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = "jsp_addShipLog";

                com.Parameters.Clear();
                com.Parameters.Add("@ShipNo", shipno);
                com.Parameters.Add("@UserID", userid);

                if (isOut == true)
                {
                    if (returncode == 9 & status != "52")
                    {
                        com.Parameters.Add("@StatusID", 51);
                        if (isFromInventory == true)
                        {
                            remark = "No stock of " + prodcode + " in inventory.";
                        }
                        else
                        {
                            remark = "No stock of " + prodcode + " in reserved inventory.";
                        }

                    }
                    else
                    {
                        //By Ivan on 20040223 to Update Shipment Addr
                        tempCmd.Connection = con;


                        tempCmd.CommandText = "Update ShipHeader " + "Set Addr1 = B.Addr1, " + "Addr2 = B.Addr2, " + "City = B.City, " + "ZipCode = B.ZipCode, " + "State = B.State, " + "CountryCode = IsNull(B.CountryCode, ''), " + "ContactNo_Home = Case when IsNull(Y.ContactNo, '') = '' then Isnull(C.ContactNo, '') Else IsNull(Y.ContactNo, '') End,  " + "ContactNo_Mobile = Case when IsNull(I.ContactNo, '')= '' Then Isnull(E.ContactNo, '') Else IsNull(I.ContactNo, '') End, " + "ContactNo_Office = IsNull(D.ContactNo, '')," + "RecipientName = " + "Case  When F.Nature = 'I' Then " + "         IsNull(G.CheckName, '') " + "Else " + "         IsNull(H.CompanyName, '') " + "End " + "From ShipHeader A " + "Left outer join (Select tco,addrtype,addr1,addr2,city,zipcode,state,countrycode From gqnet.dbo.TCOAddress with(index(PK_TCOAddress), NOLOCK) Where AddrType = 2) B " + "On A.TCO = B.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 0) C " + "On A.TCO = C.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 2) D " + "On A.TCO = D.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 1) E " + "On A.TCO = E.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 4) Y  " + "ON A.TCO = Y.TCO " + "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 5) I " + "ON A.TCO = I.TCO " + "Left outer join TCOwner F " + "On A.TCO = F.TCO " + "Left outer join (Select tco, checkname From gqnet.dbo.TCONameIndividual with(index(PK_TCONameIndividual), NOLOCK)) G " + "On A.TCO = G.TCO " + "Left outer join (Select tco, companyname From gqnet.dbo.TCONameCorporate  with(index(PK_TCONameCorporate), NOLOCK)) H " + "On A.TCO = H.TCO " + "Where A.ShipNo = @ShipNo And " + "A.CountryCode = '' ";

                        tempCmd.Parameters.Clear();
                        tempCmd.Parameters.Add("@ShipNo", shipno);
                        tempCmd.Transaction = tran;
                        tempCmd.ExecuteNonQuery();

                        if (newStatus == 4)
                        {
                            //    com.Parameters.Add("@StatusID", 4)

                            //    Dim awb As String
                            //    tempCmd.CommandType = CommandType.StoredProcedure
                            //    tempCmd.CommandText = "jsp_getNextAWBNo"
                            //    tempCmd.Transaction = tran

                            //    courierID = userRemark
                            //    tempCmd.Parameters.Clear()
                            //    tempCmd.Parameters.Add("@CourierID", courierID)

                            //    awb = tempCmd.ExecuteScalar
                            //    If awb = 0 Then
                            //        Throw New Exception("No unused airway bill left for courier '" + courierID + "'")
                            //    End If

                            //    tempCmd.CommandText = "jsp_addNewAWB"
                            //    tempCmd.Parameters.Clear()
                            //    tempCmd.Parameters.Add("@ShipNo", shipno)
                            //    tempCmd.Parameters.Add("@AWB", awb)
                            //    tempCmd.ExecuteNonQuery()

                            //    remark = courierID + " " & awb
                        }
                        else
                        {
                            com.Parameters.Add("@StatusID", newStatus);

                            if (newStatus == 52)
                            {
                                tempCmd.CommandType = CommandType.StoredProcedure;
                                tempCmd.CommandText = "jsp_addNewAWB";
                                tempCmd.Transaction = tran;
                                tempCmd.Parameters.Clear();
                                tempCmd.Parameters.Add("@ShipNo", shipno);
                                tempCmd.Parameters.Add("@CourierID", userRemark);
                                tempCmd.ExecuteNonQuery();
                                remark = "Package Ready. Waiting for courier to pick up.";
                            }
                            else
                            {
                                remark = userRemark + " picked up the product";
                            }
                        }
                    }

                }
                else
                {
                    com.Parameters.Add("@StatusID", newStatus);

                    tempCmd.Connection = con;
                    tempCmd.CommandType = CommandType.Text;
                    tempCmd.CommandText = "Update ShipDetail " + "set FromInventory = @FromInventory " + "Where shipno = @ShipNo";
                    tempCmd.Parameters.Clear();
                    tempCmd.Parameters.Add("@FromInventory", backToInventory);
                    tempCmd.Parameters.Add("@ShipNo", shipno);
                    tempCmd.Transaction = tran;
                    tempCmd.ExecuteNonQuery();

                    if (newStatus == 102)
                    {
                        tempCmd.CommandText = "Update ShipHeader " + "set ReturnAWB = @ReturnAWB " + "Where shipno = @ShipNo";
                        tempCmd.Parameters.Clear();
                        tempCmd.Parameters.Add("@ReturnAWB", userRemark);
                        tempCmd.Parameters.Add("@ShipNo", shipno);
                        tempCmd.ExecuteNonQuery();

                        remark = userRemark;
                    }
                    else
                    {
                        remark = userRemark;
                    }
                }
            }

            com.Parameters.Add("@Remark", remark);
            com.ExecuteNonQuery();
            tran.Commit();
        }
        catch (Exception ex)
        {
            if (con.State == ConnectionState.Open)
            {
                tran.Rollback("CheckPoint");
            }
            hasError = true;
            returnString = ex.Message;
        }
        finally
        {
            if (con.State != ConnectionState.Closed)
            {
                con.Close();
            }
        }

        if (hasError)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    private bool CheckBulkUnpackDuplicate(int Batchno, string Type)
    {
        SqlConnection myConnection = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        string SQL = null;
        System.DateTime DateNow = DateTime.Now;

        SQL = "SELECT ShipNo, Count(*) AS Total FROM WMS_Shipment with(nolock)" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate  AND BatchNo = @BatchNo " + "AND UpdateFlag = 0 and [Type] = @Type GROUP BY ShipNo HAVING Count(*) > 1 ";

        SqlCommand myCommand = new SqlCommand(SQL, myConnection);

        myCommand.Parameters.Add("@BatchNo", Batchno);
        myCommand.Parameters.Add("@Type", Type);
        myCommand.Parameters.Add("@NDate", System.DateTime.Now.ToString("yyyy/MM/dd"));
        myCommand.CommandType = CommandType.Text;

        myConnection.Open();
        SqlDataReader result = myCommand.ExecuteReader(CommandBehavior.CloseConnection);

        if (result.Read())
        {
            result.Close();
            return false;
        }
        else
        {
            result.Close();
            return true;
        }
    }

    private bool ShipInsert(DataSet BulkShip, int FromWarehouse, int ToWarehouse, ref string BatchNo, string UserID, string remark, string Type)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlCommand myCmd = new SqlCommand();
        SqlTransaction myTrans = myConn.BeginTransaction();
        int i = 0;
        string SQL = null;

        System.DateTime DateNow = DateTime.Now;

        //change userid on 2009.02.02
        // UserID = "W_" + UserID

        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        try
        {
            SQL = "SELECT MAX(Batchno) FROM WMS_Shipment with(Nolock)" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @Ndate and [Type] = @NType ";
            myCmd.CommandText = SQL;
            myCmd.Parameters.Add("@Ndate", DateTime.Now.ToString("yyyy/MM/dd"));
            myCmd.Parameters.Add("@NType", Type);
            myCmd.CommandType = CommandType.Text;

            //BatchNo = (Information.IsDBNull(myCmd.ExecuteScalar) ? 0 : myCmd.ExecuteScalar) + 1;
            var tmpBatchNo = myCmd.ExecuteScalar() == DBNull.Value ? 0 : Convert.ToInt32(myCmd.ExecuteScalar());
            BatchNo = (tmpBatchNo + 1).ToString();

            myCmd.Parameters.Clear();

            for (i = 0; i <= BulkShip.Tables[0].Rows.Count - 1; i++)
            {
                myCmd.CommandText = "WMS_WarehouseShipAdd";
                myCmd.CommandType = CommandType.StoredProcedure;
                myCmd.Parameters.Add("@ShipNo", BulkShip.Tables[0].Rows[i]["ShipNo"]);
                if (Type == "3")
                {
                    myCmd.Parameters.Add("@ProdCode", BulkShip.Tables[0].Rows[i]["ProdCode"]);
                }
                else
                {
                    myCmd.Parameters.Add("@ProdCode", "");
                }
                myCmd.Parameters.Add("@WarehouseFrom", FromWarehouse);
                myCmd.Parameters.Add("@WarehouseTo", ToWarehouse);

                myCmd.Parameters.Add("@BatchNo", BatchNo);
                myCmd.Parameters.Add("@UserID", UserID);
                if (Type == "4")
                {
                    myCmd.Parameters.Add("@remark", remark);
                }
                else
                {
                    myCmd.Parameters.Add("@remark", BulkShip.Tables[0].Rows[i]["remark"]);
                }

                myCmd.Parameters.Add("@Type", Type);
                myCmd.ExecuteNonQuery();
                myCmd.Parameters.Clear();
            }

            myTrans.Commit();
            return true;
        }
        catch (Exception ex)
        {
            try
            {
                myTrans.Rollback();
            }
            catch (SqlException e)
            {
                if ((myTrans.Connection != null))
                {
                    return false;
                }
            }
            return false;
        }
        finally
        {
            if (myConn.State != ConnectionState.Closed)
            {
                myConn.Close();
            }
        }

    }

    private DataSet ShipmentAmendUpdate(System.Xml.XmlDocument BulkShip, string Userid)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            SqlCommand myCmd = new SqlCommand("Inventory_ShipmentAmendUpdate", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@ShipList", BulkShip.InnerXml);
            myCmd.Parameters.Add("@Userid", Userid);

            myCmd.CommandTimeout = 6000;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs, "0");
            return myDs;

        }
        catch (Exception ex)
        {
            return null;
        }
        finally
        {
            myConn.Close();
        }

    }

    public DataSet CheckUnPackBulkData(DataSet ShipUnPackTable)
    {
        int i = 0;

        DataSet Ds = new DataSet();
        DataSet rtnDs = new DataSet();
        DataTable Dt = new DataTable();

        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("Prodcode", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        DataRow tmpRow = default(DataRow);

        rtnDs.Tables.Add(Dt);

        for (i = 0; i <= ShipUnPackTable.Tables[0].Rows.Count - 1; i++)
        {
            var shipno = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"] == DBNull.Value ? 0 : Convert.ToInt32(ShipUnPackTable.Tables[0].Rows[i]["ShipNo"]);
            var wshipno = Convert.ToInt32(ShipUnPackTable.Tables[0].Rows[i]["WShipNo"]);

            if (ShipUnPackTable.Tables[0].Rows[i]["ShipNo"] == DBNull.Value || (shipno != wshipno))
            {
                tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["WShipNo"];
                tmpRow["Prodcode"] = ShipUnPackTable.Tables[0].Rows[i]["WProdcode"];
                tmpRow["ErrorCode"] = "101";
                rtnDs.Tables[0].Rows.Add(tmpRow);
            }
            else
            {


                //check if Shipment pack status 

                if (Convert.ToInt32(ShipUnPackTable.Tables[0].Rows[i]["statusid"]) != 52)
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["Prodcode"] = ShipUnPackTable.Tables[0].Rows[i]["Prodcode"];
                    tmpRow["ErrorCode"] = "103";
                    rtnDs.Tables[0].Rows.Add(tmpRow);

                }



                //check the warehouseid 

                // If ShipUnPackTable.Tables[0].Rows[i]("warehouseid") <> 1 Or ShipUnPackTable.Tables[0].Rows[i]("warehouseid") <> 102 Then

                if (CheckvalidWarehouse(Convert.ToInt32(ShipUnPackTable.Tables[0].Rows[i]["warehouseid"])) == false)
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["Prodcode"] = ShipUnPackTable.Tables[0].Rows[i]["Prodcode"];
                    tmpRow["ErrorCode"] = "104";
                    rtnDs.Tables[0].Rows.Add(tmpRow);

                }


                if (ShipUnPackTable.Tables[0].Rows[i]["WProdcode"] != ShipUnPackTable.Tables[0].Rows[i]["Prodcode"])
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["Prodcode"] = ShipUnPackTable.Tables[0].Rows[i]["Prodcode"];
                    tmpRow["ErrorCode"] = "102";
                    rtnDs.Tables[0].Rows.Add(tmpRow);

                }



            }

        }

        return rtnDs;

    }

    public DataSet checkshipinfo(decimal Shipno)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        string SQL = null;

        SQL = "select Prodcode  , Quantity , FromInventory , warehouseid  from shipheader a with(nolock)" + " inner join shipdetail b with(nolock) on a.shipno = b.shipno where a.shipno = @Shipno  ";

        SqlCommand myCmd = new SqlCommand(SQL, myConn);

        myCmd.Parameters.Add("@Shipno", SqlDbType.Decimal);
        myCmd.Parameters["@Shipno"].Value = Shipno;

        SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
        DataSet myDs = new DataSet();

        myDataAdapter.Fill(myDs);
        return myDs;

    }

    public bool CheckShipNormalOS(int Shipno)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            SqlCommand myCmd = new SqlCommand("select * from Latestshiplog a with(nolock) " + "where statusid in (select statusid from statusmapping with(nolock) " + "where [Group] = 'Normal Outstanding') and a.shipno = @shipno ", myConn);
            myCmd.CommandType = CommandType.Text;

            myCmd.Parameters.Add("@Shipno", Shipno);

            SqlDataReader Result = default(SqlDataReader);

            Result = myCmd.ExecuteReader(CommandBehavior.CloseConnection);

            if (Result.Read())
            {
                Result.Close();
                return true;
            }
            else
            {
                Result.Close();
                return false;
            }

        }
        catch (Exception ex)
        {
            AddErrorLog("", "", "WMSWebService", "Internal WS Err Msg - CheckShipNormalOS: " + ex.Message);
            return false;
        }
        finally
        {
            myConn.Close();
        }
    }

    public DataSet CheckUpdateWarehouseData(DataSet ShipUnPackTable, int Fromwarehouse, int Towarehouse)
    {


        int i = 0;
        int j = 0;

        DataSet Ds = new DataSet();
        DataSet rtnDs = new DataSet();
        DataTable Dt = new DataTable();

        Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
        DataRow tmpRow = default(DataRow);
        rtnDs.Tables.Add(Dt);


        for (i = 0; i <= ShipUnPackTable.Tables[0].Rows.Count - 1; i++)
        {
            if (ShipUnPackTable.Tables[0].Rows[i]["ShipNo"] == DBNull.Value)
            {
                tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"];
                tmpRow["ErrorCode"] = "102";
                rtnDs.Tables[0].Rows.Add(tmpRow);

            }
            else
            {
                //check fromwarehouse + toWarehouse 
                if (Checkwarehouse(Fromwarehouse) == false || Checkwarehouse(Towarehouse) == false)
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["ErrorCode"] = "106";
                    rtnDs.Tables[0].Rows.Add(tmpRow);
                }


                //check if Shipment status normal OS + return  

                if (CheckwarehouseShipno(Convert.ToInt32(ShipUnPackTable.Tables[0].Rows[i]["ShipNo"]), Fromwarehouse) == false)
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["ErrorCode"] = "102";
                    rtnDs.Tables[0].Rows.Add(tmpRow);
                }


                //check the warehouseid 

                DataSet ds1 = default(DataSet);
                ds1 = checkshipinfo(Convert.ToDecimal(ShipUnPackTable.Tables[0].Rows[i]["ShipNo"]));
                if (Convert.ToInt32(ds1.Tables[0].Rows[j]["warehouseid"]) != Fromwarehouse)
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["ErrorCode"] = "103";
                    rtnDs.Tables[0].Rows.Add(tmpRow);
                }


            }

        }

        return rtnDs;

    }

    private DataSet Checkwarehouseid(string Shipno)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        string SQL = null;
        SQL = "SELECT * FROM Shipheader with(Nolock) where shipno = @Shipno";


        SqlCommand myCmd = new SqlCommand(SQL, myConn);
        //change by mandy on 2006.01
        // myCmd.Parameters.Add("@Shipno", Shipno)

        myCmd.Parameters.Add("@Shipno", SqlDbType.Decimal);
        myCmd.Parameters["@Shipno"].Value = Shipno;


        SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);

        DataSet myDs = new DataSet();
        myCmd.CommandTimeout = 500;
        myDataAdapter.Fill(myDs);
        return myDs;
    }

    public bool CheckwarehouseShipno(int Shipno, int Fromwarehouse)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();

        try
        {
            SqlCommand myCmd = new SqlCommand("select * from Latestshiplog a with(nolock) inner join shipheader b with(nolock) on a.shipno = b.shipno " + "where statusid in (select statusid from statusmapping with(nolock) " + "where [Group] in ( 'Normal Outstanding', 'Held Shipments', 'Returned Outstanding' ) ) and a.shipno = @shipno and b.warehouseid = @warehouseid ", myConn);
            myCmd.CommandType = CommandType.Text;

            myCmd.Parameters.Add("@Shipno", Shipno);
            myCmd.Parameters.Add("@warehouseid", Fromwarehouse);
            SqlDataReader Result = default(SqlDataReader);

            Result = myCmd.ExecuteReader(CommandBehavior.CloseConnection);

            if (Result.Read())
            {
                Result.Close();
                return true;
            }
            else
            {
                Result.Close();
                return false;
            }

        }
        catch (Exception ex)
        {
            AddErrorLog("", "", "WMSWebService", "Internal WS Err Msg - CheckwarehouseShipno: " + ex.Message);
            return false;
        }
        finally
        {
            myConn.Close();
        }
    }

    private DataSet GetStockCard(string ProdCode, System.DateTime DateFrom, System.DateTime DateTo, string warehouseid)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlCommand myCmd = default(SqlCommand);

        myCmd = new SqlCommand("Inventory_StockCard", myConn);
        myCmd.CommandType = CommandType.StoredProcedure;

        SqlParameter myPara = default(SqlParameter);
        //debbie change to 13
        myPara = new SqlParameter("@ProdCode", SqlDbType.VarChar, 13);
        myPara.Value = ProdCode;
        myCmd.Parameters.Add(myPara);

        myPara = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        myPara.Value = DateFrom;
        myCmd.Parameters.Add(myPara);

        myPara = new SqlParameter("@DateTo", SqlDbType.DateTime);
        myPara.Value = DateTo;
        myCmd.Parameters.Add(myPara);

        myPara = new SqlParameter("@warehouseid", SqlDbType.Int);
        myPara.Value = warehouseid;
        myCmd.Parameters.Add(myPara);

        SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
        DataSet myDs = new DataSet();

        myDataAdapter.Fill(myDs);
        myCmd.CommandTimeout = 6000;
        return myDs;
    }

    private string UpdateWarehouse(DataSet UpdateDetails, string UserID, int Towarehouse, string remark)
    {

        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        myConn.Open();
        SqlTransaction myTrans = myConn.BeginTransaction();
        SqlCommand myCmd = new SqlCommand();
        myCmd.Connection = myConn;
        myCmd.Transaction = myTrans;

        int i = 0;
        int returncode = 0;
        string SQL = null;
        string ToDescription = null;



        SqlDataReader dr = default(SqlDataReader);
        decimal shipno = default(decimal);
        int logno = 0;
        int statusid = 0;
        string Description = null;
        string Lremark = null;


        try
        {
            //get warehouse description 

            SQL = "Select Description from validwarehouse with(Nolock) where warehouseid = @Towarehouse";
            myCmd.CommandText = SQL;
            myCmd.CommandType = CommandType.Text;
            myCmd.Parameters.Clear();
            myCmd.Parameters.Add("@Towarehouse", Towarehouse);

            ToDescription = (string)myCmd.ExecuteScalar();
            //  myCmd.ExecuteNonQuery()



            for (i = 0; i <= UpdateDetails.Tables[0].Rows.Count - 1; i++)
            {

                //get shipment information 

                SQL = "Select a.Shipno , logno ,  statusid , description as Fromwarehouse , b.remark from shipheader a with(nolock) " + " inner join latestshiplog b with(nolock) on a.shipno = b.shipno left outer join validwarehouse h with(nolock) on a.warehouseid = h.warehouseid " + " where a.shipno = @shipno";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", UpdateDetails.Tables[0].Rows[i]["Shipno"]);

                dr = myCmd.ExecuteReader();

                try
                {

                    if (dr.Read())
                    {
                        shipno = Convert.ToDecimal(dr[0]);
                        logno = Convert.ToInt32(dr[1]);
                        statusid = Convert.ToInt32(dr[2]);
                        Description = dr[3].ToString();
                        Lremark = dr[4].ToString();

                    }

                }
                catch (Exception ex)
                {
                }
                dr.Close();

                //add by chris.auyeung
                //to handle the case for change warehouse after reship
                //insert shiplog (update status)
                SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@Shipno, 250, @Date , @UserID ," + " 'From ' + @Fromwarehouse  + ' to ' +  @Towarehouse  + ' ' + @Wremark )";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();

                myCmd.Parameters.Add("@Shipno", shipno);
                myCmd.Parameters.Add("@UserID", UserID);
                myCmd.Parameters.Add("@Fromwarehouse", Description);
                myCmd.Parameters.Add("@Towarehouse", ToDescription);
                myCmd.Parameters.Add("@Date", System.DateTime.Now);
                myCmd.Parameters.Add("@Wremark", remark);
                myCmd.ExecuteNonQuery();



                SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@Shipno, 23, @Date , @UserID ," + " 'From ' + @Fromwarehouse  + ' to ' +  @Towarehouse  + ' ' + @Wremark )";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();

                myCmd.Parameters.Add("@Shipno", shipno);
                myCmd.Parameters.Add("@UserID", UserID);
                myCmd.Parameters.Add("@Fromwarehouse", Description);
                myCmd.Parameters.Add("@Towarehouse", ToDescription);
                myCmd.Parameters.Add("@Date", System.DateTime.Now);
                myCmd.Parameters.Add("@Wremark", remark);
                myCmd.ExecuteNonQuery();

                if (!(statusid == 23 | statusid == 51 | statusid == 54))
                {
                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@Shipno, @StatusID, @Date , @UserID," + " @Remark  )";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@Shipno", shipno);
                    myCmd.Parameters.Add("@StatusID", statusid);
                    myCmd.Parameters.Add("@UserID", UserID);
                    myCmd.Parameters.Add("@Date", System.DateTime.Now);
                    myCmd.Parameters.Add("@Remark", Lremark);
                    myCmd.ExecuteNonQuery();
                }


                //Comment by chris auyeung
                //'insert shiplog (update status)
                //If statusid = 23 Then
                //    'insert shiplog (update status)
                //    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" & _
                //     " VALUES(@Shipno, 250, @Date , @UserID ," & _
                //    " 'From ' + @Fromwarehouse  + ' to ' +  @Towarehouse  + ' ' +  @UserID + ' ' + @Date + ' ' + @Wremark )"
                //    myCmd.CommandText = SQL
                //    myCmd.CommandType = CommandType.Text
                //    myCmd.Parameters.Clear()

                //    myCmd.Parameters.Add("@Shipno", shipno)
                //    myCmd.Parameters.Add("@UserID", UserID)
                //    myCmd.Parameters.Add("@Fromwarehouse", Description)
                //    myCmd.Parameters.Add("@Towarehouse", ToDescription)
                //    myCmd.Parameters.Add("@Date", Date.Now)
                //    myCmd.Parameters.Add("@Wremark", remark)
                //    myCmd.ExecuteNonQuery()



                //    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" & _
                //                         " VALUES(@Shipno, 23, @Date , @UserID," & _
                //                        " ''  )"
                //    myCmd.CommandText = SQL
                //    myCmd.CommandType = CommandType.Text
                //    myCmd.Parameters.Clear()
                //    myCmd.Parameters.Add("@Shipno", shipno)
                //    myCmd.Parameters.Add("@UserID", UserID)
                //    myCmd.Parameters.Add("@Date", Date.Now)
                //    myCmd.ExecuteNonQuery()

                //Else
                //    SQL = "Update Shiplog Set Remark =  @remark + " & _
                //         " ' From ' + @Fromwarehouse + ' to ' + @Towarehouse + ' ' + @UserID + ' ' + @Date + ' ' + @Wremark" & _
                //        " where Logno = @Logno  and Shipno = @Shipno  "
                //    myCmd.CommandText = SQL
                //    myCmd.CommandType = CommandType.Text
                //    myCmd.Parameters.Clear()
                //    myCmd.Parameters.Add("@remark", Lremark)
                //    myCmd.Parameters.Add("@Fromwarehouse", Description)
                //    myCmd.Parameters.Add("@Towarehouse", ToDescription)
                //    myCmd.Parameters.Add("@UserID", UserID)
                //    myCmd.Parameters.Add("@Logno", logno)
                //    myCmd.Parameters.Add("@Shipno", shipno)
                //    myCmd.Parameters.Add("@Date", Date.Now)
                //    myCmd.Parameters.Add("@Wremark", remark)
                //    myCmd.ExecuteNonQuery()

                //    SQL = "Update Latestshiplog Set Remark =  @remark + " & _
                //          " ' From ' + @Fromwarehouse + ' to ' + @Towarehouse + ' ' + @UserID + ' ' + @Date + ' ' + @Wremark" & _
                //         " where Logno = @Logno  and Shipno = @Shipno  "
                //    myCmd.CommandText = SQL
                //    myCmd.CommandType = CommandType.Text
                //    myCmd.Parameters.Clear()
                //    myCmd.Parameters.Add("@remark", Lremark)
                //    myCmd.Parameters.Add("@Fromwarehouse", Description)
                //    myCmd.Parameters.Add("@Towarehouse", ToDescription)
                //    myCmd.Parameters.Add("@UserID", UserID)
                //    myCmd.Parameters.Add("@Logno", logno)
                //    myCmd.Parameters.Add("@Shipno", shipno)
                //    myCmd.Parameters.Add("@Date", Date.Now)
                //    myCmd.Parameters.Add("@Wremark", remark)
                //    myCmd.ExecuteNonQuery()
                //End If



                //update shipheader
                SQL = "Update ShipHeader Set warehouseid = @warehouseid " + "Where ShipNo = @ShipNo";
                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.Add("@ShipNo", shipno);
                myCmd.Parameters.Add("@warehouseid", Towarehouse);
                myCmd.ExecuteNonQuery();


            }

            myTrans.Commit();
            return "0";

        }
        catch (Exception e)
        {
            try
            {
                myTrans.Rollback();

            }
            catch (SqlException ex)
            {
                if ((myTrans.Connection != null))
                {
                    return "9";
                }
            }
            return "9";
        }
        finally
        {
            if (myConn.State != ConnectionState.Closed)
            {
                myConn.Close();
            }
        }

    }

    public bool Checkwarehouse(int warehouseid)
    {
        SqlConnection myConnection = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        string SQL = null;
        try
        {
            SQL = "Select * from validwarehouse with(Nolock)  where warehouseid =  @warehouseid  ";
            SqlCommand myCommand = new SqlCommand(SQL, myConnection);
            myCommand.Parameters.Add("@warehouseid", warehouseid);

            myCommand.CommandType = CommandType.Text;
            myConnection.Open();

            SqlDataReader result = myCommand.ExecuteReader(CommandBehavior.CloseConnection);


            if (result.Read())
            {
                result.Close();
                return true;
            }
            else
            {
                result.Close();
                return false;
            }

        }
        catch (Exception ex)
        {
            if (myConnection.State != ConnectionState.Closed)
            {
                myConnection.Close();
            }

            return false;
        }

    }

    public class CheckResult
    {
        private string Courier;
        private string Status;
        private string ProdCode;
        public string ReturnCourier
        {
            get { return Courier; }
            set { Courier = value; }
        }
        public string ReturnStatus
        {
            get { return Status; }
            set { Status = value; }
        }
        public string ReturnProdCode
        {
            get { return ProdCode; }
            set { ProdCode = value; }
        }
    }

    [WebMethod()]
    public string wsShipRemarkAmendPOD(string Password, int WarehouseID, string UserID, DataSet ShipReturnTable)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationSettings.AppSettings["Inventory"]);
        SqlTransaction myTrans = default(SqlTransaction);
        myConn.Open();

        try
        {
            myTrans = myConn.BeginTransaction();

            //-- Check Password --'
            if (!IsPasswordValid(Password))
            {
                return "100";
            }

            if (CheckvalidWarehouse(WarehouseID) == false)
            {
                return "101";
            }

            if (string.IsNullOrEmpty(UserID.Trim()))
            {
                return "102";
            }

            //to convert the dataset to xml format
            System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
            System.Xml.XmlNode xmlNodeRoot = default(System.Xml.XmlNode);

            xmlDoc.AppendChild(xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
            xmlNodeRoot = xmlDoc.FirstChild;

            foreach (DataRow dr in ShipReturnTable.Tables[0].Rows)
            {
                System.Xml.XmlNode xmlNewNode = default(System.Xml.XmlNode);
                xmlNewNode = xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");
                System.Xml.XmlAttribute xmlAttribute = default(System.Xml.XmlAttribute);
                xmlAttribute = xmlDoc.CreateAttribute("remark");
                xmlAttribute.Value = (String)dr["remark"];
                xmlNewNode.Attributes.Append(xmlAttribute);

                xmlNewNode.InnerText = dr["ShipNo"].ToString();
                xmlNodeRoot.AppendChild(xmlNewNode);

            }

            DataSet myErrorCheck = ShipmentAmendCheck(xmlDoc, WarehouseID);

            if (myErrorCheck.Tables[0].Rows.Count > 0)
            {
                return "103";
            }

            //-- Check invalid ShipDetail --'

            if (ShipReturnTable.Tables[0].Rows.Count > 200 | ShipReturnTable.Tables[0].Rows.Count == 0)
            {
                return "104";
            }

            //-- Check duplicate number in the shipno list --'
            DataSet chkDupShipNo = CheckDuplicateShipNo(ShipReturnTable);

            if (chkDupShipNo.Tables[0].Rows.Count > 0)
            {
                return "105";
            }

            UserID = "W_" + UserID;

            //-- Update Remarks --'
            DataSet chkupdate = ShipmentAmendUpdate(xmlDoc, UserID);
            if (chkupdate.Tables[0].Rows.Count > 0)
            {
                myTrans.Commit();
                return "111";
            }
            else
            {
                return "110";
            }
        }
        catch (Exception ex)
        {
            myTrans.Rollback();
            AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsShipRemarkAmend: " + ex.Message);
            //-- Exception Error --'
            return "110";
        }
        finally
        {
            myConn.Close();
        }
    }


    public int InsertPOD(int userID, decimal shipNo, string awbNo, string recipientName, string deliveredDate, string deliveredTime, SqlConnection conn, SqlTransaction trans)
    {
        SqlCommand sqlquery = new SqlCommand("WMS_InsertPOD", conn, trans);
        sqlquery.CommandType = CommandType.StoredProcedure;

        sqlquery.Parameters.AddWithValue("@ShipNo", SqlDbType.Decimal).Value = shipNo;
        sqlquery.Parameters.AddWithValue("@AWBNo", SqlDbType.Text).Value = awbNo;
        sqlquery.Parameters.AddWithValue("@RecipientName", SqlDbType.Text).Value = recipientName;
        sqlquery.Parameters.AddWithValue("@DeliveredDate", SqlDbType.Date).Value = deliveredDate;
        sqlquery.Parameters.AddWithValue("@DeliveredTime", SqlDbType.Time).Value = deliveredTime.Replace(".", ":");
        sqlquery.Parameters.AddWithValue("@UserID", SqlDbType.Int).Value = userID;

        var result = sqlquery.ExecuteNonQuery();
        if (result > 0)
            return 1;
        else
            return 0;
    }

    [WebMethod]
    public string ProcessPOD(string Password, int WarehouseID, int UserID, string UserName, DataSet ds)
    {
        SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
        myConn.Open();

        SqlTransaction myTrans = myConn.BeginTransaction();
        try
        {

            if (!IsPasswordValid(Password))
                return "100";

            if (CheckvalidWarehouse(WarehouseID) == false)
                return "101";

            if (string.IsNullOrEmpty(UserName.Trim()))
                return "102";


            Boolean isError = false;

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                long shipNo = Convert.ToInt64(dr["ShipNo"]);
                string awb = dr["AWB"].ToString();
                string recipientName = dr["RecipientName"].ToString();
                string deliveredDate = dr["DeliveredDate"].ToString();
                string deliveredTime = dr["DeliveredTime"].ToString();

                int result = InsertPOD(UserID, shipNo, awb, recipientName, deliveredDate, deliveredTime, myConn, myTrans);

                if (result == 0)
                {
                    isError = true;
                    break;
                }
            }

            if (isError)
            {
                myTrans.Rollback();
                return "110";
            }
            else
            {
                myTrans.Commit();
                return "111";
            }
        }
        catch (Exception ex)
        {
            myTrans.Rollback();
            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "ProcessPOD", UserID, ex.Message);
            return "110";
        }
        finally
        {
            myConn.Close();
        }
    }

    [WebMethod]
    public DataSet CheckPOD(System.Xml.XmlDocument BulkShip, int warehouseid)
    {
        DataSet myDs = new DataSet();
        SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
        myConn.Open();

        try
        {
            SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
            sqlStatement.CommandType = CommandType.Text;
            sqlStatement.ExecuteNonQuery();

            SqlCommand myCmd = new SqlCommand("WMS_CheckPOD", myConn);
            myCmd.CommandType = CommandType.StoredProcedure;

            myCmd.Parameters.Add("@ShipList", BulkShip.InnerXml);
            myCmd.Parameters.Add("@warehouseid", warehouseid);

            myCmd.CommandTimeout = 6000;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            myDataAdapter.Fill(myDs, "0");
            return myDs;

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
}


