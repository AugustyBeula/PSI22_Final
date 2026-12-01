  var strService="PaymentService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlsStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var hidflag;
var hid_id;
var hid_Date;
var hid_Year;
var hid_total;
var hid_SupplierID;
var cboType;
var cboAdjustmentType;
var txtVoucherNo;
var txtDate;
var btnDate;
var txtReference;
var txtSupplier;
var chkCash;
var chkCheque;
var chkDD;
var txtChequeNo;
var cboBankBook;
var txtChqDate;
var btnChqDate;
var txtAmount;
var cboAgainst;
var txtUnAdjAmt;
var txtNarration;
var pnlCheque;     
var lblAdjtype;
var pnlCheck;
var btnAutoFill;
var btnSearch;
var btnNew;
var lblagainst;
var btn_Item;
var lblError;
var hid_ChkAgainst;
var divChqdt;
var hid_SetFocus;
var hid_AODate;
var txtPaidThourgh;
var ExecutiveSearchID;
var ExecutiveSearchName;
var lblReconsileDate;
var scount;
var sindex;
var chkBankTr;
var txtOpeningAmount;
var hid_Gridtotal;
var hid_BankBook1;
var hid_branch;
var divdt;
var lblStatus;

        function fnElements()
            {    
           
                hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
                hid_Date=document.getElementById(pageCtrlBaseStr+"hid_Date");
                hid_Year=document.getElementById(pageCtrlBaseStr+"hid_Year");
                hid_total=document.getElementById(pageCtrlBaseStr+"hid_total");
                cboType=document.getElementById(pageCtrlBaseStr+"cboType");
                cboAdjustmentType=document.getElementById(pageCtrlBaseStr+"cboAdjustmentType");
                txtVoucherNo=document.getElementById(pageCtrlBaseStr+"txtVoucherNo");
                txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
                btnDate=document.getElementById(pageCtrlBaseStr+"btnDate");
                txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");
                txtSupplier=document.getElementById(pageCtrlBaseStr+"txtSupplier");
                chkCash=document.getElementById(pageCtrlBaseStr+"chkCash");
                chkCheque=document.getElementById(pageCtrlBaseStr+"chkCheque");
                chkDD=document.getElementById(pageCtrlBaseStr+"chkDD");
                chkBankTr=document.getElementById(pageCtrlBaseStr+"chkBankTr");
                txtChequeNo=document.getElementById(pageCtrlBaseStr+"txtNo");
                hid_BankBook1=document.getElementById(pageCtrlBaseStr+"hid_BankBook1");
                cboBankBook=document.getElementById(pageCtrlBaseStr+"cboBankBook");
                txtChqDate=document.getElementById(pageCtrlBaseStr+"txtChqDate");
                btnChqDate=document.getElementById(pageCtrlBaseStr+"btnChqDate");
                txtAmount=document.getElementById(pageCtrlBaseStr+"txtAmount");
                cboAgainst=document.getElementById(pageCtrlBaseStr+"cboAgainst");
                txtUnAdjAmt=document.getElementById(pageCtrlBaseStr+"txtUnAdjAmt");
                txtNarration=document.getElementById(pageCtrlBaseStr+"txtNarration");
                pnlCheque=document.getElementById(pageCtrlBaseStr+"pnlCheque");
                lblAdjtype=document.getElementById(pageCtrlBaseStr+"lblAdjtype");
                pnlCheck=document.getElementById(pageCtrlBaseStr+"pnlCheck");
                hid_SupplierID=document.getElementById(pageCtrlBaseStr+"hid_SupplierID");
                btnAutoFill=document.getElementById(pageCtrlBaseStr+"btnAutofill");
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
                btnNew=document.getElementById(pageCtrlBaseStr+"btnNew");
                lblagainst=document.getElementById(pageCtrlBaseStr+"lblagainst");
                btn_Item=document.getElementById(ctrlstrgridbtn+"btn_Item");
                lblError=document.getElementById(pageCtrlBaseStr+"lblError");
                hid_ChkAgainst=document.getElementById(pageCtrlBaseStr+"hid_ChkAgainst");
                divChqdt=document.getElementById(pageCtrlBaseStr+"divChqdt");
                hid_SetFocus=document.getElementById(pageCtrlBaseStr+"hid_SetFocus");
                hid_AODate=document.getElementById(pageCtrlBaseStr+"hid_AODate");
                txtPaidThourgh=document.getElementById(pageCtrlBaseStr+"txtPaidThourgh");
                ExecutiveSearchID=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id");
                ExecutiveSearchName=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch");
                lblReconsileDate=document.getElementById(pageCtrlBaseStr+"lblReconsileDate");
                btnCheqPrint=document.getElementById(pageCtrlBaseStr+"btnCheqPrint");
                hidflag = document.getElementById(pageCtrlBaseStr+"hidflag");
                txtOpeningAmount=document.getElementById(pageCtrlBaseStr+"txtOpeningAmount");
                hid_Gridtotal=document.getElementById(pageCtrlBaseStr+"hid_Gridtotal");
                hid_branch = document.getElementById(pageCtrlBaseStr + "hid_branch");
                divdt = document.getElementById(pageCtrlBaseStr + "divdt");
                lblStatus = document.getElementById(pageCtrlBaseStr + "lblStatus");
                hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
        }
          
//          function fncashdel()
//          {
//          
//                fnElements();
//                if(chkCash.checked==true)
//               {
//                    txtChequeNo.disabled=true;
//                    if(divChqdt!=null)
//                    divChqdt.style.display="none";
//                    cboBankBook.disabled=true;
//                    txtChequeNo.value="";
//                   cboBankBook .value="-1";
////                    if(hid_id.value=="" || hid_id.value==0)
////                        cboBankBook.value="-1";
//                    txtChqDate.value="";
//               }
//             }

               
        function fnchequedel()
            {   
                fnElements();
//                if(chkCash.checked==true)
//                    pnlCheque.style.display="none";
//                else
//                    pnlCheque.style.display="table-cell";
//                //    alert(hid_id.value);
//                    if(trimAll(hid_id.value)!='' && trimAll(hid_id.value)!="0")
//                    {
//                        chkCash.disabled=true;
//                        chkCheque.disabled=true;
//                        chkDD.disabled=true;
//                    }
//                    else
//                     {
//                        chkCash.disabled=false;
//                        chkCheque.disabled=false;
//                        chkDD.disabled=false;
//                    }
                if(chkCash.checked==true)
               {
                    txtChequeNo.disabled=true;
                    if(divChqdt!=null)
                    divChqdt.style.display="none";
                    cboBankBook.disabled=true;
                    txtChequeNo.value="";
                    cboBankBook.value="-1";
//                    if(hid_id.value=="" || hid_id.value==0)
//                        cboBankBook.value="-1";
                    txtChqDate.value="";
                    btnCheqPrint.style.display="none" 
               }
               else if(chkCheque.checked==true)
               {
               
                    txtChequeNo.disabled=false;
                    if(divChqdt!=null)
                    divChqdt.style.display="table-cell";
//                    if (hid_branch.value == 1)
//                    {
                    cboBankBook.disabled=false;
//                    }
//                    else 
//                    {
//                    cboBankBook.disabled=true ;
//                    }
                    
                    if(cboBankBook.options.length==2)
                    {
                        cboBankBook.selectedIndex=1;
                        cboBankBook.disabled=true;
                    }
                   else 
                    {
                        cboBankBook.value=hid_BankBook1.value;
                        if (hid_branch.value == 1)
                        {
                        cboBankBook.disabled=false ;
                        }
                         else 
                        {
                        cboBankBook.disabled=true ;
                        }
                    }
                    
                   hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
                   if (hid_id.value>0){
                         btnCheqPrint.style.display="none";
                        }
                }
                else if(chkDD.checked==true)
               {
                    txtChequeNo.disabled=false;
                    if(divChqdt!=null)
                    divChqdt.style.display="table-cell";
                    cboBankBook.disabled=false;
                    
                    if(cboBankBook.options.length==2)
                    {
                        cboBankBook.selectedIndex=1;    
                        cboBankBook.disabled=true
                    }
                    else 
                       {
                        cboBankBook.value=hid_BankBook1.value;
                         if (hid_branch.value == 1)
                        {
                        cboBankBook.disabled=false ;
                        }
                         else 
                        {
                        cboBankBook.disabled=true ;
                        }
                    }
//                       if(cboBankBook.options.length>2)
//                    {
//                        cboBankBook.selectedIndex=1;
//                        cboBankBook.disabled=false ;
//                    }
//                    hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
//                    if (hid_id.value>0){
//                         btnCheqPrint.style.display="table-cell";
//                        }
                      btnCheqPrint.style.display="none" 


//                    else
//                    cboBankBook.value = "-1";
//                    
//                    scount=cboBankBook.length;
//                   if(scount<=2)
//                   {
//                   cboBankBook.selectedIndex="1";
//                   cboBankBook.disabled=false;
//                   return false;
//                   }
//                   else if(scount>=2)
//                   {
//                   cboBankBook.value ="-1";
//                   cboBankBook.disabled=false;
//                   return false;
//                   }
//                    if(cboBankBook.items.count <= 2)
//                         {
//                             cboBankBook.value="1";
//                             cboBankBook.disabled=false;

//                             else if(cboBankBook.items.count >= 2)
//                             cboBankBook.value="-1";
//                             cboBankBook.disabled=false;
//                         }

//                    else
//                    cboBankBook.value="-1";
//                    if(hid_id.value=="" || hid_id.value==0)
//                        cboBankBook.value="-1"
               }
                else if(chkBankTr.checked==true)
               {
                    txtChequeNo.disabled=false;
                    if(divChqdt!=null)
                    divChqdt.style.display="table-cell";
                    cboBankBook.disabled=false;
                    
                    if(cboBankBook.options.length==2)
                    {
                        cboBankBook.selectedIndex=1;
                        cboBankBook.disabled=true;
                    }
                         else 
                       {
                        cboBankBook.value=hid_BankBook1.value;
                         if (hid_branch.value == 1)
                        {
                        cboBankBook.disabled=false ;
                        }
                         else 
                        {
                        cboBankBook.disabled=true ;
                        }
                    }
//                       if(cboBankBook.options.length>2)
//                    {
//                        cboBankBook.selectedIndex=1;
//                        cboBankBook.disabled=false ;
//                    }
                    
//                   hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
//                   if (hid_id.value>0){
//                       btnCheqPrint.style.display="none";
//                        }
                btnCheqPrint.style.display="none"; 
                }
                
           
            }

 
                    
       function fnAmount()
            {
                var strerrmsg="";
                fnElements();

                if(fnIsValidNumber(txtAmount.value)==false)
                    txtAmount.value=""; 
                
                if(trimAll(txtAmount.value)=="") 
                    strerrmsg+="Amount > 0\n";
                    
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                {
                    txtAmount.value=custRound(txtAmount.value,RatePrecision);
                    document.getElementById(pageCtrlBaseStr+"txtAmount").focus();
                    postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
                    return true;
                }
                
            }
            

function fnOpeningAmount()
            {
              
                var strerrmsg="";
                fnElements();

                
                if(trimAll(hid_Gridtotal.value)=="")
                    hid_Gridtotal.value="0"; 
                    
                if(fnIsValidNumber(txtAmount.value)==false)
                    txtAmount.value=""; 
                
                if(trimAll(txtAmount.value)=="") 
                    strerrmsg+="Amount > 0\n";

                if (trimAll(txtOpeningAmount.value) == "")
                    txtOpeningAmount.value = "0.00";

                    
                if (parseInt(txtAmount.value) < ( parseInt(hid_Gridtotal.value) + parseInt(txtOpeningAmount.value)))
                    strerrmsg+="Opening Amount <= " + (parseInt(txtAmount.value) - ( parseInt(hid_Gridtotal.value) + parseInt(txtOpeningAmount.value))) + "\n";
                    
                if(strerrmsg!="")
                {
                    txtOpeningAmount.value="0.00";
                    txtOpeningAmount.focus();
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                    
                }
                else
                {
                txtUnAdjAmt.value=(parseInt(txtAmount.value) - (parseInt(hid_Gridtotal.value) + parseInt(txtOpeningAmount.value)));
                txtUnAdjAmt.value=custRound(txtUnAdjAmt.value,RatePrecision);
                txtOpeningAmount.value=custRound(txtOpeningAmount.value,RatePrecision);
                return true;
                }
            }
            

function fnAdjtype()
    {
        postBackHiddenField(pageCtrlBaseStr+"hid_LastVoNo");
    }
    
       
       function fntype()
            {
                fnElements();
                
//                if(trimAll(hid_id.value)=="0")
//                {
                if(cboType.value==2)
                    {
                        cboAdjustmentType.style.display="table-cell";
                        lblAdjtype.style.display="table-cell";
                        pnlCheque.style.display="none";
                        pnlCheck.style.display="none";
                        cboAgainst.value=1;
                        cboAgainst.disabled=true;
                        hid_SetFocus.value="1";
                        if(trimAll(hid_id.value)=="0")
                        {
                            txtAmount.value="";
                        postBackHiddenField(pageCtrlBaseStr+"hid_LastVoNo");
                        postBackHiddenField(pageCtrlBaseStr+"hid_against");
                        }
                    }
                else
                    {
                        if(cboAdjustmentType.style.display!="none")
                        cboAdjustmentType.style.display="none";
                        lblAdjtype.style.display="none";
                        pnlCheck.style.display="table-cell";
                        pnlCheque.style.display="table-cell";
                        if(trimAll(hid_id.value)=="0")
                            txtAmount.value="";
////                        if(hid_ChkAgainst.value=="1" && hid_id.value!="0")
////                            cboAgainst.disabled=true;
////                        else
                            cboAgainst.disabled=false;
                        postBackHiddenField(pageCtrlBaseStr+"hid_LastVoNo");
                        //postBackHiddenField(pageCtrlBaseStr+"hid_against");
                    }
//                    }
                if(cboType.value!=2)
                {
                    fnchequedel();
                }
//                if(trimAll(hid_id.value)=="0")
//                    cboType.focus();
                
            }
        function fnagainstgrid()
            {
                postBackHiddenField(pageCtrlBaseStr+"hid_against");
                fntype();
            }
                           
        function fnvalidate()

            { 
                var strerrmsg="";
                fnElements();
                
                if(fnRestrictSplChars()==false)
                  return false;
                                  
                if(trimAll(cboType.value)=="") 
                    strerrmsg+="Type\n";

                if(trimAll(hid_SupplierID.value)=="")
                    strerrmsg+="Supplier Name\n";

                if(fnIsValidNumber(txtAmount.value)==false)
                    txtAmount.value=""; 
                
                if(trimAll(txtAmount.value)=="" || parseFloat(txtAmount.value)<=0) 
                    strerrmsg+="Amount\n";
                
                if(cboAgainst.value=="1")
                if(trimAll(txtUnAdjAmt.value)=="") 
                    strerrmsg+="UnAdjusted Amount\n";
                    
                if (parseInt(txtAmount.value) < ( parseInt(hid_Gridtotal.value) + parseInt(txtOpeningAmount.value)))
                    strerrmsg+="(Total Bill Amount + Opening Amount )must be <= Amount\n";
                    
                if(trimAll(ExecutiveSearchID.value)=="" || trimAll(ExecutiveSearchID.value)=="0")
                    strerrmsg+="Incharge \n";
                    
               //Nathan 21-May-2009  
//                if(gv_ID!=null) 
//                if(gv_ID.rows.length<=1 || gv_ID==null )
//                    strerrmsg+="Payment Details  \n";
               //Nathan 21-May-2009  
                var tr= txtNarration.value.length
                if(tr>1000) 
                    strerrmsg+="Narration length with in 1000 Characters";
                    
                if(trimAll(cboType.value)==1)
                {
                    if(chkCheque.checked!=true)
                    {
                        if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                            if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                                strerrmsg+="Payment Date should be Less than or Equal to Current Date\n";
                            else
                            {
                                var strErrdt=fnChkFinDate(txtDate.value,"Payment");
                                if(strErrdt!="1")
                                    strerrmsg +=strErrdt;
                            }
                    }
                }
                else
                {
                    if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                        if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                        strerrmsg+="Payment Date should be Less than or Equal to Current Date\n";
                        else
                        {
                            var strErrdt=fnChkFinDate(txtDate.value,"Payment");
                            if(strErrdt!="1")
                                strerrmsg +=strErrdt;
                        }
                }
                

                if(trimAll(cboType.value)=="2")
                if(trimAll(cboAdjustmentType.value)=="-1") 
                    strerrmsg+="Adjustment Type\n";
                
                if(trimAll(cboType.value)==1)
                {
                if(chkCash.checked!=true)
                if(trimAll(txtChequeNo.value)=="")
                    strerrmsg+="Cheque No \n";
                                
                if(chkCash.checked!=true)
                if(trimAll(txtChqDate.value)=="")
                    strerrmsg+="Cheque Date\n";
                   
                if(chkCash.checked!=true)
                if(trimAll(cboBankBook.value)=="-1")
                    strerrmsg+="Bank Name \n";    
                }    
                

                /*if(chkCash.checked!=true)
                if(trimAll(hid_Date.value)!="" && trimAll(txtChqDate.value)!="" ) 
                if(fnCompareDt(hid_Date.value,txtChqDate.value)==1)
                    strerrmsg+="Payment Cheque Date should be Greater than or Equal to Current Date\n";*/
                if(trimAll(strerrmsg)=="")
                    {
                        txtAmount.value=custRound(txtAmount.value,RatePrecision);
                        fnreplacezero(txtAmount);
                    }

        if(trimAll(txtDate.value)!="")
        {
            if(fnCompareDt(hid_AODate.value,txtDate.value)==1)
            {
                strerrmsg += "Voucher Date should be Greater than or equal to WEF Date\n";
            }
        }
                if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        return false;
                    }
                else
                    return true;
            }                
                
   function fnOpenPopUp()
     {
            fnElements();
            fnGetGridElements
            
            ddACType_Id=document.getElementById(ctrlstrgridbtn+"dd_VType_Id");
            txtBillNo=document.getElementById(ctrlstrgridbtn+"txt_BillNo_txtsearch");

//            txt_Date=document.getElementById(ctrlBasestr+"txtDate");
            var strerrmsg="";
            if(trimAll(hid_SupplierID.value)=="")
                strerrmsg+="Supplier \n";
                
            if(trimAll(txtDate.value)=="")
                strerrmsg+="Date \n";
                
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value=""; 
                
            if(trimAll(txtAmount.value)=="")
                strerrmsg+="Amount > 0 \n";
                                
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            
            if(ddACType_Id.value==1)
                window.open("../Search/GN_PaymentVoucherSearch.aspx?dtnm=SessPayment&tgnm=sr_PaymentBill&dtfieldnm=BillNo_ID&pkfieldnm=IA00__BillNo_ID&txtfieldnm=" + 'CurrPayment' + "&Supplierid=" + hid_SupplierID.value + "&CurDate='" + txtDate.value + "'&BillNo=" + txtBillNo.value + "&AODate='" + hid_AODate.value + "'" + "^" + hidSessionId.value);
            else
                window.open("../Search/GN_PaymentVoucherSearch.aspx?dtnm=SessPayment&tgnm=sr_PaymentRecepit&dtfieldnm=BillNo_ID&pkfieldnm=IA00__BillNo_ID&txtfieldnm=" + 'CurrPayment' + "&Supplierid=" + hid_SupplierID.value + "&CurDate='" + txtDate.value + "'&BillNo=" + txtBillNo.value + "&AODate='" + hid_AODate.value + "'" + "^" + hidSessionId.value);
            
            return true;              
     }
     
     
        function fnservice()
            {    
                return strService;
            }
            

        function fnSupplierSearch(flag)
            {
                if(flag==1)
                    window.open("../General/GN_SupplierPopup.aspx?pathflag=11"); 
                if(flag==2)
                    window.open("../Masters/Supplier.aspx?popup=1&Suppliername="+document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value); 
                    //window.open("../Masters/Supplier.aspx?popup=1"); 
                if(flag==3)
                    window.open("../Masters/Item.aspx?popup=1"); 
            }
  
        function fnsupplierAssign(result)
            {
                var strsupplierid= result.split(":");
                hidSupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                hidSupplierID.value=strsupplierid[0];
                txt_Supplier.value=strsupplierid[1];
                fnSupplierselected();
                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
            }
  
        function fnSupplierselected()
            {
                fnElements();

               lblError.innerText="";
                if (gv_ID!=null)
                    {  
                        if (gv_ID.rows.length > 1)
                            {
                               /* var r = confirm("Data Entered will be cleared. Do you want to continue?")
                                if (r == true)
                                    {*/
                                        postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
                                        hid_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
                                   /* }
                                else
                                    {
                                        return false;
                                    }*/
                            }   
                        else
                            {
                                hid_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
                            }

                    } 
                hid_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
            }
 
        
           function CallWebMethod(methodType)
            {
              
                 lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                             
                 fnElements();
                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                                ModeFlag=true;
                                strparam = fnconcat("PaymentID" , OleDbTypeBigInt ,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_Year.value,1);
                                strparam += fnconcat("PaymentType" , OleDbTypeTinyInt  , cboType.value,1);
                                if(cboAdjustmentType.value=="-1") 
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeTinyInt  ,"",1);      
                                else
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeTinyInt  , cboAdjustmentType.value,1);      
                                strparam += fnconcat("Date" , OleDbTypeDBDate , txtDate.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar ,txtReference.value,1);
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , hid_SupplierID.value,1);
                                
                                if(cboType.value=="2") 
                                {
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,0,1);
                                }
                                else
                                {
                                if(chkCash.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,1,1);
                                else if(chkCheque.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,2,1);
                                else if(chkDD.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,3,1);
                                else if(chkBankTr.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,4,1);
                                }
                                if(chkCheque.checked==true || chkDD.checked==true || chkBankTr.checked==true)
                                {
                                    strparam += fnconcat("ChequeNumber" , OleDbTypeVarChar  , txtChequeNo.value,1);
                                    strparam += fnconcat("ChequeDate" , OleDbTypeDBDate  , txtChqDate.value,1);
                                    strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  ,cboBankBook.options[cboBankBook.selectedIndex].text,1);// fnNewLineChar(cboBankBook.value),1);
                                    strparam += fnconcat("FA_LedgerID" , OleDbTypeBigInt  , cboBankBook.value,1);
                                }
                                else
                                {
                                    strparam += fnconcat("ChequeNumber" , OleDbTypeVarChar  , "",1);
                                    strparam += fnconcat("ChequeDate" , OleDbTypeDBDate  , "",1);
                                    strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  ,"",1);// fnNewLineChar(cboBankBook.value),1);
                                    strparam += fnconcat("FA_LedgerID" , OleDbTypeBigInt  , "",1);                                
                                }
                                strparam += fnconcat("Amount" , OleDbTypeCurrency  , txtAmount.value,1);
                                strparam += fnconcat("OpeningAmount" , OleDbTypeCurrency  , txtOpeningAmount.value,1);
                                strparam += fnconcat("Against" , OleDbTypeTinyInt  , cboAgainst.value,1);
                                strparam += fnconcat("AdjustedAmount" , OleDbTypeCurrency ,"adjustamt" ,1);
                                strparam += fnconcat("UnAdjustedAmount" , OleDbTypeCurrency  ,txtUnAdjAmt.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtNarration.value),1);
                                if(cboAgainst.value==2)
                                    strparam += fnconcat("InitialAsAdvance" , OleDbTypeBoolean  ,true,1);
                                else
                                    strparam += fnconcat("InitialAsAdvance" , OleDbTypeBoolean  ,false,1);
                                                             
                                strparam += fnconcat("ReceivedBy" , OleDbTypeVarChar  ,txtPaidThourgh.value,1);
                                strparam += fnconcat("InchargeID" , OleDbTypeInteger  ,ExecutiveSearchID.value,1);
                                return strparam + "^" + hidSessionId.value;
                                break;
                         
                              
                        case "update":
                                ModeFlag=true;
                                strparam = fnconcat("PaymentID" , OleDbTypeBigInt ,hid_id.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_Year.value,1);
                                strparam += fnconcat("PaymentType" , OleDbTypeTinyInt  , cboType.value,1);
                                if(cboAdjustmentType.value=="-1") 
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeTinyInt  ," ",1);      
                                else
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeTinyInt  , cboAdjustmentType.value,1);      
                                strparam += fnconcat("Date" , OleDbTypeDBDate , txtDate.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar ,txtReference.value,1);
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , hid_SupplierID.value,1);
                                
                                 if(cboType.value=="2") 
                                {
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,0,1);
                                }
                                else
                                {
                                 if(chkCash.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,1,1);
                                else if(chkCheque.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,2,1);
                                else if(chkDD.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,3,1);
                                else if(chkBankTr.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,4,1);
                                }
                                
//                                if(chkCash.checked==true)
//                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,1,1);
//                                else if(chkCheque.checked==true)
//                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,2,1);
//                                else
//                                strparam += fnconcat("Mode" , OleDbTypeTinyInt ,3,1);
                                
                                if(chkCheque.checked==true || chkDD.checked==true || chkBankTr.checked==true)
                                {
                                    strparam += fnconcat("ChequeNumber" , OleDbTypeVarChar  , txtChequeNo.value,1);
                                    strparam += fnconcat("ChequeDate" , OleDbTypeDBDate  , txtChqDate.value,1);
                                    strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  , cboBankBook.options[cboBankBook.selectedIndex].text,1);
                                    strparam += fnconcat("FA_LedgerID" , OleDbTypeBigInt  , cboBankBook.value,1);
                                }
                                else
                                {
                                    strparam += fnconcat("ChequeNumber" , OleDbTypeVarChar  , "",1);
                                    strparam += fnconcat("ChequeDate" , OleDbTypeDBDate  , "",1);
                                    strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  ,"",1);// fnNewLineChar(cboBankBook.value),1);
                                    strparam += fnconcat("FA_LedgerID" , OleDbTypeBigInt  , "",1);                                
                                }
                                
                                strparam += fnconcat("Amount" , OleDbTypeCurrency  , txtAmount.value,1);
                                strparam += fnconcat("OpeningAmount" , OleDbTypeCurrency  , txtOpeningAmount.value,1);
                                strparam += fnconcat("Against" , OleDbTypeTinyInt  , cboAgainst.value,1);
                                strparam += fnconcat("AdjustedAmount" , OleDbTypeCurrency ,"adjustamt" ,1);
                                strparam += fnconcat("UnAdjustedAmount" , OleDbTypeCurrency  ,txtUnAdjAmt.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtNarration.value),1);
                                
                                if(cboAgainst.value==2)
                                    strparam += fnconcat("InitialAsAdvance" , OleDbTypeBoolean  ,true,1);
                                else
                                    strparam += fnconcat("InitialAsAdvance" , OleDbTypeBoolean  ,false,1);
                                    
                                strparam += fnconcat("ReceivedBy" , OleDbTypeVarChar  ,txtPaidThourgh.value,1);    
                                strparam += fnconcat("InchargeID" , OleDbTypeInteger  ,ExecutiveSearchID.value,1);
                                return strparam + "^" + txtVoucherNo.value + "^" + hidSessionId.value;
                                break;
                         
                        case "delete":
                                ModeFlag=true;
                                strparam = fnconcat("PaymentID" ,OleDbTypeBigInt,hid_id.value,0);
                                return strparam + "^" + txtVoucherNo.value + "^" + hidSessionId.value;
                                break;
                      case "clear":
                          strparam = hidSessionId.value;
                          return strparam;
                          break;
                              
                        case "Search":
                                 return "../Search/Search2005.aspx?tgnm=sr_Payments";
                                 break;
                        case "Report":
//                                 window.open("../Reports/RP_PurchaseOrderReg.aspx");
                                break;
                        case "print":
//                               hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
                                 window.open("../Reports/RP_PaymentVoucher.aspx?ID="+hid_id.value);
                               break;
                               
                      }
        
            }
            
            
     
            
        function fn_Unadjst()
            {
                fnElements();
                if(txt_UnAdjAmt.value>0)
                    alert("Greater than Zero");
            }
           
               
//        function fntypetest()
//            {
//                fnElements();
//                if(hid_Receiptid.value!=0)
//                    { 
//                        postBackHiddenField(pageCtrlBaseStr+"hidtype");
//                    }
//            }
                    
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
                fnDisErr("Payment Voucher Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Payment Voucher Details",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var rnoid= result.split(":");
                    txtVoucherNo=document.getElementById(pageCtrlBaseStr+"txtVoucherNo");  
                    if(fnIsValidNumber(rnoid[1])==true)
                    {
                        txtVoucherNo.value = rnoid[1];
                        hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
                        hidflag = document.getElementById(pageCtrlBaseStr+"hidflag");
                        hid_id.value = rnoid[0];
                        lblMsg.innerHTML ="<b>New Payment Voucher Details :"+ rnoid[1]+ " </b>  Successfully Saved."
                        
                        if (hid_id.value>0){
                         if(chkCheque.checked==true)
                         btnCheqPrint.style.display="table-cell";
                        }
                        hidflag.value=1;
                        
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
                fnDisErr("Payment Voucher", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else {
                if (fnIsValidNumber(result) == true) {
                    if (result == "1") {
                        fnDisErr("Payment Voucher", result, "Updation", "Updated", lblMsg);

                        if (hid_id.value > 0) {
                            if (chkCheque.checked == true)
                                btnCheqPrint.style.display = "table-cell";
                        }
                        hidflag = document.getElementById(pageCtrlBaseStr + "hidflag");
                        hidflag.value = 1;
                        fnctrlSetting();
                    }
                    else {
                        divamod.style.display = "table-cell";
                        lblMsg.innerText = result;
                    }
                }
                else {
                    divamod.style.display = "table-cell";
                    lblMsg.innerText = result;
                }
            }
        }

        function fnDelete(result)
            {
                lblMsg=document.getElementById("lblmsg");
                fnDelDisErr("Payment Voucher", result, "Deletion", "Deleted",lblMsg  );
            }

        
         function fnclear()
           {    
      
                   fnElements();
                     chkCash.disabled=false;
                        chkCheque.disabled=false;
                        chkDD.disabled=false;
                   if(ModeFlag==false) 
                   {
                       txtDate.value = hid_Date.value;
                       divdt.style.display = "table-cell";
                    cboType.disabled=false;
                    cboAdjustmentType.value="1";
                    cboType.value="1";
                    cboAdjustmentType.style.display="none";
                    cboAdjustmentType.value="-1";
                    cboAdjustmentType.disabled=false;
                    lblAdjtype.style.display="none";
                    //pnlCheque.style.display="none";
                    pnlCheck.style.display="table-cell";
                    btnCheqPrint.style.display="none";
                    //hid_Date.value="";
                    txtVoucherNo.value="";
                    txtReference.value="";
                    hid_SupplierID.value="";
                    txtChequeNo.value="";
                    cboBankBook.value="-1";
                    txtAmount.value="";
                    txtOpeningAmount.value="0.00";
                    hid_Gridtotal.value="";
                    cboAgainst.value="1";
                    cboAgainst.disabled=false;
                    txtUnAdjAmt.value="";
                    txtNarration.value="";
                    hid_id.value="0";
                    txtChqDate.value="";
                    txtPaidThourgh.value="";
                    txtPaidThourgh.disabled=false;
                    chkCash.checked=true;
                    chkCheque.checked=false;
                    chkDD.checked=false;
                    chkBankTr.checked=false;
                    ExecutiveSearchID.value=""
                    ExecutiveSearchID.disabled=false;
                    ExecutiveSearchName.value=""
                    ExecutiveSearchName.disabled=false;
                    chkCash.style.disabled="table-cell";
                    chkCheque.style.disabled="table-cell";
                    pnlCheck.style.display="table-cell";
                    pnlCheque.style.display="table-cell";
                    chkDD.style.disabled="table-cell";
                    txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    txt_Supplier.value="";
                    txt_Supplier.disabled=false;
                    txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
                    txt_SupplierID.disabled=false;
                    btnSearch.style.display="table-cell";
                    //btnNew.style.display="table-cell";
                    //lblagainst.style.display="none";
                    btnSearch.disabled=false;
                    //btnNew.disabled=false;
                    //btnAutoFill.style.display="table-cell";
                    //btnAutoFill.disabled=false;
                    txtChequeNo.disabled=true;
                    if(divChqdt!=null)
                    divChqdt.style.display="none";
                    cboBankBook.disabled=true;
                    txtChequeNo.value="";
                   // cboBankBook.value="";
                    txtChqDate.value="";
                    lblReconsileDate.value="";
                    lblReconsileDate.style.display = "none";
                    lblStatus.innerText = "";
                    postBackHiddenField(pageCtrlBaseStr+"hid_Sessclr");
                    //ModeFlag=true;
                   }
                 GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                  GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                 if (gv_ID!=null) 
                   {         
                  for(i=0;i<gv_ID.rows.length;i++)
                   {
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                      gv_ID.disabled=true;
                   }
                


if(ModeFlag==true) 
                    {
                        txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                        btnSearch.style.display="none";
                        //btnNew.style.display="none";
                        cboAgainst.disabled=true;
                        cboType.disabled=true;
                        txtAmount.disabled=true;
                        txt_Supplier.disabled=true;
                        txtPaidThourgh.disabled=true;
                        ExecutiveSearchID.disabled=true;
                        ExecutiveSearchName.disabled=true;
                    
                        if(btn_Item!=null)
                        {
                            btn_Item.disabled=true;
                            btn_Item.style.display="none";
                        }
                        if(btnAutoFill!=null)
                        {
                        btnAutoFill=document.getElementById(pageCtrlBaseStr+"btnAutofill");
                        btnAutoFill.style.display="none";
                        }
                    }

                    fnusctrl_Clear();
             }

   
                
//        function fnFormatGrid()
//            {
//                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
//                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
//                if(trimAll(hid_GridFormat.value)!="")
//                    {
//                        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
//                        // fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,RatePrecision.value);
//                    }
//            }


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
        
//        function fnCheqPrint()
//        {  
//             
//        hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
//        window.open("../Reports/Rp_ChequePrint.aspx?ID="+hid_id.value);
//        }


   function fnGeneral()
            {
//            
//                hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
//                if (hid_id.value>0){
//                  btnCheqPrint.style.display="none";
//                  btnCheqPrint.disabled=false;
//                }
//                else{
//                   btnCheqPrint.style.display="table-cell";
//                   btnCheqPrint.disabled=false;
//                }
                
            }