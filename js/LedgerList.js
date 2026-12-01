function fnLedgerList() {
    var hidLedgerTypeID = document.getElementById("hidLedgerTypeID");
    window.open("../FA/TN_LedgerTypeModify.aspx?LedgerTypeID=" + hidLedgerTypeID.value);
}
