<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ViewPickList2N.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_PickView2" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Picklist Confirmation</div>
    <p>
    </p>
    <asp:GridView ID="gvwOrderHeader" runat="server" AutoGenerateColumns="False" BorderWidth="0px"
        CellPadding="3" CellSpacing="1" CssClass="grid-view" DataKeyNames="ProductSupplimetID"
        OnRowCreated="gvwOrderHeader_RowCreated" OnRowCommand="gvwOrderHeader_RowCommand"
        OnDataBound="gvwOrderHeader_DataBound" OnSelectedIndexChanged="gvwOrderHeader_SelectedIndexChanged"
        OnRowDataBound="gvwOrderHeader_RowDataBound">
        <RowStyle HorizontalAlign="center" />
        <Columns>
            <asp:TemplateField HeaderText="SNo.">
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1 %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product">
                <ItemTemplate>
                    <%# Eval("Product")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Total Qty">
                <ItemTemplate>
                    <%# Eval("Quantity")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%# Eval("OrderType")%>
                </ItemTemplate>
            </asp:TemplateField>
<%--            <asp:TemplateField HeaderText="Picking" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <asp:Button ID="btnManualPick" CommandName="Select" Text="Manual Pick" runat="server"
                        CssClass="xTextBox" />
                </ItemTemplate>
            </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Picking" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <asp:Button ID="btnManualPick" CommandName="Select" Text="Manual Pick" runat="server"
                        CssClass="xTextBox" />
                    </td> </tr>
                    <tr>
                        <td colspan="5">
                            <asp:GridView ID="gvwInventory" runat="server" AutoGenerateColumns="false" CssClass="grid-view"
                                OnRowCreated="gvwInventory_RowCreated" OnRowCommand="gvwInventory_RowCommand"
                                OnDataBound="gvwInventory_DataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="AvailableQuantity" HeaderText="Available Qty" />
                                    <asp:BoundField DataField="LocationID" HeaderText="Location" />
                                    <asp:BoundField DataField="PickQuantity" HeaderText="Pick Qty" />
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <%--<tr>
                        <td rowspan="2" colspan="5" align="center">
                            <asp:Panel Width="80%" ID="panelGrid" runat="server" Visible="false">
                                <asp:GridView ID="gvwInventory" runat="server" CssClass="grid-view" AllowSorting="false"
                                    AllowPaging="false" CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Available Qty" SortExpression="Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server"></asp:Label>
                                                <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Location" SortExpression="LocationID">
                                            <ItemTemplate>
                                                <%#Eval("LocationByLocationID.DefaultLookUpText")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Pick Qty">
                                            <ItemTemplate>
                                                <asp:Label ID="txtQty" Text='<%# Eval("UpdatedBy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <strong>No Inventory to show.</strong></EmptyDataTemplate>
                                </asp:GridView>--%>
                    <%--                    <asp:Button ID="btnConfirm" CommandArgument='<%# Container.DataItemIndex  %>' CommandName="EditPicking"
                        Text="Modify Manual Pick" runat="server" CssClass="xTextBox" />
                    &nbsp;
                    <asp:Button ID="btnCancel" CommandArgument='<%# Container.DataItemIndex %>' CommandName="CancelPicking"
                        Text="Remove Manual Pick" runat="server" CssClass="xTextBox" />--%>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <br />
    <br />
    <div id="divNonprint">
        <asp:Button ID="btnGenerate" ToolTip="Confirm Picking" Text="Confirm Picking" CssClass="xTextBox"
            runat="server" />&nbsp;
        <asp:Button ID="btnPrint" ToolTip="Print the proposed picklist" Text="Print" CssClass="xTextBox"
            runat="server" OnClientClick="return printme();" />&nbsp;
    </div>

    <script language="javascript" type="text/javascript">
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 
 function HideShow(src)
 {
     if(document.getElementById(src).style.display="")
       document.getElementById(src).style.display ="none";
     else
       document.getElementById(src).style.display ="";
       
    return false;
    
 }
    </script>

</asp:Content>
