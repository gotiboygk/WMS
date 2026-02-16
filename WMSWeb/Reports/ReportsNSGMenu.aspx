<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ReportsNSGMenu.aspx.cs" Inherits="QI.UI.Admin.Reports_ReportsNSGMenu" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section1">
        ExceReports</div>
    <div>
        <table style="font-weight: bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
            <tr>
                <td>
                    <a href="javascript:GetReport('Shipments Outstanding By Warehouse','wsOutstandingByWarehouse');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipments Outstanding By Warehouse </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('StatusCheck','wsStatusCheck');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipment Status Check </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Shipment View','ShipmentView');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipment View</a>
                </td>
            </tr>   
        </table>
    </div>

    <script language="javascript" type="text/javascript">

 function GetReport(title, src)
 {
   window.open(src + ".aspx", src, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
   parent.count = 0;
    //parent.GetParentModelPopup1("Report : " + title ,"<iframe src='Reports/"+ src + ".aspx' width='100%' height='500px' title='" + title + "' ></iframe>");


}
    </script>

</asp:Content>
<asp:Content ContentPlaceHolderID="cpFooter" runat="server" ID="cntFooter">

    <script language="javascript" type="text/javascript">   
     setHeight();    
    </script>

</asp:Content>
