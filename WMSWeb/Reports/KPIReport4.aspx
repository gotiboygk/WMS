<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="KPIReport4.aspx.cs" Inherits="QI.UI.Admin.Report_KPI4" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">shipments</div><p></p>
<div id="nonePrint">
 <table  cellpadding="0" cellspacing="3"  border="0" width="100%">
  <tr>
   <td>Ship No <asp:TextBox  CssClass="xTextBox" runat="server" ID="txtShipNo" ></asp:TextBox> 
   <asp:RegularExpressionValidator ID="revShipNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtShipNo" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipNo" TargetControlID="revShipNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Ship No" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo" HighlightCssClass="xError" />
   </td>
  </tr>
  <tr>
    <td>Order No <asp:TextBox  CssClass="xTextBox" runat="server" ID="txtOrderNo" ></asp:TextBox> 
    </td>
  </tr>
  <tr>
    <td>Receipt No <asp:TextBox  CssClass="xTextBox" runat="server" ID="txtReceiptNo" ></asp:TextBox> 
    </td></tr>
    <tr><td>Order Date From <asp:TextBox  CssClass="xTextBox" Width="70px" runat="server" ID="txtOrderDate1" ></asp:TextBox> <asp:Image ID="imgCreateDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> <ajaxToolkit:CalendarExtender ID="calCreateDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtOrderDate1" PopupButtonID="imgCreateDate" /> 
    <asp:RegularExpressionValidator ID="revCreateDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtOrderDate1" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCreateDate" TargetControlID="revCreateDate" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvCreateDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtOrderDate1" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCreateDate" TargetControlID="cvCreateDate" HighlightCssClass="xError" /> to <asp:TextBox  CssClass="xTextBox" runat="server"  Width="70px"  ID="txtOrderDate2" ></asp:TextBox> <asp:Image ID="imgCreateDate1" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> <ajaxToolkit:CalendarExtender ID="CalendarExtender1" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtOrderDate2" PopupButtonID="imgCreateDate1" /> <asp:RegularExpressionValidator ID="recOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtOrderDate2" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrecOrderDate" TargetControlID="recOrderDate" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtOrderDate2" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" /> </td></tr><tr><td><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox"  onclick="btnSearch_Click" />
    &nbsp;
    <asp:Button id="btnPrint" Text="Print"  OnClientClick="javascript:return printit();"  CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Print" /> 
    
     </td></tr></table><br />
    
    
  </div>
    <script language="javascript" type="text/javascript">
   function printit()
   {
     document.getElementById("nonePrint").style.display="none";
     window.print();
     document.getElementById("nonePrint").style.display="inline";
     return false;
   }
   </script>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwShipment" runat="server" DataKeyNames="ShipNo" 
          AutoGenerateColumns="False"  OnRowCreated="gvwShipment_RowCreated" 
          OnRowCommand="gvwShipment_RowCommand" AllowPaging="true" PageSize="10"
          OnDataBound="gvwShipment_DataBound" OnPageIndexChanging="OnPageIndexChanging_gvwShipment"
           BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" >
         
          <Columns>
                     
           <asp:TemplateField  HeaderText="Ship No" SortExpression="ShipNo" >
                <ItemTemplate>
                    <asp:Label ID="lblShipNo" Text='<%# Eval("ShipNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>                
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Num" SortExpression="OrderNum" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderNum" Text='<%# Eval("OrderNum") %>' runat="server" ></asp:Label>
                </ItemTemplate>                
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Receipt Num" SortExpression="ReceiptNum" >
                <ItemTemplate>
                    <asp:Label ID="lblReceiptNum" Text='<%# Eval("ReceiptNum") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Date" SortExpression="OrderDate" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Recipient Name" SortExpression="RecipientName" >
                <ItemTemplate>
                    <asp:Label ID="lblRecipientName" Text='<%# Eval("RecipientName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="Contact No_ Home" SortExpression="ContactNo_Home" >
                <ItemTemplate>
                    <asp:Label ID="lblContactNoHome" Text='<%# Eval("ContactNoHome") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Contact No_ Mobile" SortExpression="ContactNo_Mobile" >
                <ItemTemplate>
                    <asp:Label ID="lblContactNoMobile" Text='<%# Eval("ContactNoMobile") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Addr1" SortExpression="Addr1" >
                <ItemTemplate>
                    <asp:Label ID="lblAddr1" Text='<%# Eval("Addr1") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Zip Code" SortExpression="ZipCode" >
                <ItemTemplate>
                    <asp:Label ID="lblZipCode" Text='<%# Eval("ZipCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Addr2" SortExpression="Addr2" >
                <ItemTemplate>
                    <asp:Label ID="lblAddr2" Text='<%# Eval("Addr2") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="City" SortExpression="City" >
                <ItemTemplate>
                    <asp:Label ID="lblCity" Text='<%# Eval("City") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="State" SortExpression="State" >
                <ItemTemplate>
                    <asp:Label ID="lblState" Text='<%# Eval("State") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Log No" SortExpression="LogNo" >
                <ItemTemplate>
                    <asp:Label ID="lblLogNo" Text='<%# Eval("LogNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Trans Date" SortExpression="TransDate" >
                <ItemTemplate>
                    <asp:Label ID="lblTransDate" Text='<%# Eval("TransDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status Desc" SortExpression="StatusDesc" >
                <ItemTemplate>
                    <asp:Label ID="lblStatusDesc" Text='<%# Eval("StatusDesc") %>' runat="server" ></asp:Label>
                </ItemTemplate>            
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Country Name" SortExpression="CountryName" >
                <ItemTemplate>
                    <asp:Label ID="lblCountryName" Text='<%# Eval("CountryName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No vw_shipments to show.</strong></EmptyDataTemplate>
      </asp:GridView>
         <Triggers>
         <asp:AsyncPostBackTrigger ControlID="btnSearch" />
     </Triggers>
      </ContentTemplate>     
    </asp:UpdatePanel> <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>