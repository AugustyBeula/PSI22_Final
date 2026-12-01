<%@ Control Language="VB" AutoEventWireup="false" Inherits="usrctrl_UsrCtrk_CustProperty_Search, Search2005_deploy" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/usr_ctrl/usrctrl_searchlistver2.ascx" %>
<%@ Register Assembly="System.Web.Extensions" Namespace="System.Web.UI" TagPrefix="asp" %>
<link rel="stylesheet" type="text/css" href="../css/GridStyle.css" />

<script language="javascript" src="../js/UsrCtrlCustProperty.js?v=1" type="text/javascript"></script>

<script language='javascript'>
   function postBackHiddenField(hiddenFieldID) 
    {
        var hiddenField = $get(hiddenFieldID);
        if (hiddenField)
        {
           hiddenField.value = (new Date()).getTime();
           __doPostBack(hiddenFieldID,'');
        }
     }
 function fnSelect()
 { 
   postBackHiddenField('hidfnchange');
 }
 function fnChange(ctrl,uomscale)
 {
 ctrl.value =custRound(ctrl.value,uomscale);
 }
  function fnGeneral1()
 {
      var masterctrl="IdeatecTransaction";
      var contentholder="ContentPlaceHolder1";
      var PagectrlBasestr=masterctrl +"_" + contentholder+"_"  ;
      GV_Items=document.getElementById(PagectrlBasestr+"GVItems");  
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
  function RequestHandlerload() 
                {
                
                  Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnGeneral1);
                } 
                function fnGeneral()
                {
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
<table bgcolor="#9dc7f6" cellspacing="0" cellpadding="0" width="850" align="center"
    border="0">
    <tr>
        <td class="head" bgcolor="#3c7eae" colspan="6">
            Customer Property Search</td>
    </tr>
    <tr>
    <td height="20"></td>
    </tr>
    <tr>
        <td colspan="6">
            <asp:Label ID="Label1" runat="server" CssClass="hiddencol" Text="Label"></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="center" class="hiddencol">
            <asp:Button ID="btnSelect" runat="server" CssClass="btn" Text="Select" />
            <asp:Button ID="Button1" runat="server" CssClass="btn" Text="Select All " />
        </td>
    </tr>
    <tr>
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
                <ContentTemplate>
                    <table border="0" cellpadding="0" cellspacing="0" width="850">
                        <tbody>
                            <tr>
                                <td>
                                    <asp:HiddenField ID="hidQuery" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidfnchange" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidCustomerID" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidPropertysess" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidReset" runat="server"></asp:HiddenField>
                                </td>
                            </tr>
                            <tr>
                                <td class="lbl">
                                    Customer Name</td>
                                <td>
                                    <usrctrl:SearchList ID="usrctrlCustName" TabIndex="150" runat="server" WebFunctionName="UsrctrlCustName"
                                        WebServiceName="SearchList" ItemSelectedJsFn="fnCustName();" DelayTime="250" UsrCtrlListWidth="450"
                                        ListHeight="170" maxlength="50" ValidateJsFn="fncustValidate();"></usrctrl:SearchList>
                                    <asp:HiddenField ID="hid_usrctrlCustName" runat="Server"></asp:HiddenField>
                                </td>
                                <td class="lbl">Property Group</td>
                                <td align="left">
                                    <asp:DropDownList ID="cboPropertyGroup" runat="server" AutoPostBack="true" onchange="fnSelect();"
                                        CssClass="txtbox" TabIndex="151">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td class="hiddencol">
                                    <asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="hiddencol">
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" BorderWidth="1px">
                                    </asp:Button>
                                    <asp:Button ID="btnClear" OnClick="btnClear_Click" runat="server" Text="Clear" CssClass="btn"
                                        BorderWidth="1px"></asp:Button>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="6">
                                    <asp:DataList runat="server" ID="GVProperties" RepeatColumns="3" RepeatDirection="Horizontal">
                                        <HeaderTemplate>
                                           <%-- <table width="750" border="0" cellspacing="0" cellpadding="0">
                                                <tr align="left">--%>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <td width="359" align="right" class="lbl">
                                                <label id="lblpropertyid" runat="server" class="hiddencol">
                                                    <%#Container.DataItem("propertyid")%>
                                                </label>
                                                <label id="lbltype" runat="server" class="hiddencol">
                                                    <%#Container.DataItem("type")%>
                                                </label>
                                                <label id="lblname" runat="server" class="hiddencol">
                                                    <%#Container.DataItem("name")%>
                                                </label>
                                                <%#Container.DataItem("name")%>
                                                &nbsp;
                                            </td>
                                            <td width="359">
                                                <usrctrl:SearchList ID="propertyvalue" runat="server" WebFunctionName="UsrctrlCustpropertyvalue"
                                                    WebServiceName="SearchList" ItemSelectedJsFn="fnCustpropertyName();" TextOnChangeJSFn="fnCustTextChange();"
                                                    DelayTime="250" ListHeight="170" UsrCtrlWidth="200" UsrCtrlListWidth="205" MaxLength="50"
                                                    ValidateJsFn="fnCustpropertyValidate();" TabIndex="152"></usrctrl:SearchList>
                                                <asp:HiddenField ID="propertyvaluetxt" runat="Server"></asp:HiddenField>
                                                <%--<input type="hidden" id="propertyvaluetxt" runat="server" />--%>
                                                <%--    <asp:TextBox runat="server"  CssClass ="txtbox" ID="propertyvalue"></asp:TextBox>--%>
                                            </td>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <%--</tr> </table>--%>
                                        </FooterTemplate>
                                    </asp:DataList>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="6">
                                    <asp:GridView ID="GVItems" runat="server" PageSize="10" OnPageIndexChanging="grdView_PageIndexChanging"
                                        AllowPaging="true" AutoGenerateSelectButton="false" AutoGenerateEditButton="false"
                                        AutoGenerateDeleteButton="false">
                                        <HeaderStyle CssClass="grd_head" />
                                        <RowStyle CssClass="grd_altcolrs" />
                                        <AlternatingRowStyle CssClass="grd_content" />
                                        <FooterStyle CssClass="grd_head" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
            <br />
        </td>
    </tr>
</table>

<script language='javascript'>
 fnGeneral1();

</script>

