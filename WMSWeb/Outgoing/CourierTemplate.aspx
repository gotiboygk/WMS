<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="CourierTemplate.aspx.cs" Inherits="QI.UI.Admin.OutGoing_CourierTemplate_packed" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Courier Template</div>
    <asp:DropDownList ID="ddlProductCode" runat="server" DataTextField="ProductID" DataValueField="ProductID"
        EnableViewState="false" CssClass="xTextBox" AppendDataBoundItems="true">
        <asp:ListItem Value="">Select Product Code</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
    <asp:DropDownList ID="ddlCourier" DataSourceID="objCourier" DataTextField="Fullname"
        DataValueField="ID" EnableViewState="true" runat="server" CssClass="xTextBox"
        AppendDataBoundItems="true">
        <asp:ListItem Value="">Select Courier</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlCourier" />
    <asp:ObjectDataSource ID="objCourier" runat="server" SelectMethod="GetCouriers" TypeName="QI.BLL.Inventory.Courier">
    </asp:ObjectDataSource>
    <asp:DropDownList ID="ddlCountry" DataSourceID="objCountry" DataTextField="CountryName"
        DataValueField="CountryCode" EnableViewState="true" runat="server" CssClass="xTextBox"
        AppendDataBoundItems="true">
        <asp:ListItem Value="">Select Country</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlCountry" />
    <asp:ObjectDataSource ID="objCountry" runat="server" SelectMethod="GetValidCountries"
        TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
    &nbsp;
    <asp:CheckBox ID="chkSplit" Checked="true" runat="server" Text="Club ShipNos" />
    &nbsp;
    <asp:Button ID="btnGetCourierTemplate" CssClass="xTextBox" runat="server" Text="Get Courier Template"
        OnClick="btnGetCourierTemplate_Click" />
    &nbsp;
    <asp:Button ID="btnAll" CssClass="xTextBox" runat="server" Text="All Courier Templates"
        OnClick="btnAll_Click" />
    &nbsp;
    <asp:Button ID="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Export to Excel" OnClick="btnExport_Click" />&nbsp;
    <br />
    <br />
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView ID="gvwOrderHeader" runat="server" AutoGenerateColumns="False" BorderWidth="0px"
                CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
                OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
                OnRowDataBound="gvwOrderHeader_RowDataBound">
                <RowStyle HorizontalAlign="left" VerticalAlign="top" />
                <Columns>
                    <asp:TemplateField HeaderText="Courier">
                        <HeaderStyle HorizontalAlign="left" />
                        <ItemStyle HorizontalAlign="left" />
                        <ItemTemplate>
                            <strong>
                                <%# Container.DataItemIndex + 1 %>.
                                <%# Eval("CourierName") %></strong>
                            <asp:Label ID="lblMsg" runat="server" ForeColor="red"></asp:Label>
                            <asp:GridView ID="gvwTemplate" runat="server" OnRowDataBound="gvwTemplate_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <EmptyDataTemplate>
                    <strong>No Orders to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPanelSearchProdExt" runat="server"
        TargetControlID="updPanel">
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
    <asp:ObjectDataSource ID="objOrderHeader" runat="server" SelectMethod="GetOrderHeadersByOrderlineStatus"
        TypeName="QI.BLL.WMS.OrderHeader">
        <SelectParameters>
            <asp:Parameter Name="Status" Type="String" DefaultValue="Packed" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
            <asp:Parameter Name="orderTypeID" Type="Int32" DefaultValue="2" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
