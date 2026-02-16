<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PrintLMID1N.aspx.cs" Inherits="QI.UI.Admin.Admin_Print_LMID_unkitting" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section">
    Un-kitting details</div><p></p><asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<div id="divNonprint">
   <asp:Button ID="btnPrint" OnClientClick="return printme();"  ToolTip="Print Un-kitting details"  Text="Print Un-Kitting Details" CssClass="xTextBox" runat="server"/>
    &nbsp; &nbsp;<asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close" CssClass="xTextBox" runat="server" />
   <strong style="color:Red">Un-kitting Process successfully completed, Please print 
    this document for your reference.</strong> 
   <br /><br />
</div>
<div class="repHeader">
<table cellpadding="0" align="center" cellspacing="0" border="0" width="100%">
  <tr>
    <td>
      <strong>
        Transaction ID : 
      </strong>
      <asp:Label ID="lblTransID" runat="server" ></asp:Label>      
    </td>
    <td colspan="40%" >&nbsp;</td>
    <td>
      <strong>
        Transaction Date : 
      </strong>
        <asp:Label ID="lblDate" runat="server" ></asp:Label>  
    </td> 
  </tr> 
</table>
<p>
 <hr />
    <p>
    </p>
    <asp:GridView ID="gvwInventory" runat="server" AutoGenerateColumns="False" 
        BorderWidth="1px" CellPadding="0" CellSpacing="0" 
        onrowdatabound="gvwInventory_Rowdatabound" Width="100%">
        <RowStyle Height="50px" HorizontalAlign="center" />
        <Columns>
            <asp:TemplateField HeaderText="SNo.">
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1 %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order No">
                <ItemTemplate>
                    <%#Eval("OrderNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product" SortExpression="ProductSupplimentID">
                <itemStyle HorizontalAlign="left" />
                <ItemTemplate>
                    &nbsp;&nbsp;<%#Eval("ProductName")%> (<%#Eval("ProductID")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Code">
                <ItemTemplate>
                    <%#Eval("ProductID")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Batch No">
                <ItemTemplate>
                    <%#Eval("BatchNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Lot No">
                <ItemTemplate>
                    <%#Eval("LotNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Location" SortExpression="LocationID">
                <ItemTemplate>
                    <%#Eval("Location")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Quantity" SortExpression="Quantity">
                <ItemTemplate>
                    <%# Convert.ToInt32(Eval("ReservedQuantity")) == 0 ? "-" : "+" %>
                    <asp:Label ID="lblQuantity" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="S. Type">
                <ItemTemplate>
                    <%# Eval("StorageType")%>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>No Inventory to show.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
</p>

 </div>
</ContentTemplate>
</asp:UpdatePanel> <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
     
 <script language="javascript" type="text/javascript">
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 </script>
</asp:Content>