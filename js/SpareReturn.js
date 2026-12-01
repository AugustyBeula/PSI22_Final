// JScript File

// JScript File

 var strService="SpareReturnService";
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
  
  var txt_JobNo;
  var txt_Reference;
  var cbo_ReturnedBy;
  var cbo_ReceivedBy;
  var txtRemarks;
  var hid_sprtn;
  var txtjobid;
  var hid_StockPoint;
  var btn_item;
  var ModeF="";
  var hid_Date;
  var txt_JobNoid;
 var hid_jobid;
 var hid_jobno;



 
      function fnJobNopopup()
                  {
                  
                     window.open("../Search/GN_SpareReturnJobSearch.aspx?dtnm=SessSpareRtn&tgnm=sr_SpareReturnJob&pkfieldnm=IA05__JobID");
                  
                  }
                  
                  function fnJobSearch(jobid)
                  {
                   var hid_jobid=document.getElementById(pageCtrlBaseStr+"hidjobid");
                   hid_jobid.value=jobid;
                   fnElements();
                   hid_jobno.value="";
                   hid_jobno.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").value;
                   txt_JobNoid.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_id").value;
                //  alert("test"+jobid);
                //  alert(txtjobid.value);
                  postBackHiddenField(pageCtrlBaseStr+"HidJob_chkpop");
                  return true;
                
                    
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
                    //hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");
                    cbo_ReceivedBy=document.getElementById(pageCtrlBaseStr+"cboReceivedBy");
                    cbo_ReturnedBy=document.getElementById(pageCtrlBaseStr+"cboReturnedBy");
                    
                    cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
                    txt_JobNo=document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch");
                    txt_JobNoid=document.getElementById(pageCtrlBaseStr+"txtJobNo_id");
                    txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
                    txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
                    
                    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
              
                 
                   hid_sprtn=document.getElementById(pageCtrlBaseStr+"hidsprtn");
                   hid_jobid=document.getElementById(pageCtrlBaseStr+"hidjobid");
                   hid_StockPoint=document.getElementById(pageCtrlBaseStr+"hidStockPoint");
                   btn_item=document.getElementById(PageGridCtrl+"btn_item");
                   hid_jobno=document.getElementById(pageCtrlBaseStr+"hidjobno");
                   hid_Date = document.getElementById(pageCtrlBaseStr + "hidDate");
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
                    strerrmsg+="Spare Return Date should be <= to Current Date\n";
                    else
                    {
                    var strErrdt=fnChkFinDate(txt_Date.value,"Spare Return");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }
   
                        
                        
                    if(trimAll(cbo_StockPoint.value)=="-1") 
                        strerrmsg+="Stock Point\n";
                    if(trimAll(cbo_ReceivedBy.value)=="-1") 
                       strerrmsg+="Received By Name\n";
                        
                    if(trimAll(cbo_ReturnedBy.value)=="-1") 
                      strerrmsg+="Returned By Name\n";
                    if(trimAll(txt_JobNo.value)=="") 
                      strerrmsg+="Job No\n"; 
                      
                         
                     if(trimAll(txt_JobNo.value)!="") 
                     if(trimAll(txt_JobNoid.value)=="") 
                      strerrmsg+="Select Valid Job No\n"; 
 
                  
                      
               if(cbo_ReturnedBy.value!="-1" && cbo_ReceivedBy.value!="-1")
                if(cbo_ReturnedBy.value==cbo_ReceivedBy.value)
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
//                 alert("hi");
                             
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                                 if(updateChecking()==true)
                                { 
                                ModeFlag=true;
                                ModeF=1;
                                strparam = fnconcat("SparesReturnID" , OleDbTypeBigInt,0,1);
                           
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                        
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                       
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                       
                                strparam += fnconcat("Returned_ExecutiveID" , OleDbTypeInteger , cbo_ReturnedBy.value,1);
                       
                                strparam += fnconcat("Received_ExecutiveID" , OleDbTypeInteger,cbo_ReceivedBy.value,1);
                       
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
                              
                                strparam += fnconcat("JobID" , OleDbTypeInteger ,hid_jobid.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"totalqty",1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                            //    strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                          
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
                                strparam = fnconcat("SparesReturnID" , OleDbTypeBigInt  ,hid_sprtn.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("Returned_ExecutiveID" , OleDbTypeInteger , cbo_ReturnedBy.value,1);
                                strparam += fnconcat("Received_ExecutiveID" , OleDbTypeInteger,cbo_ReceivedBy.value,1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
                                strparam += fnconcat("JobID" , OleDbTypeInteger ,hid_jobid.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"totalqty",1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                            //    strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger,"EID",0);
                        
                                return strparam + "#" + hid_StockPoint.value + "#" + txt_VNO.value + "^" + hidSessionId.value;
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
                              strparam = fnconcat("SparesReturnID" , OleDbTypeBigInt  ,hid_sprtn.value,0);
                              return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;
                               break;
                              
                        case "Search":
                                return "../Search/Search2005.aspx?tgnm=sr_SpareReturn";
                               break;
                        case "Report":
                             window.open("../Reports/RP_SparesReturnsReg.aspx");
                              break;
                        case "print":
                            window.open("../Reports/RP_SparesReturn.aspx?ID=" + hid_sprtn.value);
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
                fnDisErr("Spare Return Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Spare Return Details:",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var sprtnnoid= result.split(":");
                    if(fnIsValidNumber(sprtnnoid[1])==true)
                    {
                        txt_VNO = document.getElementById(pageCtrlBaseStr + "txtVNo");
                        txt_VNO.value = sprtnnoid[1];
                        hid_sprtn=document.getElementById(pageCtrlBaseStr+"hidsprtn");
                        hid_sprtn.value =  sprtnnoid[0];
                        lblMsg.innerHTML ="<b>New  Spare Return Details :"+ sprtnnoid[1]+ " </b>  Successfully Saved."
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
            fnDisErr("Spare Return Details", result, "Updation", "Updated",lblMsg  );
            fnusrctrl_moddelBlock();
            }
            else
            {
            if(result=="1")
            {
            fnDisErr("Spare Return Details", result, "Updation", "Updated",lblMsg  );
            fnctrlSetting();
            }
            else
            {
            if(result.indexOf(",")!="-1")  //Stock Success - Item Deletion Checking 
            {
            var arRetData = new Array();
            arRetData= result.split(",");
            if(arRetData[0]=VOUCHERRELOAD)
            lblMsg.innerText=arRetData[1];
            fnclear();
            fnAddctrlSetting();
            return;
            }
            else
            {
            divamod.style.display="table-cell";
            lblMsg.innerText=result;
            }
            }
            }
        }

        function fnDelete(result)
          {
                 lblMsg=document.getElementById("lblmsg");
                 fnDelDisErr("Spare Return Details", result, "Deletion", "Deleted",lblMsg  );

          }

        
//         function fnclear()
//           {    
//      
//                   fnElements();
//                   if(ModeFlag==false) 
//                   {
//                    txt_VNO.value="";
//                   txt_Date.value="";
//                   hid_year.value="";
//                   txt_Reference.value="";
//                   cbo_StockPoint.value="";
//                   txt_Remarks.value="";
//                   txt_JobNo.value="";
//                   cbo_ReturnedBy.value="-1";
//                   cbo_ReceivedBy.value="-1";
//                   hid_sprtn.value="";
//  
//                   ModeFlag=true;
//                  // window.location.href="../General/GN_SupplierSearch.aspx?pathflag=1";  
//                   }
//                 GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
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
//                    fnusctrl_Clear();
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
                            txt_VNO.value="";
                            hid_sprtn.value="0";
                            txt_Date.value=hid_Date.value;
                            lblMsg.style.display ="none";
                            document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").disabled=false;
                            document.getElementById(pageCtrlBaseStr+"txtJobNo_id").disabled=false;
                            document.getElementById(pageCtrlBaseStr+"txtJobNo_lstitems").disabled=false;
                            div_jobno=document.getElementById(pageCtrlBaseStr+"divjobno");
                            div_jobno.style.display ="table-cell";
                        //    cbo_StockPoint.value="-1";
                            cbo_ReceivedBy.value="-1";
                            cbo_ReturnedBy.value="-1";
                            txt_Remarks.value="";
                            txt_JobNo.value="";
                            cbo_StockPoint.disabled=false;
                            postBackHiddenField(ctrlBasestr+"hidSessclr");
                        }
                    
                    ModeF="";
                    if(ModeFlag==false) 
                        {
                 //  hid_year.value="";
                   txt_Reference.value="";
                   txt_Date.value=hid_Date.value;
                //   cbo_StockPoint.value="";
                   txt_Remarks.value="";
                   txt_JobNo.value="";
                   cbo_StockPoint.value="-1";
                   cbo_ReceivedBy.value="-1";
                   cbo_ReturnedBy.value="-1";
                   hid_sprtn.value="";
                   document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").disabled=false;
                   document.getElementById(pageCtrlBaseStr+"txtJobNo_id").disabled=false;      
                   document.getElementById(pageCtrlBaseStr+"txtJobNo_lstitems").disabled=false;      
                   div_jobno=document.getElementById(pageCtrlBaseStr+"divjobno");
                   div_jobno.style.display ="table-cell";
                   txt_VNO.value="";
                   cbo_StockPoint.disabled=false;
                   postBackHiddenField(ctrlBasestr+"hidSessclr");
               //    ModeFlag=true;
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
                 
                 
                 
                  ///  btn_item.style.display="none";
                    
                    
                    
                    for(i=0;i<gv_ID.rows.length;i++)
                    {
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                    
                    gv_ID.disabled=true;
                    fnusctrl_Clear();
//                    var divaadd=document.getElementById("divadd");
//                   divadd.style.display ="table-cell";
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
                
                
                
                   function fnFormatGrid()
            {
               
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
                var gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if(gv_ID!=null)
                {
                if(trimAll(hid_GridFormat.value)!="")
                {
                var strData =hid_GridFormat.value  
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                }
                }
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
 
                fnload(1);
            }
            
                       