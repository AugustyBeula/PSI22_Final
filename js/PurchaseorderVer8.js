    var strService="PurchaseOrderService";
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
    var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
    var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
    var GridCtrlsStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
    var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
    var otherctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL"+"_";
    var gridother=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
    var txt_PONumber;
    var txt_Date;
    var hid_pyear;
    var hid_po;
    var txt_Reference;
    var txt_Supplier;
    var txt_SupplierID;
    var txt_DueDate;
    var txt_PaymentTerms;
    var txt_Others;
    var txt_DeliveryTerms;
    var txt_TermsConditions;
    var txt_Remarks;
    var txt_Remarks2;
    var txtuom;
    var txtuomid;
    var lblMsg;
    var hid_po;
    var gv_ID;
    var hid_Date;
    var btnNew;
    var btnSearch;
    var hidMultiUomController;
    var chkExcTax;
    var hidSupplierID;
    var hidSupplierName;
    var hidStatusComplete;
    var lblStatus;
    var chkCancelled;
    var chkShortClose;
    var cboTax;
    var gvoc;
    
    var chk_GST;
    var hidGSTApplicable;
    var pnlchkVat;
    var hidSupplierGST;
    var hidSupplierStateID;
    var txtAddress;
    var txtMobile; 
    var txtExecutive; 
    var txtExecutive_ID;
    var txtPreaparedby;
    var txtPreaparedby_ID;
    var txtSIncharge_ID;
    var txtSIncharge_Txt;
    var txtInchargeDesignation;
    var btnExeView;
    var btnExeNew;
    var txtIntReference;
    var btnOtherGridUpdate;
    var hidSessionId;
    var HidGSTScheme;
        
arCtrlNm=new Array(pageCtrlBaseStr+"txtPONO",pageCtrlBaseStr+"txtDate",pageCtrlBaseStr+"txtReference",pageCtrlBaseStr+"txtSupplier",pageCtrlBaseStr+"txtDueDate",pageCtrlBaseStr+"txtPaymentTerms",pageCtrlBaseStr+"txtOthers",pageCtrlBaseStr+"txtDeliveryTerms",pageCtrlBaseStr+"txtTermsConiditions",pageCtrlBaseStr+"txtRemarks",Gridctrlstr+"txt_Partnumber",Gridctrlstr+"txt_Item",Gridctrlstr+"txt_Rate",Gridctrlstr+"txt_Qty",Gridctrlstr+"txt_uom",Gridctrlstr+"txt_Amount");
            
function fnservice()
{    
    return strService;
}

function fnElements()
{  
    txt_PONumber=document.getElementById(pageCtrlBaseStr+"txtPONO");      
    txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
    hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
    hid_pyear=document.getElementById(pageCtrlBaseStr+"hidpyear");
    hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
    txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
    txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
    txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
    txt_DueDate=document.getElementById(pageCtrlBaseStr+"txtDueDate");
    txt_PaymentTerms=document.getElementById(pageCtrlBaseStr+"txtPaymentTerms");
    txt_DeliveryTerms=document.getElementById(pageCtrlBaseStr+"txtDeliveryTerms");
    txt_Others=document.getElementById(pageCtrlBaseStr+"txtOthers");
    txt_TermsConditions=document.getElementById(pageCtrlBaseStr+"txtTermsConiditions");
    txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
    txt_Remarks2=document.getElementById(pageCtrlBaseStr+"txtRemarks2");
    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
    
    chkCancelled=document.getElementById(pageCtrlBaseStr+"chkCancelled");
    chkShortClose=document.getElementById(pageCtrlBaseStr+"chkShortClose");
    
    btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
    btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
    hidMultiUomController=document.getElementById(pageCtrlBaseStr+"hidMultiUomController");
    chkExcTax=document.getElementById(pageCtrlBaseStr+"chkExcTax");
    hidSupplierID=document.getElementById(pageCtrlBaseStr+"hidSupplierID");
    hidSupplierName=document.getElementById(pageCtrlBaseStr+"hidSupplierName");
    hidStatusComplete=document.getElementById(pageCtrlBaseStr+"hidStatusComplete");
    lblStatus=document.getElementById(pageCtrlBaseStr+"lblStatus");
    
    divShortClose=document.getElementById(pageCtrlBaseStr+"divShortClose");
    divCancelled=document.getElementById(pageCtrlBaseStr+"divCancelled");
    lblLastPONO=document.getElementById(pageCtrlBaseStr+"lblLastPONO");
    chk_Vat=document.getElementById(pageCtrlBaseStr+"chkVat");
    cboTax =document.getElementById(pageCtrlBaseStr+"cboTax");
    hid_ChangeIndex=document.getElementById(pageCtrlBaseStr+"Hid_ChangeIndex");
    hidsetfocus=document.getElementById(pageCtrlBaseStr+"hidsetfocus");
    chk_GST = document.getElementById(pageCtrlBaseStr + "chkGST"); 
    hidGSTApplicable =document.getElementById(pageCtrlBaseStr + "hidGSTApplicable"); 
    //pnlchkVat =document.getElementById(pageCtrlStr + "pnlIsvat"); 
    hidSupplierGST = document.getElementById(pageCtrlBaseStr + "hidSupplierGST"); 
    hidSupplierStateID =document.getElementById(pageCtrlBaseStr + "hidSupplierStateID"); 
    
    
    txtPreaparedby=document.getElementById (pageCtrlBaseStr +"Preaparedby_txtsearch");
    txtPreaparedby_ID=document.getElementById (pageCtrlBaseStr +"Preaparedby_id");
    txtExecutive=document.getElementById (pageCtrlBaseStr +"OurExecutive_txtsearch");
    txtExecutive_ID =document.getElementById (pageCtrlBaseStr +"OurExecutive_id");
    txtSIncharge_ID =document.getElementById (pageCtrlBaseStr +"UsrCtrlSupIncharge_id");
    txtSIncharge_Txt =document.getElementById (pageCtrlBaseStr +"UsrCtrlSupIncharge_txtsearch");
    txtInchargeMobile =document.getElementById(pageCtrlBaseStr +"txtInchargeMobile");
    txtInchargeEmail=document.getElementById (pageCtrlBaseStr +"txtInchargeEmail");
    txtInchargeDesignation=document.getElementById (pageCtrlBaseStr +"txtInchargeDesignation");
    btnExeNew=document.getElementById (pageCtrlBaseStr +"btnExeNew");
    btnExeView=document.getElementById(pageCtrlBaseStr +"btnExeView");
    txtIntReference=document.getElementById (pageCtrlBaseStr +"txtIntReference");
    gvoc=document.getElementById(pageCtrlStroc +"GV_IdeaGrid");
    btnOtherGridUpdate=document.getElementById(pageCtrlStr+"btnOtherGridUpdate");
    
    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
    HidGSTScheme = document.getElementById(pageCtrlBaseStr + "HidGSTScheme");
}

function fnvalidate()
{ 
//
    var strerrmsg="";
    if(fnRestrictSplChars()==false)
        return false;
        
    fnElements();
    
   
     if (txt_Supplier.value =="")
     strerrmsg+="Supplier Name\n"; 
     if (txt_Supplier.value !="")
     {
     if(trimAll(txt_SupplierID.value)=="") 
     strerrmsg+="Supplier Name\n"; 
     }
     
        
         if (fnCompareDt(txt_Date .value,hidGSTApplicable.value) == 2)
             {
               if (chk_GST.checked == true)
               strerrmsg+="Purchase Order Date should be Greater than or Equal to GSTApplicableDate (" + hidGSTApplicable.value + ")\n"; 
//                   strerrmsg+="Vat or Tax Only Applicable\n";  
               else if (chk_Vat.checked == false && trimAll(cboTax.value)=="-1")  
                  strerrmsg+="Select Is Vat or Tax \n";                   
             }    
             else
             {
             if (chk_GST.checked == false)
             {
             strerrmsg+="Purchase Order Date should be Less than to GSTApplicableDate (" + hidGSTApplicable.value + ")\n" ;
//               strerrmsg+="Select Is GST\n";
             }
             
             if ((hidSupplierGST.value != 1) && (trimAll(txt_SupplierID .value)!=""))
             {
                 if (HidGSTScheme.value != "4") {
                     strerrmsg += "Supplier must have GST No or GST Exempted\n";
                 }
             }
             }   
          if (txtExecutive.value =="")
            strerrmsg +="Executive\n";
         if (txtExecutive.value !="")
               {
           if(txtExecutive_ID.value =="" || txtExecutive_ID ==null)
            strerrmsg +="Executive\n";
                }

//    if(chk_Vat.checked==false)
//        if(cboTax.value=="-1") 
//            strerrmsg+="Tax \n";
        
    if(gv_ID.rows.length<=1 || gv_ID==null )
    strerrmsg+="Item Details \n";
    
    if(trimAll(txt_DueDate.value)=="") 
        strerrmsg+="Due Date\n";
        
    
        
    var tc= txt_TermsConditions.value.length
    if(tc>1000) 
        strerrmsg+="Enter Terms & Conditions length with in 1000 Characters\n";
        
    var to = txt_Others.value.length
    if (to > 200)
        strerrmsg += "Others length Should be with in 200 Characters\n";

    var tp = txt_PaymentTerms.value.length
    if (tp > 200)
        strerrmsg += "Payment Terms length Should be with in 200 Characters\n";

    var tdel = txt_DeliveryTerms.value.length
    if (tdel > 200)
        strerrmsg += "Delivery Terms length Should be with in 200 Characters\n";

    var tr= txt_Remarks.value.length
    if(tr>1000) 
        strerrmsg+="Remarks length with in 1000 Characters\n";
        
    var tr1= txt_Remarks2.value.length
    if(tr1>1000) 
        strerrmsg+="Remarks2 length with in 1000 Characters\n";
        
    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
        if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
            strerrmsg+="Purchase Order Date should be Less than or Equal to Current Date\n";
        else
        {
            var strErrdt=fnChkFinDate(txt_Date.value,"Purchase Order");
            if(strErrdt!="1")
                strerrmsg +=strErrdt;
        }    
            
    if(trimAll(txt_DueDate.value)!="" && trimAll(txt_Date.value)!="" ) 
        if(fnCompareDt(txt_DueDate.value,txt_Date.value)==2)
            strerrmsg+="Due Date should be Greater than or Equal to Purchase Order Date\n";
            
    if(chkCancelled.checked == true && chkShortClose.checked == true)
        strerrmsg+="Choose Either Completed or Cancel";
      
    if(txtPreaparedby.value=="")
    strerrmsg+="Prepared By\n";
    if (txtPreaparedby.value !="")
    {
    if(txtPreaparedby_ID.value =="" || txtPreaparedby_ID ==null )
    {
    strerrmsg +="Prepared By\n";
    }
    }
    
   
    
    //}
     
        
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
    fnGetGridElements();
    var strparam="";
    
    switch(methodType)
    {
   
        case "insert":
         if(updateChecking()==true)
          {
            ModeFlag=true;
             var intShortClose=0;
             if(chkShortClose!=null)
              {
                if(chkShortClose.checked==true)
                {
                 intShortClose = 2;
                }
              }
              
            strparam = fnconcat("PurchaseOrderID" , OleDbTypeBigInt  ,0,1);
            strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
            strparam += fnconcat("PYear" , OleDbTypeInteger  , hid_pyear.value,1);
            strparam += fnconcat("PDate" , OleDbTypeDBDate  , txt_Date.value,1);
            strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
            strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_SupplierID.value,1);
            strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
//            strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
            strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
            strparam += fnconcat("TotalTaxAmount" , OleDbTypeCurrency , "tottaxamt",1);
            strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency , "totothamt",1);
            strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency , "grandamt",1);
            
            strparam += fnconcat("DueDate" , OleDbTypeDBDate  , txt_DueDate.value,1);
            strparam += fnconcat("PaymentTerms", OleDbTypeVarChar, fnNewLineChar(txt_PaymentTerms.value), 1);
            strparam += fnconcat("DeliveryTerms", OleDbTypeVarChar, fnNewLineChar(txt_DeliveryTerms.value), 1);
            strparam += fnconcat("OtherInformation", OleDbTypeVarChar, fnNewLineChar(txt_Others.value), 1);
            strparam += fnconcat("Terms" , OleDbTypeVarChar  , fnNewLineChar(txt_TermsConditions.value),1);
            strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
            strparam += fnconcat("Remarks2" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks2.value),1);
            strparam += fnconcat("Completed" , OleDbTypeInteger  ,intShortClose,1);
            strparam += fnconcat("Cancelled" , OleDbTypeBoolean  ,chkCancelled.checked,1);
            strparam += fnconcat("TaxExtra",OleDbTypeBoolean,chkExcTax.checked,1);
            strparam += fnconcat("IsVat" , OleDbTypeBoolean  , chk_Vat.checked,1);
            if(chk_Vat.checked==true)
                strparam += fnconcat("TaxID" , OleDbTypeInteger , "",1);
            else
                strparam += fnconcat("TaxID" , OleDbTypeInteger , cboTax.value,1);
            
            strparam += fnconcat("Against",OleDbTypeInteger,1,1);
            strparam += fnconcat("CreatedOn",OleDbTypeDBDate,hid_Date.value,1);
            strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger,"EID",1);
            strparam += fnconcat("IsGST" , OleDbTypeBoolean  , chk_GST.checked,1);
            strparam += fnconcat("OurExecutive" ,OleDbTypeInteger,txtExecutive_ID.value,1);
            strparam += fnconcat("Preparedby",OleDbTypeInteger,txtPreaparedby_ID.value,1);
            strparam += fnconcat("SupplierContactID",OleDbTypeInteger,txtSIncharge_ID.value,1);
            strparam += fnconcat("InternalReference",OleDbTypeVarChar,txtIntReference.value,0);
            
            return strparam + "^" + hidMultiUomController.value + "^" + hidSessionId.value;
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
             var intShortClose=0;
            
            if(trimAll(hidStatusComplete.value)=="1")
               intShortClose=1;
            
            if (chkShortClose != null && chkShortClose.checked == true)
              {
                intShortClose = 2;
              }
              
            strparam = fnconcat("PurchaseOrderID" , OleDbTypeBigInt  ,hid_po.value,1);
            strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
            strparam += fnconcat("PYear" , OleDbTypeInteger  , hid_pyear.value,1);
            strparam += fnconcat("PDate" , OleDbTypeDBDate  , txt_Date.value,1);
            strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
            strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_SupplierID.value,1);
            strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
//            strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);

            strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
            strparam += fnconcat("TotalTaxAmount" , OleDbTypeCurrency , "tottaxamt",1);
            strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency , "totothamt",1);
            strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency , "grandamt",1);
            
            strparam += fnconcat("DueDate" , OleDbTypeDBDate  , txt_DueDate.value,1);
            strparam += fnconcat("PaymentTerms" , OleDbTypeVarChar  ,fnNewLineChar(txt_PaymentTerms.value),1);
            strparam += fnconcat("DeliveryTerms", OleDbTypeVarChar, fnNewLineChar(txt_DeliveryTerms.value), 1);
            strparam += fnconcat("OtherInformation", OleDbTypeVarChar, fnNewLineChar(txt_Others.value), 1);
            strparam += fnconcat("Terms" , OleDbTypeVarChar  , fnNewLineChar(txt_TermsConditions.value),1);
            strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
            strparam += fnconcat("Remarks2" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks2.value),1);
            strparam += fnconcat("Completed" , OleDbTypeInteger  ,intShortClose,1);
            strparam += fnconcat("Cancelled" , OleDbTypeBoolean  ,chkCancelled.checked,1);
            strparam += fnconcat("TaxExtra",OleDbTypeBoolean,chkExcTax.checked,1);
            strparam += fnconcat("IsVat" , OleDbTypeBoolean  , chk_Vat.checked,1);
            if(chk_Vat.checked==true)
                strparam += fnconcat("TaxID" , OleDbTypeInteger , "",1);
            else
                strparam += fnconcat("TaxID" , OleDbTypeInteger , cboTax.value,1);
            
            strparam += fnconcat("Against",OleDbTypeInteger,1,1);
            strparam += fnconcat("CreatedOn",OleDbTypeDBDate,hid_Date.value,1);
            strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger,"EID",1);
            strparam += fnconcat("IsGST" , OleDbTypeBoolean  , chk_GST.checked,1);
            strparam += fnconcat("OurExecutive" ,OleDbTypeInteger,txtExecutive_ID.value ,1);
            strparam += fnconcat("Preparedby",OleDbTypeInteger,txtPreaparedby_ID.value,1);
            strparam += fnconcat("SupplierContactID",OleDbTypeInteger,txtSIncharge_ID.value,1);
            strparam += fnconcat("InternalReference",OleDbTypeVarChar,txtIntReference.value,0)
            return strparam + "^" + txt_PONumber.value + "^" + hidMultiUomController.value + "^" + hidSessionId.value;
        break;
         }
       else
         {
           alert("Update the Grid Details");
           return "";
         }   
        case "delete":
            ModeFlag=true;
            strparam = fnconcat("PurchaseOrderID" , OleDbTypeBigInt  ,hid_po.value,0);
            return strparam + "^" + txt_PONumber.value + "^" + hidSessionId.value;
        break;
        
        case "clear":
            return hidSessionId.value;

        case "Search":
            return "../Search/Search2005.aspx?tgnm=sr_PurchaseOrder";
        break;
        
        case "Report":
            window.open("../Reports/RP_PurchaseOrderReg.aspx");
        break;
        
        case "print":
            hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
            
             if (chk_GST.checked == true)
            window.open("../Reports/RP_PurchaseOrder.aspx?PurOrderID="+hid_po.value+"&GST=1");
            else
               window.open("../Reports/RP_PurchaseOrder.aspx?PurOrderID="+hid_po.value+"&GST=0");
        break;
        
//                case "print":
//                    hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
//                    window.open("../Reports/RP_PurchaseOrderPrint.aspx?PurOrderID="+hid_po.value);
//        case "print":
//            hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
//            window.open("../Reports/RP_PurchaseOrder.aspx?PurOrderID="+hid_po.value);
//           
//        break;
//                case "print":
//                    hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
//                    window.open("../Reports/RP_PurchaseOrder.aspx?PurOrderID="+hid_po.value);
//                break;
    }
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
        fnDisErr("Purchase Order:"+result, 1, "Insertion", "Inserted" ,lblMsg );
        else
        fnDisErr("Purchase Order",result, "Insertion", "Inserted" ,lblMsg );
        fnAddReset();
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var ponoid= result.split(":");
            if(fnIsValidNumber(ponoid[1])==true)
            {
                txt_PONumber=document.getElementById(pageCtrlBaseStr+"txtPONO");   
                txt_PONumber.value = ponoid[1];
                hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
                hid_po.value =  ponoid[0];
                lblMsg.innerHTML ="<b>New  Purchase Order :"+ ponoid[1]+ " </b>  Successfully Saved."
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
            fnAddReset();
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
        fnDisErr("Purchase Order", result, "Updation", "Updated",lblMsg  );
        fnusrctrl_moddelBlock();
    }
    else
    {
        if(result=="1")
        {
            fnDisErr("Purchase Order", result, "Updation", "Updated",lblMsg  );
            fnctrlSetting();
        }
        else
        {
            fnusrctrl_moddelBlock();
            divamod.style.display="table-cell";
            lblMsg.innerText=result;
        }
    }
}

function fnDelete(result)
{
    lblMsg=document.getElementById("lblmsg");
    fnDelDisErr("Purchase Order", result, "Deletion", "Deleted",lblMsg  );
}

function fnclear()
{    
    fnElements();
    if(ModeFlag==false) 
    {
        txt_PONumber.value="";
        txt_Date.value=hid_Date.value;
        txt_Reference.value="";
        txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
        txt_Supplier.value="";
        txt_Supplier.disabled=false;
        txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
        txt_SupplierID.value="";
        txt_SupplierID.disabled=false;
        txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
        txt_SupplierID.value="";
        txt_SupplierID.disabled=false;
        txt_DueDate.value="";
        txt_PaymentTerms.value="";
        txt_Others.value="";
        hidSupplierID.value="";
        hidSupplierName.value="";
        txt_DeliveryTerms.value="";
        txt_TermsConditions.value="";
        txt_Remarks.value="";
        txt_Remarks2.value="";
        chkCancelled.checked=false;
        chkShortClose.checked=false;
        lblLastPONO.innerText="";
        hidStatusComplete.value="0";
        lblStatus.innerText = "";
        HidGSTScheme.value = "0";
        
       // txtAddress.value ="";
       // txtMobile.value="";
       txtExecutive.value="";
       txtExecutive_ID.value="";
       txtPreaparedby.value="";
       txtPreaparedby_ID.value="";
       txtSIncharge_ID.value="";
       txtSIncharge_Txt.value="";
       txtInchargeDesignation .value="";
       txtInchargeEmail.value="";
       txtInchargeMobile.value="";
       txtIntReference.value="";
      if (txtSIncharge_ID.value !="")
      {
      btnExeNew.value="View";
      }
      else
      {
      btnExeNew.value="New";
      }
        
        cboTax.value="-1";
        chk_Vat.checked=false;
        chk_GST.checked=true;
        chk_GST.disabled=false;
        chk_Vat.disabled=true; 
        cboTax.disabled=true;
        
        chkExcTax.checked=true;
        
        if(hidSupplierID.value!="")
          btnNew.value="View"
        else
          btnNew.value="New"
      
//        chkExcTax.checked=false;
        btnNew.style.display="table-cell";
        btnSearch.style.display="table-cell";
        fnclearCtrl();
        
        postBackHiddenField(pageCtrlBaseStr+"hid_SessClear");
         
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
     var grdOthercharge1 =document.getElementById( otherctrlstrgridbtn + "grdOthercharge");
                  
                    
                   
                    
                 var  GridOtherBtnAdd =document.getElementById( pageCtrlStroc + "GridView_btnAdd");
                 if(GridOtherBtnAdd!=null)
                 GridOtherBtnAdd.style.display="none";
                 
                 var GridOtherBtnUpdate =document.getElementById( pageCtrlStroc + "GridView_btnUpdate");
                 if(GridOtherBtnUpdate!=null)
                 GridOtherBtnUpdate.style.display="none";
                 
                 var GridOtherBtnClear=document.getElementById( pageCtrlStroc + "btnClear");
                 if(GridOtherBtnClear!=null)
                  GridOtherBtnClear.style.display="none";
                    
               if (grdOthercharge1 != null)
              {     
                  for(i=0;i<grdOthercharge1.rows.length;i++)
                   {
                   grdOthercharge1.rows[i].cells[grdOthercharge1.rows[i].cells.length-2].style.display="none";
                   grdOthercharge1.rows[i].cells[grdOthercharge1.rows[i].cells.length-1].style.display="none";
                    }
                    grdOthercharge1.disabled=true;
             }   
             
    
               if (gvoc != null)
              {     
                  for(i=0;i<gvoc.rows.length;i++)
                   {
                   gvoc.rows[i].cells[gvoc.rows[i].cells.length-2].style.display="none";
                   gvoc.rows[i].cells[gvoc.rows[i].cells.length-1].style.display="none";
                    }
                    gvoc.disabled=true;
             }   

         
                   
                   if (btnOtherGridUpdate!=null)
                    btnOtherGridUpdate.disabled = true;
    if  (ModeFlag==true)
    {
        btnNew.style.display="none";
        btnSearch.style.display="none";
        btn_Item=document.getElementById(Gridctrlstr + "btn_Item");
        if(btn_Item != null)
        btn_Item.style.display="none";
        
        cboTax.value="-1";
        cboTax.disabled=true;
        chk_Vat.disabled=true;
        chk_Vat.checked=false;
        chk_GST.disabled=true;
        
        document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").disabled=true;
    }
    fnusctrl_Clear();
}

//        function fnFormatGrid()
//        {
//            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
//            var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
//            
//            if(trimAll(hid_GridFormat.value)!="")
//            {
//                var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
//                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
//            }
//        }

function fnFormatGrid()
{
    var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
    var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
    
    if(trimAll(hid_GridFormat.value)!="")
    {
        var strData =hid_GridFormat.value;//"4$C$0~5$U$1~8$C$1"
        fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
    }
     var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
       if(hidActiveCtrlColorReQ.value=="1")
            fn_SetCtrlColors();
    
    fncolorgrid();
    ctrlColor();
     fnload(1);         
}
        
function fnFocus(flag)
{
    var hfocus=document.getElementById(pageCtrlStr+"hidfocus");
    
    if(hfocus.value=="0")
    {
        txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
        txt_Reference.focus();
    }
} 
   
function startTimeoutTimer()
{
    thisTimer = setTimeout("fnFocus(1)",5);
}

//Nathan - 9-Aug-2008

function fnSupplierSearch(flag)
{
    fnElements();
    if(flag==1)
        window.open("../General/GN_SupplierPopup.aspx?pathflag=11"); 
    if(flag==2)
       {
          if(trimAll(hidSupplierID.value)!="")
             window.open("../Masters/Supplier.aspx?id="+hidSupplierID.value+"&popup=1"); 
          else
             window.open("../Masters/Supplier.aspx?popup=1&Suppliername="+document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value); 
       } 
    if(flag==3)
        window.open("../Masters/Item.aspx?popup=1"); 
}
function fnExecutiveSearch(flag)
{
fnElements ();
    if(flag==1)
        window.open("../General/GN_ExecutivePopup.aspx?pathflag=1"); 
    if(flag==2)
    {
    if(trimAll(txtExecutive_ID.value)!="")
    {
    window.open("../Masters/Executive.aspx?id="+txtExecutive_ID.value+"&name=" + txtExecutive.value+"&popup=1");
    }
    else
    {
        window.open("../Masters/Executive.aspx?id=0" +"&name=" + txtExecutive.value+"&popup=1" );   
        }
        }
}
function fnExecutiveAssign(result)
{
if (result!=1)
{
    fnElements();
var ExecutiveID=result.split(":");
txtExecutive.value=ExecutiveID[1];
txtExecutive_ID.value=ExecutiveID[0];
fnExecutiveSelected();
}
}
function fnsupplierAssign(result)
{

   if(result!=1)
    {
      var strsupplierid= result.split(":");
      txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
      txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
      txt_SupplierID.value=strsupplierid[0];
      txt_Supplier.value=strsupplierid[1];
      fnSupplierselected();
    }  
}

function fnSupplierselected()
{

    fnElements();
    if (gv_ID!=null)
    {  
        if (gv_ID.rows.length > 1)
        {
            hidSupplierID.value=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
            hidSupplierName.value=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value;
            txt_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
            
        }   
        else
        {
            hidSupplierID.value=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
            hidSupplierName.value=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value;
            txt_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
        }
    }
    hidSupplierID.value=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
    hidSupplierName.value=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value;
    txt_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value; 
    
    if(hidSupplierID.value!="")
      btnNew.value="View"
    else
      btnNew.value="New"
     
      strparam = fnconcat("SupplierID" , OleDbTypeInteger  ,txt_SupplierID.value,0);   
      fnCallWS("PurchaseOrderService",strparam,"GetSupplierGST","fnSupplierGST")
      //fnCallWS("PurchaseOrderService",strparam,"GetSupplierContact","fnSupplierInchargeAssign")   
    //postBackHiddenField(pageCtrlBaseStr+"hid_SessClear");
    //postBackHiddenField(pageCtrlBaseStr+"hidSupplierSessClear");
  //  fnclearCtrl();
}
  
   function fnSupplierGST(result)
        {   
     //
         var strerrmsg="";
         strmessage = "";  
         fnElements();
         var res = result;
         var det = res.split("^");
         hidSupplierStateID.value=det[0];
         hidSupplierGST.value = det[1];
           //if(det[0] <= 0)
           // {
           //  if (fnCompareDt(txt_Date .value,hidGSTApplicable.value) != 2)
           //     {
           //     strerrmsg+="Supplier State\n";
           //     }
           // }
           // if (det[1] != 1){
           //     if (fnCompareDt(txt_Date.value,hidGSTApplicable.value) != 2)
           //     {
           //     strerrmsg+="Supplier GST No\n";
           //      }
       //    } 
         if (det[2] > 0) {
             HidGSTScheme.value = det[2]
         }
         if (det[2] != 4)
         {
             if (det[0] <= 0) {
                 if (fnCompareDt(txt_Date.value, hidGSTApplicable.value) != 2) {
                     strerrmsg += "Supplier State\n";
                     txtAddress.value = "";
                 }
             }

             if (det[1] != 1) {
                 if (fnCompareDt(txt_Date.value, hidGSTApplicable.value) != 2) {
                     strerrmsg += "Supplier GST No\n";
                     txtAddress.value = "";
                 }
             }
         }
               
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value = "";
                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value= "";
                txtInchargeEmail .value="";
                txtInchargeMobile.value="";
                txtSIncharge_Txt.value="";
                txtSIncharge_ID.value="";
                return false;
            }
           else
         return true;
         }      
        
function updateChecking()
{
    fnGetGridElements();
    if(trimAll(txtItemId.value)=="")
        return true;
    else
    return false;
}
//Ramakrishnan 17-Sep-2011
function fnSupplierValidate()
{
    fnElements();
    if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="0")
    {
        btnNew.value="New";
        hidSupplierID.value="";
        hidSupplierName.value="";
        txtSIncharge_ID.value="";
        txtSIncharge_Txt.value="";
        txtInchargeDesignation.value="";
        txtInchargeMobile.value="";
        txtInchargeEmail.value="";
    }   
    else
        btnNew.value="View"
}
             
function fn_ChkVat()
{
    fnElements();
    hidsetfocus.value = "1";
    if(gv_ID.rows.length<=1 || gv_ID==null)
    {
        if(chk_Vat.checked==true)
        {
            postBackHiddenField(pageCtrlBaseStr+"hidChkStatus");
            cboTax.value="-1"; 
            cboTax.disabled=true; 
        }
        else
        {
            postBackHiddenField(pageCtrlBaseStr+"hidChkStatus");
            cboTax.disabled=false; 
        }
        return false;
    }
    else
    {
        if(chk_Vat.checked==false)
        { 
            cboTax.disabled=false;
            hid_ChangeIndex.value="1";
            postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
            postBackHiddenField(pageCtrlBaseStr+"hidChkStatus");
            return true;
        }
        else
        { 
          cboTax.value="-1"; 
          cboTax.disabled=true; 
          hid_ChangeIndex.value="2";
          postBackHiddenField(pageCtrlBaseStr+"hidChkStatus");
          postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
          return true;
        }
    }
    return false;
}

function fn_ChkGST()
    {

      fnElements();
     
   var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkVat");
   var cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax");
   
   if (chk_GST.checked == true)
      {
        chk_Vat.disabled=true;
        cbo_Tax.disabled = true;
        chk_Vat.checked=false; 
        cbo_Tax.value="-1";        
      }
   else
   {
     chk_Vat.disabled=false;
     cbo_Tax.disabled = true;
     chk_Vat.checked=true; 
    cbo_Tax.value="-1"; 
     //pnlchkVat.style.display = "table-cell"; 
   }   
  postBackHiddenField(pageCtrlBaseStr+"hidChkStatus");
  postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
  }
                    
function chkStatus()
{
    fnElements();
    chkExcTax = document.getElementById(ctrlBasestr+"chkExcTax");
    hidsetfocus.value = "2";
    postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
    return true;
}
function fnSuppliereExecutive(result)
{

         var strerrmsg="";
         strmessage = "";  
         fnElements();
         var res = result;
         var det = res.split("^");
         var SuppID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
         var Supp=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value;
      
//           if (det.length !=0)
//                    {
//                      if (SuppID >0)
//                        {
//                    
//                        txtAddress.value= det[0] +  "\n" + det[1] +  "\n" + det[2] +" - " + det[3];
//                        txtMobile .value= det[4];
//                        }
//                        else
//                        {
//                        txtMobile.value="";
//                        txtAddress.value ="";
//                        }
//                        
//                    }
         }      

function fnExecutiveValidate()
{
//
fnElements();
if ((txtExecutive_ID.value !="")||(txtExecutive_ID.value !=0))
      {
      btnExeNew.value="View";
      }
      else
      {
      btnExeNew.value="New";
      }

}
function  fnExecutiveSelected()
{
fnElements();
if ((txtExecutive_ID.value !="")||(txtExecutive_ID.value !=0))
      {
      btnExeNew.value="View";
      }
      else
      {
      btnExeNew.value="New";
      }
}

function fnExecutiveassign(result)
{
   if(result!=1)
   {
       fnElements();
      var ExecutiveID= result.split(":");
      txtExecutive_ID = document.getElementById(pageCtrlBaseStr + "OurExecutive_id");
      txtExecutive = document.getElementById(pageCtrlBaseStr + "OurExecutivee_txtsearch");
      txtPreparedby.value=strsupplierid[1];
      btnExeNew.value="View"
      fnSupplierselected();
    }
}

function fnIncchargeValidate()
  {
  //
  fnElements();
  var strerrmsg="";
      
        if(trimAll(txt_SupplierID .value)=="" || trimAll(txt_SupplierID.value)=="0") 
                    strerrmsg+="Supplier \n"; 
                    
               if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                {
                  txtParam=document.getElementById(pageCtrlBaseStr+"UsrCtrlSupIncharge_webfnparam");
                  txtParam.value ="," + txt_SupplierID.value;
                   if(trimAll(txtSIncharge_ID.value)=="" || trimAll(txtSIncharge_ID.value)=="0")
                  {
                  txtSIncharge_ID.value="";
                  txtSIncharge_Txt .value="";
                  txtInchargeDesignation.value="";
                  txtInchargeEmail.value="";
                  txtInchargeMobile.value="";
                  } 
                  return true;
                  }
                 
  }
  function fnInchargeSelected()
  {
  //debugger ;
  fnElements ();
   strparam = fnconcat("SupplierContactID" , OleDbTypeInteger  , txtSIncharge_ID.value,0);
  fnCallWS("PurchaseOrderService",strparam,"GetInchargeContac","fnInchargegetDetails")
  }
  function fnInchargegetDetails(result)
  {
  //
  if (result!=null)
  {
  fnElements ();
  var strdetails = result.split("^");
 
  txtInchargeMobile.value=strdetails[0];
  txtInchargeEmail.value=strdetails[1];
  txtInchargeDesignation.value=strdetails[2];
  }
  }
  