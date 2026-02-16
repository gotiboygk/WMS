//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     06-May-2011   James Zhan          functions where it is translated from VB
//     30-May-2011   James Zhan          Order Processing\Cancel Shipment
//     27-June-2011  Steven              Order Processing\Release Shipment
using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using System.Xml;
using System.Text;

namespace QI.BLL.Services
{
    /// <summary>
    /// Summary description for BusinessService
    /// Methods for local call of WMSWebService.
    /// </summary>
    public class BusinessService
    {
        public WMSMWebService WMSWebService;

        public BusinessService()
        {
            WMSWebService = new WMSMWebService();
            //
            // TODO: Add constructor logic here
            //
        }

        #region wsShipPack
        /// <summary>
        /// Check ShipPack status
        /// </summary>
        /// <param name="Password">ISM Password</param>
        /// <param name="CourierID">Courier ID</param>
        /// <param name="warehouseid">Warehouse ID</param>
        /// <param name="UserID">UserID</param>
        /// <param name="ShipPackTable"></param>
        /// <param name="cn">SQL Connection for possible Inventory DB update</param>
        /// <param name="tran">SQL Transaction for possible Inventory DB update</param>
        /// <returns>Return a dataset which contains error code or successful code</returns>
        public DataSet wsShipPack(String Password, String CourierID, int warehouseid, String UserID, DataSet ShipPackTable, SqlConnection cn, SqlTransaction tran)
        {
            //'error
            //'100 Invalid password
            //'101 Invalid ShipNo
            //'102 Different Product Code
            //'103 Invalid status
            //'104 Different courier
            //'105 Different warehouse
            //'106 Invalid TCType
            //'107 Invalid ShipOutDetail (empty or >100)
            //'108 Duplicate ShipNo
            //'109 Not enough stock
            //'110 Error

            CheckResult result = new CheckResult();
            int i;
            DataSet returnData;
            DataSet returnData1;
            DataSet returnData2;
            DataSet returnData3;

            bool chk = false;
            int Batchno = int.MinValue;

            DataRow tmpRow;
            DataSet Ds = new DataSet();
            DataSet rtnDs = new DataSet();
            DataTable Dt = new DataTable();

            try
            {
                //'change warehouse 
                //' warehouseid = 1

                if (!CheckvalidWarehouse(warehouseid))
                {
                    returnData = CreateBulkTable("105");
                    return returnData;
                }

                //'check password
                if (!IsPasswordValid(Password))
                {
                    returnData = CreateBulkTable("100");
                    return returnData;
                }
                //'check userid
                if (UserID.Trim() == "")
                {
                    returnData = CreateBulkTable("110");
                    return returnData;
                }

                //'change userid on 2009.02.02
                UserID = "W_" + UserID;

                //'check excess and empty record
                if (ShipPackTable.Tables[0].Rows.Count == 0 || ShipPackTable.Tables[0].Rows.Count > 101)
                {
                    returnData = CreateBulkTable("107");
                    return returnData;
                }

                //'check courier 
                if (CheckBulkDuplicate(0, CourierID.ToString(), "2"))
                {
                    returnData = CreateBulkTable("104");
                    return returnData;
                }

                //'Insert record
                if (BulkShipInsert(ShipPackTable, warehouseid.ToString(), ref Batchno, UserID.ToString(), "1", cn, tran))
                {
                    //'check Duplicate record
                    if (!CheckBulkDuplicate(Batchno, CourierID.ToString(), "1"))
                    {
                        returnData = CreateBulkTable("108");
                        return returnData;
                    }

                    returnData1 = CheckBulkData(ShipPackTable, warehouseid.ToString());

                    if (returnData1.Tables[0].Rows.Count > 0)
                    {
                        //'Error record
                        return returnData1;
                    }
                    else
                    {
                        //'IF OK check stock
                        returnData2 = BulkUpdateList(Batchno.ToString(), "1");

                        //''check if enough  quantity
                        //'If QueryService.CheckBulkStock(returnData2.Tables(0).Rows(0).Item("ProdCode"), _
                        //'                        returnData2.Tables(0).Rows(0).Item("Total"), _
                        //'                    returnData2.Tables(0).Rows(0).Item("FromInventory"), warehouseid) = 9 Then
                        Dt.Columns.Add(new DataColumn("ShipNo", typeof(String)));
                        Dt.Columns.Add(new DataColumn("Prodcode", typeof(String)));
                        Dt.Columns.Add(new DataColumn("ErrorCode", typeof(String)));

                        rtnDs.Tables.Add(Dt);
                        //'Commented CheckBulkStock by raymond chiu on 2010-03-11 
                        //'For i = 0 To returnData2.Tables(0).Rows.Count - 1
                        //'    If QueryService.CheckBulkStock(returnData2.Tables(0).Rows(i).Item("ProdCode"), _
                        //'                    returnData2.Tables(0).Rows(i).Item("Total"), _
                        //'                returnData2.Tables(0).Rows(i).Item("FromInventory"), warehouseid) = 9 Then
                        //'        tmpRow = Dt.NewRow
                        //'        tmpRow.Item("ShipNo") = 0
                        //'        tmpRow.Item("Prodcode") = returnData2.Tables(0).Rows(i).Item("Prodcode")
                        //'        tmpRow.Item("ErrorCode") = "109"
                        //'        rtnDs.Tables(0).Rows.Add(tmpRow)
                        //'    End If
                        //'Next

                        if (rtnDs.Tables[0].Rows.Count > 0)
                        {
                            return rtnDs;
                        }
                        else
                        {
                            //' process update
                            returnData3 = BulkUpdateList(Batchno.ToString(), "2");

                            if ((AddBulkTrans(returnData3, UserID.ToString(), CourierID.ToString(), Batchno, cn, tran)) == "9")
                            {
                                returnData = CreateBulkTable("110");
                                //return returnData;
                            }
                            else
                            {
                                returnData = CreateBulkTable("111");
                                //return returnData;
                            }
                        }
                    }
                }
                else
                {
                    //'Cannot insert in the table
                    returnData = CreateBulkTable("110");
                }

                return returnData;
            }
            catch (Exception ex)
            {
                AddErrorLog(string.Format("{0:yyyyMMdd}", DateTime.Now), "", "WMSWebService", "Internal WS Err Msg - wsShipPack : " + ex.Message);

                returnData = CreateBulkTable("110");
                return returnData;
            }
        }

        public DataSet CheckBulkData(DataSet ShipPackTable, String warehouseid)
        {

            CheckResult result = new CheckResult();
            int i;
            DataSet mydt;

            DataSet Ds = new DataSet();
            DataSet rtnDs = new DataSet();
            DataTable Dt = new DataTable();

            Dt.Columns.Add(new DataColumn("ShipNo", typeof(String)));
            Dt.Columns.Add(new DataColumn("Prodcode", typeof(String)));
            Dt.Columns.Add(new DataColumn("ErrorCode", typeof(String)));
            DataRow tmpRow;

            rtnDs.Tables.Add(Dt);

            for (i = 0; i <= ShipPackTable.Tables[0].Rows.Count - 1; i++)
            {
                result = ChkBulkDetail(Convert.ToDecimal(ShipPackTable.Tables[0].Rows[i]["ShipNo"]));
                String ReturnStatus = result.ReturnStatus;

                if (ReturnStatus == "")
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["Prodcode"] = ShipPackTable.Tables[0].Rows[i]["Prodcode"];
                    tmpRow["ErrorCode"] = "101";
                    rtnDs.Tables[0].Rows.Add(tmpRow);
                }
                else
                {

                    String ReturnProdCode = result.ReturnProdCode;

                    //'check if normal outstanding status
                    int j;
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
                    for (i = 0; i <= ShipPackTable.Tables[0].Rows.Count - 1; i++)
                    {

                        //'check if the same prodcode
                        if (ReturnProdCode != ShipPackTable.Tables[0].Rows[i]["ProdCode"].ToString())
                        {
                            tmpRow = Dt.NewRow();
                            tmpRow["ShipNo"] = ShipPackTable.Tables[0].Rows[i]["ShipNo"];
                            tmpRow["Prodcode"] = ShipPackTable.Tables[0].Rows[i]["Prodcode"];
                            tmpRow["ErrorCode"] = "102";
                            rtnDs.Tables[0].Rows.Add(tmpRow);
                        }

                        //''check if valid tctype
                        if (CheckValidTCType(Convert.ToInt32(ShipPackTable.Tables[0].Rows[i]["ShipNo"])) == "9")
                        {
                            tmpRow = Dt.NewRow();
                            tmpRow["ShipNo"] = ShipPackTable.Tables[0].Rows[i]["ShipNo"];
                            tmpRow["Prodcode"] = ShipPackTable.Tables[0].Rows[i]["Prodcode"];
                            tmpRow["ErrorCode"] = "106";
                            rtnDs.Tables[0].Rows.Add(tmpRow);
                        }

                        //'check the warehouseid 
                        DataSet ds1 = Checkwarehouseid(ShipPackTable.Tables[0].Rows[i]["ShipNo"].ToString());
                        if (ds1.Tables[0].Rows[0]["warehouseid"].ToString() != warehouseid)
                        {
                            tmpRow = Dt.NewRow();
                            tmpRow["ShipNo"] = ShipPackTable.Tables[0].Rows[i]["ShipNo"];
                            tmpRow["Prodcode"] = ShipPackTable.Tables[0].Rows[i]["Prodcode"];
                            tmpRow["ErrorCode"] = "105";
                            rtnDs.Tables[0].Rows.Add(tmpRow);
                        }
                    }
                }
            }

            return rtnDs;
        }

        private CheckResult ChkBulkDetail(Decimal ShipNo)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand myCmd;
            CheckResult result = new CheckResult();

            String SQL;
            SQL = "SELECT StatusID, ProdCode, FromInventory, Quantity" +
                   " FROM LatestShipLog with(nolock) " +
                  " INNER JOIN ShipDetail with(nolock) ON LatestShipLog.ShipNo = ShipDetail.ShipNo" +
                  " WHERE LatestShipLog.ShipNo = @ShipNo";

            myCmd = new SqlCommand(SQL, myConn);
            //' myCmd.Parameters.AddWithValue("@ShipNo", ShipNo)

            myCmd.Parameters.AddWithValue("@Shipno", SqlDbType.Int);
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
            myDataReader.Close();
            return result;
        }

        private DataSet GetUserGroupStatus(String group)
        {
            var con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            var com = new System.Data.SqlClient.SqlCommand("jsp_getUserGroupStatus", con);
            var da = new System.Data.SqlClient.SqlDataAdapter();
            DataSet ds = new DataSet();

            com.Connection = con;
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@Group", group);

            da.SelectCommand = com;
            da.Fill(ds, "UserGroupStatus");
            return ds;
        }

        private DataSet Checkwarehouseid(String Shipno)
        {
            var myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            String SQL;
            SQL = "SELECT * FROM Shipheader with(Nolock) where shipno = @Shipno";

            var myCmd = new SqlCommand(SQL, myConn);
            //'change by mandy on 2006.01
            //' myCmd.Parameters.AddWithValue("@Shipno", Shipno)

            myCmd.Parameters.AddWithValue("@Shipno", SqlDbType.Decimal);
            myCmd.Parameters["@Shipno"].Value = Shipno;

            var myDataAdapter = new SqlDataAdapter(myCmd);

            var myDs = new DataSet();
            myCmd.CommandTimeout = 500;
            myDataAdapter.Fill(myDs);
            return myDs;
        }

        public String CheckValidTCType(int prmShipNo)
        {
            var myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand myCmd;

            try
            {
                myCmd = new SqlCommand("jsp_CheckValidTCType", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.Clear();
                myCmd.Parameters.AddWithValue("@ShipNo", prmShipNo);
                if (myConn.State == ConnectionState.Closed)
                    myConn.Open();

                String MyResult;
                Object oResult = myCmd.ExecuteScalar();

                if (oResult == null)
                {
                    MyResult = null;
                }
                else
                {
                    MyResult = oResult.ToString();
                }

                myConn.Close();
                return MyResult;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                myConn.Close();
                myConn.Dispose();
            }
        }

        private bool BulkShipInsert(DataSet BulkShip, String warehouseid, ref int BatchNo, String UserID, String Type, SqlConnection cn, SqlTransaction tran)
        {
            var myCmd = new SqlCommand();
            int i;
            String SQL;

            //'change userid on 2009.02.02
            //' UserID = "W_" + UserID

            myCmd.Connection = cn;
            myCmd.Transaction = tran;

            try
            {
                SQL = "SELECT MAX(Batchno) FROM WMS_Shipment with(Nolock)" +
                      " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate3 and [Type] = Type ";
                myCmd.CommandText = SQL;
                myCmd.Parameters.AddWithValue("@NDate3", string.Format("{0:yyyy/MM/dd}", DateTime.Now));
                myCmd.CommandType = CommandType.Text;
                //BatchNo = IIf(Convert.IsDBNull(myCmd.ExecuteScalar()), 0, myCmd.ExecuteScalar()) + 1;

                if (Convert.IsDBNull(myCmd.ExecuteScalar()))
                    BatchNo = 1;
                else
                    BatchNo = Convert.ToInt32(myCmd.ExecuteScalar()) + 1;

                myCmd.Parameters.Clear();


                for (i = 0; i <= BulkShip.Tables[0].Rows.Count - 1; i++)
                {
                    myCmd.CommandText = "WMS_BulkShipAdd";
                    myCmd.CommandType = CommandType.StoredProcedure;
                    myCmd.Parameters.AddWithValue("@ShipNo", BulkShip.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.Parameters.AddWithValue("@ProdCode", BulkShip.Tables[0].Rows[i]["ProdCode"]);
                    myCmd.Parameters.AddWithValue("@WarehouseID", warehouseid);
                    myCmd.Parameters.AddWithValue("@BatchNo", BatchNo);
                    myCmd.Parameters.AddWithValue("@UserID", UserID);
                    myCmd.Parameters.AddWithValue("@Type", Type);
                    myCmd.ExecuteNonQuery();
                    myCmd.Parameters.Clear();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private bool IsPasswordValid(String Password)
        {
            string pwd = ConfigurationSettings.AppSettings.Get("ISMPass");
            if (pwd != Password)
                return false;
            else
                return true;
        }

        private bool CheckBulkDuplicate(int Batchno, String CourierID, String Type)
        {
            var myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            String SQL = string.Empty;

            if (Type == "1")
            {
                SQL = "SELECT ShipNo, Count(*) AS Total FROM WMS_Shipment with(nolock)" +
                      " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate AND BatchNo = @BatchNo " +
                         "AND UpdateFlag = 0 and [Type] = 1 GROUP BY ShipNo HAVING Count(*) > 1 ";
            }
            else if (Type == "2")
                SQL = "SELECT  ID  FROM Courier with(nolock) where ID = @CourierID ";

            var myCommand = new SqlCommand(SQL, myConnection);

            myCommand.Parameters.AddWithValue("@BatchNo", Batchno);
            myCommand.Parameters.AddWithValue("@CourierID", CourierID);
            myCommand.Parameters.AddWithValue("@NDate", string.Format("{0:yyyy/MM/dd}", DateTime.Now));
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

        public bool CheckvalidWarehouse(int warehouseid)
        {
            var myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            String SQL;
            try
            {
                SQL = "Select * from validwarehouse with(Nolock)  where warehouseid =  @warehouseid and isAllow_WMS = 1";
                var myCommand = new SqlCommand(SQL, myConnection);
                myCommand.Parameters.AddWithValue("@warehouseid", warehouseid);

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
                    myConnection.Close();
                return false;
            }
        }

        private String AddBulkTrans(DataSet UpdateDetails, String UserID, String Courier, int Batchno, SqlConnection cn, SqlTransaction tran)
        {
            SqlCommand myCmd = new SqlCommand();
            myCmd.Connection = cn;
            myCmd.Transaction = tran;

            int i, returncode;
            String SQL;

            try
            {
                //'change userid on 2009.02.02
                //'    UserID = "W_" + UserID

                for (i = 0; i <= UpdateDetails.Tables[0].Rows.Count - 1; i++)
                {
                    //'' comment by chris 12-MAR-2010
                    //'update stock
                    //''myCmd.CommandText = "Inventory_TransPending"
                    //''myCmd.CommandType = CommandType.StoredProcedure
                    //''myCmd.Parameters.Clear()

                    //''Dim myPara As SqlParameter
                    //''myPara = New SqlParameter("@TransType", SqlDbType.Int)

                    //''myPara.Value = IIf(UpdateDetails.Tables(0).Rows(i).Item("FromInventory") = 1, 50, 53)
                    //''myCmd.Parameters.AddWithValue(myPara)

                    //''myPara = New SqlParameter("@ShipNo", SqlDbType.Int)
                    //''myPara.Value = UpdateDetails.Tables(0).Rows(i).Item("ShipNo")
                    //''myCmd.Parameters.AddWithValue(myPara)


                    //''myPara = New SqlParameter("@ProdCode", SqlDbType.VarChar, 13)
                    //''myPara.Value = UpdateDetails.Tables(0).Rows(i).Item("ProdCode")
                    //''myCmd.Parameters.AddWithValue(myPara)

                    //''myPara = New SqlParameter("@Quantity", SqlDbType.Int)
                    //''myPara.Value = UpdateDetails.Tables(0).Rows(i).Item("Quantity")

                    //''myCmd.Parameters.AddWithValue(myPara)

                    //''myPara = New SqlParameter("@UserID", SqlDbType.VarChar, 10)
                    //''myPara.Value = UserID
                    //''myCmd.Parameters.AddWithValue(myPara)

                    //''returncode = myCmd.ExecuteScalar()
                    //''myCmd.Parameters.Clear()

                    //''If returncode = 9 Then
                    //''myTrans.Rollback()
                    //''Return 9
                    //''End If

                    //'check to see wheather the shipment is allow to pack or not
                    var myCkCmd = new SqlCommand();
                    myCkCmd.CommandText = "SELECT StatusID FROM dbo.latestshiplog with(nolock) where shipno = @ShipNo";
                    myCkCmd.CommandType = CommandType.Text;
                    myCkCmd.Connection = cn;
                    myCkCmd.Transaction = tran;
                    myCkCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                    var shipstatus = myCkCmd.ExecuteScalar();

                    if ((shipstatus.ToString() == "23") || (shipstatus.ToString() == "51") || (shipstatus.ToString() == "54"))
                    {
                        //'update shipheader
                        SQL = "Update ShipHeader " +
                                "Set Addr1 = B.Addr1, " +
                                "Addr2 = B.Addr2, " +
                                "City = B.City, " +
                                "ZipCode = B.ZipCode, " +
                                "State = B.State, " +
                                "CountryCode = IsNull(B.CountryCode, ''), " +
                                "ContactNo_Home = Case when IsNull(Y.ContactNo, '') = '' then Isnull(C.ContactNo, '') Else IsNull(Y.ContactNo, '') End,  " +
                                "ContactNo_Mobile = Case when IsNull(I.ContactNo, '')= '' Then Isnull(E.ContactNo, '') Else IsNull(I.ContactNo, '') End, " +
                                "ContactNo_Office = IsNull(D.ContactNo, '')," +
                                "RecipientName = " +
                                "Case  When F.Nature = 'I' Then " +
                                "         IsNull(G.CheckName, '') " +
                                "Else " +
                                "         IsNull(H.CompanyName, '') " +
                                "End " +
                                "From ShipHeader A " +
                                "Left outer join (Select tco,addrtype,addr1,addr2,city,zipcode,state,countrycode From  gqnet.dbo.TCOAddress with(index(PK_TCOAddress), NOLOCK) Where AddrType = 2) B " +
                                "On A.TCO = B.TCO " +
                                "Left outer join (Select tco,contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 0) C " +
                                "On A.TCO = C.TCO " +
                                "Left outer join (Select tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 2) D " +
                                "On A.TCO = D.TCO " +
                                "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 1) E " +
                                "On A.TCO = E.TCO " +
                                "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 4) Y  " +
                                "ON A.TCO = Y.TCO " +
                                "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 5) I " +
                                "ON A.TCO = I.TCO " +
                                "Left outer join TCOwner F " +
                                "On A.TCO = F.TCO " +
                                "Left outer join (Select  tco, checkname From gqnet.dbo.TCONameIndividual with(index(PK_TCONameIndividual), NOLOCK)) G " +
                                "On A.TCO = G.TCO " +
                                "Left outer join (Select tco, companyname From gqnet.dbo.TCONameCorporate  with(index(PK_TCONameCorporate), NOLOCK)) H " +
                                "On A.TCO = H.TCO " +
                                "Where A.ShipNo = @ShipNo And " +
                                "A.CountryCode = ''";
                        myCmd.CommandText = SQL;
                        myCmd.CommandType = CommandType.Text;
                        myCmd.Parameters.Clear();
                        myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                        myCmd.ExecuteNonQuery();

                        //'update awb
                        myCmd.CommandText = "jsp_addNewAWB";
                        myCmd.CommandType = CommandType.StoredProcedure;
                        myCmd.Parameters.Clear();
                        myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                        myCmd.Parameters.AddWithValue("@CourierID", Courier);
                        myCmd.ExecuteNonQuery();

                        //'insert shiplog (update status)
                        SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" +
                        " VALUES(" + UpdateDetails.Tables[0].Rows[i]["ShipNo"] + ", 52, @NDate , @NUserID ," +
                        " 'Package Ready. Waiting for courier to pick up.')";
                        myCmd.CommandText = SQL;
                        myCmd.CommandType = CommandType.Text;
                        myCmd.Parameters.AddWithValue("@NDate", DateTime.Now);
                        myCmd.Parameters.AddWithValue("@NUserID", UserID);
                        myCmd.ExecuteNonQuery();

                        //'update updateflag for done in bulkshipment
                        //'  SQL = "UPDATE WMS_Shipment SET UpdateFlag = 1," +
                        //'    " UpdateDate = getdate() WHERE ShipNo = " & UpdateDetails.Tables(0).Rows(i).Item("ShipNo") & " and Type = 1 and UpdateFlag = 0 "
                        SQL = "UPDATE WMS_Shipment SET UpdateFlag = 1," +
                             " UpdateDate = getdate() WHERE ShipNo = " + UpdateDetails.Tables[0].Rows[i]["ShipNo"] + " " +
                             " and CONVERT(VARCHAR, CreateDate, 111) = @NDate2  " +
                             " AND BatchNo = @NBatchno2  and UpdateFlag = 0 and [Type] = 1";

                        myCmd.CommandText = SQL;
                        myCmd.CommandType = CommandType.Text;
                        myCmd.Parameters.AddWithValue("@NDate2", string.Format("{0:yyyy/MM/dd}", DateTime.Now));
                        myCmd.Parameters.AddWithValue("@NBatchno2", Batchno);
                        myCmd.ExecuteNonQuery();
                    }
                }

                return "0";
            }
            catch (Exception e)
            {
                return "9";
            }
        }

        private DataSet BulkUpdateList(String Batchno, String Type)
        {
            DateTime DateNow;

            DateNow = DateTime.Now;
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();
            try
            {

                String SQL = string.Empty;
                if (Type == "1")
                {
                    SQL = "SELECT ShipDetail.ProdCode, CASE WHEN FromInventory = 0 THEN 0 ELSE 1 END AS FromInventory," +
                         " SUM(Quantity) AS Total FROM WMS_Shipment with(nolock)" +
                         " INNER JOIN ShipDetail with(nolock) ON WMS_Shipment.ShipNo = ShipDetail.ShipNo" +
                         " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate " +
                         " AND BatchNo = @BatchNo AND UpdateFlag = 0 and [Type] = 1 " +
                         " GROUP BY ShipDetail.ProdCode, FromInventory";
                }
                else if (Type == "2")
                {
                    SQL = "SELECT ShipDetail.shipno , ShipDetail.ProdCode, CASE WHEN FromInventory = 0 THEN 0 ELSE 1 END AS FromInventory," +
                            " Shipdetail.Quantity AS Quantity FROM WMS_Shipment with(nolock)" +
                            " INNER JOIN ShipDetail with(nolock)  ON WMS_Shipment.ShipNo = ShipDetail.ShipNo" +
                            " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate " +
                            " AND BatchNo = @BatchNo AND UpdateFlag = 0 and [Type] = 1 ";
                }
                else if (Type == "3")
                {
                    SQL = "SELECT ShipDetail.shipno , ShipDetail.ProdCode, WMS_Shipment.Prodcode as WProdcode  , WMS_Shipment.remark as Wremark ,   WMS_Shipment.Shipno as WShipno , CASE WHEN FromInventory = 0 THEN 0 ELSE 1 END AS FromInventory," +
                             " Shipdetail.Quantity AS Quantity  , shipheader.warehouseid as warehouseid  , Latestshiplog.statusid FROM WMS_Shipment with(nolock)" +
                             " LEFT OUTER JOIN ShipDetail with(nolock) ON WMS_Shipment.ShipNo = ShipDetail.ShipNo" +
                             " LEFT Outer JOIN Latestshiplog with(Nolock) on WMS_Shipment.ShipNo  = Latestshiplog.Shipno" +
                                  " LEFT OUTER JOIN Shipheader with(Nolock) on WMS_Shipment.ShipNo  = Shipheader.Shipno" +
                             " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate " +
                             " AND BatchNo = @BatchNo AND UpdateFlag = 0 and [Type] = 3 ";
                }
                else if (Type == "4")
                {
                    SQL = "SELECT ShipDetail.shipno ,WMS_Shipment.Shipno as WShipno , " +
                             " shipheader.warehouseid as warehouseid  ,  Latestshiplog.statusid , validwarehouse.description as Fromwarehouse , " +
                             " Latestshiplog.remark , Latestshiplog.logno  FROM WMS_Shipment with(nolock)" +
                             " LEFT OUTER JOIN ShipDetail with(nolock) ON WMS_Shipment.ShipNo = ShipDetail.ShipNo" +
                             " LEFT Outer JOIN Latestshiplog with(Nolock) on WMS_Shipment.ShipNo  = Latestshiplog.Shipno" +
                             " LEFT OUTER JOIN Shipheader with(Nolock) on WMS_Shipment.ShipNo  = Shipheader.Shipno" +
                             " Left outer join validwarehouse with(nolock) on validwarehouse.warehouseid = shipheader.warehouseid" +
                             " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate " +
                             " AND BatchNo = @BatchNo AND UpdateFlag = 0 and [Type] = 4 ";
                }

                SqlCommand myCmd = new SqlCommand(SQL, myConn);
                myCmd.CommandTimeout = 30000;
                myCmd.Parameters.AddWithValue("@BatchNo", Batchno);
                myCmd.Parameters.AddWithValue("@NDate", string.Format("{0:yyyy/MM/dd}", DateTime.Now));
                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                DataSet myDs = new DataSet();

                myDataAdapter.Fill(myDs);
                //BulkUpdateList = myDs;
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

        public DataSet CreateBulkTable(String ErrorCode)
        {
            var Ds = new DataSet();
            var rtnDs = new DataSet();
            var dummyDs = new DataSet();
            var Dt = new DataTable();


            Dt.Columns.Add(new DataColumn("ShipNo", typeof(String)));
            Dt.Columns.Add(new DataColumn("Prodcode", typeof(String)));
            Dt.Columns.Add(new DataColumn("ErrorCode", typeof(String)));
            DataRow tmpRow;

            rtnDs.Tables.Add(Dt);

            dummyDs = new DataSet();

            tmpRow = Dt.NewRow();
            tmpRow["ShipNo"] = 0;
            tmpRow["Prodcode"] = 0;
            tmpRow["ErrorCode"] = ErrorCode;
            rtnDs.Tables[0].Rows.Add(tmpRow);

            return rtnDs;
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

        #endregion

        public DataSet wsGetShipmentInfo(string Password, string ProdCode, string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, string GroupStatus, int WarehouseID, string OrderNo, string GatewayCode)
        {
            DataSet functionReturnValue = null;

            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand myCmd = default(SqlCommand);
            DataSet myDs = new DataSet();

            if (CheckvalidWarehouse(WarehouseID) == false)
            {
                return myDs;
                return functionReturnValue;
            }

            if (!IsPasswordValid(Password))
            {
                return myDs;
            }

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

                myCmd.Parameters.AddWithValue("@ProdCode", ProdCode);
                myCmd.Parameters.AddWithValue("@CountryCode", Country);
                myCmd.Parameters.AddWithValue("@StartYear", YearFrom);
                myCmd.Parameters.AddWithValue("@EndYear", YearTo);
                myCmd.Parameters.AddWithValue("@StartWeek", WeekFrom);
                myCmd.Parameters.AddWithValue("@EndWeek", WeekTo);
                myCmd.Parameters.AddWithValue("@ShipNo", ShipNo);
                myCmd.Parameters.AddWithValue("@TCO", IRID);
                myCmd.Parameters.AddWithValue("@GroupStatus", GroupStatus);
                //change warehouse
                // myCmd.Parameters.AddWithValue("@WarehouseID", WarehouseID)
                myCmd.Parameters.AddWithValue("@WarehouseID", WarehouseID);
                myCmd.Parameters.AddWithValue("@OrderNo", OrderNo);
                myCmd.Parameters.AddWithValue("@GatewayCode", GatewayCode);

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);

                myCmd.CommandTimeout = 3000;

                myDataAdapter.Fill(myDs);

                return myDs;
            }
            catch (Exception ex)
            {
                AddErrorLog(String.Format("{0:yyyyMMdd}", System.DateTime.Now), "", "WMSWebService", "Internal WS Err Msg - wsGetShipmentInfo : " + ex.Message + ProdCode + "-" + Country + "-" + YearFrom + "-" + YearTo + "-" + WeekFrom + "-" + WeekTo + "-" + ShipNo + "-" + IRID + "-" + GroupStatus);
                return GetErrorDetailDataSet(ex.Message);
            }
            finally
            {
                myConn.Close();
                myConn.Dispose();
            }
            return functionReturnValue;
        }

        public DataSet wsGetShipmentInfo_bulk(string Password, int SearchType, DataSet SearchDetail, string GroupStatus, int WarehouseID, string GatewayCode)
        {
            DataSet functionReturnValue = null;

            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlCommand myCmd = default(SqlCommand);
            DataSet myDs = new DataSet();

            if (!IsPasswordValid(Password))
            {
                return myDs;
            }

            if (CheckvalidWarehouse(WarehouseID) == false)
            {
                return myDs;
                return functionReturnValue;
            }

            //to convert the dataset to xml format
            XmlDocument XmlDoc = new XmlDocument();
            XmlNode XmlNodeParent = XmlDoc.CreateNode(XmlNodeType.Element, "root", "");
            foreach (DataRow dr in SearchDetail.Tables[0].Rows)
            {
                XmlNode xmlNode = XmlDoc.CreateNode(XmlNodeType.Element, "node", "");
                XmlAttribute xmlAttribute = XmlDoc.CreateAttribute("value");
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

                myCmd = new SqlCommand("WMS_GetShipmentInfoByXML_2", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.AddWithValue("@GroupStatus", GroupStatus);

                //change warehouse 
                // myCmd.Parameters.AddWithValue("@WarehouseID", WarehouseID)
                myCmd.Parameters.AddWithValue("@WarehouseID", WarehouseID);

                myCmd.Parameters.AddWithValue("@SearchType", SearchType);
                myCmd.Parameters.AddWithValue("@SearchDetail", XmlDoc.InnerXml);
                myCmd.Parameters.AddWithValue("@GatewayCode", GatewayCode);

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);

                myCmd.CommandTimeout = 3000;

                myDataAdapter.Fill(myDs);

                return myDs;
            }
            catch (Exception ex)
            {
                AddErrorLog(String.Format("{0:yyyyMMdd}", System.DateTime.Now), "", "WMSWebService", "Internal WS Err Msg - wsGetShipmentInfoByDataset : " + ex.Message + "-" + SearchType);
                return GetErrorDetailDataSet(ex.Message);
            }
            finally
            {
                myConn.Close();
                myConn.Dispose();
            }
            return functionReturnValue;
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

        public DataSet wsOutstandingbyWarehouse(string Password, int WarehouseID, string UserID, string Country, string Prodcode, string GroupStatus,
            int Year, int WeekFrom, int WeekTo, int startRowIndex, int pageSize)
        {
            DataSet functionReturnValue = null;

            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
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

                SqlCommand myCmd = new SqlCommand("rpt_ShipmentInfo_Paging", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.Add("@warehouseid", WarehouseID);
                myCmd.Parameters.Add("@Country", (string.IsNullOrEmpty(Country) ? "%" : Country));
                myCmd.Parameters.Add("@Prodcode", (string.IsNullOrEmpty(Prodcode) ? "%" : Prodcode));
                myCmd.Parameters.Add("@Status", GroupStatus);
                myCmd.Parameters.Add("@Year", Year);
                myCmd.Parameters.Add("@FromWeek", WeekFrom);
                myCmd.Parameters.Add("@ToWeek", WeekTo);
                myCmd.Parameters.Add("@StartPageIndex", startRowIndex);
                myCmd.Parameters.Add("@EndPageIndex", pageSize);

                myCmd.CommandTimeout = 6000;

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                myDataAdapter.Fill(myDs);
                return myDs;

            }
            catch (Exception ex)
            {
                AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsOutstandingbyWarehouse: " + ex.Message);
            }
            finally
            {
                myConn.Close();
            }
            return functionReturnValue;
        }

        public int wsOutstandingbyWarehouseCount(string Password, int WarehouseID, string UserID, string Country, string Prodcode, string GroupStatus,
            int Year, int WeekFrom, int WeekTo)
        {
            int count;

            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();

            try
            {
                if (!IsPasswordValid(Password))
                {
                    return 0;
                }


                if (CheckvalidWarehouse(WarehouseID) == false)
                {
                    return 0;
                }

                SqlCommand myCmd = new SqlCommand("rpt_ShipmentInfo_PageCount", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.Add("@warehouseid", WarehouseID);
                myCmd.Parameters.Add("@Country", (string.IsNullOrEmpty(Country) ? "%" : Country));
                myCmd.Parameters.Add("@Prodcode", (string.IsNullOrEmpty(Prodcode) ? "%" : Prodcode));
                myCmd.Parameters.Add("@Status", GroupStatus);
                myCmd.Parameters.Add("@Year", Year);
                myCmd.Parameters.Add("@FromWeek", WeekFrom);
                myCmd.Parameters.Add("@ToWeek", WeekTo);

                myCmd.CommandTimeout = 6000;

                count = (int)myCmd.ExecuteScalar();
                return count;
            }
            catch (Exception ex)
            {
                AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsOutstandingbyWarehouse: " + ex.Message);
            }
            finally
            {
                myConn.Close();
            }
            return 0;
        }

        private bool CheckBulkUnpackDuplicate(int Batchno, string Type)
        {
            SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            string SQL = null;

            SQL = "SELECT ShipNo, Count(*) AS Total FROM WMS_Shipment with(nolock)" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @NDate  AND BatchNo = @BatchNo " + "AND UpdateFlag = 0 and [Type] = @Type GROUP BY ShipNo HAVING Count(*) > 1 ";

            SqlCommand myCommand = new SqlCommand(SQL, myConnection);

            myCommand.Parameters.AddWithValue("@BatchNo", Batchno);
            myCommand.Parameters.AddWithValue("@Type", Type);
            myCommand.Parameters.AddWithValue("@NDate", String.Format("{0:yyyy/MM/dd}", System.DateTime.Now));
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

            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd = new SqlCommand();
            SqlTransaction myTrans = myConn.BeginTransaction();
            int i = 0;
            string SQL = null;

            //change userid on 2009.02.02
            // UserID = "W_" + UserID

            myCmd.Connection = myConn;
            myCmd.Transaction = myTrans;

            try
            {
                SQL = "SELECT MAX(Batchno) FROM WMS_Shipment with(Nolock)" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @Ndate and [Type] = @NType ";
                myCmd.CommandText = SQL;
                myCmd.Parameters.AddWithValue("@Ndate", String.Format("{0:yyyy/MM/dd}", System.DateTime.Now));
                myCmd.Parameters.AddWithValue("@NType", Type);
                myCmd.CommandType = CommandType.Text;

                BatchNo = ((Convert.IsDBNull(myCmd.ExecuteScalar()) ? 0 : Convert.ToInt32(myCmd.ExecuteScalar())) + 1).ToString();
                myCmd.Parameters.Clear();

                for (i = 0; i <= BulkShip.Tables[0].Rows.Count - 1; i++)
                {
                    myCmd.CommandText = "WMS_WarehouseShipAdd";
                    myCmd.CommandType = CommandType.StoredProcedure;
                    myCmd.Parameters.AddWithValue("@ShipNo", BulkShip.Tables[0].Rows[i]["ShipNo"]);
                    if (Type == "3")
                    {
                        myCmd.Parameters.AddWithValue("@ProdCode", BulkShip.Tables[0].Rows[i]["ProdCode"]);
                    }
                    else
                    {
                        myCmd.Parameters.AddWithValue("@ProdCode", "");
                    }
                    myCmd.Parameters.AddWithValue("@WarehouseFrom", FromWarehouse);
                    myCmd.Parameters.AddWithValue("@WarehouseTo", ToWarehouse);

                    myCmd.Parameters.AddWithValue("@BatchNo", BatchNo);
                    myCmd.Parameters.AddWithValue("@UserID", UserID);
                    if (Type == "4")
                    {
                        myCmd.Parameters.AddWithValue("@remark", remark);
                    }
                    else
                    {
                        myCmd.Parameters.AddWithValue("@remark", BulkShip.Tables[0].Rows[i]["remark"]);
                    }

                    myCmd.Parameters.AddWithValue("@Type", Type);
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

        public DataSet CheckUnPackBulkData(DataSet ShipUnPackTable)
        {
            int i = 0;

            DataSet Ds = new DataSet();
            DataSet rtnDs = new DataSet();
            DataTable Dt = new DataTable();

            Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
            Dt.Columns.Add(new DataColumn("Prodcode", typeof(string)));
            Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
            DataRow tmpRow = null;

            rtnDs.Tables.Add(Dt);

            for (i = 0; i <= ShipUnPackTable.Tables[0].Rows.Count - 1; i++)
            {
                if (Convert.IsDBNull(ShipUnPackTable.Tables[0].Rows[i]["ShipNo"]) == true | (Convert.IsDBNull(ShipUnPackTable.Tables[0].Rows[i]["ShipNo"]) == true ? 0 : ShipUnPackTable.Tables[0].Rows[i]["ShipNo"]) != ShipUnPackTable.Tables[0].Rows[i]["WShipNo"])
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

                    if (ShipUnPackTable.Tables[0].Rows[i]["statusid"].ToString() != "52")
                    {
                        tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"];
                        tmpRow["Prodcode"] = ShipUnPackTable.Tables[0].Rows[i]["Prodcode"];
                        tmpRow["ErrorCode"] = "103";
                        rtnDs.Tables[0].Rows.Add(tmpRow);

                    }

                    //check the warehouseid 

                    // If ShipUnPackTable.Tables(0).Rows(i).Item("warehouseid") <> 1 Or ShipUnPackTable.Tables(0).Rows(i).Item("warehouseid") <> 102 Then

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

        private string BulkUnpackAdd(DataSet UpdateDetails, string UserID, int Batchno)
        {

            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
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
                    //myPara.Value = IIf(UpdateDetails.Tables(0).Rows(i).Item("FromInventory") = 1, 52, 54)
                    //myCmd.Parameters.AddWithValue(myPara)

                    //myPara = New SqlParameter("@ShipNo", SqlDbType.Int)
                    //myPara.Value = UpdateDetails.Tables(0).Rows(i).Item("ShipNo")
                    //myCmd.Parameters.AddWithValue(myPara)


                    //myPara = New SqlParameter("@ProdCode", SqlDbType.VarChar, 13)
                    //myPara.Value = UpdateDetails.Tables(0).Rows(i).Item("ProdCode")
                    //myCmd.Parameters.AddWithValue(myPara)

                    //myPara = New SqlParameter("@Quantity", SqlDbType.Int)
                    //myPara.Value = UpdateDetails.Tables(0).Rows(i).Item("Quantity")

                    //myCmd.Parameters.AddWithValue(myPara)

                    //myPara = New SqlParameter("@UserID", SqlDbType.VarChar, 10)
                    //myPara.Value = UserID
                    //myCmd.Parameters.AddWithValue(myPara)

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
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();



                    //insert shiplog (update status)
                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, 23, @NDate , @UserID," + " @remark )";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;

                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.Parameters.AddWithValue("@UserID", UserID);
                    myCmd.Parameters.AddWithValue("@remark", UpdateDetails.Tables[0].Rows[i]["Wremark"]);
                    myCmd.Parameters.AddWithValue("@NDate", System.DateTime.Now);
                    myCmd.ExecuteNonQuery();


                    //update updateflag for done in unpack bulkshipment

                    SQL = "UPDATE WMS_Shipment SET UpdateFlag = 1," + " UpdateDate = getdate() WHERE ShipNo = @NShipno " + " and CONVERT(VARCHAR, CreateDate, 111) = @NDate2 " + " AND BatchNo = " + Batchno + " and UpdateFlag = 0 and [Type] = 3";

                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.AddWithValue("@NDate2", String.Format("{0:yyyy/MM/dd}", System.DateTime.Now));
                    myCmd.Parameters.AddWithValue("@NShipno", UpdateDetails.Tables[0].Rows[i]["ShipNo"]);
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

        public string AddTransactionAWB(DataTable UpdateDetails, string UserID, System.DateTime LogDate, string Courier, string chkDate, int BatchNo, SqlConnection connection, SqlTransaction transaction)
        {

            SqlCommand myCmd = new SqlCommand();
            myCmd.Connection = connection;
            myCmd.Transaction = transaction;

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
                    //myPara.Value = IIf(UpdateDetails.Rows(i).Item("FromInventory") = True, 2, 12)
                    //myCmd.Parameters.AddWithValue(myPara)

                    //myPara = New SqlParameter("@ShipNo", SqlDbType.Int)
                    //myPara.Value = UpdateDetails.Rows(i).Item("ShipNo")
                    //myCmd.Parameters.AddWithValue(myPara)

                    //myPara = New SqlParameter("@ProdCode", SqlDbType.VarChar, 13)
                    //myPara.Value = UpdateDetails.Rows(i).Item("ProdCode")
                    //myCmd.Parameters.AddWithValue(myPara)

                    //myPara = New SqlParameter("@Quantity", SqlDbType.Int)
                    //myPara.Value = UpdateDetails.Rows(i).Item("Quantity")
                    //myCmd.Parameters.AddWithValue(myPara)

                    //myPara = New SqlParameter("@UserID", SqlDbType.VarChar, 10)
                    //myPara.Value = UserID
                    //myCmd.Parameters.AddWithValue(myPara)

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
                    myCmd.Parameters.AddWithValue("@AWB", UpdateDetails.Rows[i]["AWB"]);
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();

                    //insert shiplog (update status)
                    string txtAWB = null;
                    if (Courier == "KFI" & UpdateDetails.Rows[i]["AWB"].ToString() == "BULK")
                    {
                        txtAWB = "Received By Courier on " + String.Format("{0:yyyy/MM/dd}", LogDate) + " AWB: BULK";
                        SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, 65, @LogDate, 'System', @AWB)";
                    }
                    else
                    {
                        txtAWB = "Received By Courier on " + String.Format("{0:yyyy/MM/dd}", LogDate) + " AWB: " + UpdateDetails.Rows[i]["AWB"].ToString();//Modify by Kerry, 2011-05-18, delete Substring(0,500)
                        SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, 50, @LogDate, 'System', @AWB)";
                    }

                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                    myCmd.Parameters.AddWithValue("@LogDate", LogDate);
                    myCmd.Parameters.AddWithValue("@AWB", txtAWB);
                    myCmd.ExecuteNonQuery();

                    //update LastModified in shipheader
                    SQL = "UPDATE ShipHeader SET LastModified = getdate()" + " WHERE ShipNo = @ShipNo";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();

                    //update updateflag for done in WMS_Shipment , UpdateDate = getdate()
                    SQL = "UPDATE WMS_Shipment SET UpdateFlag = 1, UpdateDate = getdate()" + " WHERE ShipNo = @ShipNo AND CONVERT(varchar(10), CreateDate, 111) = @chkDate" + " AND BatchNo = @BatchNo AND [Type] = 2";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                    myCmd.Parameters.AddWithValue("@chkDate", chkDate);
                    myCmd.Parameters.AddWithValue("@BatchNo", BatchNo);
                    myCmd.ExecuteNonQuery();

                    myCmd.Parameters.Clear();
                }

                return "";

            }
            catch (Exception e)
            {
                throw e;
                //return "False" + e.Message;
            }
        }


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     23-May-2012   Cathy               Outgoing \ AWB Batch Upload
        public string AddTransactionAWBBatchUpload(DataTable UpdateDetails, string UserID, System.DateTime LogDate, string Courier, string chkDate, int BatchNo, SqlConnection connection, SqlTransaction transaction)
        {

            SqlCommand myCmd = new SqlCommand();
            myCmd.Connection = connection;
            myCmd.Transaction = transaction;

            int i = 0;
            string SQL = null;
            var podremark = string.Empty;
            var UserName = string.Empty;

            try
            {
                //change userid on 2009.02.02
                //    UserID = "W_" + UserID


                for (i = 0; i <= UpdateDetails.Rows.Count - 1; i++)
                {                
                    // Update Shiplog remark fron user input
                    if (!String.IsNullOrEmpty(UpdateDetails.Rows[i]["PODRemark"].ToString()))
                    {
                        podremark = " (Using AWB Batch Upload) - " + UpdateDetails.Rows[i]["PODRemark"].ToString();
                    }
                    else
                    {
                        podremark = " (Using AWB Batch Upload)";
                    }

                    //update awb
                    SQL = "Update AWB SET AWB = @AWB" + " WHERE ShipNo = @ShipNo";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@AWB", UpdateDetails.Rows[i]["AWB"]);
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();

                    //insert shiplog (update status)
                    string txtAWB = null;
                    if (Courier == "KFI" & UpdateDetails.Rows[i]["AWB"].ToString() == "BULK")
                    {
                        podremark = " (Using AWB Batch Upload) - " + UpdateDetails.Rows[i]["PODRemark"].ToString();
                        txtAWB = "Received By Courier on " + String.Format("{0:yyyy/MM/dd}", LogDate) + " AWB: BULK";
                        SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, 65, @LogDate, 'System', @AWB)";
                    }
                    else
                    {
                        UserName = "W_" + UpdateDetails.Rows[i]["UserID"].ToString();
                        txtAWB = "AWB: " + UpdateDetails.Rows[i]["AWB"].ToString() + "  " + UpdateDetails.Rows[i]["AWBDate"].ToString() + "  " + Courier + podremark;
                        //txtAWB = "Received By Courier on " + String.Format("{0:yyyy/MM/dd}", LogDate) + " AWB: " + UpdateDetails.Rows[i]["AWB"].ToString() + podremark;
                        SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@ShipNo, 50, @LogDate, @UserName, @AWB)";
                    }

                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                    myCmd.Parameters.AddWithValue("@LogDate", LogDate);
                    myCmd.Parameters.AddWithValue("@AWB", txtAWB);
                    myCmd.Parameters.AddWithValue("@UserName", UserName);
                    myCmd.ExecuteNonQuery();

                    //update LastModified in shipheader
                    SQL = "UPDATE ShipHeader SET LastModified = getdate()" + " WHERE ShipNo = @ShipNo";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();

                    //update updateflag for done in WMS_Shipment , UpdateDate = getdate()
                    SQL = "UPDATE WMS_Shipment SET UpdateFlag = 1, UpdateDate = getdate()" + " WHERE ShipNo = @ShipNo AND CONVERT(varchar(10), CreateDate, 111) = @chkDate" + " AND BatchNo = @BatchNo AND [Type] = 2";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Rows[i]["ShipNo"]);
                    myCmd.Parameters.AddWithValue("@chkDate", chkDate);
                    myCmd.Parameters.AddWithValue("@BatchNo", BatchNo);
                    myCmd.ExecuteNonQuery();

                    myCmd.Parameters.Clear();
                }

                return "";

            }
            catch (Exception e)
            {
                throw e;
                //return "False" + e.Message;
            }
        }

        public DataSet CheckDuplicateShipNo(DataSet Shipno)
        {
            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();

            try
            {
                //to convert the dataset to xml format
                XmlDocument XmlDoc = new XmlDocument();
                System.Xml.XmlNode xmlNodeRoot = null;
                XmlDoc.AppendChild(XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
                xmlNodeRoot = XmlDoc.FirstChild;
                DataRow dr = null;

                foreach (DataRow dr_loopVariable in Shipno.Tables[0].Rows)
                {
                    dr = dr_loopVariable;
                    System.Xml.XmlNode xmlNewNode = null;
                    xmlNewNode = XmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Shipno", "");
                    xmlNewNode.InnerText = dr["Shipno"].ToString();
                    xmlNodeRoot.AppendChild(xmlNewNode);

                }

                SqlCommand sqlStatement = new SqlCommand("Set ARITHABORT ON", myConn);
                sqlStatement.CommandType = CommandType.Text;
                sqlStatement.ExecuteNonQuery();

                SqlCommand myCmd = new SqlCommand("WMS_DuplicatCheck", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.AddWithValue("@ShipList", XmlDoc.InnerXml);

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

        public bool CheckShipHoldRec(int Shipno)
        {

            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();

            try
            {
                SqlCommand myCmd = new SqlCommand("select * from Latestshiplog a with(nolock) " + "where statusid in (select statusid from statusmapping with(nolock) " + "where [Group] = 'Held Shipments') and a.shipno = @shipno ", myConn);
                myCmd.CommandType = CommandType.Text;

                myCmd.Parameters.AddWithValue("@Shipno", Shipno);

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

        public bool CheckShipNoWarehouse(int Shipno)
        {

            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();

            try
            {
                SqlCommand myCmd = new SqlCommand("select * from shipheader a with(nolock) " + "inner join validwarehouse b with(nolock) on a.warehouseid = b.warehouseid " + "where (isAllow_WMS = 1) and a.shipno = @shipno ", myConn);
                myCmd.CommandType = CommandType.Text;

                myCmd.Parameters.AddWithValue("@Shipno", Shipno);
                // myCmd.Parameters.AddWithValue("@staffid", staffID.Trim)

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

        public DataSet CheckUpdateWarehouseData(DataSet ShipUnPackTable, int Fromwarehouse, int Towarehouse)
        {


            int i = 0;
            int j = 0;

            DataSet Ds = new DataSet();
            DataSet rtnDs = new DataSet();
            DataTable Dt = new DataTable();

            Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
            Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
            DataRow tmpRow = null;
            rtnDs.Tables.Add(Dt);


            for (i = 0; i <= ShipUnPackTable.Tables[0].Rows.Count - 1; i++)
            {
                if (Convert.IsDBNull(ShipUnPackTable.Tables[0].Rows[i]["ShipNo"]) == true)
                {
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[i]["ShipNo"];
                    tmpRow["ErrorCode"] = "102";
                    rtnDs.Tables[0].Rows.Add(tmpRow);

                }
                else
                {
                    //check fromwarehouse + toWarehouse 
                    if (Checkwarehouse(Fromwarehouse) == false | Checkwarehouse(Towarehouse) == false)
                    {
                        tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = 0;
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

                    DataSet ds1 = null;
                    ds1 = checkshipinfo(Convert.ToDecimal(ShipUnPackTable.Tables[0].Rows[i]["ShipNo"]));
                    if (Convert.ToInt32(ds1.Tables[0].Rows[j]["warehouseid"]) != Fromwarehouse)
                    {
                        tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = ShipUnPackTable.Tables[0].Rows[j]["ShipNo"];
                        tmpRow["ErrorCode"] = "103";
                        rtnDs.Tables[0].Rows.Add(tmpRow);

                    }


                }

            }

            return rtnDs;

        }
        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     15-May-2011   Steven Zhang        Override UpdateStatus with transaction
        private bool UpdateStatus(decimal shipno, string userid, int newstatus, string remark, ref string returnString, SqlConnection cn, SqlTransaction tran)
        {
            SqlCommand com = new SqlCommand();
            bool hasError = false;
            bool isFromInventory = false;
            string prodcode = null;
            int quantity = 0;
            SqlDataReader dr = default(SqlDataReader);

            com.Connection = cn;
            try
            {
                com.Transaction = tran;
                //tran.Save("CheckPoint");

                com.CommandType = CommandType.Text;
                com.CommandText = "Select FromInventory, ProdCode, Quantity From ShipDetail Where ShipNo = @ShipNo";
                com.Parameters.AddWithValue("@ShipNo", shipno);
                //dr = com.ExecuteReader(CommandBehavior.CloseConnection)
                dr = com.ExecuteReader();

                try
                {
                    if (dr.Read())
                    {
                        if (dr[0].ToString().ToUpper().Equals("TRUE"))
                            isFromInventory = true;
                        else if (dr[0].ToString().ToUpper().Equals("FALSE"))
                            isFromInventory = false;
                        prodcode = dr[1].ToString();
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
                        //com.Parameters.Clear()
                        //com.CommandType = CommandType.StoredProcedure
                        //com.CommandText = "Inventory_Trans"
                        //com.Parameters.AddWithValue("@TransType", 32)
                        //com.Parameters.AddWithValue("@ProdCode", prodcode)
                        //com.Parameters.AddWithValue("@Quantity", quantity)
                        //com.Parameters.AddWithValue("@UserID", userid)
                        //com.Parameters.AddWithValue("@Remark", shipno)
                        //Try
                        //    returnCode = com.ExecuteNonQuery()
                        //Catch ex As Exception
                        //    Throw New Exception("Problem releasing reserved inventory")
                        //End Try

                        //com.CommandType = CommandType.Text
                        //com.CommandText = "Update ShipDetail " + _
                        //                        "set FromInventory = 1 " + _
                        //                        "Where shipno = @ShipNo"
                        //com.Parameters.Clear()
                        //com.Parameters.AddWithValue("@ShipNo", shipno)
                        //com.ExecuteNonQuery()

                        //change by mandy on 2005 
                        //com.Parameters.Clear()
                        //com.CommandType = CommandType.StoredProcedure
                        //com.CommandText = "Inventory_ReserveDed"
                        //com.Parameters.AddWithValue("@Shipno", shipno)
                        //Try
                        //    returnCode = com.ExecuteNonQuery()
                        //Catch ex As Exception
                        //    Throw New Exception("Problem releasing reserved inventory")
                        //End Try
                    }//Is this code necessary?
                }

                com.Parameters.Clear();
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = "jsp_addShipLog";
                com.Parameters.AddWithValue("@ShipNo", shipno);
                com.Parameters.AddWithValue("@StatusID", newstatus);
                com.Parameters.AddWithValue("@UserID", userid);
                if (newstatus == 53)
                {
                    remark = remark + " picked up the product";
                }
                com.Parameters.AddWithValue("@Remark", remark);

                com.ExecuteNonQuery();

                //tran.Commit();
            }
            catch (Exception ex)
            {
                //if (cn.State == ConnectionState.Open)
                //{
                //    tran.Rollback("CheckPoint");
                //}
                hasError = true;
                returnString = ex.Message;
            }
            //finally
            //{
            //    //dr.Close()
            //    if (cn.State != ConnectionState.Closed)
            //    {
            //        cn.Close();
            //    }
            //}

            if (hasError == true)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        //     End Revisions -------------------------------------------------------------


        private bool UpdateStatus(decimal shipno, string userid, int newstatus, string remark, ref string returnString)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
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
                com.Parameters.AddWithValue("@ShipNo", shipno);
                //dr = com.ExecuteReader(CommandBehavior.CloseConnection)
                dr = com.ExecuteReader();

                try
                {
                    if (dr.Read())
                    {
                        if (dr[0].ToString().ToUpper().Equals("TRUE"))
                            isFromInventory = true;
                        else if (dr[0].ToString().ToUpper().Equals("FALSE"))
                            isFromInventory = false;
                        prodcode = dr[1].ToString();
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
                        //com.Parameters.Clear()
                        //com.CommandType = CommandType.StoredProcedure
                        //com.CommandText = "Inventory_Trans"
                        //com.Parameters.AddWithValue("@TransType", 32)
                        //com.Parameters.AddWithValue("@ProdCode", prodcode)
                        //com.Parameters.AddWithValue("@Quantity", quantity)
                        //com.Parameters.AddWithValue("@UserID", userid)
                        //com.Parameters.AddWithValue("@Remark", shipno)
                        //Try
                        //    returnCode = com.ExecuteNonQuery()
                        //Catch ex As Exception
                        //    Throw New Exception("Problem releasing reserved inventory")
                        //End Try

                        //com.CommandType = CommandType.Text
                        //com.CommandText = "Update ShipDetail " + _
                        //                        "set FromInventory = 1 " + _
                        //                        "Where shipno = @ShipNo"
                        //com.Parameters.Clear()
                        //com.Parameters.AddWithValue("@ShipNo", shipno)
                        //com.ExecuteNonQuery()

                        //change by mandy on 2005 
                        //com.Parameters.Clear()
                        //com.CommandType = CommandType.StoredProcedure
                        //com.CommandText = "Inventory_ReserveDed"
                        //com.Parameters.AddWithValue("@Shipno", shipno)
                        //Try
                        //    returnCode = com.ExecuteNonQuery()
                        //Catch ex As Exception
                        //    Throw New Exception("Problem releasing reserved inventory")
                        //End Try
                    }
                }

                com.Parameters.Clear();
                com.CommandType = CommandType.StoredProcedure;
                com.CommandText = "jsp_addShipLog";
                com.Parameters.AddWithValue("@ShipNo", shipno);
                com.Parameters.AddWithValue("@StatusID", newstatus);
                com.Parameters.AddWithValue("@UserID", userid);
                if (newstatus == 53)
                {
                    remark = remark + " picked up the product";
                }
                com.Parameters.AddWithValue("@Remark", remark);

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


        public bool CheckShipCancelRec(int Shipno)
        {
            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();

            try
            {
                SqlCommand myCmd = new SqlCommand("select * from Latestshiplog a with(nolock) " + "where statusid in (select statusid from statusmapping with(nolock) " + "where [Group] in ('Normal Outstanding' , 'Returned Outstanding' ) ) and a.shipno = @shipno ", myConn);
                myCmd.CommandType = CommandType.Text;

                myCmd.Parameters.AddWithValue("@Shipno", Shipno);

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

        public DataSet checkshipinfo(decimal Shipno)
        {

            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            string SQL = null;

            SQL = "select Prodcode  , Quantity , FromInventory , warehouseid  from shipheader a with(nolock)" + " inner join shipdetail b with(nolock) on a.shipno = b.shipno where a.shipno = @Shipno  ";

            SqlCommand myCmd = new SqlCommand(SQL, myConn);

            myCmd.Parameters.AddWithValue("@Shipno", SqlDbType.Decimal);
            myCmd.Parameters["@Shipno"].Value = Shipno;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            DataSet myDs = new DataSet();

            myDataAdapter.Fill(myDs);
            return myDs;
        }

        public string GetCourierID(string courier, decimal shipno, SqlConnection connection, SqlTransaction transaction)
        {
            var sqlCommand = new SqlCommand();
            sqlCommand.CommandText = "select ID  from Courier a with(nolock) where REPLACE(REPLACE(REPLACE(fullname, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') = @Courier";
            sqlCommand.CommandType = CommandType.Text;
            sqlCommand.Connection = connection;
            sqlCommand.Transaction = transaction;
            sqlCommand.Parameters.AddWithValue("@Courier", courier);
            var CourierID = Convert.ToString(sqlCommand.ExecuteScalar());
           
            if (!String.IsNullOrEmpty(CourierID))
            {
                sqlCommand.Parameters.Clear();
                sqlCommand.CommandText = "jsp_addNewAWB";
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.Parameters.Clear();
                sqlCommand.Parameters.AddWithValue("@ShipNo", shipno);
                sqlCommand.Parameters.AddWithValue("@CourierID", CourierID);
                sqlCommand.ExecuteNonQuery();
            }
            return CourierID;
        }
     

        public bool Checkwarehouse(int warehouseid)
        {

            SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            string SQL = null;
            try
            {
                SQL = "Select * from validwarehouse with(Nolock)  where warehouseid =  @warehouseid  ";
                SqlCommand myCommand = new SqlCommand(SQL, myConnection);
                myCommand.Parameters.AddWithValue("@warehouseid", warehouseid);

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

        public bool CheckwarehouseShipno(int Shipno, int Fromwarehouse)
        {
            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();

            try
            {
                SqlCommand myCmd = new SqlCommand("select * from Latestshiplog a with(nolock) inner join shipheader b with(nolock) on a.shipno = b.shipno " + "where statusid in (select statusid from statusmapping with(nolock) " + "where [Group] in ( 'Normal Outstanding', 'Held Shipments', 'Returned Outstanding' ) ) and a.shipno = @shipno and b.warehouseid = @warehouseid ", myConn);
                myCmd.CommandType = CommandType.Text;

                myCmd.Parameters.AddWithValue("@Shipno", Shipno);
                myCmd.Parameters.AddWithValue("@warehouseid", Fromwarehouse);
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


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     15-May-2011   Steven Zhang        Override WMSShipment with transaction
        private bool WMSShipment_Insert(DataSet ShipTable, string UserID, string Type, SqlConnection cn, SqlTransaction tran)
        {
            SqlCommand myCmd = new SqlCommand();
            int i = 0;
            string SQL = null;

            int BAtchNo = 0;

            myCmd.Connection = cn;
            myCmd.Transaction = tran;

            try
            {
                SQL = "SELECT MAX(Batchno) FROM WMS_Shipment with(Nolock)" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @Ndate and [Type] = @NType ";
                myCmd.CommandText = SQL;
                myCmd.Parameters.AddWithValue("@Ndate", String.Format("{0:yyyy/MM/dd}", System.DateTime.Now));
                myCmd.Parameters.AddWithValue("@NType", Type);
                myCmd.CommandType = CommandType.Text;

                BAtchNo = (Convert.IsDBNull(myCmd.ExecuteScalar()) ? 0 : Convert.ToInt32(myCmd.ExecuteScalar())) + 1;
                myCmd.Parameters.Clear();

                for (i = 0; i <= ShipTable.Tables[0].Rows.Count - 1; i++)
                {
                    myCmd.CommandText = "WMS_ShipmentInsert";
                    myCmd.CommandType = CommandType.StoredProcedure;
                    myCmd.Parameters.AddWithValue("@ShipNo", ShipTable.Tables[0].Rows[i]["ShipNo"]);


                    myCmd.Parameters.AddWithValue("@BatchNo", BAtchNo);
                    myCmd.Parameters.AddWithValue("@UserID", UserID);


                    myCmd.Parameters.AddWithValue("@Type", Type);
                    myCmd.ExecuteNonQuery();
                    myCmd.Parameters.Clear();
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        //     End Revisions -------------------------------------------------------------

        private bool WMSShipment_Insert(DataSet ShipTable, string UserID, string Type)
        {
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();
            SqlCommand myCmd = new SqlCommand();
            SqlTransaction myTrans = myConn.BeginTransaction();
            int i = 0;
            string SQL = null;

            int BAtchNo = 0;

            //change userid on 2009.02.02
            // UserID = "W_" + UserID

            myCmd.Connection = myConn;
            myCmd.Transaction = myTrans;

            try
            {
                SQL = "SELECT MAX(Batchno) FROM WMS_Shipment with(Nolock)" + " WHERE CONVERT(VARCHAR, CreateDate, 111) = @Ndate and [Type] = @NType ";
                myCmd.CommandText = SQL;
                myCmd.Parameters.AddWithValue("@Ndate", String.Format("{0:yyyy/MM/dd}", System.DateTime.Now));
                myCmd.Parameters.AddWithValue("@NType", Type);
                myCmd.CommandType = CommandType.Text;

                BAtchNo = (Convert.IsDBNull(myCmd.ExecuteScalar()) ? 0 : Convert.ToInt32(myCmd.ExecuteScalar())) + 1;
                myCmd.Parameters.Clear();

                for (i = 0; i <= ShipTable.Tables[0].Rows.Count - 1; i++)
                {
                    myCmd.CommandText = "WMS_ShipmentInsert";
                    myCmd.CommandType = CommandType.StoredProcedure;
                    myCmd.Parameters.AddWithValue("@ShipNo", ShipTable.Tables[0].Rows[i]["ShipNo"]);


                    myCmd.Parameters.AddWithValue("@BatchNo", BAtchNo);
                    myCmd.Parameters.AddWithValue("@UserID", UserID);


                    myCmd.Parameters.AddWithValue("@Type", Type);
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

        private string UpdateWarehouse(DataSet UpdateDetails, string UserID, int Towarehouse, string remark)
        {

            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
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
                myCmd.Parameters.AddWithValue("@Towarehouse", Towarehouse);

                ToDescription = myCmd.ExecuteScalar().ToString();
                //  myCmd.ExecuteNonQuery()

                for (i = 0; i <= UpdateDetails.Tables[0].Rows.Count - 1; i++)
                {

                    //get shipment information 

                    SQL = "Select a.Shipno , logno ,  statusid , description as Fromwarehouse , b.remark from shipheader a with(nolock) " + " inner join latestshiplog b with(nolock) on a.shipno = b.shipno left outer join validwarehouse h with(nolock) on a.warehouseid = h.warehouseid " + " where a.shipno = @shipno";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Tables[0].Rows[i]["Shipno"]);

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

                    myCmd.Parameters.AddWithValue("@Shipno", shipno);
                    myCmd.Parameters.AddWithValue("@UserID", UserID);
                    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description);
                    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription);
                    myCmd.Parameters.AddWithValue("@Date", System.DateTime.Now);
                    myCmd.Parameters.AddWithValue("@Wremark", remark);
                    myCmd.ExecuteNonQuery();

                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@Shipno, 23, @Date , @UserID ," + " 'From ' + @Fromwarehouse  + ' to ' +  @Towarehouse  + ' ' + @Wremark )";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();

                    myCmd.Parameters.AddWithValue("@Shipno", shipno);
                    myCmd.Parameters.AddWithValue("@UserID", UserID);
                    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description);
                    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription);
                    myCmd.Parameters.AddWithValue("@Date", System.DateTime.Now);
                    myCmd.Parameters.AddWithValue("@Wremark", remark);
                    myCmd.ExecuteNonQuery();

                    if (!(statusid == 23 | statusid == 51 | statusid == 54))
                    {
                        SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@Shipno, @StatusID, @Date , @UserID," + " @Remark  )";
                        myCmd.CommandText = SQL;
                        myCmd.CommandType = CommandType.Text;
                        myCmd.Parameters.Clear();
                        myCmd.Parameters.AddWithValue("@Shipno", shipno);
                        myCmd.Parameters.AddWithValue("@StatusID", statusid);
                        myCmd.Parameters.AddWithValue("@UserID", UserID);
                        myCmd.Parameters.AddWithValue("@Date", System.DateTime.Now);
                        myCmd.Parameters.AddWithValue("@Remark", Lremark);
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

                    //    myCmd.Parameters.AddWithValue("@Shipno", shipno)
                    //    myCmd.Parameters.AddWithValue("@UserID", UserID)
                    //    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description)
                    //    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription)
                    //    myCmd.Parameters.AddWithValue("@Date", Date.Now)
                    //    myCmd.Parameters.AddWithValue("@Wremark", remark)
                    //    myCmd.ExecuteNonQuery()



                    //    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" & _
                    //                         " VALUES(@Shipno, 23, @Date , @UserID," & _
                    //                        " ''  )"
                    //    myCmd.CommandText = SQL
                    //    myCmd.CommandType = CommandType.Text
                    //    myCmd.Parameters.Clear()
                    //    myCmd.Parameters.AddWithValue("@Shipno", shipno)
                    //    myCmd.Parameters.AddWithValue("@UserID", UserID)
                    //    myCmd.Parameters.AddWithValue("@Date", Date.Now)
                    //    myCmd.ExecuteNonQuery()

                    //Else
                    //    SQL = "Update Shiplog Set Remark =  @remark + " & _
                    //         " ' From ' + @Fromwarehouse + ' to ' + @Towarehouse + ' ' + @UserID + ' ' + @Date + ' ' + @Wremark" & _
                    //        " where Logno = @Logno  and Shipno = @Shipno  "
                    //    myCmd.CommandText = SQL
                    //    myCmd.CommandType = CommandType.Text
                    //    myCmd.Parameters.Clear()
                    //    myCmd.Parameters.AddWithValue("@remark", Lremark)
                    //    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description)
                    //    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription)
                    //    myCmd.Parameters.AddWithValue("@UserID", UserID)
                    //    myCmd.Parameters.AddWithValue("@Logno", logno)
                    //    myCmd.Parameters.AddWithValue("@Shipno", shipno)
                    //    myCmd.Parameters.AddWithValue("@Date", Date.Now)
                    //    myCmd.Parameters.AddWithValue("@Wremark", remark)
                    //    myCmd.ExecuteNonQuery()

                    //    SQL = "Update Latestshiplog Set Remark =  @remark + " & _
                    //          " ' From ' + @Fromwarehouse + ' to ' + @Towarehouse + ' ' + @UserID + ' ' + @Date + ' ' + @Wremark" & _
                    //         " where Logno = @Logno  and Shipno = @Shipno  "
                    //    myCmd.CommandText = SQL
                    //    myCmd.CommandType = CommandType.Text
                    //    myCmd.Parameters.Clear()
                    //    myCmd.Parameters.AddWithValue("@remark", Lremark)
                    //    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description)
                    //    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription)
                    //    myCmd.Parameters.AddWithValue("@UserID", UserID)
                    //    myCmd.Parameters.AddWithValue("@Logno", logno)
                    //    myCmd.Parameters.AddWithValue("@Shipno", shipno)
                    //    myCmd.Parameters.AddWithValue("@Date", Date.Now)
                    //    myCmd.Parameters.AddWithValue("@Wremark", remark)
                    //    myCmd.ExecuteNonQuery()
                    //End If

                    //update shipheader
                    SQL = "Update ShipHeader Set warehouseid = @warehouseid " + "Where ShipNo = @ShipNo";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", shipno);
                    myCmd.Parameters.AddWithValue("@warehouseid", Towarehouse);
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
        //     Date          Name                Description
        //     17-June-2011  Kerry Guo           Add Transaction for functions used by Transfer Shipment
        private string UpdateWarehouse(DataSet UpdateDetails, string UserID, int Towarehouse, string remark, SqlConnection connection, SqlTransaction transaction)
        {

            //SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            //myConn.Open();
            //SqlTransaction myTrans = myConn.BeginTransaction();
            SqlCommand myCmd = new SqlCommand();
            myCmd.Connection = connection;
            myCmd.Transaction = transaction;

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
                myCmd.Parameters.AddWithValue("@Towarehouse", Towarehouse);

                ToDescription = myCmd.ExecuteScalar().ToString();
                //  myCmd.ExecuteNonQuery()

                for (i = 0; i <= UpdateDetails.Tables[0].Rows.Count - 1; i++)
                {

                    //get shipment information 

                    SQL = "Select a.Shipno , logno ,  statusid , description as Fromwarehouse , b.remark from shipheader a with(nolock) " + " inner join latestshiplog b with(nolock) on a.shipno = b.shipno left outer join validwarehouse h with(nolock) on a.warehouseid = h.warehouseid " + " where a.shipno = @shipno";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", UpdateDetails.Tables[0].Rows[i]["Shipno"]);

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
                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@Shipno, 250, @Date , @UserID ," + " 'From ' + @Fromwarehouse  + ' to ' +  @Towarehouse  + ' (CS0001) ' + @Wremark )";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();

                    myCmd.Parameters.AddWithValue("@Shipno", shipno);
                    myCmd.Parameters.AddWithValue("@UserID", UserID);
                    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description);
                    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription);
                    myCmd.Parameters.AddWithValue("@Date", System.DateTime.Now);
                    myCmd.Parameters.AddWithValue("@Wremark", remark);
                    myCmd.ExecuteNonQuery();

                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@Shipno, 23, @Date , @UserID ," + " 'From ' + @Fromwarehouse  + ' to ' +  @Towarehouse  + ' (CS0001) ' + @Wremark )";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();

                    myCmd.Parameters.AddWithValue("@Shipno", shipno);
                    myCmd.Parameters.AddWithValue("@UserID", UserID);
                    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description);
                    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription);
                    myCmd.Parameters.AddWithValue("@Date", System.DateTime.Now);
                    myCmd.Parameters.AddWithValue("@Wremark", remark);
                    myCmd.ExecuteNonQuery();

                    if (!(statusid == 23 | statusid == 51 | statusid == 54))
                    {
                        SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" + " VALUES(@Shipno, @StatusID, @Date , @UserID," + " @Remark  )";
                        myCmd.CommandText = SQL;
                        myCmd.CommandType = CommandType.Text;
                        myCmd.Parameters.Clear();
                        myCmd.Parameters.AddWithValue("@Shipno", shipno);
                        myCmd.Parameters.AddWithValue("@StatusID", statusid);
                        myCmd.Parameters.AddWithValue("@UserID", UserID);
                        myCmd.Parameters.AddWithValue("@Date", System.DateTime.Now);
                        myCmd.Parameters.AddWithValue("@Remark", Lremark);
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

                    //    myCmd.Parameters.AddWithValue("@Shipno", shipno)
                    //    myCmd.Parameters.AddWithValue("@UserID", UserID)
                    //    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description)
                    //    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription)
                    //    myCmd.Parameters.AddWithValue("@Date", Date.Now)
                    //    myCmd.Parameters.AddWithValue("@Wremark", remark)
                    //    myCmd.ExecuteNonQuery()



                    //    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" & _
                    //                         " VALUES(@Shipno, 23, @Date , @UserID," & _
                    //                        " ''  )"
                    //    myCmd.CommandText = SQL
                    //    myCmd.CommandType = CommandType.Text
                    //    myCmd.Parameters.Clear()
                    //    myCmd.Parameters.AddWithValue("@Shipno", shipno)
                    //    myCmd.Parameters.AddWithValue("@UserID", UserID)
                    //    myCmd.Parameters.AddWithValue("@Date", Date.Now)
                    //    myCmd.ExecuteNonQuery()

                    //Else
                    //    SQL = "Update Shiplog Set Remark =  @remark + " & _
                    //         " ' From ' + @Fromwarehouse + ' to ' + @Towarehouse + ' ' + @UserID + ' ' + @Date + ' ' + @Wremark" & _
                    //        " where Logno = @Logno  and Shipno = @Shipno  "
                    //    myCmd.CommandText = SQL
                    //    myCmd.CommandType = CommandType.Text
                    //    myCmd.Parameters.Clear()
                    //    myCmd.Parameters.AddWithValue("@remark", Lremark)
                    //    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description)
                    //    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription)
                    //    myCmd.Parameters.AddWithValue("@UserID", UserID)
                    //    myCmd.Parameters.AddWithValue("@Logno", logno)
                    //    myCmd.Parameters.AddWithValue("@Shipno", shipno)
                    //    myCmd.Parameters.AddWithValue("@Date", Date.Now)
                    //    myCmd.Parameters.AddWithValue("@Wremark", remark)
                    //    myCmd.ExecuteNonQuery()

                    //    SQL = "Update Latestshiplog Set Remark =  @remark + " & _
                    //          " ' From ' + @Fromwarehouse + ' to ' + @Towarehouse + ' ' + @UserID + ' ' + @Date + ' ' + @Wremark" & _
                    //         " where Logno = @Logno  and Shipno = @Shipno  "
                    //    myCmd.CommandText = SQL
                    //    myCmd.CommandType = CommandType.Text
                    //    myCmd.Parameters.Clear()
                    //    myCmd.Parameters.AddWithValue("@remark", Lremark)
                    //    myCmd.Parameters.AddWithValue("@Fromwarehouse", Description)
                    //    myCmd.Parameters.AddWithValue("@Towarehouse", ToDescription)
                    //    myCmd.Parameters.AddWithValue("@UserID", UserID)
                    //    myCmd.Parameters.AddWithValue("@Logno", logno)
                    //    myCmd.Parameters.AddWithValue("@Shipno", shipno)
                    //    myCmd.Parameters.AddWithValue("@Date", Date.Now)
                    //    myCmd.Parameters.AddWithValue("@Wremark", remark)
                    //    myCmd.ExecuteNonQuery()
                    //End If

                    //update shipheader
                    SQL = "Update ShipHeader Set warehouseid = @warehouseid " + "Where ShipNo = @ShipNo";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", shipno);
                    myCmd.Parameters.AddWithValue("@warehouseid", Towarehouse);
                    myCmd.ExecuteNonQuery();
                }

                //myTrans.Commit();
                return "0";
            }
            catch (Exception e)
            {
                //try
                //{
                //    myTrans.Rollback();

                //}
                //catch (SqlException ex)
                //{
                //    if ((myTrans.Connection != null))
                //    {
                //        return "9";
                //    }
                //}
                return "9";
            }
            //finally
            //{
            //    if (myConn.State != ConnectionState.Closed)
            //    {
            //        myConn.Close();
            //    }
            //}
        }

        public DataSet wsShipUnPack(string Password, int warehouseid, string UserID, DataSet ShipPackTable)
        {
            DataSet functionReturnValue = null;

            //error
            //100 Invalid password
            //101 Invalid ShipNo
            //102 Different Product Code
            //103 Invalid status
            //104 Different warehouse
            //105 Invalid ShipOutDetail (empty or >100)
            //106 Duplicate ShipNo

            //110 Error

            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();
            SqlTransaction myTrans = myConn.BeginTransaction();
            SqlCommand myCmd = new SqlCommand();
            myCmd.Connection = myConn;
            myCmd.Transaction = myTrans;

            int i = 0;
            DataSet returnData = null;

            bool chk = false;
            int Batchno = 0;

            DataRow tmpRow = null;

            DataSet Ds = new DataSet();
            DataSet rtnDs = new DataSet();
            DataSet checkdataset = null;
            DataSet checkvaliddata = null;

            DataTable Dt = new DataTable();

            try
            {
                //check warehouse
                if (CheckvalidWarehouse(warehouseid) == false)
                {
                    returnData = CreateBulkTable("104");
                    return returnData;
                }

                //check password
                if (!IsPasswordValid(Password))
                {
                    returnData = CreateBulkTable("100");
                    return returnData;
                    return functionReturnValue;
                }
                //check userid
                if (string.IsNullOrEmpty(UserID.Trim()))
                {
                    returnData = CreateBulkTable("110");
                    return returnData;
                    return functionReturnValue;
                }

                //change userid on 2009.02.02
                UserID = "W_" + UserID;

                //check excess and empty record
                if (ShipPackTable.Tables[0].Rows.Count == 0 | ShipPackTable.Tables[0].Rows.Count > 101)
                {
                    returnData = CreateBulkTable("105");
                    return returnData;
                    return functionReturnValue;
                }

                //Default insert warehouse = 1 
                // warehouseid = 1
                //Insert Bulk unpack record
                //  If BulkShipInsert(ShipPackTable, warehouseid, Batchno, UserID, 3) = True Then
                string BatchnoString = Batchno.ToString();
                if (ShipInsert(ShipPackTable, 0, 0, ref BatchnoString, UserID.ToString(), "", "3") == true)
                {
                    Batchno = Convert.ToInt32(BatchnoString);
                    if (CheckBulkUnpackDuplicate(Batchno, "3") == false)
                    {
                        returnData = CreateBulkTable("106");
                        return returnData;
                        return functionReturnValue;
                    }

                    //  check warehouse , statusid , prodcode 
                    checkvaliddata = CheckUnPackBulkData(BulkUpdateList(Batchno.ToString(), "3"));
                    if (checkvaliddata.Tables[0].Rows.Count > 0)
                    {
                        return checkvaliddata;
                        return functionReturnValue;
                    }

                    //Process update 


                    if ((BulkUnpackAdd(BulkUpdateList(Batchno.ToString(), "3"), UserID, Batchno)) == "9")
                    {
                        returnData = CreateBulkTable("110");
                        return returnData;
                        return functionReturnValue;
                    }
                    else
                    {
                        returnData = CreateBulkTable("111");
                        return returnData;
                    }
                }
                else
                {
                    //Error Insert 
                    returnData = CreateBulkTable("110");
                    return returnData;
                    return functionReturnValue;
                }
                myTrans.Commit();
            }
            catch (Exception ex)
            {
                AddErrorLog(String.Format("{0:yyyyMMdd}", System.DateTime.Now), "", "WMSWebService", "Internal WS Err Msg - wsShipunPack : " + ex.Message);
                returnData = CreateBulkTable("110");
                return returnData;
            }
            finally
            {
                myConn.Close();
                myConn.Dispose();
            }
            return functionReturnValue;
        }

        public DataSet wsShipOut(string Password, string CourierID, int WarehouseID, string UserID, DataSet ShipOutDetail, SqlConnection connection, SqlTransaction transaction)
        {
            DataSet functionReturnValue = null;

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

            SqlCommand myCmd = new SqlCommand();

            string Checkpt = null;
            bool AWBBatchUpload = false;

            //change warehouse 
            // WarehouseID = 1

            DataSet myDs = new DataSet();
            DataTable myDt = new DataTable();
            myDt.Columns.Add("ShipNo");
            myDt.Columns.Add("ProdCode");
            myDt.Columns.Add("ErrorCode");

            DataRow dr = null;

            //Check whether data is from AWB Batch Upload
            if (ShipOutDetail.Tables[0].Columns.Contains("PODRemark"))
            {
                AWBBatchUpload = true;
            }


            if (CheckvalidWarehouse(WarehouseID) == false)
            {
                dr = myDt.NewRow();
                dr["ShipNo"] = 0;
                dr["ProdCode"] = "";
                dr["ErrorCode"] = 105;
                myDt.Rows.Add(dr);
                myDs.Tables.Add(myDt);
                return myDs;
                return functionReturnValue;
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
                chkDate = String.Format("{0:yyyy/MM/dd}", System.DateTime.Now);

                DataSet chkDs = null;
                SqlDataAdapter myDataAdapter = default(SqlDataAdapter);

                myCmd.Connection = connection;
                myCmd.Transaction = transaction;

                //get batchno
                SQL = "SELECT ISNULL(MAX(BatchNo), 0) AS BatchNo FROM WMS_Shipment with(nolock)" + " WHERE CONVERT(varchar(10), CreateDate, 111) = @chkDate" + " AND Type = 2";

                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.AddWithValue("@chkDate", chkDate);

                BatchNo = (Convert.IsDBNull(myCmd.ExecuteScalar()) ? 0 : Convert.ToInt32(myCmd.ExecuteScalar())) + 1;

                Checkpt = "4";

                //  add to WMS_Shipment
                for (i = 0; i <= ShipOutDetail.Tables[0].Rows.Count - 1; i++)
                {
                    myCmd.CommandText = "WMS_BulkShipAdd";
                    myCmd.CommandType = CommandType.StoredProcedure;

                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", ShipOutDetail.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.Parameters.AddWithValue("@ProdCode", ShipOutDetail.Tables[0].Rows[i]["ProdCode"]);
                    myCmd.Parameters.AddWithValue("@AWB", ShipOutDetail.Tables[0].Rows[i]["AWB"]);
                    myCmd.Parameters.AddWithValue("@CourierID", CourierID.ToUpper());
                    myCmd.Parameters.AddWithValue("@WarehouseID", WarehouseID);
                    myCmd.Parameters.AddWithValue("@BatchNo", BatchNo);
                    myCmd.Parameters.AddWithValue("@UserID", UserID.ToUpper());
                    myCmd.Parameters.AddWithValue("@Type", 2);

                    myCmd.ExecuteNonQuery();

                    Checkpt = "5";
                }

                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }
                //myTransaction = myConn.BeginTransaction();
                myCmd.Connection = connection;
                myCmd.Transaction = transaction;

                //check duplicate shipno
                int chkDuplicate = 0;
                SQL = "SELECT ISNULL(Count(Total), 0) FROM (SELECT Count(*) AS Total" + " FROM WMS_Shipment with(nolock)" + " WHERE CONVERT(varchar(10), CreateDate, 111) = @chkDate" + " AND BatchNo = @BatchNo AND UpdateFlag = 0 AND Type = 2" + " GROUP BY ShipNo Having Count(*) > 1) AS a";

                myCmd.CommandText = SQL;
                myCmd.CommandType = CommandType.Text;
                myCmd.Parameters.Clear();
                myCmd.Parameters.AddWithValue("@chkDate", chkDate);
                myCmd.Parameters.AddWithValue("@BatchNo", BatchNo);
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
                    Checkpt = "7";
                    return myDs;
                }

                int flag = 0;
                ShipOutDetail.Tables[0].Columns.Add("FromInventory");
                ShipOutDetail.Tables[0].Columns.Add("Quantity");

                for (i = 0; i <= ShipOutDetail.Tables[0].Rows.Count - 1; i++)
                {
                    SQL = "SELECT CourierID, StatusID, ProdCode, WarehouseID, FromInventory, Quantity" + " FROM AWB with(nolock)" + " INNER JOIN LatestShipLog with(nolock) ON AWB.ShipNo = LatestShipLog.ShipNo" + " INNER JOIN ShipDetail with(nolock) ON AWB.ShipNo = ShipDetail.ShipNo" + " INNER JOIN ShipHeader with(nolock) ON AWB.ShipNo = ShipHeader.ShipNo" + " WHERE AWB.ShipNo = @ShipNo";

                    myCmd.Parameters.Clear();
                    myCmd.Parameters.AddWithValue("@ShipNo", ShipOutDetail.Tables[0].Rows[i]["ShipNo"]);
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
                        if (!AWBBatchUpload)
                        {
                            if (chkDs.Tables[0].Rows[0]["StatusID"].ToString() != "52")
                            {
                                Checkpt = "11";
                                dr = myDt.NewRow();
                                dr["ShipNo"] = ShipOutDetail.Tables[0].Rows[i]["ShipNo"];
                                dr["ProdCode"] = ShipOutDetail.Tables[0].Rows[i]["ProdCode"];
                                dr["ErrorCode"] = 103;
                                myDt.Rows.Add(dr);
                                flag = 1;
                            }
                        }

                        //check if the same courier
                        if (chkDs.Tables[0].Rows[0]["CourierID"].ToString() != CourierID.ToUpper().ToString())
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
                        if (chkDs.Tables[0].Rows[0]["WarehouseID"].ToString() != WarehouseID.ToString())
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
                    myCmd.Parameters.AddWithValue("@chkDate", chkDate);
                    myCmd.Parameters.AddWithValue("@BatchNo", BatchNo);

                    chkDs = new DataSet();
                    myDataAdapter = new SqlDataAdapter(myCmd);
                    myDataAdapter.Fill(chkDs);
                    Checkpt = "15";
                    //For x = 0 To chkDs.Tables(0).Rows.Count - 1
                    //    'check if enough pending quantity
                    //    If wsShip.CheckStockOut(chkDs.Tables(0).Rows(x).Item("ProdCode"), _
                    //                            chkDs.Tables(0).Rows(x).Item("Total"), _
                    //                            chkDs.Tables(0).Rows(x).Item("FromInventory"), WarehouseID) = 9 Then
                    //        dr = myDt.NewRow()
                    //        dr("ShipNo") = 0
                    //        dr("ProdCode") = chkDs.Tables(0).Rows(x).Item("ProdCode")
                    //        dr("ErrorCode") = 109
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
                
                    if (AWBBatchUpload)
                    {
                        returnmsg = AddTransactionAWBBatchUpload(ShipOutDetail.Tables[0], UserID.ToUpper(), System.DateTime.Now, CourierID.ToUpper(), chkDate, BatchNo, connection, transaction);
                    }
                    else
                    {
                        returnmsg = AddTransactionAWB(ShipOutDetail.Tables[0], UserID.ToUpper(), System.DateTime.Now, CourierID.ToUpper(), chkDate, BatchNo, connection, transaction);
                    }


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
                return myDs;

            }
            catch (SqlException ex) 
            {
                AddErrorLog(String.Format("{0:yyyyMMdd}", System.DateTime.Now), "", "WMSWebService", string.Format("Exception Message:{0}\nException Stack:{1}\nInnerException Message:{2}", ex.Message, ex.StackTrace, (ex.InnerException != null ? ex.InnerException.Message : "NO InnerException!")));

                if (ex.Number == 1205) 
                {
                    dr = myDt.NewRow();
                    dr["ShipNo"] = 0;
                    dr["ProdCode"] = "";
                    dr["ErrorCode"] = 1205;
                    myDt.Rows.Add(dr);
                    myDs.Tables.Add(myDt);
                    return myDs;
                }

                dr = myDt.NewRow();
                dr["ShipNo"] = 0;
                dr["ProdCode"] = "";
                dr["ErrorCode"] = 110;
                myDt.Rows.Add(dr);
                myDs.Tables.Add(myDt);
                return myDs;
            }
            catch (Exception ex)
            {
                AddErrorLog(String.Format("{0:yyyyMMdd}", System.DateTime.Now), "", "WMSWebService", string.Format("Exception Message:{0}\nException Stack:{1}\nInnerException Message:{2}", ex.Message, ex.StackTrace, (ex.InnerException != null ? ex.InnerException.Message : "NO InnerException!")));

                dr = myDt.NewRow();
                dr["ShipNo"] = 0;
                dr["ProdCode"] = "";
                dr["ErrorCode"] = 110;
                myDt.Rows.Add(dr);
                myDs.Tables.Add(myDt);
                return myDs;
            }
            return functionReturnValue;
        }

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     14-May-2011   Steven Zhang        Add transaction scope and fix some bugs
        //     20-June       Steven Zhang        ToString
        /// <summary>
        /// wsHoldShipment is to update the shiplog and WMS_Shipment table with a specific status
        /// </summary>
        /// <param name="Password">Password</param>
        /// <param name="UserID">UserID</param>
        /// <param name="ShipHoldTable">ShipHoldTable dataset</param>
        /// <param name="updConn">SQLConnection</param>
        /// <param name="updTran">SQLTransaction</param>
        /// <returns>Return the status</returns>
        public DataSet wsHoldShipment(string Password, string UserID, DataSet ShipHoldTable, SqlConnection updConn, SqlTransaction updTran)
        {
            // - Create ErrorCode Table - '
            // myDS is a format table used to record the error shipNo and the error code.
            DataSet myDs = new DataSet();
            DataTable Dt = new DataTable();
            Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
            Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
            myDs.Tables.Add(Dt);

            bool isValid = true;
            SqlConnection chkConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);

            try
            {
                #region general check
                // - Check Password - '
                if (!IsPasswordValid(Password))
                {
                    var errRow = AddErrRowForHoldShipment(Dt, 0, 100);
                    myDs.Tables[0].Rows.Add(errRow);
                    return myDs;
                }

                // - Check UserID - '
                if (string.IsNullOrEmpty(UserID.Trim()))
                {
                    var errRow = AddErrRowForHoldShipment(Dt, 0, 101);
                    myDs.Tables[0].Rows.Add(errRow);
                    return myDs;
                }

                // - Check if Record(s) exists in Dataset ShipHoldTable - '
                if (ShipHoldTable.Tables.Count > 0)
                {
                    if (ShipHoldTable.Tables[0].Rows.Count <= 0 || ShipHoldTable.Tables[0].Rows.Count > 100)
                    {
                        var errRow = AddErrRowForHoldShipment(Dt, 0, 105);
                        myDs.Tables[0].Rows.Add(errRow);
                        return myDs;
                    }
                }
                #endregion

                #region each row check
                chkConn.Open();
                for (int ShipHoldTbCount = 0; ShipHoldTbCount <= ShipHoldTable.Tables[0].Rows.Count - 1; ShipHoldTbCount++)
                {
                    int ShipNo = Convert.ToInt32(ShipHoldTable.Tables[0].Rows[ShipHoldTbCount]["ShipNo"]);
                    string statusid = ShipHoldTable.Tables[0].Rows[ShipHoldTbCount]["StatusID"].ToString();

                    // - No Record Found - '
                    var mySQL = "select * from Latestshiplog where statusid in (Select statusid from Shipstatus where statusid " + "in (select statusid from statusmapping where [Group] = 'Normal Outstanding')) and shipno = @ShipNo";
                    var myCommand = new SqlCommand(mySQL, chkConn);
                    myCommand.CommandType = CommandType.Text;

                    var myPara = new SqlParameter("@ShipNo", SqlDbType.VarChar);
                    myPara.Value = ShipHoldTable.Tables[0].Rows[ShipHoldTbCount]["ShipNo"];
                    myCommand.Parameters.Add(myPara);

                    var myDataAdapter = new SqlDataAdapter(myCommand);
                    var chkNoRecordDS = new DataSet();
                    myDataAdapter.Fill(chkNoRecordDS);

                    bool chkNoRecordID = false;
                    for (int ShipStatusCount = 0; ShipStatusCount <= chkNoRecordDS.Tables[0].Rows.Count - 1; ShipStatusCount++)
                    {
                        //Dim statusid As String = ShipHoldTable.Tables(0).Rows(ShipHoldTbCount).Item("StatusID")
                        if (chkNoRecordDS.Tables[0].Rows[ShipStatusCount]["Shipno"].ToString() != "0")
                        {
                            chkNoRecordID = true;
                            break; // TODO: might not be correct. Was : Exit For
                        }
                    }
                    if (chkNoRecordID == false)
                    {
                        var errRow = AddErrRowForHoldShipment(Dt, ShipNo, 103);
                        myDs.Tables[0].Rows.Add(errRow);
                    }


                    // - Check Warehouse - '
                    // If CheckShipNoWarehouse(ShipNo, UserID.Trim) = False Then
                    if (CheckShipNoWarehouse(ShipNo) == false)
                    {
                        var errRow = AddErrRowForHoldShipment(Dt, ShipNo, 102);
                        myDs.Tables[0].Rows.Add(errRow);
                    }


                    // - Get Normal Outstanding (Checking for Invalid ShipStatus) - '
                    mySQL = "Select * from Shipstatus where statusid in (select statusid from statusmapping where [Group] = 'Held Shipments')";
                    myCommand = new SqlCommand(mySQL, chkConn);
                    myCommand.CommandType = CommandType.Text;

                    myDataAdapter = new SqlDataAdapter(myCommand);
                    var chkDS = new DataSet();
                    myDataAdapter.Fill(chkDS);

                    bool chkID = false;
                    for (int ShipStatusCount = 0; ShipStatusCount <= chkDS.Tables[0].Rows.Count - 1; ShipStatusCount++)
                    {
                        //Dim statusid As String = ShipHoldTable.Tables(0).Rows(ShipHoldTbCount).Item("StatusID")

                        if (statusid == chkDS.Tables[0].Rows[ShipStatusCount]["StatusID"].ToString())
                        {
                            chkID = true;
                            break; // TODO: might not be correct. Was : Exit For
                        }
                    }
                    if (chkID == false)
                    {
                        var errRow = AddErrRowForHoldShipment(Dt, ShipNo, 104);
                        myDs.Tables[0].Rows.Add(errRow);
                    }
                }
                if (myDs.Tables[0].Rows.Count > 0)
                {
                    return myDs;
                }
                chkConn.Close();
                #endregion

                // -- Modified by Tim @ 2009/09/23 -- '
                // -- Check for duplicated shipno and return all duplicated records -- '
                DataSet chkDupShipNo = CheckDuplicateShipNo(ShipHoldTable);
                if (chkDupShipNo.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow rowchk in chkDupShipNo.Tables[0].Rows)
                    {
                        var errRow = AddErrRowForHoldShipment(Dt, Convert.ToInt32(rowchk["Shipno"]), 106);
                        myDs.Tables[0].Rows.Add(errRow);
                    }
                    return myDs;
                }

                #region update database
                // - Update Hold - '
                for (int i = 0; i <= ShipHoldTable.Tables[0].Rows.Count - 1; i++)
                {
                    int StatusID = Convert.ToInt32(ShipHoldTable.Tables[0].Rows[i]["StatusID"]);
                    decimal getShipNo = Convert.ToDecimal(ShipHoldTable.Tables[0].Rows[i]["ShipNo"]);
                    string Remark = ShipHoldTable.Tables[0].Rows[i]["Remark"].ToString();
                    string returnString = null;

                    isValid = UpdateStatus(getShipNo, UserID, StatusID, Remark, ref returnString, updConn, updTran);
                    if (!isValid)
                    {
                        var errRow = AddErrRowForHoldShipment(Dt, Convert.ToInt32(getShipNo), 107);
                        myDs.Tables[0].Rows.Add(errRow);
                        return myDs;
                    }
                }

                bool check = false;
                for (int errorCount = 0; errorCount <= ShipHoldTable.Tables[0].Rows.Count - 1; errorCount++)
                {
                    int ErrorShipNo = Convert.ToInt32(ShipHoldTable.Tables[0].Rows[errorCount]["ShipNo"]);

                    check = true;
                }
                if (!check)
                {
                    var errRow = AddErrRowForHoldShipment(Dt, 0, 107);
                    myDs.Tables[0].Rows.Add(errRow);
                    return myDs;
                }
                //Temporarily Commented
                //isValid = WMSShipment_Insert(ShipHoldTable, UserID, "5", updConn, updTran);
                isValid = true;//Temporarily Added
                if (!isValid)
                {
                    var errRow = AddErrRowForHoldShipment(Dt, 0, 107);
                    myDs.Tables[0].Rows.Add(errRow);
                    return myDs;
                }

                // - Successful - '
                myDs.Tables[0].Rows.Add(AddErrRowForHoldShipment(Dt, 0, 108));
                return myDs;

                #endregion
            }
            catch (Exception ex)
            {
                if (chkConn.State != ConnectionState.Closed)
                {
                    chkConn.Close();
                }

                AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsHoldShipment: " + ex.Message);

                // - Internal Error - '
                for (int errorCount = 0; errorCount <= ShipHoldTable.Tables[0].Rows.Count - 1; errorCount++)
                {
                    int ErrorShipNo = Convert.ToInt32(ShipHoldTable.Tables[0].Rows[errorCount]["ShipNo"]);
                    var errRow = AddErrRowForHoldShipment(Dt, ErrorShipNo, 107);
                    myDs.Tables[0].Rows.Add(errRow);
                }
                return myDs;
            }
        }
        //     End Revisions -------------------------------------------------------------


        /// <summary>
        /// Add an error row into the returned dataset
        /// </summary>
        /// <param name="dt">Data table schema</param>
        /// <param name="shipNo">Ship No.</param>
        /// <param name="errorCode">Error code ID</param>
        /// <returns>Error data row</returns>
        public DataRow AddErrRowForHoldShipment(DataTable dt, int shipNo, int errorCode)
        {
            var tmpRow = dt.NewRow();
            tmpRow["ShipNo"] = shipNo;
            tmpRow["ErrorCode"] = errorCode;
            return tmpRow;
        }
        //     End Revisions -------------------------------------------------------------


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     27-June-2011  Steven Zhang        Order Processing\Release Shipment
        public DataSet wsReleaseHoldShipment(string Password, string UserID, DataSet ShipReleaseTable, SqlConnection connInv, SqlTransaction tranInv)
        {
            DataSet myDs = new DataSet();
            DataTable Dt = new DataTable();
            Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
            Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
            myDs.Tables.Add(Dt);

            try
            {
                #region general check
                //-- Check Password --'
                if (!IsPasswordValid(Password))
                {
                    DataRow tmpRow = null;
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "100";
                    myDs.Tables[0].Rows.Add(tmpRow);

                    return myDs;
                }

                //-- Check User id --'
                if (string.IsNullOrEmpty(UserID.Trim()))
                {
                    DataRow tmpRow = null;
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "101";
                    myDs.Tables[0].Rows.Add(tmpRow);

                    return myDs;
                }

                //-- Check invalid ShipOutDetail --'
                if (ShipReleaseTable.Tables[0].Rows.Count > 100 | ShipReleaseTable.Tables[0].Rows.Count == 0)
                {
                    DataRow tmpRow = null;
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "104";
                    myDs.Tables[0].Rows.Add(tmpRow);

                    return myDs;
                }
                #endregion

                #region check if each row is available
                //-- Loop through the shipno dateset for checking record exist and valid warehouse--'
                DataRow row = ShipReleaseTable.Tables[0].Rows[0];
                foreach (DataRow row_loopVariable in ShipReleaseTable.Tables[0].Rows)
                {
                    row = row_loopVariable;
                    //-- Check the shipno warehouse --'
                    // If CheckShipNoWarehouse(CInt(row.Item("ShipNo")), UserID.Trim) = False Then
                    if (CheckShipNoWarehouse(Convert.ToInt32(row["ShipNo"])) == false)
                    {
                        DataRow tmpRow = null;
                        tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = row["ShipNo"];
                        tmpRow["ErrorCode"] = "102";
                        myDs.Tables[0].Rows.Add(tmpRow);
                    }
                    //-- Check hold record --'
                    if (CheckShipHoldRec(Convert.ToInt32(row["ShipNo"])) == false)
                    {
                        DataRow tmpRow = null;
                        tmpRow = Dt.NewRow();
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
                DataSet chkDupShipNo = CheckDuplicateShipNo(ShipReleaseTable);
                if (chkDupShipNo.Tables[0].Rows.Count > 0)
                {
                    DataRow rowchk = chkDupShipNo.Tables[0].Rows[0];
                    foreach (DataRow rowchk_loopVariable in chkDupShipNo.Tables[0].Rows)
                    {
                        rowchk = rowchk_loopVariable;
                        DataRow tmpRow = null;
                        tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = rowchk["Shipno"];
                        tmpRow["ErrorCode"] = "105";
                        myDs.Tables[0].Rows.Add(tmpRow);

                    }
                    return myDs;
                }
                #endregion

                #region update ShipLog and WMS_Shipment
                UserID = "W_" + UserID;
                DataRow rowupdate = ShipReleaseTable.Tables[0].Rows[0];

                foreach (DataRow rowupdate_loopVariable in ShipReleaseTable.Tables[0].Rows)
                {
                    rowupdate = rowupdate_loopVariable;
                    var getShipNo = Convert.ToDecimal(rowupdate["ShipNo"]);
                    var remark = rowupdate["Remark"].ToString();
                    string chkStr = null;

                    if (!UpdateStatus(getShipNo, UserID, 23, remark, ref chkStr, connInv, tranInv))
                    {
                        //-- Update Error --'
                        DataRow tmpRow = null;
                        tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = rowupdate["ShipNo"];
                        tmpRow["ErrorCode"] = "110";
                        myDs.Tables[0].Rows.Add(tmpRow);
                        //Return myDs
                    }
                }
                if (myDs.Tables[0].Rows.Count > 0)
                {
                    return myDs;
                }
                //Temporarily Commented
                //if (!WMSShipment_Insert(ShipReleaseTable, UserID, "6", connInv, tranInv))
                //{
                //    DataRow tmpRow = Dt.NewRow();
                //    tmpRow["ShipNo"] = "";
                //    tmpRow["ErrorCode"] = "110";
                //    myDs.Tables[0].Rows.Add(tmpRow);
                //}
                else
                {
                    DataRow tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "111";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
                #endregion

                return myDs;
            }
            catch (Exception ex)
            {
                AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsReleaseHoldShipment: " + ex.Message);
                //-- Exception Error --'
                DataRow tmpRow = null;
                tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "110";
                myDs.Tables[0].Rows.Add(tmpRow);
                return myDs;
            }
        }
        //     End Revisions -------------------------------------------------------------


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     30-May-2011   James Zhan          Order Processing\Cancel Shipment
        public DataSet wsCancelShipment(string Password, string UserID, DataSet ShipCancelTable, SqlConnection cn, SqlTransaction tran)
        {
            DataSet functionReturnValue = null;




            DataSet myDs = new DataSet();
            DataTable Dt = new DataTable();
            Dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
            Dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
            myDs.Tables.Add(Dt);

            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            SqlTransaction myTrans = default(SqlTransaction);
            myConn.Open();

            try
            {
                myTrans = myConn.BeginTransaction();

                //-- Check Password --'
                if (!IsPasswordValid(Password))
                {
                    myTrans.Rollback();
                    DataRow tmpRow = null;
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "100";
                    myDs.Tables[0].Rows.Add(tmpRow);

                    return myDs;
                    return functionReturnValue;
                }

                //-- Check User id --'
                if (string.IsNullOrEmpty(UserID.Trim()))
                {
                    myTrans.Rollback();
                    DataRow tmpRow = null;
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "101";
                    myDs.Tables[0].Rows.Add(tmpRow);

                    return myDs;
                    return functionReturnValue;
                }

                //-- Check invalid ShipOutDetail --'
                if (ShipCancelTable.Tables[0].Rows.Count > 100 | ShipCancelTable.Tables[0].Rows.Count == 0)
                {
                    myTrans.Rollback();
                    DataRow tmpRow = null;
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = "";
                    tmpRow["ErrorCode"] = "104";
                    myDs.Tables[0].Rows.Add(tmpRow);

                    return myDs;
                    return functionReturnValue;
                }

                //-- Loop through the shipno dateset for checking record exist -'
                DataRow row = ShipCancelTable.Tables[0].Rows[0];
                foreach (DataRow row_loopVariable in ShipCancelTable.Tables[0].Rows)
                {
                    row = row_loopVariable;
                    //-- Check the shipno warehouse --'
                    // If CheckShipNoWarehouse(CInt(row.Item("ShipNo")), UserID.Trim) = False Then
                    if (CheckShipNoWarehouse(Convert.ToInt32(row["ShipNo"])) == false)
                    {
                        DataRow tmpRow = null;
                        tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = row["ShipNo"];
                        tmpRow["ErrorCode"] = "102";
                        myDs.Tables[0].Rows.Add(tmpRow);
                    }
                    //-- Check cancel record --'
                    if (CheckShipCancelRec(Convert.ToInt32(row["ShipNo"])) == false)
                    {
                        DataRow tmpRow = null;
                        tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = row["ShipNo"];
                        tmpRow["ErrorCode"] = "103";
                        myDs.Tables[0].Rows.Add(tmpRow);
                    }
                }
                if (myDs.Tables[0].Rows.Count > 0)
                {
                    myTrans.Rollback();
                    return myDs;
                    return functionReturnValue;
                }

                //-- Check duplicate number in the shipno list --'
                // -- Modified by Tim @ 2009/09/23 --'
                DataSet chkDupShipNo = CheckDuplicateShipNo(ShipCancelTable);
                if (chkDupShipNo.Tables[0].Rows.Count > 0)
                {
                    DataRow rowchk = chkDupShipNo.Tables[0].Rows[0];
                    foreach (DataRow rowchk_loopVariable in chkDupShipNo.Tables[0].Rows)
                    {
                        rowchk = rowchk_loopVariable;
                        DataRow tmpRow = null;
                        tmpRow = Dt.NewRow();
                        tmpRow["ShipNo"] = rowchk["Shipno"];
                        tmpRow["ErrorCode"] = "105";
                        myDs.Tables[0].Rows.Add(tmpRow);

                    }
                    return myDs;
                    return functionReturnValue;
                }


                UserID = "W_" + UserID;


                DataRow rowupdate = ShipCancelTable.Tables[0].Rows[0];
                foreach (DataRow rowupdate_loopVariable in ShipCancelTable.Tables[0].Rows)
                {
                    rowupdate = rowupdate_loopVariable;
                    string returnString = null;
                    // -- Modified by James @ 2011/06/16 --'
                    if (!UpdateStatus(Convert.ToDecimal(rowupdate["ShipNo"]), UserID, 101, rowupdate["Remark"].ToString(), ref returnString, cn, tran))
                    {
                        throw new Exception(string.Format("ShipNo# {0} add ship log failed. {1}", rowupdate["ShipNo"], returnString));
                    }

                    //-- No Error, Update Success --'
                    DataRow tmpRow = null;
                    tmpRow = Dt.NewRow();
                    tmpRow["ShipNo"] = rowupdate["ShipNo"];
                    tmpRow["ErrorCode"] = "111";
                    myDs.Tables[0].Rows.Add(tmpRow);
                }
                //Temporarily Commented
                //// -- Modified by James @ 2011/06/16 --'
                //if (!WMSShipment_Insert(ShipCancelTable, UserID, "11",cn,tran))
                //{
                //    throw new Exception("Insert into WMS_Shipment failed");
                //}

                myTrans.Commit();
                return myDs;


            }
            catch (Exception ex)
            {
                myTrans.Rollback();
                AddErrorLog("", UserID, "WMSWebService", "Internal WS Err Msg - wsCancelShipment: " + ex.Message);
                //-- Exception Error --'
                DataRow tmpRow = null;
                tmpRow = Dt.NewRow();
                tmpRow["ShipNo"] = "";
                tmpRow["ErrorCode"] = "110";
                myDs.Tables[0].Rows.Add(tmpRow);
                return myDs;

            }
            finally
            {
                myConn.Close();
            }
            return functionReturnValue;
        }
        //     Date          Name                Description
        //     17-June-2011  Kerry Guo           Add Transaction for functions used by Transfer Shipment
        public DataSet wsTransferSalesOrder(string Password, string UserID, DataSet ShipPackTable, int Fromwarehouse, int Towarehouse, string remark, SqlConnection connection, SqlTransaction transaction)
        {
            //DataSet functionReturnValue = null;

            SqlCommand myCmd = new SqlCommand();
            myCmd.Connection = connection;
            myCmd.Transaction = transaction;


            //int i = 0;
            DataSet returnData = null;

            //bool chk = false;
            //int Batchno = 0;

            //DataRow tmpRow = null;

            DataSet Ds = new DataSet();
            DataSet rtnDs = new DataSet();
            //DataSet checkdataset = null;
            DataSet checkvaliddata = null;

            DataTable Dt = new DataTable();


            try
            {
                // check(Password)
                if (!IsPasswordValid(Password))
                {
                    returnData = CreateBulkTable("100");
                    return returnData;
                    //return functionReturnValue;
                }
                //check userid
                if (string.IsNullOrEmpty(UserID.Trim()))
                {
                    returnData = CreateBulkTable("101");
                    return returnData;
                    //return functionReturnValue;
                }

                //'check excess and empty record
                if (ShipPackTable.Tables[0].Rows.Count == 0 | ShipPackTable.Tables[0].Rows.Count > 101)
                {
                    returnData = CreateBulkTable("104");
                    return returnData;
                    //return functionReturnValue;
                }


                DataSet chkDupShipNo = CheckDuplicateShipNo(ShipPackTable);
                if (chkDupShipNo.Tables[0].Rows.Count > 0)
                {
                    returnData = CreateBulkTable("105");
                    return returnData;
                    //return functionReturnValue;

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
                    //return functionReturnValue;
                }

                //Process update 


                //'change userid on 2009.02.02
                UserID = "W_" + UserID;

                if ((UpdateWarehouse(ShipPackTable, UserID, Towarehouse, remark, connection, transaction)) == "9")
                {
                    returnData = CreateBulkTable("110");
                    return returnData;
                    //return functionReturnValue;
                }
                else
                {
                    //Temporarily Commented
                    //bool insertSuccess = WMSShipment_Insert(ShipPackTable, UserID, "13", connection, transaction);
                    bool insertSuccess = true;
                    if (!insertSuccess)
                    {
                        throw new Exception("Insert Shipment Fail");
                    }

                    returnData = CreateBulkTable("111");
                    return returnData;
                }



                //Else

                //    'Error Insert 
                //    returnData = CreateBulkTable(110)
                //    Return returnData
                //    Exit Function
                //End If

                //myTrans.Commit();                
            }
            catch (Exception ex)
            {
                AddErrorLog(String.Format("{0:yyyyMMdd}", System.DateTime.Now), UserID, "WMSWebService", "Internal WS Err Msg - wsTransferSalesOrder: " + ex.Message);


                returnData = CreateBulkTable("110");
                return returnData;

            }
            //finally
            //{
            //    myConn.Close();
            //    myConn.Dispose();
            //}
            //return functionReturnValue;
        }

        public DataSet wsRepOffice_Update(string password, int warehouseID, string userID,
                                        DataSet shipRepTable, string remark, string AWB, string type, SqlConnection myConn, SqlTransaction Tran)
        {
            DataSet myDs = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("ShipNo", typeof(string)));
            dt.Columns.Add(new DataColumn("ErrorCode", typeof(string)));
            myDs.Tables.Add(dt);

            //SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            //myConn.Open();

            try
            {
                if (!IsPasswordValid(password))
                {
                    ReturnErrorCode(ref myDs, "", "100");
                    return myDs;
                }

                if (!CheckvalidWarehouse(warehouseID))
                {
                    ReturnErrorCode(ref myDs, "", "101");
                    return myDs;
                }

                if (type == "0" && AWB == "")
                {
                    ReturnErrorCode(ref myDs, "", "106");
                    return myDs;
                }

                if (userID == "")
                {
                    ReturnErrorCode(ref myDs, "", "102");
                    return myDs;
                }

                foreach (DataRow row in shipRepTable.Tables[0].Rows)
                {
                    int chkShipRec = CheckShipRec(warehouseID, Convert.ToInt32(row["ShipNo"]));
                    if (chkShipRec == 0)
                        ReturnErrorCode(ref myDs, row["ShipNo"].ToString(), "103");

                    string chkTCType = CheckValidTCType(Convert.ToInt32(row["ShipNo"]));
                    if (chkTCType == "9")
                        ReturnErrorCode(ref myDs, row["ShipNo"].ToString(), "104");
                }
                if (myDs.Tables[0].Rows.Count > 0)
                    return myDs;



                userID = "W_" + userID;
                string chkUpdate = AddRepOfficePickUpUpdate(shipRepTable, userID, remark, type, AWB, myConn, Tran);

                if (chkUpdate != "")
                {
                    foreach (DataRow row in shipRepTable.Tables[0].Rows)
                    {
                        ReturnErrorCode(ref myDs, row["ShipNo"].ToString(), "105");
                    }
                }
                else
                {
                    foreach (DataRow row in shipRepTable.Tables[0].Rows)
                    {
                        ReturnErrorCode(ref myDs, row["ShipNo"].ToString(), "111");
                    }
                }

                return myDs;
            }
            catch (Exception ex)
            {
                QNIvan.QNWebService QNIvan = new QNIvan.QNWebService();
                QNIvan.AddErrorLog("", userID, "WMSWebService", "Internal WS Err Msg - wsRepOffice_Update: " + ex.Message);
                foreach (DataRow row in shipRepTable.Tables[0].Rows)
                {
                    ReturnErrorCode(ref myDs, row["ShipNo"].ToString(), "110");
                }
                return myDs;
            }
            finally
            {
                //myConn.Close();
            }
        }
        public string AddRepOfficePickUpUpdate(DataSet UpdateDetail, String UserID, String Remark, String Type, String AWB, SqlConnection myConn, SqlTransaction myTrans)
        {
            //SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            //myConn.Open();
            //SqlTransaction myTrans = myConn.BeginTransaction();
            SqlCommand myCmd = new SqlCommand();
            myCmd.Connection = myConn;
            myCmd.Transaction = myTrans;

            int i;
            String SQL;

            try
            {
                for (i = 0; i <= UpdateDetail.Tables[0].Rows.Count - 1; i++)
                {
                    SQL = "Update ShipHeader " +
                            "Set Addr1 = B.Addr1, " +
                            "Addr2 = B.Addr2, " +
                            "City = B.City, " +
                            "ZipCode = B.ZipCode, " +
                            "State = B.State, " +
                            "CountryCode = IsNull(B.CountryCode, ''), " +
                            "ContactNo_Home = Case when IsNull(Y.ContactNo, '') = '' then Isnull(C.ContactNo, '') Else IsNull(Y.ContactNo, '') End,  " +
                            "ContactNo_Mobile = Case when IsNull(I.ContactNo, '')= '' Then Isnull(E.ContactNo, '') Else IsNull(I.ContactNo, '') End, " +
                            "ContactNo_Office = IsNull(D.ContactNo, '')," +
                            "RecipientName = " +
                            "Case  When F.Nature = 'I' Then " +
                            "         IsNull(G.CheckName, '') " +
                            "Else " +
                            "         IsNull(H.CompanyName, '') " +
                            "End " +
                            "From ShipHeader A " +
                            "Left outer join (Select tco,addrtype,addr1,addr2,city,zipcode,state,countrycode From  gqnet.dbo.TCOAddress with(index(PK_TCOAddress), NOLOCK) Where AddrType = 2) B " +
                            "On A.TCO = B.TCO " +
                            "Left outer join (Select tco,contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 0) C " +
                            "On A.TCO = C.TCO " +
                            "Left outer join (Select tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 2) D " +
                            "On A.TCO = D.TCO " +
                            "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo Where ContactNoType = 1) E " +
                            "On A.TCO = E.TCO " +
                            "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 4) Y  " +
                            "ON A.TCO = Y.TCO " +
                            "Left outer join (Select  tco, contactnotype, contactno From gqnet.dbo.TCOContactNo where ContactNoType = 5) I " +
                            "ON A.TCO = I.TCO " +
                            "Left outer join TCOwner F " +
                            "On A.TCO = F.TCO " +
                            "Left outer join (Select  tco, checkname From gqnet.dbo.TCONameIndividual with(index(PK_TCONameIndividual), NOLOCK)) G " +
                            "On A.TCO = G.TCO " +
                            "Left outer join (Select tco, companyname From gqnet.dbo.TCONameCorporate  with(index(PK_TCONameCorporate), NOLOCK)) H " +
                            "On A.TCO = H.TCO " +
                            "Where A.ShipNo = @ShipNo And " +
                            "A.CountryCode = ''";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                    myCmd.ExecuteNonQuery();


                    SQL = "INSERT INTO ShipLog (ShipNo, StatusID, Transdate, UserID, Remark)" +
                    " VALUES(@ShipNo, @StatusID, @TransDate , @UserID, @Remark)";
                    myCmd.CommandText = SQL;
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.Clear();
                    myCmd.Parameters.Add("@ShipNo", UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                    if (Type == "0")
                        myCmd.Parameters.Add("@statusid", 50);
                    else
                        myCmd.Parameters.Add("@statusid", 53);
                    myCmd.Parameters.Add("@TransDate", DateTime.Now);
                    myCmd.Parameters.Add("@UserID", UserID);


                    String UpdateRemark = Remark;
                    if (UpdateDetail.Tables[0].Columns.Contains("OISNo"))
                    {
                        UpdateRemark = UpdateDetail.Tables[0].Rows[i]["Shipno"] + " " + UpdateRemark;
                    }

                    if (Type == "0")
                    {
                        UpdateRemark = UpdateRemark + " AWB : " + AWB;
                    }

                    myCmd.Parameters.Add("@Remark", UpdateRemark);
                    myCmd.ExecuteNonQuery();
                }

                //myTrans.Commit();

                for (i = 0; i < UpdateDetail.Tables[0].Rows.Count - 1; i++)
                {
                    if (UpdateDetail.Tables[0].Rows[i]["ShipNo"] != "")
                    {
                        int ShipNoForTS;
                        ShipNoForTS = Convert.ToInt32(UpdateDetail.Tables[0].Rows[i]["ShipNo"]);
                        UpdateTimeStamp(ShipNoForTS, myConn, myTrans);
                    }
                }
                return "";
            }
            catch (Exception e)
            {
                try
                {
                    myTrans.Rollback();
                }
                catch (SqlException ex)
                {
                    if (myTrans.Connection != null)
                    {
                        return "Error occurred.";
                    }
                }
                return "false";
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                {
                    //myConn.Close();
                }
            }
        }

        private void ReturnErrorCode(ref DataSet ds, string shipNo, string errorCode)
        {
            DataRow tmpRow = ds.Tables[0].NewRow();
            tmpRow["ShipNo"] = shipNo;
            tmpRow["ErrorCode"] = errorCode;
            ds.Tables[0].Rows.Add(tmpRow);
        }

        public int CheckShipRec(int WarehouseID, int Shipno)
        {
            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            myConn.Open();

            try
            {
                var DBName = Globals.GetDBName(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
                var Query = new StringBuilder();
                Query.Append("select Count(*) As Result from ").Append(DBName).Append(".dbo.WMS_ROPHeader a with(nolock) ")
                    .Append("inner join ").Append(DBName).Append(".dbo.WMS_ROPDetails b with(nolock) on a.RSID = b.RSID ")
                    .Append("inner join Latestshiplog c with(nolock) on b.shipno = c.shipno ")
                    .Append("where(statusid = 197 And isactive = 1) and warehouseid = @warehouseid and b.shipno = @Shipno");

                SqlCommand myCmd = new SqlCommand(Query.ToString(), myConn);
                myCmd.CommandType = CommandType.Text;

                myCmd.Parameters.Add("@warehouseid", WarehouseID);
                myCmd.Parameters.Add("@Shipno", Shipno);

                SqlDataReader DBResult;
                int Result;

                DBResult = myCmd.ExecuteReader(CommandBehavior.CloseConnection);
                DBResult.Read();
                Result = Convert.ToInt32(DBResult["Result"]);
                DBResult.Close();
                myCmd.Parameters.Clear();

                return Result;
            }

            catch (Exception ex)
            {
                QNIvan.QNWebService QNIvan = new QNIvan.QNWebService();
                QNIvan.AddErrorLog("", "", "WMSWebService", "Internal WS Err Msg - CheckShipRec: " + ex.Message);
                // Not sure the value of "catch" block returns. So set as 0 first. 
                return 0;
            }

            finally
            {
                myConn.Close();
            }
        }

        public void UpdateTimeStamp(int prmShipNo, SqlConnection myConn, SqlTransaction Tran)
        {
            //SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString);
            string SQL;
            SQL = "UPDATE ShipHeader SET LastModified = GETDATE() " + "WHERE ShipNo = @ShipNo";
            SqlCommand myCmd = new SqlCommand(SQL, myConn);
            myCmd.Transaction = Tran;

            myCmd.Parameters.Add("@ShipNo", SqlDbType.Int);
            myCmd.Parameters["@Shipno"].Value = prmShipNo;

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            if (myConn.State == ConnectionState.Closed)
            {
                myConn.Open();
            }
            myCmd.ExecuteScalar();
            myCmd.Parameters.Clear();
            //myConn.Close();
        }
    }

    /// <summary>
    /// object class
    /// </summary>
    public class CheckResult
    {
        private string Courier;
        private string Status;
        private string ProdCode;

        public String ReturnCourier
        {
            get { return Courier; }
            set { Courier = value; }
        }

        public String ReturnStatus
        {
            get { return Status; }
            set { Status = value; }
        }

        public String ReturnProdCode
        {
            get { return ProdCode; }
            set { ProdCode = value; }
        }
    }
}
