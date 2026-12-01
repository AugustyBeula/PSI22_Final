// JScript File
var strService="StockRequestService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";

var txt_RNO;
var txt_Date;
var usrctrl_Executive;
var usrctrl_ExecutiveID;
var txt_Executive_ID;
var cbo_RequestTo;
var cbo_Purpose;
var txt_DueDate;
var txt_Remarks;
var chk_Completed;
//var chk_Cancel;
var chk_ShortClose;
var chk_Cancelled;
var lbl_Status;
var gv_ID;
var hid_CurrDt;
var hid_ExeID;
var hid_ExeName;
var hid_pyear;
var hid_StatusComplete;
var hid_sr;
var divShortClose;
var divCancelled;
var hidAoptions;

function fnFormatGrid()
    {
    }
 function fnGeneral()
    {

    }
function fnservice()
    {
    return strService;
    }    
    function fnElements()
{
        
       
        txt_RNO=document.getElementById(pageCtrlBaseStr+"txtRNO");
        txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
        usrctrl_Executive=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch");
        usrctrl_ExecutiveID=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id");
        cbo_RequestTo=document.getElementById(pageCtrlBaseStr+"cboRequestTo");
        cbo_Purpose=document.getElementById(pageCtrlBaseStr+"cboPurpose");
        txt_DueDate=document.getElementById(pageCtrlBaseStr+"txtDueDate");
        txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
        chk_Completed=document.getElementById(pageCtrlBaseStr+"chkCompleted");
        //chk_Cancel=document.getElementById(pageCtrlBaseStr+"chkCancel");
        chk_ShortClose=document.getElementById(pageCtrlBaseStr+"chkShortClose");
        chk_Cancelled=document.getElementById(pageCtrlBaseStr+"chkCancelled");
        lbl_Status=document.getElementById(pageCtrlBaseStr+"lblStatus");
        hid_CurrDt=document.getElementById(pageCtrlBaseStr+"hidCurrDt");
        hid_ExeID=document.getElementById(pageCtrlBaseStr+"hidExeID");
        hid_ExeName=document.getElementById(pageCtrlBaseStr+"hidExeName");
        hid_pyear=document.getElementById(pageCtrlBaseStr+"hidpyear");
        hid_StatusComplete=document.getElementById(pageCtrlBaseStr+"hidStatusComplete"); 
        hid_sr=document.getElementById(pageCtrlBaseStr+"hidsr");
        divShortClose=document.getElementById(pageCtrlBaseStr+"divShortClose");
        divCancelled=document.getElementById(pageCtrlBaseStr+"divCancelled");
        hidAoptions=document.getElementById(pageCtrlBaseStr+"hidAoptions");
        
        gv_ID = document.getElementById(pageCtrlStr + "GV_IdeaGrid");
        hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
       

        }
        
        function fnvalidate()
            {
            var strerrmsg="";
            fnElements();
            if(trimAll(txt_Date.value)=="")
                strerrmsg+="Date\n";
            if(trimAll(usrctrl_ExecutiveID.value)=="")
                strerrmsg+="Request By\n";
            if(trimAll(cbo_RequestTo.value)!="0")
            {
            if(trimAll(cbo_RequestTo.value)=="-1")
                strerrmsg+="Request To\n";
            }
            if(trimAll(cbo_Purpose.value)=="-1")
                 strerrmsg+="Purpose \n";   
            if(gv_ID.rows.length<=1 || gv_ID==null )
                strerrmsg+="Item Details \n";
            if(trimAll(txt_DueDate.value)=="")
                strerrmsg+="Due Date\n";
            var tr= txt_Remarks.value.length
            if(tr>1000) 
                strerrmsg+="Enter Remarks length with in 1000 Characters";    
            if(trimAll(txt_Date.value)!="")
                {
                 if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
                    {
                    strerrmsg+=" Date should be Less than or equal to Current Date\n";
                    }
                 else
                    {
                    var strErrdt=fnChkFinDate(txt_Date.value,"Stock Request");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }   
                }
            if(trimAll(txt_DueDate.value)!="")
                {
                 if(fnCompareDt(txt_DueDate.value,hid_CurrDt.value)==2)
                    {
                    strerrmsg+="Due Date should be Greater than or equal to Current Date\n";
                    }
//                 else
//                    {
//                    var strErrdt=fnChkFinDate(txt_DueDate.value,"Stock Request Due");
//                    if(strErrdt!="1")
//                    strerrmsg +=strErrdt;
//                    }   
                }
            if(trimAll(txt_Date.value)!="" && trimAll(txt_DueDate.value)!="")
                {
                    if(fnCompareDt(txt_Date.value,txt_DueDate.value)==1)
                    {
                    strerrmsg += "Due Date should be Greater than or Equal to Date\n";
                    }
                }    
                    
            if(chk_Completed.checked == true && chk_Cancelled.checked == true)
                    strerrmsg+="Enter Choice Either Completed or Cancel";         
            if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
             else
                return true;                      
            }
            
            
            function fnSelectExeDet()
                {
                fnElements();
                hid_ExeID.value=usrctrl_ExecutiveID.value;
                hid_ExeName.value=usrctrl_Executive.value;
                }
        
            
       function fnclear()
            {
          
            fnElements();
            if  (ModeFlag==false)
                {
                document.getElementById(pageCtrlBaseStr + "AMDVC_" +"ctrlmode").value="0";
                txt_RNO.value="";
                txt_Date.value=hid_CurrDt.value;
                usrctrl_Executive=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch");
                usrctrl_Executive.value="";
                usrctrl_ExecutiveID=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id");
                usrctrl_ExecutiveID.value="";
                txt_Executive_ID=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_lstitems");
                txt_Executive_ID.value="";
                
                if(hidAoptions.value=="ALL")
                {
                cbo_RequestTo.value="0";
                cbo_RequestTo.disabled=true;
                usrctrl_Executive.focus();
                }
                else if(hidAoptions.value=="BRANCH")
                {
                if(cbo_RequestTo.value=="0")
                cbo_RequestTo.remove(cbo_RequestTo.selectedIndex);
                cbo_RequestTo.value="-1";
                cbo_RequestTo.disabled=false;
                cbo_RequestTo.focus();
                }
                else if(hidAoptions.value=="OPTIONAL")
                {
                cbo_RequestTo.value="-1";
                cbo_RequestTo.disabled=false;
                cbo_RequestTo.focus();
                }
                
                cbo_Purpose.value="-1";
                txt_DueDate.value="";
                txt_Remarks.value="";
                lbl_Status.innerText="";
                hid_StatusComplete.value="0";
                chk_ShortClose.checked=false;
                chk_Cancelled.checked=false;
                
                divShortClose.style.display="none";
                divCancelled.style.display="none";
                
                usrctrl_Executive.disabled=false;
                usrctrl_ExecutiveID.disabled=false;
                txt_Executive_ID.disabled=false;
                
                cbo_Purpose.disabled=false;
                txt_Remarks.disabled=false;
                postBackHiddenField(pageCtrlBaseStr+"hidSessClear");
                }
            var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
            if(GridBtnAdd!=null)
                GridBtnAdd.style.display="none";
                
            var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
            if(GridBtnUpdate!=null)
                GridBtnUpdate.style.display="none";
                
            var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
            if(GridBtnClear!=null)
                GridBtnClear.style.display="none";
            if (gv_ID!=null) 
            {         
                for(i=0;i<gv_ID.rows.length;i++)
                {
                    gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                    gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                }
                gv_ID.disabled=true;
            }
            if  (ModeFlag==true)
              {
                
                usrctrl_Executive=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch");
                usrctrl_Executive.disabled=true;
                usrctrl_ExecutiveID=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id");
                usrctrl_ExecutiveID.disabled=true;
                txt_Executive_ID=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_lstitems");
                txt_Executive_ID.disabled=true;
                if(cbo_RequestTo.disabled==false)
                {
                cbo_RequestTo.disabled=true;
                }
                cbo_Purpose.disabled=true;
                txt_Remarks.disabled=true;
              }
           fnusctrl_Clear()      
          }
          
          
      function CallWebMethod(methodType)
        {
        fnElements();
        var strparam="";
        switch(methodType)
            {
            case "insert":
                    ModeFlag=true;
                    var intShortClose=0;
                    if(chk_ShortClose!=null)
                        {
                          if(chk_ShortClose.checked==true)
                          {
                          intShortClose=2;
                          }
                        }
                    
                    strparam = fnconcat("StockRequestID" , OleDbTypeBigInt,0,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year" , OleDbTypeInteger ,hid_pyear.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                    strparam += fnconcat("Request_ExecutiveID" , OleDbTypeInteger  , usrctrl_ExecutiveID.value,1);
                    strparam += fnconcat("RequestToBranchID" , OleDbTypeInteger  , cbo_RequestTo.value,1);
                    strparam += fnconcat("PurposeID" , OleDbTypeInteger  , cbo_Purpose.value,1);
                    strparam += fnconcat("DueDate" , OleDbTypeDBDate  , txt_DueDate.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric  , "totqty",1);
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                    strparam += fnconcat("Completed" , OleDbTypeTinyInt  ,intShortClose,1);
                    
                    if(chk_Cancelled.checked==true)
                    strparam += fnconcat("Cancelled" , OleDbTypeTinyInt  ,1,1);
                    else
                    strparam += fnconcat("Cancelled" , OleDbTypeTinyInt  ,0,1);
                    
                    strparam +=fnconcat("UpdatedOn", OleDbTypeDBDate , "dbdt", 1);
                    strparam +=fnconcat("Updated_ExecutiveID", OleDbTypeInteger , "EID", 0);
                    return strparam + "^" + hidSessionId.value;

            case "update":
                   ModeFlag=true;
                   var intShortClose=0;
                   
                   if(trimAll(hid_StatusComplete.value)=="1")
                    intShortClose=1;
                    
                    if(chk_ShortClose!=null)
                        {
                          if(chk_ShortClose.checked==true)
                          {
                          intShortClose=2;
                          }
                        }
                        
                    strparam = fnconcat("StockRequestID" , OleDbTypeBigInt,hid_sr.value,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year" , OleDbTypeInteger ,hid_pyear.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                    strparam += fnconcat("Request_ExecutiveID" , OleDbTypeInteger  , usrctrl_ExecutiveID.value,1);
                    strparam += fnconcat("RequestToBranchID" , OleDbTypeInteger  , cbo_RequestTo.value,1);
                    strparam += fnconcat("PurposeID" , OleDbTypeInteger  , cbo_Purpose.value,1);
                    strparam += fnconcat("DueDate" , OleDbTypeDBDate  , txt_DueDate.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric  , "totqty",1);
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                    strparam += fnconcat("Completed" , OleDbTypeTinyInt  ,intShortClose,1);
                    
                    if(chk_Cancelled.checked==true)
                    strparam += fnconcat("Cancelled" , OleDbTypeTinyInt  ,1,1);
                    else
                    strparam += fnconcat("Cancelled" , OleDbTypeTinyInt  ,0,1);
                    
                    strparam +=fnconcat("UpdatedOn", OleDbTypeDBDate , "dbdt", 1);
                    strparam +=fnconcat("Updated_ExecutiveID", OleDbTypeInteger , "EID", 0);
                    return strparam + "^" + txt_RNO.value + "^" + hidSessionId.value;

                    
           case "delete":  
                    ModeFlag=true;
                    strparam = fnconcat("StockRequestID" , OleDbTypeBigInt  ,hid_sr.value,0);
                    return strparam + "^" + txt_RNO.value + "^" + hidSessionId.value;

                    
            case "Search":
                    return "../Search/Search2005.aspx?tgnm=sr_StockRequest"; 
                    break;
            case "print":
                    window.open("../Reports/RP_StockRequest.aspx?ID=" + hid_sr.value);
                    break;
                    
            case "Report":
                    window.open("../Reports/Rp_StockRequest_register.aspx");
                    break;
            case "clear":
                return hidSessionId.value;
                break;

            }
        
        } 
        function fnInsert(result)
            {
            var lblMsg=document.getElementById("lblmsg");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                 if(lblAlertMsg!=null)
                 lblAlertMsg.innerHTML="";
            if(result==-1 ||  result==-100)
                {
                divadd.style.display ="table-cell";               
                fnDisErr("Stock Request",result, "Insertion", "Inserted" ,lblMsg );
                }
            else
                {
                    if(result.indexOf(":")!="-1")
                        {
                        var Srnoid=result.split(":");
                        txt_RNO=document.getElementById(pageCtrlBaseStr+"txtRNO");
                        if(fnIsValidNumber(Srnoid[1])==true)
                            {
                            txt_RNO.value=Srnoid[1];
                            hid_sr=document.getElementById(pageCtrlBaseStr+"hidsr");
                            hid_sr.value =  Srnoid[0];
                            lblMsg.innerHTML ="<b>New  Stock Request :"+ Srnoid[1]+ " </b>  Successfully Saved."
                            fnclear();
                            fnAddctrlSetting();
                            }
                        else
                            {
                            divadd.style.display ="table-cell";
                            lblMsg.innerText=result;
                            }    
                        }
                   else
                        {
                        divadd.style.display ="table-cell";
                        lblMsg.innerText=result;
                        }
                        
                }
            
            }
            
            function fnUpdate(result)
        {
                
                var lblMsg=document.getElementById("lblmsg");
                var divamod=document.getElementById("divmod");
                var lblAlertMsg=document.getElementById("lblAlertMsg");
                 if(lblAlertMsg!=null)
                 lblAlertMsg.innerHTML="";
                if(result==-1 ||  result==-100)
                    {
                    //divamod.style.display="table-cell";
                    fnDisErr("Stock Request",result, "Updation", "Updated" ,lblMsg );
                    fnusrctrl_moddelBlock();
                    }
               else
                    {
                     if(result=="1")
                        {
                         fnDisErr("Stock Request", result, "Updation", "Updated",lblMsg  );
                         fnctrlSetting();
                        }
                     else
                        {
                        divamod.style.display="table-cell";
                        lblMsg.innerText=result;
                        }   
                    }     
            } 
            
            
            function fnDelete(result)
                {
                lblMsg=document.getElementById("lblmsg");
                document.getElementById("lblAlertMsg").innerText="";            
                fnDelDisErr("Stock Request", result, "Deletion", "Deleted",lblMsg);
                }    