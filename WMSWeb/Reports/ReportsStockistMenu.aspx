<%@ Page Language="C#"  MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReportsStockistMenu.aspx.cs" Inherits="QI.UI.Admin.Reports_ReportsStockMenu" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
 <div class="Section1">Reports</div>
<div >
 <table style="font-weight:bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
  <tr>
    <td>
        <a href="javascript:GetReport('OutStanding Pickup Report','wsOutStandingPickup_Report');">
            <img src="../Images/Site/taggleRight.gif" border="0" />
            &nbsp; OutStanding Pickup Report </a>
    </td>
</tr>
  <tr>
     <td>
        <a href="javascript:GetReport('OutgoingDailyPickup','OutgoingDailyPickup');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Outgoing Daily Pick Up Report </a> 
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