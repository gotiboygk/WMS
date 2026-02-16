<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="BatchNoEnquiry.aspx.cs" Inherits="QI.UI.Admin.BatchNoEnquiry" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">    
    <div class="Section">BatchNoEnquiry</div>
    <script language="javascript" type="text/javascript">
function SubmitProductDisable()
{
<%=Page.GetPostBackEventReference(btnProduct as Control)%>
document.getElementById('<%=btnProduct.ClientID%>').value="Processing!";
document.getElementById('<%=btnProduct.ClientID%>').disabled = true;
document.getElementById('<%=btnShipNo.ClientID%>').disabled = true;
document.getElementById('<%=btnBatchNo.ClientID%>').disabled = true;
document.getElementById('<%=Progressdiv.ClientID%>').disabled = true;
}

function SubmitShipNoDisable()
{
<%=Page.GetPostBackEventReference(btnShipNo as Control)%>
document.getElementById('<%=btnShipNo.ClientID%>').value="Processing!";
document.getElementById('<%=btnProduct.ClientID%>').disabled = true;
document.getElementById('<%=btnShipNo.ClientID%>').disabled = true;
document.getElementById('<%=btnBatchNo.ClientID%>').disabled = true;
document.getElementById('<%=Progressdiv.ClientID%>').disabled = true;
}

function SubmitBatchNoDisable()
{
<%=Page.GetPostBackEventReference(btnBatchNo as Control)%>
document.getElementById('<%=btnBatchNo.ClientID%>').value="Processing!";
document.getElementById('<%=btnProduct.ClientID%>').disabled = true;
document.getElementById('<%=btnShipNo.ClientID%>').disabled = true;
document.getElementById('<%=btnBatchNo.ClientID%>').disabled = true;
document.getElementById('<%=Progressdiv.ClientID%>').disabled = true;
}

</script>
<div id="Progressdiv" runat="server">
    <table cellpadding="0" cellspacing="3" border="0" width="100%">
    <tr>
    <td rowspan="2">Product:</td>
        <td>
        <asp:DropDownList  onchange="flipflop(this.value);" ID = "ddlProductSupplimentProductSupplimentIDList"
                                    DataTextField="DefaultLookUpText"
                                  DataValueField="ProductSupplimentID"
                                  EnableViewState="true"
                                  runat="server"
                                  CssClass="xTextBox"
                                  AppendDataBoundItems="true" >
                                  <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
                </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" 
                 TargetControlID="ddlProductSupplimentProductSupplimentIDList" /> 
                 <asp:DropDownList onchange="flipflop(this.value);" ID = "ddlProductCode"
                                    DataTextField="ProductID"
                                  DataValueField="ProductSupplimentID"
                                  EnableViewState="true"
                                  runat="server"
                                  CssClass="xTextBox"
                                  AppendDataBoundItems="true" >
                                  <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
                </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" 
                 TargetControlID="ddlProductCode" /> <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
                SelectMethod="GetProductSuppliments"
                TypeName="QI.BLL.WMS.ProductSuppliment">
                </asp:ObjectDataSource>
        </td>
    </tr>  
    <tr>
    <td>
    From <asp:TextBox ID="txtFromDate" runat="server"  Columns="10" 
    CssClass="xTextBox" /> <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> 
    <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" /> 
    <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" /> 
    <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> 
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" /> 
    To <asp:TextBox ID="txtToDate" runat="server" Columns="10"  CssClass="xTextBox" /> 
   <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false" 
    CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" /> <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true" 
     ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate" HighlightCssClass="xError" /> 
     <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate" HighlightCssClass="xError" />
    <asp:Button id="btnProduct" Text="Search" CausesValidation="false" CssClass="xTextBox"
      runat="server" onclick="btnProduct_Click" OnClientClick="SubmitProductDisable();"/>
    </td>
    </tr>
    <tr>
    <td>Ship No:</td>
    <td>
    <asp:TextBox ID="txtShipNo" runat="server" Columns="10" CssClass="xTextBox" /> <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" 
                     SetFocusOnError="true" Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" 
                     Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" /> 
                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo" 
                      HighlightCssClass="xError" />
                      <asp:Button id="btnShipNo" Text="Search" CausesValidation="false" CssClass="xTextBox"
      runat="server" onclick="btnShipNo_Click" OnClientClick="SubmitShipNoDisable();"/>
                      
    </td>
    </tr>
    <tr>
    <td>
    Batch No:
    </td>
    <td>
         <asp:TextBox ID="txtBatchno" runat="server" CssClass="xTextBox"></asp:TextBox>
         <asp:Button id="btnBatchNo" Text="Search" CausesValidation="false" CssClass="xTextBox"
      runat="server" onclick="btnBatchNo_Click" OnClientClick="SubmitBatchNoDisable();"/>
    </td>
    </tr>
    <tr>
    <td></td>
        <td>
           <asp:Button ID="btnExport"  ToolTip="Export to Excel" OnClick="btnExport_Click" Width="60" Text="Export" 
            CssClass="xTextBox" runat="server" />
        </td>
    </tr>
    <tr>
        <td colspan="2">
         <asp:label id="lblmsg" runat="server" Font-Names="Verdana" ForeColor="Red" Font-Bold="True"
					Font-Size="X-Small" Height="100%"></asp:label>
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:GridView ID="gvwOrderLine" runat="server" CssClass="grid-view"></asp:GridView>
        </td>
    </tr>
    </table>
   
			                
      </div>
<script language="javascript" type="text/javascript">
    function flipflop(src) {
        document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
        document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
    }
 </script>
</asp:Content>