<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="Edit.aspx.cs" Inherits="QI.UI.Admin.Admin_ProductSuppliment_Test" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Update Product supplement</div>
    <p>
        Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <%--<asp:DetailsView ID="dtvProductSuppliment" runat="server" CssClass="DetailsView"
                OnItemCommand="dtvProductSuppliment_ItemCommand" DefaultMode="ReadOnly" DataSourceID="objProductSuppliment"
                AutoGenerateRows="False" DataKeyNames="ProductSupplimentID" OnItemUpdated="dtvProductSuppliment_ItemUpdated"
                OnItemUpdating="dtvProductSuppliment_ItemUpdating">--%>
            <asp:DetailsView ID="dtvProductSuppliment" runat="server" CssClass="DetailsView"
                DefaultMode="ReadOnly" DataSourceID="objProductSuppliment" AutoGenerateRows="False"
                DataKeyNames="ProductSupplimentID">
                <Fields>
                    <asp:TemplateField HeaderText="Product Name">
                        <ItemTemplate>
                            <asp:Label ID="lblProductDesc" Text='<%# Eval("ProductDesc") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtProductDesc" Text='<%# Bind("ProductDesc") %>' runat="server"
                                Width="300px" TextMode="SingleLine" MaxLength="40" CssClass="xTextBox" runat="server"></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ProductID" SortExpression="ProductID">
                        <ItemTemplate>
                            <asp:Label ID="lblProductID" Text='<%# Bind("ProductID") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Category" SortExpression="CategoryID">
                        <HeaderTemplate>
                            Category <span class="compulsary">*</span>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%#Eval("CategoryByCategoryID.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditCategoryCategoryIDList" DataSourceID="objCategoryList"
                                DataTextField="DefaultLookUpText" DataValueField="CategoryID" EnableViewState="true"
                                SelectedValue='<%# Bind("CategoryID") %>' runat="server" CssClass="xTextBox"
                                AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseCategoryCategoryIDList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditCategoryCategoryIDList" />
                            <asp:RequiredFieldValidator ID="rfvCategory" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="ddlEditCategoryCategoryIDList" Display="None" ErrorMessage=" Select Category"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCategory" TargetControlID="rfvCategory"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product Type" SortExpression="ProductTypeID">
                        <ItemTemplate>
                            <%#Eval("ProductTypeByProductTypeID.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditProductTypeProductTypeIDList" DataSourceID="objProductTypeList"
                                DataTextField="DefaultLookUpText" DataValueField="ProductTypeId" EnableViewState="true"
                                SelectedValue='<%# Bind("ProductTypeID") %>' runat="server" CssClass="xTextBox"
                                AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseProductTypeProductTypeIDList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditProductTypeProductTypeIDList" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Class Of Good" SortExpression="ClassID">
                        <ItemTemplate>
                            <%#Eval("ClassOfGoodByClassID.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditClassOfGoodClassIDList" DataSourceID="objClassOfGoodList"
                                DataTextField="DefaultLookUpText" DataValueField="ClassID" EnableViewState="true"
                                SelectedValue='<%# Bind("ClassID") %>' runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseClassOfGoodClassIDList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditClassOfGoodClassIDList" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="UOM" SortExpression="UOM">
                        <HeaderTemplate>
                            UOM <span class="compulsary">*</span>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditUnitOfMeasureUOMList" DataSourceID="objUnitOfMeasureList"
                                DataTextField="DefaultLookUpText" DataValueField="UOMID" EnableViewState="true"
                                SelectedValue='<%# Bind("UOM") %>' runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvUOM" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="ddlEditUnitOfMeasureUOMList" Display="None" ErrorMessage=" Select UOM"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvUOM" TargetControlID="rfvUOM"
                                HighlightCssClass="xError" />
                            <ajaxToolkit:ListSearchExtender ID="lseUnitOfMeasureUOMList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditUnitOfMeasureUOMList" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sub UOM 1" SortExpression="SUOM1">
                        <ItemTemplate>
                            <%#Eval("UnitOfMeasureBySUOM1.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditUnitOfMeasureSUOM1List" DataSourceID="objUnitOfMeasureList"
                                DataTextField="DefaultLookUpText" DataValueField="UOMID" EnableViewState="true"
                                SelectedValue='<%# Bind("SUOM1") %>' runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseUnitOfMeasureSUOM1List" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditUnitOfMeasureSUOM1List" />
                            *
                            <asp:TextBox ID="txtFactor1" ReadOnly="false" Text='<%# Bind("Factor1") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revFactor1" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,10}$" ControlToValidate="txtFactor1" Display="None"
                                ErrorMessage=" Field is greater than 10 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFactor1" TargetControlID="revFactor1"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvFactor1" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtFactor1" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFactor1" TargetControlID="cvFactor1"
                                HighlightCssClass="xError" />
                            =
                            <asp:TextBox Text='<%# String.Format("{0:f}", Convert.ToDecimal(Eval("Factor1"))) %>'
                                ID="txtTot1" ReadOnly="true" Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10"
                                CssClass="xTextBox" runat="server"></asp:TextBox>
                            Units
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sub UOM 2" SortExpression="SUOM2">
                        <ItemTemplate>
                            <%#Eval("UnitOfMeasureBySUOM2.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditUnitOfMeasureSUOM2List" DataSourceID="objUnitOfMeasureList"
                                DataTextField="DefaultLookUpText" DataValueField="UOMID" EnableViewState="true"
                                SelectedValue='<%# Bind("SUOM2") %>' runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseUnitOfMeasureSUOM2List" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditUnitOfMeasureSUOM2List" />
                            *
                            <asp:TextBox ID="txtFactor2" ReadOnly="false" Text='<%# Bind("Factor2") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revFactor2" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,10}$" ControlToValidate="txtFactor2" Display="None"
                                ErrorMessage=" Field is greater than 10 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFactor2" TargetControlID="revFactor2"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvFactor2" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtFactor2" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFactor2" TargetControlID="cvFactor2"
                                HighlightCssClass="xError" />
                            =
                            <asp:TextBox ID="txtTot2" Text='<%# String.Format("{0:f}", Convert.ToDecimal(Eval("Factor1")) * Convert.ToDecimal(Eval("Factor2"))) %>'
                                ReadOnly="true" Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox"
                                runat="server"></asp:TextBox>
                            Units
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sub UOM 3" SortExpression="SUOM3">
                        <ItemTemplate>
                            <%#Eval("UnitOfMeasureBySUOM3.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditUnitOfMeasureSUOM3List" DataSourceID="objUnitOfMeasureList"
                                DataTextField="DefaultLookUpText" DataValueField="UOMID" EnableViewState="true"
                                SelectedValue='<%# Bind("SUOM3") %>' runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseUnitOfMeasureSUOM3List" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditUnitOfMeasureSUOM3List" />
                            *
                            <asp:TextBox ID="txtFactor3" ReadOnly="false" Text='<%# Bind("Factor3") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revFactor3" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,10}$" ControlToValidate="txtFactor3" Display="None"
                                ErrorMessage=" Field is greater than 10 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFactor3" TargetControlID="revFactor3"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvFactor3" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtFactor3" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFactor3" TargetControlID="cvFactor3"
                                HighlightCssClass="xError" />
                            =
                            <asp:TextBox ID="txtTot3" Text='<%# String.Format("{0:f}", Convert.ToDecimal(Eval("Factor1")) * Convert.ToDecimal(Eval("Factor2")) * Convert.ToDecimal(Eval("Factor2"))) %>'
                                ReadOnly="true" Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox"
                                runat="server"></asp:TextBox>
                            Units
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Height * Width * Length  (UOM)" SortExpression="Height">
                        <HeaderTemplate>
                            Height * Width * Length (UOM) <span class="compulsary">*</span>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblHeight" Text='<%# Eval("Height") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtHeight" ReadOnly="false" Text='<%# Bind("Height") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RequiredFieldValidator ID="rfvHeight" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="txtHeight" Display="None" ErrorMessage="Enter Height" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvHeight" TargetControlID="rfvHeight"
                                HighlightCssClass="xError" />
                            <asp:RegularExpressionValidator ID="revHeight" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtHeight" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevHeight" TargetControlID="revHeight"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvHeight" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtHeight" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvHeight" TargetControlID="cvHeight"
                                HighlightCssClass="xError" />
                            *
                            <asp:TextBox ID="txtWidth" ReadOnly="false" Text='<%# Bind("Width") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RequiredFieldValidator ID="rfvWidth" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="txtWidth" Display="None" ErrorMessage="Enter Width" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWidth" TargetControlID="rfvWidth"
                                HighlightCssClass="xError" />
                            <asp:RegularExpressionValidator ID="revWidth" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtWidth" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevWidth" TargetControlID="revWidth"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvWidth" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtWidth" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWidth" TargetControlID="cvWidth"
                                HighlightCssClass="xError" />
                            *
                            <asp:TextBox ID="txtLength" ReadOnly="false" Text='<%# Bind("Length") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RequiredFieldValidator ID="rfvLength" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="txtLength" Display="None" ErrorMessage="Enter Length" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLength" TargetControlID="rfvLength"
                                HighlightCssClass="xError" />
                            <asp:RegularExpressionValidator ID="revLength" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtLength" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLength" TargetControlID="revLength"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvLength" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtLength" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLength" TargetControlID="cvLength"
                                HighlightCssClass="xError" />
                            =
                            <asp:TextBox ID="txtTot4" ReadOnly="true" Text='<%# String.Format("{0:f}", Convert.ToDecimal(Eval("Length")) * Convert.ToDecimal(Eval("Width")) * Convert.ToDecimal(Eval("Height"))) %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox"
                                runat="server"></asp:TextBox>
                            (CBM)
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Height1 * Width1 * Length1  (UOM)" SortExpression="Height">
                        <ItemTemplate>
                            <asp:Label ID="lblHeight1" Text='<%# Eval("Height") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtHeight1" ReadOnly="false" Text='<%# Bind("Height1") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RegularExpressionValidator ID="revHeight1" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtHeight1" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"
                                TargetControlID="revHeight1" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvHeight1" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtHeight1" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender2"
                                TargetControlID="cvHeight1" HighlightCssClass="xError" />
                            *
                            <asp:TextBox ID="txtWidth1" ReadOnly="false" Text='<%# Bind("Width1") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RegularExpressionValidator ID="revWidth1" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtWidth1" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender3"
                                TargetControlID="revWidth1" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvWidth1" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtWidth1" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender4"
                                TargetControlID="cvWidth1" HighlightCssClass="xError" />
                            *
                            <asp:TextBox ID="txtLength1" ReadOnly="false" Text='<%# Bind("Length1") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RegularExpressionValidator ID="revLength1" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtLength1" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender5"
                                TargetControlID="revLength1" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvLength1" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtLength1" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender6"
                                TargetControlID="cvLength1" HighlightCssClass="xError" />
                            =
                            <asp:TextBox ID="txtTot5" ReadOnly="true" Columns="6" Rows="1" TextMode="SingleLine"
                                MaxLength="10" CssClass="xTextBox" runat="server"></asp:TextBox>
                            (CBM)
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Height2 * Width2 * Length2 (UOM)" SortExpression="Height">
                        <ItemTemplate>
                            <asp:Label ID="lblHeight2" Text='<%# Eval("Height2") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtHeight2" ReadOnly="false" Text='<%# Bind("Height2") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RegularExpressionValidator ID="revHeight2" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtHeight2" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender7"
                                TargetControlID="revHeight2" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvHeight2" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtHeight2" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender8"
                                TargetControlID="cvHeight2" HighlightCssClass="xError" />
                            *
                            <asp:TextBox ID="txtWidth2" ReadOnly="false" Text='<%# Bind("Width2") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RegularExpressionValidator ID="revWidth2" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtWidth2" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender9"
                                TargetControlID="revWidth2" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvWidth2" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtWidth2" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender10"
                                TargetControlID="cvWidth2" HighlightCssClass="xError" />
                            *
                            <asp:TextBox ID="txtLength2" ReadOnly="false" Text='<%# Bind("Length2") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RegularExpressionValidator ID="revLength2" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtLength2" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender11"
                                TargetControlID="revLength2" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvLength2" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtLength2" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender12"
                                TargetControlID="cvLength2" HighlightCssClass="xError" />
                            =
                            <asp:TextBox ID="txtTot6" ReadOnly="true" Columns="6" Rows="1" TextMode="SingleLine"
                                MaxLength="10" CssClass="xTextBox" runat="server"></asp:TextBox>
                            (CBM)
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Height3 * Width3 * Length3 (UOM) ">
                        <ItemTemplate>
                            <asp:Label ID="lblHeight3" Text='<%# Eval("Height3") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtHeight3" ReadOnly="false" Text='<%# Bind("Height3") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RegularExpressionValidator ID="revHeight3" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtHeight3" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender13"
                                TargetControlID="revHeight3" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvHeight3" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtHeight3" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender14"
                                TargetControlID="cvHeight3" HighlightCssClass="xError" />
                            *
                            <asp:TextBox ID="txtWidth3" ReadOnly="false" Text='<%# Bind("Width3") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RegularExpressionValidator ID="revWidth3" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtWidth3" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender15"
                                TargetControlID="revWidth3" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvWidth3" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtWidth3" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender16"
                                TargetControlID="cvWidth3" HighlightCssClass="xError" />
                            *
                            <asp:TextBox ID="txtLength3" ReadOnly="false" Text='<%# Bind("Length3") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            (M)
                            <asp:RegularExpressionValidator ID="revLength3" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtLength3" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender17"
                                TargetControlID="revLength" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvLength3" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtLength3" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender18"
                                TargetControlID="cvLength3" HighlightCssClass="xError" />
                            =
                            <asp:TextBox ID="txtTot7" ReadOnly="true" Columns="6" Rows="1" TextMode="SingleLine"
                                MaxLength="10" CssClass="xTextBox" runat="server"></asp:TextBox>
                            (CBM)
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Gross Weight" SortExpression="GrossWeight">
                        <ItemTemplate>
                            <asp:Label ID="lblGrossWeight" Text='<%# Eval("GrossWeight") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGrossWeight" ReadOnly="false" Text='<%# Bind("GrossWeight") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox"
                                runat="server" />
                            (Kgs)
                            <asp:RegularExpressionValidator ID="revGrossWeight" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtGrossWeight" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevGrossWeight" TargetControlID="revGrossWeight"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvGrossWeight" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtGrossWeight" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvGrossWeight" TargetControlID="cvGrossWeight"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Gross Weight1" SortExpression="GrossWeight1">
                        <ItemTemplate>
                            <asp:Label ID="lblNetWeight" Text='<%# Eval("GrossWeight1") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtNetWeight" ReadOnly="false" Text='<%# Bind("GrossWeight1") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox"
                                runat="server" />
                            (Kgs)
                            <asp:RegularExpressionValidator ID="revNetWeight" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtNetWeight" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevNetWeight" TargetControlID="revNetWeight"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvNetWeight" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtNetWeight" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvNetWeight" TargetControlID="cvNetWeight"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Gross Weight2" SortExpression="GrossWeight2">
                        <ItemTemplate>
                            <asp:Label ID="lblGrossWeight2" Text='<%# Eval("GrossWeight2") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGrossWeight2" ReadOnly="false" Text='<%# Bind("GrossWeight") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox"
                                runat="server" />
                            (Kgs)
                            <asp:RegularExpressionValidator ID="revGrossWeight2" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtGrossWeight2" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender19"
                                TargetControlID="revGrossWeight2" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvGrossWeight2" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtGrossWeight2" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender20"
                                TargetControlID="cvGrossWeight2" HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Gross Weight3" SortExpression="GrossWeight3">
                        <ItemTemplate>
                            <asp:Label ID="lblGrossWeight3" Text='<%# Eval("GrossWeight") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGrossWeight3" ReadOnly="false" Text='<%# Bind("GrossWeight") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox"
                                runat="server" />
                            (Kgs)
                            <asp:RegularExpressionValidator ID="revGrossWeight3" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtGrossWeight3" Display="None"
                                ErrorMessage=" Field is greater than 9 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender21"
                                TargetControlID="revGrossWeight3" HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvGrossWeight3" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtGrossWeight3" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender22"
                                TargetControlID="cvGrossWeight3" HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Price" SortExpression="Price">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtPrice" ReadOnly="false" Text='<%# Bind("Price","{0:f}") %>' Columns="6"
                                Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revPrice" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtPrice" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vPrice" TargetControlID="revPrice"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvPrice" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtPrice" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPrice" TargetControlID="cvPrice"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Price1" SortExpression="Price1">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtPrice1" ReadOnly="false" Text='<%# Bind("Price1","{0:f}") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revPrice1" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtPrice1" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vPrice1" TargetControlID="revPrice1"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvPrice1" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtPrice1" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPrice1" TargetControlID="cvPrice1"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Price2" SortExpression="Price2">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtPrice2" ReadOnly="false" Text='<%# Bind("Price2","{0:f}") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revPrice2" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtPrice2" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vPrice2" TargetControlID="revPrice2"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvPrice2" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtPrice2" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPrice2" TargetControlID="cvPrice2"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Price3" SortExpression="Price3">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtPrice3" ReadOnly="false" Text='<%# Bind("Price3","{0:f}") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revPrice3" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtPrice3" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vPrice3" TargetControlID="revPrice3"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvPrice3" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtPrice3" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPrice3" TargetControlID="cvPrice3"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Price4" SortExpression="Price4">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtPrice4" ReadOnly="false" Text='<%# Bind("Price4","{0:f}") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revPrice4" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtPrice4" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vPrice4" TargetControlID="revPrice4"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvPrice4" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtPrice4" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPrice4" TargetControlID="cvPrice4"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false" HeaderText="Price5" SortExpression="Price5">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtPrice5" ReadOnly="false" Text='<%# Bind("Price5","{0:f}") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revPrice5" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,9}$" ControlToValidate="txtPrice5" Display="None" ErrorMessage=" Field is greater than 9 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vPrice5" TargetControlID="revPrice5"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvPrice5" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtPrice5" Operator="DataTypeCheck" Type="Double"
                                ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPrice5" TargetControlID="cvPrice5"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Movement Type">
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlMovemnetType" SelectedValue='<%# Bind("MovementType") %>'
                                runat="server" CssClass="xTextBox">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                                <asp:ListItem>Fast</asp:ListItem>
                                <asp:ListItem>Medium</asp:ListItem>
                                <asp:ListItem>Slow</asp:ListItem>
                            </asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Cycle Count" SortExpression="CycleCountDays">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtCycleCount" ReadOnly="false" Text='<%# Bind("CycleCountDays") %>'
                                Columns="6" Rows="1" TextMode="SingleLine" MaxLength="4" CssClass="xTextBox"
                                runat="server" />
                            (Days)
                            <asp:RegularExpressionValidator ID="revCycleCount" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,4}$" ControlToValidate="txtCycleCount" Display="None"
                                ErrorMessage=" Field is greater than 4 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCycleCount" TargetControlID="revCycleCount"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvCycleCount" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtCycleCount" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a days" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCycleCount" TargetControlID="cvCycleCount"
                                HighlightCssClass="xError" />
                            <asp:HiddenField ID="hdnAttachment" Value='<%# Bind("Attachment2") %>' runat="server">
                            </asp:HiddenField>
                            <asp:HiddenField ID="hdnAttachment1" Value='<%# Bind("Attachment1") %>' runat="server">
                            </asp:HiddenField>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Last Stock Count">
                        <EditItemTemplate>
                            <asp:Label ID="lblStockCount" Text='<%# Eval("LastCountDate","{0:d}") %>' runat="server"></asp:Label>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Country Of Origin" SortExpression="CountryOfOrigin">
                        <ItemTemplate>
                            <%#Eval("ValidCountryByCountryOfOrigin.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditValidCountryCountryOfOriginList" DataSourceID="objValidCountryList"
                                DataTextField="DefaultLookUpText" DataValueField="CountryCode" EnableViewState="true"
                                SelectedValue='<%# Bind("CountryOfOrigin") %>' runat="server" CssClass="xTextBox"
                                AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryOfOriginList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditValidCountryCountryOfOriginList" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Barcode" SortExpression="Barcode">
                        <ItemTemplate>
                            <asp:Label ID="lblBarcode" Text='<%# Eval("Barcode") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Image ID="imgBarcode" Width="200" Height="150" ImageUrl='<%# @"~/BarcodeFetch.ashx?vikatakavi=" + Eval("Barcode").ToString() %>'
                                runat="server" />
                            <asp:Label ID="lblBarcode1" Style="display: none;" Text='<%# Bind("Barcode") %>'
                                runat="server"></asp:Label>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Tariff" SortExpression="Tariff">
                        <ItemTemplate>
                            <asp:Label ID="lblTariff" Text='<%# Eval("Tariff") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtTariff" ReadOnly="false" Text='<%# Bind("Tariff") %>' Columns="35"
                                Rows="1" TextMode="SingleLine" MaxLength="50" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revTariff" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,50}$" ControlToValidate="txtTariff" Display="None"
                                ErrorMessage=" Field is greater than 50 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTariff" TargetControlID="revTariff"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvTariff" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtTariff" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid string" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTariff" TargetControlID="cvTariff"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Chelan No" SortExpression="ChelanNo">
                        <ItemTemplate>
                            <asp:Label ID="lblChelanNo" Text='<%# Eval("ChelanNo") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtChelanNo" ReadOnly="false" Text='<%# Bind("ChelanNo") %>' Columns="35"
                                Rows="1" TextMode="SingleLine" MaxLength="50" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revChelanNo" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,50}$" ControlToValidate="txtChelanNo" Display="None"
                                ErrorMessage=" Field is greater than 50 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevChelanNo" TargetControlID="revChelanNo"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvChelanNo" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtChelanNo" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid string" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvChelanNo" TargetControlID="cvChelanNo"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:CheckBox ID="chkStatus" Enabled="false" Checked='<%# Bind("Status") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <%--<asp:CommandField ShowDeleteButton="False" ShowEditButton="True" ShowInsertButton="False" />--%>
                </Fields>
                <EmptyDataTemplate>
                    <strong>No Product Supplement to show.</strong></EmptyDataTemplate>
            </asp:DetailsView>
            <br />
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--    <table cellpadding="2" cellspacing="2" border="0" width="100%">
        <tr>
            <td>
                Attachment 1 :
                <asp:FileUpload ID="fuAttachment1" EnableViewState="true" CssClass="xTextBox" runat="server">
                </asp:FileUpload>
                &nbsp;
                <asp:Button ID="btnAttch1" runat="server" CssClass="xTextBox" Text="Upload Attachment1"
                    OnClick="btnAttch1_Click" />
                &nbsp;
                <asp:Button ID="btnDownloadAttach1" runat="server" CssClass="xTextBox" Text="Download Attachment1"
                    OnClick="btnDownloadAttach1_Click" />
            </td>
        </tr>
        <tr>
            <td>
                Attachment 2 :
                <asp:FileUpload ID="fuAttachment2" EnableViewState="true" CssClass="xTextBox" runat="server">
                </asp:FileUpload>
                &nbsp;
                <asp:Button ID="btnAttch2" CssClass="xTextBox" runat="server" Text="upload Attachment2"
                    OnClick="btnAttch2_Click" />
                &nbsp;
                <asp:Button ID="btnDownloadAttach2" runat="server" CssClass="xTextBox" Text="Download Attachment2"
                    OnClick="btnDownloadAttach2_Click" />
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="4" border="0">
        <tr>
            <td>
                Product Image :
            </td>
            <td>
                Upload
                <asp:FileUpload EnableViewState="true" CssClass="xTextBox" ID="fuImageupload" runat="server">
                </asp:FileUpload>
                <asp:Button ID="btnUploadImage" Text="Upload Image" CausesValidation="false" CssClass="xTextBox"
                    runat="server" ToolTip="Upload Product Image" OnClick="btnUploadImage_Click" />
                &nbsp;
                <asp:Button ID="btnBack" Text="Back To List" CausesValidation="false" CssClass="xTextBox"
                    runat="server" ToolTip="Back to Product Lsit" OnClick="btnBack_Click" />
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <br />
                <asp:Image ID="pImage" runat="server" />
            </td>
        </tr>
    </table>--%>
    <asp:ObjectDataSource ID="objProductSuppliment" runat="server" OnUpdated="objProductSuppliment_Updated"
        TypeName="QI.BLL.WMS.ProductSuppliment" SelectMethod="GetProductSupplimentsProductSupplimentID"
        UpdateMethod="UpdateProductSuppliment">
        <UpdateParameters>
            <asp:Parameter Name="productSupplimentID" Type="Int64"></asp:Parameter>
            <asp:Parameter Name="productID" Type="String"></asp:Parameter>
            <asp:Parameter Name="productDesc" Type="String"></asp:Parameter>
            <asp:Parameter Name="categoryID" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="productTypeID" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="classID" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="productImage" Type="Object"></asp:Parameter>
            <asp:Parameter Name="uOM" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="height" Type="Decimal"></asp:Parameter>
            <asp:Parameter Name="width" Type="Decimal"></asp:Parameter>
            <asp:Parameter Name="length" Type="Decimal"></asp:Parameter>
            <asp:Parameter Name="sUOM1" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="sUOM2" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="sUOM3" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="factor1" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="factor2" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="factor3" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="grossWeight" Type="Decimal" />
            <asp:Parameter Name="grossWeight1" Type="Decimal" />
            <asp:Parameter Name="grossWeight2" Type="Decimal" />
            <asp:Parameter Name="grossWeight3" Type="Decimal" />
            <asp:Parameter Name="price" Type="Decimal" />
            <asp:Parameter Name="price1" Type="Decimal" />
            <asp:Parameter Name="price2" Type="Decimal" />
            <asp:Parameter Name="price3" Type="Decimal" />
            <asp:Parameter Name="price4" Type="Decimal" />
            <asp:Parameter Name="price5" Type="Decimal" />
            <asp:Parameter Name="bufferLevel" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="movementType" Type="String" />
            <asp:Parameter Name="attachment1" Type="String" />
            <asp:Parameter Name="attachment2" Type="String" />
            <asp:Parameter Name="countryOfOrigin" Type="String"></asp:Parameter>
            <asp:Parameter Name="barcode" Type="String"></asp:Parameter>
            <asp:Parameter Name="tariff" Type="String"></asp:Parameter>
            <asp:Parameter Name="chelanNo" Type="String"></asp:Parameter>
            <asp:Parameter Name="status" Type="Boolean"></asp:Parameter>
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate" />
            <asp:Parameter Name="cycleCountDays" Type="Int32"></asp:Parameter>
        </UpdateParameters>
        <SelectParameters>
            <asp:QueryStringParameter QueryStringField="vikatakavi" Name="productSupplimentID"
                Type="Int64"></asp:QueryStringParameter>
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objValidCountryList" runat="server" SelectMethod="GetValidCountries"
        TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objCategoryList" runat="server" SelectMethod="GetCategories"
        TypeName="QI.BLL.WMS.Category"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objClassOfGoodList" runat="server" SelectMethod="GetClassOfGoods"
        TypeName="QI.BLL.WMS.ClassOfGood"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objProductTypeList" runat="server" SelectMethod="GetProductTypes"
        TypeName="QI.BLL.WMS.ProductType"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objUnitOfMeasureList" runat="server" SelectMethod="GetUnitOfMeasures"
        TypeName="QI.BLL.WMS.UnitOfMeasure"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
        TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
    <%--<script language="javascript" type="text/javascript">


        setTimeout("tempFn();", 3000);

        function tempFn() {
            onUOMChange();
            setTimeout("tempFn();", 2000);
        }

        function onUOMChange() {

            if (document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureUOMList").value != "")
                hwl("");
            else
                hwlDefaults("");

            if (document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM1List").value == "") {
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot1").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor1").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM2List").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot2").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor2").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM3List").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot3").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor3").value = "";

                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtNetWeight").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtGrossWeight2").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtGrossWeight3").value = "";


                hwlDefaults("1"); hwlDefaults("2"); hwlDefaults("3");
            }
            else if (document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM2List").value == "") {
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot2").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor2").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM3List").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot3").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor3").value = "";

                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtGrossWeight2").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtGrossWeight3").value = "";
                hwlDefaults("2"); hwlDefaults("3");
            }
            else if (document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM3List").value == "") {
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM3List").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot3").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor3").value = "";

                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtGrossWeight3").value = "";
                hwlDefaults("3");
            }

            if (document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM1List").value != "" && document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM2List").value != "" && document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM3List").value != "") {
                var f1 = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor1").value;
                var f2 = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor2").value;
                var f3 = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor3").value;

                // var gw = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtGrossWeight").value;
                // var gw1 = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtGrossWeight1").value;
                // var gw2 = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtGrossWeight2").value;
                // var gw3 = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtGrossWeight3").value;  


                if (f1 == "")
                    f1 = 1;
                if (f2 == "")
                    f2 = 1;
                if (f3 == "")
                    f3 = 1;

                var t1 = parseInt(f1) * 1;
                var t2 = parseInt(f1) * parseInt(f2);
                var t3 = parseInt(f1) * parseInt(f2) * parseInt(f3);

                hwl("1"); hwl("2"); hwl("3");

                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot1").value = t1;
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot2").value = t2;
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot3").value = t3; ;

                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor1").value = f1;
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor2").value = f2;
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor3").value = f3;
            }
            else if (document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM1List").value != "" && document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM2List").value != "") {
                var f1 = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor1").value;
                var f2 = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor2").value;

                if (f1 == "")
                    f1 = 1;
                if (f2 == "")
                    f2 = 1;

                var t1 = parseInt(f1) * 1;
                var t2 = parseInt(f1) * parseInt(f2);

                hwl("1"); hwl("2");

                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot3").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor3").value = "";


                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot1").value = t1;
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot2").value = t2;
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor1").value = f1;
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor2").value = f2;

            }
            else if (document.getElementById("ctl00_MainContent_dtvProductSuppliment_ddlEditUnitOfMeasureSUOM1List").value != "") {
                var f1 = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor1").value;
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot2").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor2").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot3").value = "";
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor3").value = "";

                if (f1 == "")
                    f1 = 1;
                var t1 = parseInt(f1) * 1;

                hwl("1");

                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot1").value = t1;
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtFactor1").value = f1;

            }

        }


        function hwl(src) {

            var temp = "4";
            if (src != "")
                temp = parseInt(src) + 4;

            var h = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtHeight" + src).value;
            var w = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtWidth" + src).value;
            var l = document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtLength" + src).value;



            if (h == "" && w == "" && l == "") {
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot" + temp).value = "";
            }
            else if (h != "" && w != "" && l != "") {
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot" + temp).value = roundNumber(parseFloat(h) * parseFloat(w) * parseFloat(l));
            }
            else if (h != "" && w != "") {
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot" + temp).value = "0.00"; // roundNumber(parseFloat(h)* parseFloat(w));
            }
            else if (h != "" && l != "") {
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot" + temp).value = "0.00"; //roundNumber(parseFloat(h) * parseFloat(l));
            }
            else if (w != "" && l != "") {
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot" + temp).value = "0.00"; // roundNumber(parseFloat(w) * parseFloat(l));
            }
            else {
                document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot" + temp).value = "0.00";
            }
        }
        function hwlDefaults(src) {

            var temp = "4";
            if (src != "")
                temp = parseInt(src) + 4;

            document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtHeight" + src).value = "";
            document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtWidth" + src).value = "";
            document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtLength" + src).value = "";
            document.getElementById("ctl00_MainContent_dtvProductSuppliment_txtTot" + temp).value = "";
        }
    </script>--%>
</asp:Content>
