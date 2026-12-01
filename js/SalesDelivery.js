// JScript File
  var strService="SalseDeliveryService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;

var txt_DCNO;
var txt_Date;
var txt_Reference;
var cbo_StockPoint;
var txt_Customer;
var txt_Remarks;
var chk_Completed;
var chk_Cancel;
var hid_year;
var hid_id;
var gv_ID;
var hid_cid;
var hid_date;
var cbo_Against;
var hidqtyoverridable;
var ddSOItem;
var btn_SOPO;
var btn_Item;
var hid_StockPoint;
var txt_CustomerID;
var ModeF="";
var btnSearch;
var btnNew;
var hid_Discountreq;
var ddSOItemid;
var HidSoQty;
var HidSoPack;
var HidSoScale;
var HidItemID;
var HidSODetailID;
var HidSNoSessionAdd;
var HidSNoType;
var HidSerialType;
var lbl_DateValidation;
var hidIsSuperVisor;
var hidDateStatus;
var HidPartNumber;
var txt_NoofPacks;
var cboIncharge;
var usrctrlNameExec;
var usrctrlNameExecID;
var txtAddress;
var txtPurpose;
var Preparedby;
var PreparedbyID;

    function fnservice()
           {    
                return strService;
           }
            function fnElements()
                {    
                hidqtyoverridable=document.getElementById(pageCtrlBaseStr+"hidqtyoverridable");
                txt_DCNO=document.getElementById(pageCtrlBaseStr+"txtDCNO");
                txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
                txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
                cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
                txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
                chk_Completed=document.getElementById(pageCtrlBaseStr+"chkCompleted");
                chk_Cancel=document.getElementById(pageCtrlBaseStr+"chkCancel");
                hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
                hid_id=document.getElementById(pageCtrlBaseStr+"hidid");
                hid_cid=document.getElementById(pageCtrlBaseStr+"hidcid");
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                hid_Date=document.getElementById(pageCtrlBaseStr+"hiddate");
                cbo_Against=document.getElementById(pageCtrlBaseStr+"cboAgainst");
                ddSOItem=document.getElementById(ctrlstrgrid+"dd_SOItem_SODetailId_txtsearch");
                ddSOItemid=document.getElementById(ctrlstrgrid+"dd_SOItem_SODetailId_id");
                btn_SOPO=document.getElementById(ctrlstrgrid+"btn_SOID");
                btn_Item=document.getElementById(ctrlstrgrid+"btn_PNO");
                hid_StockPoint=document.getElementById(pageCtrlBaseStr+"hidStockPoint");
                btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
                btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
                hid_Discountreq=document.getElementById(pageCtrlBaseStr+"hidDiscountreq");
                HidSoQty=document.getElementById(pageCtrlBaseStr+"HidSoQty");
                HidSoPack=document.getElementById(pageCtrlBaseStr+"HidSoPack");
                HidSoScale=document.getElementById(pageCtrlBaseStr+"HidSoScale");
                HidItemID=document.getElementById(pageCtrlBaseStr+"HidItemID");
                HidPartNumber=document.getElementById(pageCtrlBaseStr+"HidPartNumber");
                HidSODetailID=document.getElementById(pageCtrlBaseStr+"HidSODetailID");
                HidSNoSessionAdd=document.getElementById(pageCtrlBaseStr+"HidSNoSessionAdd");
                HidSNoType=document.getElementById(pageCtrlBaseStr+"HidSNoType");
                HidSerialType=document.getElementById(pageCtrlBaseStr+"HidSerialType");
                lbl_DateValidation=document.getElementById(pageCtrlBaseStr+"lblDateValidation");
                hidDateStatus=document.getElementById(pageCtrlBaseStr+"hidDateStatus");
                hidIsSuperVisor=document.getElementById(pageCtrlBaseStr+"hidIsSuperVisor");
                txt_NoofPacks=document.getElementById(pageCtrlBaseStr+"TxtNoofBox");
                usrctrlNameExec =  document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_txtsearch");
                usrctrlNameExecID = document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id");
                cboIncharge=document.getElementById(pageCtrlBaseStr+"cboIncharge");
                txtNumber = document.getElementById(pageCtrlBaseStr + "txtNumber");
                txtEmail = document.getElementById(pageCtrlBaseStr + "txtEmail");
                btnPrintWithValue=document.getElementById(pageCtrlBaseStr+"btnPrintWithValue");
                txtAddress=document.getElementById(pageCtrlBaseStr+"txtAddress");
                txtPurpose=document.getElementById(pageCtrlBaseStr+"txtPurpose");
                Preparedby=document.getElementById(pageCtrlBaseStr+"usrctrlPreparedby_txtsearch");
                PreparedbyID = document.getElementById(pageCtrlBaseStr + "usrctrlPreparedby_id");

                hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
              }
 function fnCustomerAddress(result)
        {                           
            var res = result;
            var det = res.split("^");
            var txtAddress=document.getElementById(pageCtrlBaseStr+"txtAddress");
            if (det.length !=0)
            {
                txtAddress.value= det[0] + "\n" + det[1] + "\n" + det[2] + " - " + det[3] + "\n" + det[6] + "\n" + det[7];
                
            }
        }
              
 function fnPrintNew()
        {
            hid_id=document.getElementById(pageCtrlBaseStr+"hidid");
            window.open("../Reports/RP_SalesDeliveryWithQtyValue.aspx?DCSaleID="+hid_id.value);
            
        }
          
function fnNameExeSelected() {
                fnElements();
               usrctrlNameExecID = document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id");
                var strparam="";
                      
        strparam =fnconcat("MemberID",OleDbTypeInteger,usrctrlNameExecID.value,0);
        
        fnCallWS("SalseDeliveryService", strparam, "GetContactdtl", "retLastVNo") 
    }
  function retLastVNo(result)
{
   
    fnElements();

   
        var strEmailPH = result.split("$");
        txtEmail.innerText = strEmailPH[0];
        txtNumber.innerText = strEmailPH[1];
        strcount = strEmailPH[2];
        txtEmail.disabled =true;
        txtNumber.disabled = true;

}
  
  function fnValidateNameExe() {

                 
                var strerrmsg = "";
                fnElements();

                txt_Param = document.getElementById(pageCtrlBaseStr + "usrctrlNameExe_webfnparam");
                
                if (trimAll(usrctrlNameExecID.value) == "" || trimAll(usrctrlNameExecID.value) == "0") {
                  
                    txtEmail.value="";
                    txtNumber.value = "";
                  
                   }
                     if (trimAll(txt_CustomerID.value) == "") {

                         strerrmsg += "Customer Name \n";
                            txt_Customer.focus();
                     
                     }
                      
                
             if (strerrmsg != "") {
                    alert("Enter Valid Data for.\n" + strerrmsg);
                    return false;
                }
                else
                {
                    txt_Param.value =  "," + txt_CustomerID.value
                    return true;
                }
} 
 function fnCustomerSearch(flag)
        {
            if(flag==1)
                window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
            if(flag==2)
                {
                    if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="")
                    window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value); 
                    else
                    window.open("../Masters/Customer.aspx?id="+document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value+"&PopID="+1);
                }
        }
        
        function fncustomerAssign(result)
        {
            fnElements();
            var strCustomerid= result.split(":");
            hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            txt_CustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
            txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
            hid_customerid.value=strCustomerid[0];
            txt_Customer.value=strCustomerid[1];
            fncustomerselected();
            fnCustomerValidate();
        }
         function fnCustomerValidate()
        {
            var btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
            txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_webfnparam");
            txt_Param.value="";
            
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="0")
            btnNew.value="New";
            else
            btnNew.value="View"
        }
        
        function fncustomerselected()
        {
            
            fnElements();
            var strCustomer_Type;
            if (gv_ID!=null)
            {  
                if (gv_ID.rows.length > 1)
                {
                     postBackHiddenField(ctrlBasestr+"hid_SessionClear");
                    strCustomer_Type = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
//                    txt_CustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                }   
                else
                {
                    strCustomer_Type = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
//                    txt_CustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                }
            }
                      
            CustomerID =document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
            
            strparam = fnconcat("CustomerID" , OleDbTypeInteger  ,CustomerID,0);
            fnCallWS("SalseDeliveryService",strparam,"GetCustomerAddress","fnCustomerAddress")
            
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="0")
               btnNew.value="New";
            else
               btnNew.value="View"
               
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)!="")
                usrctrlNameExec.value = "";
                usrctrlNameExecID.value = "";
                txtNumber.value = "";
                txtEmail.value = "";

                fnclearCtrl(1);
//                postBackHiddenField(ctrlBasestr+"hid_SessionClear");
            
        }
         
        function fnExecutiveAssign(result)
        {
            var strid= result.split(":");
            var ExecutiveSearch=document.getElementById(ctrlBaseCtrlTab1+"ExecutiveSearch_id");
            var ExecutiveSearch_txt=document.getElementById(ctrlBaseCtrlTab1+"ExecutiveSearch_txtsearch");
            ExecutiveSearch.value=strid[0];
            ExecutiveSearch_txt.value=strid[1];
                                     
  
            fnExecutiveselected();
            fnExecutiveValidate();
        }
        
                function AgainsChange()
            {
                       postBackHiddenField(pageCtrlBaseStr+"Hid_against");
            }
            
            function fnaggrid()
                {
 
              fnElements();
              if(cbo_Against.value=="1")
                        {
             
//                         btn_Item.style.display="table-cell";
                            if(gv_ID!=null)
                                {
                            
                                    for(i=0;i<gv_ID.rows.length;i++)
                                        {
                                            gv_ID.rows[i].cells[1].style.display="none";
                                            gv_ID.rows[i].cells[2].style.display="none";
                                            gv_ID.rows[i].cells[3].style.display="none";
                                            gv_ID.rows[i].cells[4].style.display="none";
                                            gv_ID.rows[i].cells[5].style.display="table-cell";
                                            gv_ID.rows[i].cells[6].style.display="table-cell";
                                            ddSOItem.disabled=true;
                                        }
                                }
                        }
                    else
                        {
                    
//                         btn_Item.style.display="none";
                            if(gv_ID!=null)
                                {
                                    for(i=0;i<gv_ID.rows.length;i++)
                                        {

                                           gv_ID.rows[i].cells[1].style.display="table-cell";
                                           gv_ID.rows[i].cells[3].style.display="table-cell";
                                           gv_ID.rows[i].cells[6].style.display="table-cell";
                                           gv_ID.rows[i].cells[5].style.display="none";
                                           ddSOItem.disabled=false; 
                                        }
                                }
                        }


             }
             
          function fnvalidate()
       
           { 
              var strerrmsg="";
              lblMsg=document.getElementById("lblmsg");
              lblMsg.innerText ="";
                  if(fnRestrictSplChars()==false)
                  return false;
                 fnElements();
              
                    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                       if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                         strerrmsg+="Sales Delivery Date should be Less than or Equal to Current Date\n";
                         else
                    {
                    var strErrdt=fnChkFinDate(txt_Date.value,"Sales Delivery");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    } 
 
                   if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="0")
                        strerrmsg+="Customer \n";
                   
                                                                   
                    if(cbo_StockPoint.value=="-1") 
                        strerrmsg+="StockPoint \n";
                        
                    if(cbo_Against.value=="-1")
                        strerrmsg+="Against \n";
                   
                    usrctrlNameExecID = document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id");
                    if (trimAll(usrctrlNameExecID.value) == "0" || trimAll(usrctrlNameExecID.value) == "")
                        strerrmsg += "Kind Attention \n";
                        
                    if(cboIncharge.value=="-1") 
                        strerrmsg+="Incharge \n";
                    
                    if(trimAll(txt_Date.value)=="") 
                        strerrmsg+="Date \n";
                        
                    if(gv_ID.rows.length<=1 || gv_ID==null )
                       strerrmsg+="Item Details\n";
                       
                    if (trimAll(PreparedbyID.value) == "0" || trimAll(PreparedbyID.value) == "" || trimAll(Preparedby.value) == "")
                    strerrmsg+="Prepared By \n";
     
                   var tc= txt_Remarks.value.length
                   if(trimAll(txt_Remarks.value)!="")
                   
                   if(tc>1000) 
                        strerrmsg+="Remarks length with in 1000 Characters\n";
                   
                       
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
                 
                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                               if(updateChecking()==true)
                                {
                                ModeFlag=true;
                                ModeF=1;
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("SYear" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("SDate" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger , txt_CustomerID.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                                strparam += fnconcat("Against", OleDbTypeInteger, cbo_Against.value, 1);
                                strparam += fnconcat("NoofPacks", OleDbTypeVarChar,txt_NoofPacks.value, 1);
                                strparam += fnconcat("KindAttentionID", OleDbTypeVarChar, usrctrlNameExecID.value, 1);
                                strparam += fnconcat("Incharge_ExecutiveID", OleDbTypeInteger, cboIncharge.value, 1);
                                strparam += fnconcat("Purpose", OleDbTypeVarChar, txtPurpose.value, 1);
                                strparam += fnconcat("PreparedBy", OleDbTypeInteger, PreparedbyID.value, 1);
                                
//                                strparam += fnconcat("Completed" ,OleDbTypeBoolean ,chk_Completed.checked,1);
//                                strparam += fnconcat("Cancelled" ,OleDbTypeBoolean ,chk_Cancel.checked,1);
//                                strparam += fnconcat("CreatedExecutiveID" , OleDbTypeInteger  ,"EID",0);
//                                strparam +=fnconcat("UpdatedDt",OleDbTypeDBDate, "dbdt", 1)
//                                strparam +=fnconcat("UpdatedBy", OleDbTypeInteger,"EID", 0)
                                                                                                                                                                     
                                return strparam + "^" + hidqtyoverridable.value+"^"+hidSessionId.value;
                               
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
                                ModeF=1;
                                strparam = fnconcat("DCSaleID" , OleDbTypeBigInt  ,hid_id.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("SYear" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("SDate" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger , txt_CustomerID.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                                strparam += fnconcat("Against" , OleDbTypeInteger  ,cbo_Against.value,1);
                                strparam += fnconcat("NoofPacks", OleDbTypeVarChar, txt_NoofPacks.value ,1);
                                strparam += fnconcat("KindAttentionID", OleDbTypeVarChar, usrctrlNameExecID.value, 1);
                                strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cboIncharge.value,1);
                                
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                                strparam += fnconcat("Purpose", OleDbTypeVarChar, txtPurpose.value, 1);
                                strparam += fnconcat("PreparedBy", OleDbTypeInteger, PreparedbyID.value, 1);
                                
//                                strparam += fnconcat("Completed" ,OleDbTypeBoolean ,chk_Completed.checked,1);
//                                strparam += fnconcat("Cancelled" ,OleDbTypeBoolean ,chk_Cancel.checked,1);
//                                strparam +=fnconcat("UpdatedDt",OleDbTypeDBDate, "dbdt", 1)
//                                strparam +=fnconcat("UpdatedBy", OleDbTypeInteger,"EID", 0)
                                
                                return strparam + "^" + hidqtyoverridable.value + "#" + hid_StockPoint.value + "^" + txt_DCNO.value + "^" + hidSessionId.value;
                               break;
                                }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                               
                         
                        case "delete":
                               ModeF=1;
                               ModeFlag=true;
                               strparam = fnconcat("DCSaleID" , OleDbTypeBigInt  ,hid_id.value,0);
                               return strparam + "^" + txt_DCNO.value + "^" + hidSessionId.value;
                               break;
                      case "clear":
                          return hidSessionId.value;
                          break;
                        case "Search":
                          
                                return "../Search/Search2005.aspx?tgnm=sr_SalesDelivery";
                                break;
                       case "Report":
                            window.open("../Reports/RP_SalesDeliveryReg.aspx");
                              break;
                              
                        case "print":
                               window.open("../Reports/RP_SalesDelivery.aspx?DCSaleID="+hid_id.value);
                               break;
                      }
        
            }
            
            
              function updateChecking()
            {
              fngridElements();
              if(trimAll(txtItemId.value)=="")
              return true;
              else
              return false;
            }

            
        function fnInsert(result)
        { 
             fngridElements();
            var lblMsg=document.getElementById("lblmsg");
            var divaadd=document.getElementById("divadd");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
            if(result== -1  ||  result==-100)
            {
                divadd.style.display ="table-cell";
                if(result!="-1")
                fnDisErr("Sales Delivery:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Sales Delivery",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var sonoid= result.split(":");
                    txt_DCNO=document.getElementById(pageCtrlBaseStr+"txtDCNO");
                    if(fnIsValidNumber(sonoid[1])==true)
                    {
                        txt_DCNO.value = sonoid[1];
                        hid_id=document.getElementById(pageCtrlBaseStr+"hidid");
                        hid_id.value =  sonoid[0];
                        lblMsg.innerHTML ="<b>New  Sales Delivery :"+ sonoid[1]+ " </b>  Successfully Saved."
                        btnPrintWithValue.style.display ="table-cell";
                        btn_Packing.style.display ="none";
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
                fnDisErr("Sales Delivery", result, "Updation", "Updated",lblMsg  );
                 btn_Packing.style.display ="none";
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Sales Delivery", result, "Updation", "Updated",lblMsg  );
                     btn_Packing.style.display ="none";
                    fnctrlSetting();
                }
                else
                {
                    divamod.style.display="table-cell";
                    lblMsg.innerText=result;
                    btnPrintWithValue.style.display ="table-cell";
                }
            }
        }
                    
        
        function fnDelete(result)
        {
            
            var lblMsg = document.getElementById("lblmsg");

            if (result.includes("already deleted")) {
                lblMsg.innerHTML = result
                return;
            }
            fnDelDisErr("Sales Delivery", result, "Deletion", "Deleted",lblMsg  );
            btnPrintWithValue.style.display ="none";
            }  




  function fnclear()
                 {   
                  fnElements();
                  
                  if(ModeFlag==false) 
                        {
                         txtAddress.value="";
//                        txt_Customer.focus();
                        txt_DCNO.value="";
//                        txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                        txt_Customer.value="";
//                        txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                        txt_CustomerID.value="";
                        txt_Customer.disabled=false;
                        txt_CustomerID.disabled=false;
                        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems").disabled=false;
                        txt_Reference.value="";
                       // cbo_StockPoint.value="-1";
                        txt_Remarks.value="";
                        txt_Date.value=hid_Date.value; 
                        cbo_Against.disabled=false;
                        cbo_Against.value="1";
                        var divaadd=document.getElementById("divadd");
                        divadd.style.display ="table-cell";
//                        btn_SOPO.style.display="none";
                        hid_id.value = "0";
                        txt_NoofPacks.value = "";
                        cboIncharge.value="-1";
                        usrctrlNameExec.value = "";
                        usrctrlNameExecID.value = "";
                        txtNumber.disabled = true;
                        txtEmail.disabled = true ;
                        txtNumber.value = "";
                        txtEmail.value = "";
                        var btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
                        txtPurpose.value="";
                        Preparedby.value="";
                        PreparedbyID.value="";
            
                        if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="0")
                        btnNew.value="New";
                        else
                        btnNew.value="View"
                        

                        postBackHiddenField(pageCtrlBaseStr+"hid_SessionClear");
                        }
 
                  
                  
                  
                    if(ModeFlag==true) 
                    {
                    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                    txt_Customer.disabled = true;
                    txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                    txt_CustomerID.disabled = true;
                    btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
                    btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
                    btnSearch.style.display="none";
                    btnNew.style.display="none";
                    cbo_StockPoint.disabled=true;
                    cbo_Against.disabled=true;
                   // cbo_StockPoint.value="-1";
                    //cbo_Against.value="1";
                    txt_Remarks.value="";
//                    cboIncharge.value="-1";
                    txtNumber.disabled = true;
                    txtEmail.disabled = true ;
                    //hid_id.value="";
                    hid_cid.value=""; 
//                    btnPrintWithValue.style.display="none";
                    
                 for(i=0;i<gv_ID.rows.length;i++)
                   {
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                      gv_ID.disabled=true;
 

                    }
                     
                  
                  if(ModeF=="")
                {
                    txt_Date.value=hid_Date.value;
                    cbo_StockPoint.disabled=false;
                    txt_Reference.value="";
                    txt_DCNO.value="";
                    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                    txt_Customer.value="";
                    cbo_Against.disabled=false;
                    txt_Customer.disabled=false;
                    txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                    txt_CustomerID.value="";
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=false;
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").disabled=false;
                    btnSearch.style.display="table-cell";
                    btnNew.style.display="table-cell";
                    cbo_Against.value="1";
                    usrctrlNameExec =  document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_txtsearch").disabled=false;;
                    usrctrlNameExecID = document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id").disabled=false;;
                    cboIncharge.disabled=false;
                    postBackHiddenField(pageCtrlBaseStr+"hid_SessionClear");
                    
      
                }
                    
                  ModeF="";
                    
                    
               
                 var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
              
//                  btn_Item.style.display="none";
//                  btn_SOPO.style.display="none";
                  fnusctrl_Clear();
                  var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
                  si_mode="0";
               
                    if( ModeF!=1)
                    {
                         
                    }
                 }
 

            
  



 


////         function fnclear()
////           {    
////           
////              fnElements();
////            if(ModeFlag==false) 
////                   {
////                   
////                    
////                    txt_DCNO.value="";
////                    txt_Date.value="";
////                    txt_Reference.value=""; 
////                    cbo_StockPoint.value="-1";
////                    txt_Customer.value="";
////                    txt_Remarks.value="";
//////                    chk_Completed.checked=false;
//////                    chk_Cancel.checked=false;
////                    hid_id.value="";
////                    hid_cid.value="";
////          
////                   }
////       
////                   if (gv_ID!=null) 
////                   {         
////                  for(i=0;i<gv_ID.rows.length;i++)
////                   {
////                   gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
////                   gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
////                    }
////                      gv_ID.disabled=true;
////                   }
////                   
////                      cbo_Against.disabled=true;
////                      btn_SOPO.style.display="none";
////                      btn_Item.style.display="none";
////                      
//// 

////                 var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
////                 if(GridBtnAdd!=null)
////                 GridBtnAdd.style.display="none";
////                 
////                 var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
////                 if(GridBtnUpdate!=null)
////                 GridBtnUpdate.style.display="none";
////                 
////                 var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
////                 if(GridBtnClear!=null)
////                 GridBtnClear.style.display="none";
////                 
////                 
////                    fnusctrl_Clear();
////                }
////                
////             
            
        function fnOpenPopUp(selindex)
             {
//                txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
//                cbo_Against=document.getElementById(pageCtrlBaseStr+"cboAgains");
                 fnElements();
                  txtSONOid=document.getElementById(Gridctrlstr+"txt_SONO_id");

                    if(trimAll(txt_CustomerID.value)=="")
                    {
                        alert("Customer");
                        return false;
                    }
                    
                    
                    
                    
                if(selindex=="1")
                    {
                          if(trimAll(txtSONOid.value)=="") 
                          window.open("../Search/GN_DCSale_SonoSearch.aspx?DtNm=SessDCSales&tgnm=sr_SalesDelivery&dtfieldnm=DCSalesDetailId&pkfieldnm=IA5__SOItem_SODetailId_Id&uomscale=IA14__Uomscale&Customerid="+txt_CustomerID.value);
                          else
                          window.open("../Search/GN_DCSale_SonoSearch.aspx?DtNm=SessDCSales&tgnm=sr_SalesDelivery&dtfieldnm=DCSalesDetailId&pkfieldnm=IA5__SOItem_SODetailId_Id&uomscale=IA14__Uomscale&Customerid="+txt_CustomerID.value+"&salesorderid=" +txtSONOid.value);
                           
                    }
                if(selindex=="2")
                    {
                        window.open("../Search/GN_DCSale_ItemSearch.aspx?DtNm=SessDCSales&chkRQ=1&ModIndex=2&Dt="+txt_Date.value+"&Customerid="+txt_CustomerID.value);
                    }

                  
             }   
             
               
      function fnStockPointChanged(){
            postBackHiddenField(pageCtrlBaseStr+"hid_SessionClear");
      }