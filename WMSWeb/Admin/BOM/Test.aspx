<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Test.aspx.cs" Inherits="QI.UI.Admin.Admin_BOM_Test" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Bill of Material</div>
   <p></p>
       <asp:DropDownList ID="ddlProducts"
                  onchange="flipflop(this.value);" 
                  DataTextField="DefaultLookUpText"
                  DataValueField="ProductSupplimentID"
                  EnableViewState="true" 
                  runat="server" 
                  CssClass="xTextBox"
                  AppendDataBoundItems="true"> 
                  <asp:ListItem Value="">Search By Name</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductIDList" 
                  PromptCssClass="ListSearchExtenderPrompt" 
                  QueryTimeout="2000"
                  runat="server" 
                  TargetControlID="ddlProducts" />
                  
                  <asp:DropDownList ID = "ddlProductCode" onchange="flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProducts\',\'\')', 0)" 
                      DataTextField="ProductID"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox" >
                      <asp:ListItem Value="">Search By Code</asp:ListItem>
    </asp:DropDownList> 
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
    <%--<asp:Button ID="btnSearch"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
--%>
    &nbsp;
                  <asp:RequiredFieldValidator ID="rfvQty" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlProducts" Display="None" ErrorMessage=" Select A Product To Create BOM Structure" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvQty" TargetControlID="rfvQty" HighlightCssClass="xError" />

  <%--<asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>--%>
    <br />
    <br />
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="true" CssClass="xTextBox" runat="server" ToolTip="Add New BOM" OnClick="btnAdd_Click" />
       <asp:Button ID="btnRefresh" style="display:none;" runat="server" CausesValidation="false" CssClass="xTextBox" Text="Refresh" OnClick="btnRefresh_Click" />
        <script language="javascript" type="text/javascript" >
            function RefreshProd() {
                document.getElementById("ctl00_MainContent_btnRefresh").click();
            }
        </script>
 <script language="javascript" type="text/javascript">
 function flipflop(src)
 {
    document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
    document.getElementById("ctl00_MainContent_ddlProducts").value= src;
 }
  
</script>
</asp:Content>