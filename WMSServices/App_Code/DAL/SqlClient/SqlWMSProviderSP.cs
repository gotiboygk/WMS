using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.Linq;
using System.Linq;
using QI.BLL.WMS;
using QI.DAL.Entity;
using QI.DAL.Provider;
using System.Configuration;
using QI.DAL.InstanceProvider;
/// <summary>
/// Summary description for SqlWMSProviderSP
/// </summary>
/// 
namespace QI.DAL.SqlClient.WMS
{
    public class SqlWMSProviderSP
    {
        #region ShipmentView Search
        /// <summary>
        /// ShipmentView Report Query Function
        /// </summary>
        /// <param name="param">Search Parameters</param>
        /// <returns>Return search result if any, return error message if fail</returns>
        public DataSet GetShipmentViewReport(object[] param, int pageIndex, int pageSize)
        {
            SqlCommand com = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();
            var isError = false;

            var Query = new System.Text.StringBuilder();

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    com.Connection = con;

                    Query.Append(@"Set NOCOUNT ON;");

                    //1. Select Fields from Query
                    GetSelectScript(Query);

                    //2. Get the Query Criteria (JOIN & WHERE)
                    var isWhereIncluded = GetShipmentViewQueryCriteria(Query, com, param, true);

                    //3. Determine whether Where keyword is needed for the query
                    AppendWhereOrAnd(Query, isWhereIncluded);

                    //4. Narrow the Query Scope by limiting the ShipNo in a page
                    Query.Append(@" ShipHeader.ShipNo IN (
                        SELECT TOP(@End) ShipNo FROM (
                            SELECT ROW_NUMBER() OVER (ORDER BY Shipments.ShipNo asc) as RowNum, ShipNo FROM (
                                   SELECT DISTINCT ShipHeader.ShipNo ");

                        //4.1 Criteria for Narrowing the ShipNo 
                    GetShipmentViewQueryCriteria(Query, com, param, false);

                        //4.2 Paging for Query ShipNos
                    Query.Append(@") As Shipments
                        ) As ShipmentView WHERE RowNum BETWEEN @Start AND @End 
                    )");

                    //5. Recompile Query to Avoid Parameter Sniffing
                    Query.Append(" OPTION (RECOMPILE)");
//                    Query.Append(@"
//                    ) As ShipmentView WHERE RowNum BETWEEN @Start AND @End ORDER BY ShipNo ASC ");
                    com.Parameters.Add("@Start", SqlDbType.Int).Value = pageIndex + 1;
                    com.Parameters.Add("@End", SqlDbType.Int).Value = pageIndex + 1 + pageSize;
                    com.CommandText = Query.ToString();
                    com.CommandTimeout = 1200;

                    da.SelectCommand = com;
                    da.Fill(ds);
                }
                return ds;
            }
            catch (SqlException ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", 
                    string.Format("Report ShipmentView Search Fail. SQL Exception: LineNo. {0},ErrorNo. {1}, ErrMsg:{2}, State:{3}", ex.LineNumber,ex.Number,ex.Message,ex.State), 
                    Convert.ToInt32(param[21]), ex.StackTrace);
                isError = true;
                
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR",
                    string.Format("Report ShipmentView Search Fail. Detail: {0}",ex.Message), Convert.ToInt32(param[21]), ex.StackTrace);
                isError = true;
            }

            if (isError)
            {
                var dt = new DataTable();
                dt.Columns.Add(new DataColumn("ErrorMsg", typeof(string)));
                ds.Tables.Add(dt);
                var row = dt.NewRow();
                row["ErrorMsg"] = "Report ShipmentView Search Fail.";
                dt.Rows.Add(row);
            }
            return ds;
        }
        /// <summary>
        /// Select Count Method for ShipmentView Report
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public long GetShipmentViewReportCount(object[] param)
        {
            SqlCommand com = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    con.Open();
                    com.Connection = con;
                    var Query = new System.Text.StringBuilder();
                    Query.Append("SELECT COUNT(DISTINCT ShipHeader.ShipNo) ");

                    GetShipmentViewQueryCriteria(Query, com, param, true);

                    Query.Append(" OPTION (RECOMPILE)");
                    com.CommandText = Query.ToString();
                    com.CommandTimeout = 12000;
                    return Convert.ToInt64(com.ExecuteScalar());
                }
            }
            catch (SqlException ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR",
                    string.Format("Report ShipmentView Search Count Fail. SQL Exception: LineNo. {0},ErrorNo. {1}, ErrMsg:{2}, State:{3}", ex.LineNumber, ex.Number, ex.Message, ex.State),
                    Convert.ToInt32(param[21]), ex.StackTrace);
                return 0;

            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR",
                    string.Format("Report ShipmentView Search Count Fail. Detail: {0}", ex.Message), Convert.ToInt32(param[21]), ex.StackTrace);
                return 0;
            }
        }
        /// <summary>
        /// ShipmentView Report Query Function, Get All Data returned by the Query.
        /// </summary>
        /// <param name="param">Search Parameters</param>
        /// <returns>Return search result if any, return error message if fail</returns>
        public DataSet GetShipmentViewReportAll(object[] param)
        {
            SqlCommand com = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();
            var isError = false;

            var Query = new System.Text.StringBuilder();

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    com.Connection = con;

                    Query.Append(@"Set NOCOUNT ON;");

                    //1. Select Fields from Query
                    GetSelectScript(Query);

                    //2. Get the Query Criteria (JOIN & WHERE)
                    GetShipmentViewQueryCriteria(Query, com, param, true);

                    //3. Recompile Query to Avoid Parameter Sniffing
                    Query.Append(" OPTION (RECOMPILE)");
                    com.CommandText = Query.ToString();
                    com.CommandTimeout = 1200;

                    da.SelectCommand = com;
                    da.Fill(ds);
                }
                return ds;
            }
            catch (SqlException ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR",
                    string.Format("Report ShipmentView Search All Fail. SQL Exception: LineNo. {0},ErrorNo. {1}, ErrMsg:{2}, State:{3}", ex.LineNumber, ex.Number, ex.Message, ex.State),
                    Convert.ToInt32(param[21]), ex.StackTrace);
                isError = true;

            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR",
                    string.Format("Report ShipmentView Search All Fail. Detail: {0}", ex.Message), Convert.ToInt32(param[21]), ex.StackTrace);
                isError = true;
            }

            if (isError)
            {
                var dt = new DataTable();
                dt.Columns.Add(new DataColumn("ErrorMsg", typeof(string)));
                ds.Tables.Add(dt);
                var row = dt.NewRow();
                row["ErrorMsg"] = "Report ShipmentView Search Fail.";
                dt.Rows.Add(row);
            }
            return ds;
        }
        #region Helper Methods
        private bool GetShipmentViewQueryCriteria(System.Text.StringBuilder Query, SqlCommand com, object[] param, bool isParamNeeded)
        {
            var AnyCrtiera = "%";
            Query.Append(@" FROM  (").Append(GetShipmentViewShipHeader(com, param, isParamNeeded)).Append(") AS ShipHeader ");

            #region Inner Join ShipDetail, ShipDetail Search Criteria
            Query.Append(
                @" INNER JOIN (SELECT * FROM   ShipDetail WITH (NoLock) ");

            var isWhereIncluded = false;
            if (!param[2].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append("ShipDetail.ProdCode = @ProdCode ");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@ProdCode", param[2]);
            }
            if (!param[8].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append("ShipDetail.TCExt = @TCExt ");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@TCExt", param[8]);
            }
            if (!param[18].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append("ShipDetail.ItemNo = @ItemNo ");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@ItemNo", param[18]);
            }
            Query.Append(") AS ShipDetail  ON ShipHeader.ShipNo = ShipDetail.ShipNo ");
            #endregion

            #region Inner Join ShipLog, ShipLog Search Criteria
            Query.Append(
                @" INNER JOIN LatestShipLog AS ShipLog WITH (NoLock) ON ShipHeader.ShipNo = ShipLog.ShipNo ");

            if (!param[1].ToString().Equals(AnyCrtiera))
            {
                Query.Append(" AND ShipLog.StatusID = @StatusID ");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@StatusID", param[1]);
            }
            #endregion

            #region Inner Join StatusMapping, StatusMapping Join Criteria
            Query.Append(
                @" INNER JOIN ShipStatus WITH (NoLock) ON ShipLog.StatusID = ShipStatus.StatusID
                   INNER JOIN ( SELECT DISTINCT StatusMapping.StatusID FROM StatusMapping WITH (NoLock) ");
            if (param[16].Equals(1))
            {
                Query.Append(@" WHERE StatusMapping.[Group] = 'Normal Outstanding' OR StatusMapping.[Group] = 'Returned Outstanding'");
            }
            Query.Append(@") I ON ShipLog.StatusID = I.StatusID");
            #endregion

            #region Left Outer Join Tables
            var LeftOuterJoinTables = @" LEFT OUTER JOIN validwarehouse VI ON VI.warehouseid = Shipheader.warehouseid
                LEFT OUTER JOIN AWB WITH (NoLock) ON ShipHeader.ShipNo = AWB.ShipNo
                LEFT OUTER JOIN Courier WITH (NoLock) ON AWB.CourierID = Courier.ID
                LEFT OUTER JOIN GQNET.dbo.TCOwner  TCOwner WITH(INDEX(PK_TCOInfo), NOLOCK) ON ShipHeader.TCO = TCOwner.TCO
                LEFT OUTER JOIN GQNET.dbo.TCOAddress AS TCOAddress WITH(INDEX(PK_TCOAddress), NOLOCK) 
                    ON ShipHeader.TCO = TCOAddress.TCO AND TCOAddress.AddrType = '2'
                LEFT OUTER JOIN GQNET.dbo.ValidCountry V1 WITH (NoLock) ON TCOAddress.CountryCode = V1.CountryCode
                LEFT OUTER JOIN GQNET.dbo.ValidCountry V2 WITH (NoLock) ON ShipHeader.CountryCode = V2.CountryCode
                LEFT OUTER JOIN GQNET.dbo.TCONameIndividual TCONameIndividual WITH(INDEX(PK_TCONameIndividual), NOLOCK)
                    ON Shipheader.TCO = TCONameIndividual.TCO
                LEFT OUTER JOIN GQNET.dbo.TCONameCorporate TCONameCorporate WITH(INDEX(PK_TCONameCorporate), NOLOCK)
                    ON Shipheader.TCO = TCONameCorporate.TCO
                LEFT OUTER JOIN GQNet.dbo.Product AS Product WITH (NoLock)ON ShipDetail.ProdCode = Product.ProdCode
                LEFT OUTER JOIN GQNet.dbo.PaymentDetail PaymentDetail WITH (NoLock) ON PaymentDetail.OrderNo = ShipHeader.OrderNum
                    AND PaymentDetail.ReceiptNo = ShipHeader.ReceiptNum
                    AND PaymentDetail.ItemNo = ShipDetail.ItemNo
                LEFT OUTER JOIN ShipType WITH (NoLock) ON Shipheader.Earntype = ShipType.TYPE
                LEFT OUTER JOIN (SELECT *
                                    FROM   GQNet.dbo.TCOContactNo TCOContactNo WITH(INDEX(IX_TCOContactNo), NOLOCK)
                                    WHERE  TCOContactno.ContactNoType = 4) E
                                ON ShipHeader.TCO = E.TCO
                LEFT OUTER JOIN (SELECT *
                                    FROM   GQNet.dbo.TCOContactNo TCOContactNo WITH(INDEX(IX_TCOContactNo), NOLOCK)
                                    WHERE  TCOContactno.ContactNoType = 2) F
                                ON Shipheader.TCO = F.TCO
                LEFT OUTER JOIN (SELECT *
                                    FROM   GQNet.dbo.TCOContactNo TCOContactNo WITH(INDEX(IX_TCOContactNo), NOLOCK)
                                    WHERE  TCOContactNo.ContactNoType = 5) G
                                ON ShipHeader.TCO = G.TCO

                LEFT OUTER JOIN CanHeader WITH (NoLock) ON ShipHeader.CANNo = CanHeader.CANNo
                LEFT OUTER JOIN GQNet.dbo.OrderAttributes FO WITH(nolock)  ON Shipheader.ordernum = FO.orderno
                    AND FO.AttributeCode = 1
                LEFT OUTER JOIN GQNet.dbo.OrderAttributes FO2 WITH(nolock)  ON Shipheader.ordernum = FO2.orderno
                    AND FO2.AttributeCode = 1 AND ShipDetail.ItemNo = FO2.ItemNo
                LEFT OUTER JOIN GQNet.dbo.ValidAddress V WITH(nolock) ON FO.TextValue = V.AddressCode
                LEFT OUTER JOIN (SELECT *
                                FROM   RS_Opickup WITH(nolock)) RS
                                ON RS.ordernum = Shipheader.ordernum
                                AND RS.itemno = Shipdetail.itemno
                --show the combo name
                LEFT JOIN GQNet.dbo.OrderDetail OrderDetail WITH(nolock) ON OrderDetail.OrderNo = ShipHeader.OrderNum
                    AND OrderDetail.ItemNo = ShipDetail.ItemNo
                LEFT JOIN GQNet.dbo.Product AS ComboProduct WITH (NOLOCK) ON OrderDetail.ComboProdCode = ComboProduct.ProdCode
                -- show valid address
                LEFT OUTER JOIN (SELECT *
                                    FROM   GQNET.dbo.TCOAttributes WITH (NOLOCK)
                                    WHERE  AttributeCode = 48) TCOAttributes
                                    ON ShipHeader.TCO = TCOAttributes.TCO
                -- show shipping no
                LEFT OUTER JOIN (SELECT *
                                    FROM   GQNET.dbo.TCOAttributes WITH (NOLOCK)
                                    WHERE  AttributeCode = 49) TCOAttributesS
                                    ON ShipHeader.TCO = TCOAttributesS.TCO
                -- show shipping mobile 
                LEFT OUTER JOIN (SELECT *
                                    FROM   GQNET.dbo.TCOAttributes WITH (NOLOCK)
                                    WHERE  AttributeCode = 50) TCOAttributesM
                                    ON ShipHeader.TCO = TCOAttributesM.TCO
                -- show credit card details
                LEFT OUTER JOIN (SELECT *
                                    FROM   GQNET.dbo.CreditCardPayment WITH (NOLOCK)
                                 ) CCP
                                    ON ShipHeader.OrderNum = CCP.OrderNo
                                    AND ShipHeader.ReceiptNum = CCP.ReceiptNo
                -- show gateway 
                LEFT OUTER JOIN (SELECT *
                                    FROM   GQNET.dbo.GatewayConfiguration WITH (NOLOCK)
                                 ) GC
                                    ON CCP.GatewayCode = GC.GatewayCode 
                -- show sitecore number 
                LEFT OUTER JOIN (SELECT *
                                    FROM   GQNET.dbo.TransactionProcess WITH (NOLOCK) WHERE status = 1000
                                 ) SiteCore
                                    ON ShipHeader.OrderNum = SiteCore.OrderNumber 
                ";
            //-- show SerialNum 
            //    --LEFT OUTER JOIN (SELECT * FROM   Outgoing_SerialNumber WITH(nolock)) SN ON SN.shipno = Shipheader.shipno 
            Query.Append(LeftOuterJoinTables);
            #endregion

            #region WHERE condition

            isWhereIncluded = false;
            if (!param[3].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                Query.Append(@"(CASE WHEN IsNull(Shipheader.CountryCode,'') = '' THEN IsNull(TCOAddress.CountryCode, '%')
			                                ELSE ShipHeader.CountryCode END = @CountryCode) ");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@CountryCode", param[3]);
                isWhereIncluded = true;
            }
            if (!param[14].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append(@"PaymentDetail.PaymentMode = @PaymentMode ");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@PaymentMode", param[14]);
            }
            if (!param[15].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append(@"ShipType.IsOnOffLine = @OnlineMode ");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@OnlineMode", param[15]);
            }
            if (!param[9].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append(@"AWB.AWB = @AWB");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@AWB", param[9]);
            }
            if (!param[22].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append(@"CCP.GatewayCode = @GatewayCode");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@GatewayCode", param[22]);
            }
            if (!param[23].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append(@"VI.WarehouseID = @WarehouseID");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@WarehouseID", param[23]);
            }

            if (!param[24].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append(@"SiteCore.TransactionNumberReference = @SiteCoreNum");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@SiteCoreNum", param[24]);
            }

            if (!param[25].ToString().Equals(AnyCrtiera))
            {
                AppendWhereOrAnd(Query, isWhereIncluded);
                isWhereIncluded = true;
                Query.Append(@"CASE WHEN ShipHeader.CountryCode IS NULL THEN TCOAddress.CountryCode ELSE ShipHeader.CountryCode END IN (SELECT COUNTRYID FROM INVENTORY.DBO.COUNTRYMATRIX WITH(NOLOCK) WHERE USERID = @UserID AND ISACTIVE = 1)");
                if (isParamNeeded)
                    com.Parameters.AddWithValue("@UserID", param[25]);
            }
            #endregion
            return isWhereIncluded;
        }

        /// <summary>
        /// Construct the core query table
        /// </summary>
        /// <param name="com">SQL Command</param>
        /// <param name="param">Search Parameters</param>
        /// <returns>return the Constructed ShipHeader query table</returns>
        private string GetShipmentViewShipHeader(SqlCommand com, object[] param, bool isParamNeeded)
        {
            var AnyCrtiera = "%";
            var QueryShipHdr = new System.Text.StringBuilder();
            var QueryShipHdrCriteria = new System.Text.StringBuilder();
            bool isFirstCriteria = true;

            #region Select Script
            var ShipHeaderSelect = @"SELECT ShipHeader.ShipNo
                                    ,ShipHeader.TCO
                                    ,ShipHeader.EarnType
                                    ,ShipHeader.CanNo
                                    ,ShipHeader.OrderNum
                                    ,ShipHeader.ReceiptNum
                                    ,ShipHeader.OrderDate
                                    ,ShipHeader.DateEarned
                                    ,ShipHeader.SCSDate
                                    ,ShipHeader.SDate
                                    ,ShipHeader.[Week]
                                    ,ShipHeader.[Year]
                                    ,ShipHeader.RecipientName
                                    ,ShipHeader.ContactNo
                                    ,ShipHeader.ContactNo_Home
                                    ,ShipHeader.ContactNo_Mobile
                                    ,ShipHeader.ContactNo_Office
                                    ,ShipHeader.Addr1
                                    ,ShipHeader.Addr2
                                    ,ShipHeader.City
                                    ,ShipHeader.ZipCode
                                    ,ShipHeader.State
                                    ,ShipHeader.CountryCode
                                    ,ShipHeader.Creator
                                    ,ShipHeader.IsReship
                                    ,ShipHeader.ReturnAWB
                                    ,ShipHeader.LastModified
                                    ,ShipHeader.IsIDCOS
                                    ,ShipHeader.ReferenceNo
                                    ,Shipheader.warehouseid
                                    ,Storagelocation
                                    ,precallstatus
                                    ,PreCallRefStatus ";
            #endregion

            #region Construct ShipHeader Criteria

            if (!param[10].ToString().Equals(AnyCrtiera) & !param[11].ToString().Equals(AnyCrtiera) &
                !param[12].ToString().Equals(AnyCrtiera) & !param[13].ToString().Equals(AnyCrtiera))
            {
                AppendAndorNot(QueryShipHdrCriteria, isFirstCriteria);
                isFirstCriteria = false;

                //If Start Year == End Year
                if (Convert.ToInt32(param[11]) == Convert.ToInt32(param[13]))
                {
                    QueryShipHdrCriteria.Append(@"  ShipHeader.[Year] = @StartYear AND ShipHeader.[Week] >= @StartWeek AND ShipHeader.[Week] <= @EndWeek ");
                }
                else
                {
                    QueryShipHdrCriteria.Append(
//                    @" (ShipHeader.[Year] > @StartYear OR ( ShipHeader.[Year] = @StartYear AND ShipHeader.[Week] >= @StartWeek ))
//                    AND (ShipHeader.[Year] < @EndYear   OR ( ShipHeader.[Year] = @EndYear   AND ShipHeader.[Week] <= @EndWeek )) ");
                    @" ( ShipHeader.[Year] > @StartYear AND ShipHeader.[Year] < @EndYear  
                    OR ( ShipHeader.[Year] = @StartYear AND ShipHeader.[Week] >= @StartWeek ) 
                    OR ( ShipHeader.[Year] = @EndYear AND ShipHeader.[Week] <= @EndWeek ) ) ");
                }
                if (isParamNeeded)
                {
                    com.Parameters.AddWithValue("@StartYear", param[11]);
                    com.Parameters.AddWithValue("@EndYear", param[13]);
                    com.Parameters.AddWithValue("@StartWeek", param[10]);
                    com.Parameters.AddWithValue("@EndWeek", param[12]);
                }
            }
            if (!param[4].ToString().Equals(AnyCrtiera))
            {
                AppendAndorNot(QueryShipHdrCriteria, isFirstCriteria);
                isFirstCriteria = false;
                QueryShipHdrCriteria.Append("ShipHeader.ShipNo = @ShipNo ");
                if (isParamNeeded)
                {
                    com.Parameters.AddWithValue("@ShipNo", param[4]);
                }
            }
            if (!param[5].ToString().Equals(AnyCrtiera))
            {
                AppendAndorNot(QueryShipHdrCriteria, isFirstCriteria);
                isFirstCriteria = false;
                QueryShipHdrCriteria.Append("ShipHeader.[Week] = @Week ");
                if (isParamNeeded)
                {
                    com.Parameters.AddWithValue("@Week", param[5]);
                }
            }
            if (!param[6].ToString().Equals(AnyCrtiera))
            {
                AppendAndorNot(QueryShipHdrCriteria, isFirstCriteria);
                isFirstCriteria = false;
                QueryShipHdrCriteria.Append("ShipHeader.[Year] = @Year ");
                if (isParamNeeded)
                {
                    com.Parameters.AddWithValue("@Year", param[6]);
                }
            }
            if (!param[0].ToString().Equals(AnyCrtiera))
            {
                AppendAndorNot(QueryShipHdrCriteria, isFirstCriteria);
                isFirstCriteria = false;
                QueryShipHdrCriteria.Append("ShipHeader.EarnType = @TranType ");
                if (isParamNeeded)
                {
                    com.Parameters.AddWithValue("@TranType", param[0]);
                }
            }
            if (!param[7].ToString().Equals(AnyCrtiera))
            {
                AppendAndorNot(QueryShipHdrCriteria, isFirstCriteria);
                isFirstCriteria = false;
                QueryShipHdrCriteria.Append("ShipHeader.TCO = @TCO ");
                if (isParamNeeded)
                {
                    com.Parameters.AddWithValue("@TCO", param[7]);
                }
            }
            if (!param[17].ToString().Equals(AnyCrtiera))
            {
                AppendAndorNot(QueryShipHdrCriteria, isFirstCriteria);
                isFirstCriteria = false;
                QueryShipHdrCriteria.Append("ShipHeader.OrderNum = @OrderNo ");
                if (isParamNeeded)
                {
                    com.Parameters.AddWithValue("@OrderNo", param[17]);
                }
            }
            if (!param[19].ToString().Equals(AnyCrtiera))
            {
                AppendAndorNot(QueryShipHdrCriteria, isFirstCriteria);
                isFirstCriteria = false;
                QueryShipHdrCriteria.Append("ShipHeader.ReferenceNo LIKE '%'+ @RefNo + '%' ");
                if (isParamNeeded)
                {
                    com.Parameters.AddWithValue("@RefNo", param[19]);
                }
            }
            #endregion

            QueryShipHdr.Append(ShipHeaderSelect).Append(" FROM ShipHeader");

            if (QueryShipHdrCriteria.Length != 0)
                QueryShipHdr.Append(" WHERE ");

            QueryShipHdr.Append(QueryShipHdrCriteria);


            #region UNION ShipHeader CountryCode is blank
            //If Country Code Parameter is not blank, then UNION PartI & Part II
                //PartI: ShipHeader that CountryCode = criteria
                //PartII: ShipHeader.CountryCode is blank or null, TCOAddress.CountryCode = criteria
            if (!param[3].ToString().Equals(AnyCrtiera))
            {

                if (QueryShipHdrCriteria.Length != 0)
                    QueryShipHdr.Append(" AND ");
                else
                    QueryShipHdr.Append(" WHERE ");

                QueryShipHdr.Append("ShipHeader.CountryCode = @CountryCode ")
                    .Append(" UNION ")
                    .Append(ShipHeaderSelect)
                    .Append(@" FROM   (SELECT *
                               FROM   GQNET.dbo.TCOAddress AS TCOAddress WITH(NOLOCK)
                               WHERE  CountryCode = @CountryCode");

                if (!param[7].ToString().Equals(AnyCrtiera))
                    QueryShipHdr.Append(" AND TCOAddress.TCO = @TCO ");

                QueryShipHdr.Append(@" AND TCOAddress.AddrType = '2') TCOAddress
                                INNER  JOIN ShipHeader WITH(NOLOCK) ON TCOAddress.TCO = ShipHeader.TCO 
                                WHERE  (ShipHeader.CountryCode = ''OR ShipHeader.CountryCode IS NULL)");

                if (QueryShipHdrCriteria.Length != 0)
                    QueryShipHdr.Append(" AND ").Append(QueryShipHdrCriteria);
            }
            #endregion

            return QueryShipHdr.ToString();
        }

        private void GetSelectScript(System.Text.StringBuilder Query)
        {
            Query.Append(@"
                SELECT
                DISTINCT
                ShipHeader.ShipNo
               ,ShipHeader.EarnType AS ShipType
               ,ShipHeader.TCO AS IRID
               ,TCOwner.Email
               ,CAST(( CASE
                         WHEN TCONameIndividual.CheckName IS NULL THEN TCONameCorporate.CheckName
                         ELSE TCONameIndividual.CheckName
                       END ) AS VARCHAR(100)) AS UserName
               ,ShipHeader.DateEarned
               ,ShipHeader.SCSDate
               ,ShipDetail.TCExt
               ,ShipDetail.ProdCode
               ,CASE
                  WHEN IsNULL(OrderDetail.ComboProdCode, '') <> '' THEN ComboProduct.ProdName + ' - ' + Product.ProdName
                  ELSE Product.ProdName
                END AS ProdName
               ,ShipHeader.[Week]
               ,ShipHeader.[Year]
               ,CASE
                  WHEN ShipHeader.CountryCode = '' THEN TCOAddress.Addr1
                  ELSE ShipHeader.Addr1
                END AS Addr1
               ,CASE
                  WHEN ShipHeader.CountryCode = '' THEN TCOAddress.Addr2
                  ELSE ShipHeader.Addr2
                END AS Addr2
               ,CASE
                  WHEN ShipHeader.CountryCode = '' THEN TCOAddress.City
                  ELSE ShipHeader.City
                END AS City
               ,CASE
                  WHEN ShipHeader.CountryCode = '' THEN TCOAddress.ZipCode
                  ELSE ShipHeader.ZipCode
                END AS ZipCode
               ,CASE
                  WHEN ShipHeader.CountryCode = '' THEN TCOAddress.State
                  ELSE ShipHeader.State
                END AS State
               ,CASE
                  WHEN ShipHeader.CountryCode = '' THEN V1.CountryName
                  ELSE V2.CountryName
                END AS CountryName
               ,ShipStatus.StatusDesc
               ,ShipStatus.StatusID
               ,AWB.AWB
               ,ShipLog.Remark
               ,'TRUE' AS Editable
               ,CASE
                  WHEN Shipheader.CountryCode = '' THEN E.Contactno + ' / ' + F.Contactno + '/'
                  -- + U.Contactno
                  ELSE Shipheader.ContactNo
                END AS ContactNo
               ,CASE
                  WHEN ShipHeader.CountryCode = '' THEN isnull(E.Contactno, '')
                  ELSE Shipheader.ContactNo_Home
                END AS ContactNo_Home
               ,CASE
                  WHEN ShipHeader.CountryCode = '' THEN F.Contactno
                  ELSE Shipheader.ContactNo_Office
                END AS ContactNo_Office
               ,CASE
                  WHEN ShipHeader.CountryCode = '' THEN isnull(G.Contactno, '')

                  ELSE Shipheader.ContactNo_Mobile
                END AS ContactNo_Mobile
               ,CASE
                  WHEN ShipHeader.RecipientName = '' THEN 
                    ( CASE
                    WHEN TCONameIndividual.CheckName IS NULL THEN TCONameCorporate.CheckName
                    ELSE TCONameIndividual.CheckName
                    END )
                  ELSE ShipHeader.RecipientName
                END AS RecipientName
               ,PaymentDetail.PaymentMode  AS PaymentMode
               ,CONVERT(VARCHAR, ShipHeader.LastModified, 121) AS LastModified
               ,ShipHeader.OrderNum
               ,ShipDetail.ItemNo,
               --ShipHeader.CANNo, 
               CONVERT(VARCHAR, YEAR(DateReceived)) + '-' + REPLICATE('0', 2 - LEN(CONVERT(VARCHAR, MONTH(DateReceived)))) + CONVERT(VARCHAR, MONTH(DateReceived)) + '-' + REPLICATE('0', 2 - LEN(CONVERT(VARCHAR, DAY(DateReceived)))) + CONVERT(VARCHAR, DAY(DateReceived)) + '-' + REPLICATE('0', 7 - LEN(CanHeader.CANNo)) + CONVERT(VARCHAR, CanHeader.CANNo) AS CANNo
               ,CASE
                  WHEN FromInventory = 1 THEN 'False'
                  ELSE 'True'
                END AS Reserved
               ,CASE
                  WHEN FromInventory = 1 THEN 'No'
                  ELSE 'Yes'
                END AS ReservedTxt
               ,ReferenceNo
               ,VI.[Description] AS WarehouseID
               ,CASE WHEN isnull(SiteCore.OrderNumber, '') = '' THEN 
                    CASE
                      WHEN isnull(FO.attributecode, '') = ''
                        THEN CASE WHEN isnull(RS.ordernum, '') = '' THEN 'No'
                        ELSE 'Yes'
                        END
                      ELSE 'Yes'
                    END 
                ELSE
                    CASE WHEN isnull(FO2.attributecode, '') = '' THEN 'No' ELSE 'Yes' END
                END AS IsRepPickUp
               ,v.remarks   AS Stockistname
               ,OrderDetail.ComboProdCode
               ,CASE
                  WHEN PreCallStatus = 1 THEN 'Success'
                  WHEN PreCallStatus = 2 THEN 'Fail'
                  ELSE ''
                END AS PreCallStatus
               ,CASE
                  WHEN PreCallRefStatus = 1 THEN 'Success'
                  WHEN PreCallRefStatus = 2 THEN 'Fail'
                  ELSE ''
                END AS PreCallRefStatus
               ,CASE
                  WHEN TCOAttributes.NumericValue IN ( 1, 2 ) THEN 'Yes'
                  WHEN TCOAttributes.NumericValue = 0 THEN 'No'
                  ELSE ''
                END AS [IsValidAddress]
               ,CASE
                  WHEN TCOAttributesS.NumericValue = 1 THEN 'Yes'
                  WHEN TCOAttributesS.NumericValue = 0 THEN 'No'
                  ELSE ''
                END AS [IsShippingNo]
               ,CASE
                  WHEN TCOAttributesM.NumericValue = 1 THEN 'Yes'
                  WHEN TCOAttributesM.NumericValue = 0 THEN 'No'
                  ELSE ''
                END AS[IsMobileNo]
               ,GC.GatewayDesc
               ,SiteCore.TransactionNumberReference AS SiteCoreNum
               ");
            //,SN.SerialNum
        }
        /// <summary>
        /// Judge whether to append Where condition and And condition for the Query
        /// </summary>
        /// <param name="Query">Query to append</param>
        /// <param name="isWhereIncluded">true if Where is included</param>
        private void AppendWhereOrAnd(System.Text.StringBuilder Query, bool isWhereIncluded)
        {
            if (isWhereIncluded)
                Query.Append(" AND ");
            else
                Query.Append(" WHERE ");
        }

        private void AppendAndorNot(System.Text.StringBuilder Query, bool isFirstCrtieria)
        {
            if (!isFirstCrtieria)
                Query.Append(" AND ");
        }
        #endregion
        #endregion
    }
}
