// JScript File

var strService="ProductionReturnService";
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
var txt_JobNoid;
var txt_Reference;
var cbo_IssuedBy;
var cbo_ReceivedBy;
var txt_Remarks;
var hid_spiss;

var txtjobid;

var ModeF="";
var btn_item;

//var hid_jobno;
//var txt_JobNoid;

var hid_Date;
var issueAgainst;

var hidAgainst;

//var divjobno;
var lblJobNo;
var GridView_btnAdd;
var hid_JobDate;
//var chkShowAll;
var cbo_Resource;
var cbo_Stage;
var cbo_Shift;
var hidqtyoverride;

var hid_jobid;

var txtJobListItems;

//var lblShowAll;
var hidjobid;
var hidjobno;

var lblAgainst1;
var hid_Against;
var lblShift1;
var lblStage1;
var lblResource1;
var hid_ItemId;
var hid_popup;
         

    function fnOpenPopUp()
    {

    }


    function fnservice()
    {    
        return strService;
    }

    function fnElements()
    {    
        txt_VNO=document.getElementById(pageCtrlBaseStr+"txtVNo");    
        txt_Date=document.getElementById(pageCtrlBaseStr+"txtreqdt");
        hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
        hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");
        cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
        
        txt_JobNo=document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_txtsearch");
        txt_JobNoid=document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_id");
        
        txtJobListItems=document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_lstitems");
        
        txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
        cbo_IssuedBy=document.getElementById(pageCtrlBaseStr+"cboReturnedBy");
        cbo_ReceivedBy=document.getElementById(pageCtrlBaseStr+"cboReceivedBy");
        txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
        gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
//        btnitem=document.getElementById(PageGridCtrl+"btn_item");
        
        txtjobid=document.getElementById(pageCtrlBaseStr+"txt_jobid");
        
//        btn_item=document.getElementById(PageGridCtrl+"btn_item");
        
//        hid_jobno=document.getElementById(pageCtrlBaseStr+"hidjobno");
        hid_jobid=document.getElementById(pageCtrlBaseStr+"hidjobid");
        
        hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
        
//        divjobno=document.getElementById(pageCtrlBaseStr+"UpdatePaneljobno");
        lblJobNo=document.getElementById(pageCtrlBaseStr+"lblJobNo");
        GridView_btnAdd=document.getElementById(pageCtrlStr+"GridView_btnAdd");
        hid_JobDate = document.getElementById(pageCtrlBaseStr+"hid_JobDate");
        //chkShowAll = document.getElementById(pageCtrlBaseStr+"chkShowAll");
        cbo_Resource = document.getElementById(pageCtrlBaseStr+"cboResource");
        cbo_Stage = document.getElementById(pageCtrlBaseStr+"cboStage");
        cbo_Shift = document.getElementById(pageCtrlBaseStr+"cboShift");
        hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");
        //lblShowAll=document.getElementById(pageCtrlBaseStr+"lblShowAll");
        
        hidjobno=document.getElementById(pageCtrlBaseStr+"hidjobno");
        hidjobid=document.getElementById(pageCtrlBaseStr+"hidjobid");
        
        lblAgainst1=document.getElementById(pageCtrlBaseStr+"lblAgainst1");
        hid_Against=document.getElementById(pageCtrlBaseStr+"hid_Against");
        lblShift1=document.getElementById(pageCtrlBaseStr+"lblShift1");
        lblStage1=document.getElementById(pageCtrlBaseStr+"lblStage1");
        lblResource1=document.getElementById(pageCtrlBaseStr+"lblResource1");
        
        hid_ItemId = document.getElementById(pageCtrlBaseStr+"hid_ItemId");
        hid_popup = document.getElementById(ctrlBasestr + "HidPopUp");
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
        
//        if(trimAll(issueAgainst.value)=="1")
//        {
//            if(trimAll(hid_JobDate.value)!="" && trimAll(txt_Date.value)!="")
//            {
//                if(fnCompareDt(hid_JobDate.value,txt_Date.value)==1)
//                {
//                    strerrmsg+="Production Issue Date should be >= to Batch Date\n";
//                }
//                else
//                {
//                    var strErrdt=fnChkFinDate(txt_Date.value,"Production Issue");
//                    if(strErrdt!="1")
//                        strerrmsg +=strErrdt;
//                }
//            }
//        } 


        if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
            if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                strerrmsg+="Production Return Date should be <= to Current Date\n";
            else
            {
                var strErrdt=fnChkFinDate(txt_Date.value,"Production Return");
                if(strErrdt!="1")
                    strerrmsg +=strErrdt;
            }

        if(trimAll(cbo_StockPoint.value)=="-1") 
            strerrmsg+="Stock Point\n";
            
        if(trimAll(cbo_IssuedBy.value)=="-1") 
            strerrmsg+="Returned By Name\n";

        if(trimAll(cbo_ReceivedBy.value)=="-1") 
            strerrmsg+="Received By Name\n";

//        if(trimAll(txt_JobNo.value)=="" && issueAgainst.value==1)
//        {
//            strerrmsg+="Batch No\n"; 
//        }
        
//        if(trimAll(txt_JobNo.value)!="" && issueAgainst.value==1) 
//            if(trimAll(txt_JobNoid.value)=="") 
//                strerrmsg+="Select Valid Batch No\n";

        if(cbo_IssuedBy.value!="-1" && cbo_ReceivedBy.value!="-1")
            if(cbo_IssuedBy.value==cbo_ReceivedBy.value)
                strerrmsg+="Returned & Received Can not be same!\n";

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

                    strparam = fnconcat("ProductionReturnID" , OleDbTypeBigInt,0,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                    if(trimAll(txt_Reference.value)=="")
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , "",1);
                    else
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);
                    strparam += fnconcat("Returned_ExecutiveID" , OleDbTypeInteger , cbo_IssuedBy.value,1);
                    strparam += fnconcat("Received_ExecutiveID" , OleDbTypeInteger,cbo_ReceivedBy.value,1);
                    strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
                    strparam += fnconcat("Against" , OleDbTypeInteger ,hid_Against.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"pTotalQty",1);
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                    strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                    strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger ,"EID",0);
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
                    fnElements();

                    ModeFlag=true;

                    strparam = fnconcat("ProductionReturnID" , OleDbTypeBigInt, hid_spiss.value,1);
                    strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                    if(trimAll(txt_Reference.value)=="")
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , "",1);
                    else
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);
                    strparam += fnconcat("Returned_ExecutiveID" , OleDbTypeInteger , cbo_IssuedBy.value,1);
                    strparam += fnconcat("Received_ExecutiveID" , OleDbTypeInteger,cbo_ReceivedBy.value,1);
                    strparam += fnconcat("StockPointID" , OleDbTypeInteger ,cbo_StockPoint.value,1);
                    strparam += fnconcat("Against" , OleDbTypeInteger ,hid_Against.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric,"pTotalQty",1);
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                    strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                    strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger ,"EID",0);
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
                strparam = fnconcat("ProductionReturnID" , OleDbTypeInteger  ,hid_spiss.value,0);
                return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;
                break;

            case "Search":
                return "../Search/Search2005.aspx?tgnm=sr_ProductionReturns";
                break;

            case "Report":
                  window.open("../Reports/RP_Manufacture_ProductionReturn.aspx");
                  break;

            case "print":
                window.open("../Reports/RP_ProductionReturn.aspx?ID="+hid_spiss.value);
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
    function fnInsert(result) {
          var lblMsg=document.getElementById("lblmsg");
        var divaadd=document.getElementById("divadd");
            document.getElementById("lblAlertMsg").innerText="";
            
        if(result== -1  ||  result==-100)
        {
            divadd.style.display ="table-cell"; 
            if(result!="-1")
                fnDisErr("Production Return Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
            else
                fnDisErr("Production Return Details:",result, "Insertion", "Inserted" ,lblMsg );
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
                hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");
                hid_spiss.value =  spissnoid[0];
                lblMsg.innerHTML ="<b>New Production Return Details :"+ spissnoid[1]+ " </b>  Successfully Saved."
                var hid_popup=document.getElementById(ctrlBasestr+"HidPopUp");
                    if(hid_popup.value>"0")
                    {                        
                        window.opener.fnrefresh();
                        self.close();
                    }
                    fnclear();
                    fnAddctrlSetting();
//                    fnPrintDisable();
                }
                else
                {
                    lblMsg.innerText=result;
                    divadd.style.display ="table-cell";
//                    fnPrintDisable();
                }
            }
            else
            {
                lblMsg.innerText=result;
                divadd.style.display ="table-cell";
//                fnPrintDisable();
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
            fnDisErr("Production Return Details", result, "Updation", "Updated",lblMsg  );
            fnusrctrl_moddelBlock();
            fnPrintDisable();
            }
        else
        {
            if(result=="1")
            {
                fnDisErr("Production Return Details", result, "Updation", "Updated",lblMsg  );
                var hid_popup=document.getElementById(ctrlBasestr+"HidPopUp");
                if(hid_popup.value>"0")
                {                   
                   window.opener.fnrefresh();
                   self.close();
                }
                fnclear();
                fnctrlSetting();               
//              fnPrintDisable();
            }
            else
            {
                lblMsg.innerText=result;
                divamod.style.display ="table-cell";
//                fnPrintDisable();
            } 
        }

    }

    function fnDelete(result)
    {
        lblMsg=document.getElementById("lblmsg");
       document.getElementById("lblAlertMsg").innerText="";
        fnDelDisErr("Production Return Details", result, "Deletion", "Deleted",lblMsg  );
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
        lblMsg=document.getElementById(pageCtrlBaseStr+"lblmsg");
        lblerrmsg=document.getElementById(pageCtrlStr+"lblerrmsg");
//        div_jobno=document.getElementById(pageCtrlBaseStr+"divjobno");
        lblerrmsg.innerText="";
        if(ModeFlag==true) 
        {

         fnElements();    
         document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_txtsearch").disabled=true;
         document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_lstitems").disabled=true;
         
//         div_jobno.style.display ="none";
         cbo_StockPoint.disabled=true;
                            
//         div_jobno=document.getElementById(pageCtrlBaseStr+"UpdatePaneljobno");
//         div_jobno.style.display ="none";
         lblJobNo=document.getElementById(pageCtrlBaseStr+"lblJobNo");
         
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
         
         txt_VNO=document.getElementById(pageCtrlBaseStr+"txtVNo");               
         gv_ID.disabled=true;
         lblJobNo.style.display="none";
        
//         issueAgainst.disabled=true;
        
         txt_VNO.value="";
        
         cbo_IssuedBy.disabled=true;
         cbo_ReceivedBy.disabled=true;
         txt_Reference.disabled=true;
         txt_Remarks.disabled=true;
         
         lblAgainst1.innerText="";
         lblShift1.innerText="";
         lblStage1.innerText="";
         lblResource1.innerText="";
         hidjobid.value="";
         
         txt_JobNo.value="";
         txt_JobNoid.value="";
         txtjobid.value="";
         hidjobno.value="";
         hidjobid.value="";
         
         hid_Against.value="";
         
         }


        if(ModeFlag==false)
         
        {
            txt_Date.value="";
            
            txt_Date.value=hid_Date.value;
            txt_Reference.value="";
         //   cbo_StockPoint.value="-1";
            txt_Remarks.value="";
            document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_txtsearch").disabled=false;
            document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_id").disabled=false;
            
            
            txtJobListItems.disabled=false;
            txt_JobNo.disabled=false;
            txt_JobNo.value="";
//            div_jobno.style.display="table-cell";
            lblJobNo.style.display="table-cell";
            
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
//            cbo_Stage.value="-1";
//            cbo_Resource.value="-1";
//            cbo_Shift.value="-1";
             
//            issueAgainst.value="1";
            hid_JobDate.value="";
            hid_jobid.value="";

//            chkShowAll.checked=false;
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
            
            lblAgainst1.innerText="";
            lblShift1.innerText="";
            lblStage1.innerText="";
            lblResource1.innerText="";
         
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
         chkShowAll.style.display="none";
         lblShowAll.style.display="none";
         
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
         
         txt_VNO=document.getElementById(pageCtrlBaseStr+"txtVNO");               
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
        txt_JobNoid.value = strDate[0];
        hid_jobid.value = strDate[0]; 
        hid_JobDate.value = strDate[1];
        if(trimAll(txt_JobNoid.value)!="")
        {
        postBackHiddenField(pageCtrlBaseStr+"hidFillInfo");
        }
        
    }


//    function fnLOAD()
//    {
//        fnElements();
//        hid_jobno.value="";
//        hid_jobno.value=document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_txtsearch").value;
//        txt_JobNoid.value=document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_id").value;
//        if(trimAll(txt_JobNoid.value)!="")
//        {
//        postBackHiddenField(pageCtrlBaseStr+"hidFillInfo");
//        }
//        
//    }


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
//            divjobno.style.display="none";
            lblJobNo.style.display="none";
            hid_jobid.value="";
            postBackHiddenField(pageCtrlBaseStr+"hidSessclr");
            
        }
        else 
        {
            
//            divjobno.style.display="table-cell";
            lblJobNo.style.display="table-cell";
            postBackHiddenField(pageCtrlBaseStr+"hidSessclr");
        }
    }

    function  fnFormatGrid()
    {
    }

    function ShowAddbtn()
    {

    }


// function fnvalidateOfferno()
//            {
//                
//                var strerrmsg="";
//                fnElements();
//                fnGetGridElements();
//                
//                if(trimAll(cbo_StockPoint.value)=="-1") 
//                    strerrmsg+="Stock Point\n";     
//                    
//                if(strerrmsg!="")
//                {
//                    alert("Enter Valid Data for.\n" +strerrmsg);
//                    txt_Customer.value="";
//                    document.getElementById(pageCtrlBaseStr+"usrctrlSDNO_txtsearch").focus();
//                    return false;
//                }
//                txt_Param = document.getElementById(Gridctrlstr+"txt_BillNo_webfnparam")
//                txt_Param.value=",'" + txt_CustomerID.value + "','" + hid_id.value + "','" + txt_Date.value + "'";
//                
//            }
            
            
            
            
    function fnSelectPINO()
    
    {
        fnElements();
//        fnValidateSDNO();
        fnValidatePINO();

        hidjobid.value="";
        hidjobid.value = txt_JobNoid.value
        hidjobno.value = txt_JobNo.value
//        txt_JobNoid.value=hidjobid.value
//        txt_JobNo.value=hidjobno.value 
        //txt_JobNo.value="";
        //document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_txtsearch").focus();
        
        if(trimAll(hidjobid.value)!="")
        {
            postBackHiddenField(pageCtrlBaseStr+"hidFillInfo");
        }
        
    }    
   
   
   function fnValidatePINO()
   
   {
        fnElements();
        var strerrmsg = "";
        if(trimAll(hid_jobid.value)=="")
        strerrmsg+="Issue No\n";
            if (strerrmsg != "")
        {
            alert("Enter following details\n" + strerrmsg);
            return false;
        }
        else
        {
        return true; 
        }
   }
   
   
   function fnValidateSDNO()
   
    {
        
        fnElements();
             
        var strerrmsg = "";
        
        if(trimAll(cbo_StockPoint.value)=="-1") 
        strerrmsg+="Stock Point\n";
                    
//        if(trimAll(hidjobid.value)=="")
//        strerrmsg+="Issue No\n";            
                    
        if (strerrmsg != "")
        {
            alert("Enter following details\n" + strerrmsg);
            return false;
        }
        else
        {    
              txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_webfnparam");
              txt_Param.value=",'" + cbo_StockPoint.value + "','" + txt_Date.value + "','" +hid_popup.value + "','" + hid_ItemId.value + "'";
         }
    }
    
    
    function fnFill()
     { 
        
        hidjobid.value="";
        hidjobid.value = txt_JobNoid.value
        hidjobno.value = txt_JobNo.value
        //document.getElementById(pageCtrlBaseStr+"usrctrlIssueNo_txtsearch").focus();
        
        if(trimAll(hidjobid.value)!="")
        {
            postBackHiddenField(pageCtrlBaseStr+"hidFillInfo1");
        }
       
      }
        