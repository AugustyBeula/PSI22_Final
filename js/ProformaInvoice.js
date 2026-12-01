// JScript File
var strService="ProformaInvoiceService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
 
  var txtVNO;
  var txtDate;
  var txtCustomer
  var txtReference;
  var txtRemarks;
  var hidpb;
  var hidbranch;
  var hidpyear;
  var hidcustomerid;
  var gv_ID;
  var txt_Amount;
  var cboOthercharge;
////  var cboInvoiceType;
  var ChkIsVat;
////  var cboStockPoint;
  var cboBillAgainst;
  var cboTax;
  var gvtax;  
  var btnOtherGridAdd;
  var btnOtherGridUpdate;
  var btnOtherGridReset;
  var hidBAChange;
  var strmessage;
  var hidqtyoverride;
  var divstkpnt;
  var hidservicetaxyesno;
  var hidservicetaxpercent;
  var hidswacchtaxpercent;
  var hidkrishitaxpercent;
  var gvLabour;
  var gvtotal;
  var btnnewitem;
  var btnDcPurchase;
  var btnnew;
  var cboSalesExecutive;
  var gvlabourentry;
  var bolformreset=false;
  var lobourgrid;
  var gvoc;
  var hidPrintPrePrint;
  var chkForm17;
  var txtAddress;
  var ExecutiveSearch;
  var ExecutiveSearchID;
  var btnSearchExe;
  var btnSalesNew;
  var lblEmailmsg; 
  var btnMail;
  var hidCountryID;
  var ExeMobileID;
////  var cboSaleType;
//      var hidOnlineSaleOrder;
  
  var PreaparedbyName;
  var PreaparedbyID;
  var hidGSTApplicableDate;
  var hidCustomerStateID;
  var hidCustomerGST;
  var chkisGST;
  
  var cboGSTBillType;
  var txtDeliveryAddress;
  
    function fnservice()
    {    
        return strService;
    }
    
    function fnElements()
    {    
        
        divstkpnt=document.getElementById(pageCtrlBaseStr+"divstkpnt");
        hidBAChange=document.getElementById(pageCtrlBaseStr+"hidBAChange");  
////        cboInvoiceType=document.getElementById(pageCtrlBaseStr+"cboInvoiceType");
        ChkIsVat = document.getElementById(pageCtrlBaseStr + "chkIsVat");
////        cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
        cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
        cboTax=document.getElementById(pageCtrlBaseStr+"cboTax");
        hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
        gvtax=document.getElementById(pageCtrlBaseStr+"gvtax");
        txtVNO=document.getElementById(pageCtrlBaseStr+"txtVNO");
        txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
        txtCustomer=document.getElementById(pageCtrlBaseStr+"txtCustomer");
        txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");                                              
        txtRemarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
        hidpb=document.getElementById(pageCtrlBaseStr+"hidpb");
        hidbranch=document.getElementById(pageCtrlBaseStr+"hidbranch");
        hidpyear=document.getElementById(pageCtrlBaseStr+"hidpyear");
        hidcustomerid=document.getElementById(pageCtrlBaseStr+"hidcustomerid");
        gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
        gvlabourentry =document.getElementById(pageCtrlStrLabour+"GV_IdeaGrid");
        gvoc=document.getElementById(pageCtrlStroc +"GV_IdeaGrid");
        txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
        hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");
        hidservicetaxyesno=document.getElementById(pageCtrlBaseStr+"hidservicetaxyesno");
        hidservicetaxpercent=document.getElementById(pageCtrlBaseStr+"hidservicetaxpercent");
        hidswacchtaxpercent=document.getElementById(pageCtrlBaseStr+"hidswacchtaxpercent");
        hidkrishitaxpercent=document.getElementById(pageCtrlBaseStr+"hidkrishitaxpercent");
        gvLabour=document.getElementById(pageCtrlBaseStr+"gvLabour");
        gvtotal=document.getElementById(pageCtrlBaseStr+"gvtotal");
        btnDcPurchase=document.getElementById(pageCtrlBaseStr+"btnDcPurchase");
        cboSalesExecutive=document.getElementById(pageCtrlBaseStr+"cboSalesExecutive");
        hidPrintPrePrint=document.getElementById(pageCtrlBaseStr+"hidPrintPrePrint");
        chkForm17=document.getElementById(pageCtrlBaseStr+"chkForm17");
        btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
        txtAddress=document.getElementById(pageCtrlBaseStr+"txtAddress");
        ExecutiveSearch=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch");
        ExecutiveSearchID=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id");
        btnSearchExe=document.getElementById(pageCtrlBaseStr+"btnSearchExe");
        btnSalesNew=document.getElementById(pageCtrlBaseStr+"btnSalesNew");
////        cboSaleType=document.getElementById(pageCtrlBaseStr+"cboSaleType");
        PreaparedbyName=document.getElementById(pageCtrlBaseStr+"Preaparedby_txtsearch");
        PreaparedbyID=document.getElementById(pageCtrlBaseStr+"Preaparedby_id");
        
        hidOnlineSaleOrder = document.getElementById(pageCtrlBaseStr+"hidOnlineSaleOrder");
        lblEmailmsg=document.getElementById(pageCtrlBaseStr+"lblEmailmsg");
        btnMail=document.getElementById(pageCtrlBaseStr+"btnMail");
        
        hidGSTApplicableDate = document.getElementById(pageCtrlBaseStr+"hidGSTApplicableDate");
        hidCustomerStateID = document.getElementById(pageCtrlBaseStr+"hidCustomerStateID");
        hidCustomerGST = document.getElementById(pageCtrlBaseStr+"hidCustomerGST");
        chkisGST       = document.getElementById(pageCtrlBaseStr+"chkisGST");
        hidCountryID = document.getElementById(pageCtrlBaseStr + "hidCountryID");
        ExeMobileID=document.getElementById(pageCtrlBaseStr+"txt_ExeMobile");
        
        cboGSTBillType = document.getElementById(pageCtrlBaseStr+"cboGSTBillType");    
        txtDeliveryAddress = document.getElementById(pageCtrlBaseStr + "txtDeliveryAddress");
        hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
        
    }

    function fnopenexecutive()              
    {
       fnElements();
//        window.open("../Masters/Executive.aspx?id=0&name=" + document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value ); 
          if (ExecutiveSearchID.value !="" && ExecutiveSearchID.value != "0")  
          {
            window.open("../Masters/Executive.aspx?popup=1&id="+ExecutiveSearchID.value); 
          }
          else
          {
            window.open("../Masters/Executive.aspx?popup=1&name="+ExecutiveSearch.value); 
          }
          
    }

    function fnothergrid()
    {
        var strerrmsg="";
        cboOthercharge=document.getElementById(pageCtrlBaseStr+"cboOthercharges");
        txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
        
        if(cboOthercharge.value=="-1")
            strerrmsg+="OtherCharges \n";
            
        if(txt_Amount.value=="")
            strerrmsg+="Amount \n";
            
        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        else
            return true;
    }
//Ideatec 29-Jul-2008 Nathan
//function fnExecutiveAssign(result)
//{
//    var strid= result.split(":");
//    document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value=strid[0];
//    document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value=strid[1];
//    document.getElementById(pageCtrlBaseStr+"btnSalesNew").focus();    
//}

//function fnExecutivePopup()
//{
//    window.open("../General/GN_ExecutiveSearch.aspx?pathflag=1"); 
//}
    function fnExecutiveAssign(result)
    {
   
        var strid= result.split(":");
        var ExecutiveSearch=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id");
        var ExecutiveSearch_txt=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch");
        ExecutiveSearch.value=strid[0];
        ExecutiveSearch_txt.value=strid[1];
//        window.focus();
//        ExecutiveSearch_txt.focus();
        fnExecutiveselected();
    }

    function fnExecutivePopup()
    {
        window.open("../General/GN_ExecutivePopup.aspx?pathflag=1"); 
    }
//Ideatec 29-Jul-2008 Nathan

    function fnCustomerSearch(flag)
    {
        if(flag==1)
            window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
        if(flag==2)
        {
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="")
            window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value); 
            else
            window.open("../Masters/Customer.aspx?id="+document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value+"&popup="+1);
        }
        if(flag==3)
            window.open("../Masters/Item.aspx?popup=1"); 
    }

    function fncustomerAssign(result)
    {
        var strcustomerid= result.split(":");
        txtcustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
        txt_customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
        txtcustomerID.value=strcustomerid[0];
        var custnme = strcustomerid[1];
        var custnmes = custnme.split("/")
        txt_customer.value= custnmes[0];
        document.getElementById(pageCtrlBaseStr+"btnnew").focus();    
        fncustomerselected();
    }
    
    function fnValidedCustExe()
    {
        fnElements();
        
         if(fnRestrictSplChars()==false)
            return false;
         else
            return true;
    }

    function fnExecutiveselected()
    {
        var ExeID;
        var strExecutive =document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value;
        var strSplit=strExecutive.split(",")
        var ExecutiveName= strSplit[0];
       
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value=ExecutiveName;
        ExecutiveSearchID= document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value;
        
        var btnSalesNew=document.getElementById(pageCtrlBaseStr+"btnSalesNew");   
        if(ExecutiveSearchID.value =="" || ExecutiveSearchID.value =="0")
           btnSalesNew.value="New";
        else
           btnSalesNew.value="View"
        
        strparam = fnconcat("ExecutiveID" , OleDbTypeInteger  ,ExecutiveSearchID,0);
        fnCallWS("ProformaInvoiceService",strparam,"GetExeMobile","fnExecMobile")
        
     //   document.getElementById(pageCtrlBaseStr+"txt_ExeMobile").value=ExeMobile;
    }
    
    
    function fnExecMobile(result)
    {
    
    var res = result;
    var txt_ExeMobile=document.getElementById(pageCtrlBaseStr+"txt_ExeMobile");
        if (res==null)
         txt_ExeMobile.value=res;
        else
         txt_ExeMobile.value=res;
    }
    

    function fncustomerselected()
    {
        fnElements();

        var strCustomer_Type =document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
        var strSplit=strCustomer_Type.split(",")
        var CustomerID = strSplit[0];
        var strparam="";
        
        if(strSplit[1]==1)
        {
            chkForm17.checked=true;
            chkForm17.disabled=true;
        }
        else
        {
            chkForm17.checked=false;
            chkForm17.disabled=true
        }
        
        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value=CustomerID;
        
        strparam = fnconcat("CustomerID" , OleDbTypeInteger  ,CustomerID,0);
        fnCallWS("ProformaInvoiceService",strparam,"GetCustomerAddress","fnCustomerAddress")


        if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="0")
            btnNew.value="New";
        else
            btnNew.value="View"
        
        if (gv_ID!=null)
        {  
            if (gv_ID.rows.length > 1)
            { 
                var r;
                if (cboBillAgainst.value!="1" || cboBillAgainst.value!="6")
                {
                    r =true; //confirm("Data Entered will be cleared. Do you want to continue?")
                }
                else
                {
                    r = confirm("Data Entered will be changed according to the customer selected. Do you want to continue?")
                }
                if (r == true)
                {
                    hidcustomerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                    postBackHiddenField(pageCtrlBaseStr+'customerselected');
                }
                else
                {
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value = "";
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value = "";
                    return false;
                }
            }   
            else
            {
                hidcustomerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
            }
        } 
        else
        {
            hidcustomerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
        }
        
        if (cboBillAgainst.value!="1" || cboBillAgainst.value!="6")
        {
            DDL_NO=document.getElementById(Gridctrlstr+"DDL_NO_txtsearch").value="";
            DDL_NOID=document.getElementById(Gridctrlstr+"DDL_NO_id").value="";
            clearboxes(1);
        }
        else
        {
            txtPartnumber=document.getElementById(Gridctrlstr+"DDL_PN_txtsearch").value="";
            txtPartnumberid=document.getElementById(Gridctrlstr+"DDL_PN_id").value="";
            clearboxes(2);
        }
    }
    
    
    
    

    function fnCustomerAddress(result)
    {
        var res = result;
        var det = res.split("^");
        var txtAddress=document.getElementById(pageCtrlBaseStr+"txtAddress");

//        if (det.length !=0)
//        {
//            txtAddress.value= det[0] + "\n" + det[1] +"\n" + det[2] +" - " + det[3];
//        }
        
        hidCustomerGST.value = det[5];
        hidCountryID.value = det[7];
            if (det[5] == 1 && (det[4] > 0))
            {
            if (det.length !=0)
            {
                txtAddress.value= det[0] + "\n" + det[1] +"\n" + det[2] +" - " + det[3];
                hidCustomerStateID.value = det[4];
                if (det[6] == 0)
                     cboGSTBillType.value = "-1";
                else 
                     cboGSTBillType.value = det[6];
            }
            }
            else{
                var strerrmsg="";
                if (fnCompareDt(txtDate.value, hidGSTApplicableDate.value) != 2) {
                    if (det[7] == "1") {
                        if (det[5] == "0") {
                            strerrmsg = "Customer GST should be Exempted or Must GST No \n";
                        }

                        if (det[4] == 0 || det[4] == -1) {
                            strerrmsg += "Customer State \n";
                        }

                        alert(strerrmsg);
                        document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id").value = "";
                        document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch").value = "";
                        return false;
                    }
                    else {
                        if (det.length != 0) {
                            txtAddress.value = det[0] + "\n" + det[1] + "\n" + det[2] + " - " + det[3];
                            hidCustomerStateID.value = det[4];
                            if (det[6] == 0)
                                cboGSTBillType.value = "-1";
                            else
                                cboGSTBillType.value = det[6];
                        }
                    }
                }
                else {
                    if (det.length != 0) {
                        txtAddress.value = det[0] + "\n" + det[1] + "\n" + det[2] + " - " + det[3];
                        hidCustomerStateID.value = det[4];
                        if (det[6] == 0)
                            cboGSTBillType.value = "-1";
                        else
                            cboGSTBillType.value = det[6];
                    }
                }
                                  
            }
            postBackHiddenField(pageCtrlBaseStr + 'HidCustomerChange');

    }
    
    function fnvalidate()
    {
        
        var strerrmsg="";
        strmessage = "";
        fnElements();
        fnGetGridElements();
        
        //Ideatec 29-Jul-2008 Nathan
        if(fnRestrictSplChars()==false)
            return false;
        //Ideatec 29-Jul-2008 Nathan
        
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
            strerrmsg+="Customer\n";
            
        if(trimAll(hidcustomerid.value) =="")
            if(strerrmsg=="") 
                strerrmsg+="Customer\n";
        
        if(trimAll(txtDate.value)=="") 
            strerrmsg+="Date\n";
            
             var tc= txtDeliveryAddress.value.length
            
            if(tc>500) 
                strerrmsg+="Delivery Address length with in 500 Characters\n";
        //Ideatec 29-Jul-2008 Nathan
        //                        var dt = txtDate.value;
        //                        var dts = dt.split("-");
        //                        
        //                       if(hidpyear.value != dts[2])
        //                        strerrmsg+="Date not within financial year\n";
        //Ideatec 29-Jul-2008 Nathan
        
        if (cboBillAgainst.value!="5")
        { 
            if(gv_ID==null)
                strerrmsg+="Add item details to the grid\n";
                
            if (gv_ID!=null)
            {  
                if (gv_ID.rows.length<=1)
                    strerrmsg+="Add item details to the grid\n";
            } 
        }
        
        if (cboBillAgainst.value=="5")
        { 
            
                if(gvlabourentry==null)
                {
                    strerrmsg+="Add labour charges to the grid \n";
                }
                if(gvlabourentry!=null)
                {
                if (gvlabourentry.rows.length<=1 )
                {
                    strerrmsg+="Add labour charges to the grid \n";
                }
                }
        }
        
        
////        if (hidOnlineSaleOrder.value == 1) 
////            {
////            if(trimAll(cboInvoiceType.value)!="4")
////                strerrmsg+="Select OnLineSales in Invoice Type\n";
////            }
////        else if (hidOnlineSaleOrder.value != 1)
////            {
////            if(trimAll(cboInvoiceType.value)=="4")
////                strerrmsg+="Select correct Invoice Type because its not a OnLineSales Order\n";
////            } 
        
        
           //Nathan  19-Dec-2009
        if(document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value=="")              
            strerrmsg+="Sales Executive\n";
            
//        if (cboBillAgainst.value=="4")
//        { 
//            if(gv_ID==null)
//            {
//                if(gvLabour==null)
//                {
//                    strerrmsg+="Item details (or) Labour Charges Details \n";
//                }
//            }
//            if (gv_ID!=null)
//            {  
//                if (gv_ID.rows.length<=1 )
//                {
//                    if(gvLabour==null)
//                    {
//                        strerrmsg+="Item details (or) Labour Charges Details\n";
//                    }
//                }
//            } 
//        }
        
//        if (cboBillAgainst.value=="1" || cboBillAgainst.value=="6")
//        { 
//            if(gv_ID==null)
//            {
//                if(gvlabourentry==null)
//                {
//                    strerrmsg+="Item details (or) Labour Charges Details\n";
//                }
//            }
//            if (gv_ID!=null)
//            {  
//                if (gv_ID.rows.length<=1 )
//                {
//                    if (gvlabourentry!=null)
//                    {
//                    if(gvlabourentry.rows.length<=1)
//                    {
//                        strerrmsg+="Item details (or) Labour Charges Details\n";
//                    }
//                    }
//                }
//            } 
//        }
        
//        if(trimAll(cboInvoiceType.value)=="-1")
//            strerrmsg+="Invoice Type\n";
            
//        if(cboBillAgainst.value=="1" || cboBillAgainst.value=="2")   
//        {
//            if(trimAll(cboStockPoint.value)=="-1")
//                strerrmsg+="Stock Point\n";
//        }
        
        if(trimAll(cboBillAgainst.value)=="-1")
            strerrmsg+="Bill Against\n";
            
        if (cboGSTBillType.value == "-1")
            strerrmsg+="GSTBillType \n";      

        if (cboBillAgainst.value!="5")
        {                 
            if (ChkIsVat.checked==false && chkisGST.checked==false)    
            {
                if(trimAll(cboTax.value)=="-1")
                    strerrmsg+="Tax\n";
            }
        
        }
        

        if(PreaparedbyID.value=="")
           strerrmsg+="Prepared by\n";
         
        
        if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
            if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                strerrmsg+="Invoice Date should be Less than or Equal to Current Date\n";
            else        //Ideatec 29-Jul-2008 Nathan
            {
                var strErrdt=fnChkFinDate(txtDate.value,"Invoice");
                
                if(strErrdt!="1")
                    strerrmsg +=strErrdt;
            }    //Ideatec 29-Jul-2008 Nathan
            
        var tr= txtRemarks.value.length
        
        if(tr>1000) 
            strerrmsg+="Enter Remarks length with in 1000 Characters";
            
        if (fnCompareDt(txtDate.value,hidGSTApplicableDate.value) == 2)
             {
               if (chkisGST.checked==true)
                   strerrmsg+="Vat or Tax Only Applicable\n";  
               else if(ChkIsVat.checked==false && trimAll(cboTax.value)=="-1")  
                  strerrmsg+="Vat or Tax \n";
             }    
             else
             {
             if (chkisGST.checked==false)
             {
               strerrmsg+="GST Only Applicable\n";
             }
             if(ChkIsVat.checked==false && cboTax.value=="-1" && chkisGST.checked!=true)
             strerrmsg+="GST\n";
             
             if (document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id").value != "")
                 if (hidCountryID.value == "1") {
                     if (hidCustomerGST.value != 1) {
                         strerrmsg += "Customer GST should be Exempted or Must GST No\n";
                     }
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
      
    function BillAgainstChanged()
    {
        cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
////        cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
        txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");                                              
        pLabour=document.getElementById(pageCtrlBaseStr+"pLabour");
        btnnewitem=document.getElementById(pageCtrlBaseStr+"btnnewitem"); 
        btnDcPurchase=document.getElementById(pageCtrlBaseStr+"btnDcPurchase");
        btnnew=document.getElementById(pageCtrlBaseStr+"btnnew");
        pnlFOURTHLEVEL=document.getElementById(pageCtrlBaseStr+"pnlFOURTHLEVEL");   
        
        var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkIsVat")
        var cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax")
        
    
        if(cboBillAgainst.value=="5")
        {
            chk_Vat.disabled=true;
            cbo_Tax.disabled=true;
        }
        else
        {
            if(chkisGST.checked==true)
                {
                chk_Vat.disabled=true;
                chk_Vat.checked=false;
                cbo_Tax.disabled=true;
                cbo_Tax.value="-1"
                }
                else if(chk_Vat.checked==true)
                {
                chk_Vat.disabled=false;
                chk_Vat.checked=true;
                chkisGST.disabled=true;
                chkisGST.checked=false;
                cbo_Tax.disabled=true;
                cbo_Tax.value="-1"
                }
                else
                {
                chk_Vat.disabled=false;
                chk_Vat.checked=false;
                chkisGST.disabled=true;
                chkisGST.checked=false;
                cbo_Tax.disabled=false;
                cbo_Tax.value="-1"
                }
        }
        
        if (cboBillAgainst.value=="1" || cboBillAgainst.value=="6")
        {
            //txtReference.disabled = true;
            if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
            {
                document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "none";     
                document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";
            }
            else
            {
                document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "table-cell";
            }
        }
        else
        {
            txtReference.disabled = false;
            btnnew.style.display = "none";
            if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
            {
                document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";                 
            }
        }
        
        var gv_ID1=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
        pnlFOURTHLEVEL
        if (cboBillAgainst.value=="1" || cboBillAgainst.value=="5" || cboBillAgainst.value=="6")
        {
            pnlFOURTHLEVEL.style.display="table-cell";
        }
        else
        {
            pnlFOURTHLEVEL.style.display="none";
        }
        
        if (cboBillAgainst.value=="5")
        {
            pnlTHIRDLEVEL.style.display="none";
        }
        else
        {
            pnlTHIRDLEVEL.style.display="table-cell";
        }
        
        if (cboBillAgainst.value=="4")
        {
            pLabour.style.display="table-cell";
        }
        else
        {
            pLabour.style.display="none";
        }
        
////        if(trimAll(hidpb.value)=="" || trimAll(hidpb.value)=="0")
////        {
////        if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
////        {
////            cboStockPoint.disabled=false;          
////        }
////        else
////        {
////            cboStockPoint.disabled=true;          
////        }
////        }
        postBackHiddenField(pageCtrlBaseStr+"hidBAChange");
    }
      
      
    function cbovatED()
    {
        var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkIsVat")
        var cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax")
        var Hid_ChangeIndex=document.getElementById(pageCtrlBaseStr+"Hid_ChangeIndex")
        var gv_ID1=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
        
        if (hidpb.value >0 && hidpb.value!=null)
            {
               if(chk_Vat.checked == true)
                 {
                   cbo_Tax.disabled = true;
                   cbo_Tax.value="-1";
                   chkisGST.disabled = true;     
                   chkisGST.checked = false; 
                   postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
                   return true; 
                 }
              else{ 
                    cbo_Tax.disabled = false;
                    chkisGST.disabled = true;       
                    chkisGST.checked = false;
                    postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
                    return true; 
                  }
            }
            else{
            if(chk_Vat.checked==false)
            {
                cbo_Tax.disabled=false;
                postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
                return true;
            }
            else
            {
                cbo_Tax.disabled=true; 
                cbo_Tax.value="-1";
                postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
                return true;
            }
            }
            
        
//        if(chk_Vat.checked==false)
//        {
//            cbo_Tax.disabled=false;
//            postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
//            return true;
//        }
//        else
//        {
//            cbo_Tax.disabled=true; 
//            cbo_Tax.value="-1";        
//            postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
//            return true;
//        }
        return false;
    }

    function invtypechange()
    {
        fnElements();
        var strerrmsg="";
////        cboInvoiceType=document.getElementById(pageCtrlBaseStr+"cboInvoiceType");
        var pnlCredit=document.getElementById(pageCtrlBaseStr+"pnlCredit");
        var pnlCash=document.getElementById(pageCtrlBaseStr+"pnlCash");
        
////        if (cboInvoiceType.value=="-1")
////        {
////            pnlCredit.style.display = "none"
////            pnlCash.style.display = "none"
////        }
////        else if(cboInvoiceType.value=="1")    
////        {
////            pnlCredit.style.display = "none"
////            pnlCash.style.display = "table-cell"
////        }
////        else if(cboInvoiceType.value=="2")    
////        {
////            pnlCredit.style.display = "table-cell"
////            pnlCash.style.display = "none"
////        }
////        else if (cboInvoiceType.value=="3")    
////        {
////            pnlCredit.style.display = "none"
////            pnlCash.style.display = "none"
////        }
////        else if (cboInvoiceType.value=="4")    
////        {
////            pnlCredit.style.display = "none"
////            pnlCash.style.display = "none"
////            
////        }
        
//            if (hidOnlineSaleOrder.value == 1) 
//                {
//                if(trimAll(cboInvoiceType.value)!="4")
//                    strerrmsg+="Select OnLineSales in Invoice Type\n";
//                }
//            else if (hidOnlineSaleOrder.value != 1)
//                {
//                if(trimAll(cboInvoiceType.value)=="4")
//                    strerrmsg+="Select correct Invoice Type because its not a OnLineSales Order\n";
//                } 
//                
//            if(strerrmsg!="")
//            {
//                alert(strerrmsg);
//                return false;
//            }
        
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
             if(updateChecking()==true)
                                {
                var IsForm17=0;
                if(chkForm17.checked==true)
                    IsForm17=1;
                var isvat = 0
                if (ChkIsVat.checked==true)
                    isvat = 1
                ModeFlag=true;
                strparam = fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,0,1);
                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                strparam += fnconcat("Year" , OleDbTypeInteger  , hidpyear.value,1);
                strparam += fnconcat("No" , OleDbTypeBigInt  , 0,1);
                strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                strparam += fnconcat("Reference" , OleDbTypeVarChar  , "" + txtReference.value,1);      
                strparam += fnconcat("CustomerID" , OleDbTypeBigInt , hidcustomerid.value,1);
//                strparam += fnconcat("SaleType" , OleDbTypeInteger , cboInvoiceType.value,1);
                strparam += fnconcat("Against" , OleDbTypeInteger , cboBillAgainst.value,1);
                
                if(cboBillAgainst.value!="5")
                    strparam += fnconcat("IsVat" , OleDbTypeInteger , isvat,1);
                else
                    strparam += fnconcat("IsVat" , OleDbTypeInteger , 0,1);
                
                if(cboTax.value!="-1" && isvat==0)
                {
                    strparam += fnconcat("TaxID" , OleDbTypeInteger , cboTax.value,1); 
                }
                else
                {
                    strparam += fnconcat("TaxID" , OleDbTypeInteger , "",1); 
                }                               
                strparam += fnconcat("ServiceTaxPercent" , OleDbTypeNumeric , hidservicetaxpercent.value,1); 
                
////                if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
////                {                                   
////                    strparam += fnconcat("StockPointID" , OleDbTypeInteger , cboStockPoint.value,1);                                    
////                }
////                else
////                {
////                    strparam += fnconcat("StockPointID" , OleDbTypeInteger , "",1);                                    
////                }
                
                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                strparam += fnconcat("TotalServiceAmount" , OleDbTypeCurrency ,"totseramt",1);                                                                
                strparam += fnconcat("TotalServiceTaxAmount" , OleDbTypeCurrency ,"totsertaxamt",1);                                                                
                strparam += fnconcat("TotalTaxAmount" , OleDbTypeCurrency ,"tottaxamt",1);                                
                strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency ,"tototheramt",1);
                strparam += fnconcat("SubTotalAmount" , OleDbTypeCurrency ,"totsubamt",1);
                strparam += fnconcat("RoundOff" , OleDbTypeCurrency ,"totrndoff",1);
                strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency ,"totgrdamt",1);                                                                
                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtRemarks.value),1);      
                // Nathan 30-May-2009
////                        strparam += fnconcat("FAVoucherID_Spares" , OleDbTypeBigInt , 0,1);
////                        strparam += fnconcat("FAVoucherID_Labour" , OleDbTypeBigInt , 0,1);                           
                // Nathan 30-May-2009
                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                strparam += fnconcat("Form17" , OleDbTypeTinyInt , IsForm17,1);
                if(document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value=="0")
                    strparam += fnconcat("SalesExecutiveID" , OleDbTypeInteger  ,"",1);
                else
                    strparam += fnconcat("SalesExecutiveID" , OleDbTypeInteger  ,document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value,1);
                strparam += fnconcat("SalesVoucherType" , OleDbTypeBigInt  ,1,1);
                strparam += fnconcat("PreparedBy" , OleDbTypeInteger  ,PreaparedbyID.value,1);
                strparam += fnconcat("SwachhB_Cess_Percent" , OleDbTypeNumeric , hidswacchtaxpercent.value,1);
                strparam += fnconcat("TotalSwachhBCessTaxAmount" , OleDbTypeCurrency ,"totalsbctaxAmt",1);
                strparam += fnconcat("KrishiK_Cess_Percent" , OleDbTypeNumeric , hidkrishitaxpercent.value,1);
                strparam += fnconcat("TotalKrishiKCessTaxAmount" , OleDbTypeCurrency ,"totalkkctaxAmt",1);
                if (chkisGST.checked == true)   
                   {                  
                     strparam += fnconcat("isGST" , OleDbTypeInteger,1,1);
                   }
                else
                  {
                    strparam += fnconcat("isGST" , OleDbTypeInteger,0,1);
                   }
               strparam += fnconcat("GStBillType" , OleDbTypeTinyInt,cboGSTBillType.value,1); 
               strparam += fnconcat("DeliveryAddress" , OleDbTypeVarChar  ,fnNewLineChar(txtDeliveryAddress.value),0);   
                 
//           PreaparedbyID;
               return strparam + "^" + hidqtyoverride.value + "^" + hidSessionId.value;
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
                var IsForm17=0;
                if(chkForm17.checked==true)
                    IsForm17=1;
                var isvat = 0
                if (ChkIsVat.checked==true)
                    isvat = 1
                ModeFlag=true;
                strparam = fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,hidpb.value,1);
                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                strparam += fnconcat("Year" , OleDbTypeInteger  , hidpyear.value,1);
                strparam += fnconcat("No" , OleDbTypeInteger  , 0,1);
                strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                strparam += fnconcat("Reference" , OleDbTypeVarChar  ,"" + txtReference.value,1);      
                strparam += fnconcat("CustomerID" , OleDbTypeBigInt , hidcustomerid.value,1);
////                strparam += fnconcat("SaleType" , OleDbTypeInteger , cboInvoiceType.value,1);
                strparam += fnconcat("Against" , OleDbTypeInteger , cboBillAgainst.value,1);
                
                if(cboBillAgainst.value!="5")
                    strparam += fnconcat("IsVat" , OleDbTypeInteger , isvat,1);
                else
                    strparam += fnconcat("IsVat" , OleDbTypeInteger , 0,1);
                
                if(cboTax.value!="-1" && isvat==0)
                {
                    strparam += fnconcat("TaxID" , OleDbTypeInteger , cboTax.value,1); 
                }
                else
                {
                    strparam += fnconcat("TaxID" , OleDbTypeInteger , "",1); 
                }                               
                strparam += fnconcat("ServiceTaxPercent" , OleDbTypeNumeric , hidservicetaxpercent.value,1);
                 
////                if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
////                {                                   
////                    strparam += fnconcat("StockPointID" , OleDbTypeInteger , cboStockPoint.value,1);                                    
////                }
////                else
////                {
////                    strparam += fnconcat("StockPointID" , OleDbTypeInteger , "",1);                                    
////                }
                
                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                strparam += fnconcat("TotalServiceAmount" , OleDbTypeCurrency ,"totseramt",1);                                
                strparam += fnconcat("TotalServiceTaxAmount" , OleDbTypeCurrency ,"totsertaxamt",1);                                                                
                strparam += fnconcat("TotalTaxAmount" , OleDbTypeCurrency ,"tottaxamt",1);                                
                strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency ,"tototheramt",1);
                strparam += fnconcat("SubTotalAmount" , OleDbTypeCurrency ,"totsubamt",1);
                strparam += fnconcat("RoundOff" , OleDbTypeCurrency ,"totrndoff",1);
                strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency ,"totgrdamt",1);                                                                
                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtRemarks.value),1);      
                // Nathan 30-May-2009
////                        strparam += fnconcat("FAVoucherID_Spares" , OleDbTypeBigInt , 0,1);
////                        strparam += fnconcat("FAVoucherID_Labour" , OleDbTypeBigInt , 0,1);                           
                // Nathan 30-May-2009
                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                strparam += fnconcat("Form17" , OleDbTypeTinyInt , IsForm17,1);                    
                if(document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value=="0")
                strparam += fnconcat("SalesExecutiveID" , OleDbTypeInteger  ,"",0);
                else
                strparam += fnconcat("SalesExecutiveID" , OleDbTypeInteger  ,document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value,1);
                strparam += fnconcat("SalesVoucherType" , OleDbTypeBigInt  ,1,1);
                strparam += fnconcat("PreparedBy" , OleDbTypeInteger  ,PreaparedbyID.value,1);
                strparam += fnconcat("SwachhB_Cess_Percent" , OleDbTypeNumeric , hidswacchtaxpercent.value,1);
                strparam += fnconcat("TotalSwachhBCessTaxAmount" , OleDbTypeCurrency ,"totalSBCTaxAmt",1);
                strparam += fnconcat("KrishiK_Cess_Percent" , OleDbTypeNumeric , hidkrishitaxpercent.value,1);
                strparam += fnconcat("TotalKrishiKCessTaxAmount" , OleDbTypeCurrency ,"totalKKCTaxAmt",1);
                if (chkisGST.checked == true)   
                     {                  
                     strparam += fnconcat("isGST" , OleDbTypeInteger,1,1);
                     }
                     else
                     {
                     strparam += fnconcat("isGST" , OleDbTypeInteger,0,1);
                     }
                strparam += fnconcat("GStBillType" , OleDbTypeTinyInt,cboGSTBillType.value,1);   
                strparam += fnconcat("DeliveryAddress" , OleDbTypeVarChar  ,fnNewLineChar(txtDeliveryAddress.value),0);   
                return strparam + "^" + hidqtyoverride.value + "^" + txtVNO.value + "^" + hidSessionId.value;
            break;
              }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
            
            case "delete":
                ModeFlag=true;
                strparam = fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,hidpb.value,0);
                return strparam + "^" + txtVNO.value + "^" + hidSessionId.value;
                break;

            case "clear":
                return hidSessionId.value;
                break;
            
            case "Search":                                                                 
                return "../Search/Search2005.aspx?tgnm=sr_proformainvoice";
            break;
            
            case "Report":
                //window.open("../Reports/RP_SalesInvoiceReg.aspx");
                window.open("../Reports/RP_ProformaInvoiceReg_new.aspx");
            break;
            
           case "print":            
            if (chkisGST.checked == true) {
//                window.open("../Reports/RP_ProformaInvoices.aspx?ProformaInvoiceID=" + hidpb.value + "&isGST=1");
                  window.open("../Reports/RP_SalesProformaInvoiceGSTNew.aspx?ProformaInvoiceID=" + hidpb.value + "&isGST=1");
            }
            else {
                window.open("../Reports/RP_ProformaInvoices.aspx?ProformaInvoiceID=" + hidpb.value + "&isGST=0");
            }            
            break;
        }
    }
         function updateChecking()
            {
              fnGetGridElements();
              if(trimAll(txtItemId.value)=="")
              return true;
              else
              return false;
            }  
        
    function fnGeneral()
    {

    }
    
    function fnInsert(result)
    {
        
        var btnMail=document.getElementById(pageCtrlBaseStr+"btnMail");
        var lblMsg=document.getElementById("lblmsg");
        var divaadd=document.getElementById("divadd");
        var lblAlertMsg=document.getElementById("lblAlertMsg");
              if(lblAlertMsg!=null)
              lblAlertMsg.innerHTML="";            
              
        if(result== -1  ||  result==-100)
        {
            
            divadd.style.display ="table-cell";
            if(result!="-1")
            fnDisErr("Quotation / Proforma Invoice : "+result, 1, "Insertion", "Inserted" ,lblMsg );
            else
            fnDisErr("Quotation / Proforma Invoice ",result, "Insertion", "Inserted" ,lblMsg );
        }
        else
        {
            if(result.indexOf(":")!="-1")
            {
                var dcid = new Array();
                dcid= result.split(":");
                var strCostmsg="";
                if(fnIsValidNumber(dcid[1])==true)
                {
                    btnMail.style.display ="table-cell";
                    txt_VNO=document.getElementById(pageCtrlBaseStr+"txtVNO");   
                    txt_VNO.value = dcid[1]
                    hiddc=document.getElementById(pageCtrlBaseStr+"hidpb");
                    hiddc.value =  dcid[0];
                    if(dcid.length>=2)
                        strCostmsg = dcid[2];
                    if (strCostmsg == 0)
                        strCostmsg=""
                    lblMsg.innerText ="New Quotation / Proforma Invoice : "+ dcid[1]+ " Successfully Saved." +"\n"+ strCostmsg;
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
        var strResult = result.split(":");
        var strResultDis = result;
        result=strResult[0];
        
        if(result== -1  ||  result==-100)
        {
            divamod.style.display="table-cell";
            fnDisErr("Quotation / Proforma Invoice", result, "Updation", "Updated",lblMsg  );
            fnusrctrl_moddelBlock();
        }
        else
        {
            if(fnIsValidNumber(result)==true)
            {
                if(result=="1")
                {
                    fnDisErr("Quotation / Proforma Invoice", result, "Updation", "Updated",lblMsg  );
                    fnctrlSetting();
                    lblMsg.innerText=lblMsg.innerText+"\n"+strResult[1];
                }
                else
                {
                    divamod.style.display="table-cell";
                    lblMsg.innerText=strResultDis;
                }
            }
            else
            {
                divamod.style.display="table-cell";
                lblMsg.innerText=strResultDis;
            }
        }
    }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Invoice", result, "Deletion", "Deleted",lblMsg  );
//          }
    
    function fnDelete(result)
    {
        var lblMsg=document.getElementById("lblmsg");
        var btnMail=document.getElementById(pageCtrlBaseStr+"btnMail");
        if(!isNaN(result))
        {
            btnMail.style.display ="none";
            fnDelDisErr("Quotation / Proforma Invoice", result, "Deletion", "Deleted",lblMsg);
        }
        else
            fnDelErr("Quotation / Proforma Invoice",lblMsg);
    }
        
    function fnclear()
    {    
        fnElements();
        if(ModeFlag==false)
        {
            txtVNO.value = "";
            txtDate.value = "";
            // txtCustomer.value = "";
            txtReference.value = "";
            txtRemarks.value = "";
            hidpb.value = "0";
            hidbranch.value = "";
            hidpyear.value = "";
            hidcustomerid.value = "";
            hidOnlineSaleOrder.Value = "";                       
////            cboInvoiceType.value = "-1";
            chkForm17.checked=false;
            invtypechange();
            chkisGST.style.display="table-cell";
            chkisGST.disabled=false;
            chkisGST.checked=true;
            
            cboGSTBillType.value="-1";
            txtDeliveryAddress.disabled=false;
            txtDeliveryAddress.value="";
            
            ChkIsVat.style.display="table-cell";
            ChkIsVat.disabled=true;
            ChkIsVat.checked=false;
            txtAddress.value="";
            ExecutiveSearch.disabled=false;
            ExecutiveSearchID.disabled=false;
            btnSearchExe.style.display="table-cell";
            btnSalesNew.style.display="table-cell";
            
            btnNew.value="New";
            btnSalesNew.value="New";
            
            ExeMobileID.value="";
            
////            cboInvoiceType.disabled=false;
////            cboSaleType.disabled=false;
////            cboSaleType.value="1";
            
            //    alert(cboStockPoint.options.length);
            
////            if(cboStockPoint.options.length==2)
////                cboStockPoint.selectedIndex=1;
////            else
////                cboStockPoint.value = "-1";
            lblEmailmsg.innerText="";
            cboBillAgainst.value = "1";
            cboBillAgainst.disabled=false;
            cboTax.value = "-1";
            cboTax.disabled=true;
            hidqtyvalidateresult=0;
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value="";
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value="";
            cboBillAgainst.disabled = false;
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=false;
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems").disabled=false;
            document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_lstitems").disabled=false;
            document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value="";
            document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value="";
            document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "table-cell";     
            document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "table-cell";
            bolformreset = true
            document.getElementById(pageCtrlBaseStr+"btnSalesNew").disabled = false;     
            document.getElementById(pageCtrlBaseStr+"btnSearchExe").disabled = false;     
            document.getElementById(pageCtrlBaseStr+"btnnew").disabled = false;     
            document.getElementById(pageCtrlBaseStr+"btnSearch").disabled = false;   
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").className = "txtbox"
            
            PreaparedbyName.value=""
            PreaparedbyName.disabled=false;
            PreaparedbyID.value=""
            PreaparedbyID.disabled=false;
            
            var  GridBtnAdd =document.getElementById( pageCtrlStrLabour + "GridView_btnAdd");
            if(GridBtnAdd!=null)
                GridBtnAdd.style.display="table-cell";
                
            var GridBtnUpdate =document.getElementById( pageCtrlStrLabour + "GridView_btnUpdate");
            if(GridBtnUpdate!=null)
                GridBtnUpdate.style.display="none";
                
            var GridBtnClear=document.getElementById( pageCtrlStrLabour + "btnClear");
            if(GridBtnClear!=null)
                GridBtnClear.style.display="table-cell";
                
            GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
            if(GridBtnAdd!=null)
                GridBtnAdd.style.display="table-cell";
                
            GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
            if(GridBtnUpdate!=null)
                GridBtnUpdate.style.display="none";
                
            GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
            if(GridBtnClear!=null)
                GridBtnClear.style.display="table-cell";
                
            GridBtnAdd =document.getElementById( pageCtrlStroc + "GridView_btnAdd");
            if(GridBtnAdd!=null)
                GridBtnAdd.style.display="table-cell";
                
            GridBtnUpdate =document.getElementById( pageCtrlStroc + "GridView_btnUpdate");
            if(GridBtnUpdate!=null)
                GridBtnUpdate.style.display="none";
                
            GridBtnClear=document.getElementById( pageCtrlStroc + "btnClear");
            if(GridBtnClear!=null)
                GridBtnClear.style.display="table-cell";
                
            postBackHiddenField(pageCtrlBaseStr+'formreset');
            return;
        } 
        else
        {     
            if (gv_ID!= null)
            {
                for(i=0;i<gv_ID.rows.length;i++)
                {
                    gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                    gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                }
                gv_ID.disabled=true;
            }
            
            if (gvlabourentry!= null)
            {
                for(i=0;i<gvlabourentry.rows.length;i++)
                {
                    gvlabourentry.rows[i].cells[gvlabourentry.rows[i].cells.length-1].style.display="none";
                    gvlabourentry.rows[i].cells[gvlabourentry.rows[i].cells.length-2].style.display="none";
                }
                gvlabourentry.disabled=true;
            }
            
            if (gvoc!= null)
            {
                for(i=0;i<gvoc.rows.length;i++)
                {
                    gvoc.rows[i].cells[gvoc.rows[i].cells.length-1].style.display="none";
                    gvoc.rows[i].cells[gvoc.rows[i].cells.length-2].style.display="none";
                }
                gvoc.disabled=true;
            }
            
            var  GridBtnAdd =document.getElementById( pageCtrlStrLabour + "GridView_btnAdd");
            if(GridBtnAdd!=null)
                GridBtnAdd.style.display="none";
                
            var GridBtnUpdate =document.getElementById( pageCtrlStrLabour + "GridView_btnUpdate");
            if(GridBtnUpdate!=null)
                GridBtnUpdate.style.display="none";
                
            var GridBtnClear=document.getElementById( pageCtrlStrLabour + "btnClear");
            if(GridBtnClear!=null)
                GridBtnClear.style.display="none";
                
            GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
            if(GridBtnAdd!=null)
                GridBtnAdd.style.display="none";
                
            GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
            if(GridBtnUpdate!=null)
                GridBtnUpdate.style.display="none";
            
            GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
            if(GridBtnClear!=null)
                GridBtnClear.style.display="none";
                
            GridBtnAdd =document.getElementById( pageCtrlStroc + "GridView_btnAdd");
            if(GridBtnAdd!=null)
                GridBtnAdd.style.display="none";
            
            GridBtnUpdate =document.getElementById( pageCtrlStroc + "GridView_btnUpdate");
            if(GridBtnUpdate!=null)
                GridBtnUpdate.style.display="none";
                
            GridBtnClear=document.getElementById( pageCtrlStroc + "btnClear");
            if(GridBtnClear!=null)
                GridBtnClear.style.display="none";
                
            ChkIsVat.style.display="none";
            
            if(gvtax!=null)
                gvtax.disabled = true;
                
            if(gvLabour!=null)
                gvLabour.disabled = true
                
            if(gvtotal!=null)
                gvtotal.disabled = true
                
            cboTax.disabled = true;
            cboBillAgainst.disabled=true;
            btn_InvNo=document.getElementById(Gridctrlstr+"btn_InvNo");
            btn_InvNo.style.display="none";
            btn_Item=document.getElementById(Gridctrlstr+"btn_Itm");
            if (btn_Item!=null)
            btn_Item.style.display="none";
            document.getElementById(pageCtrlBaseStr+"btnSalesNew").disabled = true;     
            document.getElementById(pageCtrlBaseStr+"btnSearchExe").disabled = true;     
            document.getElementById(pageCtrlBaseStr+"btnnew").disabled = true;     
            document.getElementById(pageCtrlBaseStr+"btnSearch").disabled = true;  
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=true;
            
            cboGSTBillType.disabled=true; 
            txtDeliveryAddress.disabled=true;
        }
        fnusctrl_Clear();
    }

    function assigndate()
    {
        fnElements();
        if(bolformreset == true )
            document.getElementById(pageCtrlBaseStr+"txtDate").value = document.getElementById(pageCtrlBaseStr+"hidDate").value;
            bolformreset = false
    }
    
    function fnCustomerValid()
    {
        if(fnRestrictSplChars()==false)
            return false;
        else
            return true;
    }
    
    function fnExecValid()
    {
        if(fnRestrictSplChars()==false)
            return false;
        else
            return true;
    }
    
    function fnCustomerValidate()
    {
        var btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
        txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
        txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_webfnparam");
        txt_Param.value=",'" + txtDate.value + "'";
        
        if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="0")
            btnNew.value="New";
        else
            btnNew.value="View"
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

function fnMail()
{
    fnElements();if(parseFloat(hidpb.value)>=0){
    if (chkisGST.checked == true) {
               window.open("../Reports/RP_ProformaInvoices.aspx?ProformaInvoiceID="+hidpb.value+"&MailFlag=1"+hidpb.value+"&isGST=1") 
            }
            else {
               window.open("../Reports/RP_ProformaInvoices.aspx?ProformaInvoiceID="+hidpb.value+"&MailFlag=1"+hidpb.value+"&isGST=0")
            }      
   
//    window.open("../Reports/RP_PurchaseOrder.aspx?PurOrderID="+hidpb.value+"&MailFlag=1")
        }
    
}

function fnEmailStates(sflag)
{
    var lblEmailmsg=document.getElementById(pageCtrlBaseStr+"lblEmailmsg");
    if(sflag==1)
        lblEmailmsg.innerText="EMail sent Successfully";
    else if(sflag==3)
        lblEmailmsg.innerText="Problem in sending email";
    else
        lblEmailmsg.innerText="This Customer does not have an EMail Address.\n Enter EMail Address in Customer Master"
}

function cboGST()
{ 
   fnElements();
   var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkIsVat");
   var cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax");
   
   if (hidpb.value >0 && hidpb.value!=null)
   {
        chk_Vat.disabled=true;
        cbo_Tax.disabled = true;
        chk_Vat.checked=false; 
        cbo_Tax.value = "-1"; 
   }
   else{
   if (chkisGST.checked == true)
      {
        chk_Vat.disabled=true;
        cbo_Tax.disabled = true;
        chk_Vat.checked=false; 
        cbo_Tax.value = "-1";        
      }
   else
   {
     chk_Vat.disabled=false;
     cbo_Tax.disabled = true;
     chk_Vat.checked=true; 
     cbo_Tax.value = "-1";  
   }  
   } 
  postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
}

function GSTBillTypeChange()
{
  postBackHiddenField(pageCtrlBaseStr+"hid_GSTBillType");
}

function fnExecutiveValidate()
{
   fnElements();
   var btnSalesNew=document.getElementById(pageCtrlBaseStr+"btnSalesNew");   
   if(ExecutiveSearchID.value =="" || ExecutiveSearchID.value =="0")
      btnSalesNew.value="New";
   else
      btnSalesNew.value="View"
}

function fnSoExe()
{

alert("hi");
}