<%@ Page Language="C#"  MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReportsOutgoingMenu.aspx.cs" Inherits="QI.UI.Admin.Reports_ReportsOutgoingMenu" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
 <div class="Section1">Reports</div>
<div >
 <table style="font-weight:bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
    <tr>
      <td>
        <a  href="javascript:GetReport('Outgoing Orders','SOs');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Outgoing Orders </a> 
     </td>
   </tr> 
   <tr>
      <td>
        <a  href="javascript:GetReport('Outgoing Orders Summary','SOsummary');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Outgoing Orders Summary </a> 
     </td>
   </tr> 
    <tr>
      <td>
        <a  href="javascript:GetReport('Stock Transfer Orders','StockTransferReport');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Stock Transfer Orders </a>         
     </td>
   </tr> 
    <tr>
      <td>
        <a  href="javascript:GetReport('SOs Cancelled','SOsCancelled');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Stock Transfer Cancelled Orders </a>         
     </td>
   </tr> 
    <tr>
      <td>
        <a  href="javascript:GetReport('Delivery Notes','DOs');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Delivery Notes </a> 
     </td>
   </tr> 
    <tr>
      <td>
        <a  href="javascript:GetReport('SO Picklist','PrintSOPickingList');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; SO Picklist </a> 
     </td>
   </tr>   
   <tr>
      <td>
        <a  href="javascript:GetReport('Shipment Summary','ShipmentSummary');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Shipment Summary </a> 
     </td>
   </tr>      
    <tr >
      <td>
        <a  href="javascript:GetReport('Outgoing Slip','OutgoingSlipReport');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Outgoing Slip </a> 
     </td>
   </tr> 
      <tr>
     <td>
        <a href="javascript:GetReport('Shipments Outstanding By Warehouse','wsOutstandingByWarehouse');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Shipments Outstanding By Warehouse </a> 
     </td>
   </tr>  
   <tr>
     <td>
        <a href="javascript:GetReport('OutStanding Pickup Report','wsOutStandingPickup_Report');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; OutStanding Pickup Report </a> 
     </td>
   </tr> 
    <tr>
     <td>
        <a href="javascript:GetReport('StatusCheck','wsStatusCheck');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Shipment Status Check </a> 
     </td>
   </tr>    
   <tr>
     <td>
        <a href="javascript:GetReport('ShipmentHistory','ShipmentHistory');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Shipment History </a> 
     </td>
   </tr>  
    <tr>
     <td>
        <a href="javascript:GetReport('ShipmentBatchNo','BatchNos');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Shipment's Inventory Batch No </a> 
     </td>
   </tr> 
     <tr>
     <td>
        <a href="javascript:GetReport('SOPickStatus','SOPickStatus');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Outgoing Orders - Shipment Status </a> 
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
<asp:Content ContentPlaceHolderID="cpFooter" runat="server" ID="cntFooter" >
 <script language="javascript" type="text/javascript">   
     setHeight();    
</script>
</asp:Content>