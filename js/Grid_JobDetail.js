// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
  
 
  var txtJobComplaintID;
  var lblMsg;
  var txt_ChangeIndex;
  var cboComplaintid;
  var usrComplaintid;
  var usrComplaint;

 function fnGetGridElements()
 {
            usrComplaint = document.getElementById(Gridctrlstr + "usrctrlComplaint_txtsearch");
            usrComplaintid=document.getElementById(Gridctrlstr+"usrctrlComplaint_id");
            cboComplaintid=document.getElementById(Gridctrlstr+"dd_Complaint_Id");
            txtJobComplaintID=document.getElementById(Gridctrlstr+"txt_JobComplaintID");
            txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
                  
          }
          
 
         function fnGridValidate()
            {
         
                     var strerrmsg="";
                     fnGetGridElements();
                     fnGridBtnCtrl(false, ctrlstr);
                     if(usrComplaint.value=="" )
                        strerrmsg+="Complaint \n";
                        
                       if(usrComplaint.value!="") 
                       if(usrComplaintid.value=="") 
                       strerrmsg+="Complaint \n";
                        
//                     if(trimAll(txtSerialNo.value)=="")
//                        strerrmsg+="SerialNo \n";
//                                               
//                     if(trimAll(txtComplaint.value)=="") 
//                        strerrmsg+="Complaint \n";
//                        
//                     if(trimAll(txtSparesEmate.value)=="") 
//                        txtSparesEmate.value=0;  
//                     
//                     if(parseFloat(txtSparesEmate.value)==0) 
//                        strerrmsg+="Spares Estimate must be greater than zero\n";                        
//                     
//                     if(trimAll(txtServiceEmate.value)=="") 
//                        txtServiceEmate.value=0;  
//                        
//                     if(parseFloat(txtServiceEmate.value)==0) 
//                        strerrmsg+="Service Estimate must be greater than zero\n"; 

                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstr);
                            return false;
                        }
                    else
                        return true;
            }
        
        
    function fnChange(flag)
        {
            var strerrmsg="";
            fnGetGridElements();
           
//           if(flag=="1")
//            {
//                if(trimAll(txtSparesEmate.value)=="") 
//                        txtSparesEmate.value=0;  
//                     
//                 if(parseFloat(txtSparesEmate.value)==0) 
//                    strerrmsg+="Spares Estimate must be greater than zero\n";                        
//             }    
//           
//           if(flag=="2")
//           {   
//                 if(trimAll(txtServiceEmate.value)=="") 
//                    txtServiceEmate.value=0;  
//                    
//                 if(parseFloat(txtServiceEmate.value)==0) 
//                    strerrmsg+="Service Estimate must be greater than zero\n"; 
//            }        
                
                if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        return false;
                    }
//                if(strerrmsg=="")
//                    {
//                        txtTAmt.value=parseFloat(txtSparesEmate.value)+parseFloat(txtServiceEmate.value);
//                        return true;
//                    }

        }
        
            
               
                 
            function fnSelectItem(selIndex)
                {
                    
                    fnGetGridElements();
                    txt_ChangeIndex.value=selIndex;
                    
                     if(selIndex==1)
                        {
                         if(usrComplaint.value=="")
                            {  
                                alert("Select Complaint");
                                return false;
                            }
                    
                         }
                    cboComplaintid.value = document.getElementById(Gridctrlstr+"usrctrlComplaint_id").value;     
                 //   postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
                   
                }

      
      
      function fnclearCtrl()
      {
      fnGetGridElements();
      usrComplaint.value="";
      
      }