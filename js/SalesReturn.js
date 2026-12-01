var strService="SalesReturnService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";

var txt_VONumber;
var txt_Date;
var hid_year;
var hid_sr;
var hid_CustomerID;
var txt_Reference;
var cbo_StockPoint;
var txt_Customer;
var hid_CustomerID;
var txt_DueDate;
var txt_Remarks;
var txtuom;
var txtuomid;
var lblMsg;
var gv_ID;
var Hid_GridChangeIndex;
var cbo_Othercharges;
var btn_OtherGridAdd;
var btn_OtherGridReset;
var txt_Amount;
var cbo_Against;
var cbo_Tax;
var btn_item;
var hid_Date;
var hid_ChangeIndex;
var hidqtyoverridable;
var Type;
var cbo_Invoicetype;
//////        var cbo_InvoiceNo;
var txtInvoiceNo;
var Hid_InvoiceChanged;
var hid_invid;
var hid_StockPoint;
var hid_InvLoaddropdown;
var btnnew;
var btnSearch;
var hid_ctrldisplay;
var strChageDate="";
var hidInvno;
var hidfinyear;
var hidCboInvoiceTypChange;
var lbl_DateValidation;
var hidIsSuperVisor;
var hidDateStatus;

var chkIsGST;
var hidGSTApplicable;
var hidCustomerStateID;
var hidCustomerGST;
var hidGSTApplicable;

var cboGSTBillType;
var lblStatus;
      
var txtIRN;
var txtAckno;
var txtAckDate;
var txtQRCode;
var hidCustomerGSTNo;
var btnGenerateJson;

function fnservice()
{    
    return strService;
}

function fnchangeDate()
{
    var txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
    var hid_chageDate=document.getElementById(pageCtrlBaseStr+"hid_chageDate");
    strChageDate=hid_chageDate.value
    hid_chageDate.value=txt_Date.value;
//            alert("Hai");
//            if (strChageDate!=txt_Date.value)
//            {
        txt_Customer.value="";
        txt_CustomerID.value="";
        hid_CustomerID.value="";
        fncustomerselected();
//            }
}

function fnElements()
{   
    txt_VONumber=document.getElementById(pageCtrlBaseStr+"txtVNO");      
    txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
    hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
    txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
    hid_CustomerID=document.getElementById(pageCtrlBaseStr+"hidCustomerID");
    cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
    txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    hid_sr=document.getElementById(pageCtrlBaseStr+"hidsr");
    gv_OtherID=document.getElementById(pageCtrlBaseStr+"grdOthercharge");
    Grd_VatTax=document.getElementById(pageCtrlBaseStr+"GrdVatTax");
    Hid_GridChangeIndex=document.getElementById(pageCtrlBaseStr+"HidGridChangeIndex");
    cbo_Othercharges=document.getElementById(pageCtrlBaseStr+"cboOthercharges");
    txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
    cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax");
    cbo_Invoicetype=document.getElementById(pageCtrlBaseStr+ "cboInvoiceType");
    btn_item=document.getElementById(ctrlstrgridbtn+"btn_InvNo");
    hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
    hid_ChangeIndex=document.getElementById(pageCtrlBaseStr+"Hid_ChangeIndex");
    btn_OtherGridAdd=document.getElementById(pageCtrlBaseStr+"btnOtherGridAdd");
    btn_OtherGridReset=document.getElementById(pageCtrlBaseStr+"btnOtherGridReset");
    chk_Vat=document.getElementById(pageCtrlBaseStr+"chkVat");
    hidqtyoverridable=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"hid_Qty");
    Hid_InvoiceChanged=document.getElementById(pageCtrlBaseStr+"Hid_InvoiceChanged");
    hid_invid=document.getElementById(pageCtrlBaseStr+"hidinvid");
    hidInvno=document.getElementById(pageCtrlBaseStr+"hidInvno");
    hid_StockPoint=document.getElementById(pageCtrlBaseStr+"hidStockPoint");
    hid_InvLoaddropdown=document.getElementById(pageCtrlBaseStr+"hid_InvLoaddropdown");
    btnnew=document.getElementById(pageCtrlBaseStr+"btnnew");
    btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
//////            cbo_InvoiceNo=document.getElementById(pageCtrlBaseStr+"cboInvoiceNO");
    txtInvoiceNo=document.getElementById(pageCtrlBaseStr+"txtInvoiceNo");
    hid_ctrldisplay=document.getElementById(pageCtrlBaseStr+"hid_ctrldisplay");
    hid_chageDate=document.getElementById(pageCtrlBaseStr+"hid_chageDate");
    hidfinyear=document.getElementById(pageCtrlBaseStr+"hidfinyear");
    hidCboInvoiceTypChange=document.getElementById(pageCtrlBaseStr+"hidCboInvoiceTypChange");
    lbl_DateValidation=document.getElementById(pageCtrlBaseStr+"lblDateValidation");
    hidDateStatus=document.getElementById(pageCtrlBaseStr+"hidDateStatus");
    hidIsSuperVisor=document.getElementById(pageCtrlBaseStr+"hidIsSuperVisor");
    
    chkIsGST = document.getElementById(pageCtrlBaseStr +"chkIsGST");
    hidCustomerStateID=document.getElementById(pageCtrlBaseStr+"hidCustomerStateID");
    hidCustomerStateID=document.getElementById(pageCtrlBaseStr+"hidCustomerStateID");
    hidCustomerGST=document.getElementById(pageCtrlBaseStr+"hidCustomerGST");
    hidGSTApplicable = document.getElementById(pageCtrlBaseStr+"hidGSTApplicable");
    
    cboGSTBillType = document.getElementById(pageCtrlBaseStr + "cboGSTBillType");
    lblStatus = document.getElementById(pageCtrlBaseStr + "lblStatus");
    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");

    txtIRN = document.getElementById(pageCtrlBaseStr + "txtIRN");
    txtAckno = document.getElementById(pageCtrlBaseStr + "txtAckno");
    txtAckDate = document.getElementById(pageCtrlBaseStr + "txtAckDate");
    txtQRCode = document.getElementById(pageCtrlBaseStr + "txtQRCode");
    hidCustomerGSTNo = document.getElementById(pageCtrlBaseStr + "hidCustomerGSTNo");
    btnGenerateJson = document.getElementById(pageCtrlBaseStr + "btnGenerateJson");
    hidEInvoice = document.getElementById(pageCtrlBaseStr + "hidEInvoice");
    hidIRN = document.getElementById(pageCtrlBaseStr + "hidIRN");
    lblErrorMessage = document.getElementById(pageCtrlBaseStr + "lblErrorMessage");
    HidUpv = document.getElementById(pageCtrlBaseStr + "HidUpv");
    hidEinvoiceApplicable = document.getElementById(pageCtrlBaseStr + "hidEinvoiceApplicable");
}

function fnothergrid()
{
    var strerrmsg="";
    fnElements()
    if(cbo_Othercharges.value=="-1")
        strerrmsg+="OtherCharges \n";
    if((txt_Amount.value)=="")
        strerrmsg+="Amount \n";
        
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
        return true;
}

function fnvalidate()
{
    
    var strerrmsg="";
    lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText ="";
    if(fnRestrictSplChars()==false)
        return false;
    fnElements();
    if(trimAll(txt_CustomerID.value)=="") 
        strerrmsg+="Customer Name\n";

    if(trimAll(txtInvoiceNo.value)=="")
        strerrmsg+="InvoiceNo\n";
        
    if(trimAll(txt_Date.value)=="") 
        strerrmsg+="Date\n";
        
    if(trimAll(cbo_StockPoint.value)=="-1") 
        strerrmsg+="Stock Point\n";
        
     if (cboGSTBillType.value == "-1")
        strerrmsg+="GSTBillType \n";     
        
    if(gv_ID.rows.length<=1 || gv_ID==null )
        strerrmsg+="Item Details \n";
        
    if (chkIsGST.checked == false)    
    if(chk_Vat.checked==false)
        if(cbo_Tax.value=="-1") 
            strerrmsg+="Tax \n";
            
    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
        if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
            strerrmsg+="Sales return Date should be Less than or Equal to Current Date\n";
        else
        {
            var strErrdt=fnChkFinDate(txt_Date.value,"Sales return");
            if(strErrdt!="1")
                strerrmsg +=strErrdt;
        }       
    var tr= txt_Remarks.value.length
    if(tr>1000) 
        strerrmsg+="Enter Remarks length with in 1000 Characters";
        
    var r;
    if(hidDateStatus.value=="1")
    {
        if (hidIsSuperVisor.value == "1")
        {
            r = confirm("Given Date is Holiday, Do you want to Proceed?")
            if(r==true)
                return true;
            else
            {
                hidIsSuperVisor.value="";
                hidDateStatus.value="";
                return false;
            }
        }
        else
        {
            hidIsSuperVisor.value="";
            hidDateStatus.value="";
            lblMsg.innerText=txt_Date.value + " is Holiday,Unable to Save this Voucher";
            return false;       
        }
    }
    
    if (fnCompareDt(txt_Date.value,hidGSTApplicable.value) == 2)
             {
               if (chkIsGST.checked == true)
                  strerrmsg+="Sales Return Date should be Greater than(" + hidGSTApplicable.value + ")\n";  
               else if (chk_Vat.checked == false && trimAll(cbo_Tax.value)=="-1")  
                  strerrmsg+="Select Is Vat or Tax \n";                   
             }    
             else
             {
             if (chkIsGST.checked == false)
             {
             strerrmsg+="Sales Return Date should be Less than(" + hidGSTApplicable.value + ")\n" ;
             }

             }           
             
    if (hidEInvoice.value == "1") {
        if (trimAll(txtAckDate.value) != "" && trimAll(txt_Date.value) != "")
            if (fnCompareDt(txtAckDate.value, txt_Date.value) == 2)
                strerrmsg += "Ack Date date should be Greater than or Equal to Sales Return Date\n";

        if (trimAll(hid_Date.value) != "" && trimAll(txtAckDate.value) != "")
            if (fnCompareDt(txtAckDate.value, hid_Date.value) == 1)
                strerrmsg += "Ack Date Date should be Less than or Equal to Current Date\n";

        if (trimAll(txtIRN.value) == "" && trimAll(txtAckno.value) == "" && trimAll(txtAckDate.value) == "" && trimAll(txtQRCode.value) == "") {
        }
        else {
            if (trimAll(txtIRN.value) == "")
                strerrmsg += "IRN \n";
            if (trimAll(txtAckno.value) == "")
                strerrmsg += "Ack No \n";
            if (trimAll(txtAckDate.value) == "")
                strerrmsg += "Ack Date \n";
            if (trimAll(txtQRCode.value) == "")
                strerrmsg += "Signed QR Code \n";
        }
    }


    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
                return true;
//        if(hidDateStatus.value=="")
//        {
//            var strParam="";        
//            var strResult="";
//            strParam +=fnconcat("Date" , OleDbTypeDBDate  ,txt_Date.value,0);        
//            fnCallWS("SearchList",strParam,"fnVoucherDateValidation","fn_DateValidation")
//        }
//        else
//        {
//            hidIsSuperVisor.value="";
//            hidDateStatus.value="";
//            return true;
//        }
    }
}

function fn_DateValidation(result)
{
//    fnElements();
//    hidDateStatus.value ="";
//    hidIsSuperVisor.value ="";
//        
//    if(result.indexOf("^")!="-1")
//    {
//        var dateValid = result.split("^");
//        lbl_DateValidation.innerText ="";
//        if (dateValid[0] !="")
//        {
//            lbl_DateValidation.innerText = dateValid[0];
//            lbl_DateValidation.className="error_msg";
//        }
//        
//        var r;
//        if(dateValid[1]=="1")
//        {
//            hidDateStatus.value="1";
//            if (dateValid[2] == "True")
//            {
//                hidIsSuperVisor.value ="1";
//            }
//        }
//    }
//    else
//    {
//        lbl_DateValidation.innerText = result;
//        lbl_DateValidation.className="msgDayInfo";
//        hidDateStatus.value ="0";
//        hidIsSuperVisor.value ="0";
//    }
//    
//    if(parseInt(hid_sr.value)>0)
//    {
//        fnCall('update');
//    }
//    else
//    {
//        fnCall('insert');
//    }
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

            if (updateChecking() == true) {
                if (updateOCChecking() == true) {
                    ModeFlag = true;
                    strparam = fnconcat("SaleReturnID", OleDbTypeInteger, 0, 1);
                    strparam += fnconcat("BranchID", OleDbTypeInteger, "BID", 1);
                    strparam += fnconcat("Year", OleDbTypeInteger, hid_year.value, 1);
                    strparam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
                    strparam += fnconcat("Reference", OleDbTypeVarChar, txt_Reference.value, 1);
                    strparam += fnconcat("Type", OleDbTypeNumeric, cbo_Invoicetype.value, 1);
                    strparam += fnconcat("IsVat", OleDbTypeBoolean, chk_Vat.checked, 1);
                    strparam += fnconcat("CustomerID", OleDbTypeInteger, hid_CustomerID.value, 1);
                    strparam += fnconcat("SaleID", OleDbTypeInteger, hid_invid.value, 1);
                    //////                    strparam += fnconcat("SaleID" , OleDbTypeInteger , cbo_InvoiceNo.value,1);
                    strparam += fnconcat("TotalQuantity", OleDbTypeNumeric, "totqty", 1);
                    strparam += fnconcat("TotalAmount", OleDbTypeNumeric, "totamt", 1);
                    strparam += fnconcat("TotalTaxAmount", OleDbTypeNumeric, "tottaxamt", 1);
                    strparam += fnconcat("TotalOtherAmount", OleDbTypeNumeric, "tototheramt", 1);
                    strparam += fnconcat("SubTotalAmount", OleDbTypeCurrency, "totsubamt", 1);
                    strparam += fnconcat("RoundOff", OleDbTypeCurrency, "totrndoff", 1);
                    strparam += fnconcat("GrandTotalAmount", OleDbTypeNumeric, "grand", 1);
                    //"grandtotamt"
                    strparam += fnconcat("StockPointID", OleDbTypeNumeric, cbo_StockPoint.value, 1);
                    strparam += fnconcat("Remarks", OleDbTypeVarChar, fnNewLineChar(txt_Remarks.value), 1);
                    if (chk_Vat.checked == true)
                        strparam += fnconcat("TaxID", OleDbTypeInteger, "", 1);
                    else
                        strparam += fnconcat("TaxID", OleDbTypeInteger, cbo_Tax.value, 1);

                    if (chkIsGST.checked == true)
                        strparam += fnconcat("IsGST", OleDbTypeInteger, 1, 1);
                    else
                        strparam += fnconcat("IsGST", OleDbTypeInteger, 0, 1);

                    strparam += fnconcat("GStBillType", OleDbTypeTinyInt, cboGSTBillType.value, 1);
                    
                    if (hidEInvoice.value == "1") {
                        strparam += fnconcat("IRN", OleDbTypeVarChar, fnNewLineChar(txtIRN.value), 1);
                        strparam += fnconcat("ACKNo", OleDbTypeBigInt, txtAckno.value, 1);
                        strparam += fnconcat("ACKDate", OleDbTypeDBDate, txtAckDate.value, 1);
                        strparam += fnconcat("QRCode", OleDbTypeVarChar, fnNewLineChar(txtQRCode.value), 1);
                    }
                    else {
                        strparam += fnconcat("IRN", OleDbTypeVarChar, "", 1);
                        strparam += fnconcat("ACKNo", OleDbTypeBigInt, "", 1);
                        strparam += fnconcat("ACKDate", OleDbTypeDBDate, "", 1);
                        strparam += fnconcat("QRCode", OleDbTypeVarChar, "", 1);
                    }
                    strparam += fnconcat("Created_ExecutiveID", OleDbTypeNumeric, "EID", 1);
                    strparam += fnconcat("UpdatedOn", OleDbTypeDBDate, "dbdt", 1)
                    strparam += fnconcat("updatedby", OleDbTypeInteger, "EID", 0)
                    ////            return strparam;
                    return strparam + "^" + txtInvoiceNo.value + "^" + hidSessionId.value;

                    break;
                }
                else {
                    alert("Update the Grid Details");
                    return "";
                }
            }
            else {
                alert("Update the Grid Details");
                return "";
            }
        
        case "update":
            
            if (updateChecking() == true) {
                if (updateOCChecking() == true) {
            ModeFlag=true;
            strparam = fnconcat("SaleReturnID" , OleDbTypeInteger  ,hid_sr.value,1);
            strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
            strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
            strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
            strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);  
            strparam += fnconcat("Type" , OleDbTypeNumeric , cbo_Invoicetype.value,1); 
            strparam += fnconcat("IsVat",OleDbTypeBoolean,chk_Vat.checked,1); 
            strparam += fnconcat("CustomerID" , OleDbTypeInteger , hid_CustomerID.value,1);
            strparam += fnconcat("SaleID" , OleDbTypeInteger , hid_invid.value,1); 
//////                    strparam += fnconcat("SaleID" , OleDbTypeInteger , cbo_InvoiceNo.value,1);
            strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
            strparam += fnconcat("TotalAmount" , OleDbTypeNumeric ,"totamt",1);
            strparam += fnconcat("TotalTaxAmount",OleDbTypeNumeric,"tottaxamt",1);
            strparam += fnconcat("TotalOtherAmount", OleDbTypeNumeric, "tototheramt", 1);
            strparam += fnconcat("SubTotalAmount", OleDbTypeCurrency, "totsubamt", 1);
            strparam += fnconcat("RoundOff", OleDbTypeCurrency, "totrndoff", 1);
            strparam += fnconcat("GrandTotalAmount",OleDbTypeNumeric,"grand",1);
            strparam += fnconcat("StockPointID" , OleDbTypeNumeric, cbo_StockPoint.value,1);
            strparam += fnconcat("Remarks" , OleDbTypeVarChar, fnNewLineChar(txt_Remarks.value),1);
            if(chk_Vat.checked==true)
                strparam += fnconcat("TaxID" , OleDbTypeInteger, "",1);
            else
                strparam += fnconcat("TaxID" , OleDbTypeInteger, cbo_Tax.value,1);
                
            if(chkIsGST.checked==true)
                strparam += fnconcat("IsGST" , OleDbTypeInteger, 1, 1);
            else
               strparam += fnconcat("IsGST" , OleDbTypeInteger, 0, 1);
               
            strparam += fnconcat("GStBillType" , OleDbTypeTinyInt,cboGSTBillType.value,1);       
            if (hidEInvoice.value == "1") {
                strparam += fnconcat("IRN", OleDbTypeVarChar, fnNewLineChar(txtIRN.value), 1);
                strparam += fnconcat("ACKNo", OleDbTypeBigInt, txtAckno.value, 1);
                strparam += fnconcat("ACKDate", OleDbTypeDBDate, txtAckDate.value, 1);
                strparam += fnconcat("QRCode", OleDbTypeVarChar, fnNewLineChar(txtQRCode.value), 1);
            }
            else
            {
                strparam += fnconcat("IRN", OleDbTypeVarChar, "", 1);
                strparam += fnconcat("ACKNo", OleDbTypeBigInt, "", 1);
                strparam += fnconcat("ACKDate", OleDbTypeDBDate, "", 1);
                strparam += fnconcat("QRCode", OleDbTypeVarChar, "", 1);
            }
//            strparam += fnconcat("Created_ExecutiveID" , OleDbTypeNumeric,"EID",1);
//            strparam += fnconcat("UpdatedOn", OleDbTypeDBDate, "dbdt", 0)
//            strparam += fnconcat("Updated_ExecutiveID", OleDbTypeInteger, "EID", 0)
            return strparam + "#" + hid_StockPoint.value + "#" + txt_VONumber.value + "#" + txtInvoiceNo.value + "^" + hidSessionId.value;
            break;
                }
                else {
                    alert("Update the Grid Details");
                    return "";
                }
            }
            else {
                alert("Update the Grid Details");
                return "";
            }
        
        case "delete":
            ModeFlag=true;
            strparam = fnconcat("SaleReturnID" , OleDbTypeInteger  ,hid_sr.value,0);
            return strparam + "^" + txt_VONumber.value + "^" + hidSessionId.value;
        break;
        
        case "Search":
            return "../Search/Search2005.aspx?tgnm=sr_SalesReturn";
        break;
        
        case "Report":
            window.open("../Reports/RP_SalesReturnReg.aspx");
        break;
        
        case "print":
//            window.open("../Reports/RP_SalesReturn.aspx?SaleReturnID="+hid_sr.value);
            if (chkIsGST.checked == true) {
            window.open("../Reports/RP_SalesReturn.aspx?SaleReturnID="+hid_sr.value+ "&isGST=1");
            }
           else
            {
            window.open("../Reports/RP_SalesReturn.aspx?SaleReturnID="+hid_sr.value+ "&isGST=0");
            } 
            break;
        case "clear":
            return hidSessionId.value;
            break;
    }
}
    
function fnGeneral()
{

}

function fnInsert(result)
{ 
    var lblMsg=document.getElementById("lblmsg");
    var divaadd=document.getElementById("divadd");
    var lblAlertMsg=document.getElementById("lblAlertMsg");
          if(lblAlertMsg!=null)
          lblAlertMsg.innerHTML="";
    if(result== -1  || result==-100)
    {
        divadd.style.display ="table-cell";
        fnDisErr("Sales Return",result, "Insertion", "Inserted" ,lblMsg );
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var ponoid= result.split(":");
            txt_VONumber=document.getElementById(pageCtrlBaseStr+"txtVNO");   
            if(fnIsValidNumber(ponoid[1])==true)
            {
                txt_VONumber.value = ponoid[1];
                hid_so=document.getElementById(pageCtrlBaseStr+"hidsr");
                hid_so.value =  ponoid[0];
                lblMsg.innerHTML ="<b>New  Sales Return :"+ ponoid[1]+ " </b>  Successfully Saved."
                fnclear();
                fnAddctrlSetting();
            }
            else
            {
                divadd.style.display ="table-cell";
                lblMsg.innerText=  result;
            }
        }
        else
        {
            divadd.style.display ="table-cell";
            lblMsg.innerText=  result;
        }
    } 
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
        fnDisErr("Sales Return", result, "Updation", "Updated",lblMsg  );
        fnusrctrl_moddelBlock();
    }
    else
    {
        if(fnIsValidNumber(result)==true)
        {
            if(parseInt(result)>=1)
            {
                fnDisErr("Sales Return", result, "Updation", "Updated",lblMsg  );
                fnctrlSetting();


                if (hidEInvoice.value == "1") {
                    HidUpv.value = 1;

                    if (fnCompareDt(txt_Date.value, hidEinvoiceApplicable.value) != 2) {
                        if (hidCustomerGSTNo.value > '') {
                            if (txtIRN.value == '') {
                                btnGenerateJson.style.display = "table-cell";
                            }
                            else {
                                btnGenerateJson.style.display = "none";
                            }
                        }
                    }
                }

            }
             else
            {
                divamod.style.display="table-cell";
                lblMsg.innerText=result;
            }
        }
        else
        {
            divamod.style.display="table-cell";
            lblMsg.innerText=result;
        }
        
//                if(result=="1")
//                {
//                    fnDisErr("Sales Return", result, "Updation", "Updated",lblMsg  );
//                    fnctrlSetting();
//                }
//                else
//                {
//                    divamod.style.display="table-cell";
//                    lblMsg.innerText=result;
//                }
    }
}

function fnDelete(result)
{
    lblMsg = document.getElementById("lblmsg");

    if (result.includes("already deleted")) {
        lblMsg.innerHTML = result
        return;
    }
    fnDelDisErr("Sales Return", result, "Deletion", "Deleted",lblMsg  );
}

function fnclear()
{
    
    fnElements();
    fnGetGridElements();
    if(ModeFlag==false) 
    {
        hid_sr.value="0";
        txt_VONumber.value="";
        txt_Date.value=hid_Date.value;
        txt_Reference.value="";
        txt_Customer.value="";
        txt_Remarks.value="";
        txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
        txt_Customer.value="";
        txt_Customer_ID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
        txt_Customer_ID.value="";
        txt_CustomerID = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id");
        pnlEinvoice = document.getElementById(pageCtrlBaseStr + "pnlEinvoice");
        pnlEinvoice.style.display = "none";
        txt_CustomerID.value="";
        txt_Customer.disabled=false;
        txt_CustomerID.disabled=false;
        txt_Customer_ID.disabled=false;
        cbo_Tax.disabled=true;
        chk_Vat.disabled=true;
        chk_Vat.checked=false;
        chkIsGST.checked=true;
        chkIsGST.disabled=true;
        btn_SerialNo.disabled = false;
        cboGSTBillType.value="-1";
        lblStatus.innerText = "";
        hid_invid.value="";
        txtInvoiceNo.value="";
        cbo_StockPoint.disabled=false;
//////                cbo_InvoiceNo.disabled=false;
        txtInvoiceNo.disabled=false;
        cbo_Invoicetype.disabled=false;
        cbo_Invoicetype.value="1";
        lbl_DateValidation.innerText = "";
        hidIsSuperVisor.value="";
        hidDateStatus.value="";
        //btnnew.style.display="table-cell";
        btnSearch.style.display= "table-cell";
        cbo_Tax.value="-1";
     //   cbo_StockPoint.value="-1";
        hid_CustomerID.value="0";
        
        txtIRN.value = "";
        txtAckno.value = "";
        txtQRCode.value = "";
        btnGenerateJson.style.display = "none";
        postBackHiddenField(pageCtrlBaseStr+"FormReset");
    }
    for(i=0;i<gv_ID.rows.length;i++)
    {
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
    }
    gv_ID.disabled=true;
    
    var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
    if(GridBtnAdd!=null)
        GridBtnAdd.style.display="none";
    
    var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
    if(GridBtnUpdate!=null)
        GridBtnUpdate.style.display="none";
    
    var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
    if(GridBtnClear!=null)
        GridBtnClear.style.display="none";
    

    var grdOthercharge1 =document.getElementById( pageCtrlStroc + "GV_IdeaGrid");
    if (grdOthercharge1 != null)
    {     
        for(i=0;i<grdOthercharge1.rows.length;i++)
        {
            grdOthercharge1.rows[i].cells[grdOthercharge1.rows[i].cells.length-1].style.display="none";
            grdOthercharge1.rows[i].cells[grdOthercharge1.rows[i].cells.length-2].style.display="none";
        }
         grdOthercharge1.disabled=true;
    } 
    
          
    var  GridBtnAdd =document.getElementById( pageCtrlStroc + "GridView_btnAdd");
    if(GridBtnAdd!=null)
        GridBtnAdd.style.display="none";
    
    var GridBtnUpdate =document.getElementById( pageCtrlStroc + "GridView_btnUpdate");
    if(GridBtnUpdate!=null)
        GridBtnUpdate.style.display="none";
    
    var GridBtnClear=document.getElementById( pageCtrlStroc + "btnClear");
    if(GridBtnClear!=null)
        GridBtnClear.style.display="none";
        
//            var grdTax =document.getElementById( pageCtrlBaseStr + "gvTax");
//            if (grdTax != null)
//            {  
//                grdTax.disabled=true;
//            }
    if(ModeFlag==true) 
    {
        txt_Customer.disabled=true;
        txt_CustomerID.disabled=true;
        btnSearch.style.display= "none";
//////                cbo_InvoiceNo.disabled=true;
        txtInvoiceNo.disabled=true;
        cbo_Invoicetype.disabled=true;
        chk_Vat.disabled=true;
        chkIsGST.disabled=true;
        cbo_Tax.disabled=true;
        cbo_Invoicetype.disabled=true;
        
        cboGSTBillType.disabled=true;
        btn_SerialNo.disabled = true;
        cbo_StockPoint.disabled = true;
    }
    fnusctrl_Clear();
}

function fnChangeGrid()
{
    fnElements();
    if(cbo_Against.value=="1")
    {
        postBackHiddenField(pageCtrlBaseStr+"HidGridChangeIndex");
        return true;
    }
    else
    {
        postBackHiddenField(pageCtrlBaseStr+"HidGridChangeIndex") ;
        return true;
    }
    return false;
}

function fnloadchkVat()
{
    fnElements();
    if(chkIsGST.checked==false)
    {
    if(chk_Vat.checked==true)
    {
        cbo_Tax.disabled=true; 
    }
    else
    {
        cbo_Tax.disabled=false; 
    }
    }
}

function fn_ChkVat()
{
    fnElements();
    if(gv_ID.rows.length<=1 || gv_ID==null )
    {
        if(chk_Vat.checked==true)
        {
            cbo_Tax.disabled=true; 
        }
        else
        {
            cbo_Tax.disabled=false; 
        }
        return false;
    }
    else
    {
        if(chk_Vat.checked==false)
        {
            cbo_Tax.disabled=false;
            hid_ChangeIndex.value="1";
            postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
            return true;
        }
        else
        {
            cbo_Tax.disabled=true;
            hid_ChangeIndex.value="2";
            postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
            return true;
        }
    }
    return false;
}

function fnFormatGrid()
{
    var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
    var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
    
    if(trimAll(hid_GridFormat.value)!="")
    {
        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
        fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
    }
    var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
       if(hidActiveCtrlColorReQ.value=="1")
            fn_SetCtrlColors();
    
    fncolorgrid();
    ctrlColor();
    fnload(1);
}

function fnOpenPopUp()
{
    fnElements();
    window.open("../Search/GN_SRINvSearch.aspx?dtnm=SessSalesRet&tgnm=sr_SalesRtnInv&dtfieldnm=InvItem_InvDetailId&pkfieldnm=IA11__Saledetailid&Dt="+txt_Date.value);
}

function fnInvoiceChange()
{
    fnElements();
//////            postBackHiddenField(pageCtrlBaseStr+"Hid_InvoiceChanged");
//////            return true;
    var strinvdet = new Array();
    var strinv = trimAll(txtInvoiceNo.value);
    strinvdet = strinv.split("/");
    hidInvno.value = "";
    hidfinyear.value = "";
    var strerrmsg="";
    
    if(trimAll(txt_CustomerID.value)=="") 
        strerrmsg+="Customer Name\n";
    
    if (strinvdet.length > 1) 
    {
        hidInvno.value = strinvdet[0];
        var tr= strinvdet[1].length
        if(tr!=4) 
            strerrmsg+="Enter FinYear length with in 4 Characters";
        else
            hidfinyear.value = strinvdet[1].substr(0, 4)
            
    }
           
    else if (strinvdet.length == 1) 
    {    
        hidInvno.value = strinvdet[0];
        if (hidInvno.value !="")
        {
            hidInvno.value = strinvdet[0];
            hidfinyear.value = "";
            
        }
////                else
////                    strerrmsg+=" Invoice number";
            
    }        
////            else
////                strerrmsg+=" Invoice number";

//    if(chk_Vat.checked==true)
//    {
//        cbo_Tax.disabled=true; 
//    }
//    else
//    {
//        cbo_Tax.disabled=false; 
//    }
        
    if(strerrmsg!="")
    {
        if(trimAll(txt_CustomerID.value)=="") 
            txt_Customer.focus();
        else
            txtInvoiceNo.focus();
            
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        //    if(txtInvoiceNo.value != "")
//    {
//    strparam = txtInvoiceNo.value + "," + txt_CustomerID.value
//    fnCallWS("SalesReturnService",strparam,"GetGSTDetails","fnGSTDetails")
//    }
        postBackHiddenField(pageCtrlBaseStr+"Hid_InvoiceChanged");
        return true;
    }
}

//Nathan - 16-Aug-2008
function fnCustomerSearch(flag)
{
    if(flag==1)
        window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
    if(flag==2)
        window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value );
    if(flag==3)
        window.open("../Masters/Item.aspx?popup=1"); 
}

function fncustomerAssign(result)
{
    var strCustomerid= result.split(":");
    hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    hid_customerid.value=strCustomerid[0];
    txt_Customer.value=strCustomerid[1];
    fncustomerselected();
    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
}

function fncustomerselected()
{
    
    fnElements();
    if (gv_ID!=null)
    {  
        if (gv_ID.rows.length > 1)
        {
            postBackHiddenField(pageCtrlBaseStr+'hid_SessClear');
            hid_CustomerID.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
        }   
        else
        {
            hid_CustomerID.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
        }
    }
    hid_ctrldisplay.value="0";
    hid_CustomerID.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value; 
    
    strparam = fnconcat("CustomerID" , OleDbTypeInteger  ,hid_CustomerID.value,0);
    fnCallWS("SalesReturnService",strparam,"GetCustomerAddress","fnCustomerAddress")
    
    postBackHiddenField(pageCtrlBaseStr+'hid_InvLoaddropdown');
    postBackHiddenField(pageCtrlBaseStr+"hidClear");
    postBackHiddenField(pageCtrlBaseStr + "GSTBillTypeClear");
    txtInvoiceNo.value = ""
    cbo_Invoicetype.value = "1"
    //fnclearCtrl();
}
   
function fnLastVNo()
{        
    postBackHiddenField(pageCtrlBaseStr+"hidCboInvoiceTypChange");
}

     function fnStockPointChanged(){
     
            postBackHiddenField(pageCtrlBaseStr+"hid_SessClear");
      }
      
 function cboGSTED()
    {
    
        fnElements();
        var chkIsGST = document.getElementById(pageCtrlBaseStr+"chkIsGST")
        var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkVat") 
        var cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax")
        var Hid_ChangeIndex=document.getElementById(pageCtrlBaseStr+"Hid_ChangeIndex")
        var gv_ID1=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
        if(chkIsGST.checked==true)
        {
            chk_Vat.checked=false; 
            cbo_Tax.value="-1";
            chk_Vat.disabled=true; 
            cbo_Tax.disabled=true;
            //postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
           postBackHiddenField(pageCtrlBaseStr+'Hidvat_tax');
           postBackHiddenField(pageCtrlBaseStr+"hid_SessClear");
            return true;
        }
        else
        {
            chk_Vat.checked=true; 
            cbo_Tax.value="-1";
            chk_Vat.disabled=false; 
            cbo_Tax.disabled=true;
            //postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
            postBackHiddenField(pageCtrlBaseStr+'Hidvat_tax');
            postBackHiddenField(pageCtrlBaseStr+"hid_SessClear");
            return true;
        }
        
        return false;
    }     
    
function fnGSTDetails(result)
{
if(result == "1")
{
return true;
}
else{
alert("VAT Bill Return in GST facility not provided... \n For further details contact Ideatec Support");
txtInvoiceNo.value="";
document.getElementById(pageCtrlBaseStr+"txtInvoiceNo").focus();
return false;
}
}

function fnCustomerAddress(result)
        {
    
            var res = result;
            var det = res.split("^");
            if (det.length > 1) {
                hidCustomerGST.value = det[1];

                if (det[1] == 1 && (det[0] > 0)) {
                    hidCustomerStateID.value = det[0];
                    //            if (det[2] == 0)
                    //                cboGSTBillType.value = "-1";
                    //            else 
                    //                cboGSTBillType.value = det[2];
                    return true;
                }
            }
            else {
                var strerrmsg = "";
                if (fnCompareDt(txt_Date.value, hidGSTApplicable.value) != 2) {
                    if (det[1] == "0") {
                        strerrmsg = "Customer GST should be Exempted or Must GST No \n";
                    }

                    if (det[0] == 0 || det[0] == -1) {
                        strerrmsg += "Customer State \n";
                    }

                    alert(strerrmsg);
                    document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id").value = "";
                    document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch").value = "";
                    return false;
                }
                else {
                    hidCustomerStateID.value = det[0];
                    //                 if (det[2] == 0)
                    //                     cboGSTBillType.value = "-1";
                    //                 else 
                    //                     cboGSTBillType.value = det[2];
                    return true;
                }
            }
                                  
            }
         
function GSTBillTypeChange()
{
  postBackHiddenField(pageCtrlBaseStr+"hid_GSTBillType");
}         
        
function updateChecking() {
    fnGetGridElements();
    if (trimAll(txt_ItemID.value) == "")
        return true;
    else
        return false;
}

function updateOCChecking() {
    fnGridValidateOC();
    if (trimAll(txt_Description.value) == "-1")
        return true;
    else
        return false;
}
function fnExporttoJSON() {
    
    fnElements();
    window.open("../Reports/RP_EInvoceDetail.aspx?SaleID=" + hid_sr.value + "&Flag=2");
}