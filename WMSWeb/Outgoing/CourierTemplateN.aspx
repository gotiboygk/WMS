<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="CourierTemplateN.aspx.cs" Inherits="QI.UI.Admin.OutGoing_CourierTemplate_packed" 
    EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">       
    <div class="Section">
        Courier Template</div>
        <div>
        &nbsp;&nbsp;Product&nbsp;<asp:TextBox ID="txtProduct" runat="server" Width="346px" CssClass="xTextBox"></asp:TextBox>
        <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
            MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
            CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
        </ajaxToolkit:AutoCompleteExtender>
        <ajaxToolkit:TextBoxWatermarkExtender ID="TBWE" runat="server"
                TargetControlID="txtProduct"
                WatermarkText="Enter Product name here"
                WatermarkCssClass="xTextBox" />
        </div>
        <div>
        &nbsp;&nbsp;<asp:DropDownList ID="ddlCourier" DataSourceID="objCourier" DataTextField="Fullname"
            DataValueField="ID" EnableViewState="true" runat="server" CssClass="xTextBox"
            AppendDataBoundItems="true">
            <asp:ListItem Value="">Select Courier</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" 
            TargetControlID="ddlCourier" />
        <asp:DropDownList ID="ddlCountry" runat="server" AppendDataBoundItems="true" 
            CssClass="xTextBox" DataSourceID="objCountry" DataTextField="CountryName" 
            DataValueField="CountryCode" EnableViewState="true">
            <asp:ListItem Value="">Select Country</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" 
            TargetControlID="ddlCountry" />
        <asp:CheckBox ID="chkSplit" runat="server" Checked="true" Text="Club ShipNos" />
        </div>
        <br />
        &nbsp;&nbsp;<asp:Button ID="btnGetCourierTemplate" runat="server" CssClass="xTextBox" 
            OnClick="btnGetCourierTemplate_Click" Text="Get Courier Template" />
        &nbsp;
        <asp:Button ID="btnAll" runat="server" CssClass="xTextBox" 
            OnClick="btnAll_Click" Text="All Courier Templates" />
        &nbsp;
        <asp:Button ID="btnExport" runat="server" CausesValidation="true" CssClass="xTextBox" OnClick="btnExport_Click" Text="Export To Excel" 
            ToolTip="Export to Excel" />
    <br />
    <br />    
    <asp:ObjectDataSource ID="objCountry" runat="server" SelectMethod="GetValidCountries"
        TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objCourier" runat="server" SelectMethod="GetCouriers" TypeName="QI.BLL.Inventory.Courier">
    </asp:ObjectDataSource>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView ID="gvwOrderHeader" runat="server" AutoGenerateColumns="False" BorderWidth="0px"
                CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
                OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
                OnRowDataBound="gvwOrderHeader_RowDataBound" AllowPaging="True" PageSize="20">
                <RowStyle HorizontalAlign="left" VerticalAlign="top" />
                <Columns>
                    <asp:TemplateField HeaderText="Courier">
                        <HeaderStyle HorizontalAlign="left" />
                        <ItemStyle HorizontalAlign="left" />
                        <ItemTemplate>
                            <strong>
                                <asp:Label ID="RowIndex" runat="server"></asp:Label>.
<%--                                <%# Container.DataItemIndex + 1 %>.--%>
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
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnGetCourierTemplate" />
            <asp:AsyncPostBackTrigger ControlID="btnAll" />
        </Triggers>
    </asp:UpdatePanel>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="updPanel">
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
    <asp:ObjectDataSource ID="ObjCourierOrder" runat="server" 
        TypeName="QI.BLL.WMS.OrderHeader" EnablePaging="True" 
        SelectCountMethod="GetCourierIDByOrderlineStatusByPagingCount" 
        SelectMethod="GetCourierIDByOrderlineStatusByPaging">
    </asp:ObjectDataSource>
</asp:Content>
