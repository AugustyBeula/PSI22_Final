// JScript File
 
  var strService="StockModificationService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
 
  var txt_VNo;
  var txt_Date;
  var txt_Executive;
  var hid_Executiveid;
  var txt_AsOnDate;
  var hid_branch;
  var hid_finyear;
  var hid_SMNo;
  var gv_ID;
  var cbo_Branch;
  var cbo_StockPoint;
  var cbo_purpose;
  var txt_Narration;
//////  var btn_Item;
  var btnSearch;
  var btnNew;
  var hidqtyoverride;
  var txt_Reference;
  var btnAsOndt;
  var hid_Date;
  var divdate;
  var ModeFlag=true;
  var ModeF="";
  var hid_StockModiClear;
  var chkAuthorized;
  
  var HidPOQty;
  var HidPOPack;
  var HidPOScale;
  var pnlSerialNo;
  var grdSerialNo;
  var HidAllowedPOQty;
  var HidPackCount;
  var HidItemID;
  var HidPODetailID;
  var Hid_SNoType;
  var chkShowAllBatch;
  var lbl_DateValidation;
  var hidIsSuperVisor;
  var hidDateStatus;
  var HidPartNumber;

function fnservice()
{    
    return strService;
}
function fnElements()
{    
    txt_VNo=document.getElementById(pageCtrlBaseStr+"txtVNo");
    txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");

    txt_Executive=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch");
    txt_ExecutiveID=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id");
    hid_Executiveid=document.getElementById(pageCtrlBaseStr+"hidExecutiveid");
    txt_AsOnDate=document.getElementById(pageCtrlBaseStr+"txtAsOnDate");
    hid_branch=document.getElementById(pageCtrlBaseStr+"hidbranch");
    hid_finyear=document.getElementById(pageCtrlBaseStr+"hidfinyear");
    hid_SMNo=document.getElementById(pageCtrlBaseStr+"hidSMNo");
    cbo_Branch=document.getElementById(pageCtrlBaseStr+"cboBranch");
    cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
    cbo_purpose=document.getElementById(pageCtrlBaseStr+"cbopurpose");
    txt_Narration=document.getElementById(pageCtrlBaseStr+"txtNarration");
    txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
//////    btn_Item=document.getElementById(Gridctrlstr+"btn_Item");
    btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
    btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
    hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");
    btnAsOndt=document.getElementById(pageCtrlBaseStr+"btnAsOndt");
    hid_StockModiClear=document.getElementById(pageCtrlBaseStr+"hidStockModiClear");
    hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
    btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
    btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
    divdate=document.getElementById(pageCtrlBaseStr+"divdate");
    chkAuthorized=document.getElementById(pageCtrlBaseStr+"chkAuthorized");

    HidPOQty=document.getElementById(pageCtrlBaseStr+"HidPOQty");
    HidPOPack=document.getElementById(pageCtrlBaseStr+"HidPOPack");
    HidPOScale=document.getElementById(pageCtrlBaseStr+"HidPOScale");
    pnlSerialNo=document.getElementById(pageCtrlBaseStr+"pnlSerialNo");
    grdSerialNo=document.getElementById(pageCtrlBaseStr+"grdSerialNo");
    HidAllowedPOQty=document.getElementById(pageCtrlBaseStr+"HidAllowedPOQty");
    M_HidAllowedPOQty=document.getElementById(pageCtrlBaseStr+"M_HidAllowedPOQty");
    HidPackCount=document.getElementById(pageCtrlBaseStr+"HidPackCount");
    HidItemID=document.getElementById(pageCtrlBaseStr+"HidItemID");
    HidPartNumber=document.getElementById(pageCtrlBaseStr+"HidPartNumber");
    HidPODetailID=document.getElementById(pageCtrlBaseStr+"HidPODetailID");
    Hid_SNoType=document.getElementById(pageCtrlBaseStr+"Hid_SNoType");
    chkShowAllBatch=document.getElementById(pageCtrlBaseStr+"chkShowAllBatch");
    lbl_DateValidation=document.getElementById(pageCtrlBaseStr+"lblDateValidation");
    hidDateStatus=document.getElementById(pageCtrlBaseStr+"hidDateStatus");
    hidIsSuperVisor = document.getElementById(pageCtrlBaseStr + "hidIsSuperVisor");
    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
}

function fnvalidate()
{ 
    var strerrmsg="";
    if(fnRestrictSplChars()==false)
        return false;
    fnElements();
    lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText ="";

    if(trimAll(txt_Date.value)=="") 
        strerrmsg+="Date\n";

    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
        if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
            strerrmsg+="Stock Modification Date should be Less than or Equal to Current Date\n";
        else
        {
            var strErrdt=fnChkFinDate(txt_Date.value,"Stock Modification");
            if(strErrdt!="1")
                strerrmsg +=strErrdt;
        }

    if(trimAll(txt_ExecutiveID.value)=="")
    strerrmsg+="Executive\n";

    //            if(trimAll(cbo_Branch.value)=="-1") 
    //            strerrmsg+="Branch\n";

    if(cbo_StockPoint.value=="") 
        strerrmsg+="StockPoint\n";

    if(cbo_StockPoint.value=="-1" ) 
        strerrmsg+="StockPoint\n";
    
    if(trimAll(cbo_purpose.value)=="-1" || trimAll(cbo_StockPoint.value)=="") 
        strerrmsg+="Purpose\n";

    if(trimAll(txt_AsOnDate.value)=="")
        strerrmsg+="As On\n";

    if(trimAll(hid_Date.value)!="" && trimAll(txt_AsOnDate.value)!="" ) 
        if(fnCompareDt(txt_AsOnDate.value,hid_Date.value)==1)
            strerrmsg+="As On Date should be Less than or Equal to Current Date\n";
        else
        {
            var strErrdt=fnChkFinDate(txt_AsOnDate.value,"Stock Modification As on");
            if(strErrdt!="1")
                strerrmsg +=strErrdt;
        }

    if(gv_ID==null)
        strerrmsg+="Items Details\n";
    if (gv_ID!=null)
    {  
        if (gv_ID.rows.length<=1)
            strerrmsg+="Items Details\n";
    } 

    var tc= txt_Narration.value.length
    if(tc>1000) 
        strerrmsg+="Narration length should be with in 1000 Characters";

    var r;
    if(hidDateStatus.value=="1")
    {
        if (hidIsSuperVisor.value == "1")
        {
            r = confirm("Given Date is Holiday, Do you want to Proceed?")
            if(r==true)
                return true;
            else
            {
                hidIsSuperVisor.value="";
                hidDateStatus.value="";
                return false;
            }
        }
        else
        {
            hidIsSuperVisor.value="";
            hidDateStatus.value="";
            lblMsg.innerText=txt_Date.value + " is Holiday,Unable to Save this Voucher";
            return false;       
        }
    }
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        if(hidDateStatus.value=="")
        {
            var strParam="";        
            var strResult="";
            strParam +=fnconcat("Date" , OleDbTypeDBDate  ,txt_Date.value,0);        
            fnCallWS("SearchList",strParam,"fnVoucherDateValidation","fn_DateValidation")
        }
        else
        {
            hidIsSuperVisor.value="";
            hidDateStatus.value="";
            return true;
        }
    }
}

function fn_DateValidation(result)
{
    fnElements();
    hidDateStatus.value ="";
    hidIsSuperVisor.value ="";
        
    if(result.indexOf("^")!="-1")
    {
        var dateValid = result.split("^");
        lbl_DateValidation.innerText ="";
        if (dateValid[0] !="")
        {
            lbl_DateValidation.innerText = dateValid[0];
            lbl_DateValidation.className="error_msg";
        }
        
        var r;
        if(dateValid[1]=="1")
        {
            hidDateStatus.value="1";
            if (dateValid[2] == "True")
            {
                hidIsSuperVisor.value ="1";
            }
        }
    }
    else
    {
        lbl_DateValidation.innerText = result;
        lbl_DateValidation.className="msgDayInfo";
        hidDateStatus.value ="0";
        hidIsSuperVisor.value ="0";
    }
    
    if(parseInt(hid_SMNo.value)>0)
    {
        fnCall('update');
    }
    else
    {
        fnCall('insert');
    }
}
   
function fnExecutiveAssign(result)
{
    var strid= result.split(":");
    txt_ExecutiveID=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value=strid[0];
    txt_Executive=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value=strid[1];
    txt_ExecutiveID.value=strid[0];
    txt_Executive.value=strid[1];
    fnExecutiveselected();
}
   
   
function fnopenexecutive()              
{
    window.open("../Masters/Executive.aspx?id=0&name=" + document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value );   
}
   
function fnExecutiveSearch(flag)
{

    if(flag==1)
        window.open("../General/GN_ExecutivePopup.aspx?pathflag=1"); 
    if(flag==2)
        window.open("../Masters/Executive.aspx?id=0&name=" + document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value );   
    //  window.open("../Masters/Executive.aspx?popup=1"); 
    if(flag==3)
        window.open("../Masters/Item.aspx?popup=1"); 
}
  
function fnExecutiveselected()
{
    fnElements();
    fnclearboxes();
    if (gv_ID!=null)
    {  
        if (gv_ID.rows.length > 1)
        {
            txt_ExecutiveID.value = document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value;
        }   
        else
        {
            txt_ExecutiveID.value = document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value;
        }
    }
    txt_ExecutiveID.value = document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value;
    document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").focus();
//   postBackHiddenField(ctrlBasestr+"hid_SessionClear");
//   fnclearboxes();
}
        
        
function fnclearboxes()
{
    fnGetGridElements();
    txtPartnumber.value ="";
    txtItem.value ="";
    txtItemId.value ="0";
    txtCurStock.value ="";
    txtuom.value ="";
    txtuomid.value="0";
    txt_Qty.value="";
    txt_ModQty.value="";
    txtUOMScale.value="";
    txtDelFlg.value="0";
    txt_SerialNoName.value="";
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
            ModeF=1;
            ModeFlag=true;
            strparam = fnconcat("StockModificationID" , OleDbTypeBigInt  ,0,1);
            strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
            strparam += fnconcat("Year" , OleDbTypeInteger  , hid_finyear.value,1);
            strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
            strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger , txt_ExecutiveID.value,1);
            strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
            strparam += fnconcat("AsOnDate" , OleDbTypeDBDate ,txt_AsOnDate.value,1);
            strparam += fnconcat("TotalQuantity" , OleDbTypeCurrency ,"totqty",1);                                
            strparam += fnconcat("SMReasonID" , OleDbTypeInteger ,cbo_purpose.value,1);
            strparam += fnconcat("Narration" , OleDbTypeVarChar  ,fnNewLineChar(txt_Narration.value),1);
            strparam += fnconcat("Authorized" , OleDbTypeBoolean , chkAuthorized.checked,1);
            return strparam + "^" + hidSessionId.value;
            break;
             
                  
        case "update":
            ModeF=1;
            ModeFlag=true;
            strparam = fnconcat("StockModificationID" , OleDbTypeBigInt  ,hid_SMNo.value,1);
            strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
            strparam += fnconcat("Year" , OleDbTypeInteger  , hid_finyear.value,1);
            strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
            strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger , txt_ExecutiveID.value,1);
            strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
            strparam += fnconcat("AsOnDate" , OleDbTypeDBDate ,txt_AsOnDate.value,1);
            strparam += fnconcat("TotalQuantity" , OleDbTypeCurrency ,"totqty",1);                                
            strparam += fnconcat("SMReasonID",OleDbTypeTinyInt,cbo_purpose.value,1);
            strparam += fnconcat("Narration" , OleDbTypeVarChar  ,fnNewLineChar(txt_Narration.value),1);                                
            strparam += fnconcat("Authorized" , OleDbTypeBoolean , chkAuthorized.checked,1);

            return strparam + "^" + txt_VNo.value + "^" + hidSessionId.value;
            break;
             
        case "delete":
            ModeF=1;
            ModeFlag=true;
            strparam = fnconcat("StockModificationID" , OleDbTypeBigInt  ,hid_SMNo.value,0);
            return strparam + "^" + txt_VNo.value + "^" + hidSessionId.value;
            break;

        case "Search":
            return "../Search/Search2005.aspx?tgnm=sr_StockModification";
            break;


        case "Report":
            window.open("../Reports/RP_StockModification_Register.aspx");
            break;
            
        case "print":
            window.open("../Reports/RP_StockModification.aspx?ID="+hid_SMNo.value);
            break;
        case "clear":
            return hidSessionId.value
            break;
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
        
        if(result ==-1)
            fnDisErr("Stock Modification",result, "Insertion", "Inserted" ,lblMsg );
        else if(result ==-100)
            fnDisErr("Serial No",result, "Insertion", "Inserted" ,lblMsg );
        
//////                    if(result!="-1")
//////                        fnDisErr("Stock Modification : "+result, 1, "Insertion", "Inserted" ,lblMsg );
//////                    else
//////                        fnDisErr("Stock Modification ",result, "Insertion", "Inserted" ,lblMsg );
//////                    fnDisErr("Stock Modification ",result, "Insertion", "Inserted" ,lblMsg );
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var dcid = new Array();
            dcid= result.split(":");
            txt_VNo=document.getElementById(pageCtrlBaseStr+"txtVNo");  
            if(fnIsValidNumber(dcid[1])==true)
            {
                txt_VNo.value = dcid[1]
                hid_SMNo=document.getElementById(pageCtrlBaseStr+"hidSMNo");
                hid_SMNo.value =  dcid[0];
                lblMsg.innerHTML ="<b>New Stock Modification :"+ dcid[1]+ " </b>  Successfully Saved."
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
    
    lblMsg = document.getElementById("lblmsg");
    var divamod = document.getElementById("divmod");
    var lblAlertMsg = document.getElementById("lblAlertMsg");
      if(lblAlertMsg!=null)
      lblAlertMsg.innerHTML="";
    if(result== -1  ||  result==-100)
    {
        divamod.style.display="table-cell";
//////                    fnDisErr("Stock Modification", result, "Updation", "Updated",lblMsg  );
        if(result ==-1)
            fnDisErr("Stock Modification", result, "Updation", "Updated",lblMsg  );
        else if(result ==-100)
            fnDisErr("Serial No",result, "Updation", "Updated" ,lblMsg );
        fnusrctrl_moddelBlock();
    }
    else
    {
        if(parseInt(result)>=1)
        {
            fnDisErr("Stock Modification", result, "Updation", "Updated",lblMsg  );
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
    var lblMsg=document.getElementById("lblmsg");
    if (!isNaN(result)) {
        fnDelDisErr("Stock Modification", result, "Deletion", "Deleted", lblMsg);
    }
    else if (result.includes("already deleted")) {
        lblMsg.innerHTML = result
        return;
    }
    else {
        fnDelErr("Stock Modification", lblMsg);
    }
}
         
 function fnStockPoint()
  {
     
   postBackHiddenField(pageCtrlBaseStr+"hid_StockPoint");
   
  }    
                    
function fnclear()
{   
    fnElements();
    
    if(ModeFlag==false) 
    {
        txt_VNo.value="";
        hid_SMNo.value="0";
        //cbo_Branch.disabled=false;
        cbo_purpose.disabled=false;
        hid_StockModiClear.value="1";
        txt_VNo.value="";
        txt_Date.value="";
        hid_Executiveid.value="";
        txt_Reference.value="";
        txt_AsOnDate.value="";
        hid_SMNo.value="";
        //cbo_Branch.value="-1";
        //if(cbo_StockPoint.options.length==2)
        //        cbo_StockPoint.selectedIndex=1;
        //    else
        //        cbo_StockPoint.value = "-1";
                
            if(cbo_purpose.options.length==2)
                cbo_purpose.selectedIndex=1;
            else
                cbo_purpose.value = "-1";

        txt_Narration.value=""; 
        hidStockModiClear="1";
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value="";
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value="";
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_lstitems").value="";
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").disabled=false;
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").disabled=false;
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_lstitems").disabled=false;
        txt_Date.value=hid_Date.value; 
        var divaadd=document.getElementById("divadd");
        divadd.style.display ="table-cell";
        btnSearch.style.display="table-cell";
        btnNew.style.display="table-cell";
        divdate.style.display="table-cell";
        cbo_StockPoint.disabled=false;
        lbl_DateValidation.innerText = "";
        hidIsSuperVisor.value="";
        hidDateStatus.value="";
        postBackHiddenField(ctrlBasestr + "hid_SessionClear");
        postBackHiddenField(pageCtrlBaseStr + "HidSTkClear");
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").focus();
    }
    
    if(ModeFlag==true) 
    {
        txt_Executive=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch");
        txt_Executive.disabled = true;
        txt_ExecutiveID=document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_lstitems");
        txt_ExecutiveID.value="";
        txt_ExecutiveID.disabled = true;
        btnSearch.style.display="none";
        btnNew.style.display="none";
        //cbo_StockPoint.value="-1";
        cbo_purpose.value="-1";
        //cbo_Branch.value="-1";
        //cbo_Branch.disabled = true;
        cbo_StockPoint.disabled = true;
        cbo_purpose.disabled = true;
    }
    
    if(ModeF=="")
    {

        txt_VNo.value="";
        hid_SMNo.value="0";
        hid_StockModiClear.value="1";
        divdate.style.display="table-cell";
        postBackHiddenField(ctrlBasestr+"hid_SessionClear");
        btnSearch.style.display="table-cell";
        btnNew.style.display="table-cell";
        hid_Executiveid.value="";
        txt_ExecutiveID.value="";
        txt_Reference.value="";
        txt_AsOnDate.value="";
        hid_SMNo.value="";
        //cbo_Branch.value="-1";
        //cbo_StockPoint.value="-1";
        cbo_StockPoint.disabled=false;
        //cbo_purpose.value="-1";
        txt_Narration.value=""; 
        txt_Date.value=hid_Date.value;
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value="";
        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value="";
        return;

    }

    ModeF="";
    var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
    if(GridBtnAdd!=null)
    GridBtnAdd.style.display="none";

    var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
    if(GridBtnUpdate!=null)
    GridBtnUpdate.style.display="none";
//////    btn_Item.style.display="none";
    var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
    if(GridBtnClear!=null)
    GridBtnClear.style.display="none";

    for(i=0;i<gv_ID.rows.length;i++)
    {
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 1].style.display="none";
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 2].style.display = "none";
    }

    gv_ID.disabled=true;
    fnusctrl_Clear();
    var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
    si_mode="0";

    if( ModeF!=1)
    {
         
    }
      
}
    
      function fnDDSessClear()
            {
		fnclearboxes();
                if (gv_ID!=null)
                {  
                    if (gv_ID.rows.length > 1)
                    {
                        postBackHiddenField(pageCtrlBaseStr+"hid_SessionClear");
                    }
                }
            }

