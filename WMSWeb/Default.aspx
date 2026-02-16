<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="cc1" Namespace="EeekSoft.Web" Assembly="EeekSoft.Web.PopupWin" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" xml:lang="en" lang="en" dir="ltr">
<head id="Head1" runat="server">
    <title>Warehouse Management System</title>
    <meta http-equiv="Content-Type" content="text/html; charset=ISO-8859-1" />
    <link type="text/css" rel="stylesheet" href="Includes/Styles/StyleSheet.css" />
    <link type="text/css" rel="stylesheet" href="Includes/tab-view.css" />
    <link type="text/css" rel="Stylesheet" href="Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="Includes/Assets/css/grid.css" />
    <%--<script language="javascript" src="Includes/clientscript.js" type="text/javascript"></script>--%>

    <script type="text/javascript" src="Includes/ajax.js" language="javascript"></script>

    <script type="text/javascript" src="Includes/tab-view.js" language="javascript"></script>

    <script type="text/javascript" language="javascript">
        // refreshing main form
        function refreshme() { }
        function setHeight() { }
        function CheckParent(src) { }
    </script>

</head>
<body id="body" runat="server">
    <form id="form1" runat="server">
    <ajaxToolkit:ToolkitScriptManager runat="server" ID="ScriptMgr1" EnablePartialRendering="true"
        EnableScriptGlobalization="true" EnableScriptLocalization="true" ScriptMode="Release" />
    <div>
        <table id="tblHeader" width="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td valign="top" background="images/Login/design_02.gif">
                    <asp:Image runat="server" ID="ImageLogo" ImageUrl="images/Login/design_01.gif" Width="797"
                        Height="88" align="top" border="0" />
                </td>
            </tr>
        </table>
        <table class="Page">
            <tr bgcolor="#FFCC66">
                <td height="25" colspan="2">
                    <table cellpadding="0" cellspacing="0" border="0" width="100%">
                        <tr>
                            <td>
                                &nbsp; <strong>Storage Location</strong>
                                <asp:DropDownList ID="ddlWarehouses" DataTextField="DefaultLookUpText" DataValueField="WarehouseSupplID"
                                    EnableViewState="true" runat="server" CssClass="xTextBox" AutoPostBack="True"
                                    TabIndex="0" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlWarehouses_SelectedIndexChanged">
                                    <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplimentIDList"
                                    PromptCssClass="ListSearchExtenderPrompt" QueryTimeout="2000" runat="server"
                                    TargetControlID="ddlWarehouses" />
                                <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" SelectMethod="GetWarehouseSupplimentsAssigned2User"
                                    TypeName="QI.BLL.WMS.WarehouseSuppliment">
                                    <SelectParameters>
                                        <asp:UserIDParameter Name="userID" />
                                    </SelectParameters>
                                </asp:ObjectDataSource>
                                &nbsp;
                            </td>
                            <td style="text-align: left;">
                                <strong>Welcome
                                    <asp:Literal ID="ltlUser" runat="server"></asp:Literal>
                                </strong>
                            </td>
                            <td align="right">
                                <table cellpadding="3" cellspacing="0" border="0">
                                    <tr>
                                        <td>
                                            <span id="spanRepTime"></span>&nbsp;
                                        </td>
                                        <td>
                                            <strong>Time left : <span style="color: Red" id="spanTimer">000</span> sec</strong>
                                        </td>
                                        <td>
                                            <img id="taggleleft" alt="Hide the Menu" style="cursor: hand;" onclick="taggleMenu()"
                                                src="Images/Site/2.png" border="0" />
                                            <img id="taggleright" alt="Show the Menu" style="display: none; cursor: hand;" onclick="taggleMenu()"
                                                src="Images/Site/1.png" border="0" />
                                        </td>
                                        <td>
                                            <img alt="Hide the Header" id="taggleup" style="cursor: hand; top: 0px; z-index: 1000;"
                                                onclick="taggleHeader()" src="Images/Site/3.png" border="0" />
                                            <img alt="Show the Header" id="taggledown" style="display: none; cursor: hand;" onclick="taggleHeader()"
                                                src="Images/Site/4.png" border="0" />
                                        </td>
                                        <td>
                                            &nbsp;<asp:Button ID="btnCloseAll" Text="Close All Tabs" CausesValidation="false"
                                                CssClass="xTextBox" runat="server" ToolTip="Click here to close all tabs" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr id="maintbl">
                <td id="tblMenu" class="SideMenu">
                    <!-- Menu links Starts here -->

                    <script type="text/javascript" language="javascript" src="MenuImages/stlib.js"></script>

                    <asp:Literal ID="ltlMenu" runat="server"></asp:Literal>
                    <!-- Menu links Ends Here  -->
                    <asp:LinkButton ID="lnkLogout" runat="server" OnClick="lnkLogout_Click"></asp:LinkButton>
                </td>
                <td valign="top" style="width: 100%; height: 100%">
                    <div>
                        <div id="dhtmlgoodies_tabView1">
                            <div class="dhtmlgoodies_aTab">
                                <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
                                    DynamicLayout="true">
                                    <ProgressTemplate>
                                        <img border="0" src="Images/Global/ProgressIndicator.gif" />
                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                                <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                            <tr>
                                                <td>
                                                    <asp:Literal ID="ltlContent1" runat="server"></asp:Literal>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btlLoadReport" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <asp:Button ID="btlLoadReport" runat="server" Style="display: none;" OnClick="btnLoadReport_Click" />
                            </div>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
    </div>

    <script type="text/javascript" src="Includes/jsLoaded.js" language="javascript"></script>

    <asp:Literal ID="ltlLiveScript" runat="server"></asp:Literal>
    <input id="btnPop" style="display: none" type="button" value="Popup" />
    <input id="btnClose" style="display: none" type="button" value="close" />
    <asp:Button runat="server" ID="btnHdnTarget" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender runat="server" ID="programmaticModalPopup" BehaviorID="programmaticModalPopupBehavior"
        TargetControlID="btnHdnTarget" PopupControlID="programmaticPopup" BackgroundCssClass="modalBackground"
        DropShadow="True" PopupDragHandleControlID="programmaticPopupDragHandle">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel runat="server" CssClass="modalPopup" ID="programmaticPopup" Style="display: none;
        width: 650px; height: auto; padding: 10px">
        <asp:Panel runat="Server" ID="programmaticPopupDragHandle" Style="cursor: move; background-color: #DDDDDD;
            border: solid 1px Gray; color: Black; text-align: center; height: 15px;">
            <strong>Warning: Please take an action</strong>
        </asp:Panel>
        <br />
        <div id="divSession">
            <font size="2px">Your session will end after <span id="timeCounter" style="color: Red;
                width: 30px; font-size: medium;"></span>&nbsp; seconds.</font>
            <br />
            <font size="1.5px">Note: If you don't take any action, system will be logged off automatically..</font>
            <br />
            <br />
            <input id="btnContinue" onclick="javascript:ContinueSession();" class="xTextBox"
                type="button" value="Continue" />&nbsp;
            <input id="btnSignoff" onclick="javascript:__doPostBack('lnkLogout','');" class="xTextBox"
                type="button" value="Signout" />
        </div>
    </asp:Panel>
    <input id="btnParentPop" style="display: none" type="button" value="Popup" />
    <asp:Button runat="server" ID="btnHiddenParentPop" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender runat="server" ID="ParentModalPopup" BehaviorID="programmaticParentModalPopupBehavior"
        TargetControlID="btnHiddenParentPop" PopupControlID="ParentPanel" BackgroundCssClass="modalBackground"
        DropShadow="True" PopupDragHandleControlID="parentPopDragHandler">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel runat="server" CssClass="modalPopupParent" ID="ParentPanel" Style="display: none;
        width: 1000px; padding: 10px">
        <asp:Panel runat="Server" ID="parentPopDragHandler" Style="cursor: move; background-color: #DDDDDD;
            border: solid 1px Gray; color: Black; text-align: center; height: 15px;">
            <table cellpadding="0" cellspacing="0" border="0" width="100%">
                <tr>
                    <td>
                        <div style="font-weight: bold; text-align: center;" id="patentModelpopupTitle">
                        </div>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <table cellpadding="0" cellspacing="0" border="0" width="100%">
            <tr>
                <td>
                    <div id="divParentModelPopContent" style="width: 100%; text-align: center; height: 500">
                    </div>
                </td>
            </tr>
        </table>
        <table cellpadding="0" cellspacing="0" border="0" width="100%">
            <tr>
                <td>
                    <div>
                        <input id="btnParentClose" type="button" value="close" />
                    </div>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel runat="server" CssClass="modalPopupActionBlocker" ID="panelBlockAction"
        Style="display: none;">
        <div style="text-align: center; vertical-align: middle;">
            <img src="Images/Global/loading.gif" alt="Loading....." />
        </div>
    </asp:Panel>
    <input id="btnBlockerON" style="display: none" type="button" />
    <input id="btnBlockerOFF" style="display: none" type="button" />
    <asp:Button runat="server" ID="btnActionBlocker" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender runat="server" ID="ModalPopupBlocker" BehaviorID="programmaticActionBlockerPopup"
        TargetControlID="btnActionBlocker" PopupControlID="panelBlockAction" BackgroundCssClass="modalBackground"
        DropShadow="True">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Literal ID="ltlPopmsg" runat="server"></asp:Literal>
    <cc1:PopupWin ID="popwinWelcome" Visible="false" runat="server" Font-Bold="True"
        ActionType="MessageWindow" ShowLink="false" Width="384px"></cc1:PopupWin>
    </form>
</body>
</html>
