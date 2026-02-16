<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="SplitSubContractOrder.aspx.cs" Inherits="QI.UI.Admin.Admin_split_subcontract_order" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Split Orderlines</div>
  <p> </p>
  
   <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID,OrderHeaderID" 
          AutoGenerateColumns="False" EnableViewState ="true"
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderLine_RowCreated" 
          OnRowCommand="gvwOrderLine_RowCommand"
          OnDataBound="gvwOrderLine_DataBound"          
          OnRowDataBound="gvwOrderLine_RowDataBound" >
          <Columns>         
   <asp:TemplateField  HeaderText="Trans ID" ><ItemTemplate>
                    <%#Eval("OrderHeaderByOrderHeaderID.OrderNo")%>
</ItemTemplate>
</asp:TemplateField> 
 <asp:TemplateField  HeaderText="LMID" >
 <ItemTemplate>
     <%# String.Format("{0:000000000000}", Convert.ToInt32(Eval("OrderLineID")))%>  
</ItemTemplate>
</asp:TemplateField> 
     <asp:TemplateField  HeaderText="Product" ><ItemTemplate>
     <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');" >
       <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
     </a> 
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" ><ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Sub Product" SortExpression="SubProductSupplimentID"><ItemTemplate>
    <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');" >
       <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
   </a>   
    <asp:Label Visible="false" ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server" ></asp:Label>      
</ItemTemplate>
</asp:TemplateField>

<asp:TemplateField  HeaderText="Status" SortExpression="Status" >
<ItemTemplate>
   <asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server" ></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField  HeaderText="Subproduct Qty" SortExpression="Quantity" ><ItemTemplate>
                     
</ItemTemplate>
</asp:TemplateField> 
<asp:TemplateField  HeaderText="Qty to Split"  >
<ItemTemplate>
 <asp:HiddenField ID="hdnQty" Value='<%# String.Format("{0}", Convert.ToInt32(Eval("SubQuantity")) - 1) %>' runat="server" />
    <asp:HiddenField ID="hdnUOMCount" Value='<%# Eval("ProductSupplimentBySubProductSupplimentID.ProductUOMList.Count") %>' runat="server" />
    <asp:HiddenField ID="hdnReceiveQty" Value="0" runat="server" />
  <table cellpadding="0" cellspacing="0" border="0" width="100%">       
     <asp:Repeater ID="rptUOM" runat="server" >
       <ItemTemplate>
           <tr>
              <td>
                 <%# Eval("DefaultLookUpText")%> (<%# Eval("UpdatedBy") %>)
              </td>
              <td align="right">
                 <asp:TextBox id="txtQuantity" onblur="calculate(this.id);" ReadOnly="false" Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>  
                  <asp:HiddenField ID="hdnFactor" Value='<%# Eval("UpdatedBy") %>' runat="server" />
              </td>
            </tr>      
       </ItemTemplate>
     </asp:Repeater>
 </table>  
</ItemTemplate>
</asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>No Received Goods to show.</strong>
</EmptyDataTemplate>
</asp:GridView> 
<br />

<asp:Button ID="btnGenerate"  ToolTip="Proceed to QC"  Text="Split the Order" CssClass="xTextBox" runat="server" onclick="btnGenerate_Click" />

<script language="javascript" type="text/javascript" >
  function calculate(src)
      {
      
      var tempCntlSrc = src.split("rptUOM");
      var count = document.getElementById(tempCntlSrc[0] + "hdnUOMCount").value;
      var pendingQty = document.getElementById(tempCntlSrc[0] + "hdnQty").value;
      
      
         var eventRaiser =1;         
         var Qty = 0;
         var factor =1;
         var factor1 =1;
         var factor2 =1;
         var factor3 =1;
         
         for(var k=0; k<parseInt(count); k++)
         {
           if(src == tempCntlSrc[0] + "rptUOM_ctl0" + k + "_txtQuantity")
            {
              eventRaiser = k;
              Qty = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl0" + k + "_txtQuantity").value;
              k = parseInt(count);
            }
         }
         
                 
           if(isNaN(Qty))
         {
           document.getElementById(src).value="0";
           calculate(src);
           //document.getElementById(src).focus();
         } 
         else if(Qty=="")
         {
           document.getElementById(src).value="0";
           calculate(src);
           //document.getElementById(src).focus();
         }                
         else
         {
            if(Qty=="")
             Qty =0;
           document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value =0;
           if(parseInt(count) == 1)
             {
              if(parseInt(pendingQty)<parseInt(Qty))
              {                 
                 alert("You can not split more than " + pendingQty + " Unit/s.");
                 document.getElementById(src).focus();
              }
              else
              {
                document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
              }
                 //factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;          
             }
                        
             if(parseInt(count) == 2)
             {         
               factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
               factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value; 
               
               var qty1 =0;
               var qty2 =0;
               var qty3 =0;
               var qty4 =0;
               
               if(parseInt(eventRaiser)==0)
               {
                  if(parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = pendingQty;
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(factor1) * parseInt(pendingQty);
                    alert("You can not split more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();
                    
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(factor1) *  parseInt(Qty);
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(factor1) *  parseInt(Qty);
                  }
               }
               else
               {
                  if(parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor1));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = pendingQty;
                    alert("You can not split more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/parseInt(factor1));;
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                  }
               }                                               
             }
            
             if(parseInt(count) == 3)
             {
                factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;           
                factor2 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_hdnFactor").value;
                
                if(parseInt(eventRaiser)==0)
                {
                  if(parseInt(factor2) * parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                    alert("You can not split more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();
                    
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                  }
               }
               else if(parseInt(eventRaiser)==1)
               {
                  if(parseInt(factor2) * parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                    alert("You can not split more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();                    
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/parseInt(factor1));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor2));
                  }
               }
               else
               {
                  if(parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                    alert("You can not split more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();
                    
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/(parseInt(factor1) * parseInt(factor2)));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty)/parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                  }
               }
               
              }
             
             if(parseInt(count) == 4)
             {
                factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;           
                factor2 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_hdnFactor").value;
                factor3 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_hdnFactor").value;
                
                    if(parseInt(eventRaiser)==0)
                    {
                      if(parseInt(factor3) * parseInt(factor2) * parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty))
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)* parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                        alert("You can not split more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();                        
                      }
                      else
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2) *  parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2) *  parseInt(factor3));
                      }
                   }
                   else if(parseInt(eventRaiser)==1)
                    {
                      if( parseInt(factor3) * parseInt(factor2) * parseInt(Qty) > parseInt(pendingQty))
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)* parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                        alert("You can not split more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();
                      }
                      else
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/parseInt(factor1));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2) * parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor2) *  parseInt(factor3));
                      }
                   }
                   else if(parseInt(eventRaiser)==2)
                    {
                      if( parseInt(factor3)* parseInt(Qty) > parseInt(pendingQty))
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)* parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                        alert("You can not split more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();
                        
                      }
                      else
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty)/ parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor3));
                      }
                   }
                   else
                   {
                      if(parseInt(Qty) > parseInt(pendingQty))
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)* parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                        alert("You can not split more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();
                        
                      }
                      else
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/(parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                      }
                   }
             }    
            
         }
         
                
      } 
</script>

</asp:Content>