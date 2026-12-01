<%@ Page Title="" Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="ChatKeywords.aspx.vb" Inherits="Masters_ChatKeywords" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src='../js/Chatkeyword.js?ver=1.7' type='text/javascript'></script>
    <script language='javascript' src="../js/UsrCtrl.js" type='text/javascript'></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/ChatkeywordsService.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>

        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <div id="qsxFitRoot">
                <div class="qsx-page qtn-app">

                    <div class="qsx-header">
                        <div class="qsx-header__left">
                            <div class="qsx-header__icon">&#129534;</div>
                            <div>
                                <div class="qs-title">Chat Keywords</div>
                            </div>
                        </div>
                        <div class="qsx-header__right">         
                            <asp:Panel ID="pnlAMDVC" runat="server">
                                <div class="qsx-header__actions qsx-header__actions--stack">
                                    <div class="qsx-header__actions-row">
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>

                                </div>
                                <asp:Label ID="lblErrorMessage" runat="server" Font-Bold="true" ForeColor="Red"></asp:Label>
                            </asp:Panel>

                        </div>
                    </div>
                    </tr>
                <tr>
                    <td height="20">
                        <asp:HiddenField ID="hidFormReport" runat="server" />
                        <asp:HiddenField ID="hidFormReportID" runat="server" />
                        <asp:HiddenField ID="hidSessionId" runat="server" />
                         <asp:HiddenField ID="hid_id" runat="server" />


                    </td>
                </tr>
                    <tr>
                        <td  colspan="8" >

                            <div class="qs-form-row" style="padding-left:400px">
                                <div class="qs-form-row__label"><span class="qs-label">Form/Report Name</span></div>
                                <div class="qs-form-row__ctrl">
                                    <div class="qsx-igrp">
                                        <div class="qsx-sl">
                                            <usrctrl:SearchList ID="usrctrlFormReport" UsrCtrlListWidth="450" TabIndex="1" runat="server" ValidateJsFn="fnformReportValidate();"
                                                UsrCtrlWidth="277" MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnformReportselected();"
                                                WebServiceName="SearchList" WebFunctionName="GetFormlist"></usrctrl:SearchList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div  class="qs-form-row qs-form-row--top" style="padding-left:400px">
                                <div class="qs-form-row__ctrl">

                                <asp:Label runat="server" ForeColor="Red" Font-Bold="true" Text=" Use ' | ' symbol to seperate the keywords"></asp:Label>
                                </div>

                            </div>
                            <div class="qs-form-row" style="padding-left:400px">
                                <div class="qs-form-row__label"><span class="qs-label">KeyWords</span></div>
                                <div class="qs-form-row__ctrl">
                                    <asp:TextBox ID="txtkeywords" runat="server" CssClass="txtbox" Font-Size="10" TextMode="multiline" TabIndex="2" Height="70" Width="450"></asp:TextBox>
                                </div>
                            </div>
                            </td>
                        </tr>
                            
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
  
</asp:Content>

