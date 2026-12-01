// JScript File
var strService="GoodsReceivedNoteService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_"; 

var txt_VNO;
var txt_Date;
var cbo_StockPoint;
var txt_Remarks;
var hid_year;
var hidID;
var hid_Date;
var hidqtyoverride;
var usrctrlReceivedBytxt;
var usrctrlReceivedBy_id;
var hidReceivedBy;
var lblMsg;
var cboReceivedType;
var lblStockPoint;


function fnservice()
{    
    return strService;
}

function fnElements()
{    
    txt_VNO = document.getElementById(pageCtrlBaseStr + "txtVNo");
    txt_Date=document.getElementById(pageCtrlBaseStr+"txtreqdt");
 
    cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
    lblStockPoint=document.getElementById(pageCtrlBaseStr+"lblStockPoint");
    cboReceivedType=document.getElementById(pageCtrlBaseStr+"cboReceivedType");
    //cbo_ReceivedBy=document.getElementById(pageCtrlBaseStr+"cboReceivedBy");
    txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    btn_item=document.getElementById(PageGridCtrl+"btn_item");

    hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
    hidID=document.getElementById(pageCtrlBaseStr+"hidID");
    hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");

    GridView_btnAdd=document.getElementById(pageCtrlStr+"GridView_btnAdd");
    //hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");

    usrctrlReceivedBytxt=document.getElementById(pageCtrlBaseStr+"usrctrlReceivedBy_txtsearch");
    usrctrlReceivedBy_id=document.getElementById(pageCtrlBaseStr+"usrctrlReceivedBy_id");
    usrctrlReceivedBy=document.getElementById(pageCtrlBaseStr+"usrctrlReceivedBy");

    hidReceivedBy=document.getElementById(pageCtrlBaseStr+"hidReceivedBy");
    hidqtyoverride = document.getElementById(pageCtrlBaseStr + "hidqtyoverride");
    hidSupervisor = document.getElementById(pageCtrlBaseStr + "hidSupervisor");
    lblMsg = document.getElementById("lblmsg");
    hidindex = document.getElementById(pageCtrlBaseStr + "HidSTkClear");
    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
}
    
function fnvalidate()
{
    fnElements();

    var strErrMsg="";

    if(trimAll(txt_Date.value)=="")
    {
        strErrMsg = "Date \n";
    }

    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="") 
    if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
        strErrMsg+="Finished Goods Receipt Note Date should be <= to Current Date\n";
    else
    {
        var strErrdt=fnChkFinDate(txt_Date.value,"Finished Goods Receipt");
        if(strErrdt!="1")
            strErrMsg +=strErrdt;
    }

    if((trimAll(cbo_StockPoint.value)=="-1" && cboReceivedType.value!="2"))
    {
        strErrMsg += "StockPoint \n";
    }

    //        if(trimAll(cbo_ReceivedBy.value)=="-1")
    //        {
    //            strErrMsg += "Received by \n";
    //        }
    
    if(trimAll(cboReceivedType.value)=="-1")
    {
        strErrMsg +="Received Type \n";
    }
    if(trimAll(usrctrlReceivedBy_id.value)=="")
    {
        strErrMsg += "Received by \n";
    }

    if(gv_ID.rows.length<=1 || gv_ID==null )
    {
        strErrMsg+="Finished Goods Receipt Details  \n";
    }

    if(strErrMsg!="")
    {
        alert("Enter Valid Data for \n" + strErrMsg);
        return false;
    }
    else
        return true;
}
    
function CallWebMethod(methodType)
{
    lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText ="";

    var strparam="";

    fnElements();

    switch(methodType)
    {
        case "insert":
            if(updateChecking()==true)
            { 
                ModeFlag=true;

                strparam = fnconcat("FGNID" , OleDbTypeBigInt,0,1);
                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);

                if(cbo_StockPoint.value=="-1")
                strparam += fnconcat("StockPointID" , OleDbTypeInteger  ,"",1);
                else
                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                
                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"pTotalQty",1);
                strparam += fnconcat("ReceivedBy" , OleDbTypeInteger  , usrctrlReceivedBy_id.value,1);
                strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                strparam += fnconcat("CreatedExecutiveID" , OleDbTypeInteger ,"EID",1);
                strparam += fnconcat("ReceivedType",OleDbTypeInteger ,cboReceivedType.value,0);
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
                ModeFlag=true;

                strparam = fnconcat("FGNID" , OleDbTypeBigInt,hidID.value,1);
                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);

                if(cbo_StockPoint.value=="-1")
                strparam += fnconcat("StockPointID" , OleDbTypeInteger  ,"",1);
                else
                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);

                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"pTotalQty",1);
                strparam += fnconcat("ReceivedBy" , OleDbTypeInteger  , usrctrlReceivedBy_id.value,1);
                strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                strparam += fnconcat("CreatedExecutiveID" , OleDbTypeInteger ,"EID",1);
                strparam += fnconcat("ReceivedType",OleDbTypeInteger ,cboReceivedType.value,0);
                return strparam + "^" + txt_VNO.value + "^" + hidqtyoverride.value + "^" + hidSessionId.value;
                break;
            }
            else
            {
                alert("Update the Grid Details");
                return "";
            }   

        case "delete":
            ModeFlag=true;
            strparam = fnconcat("FGNID" , OleDbTypeInteger  ,hidID.value,0);
            return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;
            break;

        case "Search":
        return "../Search/Search2005.aspx?tgnm=sr_FinishedGoodsReceipt";
        break;
        case "Report":
            window.open("../Reports/RP_Manufacture_FinishedGoodsReceipt.aspx");
            break;
        case "print":
            window.open("../Reports/RP_FinishedGoodsReceipt.aspx?id=" + hidID.value);
            break;
        case "clear":
            return hidSessionId.value;
            break;
    }
}
    
function updateChecking()
{
    fnGetGridElements();

    if(trimAll(txt_Item.value)=="")
        return true;
    else
        return false;
}
    
   
function fnFormatGrid()
{
}
    
function fnGeneral()
{
}
    
//    function fnload()
//    {
//    }
  
    
function fnValidateReceivedBy()
{
    fnElements();

    var strErrMsg="";
//////    if(trimAll(cbo_StockPoint.value)=="-1")
//////    {
//////        usrctrlReceivedBy.value = "";
//////        usrctrlReceivedBy_id.value="";
//////        hidReceivedBy.value="";
//////        strErrMsg = "Stock Point \n";
//////    }

//////    if(strErrMsg!="")
//////    {
//////        alert("Enter valid data for.\n"+strErrMsg);
//////        return false;
//////    }

//        txt_Param = document.getElementById(pageCtrlBaseStr+"usrctrlReceivedBy_webfnparam");
//        txt_Param.value="," + cbo_StockPoint.value;
    if(trimAll(cboReceivedType.value)!="2")
    {
        var strParam="";                    
        strParam =fnconcat("StockPointID" , OleDbTypeInteger  ,cbo_StockPoint.value,0);
    //        fnCallWS("GoodsReceivedNoteService",strParam,"fnReceivedBy",fnSelectReceivedBy)
        fnCallWS("GoodsReceivedNoteService", strParam, "fnReceivedBy", "fnSelectReceivedBy")
        cboReceivedType.disabled = false;
    }
   
}

function fnSelectReceivedBy(res)
{

    fnElements();
    var strItemDet;
    var strItems;
    
    strItemDet=res;
    strItems=strItemDet.split("^");
    
    if (hidID.value == "" || hidID.value =="0")
    {
        usrctrlReceivedBytxt.value = strItems[0];
        usrctrlReceivedBy_id.value=strItems[1];
        hidReceivedBy.value=usrctrlReceivedBy_id.value;
    }
    
    if (cboReceivedType.value == "2") 
        usrctrlReceivedBytxt.disabled = false;
    else
        if (hidSupervisor.value == "0")
        {
            usrctrlReceivedBytxt.disabled = true;
        }
        else
        {
            usrctrlReceivedBytxt.disabled = false;
        }
        
}

function fnInsert(result) {
   
    var lblMsg=document.getElementById("lblmsg");
    var divaadd=document.getElementById("divadd");
    document.getElementById("lblAlertMsg").innerText="";

    if(result== -1  ||  result==-100)
    {
        divadd.style.display ="table-cell"; 
        if(result!="-1")
        fnDisErr("Finished Goods Receipt: "+result, 1, " Insertion", "Inserted" ,lblMsg );
        else
        fnDisErr("Finished Goods Receipt: ",result, " Insertion", "Inserted" ,lblMsg );
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var spissnoid= result.split(":");
            if(fnIsValidNumber(spissnoid[1])==true)
            {

                txt_VNO = document.getElementById(pageCtrlBaseStr + "txtVNo");
                txt_VNO.value = spissnoid[1];
                hidID.value = spissnoid[0];
                lblMsg.innerText ="Finished Goods Receipt : " + spissnoid[1] + " Successfully Saved.";
                fnclear();
                fnAddctrlSetting();
                txt_VNO.value = spissnoid[1];
            }
            else
            {
                lblMsg.innerText=result;
            }
        }
        else
        {
            lblMsg.innerText=result;
            divadd.style.display ="table-cell";
        }
    }
}
    
function fnUpdate(result)
{
    
    lblMsg=document.getElementById("lblmsg");
    var divamod=document.getElementById("divmod");
    document.getElementById("lblAlertMsg").innerText="";
    var result1;
    result1 = result.split(":")
    result1 = result1[0]
    if(result1== -1  ||  result1==-100)
    {
        divamod.style.display ="table-cell";
        fnDisErr("Finished Goods Receipt", result1, "Updation", "Updated", lblMsg);
        fnusrctrl_moddelBlock();
    }
    else
    {
        if (parseInt(result1) >= "1")
        {
            fnDisErr("Finished Goods Receipt", result1, "Updation", "Updated", lblMsg);
            fnclear();
            fnctrlSetting();
        }
        else
        {
            lblMsg.innerText = result1;
            divamod.style.display ="table-cell";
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
//    lblMsg=document.getElementById("lblmsg");
    document.getElementById("lblAlertMsg").innerText="";
    fnDelDisErr("Finished Goods Receipt", result, "Deletion", "Deleted",lblMsg);
}


function cboReceivedTypeChange()
{

    
    fnElements();
    if (cboReceivedType.value== "2")
    {
        cbo_StockPoint.value="-1";
        cbo_StockPoint.style.display="none"; 
        lblStockPoint.style.display="none";
        
        usrctrlReceivedBytxt.value="";
        usrctrlReceivedBy_id.value = "";
        usrctrlReceivedBytxt.disabled = false;
        //        usrctrlReceivedBy.disabled = false;
        //hidindex.value = document.getElementById(pageCtrlBaseStr + "HidSTkClear").value;
        //if (hidindex.value != "") {

        //    hidindex.value = document.getElementById(pageCtrlBaseStr + "HidSTkClear").value;
        //    cbo_StockPoint.selectedIndex = hidindex.value;
        //    fnValidateReceivedBy()
        //}
        //else {
        //    cbo_StockPoint.value = -1;
        //}
        
    }
    else
    {
        usrctrlReceivedBytxt.value="";
        usrctrlReceivedBy_id.value = "";
        if (hidSupervisor.value == "0")
        {
            usrctrlReceivedBytxt.disabled = true;
        }
        else
        {
            usrctrlReceivedBytxt.disabled = false;
        }
//        usrctrlReceivedBy.disabled = true;
      //  cbo_StockPoint.value="-1";
        cbo_StockPoint.style.display="table-cell";
        lblStockPoint.style.display = "table-cell";
        hidindex.value = document.getElementById(pageCtrlBaseStr + "HidSTkClear").value;
        if (hidindex.value != "") {

            hidindex.value = document.getElementById(pageCtrlBaseStr + "HidSTkClear").value;
            cbo_StockPoint.selectedIndex = hidindex.value;
        }
        else {
            cbo_StockPoint.value = -1;
        }
        
    }
        
    postBackHiddenField(pageCtrlBaseStr+"hidSessclr");
}

function fnExecutiveAssign(result)
{
    var strid= result.split("~");
    var usrctrlReceivedBy_id=document.getElementById(pageCtrlBaseStr+"usrctrlReceivedBy_id");
    var usrctrlReceivedBytxt=document.getElementById(pageCtrlBaseStr+"usrctrlReceivedBy_txtsearch");
    usrctrlReceivedBy_id.value=strid[0];
    usrctrlReceivedBytxt.value=strid[1];
//    fnExecutiveselected();
   
}

function fnExecutiveselected()
{
    var strExecutive =document.getElementById(pageCtrlBaseStr+"usrctrlReceivedBy_txtsearch").value;
//    var strSplit=strExecutive.split("$")
//    var usrctrlReceivedBytxt= strSplit[0];
//    document.getElementById(pageCtrlBaseStr+"usrctrlReceivedBy_txtsearch").value=usrctrlReceivedBytxt;
}
    
function fnclear()
{
    
    fnElements();
    
//    lblMsg=document.getElementById(pageCtrlBaseStr+"lblmsg");
    lblerrmsg=document.getElementById(pageCtrlStr+"lblerrmsg");
    lblerrmsg.innerText="";
    
//    var lblMsg=document.getElementById("lblmsg");
//    lblMsg.innerText="";
    
    if(ModeFlag==true) 
    {
        var GridBtnAdd =document.getElementById(pageCtrlStr + "GridView_btnAdd");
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
        cbo_StockPoint.disabled = true;
        //hidindex.value = document.getElementById(ctrlstr + "HidSTkClear").value;
        //if (hidindex.value != "") {

        //    hidindex.value = document.getElementById(ctrlstr + "HidSTkClear").value;
        //    cbo_StockPoint.selectedIndex = hidindex.value;
        //}
        //else {
        //    cbo_StockPoint.value = -1;
        //}
        usrctrlReceivedBytxt.disabled=true;
        cboReceivedType.disabled=true;
    }

    if(ModeFlag==false) 
    {
        txt_Date.value="";
        txt_VNO.value="";
        txt_Date.value=hid_Date.value;
        
      //  cbo_StockPoint.value="-1";
        cboReceivedType.value="-1";
        cbo_StockPoint.disabled=false;
        cboReceivedType.disabled=false;
        txt_Remarks.value="";

        usrctrlReceivedBytxt.value="";
        usrctrlReceivedBy_id.value="";
        hidReceivedBy.value="";
        hidID.value=0;

        usrctrlReceivedBytxt.disabled = true;
      //  cbo_StockPoint.value="-1";
        cbo_StockPoint.style.display="table-cell";
        lblStockPoint.style.display="table-cell";
        cboReceivedType.disabled = false;
        var divaadd=document.getElementById("divadd");
        divaadd.style.display ="table-cell";
        hidindex.value = document.getElementById(pageCtrlBaseStr + "HidSTkClear").value;
        if (hidindex.value != "") {

            hidindex.value = document.getElementById(pageCtrlBaseStr + "HidSTkClear").value;
            cbo_StockPoint.selectedIndex = hidindex.value;
            fnValidateReceivedBy()
        }
        else {
            cbo_StockPoint.value = -1;
        }
        //btn_item.style.display="none";
        for(i=0;i<gv_ID.rows.length;i++)
        {
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
        }
        gv_ID.disabled=true;
        fnusctrl_Clear();
        
        var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
        si_mode.value="0";
//        if( ModeF!=1)
//        {
//        }
//        lblMsg=document.getElementById("lblmsg");
//        lblMsg.style.display ="none";
        postBackHiddenField(pageCtrlBaseStr+"hidSessclr");
    }
    fnusctrl_Clear();
}
   