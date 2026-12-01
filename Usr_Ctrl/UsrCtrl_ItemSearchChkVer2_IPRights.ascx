<%@ Control Language="VB" AutoEventWireup="false" Inherits="usrctrl_UsrCtrl_ItemSearchChkVer2_IPRights, Search2005_deploy" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/usr_ctrl/searchheader.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Footer" Src="~/usr_ctrl/Footer.ascx" %>
<link rel="stylesheet" type="text/css" href="../css/Stylz.css" />
<link rel="stylesheet" type="text/css" href="../css/GridStyle.css" />
<script language="javascript">
    function postBackHiddenField(hiddenFieldID) {
        var hiddenField = $get(hiddenFieldID);
        if (hiddenField) {
            hiddenField.value = (new Date()).getTime();
            __doPostBack(hiddenFieldID, '');
        }
    }
    function fnSelect() {

        postBackHiddenField('IdeatecMaster_ContentPlaceHolder1_HiddenSecondLevel');
    }
    function fnChange(ctrl, uomscale) {
        ctrl.value = custRound(ctrl.value, uomscale);
    }
    function fnGeneral1() {
        var masterctrl = "IdeatecTransaction";
        var contentholder = "ContentPlaceHolder1";
        var PagectrlBasestr = masterctrl + "_" + contentholder + "_";
        GV_Items = document.getElementById(PagectrlBasestr + "GVItems");
        //       for(i=0;i<GV_Items.rows.length-1;i++)
        //       {
        //  
        //        GV_Items.rows(i).cells(8).style.display="none";
        //        GV_Items.rows(i).cells(7).style.display="none";
        //        GV_Items.rows(i).cells(6).style.display="none";
        //        GV_Items.rows(i).cells(5).style.display="none";
        //        GV_Items.rows(i).cells(4).style.display="none";
        //        GV_Items.rows(i).cells(0).style.display="none";
        //        }

    }
    function RequestHandlerload() {

        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnGeneral1);
    }
    function fnGeneral() {
        //                 var masterctrl="IdeatecTransaction";
        //      var contentholder="ContentPlaceHolder1";
        //      var PagectrlBasestr=masterctrl +"_" + contentholder+"_"  ;
        //      GV_Items=document.getElementById(PagectrlBasestr+"GVItems"); 
        //      if(GV_Items!=null)
        //      {
        //               for(i=0;i<GV_Items.rows.length-1;i++)
        //       {
        //  
        //        GV_Items.rows(i).cells(8).style.display="table-cell";
        //        GV_Items.rows(i).cells(7).style.display="table-cell";
        //        GV_Items.rows(i).cells(6).style.display="table-cell";
        //        GV_Items.rows(i).cells(5).style.display="table-cell";
        //        GV_Items.rows(i).cells(4).style.display="table-cell";
        //        GV_Items.rows(i).cells(0).style.display="table-cell";
        //        }
        //        }
    }

</script>
<br />
<script language="javascript" src="../js/ideavalidation.js"></script>
<asp:ScriptManager ID="ScriptManager1" runat="server">
    <Services>
        <asp:ServiceReference Path="~/webservice/BankService.asmx"></asp:ServiceReference>
    </Services>
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
    <tr>
        <td>
            <usrctrl:Header ID="header" runat="server"></usrctrl:Header>
        </td>
    </tr>
    <tr>
        <td height="20"></td>
    </tr>
    <tr>
        <td>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="85%" align="center" bgcolor="#ebf3fb" border="0">
                <tbody>

                    <tr>
                        <td class="head" bgcolor="#3c7eae" colspan="6">Item Search</td>
                    </tr>
                    <tr>
                        <td colspan="6" height="15">
                            <asp:Label ID="Label1" runat="server" CssClass="hiddencol" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Button ID="btnSelect" runat="server" CssClass="btn" Text="Select" />
                            <asp:Button ID="Button1" runat="server" CssClass="btn" Text="Select All " /></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
                                <ContentTemplate>
                                    <asp:HiddenField ID="hidQuery" runat="server"></asp:HiddenField>
                                    <table>
                                        <tr>
                                            <td class="lbl">Code</td>
                                            <td>
                                                <asp:TextBox ID="txtCode" runat="server" CssClass="txtbox_date"></asp:TextBox></td>
                                            <td class="lbl">Name</td>
                                            <td>
                                                <asp:TextBox ID="txtName" runat="server" CssClass="txtbox"></asp:TextBox></td>
                                            <td class="lbl">Property Group</td>
                                            <td>
                                                <asp:DropDownList ID="cboPropertyGroup" runat="server" AutoPostBack="true" CssClass="txtbox"></asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td style="height: 36px" class="lbl" colspan="6">
                                                <asp:Label ID="lblerrmsg" Visible="false" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl"></td>
                                            <td></td>
                                            <td class="lbl"></td>
                                            <td nowrap="true">

                                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" BorderWidth="1px"></asp:Button>
                                                <asp:Button ID="btnClear" OnClick="btnClear_Click" runat="server" Text="Clear" CssClass="btn" BorderWidth="1px"></asp:Button>

                                            </td>
                                            <td align="right" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td colspan="6" height="15">&nbsp; 
  
    <asp:DataList runat="server" ID="GVProperties" RepeatColumns="3" RepeatDirection="Horizontal">
        <HeaderTemplate>
            <table width="778" border="0" cellspacing="2" cellpadding="0">
                <tr align="left">
        </HeaderTemplate>
        <ItemTemplate>
            <td width="259" align="right" class="lbl">
                <label id="lblpropertyid" runat="server" class="hiddencol"><%#Container.DataItem("propertyid")%></label>
                <label id="lbltype" runat="server" class="hiddencol"><%#Container.DataItem("type")%></label>
                <label id="lblname" runat="server" class="hiddencol"><%#Container.DataItem("name")%></label><%#Container.DataItem("name")%>&nbsp;   </td>
            <td width="259">
                <asp:TextBox runat="server" CssClass="txtbox" ID="propertyvalue"></asp:TextBox></td>
        </ItemTemplate>
        <FooterTemplate>
            </tr>
 </table>
        </FooterTemplate>
    </asp:DataList>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center" colspan="6">

                                                <asp:GridView ID="GVItems" runat="server" PageSize="10" OnPageIndexChanging="grdView_PageIndexChanging" AllowPaging="true" AutoGenerateSelectButton="false" AutoGenerateEditButton="false" AutoGenerateDeleteButton="false">
                                                    <HeaderStyle CssClass="grd_head" />
                                                    <RowStyle CssClass="grd_altcolrs" />
                                                    <AlternatingRowStyle CssClass="grd_content" />
                                                    <FooterStyle CssClass="grd_head" />
                                                </asp:GridView>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center" colspan="6"></td>
                                        </tr>
                                        <tr>
                                            <td colspan="6" height="20"></td>
                                        </tr>
                                        </TBODY>
                                    </table>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <br />

                        </td>
                    </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td height="20"></td>
    </tr>
    <tr>
        <td>
            <usrctrl:Footer ID="Footer" runat="server"></usrctrl:Footer>
        </td>
    </tr>
</table>
<script language="javascript">
    fnGeneral1();

</script>
