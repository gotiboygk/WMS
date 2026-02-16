<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_Supplier_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new Supplier</div>
    <script language="javascript" type="text/javascript">
        function maxLength(field, maxChars) {
            if (field.value.length > maxChars) {
                event.returnValue = false;
                alert("cannot more than " + maxChars + " chars");
                field.value = field.value.substring(0, maxChars);
                return false;
            }
        }
     </script>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvSupplier" runat="server" DataKeyNames="SupplierID" 
          AutoGenerateRows="False" DataSourceID="objSupplier" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvSupplier_ItemCommand"
          OnItemInserting="dtvSupplier_ItemInserting">
          <Fields>
            <asp:TemplateField  HeaderText="Supplier I D" SortExpression="SupplierID" >
                <ItemTemplate>
                    <asp:Label ID="lblSupplierID" Text='<%# Eval("SupplierID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSupplierID" onkeyup="maxLength(this,'10');" ReadOnly="false" Text='<%# Bind("SupplierID") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="10" CssClass="xTextBox" runat="server" />
                    <asp:RequiredFieldValidator ID="rfvSupplierID" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtSupplierID" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvSupplierID" TargetControlID="rfvSupplierID" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revSupplierID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtSupplierID" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSupplierID" TargetControlID="revSupplierID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSupplierID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSupplierID" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSupplierID" TargetControlID="cvSupplierID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Supplier Name" SortExpression="SupplierName" >
                <ItemTemplate>
                    <asp:Label ID="lblSupplierName" Text='<%# Eval("SupplierName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSupplierName" ReadOnly="false" Text='<%# Bind("SupplierName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvSupplierName" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtSupplierName" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvSupplierName" TargetControlID="rfvSupplierName" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revSupplierName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtSupplierName" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSupplierName" TargetControlID="revSupplierName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSupplierName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSupplierName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSupplierName" TargetControlID="cvSupplierName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  Visible=false HeaderText="Last P O No" SortExpression="LastPONo" >
                <ItemTemplate>
                    <asp:Label Visible=false ID="lblLastPONo" Text='<%# Eval("LastPONo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox Visible=false id="txtLastPONo" ReadOnly="false" Text='<%# Bind("LastPONo") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server">0</asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvLastPONo" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtLastPONo" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLastPONo" TargetControlID="rfvLastPONo" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revLastPONo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtLastPONo" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLastPONo" TargetControlID="revLastPONo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLastPONo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLastPONo" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLastPONo" TargetControlID="cvLastPONo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Contact Person" SortExpression="ContactPerson" >
                <ItemTemplate>
                    <asp:Label ID="lblContactPerson" Text='<%# Eval("ContactPerson") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtContactPerson" ReadOnly="false" Text='<%# Bind("ContactPerson") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactPerson" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtContactPerson" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactPerson" TargetControlID="revContactPerson" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactPerson" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactPerson" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactPerson" TargetControlID="cvContactPerson" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Tel No" SortExpression="TelNo" >
                <ItemTemplate>
                    <asp:Label ID="lblTelNo" Text='<%# Eval("TelNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtTelNo" ReadOnly="false" Text='<%# Bind("TelNo") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revTelNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtTelNo" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTelNo" TargetControlID="revTelNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTelNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTelNo" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTelNo" TargetControlID="cvTelNo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Fax No" SortExpression="FaxNo" >
                <ItemTemplate>
                    <asp:Label ID="lblFaxNo" Text='<%# Eval("FaxNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtFaxNo" ReadOnly="false" Text='<%# Bind("FaxNo") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revFaxNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtFaxNo" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFaxNo" TargetControlID="revFaxNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvFaxNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFaxNo" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFaxNo" TargetControlID="cvFaxNo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Email" SortExpression="Email" >
                <ItemTemplate>
                    <asp:Label ID="lblEmail" Text='<%# Eval("Email") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtEmail" ReadOnly="false" Text='<%# Bind("Email") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revEmail" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtEmail" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevEmail" TargetControlID="revEmail" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvEmail" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtEmail" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvEmail" TargetControlID="cvEmail" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Addr1" SortExpression="Addr1" >
                <ItemTemplate>
                    <asp:Label ID="lblAddr1" Text='<%# Eval("Addr1") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAddr1" ReadOnly="false" Text='<%# Bind("Addr1") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="120" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAddr1" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,120}$" ControlToValidate="txtAddr1" Display="None" ErrorMessage=" Field is greater than 120 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAddr1" TargetControlID="revAddr1" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAddr1" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAddr1" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAddr1" TargetControlID="cvAddr1" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Addr2" SortExpression="Addr2" >
                <ItemTemplate>
                    <asp:Label ID="lblAddr2" Text='<%# Eval("Addr2") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAddr2" ReadOnly="false" Text='<%# Bind("Addr2") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="120" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAddr2" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,120}$" ControlToValidate="txtAddr2" Display="None" ErrorMessage=" Field is greater than 120 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAddr2" TargetControlID="revAddr2" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAddr2" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAddr2" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAddr2" TargetControlID="cvAddr2" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="City" SortExpression="City" >
                <ItemTemplate>
                    <asp:Label ID="lblCity" Text='<%# Eval("City") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCity" ReadOnly="false" Text='<%# Bind("City") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revCity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtCity" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCity" TargetControlID="revCity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCity" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCity" TargetControlID="cvCity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="State" SortExpression="State" >
                <ItemTemplate>
                    <asp:Label ID="lblState" Text='<%# Eval("State") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtState" ReadOnly="false" Text='<%# Bind("State") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="40" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revState" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,40}$" ControlToValidate="txtState" Display="None" ErrorMessage=" Field is greater than 40 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevState" TargetControlID="revState" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvState" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtState" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvState" TargetControlID="cvState" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Country" SortExpression="CountryCode" >
                <ItemTemplate>
                    <%--<asp:Label ID="lblCountryCode" Text='<%# Eval("CountryCode") %>' runat="server" ></asp:Label>--%>
                    <asp:DropDownList ID = "ddllabelCountry" 
                      DataSourceID="objCountry"
                      DataTextField="CountryName"
                      DataValueField="CountryCode"
                      EnableViewState="true"
                      runat="server"
                      SelectedValue='<%# String.IsNullOrEmpty(Eval("CountryCode").ToString())?"   ":Eval("CountryCode").ToString() %>'
                      CssClass="xTextBox"
                     AppendDataBoundItems="true" >
                      <asp:ListItem Value="   ">Select Country</asp:ListItem>
    </asp:DropDownList> <asp:ObjectDataSource ID="objCountry" runat="server" 
    SelectMethod="GetValidCountries"
    TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID = "ddlCountry" 
                      DataSourceID="objCountry"
                      DataTextField="CountryName"
                      DataValueField="CountryCode"
                      EnableViewState="true"
                      runat="server"
                      SelectedValue='<%# Bind("CountryCode") %>'
                      CssClass="xTextBox"
                     AppendDataBoundItems="true" >
                      <asp:ListItem Value="   ">Select Country</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlCountry" /> <asp:ObjectDataSource ID="objCountry" runat="server" 
    SelectMethod="GetValidCountries"
    TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
     <asp:RequiredFieldValidator ID="rfvCountry" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlCountry" Display="None"  ErrorMessage=" Please Select Country" runat="server" />
      <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCountry"  TargetControlID="rfvCountry" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Zip Code" SortExpression="ZipCode" >
                <ItemTemplate>
                    <asp:Label ID="lblZipCode" Text='<%# Eval("ZipCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtZipCode" ReadOnly="false" Text='<%# Bind("ZipCode") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="20" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revZipCode" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtZipCode" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevZipCode" TargetControlID="revZipCode" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvZipCode" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtZipCode" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvZipCode" TargetControlID="cvZipCode" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField visible="false" HeaderText="Currency" SortExpression="Currency" >
                <ItemTemplate>
                    <asp:Label ID="lblCurrency" Text='<%# Eval("Currency") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCurrency" ReadOnly="false" Text='<%# Bind("Currency") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revCurrency" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtCurrency" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCurrency" TargetControlID="revCurrency" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCurrency" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCurrency" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCurrency" TargetControlID="cvCurrency" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <%--<asp:TemplateField Visible="false" HeaderText="Is M L Available" SortExpression="IsMLAvailable" >
                <ItemTemplate>
                    <asp:Label ID="lblIsMLAvailable" Text='<%# Eval("IsMLAvailable") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsMLAvailable" ReadOnly="false" Text='<%# Bind("IsMLAvailable") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvIsMLAvailable" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtIsMLAvailable" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvIsMLAvailable" TargetControlID="rfvIsMLAvailable" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revIsMLAvailable" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtIsMLAvailable" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsMLAvailable" TargetControlID="revIsMLAvailable" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsMLAvailable" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsMLAvailable" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsMLAvailable" TargetControlID="cvIsMLAvailable" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField visible="false" HeaderText="Is M Inv Available" SortExpression="IsMInvAvailable" >
                <ItemTemplate>
                    <asp:Label ID="lblIsMInvAvailable" Text='<%# Eval("IsMInvAvailable") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsMInvAvailable" ReadOnly="false" Text='<%# Bind("IsMInvAvailable") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvIsMInvAvailable" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtIsMInvAvailable" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvIsMInvAvailable" TargetControlID="rfvIsMInvAvailable" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revIsMInvAvailable" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtIsMInvAvailable" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsMInvAvailable" TargetControlID="revIsMInvAvailable" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsMInvAvailable" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsMInvAvailable" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsMInvAvailable" TargetControlID="cvIsMInvAvailable" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>--%>
            <%--<asp:TemplateField  HeaderText="Is Active" SortExpression="IsActive" >
                <ItemTemplate>
                    <asp:Label ID="lblIsActive" Text='<%# Convert.ToInt16(Eval("IsActive"))==1? "Active": "InActive" %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsActive" ReadOnly="false" Text='<%# Bind("IsActive") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvIsActive" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtIsActive" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvIsActive" TargetControlID="rfvIsActive" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revIsActive" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtIsActive" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsActive" TargetControlID="revIsActive" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsActive" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsActive" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsActive" TargetControlID="cvIsActive" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>--%>
            <%--<asp:TemplateField Visible="false"  HeaderText="Is Dummy" SortExpression="IsDummy" >
                <ItemTemplate>
                    <asp:Label ID="lblIsDummy" Text='<%# Eval("IsDummy") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsDummy" ReadOnly="false" Text='<%# Bind("IsDummy") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revIsDummy" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtIsDummy" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsDummy" TargetControlID="revIsDummy" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsDummy" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsDummy" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsDummy" TargetControlID="cvIsDummy" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField Visible="false"  HeaderText="Is Show Detail" SortExpression="IsShowDetail" >
                <ItemTemplate>
                    <asp:Label ID="lblIsShowDetail" Text='<%# Eval("IsShowDetail") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsShowDetail" ReadOnly="false" Text='<%# Bind("IsShowDetail") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revIsShowDetail" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtIsShowDetail" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsShowDetail" TargetControlID="revIsShowDetail" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsShowDetail" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsShowDetail" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsShowDetail" TargetControlID="cvIsShowDetail" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>--%>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Suppliers to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      <asp:Label runat="server" ID="lblMsg" ForeColor="Red" ></asp:Label>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objSupplier" runat="server" 
        InsertMethod="InsertSupplier" 
        OnInserted="objSupplier_Inserted"
        TypeName="QI.BLL.Inventory.Supplier" >
        <InsertParameters>
            <asp:Parameter Name="supplierID" Type="String" />
            <asp:Parameter Name="supplierName" Type="String" />
            <asp:Parameter Name="lastPONo" Type="Int32" />
            <asp:Parameter Name="contactPerson" Type="String" />
            <asp:Parameter Name="telNo" Type="String" />
            <asp:Parameter Name="faxNo" Type="String" />
            <asp:Parameter Name="email" Type="String" />
            <asp:Parameter Name="addr1" Type="String" />
            <asp:Parameter Name="addr2" Type="String" />
            <asp:Parameter Name="city" Type="String" />
            <asp:Parameter Name="state" Type="String" />
            <asp:Parameter Name="countryCode" Type="String" />
            <asp:Parameter Name="zipCode" Type="String" />
            <asp:Parameter Name="currency" Type="String" />
            <asp:Parameter Name="isMLAvailable" Type="Byte" />
            <asp:Parameter Name="isMInvAvailable" Type="Byte" />
            <asp:Parameter Name="isActive" Type="Byte" />
            <asp:Parameter Name="isDummy" Type="Byte" />
            <asp:Parameter Name="isShowDetail" Type="Byte" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
</asp:Content>