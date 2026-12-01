// JScript File

    var strService="VoucherTypeService";
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_";
    var ctrlBasestr=masterctrl +"_" + contentholder+"_";
    var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
    var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";


        var hid_id;
        var hid_year;
        var hid_GridFill;
        var hid_Sessclr;
        var txt_Name;
        var txt_ShortName;
        var txt_Prefix;
        var chk_Defaults;
        var cbo_FirstAC;  
        var chk_DB;
        var chk_lstDB;
        var chk_CR;
        var chk_lstCR;
        var Hid_ChangeIndex;
        var hid_CRID;
        var hid_DBID;
        var hid_test;
        var hid_ChkCount;

       

    function fnservice()
        {
            return strService;
        }
        
    function fnChkALL(flag)
            {
                fnElements();
                if(flag==1)
                    {
                        Hid_ChangeIndex.value="1";
                        postBackHiddenField(pageCtrlStr+"hidSessclr");
                    }
                if(flag==2)
                    {
                        Hid_ChangeIndex.value="2";
                        postBackHiddenField(pageCtrlStr+"hidSessclr");
                    }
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
                            postBackHiddenField(pageCtrlStr+"hidChk");
                        }
                }   
    function fnElements()
        {
            hid_id=document.getElementById(pageCtrlStr+"hidid");
            txt_Name=document.getElementById(pageCtrlStr+"txtName");
            txt_ShortName=document.getElementById(pageCtrlStr+"txtShortName");
            txt_Prefix=document.getElementById(pageCtrlStr+"txtPrefix");
            chk_Defaults=document.getElementById(pageCtrlStr+"chkDefaults");
            cbo_FirstAC=document.getElementById(pageCtrlStr+"cboFirstAC");
            chk_DB=document.getElementById(pageCtrlStr+"chkDB");
            hid_year=document.getElementById(pageCtrlStr+"hidyear");
            chk_lstDB=document.getElementById(pageCtrlStr+"chklstDB");
            chk_CR=document.getElementById(pageCtrlStr+"chkCR");
            chk_lstCR=document.getElementById(pageCtrlStr+"chklstCR");
            hid_CRID=document.getElementById(pageCtrlStr+"hidCRID");
            hid_DBID=document.getElementById(pageCtrlStr+"hidDBID");
            Hid_ChangeIndex=document.getElementById(pageCtrlStr+"HidChangeIndex");
            hid_test=document.getElementById(pageCtrlStr+"hidtest");
            hid_ChkCount=document.getElementById(pageCtrlStr+"hid_ChkCount");
        }
    function fnvalidate()

        { 
            var strerrmsg="";
            var strchk_lstDB="";
            var strchk_lstCR="";
            fnElements();

                if(fnRestrictSplChars()==false)
                    return false;

            if(trimAll(txt_Name.value)=="")
                strerrmsg="Name \n";
                
            if(trimAll(txt_ShortName.value)=="")
                strerrmsg+="ShortName \n";
                
            if(cbo_FirstAC.value=="-1")
                strerrmsg+="FirstAC \n";
            
            for(i=0;i<hid_ChkCount.value;i++) 
            {
            chk_lstDB=document.getElementById(pageCtrlStr+"chklstDB_"+i);
            if(chk_lstDB.checked==true)
            {
                strchk_lstDB="1";
            }
            chk_lstCR=document.getElementById(pageCtrlStr+"chklstCR_"+i);
            if(chk_lstCR.checked==true)
            {
                strchk_lstCR="1";
            }
            }
            if(strchk_lstCR!="1" || strchk_lstDB!="1")
            {
                 strerrmsg+="Applicable Ledger Types \n";
            } 
                                                  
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
                            strparam = fnconcat("FA_VoucherTypeID" , OleDbTypeInteger  ,hid_id.value,1);
                            strparam += fnconcat("CompanyID" , OleDbTypeInteger  ,1,1);
                            strparam += fnconcat("Name" , OleDbTypeVarChar  , txt_Name.value,1);
                            strparam += fnconcat("ShortName" , OleDbTypeVarChar  , txt_ShortName.value,1);
                            strparam += fnconcat("CreditLedgerTypeIDs" , OleDbTypeVarChar  , hid_CRID.value,1);      
                            strparam += fnconcat("DebitLedgerTypeIDs" , OleDbTypeVarChar  , hid_DBID.value,1);
                            strparam += fnconcat("AffectsBalance" , OleDbTypeBoolean  , chk_Defaults.checked,1);
                            strparam += fnconcat("ReferencePrefix" , OleDbTypeVarChar  , txt_Prefix.value,1);
                            strparam += fnconcat("FirstAccount" , OleDbTypeTinyInt  , cbo_FirstAC.value,1);
                            return strparam;
                            break;


                        case "update":
                        
                            ModeFlag=true;
                            strparam = fnconcat("FA_VoucherTypeID" , OleDbTypeInteger  ,hid_id.value,1);
                            strparam += fnconcat("CompanyID" , OleDbTypeInteger  ,1,1);
                            strparam += fnconcat("Name" , OleDbTypeVarChar  , txt_Name.value,1);
                            strparam += fnconcat("ShortName" , OleDbTypeVarChar  , txt_ShortName.value,1);
                            strparam += fnconcat("CreditLedgerTypeIDs" , OleDbTypeVarChar  , hid_CRID.value,1);      
                            strparam += fnconcat("DebitLedgerTypeIDs" , OleDbTypeVarChar  , hid_DBID.value,1);
                            strparam += fnconcat("AffectsBalance" , OleDbTypeBoolean  , chk_Defaults.checked,1);
                            strparam += fnconcat("ReferencePrefix" , OleDbTypeVarChar  , txt_Prefix.value,1);
                            strparam += fnconcat("FirstAccount" , OleDbTypeTinyInt  , cbo_FirstAC.value,1);
                            
                           return strparam;
                            break;

                        case "delete":
                            strparam = fnconcat("FA_VoucherTypeID" , OleDbTypeInteger  ,hid_id.value,0);
                            return strparam;
                            break;

                        case "Search":
                            return "../Search/Search2005.aspx?tgnm=sr_Vouchertype";
                            break;
                        case "Report":
//                            window.open("../Reports/RP_PurchaseOrderReg.aspx");
                            break;
                        case "print":
//                            window.open("../Reports/RP_StockOutBranch.aspx?StockOutBID="+hid_id.value);
                            break;

                    }

        }
           
        function fnInsert(result)
            { 
                var lblMsg=document.getElementById("lblmsg");
                var divaadd=document.getElementById("divadd");
                var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
                if(fnIsValidNumber(result)==true)
                {
                fnDisErr("Voucher Types", result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                divadd.style.display ="table-cell";
                fnDisErr("Voucher Types", result, "Insertion", "Inserted" ,lblMsg );
                }
            }

        function fnUpdate(result)
            {
                var lblMsg=document.getElementById("lblmsg");
                var divamod=document.getElementById("divmod");
                var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
                if(fnIsValidNumber(result)==true)
                {
                fnDisErr("Voucher Types", result, "Updation", "Updated",lblMsg  );
                }
                else
                {
                fnDisErr("Voucher Types", result, "Updation", "Updated",lblMsg  );
                divamod.style.display="table-cell";
                }
            }
            
            function fnDelete(result)
              {
                     lblMsg=document.getElementById("lblmsg");
                     fnDelDisErr("Voucher Types", result, "Deletion", "Deleted",lblMsg  );

              }

            
            function fnclear()
                {    

                    fnElements();
                    
                       if(ModeFlag==false)
                       {
                        hid_id.value="0";
                        txt_Name.value="";
                        txt_ShortName.value="";
                        txt_Prefix.value="";
                        chk_Defaults.checked=false;
                        cbo_FirstAC.value="1";
                        chk_DB.checked=false;
                        chk_CR.checked=false;
                        Hid_ChangeIndex.value="3";
                        chk_DB.disabled=false;
                        chk_CR.disabled=false;
                        if(chk_lstDB!=null)
                           chk_lstDB.disabled=false;
                        if(chk_lstCR!=null)
                           chk_lstCR.disabled=false;
                        if(chk_lstDB!=null)
                        for(i=0;i<hid_ChkCount.value;i++) 
                        {
                        chk_lstDB=document.getElementById(pageCtrlStr+"chklstDB_"+i);
                        chk_lstDB.checked=false;
                        chk_lstCR=document.getElementById(pageCtrlStr+"chklstCR_"+i);
                        chk_lstCR.checked=false;
                        }
                            
                         txt_Name.focus();
                         postBackHiddenField(pageCtrlStr+"hidSessclr");
                        }
                        if(ModeFlag==true)
                        {
                            if(chk_lstDB!=null)
                                chk_lstDB.disabled=true;
                            if(chk_lstCR!=null)
                                chk_lstCR.disabled=true;
                            chk_DB.disabled=true;
                            chk_CR.disabled=true;
                        }
                 var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( ctrlstrgrid + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";

                    
                  
                  fnusctrl_Clear();
                  
//                   var divaadd=document.getElementById("divadd");
//                   divadd.style.display ="table-cell";
                }

          
         function fnGeneral()
                {
                  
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