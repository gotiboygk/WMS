<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="DeliveryOrderConsolidated1.aspx.cs" Inherits="QI.UI.Admin.Outgoing_DeliveryOrderConsolidated1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">    
    <div id="divNonprint">
    <div class="Section">Delivery Order</div>    
      <asp:DropDownList ID = "ddlCourier"
                      DataSourceID="objCourier"
                      DataTextField="Fullname"
                      DataValueField="ID"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                     AppendDataBoundItems="true" >
                      <asp:ListItem Value="">All Couriers</asp:ListItem>
    </asp:DropDownList> 
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender4" runat="server" TargetControlID="ddlCourier" />    
    <asp:ObjectDataSource ID="objCourier" runat="server" 
        SelectMethod="GetCouriers"
        TypeName="QI.BLL.Inventory.Courier">
    </asp:ObjectDataSource>        
        &nbsp; Process No <asp:TextBox ID="txtBatch" CssClass="xTextBox" runat="server"></asp:TextBox>   
        &nbsp;        
<asp:Button ID="btnSearch" CssClass="xTextBox"  OnClick="btnSearch_Click" runat="server" Text="Search" />
<asp:Button ID="Button1" OnClientClick="javascript:return printme();"  ToolTip="Print Invoice"  Width="60" Text="Print" 
  CssClass="xTextBox" runat="server"/>
   
</div><p></p>
<div class="repHeader">
       <table cellpadding="0" cellspacing="0" border="1" width="100%" style="border-collapse:collapse;">
         <tr>
            <td rowspan="3" align="left">
                <div runat="server" id="divquex" >
                            <asp:Image runat="server" ID="imgquex" ImageUrl="../Images/quex.png"  border="0" alt="logo" />
                            </div>                            
            </td>
           <td rowspan="3" style="text-align:center;">
              <h1>DELIVERY ORDER</h1>
            </td>
            <td  style="height:20px;padding-left:3px;">
            <strong  style="padding-left:3px;">Courier</strong> 
            </td>
            <td style="padding-left:3px;">
               <%= ddlCourier.SelectedValue  %>
            </td>
          </tr>
          <tr>
              <td >
               <strong style="padding-left:3px;"> Date : </strong>
              </td>        
              <td style="padding-left:3px;">
                 <%= QI.Globals.GetDate().ToString("d") %>
              </td>
          </tr>
          <tr>
             <td >
              <strong style="padding-left:3px;">D/O :   </strong> </td>
             <td style="padding-left:3px;"> 
                 <asp:Literal ID="ltlInv" runat="server"></asp:Literal>
              </td>
          </tr>          
       </table>
            <p></p>
              <table cellpadding='0' cellspacing='0' width='100%' border='0' style='border-collapse:collapse;'>
                <tr>
                  <td style="width:30%" colspan="2"> <asp:CheckBox Height="30px" runat="server" Text="&nbsp; BOUNDED" ID="chkBounded" /> 
                          <asp:CheckBox Height="30px" runat="server" Text="&nbsp; NON BOUNDED" ID="chkNonBounded" /> </td>
                  <td style="width:40%" align="center"> <asp:TextBox BorderStyle="None" Text="Title Here" style="border:none 0px white; font-size:large; font-weight:bold; text-align:center;" runat="server"  ID="txtTitle1" Width="80%" ></asp:TextBox> </td>
                  <td style="width:30%" colspan="2" align="center"> <asp:CheckBox Height="30px" runat="server" Text="&nbsp;GQ" ID="chkGQ" /> <asp:CheckBox Height="30px" runat="server" Text="&nbsp;NGQ" ID="chkNGQ" /> 
                  &nbsp; <asp:CheckBox Height="30px" runat="server" Text="&nbsp;QShoppe" ID="chkQshoppee" /> </td>
                </tr>               
                <tr>
                 <td colspan="5" >
                   <i><u> Type of Shipment</u></i>
                 </td>
                </tr>
                 <tr>
                  <td colspan="5" style="padding-top:20px" ><asp:CheckBox Height="30px" runat="server" Text="&nbsp; Individual (D2D)" ID="chkInd" /> </td>
                 </tr> 
                 <tr>
                  <td colspan="5" ><asp:CheckBox Height="30px" runat="server" Text="&nbsp; BULK &nbsp; : &nbsp; Stockist  /  Rep Office  /  Agent  (<strong> Please circle </strong>)" ID="chkBulk" />   </td>
                 </tr> 
                 <tr>
                   <td colspan="5">
                    &nbsp;
                   </td>
                 </tr> 
                 <tr>
                  <td colspan="5" >
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Country&nbsp;&nbsp;
                    <asp:TextBox BorderStyle="None" 
                      style="border:none 0px white; border-bottom: solid 1px black; font-size:larger;" 
                      runat="server"  ID="TextBox1" Width="200px" ></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp; Name&nbsp;&nbsp; <asp:TextBox BorderStyle="None" 
                      style="border:none 0px white; border-bottom: solid 1px black; font-size:larger;" 
                      runat="server"  ID="TextBox2" Width="200px" ></asp:TextBox>
                  </td>
                 </tr>
                 
                  <tr>
                  <td colspan="5" style="padding-top:30px; vertical-align:bottom;" >
                    <asp:CheckBox Height="30px" runat="server" Text="&nbsp;Simple" ID="CheckBox1" />&nbsp;&nbsp; <asp:CheckBox Height="30px" runat="server" Text="&nbsp;Display" ID="CheckBox2" /> &nbsp;&nbsp;
                     <asp:CheckBox Height="30px" runat="server" Text="&nbsp;Demo" ID="CheckBox3" /> &nbsp;&nbsp;<asp:CheckBox Height="30px" runat="server" Text="&nbsp;Gift" ID="CheckBox4" /> &nbsp;&nbsp;
                      <asp:CheckBox Height="30px" runat="server" Text="&nbsp;Others &nbsp " ID="CheckBox5" /> <input type='text' style=' font-size:larger;width:200px; border:none 0px white; padding-bottom:5px; border-bottom: solid 1px black;' />
                  </td>
                </tr>
              </table>
                               
            <p></p>
            <table cellpadding='0' cellspacing='0' width='100%' border='1px' style='border-collapse:collapse;'>
                               <tr style="text-align:center;">
                                <td colspan="5"><strong> PRODUCTS</strong></td>
                                
                                <td colspan="4"><strong>PACKING MATERIAL</strong></td>
                               </tr>
                               <tr style='font-weight:bold;text-align:center;height:20px;'>
                                   <td style='width:6%'> No.</td>
                                   <td  style='width:10%'>Product Code</td>
                                   <td style='width:9%'>Custom Lot No</td>
                                   <td style='width:20%'>Description</td>                                   
                                   <td  style='width:8%; border-right-style:solid;'>Qty</td>
                                   <td style='width:9%;text-align:center;' >Custom Lot No</td>
                                   <td  style='width:10%'>Product Code</td>
                                   <td  style='width:20%'>Description</td>                                   
                                   <td  style='width:8%'>Qty</td>
                               </tr>
                               <asp:Repeater ID="rptSub" runat="server"  onitemdatabound="rptSub_ItemDataBound" >
                                 <ItemTemplate>
                                     <tr style="text-align:center" >
                                         <td style="text-align:center"><%# Container.ItemIndex +1 %></td>
                                         <td style="text-align:left">
                                            <%# Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                                         </td>
                                         <td >
                                           <input type='text' style=' font-size:14px;width:200px; border:none 0px white;' />
                                         </td>
                                         <td>
                                            <%# Eval("ProductSupplimentByProductSupplimentID.ProductName")%>
                                         </td>                                       
                                         <td style="text-align:center; ">
                                            <%# Eval("UpdatedBy")%>
                                         </td>                                         
                                         <td >
                                           <input type='text' style='font-size:14px;width:200px; border:none 0px white;' />
                                         </td>
                                         <td style="text-align:left">
                                            <%# Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                                         </td>
                                         <td>
                                            <%# Eval("ProductSupplimentByProductSupplimentID.ProductName")%>
                                         </td>                                       
                                         <td style="text-align:center; ">
                                            <%# Eval("UpdatedBy")%>
                                         </td>                                         
                                       </tr>                               
                                 </ItemTemplate>
                                 <FooterTemplate>
                                   <tr style="text-align:center;">
                                      <td colspan="4" align="right"> Total &nbsp;</td>
                                      <td><strong><asp:Literal ID="ltlTotal" runat="server"></asp:Literal></strong></td>                                      
                                      <td></td>
                                      <td></td>
                                      <td></td>
                                      <td>&nbsp;</td>
                                   </tr>
                                   <tr style="height:20px;">
                                    <td  colspan="2" style="text-align:center;"><u>REMARKS :</u> </td>
                                    <td colspan="7">&nbsp;
                                      TOTAL : <asp:Literal ID="ltlTotal1" runat="server"></asp:Literal>
                                    </td>
                                   </tr>
                                 </FooterTemplate>
                               </asp:Repeater>
                             </table>                               
   <p></p>
   <table cellpadding="0" style="text-align:center;" cellspacing="0" border="0" width="100%">
     <tr>
       <td colspan="2" >&nbsp;</td>
     </tr>
     <tr>
       <td style="text-align:left; width:30%;">
       &nbsp;
           </td>
       <td>
            <table cellpadding="0" style="text-align:center;" cellspacing="0" border="0" width="800">
              <tr style="height:60px;vertical-align:top;">
                <td>
                 ISSUED BY
                </td>
                <td>&nbsp;</td>
                <td>
                 VERIFIED BY
                </td>
                <td>&nbsp;</td>
                <td>
                 RECEIVED BY
                </td>
              </tr>
              <tr style="height:60px;vertical-align:bottom;">
                <td>
                  <hr style="border:0;width:50%" />
                  SIGN & NAME
                </td>
                <td>&nbsp;</td>
                <td>
                  <hr style="border:0;width:50%" />
                  SIGN & NAME
                </td>
                <td>&nbsp;</td>
                <td>
                  <hr style="border:0;width:50%" />
                  SIGN & NAME
                </td>
              </tr>
            </table>    
       </td>
     </tr>
   </table>
                      
   
  </div>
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