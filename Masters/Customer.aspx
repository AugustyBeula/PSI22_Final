<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" EnableEventValidation="false"
    CodeFile="Customer.aspx.vb" Inherits="Masters_Customer" Title="Customer" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="communicationdetails" Src="~/Usr_Ctrl/communicationdetails.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Master.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" Namespace="System.Web.UI" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='JavaScript' src="../js/Customer.js?v=6.9" type='text/javascript'></script>

    <script language='JavaScript' src="../js/ideavalidation.js" type='text/javascript'></script>

    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <style>
        div.show-image {
            position: relative;
            float: left;
            margin: 5px;
        }

            div.show-image:hover img {
                opacity: 0.5;
            }

            div.show-image:hover input {
                display: table-cell;
            }

            div.show-image input {
                position: absolute;
                display: none;
            }

                div.show-image input.update {
                    bottom: 0;
                    left: 0;
                    font-family: Verdana, Arial, Helvetica, sans-serif;
                    font-size: 10px;
                    background-color: #3C7EAE;
                    color: #FFFFFF;
                }

                div.show-image input.delete {
                    bottom: 0;
                    right: 0;
                    font-family: Verdana, Arial, Helvetica, sans-serif;
                    font-size: 10px;
                    background-color: #3C7EAE;
                    color: #FFFFFF;
                }

                div.show-image input.download {
                    bottom: 0;
                    left: 0;
                    width: 20px;
                    height: 20px;
                }

                div.show-image input.preview {
                    bottom: 0;
                    right: 0;
                    width: 20px;
                    height: 20px;
                }
    </style>
    <br />

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/CustomerService.asmx" />
        </Services>
        <Scripts>
            <%-- <asp:ScriptReference Path="~/js/Customer.js?v=1.1"></asp:ScriptReference>
            <asp:ScriptReference Path="~/js/ideavalidation.js"></asp:ScriptReference>--%>
        </Scripts>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" ChildrenAsTriggers="false"
        runat="server">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="600" align="center"
                border="0">
                <tbody>
                    <tr>
                        <td class="head">Customer
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="hidImage" runat="server" />
                                    <input id="hid_id" type="hidden" runat="server" />
                                    <input id="hidpopup" type="hidden" runat="server" />
                                    <input id="hid_CurrentBranch" type="hidden" runat="server" />
                                    <input id="HidOnlineBranch" type="hidden" runat="server" />
                                    <asp:HiddenField ID="HiddenSecondLevel" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidIndexValue" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidValueChange" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_DefaultValue" runat="Server"></asp:HiddenField>
                                    <input id="hid_propertyData" type="hidden" runat="server" />
                                    <input id="Hidden1" type="hidden" name="hidden" runat="server" />
                                    <input id="hid_attributeData" type="hidden" runat="server" />
                                    <input id="h_PropIds" type="hidden" runat="server" />
                                    <input id="h_PropIds2" type="hidden" runat="server" />
                                    <%--New Customer Approval Shajudheen 11-Dec-2013--%>
                                    <asp:HiddenField ID="hid_ExeName" runat="server" />
                                    <asp:HiddenField ID="hid_ExeID" runat="server" />
                                    <asp:HiddenField ID="hidAppUser" runat="server" />
                                    <asp:HiddenField ID="hidDate" runat="server" />
                                    <asp:HiddenField ID="hidApprovalFlag" runat="server" />
                                    <asp:HiddenField ID="hidBtnEvtFlag" runat="server" />
                                    <asp:HiddenField ID="hidUserApproval" runat="server" />
                                    <%--New Customer Approval Shajudheen 11-Dec-2013--%>
                                    <asp:HiddenField ID="hid_Imght" runat="server" />
                                    <asp:HiddenField ID="hid_ImgWidth" runat="server" />
                                    <input id="hid_ModID" type="hidden" runat="server" />
                                    <input id="hid_PImgURL" type="hidden" runat="server" />
                                    <asp:HiddenField ID="hidIsValidGST" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidStateCode" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGSTValidationError" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidcountryChange" runat="server" />
                                    <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="900" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <div>
                                                <ajaxToolkit:TabContainer ID="Tabs" runat="server" OnClientActiveTabChanged="SaveActiveTabIndex" ScrollBars="Vertical">
                                                    <ajaxToolkit:TabPanel runat="Server" CssClass="bor_table" Height="100%" ID="Panel1"
                                                        OnClientClick="PanelClick" ScrollBars="Vertical" HeaderText="Customer Details">
                                                        <ContentTemplate>
                                                            <table border="0" cellpadding="0" cssclass="bor_table" cellspacing="0" width="900">
                                                                <tr>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="900">
                                                                            <tr>
                                                                                <td width="500" valign="top">
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                                                        <tr>
                                                                                            <td height="20"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl" width="100">Name
                                                                                            </td>
                                                                                            <td width="255">
                                                                                                <asp:TextBox ID="txtName" runat="server" MaxLength="90" onkeyup="CustomerOnchange()"
                                                                                                    CssClass="txtbox" Width="250" TabIndex="1"></asp:TextBox>
                                                                                            </td>
                                                                                            <td width="75">
                                                                                                <asp:TextBox ID="txtCustomerId" runat="server" CssClass="txtbox_bold" Width="73"
                                                                                                    Enabled="false"></asp:TextBox>
                                                                                            </td>
                                                                                            <td width="70">
                                                                                                <div id="divActive" runat="server">
                                                                                                    <asp:CheckBox ID="chkActive" runat="server" CssClass="lblchkbox" Text="Active?" Enabled="false"
                                                                                                        Visible="false" TabIndex="2"></asp:CheckBox>
                                                                                                </div>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="10"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td style="padding-left: 35px;" colspan="4">
                                                                                                <usrctrl:communicationdetails ID="ctrlcommunicationdetails" runat="server"></usrctrl:communicationdetails>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                                <td width="400" valign="top">
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                                                        <tr>
                                                                                            <td height="20"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl_chk">Customer Match
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="2"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Panel ID="Panel4" runat="server" Height="215" Width="400" ScrollBars="Auto">
                                                                                                    <asp:ListBox ID="CustListBox" runat="server" Width="420" Height="215"></asp:ListBox>
                                                                                                </asp:Panel>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                                <td width="100" align="right" colspan="5">
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="100">
                                                                                        <tr>
                                                                                            <td height="20"></td>
                                                                                            <td align="center" valign="top" style="padding-top: 35px;">
                                                                                                <table>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:UpdatePanel ID="UplImage" runat="server" UpdateMode="Conditional">
                                                                                                                <ContentTemplate>
                                                                                                                    <asp:ImageButton ID="ImgBtnItem" runat="server" CssClass="hiddencol" Visible="False" OnClientClick="fnEnlargeView();"
                                                                                                                        ToolTip="Click to Zoom Image"></asp:ImageButton>
                                                                                                                    <div class="show-image" id="DivIMG" runat="server" visible="false" style="width: 70px">
                                                                                                                        <img id="Hvrimg" runat="server" style="width: 100%; height: 100%">
                                                                                                                            <asp:ImageButton ID="btnhvrimgdownload" runat="server" CssClass="download" ImageUrl="~/images/downloaded.png" OnClientClick="fnEnlargeSave();" ToolTip="Click here to Download the image" />

                                                                                                                            <asp:ImageButton ID="btnhvrimgview" runat="server" CssClass="preview" ImageUrl="~/images/view.png" OnClientClick="fnEnlargeView();" ToolTip="Click here to view the image" />
                                                                                                                        </img>
                                                                                                                    </div>
                                                                                                                </ContentTemplate>
                                                                                                            </asp:UpdatePanel>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="10"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center" colspan="3">
                                                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="20"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="900">
                                                                            <tr>
                                                                                <td width="500" valign="top">
                                                                                    <table border="0" cssclass="bor_table" cellpadding="0" cellspacing="0" width="500">
                                                                                        <tr>
                                                                                            <td class="subhead_communication" colspan="4" style="padding-left: 50px;">Registration Details
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="10"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl" width="120">TIN No / CST
                                                                                            </td>
                                                                                            <td colspan="3" width="380">
                                                                                                <asp:TextBox ID="txtTinNO" runat="server" MaxLength="50" CssClass="txtbox_no" Width="155"
                                                                                                    TabIndex="35"></asp:TextBox>&nbsp;/&nbsp;<asp:TextBox ID="txtCST" runat="server"
                                                                                                        MaxLength="50" CssClass="txtbox_no" Width="156" TabIndex="36"></asp:TextBox>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="5" colspan="4"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl" width="119">Branch
                                                                                            </td>
                                                                                            <td width="150">
                                                                                                <asp:DropDownList ID="comboBranch" runat="server" CssClass="txtbox" Width="138" TabIndex="39">
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                            <td class="lbl" width="75">Discount
                                                                                            </td>
                                                                                            <td class="lbl_dis" width="146">
                                                                                                <asp:TextBox ID="txtDiscount" onkeypress="return PrecessKeyDecimal(this,event)" runat="server"
                                                                                                    MaxLength="5" CssClass="txtbox_no" Width="97" TabIndex="40"></asp:TextBox>
                                                                                                %
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="5" colspan="4"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td colspan="4">
                                                                                                <div id="divForm17" runat="server">
                                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                                                                        <tr>
                                                                                                            <td width="80"></td>
                                                                                                            <td width="100">
                                                                                                                <asp:CheckBox ID="chkForm17" Text="Form17" onclick="fnform17Applied();" runat="server"
                                                                                                                    CssClass="lbl_chk" TabIndex="42"></asp:CheckBox>
                                                                                                            </td>
                                                                                                            <td width="200"></td>
                                                                                                            <td class="lbl" align="right" width="80">App From
                                                                                                            </td>
                                                                                                            <td width="150">
                                                                                                                <asp:TextBox ID="txtAppliedFromDate" TabIndex="43" runat="server" CssClass="txtbox_disable"
                                                                                                                    Enabled="false" MaxLength="50" BorderWidth="1px" Width="95"></asp:TextBox>&nbsp;
                                                                                                            </td>
                                                                                                            <td style="padding-bottom: 20px;">
                                                                                                                <div style="position: absolute" id="divdt" runat="server">
                                                                                                                    <button id="btnreqdt" class="btn" type="button" tabindex="44" causesvalidation="false">
                                                                                                                        ...</button>
                                                                                                                </div>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </div>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="5" colspan="4"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl">
                                                                                                <asp:Label ID="lblCountry" runat="server" Text="Country"></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:DropDownList ID="ddl_Country" runat="server" CssClass="txtbox" onchange="CountryChanged()" Width="150" TabIndex="42">
                                                                                                    <asp:ListItem Text="India" Value="1"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Overseas" Value="2"></asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                            <td class="lbl">
                                                                                                <asp:Label ID="lbl_states" runat="server" Text="State"></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:DropDownList ID="cboStates" runat="server" CssClass="txtbox" Width="161" TabIndex="43" onchange="fnStateChange();">
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                            <td></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="5" colspan="4"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="left" width="10"></td>
                                                                                            <td width="200">
                                                                                                <asp:CheckBox ID="chkGST" runat="server" CssClass="lblchkbox" Text="GST Exempted"
                                                                                                    TabIndex="44" onclick="FnChkGSTChanged();"></asp:CheckBox>
                                                                                            </td>
                                                                                            <td class="lbl" align="right">
                                                                                                <asp:Label ID="lbl_PanNo" runat="server" Text="PAN No"></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtPanNo" runat="server" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                                                                    MaxLength="10" CssClass="txtbox_no" Width="159" TabIndex="45"></asp:TextBox>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="5" colspan="4"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl">
                                                                                                <asp:Label ID="lblARN" runat="server" Text="ARN No"></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txt_ARNNo" TabIndex="46" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                                                                    runat="server" MaxLength="15" CssClass="txtbox " Width="159"></asp:TextBox>
                                                                                            </td>
                                                                                            <td class="lbl" align="right">
                                                                                                <asp:Label ID="lbl_GST" runat="server" Text="GST No"></asp:Label>
                                                                                            </td>

                                                                                            <td colspan="2">
                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="200">
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txt_GSTNo" TabIndex="47" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                                                                                runat="server" MaxLength="15" CssClass="txtbox " Width="159" onkeyup="GSTNoOnchange();"></asp:TextBox>
                                                                                                        </td>

                                                                                                        <td>
                                                                                                            <asp:Button ID="btnGSTValid" runat="server" Text="Validate" CssClass="btn" TabIndex="48" OnClientClick="fnGSTPopUp();" />
                                                                                                        </td>
                                                                                                        <td align="center">
                                                                                                            <div id="divProgress" style="position: absolute" runat="server">
                                                                                                                <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                                                                                                                    <ContentTemplate>
                                                                                                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                                                                                                            <ProgressTemplate>
                                                                                                                                <div id="processMessage">
                                                                                                                                    Validating…<br />
                                                                                                                                    <br />
                                                                                                                                    <img src="../images/Progress.gif" alt="" />
                                                                                                                                &nbsp;
                                                                                                                            </ProgressTemplate>
                                                                                                                        </asp:UpdateProgress>
                                                                                                                    </ContentTemplate>

                                                                                                                    <Triggers>
                                                                                                                        <asp:AsyncPostBackTrigger ControlID="btnGSTValid" EventName="Click"></asp:AsyncPostBackTrigger>
                                                                                                                    </Triggers>
                                                                                                                </asp:UpdatePanel>
                                                                                                            </div>
                                                                                                        </td>

                                                                                                    </tr>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>

                                                                                <%-- </tr>
                                                                        </table>
                                                                    </td>--%>
                                                                            </tr>


                                                                            <tr>
                                                                                <td height="5" colspan="4"></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="right">
                                                                                    <asp:Label ID="lbl_ProvisionalID" runat="server" Text="GST Provisional ID" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txt_ProvisionalID" TabIndex="49" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                                                        runat="server" MaxLength="15" CssClass="txtbox" Width="159"></asp:TextBox>
                                                                                </td>
                                                                                <td width="50"></td>
                                                                                <td width="50">
                                                                                    <div id="div2">
                                                                                        <asp:CheckBox ID="ChkProspect" TabIndex="50" runat="server" CssClass="lblchkbox"
                                                                                            Enabled="True" Checked="true" Text="IsProspect?" Visible="true"></asp:CheckBox>&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                                <%--</div>
                                                                                                 <div id="divDeem">--%>
                                                                                        <asp:CheckBox ID="chkDeemedExp" TabIndex="51" runat="server" CssClass="lblchkbox"
                                                                                            Enabled="True" Text="Deemed Export" Visible="true"></asp:CheckBox>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td height="5" colspan="4"></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="right">
                                                                                    <asp:Label ID="lblSchme" runat="server" Text="GST Bill Type" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:UpdatePanel ID="UpGstBill" runat="server" UpdateMode="Conditional">
                                                                                        <ContentTemplate>
                                                                                            <asp:DropDownList ID="DDLGSTBillType" runat="server" CssClass="txtbox" Width="250" onchange="GSTBillTypeChanged()"
                                                                                                Height="20" TabIndex="52">
                                                                                                <asp:ListItem Text="Select" Value="-1" Selected="True"></asp:ListItem>
                                                                                                <asp:ListItem Text="Regular" Value="1"></asp:ListItem>
                                                                                                <asp:ListItem Text="SEZ WO Payment" Value="2"></asp:ListItem>
                                                                                                <asp:ListItem Text="SEZ With Payment" Value="3"></asp:ListItem>
                                                                                                <asp:ListItem Text="WO Tax" Value="4"></asp:ListItem>
                                                                                                <asp:ListItem Text="With Tax" Value="5"></asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                        </ContentTemplate>
                                                                                    </asp:UpdatePanel>
                                                                                </td>
                                                                                <td align="right">
                                                                                    <asp:Label ID="lblledgergroup" runat="server" Text="Ledger Group" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:UpdatePanel ID="upLedgerGroup" runat="server" UpdateMode="Conditional">
                                                                                        <ContentTemplate>
                                                                                            <asp:DropDownList ID="DDLLedgerGroup" runat="server" CssClass="txtbox" Width="250"
                                                                                                Height="20" TabIndex="53">
                                                                                            </asp:DropDownList>
                                                                                        </ContentTemplate>
                                                                                    </asp:UpdatePanel>
                                                                                </td>
                                                                                <td colspan="2"></td>
                                                                            </tr>
                                                                            <%--  <tr>
                                                                                            <td colspan="4">
                                                                                                <div id="div2" runat="server">
                                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                                                                        <tr>
                                                                                                            <td class="lbl" width="119">
                                                                                                                Ledger Group</td>
                                                                                                            <td width="381">
                                                                                                                <asp:DropDownList ID="DDLLedgerGroup" runat="server" CssClass="txtbox" Width="335"
                                                                                                                    Height="20">
                                                                                                                </asp:DropDownList></td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </div>
                                                                                            </td>
                                                                                        </tr>--%>
                                                                            <tr>
                                                                                <td colspan="4">
                                                                                    <div class="hiddencol">
                                                                                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                                                            <tr>
                                                                                                <td class="lbl">Category
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="comboCategory" runat="server" CssClass="txtbox" Width="161"
                                                                                                        TabIndex="32">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                                <td class="lbl">Code
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtCode" runat="server" CssClass="txtbox_no" Enabled="False" Width="78"
                                                                                                        TabIndex="33"></asp:TextBox>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td height="5" colspan="4"></td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                    <td width="400" valign="top">
                                                                        <table>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:Panel ID="PanelApproval" runat="server">
                                                                                        <table cellspacing="0" cellpadding="0" width="400" align="center" border="0">
                                                                                            <tbody>
                                                                                                <tr>
                                                                                                    <td style="height: 20px" class="subhead_communication">Approval Details
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td colspan="2">
                                                                                                        <table id="TABLE2" cellspacing="0" cellpadding="0" width="400" align="center" border="0">
                                                                                                            <tbody>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Panel ID="Panel3" runat="server">
                                                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                                                                                                <tr>
                                                                                                                                    <td width="80"></td>
                                                                                                                                    <td width="100">
                                                                                                                                        <div id="div1">
                                                                                                                                            <asp:CheckBox ID="chkApproval" TabIndex="37" runat="server" CssClass="lblchkbox"
                                                                                                                                                OnClick="fnchkApprovalChanged();" Enabled="false" Text="Is Approved?" Visible="true"></asp:CheckBox>
                                                                                                                                        </div>
                                                                                                                                    </td>
                                                                                                                                    <td class="lbl" width="50">Date
                                                                                                                                    </td>
                                                                                                                                    <td width="170">
                                                                                                                                        <asp:TextBox ID="txtApprovedDate" runat="server" MaxLength="12" CssClass="txtbox_date"
                                                                                                                                            Enabled="false" BorderWidth="1px" TabIndex="38"></asp:TextBox>
                                                                                                                                    </td>
                                                                                                                                </tr>
                                                                                                                                <tr>
                                                                                                                                    <td colspan="4" height="5"></td>
                                                                                                                                </tr>
                                                                                                                                <tr>
                                                                                                                                    <td class="lbl" width="80">Approved By
                                                                                                                                    </td>
                                                                                                                                    <td colspan="3" width="320">
                                                                                                                                        <asp:TextBox ID="txtApprovedExe" runat="server" MaxLength="50" CssClass="txtbox"
                                                                                                                                            Enabled="false" BorderWidth="1px" TabIndex="40" Width="252"></asp:TextBox>
                                                                                                                                    </td>
                                                                                                                                </tr>
                                                                                                                                <tr>
                                                                                                                                    <td colspan="4" height="5"></td>
                                                                                                                                </tr>

                                                                                                                            </table>
                                                                                                                        </asp:Panel>
                                                                                                                    </td>
                                                                                                                </tr>

                                                                                                            </tbody>
                                                                                                        </table>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </tbody>
                                                                                        </table>
                                                                                    </asp:Panel>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <tr>
                                                                                    <td height="5" colspan="4"></td>
                                                                                </tr>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <table>
                                                                                        <tr>
                                                                                            <td class="lbl" width="80">Ideatec Incharge

                                                                                            </td>
                                                                                            <td colspan="4" width="400" class="lbl_rht">
                                                                                                <usrctrl:SearchList ID="usrctrlIdeatecIncharge" TabIndex="54" runat="server" DelayTime="250" ListHeight="200" UsrCtrlWidth="253" UsrCtrlMaxLength="50" WebFunctionName="GetExeData"
                                                                                                    WebServiceName="CustomerService"></usrctrl:SearchList>

                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>


                                                                            </tr>
                                                                        </table>


                                                                        <asp:Panel ID="Panel5" runat="server">
                                                                            <table cellspacing="0" cellpadding="0" width="400" align="center" border="0">
                                                                                <tbody>
                                                                                    <%--<tr>
                                 <td width="100">
                                     <div id="div2">
                                         <asp:CheckBox ID="ChkProspect" TabIndex="2" runat="server" CssClass="lblchkbox" Enabled="True"
                                             Checked="true" Text="IsProspect" Visible="true"></asp:CheckBox>
                                     </div>
                                 </td>
                             </tr>--%>
                                                                                    <tr>
                                                                                        <td colspan="4" height="5"></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td width="400" valign="top">
                                                                                            <table cellspacing="0" cellpadding="0" width="400" align="center" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td class="lbl_chk">GST No Match
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td height="2"></td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Panel ID="pnlGSTNo" runat="server" Height="215" Width="400" ScrollBars="Auto">
                                                                                                                <asp:ListBox ID="GSTINListBox" runat="server" Width="420" Height="215"></asp:ListBox>
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </asp:Panel>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                            </td>
                                                            </tr>
                                                            </table>                                                       
                                                        </ContentTemplate>
                                                    </ajaxToolkit:TabPanel>
                                                    <ajaxToolkit:TabPanel runat="Server" ID="Panel2" CssClass="bor_table" HeaderText="Customer Property Details"
                                                        OnClientClick="PanelClick">
                                                        <ContentTemplate>
                                                            <table cellspacing="0" cellpadding="0" cssclass="bor_table" width="500" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td width="30"></td>
                                                                        <td>
                                                                            <table cellspacing="0" cellpadding="0" cssclass="bor_table" width="470" border="0">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td height="10" colspan="2"></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="lbl">Customer Property Group
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="cboPropertyGroup" TabIndex="5" runat="server" onChange="LoadProperties()"
                                                                                                CssClass="txtbox" Width="180">
                                                                                            </asp:DropDownList>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td height="10" colspan="2"></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table cellspacing="0" cellpadding="0" cssclass="bor_table" width="420" align="center"
                                                                                                border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td style="height: 20px" class="subhead_item">Properties
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td colspan="2">
                                                                                                            <table id="TABLE1" class="bor_table" cellspacing="0" cellpadding="0" width="420"
                                                                                                                align="center" border="0">
                                                                                                                <tbody>
                                                                                                                    <tr>
                                                                                                                        <td>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace1" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="15"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty1" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD88"></td>
                                                                                                                                            <td id="TD25" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName1" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td align="left" width="150">
                                                                                                                                                <asp:Panel ID="divdd1" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm1" class="txtbox"
                                                                                                                                                        tabindex="6" contenteditable="true" onchange="PropertiesOnChange(1)" name="select"
                                                                                                                                                        runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum1" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber1" class="txtbox" tabindex="6"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(1)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt1" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText1" class="txtbox" tabindex="6"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(1)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail1" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData1" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode1" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace2" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty2" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD79"></td>
                                                                                                                                            <td id="TD33" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName2" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD32" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd2" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm2" class="txtbox"
                                                                                                                                                        tabindex="7" onchange="PropertiesOnChange(2)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum2" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber2" class="txtbox" tabindex="7"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(2)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt2" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText2" class="txtbox" tabindex="7"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(2)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail2" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData2" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode2" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace3" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty3" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD81"></td>
                                                                                                                                            <td id="TD48" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName3" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD41" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd3" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm3" class="txtbox"
                                                                                                                                                        tabindex="8" onchange="PropertiesOnChange(3)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum3" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber3" class="txtbox" tabindex="8"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(3)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt3" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText3" class="txtbox" tabindex="8"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(3)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail3" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData3" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode3" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace4" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty4" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD86"></td>
                                                                                                                                            <td id="TD2" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName4" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD10" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd4" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm4" class="txtbox"
                                                                                                                                                        tabindex="9" onchange="PropertiesOnChange(4)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum4" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber4" class="txtbox" tabindex="9"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(4)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt4" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText4" class="txtbox" tabindex="9"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(4)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail4" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData4" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode4" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace5" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty5" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD84"></td>
                                                                                                                                            <td id="TD24" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName5" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD22" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd5" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm5" class="txtbox"
                                                                                                                                                        tabindex="10" onchange="PropertiesOnChange(5)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum5" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber5" class="txtbox" tabindex="10"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(5)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt5" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText5" class="txtbox" tabindex="10"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(5)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail5" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData5" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode5" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace6" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty6" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD80"></td>
                                                                                                                                            <td id="TD26" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName6" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD35" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd6" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm6" class="txtbox"
                                                                                                                                                        tabindex="11" onchange="PropertiesOnChange(6)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum6" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber6" class="txtbox" tabindex="11"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(6)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt6" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText6" class="txtbox" tabindex="11"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(6)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail6" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData6" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode6" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace7" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty7" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD85"></td>
                                                                                                                                            <td id="TD47" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName7" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD7" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd7" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm7" class="txtbox"
                                                                                                                                                        tabindex="12" onchange="PropertiesOnChange(7)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum7" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber7" class="txtbox" tabindex="12"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(7)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt7" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText7" class="txtbox" tabindex="12"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(7)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail7" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData7" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode7" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace8" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty8" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td></td>
                                                                                                                                            <td class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName8" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD4" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd8" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm8" class="txtbox"
                                                                                                                                                        tabindex="13" onchange="PropertiesOnChange(8)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum8" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber8" class="txtbox" tabindex="13"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(8)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt8" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText8" class="txtbox" tabindex="13"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(8)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail8" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData8" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode8" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace9" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty9" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td></td>
                                                                                                                                            <td width="160">
                                                                                                                                                <asp:Label ID="lblName9" runat="server" CssClass="lbl_property2"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD23" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd9" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm9" class="txtbox"
                                                                                                                                                        tabindex="14" onchange="PropertiesOnChange(9)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum9" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber9" class="txtbox" tabindex="14"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(9)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt9" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText9" class="txtbox" tabindex="14"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(9)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail9" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData9" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode9" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace10" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty10" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td></td>
                                                                                                                                            <td width="160">
                                                                                                                                                <asp:Label ID="lblName10" runat="server" CssClass="lbl_property2"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD28" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd10" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm10" class="txtbox"
                                                                                                                                                        tabindex="15" onchange="PropertiesOnChange(10)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum10" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber10" class="txtbox" tabindex="15"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(10)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt10" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText10" class="txtbox" tabindex="15"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(10)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail10" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData10" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode10" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: table-cell" ID="pnlspace11" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                </tbody>
                                                                                                            </table>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                            </td>
                                                            </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </ajaxToolkit:TabPanel>
                                                </ajaxToolkit:TabContainer>
                                            </div>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>

                    <!-- Pop UP -->

                    <tr>
                        <td>

                            <asp:UpdatePanel ID="upnlGSTVerification" runat="server" ChildrenAsTriggers="false"
                                UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlGSTVerification" runat="server" CssClass="CollectionPlan">
                                        <table border="0" cellpadding="0" cellspacing="0" width="700" class="bor_table">
                                            <tr>
                                                <td class="head">GST Number Verification
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" align="center">
                                                        <tr>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpnlgvGST" runat="server" ChildrenAsTriggers="false"
                                                                    UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <div id="PnlGrid" runat="server">
                                                                            <dx:ASPxGridView ID="gv_GST" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_GST"
                                                                                EnableCallBacks="true" Settings-ShowStatusBar="Visible"
                                                                                Settings-ShowFooter="true" SettingsBehavior-AllowSort="false" Width="700">
                                                                                <Styles AlternatingRow-CssClass="grd_altcolrs" Row-CssClass="grd_content" Header-CssClass="grd_head"
                                                                                    Footer-CssClass="grd_head">
                                                                                </Styles>
                                                                                <SettingsPager Mode="ShowAllRecords">
                                                                                </SettingsPager>

                                                                                <Columns>
                                                                                    <dx:GridViewDataColumn Caption="Description" FieldName="Name">
                                                                                    </dx:GridViewDataColumn>
                                                                                    <dx:GridViewDataColumn Caption="Data" FieldName="Value">
                                                                                    </dx:GridViewDataColumn>
                                                                                </Columns>

                                                                            </dx:ASPxGridView>
                                                                        </div>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                </td>

                                            </tr>

                                            <tr>
                                                <td height="20"></td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <asp:Label ID="lblGSTVerification" runat="server" Text="GST number not found" Font-Bold="true"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="20">
                                                    <asp:HiddenField ID="hidPostBack" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidColseGrid" runat="Server"></asp:HiddenField>
                                                </td>
                                            </tr>


                                            <tr>
                                                <td>
                                                    <table align="center" border="0" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td>
                                                                <input id="btnAccept" class="btn" onclick="fnAccept();" type="button" value="Accept"
                                                                    runat="Server" tabindex="94" />
                                                            </td>
                                                            <td width="20px"></td>

                                                            <td>
                                                                <input id="btnCancel" class="btn" onclick="fnCancel();" type="button" value="Cancel"
                                                                    runat="Server" tabindex="94" />
                                                            </td>

                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="20" colspan="3"></td>
                                            </tr>

                                        </table>

                                    </asp:Panel>
                                </ContentTemplate>

                            </asp:UpdatePanel>

                        </td>
                    </tr>

                    <!--End PopUp--->

                    <table align="center">
                        <tr>
                            <td>
                                <tr>
                                    <td align="center">
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </td>
                        </tr>
                    </table>
                    <tr>
                        <td align="center">
                            <asp:Button ID="BtnSaveCredit" runat="server" Text="Save & Credit Approval" CssClass="hiddencol"
                                Width="160" OnClientClick="fnSave_CreditApproval()" ondblclick="fndblsave();" />
                        </td>
                    </tr>
                    <table align="center">
                        <tr>
                            <td>
                                <tr>
                                    <td align="center">
                                        <asp:Button ID="BtnManageimg" class="btn" runat="server" Text="Manage Image" OnClientClick="return fnManageImage();"></asp:Button>
                                    </td>
                                </tr>
                            </td>
                        </tr>
                    </table>
                    <tr>
                        <td height="20"></td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
