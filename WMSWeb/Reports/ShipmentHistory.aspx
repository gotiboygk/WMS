<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ShipmentHistory.aspx.cs" Inherits="QI.UI.Admin.Admin_Shipment_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">shipments</div>
    <div id="divNonprint">
     Search by Ship No <asp:TextBox ID="txtSearch" CssClass="xTextBox" runat="server"></asp:TextBox> 
            <asp:RequiredFieldValidator ID="rfvWarehouseFrom" EnableClientScript="true" SetFocusOnError="true" 
                  ControlToValidate="txtSearch" Display="None"  ErrorMessage=" Please Enter ShipNo" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouseFrom"  TargetControlID="rfvWarehouseFrom" 
                   HighlightCssClass="xError" /> 
    <asp:RegularExpressionValidator   ValidationGroup="vShip" ID="revSearchShip" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtSearch" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSearchShip" TargetControlID="revSearchShip" HighlightCssClass="xError" />
    <asp:CompareValidator   ValidationGroup="vShip" ID="cvSearchShip" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSearch" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSearchShip" TargetControlID="cvSearchShip" HighlightCssClass="xError" />
    
    &nbsp;<asp:Button ID="btnSearch" CssClass="xTextBox"  OnClick="btnSearch_Click" runat="server" Text="Search" />
    &nbsp;
    <asp:Button ID="btnPrint" OnClientClick="javascript:return printme();"  ToolTip="Received Goods List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
        &nbsp;
     <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
           ToolTip="Export to Excel" onclick="btnExport_Click"  />
    </div> 
    <p></p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwShipment" runat="server" DataKeyNames="ShipNo" 
          AutoGenerateColumns="False" DataSourceID="objShipment" AllowPaging="false" 
          AllowSorting="false" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwShipment_RowCreated" 
          OnRowCommand="gvwShipment_RowCommand"
          OnDataBound="gvwShipment_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="S.No" >
                <ItemTemplate>
                 <%# Container.DataItemIndex +1 %>
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="Order Num" SortExpression="OrderNum" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderNum" Text='<%# Eval("OrderNum") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtOrderNum" ReadOnly="false" Text='<%# Bind("OrderNum") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="20" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revOrderNum" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtOrderNum" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderNum" TargetControlID="revOrderNum" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvOrderNum" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtOrderNum" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderNum" TargetControlID="cvOrderNum" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Receipt Num" SortExpression="ReceiptNum" >
                <ItemTemplate>
                    <asp:Label ID="lblReceiptNum" Text='<%# Eval("ReceiptNum") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtReceiptNum" ReadOnly="false" Text='<%# Bind("ReceiptNum") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revReceiptNum" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtReceiptNum" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevReceiptNum" TargetControlID="revReceiptNum" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvReceiptNum" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtReceiptNum" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvReceiptNum" TargetControlID="cvReceiptNum" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Date" SortExpression="OrderDate" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtOrderDate" runat="server" Text='<%# Bind("OrderDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtOrderDate" PopupButtonID="imgOrderDate" /> 
                    <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtOrderDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtOrderDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Week" SortExpression="Week" >
                <ItemTemplate>
                    <asp:Label ID="lblWeek" Text='<%# Eval("Week") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtWeek" ReadOnly="false" Text='<%# Bind("Week") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revWeek" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtWeek" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevWeek" TargetControlID="revWeek" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvWeek" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWeek" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWeek" TargetControlID="cvWeek" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Year" SortExpression="Year" >
                <ItemTemplate>
                    <asp:Label ID="lblYear" Text='<%# Eval("Year") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtYear" ReadOnly="false" Text='<%# Bind("Year") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revYear" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtYear" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevYear" TargetControlID="revYear" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvYear" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtYear" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYear" TargetControlID="cvYear" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Recipient Name" SortExpression="RecipientName" >
                <ItemTemplate>
                    <asp:Label ID="lblRecipientName" Text='<%# Eval("RecipientName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtRecipientName" ReadOnly="false" Text='<%# Bind("RecipientName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revRecipientName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtRecipientName" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevRecipientName" TargetControlID="revRecipientName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvRecipientName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtRecipientName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvRecipientName" TargetControlID="cvRecipientName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Contact No" SortExpression="ContactNo" >
                <ItemTemplate>
                    <asp:Label ID="lblContactNo" Text='<%# Eval("ContactNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtContactNo" ReadOnly="false" Text='<%# Bind("ContactNo") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtContactNo" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNo" TargetControlID="revContactNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactNo" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNo" TargetControlID="cvContactNo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Contact No_ Home" SortExpression="ContactNo_Home" >
                <ItemTemplate>
                    <asp:Label ID="lblContactNoHome" Text='<%# Eval("ContactNoHome") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtContactNoHome" ReadOnly="false" Text='<%# Bind("ContactNoHome") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactNoHome" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtContactNoHome" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNoHome" TargetControlID="revContactNoHome" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactNoHome" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactNoHome" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNoHome" TargetControlID="cvContactNoHome" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Contact No_ Mobile" SortExpression="ContactNo_Mobile" >
                <ItemTemplate>
                    <asp:Label ID="lblContactNoMobile" Text='<%# Eval("ContactNoMobile") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtContactNoMobile" ReadOnly="false" Text='<%# Bind("ContactNoMobile") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactNoMobile" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtContactNoMobile" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNoMobile" TargetControlID="revContactNoMobile" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactNoMobile" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactNoMobile" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNoMobile" TargetControlID="cvContactNoMobile" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Contact No_ Office" SortExpression="ContactNo_Office" >
                <ItemTemplate>
                    <asp:Label ID="lblContactNoOffice" Text='<%# Eval("ContactNoOffice") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtContactNoOffice" ReadOnly="false" Text='<%# Bind("ContactNoOffice") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactNoOffice" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtContactNoOffice" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNoOffice" TargetControlID="revContactNoOffice" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactNoOffice" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactNoOffice" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNoOffice" TargetControlID="cvContactNoOffice" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Addr1" SortExpression="Addr1" >
                <ItemTemplate>
                    <asp:Label ID="lblAddr1" Text='<%# Eval("Addr1") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAddr1" ReadOnly="false" Text='<%# Bind("Addr1") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAddr1" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtAddr1" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAddr1" TargetControlID="revAddr1" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAddr1" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAddr1" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAddr1" TargetControlID="cvAddr1" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Zip Code" SortExpression="ZipCode" >
                <ItemTemplate>
                    <asp:Label ID="lblZipCode" Text='<%# Eval("ZipCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtZipCode" ReadOnly="false" Text='<%# Bind("ZipCode") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revZipCode" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtZipCode" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevZipCode" TargetControlID="revZipCode" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvZipCode" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtZipCode" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvZipCode" TargetControlID="cvZipCode" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Addr2" SortExpression="Addr2" >
                <ItemTemplate>
                    <asp:Label ID="lblAddr2" Text='<%# Eval("Addr2") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAddr2" ReadOnly="false" Text='<%# Bind("Addr2") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAddr2" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtAddr2" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAddr2" TargetControlID="revAddr2" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAddr2" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAddr2" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAddr2" TargetControlID="cvAddr2" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="City" SortExpression="City" >
                <ItemTemplate>
                    <asp:Label ID="lblCity" Text='<%# Eval("City") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCity" ReadOnly="false" Text='<%# Bind("City") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revCity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtCity" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCity" TargetControlID="revCity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCity" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCity" TargetControlID="cvCity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="State" SortExpression="State" >
                <ItemTemplate>
                    <asp:Label ID="lblState" Text='<%# Eval("State") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtState" ReadOnly="false" Text='<%# Bind("State") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revState" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtState" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevState" TargetControlID="revState" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvState" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtState" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvState" TargetControlID="cvState" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Log No" SortExpression="LogNo" >
                <ItemTemplate>
                    <asp:Label ID="lblLogNo" Text='<%# Eval("LogNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtLogNo" ReadOnly="false" Text='<%# Bind("LogNo") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvLogNo" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtLogNo" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLogNo" TargetControlID="rfvLogNo" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revLogNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtLogNo" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLogNo" TargetControlID="revLogNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLogNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLogNo" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLogNo" TargetControlID="cvLogNo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Trans Date" SortExpression="TransDate" >
                <ItemTemplate>
                    <asp:Label ID="lblTransDate" Text='<%# Eval("TransDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtTransDate" runat="server" Text='<%# Bind("TransDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgTransDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calTransDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtTransDate" PopupButtonID="imgTransDate" /> 
                    <asp:RegularExpressionValidator ID="revTransDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtTransDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTransDate" TargetControlID="revTransDate" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTransDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTransDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTransDate" TargetControlID="cvTransDate" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="User I D" SortExpression="UserID" >
                <ItemTemplate>
                    <asp:Label ID="lblUserID" Text='<%# Eval("UserID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtUserID" ReadOnly="false" Text='<%# Bind("UserID") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revUserID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtUserID" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevUserID" TargetControlID="revUserID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvUserID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtUserID" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvUserID" TargetControlID="cvUserID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status Desc" SortExpression="StatusDesc" >
                <ItemTemplate>
                    <asp:Label ID="lblStatusDesc" Text='<%# Eval("StatusDesc") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtStatusDesc" ReadOnly="false" Text='<%# Bind("StatusDesc") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revStatusDesc" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtStatusDesc" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevStatusDesc" TargetControlID="revStatusDesc" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvStatusDesc" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtStatusDesc" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvStatusDesc" TargetControlID="cvStatusDesc" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Country Name" SortExpression="CountryName" >
                <ItemTemplate>
                    <asp:Label ID="lblCountryName" Text='<%# Eval("CountryName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCountryName" ReadOnly="false" Text='<%# Bind("CountryName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revCountryName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtCountryName" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCountryName" TargetControlID="revCountryName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCountryName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCountryName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCountryName" TargetControlID="cvCountryName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No shipments to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
     <Triggers>
       <asp:AsyncPostBackTrigger ControlID="txtSearch" />
       <asp:PostBackTrigger ControlID="btnExport" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objShipment" runat="server" 
       SelectMethod="GetShipmentByID" 
        OldValuesParameterFormatString="{0}" 
        TypeName="QI.BLL.WMS.Shipment" >
        <SelectParameters>
         <asp:QueryStringParameter Name="shipNo" QueryStringField="vikatakavi" Type="Decimal" />
        </SelectParameters>
        <DeleteParameters>
            <asp:Parameter Name="shipNo" Type="Decimal" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="shipNo" Type="Decimal" />
            <asp:Parameter Name="orderNum" Type="String" />
            <asp:Parameter Name="receiptNum" Type="String" />
            <asp:Parameter Name="orderDate" Type="DateTime" />
            <asp:Parameter Name="week" Type="Int32" />
            <asp:Parameter Name="year" Type="Int32" />
            <asp:Parameter Name="recipientName" Type="String" />
            <asp:Parameter Name="contactNo" Type="String" />
            <asp:Parameter Name="contactNoHome" Type="String" />
            <asp:Parameter Name="contactNoMobile" Type="String" />
            <asp:Parameter Name="contactNoOffice" Type="String" />
            <asp:Parameter Name="addr1" Type="String" />
            <asp:Parameter Name="zipCode" Type="String" />
            <asp:Parameter Name="addr2" Type="String" />
            <asp:Parameter Name="city" Type="String" />
            <asp:Parameter Name="state" Type="String" />
            <asp:Parameter Name="logNo" Type="Decimal" />
            <asp:Parameter Name="transDate" Type="DateTime" />
            <asp:Parameter Name="userID" Type="String" />
            <asp:Parameter Name="statusDesc" Type="String" />
            <asp:Parameter Name="countryName" Type="String" />
            <asp:Parameter Name="description" Type="String" />
        </UpdateParameters>
    </asp:ObjectDataSource>
    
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