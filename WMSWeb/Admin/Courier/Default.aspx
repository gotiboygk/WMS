<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_Courier_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Courier</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New Courier" OnClick="btnAdd_Click" />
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
      <asp:GridView ID="gvwCourier" runat="server" DataKeyNames="ID" 
          AutoGenerateColumns="False" DataSourceID="objCourier" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwCourier_RowCreated" 
          OnRowCommand="gvwCourier_RowCommand"
          OnDataBound="gvwCourier_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"     CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"    OnClientClick="return window.confirm('Are you sure you want to delete the specified Courier?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="Is Valid" SortExpression="IsValid" >
                <ItemTemplate>
                    <asp:Label ID="lblIsValid" Text='<%# Eval("IsValid") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsValid" ReadOnly="false" Text='<%# Bind("IsValid") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revIsValid" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtIsValid" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsValid" TargetControlID="revIsValid" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsValid" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsValid" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsValid" TargetControlID="cvIsValid" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Fullname" SortExpression="Fullname" >
                <ItemTemplate>
                    <asp:Label ID="lblFullname" Text='<%# Eval("Fullname") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtFullname" ReadOnly="false" Text='<%# Bind("Fullname") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvFullname" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtFullname" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvFullname" TargetControlID="rfvFullname" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revFullname" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtFullname" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFullname" TargetControlID="revFullname" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvFullname" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFullname" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFullname" TargetControlID="cvFullname" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Track U R L" SortExpression="TrackURL" >
                <ItemTemplate>
                    <asp:Label ID="lblTrackURL" Text='<%# Eval("TrackURL") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtTrackURL" ReadOnly="false" Text='<%# Bind("TrackURL") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="1000" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revTrackURL" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,1000}$" ControlToValidate="txtTrackURL" Display="None" ErrorMessage=" Field is greater than 1000 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTrackURL" TargetControlID="revTrackURL" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTrackURL" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTrackURL" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTrackURL" TargetControlID="cvTrackURL" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Auto A W B" SortExpression="AutoAWB" >
                <ItemTemplate>
                    <asp:Label ID="lblAutoAWB" Text='<%# Eval("AutoAWB") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkAutoAWB" Checked='<%# Bind("AutoAWB") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Need A W B" SortExpression="NeedAWB" >
                <ItemTemplate>
                    <asp:Label ID="lblNeedAWB" Text='<%# Eval("NeedAWB") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkNeedAWB" Checked='<%# Bind("NeedAWB") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Sub Charge" SortExpression="SubCharge" >
                <ItemTemplate>
                    <asp:Label ID="lblSubCharge" Text='<%# Eval("SubCharge") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSubCharge" ReadOnly="false" Text='<%# Bind("SubCharge") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revSubCharge" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtSubCharge" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSubCharge" TargetControlID="revSubCharge" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSubCharge" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSubCharge" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSubCharge" TargetControlID="cvSubCharge" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Mark Up" SortExpression="MarkUp" >
                <ItemTemplate>
                    <asp:Label ID="lblMarkUp" Text='<%# Eval("MarkUp") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtMarkUp" ReadOnly="false" Text='<%# Bind("MarkUp") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revMarkUp" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtMarkUp" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMarkUp" TargetControlID="revMarkUp" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvMarkUp" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMarkUp" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMarkUp" TargetControlID="cvMarkUp" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Show Country Code" SortExpression="ShowCountryCode" >
                <ItemTemplate>
                    <asp:Label ID="lblShowCountryCode" Text='<%# Eval("ShowCountryCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtShowCountryCode" ReadOnly="false" Text='<%# Bind("ShowCountryCode") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvShowCountryCode" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtShowCountryCode" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvShowCountryCode" TargetControlID="rfvShowCountryCode" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revShowCountryCode" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtShowCountryCode" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShowCountryCode" TargetControlID="revShowCountryCode" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvShowCountryCode" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtShowCountryCode" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShowCountryCode" TargetControlID="cvShowCountryCode" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Courier to show.</strong></EmptyDataTemplate>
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
    <asp:ObjectDataSource ID="objCourier" runat="server" 
        InsertMethod="InsertCourier" 
        UpdateMethod="UpdateCourier" 
        DeleteMethod="DeleteCourier" 
        SelectMethod="GetCouriers" 
        SelectCountMethod="GetCouriersCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.Inventory.Courier" >
        <DeleteParameters>
            <asp:Parameter Name="iD" Type="String" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="iD" Type="String" />
            <asp:Parameter Name="isValid" Type="String" />
            <asp:Parameter Name="fullname" Type="String" />
            <asp:Parameter Name="trackURL" Type="String" />
            <asp:Parameter Name="autoAWB" Type="Boolean" />
            <asp:Parameter Name="needAWB" Type="Boolean" />
            <asp:Parameter Name="subCharge" Type="Decimal" />
            <asp:Parameter Name="markUp" Type="Decimal" />
            <asp:Parameter Name="showCountryCode" Type="Byte" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>