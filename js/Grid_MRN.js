// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
  
  var cboMachine;
  var txtSerialNo;
  var txtJobNo;
  var txtComplaint;
  var lblMsg;
  var txt_ChangeIndex;
  var btnitem;
  var txtSparesEmate;
  var txtServiceEmate;
  var txtTAmt;
  var txtRemarks;
  var usrlistMachineId;
  var cboMachineid;
  var txtComplaintid;
  var txtJobID;
  var txtSpares_Complaint;
 
 function fnGetGridElements()
         {
            cboMachine=document.getElementById(Gridctrlstr+"usrlistMachineId_txtsearch");
            usrlistMachineId=document.getElementById(Gridctrlstr+"usrlistMachineId_id");
            cboMachineid=document.getElementById(Gridctrlstr+"dd_MachineId_Id");
            txtSerialNo=document.getElementById(Gridctrlstr+"txt_Serialno");
            txtJobNo=document.getElementById(Gridctrlstr+"txt_Jobno");
            txtJobID=document.getElementById(Gridctrlstr+"txt_JobID");
            txtComplaint=document.getElementById(Gridctrlstr+"txt_ComplaintId_txtsearch");
            txtComplaintid=document.getElementById(Gridctrlstr+"txt_ComplaintId_id");
            txtSparesEmate=document.getElementById(Gridctrlstr+"txt_Spares_Estimate");
            txtServiceEmate=document.getElementById(Gridctrlstr+"txt_Service_Estimate");
            txtTAmt=document.getElementById(Gridctrlstr+"txt_TotalAmt");
            txtRemarks=document.getElementById(Gridctrlstr+"txt_Remarks");
            btnitem=document.getElementById(Gridctrlstr+"btn_Item");
            txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
            txtSpares_Complaint=document.getElementById(Gridctrlstr+"txt_Spares_Complaint");
            
                  
          }
          
 
         function fnGridValidate()
            {
         
                     var strerrmsg="";
                     fnGetGridElements();
                     fnGridBtnCtrl(false, ctrlstr);
                     if(cboMachine.value=="" )
                        strerrmsg+="Machine \n";
                        
                     if(cboMachine.value!="" )   
                       if(usrlistMachineId.value=="" )   
                        strerrmsg+="Machine \n";
                        
                       
                        
                     if(trimAll(txtSerialNo.value)=="")
                        strerrmsg+="Serial No \n";
                        
                     if(trimAll(txtComplaint.value)=="")
                        strerrmsg+="Complaint \n";
                                               
                     if(trimAll(txtComplaint.value)!="")
                     if(trimAll(txtComplaintid.value)=="")
                        strerrmsg+="Complaint \n";
                        
                        
                        
//                     if(trimAll(txtSparesEmate.value)=="") 
//                       strerrmsg+="Spares Estimate \n";
//                       
//                       if(trimAll(txtSparesEmate.value)!="") 
//                       if(parseFloat(txtSparesEmate.value)==0) 
//                       strerrmsg+="Spares Estimate must be > zero\n";     
//                       
//                      
//                     
//                     if(trimAll(txtServiceEmate.value)=="") 
//                       strerrmsg+="Service Estimate \n";
//                       
//                       
//                       if(trimAll(txtServiceEmate.value)!="") 
//                       if(parseFloat(txtServiceEmate.value)==0) 
//                       strerrmsg+="Service Estimate must be > zero\n";    
                       
                       
                       
                      if(trimAll(txtJobNo.value)=="")  
                       txtJobNo.value="0";
 
                     if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstr);
                            return false;
                        }
                     else
                        fnTruncateDecimal(txtSparesEmate);
                        fnTruncateDecimal(txtServiceEmate);
                        fnTruncateDecimal(txtTAmt);
                        return true;
            }
        
        
         function fnChange(flag)
        {
            var strerrmsg="";
            fnGetGridElements();
           
           if(flag=="1")
            {
                if(trimAll(txtSparesEmate.value)=="") 
                        txtSparesEmate.value=0;  
                        
                if(trimAll(txtServiceEmate.value)=="") 
                    txtServiceEmate.value=0;  
                         
//                 if(parseFloat(txtSparesEmate.value)==0) 
//                    strerrmsg+="Spares Estimate must be > zero\n";                        
                       if(fnIsValidNumber(txtTAmt.value)==false)
                     txtTAmt.value="";
             }    
           
           if(flag=="2")
           {   
                 if(trimAll(txtSparesEmate.value)=="") 
                        txtSparesEmate.value=0; 
                        
                 if(trimAll(txtServiceEmate.value)=="") 
                    txtServiceEmate.value=0;  
                    
//                 if(parseFloat(txtServiceEmate.value)==0) 
//                    strerrmsg+="Service Estimate must be > zero\n"; 
                       if(fnIsValidNumber(txtTAmt.value)==false)
                     txtTAmt.value="";
            }        
                
                if(strerrmsg!="")
                    {
                        txtTAmt.value=parseFloat(txtSparesEmate.value)+parseFloat(txtServiceEmate.value);
                        alert("Enter Valid Data for.\n" +strerrmsg);
                           if(fnIsValidNumber(txtTAmt.value)==false)
                          txtTAmt.value="";
                        return false;
                    }
                if(strerrmsg=="")
                    {
                        txtTAmt.value=parseFloat(txtSparesEmate.value)+parseFloat(txtServiceEmate.value);
                     if(fnIsValidNumber(txtTAmt.value)==false)
                     txtTAmt.value="";
                     
                    
                      if(parseFloat(txtSparesEmate.value)>=0)
                     txtSparesEmate.value=custRound(txtSparesEmate.value,RatePrecision);
                     
             
                      if(parseFloat(txtServiceEmate.value)>=0)
                     txtServiceEmate.value=custRound(txtServiceEmate.value,RatePrecision);
                     
                     
                     if(parseFloat(txtTAmt.value)>=0)
                     txtTAmt.value=custRound(txtTAmt.value,RatePrecision);
                     return true;
                     fnreplacezero(txtSparesEmate);
                     fnreplacezero(txtServiceEmate);
                     fnreplacezero(txtTAmt);
                     
                    }
               

        }
        
            
            function fnSelectItem(selIndex)
         {
                
                    fnGetGridElements();
                    txt_ChangeIndex.value=selIndex;
                    if(selIndex==1)
                        {
                         if(cboMachine.value=="-1")
                            {  
                                alert("Select Machine");
                                return false;
                            }
                         }
                    cboMachineid.value = document.getElementById(Gridctrlstr+"usrlistMachineId_id").value;
                    //var Scomplaint =document.getElementById(Gridctrlstr + "txt_Spares_Complaint").value
                    //var ComplaintId = document.getElementById(Gridctrlstr + "txt_ComplaintId_id").value;
                //Scomplaint = ComplaintId;
                    document.getElementById(Gridctrlstr + "txt_Spares_Complaint").value = document.getElementById(Gridctrlstr + "txt_ComplaintId_id").value;
               }

      
      function fnvalidatepartnumber()
      {
       fnElements();
       fnGetGridElements();        
         
                                 
     var strerrmsg = "";
    
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
      
       if (strerrmsg != "")
      {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        return false;
    }
    else
    {       
         return true;
   
    }
      
      }
      
      
        function fnvalidatecomp()
        {
          
          
          
        }
          
          
          
          
          function fnOpenPopUp()
         {
            fnElements();
            
            fnGetGridElements();
            fnAssignComplaints();
            var strerrmsg="";
            
            if(trimAll(cboMachine.value)=="")
                strerrmsg+="Machines\n";    
                
            if(trimAll(cboMachine.value)!="")
            if(trimAll(usrlistMachineId.value)=="")
                strerrmsg+="Machines \n";    
                
             if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            else
            {
            var pnlComplaint=document.getElementById(pageCtrlBaseStr+"pnlComplaint");
            pnlComplaint.style.display="table-cell";
            
            var hidjobidpop=document.getElementById(pageCtrlBaseStr+"hidjobid");
            hidjobidpop.value=txtJobID.value;
            
//              if(txtComplaintid!=null)
//                {
//                 hid_complaintid.value=txtComplaintid.value;
//                }
//            
            if(txtJobID.value=="0")
            hid_jobcomid.value="0";
            else
            hid_jobcomid.value="1";
             postBackHiddenField(ctrlBasestr+'hidComppopup');
//            cboChapterHead.value=txt_CHAPHEAD.value;
//            if(cboChapterHead.value!="-1")
//                fnchpdetFill();
            }
        }