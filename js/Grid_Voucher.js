//// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     

var ddACTypeId;
var ddACType_Id;
var txtLedgerName;
var txtLedgerID;
var txtFA_VoucherTypeID;
var txtDebit;
var btnitem;
var txtCredit;
var txtClosing;
var txt_ChangeIndex;
var hid_Debit;
var hid_Credit;
var hidClosing;
var hid_LedgerID;
var HidLedgerID;
var hid_BaseLedgerID;
var hid_RequiresBR;
var hid_RowEdit;
var hid_RefRowEdit;
var grdBillReference;
var HidBillRefDbCrAmt;

function fnGetGridElements()
{
    ddACTypeId=document.getElementById(Gridctrlstr+"dd_ACTypeId");
    ddACType_Id=document.getElementById(Gridctrlstr+"dd_ACType_Id");
    txtLedgerName=document.getElementById(Gridctrlstr+"txt_LedgerName_txtsearch");
    txtLedgerID=document.getElementById(Gridctrlstr+"txt_LedgerID");
    txtLedger_ID=document.getElementById(Gridctrlstr+"txt_LedgerName_id");
    txtFA_VoucherTypeID=document.getElementById(Gridctrlstr+"txt_FA_VoucherTypeID");
    txtDebit=document.getElementById(Gridctrlstr+"txt_Debit");
    btnitem=document.getElementById(Gridctrlstr+"btn_item");
    btn_Debit=document.getElementById(Gridctrlstr+"btn_Debit");
    btn_Credit=document.getElementById(Gridctrlstr+"btn_Credit");
    
    txtCredit=document.getElementById(Gridctrlstr+"txt_Credit");
    txtClosing=document.getElementById(Gridctrlstr+"txt_Closing");
    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
    hid_Debit=document.getElementById(ctrlBasestr+"hidDebit");
    hid_Credit=document.getElementById(ctrlBasestr+"hidCredit");
    hidClosing=document.getElementById(ctrlBasestr+"hidClosing");
    hidUpDebit=document.getElementById(ctrlBasestr+"hidUpDebit");
    hidUpCredit=document.getElementById(ctrlBasestr+"hidUpCredit");
    hid_LedgerID=document.getElementById(Gridctrlstr+"txt_LedgerID");
    hid_BaseLedgerID=document.getElementById(Gridctrlstr+"txt_BaseLedgerID");
    hid_RequiresBR=document.getElementById(Gridctrlstr+"txt_RequiresBR");
    HidLedgerID=document.getElementById(ctrlBasestr+"HidLedgerID");
    Hidclearboxes=document.getElementById(ctrlBasestr+"Hidclearboxes");
    HidDBCRFlag = document.getElementById(ctrlBasestr+"HidDBCRFlag");
    HidAllowedDbCr = document.getElementById(ctrlBasestr+"HidAllowedDbCr");
    HidCostDbCrAmt = document.getElementById(ctrlBasestr+"HidCostDbCrAmt");
    HidBillRefDbCrAmt = document.getElementById(ctrlBasestr+"HidBillRefDbCrAmt");
    hid_RowEdit = document.getElementById(ctrlBasestr+"hid_RowEdit");
    hid_RefRowEdit=document.getElementById(ctrlBasestr+"hid_RefRowEdit");
    HidSerialFlag= document.getElementById(ctrlBasestr+"HidSerialFlag");
    grdBillReference=document.getElementById(ctrlBasestr+"grdBillReference");
    HidVoucherTypeID=document.getElementById(ctrlBasestr+"HidVoucherTypeID");
    HidFillRefPopUp = document.getElementById(ctrlBasestr + "HidFillRefPopUp");
    hidRowDel = document.getElementById(ctrlBasestr + "hidRowDel");
}
      

function fnGridValidate()
{
    
    var strerrmsg="";
    var dblCostAmt="0.00";
    var dblRefAmt="0.00";
    fnGetGridElements();
    fnGridBtnCtrl(false, ctrlstr);
    
    HidAllowedDbCr.value ="";
        
    if(ddACTypeId.value=="-1" )
        strerrmsg+="A/C Type \n";
            
    if(trimAll(txtLedger_ID.value)=="")
        strerrmsg+="LedgerName \n";
             
    fnreplacezero(txtDebit);
    if(fnIsValidNumber(txtDebit.value)==false)
        txtDebit.value="";
                
    fnreplacezero(txtCredit);
    if(fnIsValidNumber(txtCredit.value)==false)
        txtCredit.value="";
        
    if ((trimAll(txtDebit.value)=="") && (trimAll(txtCredit.value)==""))
        strerrmsg+="Debit (or) Credit  Should be > 0\n";
        
    if (trimAll(txtDebit.value) !="")
        HidAllowedDbCr.value = txtDebit.value;
        
    if (trimAll(txtCredit.value) !="")
        HidAllowedDbCr.value = txtCredit.value;
        
    var grdBillReference=document.getElementById(ctrlBasestr+"grdBillReference");
    if (grdBillReference!= null)
    {
        if (grdBillReference.rows.length > 0) 
        {
            
            for(inti=0;inti<=grdBillReference.rows.length-2;inti++)
            {
                if((inti + 2) < 10)
                    strPrefix = "grdBillReference_ctl0";
                else
                    strPrefix="grdBillReference_ctl";

                txtBillRefAmt=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtAmount");
                ddlRefAgainst=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_ddlRefAgainst");
                UsrCtrlBillReference=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_txtsearch");
                UsrCtrlBillReferenceID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_id");
                                
                if (ddlRefAgainst.value!="2")
                {
                    if((trimAll(UsrCtrlBillReference.value)=="") || (trimAll(UsrCtrlBillReference.value)=="0"))
                        strerrmsg += "Particulars should not be Empty \n";
                }
                else
                {
                    if((trimAll(UsrCtrlBillReferenceID.value)=="") || (trimAll(UsrCtrlBillReferenceID.value)=="0"))
                        strerrmsg += "Particulars should not be Empty \n";
                }
                       
                if(trimAll(txtBillRefAmt.value)=="")
                    strerrmsg += "Amount should not be Empty \n";
                else
                    dblRefAmt =  parseFloat(dblRefAmt) + parseFloat(txtBillRefAmt.value)
            }
            
            if (parseFloat(dblRefAmt) != parseFloat(HidAllowedDbCr.value))
                strerrmsg += ("Particulars Total Amount '" + dblRefAmt  + "' \n Should be Equal with Ledger Amount '" + HidAllowedDbCr.value + "' \n");
        }
    }
    else if(trimAll(hid_RefRowEdit.value)=="1")
    {
       if (hid_RequiresBR.value > 0 || hidRowDel.value!="1") {
        
                if (parseFloat(HidBillRefDbCrAmt.value) != parseFloat(HidAllowedDbCr.value))
                    strerrmsg += ("Particulars Total Amount '" + HidBillRefDbCrAmt.value + "' \n Should be Equal with Ledger Amount '" + HidAllowedDbCr.value + "' \n");
            
      }
       else
       {
           if (hid_RequiresBR.value > 0) {
            if (parseFloat(HidBillRefDbCrAmt.value) != parseFloat(HidAllowedDbCr.value))
                strerrmsg += ("Particulars Total Amount '" + HidBillRefDbCrAmt.value + "' \n Should be Equal with Ledger Amount '" + HidAllowedDbCr.value + "' \n");

           }
   
       }
    }

   //if (hid_RequiresBR.value == 0) {
     
   //    fnBillRefGrid();
   //    } 
     
    
    
    var grdCostCentre=document.getElementById(ctrlBasestr+"grdCostCentre");
    if (grdCostCentre!= null)
    {
        if (grdCostCentre.rows.length > 0) 
        {
            
            for(inti=0;inti<=grdCostCentre.rows.length-2;inti++)
            {
                if((inti + 2) < 10)
                    strPrefix = "grdCostCentre_ctl0";
                else
                    strPrefix="grdCostCentre_ctl";

                txtCostAmt=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtAmount");
                UsrCtrlCostCentre=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_txtsearch");
                UsrCtrlCostCentreID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_id");
                   
                if((trimAll(UsrCtrlCostCentreID.value)=="") || (trimAll(UsrCtrlCostCentreID.value)=="0"))
                    strerrmsg += "CostCentre should not be Empty \n";
                        
                if(trimAll(txtCostAmt.value)=="")
                    strerrmsg += "Amount should not be Empty \n";
                else
                    dblCostAmt =  parseFloat(dblCostAmt) + parseFloat(txtCostAmt.value)
            }
            
            if (parseFloat(dblCostAmt) != parseFloat(HidAllowedDbCr.value))
                strerrmsg += ("CostCentre Total Amount '" + dblCostAmt  + "' \n Should be Equal with Ledger Amount '" + HidAllowedDbCr.value + "' \n");
        }
    }
    else if(trimAll(hid_RowEdit.value)=="1")
    { 
        if (parseFloat(HidCostDbCrAmt.value) != parseFloat(HidAllowedDbCr.value))
            strerrmsg += ("CostCentre Total Amount '" + HidCostDbCrAmt.value  + "' \n Should be Equal with Ledger Amount '" + HidAllowedDbCr.value + "' \n");
    }
    
    if(parseFloat(txtCredit.value) > 0)    
    {
        txtCredit.value = custRound(txtCredit.value,RatePrecision);
    }    
    else if(parseFloat(txtDebit.value) > 0)
    {
        txtDebit.value = custRound(txtDebit.value,RatePrecision);
    }
        
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlstr);
        return false;
    }
    else
    {
        hid_RowEdit.value = "";
        hid_RefRowEdit.value ="";
        return true;
    }
}

function fnOpenBillRefPopup()
{
    
    var strerrmsg="";
    fnElements();
    fnGetGridElements();
    HidAllowedDbCr.value ="";
        
    if(cbo_VoucherType.value=="-1")
        strerrmsg+="VoucherType \n";
        
    if(ddACTypeId.value=="-1" )
        strerrmsg+="A/C Type \n";
                
    if(trimAll(txtLedger_ID.value)=="")
        strerrmsg+="LedgerName \n";
        
    fnreplacezero(txtDebit);
    if(fnIsValidNumber(txtDebit.value)==false)
        txtDebit.value="";
                
    fnreplacezero(txtCredit);
    if(fnIsValidNumber(txtCredit.value)==false)
        txtCredit.value="";
        
    if ((trimAll(txtDebit.value)=="") && (trimAll(txtCredit.value)==""))
        strerrmsg+="Debit (or) Credit  Should be > 0\n";
        
    if (trimAll(txtDebit.value) !="")
        HidAllowedDbCr.value = txtDebit.value;
        
    if (trimAll(txtCredit.value) !="")
        HidAllowedDbCr.value = txtCredit.value;
        
    var strfirstAC;
    strfirstAC=cbo_VoucherType.value;
    var strACSplit=strfirstAC.split(":");
    HidVoucherTypeID.value = strACSplit[0];
                 
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        postBackHiddenField(ctrlBasestr+"Hiddisabletxt");
        return false;
    }
    else
    {
        //var GridBtnAdd = document.getElementById(ctrlstrgrid + "GridView_btnAdd");
        //if (GridBtnAdd != null)
        //    GridBtnAdd.disabled = false;

        //var GridBtnUpdate = document.getElementById(ctrlstrgrid + "GridView_btnUpdate");
        //if (GridBtnUpdate != null)
        //    GridBtnUpdate.disabled = false;

        postBackHiddenField(ctrlBasestr+"HidParticular");
        return true;
    }
}


function fnOpenCostPopUp()
{
    var strerrmsg="";
    fnElements();
    fnGetGridElements();
    var strLedgeridSplit;
    var strLedgerid;
    HidAllowedDbCr.value ="";

    if(trimAll(txtLedger_ID.value)!="")
    {
        strLedgerid = txtLedger_ID.value;
        strLedgeridSplit = strLedgerid.split(":");
        HidLedgerID.value = strLedgeridSplit[0];
    }
            
    if(cbo_VoucherType.value=="-1")
        strerrmsg+="VoucherType \n";
        
    if(ddACTypeId.value=="-1" )
        strerrmsg+="A/C Type \n";
                
     if(trimAll(txtLedger_ID.value)=="")
        strerrmsg+="LedgerName \n";
             
    fnreplacezero(txtDebit);
    if(fnIsValidNumber(txtDebit.value)==false)
        txtDebit.value="";
                
    fnreplacezero(txtCredit);
    if(fnIsValidNumber(txtCredit.value)==false)
        txtCredit.value="";
    
//        if (ddACTypeId.value=="1")
//        {
//            if (trimAll(txtCredit.value)=="" || trimAll(txtCredit.value)<="0")
//                strerrmsg+="Credit Should be > 0\n";
//        }        
//        if (ddACTypeId.value=="2")
//        {
//            if (trimAll(txtDebit.value)=="" || trimAll(txtDebit.value)<="0")
//                strerrmsg+="Debit Should be > 0\n";
//        }

    if ((trimAll(txtDebit.value)=="") && (trimAll(txtCredit.value)==""))
        strerrmsg+="Debit (or) Credit  Should be > 0\n";
        
    if (trimAll(txtDebit.value) !="")
        HidAllowedDbCr.value = txtDebit.value;
        
    if (trimAll(txtCredit.value) !="")
        HidAllowedDbCr.value = txtCredit.value;
                 
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        postBackHiddenField(ctrlBasestr+"Hiddisabletxt");
        return false;
    }
    else
    {
        postBackHiddenField(ctrlBasestr+"HIdCostCentre");
////        txtLedgerName.disabled=true;
        return true;
    }   
}

    
function fnChange(flag)
{
    
    var strerrmsg="";
    fnGetGridElements();
    
    if(flag==1)
    {
        if(ddACTypeId.value=="-1")
            strerrmsg+="A/C Type";
            
        if(ddACTypeId.value!="-1")
            ddACType_Id.value=ddACTypeId.value;
              
        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        
        if(strerrmsg=="")
        {
            txtLedgerName.value="";
            txtLedgerID.value="";
            txtLedger_ID.value="";
            txtDebit.value="";
            txtCredit.value="";
            txtClosing.value="";
            
            if(ddACType_Id.value=="1")
            {
                txtDebit.disabled=true;
                txtCredit.disabled=false;
                
                if (btn_Debit !=null && btn_Credit !=null )
                {
                    btn_Debit.disabled=true;
                    btn_Credit.disabled=false;
                }
            }   
            else
            {
                txtDebit.disabled=false;
                txtCredit.disabled=true;
                if (btn_Debit !=null && btn_Credit !=null )
                {
                    btn_Debit.disabled=false;
                    btn_Credit.disabled=true;
                }                        
            }
            return true;
        }
    }
    if(flag==2)
    {
        if(trimAll(hid_Debit.value)=="")
            hid_Debit.value="0";
            
        txt_ChangeIndex.value=flag;
        hid_Debit.value=parseFloat(hid_Debit.value)+parseFloat(txtDebit.value);

        if((trimAll(txtDebit.value)!="" || trimAll(txtDebit.value)>0) && hidClosing.value !="")
        {
            
            var strClosing ="";
            var strClsngDebit ="";
            var txtDebit1 ="";
            
            if (parseFloat(hidUpDebit.value) > 0)
                txtDebit1 = parseFloat(txtDebit.value) - parseFloat(hidUpDebit.value);
            else
                txtDebit1 = parseFloat(txtDebit.value); 
                

            if (hidClosing.value !="0")
            {
                
                strClosing = hidClosing.value.lastIndexOf('C');
                
                if (strClosing != -1)
                    {
                        strClsngDebit = hidClosing.value.substring(0,strClosing);
                        txtClosing.value=parseFloat(strClsngDebit * -1) + parseFloat(txtDebit1);
                    }
                else
                    {
                        strClosing = hidClosing.value.lastIndexOf('D');
                        strClsngDebit = hidClosing.value.substring(0,strClosing);
                        txtClosing.value = parseFloat(strClsngDebit) + parseFloat(txtDebit1);
                        
                    }         
            }
            
            else
            {    
                txtClosing.value = parseFloat(txtDebit.value);
            }    
            
            custRound(txtClosing.value,RatePrecision);
            
            if (txtClosing.value >= 0)
                txtClosing.value = parseFloat(txtClosing.value) + " Db";
            else 
                txtClosing.value = Math.abs(parseFloat(txtClosing.value)) + " Cr";
                
            custRound(txtClosing.value, RatePrecision);

            if (parseFloat(hid_RequiresBR.value) > 0) {
                if (trimAll(txtDebit.value) != "")
                    HidAllowedDbCr.value = txtDebit.value;
            }
            
            if (HidFillRefPopUp.value!="1")
            {
               if(parseFloat(hid_RequiresBR.value)>0)
               {
                   if (trimAll(txtDebit.value) != "")
                   {
                       if (parseFloat(txtDebit.value) > 0) {
                           fnOpenBillRefPopup();
                       }
                   }                 
               }
            }
        }
        else
            fn_ClosingBal();
            
            txtDebit.value=custRound(txtDebit.value,RatePrecision);
    }
    if(flag==3)
    {
        if(trimAll(hid_Credit.value)=="")
            hid_Credit.value="0";
            
        txt_ChangeIndex.value=flag;
        hid_Credit.value=parseFloat(hid_Credit.value)+parseFloat(txtCredit.value);

        if((trimAll(txtCredit.value)!="" || trimAll(txtCredit.value)>0) && hidClosing.value !="")
        {
            var txtCredit1="";
            var strClosing ="";
            var strClsngCredit ="";
            
            if (parseFloat(hidUpCredit.value) > 0)
                txtCredit1 = parseFloat(txtCredit.value) - parseFloat(hidUpCredit.value);
            else 
                txtCredit1 = parseFloat(txtCredit.value);

            if (hidClosing.value !="0")
            {
                strClosing = hidClosing.value.lastIndexOf('C');
                
                if (strClosing != -1)
                    {
                        strClsngCredit = hidClosing.value.substring(0,strClosing)
                        txtClosing.value=parseFloat(strClsngCredit) + parseFloat(txtCredit1);
                        txtClosing.value=parseFloat(parseFloat(txtClosing.value) * -1);
                    }
                else
                    {
                        strClosing = hidClosing.value.lastIndexOf('D');
                        strClsngCredit = hidClosing.value.substring(0,strClosing)
                        txtClosing.value=parseFloat(strClsngCredit) + parseFloat(txtCredit1 * -1);
                        
                    }
            
            }       
                                      
            else
            {
                txtClosing.value=parseFloat(txtCredit1 * -1);
            }
            
            custRound(txtClosing.value,RatePrecision);
            
            if (txtClosing.value >= 0)
                txtClosing.value = parseFloat(txtClosing.value) + " Db";
            else 
                txtClosing.value = Math.abs(parseFloat(txtClosing.value)) + " Cr";
                
           custRound(txtClosing.value,RatePrecision);
           
           if (parseFloat(hid_RequiresBR.value) > 0) {

               if (trimAll(txtCredit.value) != "")
                   HidAllowedDbCr.value = txtCredit.value;
           }
           
           if (HidFillRefPopUp.value!="1")
           {
               if(hid_RequiresBR.value>0)
               {
                   if (trimAll(txtCredit.value) != "")
                   {
                       if (parseFloat(txtCredit.value) > 0)
                       {
                           fnOpenBillRefPopup();
                       }
                       
                   }                  
               }
               
            }     
        }
        else
            fn_ClosingBal(); 
        txtCredit.value = custRound(txtCredit.value, RatePrecision);
      
    }
}
   
             
function fnSelectItem(selIndex)
{
    
    fnGetGridElements();
    txt_ChangeIndex.value=selIndex;
    HidFillRefPopUp.value="0";
    if(selIndex==1)
    {
        if(txtLedgerName.value=="")
        {  
            alert("Select Ledger Name");
            return false;
        }

    }
    var strSplit=txtLedger_ID.value;
    var strLedID=strSplit.split(":");
    HidLedgerID.value = parseFloat(strLedID[0]);
    hid_LedgerID.value=parseFloat(strLedID[0]);
    hid_BaseLedgerID.value=parseFloat(strLedID[1]);
    hid_RequiresBR.value = parseFloat(strLedID[2]);
    if (hid_RequiresBR.value == 1) {

        var GridBtnAdd = document.getElementById(ctrlstrgrid + "GridView_btnAdd");
        if (GridBtnAdd != null)
            GridBtnAdd.disabled=true

        var GridBtnUpdate = document.getElementById(ctrlstrgrid + "GridView_btnUpdate");
        if (GridBtnUpdate != null)
            GridBtnUpdate.disabled = true;

    }
    else {

        var GridBtnAdd = document.getElementById(ctrlstrgrid + "GridView_btnAdd");
        if (GridBtnAdd != null)
            GridBtnAdd.disabled = false;

        var GridBtnUpdate = document.getElementById(ctrlstrgrid + "GridView_btnUpdate");
        if (GridBtnUpdate != null)
            GridBtnUpdate.disabled = false;

    }
             
    if(ddACTypeId.value=="1")
    {
        txtDebit.disabled=true;
        txtCredit.disabled=false;
        
        if (btn_Debit !=null && btn_Credit !=null )
        {
            btn_Debit.disabled=true;
            btn_Credit.disabled=false;
        }
        
        fn_ClosingBal();
    }
    if(ddACTypeId.value=="2")
    {
        txtDebit.disabled=false;
        txtCredit.disabled=true;
        
        if (btn_Debit !=null && btn_Credit !=null )
        {
            btn_Debit.disabled=false;
            btn_Credit.disabled=true;
        }
        
        fn_ClosingBal();
    }     
    if (parseFloat(txtDebit.value)> 0 || parseFloat(txtCredit.value)> 0)
        fn_ClosingBal();
    strparam = fnconcat("FA_LedgerID", OleDbTypeInteger, HidLedgerID.value, 0);
    fnCallWS("VoucherService", strparam, "GetGSTNo", fnGSTNo)
}
            
function fn_ClosingBal()
{
    fnGetGridElements();
    strParam  = fnconcat("LedgerID" , OleDbTypeVarChar  ,txtLedger_ID.value,1);
    strParam += fnconcat("VCType" , OleDbTypeInteger  ,ddACType_Id.value,1);
    strParam += fnconcat("Debit" , OleDbTypeInteger  ,txtDebit.value,1);
    strParam += fnconcat("Credit" , OleDbTypeInteger  ,txtCredit.value,0);

    fnCallWS("VoucherService",strParam,"GetItemData",fndirectresult)
}
            
function fndirectresult(result)
{
    
    fnGetGridElements();
    fnTruncateDecimal(txtClosing);
    hidUpCredit.value="0";
    hidUpDebit.value="0";
    //txtCredit.value="";
    //txtDebit.value="";

    txtClosing.value=result;
    hidClosing.value=result;

    fnTruncateDecimal(txtClosing);
    fnreplacezero(txtClosing);
    if (ddACTypeId.value == "1") {
        fnChange(3)
    }
    else {
        fnChange(2)
    }
    postBackHiddenField(ctrlBasestr+"Hidclearboxes");
}

function fnGSTNo(result) {
    
    fnElements();

    if (hidGSTNoFlag.value == "0") {
        if (txtGSTNo.value.trim() !== "" && result !== "") {
            // Both are not empty → clear the textbox
            txtGSTNo.value = "";
        } else if (txtGSTNo.value.trim() === "" && result !== "") {
            // If textbox is empty and result is not empty → assign it
            txtGSTNo.value = result;
        }
        hidGSTNoFlag.value = "1";
    }
}

        
function fnLed()
{
    fnElements();
    fnGetGridElements();
    txt_Param=document.getElementById(Gridctrlstr+"txt_LedgerName_webfnparam");
    
    if(cbo_VoucherType.value=="-1")
    {
        alert("Voucher Type")
        return false;
    }
    else
    {
        var strsplit=cbo_VoucherType.value;
        var strvtype=strsplit.split(":");
        txt_Param.value="," + ddACType_Id.value + "," + strvtype[0];
        
    }
}            

function clearboxes()
{
    fnGetGridElements();
    txtDebit.value="";
    txtCredit.value="";
}

function validatepartnumber()
{
    return fnLed();
}
    
    
function fnSubGridClear()
{
    lblQtyErrMsg = document.getElementById(ctrlBasestr + "lblQtyErrMsg");
    lblQtyErrMsg.value = "";
    pnlCostCentre=document.getElementById(ctrlBasestr+"pnlCostCentre");
    pnlCostCentre.style.display = "none";
}
    
function fnSubGridAdd()
{
    fnGetGridElements();
    var grdCostCentre=document.getElementById(ctrlBasestr+"grdCostCentre");
    var strerrmsg="";
    var txtCostAmt="0.00";
    var txt_CstAmt="0.00";
    HidFillRefPopUp.value="1";
    
    if (grdCostCentre !=null)
    {
        for(inti=0;inti<=grdCostCentre.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdCostCentre_ctl0";
            else
                strPrefix="grdCostCentre_ctl";

            txtCostAmt=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtAmount");
            txt_CstAmt=parseFloat(txt_CstAmt)+parseFloat(txtCostAmt.value);
            
            UsrCtrlCostCentre=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_txtsearch");
            UsrCtrlCostCentreID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_id");
            
            if((trimAll(UsrCtrlCostCentreID.value)=="") || (trimAll(UsrCtrlCostCentreID.value)=="0"))
                strerrmsg="CostCentre should not be Empty \n";
                    
            if(trimAll(txtCostAmt.value)=="")
                strerrmsg= strerrmsg + "Amount should not be Empty \n";
            
            if (strerrmsg != "")
            {
            
                alert("Enter Valid Data for \n"+ strerrmsg);
                postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");
                return false;
            }
        }
    }
    else
    {
        alert("No CostCentre details found to Add \n");
        return false;
    }

    HidCostDbCrAmt = txt_CstAmt;
    if (HidCostDbCrAmt != HidAllowedDbCr.value)
    {
        alert("CostCentre Total Amount '" + HidCostDbCrAmt  + "' \n Should be Equal with Ledger Amount '" + HidAllowedDbCr.value + "' \n");
        postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
        return false;
    }
    
    if(ddACTypeId.value=="1")
    {
        txtCredit.value= txt_CstAmt;
        txtCredit.value = custRound(txtCredit.value,RatePrecision);
        fnChange(3);
    }
    else if(ddACTypeId.value=="2")
    {
        txtDebit.value= txt_CstAmt;
        txtDebit.value = custRound(txtDebit.value,RatePrecision);
        fnChange(2);
    }
    HidFillRefPopUp.value="0";

    postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
    return true;
}


function fnBillRefGridAdd()
{
    fnGetGridElements();
    var grdBillReference=document.getElementById(ctrlBasestr+"grdBillReference");
    var strerrmsg="";
    var txtBillRefAmt="0.00";
    var txt_RefAmt="0.00";
    HidFillRefPopUp.value="1";
    
    if (grdBillReference !=null)
    {
        for(inti=0;inti<=grdBillReference.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdBillReference_ctl0";
            else
                strPrefix="grdBillReference_ctl";

            txtBillRefAmt=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtAmount");
            txt_RefAmt=parseFloat(txt_RefAmt)+parseFloat(txtBillRefAmt.value);
            UsrCtrlBillReference=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_txtsearch");
            UsrCtrlBillReferenceID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_id");
            ddlRefAgainst=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_ddlRefAgainst");
//            if((trimAll(UsrCtrlBillReferenceID.value)=="") || (trimAll(UsrCtrlBillReferenceID.value)=="0"))
            if (ddlRefAgainst.value!="2")
            {
                if((trimAll(UsrCtrlBillReference.value)=="") || (trimAll(UsrCtrlBillReference.value)=="0"))
                    strerrmsg = "Particulars should not be Empty \n";
            }
            else
            {
                if((trimAll(UsrCtrlBillReferenceID.value)=="") || (trimAll(UsrCtrlBillReferenceID.value)=="0"))
                    strerrmsg = "Particulars should not be Empty \n";
            }
                    
            if(trimAll(txtBillRefAmt.value)=="")
                strerrmsg= strerrmsg + "Amount should not be Empty \n";
            
            if (strerrmsg != "")
            {
            
                alert("Enter Valid Data for \n"+ strerrmsg);
                postBackHiddenField(ctrlBasestr+"HidParticularSessAdd");
                return false;
            }
        } 
    }
    else
    {
        alert("No Bill Reference details found to Add \n");
        return false;
    }

    HidBillRefDbCrAmt = txt_RefAmt;    
    if (HidBillRefDbCrAmt != HidAllowedDbCr.value)
    {
        alert("Bill Reference Total Amount '" + HidBillRefDbCrAmt  + "' \n Should be Equal with Ledger Amount '" + HidAllowedDbCr.value + "' \n");
        postBackHiddenField(ctrlBasestr+"HidParticularSessAdd"); 
        return false;
    }
    
    if(ddACTypeId.value=="1")    
    {
        txtCredit.value= txt_RefAmt;
        txtCredit.value = custRound(txtCredit.value,RatePrecision);
        fnChange(3);
    }    
    else if(ddACTypeId.value=="2")
    {
        txtDebit.value= txt_RefAmt;
        txtDebit.value = custRound(txtDebit.value,RatePrecision);
        fnChange(2);
    }
    HidFillRefPopUp.value="0";
    postBackHiddenField(ctrlBasestr+"HidParticularSessAdd"); 
    return true;
}


function fnCostCentreValidation()
{
    var grdCostCentre=document.getElementById(ctrlBasestr+"grdCostCentre");
    for(inti=0;inti<=grdCostCentre.rows.length;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "grdCostCentre_ctl0";
        else
            strPrefix="grdCostCentre_ctl";
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_webfnparam");
    }
}

function fnCostCentrechange()
{
    var grdCostCentre=document.getElementById(ctrlBasestr+"grdCostCentre");
    var strerrmsg="";
    var txtCostCentre="";

    for(inti=0;inti<=grdCostCentre.rows.length;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "grdCostCentre_ctl0";
        else
            strPrefix="grdCostCentre_ctl";
        
        txtCostCentre=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtCostCentre");
        txtCostCentreID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtCostCentreID");
        UsrCtrlCostCentre=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_txtsearch");
        UsrCtrlCostCentreID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_id");

        txtCostCentre.value = UsrCtrlCostCentre.value;
        txtCostCentreID.value = UsrCtrlCostCentreID.value;
    }
}

function fnCostCentreselected()
{
   
    var grdCostCentre=document.getElementById(ctrlBasestr+"grdCostCentre");
    var strerrmsg="";
    var txtCostCentre="";

    for(inti=0;inti<=grdCostCentre.rows.length-1;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "grdCostCentre_ctl0";
        else
            strPrefix="grdCostCentre_ctl";
        
        txtCostCentre=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtCostCentre");
        txtCostCentreID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtCostCentreID");
        UsrCtrlCostCentre=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_txtsearch");
        UsrCtrlCostCentreID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_id");
        txtCostCentre.value = UsrCtrlCostCentre.value;
        txtCostCentreID.value = UsrCtrlCostCentreID.value;
    }
}

function fnSubGridAddValidation()
{
   
    fnGetGridElements();
    var grdCostCentre=document.getElementById(ctrlBasestr+"grdCostCentre");
    var strerrmsg="";
    var txtCostAmt="0.00";
    var txt_CstAmt="0.00";
    
    if (grdCostCentre !=null)
    {
        for(inti=0;inti<=grdCostCentre.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdCostCentre_ctl0";
            else
                strPrefix="grdCostCentre_ctl";

            txtCostAmt=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtAmount");
            txt_CstAmt=parseFloat(txt_CstAmt)+parseFloat(txtCostAmt.value);
            UsrCtrlCostCentre=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_txtsearch");
            UsrCtrlCostCentreID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlCostCentre_id");
            
            if((trimAll(UsrCtrlCostCentreID.value)=="") || (trimAll(UsrCtrlCostCentreID.value)=="0"))
                strerrmsg="CostCentre should not be Empty \n";
                    
            if(trimAll(txtCostAmt.value)=="")
                strerrmsg= strerrmsg + "Amount should not be Empty \n";
            
            if (strerrmsg != "")
            {
            
                alert("Enter Valid Data for \n"+ strerrmsg);
                postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");
                return false;
            }
        } 
    }

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        return false;
    }
    else
    {
        return true;
    }
}


function fnBillRefAddValidation()
{
   
    fnGetGridElements();
    var grdBillReference=document.getElementById(ctrlBasestr+"grdBillReference");
    var strerrmsg="";
    var txtBillRefAmt="0.00";
    var txt_RefAmt="0.00";
    
    if (grdBillReference !=null)
    {
        for(inti=0;inti<=grdBillReference.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdBillReference_ctl0";
            else
                strPrefix="grdBillReference_ctl";
                
                
            txtBillRefAmt=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtAmount");
            txt_RefAmt=parseFloat(txt_RefAmt)+parseFloat(txtBillRefAmt.value);
            UsrCtrlBillReference=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_txtsearch");
            UsrCtrlBillReferenceID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_id");
            
//            if((trimAll(UsrCtrlBillReferenceID.value)=="") || (trimAll(UsrCtrlBillReferenceID.value)=="0"))
            if((trimAll(UsrCtrlBillReference.value)=="") || (trimAll(UsrCtrlBillReference.value)=="0"))
                strerrmsg="particulars should not be Empty \n";
                    
            if(trimAll(txtBillRefAmt.value)=="")
                strerrmsg= strerrmsg + "Amount should not be Empty \n";
            
            if (strerrmsg != "")
            {
            
                alert("Enter Valid Data for \n"+ strerrmsg);
                postBackHiddenField(ctrlBasestr+"HidParticularSessAdd");
                return false;
            }
            
        } 
    }

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        return false;
    }
    else
    {
        return true;
    }
}


function fnBillReferenceValidation()
{
    var grdBillReference=document.getElementById(ctrlBasestr+"grdBillReference");
    ddACTypeId = document.getElementById(Gridctrlstr + "dd_ACTypeId");
    
    for(inti=0;inti<=grdBillReference.rows.length;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "grdBillReference_ctl0";
        else
            strPrefix="grdBillReference_ctl";

        ddlRefAgainst = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_ddlRefAgainst");
        
        if (ddlRefAgainst !=null)
        {
            txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_webfnparam");
            txtParam.value=",'" + txtLedgerID.value + "'," + ddlRefAgainst.value + "," + ddACTypeId.value;
        }
    }
}

function fnBillRefSelected()
{
   
    var grdBillReference=document.getElementById(ctrlBasestr+"grdBillReference");
    var strerrmsg="";

    for(inti=0;inti<=grdBillReference.rows.length-1;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "grdBillReference_ctl0";
        else
            strPrefix="grdBillReference_ctl";
        
        txtParticularsName=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtParticularsName");
        txtParticularsID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtParticularsID");
        txtExtVoucherID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtExtVoucherID");
        txtExtVoucherTypeID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtExtVoucherTypeID");
        UsrCtrlBillReference=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_txtsearch");
        UsrCtrlBillReferenceID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_id");
        txtAmount=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtAmount");
        txtParticularsName.value = UsrCtrlBillReference.value;
//        txtParticularsID.value = UsrCtrlBillReferenceID.value;
//        fnreplacezero(txtParticularsID.value);
        
        var strRefDetSplit=UsrCtrlBillReferenceID.value;
        if(strRefDetSplit!="")
        {
            var strRefDet=strRefDetSplit.split("^");
            
            if(fnIsValidNumber(strRefDet[1])==true)
            {
                if (strRefDet[0] == "0")
                    txtParticularsID.value=UsrCtrlBillReference.value;
                else
                    txtParticularsID.value=strRefDet[0];
                    
                txtExtVoucherID.value=strRefDet[0];
                txtExtVoucherTypeID.value=strRefDet[1];
                txtAmount.value=strRefDet[2];
            }
        }
    }
}

function fnBillRefchange()
{
    var grdBillReference=document.getElementById(ctrlBasestr+"grdBillReference");
    var strerrmsg="";

    for(inti=0;inti<=grdBillReference.rows.length;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "grdBillReference_ctl0";
        else
            strPrefix="grdBillReference_ctl";
            
        txtExtVoucherTypeID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtExtVoucherTypeID");
        txtExtVoucherID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtExtVoucherID");
        txtParticularsName=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtParticularsName");
        txtParticularsID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtParticularsID");
        UsrCtrlBillReference=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_txtsearch");
        UsrCtrlBillReferenceID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlBillReference_id");
        txtAmount=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtAmount");
                
        //        txtExtVoucherID.value = UsrCtrlBillReferenceID.value;

        var strRefDetSplit=UsrCtrlBillReferenceID.value;
        
        if(strRefDetSplit!="")
        {
            var strRefDet=strRefDetSplit.split("^");
            
            if(fnIsValidNumber(strRefDet[0])==true)
            {
                if (strRefDet[0] == "0")
                    txtParticularsID.value=UsrCtrlBillReference.value;
                else
                    txtParticularsID.value=strRefDet[0];
                    
                txtExtVoucherID.value=strRefDet[0];
            }
        }        
        
        txtParticularsName.value = UsrCtrlBillReference.value;
//        txtParticularsID.value = UsrCtrlBillReferenceID.value;
                
        fnreplacezero(txtParticularsID.value);
        if (txtParticularsID.value=="")
        {
            txtExtVoucherTypeID.value ="";
            txtParticularsID.value="0";
        }
              
    }
}

function fnBillRefGridClear()
{
    lblRefErrMsg=document.getElementById(ctrlBasestr+"lblRefErrMsg");        
    lblRefErrMsg.value ="";
    pnlBillReference=document.getElementById(ctrlBasestr+"pnlBillReference");
    pnlBillReference.style.display="none";
 //  postBackHiddenField(ctrlBasestr+"HidclearBillRef");
}

function fnBillRefGrid() {
    lblRefErrMsg = document.getElementById(ctrlBasestr + "lblRefErrMsg");
    lblRefErrMsg.value = "";
    pnlBillReference = document.getElementById(ctrlBasestr + "pnlBillReference");
    pnlBillReference.style.display = "none";
     postBackHiddenField(ctrlBasestr+"HidclearBillRef");
}



//function fnchng(t,obj) 
//{
//    var CellValue, cell, tj;
//    var table = document.getElementById('<%=grdBillReference.ClientID %>');
//    cell = document.getElementById('<%=grdBillReference.ClientID %>').rows[parseInt(t) + 2].cells[1];
//    tj = cell.innerHTML;
//    alert(tj);
//}
