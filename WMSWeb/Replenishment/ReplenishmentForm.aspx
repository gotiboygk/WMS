<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReplenishmentForm.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_UnpackShipment" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Replenishment Form</div>
 <p></p>
 <table cellpadding="0" cellspacing="0" border="0" width="100%">     
   <tr>
     <td>
         &nbsp;</td>
   </tr>
   <tr>
     <td style="background-color:silver; font-size:large;font-weight:bold; text-align:center;border:solid 0.5pt black;">
         REPLENISHMENT FORM
     </td>
   </tr>
   <tr>
     <td style="height:30px;">&nbsp;</td>
   </tr>
   <tr>
     <td>
        <table cellpadding="3" cellspacing="3" border="0" width="100%">
          <tr>
            <td style="width:15%">
                REQUESTED DATE
            </td>            
            <td style="width:35%">
               <%= QI.Globals.GetDate().ToString("d") %>
            </td>
            <td style="width:20%" >
                FROM WAREHOUSE/ REP OFFICE/ STOCKIEST <span class="compulsary">*</span>
            </td>
            <td style="width:30%">
                <asp:DropDownList ID="ddlWarehouses"
                  DataSourceID="objWarehouseSupplimentList"
                  DataTextField="DefaultLookUpText"
                  DataValueField="WarehouseSupplID"
                  EnableViewState="true" 
                  runat="server" 
                  CssClass="xTextBox"
                  TabIndex="0"                    
                  AppendDataBoundItems="true" > 
                  <asp:ListItem Value="">Select Warehouse</asp:ListItem>
                 </asp:DropDownList> 
                 <asp:RequiredFieldValidator ID="rfvWarehouse" EnableClientScript="true" SetFocusOnError="true" 
                  ControlToValidate="ddlWarehouses" Display="None"  ErrorMessage=" Please Select Receiving party/Warehouse" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouse"  TargetControlID="rfvWarehouse" 
                   HighlightCssClass="xError" /> 
                   <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplimentIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlWarehouses" /> 
          
          <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
            SelectMethod="GetWarehouseSuppliments"
            TypeName="QI.BLL.WMS.WarehouseSuppliment">
            </asp:ObjectDataSource>
            
              <asp:Literal ID="ltlOrderNo" runat="server"></asp:Literal>
            </td>
          </tr>
          <tr>
            <td >
                REQUESTED BY
            </td>            
            <td>
                <asp:Literal ID="ltlReqName" runat="server"></asp:Literal>
            </td>           
            <td >
               
            </td>
            <td >
               <asp:Literal ID="ltlRepOff" runat="server"></asp:Literal>
            </td>
          </tr>
          <tr>
            <td >
              
            </td>            
            <td >
                 <asp:Literal ID="ltlCountry" runat="server"></asp:Literal>
            </td>
            <td >
                 
            </td>
            <td>
               <asp:Literal ID="ltlStockiest" runat="server"></asp:Literal>
            </td>
          </tr>
        </table>
     </td>
   </tr>
   <tr>
     <td style="height:20px; border-bottom: solid 1pt black;" >&nbsp;</td>
   </tr>
    <tr>
     <td style="height:20px;" >&nbsp;</td>
   </tr>
   <tr>
    <td >
        <table cellpadding="0" cellspacing="0" border="0" width="100%">
          <tr>
            <td>
               <asp:Repeater ID="rptStockLevel" runat="server" >              
                  <HeaderTemplate>
                    <table width="700px" border="1" cellpadding="0" cellspacing="0"  style="border-collapse:collapse;">
                     <tr>
                        <td width="10%" style="text-align:center"><input id="chkAll"  onclick="CheckAll(this);" type="checkbox" /></td>
                        <td width="30%" style="text-decoration:underline">&nbsp;Product:</td>
                        <td width="15%"  style="text-align:right;text-decoration:underline">Alert Level:</td>
                        <td width="15%"  style="text-align:right;text-decoration:underline">Current Stock:</td>
                        <td width="15%"  style="text-align:right;text-decoration:underline">Reserved Stock:</td>
                        <td width="15%"  style="text-align:right;text-decoration:underline">Requested Stock:</td>
                      </tr>
                 </HeaderTemplate>
                 <ItemTemplate>
                      <tr>
                        <td style="text-align:center;" >  <asp:CheckBox  onclick="CheckChanged();" ID="chkCheck" runat="server" />   </td>
                        <td nowrap="nowrap" style="text-align:left; padding:2px 2px 2px 2px;" >
                         <asp:HiddenField ID="hdnProduct" Value='<%#  Eval("ProductSupplimentByProductID.ProductSupplimentID")%>' runat="server" />
                        <%# Eval("ProductSupplimentByProductID.DefaultLookUpText").ToString() + " (" + Eval("ProductSupplimentByProductID.ProductID").ToString() + ")" %> </td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" ><%# Eval("QtyLevel")%></td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" ><%# Eval("AlertTypeID")%></td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" ><%# Eval("UpdatedBy")%></td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                            <asp:TextBox ID="txtComboQty" Width="100%" Text=""  style="border:none;text-align:right;"  runat="server" ></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revComboQty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtComboQty" Display="None"  ErrorMessage=" Field is greater than 10 characters" runat="server" /> 
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevComboQty" TargetControlID="revComboQty" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvComboQty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtComboQty" Operator="DataTypeCheck"  Type="Integer" ErrorMessage=" Please enter a valid Numerical Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvComboQty" TargetControlID="cvComboQty"  HighlightCssClass="xError" />          
                        </td>
                      </tr>  
                  </ItemTemplate>
                  <FooterTemplate>
                  </table>
                  </FooterTemplate>
                </asp:Repeater>
            </td>
            <td style="vertical-align:middle;text-align:center;width:25%">
                 <table cellpadding="4" cellspacing="4" border="0" width="100%">
                   <tr>
                     <td style="text-align:left">
                         Endorsed By :
                     </td>
                     <td style="width:50%"> 
                         &nbsp;
                     </td>
                   </tr>
                   <tr>
                     <td style="text-align:left">
                         Date :
                     </td>
                     <td>
                     </td>
                   </tr>
                 </table>
            </td>
          </tr>
    </table>
    </td>
   </tr>
    <tr>
     <td style="height:20px; border-bottom: solid 1pt black;" >&nbsp;</td>
   </tr>
   <tr>
     <td >
         &nbsp;
     </td>
   </tr>
   <tr>
     <td style="text-align:center" >
       <table cellpadding="0" cellspacing="0" border="0" width="100%">
         <tr>
           <td>Approved By :</td>
           <td>Approved By :</td>
           <td>Approved By :</td>
         </tr>
         <tr>
           <td style="height:40px;" >&nbsp;</td>
           <td>&nbsp;</td>
           <td>&nbsp;</td>
         </tr>
         <tr>
           <td>Customer Service </td>
           <td>Assistant Operational Manager</td>
           <td>Operational Manager</td>
         </tr>
         <tr>
           <td>Date :</td>
           <td>Date :</td>
           <td>Date :</td>
         </tr>
       </table>
     </td>
   </tr>
    <tr>
     <td style="height:20px; border-bottom: solid 1pt black;" >&nbsp;</td>
   </tr>
    <tr>
     <td >
         &nbsp;
     </td>
   </tr>
 </table>
 <div>
   <br />
    
   <asp:Button runat="server" ID="btnSendReq" Text="Send Replenishment" 
         CssClass="xTextBox" onclick="btnSendReq_Click" />
     &nbsp;
   
 </div> 
 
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
 
 </script>
 
</asp:Content>