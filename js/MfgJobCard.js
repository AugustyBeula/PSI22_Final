// JScript File
var strService="JobCardService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";

var ctrlstrItemsgrid=masterctrl +"_" + contentholder+"_" + "grdItemsGrid" +"_" +"SECONDLEVEL" +"_";
var ctrlstrRMgrid=masterctrl +"_" + contentholder+"_" + "grdRMGrid" +"_" +"SECONDLEVEL" +"_";
var ctrlstrStagegrid=masterctrl +"_" + contentholder+"_" + "grdStagePlan" +"_" +"SECONDLEVEL" +"_";
var pageItemGridCtrlStr=masterctrl +"_" + contentholder + "_" + "grdItemsGrid"+ "_" + "SECONDLEVEL" + "_";
var pageRMGridCtrlStr=masterctrl +"_" + contentholder + "_" + "grdRMGrid"+ "_" + "SECONDLEVEL" + "_";
var pageStageGridCtrlStr=masterctrl +"_" + contentholder + "_" + "grdStagePlan"+ "_" + "SECONDLEVEL" + "_";

var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;

var txtJCNO;
var txtRefNo;
var txtRefID;
var txtRefListItem;

var txtCustomer;
var txtCustomerID;
var txtCustomerListItem;

var cboAgainst;
var lblCustomer;
var txtDate;

var txtPreparedUser;
var txtPreparedUserID;
var txtApprovedUser;
var txtApprovedUserID;

var hidCustomer;
var hidCustomerID;
var hidRefNo;
var hidRefID;

var hidPreparedUser;
var hidPreparedUserID;
var hidApprovedUser;
var hidApprovedUserID;
var txtApprovaldate;
var chkIsApproved;

var cboBaseItems;
var cboJobType;

var hidJobcardVsItems;
var hidJobcardVsSalesOrder;
var hidJobcardVsWorkOrder;
var hidJobcardVsCustomer;
var hidJobcardVsJob;
var hidJobcardJobType;
var hidJobcardApproval;
var divApp;
var hidDate;
var hidLoginID;
var hidLoginName;
var hidid;
var hidRefnoPrefix;

var gv_ItemsGrid;
var gv_RMGrid;
var gv_StagPlan;

var grdPackingPlan;

var hidQtyOverRide;

var divdt;
var hidApproval;
var hidIsSupervisor;

var cboProperty;
var cklCopyItems;
var panelVNO;
var lblLastJobCardNO;
var grdRMSummaryGrid;


var hidpyear;

var hidPrint;

var btnCopyItems;
var cklCopyItems;

var Reference;
var btnAppDate;

function fnservice()
{
    return strService;
}

function fnElements()
{   
    txtJCNO = document.getElementById(pageCtrlBaseStr+"txtJCNO");
    cboAgainst = document.getElementById(pageCtrlBaseStr+"cboAgainst");
    cboJobType = document.getElementById(pageCtrlBaseStr+"cboJobType");
    txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");    
    txtRefNo = document.getElementById(pageCtrlBaseStr+"usrctrlRefNo_txtsearch");
    txtRefID = document.getElementById(pageCtrlBaseStr+"usrctrlRefNo_id");
    txtRefListItem = document.getElementById(pageCtrlBaseStr+"usrctrlRefNo_lstitems");
    lblCustomer = document.getElementById(pageCtrlBaseStr+"lblCustomer");
    txtCustomer = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    txtCustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
    txtCustomerListItem = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");

    txtApprovedUser =  document.getElementById(pageCtrlBaseStr+"usrctrlApprovedUser_txtsearch");
    txtApprovedUserID  = document.getElementById(pageCtrlBaseStr+"usrctrlApprovedUser_id");
    txtApprovedListItem = document.getElementById(pageCtrlBaseStr+"usrctrlApprovedUser_lstitems");
    txtPreparedUser =  document.getElementById(pageCtrlBaseStr+"usrctrlPreparedUser_txtsearch");
    txtPreparedUserID  = document.getElementById(pageCtrlBaseStr+"usrctrlPreparedUser_id");
    
    txtApprovaldate =  document.getElementById(pageCtrlBaseStr+"txtApprovaldate");
    chkIsApproved =  document.getElementById(pageCtrlBaseStr+"chkIsApproved");
    btnAppDate =  document.getElementById("btnAppDate");
    
    hidRefNo = document.getElementById(pageCtrlBaseStr+"hidRefNo");
    hidRefID = document.getElementById(pageCtrlBaseStr+"hidRefID");
    hidCustomer = document.getElementById(pageCtrlBaseStr+"hidCustomer");
    hidCustomerID = document.getElementById(pageCtrlBaseStr+"hidCustomerID");
    cboBaseItems = document.getElementById(pageCtrlBaseStr+"cboBaseItems"); 
    
    hidJobcardVsItems = document.getElementById(pageCtrlBaseStr+"hidJobcardVsItems");
    hidJobcardVsSalesOrder = document.getElementById(pageCtrlBaseStr+"hidJobcardVsSalesOrder");
    hidJobcardVsWorkOrder = document.getElementById(pageCtrlBaseStr+"hidJobcardVsWorkOrder");
    hidJobcardVsCustomer = document.getElementById(pageCtrlBaseStr+"hidJobcardVsCustomer");
    hidJobcardVsJob = document.getElementById(pageCtrlBaseStr+"hidJobcardVsJob");
    hidJobcardJobType = document.getElementById(pageCtrlBaseStr+"hidJobcardJobType");
    hidJobcardApproval = document.getElementById(pageCtrlBaseStr+"hidJobcardApproval");
    hidRefnoPrefix = document.getElementById(pageCtrlBaseStr+"hidRefnoPrefix");

    
    divApp = document.getElementById(pageCtrlBaseStr+"divApp");
    hidDate = document.getElementById(pageCtrlBaseStr+"hidDate");
    hidLoginID = document.getElementById(pageCtrlBaseStr+"hidLoginID");
    hidLoginName = document.getElementById(pageCtrlBaseStr+"hidLoginName");
    
    hidid = document.getElementById(pageCtrlBaseStr+"hidid");
    
    //Govind
    hidpyear=document.getElementById(pageCtrlBaseStr+"hidpyear");
    
    gv_ItemsGrid = document.getElementById(pageItemGridCtrlStr+"GV_IdeaGrid");
    gv_RMGrid = document.getElementById(pageRMGridCtrlStr+"GV_IdeaGrid");
    gv_StagPlan = document.getElementById(pageStageGridCtrlStr+"GV_IdeaGrid");
    
    grdPackingPlan = document.getElementById(pageCtrlBaseStr+"grdPackingPlan");

    divdt = document.getElementById(pageCtrlBaseStr+"divdt");
    
    hidQtyOverRide = document.getElementById(pageCtrlBaseStr+"hidQtyOverRide");
    hidApproval = document.getElementById(pageCtrlBaseStr+"hidApproval");
    hidIsSupervisor = document.getElementById(pageCtrlBaseStr+"hidIsSupervisor");
    
    cboProperty = document.getElementById(pageCtrlBaseStr + "cboProperty");
    cklCopyItems = document.getElementById(pageCtrlBaseStr+"cklCopyItems"); 
    
    panelVNO=document.getElementById(pageCtrlBaseStr+"panelVNO");
    lblLastJobCardNO=document.getElementById(pageCtrlBaseStr+"lblLastJobCardNO");
    
    hidPrint = document.getElementById(pageCtrlBaseStr+"hidPrint");
    
    btnCopyItems = document.getElementById(pageCtrlBaseStr+"btnCopyItems");
    cklCopyItems = document.getElementById(pageCtrlBaseStr+"cklCopyItems");
    Reference = document.getElementById(pageCtrlBaseStr + "txtReference");
    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
}

function fnvalidate()
{
    
        var strerrmsg="";
    if(fnRestrictSplChars()==false)
        return false;
          
    fnElements();
    
    if(hidJobcardJobType.value.toUpperCase()=="REQUIRED")
    {
        if(cboJobType.value == "-1")
            strerrmsg="Job Type \n";
    }

    if(trimAll(txtDate.value)=="")
        strerrmsg="Job Date \n";
        
    if(trimAll(hidDate.value)!="" && trimAll(txtDate.value)!="" ) 
        if(fnCompareDt(txtDate.value,hidDate.value)==1)
            strerrmsg+="Job Date should be Less than or Equal to Current Date\n";
        else
        {
            var strErrdt=fnChkFinDate(txtDate.value,"Job");
            if(strErrdt!="1")
                strerrmsg +=strErrdt;
        }
        
        
    if(cboAgainst.value != "1")
    {
//        if(trimAll(txtRefNo.value)=="")
//            strerrmsg+="Ref.No \n";
           
//        if(hidJobcardVsCustomer.value.toUpperCase() == "ONE")
//            if(trimAll(txtCustomer.value)=="")
//                strerrmsg+="Customer \n";
    }
    
    
    if(trimAll(txtPreparedUser.value)=="")
        strerrmsg+="Prepared By \n"; 
        
////    if(hidJobcardApproval.value.toUpperCase() == "MANUAL APPROVAL")
    if(hidJobcardApproval.value.toUpperCase() == "MANUAL")
    {
        if(chkIsApproved.checked==true)
        {
            if(txtApprovedUserID.value=="")
                strerrmsg+= "Approved By";
                
            if(txtApprovaldate.value=="")
               strerrmsg+= "Approved Date";
            else
            {
                if(fnCompareDt(txtApprovaldate.value,hidDate.value)==1)
                    strerrmsg+="Approval Date should be Less than or Equal to Current Date\n";
                else if(fnCompareDt(txtDate.value,txtApprovaldate.value)==1)
                    strerrmsg+="Approval Date should be Greater than or Equal to Job Date\n";
            }
        }
    }
         
    if(gv_ItemsGrid.rows.length<=1 || gv_ItemsGrid==null )
        strerrmsg+="Item Details \n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
            return true;
}



function fnValidateCopyItems()
{
    fnElements();
    var intCnt = 0;
    
    if(cboBaseItems.value == "-1")
    {
        alert("Select Job Item");
        return false;
    }
    
    var chk = cklCopyItems.getElementsByTagName("input");
    
    for(var i=0;i<=chk.length-1;i++) 
    {
        var cklCopyItemsName = document.getElementById(pageCtrlBaseStr+"cklCopyItems_" + i);
        if(cklCopyItemsName.checked == true)
            intCnt = intCnt + 1;
    }
    
    if(intCnt == 0) 
    {
        alert("Choose any one Items in CopyItems");   
        return false;
    }
    else
        return true;
    
}


function fnGeneral()
{

}

function fnFormatGrid()
{
    var  hid_ItemMaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "grdItemsGrid_hidMaxUomScale");
    var  hid_ItemGridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidItemGridFormat");

    var  hid_RMMaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "grdRMGrid_hidMaxUomScale");
    var  hid_RMGridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidRMGridFormat");
//*shanmuga 24-Feb-2015 For Item Grid Total Qty Formatting
    if (trimAll(hid_ItemGridFormat.value) != "") 
    {
        var strData = hid_ItemGridFormat.value //"4$C$0~5$U$1~8$C$1";
        fnFormatIdeaGrid(ctrlstrItemsgrid + "GV_IdeaGrid", strData, hid_ItemMaxUomScale.value);
    }
  //*  
    
    if(trimAll(hid_ItemMaxUomScale.value)!="")
    {
        var strData =hid_ItemMaxUomScale.value;
        fnFormatIdeaGrid(ctrlstrItemsgrid+"GV_IdeaGrid",strData,hid_ItemMaxUomScale.value);
    }
    
    if(trimAll(hid_RMGridFormat.value)!="")
    {
        var strData =hid_RMGridFormat.value;
        fnFormatIdeaGrid(ctrlstrRMgrid+"GV_IdeaGrid",strData,hid_RMMaxUomScale.value);
    }


    var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
    if(hidActiveCtrlColorReQ.value=="1")
        fn_SetCtrlColors();

    fnload(1); 
}

function Against_Change()
{
    fnElements();
    
    if(cboAgainst.value == "2" || cboAgainst.value == "3" || cboAgainst.value == "4")
    {
        txtRefNo.style.visibility = "";
        txtRefID.style.visibility = "";
        
        if(hidJobcardVsCustomer.value.toUpperCase() == "ONE")
        {
            lblCustomer.style.visibility = "";
            txtCustomer.style.visibility = "";;
            txtCustomerID.style.visibility = "";
            txtCustomerListItem.style.visibility = "";        
            txtCustomerListItem.style.display="none";
        }
        txtRefListItem.style.visibility = "";
        txtRefListItem.style.display="none";
        txtRefListItem.disabled=false;
        
    }
    else
    {
        txtRefNo.style.visibility = "hidden";
        txtRefID.style.visibility = "hidden";
        txtRefListItem.style.visibility = "hidden";
        lblCustomer.style.visibility = "hidden";
        txtCustomer.style.visibility = "hidden";;
        txtCustomerID.style.visibility = "hidden";
        txtCustomerListItem.style.visibility = "hidden";
        
    }
    
    txtCustomer.value = "";
    txtCustomerID.value = "";
    txtRefNo.value = "";
    txtRefID.value = "";
    hidRefNo.value = "";
    hidRefID.value = "";
    hidCustomer.value = "";
    hidCustomerID.value = "";
    
    postBackHiddenField(pageCtrlBaseStr + 'hidAgainstChange');
    
}


function ValidateRefNO()
{
    fnElements();
    
    txt_Param=document.getElementById(pageCtrlBaseStr + "usrctrlRefNO_webfnparam");
    
    var JobTypeID = 0;
            
    if(hidJobcardJobType.value.toUpperCase()=="REQUIRED")
    {
        if(cboJobType.value == "-1")
        {
            alert("Enter valid Job Type");
            return false;
        }
        else
            JobTypeID = cboJobType.value;
    }
    
    if (txtCustomerID.value=="")
        txt_Param.value=",'" + txtDate.value + "',0," + cboAgainst.value + "," + JobTypeID;
    else
        txt_Param.value=",'" + txtDate.value + "',"+ txtCustomerID.value + "," + cboAgainst.value + "," + JobTypeID;
    
    
//    if(trimAll(txtRefNo.value)!="")
//    {
//        fnSelectRefNo();
//    }
        
    return true;
}

function fnSelectRefNo()
{
    fnElements();
    
    if(trimAll(txtRefNo.value)!="")
    {
        var strSplit = txtRefID.value.split(",");
        
        if(strSplit.length > 1)
        {
            txtRefID.value = strSplit[0];
            
            if(hidJobcardVsCustomer.value.toUpperCase() == "ONE")
            {
                txtCustomer.value = strSplit[1];
                txtCustomerID.value = strSplit[2];
            }
            
            hidRefNo.value = txtRefNo.value; 
            hidRefID.value = txtRefID.value;
            hidCustomer.value = strSplit[1];
            hidCustomerID.value = strSplit[2];
        }
        else
        {
            txtCustomer.value = "";
            txtCustomerID.value = "";
            txtRefNo.value = "";
            txtRefID.value = "";
            hidRefNo.value = "";
            hidRefID.value = "";
            hidCustomer.value = "";
            hidCustomerID.value = "";
        
        }
        
        postBackHiddenField(ctrlBasestr+"hidFillRefInfo");
    }
}

//Nathan - 8-Jul-2011

////////////function fnclear()
////////////{
////////////    fnElements();
////////////    
////////////    
//////////////    hidPreparedUser.value = "";
////////////    txtPreparedUser.value = "";
//////////////    hidPreparedUserID.value = "";
////////////    txtPreparedUserID.value = "";

//////////////    hidApprovedUser.value = ""; 
////////////    txtApprovedUser.value = ""; 
//////////////    hidApprovedUserID  = "";
////////////    txtApprovedUserID.value="";
////////////    cboAgainst.value = "3";
////////////    txtCustomer.value = "";
////////////    txtCustomerID.value = "";
////////////    txtRefNo.value = "";
////////////    txtRefID.value = "";
////////////    hidRefNo.value = "";
////////////    hidRefID.value = "";
////////////    hidCustomer.value = "";
////////////    hidCustomerID.value = "";
////////////    panelVNO.style.display="none";
////////////    document.getElementById(pageCtrlBaseStr+"usrctrlRefNo_lstitems").disabled=false;
////////////}

//Nathan - 8-Jul-2011

function fnBaseItemChange()
{
    postBackHiddenField(ctrlBasestr+"hidFillRMGrid");
}

function fnDisValidate(txtPackQty)
{   
  if(trimAll(txtPackQty.value)!="")
  {
    txtPackQty.value=custRound(txtPackQty.value,2);
  }
  postBackHiddenField(ctrlBasestr+"hidUpdatePkgPlan");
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

                        ModeFlag=true;
                        ModeF=1;
                        
                        var IsApproved;
                        var ApprovedDate;
                        var ApprovedBy;
                        
                        var strJobType = "";
                        if(hidJobcardJobType.value.toUpperCase() == "REQUIRED")
                            strJobType = cboJobType.value;
                            
                        
                        if(hidJobcardApproval.value.toUpperCase() == "AUTO APPROVAL")
                        {
                            IsApproved = true;
                            ApprovedDate = txtDate.value;
                            ApprovedBy = txtPreparedUserID.value;
                        }
                        else
                        {
                            IsApproved = chkIsApproved.checked;
                            ApprovedDate = txtApprovaldate.value;
                            ApprovedBy = txtApprovedUserID.value;
                        }
                        
                        strparam += fnconcat("BranchID" , OleDbTypeInteger  , "pBranchID",1);
                        strparam += fnconcat("Year" , OleDbTypeInteger  , "pYear",1);
                        strparam += fnconcat("JobTypeID" , OleDbTypeInteger  , strJobType,1);
                        strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                        strparam += fnconcat("Against" , OleDbTypeTinyInt  ,cboAgainst.value,1);
                        strparam += fnconcat("PreparedBy" , OleDbTypeInteger  ,txtPreparedUserID.value,1);
                        strparam += fnconcat("IsApproved" , OleDbTypeBoolean  , IsApproved,1);
                        if (IsApproved == true)
                            strparam += fnconcat("ApprovedDate" , OleDbTypeDBDate  , ApprovedDate,1);
                        else
                            strparam += fnconcat("ApprovedDate" , OleDbTypeDBDate  , "",1);
                       
                        strparam += fnconcat("ApprovedBy" , OleDbTypeInteger  , ApprovedBy,1);
                        strparam += fnconcat("CreatedOn" , OleDbTypeDate, "pCDT",1);
                        strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  , "pEID",1);
                        strparam += fnconcat("UpdatedOn" , OleDbTypeDate  , "",1);
                        strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  , "",1);
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , Reference.value,1);
                        strparam += fnconcat("JobID" , OleDbTypeBigInt  , "",0);
                        return strparam + "^" + hidQtyOverRide.value + "^" + hidSessionId.value;
                        break;
                     
                case "update":
                
                        ModeFlag=true;
                        ModeF=1;
                        
                        var IsApproved;
                        var ApprovedDate;
                        var ApprovedBy;
                        
                        var strJobType = "";
                        if(hidJobcardJobType.value.toUpperCase() == "REQUIRED")
                            strJobType = cboJobType.value;
                            
                        if(hidJobcardApproval.value.toUpperCase() == "AUTO APPROVAL")
                        {
                            IsApproved = true;
                            ApprovedDate = txtDate.value;
                            ApprovedBy = txtPreparedUserID.value;
                        }
                        else
                        {
                            IsApproved = chkIsApproved.checked;
                            ApprovedDate = txtApprovaldate.value;
                            ApprovedBy = txtApprovedUserID.value;
                        }
                    
                        
                        strparam += fnconcat("BranchID" , OleDbTypeInteger  , "pBranchID",1);
                        strparam += fnconcat("Year" , OleDbTypeInteger  , "pYear",1);
                        strparam += fnconcat("JobTypeID" , OleDbTypeInteger  , strJobType,1);
                        strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                        strparam += fnconcat("Against" , OleDbTypeTinyInt  ,cboAgainst.value,1);
                        strparam += fnconcat("PreparedBy" , OleDbTypeInteger  ,txtPreparedUserID.value,1);
                        strparam += fnconcat("IsApproved" , OleDbTypeBoolean  , IsApproved,1);   
                        if (IsApproved == true)
                            strparam += fnconcat("ApprovedDate" , OleDbTypeDBDate  , ApprovedDate,1);
                        else
                            strparam += fnconcat("ApprovedDate" , OleDbTypeDBDate  , "",1);
                            
                        strparam += fnconcat("ApprovedBy" , OleDbTypeInteger  , ApprovedBy,1);
                        strparam += fnconcat("CreatedOn" , OleDbTypeDate, "",1);
                        strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  , "",1);
                        strparam += fnconcat("UpdatedOn" , OleDbTypeDate  , "pCDT",1);
                        strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  , "pEID",1);
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , Reference.value,1);
                        strparam += fnconcat("JobID" , OleDbTypeBigInt  , hidid.value,0);
                        return strparam + "^" + hidQtyOverRide.value + "^" + txtJCNO.value + "^" + hidSessionId.value;
                        break;

                case "delete":
                    ModeFlag=true;
                    strparam = fnconcat("JobID", OleDbTypeBigInt, hidid.value, 0);
                    return strparam + "^" + txtJCNO.value + "^" + hidSessionId.value;
                    break;
                case "Search":
                    return "../Search/Search2005INSTR.aspx?tgnm=sr_JobCard";
                    break;
                case "clear":
                    strparam = hidSessionId.value;
                return strparam;
                break;                                    
                    
                case "Report":
                    window.open("../Reports/Rp_Manufacture_jobcard.aspx");
                    break;
                case "print":
                    //Stage Plan Grid ->Selvakumar-19-Jun-2012
                   
                    var Stage = "";
                    var StageSplit;
                    var StageFlag = 0;
                    fnElements();                    
                    var lblMsg=document.getElementById("lblmsg");
                    
//                    if (hidPrint.value == "1" )
//                    {
//                    for (i = 0; i < gv_StagPlan.rows.length; i++) {
//                    }
////                        if (trimAll(gv_StagPlan.rows(i).cells(3).innerText) != "") {
////                            if (Stage == "")
////                                Stage += gv_StagPlan.rows(i).cells(3).innerText;
////                            else
////                                Stage += "," + gv_StagPlan.rows(i).cells(3).innerText;
////                        }
////                    }
////                    StageSplit = Stage.split(",");
////                    for (j = 0; j < StageSplit.length - 1; j++) {
////                        for (k = j + 1; k < StageSplit.length ; k++) {
////                            if (StageSplit[j] != StageSplit[k]) {
////                                StageFlag = 1;
////                                break;
////                            }
////                        }
////                        if (StageFlag == 1)
////                            break;
////                    }
//                      
//                      if(cboBaseItems.value == "-1")
//                      {
//                          StageFlag =1;
//                      }
//                      else
//                      {
//                        StageFlag=0;
//                      }
//                      
//                    //window.open("../Reports/RP_JobCard_Report.aspx?ID="+hidid.value);
//                    if (StageFlag == 1)
//                        window.open("../Reports/RP_JobCardNewPopup.aspx?ID=" + hidid.value, "", "width=150,height=50,left=500,top=600");
//                    else
////                        window.open("../Reports/RP_JobCardNewPrint.aspx?ID=" + hidid.value + "&StageID=" + StageSplit[0]);
//                           window.open("../Reports/RP_JobCardNewPrint.aspx?ID=" + hidid.value ); 
//                    break;
//                    }
//                    else
//                    {
//                      alert("There is no Stage");
//                    }

                      JobCardService.GetStageRows(hidid.value,fnPrintPopUp);
                     
//                      if (hidPrint.value == "2")
//                      {
//                         window.open("../Reports/RP_JobCardNewPopup.aspx?ID=" + hidid.value, "", "width=150,height=50,left=500,top=600");
//                      }
//                      else if(hidPrint.value == "1")
//                      {
//                      window.open("../Reports/RP_JobCardNewPrint.aspx?ID=" + hidid.value ); 
//                      }
//                      else
//                      {
//                        alert("There is no Stage");
//                      }
            }

}

function fnFindStage(result)
{
    fnElements();
    if(result!="")
    {
        window.open("../Reports/RP_JobCardNewPrint.aspx?ID="+ hidid.value+"&StageID="+ result);
    }
} 
       
function fnInsert(result)
{ 
    var lblMsg=document.getElementById("lblmsg");
    
    var divaadd=document.getElementById("divadd");
    document.getElementById("lblAlertMsg").innerText="";
    
    if(result== -1  ||  result==-100)
    {
        divadd.style.display ="table-cell";
        fnDisErr("Job Card",result, "Insertion", "Inserted" ,lblMsg );
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var strSplit = result.split(":");
            result = strSplit[0];
    
            if(strSplit.length > 1)
            {
                lblMsg.innerHTML ="<b>Job Card : "+ strSplit[1]+ " </b>  Successfully Saved.\n";
                txtJCNO.value = strSplit[1];
                hidid.value =  strSplit[0];
                fnclear();
                fnAddctrlSetting();
                fnPrintDisable();
                fnRMchkboxDisable();
                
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
    fnElements();
    
    lblMsg=document.getElementById("lblmsg");
    var divamod=document.getElementById("divmod");
    document.getElementById("lblAlertMsg").innerText="";

    if(result=="1")
    {
        fnDisErr("Job Card", result, "Updation", "Updated",lblMsg  );
        fnclear();
        fnctrlSetting();
        fnPrintDisable();
        fnRMchkboxDisable();
    }
    else if(result== -1  ||  result==-100)
    {
        divamod.style.display ="table-cell";
        fnDisErr("Job Card", result, "Updation", "Updated",lblMsg  );
    }
    else
    {
        divamod.style.display ="table-cell";
        lblMsg.innerText=result;
    }
}


function fnDelete(result)
{
    lblMsg=document.getElementById("lblmsg");
    document.getElementById("lblAlertMsg").innerText="";
    
    fnDelDisErr("Job Card", result, "Deletion", "Deleted",lblMsg  );
    fnclear();
    fnctrlSetting();
    fnRMchkboxDisable();
}

    
function fnclear()
{    

    fnElements();
    fnGridElements();
    if(ModeFlag==true) 
    {
        cboAgainst.disabled = true;
        if(hidJobcardJobType.value.toUpperCase()=="REQUIRED")
            cboJobType.disabled = true;
            
        txtRefNo.disabled = true;
        txtRefID.disabled = true;
        txtCustomer.disabled = true;
        txtCustomerID.disabled = true;
        
////        txtApprovedUser.disabled = true;
////        txtApprovedUserID.disabled = true;
        txtPreparedUser.disabled = true;
        txtPreparedUserID.disabled = true;
        
////        txtApprovaldate.disabled = true;
////        chkIsApproved.disabled = true;
        
        cboBaseItems.disabled = true;
        
        if(grdPackingPlan != null)
            grdPackingPlan.disabled = true;
        
        divdt.style.display = "none";
        divApp.style.display = "none";
        
    }
    
    if(ModeFlag==false) 
    {
        ////sathish
        window.open('../Manufacture/TN_JobCard.aspx','_self')
        return;
                
        hidid.value="0";
        //cboAgainst.value = 3;
        txtJCNO.value = "";
    
        if(hidJobcardJobType.value.toUpperCase()=="REQUIRED")
            cboJobType.value = -1;
            
        txtDate.value = hidDate.value;    
        txtRefNo.value = "";
        txtRefID.value = "";
        
        txtCustomer.value = "";
        txtCustomerID.value = "";
        
        Against_Change();
        
        txtApprovedUser.value = "";
        txtApprovedUserID.value = "";
        txtPreparedUser.value = hidLoginName.value;
        txtPreparedUserID.value = hidLoginID.value;
        
        txtApprovaldate.value = "";
        chkIsApproved.checked = false;
        if (hidApproval.value == "1")
            chkIsApproved.disabled = false;
        
        hidRefNo.value = "";
        hidRefID.value = "";
        hidCustomer.value = "";
        hidCustomerID.value = "";
        cboBaseItems.value = -1; 
        
        cboAgainst.disabled = false;
        if(hidJobcardJobType.value.toUpperCase()=="REQUIRED")
            cboJobType.disabled = false;
            
        txtRefNo.disabled = false;
        txtRefID.disabled = false;
        txtCustomer.disabled = false;
        txtCustomerID.disabled = false;
        
////        txtApprovedUser.disabled = false;
////        txtApprovedUserID.disabled = false;
        
        if(hidIsSupervisor.value.toUpperCase() == "TRUE")
        {
            txtPreparedUser.disabled = false;
            txtPreparedUserID.disabled = false;
        }
        
//        txtApprovaldate.disabled = false;
////        chkIsApproved.disabled = false;
        
        cboBaseItems.disabled = false;
        
        if(grdPackingPlan != null)
            grdPackingPlan.diabled = false;
        
        divdt.style.display = "table-cell";
        divApp.style.display = "none";
//        fnusctrl_Clear();
        
        postBackHiddenField(ctrlBasestr+"hid_SessClear");
        return;
    }

    //Items Grid
    var  GridItemsBtnAdd =document.getElementById(ctrlstrItemsgrid + "GridView_btnAdd");
   
    GridPartNoPopupBtn.disabled=true;
    if(GridItemsBtnAdd!=null)
    GridItemsBtnAdd.style.display="none";

    var GridItemsBtnUpdate =document.getElementById( ctrlstrItemsgrid + "GridView_btnUpdate");
    if(GridItemsBtnUpdate!=null)
    GridItemsBtnUpdate.style.display="none";

    var GridItemsBtnClear=document.getElementById( ctrlstrItemsgrid + "btnClear");
    if(GridItemsBtnClear!=null)
    GridItemsBtnClear.style.display="none";

    
    for(i=0;i<gv_ItemsGrid.rows.length;i++)
    {
        gv_ItemsGrid.rows[i].cells[gv_ItemsGrid.rows[i].cells.length-1].style.display="none";
        gv_ItemsGrid.rows[i].cells[gv_ItemsGrid.rows[i].cells.length-2].style.display="none";
    }
    gv_ItemsGrid.disabled=true;
    
    
    //Raw Material Grid
    var  GridRMBtnAdd =document.getElementById(ctrlstrRMgrid + "GridView_btnAdd");
    if(GridRMBtnAdd!=null)
    GridRMBtnAdd.style.display="none";

    var GridRMBtnUpdate =document.getElementById( ctrlstrRMgrid + "GridView_btnUpdate");
    if(GridRMBtnUpdate!=null)
    GridRMBtnUpdate.style.display="none";

    var GridRMBtnClear=document.getElementById( ctrlstrRMgrid + "btnClear");
    if(GridRMBtnClear!=null)
    GridRMBtnClear.style.display="none";
    
    for(i=0;i<gv_RMGrid.rows.length;i++)
    {
        gv_RMGrid.rows[i].cells[gv_RMGrid.rows[i].cells.length-1].style.display="none";
        gv_RMGrid.rows[i].cells[gv_RMGrid.rows[i].cells.length-2].style.display="none";
    }
    gv_RMGrid.disabled=true;
    
    
    
    //Stage Plan Grid
    var  GridStageBtnAdd =document.getElementById(ctrlstrStagegrid + "GridView_btnAdd");
    if(GridStageBtnAdd!=null)
    GridStageBtnAdd.style.display="none";

    var GridStageBtnUpdate =document.getElementById( ctrlstrStagegrid + "GridView_btnUpdate");
    if(GridStageBtnUpdate!=null)
    GridStageBtnUpdate.style.display="none";

    var GridStageBtnClear=document.getElementById( ctrlstrStagegrid + "btnClear");
    if(GridStageBtnClear!=null)
    GridStageBtnClear.style.display="none";
    
    for(i=0;i<gv_StagPlan.rows.length;i++)
    {
        gv_StagPlan.rows[i].cells[gv_StagPlan.rows[i].cells.length-1].style.display="none";
        gv_StagPlan.rows[i].cells[gv_StagPlan.rows[i].cells.length-2].style.display="none";
    }
    gv_StagPlan.disabled=true;
    
    var divaadd=document.getElementById("divadd");
    divadd.style.display ="table-cell";
    
    fnusctrl_Clear();
    
    btnCopyItems.disabled= true;
    cklCopyItems.disbled =true;
}


function EnableAppCtrls()
{
    fnElements();

    if(chkIsApproved.checked == true)
    {
       if(hidIsSupervisor.value.toUpperCase() == "TRUE")
       {
            txtApprovedUser.disabled=false;
            txtApprovedUserID.disabled = false;
            txtApprovedListItem.disabled = false;
       txtApprovaldate.value = hidDate.value;
       txtApprovedUser.value = hidLoginName.value;
       txtApprovedUserID.value = hidLoginID.value;
       divApp.style.display = "table-cell";
       btnAppDate.disabled=false;
       }
       else
       {
         txtApprovedUser.disabled=false;
            txtApprovedUserID.disabled = false;
            txtApprovedListItem.disabled = false;
       txtApprovaldate.value = hidDate.value;
       txtApprovedUser.value = hidLoginName.value;
       txtApprovedUserID.value = hidLoginID.value;
       divApp.style.display = "table-cell";
       }
    }
    else
    {
       txtApprovedUser.disabled=true;
       txtApprovedUserID.disabled = true;
       txtApprovedListItem.disabled = true;
       txtApprovedUser.value = "";
       txtApprovedUserID.value = "";
       txtApprovaldate.value = "";
       divApp.style.display = "none";
    }
}

function ResetAppCtrls(intEnable)
{
    fnElements();

    if(intEnable==1)
    {
       txtApprovedUser.disabled=false;  
       chkIsApproved.disabled=false;
       //txtApprovedUserListItem.disabled = false;
       if(hidIsSupervisor.value.toUpperCase() == "TRUE")
       {
       btnAppDate.disabled = false;
       }
       else
       {
       btnAppDate.disabled = true;
       }
    }
    else if(intEnable==2)
    {
       chkIsApproved.disabled=true;
       txtApprovedUser.disabled=true;
       if(hidIsSupervisor.value.toUpperCase() == "TRUE")
       {
       btnAppDate.disabled = false;
       }
       else
       {
       btnAppDate.disabled = true;
       }
       //txtApprovedUserListItem.disabled = true;
    }
    else
    {
       txtApprovedUser.disabled=true;
       if(hidIsSupervisor.value.toUpperCase() == "TRUE")
       {
       btnAppDate.disabled = false;
       }
       else
       {
       btnAppDate.disabled = true;
       }
       //txtApprovedUserListItem.disabled = true;
    }
}


function fnChangeJobType()
{
    fnElements();
    panelVNO.style.display="none";
    if(trimAll(cboJobType.value)!="-1")
    {
        panelVNO.style.display="table-cell";
//            strParam=fnconcat("JobTypeID",OleDbTypeInteger,cboJobType.value,0)
        fnCallWS("JobCardService",cboJobType.value,"LastVno_Type","retLastVNo") 
    }
    Against_Change();
////    postBackHiddenField(pageCtrlBaseStr + 'hidAgainstChange');
    //postBackHiddenField(ctrlBasestr+"hidFillPropertyGroup");
}

function retLastVNo(result)
{
    fnElements();
    lblLastJobCardNO.innerText=result;
}


function fnClick(linkIndex)
{
    fnElements();
    
    if(hidid.value == "0")
    {
        alert('Job does not exist.');
        return false;
    }
        
       
    if(linkIndex=="1")
        window.location.href="../Manufacture/TN_JobCard.aspx?id="+ hidid.value;
    if(linkIndex=="2")
        window.location.href = "../Manufacture/TN_ProductionDetails.aspx?id=" + hidid.value;
    if(linkIndex=="3")
        window.location.href = "../Manufacture/TN_MfgJob_Completion.aspx?id=" + hidid.value;
}

function fnRMchkboxDisable()
{

 gvdRMSummary = document.getElementById(pageCtrlBaseStr+"grdRMSummaryGrid");
 var i;
 var chkIsAppSubJob;
 var strPrefix;
   for(i=1;i<gvdRMSummary.rows.length;i++)
   {
    if((i+1)<10)
     strPrefix = "grdRMSummaryGrid_ctl0";
    else
     strPrefix = "grdRMSummaryGrid_ctl";
     
     chkIsAppSubJob =  document.getElementById(pageCtrlBaseStr+strPrefix+(i+1)+"_chkIsAppSubJob");
     chkIsAppSubJob.disabled = true; 
   }
}

function fnPrintPopUp(stages)
{ 
                      
                      if (stages >= "2")
                      {
                         window.open("../Reports/RP_JobCardNewPopup.aspx?ID=" + hidid.value, "", "width=150,height=50,left=500,top=600");
                      }
                      else if(stages == "1")
                      {
                      window.open("../Reports/RP_JobCardNewPrint.aspx?ID=" + hidid.value ); 
                      }
                      else
                      {
                        alert("There is no Stage");
                      }
}
