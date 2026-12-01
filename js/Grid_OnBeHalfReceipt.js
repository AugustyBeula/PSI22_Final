// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";

var Gridctrlstrloc=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var pageCtrlStroc =masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL" +"_";

var usrctrl_OtherBranch;
var usrctrl_OtherBranchID;
var txt_OtherBranchID;
var txt_OnAmount;
var txt_OnBehalfReceiptID;
var txt_ReceiptID;

    function fnOnBahalfElements()
    {
        usrctrl_OtherBranch=document.getElementById(Gridctrlstrloc+"usrctrl_OtherBranch_txtsearch");
        usrctrl_OtherBranchID=document.getElementById(Gridctrlstrloc+"usrctrl_OtherBranch_id");
        txt_OtherBranchID=document.getElementById(Gridctrlstrloc+"txt_OtherBranchID");
        txt_OnAmount=document.getElementById(Gridctrlstrloc+"txt_Amount");
        txt_OnBehalfReceiptID=document.getElementById(Gridctrlstrloc+"txt_OnBehalfReceiptID");
        txt_ReceiptID=document.getElementById(Gridctrlstrloc+"txt_ReceiptID");
    }
    function fnOnBeHalfSelectItem()
    {
        fnOnBahalfElements();
        txt_OtherBranchID.value=usrctrl_OtherBranchID.value;
    }
    function fnGridValidateOnBeHalf()
    {
        var strerrmsg="";
        fnOnBahalfElements();
        fnGetGridElements();
        fnElements();
        fnGridBtnCtrl(false, pageCtrlStroc);
        
        if (txtBillNo.value != "" )
           strerrmsg +="Update the Voucher Grid details \n";
        
        
        if(fnIsValidNumber(txt_OnAmount.value)==false)
            txt_OnAmount.value="";

                
        if(fnIsValidNumber(txt_Amount.value)==false)
            txt_Amount.value="";

        if(trimAll(txt_Amount.value)=="")
            strerrmsg+="Amount\n"; 

        if(trimAll(usrctrl_OtherBranchID.value)=="")
            strerrmsg +="Branch \n";
            
        if(trimAll(txt_OnAmount.value)=="")
            strerrmsg +="Branch Amount \n";
            
        if((parseFloat(txt_Amount.value) - parseFloat(hid_total.value))< parseFloat(txt_OnAmount.value))
            strerrmsg+="Total Current Collected must be Less than Amount\n"; 


        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            fnGridBtnCtrl(true, pageCtrlStroc);
            return false;
        }
        else
        {
            txt_OnAmount.value=custRound(txt_OnAmount.value,RatePrecision);
            return true;
        }

    }