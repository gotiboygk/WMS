<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Search4UnloadReceiveNotes.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_Receive_goods" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section">Receive Goods</div>

<table cellpadding="0" cellspacing="0" border="0" width="100%">
 <tr>
   <td nowrap="nowrap">
     <table cellpadding="0" cellspacing="0" border="0" >
       <tr>
         <td>        
              Search By    
                <asp:DropDownList ID="ddlSearch" runat="server" autopostback="True" 
                onselectedindexchanged="ddlSearch_SelectedIndexChanged">
                <asp:ListItem >PO No</asp:ListItem>
                <asp:ListItem >Transaction ID</asp:ListItem>
                <asp:ListItem >Receive Date</asp:ListItem>
                <asp:ListItem >Document Ref</asp:ListItem>
                <asp:ListItem >External Ref</asp:ListItem>
                <asp:ListItem >AWB No</asp:ListItem>
                <asp:ListItem >Supplier</asp:ListItem>
                <asp:ListItem >Batch No</asp:ListItem>
                <asp:ListItem >Lot No</asp:ListItem>
                </asp:DropDownList> 
                <asp:UpdatePanel ID="updPanelSearch" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                 <ContentTemplate>
                    <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>
                    <asp:Image Visible ="false" ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender Enabled ="false" ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" 
                       CssClass="MyCalendar" runat="server" TargetControlID="txtSearch" PopupButtonID="imgOrderDate" /> 
                   <asp:RegularExpressionValidator ValidationGroup="vgsearch"  ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" 
                       ValidationExpression=".{1,20}$" ControlToValidate="txtSearch" Display="None" 
                       ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
                   <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" /> 
                  <asp:CompareValidator  Enabled ="false"   ValidationGroup="vgsearch"  ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" 
                       ControlToValidate="txtSearch" Operator="DataTypeCheck" Type="Date"
                       ErrorMessage=" Please enter a valid Date" runat="server" /> 
                 <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" /> 
                <asp:RequiredFieldValidator  ValidationGroup="vgsearch"  ID="rfvSearch" EnableClientScript="true" SetFocusOnError="true" 
                     ControlToValidate="txtSearch" Display="None"  ErrorMessage="Please Enter Search Value" runat="server" /> 
                 <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDate" 
                            TargetControlID="rfvSearch" HighlightCssClass="xError" /> 
                 <asp:DropDownList ID="ddlSuppliers" Visible = "false"
                             DataTextField="DefaultLookUpText"
                              DataValueField="SupplierID"
                              EnableViewState="true"
                              runat="server"
                              CssClass="xTextBox"
                              AppendDataBoundItems="true" >
                              <asp:ListItem Value="">Select Supplier</asp:ListItem>          
                 </asp:DropDownList>
                 <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" 
                     TargetControlID="ddlSuppliers" />
                      <asp:RequiredFieldValidator  Enabled ="false"   ValidationGroup="vgsearch"  id="rfvSuppliers" runat="server" ErrorMessage="Please Select a Supplier" 
                    Display="None" ControlToValidate="ddlSuppliers" SetFocusOnError="true" EnableClientScript="true">
                    </asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender id="vrfvProducts" runat="server" 
                    TargetControlID="rfvSuppliers" HighlightCssClass="xError">
                    </ajaxToolkit:ValidatorCalloutExtender>
                 </ContentTemplate>
                  <Triggers>
                      <asp:AsyncPostBackTrigger ControlID="ddlSearch" />                
                    </Triggers>   
                </asp:UpdatePanel>                
         </td>
         <td >
            &nbsp; <asp:Button  onclick="btnSearch_Click" ID="btnSearch" ValidationGroup="vgsearch" CssClass="xTextBox" runat="server" Text="Search" />           
         </td>
       </tr>
       </table>
       <table cellpadding="0" cellspacing="0" border="0" width="100%">
       <tr>
        <td colspan="2">
        <br />
        <asp:Panel runat="server" ID="PanelGrid" Visible="false" style="width:98%">
              <asp:UpdatePanel ID="updPanelSearchResult" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                 <ContentTemplate>
                   <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" 
                      AutoGenerateColumns="False" 
                      BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
                      OnRowCreated="gvwOrderHeader_RowCreated" 
                      OnRowCommand="gvwOrderHeader_RowCommand"
                      OnDataBound="gvwOrderHeader_DataBound"
                       onselectedindexchanged="gvwOrderHeader_SelectedIndexChanged" >
                      <Columns>
                        <asp:TemplateField HeaderText="Actions" >
                            <ItemTemplate>
                                <asp:Button ID="btnSelect" OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>'   CommandName="Select" Text="Get Receive Note" CssClass="xTextBox" runat="server" />                                                    
                            </ItemTemplate>
                         </asp:TemplateField>   
                         <asp:TemplateField  HeaderText="Trans ID" SortExpression="OrderNo" >
                            <ItemTemplate>
                                <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server" ></asp:Label>
                            </ItemTemplate>               
                        </asp:TemplateField>
                          <asp:TemplateField  HeaderText="PO No" SortExpression="OrderNo" >
                            <ItemTemplate>
                                <asp:Label ID="lblQNDBOrderNo" Text='<%# Eval("QNDBOrderNo") %>' runat="server" ></asp:Label>
                            </ItemTemplate>               
                        </asp:TemplateField>      
                        <asp:TemplateField  HeaderText="Receive Date" SortExpression="OrderDate" >
                            <ItemTemplate>
                                <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                            </ItemTemplate>               
                        </asp:TemplateField>
                        <asp:TemplateField  HeaderText="Doc No" >
                         <ItemTemplate>
                              <%#Eval("DocumentReference")%>                
                        </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField  HeaderText="Extn Ref No" >
                         <ItemTemplate>
                              <%#Eval("ExternalReference")%>                
                        </ItemTemplate>
                        </asp:TemplateField> 
                         <asp:TemplateField  HeaderText="AWB No" >
                         <ItemTemplate>
                              <%#Eval("ForwardOrderRef")%>                
                        </ItemTemplate>
                        </asp:TemplateField>          
                        <asp:TemplateField  HeaderText="Supplier" SortExpression="CustomerReference" >
                            <ItemTemplate>
                                <asp:Label ID="lblCustomerReference" Text='<%# Convert.ToInt32(Eval("SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferIn) ?  Eval("WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : Eval("SupplierBySupplierID.DefaultLookUpText") %>' runat="server" ></asp:Label>
                            </ItemTemplate>                
                        </asp:TemplateField>           
                        <asp:TemplateField  HeaderText="BOM" SortExpression="IsBOM" >
                            <ItemTemplate>
                                <asp:CheckBox id="chkIsBOM"  Enabled="false" Checked='<%# Eval("IsBOM") %>' runat="server"/>
                            </ItemTemplate>
                        </asp:TemplateField>          
                        <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                            <ItemTemplate>
                                <%#Eval("OrderStatusByStatus.DefaultLookUpText")%>
                            </ItemTemplate>              
                        </asp:TemplateField>   
                            
                      </Columns>
                       <EmptyDataTemplate>
                           <strong>Records not found</strong>
                        </EmptyDataTemplate>   
                  </asp:GridView> 
                 </ContentTemplate>
                  <Triggers>
                      <asp:AsyncPostBackTrigger ControlID="ddlSearch" />                
                </Triggers>   
              </asp:UpdatePanel>
        </asp:Panel>
        </td>
       </tr>
     </table>
     </td>
   </tr>
</table>
<p></p>


<script language="javascript" type="text/javascript" >
         
          function getUnloadSheet(src)
          {
          window.open('../Reports/UnloadList.aspx?vikatakavi=' + src , 'ReceiveNote' + src, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
            return false; 
          }
          
          function printReceiveNote(src)
          {
            window.open('../Reports/ReceiveNote.aspx?vikatakavi=' + src , 'ReceiveNote' + src, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
            return false; 
          }
        </script>
 
</asp:Content>