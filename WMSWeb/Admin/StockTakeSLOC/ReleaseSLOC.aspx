<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReleaseSLOC.aspx.cs" Inherits="Admin_StockTakeSLOC_ReleaseSLOC" 
    EnableEventValidation="false" ValidateRequest ="false"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Warehouse/Users</div>
   
    <div id="divNonprint">
    <p>
    </p>
    <script language="javascript" type="text/javascript">
        function CheckAll(checkAllBox) {
            //var frm = document.forms['aspnetForm'];         
            var ChkState = checkAllBox.checked;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    e.checked = ChkState;
            }
        }

        function CheckChanged() 
        {
            // var frm = document.forms['aspnetForm'];                             
            var boolAllChecked;
            boolAllChecked = true;

            for (i = 0; i < theForm.length; i++) 
            {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    if (e.checked == false) 
                    {
                        boolAllChecked = false;
                        break; Confirm
                    }
            }

            if (boolAllChecked == false) 
            {
                document.getElementById("chkAll").checked = false;
            }
            else 
            {
                document.getElementById("chkAll").checked = true;

            }
        }

        function Confirm() {

            var boolAllChecked;
            boolAllChecked = true;

//            for (i = 0; i < theForm.length; i++) {
//                e = theForm.elements[i];
//                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
//                    if (e.checked == false) {
//                    boolAllChecked = false;
//                    break;
//                }
//                else {
                    var confirm_value = document.createElement("INPUT");
                    confirm_value.type = "hidden";
                    confirm_value.name = "confirm_value";
                    
                    
                    if (confirm("Confirm to Release?")) 
                    {
                        confirm_value.value = "Yes";
//                        document.forms[0].appendChild(confirm_value);
                    } 
                    else 
                    {
                        confirm_value.value = "No";
                    }
                    document.forms[0].appendChild(confirm_value);
//                }
//            }            
        }   

        

                       
            
//            var confirm_value = document.createElement("INPUT");
//            confirm_value.type = "hidden";
//            confirm_value.name = "confirm_value";
//            if (confirm("Do you want to release?")) {
//                confirm_value.value = "Yes";
//            } else {
//                confirm_value.value = "No";
//            }
//            document.forms[0].appendChild(confirm_value);
//        }

        
    </script>
    
    <%# Eval("Warehouse") %>
    </div>
    
    <table id="tblHide" cellpadding="3" cellspacing="3" border="0" width="100%">            
        <tr>
            <td colspan="2" style="height: 25px">
                <hr />
            </td>
        </tr>
        <tr>
             <td style="width: 174px">
                 <asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal>
             </td>
            <td>                     
                  <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" 
                        AutoPostBack="True" 
                        onselectedindexchanged="ddlItemsPerPage_SelectedIndexChanged" >
                   <asp:ListItem Value="30" Selected="True">30</asp:ListItem>
                   <asp:ListItem Value="50">50</asp:ListItem>
                   <asp:ListItem Value="100">100</asp:ListItem>
                  </asp:DropDownList>               
            </td>   
        
        </tr>
        <tr>
             <td style="width: 174px">
                 <asp:Literal runat="server" ID="lblTypeOfWarehouse">Type of Warehouse</asp:Literal>
             </td>
            <td>                     
                  <asp:DropDownList ID="ddlTypeOfWarehouse" runat="server" CssClass="xTextBox" AutoPostBack="True"
                            onselectedindexchanged="ddlTypeOfWarehouse_SelectedIndexChanged" >        
                       <asp:ListItem Value="A" Selected="True">All</asp:ListItem>
                       <asp:ListItem Value="R">Rep Office</asp:ListItem>
                       <asp:ListItem Value="S">Stockist</asp:ListItem>   
                       <asp:ListItem Value="O">Agent</asp:ListItem>
                  </asp:DropDownList>
            </td>   
        
        </tr>
        <tr>
            <td style="width: 174px">
                <asp:Literal runat="server" ID="lblWarehouse">Warehouse</asp:Literal>
            </td>
            <td>                     
                 <asp:DropDownList ID = "ddlAllActiveWarehouse" runat="server" CssClass="xTextBox">
                </asp:DropDownList>   
            </td>                
        </tr> 
            
        <tr>
            <td style="width: 174px">
                <asp:Literal runat="server" ID="lblUser">User</asp:Literal>
            </td>  
            <td>
                <asp:DropDownList ID = "ddlAllInactiveUsers" runat="server" CssClass="xTextBox">
                </asp:DropDownList>        
            </td>      
        </tr>
       
        
          
         <tr>
            <td colspan="2">
                <hr />
            </td>
        </tr>                
        
    </table>
    
    <table>
    <tr>
        <td>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search Warehouse & Users to Release"
                    OnClick="btnSearch_Click" />
                
        </td>
        <td>
            <asp:Button ID="btnExportThisPage" runat="server" Text="Export This Page" CausesValidation="false"
                    CssClass="xTextBox" ToolTip="Export to Excel" OnClick="btnExport_Click" />
        </td>
        <td>
            <asp:Button ID="btnExportAll" runat="server" Text="Export All" CausesValidation="false"
                    CssClass="xTextBox" ToolTip="Export All" OnClick="btnExportAll_Click" />
        </td>
    </tr>
    </table>

     <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <br />
            <br />
            <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <asp:Label ID="lblTotalRecords" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvwSLOCUsers" OnSorting="gvwSLOCUsers_Sorting" runat="server" AllowPaging="True"
                 AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 CssClass="grid-view" OnDataBound="gvwSLOCUsers_DataBound" 
                 OnRowCommand="gvwSLOCUsers_RowCommand" 
                 OnRowCreated="gvwSLOCUsers_RowCreated"
                 OnPageIndexChanging="gvwSLOCUsers_PageIndexChanging" AutoPostBack="True" 
                 OnOnPageSizeChanged="gvwSLOCUsers_PageSizeChange" >
                 <RowStyle HorizontalAlign="center" />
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
                      <asp:TemplateField HeaderText="No">
                         <ItemTemplate>
                             <%# Eval("NO") %>
                         </ItemTemplate>  
                     </asp:TemplateField>
                    <asp:TemplateField HeaderText="Warehouse" SortExpression="Warehouse">
                         <ItemTemplate>
                             <%# Eval("Warehouse") %>
                         </ItemTemplate>                         
                     </asp:TemplateField>                     
                                          
                    <asp:TemplateField HeaderText="WarehouseID" SortExpression="WarehouseID" Visible="false">
                        <ItemTemplate>
                            <asp:Label id="lblWarehouseID" runat="server" Text = <%# Eval("WarehouseID") %> />
                        </ItemTemplate>
                    </asp:TemplateField>                      
                    
                    <asp:TemplateField HeaderText="WarehouseSupplID" SortExpression="WarehouseSupplID" Visible="false">
                        <ItemTemplate>
                            <%# Eval("WarehouseSupplID")%>
                        </ItemTemplate>
                    </asp:TemplateField> 
                    
                                       
                    <asp:TemplateField HeaderText="User ID" SortExpression="UserID" Visible="false">
                        <ItemTemplate>
                             <asp:Label id="lblUserID" runat="server" Text = <%# Eval("UserID") %> />
                        </ItemTemplate>
                    </asp:TemplateField> 
                    
                    <asp:TemplateField HeaderText="User Name" SortExpression="UserName">
                        <ItemTemplate>
                            <%# Eval("UserName") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Full Name" SortExpression="FullName">
                        <ItemTemplate>
                            <%# Eval("FullName") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Department ID" SortExpression="DepartmentID">
                        <ItemTemplate>
                            <%# Eval("DepartmentID")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <%# Eval("Status")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                        
                </Columns>
                <EmptyDataTemplate>
                    <strong>No inactive warehouse/user(s) to release.</strong>
                </EmptyDataTemplate>
            </asp:GridView>         
            <br />
    
            <%--<asp:Button ID="btnRelease" ToolTip="Release Warehouse/User(s)" Text="Release"
                CssClass="xTextBox" runat="server" onclick="btnRelease_Click" />&nbsp;--%>
                
            <asp:Button ID="btnRelease" runat="server" OnClick="btnRelease_Click" 
                Text="Release" OnClientClick="Confirm()" Visible="False"/>

        </ContentTemplate>  
         <Triggers>
                 <asp:AsyncPostBackTrigger ControlID="btnSearch" />
                 <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
        </Triggers>    
          
    </asp:UpdatePanel>
    &nbsp;  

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
</asp:Content>
