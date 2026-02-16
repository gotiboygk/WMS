<%@ Page Language="C#"  MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReportsFinanceMenu.aspx.cs" Inherits="QI.UI.Admin.Reports_ReportsFinanceMenu" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
 <div class="Section1">Finance Reports</div>
<div >
 <table style="font-weight:bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
  <tr>
     <td>
        <a href="javascript:GetReport('Stock Movement Report For Finance','StockTransactionReportFin');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Stock Movement Report For Finance </a> 
     </td>
   </tr>      
 </table> 
 </div>
 
<script language="javascript" type="text/javascript">

 function GetReport(title, src)
 {
   window.open(src + ".aspx", src, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
   parent.count = 0;
 }
</script>
</asp:Content>
<asp:Content ContentPlaceHolderID="cpFooter" runat="server" ID="cntFooter" >
 <script language="javascript" type="text/javascript">   
     setHeight();    
</script>
</asp:Content>