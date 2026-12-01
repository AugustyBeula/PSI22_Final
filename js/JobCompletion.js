
var strService="JobCompletionService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlStrlc=masterctrl +"_" + contentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL" +"_";     
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;

var gv_ID;
var gvtotal;
var JobStatus;
var txtCompleteDate;
var JobDate;
var cboIncharge;
var chkJobInspected;
var txtInspected;
var cboInchargeIns;
var hidpb;
var hidamount;
var gv_ID2;
var cboInchargeid;
var cboInchargeInsid;
var btn_CanclCompletion;
var chkresult=true;
var strresultUpdate;
var hid_totamount;
var divInsdt;
var hid_date;
var txtStartDate;
var txtStartTime;
var txtCompleteTime;
var gnstrDiffTime;
 
var secondsPerMinute = 60;
var minutesPerHour = 60;

function fnJobStatusChanged()
{
   
    fnElements();
    JobStatus = document.getElementById(pageCtrlBaseStr + "JobStatus");
    if(txtCompleteDate.value=="")
        txtCompleteDate.value=hid_date.value;
    if (JobStatus.value == "1")
    {
        
         //shanthi To display alert msg Job Completion =0 
        hid_totamount = document.getElementById(pageCtrlBaseStr + "hidtotamount");
         if(hid_totamount.value=="0")
         {
            // chkresult = confirm("Total Amount = 0, are you sure to set the job as Completed.");
       //  if(chkresult==true)
          //    {
          //      strresultUpdate=chkresult;
            //    return chkresult;
         //       }
          //      else
            //    {
            //    strresultUpdate=chkresult;
              //  return false;
           //     }
      
    //         JobStatus.value ="2";
    //         return false;
         }
                
          //shanthi To display alert msg Job Completion =0 
         postBackHiddenField(pageCtrlBaseStr+"hidjobcompleted");
    }
    else if (JobStatus.value == "2")
    {
              
        gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
        if(gv_ID!=null)
        {
            if (gv_ID.rows.length>1)
            {
                alert("“Job cannot be set as cancelled. If need to be cancelled raise spares return for all the utilized qty”")
                JobStatus.value ="1";
                postBackHiddenField(pageCtrlBaseStr+"hidjobcompleted"); //shan
                return false;
            }
        }
        txtInspected.value="";
        chkJobInspected.checked = false;
        divInsdt.style.display="none";
        postBackHiddenField(pageCtrlBaseStr+"hidjobcancelled");
    }
    else
    {
        fnedgrids(0);
        txtCompleteDate.value="";
        txtStartDate.value="";
        txtStartTime.value="";
        txtCompleteTime.value="";
        txtInspected.value="";
        chkJobInspected.checked = false;
        divInsdt.style.display="none";

        postBackHiddenField(pageCtrlBaseStr+"hidjobselect");
           
    }
    
    if(chkJobInspected.checked==true)
    {
        divInsdt.style.display="table-cell";
    }
    else
    {
        divInsdt.style.display="none";
        txtInspected.value="";
        cboInchargeIns.value="";
        cboInchargeInsid.value="";
    }
    
}
 
function fnGridClear()
{
    fnElements();
    cboIncharge.value="";
    cboInchargeIns.value="";
    txtCompleteDate.value="";
    txtInspected.value="";
    chkJobInspected.checked=false;
    cboIncharge.disabled=true;
    cboInchargeIns.disabled=true;
    txtCompleteDate.disabled=true;
    txtInspected.disabled=true;
    chkJobInspected.disabled=true;
    txtStartDate.value="";
    txtStartTime.value="";
    txtCompleteTime.value="";

//    GridBtnAdd=document.getElementById( pageCtrlStrlc + "GridView_btnAdd");
//    GridBtnAdd.style.display="none";

    postBackHiddenField(pageCtrlBaseStr+"hidcancelcompletion");
 
}
  
 
function fnClick(linkIndex)
{
    hid_id=document.getElementById(pageCtrlBaseStr+"hidpb");

    if(linkIndex=="1")
        window.location.href="../Service/TN_Job_Card.aspx?id=" + hid_id.value;
    if(linkIndex=="2")
        window.location.href="../Service/TN_Spares_Details.aspx?id="  + hid_id.value;
    if(linkIndex=="3")
        window.location.href="../Service/TN_Job_Completion.aspx?id=" + hid_id.value;
}
 
function fnedgrids(flag)
{

    fnElements();
    JobStatus =document.getElementById(pageCtrlBaseStr+"JobStatus");

    if (flag== "1")
    {

        if (gv_ID!= null)
        {
            for(i=0;i<gv_ID.rows.length;i++)
            {
                gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="table-cell";
                gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="table-cell";
            }
            gv_ID.disabled=false;
        }

        if (gv_ID2!= null)
        {
            for(i=0;i<gv_ID2.rows.length;i++)
            {
                gv_ID2.rows[i].cells[gv_ID2.rows[i].cells.length-1].style.display="table-cell";
                gv_ID2.rows[i].cells[gv_ID2.rows[i].cells.length-2].style.display="table-cell";
            }
            gv_ID2.disabled=false;
        }

//                GridBtnAdd =document.getElementById( pageCtrlStrlc + "GridView_btnAdd");
//                 GridBtnAdd.style.display="table-cell";
        
//        GridBtnClear=document.getElementById( pageCtrlStrlc + "btnClear");
//        GridBtnClear.style.display="table-cell";

//                 GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
//                 GridBtnAdd.style.display="table-cell";
        GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
        GridBtnClear.style.display="table-cell";


        if(gvtotal!=null)
        gvtotal.disabled = false;
//                     JobStatus.disabled=false;
//                     cboIncharge.disabled=false;
//                     cboInchargeIns.disabled=false;

    }

    else
    {

    if (gv_ID!= null)
    {
        for(i=0;i<gv_ID.rows.length;i++)
        {
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
        }
        gv_ID.disabled=true;
    }

    if (gv_ID2!= null)
    {
        for(i=0;i<gv_ID2.rows.length;i++)
        {
            gv_ID2.rows[i].cells[gv_ID2.rows[i].cells.length-1].style.display="none";
            gv_ID2.rows[i].cells[gv_ID2.rows[i].cells.length-2].style.display="none";
        }
        gv_ID2.disabled=true;
    }

//                 GridBtnAdd =document.getElementById( pageCtrlStrlc + "GridView_btnAdd");
//                 GridBtnAdd.style.display="none";
//    GridBtnClear=document.getElementById( pageCtrlStrlc + "btnClear");
//    GridBtnClear.style.display="none";

//                  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
//                  GridBtnAdd.style.display="none";
//    GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
//    GridBtnClear.style.display="none";



    if(gvtotal!=null)
        gvtotal.disabled = true
        
        if (JobStatus.value == "-1")
        {
        txtCompleteDate.value="";
        txtStartDate.value="";
        txtStartTime.value="";
        txtCompleteTime.value="";
        txtInspected.value="";
        chkJobInspected.checked = false;
        divInsdt.style.display="none";

        postBackHiddenField(pageCtrlBaseStr+"hidjobselect");
        }

    // JobStatus.disabled=true;
    //cboIncharge.disabled=true;
    //cboInchargeIns.disabled=true;          
    }

}
  
function fnservice()
{    
    return strService;
}

function fnElements()
{    
    
    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    gv_ID2=document.getElementById(pageCtrlStrlc+"GV_IdeaGrid");

    JobStatus = document.getElementById(pageCtrlBaseStr + "JobStatus");
    gvtotal = document.getElementById(pageCtrlBaseStr + "gvtotal");
    txtCompleteDate = document.getElementById(pageCtrlBaseStr + "txtCompleteDate");
    txtCompleteTime = document.getElementById(pageCtrlBaseStr + "txtCompleteTime");
    txtStartDate = document.getElementById(pageCtrlBaseStr + "txtStartDate");
    txtStartTime = document.getElementById(pageCtrlBaseStr + "txtStartTime");
    JobDate = document.getElementById(pageCtrlBaseStr + "JobDate");
    cboIncharge = document.getElementById(pageCtrlBaseStr + "cboIncharge_txtsearch");
    cboInchargeid = document.getElementById(pageCtrlBaseStr + "cboIncharge_id");
    chkJobInspected = document.getElementById(pageCtrlBaseStr + "chkJobInspected");
    txtInspected = document.getElementById(pageCtrlBaseStr + "txtInspected");
    cboInchargeIns = document.getElementById(pageCtrlBaseStr + "cboInchargeIns_txtsearch");
    cboInchargeInsid = document.getElementById(pageCtrlBaseStr + "cboInchargeIns_id");
    hidpb = document.getElementById(pageCtrlBaseStr + "hidpb");
    hidamount = document.getElementById(pageCtrlBaseStr + "hidamount");
    hid_totamount = document.getElementById(pageCtrlBaseStr + "hidtotamount");
    divInsdt = document.getElementById(pageCtrlBaseStr + "divInsdt");
    hid_date = document.getElementById(pageCtrlBaseStr + "hiddate");
    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");

}
              
        
                
function fnvalidate()
{ 
 
    var strerrmsg="";
    strmessage = "";
    strerrmsg ="";
    fnElements();
              
    if (gv_ID.rows.length>1 && JobStatus.value == "2")
    {
        gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
        if(gv_ID!=null)
        {
            if (gv_ID.rows.length>1)
            {
                alert("“Job cannot be set as cancelled. If need to be cancelled raise spares return for all the utilized qty”")
                JobStatus.value ="1";
                postBackHiddenField(pageCtrlBaseStr+"hidjobcompleted");
                return false;
            }
        }
    }
    
    if ((hid_totamount.value=="0" || hid_totamount.value=="") && JobStatus.value == "2")
    {
        if(trimAll(txtCompleteDate.value)!="" && trimAll(JobDate.value)!="" ) 
            if(fnCompareDt(JobDate.value,txtCompleteDate.value)==1)
                strerrmsg+="Job cancelled Date should be >= Job Created Date (" + JobDate.value + ")\n";
    }



//                        {
//                            chkresult = confirm("Total Amount > 0, are you sure to set the job as Cancelled.")                            
//                           if(chkresult==true)
//                            {
//                                return chkresult;
//                                }
//                                else
//                                {
//                                 alert("The Details Not Updated");
//                                 JobStatus.value = "-1";
//                                 JobStatus.enabled=true;
//                                 postBackHiddenField(pageCtrlBaseStr+"hidjobselect");
//                                return false;
//                            }   
//                        }
             
    if(hid_totamount.value="0.00")
        hid_totamount.value="0";
             
    if (gv_ID!=null && gv_ID2!=null)          
    if ((gv_ID.rows.length<=1) &&  (gv_ID2.rows.length<=1))
        if ((hid_totamount.value=="0" || hid_totamount.value=="") && JobStatus.value == "1")
        {
            chkresult = confirm("Total Amount = 0, are you sure to set the job as Completed.");
            if(chkresult==true)
            {
                             
                if(trimAll(hid_date.value)!="" && trimAll(txtStartDate.value)!="" ) 
                    if(fnCompareDt(txtStartDate.value,hid_date.value)==1)
                    strerrmsg+="Job Start Date should be <= to Current Date\n";

                if(trimAll(hid_date.value)!="" && trimAll(txtCompleteDate.value)!="" ) 
                    if(fnCompareDt(txtCompleteDate.value,hid_date.value)==1)
                        strerrmsg+="Job End Date should be <= to Current Date\n";

                if(trimAll(txtStartDate.value)!="" && trimAll(JobDate.value)!="" ) 
                    if(fnCompareDt(JobDate.value,txtStartDate.value)==1)
                        strerrmsg+="Job Start Date should be >= Job Created Date (" + JobDate.value + ")\n";
                        
                if(trimAll(txtCompleteDate.value)!="" && trimAll(JobDate.value)!="" ) 
                    if(fnCompareDt(JobDate.value,txtCompleteDate.value)==1)
                        strerrmsg+="Job End Date should be >= Job Created Date (" + JobDate.value + ")\n";
                                       
                          
                var regularExp =/^\d{2}(\:)\d{2}$/

                        
                if(JobStatus.value=="1")
                {
                    if(trimAll(txtStartDate.value)=="")
                        strerrmsg+="Job Start Date\n";

                    if(trimAll(txtStartTime.value)=="")
                        strerrmsg+="Job Start Time\n";

                    if(trimAll(txtStartTime.value)!="")
                        if(!document.getElementById(pageCtrlBaseStr+"txtStartTime").value.match(regularExp))
                            strerrmsg+="Start Time(HH:MM)\n";

                    if(trimAll(txtCompleteDate.value)=="")
                        strerrmsg+="Job End Date\n";

                    if(trimAll(txtCompleteTime.value)=="" )
                        strerrmsg+="End Time\n";
                        
                    if(txtCompleteTime.value!="" )
                        if(!document.getElementById(pageCtrlBaseStr+"txtCompleteTime").value.match(regularExp))
                            strerrmsg+="End Time(HH:MM)\n";

//                            if (chkJobInspected.checked==false)
//                            {
//                                strerrmsg +="Job has to be inspected!\n";      
//                            }
                            
                            //Nathan
                    if(trimAll(txtStartDate.value)!="" && trimAll(txtCompleteDate.value)!="")
                        if(txtStartDate.value==txtCompleteDate.value)
                        {
                            if(trimAll(txtStartTime.value)!="" && trimAll(txtCompleteTime.value)!="")
                            {
                                var time1 = HMStoSec1(txtStartTime.value+":00")
                                var time2 = HMStoSec1(txtCompleteTime.value+":00")
                                var diff = time2 - time1;
                                if(parseFloat(diff)<=0)
                                    strerrmsg+=" End Time should be Greater then Start Time \n";
//                                        var strDiff = (convertSecondsToHHMMSS(diff));

//                                        if((parseFloat(getRemainingSeconds(strDiff)))<=0)
                                    
                            }
                        }
                }

                if(JobStatus.value=="-1")
                    strerrmsg+="JobStatus\n";
                                       
                if(cboInchargeid.value=="-1" || cboInchargeid.value=="")
                    strerrmsg+="Technician \n";
                        
                if (chkJobInspected.checked==true)
                {
        
                    if(trimAll(txtInspected.value)=="")
                        strerrmsg+="Job Inspected Date";
                
                    if(trimAll(hid_date.value)!="" && trimAll(txtInspected.value)!="" ) 
                        if(fnCompareDt(txtInspected.value,hid_date.value)==1)
                            strerrmsg+="Job Inspected Date should be <= to Current Date\n";
                    
                    if(trimAll(txtInspected.value)!="" && trimAll(txtCompleteDate.value)!="" ) 
                        if(fnCompareDt(txtCompleteDate.value,txtInspected.value)==1)
                            strerrmsg+="Job Inspected Date should be >= Job Completed Date\n";
                       
                    if(cboInchargeInsid.value=="-1" || cboInchargeInsid.value=="")
                    {
                        strerrmsg+="Incharge";
                    }
                       
                }
                else
                {
                    if(JobStatus.value=="1")
                        strerrmsg +="Job has to be inspected!\n";
                 
                    if(trimAll(hid_date.value)!="" && trimAll(txtStartDate.value)!="" ) 
                        if(fnCompareDt(txtStartDate.value,hid_date.value)==1)
                            strerrmsg+="Job Start Date should be <= to Current Date\n";
                    
                    if(trimAll(hid_date.value)!="" && trimAll(txtCompleteDate.value)!="" ) 
                        if(fnCompareDt(txtCompleteDate.value,hid_date.value)==1)
                            strerrmsg+="Job Completed Date should be <= to Current Date\n";

                    if(trimAll(txtStartDate.value)!="" && trimAll(JobDate.value)!="" ) 
                        if(fnCompareDt(JobDate.value,txtStartDate.value)==1)
                            strerrmsg+="Job Start Date should be >= Job Created Date (" + JobDate.value + ")\n";

                    if(trimAll(txtCompleteDate.value)!="" && trimAll(JobDate.value)!="" ) 
                        if(fnCompareDt(JobDate.value,txtCompleteDate.value)==1)
                            strerrmsg+="Job Completed Date should be >= Job Created Date (" + JobDate.value + ")\n";
                            
                    if(trimAll(txtCompleteDate.value)!="" && trimAll(txtStartDate.value)!="" ) 
                        if(fnCompareDt(txtStartDate.value,txtCompleteDate.value)==1)
                            strerrmsg+="Job Completed Date should be >= Job Start Date (" + txtStartDate.value + ")\n";
                            
                    var regularExp =/^\d{2}(\:)\d{2}$/
                        
                    if(JobStatus.value=="1")
                    {
                        if(trimAll(txtStartDate.value)=="")
                            strerrmsg+="Job Start Date\n";

                        if(trimAll(txtStartTime.value)=="")
                            strerrmsg+="Job Start Time\n";

                        if(trimAll(txtStartTime.value)!="")
                            if(!document.getElementById(pageCtrlBaseStr+"txtStartTime").value.match(regularExp))
                                strerrmsg+="Start Time(HH:MM)\n";

                        if(trimAll(txtCompleteDate.value)=="")
                            strerrmsg+="Job End Date\n";

                        if(trimAll(txtCompleteTime.value)=="" )
                            strerrmsg+="End Time\n";
                            
                        if(txtCompleteTime.value!="" )
                            if(!document.getElementById(pageCtrlBaseStr+"txtCompleteTime").value.match(regularExp))
                                strerrmsg+="End Time(HH:MM)\n";

//                            if (chkJobInspected.checked==false)
//                            {
//                                strerrmsg +="Job has to be inspected!\n";      
//                            }
                            
                            //Nathan
                        if(trimAll(txtStartDate.value)!="" && trimAll(txtCompleteDate.value)!="")
                            if(txtStartDate.value==txtCompleteDate.value)
                            {
                                if(trimAll(txtStartTime.value)!="" && trimAll(txtCompleteTime.value)!="")
                                {
                                    var time1 = HMStoSec1(txtStartTime.value+":00")
                                    var time2 = HMStoSec1(txtCompleteTime.value+":00")
                                    var diff = time2 - time1;
                                    if(parseFloat(diff)<=0)
                                        strerrmsg+=" End Time should be Greater then Start Time \n";
//                                        var strDiff = (convertSecondsToHHMMSS(diff));
//                                        if((parseFloat(getRemainingSeconds(strDiff)))<=0)
                                }
                            }
                    }

                    if(JobStatus.value=="-1")
                        strerrmsg+="JobStatus\n";
//////                        if(cboIncharge.value=="-1" || cboIncharge.value=="")
//////                        strerrmsg+="Technician \n";
                        
                                             
                    if (chkJobInspected.checked==true)
                    {
                    
                        if(trimAll(txtInspected.value)=="")
                            strerrmsg+="Job Inspected Date";
                    
                        if(trimAll(hid_date.value)!="" && trimAll(txtInspected.value)!="" ) 
                            if(fnCompareDt(txtInspected.value,hid_date.value)==1)
                                strerrmsg+="Job Inspected Date should be <= to Current Date\n";
                        
                        if(trimAll(txtInspected.value)!="" && trimAll(txtCompleteDate.value)!="" ) 
                            if(fnCompareDt(txtCompleteDate.value,txtInspected.value)==1)
                                strerrmsg+="Job Inspected Date should be >= Job Completed Date\n";
                           
                        if(cboInchargeInsid.value=="-1" || cboInchargeInsid.value=="")
                        {
                            strerrmsg+="Incharge";
                        }
                    }
                }
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                    return chkresult;
            }
            else
            {
               alert("The Details Not Updated");
               return false;
            }   
        }
             
    if(gv_ID!=null)
    {
        if (gv_ID.rows.length<=1)
        hidamount.value=0;
    }
        
    if(trimAll(hid_date.value)!="" && trimAll(txtStartDate.value)!="" ) 
        if(fnCompareDt(txtStartDate.value,hid_date.value)==1)
            strerrmsg+="Job Start Date should be <= to Current Date\n";
        
    if(trimAll(hid_date.value)!="" && trimAll(txtCompleteDate.value)!="" ) 
        if(fnCompareDt(txtCompleteDate.value,hid_date.value)==1)
            strerrmsg+="Job Completed Date should be <= to Current Date\n";

    if(trimAll(txtStartDate.value)!="" && trimAll(JobDate.value)!="" ) 
        if(fnCompareDt(JobDate.value,txtStartDate.value)==1)
            strerrmsg+="Job Start Date should be >= Job Created Date (" + JobDate.value + ")\n";

    if(trimAll(txtCompleteDate.value)!="" && trimAll(JobDate.value)!="" ) 
        if(fnCompareDt(JobDate.value,txtCompleteDate.value)==1)
            strerrmsg+="Job Completed Date should be >= Job Created Date (" + JobDate.value + ")\n";
            
    if(trimAll(txtCompleteDate.value)!="" && trimAll(txtStartDate.value)!="" ) 
        if(fnCompareDt(txtStartDate.value,txtCompleteDate.value)==1)
            strerrmsg+="Job Completed Date should be >= Job Start Date (" + txtStartDate.value + ")\n";
                
    var regularExp =/^\d{2}(\:)\d{2}$/

                        
    if(JobStatus.value=="1")
    {
        if(trimAll(txtStartDate.value)=="")
            strerrmsg+="Job Start Date\n";

        if(trimAll(txtStartTime.value)=="")
            strerrmsg+="Job Start Time\n";

        if(trimAll(txtStartTime.value)!="")
            if(!document.getElementById(pageCtrlBaseStr+"txtStartTime").value.match(regularExp))
                strerrmsg+="Start Time(HH:MM)\n";

        if(trimAll(txtCompleteDate.value)=="")
            strerrmsg+="Job End Date\n";

        if(trimAll(txtCompleteTime.value)=="" )
            strerrmsg+="End Time\n";
        if(txtCompleteTime.value!="" )
            if(!document.getElementById(pageCtrlBaseStr+"txtCompleteTime").value.match(regularExp))
                strerrmsg+="End Time(HH:MM)\n";

        if (chkJobInspected.checked==false)
        {
            strerrmsg +="Job has to be inspected!\n";      
        }
        
        //Nathan
        if(trimAll(txtStartDate.value)!="" && trimAll(txtCompleteDate.value)!="")
            if(txtStartDate.value==txtCompleteDate.value)
            {
                if(trimAll(txtStartTime.value)!="" && trimAll(txtCompleteTime.value)!="")
                {
                    var time1 = HMStoSec1(txtStartTime.value+":00")
                    var time2 = HMStoSec1(txtCompleteTime.value+":00")
                    var diff = time2 - time1;
                    if(parseFloat(diff)<=0)
                        strerrmsg+=" End Time should be Greater then Start Time \n";
//                                        var strDiff = (convertSecondsToHHMMSS(diff));

//                                        if((parseFloat(getRemainingSeconds(strDiff)))<=0)
                        
                }
            }
    }

    if(JobStatus.value=="-1")
        strerrmsg+="JobStatus\n";
    
    if(cboInchargeid.value=="-1" || cboInchargeid.value=="")
        strerrmsg+="Technician \n";
    
    if (chkJobInspected.checked==true)
    {
    
        if(trimAll(txtInspected.value)=="")
            strerrmsg+="Job Inspected Date";
    
        if(trimAll(hid_date.value)!="" && trimAll(txtInspected.value)!="" ) 
            if(fnCompareDt(txtInspected.value,hid_date.value)==1)
                strerrmsg+="Job Inspected Date should be <= to Current Date\n";
        
        if(trimAll(txtInspected.value)!="" && trimAll(txtCompleteDate.value)!="" ) 
            if(fnCompareDt(txtCompleteDate.value,txtInspected.value)==1)
               strerrmsg+="Job Inspected Date should be >= Job Completed Date\n";
           
        if(cboInchargeInsid.value=="-1" || cboInchargeInsid.value=="")
        {
            strerrmsg+="Incharge";
        }
    }
                        
                                        
//                    if(strerrmsg!="")
//                                {
//                                    alert("Enter Valid Data for.\n" +strerrmsg);
//                                    return false;
//                                }
//                                else
//                                    return chkresult;
//                             }
//                               else
//                               {
//                               alert("The Details Not Updated");
//                               return false;
//                            }   
    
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



    fnElements();


    var strparam="";

    switch(methodType)
    {
        case "insert":
            ModeFlag=true;
            return strparam + "^" + hidSessionId.value;
            break;


        case "update":
            ModeFlag=true;
            //var timesec= today.getHours()+":"+today.getMinutes()+":"+today.getSeconds();
            if (chkresult==true)
            {
                strparam = fnconcat("JobID" , OleDbTypeBigInt  ,hidpb.value,1);
                if (parseFloat(hidamount.value)!=0)
                {
                    strparam += fnconcat("Deliverable" , OleDbTypeInteger  ,1,1);
                }
                else
                {
                    strparam += fnconcat("Deliverable" , OleDbTypeInteger  ,0,1);
                }
                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                
                if(trimAll(txtCompleteTime.value)=="")
                    strparam += fnconcat("CompletedOn" , OleDbTypeDate  ,txtCompleteDate.value,1);
                else
                    strparam += fnconcat("CompletedOn" , OleDbTypeDate  ,txtCompleteDate.value+" "+txtCompleteTime.value+":00",1);
                    
                strparam += fnconcat("Completed_ExecutiveID" , OleDbTypeInteger  ,cboInchargeid.value,1);

                if (chkJobInspected.checked==true)
                {
                    strparam += fnconcat("InspectedOn" , OleDbTypeDBDate  ,txtInspected.value,1);
                    strparam += fnconcat("Inspected_ExecutiveID" , OleDbTypeInteger  ,cboInchargeInsid.value,1);
                }
                else
                {
                    strparam += fnconcat("InspectedOn" , OleDbTypeDBDate  ,"",1);
                    strparam += fnconcat("Inspected_ExecutiveID" , OleDbTypeInteger  ,"",1);
                }
                                    
                strparam += fnconcat("TotalServiceAmount" , OleDbTypeCurrency ,"totseramt" ,1); 
                strparam += fnconcat("TotalSparesAmount" , OleDbTypeCurrency ,"totspramt" ,1); 
                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt" ,1); 
                strparam += fnconcat("JobStatus" , OleDbTypeInteger  ,JobStatus.value,1);
                if(trimAll(txtStartDate.value)=="")
                    strparam += fnconcat("StartedOn" , OleDbTypeDBDate  ,"",0);
                else
                    strparam += fnconcat("StartedOn" , OleDbTypeDate  ,txtStartDate.value+" "+txtStartTime.value+":00",0);

                return strparam + "^" + JobStatus.value + "^" + hidSessionId.value;
                break;    
            }
    //                            else
    //                             {
    //                               return false;
    //                              break;
    //                             }  


        case "delete":
            ModeFlag=true;
            fnGridClear();
            strparam = fnconcat("JobID" , OleDbTypeBigInt  ,hidpb.value,1);
            strparam += fnconcat("TotalServiceAmount" , OleDbTypeCurrency ,"totseramt" ,0); 
            return strparam + "^" + hidSessionId.value;
            break;

        case "Search":                                                                 
            return "../Search/Search2005.aspx?tgnm=sr_invoice";
            break;

        case "Report":
        //      window.open("../Reports/RP_PurchaseReceipt.aspx");
            break;

        case "print":
            window.open("../Reports/RP_SalesInvoice.aspx?SaleID="+hidpb.value);
            break;

        case "clear":
            return hidSessionId.value;
            break;
        }

}
            
//          
//            function fnjostatus()
//            {
//                JobStatus=document.getElementById(pageCtrlBaseStr+"JobStatus");
//                var strParam="";
//                strParam =fnconcat("Jobstatus" , OleDbTypeInteger  ,JobStatus.value,0);
//                fnCallWS("JobCompletionService",strParam,"fn_ChkCanCompData","fn_RetChkCanCompData")
//            } 
//            
//            function fn_RetChkCanCompData(result)
//            {
//                if(result!="undefined")
//                {
//                    if(result!="")
//                    {
//                        chkresult = confirm("Total Amount = 0, are you sure to set the job as Completed.");
//                        if(chkresult==true)
//                        {
//                         strresultUpdate=chkresult;
//                        return chkresult;
//                        }
//                        else
//                        {
//                        strresultUpdate=chkresult;
//                        return false;
//                        }
//                    }
//                }
//                else
//                {
//                   strresultUpdate=chkresult;
//                    return false;
//                }
//            } 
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
    if(result== -1  ||  result==-100)
    {
        divadd.style.display ="table-cell";
        if(result!="-1")
        fnDisErr("Sales Invoice : "+result, 1, "Insertion", "Inserted" ,lblMsg );
        else
        fnDisErr("Sales Invoice ",result, "Insertion", "Inserted" ,lblMsg );
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var dcid = new Array();
            dcid= result.split(":");                            
            txt_VNO=document.getElementById(pageCtrlBaseStr+"txtVNO");   
            if(fnIsValidNumber(dcid[1])==true)
            {
                txt_VNO.value = dcid[1]
                hiddc=document.getElementById(pageCtrlBaseStr+"hidpb");
                hiddc.value =  dcid[0];
                lblMsg.innerHTML ="<b>New  Sales Invoice :"+ dcid[1]+ " </b>  Successfully Saved."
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
        fnDisErr("Job Completion", result, "Updation", "Updated",lblMsg);
        fnusrctrl_moddelBlock();
    }
    else
    {
        if(result=="1")
        {
            fnDisErr("Job Completion", result, "Updation", "Updated",lblMsg);
            fnctrlSetting();
        }
        else
        {
            divamod.style.display="table-cell";
            lblMsg.innerText=result;
            if(lblMsg.innerText=="False") //shan
            lblMsg.innerText="The Information Not Updated"; //shan
        }
    }
    if(result=="1")
    {
        if (JobStatus.value == "1")
        {
            btn_CanclCompletion =document.getElementById(pageCtrlBaseStr+"btnCanclCompletion");
            btn_CanclCompletion.disabled=false;
            JobStatus=document.getElementById(pageCtrlBaseStr+"JobStatus");
            JobStatus.disabled=true;
            var ctrlBasestr=masterctrl +"_" + contentholder+"_" + "AMDVC_";
            var divamod=document.getElementById(ctrlBasestr + "btnMod");
            divamod.disabled=true;
        }
        if (JobStatus.value == "2")
        {
            btn_CanclCompletion =document.getElementById(pageCtrlBaseStr+"btnCanclCompletion");
            btn_CanclCompletion.disabled=false;
            JobStatus=document.getElementById(pageCtrlBaseStr+"JobStatus");
            JobStatus.disabled=true;
            var ctrlBasestr=masterctrl +"_" + contentholder+"_" + "AMDVC_";
            var divamod=document.getElementById(ctrlBasestr + "btnMod");
            divamod.disabled=true;
        }
    }
}
          
function fnDelete(result)
{
    var lblMsg=document.getElementById("lblMsg");
    if(!isNaN(result))
    fnDelDisErr("Job Completion", result, "Cancellation", "Cancelled",lblMsg);
    else
    fnDelErr("Job Completion",lblMsg);
}
        
function fnclear()
{    
    fnElements();
    //                  var divamod=document.getElementById("divmod");
    //                  divamod.style.display="none";

    if  (ModeFlag==false)
    {
    //window.location.href="../General/GN_CustomerSearch.aspx?pathflag=4";  
    }

    if (gv_ID!= null)
    {
        for(i=0;i<gv_ID.rows.length;i++)
        {
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
        }
        gv_ID.disabled=true;
    }

    if (gv_ID2!= null)
    {
        for(i=0;i<gv_ID2.rows.length;i++)
        {
            gv_ID2.rows[i].cells[gv_ID2.rows[i].cells.length-1].style.display="none";
            gv_ID2.rows[i].cells[gv_ID2.rows[i].cells.length-2].style.display="none";
        }
            gv_ID2.disabled=true;
    }

//    GridBtnAdd =document.getElementById( pageCtrlStrlc + "GridView_btnAdd");
//    GridBtnAdd.style.display="none";
//    GridBtnClear=document.getElementById( pageCtrlStrlc + "btnClear");
//    GridBtnClear.style.display="none";

//    GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
//    GridBtnAdd.style.display="none";
//    GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
//    GridBtnClear.style.display="none";

    if(gvtotal!=null)
        gvtotal.disabled = true
    //JobStatus.disabled=true;
    cboIncharge.disabled=true;
    cboInchargeIns.disabled=true;
   
}
  
function fn_ChkInspec()
{
    
    fnElements();
    txtInspected.value=hid_date.value;
    postBackHiddenField(pageCtrlBaseStr + "hidchkins");

    if (gv_ID!= null)
    {
        for(i=0;i<gv_ID.rows.length;i++)
        {
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
        }
        gv_ID.disabled=true;
    }

    if (gv_ID2!= null)
    {
        for(i=0;i<gv_ID2.rows.length;i++)
        {
            gv_ID2.rows[i].cells[gv_ID2.rows[i].cells.length-1].style.display="none";
            gv_ID2.rows[i].cells[gv_ID2.rows[i].cells.length-2].style.display="none";
        }
        gv_ID2.disabled=true;
    }

//    GridBtnAdd =document.getElementById( pageCtrlStrlc + "GridView_btnAdd");
//    GridBtnAdd.style.display="none";
//    GridBtnClear=document.getElementById( pageCtrlStrlc + "btnClear");
//    GridBtnClear.style.display="none";

    //                 GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
    //                 GridBtnAdd.style.display="none";
//    GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
//    GridBtnClear.style.display="none";

    if(gvtotal!=null)
        gvtotal.disabled = true

    if(chkJobInspected.checked==true)
    {
        divInsdt.style.display="table-cell";
    }
    else
    {
        divInsdt.style.display="none";
        txtInspected.value="";
    }
}

function HMStoSec1(T)
{
    var A = T.split(/\D+/) ;
    return (A[0]*60 + +A[1])*60 + +A[2]
}

function convertSecondsToHHMMSS(intSecondsToConvert)
{
    var hours = convertHours(intSecondsToConvert);
    var minutes = getRemainingMinutes(intSecondsToConvert);
    minutes = (minutes == 60) ? "00" : minutes;
    var seconds = getRemainingSeconds(intSecondsToConvert);
    return hours+":"+minutes;
}

function convertHours(intSeconds) 
{
    var minutes = convertMinutes(intSeconds);
    var hours = Math.floor(minutes/minutesPerHour);
    return hours;
}
function convertMinutes(intSeconds) 
{
    return Math.floor(intSeconds/secondsPerMinute);
}
function getRemainingSeconds(intTotalSeconds) 
{
    return (intTotalSeconds%secondsPerMinute);
}
function getRemainingMinutes(intSeconds) 
{
    var intTotalMinutes = convertMinutes(intSeconds);
    return (intTotalMinutes%minutesPerHour);
}

function fnChageDate()
{
//    fnElements();
//    r = confirm("Data Entered will be cleared. Do you want to continue?")
//    if(r==true)
//    {
//        JobStatus.value="-1";
//        fnJobStatusChanged();
//    }
//    else
//    {
//        //Calendar.setup({singleClick:false});
//        //Calendar.prototype.callCloseHandler({onClose:true});
//        window.calendar = "none";
//    }
}