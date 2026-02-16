<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ShipmentSummary.aspx.cs" Inherits="Reports_NormalOutStanding" Title="Shipments Summary" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    
    <div id="divNonprint">
    <div class="Section1">Shipments Summary</div>
     <p>
       <asp:DropDownList ID = "ddlCourier"
                      DataSourceID="objCourier"
                      DataTextField="Fullname"
                      DataValueField="ID"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                     AppendDataBoundItems="true" >
                      <asp:ListItem Value="">All Couriers</asp:ListItem>
    </asp:DropDownList> 
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender4" runat="server" TargetControlID="ddlCourier" />    
      <asp:ObjectDataSource ID="objCourier" runat="server" 
        SelectMethod="GetCouriers"
        TypeName="QI.BLL.Inventory.Courier">
    </asp:ObjectDataSource> 
    
     <asp:DropDownList ID = "ddlValidCountryCountryCodeList"
                                              DataSourceID="objValidCountryList"
                                              DataTextField="DefaultLookUpText"
                                              DataValueField="CountryCode"
                                              EnableViewState="true"
                                              runat="server"
                                              CssClass="xTextBox"
                                              AppendDataBoundItems="true" >
                                              <asp:ListItem Value="">All Countries</asp:ListItem>
                            </asp:DropDownList>
                             <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryCodeList" runat="server" 
                             TargetControlID="ddlValidCountryCountryCodeList" /> <asp:ObjectDataSource ID="objValidCountryList" runat="server" 
                            SelectMethod="GetValidCountries"
                            TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
                            
     
        From <asp:TextBox ID="txtFromDate" runat="server"  Columns="10" CssClass="xTextBox" /> 
            <asp:RequiredFieldValidator ID="rfvFromDate" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Enter Transaction Start Date" runat="server" />
             <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWidth"  TargetControlID="rfvFromDate" HighlightCssClass="xError" />
              <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> 
             <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" /> 
             <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
             <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" />
              <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
              <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" />
               To <asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" />
             <asp:RequiredFieldValidator ID="rfvToDate" EnableClientScript="true" SetFocusOnError="true"  ControlToValidate="txtToDate" Display="None" ErrorMessage=" Enter Transaction End Date" runat="server" />
             <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"  TargetControlID="rfvToDate" HighlightCssClass="xError" /> 
             <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
              <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" />
             <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
             <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate" HighlightCssClass="xError" /> 
             <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> 
             <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate" HighlightCssClass="xError" /> 
                        
             <asp:Button id="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
              runat="server" ToolTip="Search The Product Movement" onclick="btnGo_Click" /> 
              
       <asp:Button ID="btnPrint" OnClientClick="javascript:return printme();"  ToolTip="Print Shipments"  Width="60" Text="Print" 
          CssClass="xTextBox" runat="server"/>
          &nbsp;
          <asp:Button ID="btnExport"  ToolTip="Export to Excel" OnClick="btnExport_Click" Width="60" Text="Export" 
          CssClass="xTextBox" runat="server"/>
     </p>  
    </div>
       
      <asp:GridView ID="gvwShipmemnts" runat="server"   AutoGenerateColumns="False" 
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderHeader_RowCreated" 
          OnRowCommand="gvwOrderHeader_RowCommand"
          OnDataBound="gvwOrderHeader_DataBound">
      <Columns>
        <asp:TemplateField HeaderText="SNo.">
          <ItemTemplate>
            <%# Container.DataItemIndex + 1%>
          </ItemTemplate>
        </asp:TemplateField>  
        <asp:TemplateField HeaderText="Courier">
          <ItemTemplate>
             <%# ddlCourier.SelectedValue == "" ? "ALL" : ddlCourier.SelectedItem.Text  %>
          </ItemTemplate>
        </asp:TemplateField>  
        <asp:TemplateField HeaderText="Country">
          <ItemTemplate>
            <%# ddlValidCountryCountryCodeList.SelectedValue =="" ? "ALL" : ddlValidCountryCountryCodeList.SelectedItem.Text %>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Date">
          <ItemTemplate>
             <%# Eval("OrderDate", "{0:d}") %>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Total Shipments" ItemStyle-HorizontalAlign="Center">
          <ItemTemplate>
             <%# Eval("ShipCount") %>
          </ItemTemplate>
        </asp:TemplateField>                   
      </Columns>
   </asp:GridView>   
   <asp:Label ID="lblMsg" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
    <script language="javascript" type="text/javascript">
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 </script>
</asp:Content>

