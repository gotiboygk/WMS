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
/// Summary description for StaticDataManager
/// </summary>
public class StaticDataManager
{
	public StaticDataManager()
	{
		//
		// TODO: Add constructor logic here
		//
	}
     public DataTable GetAllCountrys()
     {
         //ProductShipments.StaticDataService.StaticDataServer staticServer = new ProductShipments.StaticDataService.StaticDataServer();
         //SOMSWebService_Mandy.SOMSWebService staticServer = new SOMSWebService_Mandy.SOMSWebService();
         return SOMSWebService.GetAllCountrys().Tables[0];
     }

    //public DataTable GetAllProducts(String warehouseid)
    //{
    //    //ProductShipments.StaticDataService.StaticDataServer staticServer = new ProductShipments.StaticDataService.StaticDataServer();
    //    SOMSWebService_Mandy.SOMSWebService staticServer = new SOMSWebService_Mandy.SOMSWebService();
    //    return staticServer.GetAllProducts(warehouseid).Tables[0];
    //}



    public DataTable GetAllShipTypes()
    {
        //ProductShipments.StaticDataService.StaticDataServer staticServer = new ProductShipments.StaticDataService.StaticDataServer();
        //SOMSWebService_Mandy.SOMSWebService staticServer = new SOMSWebService_Mandy.SOMSWebService();
        return SOMSWebService.GetAllShipTypes().Tables[0];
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
