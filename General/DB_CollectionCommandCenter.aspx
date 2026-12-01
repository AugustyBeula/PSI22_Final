<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="DB_CollectionCommandCenter.aspx.vb" Inherits="General_DB_CollectionCommandCenter" title="Collection Command Center" %>
<%-- ============================================================================
     COLLECTION COMMAND CENTER  (DashBoard menu)
     Data : USP_DB_CollectionCommandCenter  (App_Data/SQL/USP_DB_CollectionCommandCenter.sql)
     Look : css/collection-dashboard.css   (all rules scoped under .ccc)
     Draw : js/CollectionCommandCenter.js  (renders window.CCC_DATA)
     Views: ?view=top | mid | entry   &br=<BranchID>   &ex=<ExecutiveID>
     ============================================================================ --%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<link href="../css/collection-dashboard.css?v=19" rel="stylesheet" type="text/css" />

<div class="ccc" id="cccApp">

  <div class="ccc-topbar">
    <div class="ccc-brand">
      <div class="ccc-brand__mark"><i class="ti ti-report-money"></i></div>
      <div>
        <div class="ccc-brand__title">Collection Command Center</div>
        <div class="ccc-brand__sub"><span class="livedot"></span> Live · Sales-to-Cash</div>
      </div>
    </div>
    <div class="ccc-roletoggle" id="cccRoles" role="tablist" aria-label="Dashboard role view"></div>
  </div>

  <div class="ccc-filterbar" id="cccFilters"></div>

  <div class="ccc-main" id="cccMain">
    <div class="ccc-empty">Loading dashboard…</div>
  </div>

</div>

<asp:Literal ID="litData" runat="server" EnableViewState="false"></asp:Literal>
<script type="text/javascript" src="../js/CollectionCommandCenter.js?v=15"></script>
</asp:Content>
