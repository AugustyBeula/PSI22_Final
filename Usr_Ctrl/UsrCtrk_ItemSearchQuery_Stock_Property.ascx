<%@ Control Language="VB" AutoEventWireup="false" Inherits="usrctrl_UsrCtrk_ItemSearchQuery_Stock_Property, Search2005_deploy" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/usrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="System.Web.Extensions" Namespace="System.Web.UI" TagPrefix="asp" %>
<link rel="stylesheet" type="text/css" href="../css/GridStyle.css" />
<script language="javascript" src="../js/UsrCtrlReport.js?v=1" type="text/javascript"></script>
<script language="javascript">
    function postBackHiddenField(hiddenFieldID) {
        var hiddenField = $get(hiddenFieldID);
        if (hiddenField) {
            hiddenField.value = (new Date()).getTime();
            __doPostBack(hiddenFieldID, '');
        }
    }
    function fnSelect() {
        postBackHiddenField('hidfnchange');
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
<table border="0" cellpadding="0" cellspacing="0" width="853" bgcolor="#9dc7f6">
    <tr>
        <td class="hiddencol">
            <asp:Label id="Label1" runat="server" Text="Label"></asp:Label></td>
    </tr>
    <tr>
        <td class="hiddencol">
            <asp:Button ID="btnSelect" runat="server" CssClass="btn" Text="Select" />
            <asp:Button ID="Button1" runat="server" CssClass="btn" Text="Select All " />
        </td>
    </tr>
    <tr>
        <td>
            <asp:UpdatePanel id="UpdatePanel1" updatemode="conditional" runat="server">
                <contenttemplate>
<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>
<td>
<asp:HiddenField id="hidQuery" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidfnchange" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidItemID" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidPropertysess" runat="server"></asp:HiddenField>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>
<td class="lbl">Part Number</td>
<td>
<usrctrl:SearchList id="usrctrlPartNumber" tabIndex="5" runat="server" WebFunctionName="UsrctrlPartNumber" WebServiceName="SearchList" ItemSelectedJsFn="fnPartNumber();" DelayTime="250" ListHeight="170" UsrCtrlWidth="200" UsrCtrllistWidth="205" MaxLength="50" ValidateJsFn="fnPartNumberValidate()"></usrctrl:SearchList>
<asp:HiddenField id="hid_usrctrlPartNumber" runat="Server"></asp:HiddenField>
</td>
<td class="lbl">Item Name</td>
<td>
<usrctrl:SearchList id="usrctrlItemName" tabIndex="5" runat="server" WebFunctionName="UsrctrlItemName" WebServiceName="SearchList" ItemSelectedJsFn="fnItemName();" DelayTime="250" ListHeight="170" UsrCtrlWidth="200" UsrCtrllistWidth="205" MaxLength="50" ValidateJsFn="fnitemValidate();"></usrctrl:SearchList>
<asp:HiddenField id="hid_usrctrlItemName" runat="Server"></asp:HiddenField>
</td>
<td class="lbl">Property Group</td>
<td><asp:DropDownList id="cboPropertyGroup" runat="server" tabIndex="5"  autopostback="true" onchange="fnSelect();"  CssClass="txtbox"></asp:DropDownList></td>
<td colspan="2">&nbsp;</td>
</tr>
</table>
</td>
</tr>
<tr>
<td class="hiddencol" >
    <asp:Label id="lblerrmsg" runat="server"></asp:Label></td>
</tr>
<tr>
<td class="hiddencol">
<asp:Button id="btnSearch" runat="server" Text="Search" CssClass="btn" BorderWidth="1px"></asp:Button> 
<asp:Button id="btnClear" onclick="btnClear_Click" runat="server" Text="Clear" CssClass="btn" BorderWidth="1px"></asp:Button>
</td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td>
<asp:datalist runat=server id=GVProperties RepeatColumns="3" RepeatDirection="Horizontal">
<HeaderTemplate>
<%--<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>--%>
</HeaderTemplate>
<ItemTemplate>
<td class="lbl">
<label id=lblpropertyid runat =server  class ="hiddencol" ><%#Container.DataItem("propertyid")%></label>
<label id=lbltype runat =server  class ="hiddencol" ><%#Container.DataItem("type")%></label>
<label id=lblname runat =server class ="hiddencol"  ><%#Container.DataItem("name")%></label><%#Container.DataItem("name")%>&nbsp; 
</td>
<td>
<usrctrl:SearchList id="propertyvalue" runat="server" WebFunctionName="Usrctrlpropertyvalue" WebServiceName="SearchList" ItemSelectedJsFn="fnpropertyName();" TextOnChangeJSFn="fnTextChange();" DelayTime="250" ListHeight="170" UsrCtrlWidth="200" UsrCtrllistWidth="205" MaxLength="50" ValidateJsFn="fnpropertyValidate();"></usrctrl:SearchList>
<asp:HiddenField ID="propertyvaluetxt" runat="Server"></asp:HiddenField>
<%--<input type="hidden" id="propertyvaluetxt" runat="server" />--%>
<%--<asp:TextBox runat=server  CssClass ="txtbox" ID="propertyvalue"></asp:TextBox>--%>
</td>
</ItemTemplate>
<FooterTemplate>
<%--</tr>
</table>--%>
            </FooterTemplate>
</asp:datalist>
        </td>
    </tr>
    <tr>
        <td>
            <table border="0" cellpadding="0" cellspacing="0" width="853">
                <tr>
                    <td>
                        <asp:GridView id="GVItems" runat="server" PageSize="10" OnPageIndexChanging="grdView_PageIndexChanging" AllowPaging="true" AutoGenerateSelectButton="false" AutoGenerateEditButton="false" AutoGenerateDeleteButton="false">
                            <headerstyle cssclass="grd_head" />
                            <rowstyle cssclass="grd_altcolrs" />
                            <alternatingrowstyle cssclass="grd_content" />
                            <footerstyle cssclass="grd_head" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
</contenttemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
<script language="javascript">
    fnGeneral1();
</script>
