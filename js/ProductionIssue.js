// JScript File

var strService="ProductionIssuesService";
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
var hid_Date;
var cbo_StockPoint;
var txtuom;
var txtuomid;
var lblMsg;
var gv_ID;
var hid_year;
var btnitem;
var txt_JobNo;
var txt_Reference;
var cbo_IssuedBy;
var cbo_ReceivedBy;
var txt_Remarks;
var hid_spiss;
var txt_JobNoid;
var txtjobid;
var ModeF="";
var btn_item;
var hid_jobno;
var txt_JobNoid;
var hid_Date;
var issueAgainst;
var divjobno;
var lblJobNo;
var GridView_btnAdd;
var hid_JobDate;
var chkShowAll;
var cbo_Resource;
var cbo_Stage;
var cbo_Shift;
var hidqtyoverride;
var hid_jobid;
var txtJobListItems;
//var lblShowAll;
var chkShowAllBatch;

var grdSerialNo;

var HidSerialType;
var HidSerialNo;
var HidSoQty;
var HidSoPack;
var HidSoScale;
var HidItemID;
var HidSODetailID;
var HidSNoSessionAdd;
var HidSNoType;
var HidSNoFlag;
var hidStageChanged;

var chkFormJJ;
var btnFormJJ;
var hid_Formjj;
var txtFormJJ;

var div_Formjj;
   var  btn_SerialNo;
    function fnOpenPopUp()
    {

    }


    function fnservice()
    {    
        return strService;
    }

    function fnElements()
    {    
      
        txt_VNO = document.getElementById(pageCtrlBaseStr+ "txtVNo");
        txt_Date=document.getElementById(pageCtrlBaseStr+"txtreqdt");
        hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
        hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");
        cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
        txt_JobNo=document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch");
        txt_JobNoid=document.getElementById(pageCtrlBaseStr+"txtJobNo_id");
        txtJobListItems=document.getElementById(pageCtrlBaseStr+"txtJobNo_lstitems");
        txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
        cbo_IssuedBy=document.getElementById(pageCtrlBaseStr+"cboIssuedBy");
        cbo_ReceivedBy=document.getElementById(pageCtrlBaseStr+"cboReceivedBy");
        txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
        gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
        btnitem=document.getElementById(PageGridCtrl+"btn_item");
        txtjobid=document.getElementById(pageCtrlBaseStr+"txt_jobid");
        btn_item=document.getElementById(PageGridCtrl+"btn_item");
        hid_jobno=document.getElementById(pageCtrlBaseStr+"hidjobno");
        hid_jobid=document.getElementById(pageCtrlBaseStr+"hidjobid");
        hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
        issueAgainst=document.getElementById(pageCtrlBaseStr+"cboIssueAgainst");
        divjobno=document.getElementById(pageCtrlBaseStr+"UpdatePaneljobno");
        lblJobNo=document.getElementById(pageCtrlBaseStr+"lblJobNo");
        
        lblStage=document.getElementById(pageCtrlBaseStr+"lblStage");
        lblShift=document.getElementById(pageCtrlBaseStr+"lblShift");
        lblResource=document.getElementById(pageCtrlBaseStr+"lblResource");
        lblProductionPoint=document.getElementById(pageCtrlBaseStr+"lblProductionPoint");
        lblProductionType=document.getElementById(pageCtrlBaseStr+"lblProductionType");
        
        GridView_btnAdd=document.getElementById(pageCtrlStr+"GridView_btnAdd");
        hid_JobDate = document.getElementById(pageCtrlBaseStr + "hid_JobDate");
        chkShowAll = document.getElementById(pageCtrlBaseStr+"chkShowAll");
        cbo_Resource = document.getElementById(pageCtrlBaseStr+"cboResource");
        cbo_Stage = document.getElementById(pageCtrlBaseStr+"cboStage");
        cbo_Shift = document.getElementById(pageCtrlBaseStr+"cboShift");
        hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");
//        lblShowAll=document.getElementById(pageCtrlBaseStr+"lblShowAll");
        chkShowAllBatch=document.getElementById(pageCtrlBaseStr+"chkShowAllBatch");
        grdSerialNo=document.getElementById(pageCtrlBaseStr+"grdSerialNo");
        
        HidSerialType=document.getElementById(pageCtrlBaseStr+"HidSerialType");
        HidSerialNo=document.getElementById(pageCtrlBaseStr+"HidSerialNo");
        HidSoQty=document.getElementById(pageCtrlBaseStr+"HidSoQty");
        HidSoPack=document.getElementById(pageCtrlBaseStr+"HidSoPack");
        HidSoScale=document.getElementById(pageCtrlBaseStr+"HidSoScale");
        HidItemID=document.getElementById(pageCtrlBaseStr+"HidItemID");
        HidSODetailID=document.getElementById(pageCtrlBaseStr+"HidSODetailID");
        HidSNoSessionAdd=document.getElementById(pageCtrlBaseStr+"HidSNoSessionAdd");
        HidSNoType=document.getElementById(pageCtrlBaseStr+"HidSNoType");
        HidSNoFlag=document.getElementById(pageCtrlBaseStr+"HidSNoFlag");
        hidStageChanged=document.getElementById(pageCtrlBaseStr+"hidStageChanged");
        
        chkFormJJ=document.getElementById(pageCtrlBaseStr+"chkFormJJ");
        btnFormJJ=document.getElementById(pageCtrlBaseStr+"btnFormJJ");
        hid_Formjj=document.getElementById(pageCtrlBaseStr+"hid_Formjj");
        txtFormJJ=document.getElementById(pageCtrlBaseStr+"txtFormJJ");
        
        div_Formjj=document.getElementById(pageCtrlBaseStr+"div_Formjj");
        btn_SerialNo = document.getElementById(PageGridCtrl + "btn_SerialNo");
        hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
    }

    function fnvalidate()
    { 
        
        var strerrmsg="";
        if(fnRestrictSplChars()==false)
            return false;
        fnElements();
        if(trimAll(txt_Date.value)=="")
        { 
            strerrmsg+="Date\n";
        } 
        
        if(trimAll(issueAgainst.value)=="1")
        {
            if(trimAll(hid_JobDate.value)!="" && trimAll(txt_Date.value)!="")
            {
                if(fnCompareDt(hid_JobDate.value,txt_Date.value)==1)
                {
                    strerrmsg+="Production Issue Date should be >= Job Date\n";
                }
                else
                {
                    var strErrdt=fnChkFinDate(txt_Date.value,"Production Issue");
                    if(strErrdt!="1")
                        strerrmsg +=strErrdt;
                }
            }
        } 

        if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
            if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                strerrmsg+="Production Issue Date should be <= to Current Date\n";
            else
            {
                var strErrdt=fnChkFinDate(txt_Date.value,"Production Issue");
                if(strErrdt!="1")
                    strerrmsg +=strErrdt;
            }

        if(trimAll(cbo_StockPoint.value)=="-1") 
            strerrmsg+="Stock Point\n";
        if(trimAll(cbo_IssuedBy.value)=="-1") 
            strerrmsg+="Issued By Name\n";

        if(trimAll(cbo_ReceivedBy.value)=="-1") 
            strerrmsg+="Received By Name\n";

        if(trimAll(txt_JobNo.value)=="" && issueAgainst.value==1)
        {
            strerrmsg+="Job No\n"; 
        }
        if(trimAll(txt_JobNo.value)!="" && issueAgainst.value==1) 
            if(trimAll(txt_JobNoid.value)=="") 
                strerrmsg+="Select Valid Job No\n";

        if(cbo_IssuedBy.value!="-1" && cbo_ReceivedBy.value!="-1")
            if(cbo_IssuedBy.value==cbo_ReceivedBy.value)
                strerrmsg+="Issued & Received Can not be same!\n";

        if(gv_ID.rows.length<=1 || gv_ID==null )
            strerrmsg+="Item Details \n";

        var tr= txt_Remarks.value.length
        if(tr>1000) 
            strerrmsg+="Remarks length with in 1000 Characters";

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
        var strparam="";
        fnElements();

        switch(methodType)
        {
            case "insert":
                if(updateChecking()==true)
                { 
                    ModeFlag=true;

                    strparam = fnconcat("ProductionIssueID" , OleDbTypeBigInt,0,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                    
                    if(trimAll(txt_Reference.value)=="")
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , "",1);
                    else
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);
                    
                    if(cbo_Resource.value=="-1")
                        strparam += fnconcat("ResourceID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("ResourceID" , OleDbTypeInteger  , cbo_Resource.value,1);
                    
                    if(cbo_Stage.value=="-1")
                        strparam += fnconcat("StageID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("StageID" , OleDbTypeInteger  , cbo_Stage.value,1);
                    
                    if(cbo_Shift.value=="-1")
                        strparam += fnconcat("ShiftID" , OleDbTypeInteger  ,"",1);
                    else
                        strparam += fnconcat("ShiftID" , OleDbTypeInteger  , cbo_Shift.value,1);
                        
                    strparam += fnconcat("Issued_ExecutiveID" , OleDbTypeInteger , cbo_IssuedBy.value,1);
                    strparam += fnconcat("Received_ExecutiveID" , OleDbTypeInteger,cbo_ReceivedBy.value,1);
                    strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
                    strparam += fnconcat("Against" , OleDbTypeInteger ,issueAgainst.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"pTotalQty",1);
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                    strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                    strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger ,"EID",0);
                    
                    if(chkFormJJ.checked==true)
                            strparam +="^1^0";
                        else
                            strparam +="^0^0";
                    
                    return strparam + "^" + txt_JobNoid.value + "^" + hidqtyoverride.value + "^" + hidSessionId.value;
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

                    strparam = fnconcat("ProductionIssueID" , OleDbTypeBigInt  ,hid_spiss.value,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                    strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1); 
                    if(cbo_Resource.value=="-1")
                    strparam += fnconcat("ResourceID" , OleDbTypeInteger  ,"",1);
                    else
                    strparam += fnconcat("ResourceID" , OleDbTypeInteger  , cbo_Resource.value,1);
                    if(cbo_Stage.value=="-1")
                    strparam += fnconcat("StageID" , OleDbTypeInteger  ,"",1);
                    else
                    strparam += fnconcat("StageID" , OleDbTypeInteger  , cbo_Stage.value,1);
                    if(cbo_Shift.value=="-1")
                    strparam += fnconcat("ShiftID" , OleDbTypeInteger  ,"",1);
                    else
                    strparam += fnconcat("ShiftID" , OleDbTypeInteger  , cbo_Shift.value,1);     
                    strparam += fnconcat("Issued_ExecutiveID" , OleDbTypeInteger , cbo_IssuedBy.value,1);
                    strparam += fnconcat("Received_ExecutiveID" , OleDbTypeInteger,cbo_ReceivedBy.value,1);
                    strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
                    strparam += fnconcat("Against" , OleDbTypeInteger ,issueAgainst.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"pTotalQty",1);
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                    strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate ,"CDATE",1);
                    strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger,"EID",0);
                    
                    if(chkFormJJ.checked==true)
                       strparam +="^1^"+ hid_Formjj.value;
                    else                 
                       strparam +="^0^"+ hid_Formjj.value;
                    
                    return strparam + "^" + txt_JobNoid.value + "^" + hidqtyoverride.value + "^" + txt_VNO.value + "^" + hidSessionId.value;
                    break;
                }
                else
                {
                    alert("Update the Grid Details");
                    return "";
                }   

            case "delete":
                ModeFlag=true;
                strparam = fnconcat("ProductionIssueID" , OleDbTypeInteger  ,hid_spiss.value,1);
                strparam += fnconcat("FormJJID" ,OleDbTypeBigInt,hid_Formjj.value,0);
                return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;
                break;

            case "Search":
                return "../Search/Search2005.aspx?tgnm=sr_ProductionIssues";
                break;
            case "Report":
                window.open("../Reports/Rp_Manufacture_Productionissue.aspx");
                break;
            case "print":
                window.open("../Reports/RP_ProductionIssues.aspx?ID="+hid_spiss.value);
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


    function fnGeneral()
    {

    }
    function fnInsert(result)
    {
        
       fnElements();
        var lblMsg=document.getElementById("lblmsg");
        var divaadd=document.getElementById("divadd");
            document.getElementById("lblAlertMsg").innerText="";
        var hid_prodIssue=document.getElementById(pageCtrlBaseStr+"hid_prodIssue");
               btn_SerialNo.style.display="none";
        if(result== -1  ||  result==-100)
        {
            divadd.style.display ="table-cell"; 
            if(result!="-1")
                fnDisErr("Production Issue Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
            else
                fnDisErr("Production Issue Details:",result, "Insertion", "Inserted" ,lblMsg );
        }
        else
        {
            if(result.indexOf(":")!="-1")
            {
            var spissnoid= result.split(":");
                if(fnIsValidNumber(spissnoid[1])==true)
                {
                    txt_VNO = document.getElementById(pageCtrlBaseStr+ "txtVNo");
                txt_VNO.value = spissnoid[1];
                hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");
                hid_spiss.value =  spissnoid[0];                
                lblMsg.innerHTML ="<b>New Production Issue Details :"+ spissnoid[1]+ " </b>  Successfully Saved."
                var hid_popup=document.getElementById(ctrlBasestr+"HidPopUp");
                    if(hid_popup.value>"0")
                    {
                        
                        window.opener.fnrefresh();
                        self.close();
                    }
                    fnclear();
                    fnAddctrlSetting();                    
//                    fnPrintDisable();
                    if(chkFormJJ.checked==true)
                    {
                        btnFormJJ.style.display ="table-cell";
                        //fnPrintDisable();
                    }
                    else
                    {
                        btnFormJJ.style.display ="none";  
                        //fnPrint();                 
                    }
                    if(hid_prodIssue.value == "Production@ : Contractor")
                    {
                      fnPrintDisable();
                    }
                    else
                      fnPrint(); 
                    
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


    function fnUpdate(result)
    {      
    fnElements();  
        lblMsg=document.getElementById("lblmsg");
        var divamod=document.getElementById("divmod");
        document.getElementById("lblAlertMsg").innerText="";
        var hid_prodIssue=document.getElementById(pageCtrlBaseStr+"hid_prodIssue");
  btn_SerialNo.style.display="none";
        if(result== -1  ||  result==-100)
        {
            divamod.style.display ="table-cell";
            fnDisErr("Production Issue Details", result, "Updation", "Updated",lblMsg  );
            fnusrctrl_moddelBlock();
        }
        else
        {
            if(result>=1)
            {
                fnDisErr("Production Issue Details", result, "Updation", "Updated",lblMsg  );
                fnclear();
                fnctrlSetting();
                fnPrintDisable();               
                if(chkFormJJ.checked==true)
                {
                   btnFormJJ.style.display ="table-cell";  
                   //fnPrintDisable();                 
                 }
                else
                {
                   btnFormJJ.style.display ="none";
                   txtFormJJ.value="";
                   //fnPrint(); 
                }
                 if(hid_prodIssue.value == "Production@ : Contractor")
                    {
                      fnPrintDisable();
                    }
                else
                      fnPrint();                   
                 var hid_popup=document.getElementById(ctrlBasestr+"HidPopUp");
                    if(hid_popup.value>"0")
                    {                        
                        window.opener.fnrefresh();
                        self.close();
                    }      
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
        lblMsg = document.getElementById("lblmsg");

        if (result.includes("already deleted")){
            lblMsg.innerHTML = result
        return;
            }
        
       document.getElementById("lblAlertMsg").innerText="";
        fnDelDisErr("Production Issue Details", result, "Deletion", "Deleted",lblMsg  );
        fnPrintDisable();
        var hid_popup=document.getElementById(ctrlBasestr+"HidPopUp");
        if(hid_popup.value>"0")
        {
           window.opener.fnrefresh();
           self.close();
        }
    }

    function fnclear()
    {    
        fnElements();
        fnGetGridElements();
        lblMsg=document.getElementById(pageCtrlBaseStr+"lblmsg");
        lblerrmsg=document.getElementById(pageCtrlStr+"lblerrmsg");
        lblerrmsg.innerText="";
        if(ModeFlag==true) 
        {

         fnElements();    
         document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").disabled=true;
         document.getElementById(pageCtrlBaseStr+"txtJobNo_lstitems").disabled=true;
//         div_jobno=document.getElementById(pageCtrlBaseStr+"divjobno");
//         div_jobno.style.display ="none";
         cbo_StockPoint.disabled=true;
                            
//         div_jobno=document.getElementById(pageCtrlBaseStr+"UpdatePaneljobno");
//         div_jobno.style.display ="none";
//         lblJobNo=document.getElementById(pageCtrlBaseStr+"lblJobNo");
         
         var  GridBtnAdd =document.getElementById(pageCtrlStr + "GridView_btnAdd");
         GridBtnAdd.style.display="none";
         var GridBtnClear=document.getElementById(pageCtrlStr + "btnClear");
         GridBtnClear.style.display="none";
//         btn_item.style.display="none";
                        
         for(i=0;i<gv_ID.rows.length;i++)
         {
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
         }
         
         txt_VNO = document.getElementById(pageCtrlBaseStr+ "txtVNo");
         gv_ID.disabled=true;
//         lblJobNo.style.display="none";
         cbo_Resource.disabled=true;
         cbo_Stage.disabled=true;
         issueAgainst.disabled=true;
        
         txt_VNO.value="";
         cbo_Shift.disabled=true;
         cbo_IssuedBy.disabled=true;
         cbo_ReceivedBy.disabled=true;
         txt_Reference.disabled=true;
         txt_Remarks.disabled=true; 
         }

        


        if(ModeFlag==false) 
        {
            txt_Date.value="";
            HidUpdateMod.value="0";
            txt_Date.value=hid_Date.value;
            txt_Reference.value="";
            cbo_StockPoint.value="-1";
            txt_Remarks.value="";
//            document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").disabled=false;
//            document.getElementById(pageCtrlBaseStr+"txtJobNo_id").disabled=false;
            
            txtJobListItems.disabled=false;
            txt_JobNo.disabled=false;
            txt_JobNo.value="";
            divjobno.style.display="table-cell";
            lblJobNo.style.display="table-cell";
            
            lblShift.style.display="table-cell";
            lblResource.style.display="table-cell";
            lblStage.style.display="table-cell";
                    
            cbo_IssuedBy.value="-1";
            cbo_IssuedBy.disabled=false;
            cbo_ReceivedBy.value="-1";
            cbo_ReceivedBy.disabled=false;
            hid_spiss.value=0;

            var divaadd=document.getElementById("divadd");
            divaadd.style.display ="table-cell";
            txt_VNO.value="";
            cbo_StockPoint.disabled=false;
            txt_Reference.disabled=false;
            txt_Remarks.disabled=false; 
            cbo_Stage.value="-1";
            cbo_Resource.value="-1";
            cbo_Shift.value="-1";
             
            issueAgainst.value="1";
            hid_JobDate.value="";
            hid_jobid.value="";

            chkShowAll.checked=false;
            chkShowAllBatch.checked=false;
            
            hid_jobid.value="";
//            btn_item.style.display="none";
            for(i=0;i<gv_ID.rows.length;i++)
            {
                gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
            }
            gv_ID.disabled=true;
            fnusctrl_Clear();
            var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
            si_mode="0";
            if( ModeF!=1)
            {
            }
            lblMsg.style.display ="none";
            hid_Formjj.value="0";
            chkFormJJ.checked=false;
            btnFormJJ.style.display="none"; 
            txtFormJJ.value="";  
            div_Formjj.style.display="table-cell"         
            postBackHiddenField(ctrlBasestr+"hidSessclr");
        }
          fnusctrl_Clear();
    }

    function fnJobclear()
    {
         fnElements();    
         document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").disabled=true;
         document.getElementById(pageCtrlBaseStr+"txtJobNo_lstitems").disabled=true;
//         div_jobno=document.getElementById(pageCtrlBaseStr+"divjobno");
//         div_jobno.disabled = true;
         cbo_StockPoint.disabled=true;
         chkShowAll.value ="";
         chkShowAll.style.display="none";
//         lblShowAll.style.display="none";
         
         var  GridBtnAdd =document.getElementById(pageCtrlStr + "GridView_btnAdd");
         GridBtnAdd.style.display="none";

         var GridBtnClear=document.getElementById(pageCtrlStr + "btnClear");
         GridBtnClear.style.display="none";
//         btn_item.style.display="none";
                        
         for(i=0;i<gv_ID.rows.length;i++)
         {
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
         }
         
         txt_VNO = document.getElementById(pageCtrlBaseStr+ "txtVNo");
         gv_ID.disabled=true;
         lblJobNo.style.display="none";
         cbo_Resource.disabled=true;
         cbo_Stage.disabled=true;
         issueAgainst.disabled=true;
         //lblMsg.style.display ="none";
         cbo_Shift.disabled=true;
         cbo_IssuedBy.disabled=true;
         cbo_ReceivedBy.disabled=true;
         txt_Reference.disabled=true;
         txt_Remarks.disabled=true; 
    }                

    function fn_ChkJobNo()
    {
        
        fnElements();
        hid_jobno.value="";
        hid_jobno.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").value;
        txt_JobNoid.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_id").value;
        var strItem =txt_JobNoid.value;
        var strDate = strItem.split("^")
        if (strDate.length > 1) {
            txt_JobNoid.value = strDate[0];
            hid_jobid.value = strDate[0];
            hid_JobDate.value = strDate[1];
        }
            if (trimAll(txt_JobNoid.value) != "") {
                postBackHiddenField(pageCtrlBaseStr + "hidJobNoSelect");
            }
    }

    function validateJobNo()
     {
        fnElements();
//        hid_jobid.value="";
//        postBackHiddenField(pageCtrlBaseStr+"hidJobNoSelect");
         if(trimAll(txt_Date.value)=="")
          { 
            alert("Date");
            return false;
          } 
         else
          {
            txt_Param=document.getElementById(pageCtrlBaseStr+"txtJobNo_webfnparam");
            txt_Param.value=",'" + txt_Date.value + "'"
            return true;
          } 
     }

    function fnJobNopopup()
    {
//        window.open("../Search/GN_ProductionIssueJobSearch.aspx?dtnm=SessProductionIss&tgnm=sr_SpareIssueJob&pkfieldnm=IA05__JobID");
    }


    function fnJobSearch(jobid)
    {
        var txtjobid=document.getElementById(pageCtrlBaseStr+"txt_jobid");
        txtjobid.value=jobid;
        fnElements();
        hid_jobno.value="";
        hid_jobno.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_txtsearch").value;
        txt_JobNoid.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_id").value;
        postBackHiddenField(pageCtrlBaseStr+"HidJob_chkpop");
        return true;
   }
    function fnIssueAgainst()
    {
        fnElements();
        
        if(issueAgainst.value==0)
        {
            divjobno.style.display="none";
            lblJobNo.style.display="none";
            hid_jobid.value="";
            //Ramakrishnan 25-Jan-2012
            cbo_Stage.value="-1";
            cbo_Resource.value="-1";
            cbo_Shift.value="-1";
            cbo_Resource.style.display="none";
            cbo_Stage.style.display="none";
            cbo_Shift.style.display="none";
            lblStage.style.display="none";
            lblShift.style.display="none";
            lblResource.style.display="none";

            div_Formjj.style.display="none";

            postBackHiddenField(pageCtrlBaseStr+"hidAgainstChanged");
            
        }
        else 
        {   
            divjobno.style.display="table-cell";
            lblJobNo.style.display="table-cell";
               //Ramakrishnan 25-Jan-2012
            cbo_Stage.value="-1";
            cbo_Resource.value="-1";
            cbo_Shift.value="-1";
            cbo_Resource.style.display="table-cell";
            cbo_Stage.style.display="table-cell";
            cbo_Shift.style.display="table-cell";
            lblStage.style.display="table-cell";
            lblShift.style.display="table-cell";
            lblResource.style.display="table-cell";
                   
            div_Formjj.style.display="table-cell";    
                    
            postBackHiddenField(pageCtrlBaseStr+"hidSessclr");
        }
    }

function fnStageSelect()
{
 fnElements(); 
    postBackHiddenField(pageCtrlBaseStr+"hidStageChanged");
} 
    function  fnFormatGrid()
    {
    }

    function ShowAddbtn()
    {

    }


    function fnFormJJPrint()
            {
                hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");
                window.open("../Reports/RP_FormJJ.aspx?ID="+hid_spiss.value + "&SQL=PRODISS");
            }