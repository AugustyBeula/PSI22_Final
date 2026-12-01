// JScript File
  var strService="SalesOrderService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  //var ctrlstr= "THIRDLEVEL" +"_";
  //var ctrlstr=masterctrl +"_" + contentholder+"_" + "SECONDLEVEL" +"_";
  var Gridctrlstr = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL_" + "GV_IdeaGrid_ctl01_";
  var gridconsolidate = masterctrl + "_" + contentholder + "_" + "SIXTHLEVEL" + "_" + "SECONDLEVEL" + "_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar = masterctrl + "$" + contentholder + "$";
  var Gridctrlstrloc = masterctrl + "_" + contentholder + "_" + "FIFTHLEVEL" + "_" + "SECONDLEVEL_" + "GV_IdeaGrid_ctl01_";
  var pageCtrlStroc = masterctrl + "_" + contentholder + "_" + "FIFTHLEVEL" + "_" + "SECONDLEVEL" + "_";

  var txt_SONumber;
  var txt_Date;
  var hid_pyear;
  var hid_so;
  var txt_Reference;
  var txt_Customer;
  var txt_CustomerID;
  var txt_DueDate;
  var txt_Remarks;
//  var chk_Completed;
//  var chk_Cancel;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var gv_ID;
  var btn_Item;
  var hiddelflg;
  var hid_Date;
  var hid_customerid;
  var hid_SessClear;
  var btnnew;
  var btnSearch;
  var lblStatus;
  
 var lblIsApproved;
 var lblApprovedDate; 
 var lblApprovedBy;
 var chkIsApproved;
 var txtApprovaldate;
 var btnAppDate;
 var txtApprovedUser;
 var txtApprovedUserID;
 var txtApprovedUserListItem; 
 var hidOptSOApproval;
  
  
var chk_Completed;
var chk_ShortClose;
var chk_Cancelled;
var divShortClose;
var divCancelled;
var hid_StatusComplete;
var hidGSTApplicable;
var txtAddress;
var btnNew;

var usrctrlExecutive;
var usrctrlExecutiveID;
var usrctrlProcessExecutive;
var usrctrlProcessExecutiveID;
var btnSearchExe;
var btnExeNew;
var btnExeNew;
var txtDeliveryAddress;

 var BtnManageimg;
 var ImgBtnItem;
 var DivIMG;
 var BtnPdfItem;
 var Btnpdfview;
 var DivPDF;
 var cmbAgainst;
 var hidAgainstFlag;
 var txtFUPdate;
 var cboPaymentTerms;
 var txtIdeatechIn;
 var txtIdeatechInID;
 var btnPrintNew;

 var hidVoucherID;
 var hidVoucherDetailID;
 var hidQuotationID;
 var hidQuotationDetailID;
 var hidItemDetailID;
 var HidUpv;
 var chkisGST;
 var cboGSTBillType;
 var gvoc;

//   function fnOpenPopUp()
//           {
//             fnElements();
//             window.open("../Purchase/GN_CustomerSearch.aspx?");
//             return true;
//           }
//  

        function fnservice()
        {    
            return strService;
        }
        
        function fnElements()
        {
            //
            txt_SONumber=document.getElementById(pageCtrlBaseStr+"txtSONO");      
            txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
            hid_pyear=document.getElementById(pageCtrlBaseStr+"hidpyear");
            hid_so=document.getElementById(pageCtrlBaseStr+"hidso");
            txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
            txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
            txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            txt_DueDate=document.getElementById(pageCtrlBaseStr+"txtDueDate");
            txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
            gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
//            chk_Completed=document.getElementById(pageCtrlBaseStr+"chkcompleted");
//            chk_Cancel=document.getElementById(pageCtrlBaseStr+"chkCancelled");
            hid_delflg=document.getElementById(pageCtrlBaseStr+"hiddelflg");
            btn_Item=document.getElementById(Gridctrlstr+"btn_Item");
            hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
            hid_customerid=document.getElementById(pageCtrlBaseStr+"hid_customerid");
            hid_SessClear=document.getElementById(pageCtrlBaseStr+"hid_SessClear");
            btnnew=document.getElementById(pageCtrlBaseStr+"btnnew");
            btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
            
            lblIsApproved = document.getElementById(pageCtrlBaseStr+"lblIsApproved");
            lblApprovedDate = document.getElementById(pageCtrlBaseStr+"lblApprovedDate");
            lblApprovedBy = document.getElementById(pageCtrlBaseStr+"lblApprovedBy");
            chkIsApproved = document.getElementById(pageCtrlBaseStr + "chkIsApproved");
            txtApprovaldate = document.getElementById(pageCtrlBaseStr + "txtApprovaldate");
            btnAppDate = document.getElementById("btnAppDate");
            txtApprovedUser = document.getElementById(pageCtrlBaseStr + "usrctrlApprovedUser_txtsearch");
            txtApprovedUserID = document.getElementById(pageCtrlBaseStr + "usrctrlApprovedUser_id");
            txtApprovedUserListItem = document.getElementById(pageCtrlBaseStr + "usrctrlApprovedUser_lstitems");
            hidEmpName  = document.getElementById(pageCtrlBaseStr+"hidEmpName");
            hidEmpID  = document.getElementById(pageCtrlBaseStr+"hidEmpID"); 
            hidOptSOApproval  = document.getElementById(pageCtrlBaseStr+"hidOptSOApproval");
            lblStatus=document.getElementById(pageCtrlBaseStr+"lblStatus");
            //divcomcan =document.getElementById(pageCtrlBaseStr+"divcomcan");

            chk_Completed=document.getElementById(pageCtrlBaseStr+"chkCompleted");
            chk_ShortClose=document.getElementById(pageCtrlBaseStr+"chkShortClose");
            chk_Cancelled=document.getElementById(pageCtrlBaseStr+"chkCancelled");
            divShortClose=document.getElementById(pageCtrlBaseStr+"divShortClose");
            divCancelled=document.getElementById(pageCtrlBaseStr+"divCancelled");
            hid_StatusComplete=document.getElementById(pageCtrlBaseStr+"hidStatusComplete");
            hidGSTApplicable=document.getElementById(pageCtrlBaseStr+"hidGSTApplicable");
            txtAddress=document.getElementById(pageCtrlBaseStr+"txtAddress");
            btnNew=document.getElementById(pageCtrlBaseStr+"btnNew");
            
            usrctrlExecutive=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch");
            usrctrlExecutiveID = document.getElementById(pageCtrlBaseStr + "usrctrlExecutive_id");

            usrctrlProcessExecutive = document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_txtsearch");
            usrctrlProcessExecutiveID = document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_id");

            btnSearchExe=document.getElementById(pageCtrlBaseStr+"btnSearchExe");
            btnExeNew=document.getElementById(pageCtrlBaseStr+"btnExeNew");
            txtDeliveryAddress=document.getElementById(pageCtrlBaseStr+"txtDeliveryAddress");
            
              BtnManageimg = document.getElementById(pageCtrlBaseStr+"BtnManageimg");
              ImgBtnItem = document.getElementById(pageCtrlBaseStr + "ImgBtnItem");
              DivIMG = document.getElementById(pageCtrlBaseStr + "DivIMG");
              BtnPdfItem = document.getElementById(pageCtrlBaseStr + "BtnPdfItem");
              Btnpdfview = document.getElementById(pageCtrlBaseStr + "Btnpdfview");
              DivPDF = document.getElementById(pageCtrlBaseStr + "DivPDF");


              cmbAgainst = document.getElementById(pageCtrlBaseStr + "cmbAgainst");
              hidAgainstFlag = document.getElementById(pageCtrlBaseStr + "hidAgainstFlag");


              rbtCollectionPlan = document.getElementById(pageCtrlBaseStr + "rbtCollectionPlan")
              rbtNoPlan = document.getElementById(pageCtrlBaseStr + "rbtNoPlan")
              hidChkPlan = document.getElementById(pageCtrlBaseStr + "hidChkPlan")
              usrctrlCollectionIncharge = document.getElementById(pageCtrlBaseStr + "usrctrlCollectionIncharge_txtsearch")
              usrctrlCollectionInchargeID = document.getElementById(pageCtrlBaseStr + "usrctrlCollectionIncharge_id")

              PnlGrid = document.getElementById(pageCtrlBaseStr + "PnlGrid");
              pnlCollectionPlan = document.getElementById(pageCtrlBaseStr + "pnlCollectionPlan");
              PnlCollectionIncharge = document.getElementById(pageCtrlBaseStr + "PnlCollectionIncharge");
              pnlGrandTotamt = document.getElementById(pageCtrlBaseStr + "pnlGrandTotamt");

              hidCollectionPlan = document.getElementById(pageCtrlBaseStr + "hidCollectionPlan")
              hidCollectionPlanID = document.getElementById(pageCtrlBaseStr + "hidCollectionPlanID");
              hidCollectionIncharge = document.getElementById(pageCtrlBaseStr + "hidCollectionIncharge");
              hidCollectionInchargeID = document.getElementById(pageCtrlBaseStr + "hidCollectionInchargeID");
              hidGrandTotalAmount = document.getElementById(pageCtrlBaseStr + "hidGrandTotalAmount");
              hidGrandTotalAmount = document.getElementById(pageCtrlBaseStr + "hidGrandTotalAmount");
              btnCollectionPlan = document.getElementById(pageCtrlBaseStr + "btnCollectionPlan");
              lblGrandTotalAmount = document.getElementById(pageCtrlBaseStr + "lblGrandTotalAmount");

              hidCollectionPlanCovering = document.getElementById(pageCtrlBaseStr + "hidCollectionPlanCovering")
              hidCollectionPlanCoveringID = document.getElementById(pageCtrlBaseStr + "hidCollectionPlanCoveringID");

              txtFUPdate = document.getElementById(pageCtrlBaseStr + "txtFUPdate");
              cboPaymentTerms = document.getElementById(pageCtrlBaseStr + "cboPaymentTerms");

              txtIdeatechIn = document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_txtsearch");
              txtIdeatechInID = document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_id");
              btnPrintNew = document.getElementById(pageCtrlBaseStr + "btnPrintNew");
              hidVoucherID = document.getElementById(pageCtrlBaseStr + "hidVoucherID");
              hidVoucherDetailID = document.getElementById(pageCtrlBaseStr + "hidVoucherDetailID");
              hidQuotationID = document.getElementById(pageCtrlBaseStr + "hidQuotationID");
              hidQuotationDetailID = document.getElementById(pageCtrlBaseStr + "hidQuotationDetailID");
              hidItemDetailID = document.getElementById(pageCtrlBaseStr + "hidItemDetailID");
              hidConsolidateItem = document.getElementById(pageCtrlBaseStr + "hidConsolidateItem");
              HidUpv = document.getElementById(pageCtrlBaseStr + "HidUpv");
              cboGSTBillType = document.getElementById(pageCtrlBaseStr + "cboGSTBillType");
              hidCustomerStateID = document.getElementById(pageCtrlBaseStr + "hidCustomerStateID");
              chkisGST = document.getElementById(pageCtrlBaseStr + "chkisGST");
              cboGSTBillType = document.getElementById(pageCtrlBaseStr + "cboGSTBillType");
              gvoc = document.getElementById(pageCtrlStroc + "GV_IdeaGrid");

              hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");

        }
        
        function fnvalidate()
        {
            //
            var strerrmsg="";
            
            if(fnRestrictSplChars()==false)
                return false;
                    
            fnElements();
            fnPGetGridElements();
            
            if(trimAll(txt_CustomerID.value)=="") 
                strerrmsg+="Customer Name\n"; 
                
                  if(usrctrlExecutive.value=="")              
                strerrmsg+="Executive\n";
                
                 if(usrctrlExecutive.value!="")  
                 if(usrctrlExecutiveID.value=="" || usrctrlExecutiveID.value=="0") 
                     strerrmsg += "Executive\n";

                 if (usrctrlProcessExecutive.value == "")
                     strerrmsg += "Process Executive\n";

                 if (usrctrlProcessExecutive.value != "")
                     if (usrctrlProcessExecutiveID.value == "" || usrctrlProcessExecutiveID.value == "0")
                         strerrmsg += "Process Executive\n";

                
            var tda= txtDeliveryAddress.value.length
            if(tda>500) 
                strerrmsg+="Delivery Address length with in 500 Characters\n";
                
            if(trimAll(txt_DueDate.value)=="") 
                strerrmsg+="Due Date\n";
                
            if(gv_ID.rows.length<=1 || gv_ID==null )
                strerrmsg+="Item Details \n";
            
            if (gv_ID.rows.length > 1)
                for (i = 1; i <= gv_ID.rows.length - 1; i++) {
                    if (gv_ID.rows[i].cells[23].innerHTML != "&nbsp;")
                    {
                        if (gv_ID.rows[i].cells[23].innerHTML == 1)
                        {
                            if (gv_IDP.rows.length <= 1 || gv_IDP == null)
                                if (cmbAgainst.value == 1)
                                    strerrmsg += "There is no details for Consolidate Item Details in Part No : " + gv_ID.rows[i].cells[5].innerHTML + " \n";
                                else
                                    strerrmsg += "There is no details for Consolidate Item Details in No :" + gv_ID.rows[i].cells[1].innerHTML + " and Part No : " + gv_ID.rows[i].cells[3].innerHTML + " \n";
                            else {
                                if (gv_IDP.rows.length > 1)
                                    for (j = 1; j <= gv_IDP.rows.length - 1; j++) {
                                        if ((gv_IDP.rows[j].cells[6].innerHTML != "&nbsp;") && (gv_IDP.rows[j].cells[5].innerHTML != "&nbsp;"))
                                            if ((gv_ID.rows[i].cells[7].innerHTML == gv_IDP.rows[j].cells[6].innerHTML) && (gv_ID.rows[i].cells[4].innerHTML == gv_IDP.rows[j].cells[5].innerHTML)) {
                                            }
                                            //else {
                                            //    if (cmbAgainst.value == 1)
                                            //        strerrmsg += "There is no details for Consolidate Item Details in Part No : " + gv_ID.rows[i].cells[5].innerHTML + " \n";
                                            //    else
                                            //        strerrmsg += "There is no details for Consolidate Item Details in No :" + gv_ID.rows[i].cells[1].innerHTML + " and Part No : " + gv_ID.rows[i].cells[3].innerHTML + " \n";
                                            //}
                                    }
                            }
                        }  
                    }
                }

            var tr= txt_Remarks.value.length
            if(tr>1000) 
                strerrmsg+="Remarks length with in 1000 Characters";
                
            if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
            if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                strerrmsg+="Sales Order Date should be Less than or Equal to Current Date\n";
            else
            {
                var strErrdt=fnChkFinDate(txt_Date.value,"Sales Order");
                if(strErrdt!="1")
                    strerrmsg +=strErrdt;
            }
                
                
            if(trimAll(txt_DueDate.value)!="" && trimAll(txt_Date.value)!="" ) 
            if(fnCompareDt(txt_DueDate.value,txt_Date.value)==2)
                strerrmsg+="Due Date date should be Greater than or Equal to Sales Order Date\n";
                
//            if(chk_Completed.checked == true && chk_Cancel.checked == true)
//                strerrmsg+="Enter Choice Either Completed or Cancel";
                
            if(hidOptSOApproval.value=="MANUAL APPROVAL")
            {
                if(chkIsApproved.checked == true)
                {
                    if(trimAll(txtApprovaldate.value)=="") 
                        strerrmsg+="Approval Date\n";
                            
                    if(trimAll(txtApprovaldate.value)!="") 
                        {
                            var retval = validateDateddMMMyyyy(trimAll(txtApprovaldate.value));
                            if(retval==false) 
                                strerrmsg+="Approval Date format DD-MMM-YYYY(01-Jan-2008)\n";
                            else
                            {
                                if(trimAll(txtApprovaldate.value)!="" && trimAll(txt_Date.value)!="" ) 
                                {
                                    if(fnCompareDt(txt_Date.value,txtApprovaldate.value)==1)
                                        strerrmsg+="Approval date should be Greater than or Equal to Sale Order Date\n";
                                    else if(fnCompareDt(txtApprovaldate.value,hid_Date.value)==1)
                                        strerrmsg+="Approval Date should be Less than or Equal to Current Date\n";
                                }
                            }
                        }
                        
                 if(txtApprovedUserID.value == "")
                    strerrmsg+="Approved By\n";
                }
            }

            if (trimAll(txtFUPdate.value) == "")
                strerrmsg += "Followup Date\n";

            if (trimAll(txtFUPdate.value) != "" && trimAll(txt_Date.value) != "")
                if (fnCompareDt(txtFUPdate.value, txt_Date.value) == 2)
                    strerrmsg += "Followup Date date should be Greater than or Equal to Sales Order Date\n";
          
            if (trimAll(txtFUPdate.value) != "" && trimAll(txt_DueDate.value) != "")
                if (fnCompareDt(txtFUPdate.value, txt_DueDate.value) == 1)
                    strerrmsg += "Followup Date should be Less than or Equal to Due Date\n";
             
            if (trimAll(cboPaymentTerms.value) == "-1")
                strerrmsg += "Payment Terms\n";

            if (trimAll(txtIdeatechInID.value) == "" || txtIdeatechInID.value == "0")
                strerrmsg += "Ideatec Incharge\n";

//            if(trimAll(txtApprovaldate.value)!="") 
//            {
//                if(fnCompareDt(txtApprovaldate.value,hid_Date.value)==1)
//                    strerrmsg+="Approved Date should be Less than or Equal to Current Date\n";
//                else if(fnCompareDt(txtApprovaldate.value,txt_Date.value)==2)
//                    strerrmsg+="Approved Date should be greater than or Equal to Sales Order Date\n";
//                
//            }     
            
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n " + strerrmsg);
                return false;
            }
            else
                return true;
        }

        function updateChecking() {
            
            fnGetGridElements();
            if (trimAll(txtItemId.value) == "" || trimAll(txtItemId.value) == "0")
                return true;
            else
                return false;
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
                    if (updateChecking() == true && OCGridChecking() == true)
          {
                    ModeFlag=true;
                    
                    var intShortClose=0;
                    if(chk_ShortClose!=null)
                        {
                          if(chk_ShortClose.checked==true)
                          {
                          intShortClose=2;
                          }
                        }
                     strparam += fnconcat("Type" , OleDbTypeInteger  ,1,1);
                     
                    strparam = fnconcat("SaleOrderID" , OleDbTypeBigInt,0,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("PYear" , OleDbTypeInteger ,hid_pyear.value,1);
                    strparam += fnconcat("PDate" , OleDbTypeDBDate  , txt_Date.value,1);
                    strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                    strparam += fnconcat("CustomerID" , OleDbTypeInteger , txt_CustomerID.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                    strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                    strparam += fnconcat("DueDate" , OleDbTypeDBDate  , txt_DueDate.value,1);
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                    //strparam += fnconcat("Completed" , OleDbTypeBoolean  ,chk_Completed.checked,1);
                    strparam += fnconcat("Completed" , OleDbTypeTinyInt  ,intShortClose,1);
                   
                                       
                    if(hidOptSOApproval.value == "AUTO APPROVAL")
                    {
                        strparam +=fnconcat("IsApproved",  OleDbTypeBoolean, "true", 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txt_Date.value, 1);
                        strparam += fnconcat("ApprovedBy", OleDbTypeInteger, hidEmpID.value, 1);
                    }
                    else
                    {
                        strparam +=fnconcat("IsApproved",  OleDbTypeBoolean, chkIsApproved.checked, 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txtApprovaldate.value, 1);
                        strparam += fnconcat("ApprovedBy", OleDbTypeInteger, txtApprovedUserID.value, 1);
                    
                    }
                    if(chk_Cancelled.checked==true)
                    strparam += fnconcat("Cancelled" , OleDbTypeTinyInt  ,1,1);
                    else
                    strparam += fnconcat("Cancelled" , OleDbTypeTinyInt  ,0,1);
                    //strparam += fnconcat("Cancel" , OleDbTypeBoolean  ,chk_Cancel.checked,1);
                    //strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 1);
                    strparam += fnconcat("Type" , OleDbTypeInteger  ,1,1);
                    strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                    strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 1)
                    if(document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").value=="0")
                    strparam += fnconcat("SalesExecutiveID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("SalesExecutiveID", OleDbTypeInteger, document.getElementById(pageCtrlBaseStr + "usrctrlExecutive_id").value, 1);

                strparam += fnconcat("DeliveryAddress", OleDbTypeVarChar, fnNewLineChar(txtDeliveryAddress.value), 1);
                strparam += fnconcat("Against", OleDbTypeInteger, cmbAgainst.value, 1)
                

                if (document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_id").value == "0")
                    strparam += fnconcat("SalesProcessExecutiveID", OleDbTypeInteger, "", 0);
                else
                    strparam += fnconcat("SalesProcessExecutiveID", OleDbTypeInteger, document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_id").value, 1);


                strparam += fnconcat("isCollectionPlanned", OleDbTypeTinyInt, hidChkPlan.value, 1);
                strparam += fnconcat("CollectionInchargeID", OleDbTypeInteger, hidCollectionInchargeID.value, 1);
                strparam += fnconcat("FUPdate", OleDbTypeDBDate, txtFUPdate.value, 1);
                strparam += fnconcat("PaymentTermID", OleDbTypeInteger, cboPaymentTerms.value, 1);
                strparam += fnconcat("IdeatecInchargeID", OleDbTypeTinyInt, txtIdeatechInID.value, 1);

                     //<<<---------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION-----------
                if (chkisGST.checked == true) {
                    strparam += fnconcat("isGST", OleDbTypeInteger, 1, 1);
                }
                else {
                    strparam += fnconcat("isGST", OleDbTypeInteger, 0, 1);
                }
                strparam += fnconcat("GSTBillType", OleDbTypeInteger, cboGSTBillType.value, 1);
                if (chkisGST.checked == true) {
                    strparam += fnconcat("TotalTaxAmount", OleDbTypeCurrency, "TotalTaxAmount", 1);
                }
                else {
                    strparam += fnconcat("TotalTaxAmount", OleDbTypeCurrency, "0", 1);
                }
                strparam += fnconcat("TotalOtherAmount", OleDbTypeCurrency, "tototheramt", 1);
                strparam += fnconcat("GrandTotalAmount", OleDbTypeCurrency, "totgrandamt", 0);
                     //---------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION----------->>>>
                var hid_ModID = document.getElementById(pageCtrlBaseStr + "hid_ModID");

                return strparam + "^" + hid_ModID.value + "^" + hidSessionId.value;

                break;
            }
            else {
                alert("Update the Grid Details");
                return "";
            }

        case "update":
            if (updateChecking() == true && OCGridChecking() == true)
                {
                    ModeFlag=true;
                    var intShortClose=0;
                   
                   if(trimAll(hid_StatusComplete.value)=="1")
                    intShortClose=1;
                    
                    if(chk_ShortClose!=null)
                        {
                          if(chk_ShortClose.checked==true)
                          {
                          intShortClose=2;
                          }
                        }
                        
                    strparam = fnconcat("SaleOrderID" , OleDbTypeBigInt  ,hid_so.value,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("PYear" , OleDbTypeInteger , hid_pyear.value,1);
                    strparam += fnconcat("PDate" , OleDbTypeDBDate  , txt_Date.value,1);
                    strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                    strparam += fnconcat("CustomerID" , OleDbTypeInteger , txt_CustomerID.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                    strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                    strparam += fnconcat("DueDate" , OleDbTypeDBDate  , txt_DueDate.value,1);
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                    //strparam += fnconcat("Completed" , OleDbTypeBoolean  ,chk_Completed.checked,1);
                    strparam += fnconcat("Completed" , OleDbTypeTinyInt  ,intShortClose,1);
                    
                    if(hidOptSOApproval.value == "AUTO APPROVAL")
                    {
                        strparam +=fnconcat("IsApproved",  OleDbTypeBoolean, "true", 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txt_Date.value, 1);
                        strparam +=fnconcat("ApprovedBy", OleDbTypeInteger, hidEmpID.value, 1);
                    }
                    else
                    {
                        strparam +=fnconcat("IsApproved",  OleDbTypeBoolean, chkIsApproved.checked, 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txtApprovaldate.value, 1);
                        strparam +=fnconcat("ApprovedBy", OleDbTypeInteger, txtApprovedUserID.value, 1);
                    
                    }
                     if(chk_Cancelled.checked==true)
                     strparam += fnconcat("Cancelled" , OleDbTypeTinyInt  ,1,1);
                     else
                     strparam += fnconcat("Cancelled" , OleDbTypeTinyInt  ,0,1);
                    //strparam += fnconcat("Cancel" , OleDbTypeBoolean  ,chk_Cancel.checked,1);
                    //strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 1);
                    strparam += fnconcat("Type" , OleDbTypeInteger  ,1,1);
                    strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                    strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 1)
                    if(document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").value=="0")
                    strparam += fnconcat("SalesExecutiveID" , OleDbTypeInteger  ,"",1);
                    else
                    strparam += fnconcat("SalesExecutiveID" , OleDbTypeInteger  ,document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").value,1);
                strparam += fnconcat("DeliveryAddress", OleDbTypeVarChar, fnNewLineChar(txtDeliveryAddress.value), 1);
                strparam += fnconcat("Against", OleDbTypeInteger, cmbAgainst.value, 1)


                if (document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_id").value == "0")
                    strparam += fnconcat("SalesProcessExecutiveID", OleDbTypeInteger, "", 0);
                else
                    strparam += fnconcat("SalesProcessExecutiveID", OleDbTypeInteger, document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_id").value, 1);

                strparam += fnconcat("isCollectionPlanned", OleDbTypeTinyInt, hidChkPlan.value, 1);
                strparam += fnconcat("CollectionInchargeID", OleDbTypeInteger, hidCollectionInchargeID.value, 1);
                strparam += fnconcat("FUPdate", OleDbTypeDBDate, txtFUPdate.value, 1);
                strparam += fnconcat("PaymentTermID", OleDbTypeInteger, cboPaymentTerms.value, 1);
                strparam += fnconcat("IdeatecInchargeID", OleDbTypeTinyInt, txtIdeatechInID.value, 1);


                     //<<<---------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION-----------
                if (chkisGST.checked == true) {
                    strparam += fnconcat("isGST", OleDbTypeInteger, 1, 1);
                }
                else {
                    strparam += fnconcat("isGST", OleDbTypeInteger, 0, 1);
                }
                strparam += fnconcat("GSTBillType", OleDbTypeInteger, cboGSTBillType.value, 1);
                if (chkisGST.checked == true) {
                    strparam += fnconcat("TotalTaxAmount", OleDbTypeCurrency, "TotalTaxAmount", 1);
                }
                else {
                    strparam += fnconcat("TotalTaxAmount", OleDbTypeCurrency, "0", 1);
                }
                strparam += fnconcat("TotalOtherAmount", OleDbTypeCurrency, "tototheramt", 1);
                strparam += fnconcat("GrandTotalAmount", OleDbTypeCurrency, "totgrandamt", 0);
                     //---------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION----------->>>>

                var hid_ModID = document.getElementById(pageCtrlBaseStr + "hid_ModID");

                return strparam + "^" + txt_SONumber.value + "^" + hid_ModID.value + "^" + hidSessionId.value;

                break;
            }
            else {
                alert("Update the Grid Details");
                return "";
            }   

                case "delete":
                    ModeFlag=true;
                    strparam = fnconcat("SalesOrderID" , OleDbTypeBigInt  ,hid_so.value,0);
                    return strparam + "^" + txt_SONumber.value + "^" + hidSessionId.value;
                    break;

                case "clear":
                    return hidSessionId.value;
                    break;
            case "Search":
                    return "../Search/Search2005.aspx?tgnm=sr_SalesOrder"; 
                break;
                
                case "Report":
                    window.open("../Reports/RP_SalesOrderReg.aspx");
                break;
                
                case "print":
                    hid_so = document.getElementById(pageCtrlBaseStr + "hidso");
                    var isgst = "";
                    if (chkisGST.checked == true)
                        isgst = 1;
                    else
                        isgst = 0;
                    window.open("../Reports/RP_SalesOrder.aspx?SaleOrderID=" + hid_so.value + "&PrintFlag=1&isGST=" + isgst);
                break;
            }


        }
            
            
        function fnGeneral()
        {

        }
        
        function fnInsert(strresult)
        { 
            var lblMsg=document.getElementById("lblmsg");
            var divaadd=document.getElementById("divadd");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                      lblAlertMsg.innerHTML = "";

             var result = strresult.split("^");

            if(result[0]==-1 ||  result[0]==-100)
            {
                divadd.style.display = "table-cell";
                if(result[0]!="-1")
                fnDisErr("Sales Order:"+result[0], 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Sales Order",result[0], "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result[0].indexOf(":")!="-1")
                {
                    var sonoid= result[0].split(":");
                    txt_SONumber=document.getElementById(pageCtrlBaseStr+"txtSONO");   
                    if(fnIsValidNumber(sonoid[1])==true)
                    {
                        txt_SONumber.value = sonoid[1];
                        hid_so=document.getElementById(pageCtrlBaseStr+"hidso");
                        hid_so.value =  sonoid[0];
                        lblMsg.innerHTML ="<b>New  Sales Order :"+ sonoid[1]+ " </b>  Successfully Saved."
                        fnclear();
                        fnAddctrlSetting();
                        //fnBtnManageImg();
                        btnPrintNew.style.display = "table-cell";
                    }
                    else
                    {
                        divadd.style.display = "table-cell";
                        lblMsg.innerText=result[0];
                    }
                }
                else
                {
                    divadd.style.display = "table-cell";
                    lblMsg.innerText=result[0];
                }
            }

            if (result.length == 2) {
                var lblEmailmsg = document.getElementById(pageCtrlBaseStr + "lblEmailmsg");
                if (result[1] == 1)
                    lblEmailmsg.innerText = "EMail sent Successfully";
                else if (result[1] == 2)
                    lblEmailmsg.innerText = "Executive does not have an EMail Address.\n Enter EMail Address in Executive Master"
                else if (result[1] == 3)
                    lblEmailmsg.innerText = "Process Executive does not have an EMail Address.\n Enter EMail Address in Executive Master"
                else if (result[1] == 4)
                    lblEmailmsg.innerText = "Executive,Process Executive  does not have an EMail Address.\n Enter EMail Address in Executive Master"
                else if (result[1] == 5)
                    lblEmailmsg.innerText = "Problem in sending email,Please check E-mail address Executive,Process Executive ";

            }

        }

        function fnUpdate(strresult)
        {
            
            lblMsg=document.getElementById("lblmsg");
            var divamod=document.getElementById("divmod");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                      lblAlertMsg.innerHTML = "";
                  
                  var result = strresult.split("^");

            if(result[0]== -1  ||  result[0]==-100)
            {
                divamod.style.display = "table-cell";
                fnDisErr("Sales Order", result[0], "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if (fnIsValidNumber(result[0]) == true)
                {
                    if (result[0] > "1") {
                        fnDisErr("Sales Order", result[0], "Updation", "Updated", lblMsg);
                        fnctrlSetting();
                        btnPrintNew.style.display = "table-cell";
                        HidUpv.value = 1;
                    }
                    else {
                        divamod.style.display = "table-cell";
                        lblMsg.innerText = result[0];
                    }
                }
                
                else
                {
                    divamod.style.display = "table-cell";
                    lblMsg.innerText=result[0];
                }
            }

            if (result.length == 2) {
                var lblEmailmsg = document.getElementById(pageCtrlBaseStr + "lblEmailmsg");
                if (result[1] == 1)
                    lblEmailmsg.innerText = "EMail sent Successfully";
                else if (result[1] == 2)
                    lblEmailmsg.innerText = "Executive does not have an EMail Address.\n Enter EMail Address in Executive Master"
                else if (result[1] == 3)
                    lblEmailmsg.innerText = "Process Executive does not have an EMail Address.\n Enter EMail Address in Executive Master"
                else if (result[1] == 4)
                    lblEmailmsg.innerText = "Executive,Process Executive  does not have an EMail Address.\n Enter EMail Address in Executive Master"
                else if (result[1] == 5)
                    lblEmailmsg.innerText = "Problem in sending email,Please check E-mail address Executive,Process Executive ";
            }
        }

        function fnDelete(result)
        {
            
            lblMsg=document.getElementById("lblmsg");
            fnDelDisErr("Sales Order", result, "Deletion", "Deleted", lblMsg);
        }

        function fnclear() {
            
            fnElements();
            fnGetGridElements();
              BtnManageimg.style.display="none";
              var ImgBtnItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImgBtnItem");
              var BtnPdfItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_BtnPdfItem");
                if(ImgBtnItem != null)
                    ImgBtnItem.style.display = "none";

                if (BtnPdfItem != null)
                    BtnPdfItem.style.display = "none";

                if (DivIMG != null)
                    DivIMG.style.display = "none";
                if (HidUpv.value = 1) {

                    if (DivIMG != null)
                        DivIMG.style.display = "none";
                    if (DivPDF != null)
                        DivPDF.style.display = "none";
                }
                var btnPrintNew =   document.getElementById("IdeatecTransaction_ContentPlaceHolder1_btnPrintNew");
                if (btnPrintNew != null)
                    btnPrintNew.style.display = "none";
               if (DivPDF != null)
                    DivPDF.style.display = "none";
               

            if  (ModeFlag==false)
            {
                txt_SONumber.value="";
                txt_Date.value=hid_Date.value;
                txt_Reference.value="";
                txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                txt_Customer.value="";
                txt_Customer_ID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                txt_Customer_ID.value="";
                txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                txt_CustomerID.value="";
                txt_DueDate.value="";
                txt_Remarks.value="";
                txt_Customer.disabled=false;
                txt_CustomerID.disabled=false;
                txt_Customer_ID.disabled=false;
                btnSearch.style.display = "table-cell";
                btnnew.style.display = "table-cell";
                btnnew.value = "New";
                //divcomcan.style.display="none";
                fnclearCtrl(1);
                
                chkIsApproved.checked = false;
                chkIsApproved.disabled = false;
                txtApprovedUser.value = ""; 
                txtApprovedUserID.value="";
                lblStatus.innerText="";
                txtApprovaldate.value = hid_Date.value;
                ResetAppControls();
                
                hid_StatusComplete.value="0";
                chk_ShortClose.checked=false;
                chk_Cancelled.checked=false;
                
                divShortClose.style.display="none";
                divCancelled.style.display="none";
                
                txtAddress.value ="";
                hidGSTApplicable.value = "0";

                cboPaymentTerms.value = "-1";
                txtFUPdate.value = "";

                txtIdeatechInID.value = "";
                txtIdeatechIn.value = "";

                cmbAgainst.value = "1";
                if (hidAgainstFlag.value == "1")
                    cmbAgainst.disabled = false;
                else
                    cmbAgainst.disabled = true;
                    
                document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_lstitems").disabled=false;
                document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").disabled=false;
                document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch").disabled=false;
                document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").value="";
                document.getElementById(pageCtrlBaseStr + "usrctrlExecutive_txtsearch").value = "";


                btnSearchExe.disabled=false;
                btnExeNew.disabled=false;
                btnExeNew.value="New";
                txtDeliveryAddress.disabled=false;
                txtDeliveryAddress.value="";

                btnConsolidate.disabled = false;

                document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_lstitems").disabled = false;
                document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_id").disabled = false;
                document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_txtsearch").disabled = false;
                document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_id").value = "";
                document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_txtsearch").value = "";

                var lblEmailmsg = document.getElementById(pageCtrlBaseStr + "lblEmailmsg");
                lblEmailmsg.innerText = "";

                hid_so.value = "0";
                cboGSTBillType.value = "-1";

                postBackHiddenField(pageCtrlBaseStr+"hid_SessClear");
               
//                ModeFlag=true;
//                window.location.href="../General/GN_CustomerSearch.aspx?pathflag=1";  
            }
            
            
            var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
            if(GridBtnAdd!=null)
                GridBtnAdd.style.display="none";
                
            var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
            if(GridBtnUpdate!=null)
                GridBtnUpdate.style.display="none";
                
            var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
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

            var GridOtherBtnAdd = document.getElementById(pageCtrlStroc + "GridView_btnAdd");
            if (GridOtherBtnAdd != null)
                GridOtherBtnAdd.style.display = "none";

            var GridOtherBtnUpdate = document.getElementById(pageCtrlStroc + "GridView_btnUpdate");
            if (GridOtherBtnUpdate != null)
                GridOtherBtnUpdate.style.display = "none";

            var GridOtherBtnClear = document.getElementById(pageCtrlStroc + "btnClear");
            if (GridBtnClear != null)
                GridOtherBtnClear.style.display = "none";

            if (gvoc != null) {
                for (i = 0; i < gvoc.rows.length; i++) {
                    gvoc.rows[i].cells[gvoc.rows[i].cells.length - 1].style.display = "none";
                    gvoc.rows[i].cells[gvoc.rows[i].cells.length - 2].style.display = "none";
                }
                gvoc.disabled = true;
            }

            if  (ModeFlag==true)
            {
                btnSearch.style.display="none";
                btnnew.style.display="none";
                if (btn_Item!=null)
                btn_Item.style.display="none";
                txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                txt_Customer_ID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                txt_Customer.disabled=true;
                txt_CustomerID.disabled=true;
                txt_Customer_ID.disabled = true;
                hid_customerid.value = "";
                document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_lstitems").disabled=true;
                document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").disabled=true;
                document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch").disabled=true;
                txtDeliveryAddress.disabled=true;
                btnSearchExe.disabled=true;
                btnExeNew.disabled = true;
                cmbAgainst.disabled = true;
                btnCollectionPlan.disabled = true;
                btnConsolidate.disabled = true;
                
            }
            fnusctrl_Clear();
        }

        function fnFormatGrid()
        {
            
            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
            var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
            var hidGridFormatCI = document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatCI");
            var hid_consMaxUomScale = document.getElementById(masterctrl + "_" + contentholder + "_" + "SIXTHLEVEL_hidMaxUomScale");
            var hidGridFormatOC = document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatOC");

            if(trimAll(hid_GridFormat.value)!="")
            {
                var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
            }

            if (trimAll(hidGridFormatOC.value) != "") {
                var strData = hidGridFormatOC.value;
                fnFormatIdeaGrid(pageCtrlStroc + "GV_IdeaGrid", strData, 2);
            }

            if (trimAll(hidGridFormatCI.value) != "") {
                var strData = hidGridFormatCI.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(gridconsolidate + "GV_IdeaGrid", strData, hid_consMaxUomScale.value);
            }

             var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
            
            fncolorgrid();
            ctrlColor();
            fnload(1);
        }


        //Nathan - 9-Aug-2008
        function fnCustomerSearch(flag)
        {
            if(flag==1)
                window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
            if(flag==2)
            {
//                window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value );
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
            var strCustomerid= result.split(":");
            hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
            hid_customerid.value=strCustomerid[0];
            txt_Customer.value=strCustomerid[1];
            fncustomerselected();
        }

        function fncustomerselected()
        {
            
           fnElements();
            if (gv_ID!=null)
            {  
                if (gv_ID.rows.length > 1)
                {
                    //postBackHiddenField(pageCtrlBaseStr+'hid_SessClear');
                    hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                }   
                else
                {
                    hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                }
            }
            hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
            
            strparam = fnconcat("CustomerID" , OleDbTypeInteger  ,hid_customerid.value,0);
            fnCallWS("SalesOrderService",strparam,"GetCustomerAddress","fnCustomerAddress")
 
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="0")
                btnnew.value = "New";
            else
                btnnew.value = "View"
            
            if (gv_ID != null) {
                if (gv_ID.rows.length > 1) {
                    var r;
                    if (cmbAgainst.value != "1") {
                        r = true; //confirm("Data Entered will be cleared. Do you want to continue?")
                    }

                    if (r == true) {
                        hid_customerid.value = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id").value;
                        postBackHiddenField(pageCtrlBaseStr + 'customerselected');
                    }
                }
                else {
                    hid_customerid.value = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id").value;
                }
            }
            else {
                hid_customerid.value = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id").value;
            }

            fnclearCtrl(1);

        }
   
    
function ResetAppControls()
{
    fnElements();

    if(chkIsApproved.checked == true)
    {
       txtApprovedUser.disabled=false;  
       txtApprovaldate.value = hid_Date.value;
       btnAppDate.disabled = false;
       txtApprovedUserListItem.disabled = false;
       
       txtApprovedUser.value =   hidEmpName.value;
       txtApprovedUserID.value = hidEmpID.value;
    }
    else
    {
       txtApprovedUser.disabled=true;
       btnAppDate.disabled = true;
       txtApprovedUser.value = "";
       txtApprovedUserID.value = "";
       txtApprovaldate.value = "";
       txtApprovedUserListItem.disabled = true;
    }
}

function EnableAppCtrls(intEnable)
{
    fnElements();

    if(intEnable==1)
    {
       txtApprovedUser.disabled=false;  
       btnAppDate.disabled = false;
       txtApprovedUserListItem.disabled = false;
       chkIsApproved.disabled=false;
    }
    else if(intEnable==2)
    {
       chkIsApproved.disabled=true;
       txtApprovedUser.disabled=true;
       btnAppDate.disabled = true;
       txtApprovedUserListItem.disabled = true;
    }
    else
    {
       txtApprovedUser.disabled=true;
       btnAppDate.disabled = true;
       txtApprovedUserListItem.disabled = true;
    }
}

function VisibleAppCtrl(intVisible)
{
     fnElements();

    if(intVisible==0)
    {
        chkIsApproved.style.visibility = "hidden";
        txtApprovedUser.style.visibility = "hidden";
        btnAppDate.style.visibility = "hidden";
        txtApprovaldate.style.visibility = "hidden";
        lblApprovedDate.style.visibility = "hidden";
        lblApprovedBy.style.visibility = "hidden";
        lblIsApproved.style.visibility = "hidden";
    }
    else
    {
        chkIsApproved.style.visibility = "";
        txtApprovedUser.style.visibility = "";
        btnAppDate.style.visibility = "";
        txtApprovaldate.style.visibility = "";
        lblApprovedDate.style.visibility = "";
        lblApprovedBy.style.visibility = "";
        lblIsApproved.style.visibility = "";
    }
}

    
function fnApprovedUserSelected()
{
    fnElements();
    hidApprovedUser.value = txtApprovedUser.value;
    hidApprovedUserID.value = txtApprovedUserID.value;
}

function fnCustomerAddress(result)
{
   
            var res = result;
            var det = res.split("^");
            var txtAddress=document.getElementById(pageCtrlBaseStr+"txtAddress");
//            hidCustomerGST.value = det[5];
            if (det[5] == 1 && (det[4] > 0))
            {
            if (det.length !=0)
            {
                txtAddress.value= det[0] + "\n" + det[1] +"\n" + det[2] +" - " + det[3];
                hidCustomerStateID.value = det[4];
                if (det[8] == 0)
                    cboGSTBillType.value = "-1";
                else
                    cboGSTBillType.value = det[8];
            }
            }
            else{
                var strerrmsg="";
                if (fnCompareDt(txt_Date.value, hidGSTApplicable.value) != 2) {
                    if (det[8] == "1") {
                        if (det[5] == "0") {
                            strerrmsg = "Customer GST should be Exempted or Must GST No\n";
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
                            if (det[8] == 0)
                                cboGSTBillType.value = "-1";
                            else
                                cboGSTBillType.value = det[8];
                        }
                    }
                }
                else {
                    if (det.length != 0) {
                        txtAddress.value = det[0] + "\n" + det[1] + "\n" + det[2] + " - " + det[3];
                        hidCustomerStateID.value = det[4];
                        if (det[8] == 0)
                            cboGSTBillType.value = "-1";
                        else
                            cboGSTBillType.value = det[8];
                    }
                }
                  
            }

            if (det.length != 0) {
                if (det[6] == 0) {
                    document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_id").value = "";
                    document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_txtsearch").value = "";
                }
                else {
                    document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_id").value = det[6];
                    document.getElementById(pageCtrlBaseStr + "usrctrlIdeatecIncharge_txtsearch").value = det[7];
                }
            }
            postBackHiddenField(pageCtrlBaseStr + 'HidCustomerChange');

            
        }
        
   function fnCustomerValidate()
        {
            var btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");          
            
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="0")
            btnNew.value="New";
            else
            btnNew.value="View"
        }    
        
    function fnExecutiveselected()
       {
       fnElements();
    var strExecutive =document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch").value;
    var strSplit=strExecutive.split(",")
    var ExecutiveName= strSplit[0];
    document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch").value=ExecutiveName;
     if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").value)=="0")
       btnExeNew.value="New";
    else
       btnExeNew.value="View"
   }   
   
   function fnExecutiveValidate()
    {
       fnElements();

        if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id").value)=="0")
            btnExeNew.value="New";
        else
            btnExeNew.value="View"
    }    
    
    function fnopenexecutive()              
{
fnElements();
  if (usrctrlExecutiveID.value > 0)
          window.open("../Masters/Executive.aspx?popup=1&id=" + usrctrlExecutiveID.value);
      else
         window.open("../Masters/Executive.aspx?popup=1&name=" + usrctrlExecutive.value);   
}  

function fnExecutiveAssign(result)
{
    var strid= result.split(":");
    var ExecutiveSearch=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id");
    var ExecutiveSearch_txt=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch");
    ExecutiveSearch.value=strid[0];
    ExecutiveSearch_txt.value=strid[1];
//    window.focus();
//    ExecutiveSearch_txt.focus();
    fnExecutiveselected();
}

 function fnExecutivePopup()
        {
            window.open("../General/GN_ExecutivePopup.aspx?pathflag=1"); 
        }      
        
        function fnManageImage(){   
             
        var hid_id=document.getElementById(pageCtrlBaseStr+"hidso");
        var hid_ModID = document.getElementById(pageCtrlBaseStr+"hid_ModID");
        var txtSONO=document.getElementById(pageCtrlBaseStr+"txtSONO");
        var txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
        var txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
        if (hid_id.value>0){  
            window.open("../Masters/ImageUploadManager.aspx?TransModID=Sales Order^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txtSONO.value + " &TransDesp=Customer Name^" + txt_Customer.value + "&GUID=" + hidSessionId.value);
           
            return false;
        }
        else{  
            alert("Permissions not granted for Manage image"); 
            return false;
        }
    }    
    
    function fnBtnManageImg(){
            var hid_id=document.getElementById(pageCtrlBaseStr+"hidso");
            var BtnManageimg = document.getElementById(pageCtrlBaseStr+"BtnManageimg");
            if (hid_id.value>0)
                BtnManageimg.style.display = "table-cell";
            else
                BtnManageimg.style.display="none";
        }   
        
       
        function fnEnlargeView() {

            var ImgBtnItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImgBtnItem");
            var hid_PImgURL = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_PImgURL");
            var hid_Imght = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_Imght");
            var hid_ImgWidth = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_ImgWidth");


            var ht = parseInt(hid_Imght.value) + 20;
            var wid = parseInt(hid_ImgWidth.value) + 20;

            window.open("../Masters/ImageEnlarger.aspx?&PImgURL=" + hid_PImgURL.value, '_blank', 'noopener, noreferrer');

        }

        function fnEnlargeSave() {
            
            var ImgBtnItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImgBtnItem");
            var hid_PImgURL = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_PImgURL");
            var hid_Imght = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_Imght");
            var hid_ImgWidth = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_ImgWidth");


            var ht = parseInt(hid_Imght.value) + 20;
            var wid = parseInt(hid_ImgWidth.value) + 20;

            window.open("../FA/IMAGEDownloader.aspx?&PImgURL=" + hid_PImgURL.value, '_blank', 'noopener, noreferrer');

        }

        function fnImageAssign()
        {
        postBackHiddenField(pageCtrlBaseStr+'hidImage');
        }

        function fnpdfview() {
            window.open("SOPDFViewer.aspx?Guid=" + hidSessionId.value + "&ImgID=0" + "&Form=1" + "&Rowwindex=0");
        }

        function fnpdfdownload() {
            window.open("SOPDFDownload.aspx?GUID=" + hidSessionId.value + "&ImgID=0" + "&Form=1" + "&Rowwindex=0");
        }
    function AgainstTypeChange() {
        // fnaggrid();
        postBackHiddenField(pageCtrlBaseStr + "hidAgainstChange");
    }

    function fnProcessExecutiveselected() {
        fnElements();
        var strProcessExecutive = document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_txtsearch").value;
        var strSplit = strProcessExecutive.split(",")
        var ProcessExecutiveName = strSplit[0];
        document.getElementById(pageCtrlBaseStr + "usrctrlProcessExecutive_txtsearch").value = ProcessExecutiveName;
    }

    function fnProcessExecutiveValidate() {
        fnElements();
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
            pnlCollectionPlan.style.display = "table-cell";
            $(".fullscreenfade").fadeTo(200, 1);
        postBackHiddenField(pageCtrlBaseStr + "hidPostBack");
       
        
        return true;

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
            hidChkPlan.value = 1;

            return false;
        }
        else {

            if (rbtNoPlan.checked == true) {
                PnlGrid.style.display = "none";
                PnlCollectionIncharge.style.display = "none";
                pnlGrandTotamt.style.display = "none";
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
                        hidChkPlan.value = 1;
                    }
                }
                else {
                    hidCollectionIncharge.value = "";
                    hidCollectionInchargeID.value = "";
                    usrctrlCollectionIncharge.value = "";
                    usrctrlCollectionInchargeID.value = "";
                }

            }
            else {
                PnlGrid.style.display = "table-cell";
                PnlCollectionIncharge.style.display = "table-cell";
                pnlGrandTotamt.style.display = "table-cell";
                hidChkPlan.value = 1;
            }
        }
    }


    function ontextchangedtype(s) {
        var hidcboType = document.getElementById(pageCtrlBaseStr + "hidcboType");
        var hidcboTypeID = document.getElementById(pageCtrlBaseStr + "hidcboTypeID");
        hidcboTypeID.value = s.lastSuccessValue;
        hidcboType.value = s.lastSuccessText;
    }

    function onPerchangedtype(s) {
        
        var strerrmsg = "";
        var Percent;

        if (txtcollectionPer.GetText() == "") {
            txtcollectionPer.SetText("0")
        }

        if (txtAmount.GetText() == "") {
            txtAmount.SetText("0")
        }

        Amount = (hidGrandTotalAmount.value * (parseFloat(txtcollectionPer.GetText()) / parseFloat(100)));
        //Amount = Math.round(Amount);
        Amount = Amount.toFixed(2);
        Amount = parseFloat(Amount);

        if (Amount != "0") {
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


    function ontextchangedcollectionplancovering(s) {
        fnElements();
        hidCollectionPlanCoveringID.value = s.lastSuccessValue;
        hidCollectionPlanCovering.value = s.lastSuccessText;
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
        
        if (trimAll(hidCollectionInchargeID.value) == "")
            strerrmsg += "Collection Incharge \n";

        if (cboCollectionPlan.GetText() == "") {
            strerrmsg += "Collection Plan \n";
        }

        if (cbotype.GetText() == "") {
            strerrmsg += "Type \n";
        }

        if (hidCollectionPlanCoveringID.value == "")
        {
            strerrmsg += "Collection Plan Covering \n";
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

    
        if (strerrmsg != "") {
            alert("Enter Valid Data for.\n" + strerrmsg);
            e.processOnServer = false;
        }
        else {

            gv_collection.UpdateEdit();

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
        hidCollectionIncharge.value = usrctrlCollectionIncharge.value;
        hidCollectionInchargeID.value = usrctrlCollectionInchargeID.value;
    }

    function fnCollectionClose() {
        fnElements();
        var strerrmsg = "";

        

        if (hidChkPlan.value == 1 && gv_collection.pageRowCount == 0) {
            hidChkPlan.value = "0"
            rbtNoPlan.checked = true;
            hidCollectionIncharge.value = "";
            hidCollectionInchargeID.value = "";
            usrctrlCollectionIncharge.value = "";
            usrctrlCollectionInchargeID.value = "";
       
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

                
        if (strerrmsg != "") {
            alert("Enter Valid Data for.\n" + strerrmsg);
            return false;
        }
        else
            postBackHiddenField(pageCtrlBaseStr + "hidColseGrid");
        $(".fullscreenfade").fadeOut(200);
        return true;
        
    }

    function fnEmailStates(sflag) {
        var lblEmailmsg = document.getElementById(pageCtrlBaseStr + "lblEmailmsg");
        if (sflag == 1)
            lblEmailmsg.innerText = "EMail sent Successfully";
        else if (sflag == 3)
            lblEmailmsg.innerText = "Problem in sending email";
        else
            lblEmailmsg.innerText = " Executive does not have an EMail Address.\n Enter EMail Address in Executive Master"
    }
  function fnPrintNew() {
    fnElements();
    hid_so=document.getElementById(pageCtrlBaseStr+"hidso");
    window.open("../Reports/RP_SalesOrder.aspx?SaleOrderID=" + hid_so.value + "&PrintFlag=2");
  }

  function fnconsodrpdwnchange() {
      fnElements();
      postBackHiddenField(pageCtrlBaseStr + "hidconsodrpdwnchange");
  }

  function OCGridChecking() {
      
      var Gridctrlstrloc = masterctrl + "_" + contentholder + "_" + "FIFTHLEVEL" + "_" + "SECONDLEVEL_" + "GV_IdeaGrid_ctl01_";

      var ddoc = document.getElementById(Gridctrlstrloc + "dd_OtherCharges");
      var ddocid = document.getElementById(Gridctrlstrloc + "txt_OtherCharges");

      var gvOC = document.getElementById(masterctrl + "_" + contentholder + "_" + "FIFTHLEVEL" + "_" + "SECONDLEVEL" + "_" + "GV_IdeaGrid");

      fnAssignValOC();

      if (ddoc != null && ddocid != null) {

          var OtherChgID = new Array();
          var strSplit = ddoc.value;
          OtherChgID = strSplit.split("/");

          //if (OtherChgID[1] > 0)
          if (ddoc.value != "-1") {
              return false;
          }
          else
              return true;
      }
      else {
          return true;
      }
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