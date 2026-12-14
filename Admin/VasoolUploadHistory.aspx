<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="VasoolUploadHistory.aspx.vb" Inherits="Admin_VasoolUploadHistory" Title="Vasool Upload History" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
function fnvalidate()
{

var strmsg=""
var cboExport = document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboExport")
if (cboExport.value == "-1"){
strmsg="Export Type \n"
}

if (strmsg != "")
{
var strerrmsg="Enter Valid Data For .\n"
alert(strerrmsg+strmsg);
return false;
}
else
return true;
}
    </script>

    <style type="text/css">
        /* ── Modern redesign for Vasool Upload History (card style; layout only, grid & controls unchanged) ── */
        .vuh-wrap { display:flex; justify-content:center; padding:24px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
        .vuh-card { width:100%; max-width:760px; background:#fff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); color-scheme:light; }
        .vuh-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; border-radius:16px 16px 0 0; }
        .vuh-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
        .vuh-card__title { font-size:17px; font-weight:700; line-height:1.2; }
        .vuh-card__sub { font-size:12px; opacity:.85; }
        .vuh-card__body { padding:20px 24px 20px; }
        .vuh-grid { overflow-x:auto; }
        .vuh-grid > table, .vuh-grid > div { margin:0 auto; }
        html body .vuh-grid .dxgvHeader { background:#eff6ff !important; color:#1e3a8a !important; font-weight:700; }
        /* Export bar */
        .vuh-export { display:flex; align-items:center; justify-content:center; gap:10px; flex-wrap:wrap; margin-top:18px; padding-top:16px; border-top:1px solid #e5e7eb; }
        .vuh-export span[id$="lblExpType"] { font-size:13px; font-weight:600; color:#334155; }
        html body .vuh-export select { width:140px !important; height:36px !important; padding:0 10px !important; border:1.5px solid #cbd5e1 !important; border-radius:8px !important;
            font-size:13px !important; background:#fff !important; color:#0f172a !important; }
        html body .vuh-export input[id$="btn_Export"] { width:auto !important; min-width:96px; height:36px !important; padding:0 18px !important; border:none !important; border-radius:8px !important;
            background:linear-gradient(135deg,#1d4ed8 0%,#2563eb 100%) !important; color:#fff !important; font-size:13px !important; font-weight:600; cursor:pointer; line-height:normal !important; }
    </style>

    <br />
    <div class="vuh-wrap">
        <div class="vuh-card">
            <div class="vuh-card__head">
                <div class="ico">&#128338;</div>
                <div>
                    <div class="vuh-card__title">Vasool Upload History</div>
                    <div class="vuh-card__sub">Ledger statement upload log</div>
                </div>
            </div>
            <div class="vuh-card__body">
                <div class="vuh-grid">
                <dx:ASPxGridView ID="GV_VasoolHistory" ClientInstanceName="GV_VasoolHistory" runat="server"
                    DataSourceID="Sql_vasoolUploadhistory" AutoGenerateColumns="false" Width="630">
                    <Settings  ShowHeaderFilterButton="true"  />
                    <Columns>
                        <dx:GridViewDataColumn Caption="S.No" FieldName="SNo" VisibleIndex="0" Width="80">
                        </dx:GridViewDataColumn>
                        <dx:GridViewDataDateColumn FieldName="PrepareDate" Caption="Initiated On" Width="180"
                            VisibleIndex="1">
                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy  hh:mm tt">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn FieldName="UploadDate" Caption="Completed On" Width="180"
                            VisibleIndex="2">
                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy  hh:mm tt" EncodeHtml="false"  >
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataColumn Caption="Status" Width="100" FieldName="UploadStatus"
                            VisibleIndex="3" CellStyle-HorizontalAlign="Left">
                        </dx:GridViewDataColumn>
                        <dx:GridViewDataColumn Caption="Attempts" FieldName="Attempt" VisibleIndex="4" Width="80">
                        </dx:GridViewDataColumn>
                    </Columns>
                </dx:ASPxGridView>
                </div>

                <div class="vuh-export">
                    <asp:Label ID="lblExpType" runat="server" Text="Export Type" CssClass="lbl" ></asp:Label>
                    <dx:ASPxGridViewExporter ID="gvexport_uploadhistory" GridViewID="GV_VasoolHistory" FileName="VasoolUploadHistory"
                        runat="server">
                    </dx:ASPxGridViewExporter>
                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                        <asp:ListItem Text="Select" Value="-1" Selected="True" ></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>

                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export"
                        OnClientClick="return fnvalidate()"></asp:Button>
                </div>
            </div>
        </div>
    </div>
    <br />
    <asp:SqlDataSource runat="server" ID="Sql_vasoolUploadhistory" SelectCommandType="StoredProcedure"
        SelectCommand="SP_20370_S_vUploadLog" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb"></asp:SqlDataSource>
</asp:Content>
