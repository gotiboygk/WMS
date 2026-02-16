<%@ Page  Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="TestPage.aspx.cs" Inherits="Reports_TestPage" Title="WMS Test Page" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section">Update AWB</div><p></p>
<table cellpadding="4" cellspacing="4" border="0"  >
  <tr>
    <td>
      Ship No 
    </td>
    <td>
    <asp:TextBox ID="txtShipNo" runat="server" Columns="10" CssClass="xTextBox" /> <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" 
                             SetFocusOnError="true" Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" 
                             Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo" 
                              HighlightCssClass="xError" />      
    </td>
  </tr>
  <tr>
    <td>
      AWB No
    </td>
    <td>
      <asp:TextBox MaxLength="30" id="txtAWB" CssClass="xTextBox" runat="server"/>
    </td>
  </tr> 
  <tr>
   <td colspan="2">
     <asp:Button runat="server" Text="Save With Webservice" ID="btnSaveWS" onclick="btnSaveWS_Click" /> <br /><br />
     <asp:Button runat="server" Text="Save Without Webservice" ID="btnSaveNoWS" onclick="btnSaveNoWS_Click" /> <br /><br />
     <asp:Button runat="server" Text="Save Directly to DB" ID="btnSaveDirect" onclick="btnSaveDirect_Click" />
   </td>
  </tr>
</table>
</asp:Content>

