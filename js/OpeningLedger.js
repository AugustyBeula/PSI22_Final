// JScript File
//AMDVC_
  var strService="OpeningLedgerService";
  var masterctrl="IdeatecTransaction";
  var masterctrlsec="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var pageCtrlBaseStrsec=masterctrlsec +"_" + contentholder+"_"  ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";      
  var pageCtrlAMDVC=masterctrl +"_" + contentholder+"_AMDVC_"  ;
  
 
  var hid_id;
  var cbo_BranchName;
  var hid_year;
  var lblLoadMessage;
  var btnLoadGrid;
 
  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
         {          
            hid_id=document.getElementById(pageCtrlBaseStr+"hidid");
            cbo_BranchName=document.getElementById(pageCtrlBaseStr+"cboBranchName");
            hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
            gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
            lblLoadMessage=document.getElementById(pageCtrlBaseStr+"lblLoadMessage");
            btnLoadGrid = document.getElementById(pageCtrlBaseStr + "btnLoadGrid");
            hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
          }
        
        function fnBranch()
            {
                 fnElements();
                 fnGetGridElements();
                 txtLedger.value="";
                 txtLedger_id.value="";
                 txtLedgerid.value="";
                 lblLoadMessage.innerText="";
                 if (gv_ID.rows.length > 1)
                            {
                                postBackHiddenField(pageCtrlBaseStr+"hidSessclr");
                            }
            }
        function fnvalidate()
       
           { 
                    var strerrmsg="";
                    fnElements();
                     lblMsg=document.getElementById("lblmsg");
                     lblMsg.innerText ="";  
                                    
                                  
                   if(trimAll(cbo_BranchName.value)=="-1") 
                        strerrmsg+="Branch Name\n";
                        
                    if(gv_ID.rows.length<=1 || gv_ID==null )
                       strerrmsg+="Opening Ledger Details \n";

                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
           
     
          }
        
            function fnLoadGrid()
            {
                var strerrmsg="";
                fnElements();
//                lblMsg=document.getElementById("lblmsg");
//                lblMsg.innerText ="";  
                
                if(trimAll(cbo_BranchName.value)=="-1") 
                 strerrmsg+="Branch Name\n";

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
                      lblMsg=document.getElementById("lblmsg");
                   lblMsg.innerText =""; 
                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                             
                               ModeFlag=true;
                              
                               
                               
                               return strparam + "^" + hidSessionId.value;

                               break;  
                       
                              
                        case "update":
                                 
                                 ModeFlag=true;
                                 
//                               strparam = fnconcat("CompanyId" , OleDbTypeInteger, "compid",1);
//                               strparam += fnconcat("Year" , OleDbTypeVarChar  ,  hid_year.value,1);
//                               strparam += fnconcat("HasAddress" , OleDbTypeBoolean  ,   chk_HasAddress.checked,1);
//                               strparam += fnconcat("Basic_LedgerTypeID" , OleDbTypeInteger  ,  cbo_BasicType.value,1);
//                               strparam += fnconcat("Reserved" ,  OleDbTypeInteger , 0 ,1);
//                               strparam += fnconcat("LedgerTypeID" ,  OleDbTypeInteger , hid_id.value,1);
                               
                               //NATHAN  IDEATEC  1-7-2008

                               strparam = fnconcat("CompanyId" , OleDbTypeTinyInt, "compid",1);
                               strparam += fnconcat("BranchID" , OleDbTypeInteger  ,  cbo_BranchName.value,1);
                               strparam += fnconcat("Year" , OleDbTypeInteger  ,  hid_year.value,1);
                               
                               //NATHAN  IDEATEC  1-7-2008
                               return strparam + "^" + hidSessionId.value;

                               break;
                            
                        case "delete":
                              
                          //      strparam = fnconcat("FA_LedgerTypeID" ,  OleDbTypeInteger , hid_id.value,0);
                                ModeFlag=true;
                                return strparam + "^" + hidSessionId.value;

                                break;
                                
                          case "Search":
                                return "../Search/Search2005_NoSort.aspx?tgnm=sr_OpeningLedger";
                                break;
                           case "Report":
                               // window.open("../Reports/RP_Currency.aspx");
                               break;
                      case "clear":
                          return hidSessionId.value;
                          break;

                      }
        
            }
             
        
         function fnInsert(result)
          { 
              var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
              lblMsg=document.getElementById("lblmsg");
              var divaadd=document.getElementById("divadd");
              if(fnIsValidNumber(result)==true)
              {
              fnDisErr("Opening Ledger", result, "Saved", "Saved" ,lblMsg );
              fnAddctrlSetting();
              }
              else
              {
              divadd.style.display ="table-cell";
              fnDisErr("Opening Ledger", result, "Saved", "Saved" ,lblMsg );
              fnAddctrlSetting();
              }
          }

        function fnUpdate(result)
          {
              var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
              lblMsg=document.getElementById("lblmsg");
              var divamod=document.getElementById("divmod");
               if(fnIsValidNumber(result)==true)
               {
                fnDisErr("Opening Ledger", result, "Saved", "Saved",lblMsg  );
                fnctrlSetting();
               }
               else
               {
                divamod.style.display="table-cell";
                fnDisErr("Opening Ledger", result, "Saved", "Saved",lblMsg  );
                fnctrlSetting();
               }
          }

         function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Opening Ledger", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Opening Ledger",lblMsg);
            }



        function fnclear()
           {
                 fnGetGridElements();
                 fnElements();
                 var divamod=document.getElementById("divmod");
                 var divaSearch=document.getElementById(pageCtrlAMDVC+"divSearch");
                 
                 if(ModeFlag==false)
                     {
                        hid_id.value="0";
                        cbo_BranchName.value="-1";
                        cbo_BranchName.disabled=false;
                        btnLoadGrid.disabled=false;
                        lblLoadMessage.innerText="";
                        divamod.style.display="table-cell";
                        postBackHiddenField(pageCtrlBaseStr+"hidSessclr");
//                        ModeFlag=true;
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
                 
                 var btn_Itm=document.getElementById( PageGridCtrl + "btn_Itm");
                 
                 
                 
                if( ModeFlag==true)                                 
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {
                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
                    }

                    gv_ID.disabled=true;
                    btnLoadGrid.disabled=true;
                    btn_Itm.style.display="none";
                    divamod.style.display="none";
                    if(divaSearch!=null)
                    divaSearch.focus();
                }   
//                 fnusctrl_Clear();             
            }



        function fnFormatGrid()
                {
                    var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                    var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
                    if(trimAll(hid_GridFormat.value)!="")
                        {
                        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                         fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,RatePrecision.value);
                        }
                   var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                   if(hidActiveCtrlColorReQ.value=="1")
                        fn_SetCtrlColors();
                   
                   fnload(1);        
                }
             
         function fnGeneral()
                {
                  
                }   
                
        function fnOpenPopUp()
            {
                
                 var strerrmsg="";
                    fnElements();
                   
                   if(trimAll(cbo_BranchName.value)=="-1") 
                        strerrmsg+="Branch Name\n";
                        
                   if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                    {
                            window.open("../Search/GN_FAOpeningsLedger.aspx");
                            return true;    
                    }       
            }
        function fnLedgerselected()
            {
                fnElements();
                
                hid_LedgerID=document.getElementById(pageCtrlBaseStrsec+"hid_LedgerID");
                hid_LedgerIDName=document.getElementById(pageCtrlBaseStrsec+"hid_LedgerIDName");
                var strsplit=document.getElementById(pageCtrlBaseStrsec+"usrctrlLedger_id").value;
                hid_LedgerIDName.value=document.getElementById(pageCtrlBaseStrsec+"usrctrlLedger_txtsearch").value;
                //var strLedID=strsplit.split(":");
                hid_LedgerID.value = strsplit //strLedID[2];
            }
