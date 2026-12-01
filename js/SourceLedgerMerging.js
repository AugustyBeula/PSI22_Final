var Sourcemasterctrl="IdeatecTransaction";
var Sourcecontentholder="ContentPlaceHolder1";
var Sourcectrlstr=Sourcemasterctrl +"_" + Sourcecontentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
var SourcectrlBasestr=Sourcemasterctrl +"_" + Sourcecontentholder+ "_" ;
var SourcectrlSecondstr=Sourcemasterctrl +"_" + Sourcecontentholder+"_" +"THIRDLEVEL" +"_" ;
var SourceGridctrlstr=Sourcemasterctrl + "_" + Sourcecontentholder+ "_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     

    var txt_Ledger;
    var txt_LedgerID;
    var txt_FA_LedgerID;
    var txt_FA_LedgerType;
    var txt_LAIE;
    
            function fnGetSourceGridElements()
            {
                txt_Ledger=document.getElementById(SourceGridctrlstr+"txt_Ledger_txtsearch");
                txt_LedgerID=document.getElementById(SourceGridctrlstr+"txt_Ledger_id");
                txt_FA_LedgerID=document.getElementById(SourceGridctrlstr+"txt_FA_LedgerID");
                txt_FA_LedgerType=document.getElementById(SourceGridctrlstr+"txt_FA_LedgerType");
                txt_LAIE=document.getElementById(SourceGridctrlstr+"txt_LAIE");
            }
 
            function fnSourceGridValidate()
            {

                var strerrmsg="";
                fnGetSourceGridElements();
                fnGridBtnCtrl(false, Sourcectrlstr);
                    
                if(trimAll(txt_LedgerID.value)=="")
                    strerrmsg+="Ledger \n";
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for \n" +strerrmsg);
                    fnGridBtnCtrl(true, Sourcectrlstr);
                    return false;
                }
                else
                    return true;
            }
        
            function fnSourceChange(flag)
            {
            
            }
        
            function fnSourceSelectItem(selIndex)
            {
                var strerrmsg="";
                fnGetSourceGridElements();
                if(selIndex==1)
                {

                    if(trimAll(txt_LedgerID.value)=="")
                        strerrmsg += "Ledger \n";

                    if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        txt_Ledger.value="";
                        return false;
                    }

                    var LType_LAIE = new Array();
                    var strtxt=txt_LedgerID.value;
                    LType_LAIE = strtxt.split(",");
                    txt_LedgerID.value = LType_LAIE[0];                            
                    txt_FA_LedgerID.value = txt_LedgerID.value;
                    if (txt_FA_LedgerType.value == "")
                    txt_FA_LedgerType.value = LType_LAIE[1];
                    
                    if (LType_LAIE[2] == 65)
                        txt_LAIE.value='Assets';
                    else if (LType_LAIE[2] == 73)
                        txt_LAIE.value='Incomes';
                    else if (LType_LAIE[2] == 76)
                        txt_LAIE.value='Liabilities';
                    else if (LType_LAIE[2] == 69)
                        txt_LAIE.value='Expenses';
                }

            }

            function fnSourceclearCtrl()
            {
                fnGetSourceGridElements();
                
                txt_Ledger.value="";
                txt_LedgerID.value="";
                txt_FA_LedgerID.value="";
                txt_FA_LedgerType.value="";
                txt_LAIE.value="";
            }

            function fnvalidateSourcepartnumber()
            {
//                fnGetSourceGridElements();
//                var strerrmsg="";
//                
//                if(strerrmsg=="")
//                {
//                    txt_Param=document.getElementById(SourceGridctrlstr+"txt_PartNumber_webfnparam");
//                    txt_Param.value=",'" + cboPropertyGroup.value + "'";
//                    return true;
//                }

            }

