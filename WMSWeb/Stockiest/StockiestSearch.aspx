<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="StockiestSearch.aspx.cs" Inherits="QI.UI.Admin.RepOffice_RepOfficeSearch" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Outstanding Shipments</div>
    <p>
    </p>
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td>
                IR ID No
                <asp:TextBox ID="txtIRID" CssClass="xTextBox" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvHeight" EnableClientScript="true" SetFocusOnError="true"
                    ControlToValidate="txtIRID" Display="None" ValidationGroup="Search" ErrorMessage=" Please enter the IRID."
                    runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvHeight" TargetControlID="rfvHeight"
                    HighlightCssClass="xError" />
                <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="xTextBox" OnClick="btnSearch_Click"
                    ValidationGroup="Search" />
            </td>
        </tr>
    </table>
    <br />
    <asp:GridView ID="gvwOrderHeader" runat="server" AutoGenerateColumns="false" BorderWidth="0px"
        CellPadding="3" CellSpacing="1" CssClass="grid-view" DataKeyNames="shipno,warehouseid"
        OnRowCreated="gvwOrderHeader_RowCreated" OnRowCommand="gvwOrderHeader_RowCommand"
        OnDataBound="gvwOrderHeader_DataBound">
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
            <asp:TemplateField HeaderText="ShipNo">
                <ItemTemplate>
                    <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("shipno") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Code">
                <ItemTemplate>
                    <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("prodcode") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Name">
                <ItemTemplate>
                    <asp:Label ID="lblProdName" runat="server" Text='<%# Eval("prodname") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="IR ID No">
                <ItemTemplate>
                    <asp:Label ID="lblIRID" runat="server" Text='<%# Eval("tco") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="IR Name">
                <ItemTemplate>
                    <asp:Label ID="lblTCOName" runat="server" Text='<%# Eval("TCOName") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order No">
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("ordernum") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Year">
                <ItemTemplate>
                    <asp:Label ID="lblYear" runat="server" Text='<%# Eval("year") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Week">
                <ItemTemplate>
                    <asp:Label ID="lblWeek" runat="server" Text='<%# Eval("week") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Item No">
                <ItemTemplate>
                    <asp:Label ID="lblItemNo" runat="server" Text='<%# Eval("itemno") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Warehouse">
                <ItemTemplate>
                    <asp:Label ID="lblWarehouseName" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Group">
                <ItemTemplate>
                    <asp:Label ID="lblGroup" runat="server" Text='<%# Eval("Group") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status Desc">
                <ItemTemplate>
                    <asp:Label ID="lblStatusDesc" runat="server" Text='<%# Eval("StatusDesc") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <asp:Panel ID="panelButtons" runat="server">
        <br />
        <table cellpadding="3" cellspacing="3" border="0">
            <tr>
                <td>
                    Shipment Status
                </td>
                <td>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="xTextBox">
                        <asp:ListItem Value="">Select Shipment Status</asp:ListItem>
                        <asp:ListItem Value="50">Shipped to TCO </asp:ListItem>
                        <asp:ListItem Value="53">Customer Pick Up </asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvStatus" ValidationGroup="submit" EnableClientScript="true"
                        SetFocusOnError="true" ControlToValidate="ddlStatus" Display="None" ErrorMessage="Please select shipment status."
                        runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvStatus" TargetControlID="rfvStatus"
                        HighlightCssClass="xError" />
                </td>
            </tr>
            <tr>
                <td>
                    Remarks
                </td>
                <td colspan="3">
                    <asp:TextBox ID="txtLineInfo" ReadOnly="false" Text='<%# Bind("LineInfo") %>' Columns="55"
                        Height="50px" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox"
                        runat="server" />
                    <asp:RegularExpressionValidator ValidationGroup="submit" ID="revLineInfo" EnableClientScript="true"
                        SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtLineInfo"
                        Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLineInfo" TargetControlID="revLineInfo"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLineInfo" ValidationGroup="submit" EnableClientScript="true"
                        SetFocusOnError="true" Display="None" ControlToValidate="txtLineInfo" Operator="DataTypeCheck"
                        Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLineInfo" TargetControlID="cvLineInfo"
                        HighlightCssClass="xError" />
                </td>
            </tr>
        </table>
        <br />
        <asp:Button runat="server" ID="btnUpdate" CssClass="xTextBox" ValidationGroup="submit"
            Text="Confirm Update" ToolTip="Updates the shipments to Ship to TCO/Customer Pickup."
            OnClick="btnUpdate_Click" />
    </asp:Panel>

    <script language="javascript" type="text/javascript">

 function CheckAll( checkAllBox )                     
 {                             
 //var frm = document.forms['aspnetForm'];         
 var ChkState=checkAllBox.checked;

 for(i=0;i< theForm.length;i++)                               
 {                                                                
        e=theForm.elements[i];                                 
       if(e.type=='checkbox' && e.name.indexOf('chkCheck') != -1)
           e.checked= ChkState ;     
                           
  }
                                                             
 }  
 
 function CheckChanged()                                
{                                                                
// var frm = document.forms['aspnetForm'];                             
  var boolAllChecked;                                         
  boolAllChecked=true;
                                   
  for(i=0;i< theForm.length;i++)                               
  {                                                               
   e=theForm.elements[i];                                        
  if ( e.type=='checkbox' && e.name.indexOf('chkCheck') != -1 )
     if(e.checked== false)                               
      {                                                            
        boolAllChecked=false;                              
        break;                                                  
    }                                                            
 }                                                                 

     if( boolAllChecked==false) 
      {     
        document.getElementById("chkAll").checked= false ;                                       
      }
     else 
      {                                                       
        document.getElementById("chkAll").checked= true; 
        
      }                                                      
 }
 
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
    </script>

</asp:Content>
