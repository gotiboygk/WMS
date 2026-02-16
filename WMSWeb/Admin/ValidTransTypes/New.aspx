<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_ValidTransType_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new ValidTransType</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvValidTransType" runat="server" DataKeyNames="TransType" 
          AutoGenerateRows="False" DataSourceID="objValidTransType" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvValidTransType_ItemCommand">
          <Fields>
            <asp:TemplateField  HeaderText="Trans Type" SortExpression="TransType" >
                <ItemTemplate>
                    <asp:Label ID="lblTransType" Text='<%# Eval("TransType") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtTransType" ReadOnly="false" Text='<%# Bind("TransType") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvTransType" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtTransType" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvTransType" TargetControlID="rfvTransType" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revTransType" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtTransType" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTransType" TargetControlID="revTransType" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTransType" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTransType" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTransType" TargetControlID="cvTransType" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="300" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,300}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 300 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="In Out Flag" SortExpression="InOutFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblInOutFlag" Text='<%# Eval("InOutFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtInOutFlag" ReadOnly="false" Text='<%# Bind("InOutFlag") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvInOutFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtInOutFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvInOutFlag" TargetControlID="rfvInOutFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revInOutFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtInOutFlag" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevInOutFlag" TargetControlID="revInOutFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvInOutFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtInOutFlag" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvInOutFlag" TargetControlID="cvInOutFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Reserve In Out Flag" SortExpression="ReserveInOutFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblReserveInOutFlag" Text='<%# Eval("ReserveInOutFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtReserveInOutFlag" ReadOnly="false" Text='<%# Bind("ReserveInOutFlag") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvReserveInOutFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtReserveInOutFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvReserveInOutFlag" TargetControlID="rfvReserveInOutFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revReserveInOutFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtReserveInOutFlag" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevReserveInOutFlag" TargetControlID="revReserveInOutFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvReserveInOutFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtReserveInOutFlag" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvReserveInOutFlag" TargetControlID="cvReserveInOutFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Defect In Out Flag" SortExpression="DefectInOutFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblDefectInOutFlag" Text='<%# Eval("DefectInOutFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDefectInOutFlag" ReadOnly="false" Text='<%# Bind("DefectInOutFlag") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvDefectInOutFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtDefectInOutFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDefectInOutFlag" TargetControlID="rfvDefectInOutFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revDefectInOutFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtDefectInOutFlag" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDefectInOutFlag" TargetControlID="revDefectInOutFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDefectInOutFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDefectInOutFlag" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDefectInOutFlag" TargetControlID="cvDefectInOutFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Date Created" SortExpression="DateCreated" >
                <ItemTemplate>
                    <asp:Label ID="lblDateCreated" Text='<%# Eval("DateCreated", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtDateCreated" runat="server" Text='<%# Bind("DateCreated", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:RequiredFieldValidator ID="rfvDateCreated" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtDateCreated" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDateCreated" TargetControlID="rfvDateCreated" HighlightCssClass="xError" />
                    <asp:Image ID="imgDateCreated" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calDateCreated" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtDateCreated" PopupButtonID="imgDateCreated" /> 
                    <asp:RegularExpressionValidator ID="revDateCreated" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtDateCreated" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDateCreated" TargetControlID="revDateCreated" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDateCreated" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDateCreated" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDateCreated" TargetControlID="cvDateCreated" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Is Active" SortExpression="IsActive" >
                <ItemTemplate>
                    <asp:Label ID="lblIsActive" Text='<%# Eval("IsActive") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsActive" ReadOnly="false" Text='<%# Bind("IsActive") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvIsActive" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtIsActive" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvIsActive" TargetControlID="rfvIsActive" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revIsActive" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtIsActive" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsActive" TargetControlID="revIsActive" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsActive" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsActive" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsActive" TargetControlID="cvIsActive" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="P In Out Flag" SortExpression="PInOutFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblPInOutFlag" Text='<%# Eval("PInOutFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtPInOutFlag" ReadOnly="false" Text='<%# Bind("PInOutFlag") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvPInOutFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtPInOutFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvPInOutFlag" TargetControlID="rfvPInOutFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revPInOutFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtPInOutFlag" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevPInOutFlag" TargetControlID="revPInOutFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvPInOutFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtPInOutFlag" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPInOutFlag" TargetControlID="cvPInOutFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="P Reserve In Out Flag" SortExpression="PReserveInOutFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblPReserveInOutFlag" Text='<%# Eval("PReserveInOutFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtPReserveInOutFlag" ReadOnly="false" Text='<%# Bind("PReserveInOutFlag") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvPReserveInOutFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtPReserveInOutFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvPReserveInOutFlag" TargetControlID="rfvPReserveInOutFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revPReserveInOutFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtPReserveInOutFlag" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevPReserveInOutFlag" TargetControlID="revPReserveInOutFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvPReserveInOutFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtPReserveInOutFlag" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPReserveInOutFlag" TargetControlID="cvPReserveInOutFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Valid Trans Types to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objValidTransType" runat="server" 
        InsertMethod="InsertValidTransType" 
        OnInserted="objValidTransType_Inserted"
        TypeName="QI.BLL.Inventory.ValidTransType" >
        <InsertParameters>
            <asp:Parameter Name="transType" Type="Int32" />
            <asp:Parameter Name="description" Type="String" />
            <asp:Parameter Name="inOutFlag" Type="Int32" />
            <asp:Parameter Name="reserveInOutFlag" Type="Int32" />
            <asp:Parameter Name="defectInOutFlag" Type="Int32" />
            <asp:Parameter Name="dateCreated" Type="DateTime" />
            <asp:Parameter Name="isActive" Type="Byte" />
            <asp:Parameter Name="pInOutFlag" Type="Int32" />
            <asp:Parameter Name="pReserveInOutFlag" Type="Int32" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
</asp:Content>