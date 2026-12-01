var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          

    var Hid_PopUp;
    var txt_Date;
    var txt_Amount;
    var hid_total=0;
    var totalreceived;
    var txt_UnAdjAmt;
    var txt_Amount;
    var ddACTypeId;
    var ddACType_Id;

    var ddVTypeId;
    var ddVType_Id;
    var txtBillNo;
    var txtBillNoID;
    var txtBillAmount;
    var txtPrevPayment;
    var txtPrevBalance;
    var txtCurrPayment;
    var txtNewBalance;
    var txtAdjustmentdate;
    var txtPaymentDetailId;
    var txtDelFlg;
    var txt_SupplierBillNo;
 
        function fnGetGridElements()
        {
            ddVTypeId=document.getElementById(PageGridCtrl+"dd_VTypeId");
            ddVType_Id=document.getElementById(PageGridCtrl+"dd_VType_Id");
            ddACType_Id=document.getElementById(PageGridCtrl+"dd_VType_Id");
            txtBillNo=document.getElementById(PageGridCtrl+"txt_BillNo_txtsearch");
            txtBillNo_ID=document.getElementById(PageGridCtrl+"txt_BillNo_id");
            txtBillNoID=document.getElementById(PageGridCtrl+"txt_BillNoID");
            txtBillAmount=document.getElementById(PageGridCtrl+"txt_BillAmount");
            txtPrevPayment=document.getElementById(PageGridCtrl+"txt_PrevPayment");
            txtPrevBalance=document.getElementById(PageGridCtrl+"txt_PrevBalance");
            txtCurrPayment=document.getElementById(PageGridCtrl+"txt_CurrPayment");
            txtNewBalance=document.getElementById(PageGridCtrl+"txt_NewBalance");
            txtAdjustmentdate=document.getElementById(PageGridCtrl+"txt_Adjustmentdate");               
            txtPaymentDetailId=document.getElementById(PageGridCtrl+"txt_PaymentDetailId");
            txtDelFlg=document.getElementById(PageGridCtrl+"txt_DelFlg");
            gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
            txt_Amount = document.getElementById(pageCtrlBaseStr + "txtAmount");
            txt_SupplierBillNo = document.getElementById(PageGridCtrl + "txt_SupplierBillNo");
        }

        function fnGridValidate()
        {
            var strerrmsg="";
            fnGetGridElements();
            fnElements();
            fnGridBtnCtrl(false, pageCtrlStr);
            
               if(fnRestrictSplChars()==false)
                    return false;
            
            if(trimAll(hid_SupplierID.value)=="")
                strerrmsg+="Supplier Name\n";
                
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value=""; 
                
            if(trimAll(txtAmount.value)=="") 
                strerrmsg+="Amount\n";
                
            if(trimAll(txtBillNo_ID.value)=="") 
                strerrmsg+="Bill No\n";
                
            if(trimAll(txtBillNo_ID.value)!="") 
                if(trimAll(txtBillAmount.value)=="") 
                    strerrmsg+="Bill Amount\n";
            
            if(fnIsValidNumber(txtCurrPayment.value)==false)
                txtCurrPayment.value="";
            
            if(trimAll(txtCurrPayment.value)=="" || parseFloat(txtCurrPayment.value)<=0) 
                strerrmsg+="Current Payment must be greater than zero\n";

            if(parseFloat(txtCurrPayment.value) > parseFloat(txtPrevBalance.value))
                strerrmsg+="Current Payment must be <= PrevBalance Amount\n"; 
    
            if(parseFloat(txtCurrPayment.value) > parseFloat(txtAmount.value))
                strerrmsg+="Current Payment must be <= Amount\n"; 
        
            if((parseFloat(txtAmount.value) - (parseFloat(hid_Gridtotal.value) + parseInt(txtOpeningAmount.value)))< parseFloat(txtCurrPayment.value))
                strerrmsg+="Total Current Payment must be <= Amount( " + (parseFloat(txtAmount.value) - (parseFloat(hid_Gridtotal.value) + parseInt(txtOpeningAmount.value))) + " )\n";
            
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
        
        
        function fnChange(flag)
        {
            var strerrmsg="";
            fnGetGridElements();
            
            if(flag==1)
            {
                if(ddVTypeId.value=="-1")
                    strerrmsg+="Purchase Type";
                    
                if(ddVTypeId.value!="-1")
                    ddVType_Id.value=ddVTypeId.value;
                    
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                if(strerrmsg=="")
                {
                    fnclearCtrl();
                    return true;
                }
            }
            if(flag==2)
            {
                if(fnIsValidNumber(txtCurrPayment.value)==false)
                    txtCurrPayment.value="";
                
                if(trimAll(txtCurrPayment.value)=="") 
                    strerrmsg+="Current Payment must be greater than zero\n";
                
                //                        if(parseFloat(txtCurrPayment.value)==0)
                //                            strerrmsg+="Current Payment must be greater than zero\n";  
                txtNewBalance.value=0;
                
                if(parseFloat(txtCurrPayment.value) > parseFloat(txtPrevBalance.value))
                    strerrmsg+="Current Payment must be <= PrevBalance Amount\n";  
                
                if(parseFloat(txtCurrPayment.value)!=0) 
                    txtNewBalance.value=txtPrevBalance.value - txtCurrPayment.value;
                
                txtCurrPayment.value=custRound(txtCurrPayment.value,RatePrecision);
                txtNewBalance.value=custRound(txtNewBalance.value,RatePrecision);
                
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
        }

        function fnSelectItem()
        {
            
            fnGetGridElements();
            var strerrmsg="";
            hid_SupplierID=document.getElementById(pageCtrlBaseStr+"hid_SupplierID");

            if(trimAll(hid_SupplierID.value)=="")
                strerrmsg+="Supplier \n";
                
            if(trimAll(txtBillNo_ID.value)=="")
                strerrmsg+="Bill Number\n";
            
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            else
            {
                var strno = txtBillNo.value;
                var strnosplit = strno.split("/")
                
                if(strnosplit[1]!=null)
                {
                    txtBillNo.value=strnosplit[0];
                }
                txtBillNoID.value=txtBillNo_ID.value;
                strParam =fnconcat("PurType" , OleDbTypeInteger  ,ddVType_Id.value,1);
                strParam +=fnconcat("BillID" , OleDbTypeBigInt  ,txtBillNo_ID.value,0);
                fnCallWS("PaymentService",strParam,"fn_GetBillData","fn_RetBillDet")
            }
        }
            
        function fn_RetBillDet(result)
        {
            fnGetGridElements();
            var stritemdet = result;
            var stritems = stritemdet.split("^");
            
            if (stritems.length !=0)
            {
                
                txtBillAmount.value =custRound(stritems[0],RatePrecision);
                txtPrevPayment.value =custRound(stritems[1],RatePrecision);
                txtPrevBalance.value =custRound(stritems[2],RatePrecision);
                txtAdjustmentdate.value = stritems[3];
                txt_SupplierBillNo.value = stritems[4];
                
                fnreplacezero(txtBillAmount);
//                fnreplacezero(txtPrevPayment);
//                fnreplacezero(txtPrevBalance);
            }
        }
                  
        function fnAutoFill()
        {
            fnElements();
            var strerrmsg="";

            if(trimAll(hid_SupplierID.value)=="")
            strerrmsg+="Supplier Name\n";

            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";  
            
            if(trimAll(txtAmount.value)=="" || parseFloat(txtAmount.value)<=0 ) 
                strerrmsg+="Amount\n";

            if(strerrmsg!="")
            {
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
            }
            else
            {
            postBackHiddenField(pageCtrlBaseStr+'Hidtesting'); 
            return true;
            }
        }

        function fnvalidateBillNo()
        {            
            fnElements();
            fnGetGridElements();        
            var strerrmsg = "";
            if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
            {
                strerrmsg+="Supplier \n";       
            }
            
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value=""; 
                
            if(trimAll(txtAmount.value)=="")
                strerrmsg+="Amount\n"; 

            if (strerrmsg != "")
            {
                alert("Enter following details\n" + strerrmsg);
                if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
                {
                    document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
                }
            return false;
            }
            else
            {       
                txt_Param = document.getElementById(PageGridCtrl+"txt_BillNo_webfnparam")
                txt_Param.value=",'" + hid_SupplierID.value + "','"+ ddVType_Id.value  + "','" + txtDate.value + "'";
                return true;
            }
        }
        
        function fnclearCtrl()
        {
            txtBillNo.value="";
            txtBillNo_ID.value="";
            txtBillNoID.value = "";
            txt_SupplierBillNo.value = "";
            txtBillAmount.value="";
            txtPrevPayment.value="";
            txtPrevBalance.value="";
            txtCurrPayment.value="";
            txtNewBalance.value="";
            txtAdjustmentdate.value="";
        }
                      