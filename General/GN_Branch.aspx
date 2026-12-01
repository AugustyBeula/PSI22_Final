<%@ Page Language="VB" AutoEventWireup="false" CodeFile="GN_Branch.aspx.vb" Inherits="General_GN_Branch" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Branch Selection &middot; IDEATEC</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="../css/stylz.css?v=5" type="text/css" rel="stylesheet" />
    <link href="../css/psi-redesign.css?v=12" rel="stylesheet" type="text/css" />
    <link href="../css/branch.css?v=4" type="text/css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/@tabler/icons-webfont@latest/tabler-icons.min.css" />
</head>
<body class="br-body">
    <form id="form1" runat="server">
        <div class="br-card">
            <div class="br-head">
                <img class="br-logo" src="../images/logo.png" alt="IDEATEC" />
                <h1>Branch Selection</h1>
                <p>Choose a branch to continue to your dashboard.</p>
            </div>
            <div class="br-inner">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="br-err"></asp:Label>

                <label class="br-label" for="cboBranch">Branch</label>
                <div class="br-field">
                    <i class="ti ti-git-branch"></i>
                    <asp:DropDownList runat="server" ID="cboBranch" CssClass="txtbox"></asp:DropDownList>
                </div>

                <asp:Button ID="btnSubmit" runat="server" CssClass="br-btn" Text="Continue"
                    OnClientClick="return brValidate();" />
            </div>
        </div>
    </form>

    <script type="text/javascript">
        // Require a branch before posting back (value "-1" is the "Select" item).
        function brValidate() {
            var sel = document.getElementById('cboBranch');
            if (sel && sel.value === '-1') {
                alert('Please select a branch to continue.');
                sel.focus();
                return false;
            }
            return true;
        }
    </script>
</body>
</html>
