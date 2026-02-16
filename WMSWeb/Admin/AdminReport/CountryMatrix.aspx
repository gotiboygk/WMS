
<%@ Page Title="" Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="CountryMatrix.aspx.cs" Inherits="Admin_AdminReport_CountryMatrix" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">

    <script language="javascript" type="text/javascript">

        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        
    function flipflop(src) {
        document.getElementById('<%= ddlUserID.ClientID %>').value = src;
        document.getElementById('<%= ddlUser.ClientID %>').value = src;
    }

//    function HideTable() {
//        var control = document.getElementById('Table1');
//        control.style.visibility = "hidden";
//    }

//    function ShowTable() {
//        var control = document.getElementById('Table1');
//        control.style.visibility = "visible";

//    }
    </script>        
    
<div id="divNonprint">
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
            <br />
            &nbsp;
        <table style="font-weight: bold;" cellpadding="0" cellspacing="0" border="1" width="30%">
            <tr style="height: 20px;">
                <td>&nbsp; Report Type</td>
                <td>
                    &nbsp;
                    <asp:RadioButtonList ID="rdbType" runat="server" 
                        onselectedindexchanged="rdbType_SelectedIndexChanged" AutoPostBack="True">
                    <asp:ListItem Selected="True" Value="1">Access Level</asp:ListItem>
                    <asp:ListItem Value="2">Report</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr style="height: 20px;">
                <td>&nbsp; UserID</td>
                <td>
                    &nbsp;
                    <asp:DropDownList ID="ddlUserID" runat="server" DataTextField="UserName" 
                        DataValueField="UserID" onchange="flipflop(this.value);">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height: 20px;">
                <td>&nbsp; UserName</td>
                <td>
                    &nbsp;
                    <asp:DropDownList ID="ddlUser" runat="server" DataTextField="DefaultLookUpText" 
                        DataValueField="UserID" onchange="flipflop(this.value);">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height: 20px;">
                <td>
                    &nbsp;
                    <asp:Label ID="lblCountry" runat="server" Text="Country"></asp:Label>
                </td>
                <td>
                    &nbsp;
                    <asp:DropDownList ID="ddlCountry" runat="server" 
                        DataTextField="CountryName" DataValueField="CountryCode">
                    </asp:DropDownList>
                </td>
            </tr>
        </table>
            <br />
               &nbsp;<asp:Button ID="btnSearch" runat="server" CausesValidation="False" 
                   CssClass="xTextBox" meta:resourcekey="btnSearchResource1" 
                   onclick="btnSearch_Click" Text="Search" />
               &nbsp;&nbsp;<asp:Button ID="btnReset" runat="server" CausesValidation="False" 
                   CssClass="xTextBox" meta:resourcekey="btnResetResource1" 
                   onclick="btnReset_Click" Text="Reset" />
                &nbsp;&nbsp;<asp:Button ID="btnExport" runat="server" CausesValidation="False" 
                   CssClass="xTextBox" meta:resourcekey="btnExportResource1" 
                   onclick="btnExport_Click" Text="Export" />
            <br />
            <br />
               
        <table id="Table1" style="font-weight: bold;" cellpadding="0" cellspacing="0" border="0" width="60%" runat="server" >
            <tr style="height: 20px;">
                <td style="width: 30%">Name: 
                    <asp:Label ID="lblName" runat="server"></asp:Label>
                </td>
                <td></td>
                <td></td>
            </tr>
            <tr style="height: 20px;">
                <td style="width: 30%; text-align: center">List of Countries</td>
                <td></td>
                <td style="text-align: center">Current Access</td>
            </tr>
            <tr>
                <td rowspan="3" style="width: 40%; text-align: center">
                    &nbsp;
                    <asp:ListBox ID="lstCountry" runat="server" DataTextField="CountryName" 
                        DataValueField="CountryCode" Height="160px" SelectionMode="Multiple" 
                        Width="250px">
                    </asp:ListBox>
                </td>
                <td rowspan="1" style="width: 20%; text-align: center" > &nbsp;
                    <asp:Button ID="btnAdd" runat="server" Text="Add &gt;&gt;" onclick="btnAdd_Click" /></td>
                <td rowspan="3" style="width: 40%; text-align: center">
                    &nbsp;
                    <asp:ListBox ID="lstAccess" runat="server" DataTextField="CountryName" 
                        DataValueField="CountryID" Height="160px" SelectionMode="Multiple" 
                        Width="250px"> 
                    </asp:ListBox>
                </td>
            </tr>
            <tr style="height: 20px;">
                <%--   <td></td>--%>
                <td rowspan="1" style="width: 20%; text-align: center" > &nbsp;
                    <asp:Button ID="btnRemove" runat="server" Text="&lt;&lt; Remove" onclick="btnRemove_Click" />
                </td>
                <%--   <td></td>--%>
            </tr>
            <tr style="height: 20px;">
                <%--   <td></td>--%>
                <td rowspan="1" style="width: 20%; text-align: center" > &nbsp;
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" 
                        onclick="btnUpdate_Click" />
                </td>
                <%--   <td></td>--%>
            </tr>
        </table>
               &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
      <br />
      <br />

    <asp:GridView ID="gvwCountryMatrix" runat="server" AllowPaging="True" 
        AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
        CssClass="grid-view" ondatabound="gvwCountryMatrix_DataBound" 
        onrowcommand="gvwCountryMatrix_RowCommand" 
        onrowcreated="gvwCountryMatrix_RowCreated"
        meta:resourcekey="gvwOSListResource1" 
        onpageindexchanging="gvwCountryMatrix_PageIndexChanging"
        PagerSettings-Mode="NumericFirstLast" 
            onsorting="gvwCountryMatrix_Sorting" AllowSorting="True" PageSize="50">
        <PagerSettings Mode="NumericFirstLast" />
        <Columns>
             <asp:TemplateField HeaderText="No">
                 <ItemTemplate>
                     <strong><%# Container.DataItemIndex +1 %> </strong>
                 </ItemTemplate>
             </asp:TemplateField>
              <asp:TemplateField HeaderText="User ID" 
                 meta:resourcekey="TemplateFieldResource2" SortExpression="UserID" Visible="False">
                <ItemTemplate>
                    <asp:Label ID="lblUserID" runat="server" Text='<%# Eval("UserID") %>' 
                        meta:resourcekey="lblUserIDResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="User Name" 
                 meta:resourcekey="TemplateFieldResource2" SortExpression="UserName">
                <ItemTemplate>
                    <asp:Label ID="lblUserName" runat="server" Text='<%# Eval("UserName") %>' 
                        meta:resourcekey="lblUserNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Full Name" 
                 meta:resourcekey="TemplateFieldResource2" SortExpression="FullName">
                <ItemTemplate>
                    <asp:Label ID="lblFullName" runat="server" Text='<%# Eval("FullName") %>' 
                        meta:resourcekey="lblFullNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="CountryID" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="CountryID" Visible="False">
                <ItemTemplate>
                    <asp:Label ID="lblCountryID" runat="server" Text='<%# Eval("CountryID") %>' 
                        meta:resourcekey="lblCountryIDResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="CountryName" 
                 meta:resourcekey="TemplateFieldResource6" SortExpression="CountryName">
                <ItemTemplate>
                    <asp:Label ID="lblCountryName" runat="server" Text='<%# Eval("CountryName") %>' 
                        meta:resourcekey="lblCountryNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
              <asp:TemplateField HeaderText="CreatedBy" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="CreatedBy">
                <ItemTemplate>
                    <asp:Label ID="lblCreatedBy" runat="server" Text='<%# Eval("CreatedByName") %>' 
                        meta:resourcekey="lblCreatedByResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="CreatedDate" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="CreatedDate">
                <ItemTemplate>
                    <asp:Label ID="lblCreatedDate" runat="server" Text='<%# Eval("CreatedDate") %>' 
                        meta:resourcekey="lblCreatedDateResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

         <EmptyDataTemplate>
             <strong>No result.</strong>
         </EmptyDataTemplate>
    </asp:GridView>

 </ContentTemplate>  
         <Triggers>
                 <asp:AsyncPostBackTrigger ControlID="btnSearch" />
                 <asp:AsyncPostBackTrigger ControlID="btnReset" />
                 <asp:PostBackTrigger ControlID="btnExport" />
        </Triggers>    
          
    </asp:UpdatePanel>
    
       
      
      </div>
 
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