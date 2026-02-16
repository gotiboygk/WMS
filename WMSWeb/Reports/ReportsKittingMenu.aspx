<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ReportsKittingMenu.aspx.cs" Inherits="QI.UI.Admin.Reports_ReportsKittingMenu" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">

        function GetReport(title, src) {
            window.open(src + ".aspx", src, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
            parent.count = 0;
        }
    </script>

    <div class="Section1">
        Reports</div>
    <div>
        <table style="font-weight: bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
            <tr>
                <td>
                    <a href="javascript:GetReport('Kitting Report','Kitting');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Kitting Report </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Unkitting Report','UnKitting');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Unkitting Report </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Kitting Picklist','KittingPicklist');">
                        <img src="../Images/Site/taggleRight.gif" border="0" alt="" />
                        &nbsp; Kitting Picklist </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Possible Kittings By Finished Product','PossibleKittings');">
                        <img src="../Images/Site/taggleRight.gif" border="0" alt="" />
                        &nbsp; Possible Kittings By Product </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Possible Kittings By Component','PossibleKittingByCompo');">
                        <img src="../Images/Site/taggleRight.gif" border="0" alt="" />
                        &nbsp; Possible Kittings By Component </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Custom Kitting Report From SOMS','CustomKittingReport');">
                        <img src="../Images/Site/taggleRight.gif" border="0" alt="" />
                        &nbsp; Custom Kitting Report from SOMS</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Shipment for Custom Kitted Product','ShipmentforCustomKittedReport');">
                        <img src="../Images/Site/taggleRight.gif" border="0" alt="" />
                        &nbsp; Shipment for Custom Kitted Product</a>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="cpFooter" runat="server" ID="cntFooter">

    <script language="javascript" type="text/javascript">
        setHeight();    
    </script>

</asp:Content>
