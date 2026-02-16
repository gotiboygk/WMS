<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="KPIReportsMenu.aspx.cs" Inherits="QI.UI.Admin.Admin_Reports_KPI" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
 <div class="Section1">KPI Reports</div>

 <table style="font-weight:bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
   <tr>
     <td>
        <a href="javascript:GetReport('KPI Report - Under Shipment','KPIReport1');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; KPI Report - Under Shipment </a> 
     </td>
   </tr>   
   <tr>
     <td>
        <a href="javascript:GetReport('KPI Report - Shipments Packed','KPIReport2');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; KPI Report - Shipments Packed </a> 
     </td>
   </tr>   
    <tr>
     <td>
        <a href="javascript:GetReport('KPI Report - Shipment To TCO','KPIReport3');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; KPI Report - Shipments To TCO </a> 
     </td>
   </tr> 
   <tr>
     <td>
        <a href="javascript:GetReport('KPI Report - Shipment History','KPIReport4');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; KPI Report - Shipment History </a> 
     </td>
   </tr> 
 </table>  
 
<script language="javascript" type="text/javascript">

 function GetReport(title, src)
 {
   window.open(src + ".aspx", src, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
   parent.count = 0;
    //parent.GetParentModelPopup1("Report : " + title ,"<iframe src='Reports/"+ src + ".aspx' width='100%' height='500px' title='" + title + "' ></iframe>");
 }  
</script>
</asp:Content>