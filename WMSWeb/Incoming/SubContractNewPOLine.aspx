<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="SubContractNewPOLine.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_SubContract_NewPOline" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">PO Line</div>
<br />
<table cellpadding="0" cellspacing="0" border="0" width="100%">
  <tr>
    <td width="70px">
      Finish Product 
    </td>
    <td>
      <asp:DropDownList ID = "ddlProductName"
                      OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged"
                      onchange="flipflop(this.value);" 
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AutoPostBack="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox">
                      <asp:ListItem Value="">Search Products(By Name)</asp:ListItem>
    </asp:DropDownList> 
    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" TargetControlID="ddlProductName" />
    <asp:DropDownList ID = "ddlProductCode" onchange="flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductName\',\'\')', 0)" 
                      DataTextField="ProductID"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox" >
                      <asp:ListItem Value="">Search By Code</asp:ListItem>
    </asp:DropDownList> 
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
    <%--<asp:Button ID="btnSearch" runat="server" Text="Select a product" CausesValidation="false" OnClick="btnSearch_Click" />
    --%>&nbsp;
<asp:UpdatePanel ID="updPanelQty" RenderMode="Inline" runat="server" UpdateMode="Conditional">
  <ContentTemplate>
     Quantity &nbsp; 
     <asp:TextBox ID="txtComboQty" Width="35px" Text="" CssClass="xTextBox"  runat="server" ></asp:TextBox>
        <asp:RegularExpressionValidator ID="revComboQty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtComboQty" Display="None"  ErrorMessage=" Field is greater than 10 characters" runat="server" /> 
         <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevComboQty" TargetControlID="revComboQty" HighlightCssClass="xError" />
         <asp:CompareValidator ID="cvComboQty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtComboQty" Operator="DataTypeCheck"  Type="Integer" ErrorMessage=" Please enter a valid Numerical Value" runat="server" />                             
         <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvComboQty" TargetControlID="cvComboQty"  HighlightCssClass="xError" /> 
         
           <asp:RequiredFieldValidator id="rfvComboQty" runat="server" ErrorMessage="Please Enter Finished good quantity" 
    Display="None" ControlToValidate="txtComboQty" SetFocusOnError="true" EnableClientScript="true">
    </asp:RequiredFieldValidator> <ajaxToolkit:ValidatorCalloutExtender id="vrfvComboQty" runat="server" 
    TargetControlID="rfvComboQty" HighlightCssClass="xError"></ajaxToolkit:ValidatorCalloutExtender>
 <asp:HiddenField ID="hdnQtyMax" Value="0" runat="server"></asp:HiddenField>
   <asp:Button id="btnSave" Text="Add to PO" CausesValidation="true" CssClass="xTextBox" runat="server" ToolTip="Add to PO" OnClick="btnSave_Click" />
   &nbsp;
   <asp:CheckBox ID="chkFinished" Visible="false" runat="server" Checked="true" Text="Only finished goods" />
   <%-- <asp:Button ID="btnSearch"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Search" runat="server" />&nbsp;
   --%>
   <%--<asp:Button ID="btnSearch" OnClientClick="javascript:window.open('../Incoming/ProdSuppliment.aspx','Testing','height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');" Text="Search" runat="server" />
  --%>
  </ContentTemplate>
  <Triggers>
     <asp:AsyncPostBackTrigger ControlID="ddlProductName" />
 </Triggers>
</asp:UpdatePanel> 
  <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>     
    </td>   
  </tr>
  <tr>
   <td colspan="2">&nbsp
   <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
    <ProgressTemplate>
        <img border="0" src="../Images/Global/ProgressIndicator.gif" />
    </ProgressTemplate>
</asp:UpdateProgress></td>
  </tr>
 </table>
 <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
  <ContentTemplate>  
  <asp:Label runat="server" ForeColor = "Red" ID="lblMsg" ></asp:Label>
  <br /><br />
    <table cellpadding="0" visible="false" runat="server" id="tblBOM" cellspacing="0" border="0" width="100%">     
      <tr>
       <td colspan="2">
        <br />
            <asp:GridView ID="gvwInventoryCombo" runat="server"
                      AutoGenerateColumns="False" 
                       BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
                      OnRowCreated="gvwInventoryCombo_RowCreated" 
                      OnRowCommand="gvwInventoryCombo_RowCommand"
                      OnDataBound="gvwInventoryCombo_DataBound" 
                      onrowdatabound="gvwInventoryCombo_RowDataBound" >                      
                      <Columns>
                      <asp:TemplateField>
                          <ItemTemplate>
                                <%--<a href="javascript:expandcollapse('div<%#  Container.DataItemIndex + 1 %>');"> >></a>--%>
                          </ItemTemplate>
                      </asp:TemplateField>
                      <asp:TemplateField  HeaderText="SNo" >
                        <ItemTemplate>
                          <%#  Container.DataItemIndex + 1 %>
                        </ItemTemplate>
                      </asp:TemplateField>  
                      <asp:TemplateField  HeaderText="Component" >
                            <ItemTemplate>
                                <%# Eval("ProductSupplimentByProductID.ProductName").ToString() + " (" + Eval("ProductSupplimentByProductID.ProductID").ToString() + " )"%>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField  HeaderText="Parent" >
                            <ItemTemplate>
                             <%# Eval("ProductSupplimentByAssemblyID.ProductName").ToString() + " (" + Eval("ProductSupplimentByAssemblyID.ProductID").ToString() + " )"%>                              
                            </ItemTemplate>
                        </asp:TemplateField> 
                        <asp:TemplateField  HeaderText="Qty/Final Prod" >
                            <ItemTemplate>
                                <asp:Label ID="lblRootQty" runat="server" Text='<%# Eval("RootQty")%>'></asp:Label>
                            </ItemTemplate>                     
                        </asp:TemplateField>      
                        <asp:TemplateField  HeaderText="Level in BOM" >
                            <ItemTemplate>
                               <%# Eval("Level")%>
                            </ItemTemplate>                     
                        </asp:TemplateField>    
                        <asp:TemplateField  HeaderText="Available Qty" >
                            <ItemTemplate>
                            </ItemTemplate>                     
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                            <tr>
                        <td colspan="100%" align="center">
                        <div id="div<%#  Container.DataItemIndex + 1 %>"  style="display:none;position:relative;left:15px;OVERFLOW: auto;WIDTH:97%">
                            <asp:UpdatePanel ID="updPaneldiv" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Panel Style="margin-left: 20px; margin-right: 20px; padding-top:3px; " ID="pnlOrders" runat="server">
                                    <table border=1>
                                        <tr style="background-color:Gray">
                                            <td>Product to be replaced</td>
                                            <td>Alternative Product</td>
                                            <td>Qty per each</td>
                                            <td>Current Qty</td>
                                            <td>Possible Kittings</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:HiddenField runat="server" ID="hdnAssemblyID" Value='<%# Eval("ProductSupplimentByProductID.ProductSupplimentID") %>' />
                                                <%# Eval("ProductSupplimentByProductID.ProductName").ToString() + " (" + Eval("ProductSupplimentByProductID.ProductID").ToString() + " )"%>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID = "ddlAltProduct"
                                                      DataTextField="DefaultLookUpText"
                                                      DataValueField="ProductID"
                                                      EnableViewState="true"
                                                      runat="server"
                                                      CssClass="xTextBox"
                                                       OnSelectedIndexChanged="ddlAltProduct_OnSelectedIndexChanged"
                                                      AppendDataBoundItems="true" autopostback="true">
                                                      <asp:ListItem Value="">Select Alternative Product</asp:ListItem>
                                                </asp:DropDownList> 
                                                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" 
                                                        TargetControlID="ddlAltProduct" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblQtyPer" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblCurrentQty" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPossibleQty" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    
                                </asp:Panel>
                                </ContentTemplate>
                                </asp:UpdatePanel>
                                </div>
                                </td>
                                </tr>
                                
                            </ItemTemplate>
                        </asp:TemplateField> 
                      </Columns>
                      <EmptyDataTemplate><strong></strong></EmptyDataTemplate>
                  </asp:GridView> 
             <br /> 
       </td>
      </tr>    
    </table>
 </ContentTemplate>
  <Triggers>
     <asp:AsyncPostBackTrigger ControlID="ddlProductName" />
 </Triggers>
</asp:UpdatePanel> 
<script language="javascript" type="text/javascript">
 function flipflop(src)
 {
    //document.getElementById("ctl00_MainContent_txtComboQty").value = "1";
    document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
    document.getElementById("ctl00_MainContent_ddlProductName").value= src;
 }
 
 function CallChildAction(src)
 {
   parent.CallChildAction(src,'Refresh');
   parent.CloseParentModelPopup();
 }
 function expandcollapse(src) {
     var element = document.getElementById(src);
     element.style.display = (element.style.display == "none") ? "block" : "none";
 }
</script>
</asp:Content>
