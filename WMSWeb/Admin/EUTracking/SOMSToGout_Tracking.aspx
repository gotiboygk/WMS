<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="SOMSToGout_Tracking.aspx.cs" Inherits="QI.UI.Admin.Admin_EUTracking_SOMSToGout_Tracking" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
        <div id="divNonprint">
           
              
                    <br />Search by
                    <br />
                    <br />&nbsp; IRID&nbsp;
                    <asp:TextBox ID="txtIRID" runat="server"></asp:TextBox>
                    &nbsp;&nbsp;OrderNo&nbsp;
                    <asp:TextBox ID="txtOrderNo" runat="server"></asp:TextBox>
                    &nbsp;&nbsp; ShipNo&nbsp;
                    <asp:TextBox ID="txtShipNo" runat="server"></asp:TextBox>
&nbsp;&nbsp;
                    <br />
                    &nbsp;
                    <br />
&nbsp;
                    Creation Date From 
                       <asp:TextBox ID="txtCreationDateFrom" runat="server"  Columns="10" 
    CssClass="xTextBox" />
                    <ajaxToolkit:CalendarExtender ID="txtCreationDateFrom_CalendarExtender" 
                EnabledOnClient="true" EnableViewState="false" 
     CssClass="MyCalendar" runat="server" TargetControlID="txtCreationDateFrom" 
                PopupButtonID="imgCreationDateFrom" />
                    <asp:Image ID="imgCreationDateFrom" runat="server" 
                ImageUrl="~/Images/Global/DatePicker.gif" />
     &nbsp;
                    <asp:RegularExpressionValidator ID="revCreationDateFrom" EnableClientScript="true" SetFocusOnError="true" 
      ValidationExpression=".{1,20}$" ControlToValidate="txtCreationDateFrom" Display="None" 
      ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revCreationDateFrom" 
      HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCreationDateFrom" EnableClientScript="true"
       SetFocusOnError="true" Display="None" ControlToValidate="txtCreationDateFrom" 
                Operator="DataTypeCheck" Type="Date"
        ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvCreationDateFrom" 
        HighlightCssClass="xError" />
            To 
                    <asp:TextBox ID="txtCreationDateTo" runat="server"  Columns="10" 
    CssClass="xTextBox" />
                    <ajaxToolkit:CalendarExtender ID="txtCreationDateTo_CalendarExtender" 
                EnabledOnClient="true" EnableViewState="false" 
     CssClass="MyCalendar" runat="server" TargetControlID="txtCreationDateTo" 
                PopupButtonID="imgCreationDateTo" />
                    <asp:Image ID="imgCreationDateTo" runat="server" 
                ImageUrl="~/Images/Global/DatePicker.gif" />
     &nbsp;&nbsp; 
                    <asp:RegularExpressionValidator ID="revCreationDateTo" 
                EnableClientScript="true" SetFocusOnError="true" 
     ValidationExpression=".{1,20}$" ControlToValidate="txtCreationDateTo" Display="None" 
                ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" 
                TargetControlID="revCreationDateTo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCreationDateTo" EnableClientScript="true" 
                SetFocusOnError="true" Display="None" ControlToValidate="txtCreationDateTo" 
                Operator="DataTypeCheck" Type="Date" 
                ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" 
                TargetControlID="cvCreationDateTo" HighlightCssClass="xError" />
                    <br />
                    <br />&nbsp; Packing Date&nbsp; From 
                    <asp:TextBox ID="txtPackingDateFrom" runat="server"  Columns="10" 
    CssClass="xTextBox" />
                    <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" 
     CssClass="MyCalendar" runat="server" TargetControlID="txtPackingDateFrom" 
                PopupButtonID="imgPackingDateFrom" />
                    <asp:Image ID="imgPackingDateFrom" runat="server" 
                ImageUrl="~/Images/Global/DatePicker.gif" />
     &nbsp;
                    <asp:RegularExpressionValidator ID="revPackingDateFrom" EnableClientScript="true" SetFocusOnError="true" 
      ValidationExpression=".{1,20}$" ControlToValidate="txtPackingDateFrom" Display="None" 
      ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" 
                ID="revPackingDateFrom_ValidatorCalloutExtender" TargetControlID="revPackingDateFrom" 
      HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvPackingDateFrom" EnableClientScript="true"
       SetFocusOnError="true" Display="None" ControlToValidate="txtPackingDateFrom" 
                Operator="DataTypeCheck" Type="Date"
        ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" 
                ID="cvPackingDateFrom_ValidatorCalloutExtender" TargetControlID="cvPackingDateFrom" 
        HighlightCssClass="xError" />
            To 
                    <asp:TextBox ID="txtPackingDateTo" runat="server"  Columns="10" 
    CssClass="xTextBox" />
                    <ajaxToolkit:CalendarExtender ID="txtPackingDateTo_CalendarExtender" 
                EnabledOnClient="true" EnableViewState="false" 
     CssClass="MyCalendar" runat="server" TargetControlID="txtPackingDateTo" 
                PopupButtonID="imgPackingDateTo" />
                    <asp:Image ID="imgPackingDateTo" runat="server" 
                ImageUrl="~/Images/Global/DatePicker.gif" />
     &nbsp;&nbsp; 
                    <asp:RegularExpressionValidator ID="revPackingDateTo" 
                EnableClientScript="true" SetFocusOnError="true" 
     ValidationExpression=".{1,20}$" ControlToValidate="txtPackingDateTo" Display="None" 
                ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" 
                ID="revPackingDateTo_ValidatorCalloutExtender" 
                TargetControlID="revPackingDateTo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvPackingDateTo" EnableClientScript="true" 
                SetFocusOnError="true" Display="None" ControlToValidate="txtPackingDateTo" 
                Operator="DataTypeCheck" Type="Date" 
                ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" 
                ID="cvPackingDateTo_ValidatorCalloutExtender" TargetControlID="cvPackingDateTo" 
                HighlightCssClass="xError" />
                    <br />
                    <br />
                    <br />
                    <asp:Button id="btnSearch" Text="Search" CausesValidation="False" CssClass="xTextBox"
      runat="server" ToolTip="Search Data" onclick="btnSearch_Click" 
        meta:resourcekey="btnSearchResource1" />
                    <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnExport_Click" 
        meta:resourcekey="btnExportResource1" />
                    <br />
                    <br />
                    <br />
      <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
            <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
            AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1"
            CssClass="grid-view"
            PageSize="50" ondatabound="GridView1_DataBound" 
                        onpageindexchanging="GridView1_PageIndexChanging" 
                        onrowcommand="GridView1_RowCommand" onrowcreated="GridView1_RowCreated">
            <RowStyle HorizontalAlign="center" />
                <Columns>
                    <asp:TemplateField HeaderText="No">
                         <ItemTemplate>
                             <strong><%# Container.DataItemIndex +1 %> </strong>
                         </ItemTemplate>
                     </asp:TemplateField>
                    <asp:TemplateField HeaderText="Create Date">
                        <ItemTemplate>
                            <asp:Label ID="lblCreateDate" runat="server" Text='<%# Eval("CreatedDate") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Packing Date">
                        <ItemTemplate>
                            <asp:Label ID="lblPackingDate" runat="server" Text='<%# Eval("PackingDate") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="UploadDate">
                        <ItemTemplate>
                            <asp:Label ID="lblUploadDate" runat="server" Text='<%# Eval("UploadDate") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Order No">
                        <ItemTemplate>
                            <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("OrderNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IRID">
                        <ItemTemplate>
                            <asp:Label ID="lblIRID" runat="server" Text='<%# Eval("IRID") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ShipNo">
                        <ItemTemplate>
                            <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Item No">
                        <ItemTemplate>
                            <asp:Label ID="lblItemNo" runat="server" Text='<%# Eval("ItemNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Prod Code">
                        <ItemTemplate>
                            <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("ProdCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Prod Name">
                        <ItemTemplate>
                            <asp:Label ID="lblProdName" runat="server" Text='<%# Eval("ProdName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Quantity">
                      <ItemTemplate>
                            <asp:Label ID="lblQuantity" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IR Name">
                    <ItemTemplate>
                            <asp:Label ID="lblIRName" runat="server" Text='<%# Eval("IRName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IR Name 2">
                    <ItemTemplate>
                            <asp:Label ID="lblIRName2" runat="server" Text='<%# Eval("IRName2") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Addr 1">
                        <ItemTemplate>
                            <asp:Label ID="lblAddr1" runat="server" Text='<%# Eval("Addr1") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Addr 2">
                        <ItemTemplate>
                            <asp:Label ID="lblAddr2" runat="server" Text='<%# Eval("Addr2") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Addr 3">
                        <ItemTemplate>
                            <asp:Label ID="lblAddr3" runat="server" Text='<%# Eval("Addr3") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Zip Code">
                        <ItemTemplate>
                            <asp:Label ID="lblZipCode" runat="server" Text='<%# Eval("ZipCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="City">
                        <ItemTemplate>
                            <asp:Label ID="lblCity" runat="server" Text='<%# Eval("City") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Country Code">
                        <ItemTemplate>
                            <asp:Label ID="lblCountryCode" runat="server" Text='<%# Eval("CountryCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Contact No Home">
                        <ItemTemplate>
                            <asp:Label ID="lblContactNoHome" runat="server" Text='<%# Eval("ContactNoHome") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Contact No Mobile">
                        <ItemTemplate>
                            <asp:Label ID="lblContactNoMobile" runat="server" Text='<%# Eval("ContactNoMobile") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Email">
                        <ItemTemplate>
                            <asp:Label ID="lblEmail" runat="server" Text='<%# Eval("Email") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="PickPack Status">
                        <ItemTemplate>
                            <asp:Label ID="lblPickPackStatus" runat="server" Text='<%# Eval("PickPackStatus") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SOMS Message">
                        <ItemTemplate>
                            <asp:Label ID="lblSOMSMessage" runat="server" Text='<%# Eval("SOMSMessage") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Message">
                        <ItemTemplate>
                            <asp:Label ID="lblMessage" runat="server" Text='<%# Eval("Message") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            <EmptyDataTemplate>
                     <strong>No Data Found.</strong>
                 </EmptyDataTemplate>
            </asp:GridView>
            
            
        <asp:Panel runat="server" ID="panelButton">
   
       </asp:Panel>
        </ContentTemplate>
       <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" />

        </Triggers>
         </asp:UpdatePanel>
         
         <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="updPanelGrid">
        <Animations>
                  <OnUpdating>
                         <Sequence>
                            <ScriptAction Script="parent.GetActionBlockerModelPopupON();" />
                        </Sequence>
                  </OnUpdating>
                  <OnUpdated>
                         <Sequence>
                            <ScriptAction Script="parent.GetActionBlockerModelPopupOFF();" />
                        </Sequence>
                   </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>
            <br />
        <br />
 </div>
 </asp:Content>
