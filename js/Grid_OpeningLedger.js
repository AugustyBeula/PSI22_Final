// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          
  var txtLedger;
  var txtLedgerid;
  var txtAmount;
  var ddLedType;
  var txtDelFlg;
  var lblMsg;
  var gv_ID;
  var Hid_PopUp;


        function fnGetGridElements()
            {
                txtLedger=document.getElementById(PageGridCtrl+"txt_Ledger_txtsearch");
                txtLedger_id=document.getElementById(PageGridCtrl+"txt_Ledger_id");
                txtLedgerid=document.getElementById(PageGridCtrl+"txt_Ledgerid");
                txtAmount=document.getElementById(PageGridCtrl+"txt_Amount");
                ddLedType=document.getElementById(PageGridCtrl+"dd_LedType");
                ddLedType_Id=document.getElementById(PageGridCtrl+"dd_LedType_Id");
                txtOpeningId=document.getElementById(PageGridCtrl+"txt_OpeningId");
                txtDelFlg=document.getElementById(PageGridCtrl+"txt_DelFlg");
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
            }
            
        function fnGridValidate()
            {
                var strerrmsg="";
                fnGetGridElements();
                fnElements();
                fnGridBtnCtrl(false, pageCtrlStr);
                
                if(cbo_BranchName.value=="-1")
                    strerrmsg+="Branch \n";
                if(trimAll(txtLedger_id.value)=="") 
                    strerrmsg+="Ledger Name\n";
                if(trimAll(txtAmount.value)=="") 
                    strerrmsg+="Amount\n";
                if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        fnGridBtnCtrl(true, pageCtrlStr);
                        return false;
                    }
                else
                    {
                        return true;
                    }
            }
        
        function fnChange()
            {
                var strerrmsg="";
                fnGetGridElements();
                if(ddLedType.value=="-1")
                    strerrmsg +="Ledger Type \n";
                
                if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        return false;
                    }
                else
                    {
                       txtAmount.value=custRound(txtAmount.value,RatePrecision);
                       if(ddLedType.value=="1")
                        {
                            ddLedType_Id.value=1;
                        }
                        else
                        {
                            ddLedType_Id.value=2;
                        }
                        return true;
                    }
            }
        
        function fnSelectItem()
            {

                fnElements();
                fnGetGridElements();
                /*fnElements();
                if(cbo_BranchName.value=="" || cbo_BranchName.value=="-1")*/
                    
                   
                if(trimAll(txtLedger.value)=="")
                    {  
                        alert("Enter Ledger Name");
                        return false;
                    }
                var strSplit=txtLedger_id.value;
                var strLedID=strSplit.split(":");
                txtLedgerid.value=strLedID[2];
                var strParam="";
                strParam  = fnconcat("FA_BranchID" , OleDbTypeInteger  ,cbo_BranchName.value,1);
                strParam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                strParam += fnconcat("FA_LedgerID" , OleDbTypeInteger  , txtLedgerid.value,0);
                fnCallWS("OpeningLedgerService",strParam,"GetItemData",fndirectresult)
                //postBackHiddenField(GridCtrlStr+'HiddenSecondLevel'); 
            }

        function fndirectresult(result)
            {

                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");

                if (stritems.length !=0)
                {
                    fnTruncateDecimal(txtAmount);

                    txtAmount.value=stritems[0];
                    ddLedType.value=stritems[1];
                    ddLedType_Id.value=stritems[2];
                    txtOpeningId.value=stritems[3];
                    txtDelFlg.value=stritems[4];
                    
                    fnTruncateDecimal(txtAmount);
                    fnreplacezero(txtAmount);
                }
            }
            
        function clearboxes()
            {
                fnGetGridElements();
                txtLedgerid.value="";
                txtAmount.value="";
                ddLedType.value="";
                txtOpeningId.value="";
                txtDelFlg.value="";
            }

        function validatepartnumber()
            {
                
            }
