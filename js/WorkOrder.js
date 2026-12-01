// JScript File
var strService="WorkOrderService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
var pageCtrlStr=masterctrl +"_" + contentholder + "_" + "grdWOItems"+ "_" + "SECONDLEVEL" + "_";
var ctrlBasestrDollar=masterctrl +"_" + contentholder+"_" ;

var txtSONO;
var txtSOID;
var txtSOListItem;

var txtCustomer;
var txtCustomerID;
var txtCustomerListItem;

var cboAgainst;
var lblCustomer;
//var lblSONO;
var txtDate;

var txtPreparedUser;
var txtPreparedUserID;
var txtApprovedUser;
var txtApprovedUserListItem;
var txtApprovedUserID;

var hidCustomer;
var hidCustomerID;
var hidSONO;
var hidSOID;

var hidPreparedUser;
var hidPreparedUserID;
var hidApprovedUser;
var hidApprovedUserID;
var hidDate;

var txtApprovaldate;
var txtDeliveryDate;
var txtRemarks;
var chkIsApproved;
var hidSONOSel;
var btnAppDate;

var hidOptWOVsManufact;
var hidOptWOVsItem;
var hidOptWOVsSO;
var hidOptWOVsCustomer;
var hidOptWOName;
var hidOptWOApproval;
var hidOptWODelDate;
var hidEmpName;
var hidEmpID;  
var btnAppDate;
var lblApprovedDate;
var lblApprovedBy;
var lblIsApproved;
var txtWONO;
var hidYear;
var hidWorkOrderID;
var hidQtyOverRide;
var chkCancel;
var chkshortclose;
var lblStatus;
var pnlShortClose;
var pnlCancel;
var cboProperty;

function fnservice()
{
    return strService;
}

function fnElements()
{   
    hidYear = document.getElementById(pageCtrlBaseStr+"hidYear");
    txtWONO=document.getElementById(pageCtrlBaseStr+"txtWONO");
    cboAgainst = document.getElementById(pageCtrlBaseStr+"cboAgainst");
    txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");    
    txtSONO = document.getElementById(pageCtrlBaseStr+"usrctrlSONO_txtsearch");
    txtSOID = document.getElementById(pageCtrlBaseStr+"usrctrlSONO_id");
    txtSOListItem = document.getElementById(pageCtrlBaseStr+"usrctrlSONO_lstitems");
    lblCustomer = document.getElementById(pageCtrlBaseStr+"lblCustomer");
    //lblSONO = document.getElementById(pageCtrlBaseStr+"lblSONO");
    txtCustomer = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    txtCustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
    txtCustomerListItem = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");

    txtApprovedUser =  document.getElementById(pageCtrlBaseStr+"usrctrlApprovedUser_txtsearch");
    txtApprovedUserID  = document.getElementById(pageCtrlBaseStr+"usrctrlApprovedUser_id");
    txtApprovedUserListItem = document.getElementById(pageCtrlBaseStr+"usrctrlApprovedUser_lstitems");
    txtPreparedUser =  document.getElementById(pageCtrlBaseStr+"usrctrlPreparedUser_txtsearch");
    txtPreparedUserID  = document.getElementById(pageCtrlBaseStr+"usrctrlPreparedUser_id");
    hidDate = document.getElementById(pageCtrlBaseStr+"hidDate");
    hidSONOSel = document.getElementById(pageCtrlBaseStr+"hidSONOSel");

//    hidCustomer = document.getElementById(pageCtrlBaseStr+"hidCustomer");
//    hidCustomerID  = document.getElementById(pageCtrlBaseStr+"hidCustomerID");
    hidSONO = document.getElementById(pageCtrlBaseStr+"hidSONO");
    hidSOID = document.getElementById(pageCtrlBaseStr+"hidSOID");
//    hidPreparedUser = document.getElementById(pageCtrlBaseStr+"hidPreparedUser");
//    hidPreparedUserID = document.getElementById(pageCtrlBaseStr+"hidPreparedUserID");
//    hidApprovedUser = document.getElementById(pageCtrlBaseStr+"hidApprovedUser");
//    hidApprovedUserID = document.getElementById(pageCtrlBaseStr+"hidApprovedUserID");

    txtApprovaldate = document.getElementById(pageCtrlBaseStr+"txtApprovaldate");
    txtDeliveryDate = document.getElementById(pageCtrlBaseStr+"txtDeliveryDate");
    txtRemarks  = document.getElementById(pageCtrlBaseStr+"txtRemarks");
    chkIsApproved = document.getElementById(pageCtrlBaseStr+"chkIsApproved");
    btnAppDate = document.getElementById("btnAppDate");
    lblApprovedDate = document.getElementById(pageCtrlBaseStr+"lblApprovedDate");
    lblApprovedBy = document.getElementById(pageCtrlBaseStr+"lblApprovedBy");
    lblIsApproved = document.getElementById(pageCtrlBaseStr+"lblIsApproved");

    hidWorkOrderID=document.getElementById(pageCtrlBaseStr+"hidWorkOrderID");    
    hidOptWOVsManufact  = document.getElementById(pageCtrlBaseStr+"hidOptWOVsManufact");
    hidOptWOVsItem  = document.getElementById(pageCtrlBaseStr+"hidOptWOVsItem");
    hidOptWOVsSO  = document.getElementById(pageCtrlBaseStr+"hidOptWOVsSO");
    hidOptWOVsCustomer  = document.getElementById(pageCtrlBaseStr+"hidOptWOVsCustomer");
    hidOptWOName  = document.getElementById(pageCtrlBaseStr+"hidOptWOName");
    hidOptWOApproval  = document.getElementById(pageCtrlBaseStr+"hidOptWOApproval");
    hidOptWODelDate  = document.getElementById(pageCtrlBaseStr+"hidOptWODelDate");
    hidEmpName  = document.getElementById(pageCtrlBaseStr+"hidEmpName");
    hidEmpID  = document.getElementById(pageCtrlBaseStr+"hidEmpID"); 
    hidUserRole= document.getElementById(pageCtrlBaseStr+"hidUserRole"); 
    btnAppDate =  document.getElementById("btnAppDate");
    hidQtyOverRide  = document.getElementById(pageCtrlBaseStr+"hidQtyOverRide"); 
    
    chkCancel = document.getElementById(pageCtrlBaseStr+"chkCancel");
    chkshortclose = document.getElementById(pageCtrlBaseStr+"chkshortclose");
    lblStatus = document.getElementById(pageCtrlBaseStr+"lblStatus");

    pnlShortClose = document.getElementById(pageCtrlBaseStr+"pnlShortClose");
    pnlCancel = document.getElementById(pageCtrlBaseStr+"pnlCancel");
    cboProperty = document.getElementById(pageCtrlBaseStr+"cboProperty");
    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
}

function fnGeneral()
{

}

function fnFormatGrid()
{
    var  txt_MaxUOMScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "grdWOItems_hidMaxUomScale");
    var  hidGridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
    var strData;
    
    if(trimAll(hidGridFormat.value)!="")
    {
        strData =hidGridFormat.value
        fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,txt_MaxUOMScale.value);
    }
    fnload(1)
}

function Against_Change()
{
    fnElements();
    
    if(cboAgainst.value == "2")
    {
        txtSONO.style.visibility = "";
        txtSOID.style.visibility = "";
        txtSOListItem.style.visibility = "";
        txtSOListItem.style.display="none";

        //lblSONO.style.visibility = "";        
        
        if (hidOptWOVsCustomer.value =="ONE")
        {
            lblCustomer.style.visibility = "";
            txtCustomer.style.visibility = "";
            txtCustomerID.style.visibility = "";
            txtCustomerListItem.style.visibility = "";        
            txtCustomerListItem.style.display="none";
        }
        else
        {
            lblCustomer.style.visibility = "hidden";
            txtCustomer.style.visibility = "hidden";;
            txtCustomerID.style.visibility = "hidden";
            txtCustomerListItem.style.visibility = "hidden";
        }
    }
    else
    {
        txtSONO.style.visibility = "hidden";
        txtSOID.style.visibility = "hidden";
        txtSOListItem.style.visibility = "hidden";
        //lblSONO.style.visibility = "hidden";
        
        lblCustomer.style.visibility = "hidden";
        txtCustomer.style.visibility = "hidden";;
        txtCustomerID.style.visibility = "hidden";
        txtCustomerListItem.style.visibility = "hidden";
    }

    postBackHiddenField(pageCtrlBaseStr + 'hidAgainstChange');
}

//function fnPreparedUserSelected()
//{
//    fnElements();
//    hidPreparedUser.value =  txtPreparedUser.value;
//    hidPreparedUserID.value = txtPreparedUserID.value;
//}

//function fnApprovedUserSelected()
//{
//    fnElements();
//    hidApprovedUser.value = txtApprovedUser.value;
//    hidApprovedUserID.value = txtApprovedUserID.value;
//}

//function fnCustomerSelected()
//{
//    fnElements();
//    hidCustomer.value = txtCustomer.value;
//    hidCustomerID.value = txtCustomerID.value;
//}

function fnSONOSelected()
{
    fnElements();
    
    if(txtSOID.value!="")
    {
       var strArr = txtSOID.value.split(",");
        
       txtSOID.value = strArr[0];
       txtCustomer.value = strArr[1];
       txtCustomerID.value = strArr[2];

       hidSONO.value = txtSONO.value;
       hidSOID.value = txtSOID.value;
    }
    else
    {
       txtSOID.value = "";
       txtCustomer.value = "";
       txtCustomerID.value = "";

       hidSONO.value = "";
       hidSOID.value = "";
    }

   postBackHiddenField(pageCtrlBaseStr + 'hidSONOSel');
}

function ValidateSONO()
{
    fnElements();
    
    txt_Param=document.getElementById(pageCtrlBaseStr + "usrctrlSONO_webfnparam");
    if (txtCustomerID.value=="")
        txt_Param.value=",'" + txtDate.value + "',0";
    else
       txt_Param.value=",'" + txtDate.value + "',"+ txtCustomerID.value;

    gv_ID = document.getElementById(pageCtrlStr + "GV_IdeaGrid");
//       
//   if(txtSONO.value == "" || txtSOID.value=="")
//   {
//     if(gv_ID.rows.length >= 1)
//        postBackHiddenField(pageCtrlBaseStr + 'hidSONOSel');
//        //fnSONOSelected();
//   }

   return true;
}


function ValidateCustomer()
{
    fnElements();
    
    txt_Param=document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_webfnparam");
    gv_ID = document.getElementById(pageCtrlStr + "GV_IdeaGrid");

   hidSONO.value = "";
   hidSOID.value = "";    
   txtSOID.value = "";
   txtSOID.value = "";
       
   if(txtCustomer.value == "" || txtCustomerID.value=="")
   {
     if(gv_ID.rows.length >= 1)
       postBackHiddenField(pageCtrlBaseStr + 'hidSONOSel');
   }

   return true;
}

function fnclear()
{
    
    fnElements();

     if(ModeFlag==false)
       {    
            txtWONO.value ="";
            hidWorkOrderID.value ="";
            
        //    hidPreparedUser.value = "";
            txtPreparedUser.value = "";
        //    hidPreparedUserID.value = "";
            txtPreparedUserID.value = "";

        //    hidApprovedUser.value = ""; 
            txtApprovedUser.value = ""; 
        //    hidApprovedUserID  = "";
            txtApprovedUserID.value="";

        //    hidCustomer.value ="";
            txtCustomer.value ="";
        //    hidCustomerID.value = "";
            txtCustomerID.value="";

            hidSONO.value = "";
            txtSONO.value = "";
            hidSOID.value = "";
            txtSOID.value = "";
            
            txtDate.value = hidDate.value;
            cboAgainst.value = "1";
            cboProperty.value = "-1";
            //txtApprovaldate.value = hidDate.value;
            txtDeliveryDate.value = hidDate.value;
            txtRemarks.value  = "";
            chkIsApproved.checked = false;
            chkIsApproved.disabled = false;
            ResetAppControls();
 
            txtCustomer.disabled=false;
            cboAgainst.disabled=false;
            cboProperty.disabled=false;
            txtSONO.disabled=false;
            txtCustomer.disabled=false;
//            txtPreparedUser.disabled=false;
            txtRemarks.disabled=false;
            
            chkCancel.checked=false;
            chkshortclose.disabled=false;
            chkshortclose.checked=false;            
            chkshortclose.disabled=false;

            pnlShortClose.style.visibility = "hidden";
            pnlCancel.style.visibility = "hidden";
            
            lblStatus.innerText = "";
            
            txtPreparedUser.value =   hidEmpName.value;
            txtPreparedUserID.value = hidEmpID.value;

            fnclearCtrl();
            postBackHiddenField(pageCtrlBaseStr+"hidSessClear");
     }

    GridBtnAdd =document.getElementById(pageCtrlStr + "GridView_btnAdd");
    if(GridBtnAdd!=null)
        GridBtnAdd.style.display="none";
        
    GridBtnUpdate =document.getElementById(pageCtrlStr + "GridView_btnUpdate");
    if(GridBtnUpdate!=null)
        GridBtnUpdate.style.display="none";
        
    GridBtnClear=document.getElementById(pageCtrlStr + "btnClear");
    if(GridBtnClear!=null)
        GridBtnClear.style.display="none";
        
    gv_ID = document.getElementById(pageCtrlStr + "GV_IdeaGrid");
        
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
     EnableAppCtrls(0);
     txtCustomer.disabled=true;
     cboAgainst.disabled=true;
     txtSONO.disabled=true;
     txtCustomer.disabled=true;
     txtPreparedUser.disabled=true;
     txtRemarks.disabled=true;
     chkIsApproved.disabled = true;
     chkCancel.disabled=false;
     chkshortclose.disabled=false;
     chkCancel.disabled=false;
     chkshortclose.disabled=false;
   }
   
   fnusctrl_Clear();   
  
}

function fnSONOChange()
{
    hidSONO.value = "";
    txtSONO.value = "";      
    hidSOID.value = "";
    txtSOID.value = "";
}

function fnvalidate()
{
    
      var strerrmsg="";
      fnElements();
      var gv_ID;

      if(fnRestrictSplChars()==false)
         return false;
         
      if(trimAll(txtDate.value)=="") 
         strerrmsg+="Date\n";
       
      if(cboAgainst.value =="2")
      {
        //if(txtSOID.value =="")
        // strerrmsg+="Sale Order No\n";        
      
        if(txtCustomerID.value =="")
         strerrmsg+="Customer\n";        
      }
      
//      if(cboProperty.value=="-1") 
//         strerrmsg+="Property \n";
      
       var tr= txtRemarks.value.length
            if(tr>1000) 
                strerrmsg+="Enter Remarks length with in 1000 Characters\n";

        if(trimAll(hidDate.value)!="" && trimAll(txtDate.value)!="" ) 
        if(fnCompareDt(txtDate.value,hidDate.value)==1)
            strerrmsg+="Work Order Date should be Less than or Equal to Current Date\n";
        else
        {
            var strErrdt=fnChkFinDate(txtDate.value,"Work Order");
            if(strErrdt!="1")
                strerrmsg +=strErrdt;
        }

      gv_ID = document.getElementById(pageCtrlStr + "GV_IdeaGrid");
      
      if(gv_ID.rows.length <= 1 || gv_ID == null)
         strerrmsg+="Item Details \n";


      if(hidOptWOApproval.value != "AUTO APPROVAL")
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
                            if(trimAll(txtApprovaldate.value)!="" && trimAll(txtDate.value)!="" ) 
                            {
                                if(fnCompareDt(txtDate.value,txtApprovaldate.value)==1)
                                    strerrmsg+="Approval date should be Greater than or Equal to Work Order Date\n";
                                else if(fnCompareDt(txtApprovaldate.value,hidDate.value)==1)
                                    strerrmsg+="Approval Date should be Less than or Equal to Current Date\n";
                                else if(fnCompareDt(txtApprovaldate.value,txtDeliveryDate.value)==1)
                                    strerrmsg+="Approval Date should be Less than or Equal to Delivery Date\n";    
                            }
                        }
                    }
                    
             if(txtApprovedUserID.value == "")
                strerrmsg+="Approved By\n";
        }
      }
    
      if(txtPreparedUserID.value == "")
            strerrmsg+="Prepared By\n";
    
     if(trimAll(txtDeliveryDate.value)=="") 
            strerrmsg+="Delivery Date\n";
            
        if(trimAll(txtDeliveryDate.value)!="") 
        {
            var retval = validateDateddMMMyyyy(trimAll(txtDeliveryDate.value));
            if(retval==false) 
            strerrmsg+="Delivery Date format DD-MMM-YYYY(01-Jan-2008)\n";
            else
            {
                if(trimAll(txtDeliveryDate.value)!="" && trimAll(txtDate.value)!="" ) 
                    if(fnCompareDt(txtDate.value,txtDeliveryDate.value)==1)
                        strerrmsg+="Delivery date should be Greater than or Equal to Work Order Date\n";
            }
        }
           
     if(strerrmsg !="")
      {
         alert("Enter valid data for\n" + strerrmsg);
         return false;
      }
      
      return true;
 }


function CallWebMethod(methodType)
{
     var stractive=true;
     var strinactive=false;
     
     fnElements();
     lblMsg=document.getElementById("lblmsg");
     lblMsg.innerText =""; 
     var strparam="";
 
         switch(methodType)
         {
                
            case "insert":
                    ModeFlag=true;
                    strparam = fnconcat("WorkOrderID", OleDbTypeBigInt,0,1);
                    strparam += fnconcat("BranchID", OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year", OleDbTypeInteger, hidYear.value, 1);
                    strparam += fnconcat("Date", OleDbTypeDBDate, txtDate.value, 1);
                    strparam += fnconcat("Against", OleDbTypeInteger, cboAgainst.value, 1);
                    strparam += fnconcat("PreparedBy", OleDbTypeInteger, txtPreparedUserID.value, 1);
                    
                    if(hidOptWOApproval.value == "AUTO APPROVAL")
                    {
                        strparam +=fnconcat("IsApproved",  OleDbTypeBoolean, "true", 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txtDate.value, 1);
                        strparam += fnconcat("ApprovedBy", OleDbTypeInteger, txtPreparedUserID.value, 1);
                    }
                    else
                    {
                        strparam +=fnconcat("IsApproved",  OleDbTypeBoolean, chkIsApproved.checked, 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txtApprovaldate.value, 1);
                        strparam += fnconcat("ApprovedBy", OleDbTypeInteger, txtApprovedUserID.value, 1);
                    }
                    
                    strparam += fnconcat("Remarks", OleDbTypeVarChar, txtRemarks.value, 1);                    
                    strparam += fnconcat("Completed", OleDbTypeInteger, 0, 1);
                    strparam += fnconcat("Cancelled", OleDbTypeInteger, 0, 1); 
                    
                    strparam +=fnconcat("TransDate",OleDbTypeDBDate, "dbdt", 1);
                    strparam +=fnconcat("ExecutiveID", OleDbTypeInteger, "EID", 0);
                    
                    strparam += "^" + hidOptWODelDate.value + "^" + txtDeliveryDate.value + "^" + hidQtyOverRide.value + "^" + hidOptWOVsItem.value + "^" + hidSessionId.value;
                    return strparam;
                    break;
            case "update":
                    ModeFlag=true;
                   
                    strparam = fnconcat("WorkOrderID", OleDbTypeBigInt,hidWorkOrderID.value,1);
                    strparam += fnconcat("BranchID", OleDbTypeInteger,"BID",1);
                    strparam += fnconcat("Year", OleDbTypeInteger, hidYear.value, 1);
                    strparam += fnconcat("Date", OleDbTypeDBDate, txtDate.value, 1);
                    strparam += fnconcat("Against", OleDbTypeInteger, cboAgainst.value, 1);
                    strparam += fnconcat("PreparedBy", OleDbTypeInteger, txtPreparedUserID.value, 1);
                    
                   if(hidOptWOApproval.Value == "AUTO APPROVAL")
                    {
                        strparam +=fnconcat("IsApproved",  OleDbTypeBoolean, "true", 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txtDate.value, 1);
                        strparam += fnconcat("ApprovedBy", OleDbTypeInteger, txtPreparedUserID.value, 1);
                    }
                    else
                    {
                        strparam +=fnconcat("IsApproved",  OleDbTypeBoolean, chkIsApproved.checked, 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txtApprovaldate.value, 1);
                        strparam +=fnconcat("ApprovedBy", OleDbTypeInteger, txtApprovedUserID.value, 1);
                    }
                    
                    strparam += fnconcat("Remarks", OleDbTypeVarChar, txtRemarks.value, 1);

                    var intCompleted=0;
                    var intCancelled=0;
                    
                    if(chkshortclose.checked== true)
                        intCompleted = 2;
                     else                        
                        intCompleted = 0;

                    if(chkCancel.checked== true)
                        intCancelled = 1;
                     else                        
                        intCancelled = 0;                        
                    
                    strparam += fnconcat("Completed", OleDbTypeInteger, intCompleted, 1);
                    strparam += fnconcat("Cancelled", OleDbTypeInteger, intCancelled, 1); 
                    
                    strparam +=fnconcat("TranDate",OleDbTypeDBDate, "dbdt", 1);
                    strparam +=fnconcat("ExecutiveID", OleDbTypeInteger, "EID", 0);

                    strparam += "^" + hidOptWODelDate.value + "^" + txtDeliveryDate.value + "^" + hidQtyOverRide.value + "^" + hidOptWOVsItem.value + "^" + txtWONO.value + "^" + hidSessionId.value;

                   return strparam;
                   break;
            
             case "clear":
                 strparam = hidSessionId.value;
                 return strparam;
                 break;

            case "delete":
                    ModeFlag=true;
                    strparam = fnconcat("WorkOrderID", OleDbTypeBigInt, hidWorkOrderID.value, 0);
                    return strparam + "^"  + txtWONO.value;
                    break;
            case "Search":
                   return "../Search/Search2005.aspx?tgnm=sr_WorkOrder"; 
                   
                   break;
            case "print":
                  window.open("../Reports/RP_WorkOrderPrint.aspx?ID="+ hidWorkOrderID.value);
                  break;
            case "Report":
                window.open("../Reports/Rp_Manufacture_Workorder.aspx");
                break;
        }
}

function fnDelete(result)
{
    lblMsg=document.getElementById("lblmsg");
    document.getElementById("lblAlertMsg").innerText="";
    fnDelDisErr("WorkOrder", result, "Deletion", "Deleted",lblMsg);
    fnPrintDisable();
}

function ResetAppControls()
{
    fnElements();

    if(chkIsApproved.checked == true)
    {
       if(hidUserRole.value==1)
        {
         txtApprovedUser.disabled=false;           
//         btnAppDate.disabled = false;
         txtApprovedUserListItem.disabled = false;
        } 
       else
        {
         txtApprovedUser.disabled=true;           
//         btnAppDate.disabled = true;
         txtApprovedUserListItem.disabled = true;
        } 
       btnAppDate.disabled = false; 
       txtApprovaldate.value = hidDate.value;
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
       if(hidUserRole.value==1)
        {
          txtApprovedUser.disabled=false;  
//          btnAppDate.disabled = false;
          txtApprovedUserListItem.disabled = false;
          chkIsApproved.disabled=false;
        }
       else
        {
          txtApprovedUser.disabled=true;  
//          btnAppDate.disabled = true;
          txtApprovedUserListItem.disabled = true;
          chkIsApproved.disabled=true;
        }  
//         btnAppDate.disabled = false;  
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
         btnAppDate.disabled = true;
    }
}


function fnInsert(result)
{
    fnElements();
    var lblMsg=document.getElementById("lblmsg");
    var divaadd=document.getElementById("divadd");
      document.getElementById("lblAlertMsg").innerText="";
    
    if(result==-1 ||  result==-100)
    {
        divadd.style.display ="table-cell";
        if(result!="-1")
            fnDisErr("Work Order:"+result, 1, "Insertion", "Inserted" ,lblMsg );
        else
            fnDisErr("Work Order",result, "Insertion", "Inserted" ,lblMsg );
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var WONOID= result.split(":");
            txtWONO=document.getElementById(pageCtrlBaseStr+"txtWONO");   
            txtWONO.value = WONOID[1];
            hidWorkOrderID.value =  WONOID[0];
            lblMsg.innerHTML ="<b>New Work Order :"+ WONOID[1]+ " </b>  Successfully Saved."
            fnclear();
            fnAddctrlSetting();
//            fnPrintDisable();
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
      document.getElementById("lblAlertMsg").innerText="";
    
    if(result== -1  ||  result==-100)
    {
        divamod.style.display ="table-cell";
        fnDisErr("Work Order", result, "Updation", "Updated",lblMsg);
        fnusrctrl_moddelBlock();
    }
    else
    {
        if(result=="1")
        {
            fnDisErr("Work Order", result, "Updation", "Updated",lblMsg  );
            fnctrlSetting();
//            fnPrintDisable();
        }
      else
        {
            lblMsg.innerText=result;
            divamod.style.display ="table-cell";
        }
    }
}

/*
function WODateVisible(intVisible)
{
    if(intVisible==0)
       
    else
      
}
*/


//function fnOpenPopUp()
//            {
//                fnElements();
//                fnvalidate()
//                
////                txt_Date=document.getElementById(ctrlBasestr+"txtDate");
////                
////                var strerrmsg="";
////                if(cboDeliveryTo.value=="1") 
////                
////                if(trimAll(txt_SupplierID.value)=="")
////                strerrmsg+="Supplier Name\n";

////                if(cboDeliveryTo.value=="2") 
////                    if(trimAll(txt_SupplierID.value)=="")
////                    strerrmsg+="Customer Name\n";

////                if(cboDeliveryTo.value=="3") 
////                    if(trimAll(txt_SupplierID.value)=="")
////                    strerrmsg+="Executive Name\n";

////                if(cboDeliveryTo.value=="4") 
////                    if(trimAll(txtName.value)=="")
////                    strerrmsg+="Others Name\n";

////                if(cboType.value=="-1")
////                strerrmsg+="Type \n";

////                if(cboType.value!="-1")
////                    if(cboType.value=="1") 
////                    strerrmsg+="Type Should not be Return Delivery  \n";

////                if(trimAll(txtDate.value)=="")
////                strerrmsg+="Date \n";

////                if(strerrmsg!="")
////                    {
////                        alert("Enter Valid Data for.\n" +strerrmsg);
////                        txt_Supplier.focus();
////                        return false;
////                    }

//                window.open("../Search/GN_AdhocStockOut.aspx?DtNm=SessAdhocStockOUT&DetailFieldNm=AdhocStockOutDetailID&ModIndex=2&Dt="+txtDate.value);
//            }
//     