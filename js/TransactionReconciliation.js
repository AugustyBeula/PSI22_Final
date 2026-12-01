   var strService="TransactionReconciliation";
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_";
    var ctrlBasestr=masterctrl +"_" + contentholder+"_";
    var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
    var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
     var alreadySelected = false;  
    
    
    var hidLedger;
 var hidLedgerID;
 var usrctrlLedger;
 var usrctrlLedgerID;
 var pnlBills;
 var pnlBtns;
 var Hid_ChangeIndex;
 var hid_PBID;
 var hid_PBFAVoucherid;
 var hid_PBExtVoucherid;
 var hid_PBParticulars;
 var hid_PBAmount;
 var hid_PBExtVoucherTypeid;
  var hid_PBLedgerid;
 
 var hid_UAID;
 var hid_UAFAVoucherid;
 var hid_UAExtVoucherid;
 var hid_UAParticulars;
 var hid_UAAmount;
 var hid_UAExtVoucherTypeid;
 var hid_UABRID;
  var hid_PBBRID;
 var hidRefresh;
 var cboAgainst;
 var cntPB=0;
  var cntUA=0;
  var PBTotal=0.0;
  var UAAmount=0.0;
  var btnReload;
  var div1;
  var hidReloadOption;
  
function fnElements()
        {
            hid_id=document.getElementById(pageCtrlStr+"hidid");
            usrctrlLedger=document.getElementById(pageCtrlStr + "usrctrlLedger_txtsearch");
            usrctrlLedgerID=document.getElementById(pageCtrlStr + "usrctrlLedger_id");
            hidLedgerID=document.getElementById(pageCtrlStr + "hidLedgerID");
            hidLedger=document.getElementById(pageCtrlStr + "hidLedger");
            pnlBills=document.getElementById(pageCtrlStr + "pnlBills");
            pnlBtns=document.getElementById(pageCtrlStr + "pnlBtns");    
            Hid_ChangeIndex=document.getElementById(pageCtrlStr+"HidChangeIndex");
            chk_UA=document.getElementById(pageCtrlStr+"chklstUA");
            hid_PBID=document.getElementById(pageCtrlStr+"hid_PBID");
            hid_PBFAVoucherid = document.getElementById(pageCtrlStr+"hid_PBFAVoucherid");
            hid_PBExtVoucherid = document.getElementById(pageCtrlStr+"hid_PBExtVoucherid");
            hid_PBParticulars = document.getElementById(pageCtrlStr+"hid_PBParticulars");
            hid_PBAmount = document.getElementById(pageCtrlStr+"hid_PBAmount");
            hid_PBExtVoucherTypeid= document.getElementById(pageCtrlStr+"hid_PBExtVoucherTypeid");
            hid_PBExtLedgerid= document.getElementById(pageCtrlStr+"hid_PBExtLedgerid");
                 
            hid_UAFAVoucherid = document.getElementById(pageCtrlStr+"hid_UAFAVoucherid");
            hid_UAExtVoucherid = document.getElementById(pageCtrlStr+"hid_UAExtVoucherid");
            hid_UAParticulars = document.getElementById(pageCtrlStr+"hid_UAParticulars");
            hid_UAAmount = document.getElementById(pageCtrlStr+"hid_UAAmount");
            hid_UAExtVoucherTypeid= document.getElementById(pageCtrlStr+"hid_UAExtVoucherTypeid");
            hid_UABRID= document.getElementById(pageCtrlStr+"hid_UABRID");
            hid_PBBRID= document.getElementById(pageCtrlStr+"hid_PBBRID");
           
            hid_UAID=document.getElementById(pageCtrlStr+"hid_UAID");
            hidRefresh = document.getElementById(pageCtrlStr+"hidRefresh");
            btnReload = document.getElementById(pageCtrlStr+"btnReload");
            cboAgainst = document.getElementById(pageCtrlStr+"cboAgainst");
            hidReloadOption =document.getElementById(pageCtrlStr+"hidReloadOption");
        }
function fnValidateLedger()
{

//  fnElements();
//  var txtLedgerWebFNParam;
 
 
      
  return true;
}
function remove()
{
 //alert("hai");
}
function fnLedgerChanged()
{
  fnElements();

  if(trimAll(usrctrlLedger.value)=="")
  {
      hidLedger.value = usrctrlLedger.value;
  }
  if(trimAll(usrctrlLedgerID.value)=="" ||  trimAll(usrctrlLedgerID.value)=="0")
  {
    hidLedgerID.value="";
  }
 // fnReload();
}
function fnLedgerSelected()
{
  fnElements();
  hidLedgerID.value=usrctrlLedgerID.value;
  hidLedger.value = usrctrlLedger.value;
  gvwPendingBills.UnselectAllRowsOnPage();
       gvwPendingBills.SetFocusedRowIndex(-1);  
      
        gvwUnAdjustmentAmount.UnselectAllRowsOnPage();
       gvwUnAdjustmentAmount.SetFocusedRowIndex(-1); 
       fnReload();
       
}


function fnValidate()
{

var strErrMsg;
   strErrMsg="";
    
 fnElements();
 if(usrctrlLedgerID.value=="")
 {
    strErrMsg  = strErrMsg + "Ledger \n";
 }
  if (strErrMsg!="")
  {
    alert("Enter valid data for\n" + strErrMsg);
    return false;
  }
 else
 {
//  if(hid_UAAmount.value>=hid_PBAmount.value )
//       {
//          gvwPendingBills.UnselectAllRowsOnPage();
//       gvwPendingBills.SetFocusedRowIndex(-1);  
//       }
//       else{
//        gvwUnAdjustmentAmount.UnselectAllRowsOnPage();
//       gvwUnAdjustmentAmount.SetFocusedRowIndex(-1); 
//       }  
  return true;
  }
   
}

function fnvisible()
{ 
 fnElements();
pnlBills.style.display="table-cell";
       pnlBtns.style.display="table-cell";
       var divaadd=document.getElementById("divadd");
    var divamod=document.getElementById("divmod");        
    var divadel=document.getElementById("divdel");    
    var divaSearch=document.getElementById("divSearch");     
    var divaReport=document.getElementById("divReport");
    
    divadd.style.display ="none";
    divamod.style.display="table-cell";
    divadel.style.display="none";
    divaSearch.style.display="none";
    divaReport.style.display="none";
       }
       
       function fnhide()
{ 
 
 fnElements();
pnlBills.style.display="none";
       pnlBtns.style.display="none";
       hidLedger.value=""
       hidLedgerID.value=""
       }
       
        function fnChk(flag)
                {
                 
                    fnElements();
                    if(flag==1)
                        {
                            Hid_ChangeIndex.value="1";
                            postBackHiddenField(pageCtrlStr+"hidChk");
                        }
                    if(flag==2)
                        {
                            Hid_ChangeIndex.value="2";
//                            var chkList = chk_UA.parentNode.parentNode.parentNode;
//        var chks = chkList.getElementsByTagName("input");
//        for (var i = 0; i < chks.length; i++) {
//            if (chks[i] != chk_UA && chk_UA.checked) {
//                chks[i].checked = false;
//            }
//        }

                  
                            postBackHiddenField(pageCtrlStr+"hidChk");
                        }
                }
                
                function fnchkUA(chk)
                {
                
                   fnElements();
                    Hid_ChangeIndex.value="2";
                            var chkList = chk.parentNode.parentNode.parentNode;
        var chks = chkList.getElementsByTagName("input");
        for (var i = 0; i < chks.length; i++) {
            if (chks[i] != chk && chk.checked) {
                chks[i].checked = false;
            }
        }

                  
                            postBackHiddenField(pageCtrlStr+"hidChk");
                   
                   
                   
                }
                
                function fnCtrlvisible()
{

    var divaadd=document.getElementById("divadd");
    var divamod=document.getElementById("divmod");        
    var divadel=document.getElementById("divdel");    
    var divaSearch=document.getElementById("divSearch");     
    var divaReport=document.getElementById("divReport");
    
    divadd.style.display ="none";
    divamod.style.display="table-cell";
    divadel.style.display="none";
    divaSearch.style.display="none";
    divaReport.style.display="none";
}  

 function grid_UASelectionChanged(s,e) {

 
//  window.setTimeout(function() {  
//                 
//                 if(gvwUnAdjustmentAmount.GetSelectedRowCount()>1)
//           {
//            
//              if (e.visibleIndex != null)
//              {
//              gvwUnAdjustmentAmount.UnselectAllRowsOnPage();
//             
//               gvwUnAdjustmentAmount.SelectRowsByKey( gvwUnAdjustmentAmount.GetRowKey(e.visibleIndex));   
//              }
//              else{
//              gvwUnAdjustmentAmount.SelectRowsByKey( gvwUnAdjustmentAmount.keys[gvwUnAdjustmentAmount.keys.length-1]);  
//              }
//              
//           }
//            
//            }, 1); 
 
        if (!e.isAllRecordsOnPage && !alreadySelected) {  
            s.UnselectAllRowsOnPage();  
            alreadySelected = true;  
            s.SelectRowOnPage(e.visibleIndex, true);  
            alreadySelected = false;  
     
         }
          s.GetSelectedFieldValues("FA_VoucherID;Ext_VoucherID;Parti;Amount;Ext_VoucherTypeID;FA_VoucherBRID",GetSelectedFieldValuesCallbackUA);
           
            
        }
        function GetSelectedFieldValuesCallbackPB(values) {
     
                    
             fnElements();
                  hid_PBFAVoucherid.value = ""
                  hid_PBExtVoucherid.value = ""
                  hid_PBParticulars.value = ""
                  hid_PBAmount.value = ""
                  PBTotal =0.0
                  hid_PBExtVoucherTypeid.value = ""
                  hid_PBBRID.value = ""
                        
               if (values.length>0)
             {
               for(var j=0;j<values.length;j++)
               {
               hid_PBFAVoucherid.value += values[j][0] + "," 
               hid_PBExtVoucherid.value += values[j][1] + "," 
               hid_PBParticulars.value += values[j][2] + "," 
               hid_PBAmount.value += values[j][3] + "," 
               PBTotal +=values[values.length-1][3]
               hid_PBExtVoucherTypeid.value += values[j][4] + "," 
               hid_PBBRID.value += values[j][5]+ "," 
              cntPB = cntPB +1
              }
           }
           else{
           hid_PBFAVoucherid.value = ""
               hid_PBExtVoucherid.value = ""
                hid_PBParticulars.value = ""
                 hid_PBAmount.value = ""
                 PBTotal =0.0
                 hid_PBExtVoucherTypeid.value = ""
                  hid_PBBRID.value = ""
           }
        }
         function GetSelectedFieldValuesCallbackUA(values) {
          
             fnElements();
             if (values.length>0)
             {
             hid_UAFAVoucherid.value= values[0][0]
             hid_UAExtVoucherid.value=values[0][1]
             hid_UAParticulars.value= values[0][2]
             hid_UAAmount.value=values[0][3]
             UAAmount =values[0][3]
             hid_UAExtVoucherTypeid.value = values[0][4]
             hid_UABRID.value= values[0][5]
             }
           
        }
        function grid_PBSelectionChanged(s,e) {
          
            s.GetSelectedFieldValues("FA_VoucherID;Ext_VoucherID;Parti;Amount;Ext_VoucherTypeID;FA_VoucherBRID",GetSelectedFieldValuesCallbackPB);
        }
        
        
        
        function fnFormatGrid()
        {
        }
            function fnGeneral()
        {
        }
        
        function fnclear()
            {
            fnElements();
            pnlBills.style.display="none";
            pnlBtns.style.display="none";
            hidLedger.value=""
            hidLedgerID.value=""
            hid_PBFAVoucherid.value = ""
            hid_PBExtVoucherid.value = ""
            hid_PBParticulars.value = ""
            hid_PBAmount.value = ""
               
            hid_PBExtVoucherTypeid.value = ""
            hid_PBBRID.value=""
            hid_UAFAVoucherid.value= ""
            hid_UAExtVoucherid.value=""
            hid_UAParticulars.value= ""
            hid_UAAmount.value=""
            UAAmount =""
            hid_UAExtVoucherTypeid.value = ""
            hid_UABRID.value= ""
            cboAgainst.selectedIndex=0
            
            //usrctrlLedger.focus();
            
            postBackHiddenField(ctrlBasestr+"hidSessclr"); 
            }
            
            
 function CallWebMethod(methodType)
{
    lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText ="";
    
    fnElements();
    var strparam="";

    switch(methodType)
    {
        case "update":
                    ModeFlag=true;
                     strparam = fnconcat("CompanyID", OleDbTypeTinyInt, "CID", 1);
                    strparam += fnconcat("BranchID", OleDbTypeInteger, "BID", 1);
                     strparam += fnconcat("FA_PBVoucherID" , OleDbTypeInteger,hid_PBFAVoucherid.value,1);
                     strparam += fnconcat("Ext_PBVoucherID" , OleDbTypeInteger,hid_PBExtVoucherid.value,1);
                     strparam += fnconcat("PBParticulars" , OleDbTypeInteger,hid_PBParticulars.value,1);
                     strparam += fnconcat("PBAmount" , OleDbTypeInteger,hid_PBAmount.value,1);
                     strparam += fnconcat("Ext_PBVoucherTypeID" , OleDbTypeInteger,hid_PBExtVoucherTypeid .value,1);
                      strparam += fnconcat("PBFAVoucherBRID" , OleDbTypeInteger,hid_PBBRID.value,1);
                     
                     strparam += fnconcat("FA_UAVoucherID" , OleDbTypeInteger,hid_UAFAVoucherid.value,1,1);
                     strparam += fnconcat("Ext_UAVoucherID" , OleDbTypeInteger,hid_UAExtVoucherid.value,1);
                     strparam += fnconcat("UAParticulars" , OleDbTypeInteger,hid_UAParticulars.value,1);
                     strparam += fnconcat("UAAmount" , OleDbTypeInteger,hid_UAAmount.value,1);
                     strparam += fnconcat("Ext_UAVoucherTypeID" , OleDbTypeInteger,hid_UAExtVoucherTypeid.value,1);
                     strparam += fnconcat("UAFAVoucherBRID" , OleDbTypeInteger,hid_UABRID.value,1);
                     strparam += fnconcat("Ledgerid" , OleDbTypeInteger,hidLedgerID.value,0);
                     
                    return strparam;
                    break;
//       case "clear":
//                     ModeFlag=true;  
//                     return strparam;
//                     break;          
    }
}

function fnUpdate(result) {
fnElements();
 lblMsg=document.getElementById("lblmsg");
    var divamod=document.getElementById("divmod");
    var divdel=document.getElementById("divdel");
    divdel.style.display="none";
   // fnPrintDisable();
    var lblAlertMsg=document.getElementById("lblAlertMsg");
    if(lblAlertMsg!=null)
        lblAlertMsg.innerHTML="";
    if(result== -1  ||  result==-100)
    {
        divamod.style.display="table-cell";
         lblMsg.innerText="Bill Adjusted Successfully";
        //fnusrctrl_moddelBlock();
        divamod.disabled=true;
       if(hidReloadOption.value=="Auto")
               {
               btnReload.style.display="none";
               fnReload()
               }
               else
               {
                btnReload.style.display="table-cell";
                 }
    }
    else
    {
        if(result=="1")
        {
             lblMsg.innerText="Bill Adjusted Successfully";
            //fnctrlSetting();
        
            divamod.style.display="table-cell";
               divamod.disabled=true;
               if(hidReloadOption.value=="Auto")
               {
               btnReload.style.display="none";
               fnReload()
               }
               else
               {
                btnReload.style.display="table-cell";
                 }
            //fnCheqPrintEnaDis();
        }
        else
        {
            divamod.style.display="table-cell";
            lblMsg.innerText=result;
        }
        
    }
        var divaprint=document.getElementById("divprint");
        divaprint.style.display="none";
      
//          gvwPendingBills.UnselectAllRowsOnPage();
//          var res = (hid_PBBRID.value).split(",");
//  gvwPendingBills.UnselectAllRowsOnPage();
//  for (var i = 0; i < res.length; i++) {
// 
//              gvwPendingBills.SelectRowsByKey( res[i]);  
//              }
//       gvwPendingBills.SetFocusedRowIndex(-1);  
//      
//       
//         
//         
//  gvwUnAdjustmentAmount.UnselectAllRowsOnPage();
// 
//       gvwUnAdjustmentAmount.SetFocusedRowIndex(-1);  
//       gvwUnAdjustmentAmount.SelectRowsByKey( gvwUnAdjustmentAmount.GetRowKey(gvwUnAdjustmentAmount.GetFocusedRowIndex()));  
    //postBackHiddenField(ctrlBasestr+"hidRefresh"); 
}
function fnvalidate()
{
 
var strErrMsg;
   strErrMsg="";
   
   
if(gvwUnAdjustmentAmount.GetSelectedRowCount()==0)
{
  strErrMsg  = strErrMsg + "Select Unadjusted Amount \n";
}
if(gvwPendingBills.GetSelectedRowCount()==0)
{
  strErrMsg  = strErrMsg + "Select atleast one Pending bill \n";
}
if (strErrMsg!="")
  {
    alert("Enter valid data for\n" + strErrMsg);
   
     // btnReload.style.display="table-cell";
    return false;
  }
  else
  {
  
return true;
}

}
function fnservice()
{
    return strService;
}
function fnReload()
{
//gvwPendingBills.UnselectAllRowsOnPage();
//gvwUnAdjustmentAmount.UnselectAllRowsOnPage();
//hid_UAAmount.value= gvwUnAdjustmentAmount.SelectRowsByKey( gvwUnAdjustmentAmount.GetRowKey(gvwUnAdjustmentAmount.GetFocusedRowIndex()));  
fnElements();
if (hidLedgerID.value != "")
postBackHiddenField(ctrlBasestr+"hidRefresh"); 
else 
  return false;
}