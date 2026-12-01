    var strService="VoucherService";
    var masterctrl="IdeatecTransaction";
    var masterctrlsec="IdeatecMaster";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_";
    var pageCtrlBaseStrsec=masterctrlsec +"_" + contentholder+"_"  ;
    var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
    var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
    var AMDVCPagectrlstr=masterctrl +"_" + contentholder+"_" + "AMDVC_";


//        var hid_year;
//        var hid_GridFill;
//        var hid_Sessclr;
//        var hid_CRID;
//        var hid_DBID;
//        var hid_test;
    var hid_id;
    var cbo_Branch;
    var txt_VoucherNo;
    var cbo_VoucherType;
    var txt_Ref;
    var txt_Date;  
    var txt_Narration;
    var chk_AffectsBalance;
    var cbo_ChequeType;
    var txt_PaidTo;
    var txt_CheqNo;
    var txt_Dated;
    var hid_Debit;
    var hid_Credit;
    var hid_Year;
    var hid_Date;
    var btn_OtherInfo;
    var ddACTypeId;
    var ddACType_Id;
    var hid_div;
    var lbl_head;
    var hidStartFin;
    var hidEndFin;
    var txt_PaidToCash;
    var lblPaidToCash;
    var lblPaidTo;
    var lblReconsileDate;
    var HidVoucherTypeID;
    var hidmode;
    var btnCheqPrint;
    var flagclear;
    var hid_Ref_FA_VoucherID;
    var hidAccType;
    var divdt;
    var BtnManageimg;
    var ImgBtnItem;
    var DivIMG;
    var BtnPdfItem;
    var Btnpdfview;
    var DivPDF;
    var hidVTypeID;
    var chkImageNotRequired;
    var lblStatus;
    var txtGSTNo;
    var hidGSTNoFlag;
    var hidGUID;//-------FOR SESSION HANDLING - VIGNESHKANNAN -@ 05-Jul-2024---------''''''
    var TxtBillVouchingNO;
function fnElements()
    {
    
    hid_Debit=document.getElementById(pageCtrlStr+"hidDebit");
    hid_Credit=document.getElementById(pageCtrlStr+"hidCredit");
    hid_Year=document.getElementById(pageCtrlStr+"hidYear");
    hid_Date=document.getElementById(pageCtrlStr+"hidDate");
    hid_id=document.getElementById(pageCtrlStr+"hidid");
    //cbo_Branch=document.getElementById(pageCtrlStr+"cboBranch");
    txt_VoucherNo=document.getElementById(pageCtrlStr+"txtVoucherNo");
    cbo_VoucherType=document.getElementById(pageCtrlStr+"cboVoucherType");
    txt_Ref=document.getElementById(pageCtrlStr+"txtRef");
    txt_Date=document.getElementById(pageCtrlStr+"txtDate");
    txt_Narration=document.getElementById(pageCtrlStr+"txtNarration");
    //chk_AffectsBalance=document.getElementById(pageCtrlStr+"chkAffectsBalance");
    cbo_ChequeType=document.getElementById(pageCtrlStr+"cboChequeType");
    txt_PaidTo=document.getElementById(pageCtrlStr+"txtPaidTo");
    txt_CheqNo=document.getElementById(pageCtrlStr+"txtCheqNo");
    txt_Dated=document.getElementById(pageCtrlStr+"txtDated");
    btn_OtherInfo=document.getElementById(pageCtrlStr+"btnOtherInfo");
    div_PayInfo=document.getElementById(pageCtrlStr+"divPayInfo");
    div_Paid=document.getElementById(pageCtrlStr+"divPaid");
    hid_div=document.getElementById(pageCtrlStr+"hiddiv");
    gv_ID=document.getElementById(ctrlstrgrid+"GV_IdeaGrid");
    lbl_head=document.getElementById(pageCtrlStr+"lblhead");
    hidEndFin=document.getElementById(pageCtrlStr+"hidEndFin");
    hidStartFin=document.getElementById(pageCtrlStr+"hidStartFin");
    txt_PaidToCash=document.getElementById(pageCtrlStr+"txtPaidToCash");
    lblPaidToCash=document.getElementById(pageCtrlStr+"lblPaidToCash");
    lblPaidTo=document.getElementById(pageCtrlStr+"lblPaidTo");
    lblReconsileDate=document.getElementById(pageCtrlStr+"lblReconsileDate");
    HidVoucherTypeID=document.getElementById(pageCtrlStr+"HidVoucherTypeID");
    hidmode=document.getElementById(AMDVCPagectrlstr+"ctrlmode");
    btnCheqPrint = document.getElementById(pageCtrlStr + "btnCheqPrint");
    hid_Ref_FA_VoucherID = document.getElementById(pageCtrlStr + "hid_Ref_FA_VoucherID");
    hidAccType = document.getElementById(pageCtrlStr + "hidAccType");

    BtnManageimg = document.getElementById(pageCtrlStr + "BtnManageimg");
    ImgBtnItem = document.getElementById(pageCtrlStr + "ImgBtnItem");
    DivIMG = document.getElementById(pageCtrlStr + "DivIMG");
    BtnPdfItem = document.getElementById(pageCtrlStr + "BtnPdfItem");
    Btnpdfview = document.getElementById(pageCtrlStr + "Btnpdfview");
    DivPDF = document.getElementById(pageCtrlStr + "DivPDF");

    divdt = document.getElementById(pageCtrlStr + "divdt");
    hidVTypeID = document.getElementById(pageCtrlStr + "hidVTypeID");
    chkImageNotRequired = document.getElementById(pageCtrlStr + "chkImageNotRequired");
    lblStatus = document.getElementById(pageCtrlStr + "lblStatus");

    hidGUID = document.getElementById(pageCtrlStr + "hidGUID");//-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

    hidSaveNewVoucher = document.getElementById(pageCtrlStr + "hidSaveNewVoucher");
    btnSaveAsNew = document.getElementById(pageCtrlStr + "btnSaveAsNew");
    pnlSaveAsNew = document.getElementById(pageCtrlStr + "pnlSaveAsNew");

    txtGSTNo = document.getElementById(pageCtrlStr + "txtGSTNo");
    hidGSTNoFlag = document.getElementById(pageCtrlStr + "hidGSTNoFlag");
    TxtBillVouchingNO = document.getElementById(pageCtrlStr + "txtBillVouching");
}
       
function fnvoucher()
{    
    fnElements();
    ddACTypeId=document.getElementById(ctrlstrgridbtn+"dd_ACTypeId");
    ddACType_Id=document.getElementById(ctrlstrgridbtn+"dd_ACType_Id");
    var strfirstAC;
    strfirstAC=cbo_VoucherType.value;
    var strACSplit=strfirstAC.split(":");
    if(strACSplit[1]==1)
    {
        ddACTypeId.selectedIndex=0;
        ddACType_Id.value=1;
        hidAccType.value =1;
    }
    else
    {
        ddACTypeId.selectedIndex=1;
        ddACType_Id.value=2;
        hidAccType.value =2;
    }

    if(strACSplit[0]==1 || strACSplit[0]==2)
    {
        btn_OtherInfo.disabled=false;
        btn_OtherInfo.style.display="table-cell";
        txt_PaidToCash.value="";
        cbo_ChequeType.value="-1";
        txt_PaidTo.value="";
        txt_CheqNo.value="";
        txt_Dated.value="";
        lbl_head.innerText="";
        div_PayInfo.style.display="none";
        div_Paid.style.display="none";
    //                    btn_OtherInfo.style.display="none";
    }
    else
    {
        txt_PaidToCash.value="";
        cbo_ChequeType.value="-1";
        txt_PaidTo.value="";
        txt_CheqNo.value="";
        txt_Dated.value="";
        lbl_head.innerText="";
        div_PayInfo.style.display="none";
        div_Paid.style.display="none";
        btn_OtherInfo.style.display="none";
    }

    if(gv_ID.rows.length>1 || gv_ID!=null )     
        postBackHiddenField(pageCtrlStr+"hidSessGridClr");
}

function fnservice()
{
    return strService;
}
        

function fnOtherInfo()
{
    var strerrmsg="";
    var inti;
    fnElements();
    //var hid_div=document.getElementById(pageCtrlStr+"hiddiv");
   
    if(gv_ID.rows.length<=1 || gv_ID==null )
        strerrmsg+="Voucher- Ledger Details \n";
        
//    if(gv_ID.rows.length>4)
//        strerrmsg+="Voucher- Ledger Details should be 2 Rows  \n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    var strfirstAC;
    strfirstAC=cbo_VoucherType.value;
    var strACSplit=strfirstAC.split(":");
        
   // alert(hid_div.value);
    if(hid_div.value==2)
    {
         //alert(div_PayInfo.style.display);
        
         if(div_PayInfo.style.display=="table-cell")
         {
             lbl_head.innerText="";
             div_PayInfo.style.display="none";
             div_Paid.style.display="none";
             return true;
         }
         else
         {
             if(strACSplit[0]==1)
             {
                 lbl_head.innerText="Cheque Receipt Voucher Information"
                 lblPaidToCash.innerText="Rcvd From";
                 lblPaidTo.innerText="Rcvd From";
             }
             if(strACSplit[0]==2)
             {
                 lbl_head.innerText="Cheque Payment Voucher Information"
                 lblPaidToCash.innerText="Paid To";
                 lblPaidTo.innerText="Paid To";
             }
             div_PayInfo.style.display="table-cell";
             div_Paid.style.display="none";
             return true;
         }
    }
    else if(hid_div.value==1)
    {
       // alert(div_PayInfo.style.display);
        if( div_Paid.style.display=="table-cell")
        {
            lbl_head.innerText="";
            div_PayInfo.style.display="none";
            div_Paid.style.display="none";
            return true;
        }
        else
        {
            if(strACSplit[0]==1)
            {
                lbl_head.innerText="Cash Receipt Voucher Information"
                lblPaidToCash.innerText="Rcvd From";
                lblPaidTo.innerText="Rcvd From";
            }
            if(strACSplit[0]==2)
            {
                lbl_head.innerText="Cash Payment Voucher Information"
                lblPaidToCash.innerText="Paid To";
                lblPaidTo.innerText="Paid To";
            }
            
            div_PayInfo.style.display="none";
            div_Paid.style.display="table-cell";
            return true;
        }
    }
    else
        return false;
  
}

function fnvalidate()
{     
    var strerrmsg="";
    fnElements();

    if(cbo_VoucherType.value=="-1")
        strerrmsg+="VoucherType \n";

    if(trimAll(txt_Date.value)=="")
        strerrmsg+="Date \n";

    if(trimAll(hid_Debit.value)=="") 
        strerrmsg+="Enter Debit Ledger \n";

    if(trimAll(hid_Credit.value)=="")
        strerrmsg+="Enter Credit Ledger \n";

    if(gv_ID.rows.length<=1 || gv_ID==null )
        strerrmsg+="Ledger Details \n";

    if ((trimAll(hid_Debit.value)!="") && (trimAll(hid_Credit.value)!=""))
    if(hid_Debit.value!=hid_Credit.value)
        strerrmsg+="Credit & Debit Total should be Equal \n";

    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
    if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
        strerrmsg+="Voucher Date should be Less than or Equal to Current Date\n";
    else
    {
        var strErrdt=fnChkFinDate(txt_Date.value,"Voucher");
        if(strErrdt!="1")
            strerrmsg +=strErrdt;
    }

    if(trimAll(txt_CheqNo.value)!="" || cbo_ChequeType.value!="-1")
    {
        if(cbo_ChequeType.value=="-1")
           strerrmsg+="ChequeType \n";
           //Paidto Name Compulsory
        if(txt_PaidTo.value=="")
           strerrmsg+="Enter Paid to Name \n";
        if (txt_CheqNo.value=="")
           strerrmsg+="CheqNo \n"; 
        if (txt_Dated.value=="")
           strerrmsg+="Cheqdate \n";        
    }    
    var tr= txt_Narration.value.length
    if(tr>1000) 
        strerrmsg+="Narration length with in 1000 Characters\n";

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
        return true;
}

           
function CallWebMethod(methodType)
{
    
    lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText ="";

    var stractive=true;
    var strinactive=false;

    fnElements();

    var strparam="";

        switch(methodType)
            {
            case "insert":
                if(updateChecking()==true)
                { 
                    ModeFlag = true;
                    strparam = fnconcat("CompanyID", OleDbTypeTinyInt, "CID", 1);
                    strparam += fnconcat("BranchID", OleDbTypeInteger, "BID", 1);
                    var strfirstAC;
                    strfirstAC = cbo_VoucherType.value;
                    var strACSplit = strfirstAC.split(":");
                    strparam += fnconcat("FA_VoucherTypeID", OleDbTypeInteger, strACSplit[0], 1);
                    strparam += fnconcat("Year", OleDbTypeInteger, hid_Year.value, 1);

                    if (hidSaveNewVoucher.value == "1") {
                        strparam += fnconcat("Date", OleDbTypeDBDate, txtSaveAsNewDate.GetText(), 1);
                    }
                    else {
                        strparam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
                    }

                    //strparam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
                    strparam += fnconcat("Reference", OleDbTypeVarChar, txt_Ref.value, 1);
                    strparam += fnconcat("Narration", OleDbTypeVarChar, fnNewLineChar(txt_Narration.value), 1);
                    strparam += fnconcat("External", OleDbTypeBoolean, false, 1);
                    strparam += fnconcat("DetailsCount", OleDbTypeInteger, "DCount", 1);
                    strparam += fnconcat("AffectsBalance", OleDbTypeBoolean, true, 1); //chk_AffectsBalance.checked,1);
                    if (hid_div.value == 2) {
                        strparam += fnconcat("FromTo", OleDbTypeVarChar, txt_PaidTo.value, 1);
                    }
                    else {
                        strparam += fnconcat("FromTo", OleDbTypeVarChar, txt_PaidToCash.value, 1);
                    }
                    if (cbo_ChequeType.value != "-1") {                        
                        strparam += fnconcat("ChequeBank", OleDbTypeVarChar, cbo_ChequeType.options[cbo_ChequeType.selectedIndex].text, 1);
                         }
                    else {
                        strparam += fnconcat("ChequeBank", OleDbTypeVarChar, "", 1);
                    }
                    strparam += fnconcat("ChequeNo", OleDbTypeVarChar, txt_CheqNo.value, 1);

                    if (txt_Dated.value != "") {
                        if (hidSaveNewVoucher.value == "1") {
                            strparam += fnconcat("ChequeDate", OleDbTypeDBDate, txtSaveAsNewDate.GetText(), 1);
                        }
                        else {
                            strparam += fnconcat("ChequeDate", OleDbTypeDBDate, txt_Dated.value, 1);
                        }
                    }
                    else {
                        strparam += fnconcat("ChequeDate", OleDbTypeDBDate, txt_Dated.value, 1);
                    }

                    //strparam += fnconcat("ChequeDate", OleDbTypeDBDate, txt_Dated.value, 1);
                    strparam += fnconcat("ToBeReconsiled", OleDbTypeBoolean, "TBRec", 1);
                    if (cbo_ChequeType.value == "-1")
                        strparam += fnconcat("ChequeType", OleDbTypeTinyInt, "", 1);
                    else
                        strparam += fnconcat("ChequeType", OleDbTypeTinyInt, cbo_ChequeType.value, 1);

                    if (chkImageNotRequired.checked==true)
                        strparam += fnconcat("IsImageRequired", OleDbTypeTinyInt, 1, 1);
                    else
                        strparam += fnconcat("IsImageRequired", OleDbTypeTinyInt, 0, 1);
                    strparam += fnconcat("GSTNo", OleDbTypeVarChar, txtGSTNo.value, 1);
                    return strparam + "^" + hidGUID.value;//-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    break;
                }
                else {
                    alert("Update the Grid Details");
                    return "";
                }

                case "update":
                    if (updateChecking() == true) {
                    ModeFlag=true;
                    strparam = fnconcat("FA_VoucherID" , OleDbTypeBigInt  ,hid_id.value,1);
                    strparam += fnconcat("CompanyID" , OleDbTypeTinyInt  ,"CID",1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    var strfirstAC;
                    strfirstAC=cbo_VoucherType.value;
                    var strACSplit=strfirstAC.split(":");
                    strparam += fnconcat("FA_VoucherTypeID" , OleDbTypeInteger  , strACSplit[0],1);
//                            strparam += fnconcat("FA_VoucherTypeID" , OleDbTypeInteger  , cbo_VoucherType.value,1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hid_Year.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate   , txt_Date.value,1);      
                    strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Ref.value,1);
                    strparam += fnconcat("Narration" , OleDbTypeVarChar  , fnNewLineChar(txt_Narration.value),1);
                    strparam += fnconcat("External" , OleDbTypeBoolean  , false,1);
                    strparam += fnconcat("DetailsCount" , OleDbTypeInteger  , "DCount",1);
                    strparam += fnconcat("AffectsBalance" , OleDbTypeBoolean  ,true,1);//chk_AffectsBalance.checked,1);
                    if (hid_div.value == 2) {
                        strparam += fnconcat("FromTo", OleDbTypeVarChar, txt_PaidTo.value, 1);
                    }
                    else {
                        strparam += fnconcat("FromTo", OleDbTypeVarChar, txt_PaidToCash.value, 1);
                    }
                    //strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  ,cbo_ChequeType.options[cbo_ChequeType.selectedIndex].text,1);
                    if(cbo_ChequeType.value!="-1")
                    {
                    //strparam += fnconcat("FromTo" , OleDbTypeVarChar  , txt_PaidTo.value,1);
                    strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  ,cbo_ChequeType.options[cbo_ChequeType.selectedIndex].text,1);
                    }
                    else
                    {
                    //strparam += fnconcat("FromTo" , OleDbTypeVarChar  , txt_PaidToCash.value,1);
                    strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  ,"",1);
                    }
                    strparam += fnconcat("ChequeNo" , OleDbTypeVarChar  , txt_CheqNo.value,1);
                    strparam += fnconcat("ChequeDate" , OleDbTypeDBDate  , txt_Dated.value,1);
                    strparam += fnconcat("ToBeReconsiled" , OleDbTypeBoolean  , "TBRec",1);
                    if(cbo_ChequeType.value=="-1")
                    strparam += fnconcat("ChequeType" , OleDbTypeTinyInt  , "",1);
                    else
                        strparam += fnconcat("ChequeType", OleDbTypeTinyInt, cbo_ChequeType.value, 1);

                    if (chkImageNotRequired.checked == true)
                        strparam += fnconcat("IsImageRequired", OleDbTypeTinyInt, 1, 1);
                    else
                        strparam += fnconcat("IsImageRequired", OleDbTypeTinyInt, 0, 1);
                    strparam += fnconcat("GSTNo", OleDbTypeVarChar, txtGSTNo.value, 1);
                     
                    return strparam + "^" + txt_VoucherNo.value + "^" + hidGUID.value;//-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    break;
                          }
                      else
                        {
                               alert("Update the Grid Details");
                      return "";
                               }   
                case "delete":
                    ModeFlag = true;
                    var strfirstAC;
                    strfirstAC = cbo_VoucherType.value;
                    var strACSplit = strfirstAC.split(":");

                    strparam = fnconcat("FA_VoucherID" , OleDbTypeBigInt  ,hid_id.value,0);
                    return strparam + "^" + txt_VoucherNo.value + "^" + hidGUID.value + "^" + strACSplit[0]+"^"+TxtBillVouchingNO.value;//-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
                    break;

                case "Search":
                    postBackHiddenField(pageCtrlStr+"hidSessclr"); 
                    return "../Search/Search2005.aspx?tgnm=sr_Voucher";
                    break;
                case "Report":
//                            window.open("../Reports/RP_PurchaseOrderReg.aspx");
                    break;
                case "print":
                    var strfirstAC;
                    strfirstAC=cbo_VoucherType.value;
                    var strACSplit=strfirstAC.split(":");
                    
                    if(strACSplit[0]=="1")
                    {
                        if(gv_ID.rows.length>4)
                        {
                        window.open("../FA_Reports/RP_FA_JournalVoucher.aspx?ID="+hid_id.value);
                        }
                        else
                        {
                        //window.open("../FA_Reports/RP_FA_ReceiptVoucher.aspx?ID="+hid_id.value);
                        window.open("../FA_Reports/RP_FA_PaymentVoucher.aspx?ID="+hid_id.value +"&flag=1");
                        }
                    }
                    else if(strACSplit[0]=="2")
                    {
                        if(gv_ID.rows.length>4)
                        {
                            window.open("../FA_Reports/RP_FA_JournalVoucher.aspx?ID="+hid_id.value);
                        }
                        else
                        {
                            window.open("../FA_Reports/RP_FA_PaymentVoucher.aspx?ID="+hid_id.value +"&flag=0");
                        }
                    }
                    else
                        window.open("../FA_Reports/RP_FA_JournalVoucher.aspx?ID="+hid_id.value);
                        
                    break;

            }

}


function updateChecking() {
    fnGetGridElements();
    if (trimAll(txtLedgerName.value) == "")
        return true;
    else
        return false;
}
                
             
function fnInsert(result)
{
    
    var lblMsg=document.getElementById("lblmsg");
    var divaadd=document.getElementById("divadd");
    var lblAlertMsg=document.getElementById("lblAlertMsg");
    if(lblAlertMsg!=null)
    lblAlertMsg.innerHTML="";
    if(result== -1  ||  result==-100)
    {
        divadd.style.display ="table-cell";
        if(result!="-1")
            fnDisErr("Voucher :",result, "Insertion", "Inserted" ,lblMsg );
        else
            fnDisErr("Voucher ", result, "Insertion", "Inserted", lblMsg);

        if (hidSaveNewVoucher.value == 1) {
            divaadd.style.display = "none";
            divamod.style.display = "table-cell";
            divdel.style.display = "table-cell";
        }
        else {
            divaadd.style.display = "table-cell";
            divamod.style.display = "none";
        }

    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var vnoid = new Array();
            vnoid= result.split(":");
            txt_VoucherNo=document.getElementById(pageCtrlStr+"txtVoucherNo");   
            if(fnIsValidNumber(vnoid[1])==true)
            {
                txt_VoucherNo.value = vnoid[1];
                hid_id=document.getElementById(pageCtrlStr+"hidid");
                hid_id.value =  vnoid[0];
                lblMsg.innerHTML ="<b>New  Voucher :"+ vnoid[1]+ " </b>  Successfully Saved."
                fnclear();
                fnAddctrlSetting();
                fnPrint();
                if (cbo_ChequeType.value != "-1")
                  fnCheqPrintEnaDis();
                else
                    btnCheqPrint.style.display = "none";

                if (hidSaveNewVoucher.value == 1) {
                    divdel.style.display = "none";
                    btnSaveAsNew.style.display = "none";
                }
            }
            else
            {
                //divadd.style.display ="table-cell";
                lblMsg.innerText = result;

                if (hidSaveNewVoucher.value == 1) {
                    divaadd.style.display = "none";
                    divamod.style.display = "table-cell";
                    divdel.style.display = "table-cell";
                    btnSaveAsNew.style.display = "table-cell";
                }
                else {
                    divaadd.style.display = "table-cell";
                    divamod.style.display = "none";
                    btnSaveAsNew.style.display = "none";
                }
                hidSaveNewVoucher.value = 0;

            }
        }
        else
        {
            //divadd.style.display ="table-cell";
            lblMsg.innerText = result;
            if (hidSaveNewVoucher.value == 1) {
                divaadd.style.display = "none";
                divamod.style.display = "table-cell";
                divdel.style.display = "table-cell";
                btnSaveAsNew.style.display = "table-cell";
            }
            else {
                divaadd.style.display = "table-cell";
                divamod.style.display = "none";
                divdel.style.display = "none";
                btnSaveAsNew.style.display = "none";
            }
            hidSaveNewVoucher.value = 0;
        }
    }


    //if (hid_RequiresBR.value == 0) {
     
    //   fnBillRefGrid();
    //   } 
     
}
                  
function fnUpdate(result)
{
    
    lblMsg=document.getElementById("lblmsg");
    var divamod=document.getElementById("divmod");
    var lblAlertMsg=document.getElementById("lblAlertMsg");
    if(lblAlertMsg!=null)
        lblAlertMsg.innerHTML="";
    if(result== -1  ||  result==-100)
    {
        divamod.style.display="table-cell";
        fnDisErr("Voucher ", result, "Updation", "Updated",lblMsg  );
        fnusrctrl_moddelBlock();
    }
    else
    {
        if(result=="1")
        {
            fnDisErr("Voucher ", result, "Updation", "Updated",lblMsg  );
            fnctrlSetting();
            fnCheqPrintEnaDis();
            fnclear();
            fnPrint();
            if (hidSaveNewVoucher.value == 1) {
                btnSaveAsNew.style.display = "none";
            }
        }
        else
        {
            divamod.style.display = "table-cell";
            //btnSaveAsNew.style.display = "table-cell";
            lblMsg.innerText=result;
        }
    }

    //if (hid_RequiresBR.value == 0)
    //{     
    //   fnBillRefGrid();
    //} 
     


}

function fnDelete(result)
{
     lblMsg=document.getElementById("lblmsg");
     fnDelDisErr("Voucher ", result, "Deletion", "Deleted",lblMsg  );   
     btnCheqPrint.style.display = "none";
     var BtnManageimg = document.getElementById(pageCtrlStr + "BtnManageimg");
     BtnManageimg.style.display = "none";
     var btnSaveAsNew = document.getElementById(pageCtrlStr + "btnSaveAsNew");
     btnSaveAsNew.style.display = "none";
}

            
function fnclear()
{
    
fnGetGridElements();
fnElements();

BtnManageimg.style.display = "none";
if (ImgBtnItem != null)
    ImgBtnItem.style.display = "none";

if (DivIMG != null)
    DivIMG.style.display = "none";

//if (BtnPdfItem != null)
//    BtnPdfItem.style.display = "none";

//if (Btnpdfview != null)
//    Btnpdfview.style.display = "none";

if (DivPDF != null)
    DivPDF.style.display = "none";

if(ModeFlag==false)
{
    txt_Date.value = hid_Date.value;
    divdt.style.display = "table-cell";
    hid_id.value="0";
    hidmode.value = "0";
    hidVTypeID.value = "0";
    //cbo_Branch.value="-1";
    //cbo_Branch.disabled=false;
    txt_VoucherNo.value="";
    cbo_VoucherType.value="-1";
    cbo_VoucherType.disabled=false;
    txt_Ref.value="";
    txt_Narration.value="";
    //chk_AffectsBalance.checked=false;
    txt_PaidToCash.value="";
    txt_Dated.value="";
    cbo_ChequeType.value="-1";
    txt_PaidTo.value="";
    txt_CheqNo.value="";
    btn_OtherInfo.style.display="none";
    btn_OtherInfo.disabled=false;
    lbl_head.innerText=""
    div_PayInfo.style.display="none";
    div_Paid.style.display="none";
    lblReconsileDate.innerText="";
    lblReconsileDate.style.display = "none";

    chkImageNotRequired.checked = false;
    chkImageNotRequired.disabled = false;
    
    hidAccType.value = 1;
    lblStatus.innerText = "";
  
    hidSaveNewVoucher.value = 0;
    btnSaveAsNew.style.display = "none";
    txtSaveAsNewDate.SetText(hid_Date.value);
    hid_RefRowEdit.value = "";
    txtGSTNo.value = "";
    hidGSTNoFlag.value = 0;
    TxtBillVouchingNO.value = "";
    postBackHiddenField(pageCtrlStr + "hidSessclr");

    
    //var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
    //if(GridBtnAdd!=null)
    //GridBtnAdd.style.display="table-cell";
    //
    //var GridBtnUpdate =document.getElementById( ctrlstrgrid + "GridView_btnUpdate");
    //if(GridBtnUpdate!=null)
    //GridBtnUpdate.style.display="table-cell";
    //
    //var GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
    //if(GridBtnClear!=null)
    //GridBtnClear.style.display="table-cell";


    //ModeFlag=true;
    //fnOtherInfo();
    btnCheqPrint.style.display = "none";
   
    }

    if(ModeFlag==true)
    {
        //btnitem.style.display="none";   
        ddACTypeId.disabled=true;
        btn_OtherInfo.disabled=true;
        chkImageNotRequired.disabled = true;
        btnSaveAsNew.style.display = "none";
        var LedgerName = document.getElementById(ctrlstrgridbtn + "txt_LedgerName_txtsearch");
        if (LedgerName!=null)
            LedgerName.disabled = true;

        var txt_Debit = document.getElementById(ctrlstrgridbtn + "txt_Debit");
        if (txt_Debit != null)
            txt_Debit.disabled = true;

        var txt_Credit = document.getElementById(ctrlstrgridbtn + "txt_Credit");
        if (txt_Credit != null)
            txt_Credit.disabled = true;

        var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
        if(GridBtnAdd!=null)
        GridBtnAdd.style.display="none";

        var GridBtnUpdate =document.getElementById( ctrlstrgrid + "GridView_btnUpdate");
        if(GridBtnUpdate!=null)
        GridBtnUpdate.style.display="none";

        var GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
        if(GridBtnClear!=null)
        GridBtnClear.style.display="none"; 
        
        cbo_VoucherType.disabled=true;        
        btn_Debit.disabled=true;        
        btn_Credit.disabled=true;
    }

    if (gv_ID != null)
    {
        for (i = 0; i < gv_ID.rows.length; i++) {
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 1].style.display = "none";
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 2].style.display = "none";
        }

        gv_ID.disabled = true;
    }
    
    
         
    fnusctrl_Clear();
}

function fnFormatGrid()
{
    fnload(1);
}

function fnGeneral() {
    btnCheqPrint = document.getElementById(pageCtrlStr + "btnCheqPrint");
    hid_id = document.getElementById(pageCtrlStr + "hidid");
    cbo_VoucherType = document.getElementById(pageCtrlStr + "cboVoucherType");
    hid_div = document.getElementById(pageCtrlStr + "hiddiv");
    gv_ID = document.getElementById(ctrlstrgrid + "GV_IdeaGrid");
    HidBranchId = document.getElementById(pageCtrlStr + "HidBranchId");
    btnCheqPrint.style.display = "none";
    hid_Ref_FA_VoucherID = document.getElementById(pageCtrlStr + "hid_Ref_FA_VoucherID");
    

    //if (hid_id.value>0) {
    if (HidBranchId.value != 3)
        if (cbo_VoucherType.value == "2:1") {
            if (hid_div.value == 2) {
                //if (gv_ID.rows.length <= 3)
                if (parseInt(hid_Ref_FA_VoucherID.value) > 0)
                    btnCheqPrint.style.display = "none";
                else
                    btnCheqPrint.style.display = "table-cell";
            }
        }

    fnBtnManageImg();
}   
function fnOpenPopUp()
{
    var strerrmsg="";
    fnElements();
    ddACType_Id=document.getElementById(ctrlstrgridbtn+"dd_ACType_Id");
    var strfirstAC;
    strfirstAC=cbo_VoucherType.value;
    var strACSplit=strfirstAC.split(":");
    if(cbo_VoucherType.value=="-1")
        strerrmsg+="VoucherType \n";
        
    if(trimAll(ddACType_Id.value)=="-1")
        strerrmsg+="A/C Type \n";
         
    if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
    window.open("../Search/GN_FAVoucherLedgerSearch.aspx?ACTID="+ddACType_Id.value +"&VOTID="+strACSplit[0]);
    return true;    
}
           
           
function fnLedgerselected()
{
    fnElements();
    hid_LedgerID=document.getElementById(pageCtrlBaseStrsec+"hid_LedgerID");
    hid_LedgerIDAll=document.getElementById(pageCtrlBaseStrsec+"hid_LedgerIDAll");
    hid_LedgerName=document.getElementById(pageCtrlBaseStrsec+"hid_LedgerName");
    var strsplit=document.getElementById(pageCtrlBaseStrsec+"usrctrlLedger_id").value;
    hid_LedgerIDAll.value=strsplit
    hid_LedgerName.value=document.getElementById(pageCtrlBaseStrsec+"usrctrlLedger_txtsearch").value;
    var strLedID=strsplit.split(":");
    hid_LedgerID.value = strLedID[0];
}  
            
function fnpopLed()
{
    fnElements();
    txt_Param=document.getElementById(pageCtrlBaseStrsec+"usrctrlLedger_webfnparam");
    hid_VoucherType=document.getElementById(pageCtrlBaseStrsec+"hid_VoucherID");
    hidACType_Id=document.getElementById(pageCtrlBaseStrsec+"hid_ActypeID");
    txt_Param.value="," + hidACType_Id.value + "," + hid_VoucherType.value;
}            


function fnSelVouType()
{
    //            fnElements();
    //            if(gv_ID.rows.length>1 || gv_ID!=null )
    postBackHiddenField(pageCtrlStr+"hidSessGridClr");
}
function fnCheqPrintEnaDis()
{
    btnCheqPrint = document.getElementById(pageCtrlStr + "btnCheqPrint");
    hid_id = document.getElementById(pageCtrlStr + "hidid");
    cbo_VoucherType = document.getElementById(pageCtrlStr + "cboVoucherType");
    hid_div = document.getElementById(pageCtrlStr + "hiddiv");
    gv_ID = document.getElementById(ctrlstrgrid + "GV_IdeaGrid");
    HidBranchId = document.getElementById(pageCtrlStr + "HidBranchId");
    btnCheqPrint.style.display = "none";
    //if (hid_id.value>0) {
    if (HidBranchId.value != 3)
        if (cbo_VoucherType.value == "2:1") {
        if (hid_div.value == 2)
            //if (gv_ID.rows.length <= 3)
            btnCheqPrint.style.display = "table-cell";
    } 
}


function fnManageImage() {
    
    fnElements();
    var hid_id = document.getElementById(pageCtrlBaseStr + "hidid");
    var txt_VoucherNo = document.getElementById(pageCtrlStr + "txtVoucherNo");
    var cbo_VoucherType = document.getElementById(pageCtrlStr + "cboVoucherType");
    var hid_ModID = document.getElementById(pageCtrlBaseStr + "hid_ModID");
    
        
    if (hid_id.value > 0) {
        window.open("../Masters/ImageUploadManager.aspx?TransModID=Voucher^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txt_VoucherNo.value + " &TransDesp=Voucher Type^" + cbo_VoucherType.options[cbo_VoucherType.selectedIndex].innerHTML + "&GUID=" + hidGUID.value);
        return false;
    }
    else {
        alert("Permissions not granted for Manage image");
        return false;
    }

}

function fnBtnManageImg() {
    var hid_id = document.getElementById(pageCtrlBaseStr + "hidid");
    var BtnManageimg = document.getElementById(pageCtrlBaseStr + "BtnManageimg");
    var chkImageNotRequired = document.getElementById(pageCtrlStr + "chkImageNotRequired");

    if (hid_id.value > 0 && chkImageNotRequired.checked!=true)
        BtnManageimg.style.display = "table-cell";
    else
        BtnManageimg.style.display = "none";

}

function fnEnlargeView() {

    var ImgBtnItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImgBtnItem");
    var hid_PImgURL = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_PImgURL");
    var hid_Imght = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_Imght");
    var hid_ImgWidth = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_ImgWidth");


    var ht = parseInt(hid_Imght.value) + 20;
    var wid = parseInt(hid_ImgWidth.value) + 20;

    window.open("../Masters/ImageEnlarger.aspx?&PImgURL=" + hid_PImgURL.value, '_blank', 'noopener, noreferrer');

}

function fnEnlargeSave() {

    var ImgBtnItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImgBtnItem");
    var hid_PImgURL = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_PImgURL");
    var hid_Imght = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_Imght");
    var hid_ImgWidth = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_ImgWidth");


    var ht = parseInt(hid_Imght.value) + 20;
    var wid = parseInt(hid_ImgWidth.value) + 20;

    window.open("../FA/IMAGEDownloader.aspx?&PImgURL=" + hid_PImgURL.value, '_blank', 'noopener, noreferrer');

}

function fnImageAssign() {
    postBackHiddenField(pageCtrlBaseStr + 'hidImage');
}

function fnpdfview() {
    fnElements();
    //   window.open("PDFViewer.aspx?hidGUID=" + hidGUID.value);//-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
    window.open("../Sales/SOPDFViewer.aspx?Guid=" + hidGUID.value + "&ImgID=0" + "&Form=1" + "&Rowwindex=0");
}

function fnpdfdownload() {
    fnElements();
    window.open("PDFDownload.aspx?hidGUID=" + hidGUID.value);//-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
}

function fnSaveAsNew() {
    
    fnElements();
    var strerrmsg = "";

    if (txtSaveAsNewDate.GetText() == "")
    {
        strerrmsg += "Date\n";
    }

    if (trimAll(hid_Date.value) != "" && trimAll(txtSaveAsNewDate.GetText()) != "")
        if (fnCompareDt(txtSaveAsNewDate.GetText(), hid_Date.value) == 1)
            strerrmsg += "Date should be Less than or Equal to Current Date\n";
        else {
            var strErrdt = fnChkFinDate(txtSaveAsNewDate.GetText(), "");
            if (strErrdt != "1")
                strerrmsg += strErrdt;
        }

    if (trimAll(txt_Date.value) != "" && trimAll(txtSaveAsNewDate.GetText()) != "")
        if (fnCompareDt(txt_Date.value, txtSaveAsNewDate.GetText()) == 1)
            strerrmsg += "Date should be greater than or Equal to Voucher Date\n";

    if (strerrmsg != "")
    {
        alert(strerrmsg);
        return false;
    }
    else
    {
        $(".fullscreenfadeSaveAsNew").fadeOut(400);
        pnlSaveAsNew.style.display = "none";
        hidSaveNewVoucher.value = 1;
        fnCall('saveasnew');
        return true;
    }
}

function btnSaveNew() {
    fnElements();
    $(".fullscreenfadeSaveAsNew").fadeTo(100, 1);
    pnlSaveAsNew.style.display = "table-cell";
}

function fnCancel()
{
    fnElements();
    txtSaveAsNewDate.SetText(hid_Date.value);
    $(".fullscreenfadeSaveAsNew").fadeOut(400);
    pnlSaveAsNew.style.display = "none";
}