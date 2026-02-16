<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="STDOMenu.aspx.cs" Inherits="QI.UI.Admin.Admin_Reports" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
 <div class="Section1">Stock Transfer Delivery Orders</div>

 <table style="font-weight:bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
   <tr>
     <td>
        <a href="javascript:GetReport('Delivery Order.aspx','DeliveryOrder');" > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp; Delivery Order</a> 
     </td>
   </tr>   
   <tr>
     <td>
        <a href="javascript:GetReport('DeliveryOrder Consolidated','DeliveryOrderConsolidated');"  > <img src="../Images/Site/taggleRight.gif" border="0" /> &nbsp;  Delivery Order Consolidated </a> 
     </td>
   </tr>    
   
 </table>  
 
<script language="javascript" type="text/javascript">

 function GetReport(title, src)
 {
   window.open("../Reports/" + src + ".aspx", src, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
   parent.count = 0;
    //parent.GetParentModelPopup1("Report : " + title ,"<iframe src='Reports/"+ src + ".aspx' width='100%' height='500px' title='" + title + "' ></iframe>");
 }  
</script>
</asp:Content>