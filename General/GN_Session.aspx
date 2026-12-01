<%@ Page Language="VB" AutoEventWireup="false" CodeFile="GN_Session.aspx.vb" Inherits="GN_Session" %>

<!DOCTYPE html>
<html>
<head>
    <title><%=Session("productnm")%>::Session</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="../css/branch.css?v=1" type="text/css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/@tabler/icons-webfont@latest/tabler-icons.min.css" />
</head>
<body class="br-body">
    <form runat="server">
        <div class="br-card">
            <div class="br-head">
                <img class="br-logo" src="../images/logo.png" alt="IDEATEC" />
                <h1>Session Expired</h1>
                <p>For your security, you've been signed out.</p>
            </div>
            <div class="br-inner" style="text-align: center;">
                <div style="width:64px;height:64px;border-radius:50%;background:rgba(245,158,11,.14);display:inline-flex;align-items:center;justify-content:center;margin-bottom:14px;">
                    <i class="ti ti-clock-exclamation" style="font-size:36px;color:#d97706;"></i>
                </div>
                <div style="font-size:18px;font-weight:800;color:#1e293b;margin-bottom:4px;">
                    <asp:Label ID="lblhead" runat="server">Your session has expired</asp:Label>
                </div>
                <div style="font-size:13px;color:#64748b;margin-bottom:18px;">Please log in again to continue.</div>
                <a href="../Base.aspx" class="br-btn" style="text-decoration:none;display:flex;align-items:center;justify-content:center;gap:8px;">
                    <i class="ti ti-login-2"></i> Login
                </a>
                <div style="margin-top:22px;font-size:12px;color:#94a3b8;">
                    &copy; 2007 <asp:Label ID="lblcomp" runat="server"></asp:Label>. All rights reserved.
                </div>
            </div>
        </div>
    </form>
</body>
</html>
