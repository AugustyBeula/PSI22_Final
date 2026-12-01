//// JScript File
  var strService="JobDService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;

        var hid_id;
        var hid_cid;
        var hid_year;
        var hid_date;
        var hid_mid;
//        var txt_JobID;              
        
        var txt_JobNo;
        var txt_Date;
        var txt_Reference;
        var cbo_Assessor;
        var cbo_PrevJob;
        var txt_Customer;
        var txt_SerialNo;
        var txt_MRNNO;
        var txt_MRNDate;
        var opt_New;
        var opt_Rework;
        var txt_Machine;
        var txt_Spares;
        var txt_Service;
        var txt_Total;
        var txt_DueDate;
        var txt_Security;
        var txt_InPassNo;
        var txt_Remarks;
        var gv_ID;
        var dd_ComplaintId;
        var divdt_DUE;
        var divdt_MRN;
         

     function fnservice()
            {    
                return strService;
            }
        function fnElements()
            {    
                txt_JobNo=document.getElementById(pageCtrlBaseStr+"txtJobNo");
                txt_Date=document.getElementById(pageCtrlBaseStr+"txtdate");
                txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
                cbo_Assessor=document.getElementById(pageCtrlBaseStr+"cboAssessor");
                cbo_PrevJob=document.getElementById(pageCtrlBaseStr+"cboPrevJob");
                txt_Customer=document.getElementById(pageCtrlBaseStr+"txtCustomer");
                txt_SerialNo=document.getElementById(pageCtrlBaseStr+"txtSerialNo");
                txt_MRNNO=document.getElementById(pageCtrlBaseStr+"txtMRNNO");
                txt_MRNDate=document.getElementById(pageCtrlBaseStr+"txtMRNDate");
                opt_New=document.getElementById(pageCtrlBaseStr+"optNew");
                opt_Rework=document.getElementById(pageCtrlBaseStr+"optRework");
                txt_Machine=document.getElementById(pageCtrlBaseStr+"txtMachine");
                txt_Spares=document.getElementById(pageCtrlBaseStr+"txtSpares");
                txt_Service=document.getElementById(pageCtrlBaseStr+"txtService");
                txt_Total=document.getElementById(pageCtrlBaseStr+"txtTotal");
                txt_DueDate=document.getElementById(pageCtrlBaseStr+"txtDueDate");
                txt_Security=document.getElementById(pageCtrlBaseStr+"txtSecurity");
                txt_InPassNo=document.getElementById(pageCtrlBaseStr+"txtInPassNo");
                txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
               // dd_ComplaintId=document.getElementById(ctrlstrgrid+"dd_ComplaintId");

                
                hid_id=document.getElementById(pageCtrlBaseStr+"hidid");
                hid_cid=document.getElementById(pageCtrlBaseStr+"hidcid");
                hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
                hid_Date=document.getElementById(pageCtrlBaseStr+"hiddate");
                hid_mid=document.getElementById(pageCtrlBaseStr+"hidmid");
                divdt_DUE=document.getElementById(pageCtrlBaseStr+"divdtDUE");
                divdt_MRN=document.getElementById(pageCtrlBaseStr+"divdtMRN");
            //                txt_JobID=document.getElementById(ctrlstrgrid+"txt_JobID");
                hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
            }

        function fnReworkpost()
            {
                
                postBackHiddenField(pageCtrlBaseStr+"Hid_Rework");
            }        
        function fnspsrtot()
            {
                fnElements()
                if(trimAll(txt_Spares.value)=="")
                    txt_Spares.value="0";
                
                if(trimAll(txt_Service.value)=="")
                    txt_Service.value="0";
                        
                txt_Total.value=parseFloat(txt_Spares.value) +parseFloat(txt_Service.value);
                
            }
        function fnvalidate()

            { 
               
                var strerrmsg="";
                if(fnRestrictSplChars()==false)
                return false;
                fnElements();
           
                
                if(trimAll(txt_Date.value)=="") 
                    strerrmsg+="Date \n";
                    
                if(trimAll(txt_DueDate.value)=="") 
                    strerrmsg+="DueDate \n";
                    
                if(trimAll(txt_Customer.value)=="") 
                    strerrmsg+="Customer \n";
                           
                if(cbo_Assessor.value=="-1") 
                    strerrmsg+="Assessor \n";
                    
                if(trimAll(txt_MRNDate.value)=="")
                    strerrmsg+="MRNDate \n";

                if(trimAll(txt_Machine.value)=="")
                    strerrmsg+="Machine \n";

                if(trimAll(txt_SerialNo.value)=="")
                    strerrmsg+="SerialNo \n";
                    
                if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                        strerrmsg+="Job Detail Date should be Less than or Equal to Current Date\n";
                else
                   {
                    var strErrdt=fnChkFinDate(txt_Date.value,"Job Detail");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }
 
                        
                        

                if(trimAll(txt_MRNDate.value)!="" && trimAll(txt_Date.value)!="" ) 
                if(fnCompareDt(txt_MRNDate.value,txt_Date.value)==1)
                        strerrmsg+="MRN Date should be Less than or Equal to Job Date\n";
                 else
                   {
                    var strErrdt=fnChkFinDate(txt_Date.value,"MRN Date");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }
                        
                        
                        

                if(trimAll(txt_DueDate.value)!="" && trimAll(txt_Date.value)!="" ) 
                if(fnCompareDt(txt_Date.value,txt_DueDate.value)==1)
                        strerrmsg+="Due Date should be Greater than or Equal to Job Date\n";


                if(gv_ID.rows.length<=1 || gv_ID==null )
                    strerrmsg+="Complaints\n";

                if(trimAll(txt_Spares.value)=="")
                    txt_Spares.value="0";
                
                if(trimAll(txt_Service.value)=="")
                    txt_Service.value="0";
                    
                var tc= txt_Remarks.value.length
                if(trimAll(txt_Remarks.value)!="")
                    if(tc>1000) 
                        strerrmsg+="Remarks length with in 1000 Characters\n";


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
                             
                                ModeFlag=true;
//                                strparam = fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
//                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
//                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
//                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
//                                strparam += fnconcat("CustomerID" , OleDbTypeInteger , hid_cid.value,1);
//                                strparam += fnconcat("Assessor_ExecutiveID" , OleDbTypeInteger ,cbo_Assessor.value,1);
//                                if(opt_Rework.checked==true)
//                                {
//                                strparam += fnconcat("Type" , OleDbTypeTinyInt  ,1,1);
//                                strparam += fnconcat("Previous_MachineReceiptID" , OleDbTypeInteger  , cbo_PrevJob.value,1);
//                                }
//                                else
//                                {
//                                strparam += fnconcat("Type" , OleDbTypeTinyInt  ,0,1);
//                                strparam += fnconcat("Previous_MachineReceiptID" , OleDbTypeInteger  ,"0",1);
//                                }
//                                strparam += fnconcat("TotalSparesEstimate" , OleDbTypeCurrency   ,"TSpE",1);
//                                strparam += fnconcat("TotalServiceEstimate" , OleDbTypeCurrency   ,"TSeE",1);
//                                strparam += fnconcat("TotalEstimate" ,OleDbTypeCurrency  ,"TotE",1);
//                                strparam += fnconcat("SecurityGuard" ,OleDbTypeVarChar ,txt_SecurityGuard.value,1);
//                                strparam +=fnconcat("InPassNo",OleDbTypeVarChar, txt_InPassNo.value, 1);
//                                strparam +=fnconcat("Remarks", OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value), 1);
                                                                                                                                                                     
                                return strparam + "^" + hidSessionId.value;
                               
                               break;
                         
                              
                        case "update":
                        
                                ModeFlag=true;
                                strparam = fnconcat("JobID" , OleDbTypeBigInt , hid_id.value,1);
//                                strparam = fnconcat("JobNo" , OleDbTypeBigInt , txt_JobNo.value,1);
//                                strparam += fnconcat("JobDate" , OleDbTypeDBDate  , txt_Date.value,1);
//                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
//                                strparam += fnconcat("CustomerID" , OleDbTypeVarChar  , hid_cid.value,1);      
                                strparam += fnconcat("Assessor_ExecutiveID" , OleDbTypeInteger ,cbo_Assessor.value,1);
//                                strparam += fnconcat("MRNNo" , OleDbTypeInteger ,txt_MRNNO.value,1);
//                                strparam += fnconcat("MRNDate" , OleDbTypeInteger ,txt_MRNDate.value,1);
//                                if(opt_Rework.checked==true)
//                                {
//                                strparam += fnconcat("Type" , OleDbTypeTinyInt ,1,1);
//                                strparam += fnconcat("Previous_MachineReceiptID" , OleDbTypeInteger  , cbo_PrevJob.value,1);
//                                }
//                                else
//                                {
//                                strparam += fnconcat("Type" , OleDbTypeTinyInt ,0,1);
//                                strparam += fnconcat("Previous_MachineReceiptID" , OleDbTypeInteger  ,"0",1);
//                                }
                                strparam += fnconcat("MachineID" , OleDbTypeInteger   ,hid_mid.value,1);
                                strparam += fnconcat("SerialNo" , OleDbTypeVarChar   ,txt_SerialNo.value,1);
                                strparam += fnconcat("SparesEstimate" , OleDbTypeCurrency   ,txt_Spares.value,1);
                                strparam += fnconcat("ServiceEstimate" , OleDbTypeCurrency   ,txt_Service.value ,1);
                                strparam += fnconcat("TotalEstimate" ,OleDbTypeCurrency  ,parseFloat(txt_Spares.value) +parseFloat(txt_Service.value),1);
//                              strparam += fnconcat("DueDate" ,OleDbTypeCurrency  ,txt_DueDate.value,1);
//                              strparam += fnconcat("Security" ,OleDbTypeVarChar ,txt_Security.value,1);
//                              strparam +=fnconcat("InPassNo",OleDbTypeVarChar, txt_InPassNo.value, 1);
                                strparam +=fnconcat("Remarks", OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value), 1);
                                return strparam + "^" + txt_JobNo.value + "^" + hidSessionId.value;
                               break;
                         
                        case "delete":
                              
                               ModeFlag=true;
                               strparam = fnconcat("JobID" , OleDbTypeBigInt  ,hid_id.value,0);
                               return strparam + "^" + txt_JobNo.value + "^" + hidSessionId.value;
                               break;
                              
                        case "Search":
                          
                                  return "../Search/Search2005.aspx?tgnm=sr_JobD";
                                  break;
                                  
                        case "print":
                                window.open("../Reports/RP_JobCard.aspx?JobID="+hid_id.value);
                                break;
                        case "Report":
                                  window.open("../Reports/RP_JobsDetailsReg.aspx");
                                  break;
                      case "clear":
                          return hidSessionId.value; 
                          break;
                      }
        
            }
//            
            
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
                fnDisErr("Job Card Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Job Card Details",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var jonoid= result.split(":");
                    hid_id=document.getElementById(pageCtrlBaseStr+"hidid");
                    if(fnIsValidNumber(jonoid[1])==true)
                    {
                        hid_id.value =  jonoid[0];
                        lblMsg.innerHTML ="<b>New  Job Card Details :"+ jonoid[1]+ " </b>  Successfully Saved."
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
            lblMsg=document.getElementById("lblmsg");
            var divamod=document.getElementById("divmod");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
            if(result== -1  ||  result==-100)
            {
                divamod.style.display="table-cell";
                fnDisErr("Job Card Details", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Job Card Details", result, "Updation", "Updated",lblMsg  );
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
            var lblMsg=document.getElementById("lblmsg");
            fnDelDisErr("Job Card is only Deleted for this Job. MRN for this Job exists \n If MRN is ReUpdated - Job Card will be ReCreated. \n Job Card ",result , "Deletion", "Deleted",lblMsg  );
            }  
        function fnclear()
            {    

                fnElements();
                fnGetGridElements();
                
                if(ModeFlag==false) 
                    {
                        hid_id.value="0";
                        txt_JobNo.value="";
                        //txt_Date.value=fnRetLocalDt();
                        txt_Reference.value="";
                        cbo_Assessor.value="-1";
                        cbo_PrevJob.value="-1";
                        txt_Customer.value="";
                        txt_SerialNo.value="";
                        txt_MRNNO.value="";
                        //txt_MRNDate.value=fnRetLocalDt();
                        opt_New.checked=false;
                        opt_Rework.checked=false;
                        txt_Machine.value="";
                        txt_Spares.value="";
                        txt_Service.value="";
                        txt_Total.value="";
                        //txt_DueDate.value=fnRetLocalDt();
                        txt_Security.value="";
                        txt_InPassNo.value="";
                        txt_Remarks.value="";
                        postBackHiddenField(ctrlBasestr+"hidSessclr");
                        //GridBtnAdd.style.display="none";
                        txt_MRNNO.disabled=false;
                        opt_New.disabled=false;
                        opt_Rework.disabled=false;
                        divdt_DUE.style.display="table-cell"
                        divdt_MRN.style.display="table-cell"
                   
                    }
                if(ModeFlag==true)
                    {    
                        for(i=0;i<gv_ID.rows.length;i++)
                            {
                                gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                                gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                            }
                        
                        gv_ID.disabled=true;
                        usrComplaint.disabled=true;

                        GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                        GridBtnAdd.style.display="none";
                        GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                        GridBtnClear.style.display="none";
                    }
                fnusctrl_Clear();
            }
                
        function fnFormatGrid()
            {
                fn_SetCtrlColors();
                fnload(1);
              }                
            
        function fnOpenPopUp(selindex)
            {
                fnElements();
                if(trimAll(txt_Date.value)=="")
                    {
                        alert("Enter Valid Machine Received Note Date");
                        return false;
                    }

            }     
            
                 
        function fnGeneral()
            {

            } 
            
           
function fnClick(linkIndex)
{
    hid_id=document.getElementById(pageCtrlBaseStr+"hidid");

if(linkIndex=="1")
window.location.href="../Service/TN_Job_Card.aspx?id=" + hid_id.value;
if(linkIndex=="2")
window.location.href="../Service/TN_Spares_Details.aspx?id="  + hid_id.value;
if(linkIndex=="3")
window.location.href="../Service/TN_Job_Completion.aspx?id=" + hid_id.value;
}