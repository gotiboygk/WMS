<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="CompleteQCcheck.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_Complete_QC" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Complete QC check</div>
   
   <p></p>
   <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
          AutoGenerateColumns="False" DataSourceID="objOrderLine" 
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderLine_RowCreated" 
          OnRowCommand="gvwOrderLine_RowCommand"
          OnDataBound="gvwOrderLine_DataBound">
          <Columns>
             <asp:TemplateField >
               <HeaderTemplate>
                  <input id="chkAll"  onclick="CheckAll(this);" type="checkbox" />
               </HeaderTemplate>
               <ItemStyle HorizontalAlign="Center" />
                <ItemTemplate>
                    <asp:CheckBox  onclick="CheckChanged();" ID="chkCheck" runat="server" />                    
                </ItemTemplate>
             </asp:TemplateField>  
<asp:TemplateField  HeaderText="Product" SortExpression="ProductSupplimentID"><ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" ><ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Sub Product" SortExpression="SubProductSupplimentID"><ItemTemplate>
                    <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Subproduct Qty" SortExpression="Quantity" ><ItemTemplate>
                    <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="UOM" SortExpression="SUOM"><ItemTemplate>
                    <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Status" SortExpression="Status" >
<ItemTemplate>
   <asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server" ></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField  HeaderText="QC Note" >
<ItemTemplate>
   <asp:TextBox id="txtLineInfo" ReadOnly="false" Text='<%# Bind("LineInfo") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revLineInfo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtLineInfo" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLineInfo" TargetControlID="revLineInfo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLineInfo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLineInfo" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLineInfo" TargetControlID="cvLineInfo" HighlightCssClass="xError" />
 </ItemTemplate>
 </asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>No Goods Under QC to show.</strong>
</EmptyDataTemplate>
</asp:GridView> 

<br />

<div id="divNonprint">
  <asp:Button ID="btnPrint" OnClientClick="javascript:parent.GetParentModelPopup1('QC Checklist','<iframe src=\'Incoming/PrintQCchecklist.aspx\' width=\'900px\' height=\'500px\' title=\'Print QC Checklist\' ></iframe>'); return false;"  ToolTip="Print QC Checklist"  Text="Print QC checklist" CssClass="xTextBox" runat="server"/>&nbsp; 
 <asp:Button ID="btnCompleteQC"  ToolTip="Complete QC Check"  Text="Complete QC" CssClass="xTextBox" runat="server" onclick="btnComplete_Click" />
</div>



<asp:ObjectDataSource ID="objOrderLine" runat="server" 
        SelectMethod="GetOrderLines"
        SelectCountMethod="GetOrderLinesCount"  
        TypeName="QI.BLL.WMS.OrderLine" >
       <SelectParameters>
         <asp:Parameter Name="status" Type="String" DefaultValue="UnderQC" />
         <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />          
     </SelectParameters>   
    </asp:ObjectDataSource>
 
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