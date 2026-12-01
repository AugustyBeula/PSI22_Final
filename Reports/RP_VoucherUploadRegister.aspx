<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_VoucherUploadRegister.aspx.vb" Inherits="Reports_RP_VoucherUploadRegister" %>


<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <br />
    <script language='javascript' src="../js/calendar.js?v=1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <%--<script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>--%>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_VoucherUpload.js?v=1.2" type="text/javascript"></script>





    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <!--Header-->
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" align="center" border="0" width="1500">
                <tbody>
                    <tr>
                        <td class="head" style="width: 1500px">
                            <table cellspacing="0" cellpadding="0" border="0" style="width: 1200px">
                                <tbody>
                                    <tr>
                                        <td style="width: 497px">
                                            <asp:UpdatePanel ID="uplFilter" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"
                                                        TabIndex="1"></asp:CheckBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td align="center" style="width: 1412px">Digital Bill Vouching Register
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20" style="width: 1200px">
                            <asp:HiddenField ID="hidFinStartDate" runat="server" />
                            <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                            <asp:HiddenField ID="hidFinEndDate" runat="server" />
                            <asp:HiddenField ID="hidFromDte" runat="server" />
                            <asp:HiddenField ID="hidToDte" runat="server" />
                            <asp:HiddenField ID="hidSupplier" runat="server" />
                            <asp:HiddenField ID="hidSupplierID" runat="server" />
                            <asp:HiddenField ID="HidFinYear" runat="server" />
                            <asp:HiddenField ID="hidCurDate" runat="server" />
                            <asp:HiddenField ID="hidScreenwidth" runat="server" />
                            <asp:HiddenField ID="hidCustCheck" runat="server" />
                            <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                            <asp:HiddenField ID="hidSuppRefNoID" runat="server" />
                            <asp:HiddenField ID="hiddetail" runat="server" />
                            <%-- <asp:HiddenField ID="hidrights" runat="server" />--%>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                        </td>
                    </tr>
                    <tr align="left">
                        <td align="left" width="1500">
                            <asp:Panel ID="PnlDateFilter" runat="server">
                                <table cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="lbl" style="padding-left: 100px">V.No From
                                        </td>
                                        <td style="width: 154px">
                                            <asp:UpdatePanel ID="Upl_lbl_PrefixFrom" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox Width="80" runat="server" ID="txtVoucherFrom" TabIndex="2" CssClass="txtbox"
                                                                    MaxLength="50" onkeypress="return PrecessKeyNumeric(this,event)"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl" align="right">V.No To
                                        </td>
                                        <td style="width: 137px" align="left">
                                            <asp:UpdatePanel ID="Upl_lbl_PrefixTo" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox runat="server" Width="80" ID="txtVoucherTo" TabIndex="3" CssClass="txtbox"
                                                                    MaxLength="50" onkeypress="return PrecessKeyNumeric(this,event)"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl">Date From
                                        </td>
                                        <td align="left" style="width: 159px">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81"
                                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp;
                                                    </td>
                                                    <td>
                                                        <button style="width: 21px; height: 17px" id="btndtfrm" type="reset" causesvalidation="false"
                                                            tabindex="4" class="btn">
                                                            ...</button>
                                                    </td>
                                                </tr>
                                            </table>


                                        </td>
                                        <td class="lbl">Date To
                                        </td>
                                        <td align="left" style="width: 159px">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" />&nbsp;
                                                    </td>
                                                    <td>
                                                        <button style="width: 21px; height: 17px" id="btnreqdt" type="reset" causesvalidation="false"
                                                            tabindex="5" class="btn">
                                                            ...</button>
                                                    </td>
                                                </tr>
                                            </table>


                                        </td>
                                        <td class="auto-style1 lbl">Voucher Classification  </td>
                                        <td>
                                            <asp:DropDownList ID="ddlVochClass" TabIndex="6"
                                                runat="server" CssClass="txtbox_big" Width="230" AutoPostBack="true">
                                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                <asp:ListItem Text="Purchase Recipit" Value="1"> </asp:ListItem>
                                                <asp:ListItem Text="Asset Purchase" Value="2"> </asp:ListItem>
                                                <asp:ListItem Text="Expenses" Value="3"> </asp:ListItem>

                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="5" colspan="4"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="4" height="5"></td>
                                    </tr>
                                    <tr>
                                        <td class="auto-style1 lbl">GST  </td>
                                        <td>
                                            <asp:DropDownList ID="DDlGST" TabIndex="7" AutoPostBack="true"
                                                runat="server" CssClass="txtbox_big" Width="80">
                                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                <asp:ListItem Text="Yes" Value="1"> </asp:ListItem>
                                                <asp:ListItem Text="No" Value="2"> </asp:ListItem>
                                            </asp:DropDownList>
                                        </td>


                                        <td class="auto-style1 lbl">TDS  </td>
                                        <td>
                                            <asp:DropDownList ID="DDlTds" TabIndex="8"
                                                runat="server" CssClass="txtbox_big" Width="80">
                                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                <asp:ListItem Text="Yes" Value="1"> </asp:ListItem>
                                                <asp:ListItem Text="No" Value="2"> </asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td class="lbl">Supplier
                                        </td>
                                        <td style="width: 103px">
                                            <usrctrl:SearchList ID="usrctrlSupplier" runat="server" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();"
                                                ListHeight="170" TabIndex="9" UsrCtrlMaxLength="100" UsrCtrlWidth="200" ValidateJsFn="fnSupplierValidate();"
                                                WebFunctionName="GetSuppData" WebServiceName="SearchList" />
                                        </td>

                                        <td class="auto-style1 lbl">Type  </td>
                                        <td>
                                            <asp:DropDownList ID="DDlType" TabIndex="10" AutoPostBack="true"
                                                runat="server" CssClass="txtbox_big" Width="80">
                                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                <asp:ListItem Text="Credit" Value="1"> </asp:ListItem>
                                                <asp:ListItem Text="Paid" Value="2"> </asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td class="auto-style1 lbl">IsCompleted  </td>
                                        <td>
                                            <asp:DropDownList ID="DdlIscompleted" TabIndex="11" AutoPostBack="true"
                                                runat="server" CssClass="txtbox_big" Width="80">
                                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                <asp:ListItem Text="Yes" Value="1"> </asp:ListItem>
                                                <asp:ListItem Text="No" Value="0"> </asp:ListItem>
                                            </asp:DropDownList>
                                        </td>

                                    </tr>

                                    <tr>
                                        <td colspan="4" height="20"></td>
                                    </tr>
                                </table>
                                <table>

                                    <tr>
                                        <td colspan="2" height="10"></td>
                                    </tr>
                                    <tr>
                                        <td align="right" style="width: 750px">
                                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" TabIndex="13" Text="Search"
                                                Width="50px" />
                                        </td>
                                        <td align="left" style="padding-left: 10px" width="500">
                                            <asp:Button ID="btnClear" runat="server" CssClass="btn" TabIndex="14" Text="Clear"
                                                OnClientClick="return fnctrlclear();" Width="50px" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                                AutoPostBack="false" TabIndex="15" ClientInstanceName="btnToggleCustomWindow">
                                <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                            </dx:ASPxButton>
                        </td>
                    </tr>

                    <!--/Header-->
                    <!--Master Report-->

                    <tr>
                        <td style="width: 2880px">
                            <table align="left">
                                <tr>
                                    <td align="left">
                                        <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlMaster" runat="server" Wrap="False" Width="1800px">
                                                    <dx:ASPxGridView ID="gv_Voucherupload" runat="server" KeyFieldName="PurchaseOrderID"
                                                        ClientInstanceName="gv_Voucherupload" AutoGenerateColumns="false" Width="1800px">
                                                        <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                        <settingscustomizationwindow enabled="True" />
                                                        <Settings ShowFooter="True" VerticalScrollBarMode="Hidden" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Visible" />
                                                        <Columns>
                                                            <dx:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="70px" Settings-AllowSort="False">
                                                                <Settings AllowSort="False" AllowAutoFilter="False" AllowGroup="False" AllowFilterBySearchPanel="False" ShowInFilterControl="False" AllowHeaderFilter="False" />
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="V.No" FieldName="No" Width="80px" VisibleIndex="2">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                  <DataItemTemplate>
                                                                <a href='../FA/PDFViewer.aspx?VoucherUploadid=<%# Eval("VoucherUploadId")%> &amp;FA_VFlag=1'
                                                                    target="_blank">
                                                                    <%#Eval("No")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="100px" VisibleIndex="3">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <Settings AllowAutoFilter="False" />
                                                                <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Date" EditFormatString="dd-MMM-yyyy"></PropertiesDateEdit>
                                                            </dx:GridViewDataDateColumn>
                                                            <dx:GridViewDataColumn Caption="Voucher Classification" FieldName="VoucherClassification" VisibleIndex="4"
                                                                Width="150px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>

                                                            <dx:GridViewDataColumn Caption="GST" FieldName="GST" VisibleIndex="5"
                                                                Width="80px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>

                                                            <dx:GridViewDataColumn Caption="TDS" FieldName="TDS" VisibleIndex="6"
                                                                Width="80px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>

                                                             <dx:GridViewDataColumn Caption="Type" FieldName="Type" VisibleIndex="7"
                                                                Width="80px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Supplier" FieldName="Supplier" VisibleIndex="8"
                                                                Width="250px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            
                                                        
                                                          
                                                            <dx:GridViewDataColumn Caption="Iscompleted" FieldName="Iscompleted" Width="100px"
                                                                VisibleIndex="9">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="IsApproved" FieldName="IsApproved" Width="90px"
                                                                VisibleIndex="10">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="ApprovedBy" FieldName="ApprovedBy" VisibleIndex="11"
                                                                Width="150px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                                
                                                              <dx:GridViewDataColumn Caption="Voucher No" FieldName="VoucherNo" VisibleIndex="14"
                                                                Width="80px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                     <DataItemTemplate>
                                                                  <a href='../FA/TN_Voucher.aspx?id=<%# Eval("VoucherID")%> &amp;FA_VFlag=1'
                                                                    target="_blank">
                                                                    <%#Eval("VoucherNo")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                            </dx:GridViewDataColumn>
                                                               <dx:GridViewDataColumn Caption="Payment Voucher No" FieldName="VoucherNo_Payment" VisibleIndex="15"
                                                                Width="140px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                      <DataItemTemplate>
                                                                  <a href='../FA/TN_Voucher.aspx?id=<%# Eval("VoucherID_payment")%> &amp;FA_VFlag=1'
                                                                    target="_blank">
                                                                    <%#Eval("VoucherNo_Payment")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                            </dx:GridViewDataColumn>
                                                               <dx:GridViewDataColumn Caption="TDS Voucher No" FieldName="VoucherNo_TDS" VisibleIndex="15"
                                                                Width="120px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                      <DataItemTemplate>
                                                                <a href='../FA/TN_Voucher.aspx?id=<%# Eval("VoucherID_TDS")%> &amp;FA_VFlag=1'
                                                                    target="_blank">
                                                                    <%#Eval("VoucherNo_TDS")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                            </dx:GridViewDataColumn>
                                                               <dx:GridViewDataColumn Caption="File Name" FieldName="FileName" VisibleIndex="16"
                                                                Width="200px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                                      <DataItemTemplate>
                                                                <a href='../FA/PDFViewer.aspx?FileId=<%# Eval("FileId")%> &amp;VoucherUploadReport=1'
                                                                    target="_blank">
                                                                    <%#Eval("FileName")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                            </dx:GridViewDataColumn>

                                                            <dx:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="300px"
                                                                VisibleIndex="17">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Narration" FieldName="Narration" VisibleIndex="18"
                                                                Width="200px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                              <dx:GridViewDataColumn Caption="Payment Narration" FieldName="PaymentNarration" VisibleIndex="19"
                                                                Width="200px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                              <dx:GridViewDataColumn Caption="TDS Narration" FieldName="TDSNarration" VisibleIndex="20"
                                                                Width="200px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                        </Columns>
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                        <Settings ShowHeaderFilterButton="true" />
                                                        <settingscustomizationwindow enabled="True" />
                                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                            NextPageButton-Visible="true">
                                                        </SettingsPager>
                                                     
                                                        <Styles>
                                                            <Header Font-Bold="True" ForeColor="White">
                                                            </Header>
                                                            <AlternatingRow BackColor="#B1D6FA">
                                                            </AlternatingRow>
                                                            <Cell Wrap="True">
                                                            </Cell>
                                                            <Footer BackColor="#3c7eae" ForeColor="White" Font-Bold="true" HorizontalAlign="Right">
                                                            </Footer>
                                                        </Styles>
                                                    </dx:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!--/Master Report-->

                    <!--DetailedReport-->


                    <!--/Detailed Report-->

                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading…<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;</ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>

    <table cellspacing="0" cellpadding="0" border="0" align="center" width="1500">
        <tr>
            <td style="width: 2422px">
                <table cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td>
                            <dx:ASPxGridViewExporter ID="gvExport_PurOrderReg" TopMargin="19" LeftMargin="19"
                                RightMargin="19" BottomMargin="19" runat="server">
                                <PageHeader>
                                    <Font Size="Smaller"></Font>
                                </PageHeader>
                                <PageFooter>
                                    <Font Size="Smaller"></Font>
                                </PageFooter>
                            </dx:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr align="center">
                        <td class="lbl">&nbsp;
                            <asp:Label ID="lblEType" runat="server" Width="751px" Text="Export" Height="16px"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="16">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="17" runat="server" CssClass="btn" Text="Export"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

