<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="GoutToSOMS_Tracking.aspx.cs" Inherits="QI.UI.Admin.Admin_EUTracking_GoutToSOMS_Tracking" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
      <div id="divNonprint">
      
                    <br />Search by
                    <br />
                    <br />
                    &nbsp;&nbsp;Search Type&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlSearchType" runat="server" AutoPostBack="true"
                        onselectedindexchanged="ddlSearchType_SelectedIndexChanged" >
                        <asp:ListItem Value="1">SOMS Update data</asp:ListItem>
                        <asp:ListItem Value="2">EU Third-Party Excel data</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <br />
                    <br />&nbsp;&nbsp;IRID&nbsp;&nbsp;                     <asp:TextBox ID="txtIRID" runat="server"></asp:TextBox>
                    &nbsp;&nbsp; OrderNo
                    <asp:TextBox ID="txtOrderNo" runat="server"></asp:TextBox>
                    &nbsp;&nbsp; ShipNo&nbsp;&nbsp;<asp:TextBox ID="txtShipNo" runat="server"></asp:TextBox>
                    &nbsp;&nbsp; 
                    <br />
                    <br />&nbsp;&nbsp;Creation Date From 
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
                            <asp:Label ID="lblCreateDate" runat="server" Text='<%# Eval("CreateDate") %>'></asp:Label>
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
                    <asp:TemplateField HeaderText="AWBNo">
                        <ItemTemplate>
                            <asp:Label ID="lblAWBNo" runat="server" Text='<%# Eval("AWBNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Recipient Name">
                        <ItemTemplate>
                            <asp:Label ID="lblRecipientName" runat="server" 
                                Text='<%# Eval("RecipientName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delivered Date">
                        <ItemTemplate>
                            <asp:Label ID="lblDeliveredDate" runat="server" 
                                Text='<%# Eval("DeliveredDate") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delivered Time">
                        <ItemTemplate>
                            <asp:Label ID="lblDeliveredTime" runat="server" 
                                Text='<%# Eval("DeliveredTime") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Message">
                        <ItemTemplate>
                            <asp:Label ID="lblMsg" runat="server" Text='<%# Eval("ReturnMsg") %>'></asp:Label>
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
