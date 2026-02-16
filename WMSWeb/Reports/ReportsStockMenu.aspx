<%@ Page Language="C#"  MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReportsStockMenu.aspx.cs" Inherits="QI.UI.Admin.Reports_ReportsStockMenu" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
 <div class="Section1">Reports</div>
<div >
 <table style="font-weight:bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
  <tr>
     <td>
        <a href="javascript:GetReport('Transaction Details','OrdersDetails');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Transaction History </a> 
     </td>
   </tr>  
   <tr>
      <td>
        <a  href="javascript:GetReport('Trasaction','WMSStockMovement');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp;WMS Stock Movement </a> 
     </td>
   </tr>  
   <tr>
     <td>
        <a href="javascript:GetReport('Stock Availability','StockAvailability');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Stock Availability </a> 
     </td>
   </tr> 
   <tr>
     <td>
        <a  href="javascript:GetReport('Stock Relocation Report','StockRelocationReport');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Stock Relocation Report </a> 
     </td>
   </tr> 
    <tr>
      <td>
        <a  href="javascript:GetReport('Stock Count','StockCount');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Stock Count Report </a> 
     </td>
   </tr> 
    <tr>
      <td>
        <a  href="javascript:GetReport('Location Space Details','LocationSpaceStats');"> <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Location Space Details </a> 
     </td>
   </tr> 
   <tr>
     <td>
        <a href="javascript:GetReport('Stock Card','wsStockCard');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Stock Card </a> 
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