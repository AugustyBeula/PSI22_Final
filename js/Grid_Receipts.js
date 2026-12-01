var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          
  
    var txtBillNo;
    var txtBillNo_ID;
    var txtBillNoID;
    var txtBillAmount;
    var txtPrevCollected;
    var txtPrevBalance;
    var txtCurrCollected;
    var txtNewBalance;
    var lblMsg;
    var gv_ID;
    var txtReceiptDetailId;
    var txtDelFlg;
    var Hid_PopUp;
    var txt_Date;
    var txt_Amount;
    var hid_total=0;
    var totalreceived;
    var txt_UnAdjAmt;
    var txt_Amount;
    var txtAdjustmentdate;
    var Textamt;

        function fnGetGridElements()
        {
            txtBillNo=document.getElementById(PageGridCtrl+"txt_BillNo_txtsearch");
            txtBillNo_ID=document.getElementById(PageGridCtrl+"txt_BillNo_id");
            txtBillNoID=document.getElementById(PageGridCtrl+"txt_BillNoID");
            txtBillAmount=document.getElementById(PageGridCtrl+"txt_BillAmount");
            txtPrevCollected=document.getElementById(PageGridCtrl+"txt_PrevCollected");
            txtPrevBalance=document.getElementById(PageGridCtrl+"txt_PrevBalance");
            txtCurrCollected=document.getElementById(PageGridCtrl+"txt_CurrCollected");
            txtNewBalance=document.getElementById(PageGridCtrl+"txt_NewBalance");
            txtReceiptDetailId=document.getElementById(PageGridCtrl+"txt_ReceiptDetailId");
            txtDelFlg=document.getElementById(PageGridCtrl+"txt_DelFlg");
            gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
            txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
            hid_total=document.getElementById(pageCtrlBaseStr+"hidtotal");
            txt_UnAdjAmt=document.getElementById(pageCtrlBaseStr+"txtUnAdjAmt");
            txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
            txtAdjustmentdate=document.getElementById(PageGridCtrl+"txt_Adjustmentdate");
        }
        
        function fnGridValidate()
        {
            var strerrmsg="";
            fnGetGridElements();
            fnElements();
            fnGridBtnCtrl(false, pageCtrlStr);

               if(fnRestrictSplChars()==false)
                    return false;
            
            if(fnIsValidNumber(txt_Amount.value)==false)
                txt_Amount.value="";
            
            if(trimAll(txt_Amount.value)=="")
                strerrmsg+="Amount\n"; 
            
            if(trimAll(txt_CustomerID.value)=="")
                strerrmsg+="Customer Name\n";   
            
            if(trimAll(txtBillNo_ID.value)=="") 
                strerrmsg+="Bill No\n";
            
            if(trimAll(txtBillNo_ID.value)!="") 
                if(trimAll(txtBillAmount.value)=="") 
                    strerrmsg+="Bill Amount\n";
            
            if(fnIsValidNumber(txtCurrCollected.value)==false)
                txtCurrCollected.value="";
            
            if(trimAll(txtCurrCollected.value)=="" || parseFloat(txtCurrCollected.value)<=0) 
                strerrmsg+="Current Collected must be greater than zero\n";
            
            if(parseFloat(txtCurrCollected.value) > parseFloat(txtPrevBalance.value))
                strerrmsg+="Current Collected must be Less than PrevBalance Amount\n"; 
            
            if(parseFloat(txtCurrCollected.value) > parseFloat(txt_Amount.value))
                strerrmsg+="Current Collected must be Less than Amount\n"; 
            
            if((parseFloat(txt_Amount.value) - (parseFloat(hid_Gridtotal.value) + parseFloat(hid_OnBeGridtot.value) + parseFloat(txtOpeningAmount.value)))< parseFloat(txtCurrCollected.value))
                strerrmsg+="Total Current Collected must be Less than Amount (" + (parseFloat(txt_Amount.value) - (parseFloat(hid_Gridtotal.value) + parseFloat(hid_OnBeGridtot.value) + parseFloat(txtOpeningAmount.value))) +" )\n"; 
            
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
            
            if(fnIsValidNumber(txtCurrCollected.value)==false)
                txtCurrCollected.value="";
            
            if(parseFloat(txtCurrCollected.value)=="")
                strerrmsg+="Current Collected must be greater than zero\n";  
            
            txtNewBalance.value=0;
            
            if(parseFloat(txtCurrCollected.value) > parseFloat(txtPrevBalance.value))
                strerrmsg+="Current Collected must be Less than PrevBalance Amount\n";  
            else if(parseFloat(txtCurrCollected.value)!=0) 
                txtNewBalance.value=txtPrevBalance.value - txtCurrCollected.value;
            
            txtCurrCollected.value=custRound(txtCurrCollected.value,RatePrecision);
            txtNewBalance.value=custRound(txtNewBalance.value,RatePrecision);
            txtPrevCollected.value=custRound(txtPrevCollected.value,RatePrecision);
            txtBillAmount.value=custRound(txtBillAmount.value,RatePrecision);
            txtPrevBalance.value=custRound(txtPrevBalance.value,RatePrecision);
            
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            else
            {
                return true;
            }
        }
        
        function fnSelectItem()
        {
            fnGetGridElements();
            
            if(trimAll(txtBillNo.value)=="")
            {  
                alert("Enter Bill Number");
                return false;
            }
            else
            {  
                fnElements();
                fnGetGridElements();
                
                if (fnvalidateBillNo()==false) 
                {
                    return false;
                }
                else
                { 
//                    var strno = txtBillNo.value;
//                    var strnosplit = strno.split("/")
//                    
//                    if(strnosplit[1]!=null)
//                    {
//                        txtBillNo.value=strnosplit[0];
//                    }
                    
                    txtBillNoID.value=txtBillNo_ID.value;
                    strParam =fnconcat("BillID" , OleDbTypeBigInt  ,txtBillNo_ID.value,0);
                    fnCallWS("ReceiptService",strParam,"fn_GetBillData","fn_RetBillDet")
                }
            }
        }
        
        function fn_RetBillDet(result)
        {
            fnGetGridElements();
            var stritemdet = result;
            var stritems = stritemdet.split("^");
            
            if (stritems.length !=0)
            {
                txtBillAmount.value = stritems[0];
                txtPrevCollected.value = stritems[1];
                txtPrevBalance.value = stritems[2];
                txtAdjustmentdate.value = stritems[3];
                
                fnreplacezero(txtBillAmount);
                fnreplacezero(txtPrevCollected);
                fnreplacezero(txtPrevBalance);

                txtPrevCollected.value=custRound(txtPrevCollected.value,RatePrecision);
                txtBillAmount.value=custRound(txtBillAmount.value,RatePrecision);
                txtPrevBalance.value=custRound(txtPrevBalance.value,RatePrecision);
                
                fnreplacezero(txtBillAmount);
                fnreplacezero(txtPrevCollected);
                fnreplacezero(txtPrevBalance);
                
                if (trimAll(txtBillNo.value)=="0") 
                    alert("Receipt Voucher Doesn't Existing for this Customer");
            }
        }
        
        function fnAutoFill()
        {
            var strerrmsg="";
            fnGetGridElements();
            fnElements();

            //if(trimAll(hid_Receiptid.value)!='' && trimAll(hid_Receiptid.value)!="0")
            //{
            //if(confirm("ReFill Grid to Existing Data will be Deleted")==true)
            //{

            //return true;
            //}
            //else
            //{
            //return false;
            //}
            //}
            //else
            //{
            if(fnIsValidNumber(txt_Amount.value)==false)
                txt_Amount.value="";
                
            if(trimAll(txt_Amount.value)=="")
            strerrmsg+="Amount\n"; 

            if(trimAll(txt_CustomerID.value)=="")
            strerrmsg+="Customer Name\n";   

            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
                return false;
            }
                postBackHiddenField(pageCtrlBaseStr+'Hidtesting'); 
                return true;
            //            }
        }
        
        function fnvalidateBillNo()
        {
            fnElements();
            fnGetGridElements();        
            var strerrmsg = "";
            
            if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
            {
                strerrmsg+="Customer\n";       
            }
          
            if(fnIsValidNumber(txt_Amount.value)==false)
                txt_Amount.value="";
                
            if(trimAll(txt_Amount.value)=="")
                strerrmsg+="Amount\n"; 
            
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
                txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                var strParam="";
                txt_Param = document.getElementById(PageGridCtrl+"txt_BillNo_webfnparam")
                txt_Param.value=",'" + txt_CustomerID.value + "','" + txt_reqdt.value +"'";
                return true;
            }
        }
 