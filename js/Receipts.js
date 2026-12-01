// JScript File
  var strService="ReceiptService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlStrOnBehalf=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlsStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var pageCtrlgridStrOnBehalf=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";


  var cbo_Type;
  var cbo_AdjustmentType;
  var hid_Date;
  var txt_reqdt;
  var hid_year;
  var txt_VoucherNo;
  var txt_Customer;
  var txt_CustomerID;
  var txt_ChequeNo;
  var txt_ChqDate;
  var txt_BankDeatails;
  var txt_Amount;
  var txt_Others;
  var cbo_Against;
  var txt_UnAdjAmt;
  var txt_Narration;
  var lblMsg;
  var gv_ID;
  var hid_Receiptid;
  var lbl_Adjtype;
  var lbl_against;
  var pnl_Check;
  var pnl_Cheque;
  var chk_Cash;
  var chk_Cheque;
 // var chkJournal;
  var lbl_CheDel;
  var btnSearch;
  var btnNew;
  var btnAutoFill;
  var btn_Item;
  var lblErr;
  var hid_ChkAgainst;
  var hidAmount;
  var hid_Customerid;
  var divChqdt;
  var hid_SetFocus;
  var hid_AODate;
  var txtReceivedThourgh;
  var ExecutiveSearchID;
  var ExecutiveSearchName;
  //var chkJournal;
  var gv_OnBehalfID;
  var txtFromBranch;
  var txtFromReceiptNo;
  var hidFromReceiptID;
  var txtFromReceiptDate;
  var hidtotal;
  var lblReconsileDate;
  
  var PreparedbyID;
  var PreparedbyName;
  var cboBankBook;
  var scount;
  var chkBankTr;
  
  var txtOpeningAmount;
  var hid_Gridtotal;
  var hid_OnBeGridtot;
  var hidSaleReturnID;
  var hid_BankBook1;
  var hid_branch;
  var PnlThirdLevel;

  var divdt;
  var lblStatus;
  
    function fnpnlOnBeHalfPopup()
    {
        var pnlOnBeHalf=document.getElementById(pageCtrlBaseStr+"pnlOnBeHalf");
        pnlOnBeHalf.style.display="none";
        var pnlOtherBranchInfo=document.getElementById(pageCtrlBaseStr+"pnlOtherBranchInfo");
        pnlOtherBranchInfo.style.display="none";
    }
        
  
   function fnOpenPopUp()
     {
            fnElements();
   
            var strerrmsg="";
            if(trimAll(txt_CustomerID.value)=="")
                strerrmsg+="Customer \n";
                
            if(trimAll(txt_reqdt.value)=="")
                strerrmsg+="Date \n";
                
            if(trimAll(txt_Amount.value)=="")
                strerrmsg+="Amount > 0 \n";
                                
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
          
//            
//            txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
//            if(trimAll(txt_Date.value)=="")
//            {
//                alert("Enter Valid Receipt Date");
//                return false;
//            }
          
              //window.open("../Search/GN_Receipts.aspx?dtnm=SessReceipt&tgnm=sr_Receiptsbal&dtfieldnm=BillNo_ID&pkfieldnm=IA00__SaleID&txtfieldnm="+'CurrCollected'+"&customerid="+txt_CustomerID.value);
              window.open("../Search/GN_Receipts.aspx?dtnm=SessReceipt&tgnm=sr_Receiptsbal&dtfieldnm=BillNo_ID&pkfieldnm=IA00__SaleID&txtfieldnm="+'CurrCollected'+"&customerid="+txt_CustomerID.value+"&CtrlHeader=Curr.Collected&AODate='"+hid_AODate.value+"'");
              
               
     }
     
     
    function fnservice()
           {    
                return strService;
           }
            function fnElements()
                {    
             
                    hidtotal=document.getElementById(pageCtrlBaseStr+"hidtotal");  
                    cbo_Type=document.getElementById(pageCtrlBaseStr+"cboType");  
                    cbo_AdjustmentType=document.getElementById(pageCtrlBaseStr+"cboAdjustmentType");
                    hid_Date = document.getElementById(pageCtrlBaseStr+"hiddate");
                    txt_reqdt=document.getElementById(pageCtrlBaseStr+"txtreqdt");
                    hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
                    txt_VoucherNo=document.getElementById(pageCtrlBaseStr+"txtVoucherNo");  
                    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                    txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                    hid_Customerid=document.getElementById(pageCtrlBaseStr+"hidCustomerid");
                     hid_BankBook1=document.getElementById(pageCtrlBaseStr+"hid_BankBook1");
                     
                    txt_ChequeNo=document.getElementById(pageCtrlBaseStr+"txtNo");
                    txt_ChqDate=document.getElementById(pageCtrlBaseStr+"txtChqDate");
                    txt_BankDeatails=document.getElementById(pageCtrlBaseStr+"txtBankDeatails");
                    txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
                    cbo_Against=document.getElementById(pageCtrlBaseStr+"cboAgainst");
                    txt_UnAdjAmt=document.getElementById(pageCtrlBaseStr+"txtUnAdjAmt");
                    txt_Narration=document.getElementById(pageCtrlBaseStr+"txtNarration");
                    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                    hid_Receiptid = document.getElementById(pageCtrlBaseStr + "hidReceiptid");
                    hidSaleReturnID = document.getElementById(pageCtrlBaseStr + "hidSaleReturnID");
                    lbl_Adjtype=document.getElementById(pageCtrlBaseStr+"lblAdjtype");
                    pnl_Check=document.getElementById(pageCtrlBaseStr+"pnlCheck");
                    pnl_Cheque=document.getElementById(pageCtrlBaseStr+"pnlCheque");
                    chk_Cash=document.getElementById(pageCtrlBaseStr+"chkCash");
                    chk_Cheque=document.getElementById(pageCtrlBaseStr+"chkCheque");
                    chkBankTr=document.getElementById(pageCtrlBaseStr+"chkBankTr");
                   // chkJournal=document.getElementById(pageCtrlBaseStr+"chkJournal");
                    lbl_CheDel=document.getElementById(pageCtrlBaseStr+"lblCheDel");
                    btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
                    btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
                    btnAutoFill=document.getElementById(pageCtrlBaseStr+"btnfill");
                    lbl_against=document.getElementById(pageCtrlBaseStr+"lblagainst");
                    btn_Item=document.getElementById(ctrlstrgridbtn+"btn_Item");   
                    lblErr=document.getElementById(pageCtrlBaseStr+"lblErr");     
                    hid_ChkAgainst=document.getElementById(pageCtrlBaseStr+"hid_ChkAgainst");
                    hidAmount=document.getElementById(pageCtrlBaseStr+"hid_Amount");
                    divChqdt=document.getElementById(pageCtrlBaseStr+"divChqdt");
                    hid_SetFocus=document.getElementById(pageCtrlBaseStr+"hid_SetFocus");
                    hid_AODate=document.getElementById(pageCtrlBaseStr+"hid_AODate");
                    txtReceivedThourgh=document.getElementById(pageCtrlBaseStr+"txtReceivedThourgh");
                    ExecutiveSearchID=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id");
                    ExecutiveSearchName=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch");
                    //chkJournal=document.getElementById(pageCtrlBaseStr+"chkJournal");
                    gv_OnBehalfID=document.getElementById(pageCtrlStrOnBehalf+"GV_IdeaGrid");
                    txtFromBranch=document.getElementById(pageCtrlBaseStr+"txtFromBranch");
                    txtFromReceiptNo=document.getElementById(pageCtrlBaseStr+"txtFromReceiptNo");
                    hidFromReceiptID=document.getElementById(pageCtrlBaseStr+"hidFromReceiptID");
                    txtFromReceiptDate=document.getElementById(pageCtrlBaseStr+"txtFromReceiptDate");
                    
                    PreparedbyID=document.getElementById(pageCtrlBaseStr+"Preparedby_id");
                    PreparedbyName=document.getElementById(pageCtrlBaseStr+"Preparedby_txtsearch");
                    lblReconsileDate=document.getElementById(pageCtrlBaseStr+"lblReconsileDate");
                    cboBankBook=document.getElementById(pageCtrlBaseStr+"cboBankBook");
                    
                    txtOpeningAmount=document.getElementById(pageCtrlBaseStr+"txtOpeningAmount");
                    hid_Gridtotal=document.getElementById(pageCtrlBaseStr+"hid_Gridtotal");
                    hid_OnBeGridtot=document.getElementById(pageCtrlBaseStr+"hid_OnBeGridtot");
                    hid_branch =document.getElementById(pageCtrlBaseStr+"hid_branch");
                    PnlThirdLevel = document.getElementById(pageCtrlBaseStr + "PnlThirdLevel");

                    divdt = document.getElementById(pageCtrlBaseStr + "divdt");
                    lblStatus = document.getElementById(pageCtrlBaseStr + "lblStatus");
                    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
                }

        function fnAmount()
            {
                //btnAutoFill=document.getElementById(pageCtrlBaseStr+"btnAutofill");
                //btnAutofill.Style.display="none";
                fnElements();
                txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
                postBackHiddenField(pageCtrlBaseStr+'hidAmountChange');
            }
            
            
            function fnOpeningAmount()
            {
              
                var strerrmsg="";
                fnElements();

                
                if(trimAll(hid_Gridtotal.value)=="")
                    hid_Gridtotal.value="0"; 
                    
                if(trimAll(hid_OnBeGridtot.value)=="")
                    hid_OnBeGridtot.value="0"; 
                    
                if(fnIsValidNumber(txt_Amount.value)==false)
                    txt_Amount.value=""; 
                
                if(trimAll(txt_Amount.value)=="") 
                    strerrmsg+="Amount > 0\n";

                if (trimAll(txtOpeningAmount.value) == "")
                    txtOpeningAmount.value = "0.00";
                    
                if (parseFloat(txt_Amount.value) < ( parseFloat(hid_Gridtotal.value) + parseFloat(hid_OnBeGridtot.value) + parseFloat(txtOpeningAmount.value)))
                    strerrmsg+="Opening Amount <= " + (parseFloat(txt_Amount.value) - ( parseFloat(hid_Gridtotal.value) + parseFloat(hid_OnBeGridtot.value) + parseFloat(txtOpeningAmount.value))) + "\n";
                    
                if(strerrmsg!="")
                {
                    txtOpeningAmount.value="0.00";
                    txtOpeningAmount.focus();
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                    
                }
                else
                {
                txt_UnAdjAmt.value=(parseFloat(txt_Amount.value) - (parseFloat(hid_Gridtotal.value) + parseFloat(hid_OnBeGridtot.value) + parseFloat(txtOpeningAmount.value)));
                txt_UnAdjAmt.value=custRound(txt_UnAdjAmt.value,RatePrecision);
                txtOpeningAmount.value=custRound(txtOpeningAmount.value,RatePrecision);
                return true;
                }
            }
            
function fnCustomerSearch(flag)
  {
     if(flag==1)
     window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
     if(flag==2)
     window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value );
     //window.open("../Masters/Customer.aspx?popup=1"); 
     if(flag==3)
     window.open("../Masters/Item.aspx?popup=1"); 
  }
  
  function fncustomerAssign(result)
  {
    hid_Customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
    var strCustomerid= result.split(":");
    txtCustomreID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    txtCustomreID.value=strCustomerid[0];
    txt_Customer.value=strCustomerid[1];
    fncustomerselected();
    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
  }
  
  function  fnclearctrls()
  
  {
      fnGetGridElements();
      fnElements();
      txtBillNo.value="";
      txtBillAmount.value="";
      txtPrevCollected.value="";
      txtPrevBalance.value="";
      txtCurrCollected.value="";
      txtNewBalance.value="";
      //txt_Amount.value="";
      //txt_UnAdjAmt.value="";
      lblErr.innerText="";
  
  }
  
  
  
  
  function fncustomerselected()
{

    fnElements();
  
       
    if (gv_ID!=null)
   {  
        if (gv_ID.rows.length > 1)
        {
         
                    hid_Customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                    postBackHiddenField(pageCtrlBaseStr+'hidcustomerchage');
                    txt_CustomerID.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
           
        }   
        else
        {
            txt_CustomerID.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
            hid_Customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
        }
    
   }
   fnclearctrls();
   txt_CustomerID.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value; 
    hid_Customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value; 
   
}
             
                  
          function fnvalidate()
       
           { 
              
                 var strerrmsg="";
                 if(fnRestrictSplChars()==false)
                 return false;
              
                    fnElements();
                    if(trimAll(cbo_Type.value)=="") 
                        strerrmsg+="Type\n";
                         
                   if(trimAll(txt_CustomerID.value)=="")
                   strerrmsg+="Customer Name\n";
                  
                  if(trimAll(txt_Amount.value)=="") 
                    strerrmsg+="Amount\n";
                    
                  if(trimAll(txt_Amount.value)=="0") 
                    strerrmsg+="Amount Greater than Zero\n";
                    
                  if(cbo_Against.value=="1")
                  if(trimAll(txt_UnAdjAmt.value)=="") 
                        strerrmsg+="UnAdjusted Amount\n";
                  //Nathan 21-May-2009      
//                    if(gv_ID!=null) 
//                    if(gv_ID.rows.length<=1 || gv_ID==null )
//                       strerrmsg+="Receipt Voucher Details \n";
                  //Nathan 21-May-2009  
                    
                    if(trimAll(ExecutiveSearchID.value)=="" || trimAll(ExecutiveSearchID.value)=="0")
                    strerrmsg+="Incharge \n";
                    
                    var tr= txt_Narration.value.length
                    if(tr>1000) 
                     strerrmsg+="Narration length with in 1000 Characters";
 
                    if((trimAll(cbo_Type.value)==1) || (trimAll(cbo_Type.value)==4) )
                    {
                        if(chk_Cheque.checked!=true)
                        {
                            if(trimAll(hid_Date.value)!="" && trimAll(txt_reqdt.value)!="" ) 
                                if(fnCompareDt(txt_reqdt.value,hid_Date.value)==1)
                                    strerrmsg+="Receipts Date should be Less than or Equal to Current Date\n";
                                else
                                {
                                    var strErrdt=fnChkFinDate(txt_reqdt.value,"Receipts");
                                    if(strErrdt!="1")
                                        strerrmsg +=strErrdt;
                                }
                        }
                    }
                    else
                    {
                        if(trimAll(hid_Date.value)!="" && trimAll(txt_reqdt.value)!="" ) 
                            if(fnCompareDt(txt_reqdt.value,hid_Date.value)==1)
                                strerrmsg+="Receipts Date should be Less than or Equal to Current Date\n";
                            else
                            {
                                var strErrdt=fnChkFinDate(txt_reqdt.value,"Receipts");
                                if(strErrdt!="1")
                                    strerrmsg +=strErrdt;
                            }
                    }
                      
                    if(trimAll(cbo_Type.value)==3)
                    if(fnCompareDt(txtFromReceiptDate.value,txt_reqdt.value)==1)
                      strerrmsg+="Receipts Date should be Greater than or Equal to From Receipt No Date\n";
                      
                    if(trimAll(cbo_Type.value)==3)
                    if(trimAll(txtFromReceiptNo.value)=="")
                        strerrmsg+="From Receipt No\n";
                    
                    if(trimAll(cbo_Type.value)==2)
                    if(trimAll(cbo_AdjustmentType.value)=="-1") 
                        strerrmsg+="Adjustment Type\n";
                        
                    if((trimAll(cbo_Type.value)=="1") || (trimAll(cbo_Type.value)=="4") )
                    {
                    
                    if(chk_Cheque.checked==true)
                    if(trimAll(txt_ChequeNo.value)=="")
                        strerrmsg+="Cheque No \n";
                        
                    if(chk_Cheque.checked==true)
                    if(trimAll(txt_ChqDate.value)=="")
                        strerrmsg+="Cheque Date\n";    
                        
                    if(chk_Cheque.checked==true)
                    if(trimAll(txt_BankDeatails.value)=="")
                        strerrmsg+="Bank \n";    
                        
                    if(chk_Cheque.checked==true)
                    if(trimAll(cboBankBook.value)=="-1")
                        strerrmsg+="Bank Name\n";
                        
                    
                    }

                    if(trimAll(PreparedbyID.value)=="" || trimAll(PreparedbyID.value)=="0")
                    strerrmsg+="Prepared by \n";

                       
                    /*if(chk_Cash.checked!=true)
                    if(trimAll(hid_Date.value)!="" && trimAll(txt_ChqDate.value)!="" ) 
                    if(fnCompareDt(hid_Date.value,txt_ChqDate.value)==1)
                        strerrmsg+="Receipt Cheque Date should be Greater than or Equal to Current Date\n";
                    */
                    if(trimAll(strerrmsg)=="")
                         {
                              txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
                         }
                         
                         

        if(trimAll(txt_reqdt.value)!="")
        {
            if(fnCompareDt(hid_AODate.value,txt_reqdt.value)==1)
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
          
            function updateChecking()
            {
              fnGetGridElements();
              if(txtBillNoID!=null)
              {
              if(trimAll(txtBillNoID.value)=="")
              return true;
              else
              return false;
              }
              return true;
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
                           if(updateChecking()==true)
                           {
                                ModeFlag=true;
                                strparam = fnconcat("ReceiptID" , OleDbTypeInteger ,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("ReceiptType" , OleDbTypeInteger  , cbo_Type.value,1);
                                if(cbo_Type.value=="2")
                                {
                                if(cbo_AdjustmentType.value=="-1") 
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeInteger  ," ",1);      
                                else
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeInteger  , cbo_AdjustmentType.value,1);
                                }
                                else
                                {
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeInteger  ," ",1);
                                }
                                strparam += fnconcat("Date" , OleDbTypeDBDate , txt_reqdt.value,1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , txt_CustomerID.value,1);
                                
                                if(cbo_Type.value=="2")
                                {
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,0,1);
                                }
                                else
                                {
                                if( (cbo_Type.value==1) || (cbo_Type.value==4))
                                {
                                if(chk_Cash.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,1,1);
                                else if(chk_Cheque.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,2,1);
                                else if(chkBankTr.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,3,1);
                                }
                                else
                                {
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,0,1);
                                }
                                }
                                if(chk_Cheque.checked==true || chkBankTr.checked==true)
                                {
                                strparam += fnconcat("ChequeNumber" , OleDbTypeVarChar  , txt_ChequeNo.value,1);
                                strparam += fnconcat("ChequeDate" , OleDbTypeDBDate  , txt_ChqDate.value,1);
                                strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  , fnNewLineChar(txt_BankDeatails.value),1);
                                strparam += fnconcat("FA_LedgerID" , OleDbTypeBigInt  , cboBankBook.value,1);
                                }
                                else
                                {
                                strparam += fnconcat("ChequeNumber" , OleDbTypeVarChar  , "",1);
                                strparam += fnconcat("ChequeDate" , OleDbTypeDBDate  , "",1);
                                strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  , "",1);
                                strparam += fnconcat("FA_LedgerID" , OleDbTypeBigInt  , "",1);
                                }
                                strparam += fnconcat("Amount" , OleDbTypeCurrency  , txt_Amount.value,1);
                                strparam += fnconcat("OpeningAmount" , OleDbTypeCurrency  , txtOpeningAmount.value,1);
                                strparam += fnconcat("Against" , OleDbTypeVarChar  , cbo_Against.value,1);
                                strparam += fnconcat("AdjustedAmount" , OleDbTypeCurrency ,"adjustamt" ,1);
                                strparam += fnconcat("UnAdjustedAmount" , OleDbTypeCurrency  ,txt_UnAdjAmt.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Narration.value),1);
                                if(cbo_Against.value==2)
                                strparam += fnconcat("PureAdvance" , OleDbTypeBoolean  ,true,1);
                                else
                                strparam += fnconcat("PureAdvance" , OleDbTypeBoolean  ,false,1);
                                
                                strparam += fnconcat("ReceivedBy" , OleDbTypeVarChar  ,txtReceivedThourgh.value,1);
                                strparam += fnconcat("InchargeID" , OleDbTypeInteger  ,ExecutiveSearchID.value,1);
                                strparam += fnconcat("FromReceiptID" , OleDbTypeBigInt  ,hidFromReceiptID.value,1);
                                strparam += fnconcat("OnBeHalfAmount" , OleDbTypeCurrency  ,"OnBeHalfTotalAmount",1);
                                strparam += fnconcat("PreParedBy" , OleDbTypeInteger  ,PreparedbyID.value,1);
                                strparam += fnconcat("SaleReturnID", OleDbTypeInteger, hidSaleReturnID.value, 1);
                                return strparam + "^" + hidSessionId.value;
                                break;
                              }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }    
//PreparedbyID;
//PreparedbyName;
                                
                         
                              
                        case "update":
                        if(updateChecking()==true)
                           {
                                ModeFlag=true;
                                strparam = fnconcat("ReceiptID" , OleDbTypeBigInt ,hid_Receiptid.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("ReceiptType" , OleDbTypeInteger  , cbo_Type.value,1);
                                if(cbo_Type.value=="2")
                                {
                                if(cbo_AdjustmentType.value=="-1") 
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeInteger  ," ",1);      
                                else
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeInteger  , cbo_AdjustmentType.value,1);
                                }
                                else
                                {
                                strparam += fnconcat("AdjustmentTypeID" , OleDbTypeInteger  ," ",1);
                                }      
                                strparam += fnconcat("Date" , OleDbTypeDBDate , txt_reqdt.value,1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , txt_CustomerID.value,1);
                                
                                if(cbo_Type.value==2)
                                {
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,0,1);
                                }
                                else
                                {
                                if((cbo_Type.value==1) || (cbo_Type.value==4))
                                {
                                if(chk_Cash.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,1,1);
                                else if(chk_Cheque.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,2,1);
                                else if(chkBankTr.checked==true)
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,3,1);
                                }
                                else
                                {
                                strparam += fnconcat("Mode" , OleDbTypeInteger ,0,1);
                                }
                                }
                                if(chk_Cheque.checked==true || chkBankTr.checked==true)
                                {
                                strparam += fnconcat("ChequeNumber" , OleDbTypeVarChar  , txt_ChequeNo.value,1);
                                strparam += fnconcat("ChequeDate" , OleDbTypeDBDate  , txt_ChqDate.value,1);
                                strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  , fnNewLineChar(txt_BankDeatails.value),1);
                                strparam += fnconcat("FA_LedgerID" , OleDbTypeBigInt  , cboBankBook.value,1);
                                }
                                else
                                {
                                strparam += fnconcat("ChequeNumber" , OleDbTypeVarChar  , "",1);
                                strparam += fnconcat("ChequeDate" , OleDbTypeDBDate  , "",1);
                                strparam += fnconcat("ChequeBank" , OleDbTypeVarChar  , "",1);
                                strparam += fnconcat("FA_LedgerID" , OleDbTypeBigInt  , "",1);
                                }
                                strparam += fnconcat("Amount" , OleDbTypeCurrency  , txt_Amount.value,1);
                                strparam += fnconcat("OpeningAmount" , OleDbTypeCurrency  , txtOpeningAmount.value,1);
                                strparam += fnconcat("Against" , OleDbTypeVarChar  , cbo_Against.value,1);
                                strparam += fnconcat("AdjustedAmount" , OleDbTypeCurrency ,"adjustamt" ,1);
                                strparam += fnconcat("UnAdjustedAmount" , OleDbTypeCurrency  ,txt_UnAdjAmt.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Narration.value),1);
                                if(cbo_Against.value==2)
                                strparam += fnconcat("PureAdvance" , OleDbTypeBoolean  ,true,1);
                                else
                                strparam += fnconcat("PureAdvance" , OleDbTypeBoolean  ,false,1);
                                
                                strparam += fnconcat("ReceivedBy" , OleDbTypeVarChar  ,txtReceivedThourgh.value,1);
                                strparam += fnconcat("InchargeID" , OleDbTypeInteger  ,ExecutiveSearchID.value,1);
                                strparam += fnconcat("FromReceiptID" , OleDbTypeBigInt  ,hidFromReceiptID.value,1);
                                strparam += fnconcat("OnBeHalfAmount" , OleDbTypeCurrency  ,"OnBeHalfTotalAmount",1);
                                strparam += fnconcat("PreParedBy" , OleDbTypeInteger  ,PreparedbyID.value,1);
                                strparam += fnconcat("SaleReturnID", OleDbTypeInteger, hidSaleReturnID.value, 1);
                                return strparam + "^" + txt_VoucherNo.value + "^" + hidSessionId.value;
                                break;
                           }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                                
                                
                        case "delete":
                                ModeFlag=true;
                                strparam = fnconcat("ReceiptID" ,OleDbTypeInteger,hid_Receiptid.value,0);
                                return strparam + "^" + txt_VoucherNo.value + "^" + hidSessionId.value;
                                break;
                        case "clear":
                            return   hidSessionId.value;
                        case "Search":
                                 return "../Search/Search2005.aspx?tgnm=sr_Receipts";
                                 break;
                        case "Report":
//                                 window.open("../Reports/RP_PurchaseOrderReg.aspx");
                                break;
                        case "print":
//                               hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
                               window.open("../Reports/RP_ReceiptVoucher.aspx?ID="+hid_Receiptid.value);
                               break;
                               
                      }
        
            }
            
            
            function fnGeneral()
            {
        
            }
            
          
        function fnagainstgrid()
            {
                fnElements();
//                if(trimAll(hid_Receiptid.value)=="" || parseFloat(hid_Receiptid.value)=="0")
//                {
if(cbo_Against.value =="2")
           {
            PnlThirdLevel.style.display="none";
           }
           else
           {
            PnlThirdLevel.style.display="table-cell";
}
                postBackHiddenField(pageCtrlBaseStr+"hidagainst");
                fntype();
//                }
            }
                    
                    
        function fn_Unadjst()
            {
          
                fnElements();
                if(txt_UnAdjAmt.value>0)
                alert("Greater than Zero");
            }
           
           
                    
          
        function fntype1()
            {
                fnElements();
                cbo_AdjustmentType.style.display="none";
                lbl_Adjtype.style.display="none";
                pnl_Check.style.display="table-cell";
                pnl_Cheque.style.display="table-cell";
                cbo_Against.disabled=false;
            }
          
                    
               
function fnAdjtype()
    {
        postBackHiddenField(pageCtrlBaseStr+"hid_LastVoNo");
    }
         
        function fntype()
            {
                fnElements();

                if (cbo_Type.value == 4) {
                    if (hid_Receiptid.value == "0") {
                        alert('This type Voucher auto generate only');
                        cbo_Type.value = 1;
                        return false;
                    }
                    cbo_AdjustmentType.style.display = "none";
                    lbl_Adjtype.style.display = "none";
                    pnl_Check.style.display = "table-cell";
                    pnl_Cheque.style.display = "table-cell";
                    var pnlOnBeHalf = document.getElementById(pageCtrlBaseStr + "pnlOnBeHalf");
                    pnlOnBeHalf.style.display = "none";
                    if (gv_OnBehalfID != null)
                        gv_OnBehalfID.style.display = "table-cell";
                    GridOnBtnAdd = document.getElementById(pageCtrlStrOnBehalf + "GridView_btnAdd");
                    if (GridOnBtnAdd != null)
                        GridOnBtnAdd.style.display = "table-cell";

                    GridOnBtnUpdate = document.getElementById(pageCtrlStrOnBehalf + "GridView_btnUpdate");
                    if (GridOnBtnUpdate != null)
                        GridOnBtnUpdate.style.display = "table-cell";

                    GridOnBtnClear = document.getElementById(pageCtrlStrOnBehalf + "btnClear");
                    if (GridOnBtnClear != null)
                        GridOnBtnClear.style.display = "table-cell";

                    lblhead = document.getElementById(pageCtrlStrOnBehalf + "lblhead");
                    if (lblhead != null)
                        lblhead.style.display = "table-cell";
                    postBackHiddenField(pageCtrlBaseStr + "hid_LastVoNo");
                   
                }
                if(cbo_Type.value==2)
                    {
                        var pnlOnBeHalf=document.getElementById(pageCtrlBaseStr+"pnlOnBeHalf");
                        pnlOnBeHalf.style.display="none";
                        var pnlOtherBranchInfo=document.getElementById(pageCtrlBaseStr+"pnlOtherBranchInfo");
                        pnlOtherBranchInfo.style.display="none";
                        var pnlOnBeHalf=document.getElementById(pageCtrlBaseStr+"pnlOnBeHalf");
                        pnlOnBeHalf.style.display="none";
                        if(gv_OnBehalfID!=null)
                        gv_OnBehalfID.style.display="none";
                        GridOnBtnAdd =document.getElementById( pageCtrlStrOnBehalf + "GridView_btnAdd");
                        if(GridOnBtnAdd!=null)
                        GridOnBtnAdd.style.display="none";
                         
                        GridOnBtnUpdate =document.getElementById( pageCtrlStrOnBehalf + "GridView_btnUpdate");
                        if(GridOnBtnUpdate!=null)
                        GridOnBtnUpdate.style.display="none";
                         
                        GridOnBtnClear=document.getElementById( pageCtrlStrOnBehalf + "btnClear");
                        if(GridOnBtnClear!=null)
                        GridOnBtnClear.style.display="none";
                        
                        lblhead=document.getElementById(pageCtrlStrOnBehalf+"lblhead");
                        if(lblhead!=null)
                        lblhead.style.display="none";
                 
                        cbo_AdjustmentType.style.display="table-cell";
                        lbl_Adjtype.style.display="table-cell";
                        pnl_Check.style.display="none";
                        pnl_Cheque.style.display="none";
                        cbo_Against.value=1;
                        cbo_Against.disabled=true;
                        cbo_AdjustmentType.disabled=false;
                        hid_SetFocus.value="1";
                        if(trimAll(hid_Receiptid.value)=="" || parseFloat(hid_Receiptid.value)=="0")
                        {
                            postBackHiddenField(pageCtrlBaseStr+"hidagainst");
                            postBackHiddenField(pageCtrlBaseStr+"hid_LastVoNo");
                        }
                    }
                else if(cbo_Type.value==1)
                    {
                        cbo_AdjustmentType.style.display="none";
                        lbl_Adjtype.style.display="none";
                        pnl_Check.style.display="table-cell";
                        pnl_Cheque.style.display="table-cell";
                        var pnlOnBeHalf=document.getElementById(pageCtrlBaseStr+"pnlOnBeHalf");
                        pnlOnBeHalf.style.display="none";
                        if(gv_OnBehalfID!=null)
                        gv_OnBehalfID.style.display="table-cell";
                        GridOnBtnAdd =document.getElementById( pageCtrlStrOnBehalf + "GridView_btnAdd");
                        if(GridOnBtnAdd!=null)
                        GridOnBtnAdd.style.display="table-cell";
                         
                        GridOnBtnUpdate =document.getElementById( pageCtrlStrOnBehalf + "GridView_btnUpdate");
                        if(GridOnBtnUpdate!=null)
                        GridOnBtnUpdate.style.display="table-cell";
                         
                        GridOnBtnClear=document.getElementById( pageCtrlStrOnBehalf + "btnClear");
                        if(GridOnBtnClear!=null)
                        GridOnBtnClear.style.display="table-cell";
                        
                        lblhead=document.getElementById(pageCtrlStrOnBehalf+"lblhead");
                        if(lblhead!=null)
                        lblhead.style.display="table-cell";                        
                        
                         if(hid_ChkAgainst.value=="1" && hid_Receiptid.value!="0")
                           cbo_Against.disabled=true;
                            else
                            cbo_Against.disabled=false;
                            
                            postBackHiddenField(pageCtrlBaseStr+"hid_LastVoNo");
                        //cbo_Against.disabled=false;
                    }
                    else if(cbo_Type.value==3)
                    {
                        var strerrmsg="";
                        fnElements();

//                        if(trimAll(txt_CustomerID.value)=="")
//                        strerrmsg+="Customer Name\n";

                        if(strerrmsg!="")
                        {
                            cbo_Type.value=1;
                            txt_Customer.focus();
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                        else
                        {                   
                            cbo_AdjustmentType.style.display="none";
                            lbl_Adjtype.style.display="none";
                            pnl_Check.style.display="none";
                            pnl_Cheque.style.display="none";
                            var pnlOnBeHalf=document.getElementById(pageCtrlBaseStr+"pnlOnBeHalf");
                            pnlOnBeHalf.style.display="none";
                            var pnlOtherBranchInfo=document.getElementById(pageCtrlBaseStr+"pnlOtherBranchInfo");
                            pnlOtherBranchInfo.style.display="none";
                            if(gv_OnBehalfID!=null)
                            gv_OnBehalfID.style.display="none";
                            GridOnBtnAdd =document.getElementById( pageCtrlStrOnBehalf + "GridView_btnAdd");
                            if(GridOnBtnAdd!=null)
                            GridOnBtnAdd.style.display="none";
                             
                            GridOnBtnUpdate =document.getElementById( pageCtrlStrOnBehalf + "GridView_btnUpdate");
                            if(GridOnBtnUpdate!=null)
                            GridOnBtnUpdate.style.display="none";
                             
                            GridOnBtnClear=document.getElementById( pageCtrlStrOnBehalf + "btnClear");
                            if(GridOnBtnClear!=null)
                            GridOnBtnClear.style.display="none";
                            
                            lblhead=document.getElementById(pageCtrlStrOnBehalf+"lblhead");
                            if(lblhead!=null)
                            lblhead.style.display="none";
                            
                            txt_ChequeNo.disabled=true;
                            if(divChqdt!=null)
                                divChqdt.style.display="none";
                            txt_BankDeatails.disabled=true;
                            cboBankBook.disabled=true;
                            txt_ChequeNo.value="";
                            txt_BankDeatails.value="";
                            txt_ChqDate.value="";
                            if(trimAll(hid_Receiptid.value)=="0")
                            {
                                var pnlOnBeHalf=document.getElementById(pageCtrlBaseStr+"pnlOnBeHalf");
                                if(trimAll(txtFromReceiptNo.value)=="")
                                pnlOnBeHalf.style.display="table-cell";
                            }
                            else
                            {
                                var pnlOtherBranchInfo=document.getElementById(pageCtrlBaseStr+"pnlOtherBranchInfo");
                                //if(trimAll(txtFromReceiptNo.value)=="")
                                pnlOtherBranchInfo.style.display="table-cell";
                            }
                            postBackHiddenField(pageCtrlBaseStr+"hid_LastVoNo");
                        }
                    }
                    postBackHiddenField(pageCtrlBaseStr+"hid_OnBeHalf");
                if(cbo_Type.value!=2)
                    {
//                        var pnlOnBeHalf=document.getElementById(pageCtrlBaseStr+"pnlOnBeHalf");
//                        pnlOnBeHalf.style.display="none";
                        fnchequedel(); 
                    }
                   
            }
            
               
               
               function fntypetest()
                {
                fnElements();
               if(hid_Receiptid.value!=0)
               { 
                postBackHiddenField(pageCtrlBaseStr+"hidtype");
                }
                }
                    
                    
                    
            function fnchequedel()
                {
        
             fnElements();
           if(chk_Cash.checked==true)
           {
                txt_ChequeNo.disabled=true;
                if(divChqdt!=null)
                divChqdt.style.display="none";
                txt_BankDeatails.disabled=true;
                cboBankBook.disabled=true;
                cboBankBook.value="-1"
                txt_ChequeNo.value="";
                txt_BankDeatails.value="";
                txt_ChqDate.value="";

           }
           else if(chk_Cheque.checked==true)
           {
                txt_ChequeNo.disabled=false;
                if(divChqdt!=null)
                divChqdt.style.display="table-cell";
                txt_BankDeatails.disabled=false;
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
//                 scount=cboBankBook.length;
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
                
             //                else
//                cboBankBook.disabled="-1";
//                var pnlOnBeHalf=document.getElementById(pageCtrlBaseStr+"pnlOnBeHalf");
//                pnlOnBeHalf.style.display="none";
           }
            else if(chkBankTr.checked==true)
           {
           
                txt_ChequeNo.disabled=false;
                if(divChqdt!=null)
                divChqdt.style.display="table-cell";
                txt_BankDeatails.disabled=false;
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
            }
//           else if(chkJournal.checked==true)
//           {
//                var strerrmsg="";
//                fnElements();

//                if(trimAll(txt_CustomerID.value)=="")
//                    strerrmsg+="Customer Name\n";
//                    
//                if(strerrmsg!="")
//                {
//                    chk_Cash.checked=true;
//                    txt_Customer.focus();
//                    alert("Enter Valid Data for.\n" +strerrmsg);
//                    return false;
//                }
//                else
//                {                   
//                    txt_ChequeNo.disabled=true;
//                    if(divChqdt!=null)
//                    divChqdt.style.display="none";
//                    txt_BankDeatails.disabled=true;
//                    txt_ChequeNo.value="";
//                    txt_BankDeatails.value="";
//                    txt_ChqDate.value="";
//                    if(trimAll(hid_Receiptid.value)=="0")
//                    {
//                        var pnlOnBeHalf=document.getElementById(pageCtrlBaseStr+"pnlOnBeHalf");
//                        pnlOnBeHalf.style.display="table-cell";
//                    }
//                    else
//                    {
//                        var pnlOtherBranchInfo=document.getElementById(pageCtrlBaseStr+"pnlOtherBranchInfo");
//                        pnlOtherBranchInfo.style.display="table-cell";
//                    
//                    }
//                }
//           }
           
           
     /* if(trimAll(hid_Receiptid.value)!='' && trimAll(hid_Receiptid.value)!="0")
                    {
                        chk_Cash.disabled=true;
                        chk_Cheque.disabled=true;
                        chk_DD.disabled=true;
                    }
                    else
                    {
                        chk_Cash.disabled=false;
                        chk_Cheque.disabled=false;
                        chk_DD.disabled=false;
                    } */
      
              //postBackHiddenField(pageCtrlBaseStr+"hidchkdetails");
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
                fnDisErr("Receipt Voucher Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Receipt Voucher Details",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var rnoid= result.split(":");
                    txt_VoucherNo=document.getElementById(pageCtrlBaseStr+"txtVoucherNo");  
                    if(fnIsValidNumber(rnoid[1])==true)
                    {
                        txt_VoucherNo.value = rnoid[1];
                        hid_Receiptid=document.getElementById(pageCtrlBaseStr+"hidReceiptid");
                        hid_Receiptid.value = rnoid[0];
                        lblMsg.innerHTML ="<b>New Receipt Voucher Details :"+ rnoid[1]+ " </b>  Successfully Saved."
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
                fnDisErr("Receipt Voucher", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Receipt Voucher", result, "Updation", "Updated",lblMsg  );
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
                 fnDelDisErr("Receipt Voucher", result, "Deletion", "Deleted",lblMsg  );

          }

        
         function fnclear()
           {    
                   fnElements();
                   if(ModeFlag==false) 
                   {
                       hidtotal.value = "";
                       divdt.style.display = "table-cell";
                    cbo_AdjustmentType.value="-1";
                    cbo_AdjustmentType.style.display="none";
                    lbl_Adjtype.style.display="none";
                    txt_ChequeNo.disabled=true;
                    txt_ChqDate.value="";
                    divChqdt.style.display="none";
                    txt_BankDeatails.disabled=true;
                    cboBankBook.disabled=true;
                    cboBankBook.value="-1"
//                    pnl_Cheque.style.display="none";
//                    pnl_Check.style.display="table-cell";
                    cbo_Type.value="1";
                    //cbo_AdjustmentType.value="-1";
                    txt_VoucherNo.value="";
                    txt_CustomerID.value="";
                    txt_ChequeNo.value="";
                    txt_BankDeatails.value="";
                    txt_Amount.value="";
                    cbo_Against.value="1";
                    txt_UnAdjAmt.value="";
                    txt_Narration.value="";
                    hid_Receiptid.value = "0";
                    hidSaleReturnID.value = "0";
                    lbl_Adjtype.value="";
                    lblErr.innertext="";
                    txtReceivedThourgh.value="";
                    txtReceivedThourgh.disabled=false;
                    chk_Cash.checked=true;
                    chk_Cheque.checked=false;
                    chkBankTr.checked=false;
                    //chkJournal.checked=false;
                    chk_Cash.disabled=false;
                    chk_Cheque.disabled=false;
                    //chkJournal.disabled=false;
                    ExecutiveSearchID.value=""
                    ExecutiveSearchID.disabled=false;
                    ExecutiveSearchName.value=""
                    ExecutiveSearchName.disabled=false;
                    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                    txt_Customer.value="";
                    txt_Customer.disabled=false;
                    txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                    txt_CustomerID.disabled=false;
                    btnSearch.disabled=false;
                    //btnNew.disabled=false;
                    cbo_Against.disabled=false;
                    cbo_Type.disabled=false;
                    //btnAutoFill.disabled=false;
                    //btnAutoFill.style.display="table-cell";
                    btnSearch.style.display="table-cell";
                    //btnNew.style.display="table-cell";
                    //lbl_against.style.display="none";
                    txt_reqdt.value=hid_Date.value;
                    pnl_Check.style.display="table-cell";
                    pnl_Cheque.style.display="table-cell";
                    txtFromBranch.value="";
                    txtFromReceiptNo.value="";
                    hidFromReceiptID.value="";
                    txtFromReceiptDate.value="";
                    lblReconsileDate.innerText="";
                    lblReconsileDate.style.display="none";
                    txtOpeningAmount.value="0.00";
                    hid_Gridtotal.value="";
                    hid_OnBeGridtot.value="";
                    lblStatus.innerText = "";
                    PreparedbyID.value=""
                    PreparedbyID.disabled=false;
                    PreparedbyName.value=""
                    PreparedbyName.disabled=false;
                    fnpnlOnBeHalfPopup();
                    
                    PnlThirdLevel.style.display="table-cell";
                    
                    postBackHiddenField(pageCtrlBaseStr+"hid_Sessclr");
                    postBackHiddenField(pageCtrlBaseStr+"hid_LastVoNo");
                    
                    
                    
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
                 
                 GridOnBtnAdd =document.getElementById( pageCtrlStrOnBehalf + "GridView_btnAdd");
                 if(GridOnBtnAdd!=null)
                 GridOnBtnAdd.style.display="none";
                 
                  GridOnBtnUpdate =document.getElementById( pageCtrlStrOnBehalf + "GridView_btnUpdate");
                 if(GridOnBtnUpdate!=null)
                 GridOnBtnUpdate.style.display="none";
                 
                 GridOnBtnClear=document.getElementById( pageCtrlStrOnBehalf + "btnClear");
                 if(GridOnBtnClear!=null)
                 GridOnBtnClear.style.display="none";


                 if (gv_ID!=null) 
                   {         
                  for(i=0;i<gv_ID.rows.length;i++)
                   {
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                      gv_ID.disabled=true;
                   }
                   
                   if (gv_OnBehalfID!=null) 
                   { 
                       for(i=0;i<gv_OnBehalfID.rows.length;i++)
                       {
                           gv_OnBehalfID.rows[i].cells[gv_OnBehalfID.rows[i].cells.length-1].style.display="none";
                           gv_OnBehalfID.rows[i].cells[gv_OnBehalfID.rows[i].cells.length-2].style.display="none";
                       }
                        gv_OnBehalfID.disabled=true;
                   }
                   
                    
                if(ModeFlag==true) 
                    {
                        btnSearch.disabled=true;
                        //btnNew.disabled=true;
                        cbo_Against.disabled=true;
                        cbo_Type.disabled=true;
                        //cbo_Against.disabled=false;
                        if(btn_Item!=null)
                        {
                            btn_Item.disabled=true;
                            btn_Item.style.display="none";
                        }
                       txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                       txt_Customer.disabled = true;
                       txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                       txt_CustomerID.disabled = true;
                       txt_Amount.disabled = true;
                       txtReceivedThourgh.disabled = true;
                       ExecutiveSearchID.disabled=true;
                       ExecutiveSearchName.disabled=true;
                        
                        if(btnAutoFill!=null)
                        {
                            btnAutoFill.disabled=true;
                        }
                        else
                        {
                        if(btnAutoFill!=null)
                        {
//                            btnAutoFill.disabled=false;
//                            btnAutoFill.style.display="table-cell";
                        }
                         }
                         
                         if(cbo_Type.value==2)
                         {
                          cbo_AdjustmentType.style.display="table-cell";
                          lbl_Adjtype.style.display="table-cell";
                         }
                         else
                         {
                          cbo_AdjustmentType.style.display="none";
                          lbl_Adjtype.style.display="none";
                         }
                         
                         
                        if(cbo_AdjustmentType.value==-1)
                        {
                        cbo_AdjustmentType.disabled=false;
                        } 
                        else
                        {
                        cbo_AdjustmentType.disabled=true;
                        }
//                       
                    }
                     
                    /*btnSearch.disabled=true;
                    btnNew.disabled=true;
                    cbo_Against.disabled=true;
                    if(btnAutoFill!=null)
                    {
                    btnAutoFill.style.display="none";
                    }*/
                    
                    fnusctrl_Clear();
             }

   
                
        function fnFormatGrid()
        {
        
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
                var  hidOnBeHalfFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidOnBeHalfFormat");
                

                if(trimAll(hid_GridFormat.value)!="")
                {
                var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,RatePrecision.value);
                }
                if(trimAll(hidOnBeHalfFormat.value)!="")
                {
                var strData =hidOnBeHalfFormat.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(pageCtrlStrOnBehalf+"GV_IdeaGrid",strData,RatePrecision.value);
                }

                
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
                    
                fnload(1);
        }
              
              
    function fnlock()
    {
        var frmElements = document.aspnetForm.elements;
        for (i=0; i< frmElements.length; i++) 
            {
                var element = frmElements[i]; 
                element.disabled=true;
            }
    }                 
                 
                
                
