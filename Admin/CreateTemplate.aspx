<%@ Page Title="Voucher Template" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="CreateTemplate.aspx.vb" Inherits="Admin_CreateTemplate" EnableEventValidation="false" %>

<%--<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>--%>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" rel="stylesheet">
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>


    <script src="../js/bootstrap-multiselect.min.js?v=1.3" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../css/bootstrap-multiselect.css" />
    <link rel="stylesheet" type="text/css" href="../css/bootstrap.min.css" />
        <script type="text/javascript" language='javascript' src="../js/ideavalidation.js"></script>
    <script language='JavaScript' src="../js/CreateTemplate.js?v=1" type='text/javascript'></script>
    <script type="text/javascript" language="javascript" src="../js/datetimepicker.js"></script>

    <link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />
    <link href="../css/calendar-win2k-cold-1.css" rel="stylesheet" type="text/css" />

    <script language='javascript' src="../js/sweetalert2@11.js"></script>
    <br />
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/PortsService.asmx" />
            <asp:ServiceReference Path="../Webservice/TN_PurchaseReceipt_Service.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <style>
        .multiSelect {
            width: auto;
            height: 25px;
            font-family: Arial, sans-serif;
            border-bottom: 1px solid #3C7FAF;
            border-left: 1px solid #3C7FAF;
            border-top: 1px solid #3C7FAF;
            border-right: 1px solid #3C7FAF;
            font-family: Verdana, Arial, Helvetica, sans-serif;
            font-size: 11px;
            color: #000000;
            height: 25px;
            z-index: 1;
            width: 80px;
            text-align: center;
            vertical-align: middle;
            text-overflow: initial;
            border-color: black;
        }

        ul.multiselect-container > li > a {
            font-size: 12px;
        }

        div.btn-group .multiselect-container > li > a {
            font-size: 12px !important;
        }

        .btn {
            text-align: center !Important;
            padding-left: 4px;
            padding-bottom: 2px;
            padding-top: 2px;
            font-family: Arial, sans-serif;
            /*border-bottom: 1px solid #3C7FAF;
            border-left: 1px solid #3C7FAF;
            border-top: 1px solid #3C7FAF;
            border-right: 1px solid #3C7FAF;*/
            font-family: Verdana, Arial, Helvetica, sans-serif;
            font-size: 11px;
            color: #000000;
            /* Ensure it can receive focus */
            /*border:0.5px solid black;*/
        }



        /* Focus styles */



        
    </style>

    <style>
      
        .overlay {
            display: none; /* Hidden by default */
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.6);
            z-index: 2000;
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




        .btnAmdvc {
            border-bottom: 1px solid #000000;
            border-left: 1px solid #000000;
            border-right: 1px solid #000000;
            border-top: 1px solid #000000;
            font-family: Verdana, Arial, Helvetica, sans-serif;
            font-size: 11px;
            background-color: #3C7EAE;
            color: #FFFFFF;
            font-weight: normal;
            width:50px;
            
        }

      .btnAmdvc.txtbox {
  background-color: #3C7EAE !important;
  color: white !important;
}

 .btnAmdvc:active {
  background-color: #3C7EAE;
}


 .btnAmdvc:default {
  background-color: #3C7EAE;

 }

 .btnAmdvc:not(:focus) {
  background-color: #3C7EAE;
  
}

        .txtbox_name1 {
            border-bottom: 1px solid #3C7FAF;
            border-left: 1px solid #3C7FAF;
            border-top: 1px solid #3C7FAF;
            border-right: 1px solid #3C7FAF;
            font-family: Verdana, Arial, Helvetica, sans-serif;
            font-size: 11px;
            color: #000000;
            width: 300px;
            height: 17px;
        }

    </style>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
                <tr>
                    <td class="head">Digital Bill Voucher Template</td>
                </tr>
                <tr>
                    <td height="20">
                        <input id="hidid" type="hidden" runat="server" />
                        <asp:HiddenField ID="hidvoucher" runat="server" />
                        <asp:HiddenField ID="hidCreaditchk" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidledTypechk" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidTemplateId" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="HidRights" runat="server"></asp:HiddenField>



                    </td>
                </tr>
                <tr>
                    <td colspan="7">
                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                            <tr>
                                <td class="lbl">Voucher Type
                                </td>
                                <td width="300">
                                    <asp:DropDownList ID="cboVoucherType" TabIndex="1" runat="server" Width="261" onchange="return fnvoucher();" CssClass="txtbox">
                                    </asp:DropDownList>

                                </td>
                                <td>
                                    <div id="divActive">
                                        <asp:CheckBox ID="chkActive" runat="server" Text="Active?" CssClass="lblchkbox" TabIndex="2"></asp:CheckBox>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td height="10"></td>
                            </tr>
                            <tr>

                                <td class="lbl" width="100">Template Name</td>
                                <td width="300">
                                    <asp:TextBox ID="txtName" runat="server" MaxLength="50" CssClass="txtbox" BackColor="White" Width="300" TabIndex="3"></asp:TextBox>

                                </td>
                               
                                <td width="100" style="padding-left:1px">

                                    <%--  </td>
                                <td style="padding-right:5px">--%>
                                    <asp:Button ID="btnView" runat="server" Text="View Templates" Width="100px" TabIndex="4" OnClientClick="openTemplateWindow();" CssClass="btnAmdvc" ForeColor="White" BorderColor="Black" />
                                </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>

                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>


                                <td class="lbl" width="100">Credit
                                </td>
                                <td colspan="2">
                                    <asp:ListBox ID="cbocredit" runat="server" CssClass="txtbox" SelectionMode="Multiple" Height="20px" Width="300" TabIndex="5" ClientIDMode="Static" />
                                </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="4"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Debit</td>
                                <td colspan="2">
                                    <asp:ListBox ID="cboDebit" runat="server" CssClass="txtbox" SelectionMode="Multiple" Height="20px" Width="300" TabIndex="6" ClientIDMode="Static" />
                            </tr>

                            <tr>
                                <td height="5" colspan="4" align="center">
                                    <asp:Label ID="lblerrmsg" runat="server" CssClass="lbl" ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                            <tr>

                                <td colspan="3" style="padding-left: 100px">
                                    <asp:Panel ID="pnltemplate" runat="server" Style="display: none" HorizontalAlign="left" CssClass="ScrollGrid_header">

                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="left">

                                                    <asp:GridView ID="gvwTemplates" runat="server" AutoGenerateColumns="False"
                                                        ShowHeader="true" AllowSorting="True" ShowFooter="false" Width="300px">
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                        <Columns>
                                                            <asp:BoundField DataField="Id" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                <ItemStyle CssClass="hiddencol" />
                                                            </asp:BoundField>
                                                         <asp:BoundField DataField="Id" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                <ItemStyle CssClass="hiddencol" />
                                                            </asp:BoundField>
                                                         <asp:BoundField DataField="Id" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                <ItemStyle CssClass="hiddencol" />
                                                            </asp:BoundField>
                                                         <asp:BoundField DataField="Id" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                <ItemStyle CssClass="hiddencol" />
                                                            </asp:BoundField>
                                                         <asp:BoundField DataField="Id" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                <ItemStyle CssClass="hiddencol" />
                                                            </asp:BoundField>
                                                         <asp:BoundField DataField="Id" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                <ItemStyle CssClass="hiddencol" />
                                                            </asp:BoundField>
                                                        

                                                        </Columns>
                                                    </asp:GridView>

                                                </td>
                                            </tr>
                                        </table>

                                    </asp:Panel>

                                </td>
                            </tr>
                    </td>
                </tr>
            </table>
            </td>
                </tr>
                <tr>
                    <td height="20"></td>
                </tr>
            <tr>
            </tr>

            <tr>
                <td align="center" width="170">
                  

                    <asp:Button ID="btnAdd" Text="Add" CssClass = "btnAmdvc txtbox" Width="50" BorderColor="Black" ForeColor="White" BackColor="#3C7EAE" OnClientClick ="return fnValidate();" TabIndex="7" runat="server" />
                    <asp:Button ID="btnupdate" Text="Update" CssClass = "btnAmdvc txtbox" Width="50" BorderColor="Black" ForeColor="White" BackColor="#3C7EAE"  Visible="false" OnClientClick ="return fnValidate();" TabIndex="8" runat="server" />
                    <asp:Button ID="btnList" Text="List" CssClass = "btnAmdvc txtbox" Width="50" BorderColor="Black" ForeColor="White" BackColor="#3C7EAE"  runat="server" TabIndex="9" />
                    <asp:Button ID="btnreset" Text="Reset" CssClass = "btnAmdvc txtbox" Width="50" BackColor="#3C7EAE"  runat="server" ForeColor="White" BorderColor="Black" TabIndex="10" />

                </td>
            </tr>
            <tr>
                <td height="5"></td>
            </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>

