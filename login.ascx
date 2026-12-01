<%@ Control Language="VB" AutoEventWireup="false" CodeFile="login.ascx.vb" Inherits="login" %>

<script language='javascript' type='text/javascript' src="js/ideavalidation.js"></script>
<script language='javascript' type='text/javascript' src="js/index.js"></script>

<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="always">
    <ContentTemplate>
        <asp:HiddenField ID="hidoffset" runat="server" />

        <div class="lg-card">
            <%-- ── Brand panel ── --%>
            <div class="lg-brand">
                <img class="br-logo" width="100" height="100" style="align-self:center"  src="images/logo.png" alt="IDEATEC" />
                <h1>IDEATEC SOFTWARES</h1>
                <div class="lg-sub">(INDIA) PVT LTD</div>
                <div class="lg-tag">
                    <div><i class="ti ti-shopping-cart"></i> Production &middot; Sales &middot; Inventory</div>
                    <div><i class="ti ti-shield-check"></i> Secure business management suite</div>
                </div>
            </div>

            <%-- ── Login form ── --%>
            <div class="lg-form">
                <asp:Panel ID="pnlLogin" runat="server" DefaultButton="btnlogin">
                    <h2>Welcome Back</h2>
                    <p class="lg-welcome">Sign in to continue to your dashboard.</p>

                    <%-- server-side error (invalid credentials etc.) --%>
                    <asp:Label ID="lblErrormsg" runat="server" CssClass="lg-err"></asp:Label>
                    <asp:Label ID="lblerrmsg" runat="server" CssClass="lg-err"></asp:Label>

                    <div class="lg-field">
                        <label class="lg-label">User Name</label>
                        <div class="lg-input">
                            <i class="ti ti-user"></i>
                            <asp:TextBox runat="server" ID="txtLogin" AutoCompleteType="Disabled" CssClass="txtbox" placeholder="Enter your user name"></asp:TextBox>
                        </div>
                    </div>

                    <div class="lg-field">
                        <label class="lg-label">Password</label>
                        <div class="lg-input">
                            <i class="ti ti-lock"></i>
                            <asp:TextBox runat="server" ID="txtPassword" CssClass="txtbox" TextMode="Password" placeholder="Enter your password"></asp:TextBox>
                            <button type="button" class="lg-eye" onclick="return lgTogglePwd(this);" title="Show / hide password" tabindex="-1"><i class="ti ti-eye"></i></button>
                        </div>
                    </div>

                    <asp:HiddenField runat="server" ID="hidStatus" Value="0" />

                    <div class="lg-actions">
                        <asp:Button ID="btnlogin" runat="server" CssClass="lg-btn" Text="Sign In" OnClientClick="return fnvalidate();" />
                        <asp:Button ID="btnreset" runat="server" CssClass="lg-btn lg-btn--ghost" Text="Reset" OnClientClick="return Loginclear();" CausesValidation="false" />
                    </div>

                    <div class="lg-footnote">&copy; IDEATEC Softwares (India) Pvt Ltd</div>
                </asp:Panel>
            </div>
        </div>
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnlogin" EventName="Click" />
    </Triggers>
</asp:UpdatePanel>

<script type="text/javascript">
    // Show / hide the password field. The field id is the control's client id.
    function lgTogglePwd(btn) {
        var inp = document.getElementById('ctrlLogin_txtPassword');
        if (!inp) return false;
        var ic = btn.querySelector('i');
        if (inp.type === 'password') {
            inp.type = 'text';
            if (ic) ic.className = 'ti ti-eye-off';
        } else {
            inp.type = 'password';
            if (ic) ic.className = 'ti ti-eye';
        }
        return false;
    }
</script>
