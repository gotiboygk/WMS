<%@ Page Title="" Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="EUInvoice.aspx.cs" Inherits="Reports_EUInvoice" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
        <div id="divNonprint">
            <br />
            &nbsp;&nbsp;&nbsp; IRID
            <asp:TextBox ID="txtIRID" runat="server"></asp:TextBox>
&nbsp;&nbsp;&nbsp; Order No
            <asp:TextBox ID="txtOrderNo" runat="server"></asp:TextBox>
&nbsp;&nbsp;&nbsp; Receipt No
            <asp:TextBox ID="txtReceiptNo" runat="server"></asp:TextBox>
&nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnSearch" runat="server" onclick="btnSearch_Click" 
                Text="Search" />
            <br />
            <br />
            <br />
            
        <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      
             <asp:GridView ID="gvwOrderHeader" runat="server" AllowPaging="True" 
                 AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 CssClass="grid-view" OnDataBound="gvwOrderHeader_DataBound" 
                 onpageindexchanging="gvwOrderHeader_PageIndexChanging" 
                 OnRowCommand="gvwOrderHeader_RowCommand" 
                 OnRowCreated="gvwOrderHeader_RowCreated" 
                 onrowdatabound="gvwOrderHeader_RowDataBound" PageSize="10">
                 <RowStyle HorizontalAlign="center" />
                 <Columns>
                     <asp:TemplateField HeaderText="No">
                         <ItemTemplate>
                             <strong><%# Container.DataItemIndex +1 %> </strong>
                         </ItemTemplate>
                     </asp:TemplateField>
                      <asp:TemplateField HeaderText="IRID" SortExpression="IRID">
                         <ItemTemplate>
                             <asp:Label ID="lblIRID" runat="server" Text='<%# Eval("TCO") %>'></asp:Label>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                         <ItemTemplate>
                             <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("OrderNo") %>'></asp:Label>
                         </ItemTemplate>
                         <%--<ItemStyle HorizontalAlign="left" />--%>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Receipt No" SortExpression="ReceiptNo">
                         <ItemTemplate>
                             <asp:Label ID="lblReceiptNo" runat="server" Text='<%# Eval("ReceiptNo") %>'></asp:Label>
                         </ItemTemplate>
                         <%--<ItemStyle HorizontalAlign="left" />--%>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Country Name" SortExpression="CountryName">
                         <ItemTemplate>
                             <asp:Label ID="lblCountryName" runat="server" Text='<%# Eval("CountryName") %>'></asp:Label>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Invoice" SortExpression="ViewInvoice">
                         <ItemTemplate>
                             <asp:LinkButton ID="lnkInvoice" runat="server" Text='View' 
                                 onclick="lnkInvoice_Click"> </asp:LinkButton>
                         </ItemTemplate>
                     </asp:TemplateField>
                  </Columns>
                 <EmptyDataTemplate>
                     <strong>No data available.</strong></EmptyDataTemplate></asp:GridView>
                     
                      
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
        <br />
 </div>
 </asp:Content>