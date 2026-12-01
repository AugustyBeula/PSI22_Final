// JScript File

 var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  //var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  
  
var hid_id;
var hidflag;
var txtNo;
var txtChqDate;
var cboBankBook;
var hid_PrevMode;

function fnCheqPrint()
{  
  var strerrmsg=""; 
  hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
  hidflag = document.getElementById(pageCtrlBaseStr+"hidflag");
  txtNo = document.getElementById(pageCtrlBaseStr+"txtNo");
  txtChqDate = document.getElementById(pageCtrlBaseStr+"txtChqDate");
  cboBankBook = document.getElementById(pageCtrlBaseStr+"cboBankBook");
  hid_PrevMode = document.getElementById(pageCtrlBaseStr+"hid_PrevMode");
  if (hid_id.value>0)
   if(txtNo.value=="")
      strerrmsg="ChqNo\n";
    if(txtChqDate.value=="")
      strerrmsg+="ChqDate\n";
     if(cboBankBook.selectedIndex<1)
       strerrmsg+="BankBook\n";
             
            if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
            else
             if(hidflag.value==""){
               if(hid_PrevMode.value!=2){
               // strerrmsg+="Your Information is not saved.. Please Update\n";
               alert("Your Information is not saved.. Please Update\n");
    //         alert("Your Information is not saved..\n");
    //         btnCheqPrint.style.display="none";
               return false;
               }
               else
                window.open("../Reports/Rp_ChequePrePrint.aspx?ID="+hid_id.value+"&Flag=PayVoucher");
                return true;  
             }
             else
               window.open("../Reports/Rp_ChequePrePrint.aspx?ID="+hid_id.value+"&Flag=PayVoucher");
                return true; 
}


var hidid;

function fnFACheqPrint()
{  
  var strerrmsg=""; 
  cbo_ChequeType = document.getElementById(pageCtrlBaseStr+"cboChequeType");
  hidflag = document.getElementById(pageCtrlBaseStr+"hidflag");
  hidid=document.getElementById(pageCtrlBaseStr+"hidid");
  txt_Dated=document.getElementById(pageCtrlBaseStr+"txtDated");
  txt_CheqNo=document.getElementById(pageCtrlBaseStr+"txtCheqNo");
  txt_PaidTo=document.getElementById(pageCtrlBaseStr+"txtPaidTo");
//   if(hidflag.value==""){
//    alert("Your Information is not saved..\n");
//    btnCheqPrint.style.display="none";
//    return false;
//   }
   if (cbo_ChequeType.selectedIndex < 1){
    alert("Please select Cheque type in other Info");
    //btnCheqPrint.style.display="none";
    return false;
  }
  else{
  if(trimAll(txt_Dated.value)==""){
     strerrmsg+="Cheque Date\n"
     }
  if(trimAll(txt_CheqNo.value)==""){
     strerrmsg+="Cheque no\n"
     }    
  }
   if(cbo_ChequeType.selectedIndex !== 1)
    {
    if(cbo_ChequeType.selectedIndex !== 5)
      if(trimAll(txt_PaidTo.value) == "")
        {
         alert("Please Enter Paid to Name");
        // btnCheqPrint.style.display="none";
         return false;
        }
    } 
      if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
            else
            window.open("../Reports/Rp_ChequePrePrint.aspx?ID="+hidid.value+"&Flag=FinVoucher");
                    return true;
  }

function fnValidate()
{  
  var strerrmsg=""; 
  cbo_ChequeType = document.getElementById(pageCtrlBaseStr+"cboChequeType");
  hidflag = document.getElementById(pageCtrlBaseStr+"hidflag");
  hidid=document.getElementById(pageCtrlBaseStr+"hidid");
  txt_Dated=document.getElementById(pageCtrlBaseStr+"txtDated");
  txt_CheqNo=document.getElementById(pageCtrlBaseStr+"txtCheqNo");
  
   if(hidflag.value==""){
    alert("Your Information is not saved.. Pls update\n");
    btnCheqPrint.style.display="none";
    return false;
   }
   if (cbo_ChequeType.selectedIndex < 1){
    alert("Please select Cheque type in other Info");
    btnCheqPrint.style.display="none";
    return false;
  }
  else{
  if(trimAll(txt_Dated.value)==""){
     strerrmsg+="Cheque Date\n"
     }
  if(trimAll(txt_CheqNo.value)==""){
     strerrmsg+="Cheque no\n"
     }
      if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
            else
                    return true;
  }
   if(cbo_ChequeType.selectedIndex !== 1)
    {
    if(cbo_ChequeType.selectedIndex !== 5)
      if(trimAll(txtPaidTo.value) == "")
        {
         alert("Please Enter Paid to Name");
         btnCheqPrint.style.display="none";
         return false;
        }
    }    
}