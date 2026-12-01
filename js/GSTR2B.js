var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlStr = masterctrl + "_" + contentholder + "_";

var ddlRtrnPrd;
var hidtxn;
var pnlReqOTP;
var txtReqOTP;
var lblmsg;

function fnElements() {
    ddlRtrnPrd = document.getElementById(pageCtrlStr + "ddlRtrnPrd");
    hidtxn = document.getElementById(pageCtrlStr + "hidtxn");
    pnlReqOTP = document.getElementById(pageCtrlStr + "pnlReqOTP");
    txtReqOTP = document.getElementById(pageCtrlStr + "txtReqOTP");
    lblmsg = document.getElementById(pageCtrlStr + "lblmsg");
    btnRequestOTP = document.getElementById(pageCtrlStr + "btnRequestOTP");
}

function validateDateInput(input) {
    // Regular expression to check format MMYYYY
    const regex = /^(\d{2})(\d{4})$/;
    const match = input.match(regex);

    if (!match) {
        alert("Input does not match the MMYYYY format")
        return false; // Input does not match the MMYYYY format
    }

    const month = parseInt(match[1], 10);
    const year = parseInt(match[2], 10);

    // Validate the month
    if (month < 1 || month > 12) {
        alert("Invalid month")
        return false; // Invalid month
    }

    // You could also add additional validation for the year if needed, e.g., checking for a reasonable range
    if (year < 1900 || year > 2100) {
        alert("Invalid year")
        return false; // Invalid year
    }

    return true; // Input is in the correct format and the date is valid
}

function fnRequestOTP() {
    
    fnElements();
    hidtxn.value = "";
    txtReqOTP.value = "";
    var strerrmsg = "";

    if (ddlRtrnPrd.value == "-1")
    {
        alert("Enter Rtn Prd");
        ddlRtrnPrd.focus();
        return false;
    }
    else
    {
        //fnCallWS("GSTR2BService", ddlRtrnPrd.value, "getRequestOTP", fnRequestOTPResult)
        return true;
    }


    //if (validateDateInput(ddlRtrnPrd.value) == true)
    //{
    //    txtReqOTP.focus();
    //    fnCallWS("GSTR2BService", ddlRtrnPrd.value, "getRequestOTP", fnRequestOTPResult)
    //    return true;
    //} 
    //else
    //{
    //    ddlRtrnPrd.focus();
    //    return false;
    //}
       
}

function fnRequestOTPResult(strMsg) {
    
    fnElements();
    var str = "";
    str = strMsg.split(":")
    if (str[0] == "1") {
        $(".fullscreenfadeReqOTP").fadeTo(100, 1);
        hidtxn.value = str[1];
        pnlReqOTP.style.display = "table-cell";
    }
    else if (str[0] == "0") {
        $(".fullscreenfadeReqOTP").fadeOut(100, 1);
        hidtxn.value = "";
        pnlReqOTP.style.display = "none";

        alert(str[1])
        return false;
    }
}

function RequestHandlerload() {

}

function fnGeneral() {

}

function btnGetOTPOK() {
    
    fnElements();

    var strerr = "";

    if (txtReqOTP.value == "")
        strerr = "Enter OTP"

    if (strerr != "")
    {
        alert(strerr)
        return false;
    }
    else {
        //$(".fullscreenfadeReqOTP").fadeOut(400);
        //pnlReqOTP.style.display = "none";
        ////ddlRtrnPrd.value = "012025";
        //var strParam = "";
        //var strParam = "'" + hidtxn.value + "','" + txtReqOTP.value + "','" + ddlRtrnPrd.value + "'";
        ////if (parseInt(ddlRtrnPrd.value) >= 102024)
        //if (isGreater(ddlRtrnPrd.value, "092024"))
        //    fnCallWSParam("GSTR2BService", strParam, "getAuthToken", "fnAuthTokenResult")
        //else
        //    fnCallWSParam("GSTR2BService", strParam, "getAuthTokenOld", "fnAuthTokenResult")
        return true;
    }
}

function fnAuthTokenResult(strMsg) {
    
    var str = "";
    //str = strMsg.split(":")
    //if (str[0] == "1") {
    if (fnIsValidNumber(strMsg) == true)
    {
        lblmsg.innerText = "GSTR2B Downloaded Successfully";
    }
    else
    {
        lblmsg.innerText = strMsg;
    }
    
    //ddlRtrnPrd.disabled = true;
    //btnRequestOTP.disabled = true;
    //}
    //else {
    //    lblmsg.innerText = str[1];
    //    return false;
    //}
}

function TimeOutHandler(result) {
    alert("Timeout :" + result);
}

function ErrorHandler(result) {
    var msg = result.get_exceptionType() + "\r\n";
    msg += result.get_message() + "\r\n";
    msg += result.get_stackTrace();
    alert(msg);
}

function fnReset()
{
    fnElements();
    ddlRtrnPrd.value = "";
    lblmsg.innerText = "";
    ddlRtrnPrd.disabled = false;
    btnRequestOTP.disabled = false;
}

function isGreater(date1, date2) {
    // Extract month and year
    let month1 = date1.substring(0, 2);
    let year1 = date1.substring(2, 6);
    let month2 = date2.substring(0, 2);
    let year2 = date2.substring(2, 6);

    // Convert to comparable format (YYYYMM)
    let formattedDate1 = parseInt(year1 + month1); // e.g., 202501
    let formattedDate2 = parseInt(year2 + month2); // e.g., 202410

    // Compare and return result
    return formattedDate1 > formattedDate2;
}