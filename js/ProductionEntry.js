
// JScript File
var strService="ProductionEntryService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";

var ModeF="";

var txtVno;
var txtDate;
var cboDepartment;
var cboShift;
var cboResource;
//var cboOperator;
var hidDate;
var hidyear;
var hidqtyoverride;
var gv_ID;
var GridView_btnAdd;
var hidPEID;
var btn_item;
var usrctrlOperator;
var usrctrlOperator_id;
var hidOperatorID;

function fnservice()
{
    return strService;
}

function fnElements()
{
    txtVno=document.getElementById(pageCtrlBaseStr+"txtVNo");
    txtDate=document.getElementById(pageCtrlBaseStr+"txtreqdt");
    cboDepartment=document.getElementById(pageCtrlBaseStr+"cboDepartment");
    cboShift=document.getElementById(pageCtrlBaseStr+"cboShift");
    cboResource=document.getElementById(pageCtrlBaseStr+"cboResource");
    //cboOperator=document.getElementById(pageCtrlBaseStr+"cboOperator");
    hidDate=document.getElementById(pageCtrlBaseStr+"hidDate");
    hidyear=document.getElementById(pageCtrlBaseStr+"hidyear");
    hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");
    hidPEID=document.getElementById(pageCtrlBaseStr+"hidPEID");

    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    GridView_btnAdd=document.getElementById(pageCtrlStr+"GridView_btnAdd");
    btn_item=document.getElementById(PageGridCtrl+"btn_item");
    
    usrctrlOperator=document.getElementById(pageCtrlBaseStr+"usrctrlOperator_txtsearch");
    usrctrlOperator_id=document.getElementById(pageCtrlBaseStr+"usrctrlOperator_id");
    hidOperatorID = document.getElementById(pageCtrlBaseStr + "hidOperatorID");
    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
}

function fnvalidate()
{
    fnElements();
    var strErrMsg="";
    
    if(trimAll(txtDate.value)=="")
    {
        strErrMsg = "Date \n";
    }
    
    if(trimAll(hidDate.value)!="" && trimAll(txtDate.value)!="" ) 
    if(fnCompareDt(txtDate.value,hidDate.value)==1)
        strErrMsg+="Production Entry Date should be <= to Current Date\n";
    else
    {
        var strErrdt=fnChkFinDate(txtDate.value,"Production Entry");
        if(strErrdt!="1")
        strErrMsg +=strErrdt;
    }
    
    if(trimAll(cboDepartment.value)=="-1")
    {
        strErrMsg += "Department \n";
    }
    
    if(trimAll(cboShift.value)=="-1")
    {
        strErrMsg += "Shift \n";
    }
    
//    if(trimAll(cboOperator.value)=="-1")
//    {
//        strErrMsg += "Operator \n";
//    }

    if(trimAll(usrctrlOperator_id.value)=="")
    {
        strErrMsg += "Operator \n";
    }
    
    if(trimAll(cboResource.value)=="-1")
    {
        strErrMsg += "Resource \n";
    }
    

    if(gv_ID.rows.length<=1 || gv_ID==null )
    {
        strErrMsg+="Production Entry Details  \n";
    }
    
    if(strErrMsg!="")
    {
        alert("Enter Valid Data for \n" + strErrMsg);
        return false;
    }
    else
        return true;
    
}

//function fnclear()
//{
//    fnElements();

//    txtDate.value=hidDate.value;      
//    cboDepartment.value="-1";
//    cboShift.value="-1";
//    cboResource.value="-1";
//    //cboOperator.value="-1";
//    usrctrlOperator.value="";
//    usrctrlOperator_id.value="";
//    hidOperatorID.value="";
//    
//    postBackHiddenField(pageCtrlBaseStr+"hidSessclr");

//}

function CallWebMethod(methodType)
{
    lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText ="";

    var stractive=true;
    var strinactive=false;
    var strparam="";
    
    fnElements();

        switch(methodType)
        {
            case "insert":
                if(updateChecking()==true)
                { 
                    ModeFlag=true;

                    strparam = fnconcat("ProductionEntryID" , OleDbTypeBigInt,0,1);
                    strparam += fnconcat("BranchID", OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year",OleDbTypeInteger  , hidyear.value,1);
                    strparam += fnconcat("Date",OleDbTypeDBDate  , txtDate.value,1);
                    
                    if(cboShift.value=="-1")
                        strparam += fnconcat("ShiftID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("ShiftID" , OleDbTypeInteger  , cboShift.value,1);
                    
                    if(cboResource.value=="-1")
                        strparam += fnconcat("MachineID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("MachineID" , OleDbTypeInteger  , cboResource.value,1);
                    
//                    if(cboOperator.value=="-1")
//                        strparam += fnconcat("OperatorID" , OleDbTypeInteger  ,"",1);
//                    else
//                        strparam += fnconcat("OperatorID" , OleDbTypeInteger  , cboOperator.value,1);

                     strparam += fnconcat("OperatorID" , OleDbTypeInteger  , usrctrlOperator_id.value,1);
                       
                    if(cboDepartment.value=="-1")
                        strparam += fnconcat("DepartmentID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("DepartmentID" , OleDbTypeInteger  , cboDepartment.value,1);
                    
                    strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                    strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger ,"EID",0);
                    return strparam + "^" + hidSessionId.value;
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

                    strparam = fnconcat("ProductionEntryID" , OleDbTypeBigInt  ,hidPEID.value,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hidyear.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                    
                    if(cboShift.value=="-1")
                        strparam += fnconcat("ShiftID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("ShiftID" , OleDbTypeInteger  , cboShift.value,1);
                    
                    if(cboResource.value=="-1")
                        strparam += fnconcat("MachineID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("MachineID" , OleDbTypeInteger  , cboResource.value,1);
                    
//                    if(cboOperator.value=="-1")
//                        strparam += fnconcat("OperatorID" , OleDbTypeInteger  ,"",1);
//                    else
//                        strparam += fnconcat("OperatorID" , OleDbTypeInteger  , cboOperator.value,1);

                    strparam += fnconcat("OperatorID" , OleDbTypeInteger  , usrctrlOperator_id.value,1);
                        
                    if(cboDepartment.value=="-1")
                        strparam += fnconcat("DepartmentID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("DepartmentID" , OleDbTypeInteger  , cboDepartment.value,1);
                    
                    strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                    strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger ,"EID",0);
                    return strparam + "^" + txtVno.value + "^" + hidSessionId.value;
                    break;
                }
                else
                {
                    alert("Update the Grid Details");
                    return "";
                }   

            case "delete":
                ModeFlag=true;
                strparam = fnconcat("ProductionEntryID" , OleDbTypeInteger  ,hidPEID.value,0);
                return strparam + "^" + txtVno.value + "^" + hidSessionId.value;
                break;

            case "Search":
                return "../Search/Search2005.aspx?tgnm=sr_ProductionEntry";
                break;
            case "Report":
                 window.open("../Reports/Rp_Manufacture_ProductionEntry.aspx");
                 break;
            case "print":
                window.open("../Reports/RP_ProductionEntry.aspx?ID=" + hidPEID.value);
                break;
            case "clear":
                return hidSessionId.value;
                break;
        }
}

function updateChecking()
{
    fnGetGridElements();
    if(trimAll(txtItem.value)=="")
        return true;
    else
        return false;
}
function  fnFormatGrid()
{
}

function fnGeneral()
{
}

function fnInsert(result)
{
    
    var lblMsg=document.getElementById("lblmsg");
    var divaadd=document.getElementById("divadd");
        document.getElementById("lblAlertMsg").innerText="";
        
    if(result== -1  ||  result==-100)
    {
        divadd.style.display ="table-cell"; 
        if(result!="-1")
            fnDisErr("Production Entry Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
        else
            fnDisErr("Production Entry Details:",result, "Insertion", "Inserted" ,lblMsg );
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
        var spissnoid= result.split(":");
            if(fnIsValidNumber(spissnoid[1])==true)
            {
            txt_VNO=document.getElementById(pageCtrlBaseStr+"txtVNo");   
            txt_VNO.value = spissnoid[1];
            hidPEID.value = spissnoid[0];
            lblMsg.innerHTML ="<b>New Production Entry Details :"+ spissnoid[1]+ " </b>  Successfully Saved."
//            var hid_popup=document.getElementById(ctrlBasestr+"HidPopUp");
//                if(hid_popup.value>"0")
//                {
////                        self.close();
////                        window.opener.fnrefresh();
//                }
                fnclear();
                fnAddctrlSetting();
//                 fnPrintDisable();
            }
            else
            {
                lblMsg.innerText=result;
                divadd.style.display ="table-cell";
            }
        }
        else
        {
            lblMsg.innerText=result;
            divadd.style.display ="table-cell";
        }
    }
}




function fnclear()
{
    
    fnElements();
    
    lblMsg=document.getElementById(pageCtrlBaseStr+"lblmsg");
    lblerrmsg=document.getElementById(pageCtrlStr+"lblerrmsg");
    lblerrmsg.innerText="";
    
    if(ModeFlag==true) 
    {
        var  GridBtnAdd =document.getElementById(pageCtrlStr + "GridView_btnAdd");
        GridBtnAdd.style.display="none";
        var GridBtnClear=document.getElementById(pageCtrlStr + "btnClear");
        GridBtnClear.style.display="none";
        //btn_item.style.display="none";


        for(i=0;i<gv_ID.rows.length;i++)
        {
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
        }

        gv_ID.disabled=true;
        cboDepartment.disabled=true;
        cboResource.disabled=true;
        cboShift.disabled=true;
        //cboOperator.disabled=true;
        usrctrlOperator.disabled=true;
        txtVno.value="";
    }

    if(ModeFlag==false) 
    {
        txtVno.value="";
        txtDate.value="";
        txtDate.value=hidDate.value;
        
        cboDepartment.value="-1";
        cboDepartment.disabled=false;

        cboShift.value="-1";
        cboShift.disabled=false;
        
        cboResource.value="-1";
        cboResource.disabled=false;
        
        usrctrlOperator.disabled=false;
        
//        cboOperator.value="-1";
//        cboOperator.disabled=false;

        usrctrlOperator.value="";
        usrctrlOperator_id.value="";
        hidOperatorID.value="";

        
        hidPEID.value=0;

        var divaadd=document.getElementById("divadd");
        divaadd.style.display ="table-cell";

        //btn_item.style.display="none";
        for(i=0;i<gv_ID.rows.length;i++)
        {
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
        }
        gv_ID.disabled=true;
//        fnusctrl_Clear();
       var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
            si_mode="0";
        if( ModeF!=1)
        {
        }
        lblMsg=document.getElementById("lblmsg");
        lblMsg.style.display ="none";
        postBackHiddenField(pageCtrlBaseStr+"hidSessclr");
    }
    fnusctrl_Clear();
}


function fnUpdate(result)
{
    lblMsg=document.getElementById("lblmsg");
    var divamod=document.getElementById("divmod");
    document.getElementById("lblAlertMsg").innerText="";

    if(result== -1  ||  result==-100)
    {
        divamod.style.display ="table-cell";
        fnDisErr("Production Entry Details", result, "Updation", "Updated",lblMsg);
        fnusrctrl_moddelBlock();
    }
    else
    {
        if(result=="1")
        {
            fnDisErr("Production Entry Details", result, "Updation", "Updated",lblMsg);
            fnclear();
            fnctrlSetting();
//             fnPrintDisable();
        }
        else
        {
            lblMsg.innerText=result;
            divamod.style.display ="table-cell";
        } 
    }
}

function fnDelete(result)
{
    lblMsg=document.getElementById("lblmsg");
    document.getElementById("lblAlertMsg").innerText="";
    fnDelDisErr("Production Entry Details", result, "Deletion", "Deleted",lblMsg);
     fnPrintDisable();
}

function fnValidateOperators()
{
    fnElements();
    
    var strErrMsg="";
    if(trimAll(txtDate.value)=="")
    {
        strErrMsg = "Voucher Date \n";
    }

    if(strErrMsg!="")
    {
    alert("Enter valid data for.\n"+strErrMsg);
    return false;
    }

    txt_Param = document.getElementById(pageCtrlBaseStr+"usrctrlOperator_webfnparam");
    txt_Param.value=",'" + txtDate.value+"'";
}

function fnSelectOperator()
{
    fnElements();
    hidOperatorID.value=usrctrlOperator_id.value;
}
