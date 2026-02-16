<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="DailyEStorePrice.aspx.cs" Inherits="Reports_DailyEstorePrice" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Daily EStore Price</div>
   
    <table id="tblHide" cellpadding="3" cellspacing="3" border="0" width="100%">            
        <tr>
            <td colspan="2" style="height: 25px">
                <hr />
            </td>
        </tr>
        <tr>
             <td style="width: 89px">
                Search By<br />
                Ship No
            </td>
            <td>                     
                  <table cellpadding="2" cellspacing="3" border="0">
                    <tr>
                        <td style="height: 66px; width: 774px;">
                        Ship No
                            <asp:TextBox ID="txtShipNo" runat="server" Columns="10" CssClass="xTextBox" 
                                Width="129px" MaxLength="7" />&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search The ShipNo"
                                OnClick="btnSearch_Click" />                       
                        </td>
                     </tr>
                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo"
                          HighlightCssClass="xError" />
                     <asp:CompareValidator ID="cvShipNo" runat="server" EnableClientScript="true" SetFocusOnError="true"
                         ControlToValidate="txtShipNo" Display="None" Operator="DataTypeCheck" Type="Double" 
                         ErrorMessage="Please enter a valid Integer Value" ValidationGroup="VSearch">  
                     </asp:CompareValidator>      
                  </table>                     
            </td>   
        
        </tr>
        <tr>
            <td style="width: 89px">
                Search By<br />
                Bulk
                Ship No
            </td>
            <td style="height: 93px">                     
                 <table cellpadding="2" cellspacing="3" border="0">
                    <tr>
                <td style="width: 65px">Upload File</td>
                <td style="width: 630px">
                <asp:Label ID="lblTips" runat="server" Text="&lt; Document path here &gt;" Font-Italic="true" ForeColor="DarkGray"></asp:Label>
                <br />
                 <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server"/>

                &nbsp;
                <asp:Button ID="btnUpload" CssClass="xTextBox" Text="Upload Ship Nos" runat="server"
                         OnClick="btnUpload_Click"></asp:Button>&nbsp;
                 <asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download Search Template"
                         runat="server" OnClick="btnDownload_Click" Width="168px"></asp:Button>
                &nbsp;                
                    <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" 
                    CssClass="xTextBox" runat="server" 
                        ToolTip="Export to Excel" onclick="btnExport_Click"  />
                </td>
             </tr>
                     
                     </table>                      
            </td>                
        </tr>   
         <tr>
            <td colspan="2">
                <hr />
            </td>
        </tr>                
        
    </table> 

    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <br />
            <br />
            <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <asp:Label ID="lblTotalShipments" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
            <br />
            <br />
          <asp:GridView ID="gvwOrderHeader" runat="server" AllowPaging="False" 
                 AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 CssClass="grid-view" OnDataBound="gvwOrderHeader_DataBound" 
                 OnRowCommand="gvwOrderHeader_RowCommand" 
                 OnRowCreated="gvwOrderHeader_RowCreated" 
                 onrowdatabound="gvwOrderHeader_RowDataBound" PageSize="50">
                 <RowStyle HorizontalAlign="center" />
                 <Columns>
                   
                     <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                         <ItemTemplate>
                             <%# Eval("ordernum") %>
                         </ItemTemplate>                         
                     </asp:TemplateField>
                     
                       <asp:TemplateField HeaderText="Item No" SortExpression="ItemNo">
                        <ItemTemplate>
                            <%# Eval("itemno") %>
                        </ItemTemplate>
                    </asp:TemplateField> 
                    
                    <asp:TemplateField HeaderText="Ship No" SortExpression="ShipNo">
                        <ItemTemplate>
                            <%# Eval("shipno") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="IRID" SortExpression="IRID">
                        <ItemTemplate>
                            <%# Eval("IRID")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Order Date" SortExpression="OrderDate">
                        <ItemTemplate>
                            <%# Eval("orderdate", "{0:d/M/yyyy HH:mm:ss}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="VAT Y/N" SortExpression="VAT">
                        <ItemTemplate>
                            <%# Eval("VAT Y/N")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Prod Code" SortExpression="ProdCode">
                        <ItemTemplate>
                            <%# Eval("prodcode")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Prod Name" SortExpression="ProdName">
                        <ItemTemplate>
                            <%# Eval("prodname")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Full Price" SortExpression="FullPrice">
                        <ItemTemplate>
                            <%# Eval("FullPrice")%>
                        </ItemTemplate>
                    </asp:TemplateField> 
                    <asp:TemplateField HeaderText="VAT Price" SortExpression="VATPrice">
                        <ItemTemplate>
                            <%# Eval("VAT Price")%>
                        </ItemTemplate>
                    </asp:TemplateField>   
                    <asp:TemplateField HeaderText="Ship Fee" SortExpression="ShipFee">
                        <ItemTemplate>
                            <%# Eval("ShipFee")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Point" SortExpression="Point">
                        <ItemTemplate>
                            <%# Eval("point")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                 </Columns>
                 <EmptyDataTemplate>
                     <strong>No Shipment(s) available.</strong>
                 </EmptyDataTemplate>
             </asp:GridView>
                            
            <br />
            <br />
            <asp:Panel runat="server" ID="panelButton">                
                <br />                
            </asp:Panel>
        </ContentTemplate>  
         <Triggers>
                 <asp:AsyncPostBackTrigger ControlID="btnSearch" />

        </Triggers>      
    </asp:UpdatePanel>
    &nbsp; 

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
</asp:Content>
