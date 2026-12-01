function OnEndCallback(s, e) {
    
    //if (s.cpRedirectUrl) {
    //    window.open(s.cpRedirectUrl, "_blank");  // open in new tab
    //    s.cpRedirectUrl = null; // clear
    //    if (window.parent && typeof window.parent.closePopup === "function") {
    //        window.parent.closePopup();
    //    } else {
    //        // fallback if opened as standalone page
    //        window.open('', '_blank');
    //        window.close();
    //    }
    //}

    //if (s.cpError) {
    //    alert(s.cpError);
    //    s.cpError = null;
    //}


    if (s.cpRedirectUrl) {
        window.open(s.cpRedirectUrl, "_blank");
        s.cpRedirectUrl = null;
    }

    if (s.cpError) {
        alert(s.cpError);
        s.cpError = null;
    }
}
