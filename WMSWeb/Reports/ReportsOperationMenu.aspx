<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ReportsOperationMenu.aspx.cs" Inherits="QI.UI.Admin.Reports_ReportsOperationMenu" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section1">
        ExceReports</div>
    <div>
        <table style="font-weight: bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
            <tr>
                <td>
                    <a href="javascript:GetReport('Shipment Export File','ShipmentExportFile');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipment Export File</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Stock Release Report','StockRelease');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Stock Release Report </a>
                </td>
            </tr>
             <tr>
                <td>
                    <a href="javascript:GetReport('Release Reserved Shipment','ReleaseReserved');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Release Reserved Shipment</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Auto Email History','AutoEmailHistory');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Auto Email History </a>
                </td>
            </tr>
             <tr>
                <td>
                    <a href="javascript:GetReport('Release Auto Email','ReleaseAutoEmail');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Release Auto Email </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Pre Call Report','PreCall');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Pre Call Report </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Stock Release Report Starter Kit Language','StarterKitLanguage');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Starter Kit Language </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Print Receive Note','Search4UnloadReceiveNotes');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Print Receive Note </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Incoming Orders','POs');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Incoming Orders </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('QC Picklist','PrintSelectiveQCchecklist');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; QC Picklist </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Unload Sheet','UnloadSheet');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Unloaded Goods </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Received Goods','ReceivedGoods');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Received Goods Order </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Receive Note','ReceiveNote');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Receive Note </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Putaway List','PutawayList');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Putaway List </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Order Processing','OrderProcessing');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Order Processing </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Product Change','ChangeProduct');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Product Change</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Reship','ReShipment');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Reship</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('SKU','SKU');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; SKU</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('OutgoingDailyShipped','OutgoingDailyShipped');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Outgoing Daily Shipment Report</a>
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
