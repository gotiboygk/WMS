<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="GenerateLMID.aspx.cs" Inherits="QI.UI.Admin.Reports_GenerateLMID" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
Please input number of LMID string to generate:
<asp:TextBox ID="TxtNo" MaxLength="3" runat="server"></asp:TextBox>
<asp:Button ID="btnGenerate" runat="server" Text="Generate" OnClick="btnGenerate_Click" />
<br />
<asp:GridView ID="gvwLMID" runat="server"></asp:GridView>

</asp:Content>