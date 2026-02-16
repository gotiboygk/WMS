<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_AWB_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">AWB</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New AWB" OnClick="btnAdd_Click" />
    <p></p>
    <asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal>
    <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
       OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
       <asp:ListItem Value="5">5</asp:ListItem>
       <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
       <asp:ListItem Value="25">25</asp:ListItem>
       <asp:ListItem Value="50">50</asp:ListItem>
       <asp:ListItem Value="100">100</asp:ListItem>
    </asp:DropDownList>
    
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwAWB" runat="server" DataKeyNames="ShipID, ShipNo, AWBProperty, CourierID" 
          AutoGenerateColumns="False" DataSourceID="objAWB" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwAWB_RowCreated" 
          OnRowCommand="gvwAWB_RowCommand"
          OnDataBound="gvwAWB_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"     CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"    OnClientClick="return window.confirm('Are you sure you want to delete the specified AWB?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Ship I D" SortExpression="ShipID" >
                <ItemTemplate>
                    <asp:Label ID="lblShipID" Text='<%# Eval("ShipID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtShipID" ReadOnly="false" Text='<%# Bind("ShipID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvShipID" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtShipID" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvShipID" TargetControlID="rfvShipID" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revShipID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtShipID" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipID" TargetControlID="revShipID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvShipID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtShipID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipID" TargetControlID="cvShipID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Ship No" SortExpression="ShipNo" >
                <ItemTemplate>
                    <asp:Label ID="lblShipNo" Text='<%# Eval("ShipNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtShipNo" ReadOnly="false" Text='<%# Bind("ShipNo") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvShipNo" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtShipNo" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvShipNo" TargetControlID="rfvShipNo" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revShipNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtShipNo" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipNo" TargetControlID="revShipNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="A W B" SortExpression="AWB" >
                <ItemTemplate>
                    <asp:Label ID="lblAWBProperty" Text='<%# Eval("AWBProperty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAWBProperty" ReadOnly="false" Text='<%# Bind("AWBProperty") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvAWBProperty" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtAWBProperty" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvAWBProperty" TargetControlID="rfvAWBProperty" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revAWBProperty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtAWBProperty" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAWBProperty" TargetControlID="revAWBProperty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAWBProperty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAWBProperty" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAWBProperty" TargetControlID="cvAWBProperty" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Courier I D" SortExpression="CourierID" >
                <ItemTemplate>
                    <asp:Label ID="lblCourierID" Text='<%# Eval("CourierID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCourierID" ReadOnly="false" Text='<%# Bind("CourierID") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvCourierID" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtCourierID" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCourierID" TargetControlID="rfvCourierID" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revCourierID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtCourierID" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCourierID" TargetControlID="revCourierID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCourierID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCourierID" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCourierID" TargetControlID="cvCourierID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Amount" SortExpression="Amount" >
                <ItemTemplate>
                    <asp:Label ID="lblAmount" Text='<%# Eval("Amount") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAmount" ReadOnly="false" Text='<%# Bind("Amount") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAmount" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtAmount" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAmount" TargetControlID="revAmount" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAmount" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAmount" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAmount" TargetControlID="cvAmount" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="courier" SortExpression="courier" >
                <ItemTemplate>
                    <asp:Label ID="lblCourier" Text='<%# Eval("Courier") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCourier" ReadOnly="false" Text='<%# Bind("Courier") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="20" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revCourier" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtCourier" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCourier" TargetControlID="revCourier" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCourier" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCourier" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCourier" TargetControlID="cvCourier" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No A W B to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objAWB" runat="server" 
        InsertMethod="InsertAWB" 
        UpdateMethod="UpdateAWB" 
        DeleteMethod="DeleteAWB" 
        SelectMethod="GetAWBs" 
        SelectCountMethod="GetAWBsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.Inventory.AWB" >
        <DeleteParameters>
            <asp:Parameter Name="shipID" Type="Int64" />
            <asp:Parameter Name="shipNo" Type="Decimal" />
            <asp:Parameter Name="aWBProperty" Type="String" />
            <asp:Parameter Name="courierID" Type="String" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="shipID" Type="Int64" />
            <asp:Parameter Name="shipNo" Type="Decimal" />
            <asp:Parameter Name="aWBProperty" Type="String" />
            <asp:Parameter Name="courierID" Type="String" />
            <asp:Parameter Name="amount" Type="Decimal" />
            <asp:Parameter Name="courier" Type="String" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>