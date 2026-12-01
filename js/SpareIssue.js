// JScript File

 var strService="SpareIssuesService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          
 
  var txt_VNO;
  var txt_Date;
  var hid_Date;
  var cbo_StockPoint;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var gv_ID;
  var hid_year;
  var btnitem;
  var txt_JobNo;
  var txt_Reference;
  var cbo_IssuedBy;
  var cbo_ReceivedBy;
  var txtRemarks;
  var hid_spiss;
  var txt_JobNoid;
  var txtjobid;
  var ModeF="";
  var btn_item;
  var hid_jobno;
  var txt_JobNoid;
  var hid_Date;
 

function fnOpenPopUp()
{
    fnElements();
            txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
            if(trimAll(txt_Date.value)=="")
            {
                alert("Enter Valid StockInward Date");
                return false;
            }
          
            window.open("../Search/GN_SpareIssueItem.aspx?DtNm=SessSpareIss&DetailFieldNm=SessSpareIssID&chkRQ=0&ModIndex=1&Dt=" + txt_Date.value + "&GUID=" + hidSessionId.value);
     }
     
     
    function fnservice()
           {    
                return strService;
           }
            function fnElements()
                {    
                txt_VNO = document.getElementById(pageCtrlBaseStr + "txtVNo");
                    txt_Date=document.getElementById(pageCtrlBaseStr+"txtreqdt");
                    hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
                    hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");
                    cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
                    txt_JobNo=document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch");
                    txt_JobNoid=document.getElementById(pageCtrlBaseStr+"txtJobNo_id");
                    txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
                    cbo_IssuedBy=document.getElementById(pageCtrlBaseStr+"cboIssuedBy");
                    cbo_ReceivedBy=document.getElementById(pageCtrlBaseStr+"cboReceivedBy");
                    txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
                    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                    btnitem=document.getElementById(PageGridCtrl+"btn_item");
                    txtjobid=document.getElementById(pageCtrlBaseStr+"txt_jobid");
                    btn_item=document.getElementById(PageGridCtrl+"btn_item");
                    hid_jobno=document.getElementById(pageCtrlBaseStr+"hidjobno");
                    hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
            
                    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
                    
            
                 
                }
          function fnvalidate()
       
           { 
              var strerrmsg="";
                  if(fnRestrictSplChars()==false)
                  return false;
                  fnElements();
                    if(trimAll(txt_Date.value)=="") 
                        strerrmsg+="Date\n"; 
                        
                      if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                    if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                    strerrmsg+="Spare Issue Date should be <= to Current Date\n";
                    else
                    {
                    var strErrdt=fnChkFinDate(txt_Date.value,"Spare Issue");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }

   
                        
                    if(trimAll(cbo_StockPoint.value)=="-1") 
                        strerrmsg+="Stock Point\n";
                    if(trimAll(cbo_IssuedBy.value)=="-1") 
                       strerrmsg+="Issued By Name\n";
                        
                    if(trimAll(cbo_ReceivedBy.value)=="-1") 
                      strerrmsg+="Received By Name\n";
                    if(trimAll(txt_JobNo.value)=="") 
                      strerrmsg+="Job No\n"; 
                
                     if(trimAll(txt_JobNo.value)!="") 
                     if(trimAll(txt_JobNoid.value)=="") 
                      strerrmsg+="Select Valid Job No\n"; 

                      
                     if(cbo_IssuedBy.value!="-1" && cbo_ReceivedBy.value!="-1")
                    if(cbo_IssuedBy.value==cbo_ReceivedBy.value)
                    strerrmsg+="Choose Different Executive Name\n";
                      
                       
                        
 
                    if(gv_ID.rows.length<=1 || gv_ID==null )
                       strerrmsg+="Item Details \n";
                   
                    var tr= txt_Remarks.value.length
                    if(tr>1000) 
                     strerrmsg+="Remarks length with in 1000 Characters";
 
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
                          if(updateChecking()==true)
                         { 
                                ModeFlag=true;
                                ModeF=1;
                                strparam = fnconcat("SparesIssueID" , OleDbTypeBigInt,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("Issued_ExecutiveID" , OleDbTypeInteger , cbo_IssuedBy.value,1);
                                strparam += fnconcat("Received_ExecutiveID" , OleDbTypeInteger,cbo_ReceivedBy.value,1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
//                                alert(txtjobid.value);
                                strparam += fnconcat("JobID" , OleDbTypeInteger ,txtjobid.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"totalqty",1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger ,"EID",0);
                                return strparam + "^" + hidSessionId.value;
                               break;
                           }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                              
                        case "update":
                        
                       if(updateChecking()==true)
                            {
                                ModeFlag=true;
                                 ModeF=1;
                                strparam = fnconcat("SparesIssueID" , OleDbTypeBigInt  ,hid_spiss.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("Issued_ExecutiveID" , OleDbTypeInteger , cbo_IssuedBy.value,1);
                                strparam += fnconcat("Received_ExecutiveID" , OleDbTypeInteger,cbo_ReceivedBy.value,1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
                                strparam += fnconcat("JobID" , OleDbTypeInteger ,txtjobid.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"totalqty",1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger,"EID",0);
                        
                                return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;
                               break;
                             }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                         
                        case "delete":
                              ModeFlag=true;
                               ModeF=1;
                              strparam = fnconcat("SparesIssueID" , OleDbTypeInteger  ,hid_spiss.value,0);
                              return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;
                               break;
                              
                        case "Search":
                                return "../Search/Search2005.aspx?tgnm=sr_SpareIssues";
                               break;
                        case "Report":
                            window.open("../Reports/RP_SparesIssuesReg.aspx");
                              break;
                          case "print":
                              window.open("../Reports/RP_SparesIssues.aspx?ID=" + hid_spiss.value);
                              break;
                            
                      case "clear":
                          return hidSessionId.value;
                          break;
                      }
        
            }
            
           function updateChecking()
            {
              fnGetGridElements();
              if(trimAll(txtItem.value)=="")
              return true;
              else
              return false;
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
            if(result== -1  ||  result==-100)
            {
                divadd.style.display ="table-cell";
                if(result!="-1")
                fnDisErr("Spare Issue Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Spare Issue Details:",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var spissnoid= result.split(":");
                    if(fnIsValidNumber(spissnoid[1])==true)
                    {
                        txt_VNO = document.getElementById(pageCtrlBaseStr + "txtVNo");
                        txt_VNO.value = spissnoid[1];
                        hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");
                        hid_spiss.value =  spissnoid[0];
                        lblMsg.innerHTML ="<b>New  Spare Issue Details :"+ spissnoid[1]+ " </b>  Successfully Saved."
                        var hid_popup=document.getElementById(ctrlBasestr+"HidPopUp");
                            if(hid_popup.value>"0")
                            {
                                self.close();
                                window.opener.fnrefresh();
                            }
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
                fnDisErr("Spare Issue Details", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Spare Issue Details", result, "Updation", "Updated",lblMsg  );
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
                 fnDelDisErr("Spare Issue Details", result, "Deletion", "Deleted",lblMsg  );

          }

        
//         function fnclear()
//           {    
//      
//                   fnElements();
//                   
//                     GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
//                 GridBtnAdd.style.display="none";
//                 GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
//                 GridBtnClear.style.display="none";
//                 btnitem.style.display="none";
//                 
//                 if (gv_ID!=null) 
//                   {         
//                  for(i=0;i<gv_ID.rows.length;i++)
//                   {
//                   gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
//                   gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
//                    }
//                      gv_ID.disabled=true;
//                   }
//                   fnAddctrlSetting();
//                   fnusctrl_Clear();
//                   
//                   if(ModeFlag==false) 
//                   {
//                    txt_VNO.value="";
//                   txt_Date.value="";
//                   hid_year.value="";
//                   txt_Reference.value="";
//                   cbo_StockPoint.value="-1";
//                   txt_Remarks.value="";
//                   txt_JobNo.value="";
//                   cbo_IssuedBy.value="-1";
//                   cbo_ReceivedBy.value="-1";
//                   hid_spiss.value="";
//                   ModeFlag=true;
//                    gv_ID.disabled=false;
//                    var divaadd=document.getElementById("divadd");
//                   divadd.style.display ="table-cell";
//                   }
//                   
//               
//                 
//            
//                  
//             }



  function fnclear()
           {    
      
      
                   fnElements();
                   lblMsg=document.getElementById(pageCtrlBaseStr+"lblmsg");

                    if(ModeFlag==true) 
                    {
                    document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").disabled=true;
                    document.getElementById(pageCtrlBaseStr+"txtJobNo_lstitems").disabled=true;
                    div_jobno=document.getElementById(pageCtrlBaseStr+"divjobno");
                    div_jobno.style.display ="none";
                    cbo_StockPoint.disabled=true;
                    }

                      if(ModeF=="")
                        {
                          lblMsg.style.display ="none";
                          txt_VNO.value="";
                          hid_spiss.value="0";
                          txt_JobNo=document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch");
                          txt_JobNoid=document.getElementById(pageCtrlBaseStr+"txtJobNo_id");
                          document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").disabled=false;
                          document.getElementById(pageCtrlBaseStr+"txtJobNo_id").disabled=false;
                          document.getElementById(pageCtrlBaseStr+"txtJobNo_lstitems").disabled=false;
                          txt_JobNo.value="";
                          txt_JobNoid.value="";
                          div_jobno=document.getElementById(pageCtrlBaseStr+"divjobno");
                          div_jobno.style.display ="table-cell";
                          txt_Date.value=hid_Date.value;
                        //  hid_year.value="";
                          txt_Reference.value="";
                        //  cbo_StockPoint.value="-1";
                          txt_Remarks.value="";
                          txt_JobNo.value="";
                          cbo_IssuedBy.value="-1";
                          cbo_ReceivedBy.value="-1";
                          hid_spiss.value="";
                          cbo_StockPoint.disabled=false;
                          postBackHiddenField(ctrlBasestr+"hidSessclr");
                         
                            return;
                
                        }
                    
                  ModeF="";
                    
                    if(ModeFlag==false) 
                        {
             
                   txt_Date.value="";
                 //  hid_year.value="";
                   txt_Date.value=hid_Date.value;
                   txt_Reference.value="";
                //   cbo_StockPoint.value="-1";
                   txt_Remarks.value="";
                   txt_JobNo.value="";
                   cbo_IssuedBy.value="-1";
                   cbo_ReceivedBy.value="-1";
                   hid_spiss.value="";
                   document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").disabled=false;
                   document.getElementById(pageCtrlBaseStr+"txtJobNo_id").disabled=false;
                   document.getElementById(pageCtrlBaseStr+"txtJobNo_lstitems").disabled=false;
                   div_jobno=document.getElementById(pageCtrlBaseStr+"divjobno");
                   div_jobno.style.display ="table-cell";
                   var divaadd=document.getElementById("divadd");
                   divadd.style.display ="table-cell";
                   txt_VNO.value="";
                   cbo_StockPoint.disabled=false;
                   postBackHiddenField(ctrlBasestr+"hidSessclr");
                    
                     //  ModeFlag=true;
                  //  window.location.href="../service/TN_Spares_Issues.aspx"; 
                        }
//                    GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
//                    GridBtnAdd.style.display="none";
//                    GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
//                    GridBtnClear.style.display="none";
              
                 var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                    
                   if(btn_item!=null) 
                    btn_item.style.display="none";
                    
                    for(i=0;i<gv_ID.rows.length;i++)
                    {
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                    
                    gv_ID.disabled=true;
                    fnusctrl_Clear();
                  var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
                  si_mode="0";
               
                    if( ModeF!=1)
                    {
                     //  fnAddctrlSetting();
                   
                  
                    }
                      
                    
                }

   
                
   
                 
         
            
                 
                 
                
                
                
                      
              function fn_ChkJobNo()
                    {
                      fnElements();
                      hid_jobno.value="";
                      hid_jobno.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").value;
                      txt_JobNoid.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_id").value;
                      postBackHiddenField(pageCtrlBaseStr+"HidJob_chk");
                      return true;
                    }
                       
                       
                    function fnJobNopopup()
                     {
                  
                    //Shanthi 16-Jan-2009
//                    var strerrmsg="";
//                    cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
//                    if(trimAll(cbo_StockPoint.value)=="-1")
//                    strerrmsg+="StockPoint\n";
//                       
//                       
//                      if(strerrmsg!="")
//                        {
//                            alert("Enter Valid Data for.\n" +strerrmsg);
//                            return false;
//                        }
//                    else
//                    {   
                     window.open("../Search/GN_SpareIssueJobSearch.aspx?dtnm=SessSpareIss&tgnm=sr_SpareIssueJob&pkfieldnm=IA05__JobID");
                     }
             //     }
                  
                  
                  
                  function fnJobSearch(jobid)
                  {
                   var txtjobid=document.getElementById(pageCtrlBaseStr+"txt_jobid");
                  txtjobid.value=jobid;
                      fnElements();
                      hid_jobno.value="";
                      hid_jobno.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").value;
                      txt_JobNoid.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_id").value;
                  postBackHiddenField(pageCtrlBaseStr+"HidJob_chkpop");
                  return true;
                
                    
                  }