<%@ Page Language="C#" MasterPageFile="~/Template.master" Title="Possible Kittings" AutoEventWireup="true" CodeFile="PossibleKittings1.aspx.cs" Inherits="QI.UI.Admin.Admin_kitting_possible_kitting" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
   <div class="Section1">Possible Kittings</div>  
 <div id="divNonprint">
       <asp:Button ID="btnPrint" OnClientClick="javascript:return printme();"  ToolTip="Print PO List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
     <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
     ToolTip="Export to Excel" onclick="btnExport_Click"  />
     <br />
     <br />
 </div>
       <asp:GridView ID="gvwBOM" runat="server" DataKeyNames="ProductID" 
          AutoGenerateColumns="False"  BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwBOM_RowCreated" 
          OnRowCommand="gvwBOM_RowCommand"
          OnDataBound="gvwBOM_DataBound" >
          <RowStyle HorizontalAlign="center" />
          <Columns>   
             <asp:TemplateField  HeaderText="S No." >
              <ItemTemplate>
                    <%# Container.DataItemIndex +1 %>  
              </ItemTemplate>
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="Finished Prod" SortExpression="AssemblyID">
             <ItemStyle HorizontalAlign="left" />
                <ItemTemplate>
                  <%# Eval("ProductSupplimentByProductID.ProductID")%>
                </ItemTemplate>                
            </asp:TemplateField>     
             <asp:TemplateField  HeaderText="Finished ProdCode" SortExpression="AssemblyID">
             <ItemStyle HorizontalAlign="left" />
                <ItemTemplate>
                  <%# Eval("ProductSupplimentByProductID.ProductID")%>
                </ItemTemplate>                
            </asp:TemplateField>   
            <asp:TemplateField  HeaderText="No of Components" >
                <ItemTemplate>
                  <%# Eval("Level")%>
                </ItemTemplate>
            </asp:TemplateField>   
             <asp:TemplateField  HeaderText="Possible Kittings" >
                <ItemTemplate>
                  <%# Eval("RootQty") %>
                </ItemTemplate>
            </asp:TemplateField> 
          </Columns>
          <EmptyDataTemplate><strong>No records found.</strong></EmptyDataTemplate>
      </asp:GridView>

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