<%@ Page Language="VB" AutoEventWireup="false" CodeFile="logout.aspx.vb" Inherits="General_logout" %>

<!DOCTYPE html>
<html>
<head>
    <title>Logged Out &middot; IDEATEC</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="../css/branch.css?v=1" type="text/css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/@tabler/icons-webfont@latest/tabler-icons.min.css" />
    <script type="text/javascript">
      (function () {
        // ── Notify every other same-origin tab to log out ──────────────
        // Each listening tab (e.g. WelcomMenu / Smart Navigation) closes
        // itself if it can, otherwise redirects here. This covers the case
        // where the menu tab and a transaction tab are open side by side and
        // the opener link is broken (target="_blank" defaults to noopener).
        try {
          if ('BroadcastChannel' in window) {
            var ch = new BroadcastChannel('psi-auth');
            ch.postMessage('logout');
          }
        } catch (e) { }
        // Fallback signal for browsers without BroadcastChannel.
        try { localStorage.setItem('psi-logout', String(new Date().getTime())); } catch (e) { }

        // Logout from a CHILD page (Customer, Sales, etc.):
        //   window.opener = WelcomMenu (opened via window.open() from login page)
        //   window.opener.close() works reliably because WelcomMenu was script-opened.
        // Logout from WelcomMenu itself:
        //   window.opener is null — nothing to close, just show this page.
        if (window.opener && !window.opener.closed) {
          try { window.opener.close(); } catch (e) { }
        }
      })();
    </script>
</head>
<body class="br-body">
    <form runat="server">
        <div class="br-card">
            <div class="br-head">
                <img class="br-logo" src="../images/logo.png" alt="IDEATEC" />
                <h1>Signed Out</h1>
                <p>Your session has ended securely.</p>
            </div>
            <div class="br-inner" style="text-align: center;">
                <div style="width:64px;height:64px;border-radius:50%;background:rgba(34,197,94,.12);display:inline-flex;align-items:center;justify-content:center;margin-bottom:14px;">
                    <i class="ti ti-circle-check" style="font-size:36px;color:#16a34a;"></i>
                </div>
                <div style="font-size:18px;font-weight:800;color:#1e293b;margin-bottom:4px;">You have been successfully logged out</div>
                <div style="font-size:13px;color:#64748b;margin-bottom:6px;">
                    Thanks for using <asp:Label ID="lblcomp" runat="server"></asp:Label>.
                </div>
                <a href="../Base.aspx" class="br-btn" style="text-decoration:none;display:flex;align-items:center;justify-content:center;gap:8px;">
                    <i class="ti ti-login-2"></i> Login Again
                </a>
                <div style="margin-top:22px;font-size:12px;color:#94a3b8;">
                    &copy; 2007 IDEATEC Softwares (India) Pvt Ltd. All rights reserved.
                </div>
            </div>
        </div>
    </form>
</body>
</html>
