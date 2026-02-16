<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="OutgoingSlipReport.aspx.cs" Inherits="QI.UI.Admin.OrderProcessing_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">Outgoing Slip Report</div><p></p>
 <div id="divNonprint">
     <table cellpadding="4" cellspacing="3" border="0" >
                    <tr>
                      <td> Ship No <asp:TextBox ID="txtShipNo" runat="server" Columns="10" CssClass="xTextBox" /> <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" 
                             SetFocusOnError="true" Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" 
                             Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo" 
                              HighlightCssClass="xError" /> 
                              
                              IRID <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox" ></asp:TextBox>
                              
                                                             
                              
                              From Date <asp:TextBox ID="txtFromDate" runat="server" Text='<%# Bind("OrderDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" /> 
                                     <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> 
                                     <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" /> 
                                     <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
                                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" />
                                      <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                                      <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" />
                                       To Date <asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" />
                                      <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                                      <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" />
                                     <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
                                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate" HighlightCssClass="xError" /> 
                                     <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> 
                                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate" HighlightCssClass="xError" /> 
                                     &nbsp;
                                     <asp:Button id="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
                              runat="server" ToolTip="Search Outgoing slip" onclick="btnGo_Click" />
                              &nbsp;
                              <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="false" CssClass="xTextBox"
                              runat="server" ToolTip="Export The result to Excel" onclick="btnExport_Click" /> 
                              &nbsp;&nbsp;
                              <asp:Button ID="Button1" OnClientClick="return printme();"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp; 
                                                
                       </td>
                    </tr> 
                              
           </table>  
        </div>
           <p></p>
           <asp:GridView ID="gvwOrderHeader" runat="server"  
          AutoGenerateColumns="False"  
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderHeader_RowCreated" 
          OnRowCommand="gvwOrderHeader_RowCommand"
          OnDataBound="gvwOrderHeader_DataBound"  >
           <RowStyle HorizontalAlign="center" />
          <Columns> 
              <asp:TemplateField  HeaderText="SNo" >
              <ItemTemplate>
                 <strong>
                    <%# Container.DataItemIndex +1 %>                
                  </strong>                         
              </ItemTemplate>
            </asp:TemplateField>                  
             <asp:TemplateField  HeaderText="Tran No" SortExpression="OrderNo" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="OrderNo" SortExpression="OrderNo" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("QNDBOrderNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Order Date" SortExpression="OrderDate" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>   
             <asp:TemplateField  HeaderText="ShipNo" SortExpression="ShipNo"><ItemTemplate>
                 <%#Eval("ShipNo")%>                                                            
            </ItemTemplate>
            </asp:TemplateField>         
            <asp:TemplateField  HeaderText="IRID" SortExpression="CustomerReference" >         
            <ItemStyle HorizontalAlign="Left" />
                <ItemTemplate>
                    <asp:Label ID="lblCustomerReference" Text='<%# Eval("CustomerReference") %>' runat="server" ></asp:Label>
                </ItemTemplate>                
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="OISNO" SortExpression="ShipNo"><ItemTemplate>
                 <%#Eval("BatchNo")%>                                                            
            </ItemTemplate>
            </asp:TemplateField>                   
            <asp:TemplateField  HeaderText="Ship No" >
           <ItemStyle HorizontalAlign="left" />
               <ItemTemplate>
                   <%#Eval("ShipNO")%>
               </ItemTemplate>
            </asp:TemplateField>  
            
           <asp:TemplateField  HeaderText="Product Nmae" >
           <ItemStyle HorizontalAlign="left" />
               <ItemTemplate>
                   <%#Eval("ProdName")%>
               </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product Code" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("ProductID")%>
                </ItemTemplate>              
            </asp:TemplateField>  
             <asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" >
               <ItemTemplate>
                  <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server" ></asp:Label> 
               </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("Status")%>
                </ItemTemplate>              
            </asp:TemplateField>  
            <asp:TemplateField  HeaderText="User" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("FullName")%>
                </ItemTemplate>              
            </asp:TemplateField>       
          </Columns>
           <EmptyDataTemplate>
            <strong>Not Found.</strong>
            </EmptyDataTemplate>   
      </asp:GridView>  
      
         <script language="javascript">
		 function AddTHEAD(){
		     var table = document.getElementById("ctl00_MainContent_gvwOrderLine"); 
		     if(table != null)  {
		         var head = document.createElement("THEAD");
		         head.style.display = "table-header-group";
		         head.appendChild(table.rows[0]);
		         table.insertBefore(head, table.childNodes[0]); 
		       }
		    }
		    
		    window.onload = function() { AddTHEAD()};
		</script>
		
		  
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

