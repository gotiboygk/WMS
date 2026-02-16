using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Web.Services3.Security.Tokens;

/// <summary>
/// Summary description for QueryManager
/// </summary>
public class QueryManager
{
    public QueryManager()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable GetTransactionView(object[] param)
    {
        //ProductShipments.QueryService.QueryServer qServer = new ProductShipments.QueryService.QueryServer();
        //SOMSWebService_Mandy.SOMSWebService qServer = new SOMSWebService_Mandy.SOMSWebService();

        var result = SOMSWebService.GetTransactionView(param);
        return result.Tables.Count == 0 ? new DataTable() : result.Tables[0];
    }

    public DataTable GetUserGroupStatus(String group)
    {
        //ProductShipments.QueryService.QueryServer qServer = new ProductShipments.QueryService.QueryServer();
        //SOMSWebService_Mandy.SOMSWebService qServer = new SOMSWebService_Mandy.SOMSWebService();

        var result = SOMSWebService.GetUserGroupStatus(group);
        return result.Tables.Count == 0 ? new DataTable() : result.Tables[0];
    }

    #region Utility

    private QI.BLL.SOMS.SOMSWebService _somsWebService;
    private QI.BLL.SOMS.SOMSWebService SOMSWebService
    {
        get
        {
            if (_somsWebService == null)
            {
                _somsWebService = new QI.BLL.SOMS.SOMSWebService();
                _somsWebService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                _somsWebService.SetPolicy("ClientPolicy");
                _somsWebService.Timeout = 5 * 60 * 1000;
            }
            return _somsWebService;
        }
    }

    #endregion
}
