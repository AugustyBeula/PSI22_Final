<%@ Page Language="VB" AutoEventWireup="false" CodeFile="PDFViewer.aspx.vb" Inherits="FA_PDFViewer" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PDFViewer</title>



    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css">


    <%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>


    <style>
        /* Dim background overlay */
        .overlay {
            display: none; /* Hidden by default */
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.6);
            z-index: 1000;
        }

        /* Center popup panel */
        .popup-panel {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            background: white;
            border-radius: 10px;
            box-shadow: 0 0 15px rgba(0,0,0,0.4);
            z-index: 1001;
            padding: 10px;
        }

        /* Close button */
        .close-btn {
            position: absolute;
            top: 5px;
            right: 10px;
            font-size: 18px;
            color: #333;
            cursor: pointer;
        }

        iframe {
            border: none;
        }

        .close-btn i {
            color: #dc3545; /* red color */
            font-size: 24px;
            transition: transform 0.2s ease;
        }

            .close-btn i:hover {
                transform: scale(1.2);
            }

        .auto-style1 {
            width: 122px;
        }

        .hiddencol {
            display: none;
        }

        .viscol {
            display: table-cell;
        }

        #pdfContainer {
            width: 850px;
            height: 1100px;
            overflow: auto; /* 🔥 keeps content inside */
            border: 1px solid #ccc;
        }

        #pdfWrapper {
            transform-origin: top left; /* 🔥 prevents drifting */
        }
    </style>
    
    <%--   <script type="text/javascript">
       function closeTemplatePopupReq() {
           

           // close the popup panel
           var panel = document.getElementById("<%= pnltemplate.ClientID %>");
        if (panel) panel.style.display = "none";

        // trigger hidden field postback
        var hidden = document.getElementById("<%= hidTemplate.ClientID %>");
        if (hidden) hidden.value = new Date().getTime();

        __doPostBack("<%= hidTemplate.ClientID %>", "");
    }
</script>--%>
</head>
<body>
    <script type="text/javascript" language="javascript" src="../js/datetimepicker.js"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <%--<script language='javascript' src="../js/calendar-setup.js?v=1" type="text/javascript"></script>--%>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script type="text/javascript" lang="javascript" src="../js/ideavalidation.js?v=1"></script>
    <script lang="javascript" src="../js/PDFViewer.js?v=1.62" type="text/javascript"></script>
    <script type="text/javascript" lang="javascript" src="../js/sweetalert2@11.js"></script>
     <script language='javascript' src="../js/sweetalert2@11.js"></script>


    <link href="../css/stylz.css" rel="stylesheet" type="text/css" />
    <link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />
    <link href="../css/calendar-win2k-cold-1.css" rel="stylesheet" type="text/css" />
    <link href="../css/stylz_rept.css" rel="stylesheet" />
    <form id="form1" runat="server" autocomplete="off">

        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/webservice/VoucherService.asmx"></asp:ServiceReference>

            </Services>
        </asp:ScriptManager>
        <asp:HiddenField runat="server" ID="hidTemplate" />
        <asp:HiddenField ID="hidGUID" runat="Server"></asp:HiddenField>
        <asp:HiddenField ID="HidFileId" runat="Server"></asp:HiddenField>
        <asp:HiddenField ID="Hidvoucher" runat="server" />
        <asp:HiddenField ID="hidCreditAmt" runat="server" />
        <asp:HiddenField ID="hiddebitAmt" runat="server" />
        <asp:HiddenField ID="hidcurdate" runat="server" />
        <asp:UpdatePanel ID="upnlhid" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
        <asp:HiddenField ID="hidSupplierID" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hidSupplierName" runat="server"></asp:HiddenField>

            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:HiddenField ID="hidSupplierSelect" runat="server" />
        <asp:HiddenField ID="hidSupplierclear" runat="server" />


        <asp:HiddenField ID="hidFiledata" runat="server" />
        <asp:HiddenField ID="hidCreditLadgerName" runat="server" />
        <asp:HiddenField ID="hidCreditLadgerId" runat="server" />
        <asp:HiddenField ID="hidCredittotal" runat="server" />
        <asp:HiddenField ID="hidDebitLadgerName" runat="server" />
        <asp:HiddenField ID="hidDebitLadgerId" runat="server" />

        <%-- PV--%>
        <asp:HiddenField ID="hidPVCreditLadgerName" runat="server" />
        <asp:HiddenField ID="hidPVCreditLadgerId" runat="server" />
        <asp:HiddenField ID="hidPVDebitLadgerName" runat="server" />
        <asp:HiddenField ID="hidPVDebitLadgerId" runat="server" />
        <asp:HiddenField ID="hidPVCreditAmt" runat="server" />
        <asp:HiddenField ID="hidPVdebitAmt" runat="server" />
        <asp:HiddenField ID="hidvouchertype" runat="server" />
        <%-- PV--%>


        <%-- TDS--%>
        <asp:HiddenField ID="hidTDSCreditLadgerName" runat="server" />
        <asp:HiddenField ID="hidTDSCreditLadgerId" runat="server" />
        <asp:HiddenField ID="hidTDSDebitLadgerName" runat="server" />
        <asp:HiddenField ID="hidTDSDebitLadgerId" runat="server" />
        <asp:HiddenField ID="hidTDSCreditAmt" runat="server" />
        <asp:HiddenField ID="hidTDSdebitAmt" runat="server" />
        <asp:HiddenField ID="hidid" runat="server" />
        <asp:HiddenField ID="hidTotalamt" runat="server" />
        <asp:HiddenField ID="hidPvTotalamt" runat="server" />
        <asp:HiddenField ID="hidTdsTotalamt" runat="server" />

        <asp:HiddenField ID="hidPaymentvouchertypeid" runat="server" />
        <asp:HiddenField ID="hidtdspayabletypeid" runat="server" />
        <asp:HiddenField ID="HidTDSPayableLedgerid" runat="server" />
        <asp:HiddenField ID="hidPrevSupplierID" runat="server" />
        <asp:HiddenField ID="hidGID" runat="server" />
        <asp:HiddenField ID="hiddate" runat="server" />
        <asp:HiddenField ID="hidStartDt" runat="server" />
        <asp:HiddenField ID="hidEndDt" runat="server" />

        <asp:HiddenField ID="hidSupplieridPre" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hidSuppliernamePre" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="HidSupplierBR" runat="server" />


        <asp:HiddenField ID="HidcreditBR" runat="server" />
        <asp:HiddenField ID="hiddebitBR" runat="server" />
        <asp:HiddenField ID="HidPVCreditBR" runat="server" />

        <asp:HiddenField ID="hidFA_LedgerType" runat="server" />
        <asp:HiddenField ID="HidErrorOccur" runat="server" />
        <asp:HiddenField ID="HidRights" runat="server" />
           <asp:HiddenField ID="HidclientConfirm" runat="server" />
        <asp:HiddenField ID="HidPostBack" runat="server" />


        <%-- TDS--%>
        <div>
            <script type="text/javascript">

                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    if (args.get_error()) {
                        alert(args.get_error().message); // ✅ shows real error
                        args.set_errorHandled(true);
                    }
                });
            </script>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" ChildrenAsTriggers="False"
                UpdateMode="Conditional">
                <ContentTemplate>
                    <table align="center" border="1" style="background-color: Scrollbar">
                        <%-- <tr>
                <td>
                 <button type="button" id="btnct" runat="server" class="btn hiddencol" onclick="openTemplateWindow()">Choose templates</button>

                </td>

            </tr>--%>
                        <tr style="border-color: transparent">
                            <td></td>
                        </tr>
                        <tr>
                            <asp:Panel ID="pnlpdfprev" runat="server">
                                <td style="vertical-align: top;">
                                    <button onclick="zoomIn()">+</button>
                                    <button onclick="zoomOut()">−</button>

                                    <div id="pdfContainer">
                                        <div id="pdfWrapper">
                                            <iframe id="pdfPreview" width="850" height="1100" runat="server" data-loaded="0"></iframe>
                                        </div>

                                    </div>


                                    <%-- <div id="imageContainer">
                                    <div id="imageWrapper">
                                        <iframe id="pdfPreview" width="800" height="1000" data-loaded="0"></iframe>
                                    </div>
                                </div>--%>
                                </td>
                            </asp:Panel>
                            <asp:Panel ID="pnlpdfprev1" runat="server">
                                <td>

                                    <iframe id="pdfPreview1" width="1500px" height="1000px"></iframe>

                                </td>
                            </asp:Panel>
                            <td style="vertical-align: top; background: #d3eff5; background: linear-gradient(90deg,rgba(215, 243, 250, 1) 100%, rgba(39, 43, 43, 0.61) 86%, rgba(0, 212, 255, 1) 50%); border-bottom-color: aliceblue; border-radius: 5px; padding-top: 25px">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="False"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>

                                        <table width="700" align="center" style="align-items: flex-start; padding-left: 50px;">


                                            <tr>

                                                <td class="auto-style1">Voucher Classification  </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlVochClass" TabIndex="1" OnSelectedIndexChanged="ddlVochClass_SelectedIndexChanged" onchange="fnclear_voucher()"
                                                        runat="server" CssClass="txtbox_big" Width="230" AutoPostBack="true">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Purchase Receipt" Value="1"> </asp:ListItem>
                                                        <asp:ListItem Text="Asset Purchase" Value="2"> </asp:ListItem>
                                                        <asp:ListItem Text="Expenses" Value="3"> </asp:ListItem>

                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>

                                                <td class="auto-style1">GST  </td>
                                                <td>
                                                    <asp:DropDownList ID="DDlGST" TabIndex="2" OnSelectedIndexChanged="DDlGST_SelectedIndexChanged" AutoPostBack="true"
                                                        runat="server" CssClass="txtbox_big" Width="230">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Yes" Value="1"> </asp:ListItem>
                                                        <asp:ListItem Text="No" Value="2"> </asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>

                                                <td class="auto-style1">TDS  </td>
                                                <td> 
                                                    <asp:DropDownList ID="DDlTds" TabIndex="3" OnSelectedIndexChanged="DDlTds_SelectedIndexChanged"  AutoPostBack="true"
                                                        runat="server" CssClass="txtbox_big" Width="230">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Yes" Value="1"> </asp:ListItem>
                                                        <asp:ListItem Text="No" Value="2"> </asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>

                                                <td class="auto-style1">Payment Type  </td>
                                                <td>
                                                    <asp:DropDownList ID="DDlType" TabIndex="4" OnSelectedIndexChanged="DDlType_SelectedIndexChanged" AutoPostBack="true"
                                                        runat="server" CssClass="txtbox_big" Width="230">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Credit" Value="1"> </asp:ListItem>
                                                        <asp:ListItem Text="Paid" Value="2"> </asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <asp:Panel ID="pnlsupplier" runat="server" CssClass="hiddencol">
                                                        <table cellspacing="0" cellpadding="0" width="350" border="0">
                                                            <tr>
                                                                <td class="auto-style1">Supplier</td>
                                                                <td width="350" colspan="3" style="padding-left: 70px">
                                                                    <table cellspacing="0" cellpadding="0" width="350" border="0">
                                                                        <tbody>
                                                                            <tr>
                                                                                <td width="285">
                                                                                    <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="5" runat="server" MaxLength="50"
                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierselected();"
                                                                                        ValidateJsFn="fnSupplierValidate();" WebServiceName="SearchList" WebFunctionName="GetSuppData"></usrctrl:SearchList>
                                                                                </td>
                                                                                <td>
                                                                                    <input id="btnSearch" class="btn" tabindex="6" onclick="fnSupplierSearch(1);" type="button" visible="false"
                                                                                        value="..." runat="server" />
                                                                                </td>
                                                                                <td>
                                                                                    <input id="btnnew" class="btn" tabindex="7" onclick="fnSupplierSearch(2);" type="button"
                                                                                        value="New" runat="server" />
                                                                                </td>
                                                                            </tr>
                                                                        </tbody>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>


                                            <tr>
                                                <td height="5px"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <asp:Panel ID="pnlfields" CssClass="hiddencol" runat="server">
                                                        <table>
                                                            <tr>
                                                                <td class="auto-style1">Voucher Type
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="cboVoucherType" TabIndex="8" runat="server" Width="230" OnTextChanged="cboVoucherType_TextChanged" AutoPostBack="true" CssClass="txtbox">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td></td>
                                                            </tr>

                                                            <tr>

                                                                <td class="auto-style1">Template  </td>
                                                                <td>
                                                                    <asp:UpdatePanel ID="upnlTemplate" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                               <asp:DropDownList ID="cboTemplate" onchange="fnTemplateChange();" TabIndex="9"
       runat="server" CssClass="txtbox_big" Width="230">
   </asp:DropDownList>
                                                                        </contenttemplate>                                                                            
                                                                    </asp:UpdatePanel>
                                                                 
                                                                </td>

                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">Date  </td>
                                                                <td width="195">

                                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" RenderMode="Inline" ChildrenAsTriggers="False"
                                                                        UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <table>
                                                                                <tr>
                                                                                    <td>
                                                                                        <%--<asp:TextBox ID="txtDate" TabIndex="10" runat="server" CssClass="txtbox_disable" ReadOnly="True"
                                                                                            MaxLength="50" BorderWidth="1px" Enabled="false"></asp:TextBox>&nbsp;--%>
                                                                                        <asp:TextBox ID="txtDate" runat="server" ReadOnly="True" CssClass="txtbox_disable"></asp:TextBox>
                                                                                    </td>
                                                                                    <td style="padding-bottom: 20px;">
                                                                                        <div style="position: absolute" id="divdt" runat="server">
                                                                                            <%--   <button id="btndt" class="btn" tabindex="11" type="button"  causesvalidation="false">
                                                                                                ...</button>--%>

                                                                                            <button id="btndt" runat="server" class="btn" tabindex="11" type="button">...</button>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">Ref
                                                                </td>
                                                                <td width="326">
                                                                    <asp:TextBox ID="txtRef" TabIndex="12" runat="server" MaxLength="50" Width="258" CssClass="txtbox"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>

                                                                <asp:Panel ID="pnlCredit" runat="server" HorizontalAlign="left" CssClass="ScrollGrid_header">
                                                                    <td class="auto-style1">Credit</td>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                            <tr>
                                                                                <td align="left">

                                                                                    <asp:GridView ID="gvwCredit" runat="server" AutoGenerateColumns="False" 
                                                                                        ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px" OnRowCommand="gvwCredit_RowCommand"
                                                                                        OnRowDeleting="gvwCredit_RowDeleting">
                                                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                        <Columns>
                                                                                            <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                        MaxLength="5" TabIndex="14" Height="20" AutoPostBack="false">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>

                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                <ItemTemplate>
                                                                                                    <usrctrl:SearchList ID="usrctrlcreditledgers" TabIndex="0" runat="server" MaxLength="50"
                                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="creditledgerselected(this);"
                                                                                                        ValidateJsFn="fnledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                </ItemTemplate>
                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                        <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>

                                                                                            <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" AutoPostBack="true" OnTextChanged="txtAmount_TextChanged" onkeyup="fnAmountchange(this);"
                                                                                                        MaxLength="9" TabIndex="0" Height="20" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                    </asp:TextBox>

                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                        <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="RequiresBR" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtRequiresBR" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                        MaxLength="5" TabIndex="14" Height="20" AutoPostBack="false">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>

                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="New">
                                                                                                <ItemTemplate>
                                                                                                    <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="0"
                                                                                                        UseSubmitBehavior="false"
                                                                                                        runat="server" Text="New" />
                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                        <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f"></asp:CommandField>

                                                                                        </Columns>
                                                                                    </asp:GridView>

                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </asp:Panel>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>

                                                                <asp:Panel ID="pnlDebit" runat="server" HorizontalAlign="left" CssClass="ScrollGrid_header">
                                                                    <td class="auto-style1">Debit</td>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                            <tr>
                                                                                <td align="left">

                                                                                    <asp:GridView ID="gvwDebit" runat="server" AutoGenerateColumns="False" OnRowCommand="gvwDebit_RowCommand" OnRowDeleting="gvwDebit_RowDeleting" 
                                                                                        ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px">
                                                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                        <Columns>
                                                                                            <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                        MaxLength="5" TabIndex="20" Height="20" AutoPostBack="false">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>

                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                <ItemTemplate>
                                                                                                    <usrctrl:SearchList ID="usrctrldebitledgers" TabIndex="0" runat="server" MaxLength="50"
                                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="Debitledgerselected(this);"
                                                                                                        ValidateJsFn="fnDebitledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                </ItemTemplate>


                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                        <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>

                                                                                            <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtdebitAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" OnTextChanged="txtAmount_TextChangeddebit"
                                                                                                        onkeyup="fnAmountDebitchange(this);" MaxLength="9" TabIndex="0" Height="20" AutoPostBack="true" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                        <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="RequiresBR" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtdebitRequiresBR" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                        MaxLength="5" TabIndex="0" Height="20" AutoPostBack="false">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>

                                                                                            </asp:TemplateField>

                                                                                            <asp:TemplateField HeaderText="New">
                                                                                                <ItemTemplate>
                                                                                                    <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="0"
                                                                                                        UseSubmitBehavior="false"
                                                                                                        runat="server" Text="New" />
                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                        <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f"></asp:CommandField>
                                                                                        </Columns>
                                                                                    </asp:GridView>

                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </asp:Panel>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">Narration</td>
                                                                <td>
                                                                    <asp:TextBox ID="txtnar" runat="server" TextMode="MultiLine" Width="260" TabIndex="25"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <%--  <asp:Panel ID="Pnlgstno" runat="server" >--%>
                                                                <td class="auto-style1">
                                                                    <asp:Label runat="server" ID="lblGSTno" Text="GST No" class="auto-style1"></asp:Label>
                                                                </td>
                                                                <td width="326">
                                                                    <asp:TextBox ID="txtGSTNO" TabIndex="26" runat="server" MaxLength="15" Width="258" Enabled="false" CssClass="txtbox"></asp:TextBox>
                                                                </td>
                                                                <%--   </asp:Panel>--%>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="4">
                                                                    <asp:Panel ID="PnlPVLinklbl" runat="server" HorizontalAlign="left" CssClass="hiddencol">
                                                                        <table>
                                                                            <tr>
                                                                                <td>

                                                                                    <td colspan="4" align="center">
                                                                                        <b>Payment Voucher</b>
                                                                                    </td>

                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td height="10px"></td>
                                                                            </tr>
                                                                            <tr>

                                                                                <asp:Panel ID="pnlPvlinkcredit" runat="server" HorizontalAlign="left" CssClass="ScrollGrid_header">
                                                                                    <td class="auto-style1">Credit</td>
                                                                                    <td>
                                                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                            <tr>
                                                                                                <td align="left">

                                                                                                    <asp:GridView ID="gvPVCredit" runat="server" AutoGenerateColumns="False" 
                                                                                                        ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px" OnRowCommand="gvPVCredit_RowCommand" OnRowDeleting="gvPVCredit_RowDeleting">
                                                                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                                        <Columns>
                                                                                                            <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                        MaxLength="5" TabIndex="28" Height="20" AutoPostBack="false">
                                                                                                                    </asp:TextBox>
                                                                                                                </ItemTemplate>

                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                                <ItemTemplate>
                                                                                                                    <usrctrl:SearchList ID="usrctrlPVcreditledgers" TabIndex="0" runat="server" MaxLength="50"
                                                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="PVcreditledgerselected(this);"
                                                                                                                        ValidateJsFn="fnPVledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch_JandP"></usrctrl:SearchList>

                                                                                                                </ItemTemplate>
                                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                        <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>

                                                                                                            <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="fnPVAmountchange(this); return fn_AllowonlyNumeric(this,event);" AutoPostBack="true" OnTextChanged="txtPVAmount_TextChanged" Onkeyup="fnPVAmountchange(this);"
                                                                                                                        MaxLength="9" TabIndex="0" Height="20" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                                    </asp:TextBox>

                                                                                                                </ItemTemplate>
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                                        <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField HeaderText="RequiresBR" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtPVcreditRequiresBR" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                        MaxLength="5" TabIndex="0" Height="20" AutoPostBack="false">
                                                                                                                    </asp:TextBox>
                                                                                                                </ItemTemplate>

                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField HeaderText="New">
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="0"
                                                                                                                        UseSubmitBehavior="false"
                                                                                                                        runat="server" Text="New" />
                                                                                                                </ItemTemplate>
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                        <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f"></asp:CommandField>

                                                                                                        </Columns>
                                                                                                    </asp:GridView>

                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </asp:Panel>
                                                                            </tr>
                                                                            <tr>
                                                                                <td height="10px"></td>
                                                                            </tr>
                                                                            <tr>

                                                                                <asp:Panel ID="pnlPvdebit" runat="server" HorizontalAlign="left" CssClass="ScrollGrid_header">
                                                                                    <td class="auto-style1">Debit</td>
                                                                                    <td>
                                                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                            <tr>
                                                                                                <td align="left">

                                                                                                    <asp:GridView ID="gvPVdebit" runat="server" AutoGenerateColumns="False" OnRowCommand="gvPVdebit_RowCommand" OnRowDeleting="gvPVdebit_RowDeleting" 
                                                                                                        ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px">
                                                                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                                        <Columns>
                                                                                                            <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                        MaxLength="5" TabIndex="34" Height="20" AutoPostBack="false">
                                                                                                                    </asp:TextBox>
                                                                                                                </ItemTemplate>

                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                                <ItemTemplate>
                                                                                                                    <usrctrl:SearchList ID="usrctrlPVdebitledgers" TabIndex="0" runat="server" MaxLength="50" UsrCtrlEnabled="false"
                                                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="PVDebitledgerselected(this);"
                                                                                                                        ValidateJsFn="fnPVDebitledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                                </ItemTemplate>


                                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                        <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>

                                                                                                            <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtdebitAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" OnTextChanged="txtPVdebitAmount_TextChanged"
                                                                                                                        onkeyup="fnPVAmountDebitchange(this);" MaxLength="9" TabIndex="0" Height="20" AutoPostBack="true" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                                    </asp:TextBox>
                                                                                                                </ItemTemplate>
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                                        <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>

                                                                                                            <asp:TemplateField HeaderText="New" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol">
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="37"
                                                                                                                        UseSubmitBehavior="false"
                                                                                                                        runat="server" Text="New" />
                                                                                                                </ItemTemplate>
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                        <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol"></asp:CommandField>
                                                                                                        </Columns>
                                                                                                    </asp:GridView>

                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </asp:Panel>
                                                                            </tr>
                                                                            <tr>
                                                                                <td height="5"></td>
                                                                            </tr>

                                                                            <tr>
                                                                                <td class="auto-style1">Payment Narration</td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtPaynarr" runat="server" TextMode="MultiLine" Width="260" TabIndex="39"></asp:TextBox>
                                                                                </td>
                                                                            </tr>

                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>

                                                            </tr>


                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="4">
                                                                    <asp:Panel ID="pnltds" runat="server" CssClass="hiddencol">
                                                                        <table>
                                                                            <tr>
                                                                                <td colspan="4" align="center">
                                                                                    <b>TDS Payable</b>
                                                                                </td>
                                                                            </tr>

                                                                            <tr>
                                                                                <td height="10px"></td>
                                                                            </tr>
                                                                            <tr>


                                                                                <td class="auto-style1">Credit</td>
                                                                                <td>
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                        <tr>
                                                                                            <td align="left">

                                                                                                <asp:GridView ID="gvwTDSCredit" runat="server" AutoGenerateColumns="False" 
                                                                                                    ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px" OnRowCommand="gvwTDSCredit_RowCommand"
                                                                                                    OnRowDeleting="gvwTDSCredit_RowDeleting">
                                                                                                    <RowStyle CssClass="grd_content"></RowStyle>
                                                                                                    <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                                    <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                                    <Columns>
                                                                                                        <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                            <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                            <ItemTemplate>
                                                                                                                <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                    MaxLength="5" TabIndex="40" Height="20" AutoPostBack="false">
                                                                                                                </asp:TextBox>
                                                                                                            </ItemTemplate>

                                                                                                        </asp:TemplateField>
                                                                                                        <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                            <ItemTemplate>
                                                                                                                <usrctrl:SearchList ID="usrctrlTDScreditledgers" TabIndex="0" runat="server" MaxLength="50" UsrCtrlEnabled="false"
                                                                                                                    UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="TDScreditledgerselected(this);"
                                                                                                                    ValidateJsFn="fnTDSledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                            </ItemTemplate>
                                                                                                            <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                    <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>

                                                                                                        <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                            <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                            <ItemTemplate>
                                                                                                                <asp:TextBox ID="txtAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" AutoPostBack="true" OnTextChanged="txtAmount_TextChangedTDSCredit" onkeyup="fnTDSAmountchange(this);"
                                                                                                                    MaxLength="9" TabIndex="0" Height="20" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                                </asp:TextBox>

                                                                                                            </ItemTemplate>
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                                    <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>
                                                                                                        <asp:TemplateField HeaderText="New" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol">
                                                                                                            <ItemTemplate>
                                                                                                                <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="43"
                                                                                                                    UseSubmitBehavior="false"
                                                                                                                    runat="server" Text="New" />
                                                                                                            </ItemTemplate>
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                    <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>
                                                                                                        <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol"></asp:CommandField>

                                                                                                    </Columns>
                                                                                                </asp:GridView>

                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>

                                                                            </tr>
                                                                            <tr>
                                                                                <td height="10px"></td>
                                                                            </tr>
                                                                            <tr>


                                                                                <td class="auto-style1">Debit</td>
                                                                                <td>
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                        <tr>
                                                                                            <td align="left">

                                                                                                <asp:GridView ID="gvwTDSdebit" runat="server" AutoGenerateColumns="False" OnRowCommand="gvwTDSdebit_RowCommand" OnRowDeleting="gvwTDSdebit_RowDeleting" 
                                                                                                    ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px">
                                                                                                    <RowStyle CssClass="grd_content"></RowStyle>
                                                                                                    <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                                    <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                                    <Columns>
                                                                                                        <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                            <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                            <ItemTemplate>
                                                                                                                <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                    MaxLength="5" TabIndex="46" Height="20" AutoPostBack="false">
                                                                                                                </asp:TextBox>
                                                                                                            </ItemTemplate>

                                                                                                        </asp:TemplateField>
                                                                                                        <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                            <ItemTemplate>
                                                                                                                <usrctrl:SearchList ID="usrctrlTDSdebitledgers" TabIndex="47" runat="server" MaxLength="50" UsrCtrlEnabled="false"
                                                                                                                    UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="TDSDebitledgerselected(this);"
                                                                                                                    ValidateJsFn="fnTDSDebitledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                            </ItemTemplate>


                                                                                                            <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                    <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>

                                                                                                        <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                            <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                            <ItemTemplate>
                                                                                                                <asp:TextBox ID="txtdebitAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" OnTextChanged="txtAmount_TextChangedTDSDebit"
                                                                                                                    onkeyup="fnTDSAmountDebitchange(this);" MaxLength="9" TabIndex="0" Height="20" AutoPostBack="true" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                                </asp:TextBox>
                                                                                                            </ItemTemplate>
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                                    <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>

                                                                                                        <asp:TemplateField HeaderText="New" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol">
                                                                                                            <ItemTemplate>
                                                                                                                <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="49"
                                                                                                                    UseSubmitBehavior="false"
                                                                                                                    runat="server" Text="New" />
                                                                                                            </ItemTemplate>
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                    <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>
                                                                                                        <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol"></asp:CommandField>
                                                                                                    </Columns>
                                                                                                </asp:GridView>

                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>

                                                                            </tr>
                                                                            <tr>
                                                                                <td height="5"></td>
                                                                            </tr>

                                                                            <tr>
                                                                                <td class="auto-style1">TDS Narration</td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtTDSnarr" runat="server" TextMode="MultiLine" Width="260" TabIndex="50"></asp:TextBox>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td height="10"></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkapproved" runat="server" Text="Approved" TabIndex="51" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="10"></td>
                                            </tr>

                                            <tr>
                                                <td></td>
                                                <td align="left" style="padding-left: 100px">
                                                    <asp:Button ID="btnAdd" Text="Add" CssClass="btn" BorderColor="Black" OnClientClick="return fnAddValidate();" ForeColor="White" runat="server" TabIndex="52" />
                                                    <asp:Button ID="Btnupdate" Text="Update" CssClass="btn" BorderColor="Black" OnClientClick="return fnAddValidate();" ForeColor="White" Visible="false" runat="server" TabIndex="53" />
                                                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn" OnClientClick="return fndelete(this);" OnClick="btnDelete_Click" TabIndex="54" Visible="false" />
                                                    <asp:Button ID="btnList" Text="List" CssClass="btn" runat="server" ForeColor="White" BorderColor="Black" TabIndex="54" />
                                                    <asp:Button ID="btnreset" Text="Reset" CssClass="btn" runat="server" ForeColor="White" BorderColor="Black" OnClientClick="return fnReset(this); " TabIndex="55" />
                                                    <asp:Button ID="btnReport" Text="Report" CssClass="btn" runat="server" ForeColor="White" BorderColor="Black" TabIndex="56" />
                                                    <asp:Button ID="btnback" Text="Back" CssClass="btn" runat="server" ForeColor="White" BorderColor="Black" TabIndex="57" />

                                                </td>
                                            </tr>

                                            <tr>
                                                <td height="5"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" align="center">
                                                    <asp:Label ID="lblmsg" ForeColor="Red" Font-Bold="true" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>

                                        </td>
                                                </tr>
                                            </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="gvwCredit" EventName="RowCommand" />
                                        <asp:AsyncPostBackTrigger ControlID="gvwDebit" EventName="RowCommand" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <%--  <td style="padding-left: 15px">
                    <asp:Panel ID="pnltemplate" runat="server" ScrollBars="None" align="center" CssClass="popup-panel" Style="display: none; width: 300px; height: 300px;">
                        <iframe src="~/Admin/ViewTemplates.aspx" runat="server" width="300" height="300" frameborder="0"></iframe>
                        <span class="close-btn" onclick="closeTemplatePopup()"><i class="bi bi-x-circle-fill"></i></span>
                    </asp:Panel>
                </td>--%>
                        </tr>
                    </table>

                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </form>
    
    <script type="text/javascript">
        function fnSetTabOrder() {
            var tabIdx = 13;

            function applyTabsToGrid(gridClientId, ledgerSelector, amountSelector) {
                var grid = document.getElementById(gridClientId);
                if (!grid) return;

                // ✅ All rows except header
                var rows = grid.querySelectorAll('tr:not(.grd_head)');
                rows.forEach(function (row) {

                    // ✅ Only process rows that have btnNew (real data rows)
                    var newBtn = row.querySelector('input[id*="btnNew"]');
                    if (!newBtn) return;

                    // 1. Ledger
                    var ledger = row.querySelector('input[id*="' + ledgerSelector + '_txtsearch"]');
                    if (ledger) ledger.setAttribute('tabindex', tabIdx++);

                    // 2. Amount ✅ use exact passed selector
                    var amt = row.querySelector('input[id*="' + amountSelector + '"]');
                    if (amt) amt.setAttribute('tabindex', tabIdx++);

                    // 3. New Button ✅ no type filter
                    newBtn.setAttribute('tabindex', tabIdx++);

                    // 4. Delete link
                    var delLink = row.querySelector('a');
                    if (delLink) delLink.setAttribute('tabindex', tabIdx++);
                });
            }

            // 1. JOURNAL CREDIT GRID
            applyTabsToGrid(
                '<%= gvwCredit.ClientID %>',
            'usrctrlcreditledgers',
            'txtAmount'          // ✅ correct
        );

        // 2. JOURNAL DEBIT GRID
        applyTabsToGrid(
            '<%= gvwDebit.ClientID %>',
            'usrctrldebitledgers',
            'txtdebitAmount'     // ✅ correct
        );

        // Narration & GST
        var narr = document.getElementById('<%= txtnar.ClientID %>');
        if (narr) narr.setAttribute('tabindex', tabIdx++);
        var gst = document.getElementById('<%= txtGSTNO.ClientID %>');
        if (gst) gst.setAttribute('tabindex', tabIdx++);

        // 3. PV CREDIT GRID ✅ Fixed: txtAmount not txtdebitAmount
        applyTabsToGrid(
            '<%= gvPVCredit.ClientID %>',
            'usrctrlPVcreditledgers',
            'txtAmount'          // ✅ FIXED (was wrong before)
        );

        // 4. PV DEBIT GRID
        applyTabsToGrid(
            '<%= gvPVdebit.ClientID %>',
            'usrctrlPVdebitledgers',
            'txtdebitAmount'     // ✅ correct
        );

        // Payment Narration
        var paynarr = document.getElementById('<%= txtPaynarr.ClientID %>');
        if (paynarr) paynarr.setAttribute('tabindex', tabIdx++);

        // 5. TDS CREDIT GRID ✅ Fixed: txtAmount not txtdebitAmount
        applyTabsToGrid(
            '<%= gvwTDSCredit.ClientID %>',
            'usrctrlTDScreditledgers',
            'txtAmount'          // ✅ FIXED
        );

        // 6. TDS DEBIT GRID
        applyTabsToGrid(
            '<%= gvwTDSdebit.ClientID %>',
            'usrctrlTDSdebitledgers',
            'txtdebitAmount'     // ✅ correct
        );

        // TDS Narration
        var tdsnarr = document.getElementById('<%= txtTDSnarr.ClientID %>');
        if (tdsnarr) tdsnarr.setAttribute('tabindex', tabIdx++);

        // Approved Checkbox
        var chk = document.getElementById('<%= chkapproved.ClientID %>');
        if (chk) chk.setAttribute('tabindex', tabIdx++);
    }

    // ✅ Run on page load
    window.onload = fnSetTabOrder;

    // ✅ Re-run after every UpdatePanel postback
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        fnSetTabOrder();
    });
</script>
</body>
</html>
