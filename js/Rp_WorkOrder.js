var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder +"_"  ;

var hidFromDte;
var hidToDte;
var txtDateFrom;
var txtDateTo;
var pnlFilter;
var chkFilter;
var hdnScreenWidth;
var hdnScreenheight;
var pnlProdEntry;
var hdnValue;
var cboExport;
var hidDefaultEndDate;
var usrctrlItem;
var hidItem;
var hidItemName;
var usrctrlItemName;
var usrctrlPartNumber;
var usrctrlPartNoName;
var hidPartNumberId;
var hidPartNumberName;

function fnElements()
{
            txtDateFrom = document.getElementById(pageCtrlBaseStr+"txtDateFrom");  
            txtDateTo =document.getElementById(pageCtrlBaseStr+"txtDateTo");    
            hidCurrDt=document.getElementById(pageCtrlBaseStr+"hidCurrDt");
            hidFinStartDate=document.getElementById(pageCtrlBaseStr+"hidFinStartDate");      
            hidFromDte=document.getElementById(pageCtrlBaseStr+"hidFromDte");
            hidToDte=document.getElementById(pageCtrlBaseStr+"hidToDte");           
            pnlProdEntry = document.getElementById(pageCtrlBaseStr+ "pnlProdEntry");            
            cboExport= document.getElementById(pageCtrlBaseStr+ "cboExport"); 
            hidDefaultEndDate = document.getElementById(pageCtrlBaseStr+ "hidDefaultEndDate"); 
            hidItem=document.getElementById(pageCtrlBaseStr+ "hidItem"); 
            hidItemID=document.getElementById(pageCtrlBaseStr+ "hidItemID"); 
            hidPartNumber=document.getElementById(pageCtrlBaseStr+ "hidPartNumber");           
            usrctrlPartNumber=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_txtsearch");
            usrctrlPartNumberid=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_id");
            usrctrlItem=document.getElementById(pageCtrlBaseStr+"usrctrlItem_txtsearch");
            usrctrlItemid=document.getElementById(pageCtrlBaseStr+"usrctrlItem_id");
}

function fnDatevalidate()
  {   
   fnElements();
   var strerrmsg="";


   if(trimAll(txtDateFrom.value)!="" && trimAll(txtDateTo.value)!="") 
    {
       hidFromDte.value=txtDateFrom.value;
       hidToDte.value=txtDateTo.value;
       
       if ( fnChkFinDate(txtDateFrom.value,"From ") != 1)
       {
        var strErrdt=fnChkFinDate(txtDateFrom.value,"From ");
        strerrmsg +=strErrdt;        
       }
       else if (fnChkFinDate(txtDateTo.value,"To ") != 1 )
       {
        var strErrdt=fnChkFinDate(txtDateTo.value,"To ");
        strerrmsg +=strErrdt;
       }
       else if(fnCompareDt(txtDateFrom.value,hidCurrDt.value)==1)
       {
        strerrmsg+="From Date should be <=  Current Date\n";
       }
       else if(fnCompareDt(txtDateTo.value,hidCurrDt.value)==1)
       {
         strerrmsg+=" ToDate should be <= Current Date\n";
       }
       else if(fnCompareDt(txtDateFrom.value,txtDateTo.value)==1)
       {
        strerrmsg="ToDate  should be Greaterthan or equal to FromDate\n";
       }
   }   
      if(strerrmsg!="")
         {
         alert("Enter Valid Data for\n" +strerrmsg);
         return false;
         }
        else
              return true;
       }
   function fnExport()
   {
    fnElements();
    if (cboExport.value == -1)
    {
     alert("Select Export Type");
     return false
     }
     return true
   }
  
  function clearAll()
    {
        fnElements();        
        txtDateFrom.value= hidFinStartDate.value;
        txtDateTo.value=hidDefaultEndDate.value; 
        hidItem.value=""; 
        hidItemID.value="";  
        hidPartNumber.value="";
    }  
    
       function fnItemselected()
        {
            
            fnElements();
            usrctrlItem.disabled = false; 
            var ItemPartNumber =new Array();
            var strSplitTxt=usrctrlPartNumber.value;
            ItemPartNumber=strSplitTxt.split(",");
            usrctrlPartNumber.value = ItemPartNumber[0];
            usrctrlItem.value = ItemPartNumber[1];
            hidPartNumber.value = ItemPartNumber[0];
            hidItem.value =ItemPartNumber[1];
            hidItemID.value=usrctrlPartNumberid.value;
            usrctrlItem.disabled = true;
                  
        } 
        
       function fnPartNumberValidate()
        {    
             fnElements();
            txt_ParamPart=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_webfnparam");
            if(trimAll(txt_ParamPart.value)=="")
            if(trimAll(usrctrlPartNumber.value)=="")
            {
                hidPartNumber.value="";
                hidItem.value="";
                hidItemID.value="";
                usrctrlPartNumberid.value="";
                usrctrlItem.value="";
                usrctrlItemid.value="";
                txt_ItemList=document.getElementById(pageCtrlBaseStr+"usrctrlItem_lstitems");            
                
            }    
          }
        