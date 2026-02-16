<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="WSTracking.aspx.cs" Inherits="QI.UI.Admin.Admin_WSTracking_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
 
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">WS Tracking</div>
    <p></p>
    Search by Ship No <asp:TextBox ID="txtSearch" CssClass="xTextBox" runat="server"></asp:TextBox> 
            <asp:RequiredFieldValidator ID="rfvWarehouseFrom" EnableClientScript="true" SetFocusOnError="true" 
                  ControlToValidate="txtSearch" Display="None"  ErrorMessage=" Please Enter ShipNo" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouseFrom"  TargetControlID="rfvWarehouseFrom" 
                   HighlightCssClass="xError" /> 
    <asp:RegularExpressionValidator   ValidationGroup="vShip" ID="revSearchShip" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtSearch" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSearchShip" TargetControlID="revSearchShip" HighlightCssClass="xError" />
    <asp:CompareValidator   ValidationGroup="vShip" ID="cvSearchShip" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSearch" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSearchShip" TargetControlID="cvSearchShip" HighlightCssClass="xError" />
    <asp:Button ID="btnSearch" CssClass="xTextBox"  OnClick="btnSearch_Click" runat="server" Text="Search" />
    <p></p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwWSTracking" runat="server" DataKeyNames="TrackID" 
          AutoGenerateColumns="False"  AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwWSTracking_RowCreated" 
          OnRowCommand="gvwWSTracking_RowCommand"
          OnDataBound="gvwWSTracking_DataBound" >
          <Columns>
            <asp:TemplateField  HeaderText="Ship No" SortExpression="ShipNo" >
                <ItemTemplate>
                    <asp:Label ID="lblShipNo" Text='<%# Eval("ShipNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtShipNo" ReadOnly="false" Text='<%# Bind("ShipNo") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revShipNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtShipNo" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipNo" TargetControlID="revShipNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Tracking Date" SortExpression="TrackingDate" >
                <ItemTemplate>
                    <asp:Label ID="lblTrackingDate" Text='<%# Eval("TrackingDate", "{0:dd/MM/yyyyy HH:mm::ss}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status Received" SortExpression="StatusReceived" >
                <ItemTemplate>
                    <asp:Label ID="lblStatusReceived" Text='<%# Eval("StatusReceived") %>' runat="server" ></asp:Label>
                </ItemTemplate>
               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="User" SortExpression="UserID">
                <ItemTemplate>
                    <%#Eval("UserByUserID.DefaultLookUpText")%>
                </ItemTemplate>
                
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Remarks" SortExpression="Remarks" >
                <ItemTemplate>
                    <asp:Label ID="lblRemarks" Text='<%# Eval("Remarks") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No  Tracking to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>       
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objWSTracking" runat="server" 
        InsertMethod="InsertWSTracking" 
        UpdateMethod="UpdateWSTracking" 
        DeleteMethod="DeleteWSTracking" 
        SelectMethod="GetWSTrackings" 
        SelectCountMethod="GetWSTrackingsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.WSTracking" >
        <DeleteParameters>
            <asp:Parameter Name="trackID" Type="Int64" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="trackID" Type="Int64" />
            <asp:Parameter Name="orderlineID" Type="Int64" />
            <asp:Parameter Name="shipNo" Type="String" />
            <asp:Parameter Name="trackingDate" Type="DateTime" />
            <asp:Parameter Name="statusReceived" Type="String" />
            <asp:Parameter Name="description" Type="String" />
            <asp:Parameter Name="userID" Type="Int32" />
            <asp:Parameter Name="remarks" Type="String" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>