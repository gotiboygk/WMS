<%@ Page Language="C#" MasterPageFile="~/Template.master" Async="true" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="ViewRepOfficeOutgoing.aspx.cs" Inherits="RepOffice_ViewRepOfficeOutgoing" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section1">
        View RepOffice Outgoing</div>
    <div>
        <asp:Literal ID="ltlRSIDNo" runat="server"></asp:Literal>
        <asp:DropDownList ID="ddlRSIDNo" runat="server" CssClass="xTextBox" EnableViewState="false">
        </asp:DropDownList>
    </div>
    <br />
    <div>
        <asp:Literal ID="ltlIRID" runat="server"></asp:Literal>
        <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox"></asp:TextBox>
    </div>
    <br />
    <div>
        <asp:Literal ID="ltlCreateDate" runat="server"></asp:Literal>
        <asp:TextBox ID="txtCreateDate" runat="server" CssClass="xTextBox" />
        <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
        <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
            CssClass="MyCalendar" runat="server" TargetControlID="txtCreateDate" PopupButtonID="imgOrderDate" />
    </div>
    <br />
    <div>
        <asp:Button ID="btnSearch" runat="server" OnClick="btnSearch_Click" />
    </div>
    <br />
    <hr />
    <br />
    <asp:UpdatePanel ID="udpMina" runat="server" RenderMode="Inline" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView ID="gvGrid" runat="server" DataKeyNames="ShipNo" AllowPaging="true"
                PageSize="50" AutoGenerateColumns="false" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnRowCreated="gvGrid_RowCreated" OnRowCommand="gvGrid_RowCommand"
                OnDataBound="gvGrid_DataBound" OnRowDataBound="gvGrid_RowDataBound" OnPageIndexChanging="gvGrid_PageIndexChanging">
                <Columns>
                    <asp:BoundField HeaderText="RIS No." DataField="RSIDNo" />
                    <asp:BoundField HeaderText="Recipient Name" DataField="RecipientName" />
                    <asp:BoundField HeaderText="IRID" DataField="TCO" />
                    <asp:BoundField HeaderText="TCExt" DataField="tcext" />
                    <asp:BoundField HeaderText="Order No" DataField="Orderno" />
                    <asp:BoundField HeaderText="Item No" DataField="ItemNo" />
                    <asp:BoundField HeaderText="Product Code" DataField="Prodcode" />
                    <asp:BoundField HeaderText="Product Name" DataField="description" />
                    <asp:BoundField HeaderText="Remark" DataField="remark" />
                    <asp:BoundField HeaderText="Prepared By" DataField="fullname" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Label ID="lblView" runat="server" Text="View" ForeColor="Blue"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <strong>No shipment found under this OIS.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
