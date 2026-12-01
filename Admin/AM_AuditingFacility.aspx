<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="true"
    CodeFile="AM_AuditingFacility.aspx.vb" Inherits="Admin_AM_AuditingFacility" Title="Audit" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">

        function InvokePop(RefId) {
            
            //window.showModalDialog("../FA/TN_Voucher.aspx?id=12974&FA_VFlag=1");
            //window.open("../FA/TN_Voucher.aspx?id=12974&FA_VFlag=1", "_blank", "toolbar=no, scrollbars=yes, resizable=yes, top=200, left=500, width=800, height=600");
            //window.open("../admin/Popupimages.aspx?TransModID=ModuleID^150&TransRefID=12974&TransRef=Voucher No^78&TransDesp=Voucher Type^sales", "_blank", "toolbar=no, scrollbars=yes, resizable=yes, top=200, left=500, width=800, height=600");
            var newwindow = window.open("../admin/Popupimages.aspx?TransModID=ModuleID^150&TransRefID=" + RefId, "", "toolbar=no, scrollbars=yes, resizable=yes, top=200, left=500, width=830, height=600");

            //window.showModalDialog("../admin/Popupimages.aspx?TransModID=ModuleID^150&TransRefID=" + RefId, "#1", "toolbar=no, scrollbars=yes, resizable=yes, top=200, left=500, width=800, height=600");

            return false;
        }

        function OnAuditorCheckedChanged(s, e, index) {
            

            if (s.GetChecked() == true) {

                ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).SetEnabled(true);
                ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).GetMainElement().style.borderColor = "black";

                if (ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).GetChecked() == true) {
                    ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).SetChecked(false);
                    ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).SetEnabled(false);
                    ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).GetMainElement().style.borderColor = "#c2c2c2";
                }
            }
            else {
                //grdhiddenField.Set(index.toString(), [false]);
                //var arr = grdhiddenField.Get(index);

                ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).SetEnabled(false);
                ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).GetMainElement().style.borderColor = "#c2c2c2";
            }

            ASPxClientControl.GetControlCollection().GetByName("txtSaveFlag" + index).SetText(1);

               //if (ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "0") {
               //     ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);

               //     //if (ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).GetChecked() == true) {
               //     //ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
               //    //}

               //     if (ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).GetChecked() == true) {
               //         if (ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarksSaveFlag" + index).GetText() == "0") {
               //             ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);
               //         }
               //         else {
               //             ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
               //         }
               //     }

               // }
               //else {
               //    if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "0")
               //    {
               //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);
               //    }
               //    else
               //    {
               //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
               //    }
            //  }

            //if (ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "0")
            //    ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //else
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "1") {
            //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //    }

            //if (ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).GetChecked() == true)
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "1")
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //    else
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);

            //ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);

            //if (ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "0")
            //{
            //    ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //}
            //else
            //{
            //    ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);
            //}
            
            //if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "1") {
            //    ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //}
            //else {
            //    ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);
            //}

        }

        function OnReviewCheckedChanged(s, e, index) {
            

            if (s.GetChecked() == true) {

                ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).SetEnabled(true);
                ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).GetMainElement().style.borderColor = "black";

                if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true) {
                    ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).SetChecked(false);
                    ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).SetEnabled(false);
                    ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).GetMainElement().style.borderColor = "#c2c2c2";
                }
            }
            else {
                ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).SetEnabled(false);
                ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).GetMainElement().style.borderColor = "#c2c2c2";
            }
            ASPxClientControl.GetControlCollection().GetByName("txtSaveFlag" + index).SetText(1);
            //if (ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "0") {
            //    ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);

            //    //if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true) {
            //    //    ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //    //}

            //    if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true) {
            //        if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "0") {
            //            ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);
            //        }
            //        else {
            //            ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //        }
            //    }
            //}
            //else {
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarksSaveFlag" + index).GetText() == "0") {
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);
            //    }
            //    else
            //    {
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //    }
            //}

            //if (ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "0")
            //{
            //    if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true)
            //    {
            //        if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "1")
            //            ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //        else
            //            ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);
            //    }
            //    else
            //    {
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //    }
            //}
            //else
            //{
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "1") {
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //    }
            //}
                

            //if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true)
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "1")
            //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //    else
            //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);

                //ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);

            
            //else {
            //    ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);
            //}

        }

        function OnAuditorRemarksTextChanged(s, e, index) {
            
            ASPxClientControl.GetControlCollection().GetByName("txtSaveFlag" + index).SetText(1);
        }

        function OnReviewRemarksTextChanged(s, e, index) {
            
            ASPxClientControl.GetControlCollection().GetByName("txtSaveFlag" + index).SetText(1);
        }

    </script>



    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <%--<script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript" ></script>--%>
    <script language='javascript' src="../js/AuditingFacility.js?v=2.3" type="text/javascript"></script>
    <link href="../css/stylz.css" rel="stylesheet" type="text/css" />



    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server"
        AsyncPostBackTimeout="360000">
        <Services>
            <asp:ServiceReference Path="../webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    </br>
    <%--  <asp:UpdatePanel ID="upTimer" runat="server" UpdateMode="conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
        </Triggers>
        <ContentTemplate>
        </ContentTemplate>
    </asp:UpdatePanel>

          
    
    <asp:Timer ID="Timer1" runat="server" OnTick="Timer1_Tick" Interval="20000">
    </asp:Timer>--%>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table">
        <tr>
            <td>
                <asp:UpdatePanel ID="uplMain" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                    <ContentTemplate>
                        <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center">
                            <tr>
                                <td class="head">Audit
                                </td>
                            </tr>
                            <tr>
                                <td height="20">
                                    <asp:HiddenField ID="hidCurrDt" runat="server" />
                                    <asp:HiddenField ID="hidCurrDt1" runat="server" />
                                    <asp:HiddenField ID="hidFinStartDate" runat="server" />
                                    <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                                    <asp:HiddenField ID="hidFinEndDate" runat="server" />
                                    <asp:HiddenField ID="hidFromDte" runat="server" />
                                    <asp:HiddenField ID="hidToDte" runat="server" />
                                    <asp:HiddenField ID="hid_txtTrue" runat="server" />
                                    <asp:HiddenField ID="hid_txtFalse" runat="server" />
                                    <asp:HiddenField ID="hidBranchID" runat="server" />
                                    <asp:HiddenField ID="hidFinyear" runat="server" />
                                    <asp:HiddenField ID="hidfromvoucher" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <%--<asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="uplmain">
                                        <ProgressTemplate>
                                            <img src="../images/Progress.gif" alt="" id="Progress" />
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>--%>
                                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="uplmain">
                                        <ProgressTemplate>
                                            <div id="progressBackgroundFilter">
                                            </div>
                                            <div id="processMessage">
                                                Loading…<br />
                                                <br />
                                                <img src="../images/Progress.gif" alt="" id="Progress" />
                                            </div>
                                            &nbsp;
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </td>

                            </tr>
                            <tr>
                                <td align="center">
                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <!--left-->
                                            <td valign="top">
                                                <div>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="1200">
                                                        <tr>
                                                            <td width="150"></td>
                                                            <td class="lbl">Branch
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cboBranch" AutoPostBack="true" TabIndex="1" runat="server"
                                                                    CssClass="txtbox" Width="180">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td width="20"></td>
                                                            <td class="lbl">V.Type
                                                            </td>
                                                            <td width="150">
                                                                <asp:DropDownList ID="cboVType" AutoPostBack="false" TabIndex="2" runat="server"
                                                                    CssClass="txtbox" Width="150">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td class="lbl" style="width: 110px">
                                                                <asp:Label ID="lblDateFrom" BorderStyle="none" runat="server">Date From</asp:Label>
                                                            </td>
                                                            <td style="width: 200px">
                                                                <input id="txtDateFrom" runat="server" width="80px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                                                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="4">...</button>
                                                            </td>

                                                            <td class="lbl" width="110">
                                                                <asp:Label ID="lblDateTo" BorderStyle="none" runat="server">Date To</asp:Label></td>
                                                            <td style="width: 200px">
                                                                <input id="txtDateTo" class="txtbox_date" type="text" runat="server" enabled="false" readonly="readOnly" width="80px" tabindex="5" />
                                                                <button id="btndtto" class="btn" type="reset" causesvalidation="false" tabindex="6">...</button>

                                                            </td>
                                                            <td class="lbl">Status
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cboStatus" AutoPostBack="false" runat="server" Style="width: auto" CssClass="txtbox" TabIndex="7">
                                                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                                                    <asp:ListItem Text="Audited" Value="1"></asp:ListItem>
                                                                    <asp:ListItem Text="Audited (With Remarks)" Value="2"></asp:ListItem>
                                                                    <asp:ListItem Text="Not Audited" Value="0" Selected="True"></asp:ListItem>
                                                                    <asp:ListItem Text="Review" Value="3"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td width="2px"></td>
                                                            <td align="center">
                                                                <asp:Button ID="btnGenerate" AutoPostBack="true" runat="server" CssClass="btn" Text="Generate" Width="60"
                                                                    TabIndex="8" OnClientClick="return fnDatevalidate();"></asp:Button>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>

                                            </td>
                                            <!--end left-->
                                            <!--right-->
                                            <!--end right-->
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td height="5"></td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td height="5"></td>
                            </tr>
                            <tr>
                                <td style="padding-left: 10px; padding-right: 10px;">
                                    <asp:UpdatePanel ID="Udpgvw" runat="server" UpdateMode="conditional">
                                        <ContentTemplate>

                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                <tr>
                                                    <td colspan="2" align="center">
                                                        <table border="0" cellpadding="0" cellspacing="0" width="170" align="center">
                                                            <tr>
                                                                <td>
                                                                    <asp:Button ID="btnSaveUp" runat="server" CssClass="btn" Text="Update Status" Width="100"
                                                                        OnClientClick="return fnRowValidate();" TabIndex="9"></asp:Button>
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnResetUp" runat="server" OnClientClick="fnClear();" CssClass="btn" Text="Reset" Width="60"
                                                                        TabIndex="10"></asp:Button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10"></td>
                                                </tr>
                                                <tr>
                                                    <td align="center" colspan="2">
                                                        <asp:Label ID="lblmsgup" runat="server" CssClass="error_msg" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10"></td>
                                                </tr>
                                                <tr>
                                                    <td width="100"></td>
                                                    <td>
                                                        <asp:Panel ID="grdpanel" runat="server" ScrollBars="Horizontal" Width="100%">
                                                            <%--<dx:ASPxHiddenField runat="server" ID="grdhiddenField" ClientInstanceName="grdhiddenField"></dx:ASPxHiddenField>--%>
                                                            <dx:ASPxGridView ID="grd_AuditingFacility" runat="server" KeyFieldName="FA_VoucherID" OnCustomColumnDisplayText="grd_AuditingFacility_CustomColumnDisplayText"
                                                                AutoGenerateColumns="false" TabIndex="11" Width="1700" ClientInstanceName="CIgrd_AuditingFacility">
                                                                <SettingsEditing BatchEditSettings-ShowConfirmOnLosingChanges="false" />
                                                                <Columns>
                                                                    <dx:GridViewDataColumn Caption="S.No" FieldName="SNo" VisibleIndex="0" Width="40">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataDateColumn Caption="Date" FieldName="Date" VisibleIndex="2" Width="140" Settings-AllowAutoFilter="False"
                                                                        PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" PropertiesDateEdit-EditFormatString="dd-MMM-yyyy">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataDateColumn>
                                                                    <%--<dx:GridViewDataDateColumn Caption="Date" FieldName="hidDate" VisibleIndex="3" Width="50"
                                                                        PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" PropertiesDateEdit-EditFormatString="dd-MMM-yyyy"
                                                                        Visible="false">
                                                                        <PropertiesDateEdit EncodeHtml="false">
                                                                        </PropertiesDateEdit>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataDateColumn>--%>
                                                                    <dx:GridViewDataColumn Caption="V.No" FieldName="VoucherNo" VisibleIndex="4" Width="60">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                        <DataItemTemplate>
                                                                            <a runat="server" id="hypLinkVNo" href='' target='_blank' oninit="OnLinkInit" onclick="hrefclose()"></a>
                                                                            <%--<asp:HyperLink ID="hypLinkVNo" runat="server" Text='<%#Bind("VoucherNo")%>' Target="_blank">
                                                        </asp:HyperLink>--%>
                                                                        </DataItemTemplate>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="V.Type" FieldName="VoucherTypeName" VisibleIndex="5"
                                                                        Width="70">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Branch Name" FieldName="BranchName" VisibleIndex="6"
                                                                        Width="70">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Cr.Name" FieldName="Credit" Width="150" VisibleIndex="7">
                                                                        <DataItemTemplate>
                                                                            <a runat="server" id="hyplinkCredit" href='' target='_blank' oninit="OnLinkInitCredit"></a>
                                                                            <%-- <asp:HyperLink ID="hyplinkCredit" runat="server" Text='<%#Bind("Credit") %>'></asp:HyperLink>--%>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Db.Name" FieldName="Debit" Width="150" VisibleIndex="8">
                                                                        <DataItemTemplate>
                                                                            <a runat="server" id="hyplinkDebit" href='' target='_blank' oninit="OnLinkInitDebit"></a>
                                                                            <%--   <asp:HyperLink ID="hyplinkDebit" runat="server" Text='<%#Bind("Debit") %>'></asp:HyperLink>--%>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Amount" FieldName="Amount" Width="100" VisibleIndex="9">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Narration" FieldName="Narration" Width="150" VisibleIndex="10">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Images" FieldName="Images" Width="70" VisibleIndex="11">
                                                                        <DataItemTemplate>
                                                                            <a runat="server" id="hyplinkImages" href='' target="_self" oninit="OnLinkInitImages"></a>
                                                                        </DataItemTemplate>

                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="HAudited" FieldName="HAudited" Visible="false" VisibleIndex="12" Width="50">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Audited" FieldName="Audited" VisibleIndex="13" Width="65">
                                                                        <DataItemTemplate>
                                                                            <%--<dx:ASPxCheckBox ID="chkaudited" runat="server" Checked='<%# Bind("Audited")%>' OnCheckedChanged="Onchange"
                                                                                AutoPostBack="true" ClientInstanceName="CIchkautied" OnInit="chkauditededitors_Init" >
                                                                                <ClientSideEvents CheckedChanged="function(s,e){OnCheckedChanged(s,e,) }">
                                                                            </dx:ASPxCheckBox>--%>
                                                                            <dx:ASPxCheckBox ID="chkaudited" EnableClientSideAPI="true" ClientIDMode="Predictable" runat="server" Checked='<%# Bind("Audited")%>'
                                                                                 OnInit="chkauditededitors_Init">
                                                                            </dx:ASPxCheckBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Review" FieldName="IsReview" VisibleIndex="14" Width="90">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxCheckBox ID="chkReview" EnableClientSideAPI="true" ClientIDMode="Predictable" runat="server" Checked='<%# Bind("IsReview")%>' 
                                                                                OnInit="chkrevieweditors_Init">
                                                                            </dx:ASPxCheckBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Audited Remarks" FieldName="AuditedRemarks" VisibleIndex="15"
                                                                        Width="180">
                                                                        <DataItemTemplate>
                                                                            <%--<asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("AuditedRemarks") %>'
                                                                                OnTextChanged="OnchangeRemarks" AutoPostBack="true"></asp:TextBox>--%>
                                                                            <dx:ASPxTextBox ID="txtRemarks" runat="server" Text='<%# Bind("AuditedRemarks") %>'
                                                                                EnableClientSideAPI="true" ClientIDMode="Predictable" OnInit="txtRemarks_Init"  
                                                                                ></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Audited By" FieldName="AuditedBy" Width="100" VisibleIndex="16">
                                                                        <%--<DataItemTemplate>
                                                                            <asp:Label ID="lblAuditedBy" runat="server" Text='<%# Bind("AuditedBy")%>'
                                                                                AutoPostBack="true" ClientInstanceName="CIlblAuditedBy" OnInit="editorsLabel_Init"></asp:Label>
                                                                        </DataItemTemplate>--%>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataDateColumn Caption="Audited On" FieldName="AuditedOn" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False"
                                                                        Width="80" VisibleIndex="17">
                                                                        <%--<DataItemTemplate>
                                                                            <asp:Label ID="lblAuditedOn" runat="server" Text='<%# Bind("AuditedOn")%>'
                                                                                AutoPostBack="true" ClientInstanceName="CIlblAuditedOn" OnInit="editorsLabel_Init"></asp:Label>
                                                                        </DataItemTemplate>--%>

                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataDateColumn>



                                                                    <dx:GridViewDataColumn Caption="Review Remarks" FieldName="ReviewRemarks" VisibleIndex="18"
                                                                        Width="180">
                                                                        <DataItemTemplate>
                                                                            <%--<asp:TextBox ID="txtReviewRemarks" runat="server" Text='<%# Bind("ReviewRemarks")%>'
                                                                                OnTextChanged="OnchangeReviewRemarks" AutoPostBack="true"></asp:TextBox>--%>
                                                                            <dx:ASPxTextBox ID="txtReviewRemarks" runat="server" Text='<%# Bind("ReviewRemarks")%>'
                                                                                EnableClientSideAPI="true" ClientIDMode="Predictable" OnInit="txtReviewRemarks_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>


                                                                    <dx:GridViewDataColumn Caption="Review By" FieldName="ReviewBy" Width="100" VisibleIndex="19" CellStyle-Wrap="False">
                                                                        <%--<DataItemTemplate>
                                                                            <asp:Label ID="lblReviewBy" runat="server" Text='<%# Bind("ReviewBy")%>'
                                                                                AutoPostBack="true" ClientInstanceName="CIlblReviewBy" OnInit="editorsLabel_Init"></asp:Label>
                                                                        </DataItemTemplate>--%>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataDateColumn Caption="Review On" FieldName="ReviewOn" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False"
                                                                        Width="80" VisibleIndex="20">
                                                                        <%--<DataItemTemplate>
                                                                            <asp:Label ID="lblReviewdOn" runat="server" Text='<%# Bind("ReviewOn")%>'
                                                                                AutoPostBack="true" ClientInstanceName="CIlblReviewdOn" OnInit="editorsLabel_Init"></asp:Label>
                                                                        </DataItemTemplate>--%>

                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataDateColumn>
                                                                    <dx:GridViewDataColumn Caption="Credit Count" FieldName="CreditCount" VisibleIndex="21"
                                                                        Visible="false">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Debit Count" FieldName="DebitCount" Width="150" VisibleIndex="22"
                                                                        Visible="false">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="SaveFlag" FieldName="SaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <%--<dx:GridViewDataColumn Caption="AuditSaveFlag" FieldName="AuditSaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtAuditSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtAuditSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="ReviewSaveFlag" FieldName="ReviewSaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtReviewSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtReviewSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>--%>
                                                                    <%--<dx:GridViewDataColumn Caption="AuditRemarksSaveFlag" FieldName="AuditRemarksSaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtAuditRemarksSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtAuditRemarksSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="ReviewRemarksSaveFlag" FieldName="ReviewRemarksSaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtReviewRemarksSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtReviewRemarksSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>--%>
                                                                </Columns>

                                                                <SettingsPager AllButton-Visible="false" AlwaysShowPager="false" Visible="false"
                                                                    Mode="ShowAllRecords">
                                                                </SettingsPager>
                                                                <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                                    ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                                <SettingsBehavior ColumnResizeMode="NextColumn" AllowSort="true" SortMode="Custom"/>
                                                            </dx:ASPxGridView>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" align="center">
                                                        <table border="0" cellpadding="0" cellspacing="0" width="170" align="center">
                                                            <tr>
                                                                <td>
                                                                    <asp:Button ID="btnSave" runat="server" CssClass="btn" Text="Update Status" Width="100"
                                                                        OnClientClick="return fnRowValidate();" TabIndex="12"></asp:Button>
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnReset" runat="server" OnClientClick="fnClear();" CssClass="btn" Text="Reset" Width="60" TabIndex="13"></asp:Button>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="10"></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center" colspan="2">
                                                        <asp:Label ID="lblmsg" runat="server" CssClass="error_msg" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td height="10"></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:SqlDataSource ID="SqlDS_AuditingFacility" runat="server" SelectCommand="RP_00002_AuditingFacility"
                                        UpdateCommand="USP_U_00003_AuditingFacility" UpdateCommandType="StoredProcedure"
                                        SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                                        CancelSelectOnNullParameter="false">
                                        <SelectParameters>
                                            <asp:Parameter Name="FinYear" DbType="Int64" />
                                            <asp:Parameter Name="FromDate" DbType="DateTime" />
                                            <asp:Parameter Name="ToDate" DbType="DateTime" />
                                            <asp:SessionParameter Name="BranchId" DbType="int64" />
                                            <asp:Parameter Name="FA_VoucherTypeID" DbType="int64" />
                                            <asp:Parameter Name="Status" DbType="int64" />
                                        </SelectParameters>
                                        <UpdateParameters>
                                            <asp:Parameter Name="FA_VoucherID" DbType="Int64" />
                                            <asp:Parameter Name="Audited" DbType="Int64" />
                                            <asp:Parameter Name="IsReview" DbType="Int64" />
                                            <asp:Parameter Name="AuditedRemarks" DbType="String" />
                                            <asp:Parameter Name="Audited_ExecutiveID" DbType="Int32" />
                                            <asp:Parameter Name="AuditedOn" DbType="DateTime" />
                                            <asp:Parameter Name="ReviewRemarks" DbType="String" />
                                            <asp:Parameter Name="Review_ExecutiveID" DbType="Int32" />
                                            <asp:Parameter Name="ReviewOn" DbType="DateTime" />

                                        </UpdateParameters>
                                    </asp:SqlDataSource>
                                </td>
                            </tr>

                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>

        <tr>
            <td align="center">
                <div id="div1" runat="server">
                    <asp:Panel ID="pnlExport" runat="server" Style="display: block;">
                        <table border="0" cellpadding="0" cellspacing="0" width="width=500" align="center">
                            <tr>
                                <td width="5px"></td>
                                <td>
                                    <asp:Label ID="lblExpType" runat="server" Text="Export Type" CssClass="lbl"></asp:Label>
                                </td>
                                <td width="5px"></td>
                                <td>

                                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="14">
                                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Xls" Value="1" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>

                                    <asp:Button ID="btn_Export" TabIndex="15" runat="server" CssClass="btn" Text="Export"
                                        OnClientClick="return fnvalidate();" />
                                </td>

                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxGridViewExporter ID="gvexport_AuditingFacility" GridViewID="grd_AuditingFacility"
                                        FileName="Audit" runat="server">
                                    </dx:ASPxGridViewExporter>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
                <br />
            </td>
        </tr>
    </table>
    <br />

</asp:Content>


