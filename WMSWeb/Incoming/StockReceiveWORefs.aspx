<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="StockReceiveWORefs.aspx.cs" Inherits="QI.UI.Admin.StockReceiveWORefs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
  <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
<div class="Section">Stock Receive W/O Refs</div>
      <asp:DropDownList ID = "ddlProducts"
                              onchange="flipflop(this.value);"
                              DataTextField="DefaultLookUpText"
                              DataValueField="ProductSupplimentID"
                              EnableViewState="true"
                              runat="server"
                              CssClass="xTextBox"
                              AppendDataBoundItems="true" >
                              <asp:ListItem Value="">All Products(By Name)</asp:ListItem>
            </asp:DropDownList> 
            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProducts" />
             <asp:DropDownList ID = "ddlProductCode"
                          DataTextField="ProductID"
                          DataValueField="ProductSupplimentID"
                          onchange="javascript:flipflop(this.value);" 
                          EnableViewState="true"
                          runat="server"
                          CssClass="xTextBox"
                          AppendDataBoundItems="true" >
                          <asp:ListItem Value="">All Product(By Code)</asp:ListItem>
        </asp:DropDownList> 
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlProductCode" /> 
        <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
        SelectMethod="GetProductSuppliments"
        TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource> 
        
      <asp:RequiredFieldValidator ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true" 
        ControlToValidate="ddlProducts" Display="None"
         ErrorMessage=" Please select the Product" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" 
        TargetControlID="rfvProduct" HighlightCssClass="xError" /> 
         
     
    <table cellpadding="4" cellspacing="4" border="0" >
     <tr>
       <td>
       Remarks 
       </td>
       <td>
            <asp:TextBox id="txtDocumentReference" ReadOnly="false" Columns="50" Rows="2" Height="50px" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/> 
            <asp:RegularExpressionValidator ID="revDocumentReference" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,300}$" ControlToValidate="txtDocumentReference" Display="None" ErrorMessage=" Field is greater than 300 characters" runat="server" /> 
            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDocumentReference" TargetControlID="revDocumentReference" HighlightCssClass="xError" /> 
            <asp:CompareValidator ID="cvDocumentReference" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDocumentReference"  Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" /> 
            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDocumentReference" TargetControlID="cvDocumentReference" HighlightCssClass="xError" />       
       </td>
     </tr>
      <tr>
         <td>
         Storage Type 
         </td>
        <td>
           <asp:UpdatePanel ID="updPanelLoc" RenderMode="Inline" runat="server" UpdateMode="Conditional">
              <ContentTemplate>
                <div>
                <asp:DropDownList ID = "ddlStorageType"
                                          DataSourceID="objStorageTypeList"
                                          DataTextField="DefaultLookUpText"
                                          DataValueField="StorageTypeID"
                                          AutoPostBack="True"
                                          EnableViewState="true"
                                          runat="server"
                                          CssClass="xTextBox"
                                          OnSelectedIndexChanged="ddlStorageType_SelectedIndexChanged"
                                          AppendDataBoundItems="true" >
                                          <asp:ListItem Value="">Select Here</asp:ListItem>
                            </asp:DropDownList> &nbsp;&nbsp; 
                            
                            <asp:RequiredFieldValidator ID="rfvStorageType" EnableClientScript="true" SetFocusOnError="true" 
        ControlToValidate="ddlStorageType" Display="None"
         ErrorMessage=" Please select the Storage Type" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvStorageType" 
        TargetControlID="rfvStorageType" HighlightCssClass="xError" /> 
        
                            <asp:DropDownList ID = "ddlLocation" Visible="false"
                                          DataTextField="DefaultLookUpTextWithSpace"
                                          DataValueField="LocationID"
                                          AutoPostBack="False"
                                          EnableViewState="true"
                                          runat="server"
                                          CssClass="xTextBox"
                                          AppendDataBoundItems="true" >
                                          <asp:ListItem Value="">Auto Location</asp:ListItem>
                        </asp:DropDownList> 
               </div>
              </ContentTemplate>
            </asp:UpdatePanel>    
        </td>        
      </tr>
      <tr>
       <td>
       Stock Type 
       </td>
        <td>
          <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
        <asp:DropDownList runat="server" ID="ddlStockType" 
                      DataSourceID="objStockTypeList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="StockTypeId"
                      AutoPostBack="True"
                      EnableViewState="true"
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"
        OnSelectedIndexChanged="ddlStockType_SelectedIndexChanged">
        <asp:ListItem Value="">Select Here</asp:ListItem>
        </asp:DropDownList>
        
        <asp:RequiredFieldValidator ID="rfvStockType" EnableClientScript="true" SetFocusOnError="true" 
        ControlToValidate="ddlStockType" Display="None"
         ErrorMessage=" Please select the Stock Type" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvStockType" 
        TargetControlID="rfvStockType" HighlightCssClass="xError" />
        <br />
        <asp:DropDownList ID="ddlSubStockType" Visible="false"
                      DataTextField="DefaultLookUpText"
                      DataValueField="StockTypeId"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox">
        </asp:DropDownList>
      </ContentTemplate>
     </asp:UpdatePanel>
        </td>
      </tr>
      <tr>
        <td>
          Expiry Date
        </td>
        <td>
              <asp:TextBox ID="txtExpiryDate" runat="server" Columns="10" CssClass="xTextBox" /> 
                 <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                 <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" 
                 CssClass="MyCalendar" runat="server" TargetControlID="txtExpiryDate" PopupButtonID="imgOrderDate" /> 
                 <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" 
                 ValidationExpression=".{1,20}$" ControlToValidate="txtExpiryDate" Display="None" 
                 ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
                 <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" 
                 HighlightCssClass="xError" /> 
                 <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" 
                 ControlToValidate="txtExpiryDate" Operator="DataTypeCheck" Type="Date"
                  ErrorMessage=" Please enter a valid Date datatype" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" 
                  HighlightCssClass="xError" />
        </td>
      </tr>
      <tr>
        <td>
          Batch No
        </td>
        <td>
           <asp:TextBox ID="txtBatchNo"  MaxLength="30" Width="60px"  CssClass="xTextBox" runat="server"></asp:TextBox>
        </td>
      </tr>
      <tr>
        <td>
          Lot No
        </td>
        <td>
          <asp:TextBox ID="txtLotNo"  MaxLength="30" Width="60px"  CssClass="xTextBox" runat="server"></asp:TextBox>
        </td>
      </tr>
      <tr>
        <td>
          Custom Description
        </td>
        <td>
          <asp:TextBox ID="txtExternal"  MaxLength="30" Width="60px"  CssClass="xTextBox" runat="server"></asp:TextBox>
        </td>
      </tr>
      <tr>
        <td>Stock In Quantity:</td>
        <td><asp:TextBox ID="txtQty" runat="server" CssClass="xTextBox"></asp:TextBox></td>
        <asp:RegularExpressionValidator ID="revtxtQty" EnableClientScript="true" SetFocusOnError="true" 
                 ValidationExpression=".{1,13}$" ControlToValidate="txtQty" Display="None" 
                 ErrorMessage=" Field is greater than 13 characters" runat="server" /> 
                 <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcerevtxtQty" TargetControlID="revtxtQty" 
                 HighlightCssClass="xError" /> 
                 <asp:CompareValidator ID="cvtxtQty" EnableClientScript="true" SetFocusOnError="true" Display="None" 
                 ControlToValidate="txtQty" Operator="DataTypeCheck" Type="Integer"
                  ErrorMessage=" Please enter a valid integer datatype" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcecvtxtQty" TargetControlID="cvtxtQty" 
                  HighlightCssClass="xError" />
                  
                  <asp:CompareValidator ID="cvAboveZero" EnableClientScript="true" 
  SetFocusOnError="true" Display="None" ControlToValidate="txtQty" Operator="GreaterThanEqual" 
  Type="Integer" ErrorMessage="Please enter at least 1 unit." runat="server" valuetocompare="1" />
   <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAboveZero" TargetControlID="cvAboveZero" HighlightCssClass="xError" />   
         
           <asp:RequiredFieldValidator id="rfvQty" runat="server" ErrorMessage="Please enter quantity" 
    Display="None" ControlToValidate="txtQty" SetFocusOnError="true" EnableClientScript="true">
    </asp:RequiredFieldValidator> <ajaxToolkit:ValidatorCalloutExtender id="vrfvQty" runat="server" 
    TargetControlID="rfvQty" HighlightCssClass="xError"></ajaxToolkit:ValidatorCalloutExtender>
      </tr>
    </table>
     
    
      <br />
      <br />
        <asp:ObjectDataSource ID="objStorageTypeList" runat="server" 
        SelectMethod="GetStorageTypes"
        TypeName="QI.BLL.WMS.StorageType"></asp:ObjectDataSource>
        
            <asp:ObjectDataSource ID="objStockTypeList" runat="server" 
    SelectMethod="GetStockTypes"
    TypeName="QI.BLL.WMS.StockType"></asp:ObjectDataSource> 
    
    
       <asp:Button Visible="true" id="btnConfirm" OnClientClick="this.style.display ='none'; if (!Page_ClientValidate('')) { this.style.display ='inline'; return false;} if (!confirm('Do you want to stock receive without references?')) { this.style.display ='inline'; return false;}" Text="Confirm Receive" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Confirm the stock receive without references" onclick="btnConfirm_Click" />
      
      <script language="javascript" type="text/javascript">
         function flipflop(src)
         {
            document.getElementById("ctl00_MainContent_ddlProducts").value= src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
        }
        
     </script>
   </asp:Content>