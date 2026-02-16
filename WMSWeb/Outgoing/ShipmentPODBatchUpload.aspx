<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"  Async="true"
    EnableEventValidation="false" CodeFile="ShipmentPODBatchUpload.aspx.cs" Inherits="QI.UI.Admin.ShipmentPODBatchUpload" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        POD Batch Upload</div>
   
    <p>
        <table id="tblUpload" cellpadding="2" cellspacing="3" border="0" width="100%">
            <tr>
                <td>Upload File</td>
                <td>
                <asp:Label ID="lblTips" runat="server" Text="&lt; Document path here &gt;" Font-Italic="true" ForeColor="DarkGray"></asp:Label>
                <br />
                <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server"/>
                &nbsp;
                <asp:Button ID="btnUpload" CssClass="xTextBox" Text="Upload Ship Nos" runat="server"
                         OnClick="btnUpload_Click" OnClientClick="return VSearch();"></asp:Button>&nbsp;
                 <asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download Search Template"
                         runat="server" OnClick="btnDownload_Click"></asp:Button>
                </td>
             </tr>
             
             <tr>
                <td></td>
                <td>
                    <asp:UpdatePanel ID="updPanelSearchShip" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                        <table>
                            <tr>
                              <td>
                                  <asp:Label ID="lblInvalidShipNo" runat="server" ForeColor="Red"></asp:Label>
                              </td>
                            </tr>
                        </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
               </td>
            </tr>
            <tr>
            <td colspan="2">
                <hr />
            </td>
           </tr>
        </table>
      </p> 

    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Label ID="lblTotalShipments" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
            <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
                BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
                OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
                OnRowDataBound="gvwOrderHeader_RowDataBound" AllowPaging="True" 
                PageSize="20">
                <Columns>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <input id="chkAll" onclick="CheckAll(this);" type="checkbox" />
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                        <ItemTemplate>
                            <asp:CheckBox onclick="CheckChanged();" ID="chkCheck" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.Unpack, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Trans No" SortExpression="OrderNo">
                        <ItemTemplate>
                            <%# Eval("OrderNo") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo") %>'></asp:Label>
                            <asp:HiddenField ID="hdnOrderlineID" runat="server" Value='<%# Eval("OrderLineID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="AWB No">
                        <ItemTemplate>
                            <asp:TextBox ID="txtAWBNo" runat="server" ReadOnly="True" 
                                Text='<%# GetDataOfShipment(Eval("ShipNo"),1) %>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Receipient Name">
                        <ItemTemplate>
                            <asp:TextBox ID="txtRecipientName" runat="server" ReadOnly="True" 
                                Text='<%# GetDataOfShipment(Eval("ShipNo"),2) %>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delivered Date">
                        <ItemTemplate>
                            <asp:TextBox ID="txtDeliveredDate" runat="server" 
                                Text='<%# GetDataOfShipment(Eval("ShipNo"),3) %>' ReadOnly="True"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delivered Time">
                        <ItemTemplate>
                            <asp:TextBox ID="txtDeliveredTime" runat="server" ReadOnly="True" 
                                Text='<%# GetDataOfShipment(Eval("ShipNo"),4) %>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Received Date" SortExpression="OrderDate">
                        <ItemTemplate>
                            <%# Eval("OrderDate", "{0:d}") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" SortExpression="OrderTypeID">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty">
                        <ItemTemplate>
                            <span class="PopInventory" 
                                onclick='javascript:parent.GetInventoryPopup(&#039;<%# Eval("SubProductSupplimentID") %>&#039;);' 
                                style="cursor: hand;">
                            <%# Eval("SubProductName").ToString() + " (" + Eval("SubProductID").ToString() + ")"%>
                            </span>
                            <%# Eval("SubQuantity") %>
                        </ItemTemplate>
                        <ItemTemplate>
                            <%# Eval("SubQuantity") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" Text='<%#Eval("OrderStatus")%>'
                                runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Country">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <%# Eval("ValidCountry")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Courier">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <%# Eval("CourierName")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Airway Bill No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <asp:Label ID="lblAWB" runat="server" Text='<%# Eval("ForwardOrderRef") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IRID">
                        <ItemTemplate>
                            <%# Eval("CustomerReference")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Year">
                        <ItemTemplate>
                            <%# Eval("OrderYear")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Week">
                        <ItemTemplate>
                            <%# Eval("OrderWeek")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="LMID" Visible="false">
                        <ItemTemplate>
                            <asp:TextBox CssClass="xTextBox" ID="txtProdLMID" runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <EmptyDataTemplate>
                    <strong>No Orders to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <br />
            <asp:ObjectDataSource ID="objOrderLine" runat="server" 
                TypeName="QI.BLL.WMS.OutgoingShipmentAmendModel"
                EnablePaging="True" 
                SelectMethod="GetPODRecords" 
                SelectCountMethod="GetPODRecordsCount" 
                MaximumRowsParameterName="pageSize"
                StartRowIndexParameterName="startPageIndex">
                <SelectParameters>
                    <asp:SessionParameter Name="parameter" SessionField="SOAmendSearchCriteria" Type="Object" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <br />
            <asp:Panel runat="server" ID="panelButton">
                <asp:Button ID="btnUploadConfirm" ToolTip="Confirm Upload" Text="Confirm Upload" CssClass="xTextBox" runat="server" OnClick="btnUploadConfirm_Click" />
            </asp:Panel>      
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnUploadConfirm" />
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
    &nbsp;  

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("SO View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Sales Order' ></iframe>");
            return false;
        }
        
        function VSearch() {
            var validated = Page_ClientValidate("VSearch");
            return validated;
        }
        
        function CheckAll(checkAllBox) {
            //var frm = document.forms['aspnetForm'];         
            var ChkState = checkAllBox.checked;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    e.checked = ChkState;
            }
        }

        function CheckChanged() {
            // var frm = document.forms['aspnetForm'];                             
            var boolAllChecked;
            boolAllChecked = true;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    if (e.checked == false) {
                    boolAllChecked = false;
                    break;
                }
            }

            if (boolAllChecked == false) {
                document.getElementById("chkAll").checked = false;
            }
            else {
                document.getElementById("chkAll").checked = true;

            }
        }
    </script>

</asp:Content>
