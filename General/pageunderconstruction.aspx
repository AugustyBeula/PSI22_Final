<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="pageunderconstruction.aspx.vb" Inherits="Test_pageunderconstruction" title="Page Under Construction" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <%-- Redesign: current-theme "under construction" card (blue gradient icon, title, message,
         Back / Home buttons). Original markup: pageunderconstruction.aspx.bak_predesign. --%>
    <style type="text/css">
        .puc-wrap { display: flex; justify-content: center; padding: 48px 16px 56px; }
        .puc-card {
            width: 100%; max-width: 520px; box-sizing: border-box;
            background: #fff; border: 1px solid #e3eaf5; border-radius: 16px;
            box-shadow: 0 10px 30px rgba(37, 99, 235, .10);
            padding: 36px 32px 30px; text-align: center;
            font-family: 'Segoe UI', system-ui, -apple-system, sans-serif;
        }
        .puc-icon {
            width: 72px; height: 72px; margin: 0 auto 18px; border-radius: 20px;
            display: flex; align-items: center; justify-content: center; font-size: 36px;
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 55%, #60a5fa 100%);
            box-shadow: 0 6px 16px rgba(37, 99, 235, .30);
        }
        .puc-title { margin: 0 0 8px; font-size: 22px; font-weight: 700; color: #1d3b5a; }
        .puc-text { margin: 0 0 24px; font-size: 14px; line-height: 1.55; color: #5b6b80; }
        .puc-actions { display: flex; justify-content: center; gap: 10px; flex-wrap: wrap; }
        .puc-btn {
            display: inline-flex; align-items: center; justify-content: center; gap: 6px;
            height: 36px; padding: 0 18px; border-radius: 8px; font-size: 13px; font-weight: 600;
            text-decoration: none; cursor: pointer; box-sizing: border-box;
        }
        .puc-btn--primary { background: linear-gradient(135deg, #2563eb, #3b82f6); color: #fff !important; border: 0; }
        .puc-btn--primary:hover { background: linear-gradient(135deg, #1d4ed8, #2563eb); }
        .puc-btn--ghost { background: #fff; color: #2563eb !important; border: 1px solid #bcd0f5; }
        .puc-btn--ghost:hover { background: #eef4ff; }
        html[data-theme="dark"] .puc-card { background: #1b2433; border-color: #2c3a50; }
        html[data-theme="dark"] .puc-title { color: #e6edf7; }
        html[data-theme="dark"] .puc-text { color: #a9b6c8; }
        html[data-theme="dark"] .puc-btn--ghost { background: transparent; color: #93b4ff !important; border-color: #3a4d6b; }
    </style>

    <div class="puc-wrap">
        <div class="puc-card">
            <div class="puc-icon">&#128679;</div>
            <h2 class="puc-title">Page under Construction</h2>
            <p class="puc-text">This page is being built and will be available soon.<br />Please check back later.</p>
            <div class="puc-actions">
                <a href="javascript:history.back();" class="puc-btn puc-btn--ghost">&#8592; Back</a>
                <a href="../WelcomMenu.aspx" onclick="if (typeof psiGoHome === 'function') { return psiGoHome(event); }" class="puc-btn puc-btn--primary">&#8962; Home</a>
            </div>
        </div>
    </div>
</asp:Content>
