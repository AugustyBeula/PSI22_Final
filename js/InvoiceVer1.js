  var strService="InvoiceServiceVer1";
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
      var cboInvoiceType;
      var ChkIsVat;
      var cboStockPoint;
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
      var hidKrishitaxPercent;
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
      var cboSaleType;
      var ProINVNo;
      var ProINVNoID;
      var hidProformaInvoiceID;
      var pnlPInvNo;
      var cboNo;
//      var hidOnlineSaleOrder;
      
      var PreaparedbyName;
      var PreaparedbyID;
      var divdt;
      

var hidsono;
var hidGridFillsono;
var hidShowAllItems;
var HidSerialType;
var HidSerialNo;
var HidSoQty;
var HidSoPack;
var HidSoScale;
var HidItemID;
var HidSODetailID;
var HidSNoSessionAdd;
var HidSNoType;
var HidSerialFlag;
var hidSerialSessClear;
var hid_RowEdit;
var HidAllowedSoQty;
var HidPartNumber;

var chkisGST;
var hidGSTApplicable;
var hidCustomerStateID;
var pnlchkVat;
var hidCustomerGST;
var hidCountryID;
var pnlGST;
var pnlchkVat;

var cboGSTBillType;
var txtDeliveryAddress;
var HidCustPanNo;
var HidCompPanNo;
var pnlShipping;
var txtShippingNo;
var txtShippingDate;
var cboPortCode;
var txtIdeatechIn;
var txtIdeatechInID;
var lblStatus;

var txtIRN;
var txtAckno;
var txtAckDate;
var txtQRCode;
var btnGenerateJson;
var txtcanceldate;
var txtCancelReason;
var hidPlusOneDate;
var hidCustomerGSTNo;
var hidEInvoice;
var lblErrorMessage;
var hidIRN;
var HidUpv;
var hidEinvoiceApplicable;

        function fnservice()
        {    
            return strService;
        }

        function fnElements()
        {    
            
            divstkpnt=document.getElementById(pageCtrlBaseStr+"divstkpnt");
            hidBAChange=document.getElementById(pageCtrlBaseStr+"hidBAChange");  
            cboInvoiceType=document.getElementById(pageCtrlBaseStr+"cboInvoiceType");
            ChkIsVat = document.getElementById(pageCtrlBaseStr + "chkIsVat");
            cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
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
            hidKrishitaxPercent=document.getElementById(pageCtrlBaseStr+"hidKrishitaxPercent");
            gvLabour=document.getElementById(pageCtrlBaseStr+"gvLabour");
            gvtotal=document.getElementById(pageCtrlBaseStr+"gvtotal");
            btnDcPurchase=document.getElementById(pageCtrlBaseStr+"btnDcPurchase");
            cboSalesExecutive=document.getElementById(pageCtrlBaseStr+"cboSalesExecutive");
            hidPrintPrePrint=document.getElementById(pageCtrlBaseStr+"hidPrintPrePrint");
            chkForm17=document.getElementById(pageCtrlBaseStr+"chkForm17");
            btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
            btnPrintNew=document.getElementById(pageCtrlBaseStr+"btnPrintNew");
            txtAddress=document.getElementById(pageCtrlBaseStr+"txtAddress");
            ExecutiveSearch=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch");
            ExecutiveSearchID=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id");
            btnSearchExe=document.getElementById(pageCtrlBaseStr+"btnSearchExe");
            btnSalesNew=document.getElementById(pageCtrlBaseStr+"btnSalesNew");
            cboSaleType=document.getElementById(pageCtrlBaseStr+"cboSaleType");
            
            PreaparedbyName=document.getElementById(pageCtrlBaseStr+"Preaparedby_txtsearch");
            PreaparedbyID=document.getElementById(pageCtrlBaseStr+"Preaparedby_id");
            
            hidOnlineSaleOrder = document.getElementById(pageCtrlBaseStr+"hidOnlineSaleOrder");
            ProINVNo = document.getElementById(pageCtrlBaseStr+"usrctrlProINVNo_txtsearch");
            ProINVNoID = document.getElementById(pageCtrlBaseStr+"usrctrlProINVNo_id");
            hidProformaInvoiceID = document.getElementById(pageCtrlBaseStr+"hidProformaInvoiceID");
            pnlPInvNo = document.getElementById(pageCtrlBaseStr+"pnlPInvNo");
            
            hidsono= document.getElementById(pageCtrlBaseStr+"hidsono");
            hidGridFillsono= document.getElementById(pageCtrlBaseStr+"hidGridFillsono");
            hidShowAllItems= document.getElementById(pageCtrlBaseStr+"hidShowAllItems");
            HidSerialType= document.getElementById(pageCtrlBaseStr+"HidSerialType");
            HidSerialNo= document.getElementById(pageCtrlBaseStr+"HidSerialNo");
            HidSoQty= document.getElementById(pageCtrlBaseStr+"HidSoQty");
            HidSoPack= document.getElementById(pageCtrlBaseStr+"HidSoPack");
            HidSoScale= document.getElementById(pageCtrlBaseStr+"HidSoScale");
            HidItemID= document.getElementById(pageCtrlBaseStr+"HidItemID");
            HidPartNumber=document.getElementById(pageCtrlBaseStr+"HidPartNumber");
            HidSODetailID= document.getElementById(pageCtrlBaseStr+"HidSODetailID");
            HidSNoSessionAdd= document.getElementById(pageCtrlBaseStr+"HidSNoSessionAdd");
            HidSNoType= document.getElementById(pageCtrlBaseStr+"HidSNoType");
            HidSerialFlag= document.getElementById(pageCtrlBaseStr+"HidSerialFlag");
            hidSerialSessClear= document.getElementById(pageCtrlBaseStr+"hidSerialSessClear");
            hid_RowEdit= document.getElementById(pageCtrlBaseStr+"hid_RowEdit");
            HidAllowedSoQty=document.getElementById(pageCtrlBaseStr+"HidAllowedSoQty");
            
            chkisGST = document.getElementById(pageCtrlBaseStr+"chkisGST");
            hidGSTApplicable = document.getElementById(pageCtrlBaseStr+"hidGSTApplicable");
            hidCustomerStateID = document.getElementById(pageCtrlBaseStr+"hidCustomerStateID");
//            pnlchkVat = document.getElementById(pageCtrlBaseStr+"pnlchkVat");
            hidCustomerGST = document.getElementById(pageCtrlBaseStr + "hidCustomerGST");
            hidCountryID = document.getElementById(pageCtrlBaseStr + "hidCountryID");
            pnlGST=  document.getElementById(pageCtrlBaseStr+"pnlGST");          
//            pnlchkVat=  document.getElementById(pageCtrlBaseStr+"pnlchkVat");  

            cboGSTBillType = document.getElementById(pageCtrlBaseStr+"cboGSTBillType");
            txtDeliveryAddress = document.getElementById(pageCtrlBaseStr+"txtDeliveryAddress");
            cboNo = document.getElementById(pageCtrlBaseStr + "cboNo");

            divdt = document.getElementById(pageCtrlBaseStr + "divdt");


            rbtCollectionPlan = document.getElementById(pageCtrlBaseStr + "rbtCollectionPlan")
            rbtNoPlan = document.getElementById(pageCtrlBaseStr + "rbtNoPlan")
            hidChkPlan = document.getElementById(pageCtrlBaseStr + "hidChkPlan")
            usrctrlCollectionIncharge = document.getElementById(pageCtrlBaseStr + "usrctrlCollectionIncharge_txtsearch")
            usrctrlCollectionInchargeID = document.getElementById(pageCtrlBaseStr + "usrctrlCollectionIncharge_id")
            
            chkIsApproved = document.getElementById(pageCtrlBaseStr + "chkIsApproved")
//            txtApprovaldate = document.getElementById(pageCtrlBaseStr + "txtApprovaldate")
            usrctrlApprovedUser = document.getElementById(pageCtrlBaseStr + "usrctrlApprovedUser_txtsearch")
            usrctrlApprovedUserID = document.getElementById(pageCtrlBaseStr + "usrctrlApprovedUser_id")
            usrctrlApprovedUserListItem = document.getElementById(pageCtrlBaseStr + "usrctrlApprovedUser_lstitems");
            btnAppDate = document.getElementById(pageCtrlBaseStr + "btnAppDate");
            txtApprovedUser = document.getElementById(pageCtrlBaseStr + "txtApprovedUser");
            lblApprovedDate = document.getElementById(pageCtrlBaseStr + "lblApprovedDate");
            lblApprovedBy = document.getElementById(pageCtrlBaseStr + "lblApprovedBy");
            hidUserRole = document.getElementById(pageCtrlBaseStr + "hidUserRole");
            hidEmpName = document.getElementById(pageCtrlBaseStr + "hidEmpName");
            hidEmpID = document.getElementById(pageCtrlBaseStr + "hidEmpID");
            hidOptWOApproval = document.getElementById(pageCtrlBaseStr + "hidOptWOApproval");
            hidApprovedName = document.getElementById(pageCtrlBaseStr + "hidApprovedName")
            hidApprovedID = document.getElementById(pageCtrlBaseStr + "hidApprovedID")
            
            PnlGrid = document.getElementById(pageCtrlBaseStr + "PnlGrid");
            pnlCollectionPlan = document.getElementById(pageCtrlBaseStr + "pnlCollectionPlan");
            PnlCollectionIncharge = document.getElementById(pageCtrlBaseStr + "PnlCollectionIncharge");
            pnlGrandTotamt = document.getElementById(pageCtrlBaseStr + "pnlGrandTotamt");
            pnlauthorized = document.getElementById(pageCtrlBaseStr + "pnlauthorized");
            hidCollectionPlan = document.getElementById(pageCtrlBaseStr + "hidCollectionPlan")
            hidCollectionPlanID = document.getElementById(pageCtrlBaseStr + "hidCollectionPlanID");
            hidCollectionIncharge = document.getElementById(pageCtrlBaseStr + "hidCollectionIncharge");
            hidCollectionInchargeID = document.getElementById(pageCtrlBaseStr + "hidCollectionInchargeID");
            hidGrandTotalAmount = document.getElementById(pageCtrlBaseStr + "hidGrandTotalAmount");
            hidApproved = document.getElementById(pageCtrlBaseStr + "hidApproved");
            hidGrandTotalAmount = document.getElementById(pageCtrlBaseStr + "hidGrandTotalAmount");
            btnCollectionPlan = document.getElementById(pageCtrlBaseStr + "btnCollectionPlan");
            lblGrandTotalAmount = document.getElementById(pageCtrlBaseStr + "lblGrandTotalAmount");
            hidStrErrmsg = document.getElementById(pageCtrlBaseStr + "hidStrErrmsg");
            PnlCalApprovedDate = document.getElementById(pageCtrlBaseStr + "PnlCalApprovedDate");
            hidAppdate = document.getElementById(pageCtrlBaseStr + "hidAppdate");
            hidApprovedDate = document.getElementById(pageCtrlBaseStr + "hidApprovedDate");
            HidCustPanNo = document.getElementById(pageCtrlBaseStr + "HidCustPanNo");
            HidCompPanNo = document.getElementById(pageCtrlBaseStr + "HidCompPanNo");
            pnlShipping = document.getElementById(pageCtrlBaseStr + "pnlShipping");
            txtShippingNo = document.getElementById(pageCtrlBaseStr + "txtShippingNo");
            txtShippingDate = document.getElementById(pageCtrlBaseStr + "txtShippingDate");
            cboPortCode = document.getElementById(pageCtrlBaseStr + "cboPortCode");

            txtIdeatechIn = document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_txtsearch");
            txtIdeatechInID = document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_id");
            lblStatus = document.getElementById(pageCtrlBaseStr + "lblStatus");

            //Session handling-Sabari-5-july-24
            hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");

            txtIRN = document.getElementById(pageCtrlBaseStr + "txtIRN");
            txtAckno = document.getElementById(pageCtrlBaseStr + "txtAckno");
            txtAckDate = document.getElementById(pageCtrlBaseStr + "txtAckDate");
            txtQRCode = document.getElementById(pageCtrlBaseStr + "txtQRCode");
            btnGenerateJson = document.getElementById(pageCtrlBaseStr + "btnGenerateJson");
            txtcanceldate = document.getElementById(pageCtrlBaseStr + "txtcanceldate");
            txtCancelReason = document.getElementById(pageCtrlBaseStr + "txtCancelReason");
            hidCustomerGSTNo = document.getElementById(pageCtrlBaseStr + "hidCustomerGSTNo");
            hidEInvoice = document.getElementById(pageCtrlBaseStr + "hidEInvoice");
            hidIRN = document.getElementById(pageCtrlBaseStr + "hidIRN");
            lblErrorMessage = document.getElementById(pageCtrlBaseStr + "lblErrorMessage");
            HidUpv = document.getElementById(pageCtrlBaseStr + "HidUpv");
            hidEinvoiceApplicable = document.getElementById(pageCtrlBaseStr + "hidEinvoiceApplicable");


        }
        
        function fnopenexecutive()              
        {
//            window.open("../Masters/Executive.aspx?id=0&name=" + document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value );  
           fnElements(); 
           if(trimAll(ExecutiveSearchID.value)!="")
              window.open("../Masters/Executive.aspx?id="+ExecutiveSearchID.value+"&popup=1"); 
           else
              window.open("../Masters/Executive.aspx?popup=1&name="+ExecutiveSearch.value); 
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

//        function fnExecutiveAssign(result)
//        {
//            var strid= result.split(":");
//            var ExecutiveSearch=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id");
//            var ExecutiveSearch_txt=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch");
//            ExecutiveSearch.value=strid[0];
//            ExecutiveSearch_txt.value=strid[1];
////            window.focus();
////            ExecutiveSearch_txt.focus();
//        }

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
//            document.getElementById(pageCtrlBaseStr+"btnnew").focus();    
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
            var strExecutive =document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value;
            var strSplit=strExecutive.split(",")
            var ExecutiveName= strSplit[0];
            document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value=ExecutiveName;
            if(ExecutiveSearchID.value =="" || ExecutiveSearchID.value =="0")
               btnSalesNew.value="New";
            else
               btnSalesNew.value="View";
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

            HidCustPanNo.value = strSplit[2];
            HidCompPanNo.value = strSplit[3];

            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value=CustomerID;
            
            strparam = fnconcat("CustomerID" , OleDbTypeInteger  ,CustomerID,0);
            fnCallWS("InvoiceServiceVer1",strparam,"GetCustomerAddress","fnCustomerAddress")


            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="0")
            btnNew.value="New";
            else
            btnNew.value="View"
            
            if (gv_ID!=null)
            {  
                if (gv_ID.rows.length > 1)
                { 
                    var r;
                    if (cboBillAgainst.value!="1")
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
            
            if (cboBillAgainst.value!="1")
            {
                DDL_NO=document.getElementById(Gridctrlstr+"DDL_NO_txtsearch").value="";
                DDL_NOID=document.getElementById(Gridctrlstr+"DDL_NO_id").value="";
                postBackHiddenField(pageCtrlBaseStr+'customerselected');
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
            hidCustomerGST.value = det[5];
            hidCountryID.value = det[7];
            hidCustomerGSTNo.value = det[10];

            if (hidCountryID.value == 2)
            {
                pnlShipping.style.display = "table-cell";
            }
            else
            {
                pnlShipping.style.display = "none";
            }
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
                if (fnCompareDt(txtDate.value,hidGSTApplicable.value) != 2)
                {
                    if (det[7] == "1")
                    {
                        if (det[5] == "0") {
                            strerrmsg = "Customer GST should be Exempted or Must GST No \n";
                        }

                        if (det[4] == 0 || det[4] == -1) {
                            strerrmsg += "Customer State \n";
                        }
                   
                        if (strerrmsg != "") {
                            alert(strerrmsg);
                        }
                 document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value = "";
                 document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value = "";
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
                 else{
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
               
            }

            if (det.length != 0) {
                if (det[8] == 0) {
                    document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_id").value = "";
                    document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_txtsearch").value = "";
                }
                else {
                    document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_id").value = det[8];
                    document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_txtsearch").value = det[9];
                }
            }
            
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
                
                var tda= txtDeliveryAddress.value.length
            
            if(tda>500) 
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
            
            
            if (hidOnlineSaleOrder.value == 1) 
                {
                if(trimAll(cboInvoiceType.value)!="4")
                    strerrmsg+="Select OnLineSales in Invoice Type\n";
                }
            else if (hidOnlineSaleOrder.value != 1)
                {
                if(trimAll(cboInvoiceType.value)=="4")
                    strerrmsg+="Select correct Invoice Type because its not a OnLineSales Order\n";
                } 
            
            
               //Nathan  19-Dec-2009
            if(document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value=="")              
                strerrmsg+="Sales Executive\n";
                
//            if (cboBillAgainst.value=="4")
//            { 
//                if(gv_ID==null)
//                {
//                    if(gvLabour==null)
//                    {
//                        strerrmsg+="Item details (or) Labour Charges Details \n";
//                    }
//                }
//                if (gv_ID!=null)
//                {  
//                    if (gv_ID.rows.length<=1 )
//                    {
//                        if(gvLabour==null)
//                        {
//                            strerrmsg+="Item details (or) Labour Charges Details\n";
//                        }
//                    }
//                } 
//            }
//            
//            if (cboBillAgainst.value=="1")
//            { 
//                if(gv_ID==null)
//                {
//                    if(gvlabourentry==null)
//                    {
//                        strerrmsg+="Item details (or) Labour Charges Details\n";
//                    }
//                }
//                if (gv_ID!=null)
//                {  
//                    if (gv_ID.rows.length<=1 )
//                    {
//                        if(gvlabourentry!=null)
//                        {
//                        if(gvlabourentry.rows.length<=1)
//                        {
//                            strerrmsg+="Item details (or) Labour Charges Details\n";
//                        }
//                        }
//                    }
//                } 
//            }
            
            if(trimAll(cboInvoiceType.value)=="-1")
                strerrmsg+="Invoice Type\n";
                
            if(cboBillAgainst.value=="1" || cboBillAgainst.value=="2")   
            {
                if(trimAll(cboStockPoint.value)=="-1")
                    strerrmsg+="Stock Point\n";
            }
            
            if(trimAll(cboBillAgainst.value)=="-1")
                strerrmsg+="Bill Against\n";

//            if (cboBillAgainst.value!="5")
//            {
//            if (chkisGST.checked == false)                 
//            if (ChkIsVat.checked==false)    
//            {
//                if(trimAll(cboTax.value)=="-1")
//                    strerrmsg+="Tax\n";
//            }
//            }
            
//            var PreaparedbyName;
//           var PreaparedbyID;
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
            var tc= txtRemarks.value.length
            
            if(tc>1000) 
                strerrmsg+="Enter Remarks length with in 1000 Characters\n";
                
             if (fnCompareDt(txtDate.value,hidGSTApplicable.value) == 2)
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
//             else (ChkIsVat.checked == true || cboTax.value != "-1") 
//             { 
//                  strerrmsg+="GST Only Applicable\n";
             //             }


             if(ChkIsVat.checked==false && cboTax.value=="-1" && chkisGST.checked!=true)
             strerrmsg+="GST\n";
             
             if (document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id").value != "")
                 if (hidCountryID.value == "1") {
                     if (hidCustomerGST.value != 1) {
                         strerrmsg += "Customer GST No\n";
                     }
                 }
             }
             
             if (cboGSTBillType.value == "-1")
                strerrmsg+="GSTBillType \n";

             if (hidCountryID.value == "2")
             {
                 if (trimAll(txtShippingNo.value) == "")
                     strerrmsg += "Shipping Bill No \n";

                 if (trimAll(txtShippingDate.value) == "")
                     strerrmsg += "Shipping Bill Date \n";

                 if (trimAll(txtShippingDate.value) != "")
                 {
                     if (trimAll(txtShippingDate.value) != "" && trimAll(txtDate.value) != "")
                         if (fnCompareDt(txtShippingDate.value, txtDate.value) == 2)
                             strerrmsg += "Shipping Bill Date should be Greater than or Equal to Invoice Date\n";
                 }

                 if (cboPortCode.value == "-1")
                     strerrmsg += "Port Code \n";
             }

            // if (((hidApproved.value == "0") && (rbtNoPlan.checked == false)) && ((hidApproved.value == "0") && (rbtCollectionPlan.checked == false)))
            // {
            //    strerrmsg += "Select Collection Plan \n";
            //}

             if (gv_collection.GetVisibleRowsOnPage() <= 0) {
                 strerrmsg += "Select Collection Plan \n";
             }

            if (gv_collection.GetVisibleRowsOnPage() > 0) {
                var sum = gv_collection.cpSummary;
                if (parseFloat(sum) > 100) {
                    strerrmsg += "Collection Total Percent should be less than or equal to 100% \n";
                }
            }

            if (gv_collection.GetVisibleRowsOnPage() > 0) {
                var sum = gv_collection.cpAmountSummary;
                if (parseFloat(sum) > hidGrandTotalAmount.value) {
                    strerrmsg += "Collection Total Amount should be Less than Or Equal to Grand Total Amount \n";
                }
            }

            if (chkIsApproved.checked == true)
            {
                if (trimAll(txtApprovaldate.GetText()) == "")
                    strerrmsg += "Collection Plan Approved Date \n";

                //if (trimAll(usrctrlApprovedUserID.value) == "" || trimAll(usrctrlApprovedUserID.value) == "0")
                //    strerrmsg += "Collection Plan Approved By \n";
            }

            if (trimAll(txtApprovaldate.GetText()) != "" && trimAll(txtDate.value) != "")
                if (fnCompareDt(txtApprovaldate.GetText(), txtDate.value) == 2)
                    strerrmsg += "Collection Plan Approved Date should be Greater than or Equal to Invoice Date\n";

            if (trimAll(txtIdeatechInID.value) == "" || txtIdeatechInID.value == "0")
                strerrmsg += "Ideatec Incharge\n";
            
            if (hidEInvoice.value == "1")
            {
                if (trimAll(txtAckDate.value) != "" && trimAll(txtDate.value) != "")
                    if (fnCompareDt(txtAckDate.value, txtDate.value) == 2)
                        strerrmsg += "Ack Date date should be Greater than or Equal to Invoice Date\n";

                if (trimAll(txtAckDate.value) != "") {
                    if (trimAll(hid_Date.value) != "" && trimAll(txtcanceldate.value) != "")
                        if (fnCompareDt(txtcanceldate.value, hid_Date.value) == 1) {
                            strerrmsg += "Cancel Date should be Less than or Equal to Current Date\n";
                        }
                }

                if (trimAll(txtcanceldate.value) != "" && trimAll(txtAckDate.value) != "")
                    if (fnCompareDt(txtcanceldate.value, txtAckDate.value) == 2)
                        strerrmsg += "Cancel Date date should be Greater than or Equal to Ack Date\n";

                if (trimAll(txtcanceldate.value) != "" && trimAll(txtDate.value) != "")
                    if (fnCompareDt(txtcanceldate.value, txtDate.value) == 2)
                        strerrmsg += "Cancel Date date should be Greater than or Equal to Invoice Date\n";


                var tcr = txtCancelReason.value.length
                if (tcr > 1000)
                    strerrmsg += "Enter Cancel Reason length with in 1000 Characters\n";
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
            cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
            txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");                                              
            pLabour=document.getElementById(pageCtrlBaseStr+"pLabour");
            btnnewitem=document.getElementById(pageCtrlBaseStr+"btnnewitem"); 
            btnDcPurchase=document.getElementById(pageCtrlBaseStr+"btnDcPurchase");
            btnnew=document.getElementById(pageCtrlBaseStr+"btnnew");
            pnlFOURTHLEVEL=document.getElementById(pageCtrlBaseStr+"pnlFOURTHLEVEL");   
            pnlPInvNo=document.getElementById(pageCtrlBaseStr+"pnlPInvNo");
            txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");
            var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkIsVat")
            var cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax")
            var chkisGST = document.getElementById(pageCtrlBaseStr+"chkisGST");
            txtReference.value ="";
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
            
            if (cboBillAgainst.value=="1")
            {
                //txtReference.disabled = true;
                if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
                {
                    document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "none";     
                    document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";
                }
                else
                {
                    document.getElementById(pageCtrlBaseStr + "btnnew").style.display = "table-cell";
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
            if (cboBillAgainst.value=="1" || cboBillAgainst.value=="5")
            {
                //                pnlFOURTHLEVEL.style.display="table-cell";   //Labour Charges not needed For GST Umai 27-Jun-2017
                //                pnlPInvNo.style.display="table-cell";
            }
            else
            {
//                pnlFOURTHLEVEL.style.display="none"; //Labour Charges not needed For GST Umai 27-Jun-2017
//                pnlPInvNo.style.display="none";
            }
            
            if (cboBillAgainst.value=="5")
            {
                pnlTHIRDLEVEL.style.display="none";
            }
            else
            {
                pnlTHIRDLEVEL.style.display = "table-cell";
            }
            
            if (cboBillAgainst.value=="4")
            {
                pLabour.style.display = "table-cell";
            }
            else
            {
                pLabour.style.display="none";
            }
            
            if(trimAll(hidpb.value)=="" || trimAll(hidpb.value)=="0")
            {
            if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
            {
                //postBackHiddenField(pageCtrlBaseStr + "HidSTkClear");
                //cboStockPoint.disabled=false;          
            }
            else
            {
                //stockpoint default select umai 19-dec-2014
                //   
                
                cboStockPoint.value = "-1";
                cboStockPoint.disabled=true;          
            }
            }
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
            return false;
        }

        function invtypechange()
        {
            fnElements();
            var strerrmsg="";
            cboInvoiceType=document.getElementById(pageCtrlBaseStr+"cboInvoiceType");
            var pnlCredit=document.getElementById(pageCtrlBaseStr+"pnlCredit");
            var pnlCash=document.getElementById(pageCtrlBaseStr+"pnlCash");
            
            if (cboInvoiceType.value=="-1")
            {
                pnlCredit.style.display = "none"
                pnlCash.style.display = "none"
            }
            else if(cboInvoiceType.value=="1")    
            {
                pnlCredit.style.display = "none"
                pnlCash.style.display = "table-cell"
            }
            else if(cboInvoiceType.value=="2")    
            {
                pnlCredit.style.display = "table-cell"
                pnlCash.style.display = "none"
            }
            else if (cboInvoiceType.value=="3")    
            {
                pnlCredit.style.display = "none"
                pnlCash.style.display = "none"
            }
            else if (cboInvoiceType.value=="4")    
            {
                pnlCredit.style.display = "none"
                pnlCash.style.display = "none"
                
            }
            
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

                    if (OCGridChecking() == true) {
                    }
                    else {
                        alert("Update the other charge Grid Details");
                        return "";
                    }


                    if (updateChecking() == true )
                                {                  
                    var IsForm17=0;
                    if(chkForm17.checked==true)
                        IsForm17=1;
                    var isvat = 0
                    if (ChkIsVat.checked==true)
                        isvat = 1
                    ModeFlag=true;
                    strparam = fnconcat("SaleID" , OleDbTypeBigInt  ,0,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hidpyear.value,1);
//                    strparam += fnconcat("No" , OleDbTypeBigInt  , 0,1);
                    if (trimAll(txtVNO.value) == "")
                    strparam += fnconcat("No" , OleDbTypeBigInt  , 0,1);
                    else
                    strparam += fnconcat("No" , OleDbTypeBigInt  , txtVNO.value,1);
                    
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                    strparam += fnconcat("Reference" , OleDbTypeVarChar  , "" + txtReference.value,1);      
                    strparam += fnconcat("CustomerID" , OleDbTypeBigInt , hidcustomerid.value,1);
                    strparam += fnconcat("SaleType" , OleDbTypeInteger , cboInvoiceType.value,1);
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
                    if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
                    {                                   
                        strparam += fnconcat("StockPointID" , OleDbTypeInteger , cboStockPoint.value,1);                                    
                    }
                    else
                    {
                        strparam += fnconcat("StockPointID" , OleDbTypeInteger , "",1);                                    
                    }
                    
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
                            strparam += fnconcat("FAVoucherID_Spares" , OleDbTypeBigInt , 0,1);
                            strparam += fnconcat("FAVoucherID_Labour" , OleDbTypeBigInt , 0,1);                           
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
                    if(parseInt(hidProformaInvoiceID.value)>0)
                    strparam += fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,hidProformaInvoiceID.value,1);
                    else
                    strparam += fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,"",1);
                     strparam += fnconcat("SwachhB_Cess_Percent" , OleDbTypeNumeric , hidswacchtaxpercent.value,1);
                     strparam += fnconcat("TotalSwachhBCessTaxAmount" , OleDbTypeCurrency ,"totalsbctaxAmt",1);
                     strparam += fnconcat("Krishi_Kalyan_Cess_Percent" , OleDbTypeNumeric , hidKrishitaxPercent.value,1);
                     strparam += fnconcat("TotalKrishiKalyanCessTaxAmount" , OleDbTypeCurrency ,"totalkkctaxAmt",1);
                     if (chkisGST.checked == true)   
                     {                  
                     strparam += fnconcat("isGST" , OleDbTypeInteger,1,1);
                     }
                     else
                     {
                     strparam += fnconcat("isGST" , OleDbTypeInteger,0,1);
                     }
                     strparam += fnconcat("GStBillType", OleDbTypeTinyInt, cboGSTBillType.value, 1);
                     strparam += fnconcat("isCollectionPlanned", OleDbTypeTinyInt, hidChkPlan.value, 1);
                     strparam += fnconcat("CollectionInchargeID", OleDbTypeInteger, hidCollectionInchargeID.value , 1);
                     strparam += fnconcat("IsApproved", OleDbTypeBoolean, chkIsApproved.checked, 1);
                     strparam += fnconcat("ApprovedBy", OleDbTypeInteger, hidApprovedID.value, 1);
                     strparam += fnconcat("ApprovedDate", OleDbTypeDBDate, txtApprovaldate.GetText(), 1);
                     strparam += fnconcat("DeliveryAddress", OleDbTypeVarChar, fnNewLineChar(txtDeliveryAddress.value), 1);
                     if (hidCountryID.value == "2")
                     {
                         strparam += fnconcat("Shippingdate", OleDbTypeDBDate, txtShippingDate.value, 1);
                         strparam += fnconcat("ShippingNo", OleDbTypeVarChar, txtShippingNo.value, 1);
                         strparam += fnconcat("PortID", OleDbTypeInteger, cboPortCode.value , 1);
                     }
                     else
                     {
                         strparam += fnconcat("Shippingdate", OleDbTypeDBDate, "", 1);
                         strparam += fnconcat("ShippingNo", OleDbTypeVarChar, "", 1);
                         strparam += fnconcat("PortID", OleDbTypeInteger, "", 1);
                     }

                     strparam += fnconcat("IdeatecInchargeID", OleDbTypeTinyInt, txtIdeatechInID.value, 1);
                     if (hidEInvoice.value == "1")
                     {
                         strparam += fnconcat("IRN", OleDbTypeVarChar, fnNewLineChar(txtIRN.value), 1);
                         strparam += fnconcat("ACKNo", OleDbTypeBigInt, txtAckno.value, 1);
                         strparam += fnconcat("ACKDate", OleDbTypeDBDate, txtAckDate.value, 1);
                         strparam += fnconcat("QRCode", OleDbTypeVarChar, fnNewLineChar(txtQRCode.value), 1);
                         strparam += fnconcat("CancelDate", OleDbTypeDBDate, txtcanceldate.value, 1);
                         strparam += fnconcat("Cancelled", OleDbTypeTinyInt, 0, 1);
                         strparam += fnconcat("CancelReason", OleDbTypeVarChar, fnNewLineChar(txtCancelReason.value), 0);
                     }
                     else
                     {
                         strparam += fnconcat("IRN", OleDbTypeVarChar, "", 1);
                         strparam += fnconcat("ACKNo", OleDbTypeBigInt, "", 1);
                         strparam += fnconcat("ACKDate", OleDbTypeDBDate, "", 1);
                         strparam += fnconcat("QRCode", OleDbTypeVarChar, "", 1);
                         strparam += fnconcat("CancelDate", OleDbTypeDBDate, "", 1);
                         strparam += fnconcat("Cancelled", OleDbTypeTinyInt, 0, 1);
                         strparam += fnconcat("CancelReason", OleDbTypeVarChar, "", 0);
                     }
                    
//           PreaparedbyID;
                     return strparam + "^" + hidqtyoverride.value + "^" + hidSessionId.value;; //session handling sabari-5-july-24;
                break;
                 }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                case "update":

                    if (OCGridChecking() == true) {
                    }
                    else {
                        alert("Update the other charge Grid Details");
                        return "";
                    }
                    
                if(updateChecking()==true)
                                {
                    var IsForm17=0;
                    if(chkForm17.checked==true)
                        IsForm17=1;
                    var isvat = 0
                    if (ChkIsVat.checked==true)
                        isvat = 1
                    ModeFlag=true;
                    strparam = fnconcat("SaleID" , OleDbTypeBigInt  ,hidpb.value,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hidpyear.value,1);
                    strparam += fnconcat("No" , OleDbTypeInteger  , 0,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                    strparam += fnconcat("Reference" , OleDbTypeVarChar  ,"" + txtReference.value,1);      
                    strparam += fnconcat("CustomerID" , OleDbTypeBigInt , hidcustomerid.value,1);
                    strparam += fnconcat("SaleType" , OleDbTypeInteger , cboInvoiceType.value,1);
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
                    if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
                    {                                   
                        strparam += fnconcat("StockPointID" , OleDbTypeInteger , cboStockPoint.value,1);                                    
                    }
                    else
                    {
                        strparam += fnconcat("StockPointID" , OleDbTypeInteger , "",1);                                    
                    }
                    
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
                            strparam += fnconcat("FAVoucherID_Spares" , OleDbTypeBigInt , 0,1);
                            strparam += fnconcat("FAVoucherID_Labour" , OleDbTypeBigInt , 0,1);                           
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
                    if(parseInt(hidProformaInvoiceID.value)>0)
                    strparam += fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,hidProformaInvoiceID.value,1);
                    else
                    strparam += fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,"",1);
                    strparam += fnconcat("SwachhB_Cess_Percent" , OleDbTypeNumeric , hidswacchtaxpercent.value,1);
                    strparam += fnconcat("TotalSwachhBCessTaxAmount" , OleDbTypeCurrency ,"totalSBCTaxAmt",1);
                     strparam += fnconcat("Krishi_Kalyan_Cess_Percent" , OleDbTypeNumeric , hidKrishitaxPercent.value,1);
                     strparam += fnconcat("TotalKrishiKalyanCessTaxAmount" , OleDbTypeCurrency ,"totalKKCTaxAmt",1);
                     if (chkisGST.checked == true)   
                     {                  
                     strparam += fnconcat("isGST" , OleDbTypeInteger,1,1);
                     }
                     else
                     {
                     strparam += fnconcat("isGST" , OleDbTypeInteger,0,1);
                     }
                     strparam += fnconcat("GStBillType", OleDbTypeTinyInt, cboGSTBillType.value, 1);

                     strparam += fnconcat("isCollectionPlanned", OleDbTypeTinyInt, hidChkPlan.value, 1);
                     strparam += fnconcat("CollectionInchargeID", OleDbTypeInteger, hidCollectionInchargeID.value, 1);
                         strparam += fnconcat("IsApproved", OleDbTypeBoolean, chkIsApproved.checked, 1);
                         strparam += fnconcat("ApprovedBy", OleDbTypeInteger, hidApprovedID.value, 1);
                         strparam += fnconcat("ApprovedDate", OleDbTypeDBDate, txtApprovaldate.GetText(), 1);                              
                         strparam += fnconcat("DeliveryAddress", OleDbTypeVarChar, fnNewLineChar(txtDeliveryAddress.value), 1);
                         if (hidCountryID.value == "2") {
                             strparam += fnconcat("Shippingdate", OleDbTypeDBDate, txtShippingDate.value, 1);
                             strparam += fnconcat("ShippingNo", OleDbTypeVarChar, txtShippingNo.value, 1);
                             strparam += fnconcat("PortID", OleDbTypeInteger, cboPortCode.value, 1);
                         }
                         else {
                             strparam += fnconcat("Shippingdate", OleDbTypeDBDate, "", 1);
                             strparam += fnconcat("ShippingNo", OleDbTypeVarChar, "", 1);
                             strparam += fnconcat("PortID", OleDbTypeInteger, "", 1);
                         }

                         strparam += fnconcat("IdeatecInchargeID", OleDbTypeTinyInt, txtIdeatechInID.value, 1);
                         if (hidEInvoice.value == "1")
                         {
                             strparam += fnconcat("IRN", OleDbTypeVarChar, fnNewLineChar(txtIRN.value), 1);
                             strparam += fnconcat("ACKNo", OleDbTypeBigInt, txtAckno.value, 1);
                             strparam += fnconcat("ACKDate", OleDbTypeDBDate, txtAckDate.value, 1);
                             strparam += fnconcat("QRCode", OleDbTypeVarChar, fnNewLineChar(txtQRCode.value), 1);
                             strparam += fnconcat("CancelDate", OleDbTypeDBDate, txtcanceldate.value, 1);
                             if (trimAll(txtcanceldate.value) == "")
                                 strparam += fnconcat("Cancelled", OleDbTypeTinyInt, 0, 1);
                             else
                                 strparam += fnconcat("Cancelled", OleDbTypeTinyInt, 1, 1);
                             strparam += fnconcat("CancelReason", OleDbTypeVarChar, fnNewLineChar(txtCancelReason.value), 0);
                         }
                         else {
                             strparam += fnconcat("IRN", OleDbTypeVarChar, "", 1);
                             strparam += fnconcat("ACKNo", OleDbTypeBigInt, "", 1);
                             strparam += fnconcat("ACKDate", OleDbTypeDBDate, "", 1);
                             strparam += fnconcat("QRCode", OleDbTypeVarChar, "", 1);
                             strparam += fnconcat("CancelDate", OleDbTypeDBDate, "", 1);
                             strparam += fnconcat("Cancelled", OleDbTypeTinyInt, 0, 1);
                             strparam += fnconcat("CancelReason", OleDbTypeVarChar, "", 0);
                         }

                         return strparam + "^" + hidqtyoverride.value + "^" + txtVNO.value + "^" + hidSessionId.value;//session handling sabari-5-july-24;;
                break;
                 }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                case "delete":
                    ModeFlag=true;
                    strparam = fnconcat("SaleID" , OleDbTypeBigInt  ,hidpb.value,0);
                    return strparam + "^" + txtVNO.value + "^" + hidSessionId.value;//session handling sabari-5-july-24;;
                break;
                
                case "Search":                                                                 
                    return "../Search/Search2005.aspx?tgnm=sr_invoiceV1";
                break;
                
                case "Report":
                    window.open("../Reports/RP_SalesInvoiceReg.aspx");
                break;
                
                case "print":
                    if (chkisGST.checked == true) {
                        var strPan = ""
                        if (parseFloat(hidGrandTotalAmount.value) >= "200000") {
                            if ((HidCustPanNo.value == "") || (HidCompPanNo.value == "")) {
                                if ((HidCustPanNo.value == "") && (HidCompPanNo.value != "")) {
                                    strPan = "Invoice of INRs 2,00,000/- or more should Need Customer PAN number"
                                }
                                else if ((HidCompPanNo.value == "") && (HidCustPanNo.value != "")) {
                                    strPan = "Invoice of INRs 2,00,000/- or more should Need Company PAN number"
                                }
                                else {
                                    strPan = "Invoice of INRs 2,00,000/- or more should Need Company and Customer PAN number"
                                }
                            }
                        }

                        if (strPan != "") {
                            alert(strPan);
                            return false;
                        }
                        else

                            window.open("../Reports/RP_SalesInvoiceGST.aspx?SaleID=" + hidpb.value + "&PrintFlag=2 &GST=1");
                    }
                    else {
                        if (trimAll(hidPrintPrePrint.value) == "2")
                            window.open("../Reports/RP_SalesInvoice.aspx?SaleID=" + hidpb.value);
                        else {
                            //window.open("../Reports/RP_SalesInvoicePrePrint.aspx?ID=" + hidpb.value + "&PrintFlag=" + "1&GST=1");
                            //                        if(chkisGST.checked==true)
                            //                        window.open("../Reports/RP_SalesInvoiceGST.aspx?SaleID=" + hidpb.value + "&PrintFlag=2 &GST=1");
                            //                        else
                            window.open("../Reports/RP_SalesInvoicePrePrint.aspx?ID=" + hidpb.value + "&PrintFlag=" + "1&GST=0");
                        }
                    }

                    ////                        window.open("../Reports/RP_SalesInvoicePrePrint.aspx?ID="+hidpb.value);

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


           function OCGridChecking() {
               var Gridctrlstrloc = masterctrl + "_" + contentholder + "_" + "FIFTHLEVEL" + "_" + "SECONDLEVEL_" + "GV_IdeaGrid_ctl01_";
               
               var ddoc = document.getElementById(Gridctrlstrloc + "dd_OtherCharges");
               var ddocid = document.getElementById(Gridctrlstrloc + "txt_OtherCharges");

               var  gvOC = document.getElementById(masterctrl + "_" + contentholder + "_" + "FIFTHLEVEL" + "_" + "SECONDLEVEL" + "_" + "GV_IdeaGrid");

             if (ddoc != null && ddocid != null) {

                 var OtherChgID = new Array();
                 var strSplit = ddoc.value;
                 OtherChgID = strSplit.split("/");

                 if (OtherChgID[1] > 0) {
                     return false;
                 }
                 else
                     return true;

             }
             else {
                 return true;

             }

            
           }


            function fnPrintNew() {
                window.open("../Reports/RP_SalesInvoicePrePrint.aspx?ID=" + hidpb.value + "&PrintFlag=" + "2");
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
                divadd.style.display = "table-cell";
                if(result!="-1")
                fnDisErr("Sales Invoice No: ", result, "Duplication", "Duplication" ,lblMsg );
                else
                fnDisErr("Sales Invoice ",result, "Insertion", "Inserted" ,lblMsg );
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
                        txt_VNO=document.getElementById(pageCtrlBaseStr+"txtVNO");   
                        txt_VNO.value = dcid[1]
                        hiddc=document.getElementById(pageCtrlBaseStr+"hidpb");
                        hiddc.value =  dcid[0];
                        if(dcid.length>=2)
                            strCostmsg = dcid[2];

                        hidGrandTotalAmount = document.getElementById(pageCtrlBaseStr + "hidGrandTotalAmount");
                        HidCustPanNo = document.getElementById(pageCtrlBaseStr + "HidCustPanNo");
                        HidCompPanNo = document.getElementById(pageCtrlBaseStr + "HidCompPanNo");
                        var strPan = ""
                        if (parseFloat(hidGrandTotalAmount.value) >= "200000") {
                            if ((HidCustPanNo.value == "") || (HidCompPanNo.value == "")) {
                                if ((HidCustPanNo.value == "") && (HidCompPanNo.value != "")) {
                                    strPan = "Invoice of INRs 2,00,000/- or more should Need Customer PAN number"
                                }
                                else if ((HidCompPanNo.value == "") && (HidCustPanNo.value != "")) {
                                    strPan = "Invoice of INRs 2,00,000/- or more should Need Company PAN number"
                                }
                                else {
                                    strPan = "Invoice of INRs 2,00,000/- or more should Need Company and Customer PAN number"
                                }
                            }
                        }

                        lblMsg.innerHTML = "<b>New  Sales Invoice :" + dcid[1] + " </b>  Successfully Saved.";
                        if (strCostmsg != "") {
                            lblMsg.innerHTML = lblMsg.innerHTML + " <br>" + strCostmsg;
                        }
                        if (strPan != "") {
                            lblMsg.innerHTML = lblMsg.innerHTML + " <br>" + strPan;
                        }

                          btn_Packing.style.display ="none";
                        fnclear();
                        fnAddctrlSetting();

                        if (hidEInvoice.value == "1")
                        {
                            if (hidCustomerGSTNo.value > '') {
                                btnGenerateJson.style.display = "none";
                            }
                        }
                    }
                    else
                    {
                        divadd.style.display = "table-cell";
                        lblMsg.innerText=result;
                    }
                }
                else
                {
                    divadd.style.display = "table-cell";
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
                      lblAlertMsg.innerHTML = "";
                  lblErrorMessage.innerHTML = "";
            var strResult = result.split(":");
            var strResultDis = result;
            result=strResult[0];
            if(result== -1  ||  result==-100)
            {
                divamod.style.display = "table-cell";
                fnDisErr("Sales Invoice", result, "Updation", "Updated",lblMsg  );
                  btn_Packing.style.display ="none";
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(fnIsValidNumber(result)==true)
                {
                    if(parseInt(result)>="1")
                    {
                        fnDisErr("Sales Invoice", result, "Updation", "Updated",lblMsg  );
                          btn_Packing.style.display ="none";
                          fnctrlSetting();

                          hidGrandTotalAmount = document.getElementById(pageCtrlBaseStr + "hidGrandTotalAmount");
                          HidCustPanNo = document.getElementById(pageCtrlBaseStr + "HidCustPanNo");
                          HidCompPanNo = document.getElementById(pageCtrlBaseStr + "HidCompPanNo");
                          var strPan = ""
                          if (parseFloat(hidGrandTotalAmount.value) >= "200000") {
                              if ((HidCustPanNo.value == "") || (HidCompPanNo.value == "")) {
                                  if ((HidCustPanNo.value == "") && (HidCompPanNo.value != "")) {
                                      strPan = "Invoice of INRs 2,00,000/- or more should Need Customer PAN number"
                                  }
                                  else if ((HidCompPanNo.value == "") && (HidCustPanNo.value != "")) {
                                      strPan = "Invoice of INRs 2,00,000/- or more should Need Company PAN number"
                                  }
                                  else {
                                      strPan = "Invoice of INRs 2,00,000/- or more should Need Company and Customer PAN number"
                                  }
                              }
                          }

                          lblMsg.innerText = lblMsg.innerText;

                          if (strResult[1] != "") {
                              lblMsg.innerText = lblMsg.innerText + "\n" + strResult[1];
                          }
                          if (strPan != "") {
                              lblMsg.innerText = lblMsg.innerText + "\n" + strPan;
                          }

                          if (hidEInvoice.value == "1") {

                              HidUpv.value = 1;
                              if (trimAll(txtcanceldate.value) != "") {
                                  fnPrintDisable();
                              }
                              if (fnCompareDt(txtDate.value, hidEinvoiceApplicable.value) != 2)
                              {
                              if (hidCustomerGSTNo.value > '') {
                                  if (txtIRN.value == '') {
                                      btnGenerateJson.style.display = "table-cell";
                                  }
                                  else {
                                      btnGenerateJson.style.display = "none";
                                  }
                              }
                          }
                          }

                    }
                    else
                    {
                        divamod.style.display = "table-cell";
                        lblMsg.innerText=strResultDis;
                    }
                }
                else
                {
                    divamod.style.display = "table-cell";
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
            if (!isNaN(result))
            {
                btnGenerateJson.style.display = "none";
                fnDelDisErr("Invoice", result, "Deletion", "Deleted", lblMsg);
            }
            else if (result.includes("already deleted")) {
                    lblMsg.innerHTML = result
                    return;
            }
            else
            {
                fnDelErr("Invoice", lblMsg);
            }               
        }
            
        function fnclear()
        {
            
            fnElements();
            if(ModeFlag==false)
            {               
                txtVNO.value = "";
//                txtVNO.disabled=false;
                txtDate.value = "";
                divdt.style.display = "table-cell";
                // txtCustomer.value = "";
                txtReference.value = "";
                txtRemarks.value = "";
                hidpb.value = "0";
                hidbranch.value = "";
                hidpyear.value = "";
                hidcustomerid.value = "";
                hidOnlineSaleOrder.Value = "";                       
//                cboInvoiceType.value = "-1";
                cboInvoiceType.value = "2";
                chkForm17.checked=false;
                invtypechange();
                chkisGST.style.display = "table-cell";
                chkisGST.disabled=false;
                chkisGST.checked = true;
                txtShippingDate.value = "";
                txtShippingNo.value = "";
                cboPortCode.value = "-1";
                pnlShipping.style.display = "none";
                cboGSTBillType.value="-1";
                
                ChkIsVat.style.display = "table-cell";
                ChkIsVat.disabled=true;
                ChkIsVat.checked=false;
                txtAddress.value="";
                ExecutiveSearch.disabled=false;
                ExecutiveSearchID.disabled=false;
                btnSearchExe.style.display = "table-cell";
                btnSalesNew.style.display = "table-cell";
                
                txtDeliveryAddress.disabled = false;
                txtDeliveryAddress.value="";
                
                cboInvoiceType.disabled=false;
                //cboSaleType.disabled=false;
                cboSaleType.value="1";
                //pnlPInvNo.style.display="table-cell";
                
                //    alert(cboStockPoint.options.length);
                
                //if(cboStockPoint.options.length==2)
                //    cboStockPoint.selectedIndex=1;
                //else
                //    cboStockPoint.value = "-1";
                    
                cboBillAgainst.value = "1";
                cboBillAgainst.disabled=false;
                cboNo.disabled=false;
                cboTax.value = "-1";
                cboTax.disabled = true;
                hidqtyvalidateresult=0;
                ProINVNoID.value="";
                ProINVNo.value = ""
                HidCustPanNo.value = "";
                HidCompPanNo.value = "";
                document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value="";
                document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value="";
                cboBillAgainst.disabled = false;
                document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=false;
                document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems").disabled=false;
                document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_lstitems").disabled=false;
                document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value="";
                document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value="";
                document.getElementById(pageCtrlBaseStr + "btnnew").style.display = "table-cell";
                document.getElementById(pageCtrlBaseStr + "btnSearch").style.display = "table-cell";
                bolformreset = true;
                document.getElementById(pageCtrlBaseStr+"btnSalesNew").disabled = false;     
                document.getElementById(pageCtrlBaseStr+"btnSearchExe").disabled = false;     
                document.getElementById(pageCtrlBaseStr+"btnnew").disabled = false;     
                document.getElementById(pageCtrlBaseStr+"btnSearch").disabled = false;   
                document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").className = "txtbox";

                hidGrandTotalAmount.value = "";
                btnCollectionPlan.disabled = false;
                chkIsApproved.checked = false;
                rbtCollectionPlan.checked = false;
                rbtNoPlan.checked = true;

                txtIdeatechInID.value = "";
                txtIdeatechIn.value = "";
                
                lblStatus.innerText = "";

                if (hidApproved.value == "0") 
                {
                    rbtCollectionPlan.checked = false;
                    rbtNoPlan.checked = false;
                }
                
                lblGrandTotalAmount.value = ""
                txtApprovaldate.SetText("");
                txtApprovaldate.SetEnabled(false);
                
                if(ExecutiveSearchID.value =="" || ExecutiveSearchID.value =="0")
                   btnSalesNew.value="New";
                else
                   btnSalesNew.value="View"
                
                PreaparedbyName.value=""
                PreaparedbyName.disabled=false;
                PreaparedbyID.value=""
                PreaparedbyID.disabled=false;
                
                txtIRN.value = "";
                txtAckno.value = "";
                txtQRCode.value = "";
                btnGenerateJson.style.display = "none";

                document.getElementById(pageCtrlBaseStr+"btnnew").value="New";
                
                var  GridBtnAdd =document.getElementById( pageCtrlStrLabour + "GridView_btnAdd");
                if(GridBtnAdd!=null)
                    GridBtnAdd.style.display = "table-cell";
                    
                var GridBtnUpdate =document.getElementById( pageCtrlStrLabour + "GridView_btnUpdate");
                if(GridBtnUpdate!=null)
                    GridBtnUpdate.style.display="none";
                    
                var GridBtnClear=document.getElementById( pageCtrlStrLabour + "btnClear");
                if(GridBtnClear!=null)
                    GridBtnClear.style.display = "table-cell";
                    
                GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                if(GridBtnAdd!=null)
                    GridBtnAdd.style.display = "table-cell";
                    
                GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                if(GridBtnUpdate!=null)
                    GridBtnUpdate.style.display="none";
                    
                GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                if(GridBtnClear!=null)
                    GridBtnClear.style.display = "table-cell";
                    
                GridBtnAdd =document.getElementById( pageCtrlStroc + "GridView_btnAdd");
                if(GridBtnAdd!=null)
                    GridBtnAdd.style.display = "table-cell";
                    
                GridBtnUpdate =document.getElementById( pageCtrlStroc + "GridView_btnUpdate");
                if(GridBtnUpdate!=null)
                    GridBtnUpdate.style.display="none";
                    
                GridBtnClear=document.getElementById( pageCtrlStroc + "btnClear");
                if(GridBtnClear!=null)
                    GridBtnClear.style.display = "table-cell";
                postBackHiddenField(pageCtrlBaseStr + 'formreset');
                postBackHiddenField(pageCtrlBaseStr + "HidSTkClear");
                
                //                pnlGST.style.display="table-cell";
//                pnlchkVat.style.display="none";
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
                
                chkisGST.style.display="none";
                
                if(gvtax!=null)
                    gvtax.disabled = true;
                    
                if(gvLabour!=null)
                    gvLabour.disabled = true
                    
                if(gvtotal!=null)
                    gvtotal.disabled = true
                    
                cboTax.disabled = true;
                cboBillAgainst.disabled=true;
                btn_InvNo=document.getElementById(Gridctrlstr+"btn_InvNo");
                if (cboBillAgainst.value != "4")
                    {
                if(btn_InvNo!=null)
                    btn_InvNo.style.display="none";
                    }
                    else
                    {
                    if(btn_InvNo!=null)
                        btn_InvNo.style.display = "table-cell";
                    }
                    
                    
                btn_Item=document.getElementById(Gridctrlstr+"btn_Itm");
                if(btn_Item!=null)
                    btn_Item.style.display="none";
                document.getElementById(pageCtrlBaseStr+"btnSalesNew").disabled = true;     
                document.getElementById(pageCtrlBaseStr+"btnSearchExe").disabled = true;     
                document.getElementById(pageCtrlBaseStr+"btnnew").disabled = true;     
                document.getElementById(pageCtrlBaseStr+"btnSearch").disabled = true;  
                document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=true;
                btnCollectionPlan.disabled = true;
                txtVNO.disabled=true;
                cboGSTBillType.disabled=true;
                txtDeliveryAddress.disabled=true;
                if(cboBillAgainst.value=="2" || cboBillAgainst.value=="3")
                { 
                cboNo.disabled=true
                }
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
    
    function fnProINVNoValidate()
    {
        var strerrmsg;
        strerrmsg= "";
        fnElements();
        fnGetGridElements();

        if(trimAll(hidcustomerid.value) =="")
            strerrmsg+="Customer\n";
            
        if (cboBillAgainst.value!="1" && cboBillAgainst.value!="5")
            strerrmsg+=" Against Only Direct & AMC \n";

        if (strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" + strerrmsg);
            return false;
        }                
        else
        {    
            txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlProINVNo_webfnparam");
            txt_Param.value=",'" + hidcustomerid.value + "','" + cboBillAgainst.value + "'";
            return true;
        }
    }
    
function fnProINVNoselected()
{
    var strerrmsg;
        strerrmsg= "";
        
        if(trimAll(ProINVNoID.value)=="")
            strerrmsg = "Proforma Invoice No \n";
            
            if (strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" + strerrmsg);
            return false;
        }                
        else
        {    
            hidProformaInvoiceID.value=ProINVNoID.value;
            postBackHiddenField(pageCtrlBaseStr+'hidAgainsPInvNo');
            return true;
        }

    }
    function fnStockPointChange() {
        fnElements();
        postBackHiddenField(pageCtrlBaseStr + 'hidBAChange');
    }
    
//    function cboGST()
//    {
//      fnElements();
//      var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkIsVat");
//      var cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax");
//      if (chkisGST.checked == true)
//      {
//      if (fnCompareDt(txtDate.value,hidGSTApplicable.value) == 2)
//      {
//        alert("GST not applicable");
//        chkisGST.checked = false;
//      }
//      else
//      {
//        chk_Vat.checked = false;
//        chk_Vat.disabled = true;
//        cbo_Tax.disabled=true;
//        cbo_Tax.value = "-1";
//        postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
//        }
//      }
//      else
//      {
//        if (fnCompareDt(txtDate.value,hidGSTApplicable.value) == 2)
//        {
//        chk_Vat.disabled = false;
//        cbo_Tax.disabled = true;
//        pnlchkVat.style.display = "table-cell";
//        postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
//        }
//        else{
//        alert("GST Only Applicable");
//        chkisGST.checked = true;        
//        }
//      }
//    }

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
       //     pnlchkVat.style.display = "table-cell"; 
   }  
   } 
  postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
}

function AgainstNoChange()
{
if(cboBillAgainst.value=="2")
{
 strparam  = fnconcat("SaleorderID" , OleDbTypeBigInt  ,cboNo.value,0);
 fnCallWS("InvoiceServiceVer1",strparam,"GetSoDelData","AgainSodelresult")
}
  postBackHiddenField(pageCtrlBaseStr+"hidAgainstNo");
}

 function AgainSodelresult(result)
        {
       
        //fnGetGridElements();
        fnElements();
         var res = result;
            var det = res.split("^");
            
            if (det.length !=0)
            {
            txtDeliveryAddress.value=det[0];
            if(det[1] == "" || det[1] == "0")
            ExecutiveSearchID.value="";
            else
            ExecutiveSearchID.value=det[1];
            ExecutiveSearch.value=det[2];
            }
            if(ExecutiveSearchID.value=="" || ExecutiveSearchID.value=="0")
            btnSalesNew.value="New";
            else
            btnSalesNew.value="View";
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

        function fnExecutiveAssign(result)
        {   
            var strid= result.split(":");
            var ExecutiveSearch=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id");
            var ExecutiveSearch_txt=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch");
            var btnSalesNew=document.getElementById(pageCtrlBaseStr+"btnSalesNew");
            ExecutiveSearch.value=strid[0];
            ExecutiveSearch_txt.value=strid[1];
//            window.focus();
//            ExecutiveSearch_txt.focus();
            
            if(ExecutiveSearch.value!="")
               btnSalesNew.value="View"
            else
               btnSalesNew.value="New"
       }


       function fnChanged() {
           fnElements();
           var strerrmsg = "";

           if (gv_collection.cpIsEditing == true)
               strerrmsg = "Update Grid Row \n";

           if (strerrmsg != "") {
               alert(strerrmsg);

               rbtCollectionPlan.checked = true;
               PnlGrid.style.display = "table-cell";
               PnlCollectionIncharge.style.display = "table-cell";
               pnlGrandTotamt.style.display = "table-cell";
               pnlauthorized.style.display = "table-cell";
               hidChkPlan.value = 1;
               
               return false;
           }
           else {

               if (rbtNoPlan.checked == true) {
                   PnlGrid.style.display = "none";
                   PnlCollectionIncharge.style.display = "none";
                   pnlGrandTotamt.style.display = "none";
                   pnlauthorized.style.display = "none";
                   hidChkPlan.value = 0;

                   if (gv_collection.pageRowCount > 0) {
                       var result = confirm("Do you want to use No Plan")
                       if (result != "") {
                           postBackHiddenField(pageCtrlBaseStr + "hidokGrid");
                       }
                       else {
                           rbtCollectionPlan.checked = true;
                           PnlGrid.style.display = "table-cell";
                           PnlCollectionIncharge.style.display = "table-cell";
                           pnlGrandTotamt.style.display = "table-cell";
                           pnlauthorized.style.display = "table-cell";
                           hidChkPlan.value = 1;
                       }
                   }
                   else {
                       hidCollectionIncharge.value = "";
                       hidCollectionInchargeID.value = "";
                       usrctrlCollectionIncharge.value = "";
                       usrctrlCollectionInchargeID.value = "";
                       chkIsApproved.checked = false;
                       txtApprovaldate.SetText("");
                       hidApprovedID.value = "";
                       hidApprovedName.value = "";
                       hidAppdate.value = "";
                       usrctrlApprovedUser.value = "";
                       usrctrlApprovedUserID.value = "";
                   }

               }
               else {
                   PnlGrid.style.display = "table-cell";
                   PnlCollectionIncharge.style.display = "table-cell";
                   pnlGrandTotamt.style.display = "table-cell";
                   if (hidApproved.value == 1) {
                       pnlauthorized.style.display = "table-cell";
                   }
                   else
                       pnlauthorized.style.display = "none";

                   if (chkIsApproved.checked == true) {
                       txtApprovaldate.SetEnabled(true);
                   }
                   else {
                       txtApprovaldate.SetEnabled(false);
                   }

                   hidChkPlan.value = 1;
               }
           }
       }

       function fnCollectionPlan() {
           fnElements();
           strerrmsg = "";
           if ((hidGrandTotalAmount.value == "0.00") || (hidGrandTotalAmount.value == "")) {
               strerrmsg = "Grand Total Should be Greater than Zero"
           }

           if (strerrmsg != "") {
               alert(strerrmsg);
               return false;
           }
           else

               //              pnlCollectionPlan.style.display = "table-cell";


//          if (hidChkPlan.value == 1) {
//              rbtCollectionPlan.checked = true;
               //              PnlGrid.style.display = "table-cell";
               //              PnlCollectionIncharge.style.display = "table-cell";
               //              pnlGrandTotamt.style.display = "table-cell";


//              if (hidApproved.value == 1) {

               //                  pnlGrandTotamt.style.display = "table-cell";
//                  usrctrlApprovedUser.value = hidApprovedName.value;
//                  usrctrlApprovedUserID.value = hidApprovedID.value;


//                  if (gv_collection.pageRowCount > 0 && chkIsApproved.checked == true) {
//                      if (hidApproved.value == 1) {
//                          usrctrlApprovedUser.disabled = false
//                          rbtNoPlan.disabled = false
//                          usrctrlCollectionIncharge.disabled = false
//                      }
//                      else {
//                          usrctrlApprovedUser.disabled = true
//                          usrctrlCollectionIncharge.disabled = true
//                          chkIsApproved.disabled = true
//                          rbtNoPlan.disabled = true
//                          gv_collection.disabled = true
//                      }
//                  }

//                  if (chkIsApproved.checked == true) {
//                      txtApprovaldate.SetEnabled(true);
//                  }
//                  else {
//                      txtApprovaldate.SetEnabled(false);
//                  }


//                  if (hidUserRole.value == 1) {
//                      usrctrlApprovedUser.disabled = false
//                  }
//                  else {
//                      usrctrlApprovedUser.disabled = true
//                  }

//              }
//              else {
//                  pnlauthorized.style.display = "none";
//                  usrctrlApprovedUser.value = ""
//                  usrctrlApprovedUserID.value = ""
//              }
//              usrctrlCollectionIncharge.value = hidCollectionIncharge.value
//              usrctrlCollectionInchargeID.value = hidCollectionInchargeID.value
//          }
//          else {

//                  if (hidApproved.value == 1){
//                      rbtNoPlan.checked = true
//                      PnlGrid.style.display = "none";
//                      PnlCollectionIncharge.style.display = "none";
//                      pnlGrandTotamt.style.display = "none";
//                      pnlauthorized.style.display = "none";
//                    }
//                else
//{
//                    if (rbtNoPlan.checked != true || rbtCollectionPlan.checked != true) {
//                        rbtNoPlan.checked = false
//                        rbtCollectionPlan.checked = false
//                        PnlGrid.style.display = "none";
//                        PnlCollectionIncharge.style.display = "none";
//                        pnlGrandTotamt.style.display = "none";
//                        pnlauthorized.style.display = "none";
//                    }
//               }

//          }

               postBackHiddenField(pageCtrlBaseStr + "hidPostBack");

           if (hidChkPlan.value == 1) {
               if (chkIsApproved.checked == true) {
                   txtApprovaldate.SetEnabled(true);
               }
               else {
                   txtApprovaldate.SetEnabled(false);
               }
           }
               
               return true;

           }


       function fnCollectionPlanValidate() {
           fnElements();
           if (usrctrlCollectionPlan.GetText() == "" || usrctrlCollectionPlanID.GetText() == "0") {
               hidCollectionPlan.value = ""
               hidCollectionPlanID.value = ""
           }
       }


       function fnCollectionPlanSelected(s) {
           fnElements();
           hidCollectionPlan.value = s.lastSuccessText;
           hidCollectionPlanID.value = s.lastSuccessValue;
       }

       function fnCollectionInchargeValidate() {
           fnElements();
           if (usrctrlCollectionIncharge.value == "" || usrctrlCollectionInchargeID.value == "0") {
               hidCollectionIncharge.value = "";
               hidCollectionInchargeID.value = "";
           }
       }

       function fnCollectionInchargeSelected() {
           fnElements();
               hidCollectionIncharge.value = usrctrlCollectionIncharge.value ;
               hidCollectionInchargeID.value = usrctrlCollectionInchargeID.value ;
       }


       function fnApprovedUserSelected() {
           
           fnElements();
           if (usrctrlApprovedUserID.value == "" || usrctrlApprovedUserID.value == "0")
           {
               hidApprovedID.value = 0;
           }
           else
           {
               hidApprovedID.value = usrctrlApprovedUserID.value;
           }
       }


       function ResetAppControls() {
           fnElements();
           if (chkIsApproved.checked == true) {
               if (hidUserRole.value == 1) {
                   usrctrlApprovedUser.disabled = false;
                   usrctrlApprovedUserListItem.disabled = false;
                   txtApprovaldate.SetEnabled(true);
               }
               else {
                   usrctrlApprovedUser.disabled = true;
                   usrctrlApprovedUserListItem.disabled = true;
                   txtApprovaldate.SetEnabled(false);
               }
               //               btnAppDate.disabled = false;
               txtApprovaldate.SetText(hidApprovedDate.value);
               hidAppdate.value = txtApprovaldate.GetText();
               usrctrlApprovedUser.value = hidEmpName.value;
               usrctrlApprovedUserID.value = hidEmpID.value;
               hidApprovedID.value = hidEmpID.value;
               hidApprovedName.value = hidEmpName.value;
               
           }
           else {
               usrctrlApprovedUser.disabled = true;
//               btnAppDate.disabled = true;
               usrctrlApprovedUser.value = "";
               usrctrlApprovedUserID.value = "";
               txtApprovaldate.SetText("");
               hidApprovedID.value = "";
               hidApprovedName.value = "";
               hidAppdate.value = "";
               usrctrlApprovedUserListItem.disabled = true;
               txtApprovaldate.SetEnabled(false);
           }
           postBackHiddenField(pageCtrlBaseStr + "hidPostBack");
       }
       
       function fnCollectionClose() {
           fnElements();
           var strerrmsg = "";

           //if (hidChkPlan.value == 1 && gv_collection.pageRowCount == 0) {
           //    strerrmsg += "Add Collection Plan Grid \n";
           //}

           if (hidChkPlan.value == 1 && gv_collection.pageRowCount == 0) {
               hidChkPlan.value = "0"
               rbtNoPlan.checked = true;
               hidCollectionIncharge.value = "";
               hidCollectionInchargeID.value = "";
               usrctrlCollectionIncharge.value = "";
               usrctrlCollectionInchargeID.value = "";
               chkIsApproved.checked = false;
               txtApprovaldate.SetText("");
               hidApprovedID.value = "";
               hidApprovedName.value = "";
               hidAppdate.value = "";
               usrctrlApprovedUser.value = "";
               usrctrlApprovedUserID.value = "";
           }

           if (gv_collection.cpIsEditing == true) {
               hidChkPlan.value = "1"
               rbtCollectionPlan.checked = true;
               strerrmsg += "Update Grid Row \n";
           }

           if (gv_collection.GetVisibleRowsOnPage() > 0) {
               var sum = gv_collection.cpSummary;
               if (parseFloat(sum) > 100) {
                   strerrmsg += "Collection Total Percent should be less than or equal to 100% \n";
               }
           }

           if (gv_collection.GetVisibleRowsOnPage() > 0) {
               var sum = gv_collection.cpAmountSummary;
               if (parseFloat(sum) > hidGrandTotalAmount.value) {
                   strerrmsg += "Collection Total Amount should be Less than Or Equal to Grand Total Amount \n";
               }
           }

         
//           if (hidStrErrmsg.value == "1") {
//                   strerrmsg +="Duplication Record Found For Collection Plan Grid" 
//           }  

           if (strerrmsg != "") {
               alert("Enter Valid Data for.\n" + strerrmsg);
               return false;
           }
           else
               postBackHiddenField(pageCtrlBaseStr + "hidColseGrid");
               return true;
       
        
       }

       function isDecimal(evt) {

           var parts;
           var ua = window.navigator.userAgent;
           var msie = ua.indexOf("MSIE");
           if (msie > 0) {
               parts = evt.srcElement.value.toString().split('.');
           }
           else {
               parts = evt.target.value.toString().split('.');
           }
           var charCode = (evt.which) ? evt.which : event.keyCode

           if (parts.length > 1 && charCode == 46)
               return false;
           else {
               if (charCode == 46 || (charCode >= 48 && charCode <= 57) || (charCode == 8))
                   return true;
               return false;
           }
       }
       

       function ontextchangedtype(s) {
           var hidcboType = document.getElementById(pageCtrlBaseStr + "hidcboType");
           var hidcboTypeID = document.getElementById(pageCtrlBaseStr + "hidcboTypeID");
           hidcboTypeID.value = s.lastSuccessValue;
           hidcboType.value = s.lastSuccessText;
       }

       function onPerchangedtype(s) {
           //
           var strerrmsg = "";
           var Amount;
           var Percent;  
             
           if (txtcollectionPer.GetText() == "") {
               txtcollectionPer.SetText("0")
           }

           if (txtAmount.GetText() == "") {
               txtAmount.SetText("0")
           }

           Amount = (hidGrandTotalAmount.value * (parseFloat(txtcollectionPer.GetText()) / parseFloat(100)));
           //Amount = custRound(Amount.toString(), RatePrecision);
           Amount = parseFloat(Amount);
           Amount = Amount.toFixed(2);

           if (Amount != "0") {
               //var n = Amount.toFixed(2)
               txtAmount.SetText(Amount)
           }
           else {
               txtAmount.SetText(Amount)
           }
           
       }


       function onAmountchangedtype(s) {
           var strerrmsg = "";
           var Amount;

           if (txtcollectionPer.GetText() == "") {
               txtcollectionPer.SetText("0")
           }

           if (txtAmount.GetText() == "") {
               txtAmount.SetText("0")
           }

           Percent = ((parseFloat(txtAmount.GetText()) * parseFloat(100)) / hidGrandTotalAmount.value)

           if (Percent != "0") {
               var n = Percent.toFixed(2)
               txtcollectionPer.SetText(n)
           }
           else {
               txtcollectionPer.SetText(Percent)
           }
          
       }

       function ontextchangedCollectionPlan(s) {
           fnElements();
           hidCollectionPlanID.value = s.lastSuccessValue;
           hidCollectionPlan.value = s.lastSuccessText;
       }

       function onchangedDate(s) {
           fnElements();
           hidAppdate.value = txtApprovaldate.GetText();
       }

       function fnGridAddValidate(s, e) {
//           fnElements();
           var strerrmsg = "";

           if (gv_collection.cpIsEditing == true)
               strerrmsg += "Update Grid Row \n";

           if (strerrmsg !== "") {
               alert("Enter Valid Data for.\n" + strerrmsg);
               e.processOnServer = false;
           }


           else {


               gv_collection.AddNewRow();
           }
       }

       function fnGridUpdateValidate(s, e) {
           
           fnElements();
           var strerrmsg = "";
           fnElements();

           if (trimAll(hidCollectionInchargeID.value) == "")
                   strerrmsg += "Collection Incharge \n";

           if (cboCollectionPlan.GetText() == "") {
               strerrmsg += "Collection Plan \n";
           }

           if (cbotype.GetText() == "") {
               strerrmsg += "Type \n";
           }

           if (trimAll(txtDueDate.GetText()) == "") {
               strerrmsg += "Due Date \n";
           } 

           if (parseFloat(txtcollectionPer.GetText()) > 100) {
               strerrmsg += "Collection Percent Should be less than or equal to 100%\n";
           }

           if (parseFloat(txtAmount.GetText()) == "0") {
               strerrmsg += "Amount Should Be Greater Than Zero \n";
           }

           if ((txtAmount.GetText()) == "") {
               strerrmsg += "Amount \n";
           }

           if (parseFloat(txtAmount.GetText()) > hidGrandTotalAmount.value) {
               strerrmsg += "Amount Should be Less than Or Equal to Grand Total Amount"
           }
         
           if (gv_collection.pageRowCount == 0 > 0) {
               var sum = gv_collection.cpText;
               if (parseFloat(sum) > 100) {
                   strerrmsg += "Collection Total Percent should be less than or equal to 100% \n";
               }
           }

           if (txtDueDate.GetText() != "") {
               if (trimAll(txtDueDate.GetText()) != "" && trimAll(txtDate.value) != "")
                   if (fnCompareDt(txtDueDate.GetText(), txtDate.value) == 2)
                       strerrmsg += "Due Date should be Greater than or Equal to Invoice Date\n";
           }

           if (strerrmsg != "") {
               alert("Enter Valid Data for.\n" + strerrmsg);
               e.processOnServer = false;
           }
           else {

               gv_collection.UpdateEdit();
           }
       }


//       function Date_Click() {
//           fnElements();
//       if (hidCalAppdate.value == 0){
//            PnlCalApprovedDate.style.display = "none";
//            hidCalAppdate.Value = 1
//            }
//        else
//        {
//            PnlCalApprovedDate.style.display = "table-cell";
//            hidCalAppdate.Value = 0
//        }
//       }