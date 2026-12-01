// JScript File
var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";

var usrctrlCust;
var usrctrlMachine;
var usrctrlAssessor;
var hidCustomer;
var hidMachine;
var hidAssessor;
var txt_DueDateFrom;
var txt_DueDateTo;
var usrctrlAssessor;
var usrctrlMachine;


function fnElements()
{
  usrctrlCust=document.getElementById(ctrlstr+"usrctrlCustomer_txtsearch");
  usrctrlMachine=document.getElementById(ctrlstr+"usrctrlMachine_txtsearch")
  usrctrlAssessor=document.getElementById(ctrlstr+"usrctrlAssessor_txtsearch")
  hidCustomer=document.getElementById(ctrlstr+"hidCustomer");
  hidMachine=document.getElementById(ctrlstr+"hidMachine");
  hidAssessor=document.getElementById(ctrlstr+"hidAssessor");
  txt_DueDateFrom=document.getElementById(ctrlstr+"txtDueDate" )
  txt_DueDateTo=document.getElementById(ctrlstr+"txtDueDateTo")
  usrctrlAssessor=document.getElementById(ctrlstr+"usrctrlAssessor_txtsearch");
  usrctrlMachine=document.getElementById(ctrlstr+"usrctrlMachine_txtsearch");
  

}

function fnFromToDateCompare()
{
    fnElements();
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");
    var txtVNoFrom=document.getElementById(ctrlstr+"txtVNoFrom");
    var txtVNoTo=document.getElementById(ctrlstr+"txtVNoTo");
    if (hidCustomer.value != "") {
    if (hidCustomer.value != usrctrlCust.value){
    strerrmsg=strerrmsg+"Cutomer\n";}
    }
    if (hidMachine.value != "") {
    if (hidMachine.value != usrctrlMachine.value) {
    strerrmsg=strerrmsg+"Machine\n"; }
    }
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg=strerrmsg+"Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg=strerrmsg+"Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg=strerrmsg+"Date From should be Less than Date To\n";
          
    }
    if(trimAll(txtVNoFrom.value)!="" && trimAll(txtVNoTo.value)!="")
     {
        if(parseInt(txtVNoFrom.value)>parseInt(txtVNoTo.value))
            strerrmsg= strerrmsg + "VNo From should be Less than or equal to VNo To\n"; 
     }   
     if (fnCompareDt(txt_DueDateFrom.value,txt_DueDateTo.value)==1)
     strerrmsg=strerrmsg +"DueDateTO should be grater than DueDateFrom\n";
     if (hidAssessor.value != "") {
     if (hidAssessor.value != usrctrlAssessor.value) {
     strerrmsg=strerrmsg+"Assessor\n"; }
     }
    if(strerrmsg!="")
    {
        alert("Enter valid data for: \n" + strerrmsg);
        return false;
    }
    
    return true;
}

function fnCustSelected()
{
 fnElements();
 hidCustomer.value = usrctrlCust.value;
} 

function fnAsseSelected()
{
 fnElements();
 hidAssessor.value=usrctrlAssessor.value;
} 


function fnMachineSelected()
{
 fnElements();
 hidMachine.value=usrctrlMachine.value;
} 


