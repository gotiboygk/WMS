<%@ Page Language="C#"  MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReportsAccountMenu.aspx.cs" Inherits="QI.UI.Admin.Reports_ReportsAccountMenu" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
 <div class="Section1">Reports</div>
<div >
 <table style="font-weight:bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
   <tr>
     <td>
        <a href="javascript:GetReport('Invoice','Invoice');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Invoice </a> 
     </td>
   </tr>   
   <tr>
     <td>
        <a href="javascript:GetReport('Invoice','Invoice1');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Invoice 1 </a> 
     </td>
   </tr>
   <tr>
     <td>
        <a href="javascript:GetReport('Invoice Spain','InvoiceSpain');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Invoice - Spain </a> 
     </td>
   </tr>
    <tr>
     <td>
        <a href="javascript:GetReport('Invoice Kyrgyztan','InvoiceKyrgyztan');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Invoice - Kyrgyztan </a> 
     </td>
   </tr>
    <tr>
     <td>
        <a href="javascript:GetReport('Invoice Turkey','InvoiceTurkey');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Invoice - Turkey </a> 
     </td>
   </tr>
   <tr>
     <td>
        <a href="javascript:GetReport('Consolidated Invoice','InvoiceNGQ');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Consolidated Invoice </a> 
     </td>
   </tr>    
   <tr>
     <td>
        <a href="javascript:GetReport('Consolidated Invoice','InvoiceNGQ1');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Consolidated Invoice - New</a> 
     </td>
   </tr>
   <tr>
     <td>
        <a href="javascript:GetReport('Local Invoice','InvoiceLocal');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Local Invoice</a> 
     </td>
     <tr>
     <td>
        <a href="javascript:GetReport('Bonded Invoice','InvoiceBounded');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Bonded Invoice </a> 
     </td>
   </tr>   
   <tr>
     <td>
        <a href="javascript:GetReport('Commercial Invoice','InvoiceCustom');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Commercial Invoice </a> 
     </td>
   </tr>          
   <tr>
     <td>
        <a href="javascript:GetReport('Custom Invoice : Packing List','CustomInvoicePackingList');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Commercial Invoice : Packing List </a> 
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