// JScript File

    var strService="StockSOBService";
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_";
    var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
    var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";


    var hid_id;
    var txt_VNO;
    var txt_Date;
    var txt_Reference;
    var cbo_Incharge;
    var cbo_StockPoint;
    var cbo_BranchT0;
    var txt_Remarks;
    var gv_ID;
    var hid_year;
    var btn_item;
    var hid_Date;
    var hidqtyoverridable;
    var btn_item;
    var ModeF="";
    var hidreateoverride;
    var cboPurpose;
    var txtNatureProcess;
    var btnFormJJ;
    var btnForm57f3;
    var chkFormJJ;
    var chkForm57f3;
    var hid_Formjj;
    var hid_Form57F3;
    var txtFormJJ;
    var txtForm57f3;

    var cbo_Against;
    var pRequestOn;
    var cbo_RequestOn;

    var hidqtyoverridable;       
    var PreparedbyName;
    var PreparedbyID;
    var CheckedbyName;
    var CheckedbyID;
    var hidAoptions;
    var lblStatus;
 
function fnservice()
{
    return strService;
}

function fnElements()
{
    
    hidqtyoverridable = document.getElementById(pageCtrlStr + "hidqtyoverridable");
    hid_id = document.getElementById(pageCtrlStr + "hidid");
    txt_VNO = document.getElementById(pageCtrlStr + "txtVNO");
    txt_Date = document.getElementById(pageCtrlStr + "txtDate");
    txt_Reference = document.getElementById(pageCtrlStr + "txtReference");
    cbo_Incharge = document.getElementById(pageCtrlStr + "cboIncharge");
    cbo_StockPoint = document.getElementById(pageCtrlStr + "cboStockPoint");
    cbo_BranchT0 = document.getElementById(pageCtrlStr + "cboBranchT0");
    txt_Remarks = document.getElementById(pageCtrlStr + "txtRemarks");
    hid_year = document.getElementById(pageCtrlStr + "hidyear");
    hid_Date = document.getElementById(pageCtrlStr + "hiddate");
    //btn_item=document.getElementById(ctrlstrgridbtn+ "btnitem");
    gv_ID=document.getElementById(ctrlstrgrid+ "GV_IdeaGrid");
    btn_item = document.getElementById(ctrlstrgridbtn + "btn_Item");
    hidreateoverride = document.getElementById(pageCtrlStr + "hidqtyoverridable");
    cboPurpose = document.getElementById(pageCtrlStr + "cboPurpose");
    txtNatureProcess = document.getElementById(pageCtrlStr + "txtNatureProcess");
    txtDuration=document.getElementById(pageCtrlStr+"txtDuration");
    txtTransport = document.getElementById(pageCtrlStr + "txtTransport");
    chkFormJJ = document.getElementById(pageCtrlStr + "chkFormJJ");
    chkForm57f3 = document.getElementById(pageCtrlStr + "chkForm57f3");
    hid_Formjj=document.getElementById(pageCtrlStr+ "hid_Formjj");
    hid_Form57F3=document.getElementById(pageCtrlStr+ "hid_Form57F3");
    btnFormJJ=document.getElementById(pageCtrlStr+ "btnFormJJ");
    btnForm57f3=document.getElementById(pageCtrlStr+ "btnForm57f3");
    txtFormJJ=document.getElementById(pageCtrlStr+ "txtFormJJ");
    txtForm57f3=document.getElementById(pageCtrlStr+ "txtForm57f3");

    cbo_Against = document.getElementById(pageCtrlStr + "cboAgainst");
    pRequestOn = document.getElementById(pageCtrlStr + "pRequestOn");
    cbo_RequestOn = document.getElementById(pageCtrlStr + "cboRequestOn");
    hidqtyoverridable = document.getElementById(pageCtrlStr + "hidqtyoverridable");

    PreparedbyName=document.getElementById(pageCtrlStr+ "Preparedby_txtsearch");
    PreparedbyID=document.getElementById(pageCtrlStr+ "Preparedby_id");
    CheckedbyName=document.getElementById(pageCtrlStr+ "Checkedby_txtsearch");
    CheckedbyID=document.getElementById(pageCtrlStr+ "Checkedby_id");
    hidAoptions = document.getElementById(pageCtrlStr + "hidAoptions");
    lblStatus = document.getElementById(pageCtrlStr + "lblStatus");
    hidSessionId = document.getElementById(pageCtrlStr + "hidGID");
}

function fnvalidate()
{
    
    var strerrmsg="";
    if(fnRestrictSplChars()==false)
    return false;
    fnElements();


    if(trimAll(txt_Date.value)=="")
        strerrmsg="Date \n";

    if(cbo_StockPoint.value=="-1")
        strerrmsg+="StockPoint \n";

    if(cbo_BranchT0.value=="-1")
        strerrmsg+="BranchTO \n";


    if(cbo_Incharge.value=="-1")
        strerrmsg+="Incharge \n";

    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
    if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
        strerrmsg+="Stock Outward Date should be Less than or Equal to Current Date\n";
    else
    {
        var strErrdt=fnChkFinDate(txt_Date.value,"Stock Outward");
        if(strErrdt!="1")
        strerrmsg +=strErrdt;
    }       


    if(chkFormJJ.checked==true)
    if(cboPurpose.value=="-1")
        strerrmsg+="Purpose \n";

    if(chkForm57f3.checked==true)
    if(trimAll(txtNatureProcess.value)=="")
        strerrmsg+="ProcessToDo \n";    


    if(gv_ID.rows.length<=1 || gv_ID==null )
        strerrmsg+="Item Details \n";
    //            if(PreparedbyID.value=="")   
    //                strerrmsg+="Prepared by \n";
    //            if(CheckedbyID.value=="")
    //                strerrmsg+="Checked by \n"; 

    var intRemLen= txt_Remarks.value.length;
    if(intRemLen>1000) 
        strerrmsg+="Remarks length should be with in 1000 Characters";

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
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                    strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                    strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                    strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cbo_Incharge.value,1);
                    strparam += fnconcat("ToBranchID" , OleDbTypeInteger  , cbo_BranchT0.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric  , "TQty",1);
                    strparam += fnconcat("TotalAmount" , OleDbTypeNumeric  , "TAmount",1);
                    //Selvakumar - 28-Mar-2011
                    strparam += fnconcat("Against" , OleDbTypeInteger  ,cbo_Against.value,1);
                    if(cboPurpose.value=="-1")
                        strparam += fnconcat("Purpose" , OleDbTypeVarChar  ,"",1);
                    else
                        strparam += fnconcat("Purpose" , OleDbTypeVarChar  ,cboPurpose.options[cboPurpose.selectedIndex].text,1);
                    strparam += fnconcat("ProcessToDo" , OleDbTypeVarChar  ,txtNatureProcess.value,1);
                    strparam += fnconcat("Duration" , OleDbTypeVarChar  ,fnNewLineChar(txtDuration.value),1);
                    strparam += fnconcat("Transport" , OleDbTypeVarChar  ,fnNewLineChar(txtTransport.value),1);
                    strparam += fnconcat("PreparedBy" , OleDbTypeInteger  ,PreparedbyID.value,1);
                    strparam += fnconcat("CheckedBy" , OleDbTypeInteger  ,CheckedbyID.value,1);
                    //*Selvakumar - 28-Mar-2011//   
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                    //strparam += fnconcat("FAVoucherID" , OleDbTypeBigInt  ,0,1);
                    
                    if(chkFormJJ.checked==true)
                        strparam +="^1^0";
                    else
                        strparam +="^0^0";
                        
                    if(chkForm57f3.checked==true)
                        strparam +="^1^0";
                    else
                        strparam +="^0^0";
                        
                    strparam +="?" + hidqtyoverridable.value;        
                        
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
                    ModeF=1;
                    strparam = fnconcat("StockOutBID" , OleDbTypeBigInt  ,hid_id.value,1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                    strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                    strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                    strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                    strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cbo_Incharge.value,1);
                    strparam += fnconcat("ToBranchID" , OleDbTypeInteger  , cbo_BranchT0.value,1);
                    strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric  , "TQty",1);
                    strparam += fnconcat("TotalAmount" , OleDbTypeCurrency  , "TAmount",1);
                    //Selvakumar - 28-Mar-2011
                    strparam += fnconcat("Against" , OleDbTypeInteger  ,cbo_Against.value,1);
                    if(cboPurpose.value=="-1")
                        strparam += fnconcat("Purpose" , OleDbTypeVarChar  ,"",1);
                    else
                        strparam += fnconcat("Purpose" , OleDbTypeVarChar  ,cboPurpose.options[cboPurpose.selectedIndex].text,1);
                    strparam += fnconcat("ProcessToDo" , OleDbTypeVarChar  ,txtNatureProcess.value,1);
                    strparam += fnconcat("Duration" , OleDbTypeVarChar  ,fnNewLineChar(txtDuration.value),1);
                    strparam += fnconcat("Transport" , OleDbTypeVarChar  ,fnNewLineChar(txtTransport.value),1);
                    strparam += fnconcat("PreparedBy" , OleDbTypeInteger  ,PreparedbyID.value,1);
                    strparam += fnconcat("CheckedBy" , OleDbTypeInteger  ,CheckedbyID.value,1);
                    //*Selvakumar - 28-Mar-2011//
                    strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                    //strparam += fnconcat("FAVoucherID" , OleDbTypeBigInt  ,0,1);
                    strparam+= "^"+txt_VNO.value;
                    
                    if(chkFormJJ.checked==true)
                        strparam +="^1^"+ hid_Formjj.value;
                    else                 
                        strparam +="^0^"+ hid_Formjj.value;
                        
                    if(chkForm57f3.checked==true)
                        strparam +="^1^"+ hid_Form57F3.value;
                    else
                        strparam +="^0^"+ hid_Form57F3.value;
                        
                    strparam +="?" + hidqtyoverridable.value;    
                        
                    return strparam + "^" + hidSessionId.value;
                    break;
                     }
                       else
                       {
                       alert("Update the Grid Details");
                       return "";
                        }   


                case "delete":
                    ModeFlag=true;
                    ModeF=1;
                    strparam = fnconcat("StockOutBID" , OleDbTypeBigInt  ,hid_id.value,1);
                    strparam += fnconcat("FormJJID" ,OleDbTypeBigInt,hid_Formjj.value,1);
                    strparam += fnconcat("Form57ID" ,OleDbTypeBigInt,hid_Form57F3.value,0);
                    return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;
                    break;

                case "Search":
                    return "../Search/Search2005.aspx?tgnm=sr_SOBranch";
                    break;
                case "Report":
                    window.open("../Reports/RP_StockOutBranchReg.aspx");
                    break;
                case "print":
                    window.open("../Reports/RP_StockOutBranch.aspx?StockOutBID="+hid_id.value);
                    break;
            case "clear":
                return hidSessionId.value;
                break;

            }

}
        
function fnChkList()
{
fnElements();
window.open("../Reports/RP_StockOutBranch.aspx?StockOutBID="+hid_id.value + "&flag=" +1);
}
 
function updateChecking()
{
  fnGetGridElements();
  if(trimAll(txtitem.value)=="")
  return true;
  else
  return false;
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
        if(result!="-1")
        fnDisErr("Stock Out Branch:"+result, 1, "Insertion", "Inserted" ,lblMsg );
        else
        fnDisErr("Stock Out Branch",result, "Insertion", "Inserted" ,lblMsg );
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var ponoid= result.split(":");
            if(fnIsValidNumber(ponoid[1])==true)
            {
                txt_VNO=document.getElementById(pageCtrlStr+"txtVNO");   
                txt_VNO.value = ponoid[1];
                hid_id=document.getElementById(pageCtrlStr+"hidid");
                hid_id.value =  ponoid[0];
                lblMsg.innerHTML ="<b>New  Stock Out Branch :"+ ponoid[1]+ " </b>  Successfully Saved."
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
        fnDisErr("Stock Out Branch", result, "Updation", "Updated",lblMsg  );
        fnusrctrl_moddelBlock();
    }
    else
    {
        if (fnIsValidNumber(result) == true) {
            if (parseInt(result) > 0) {
                fnDisErr("Stock Out Branch", result, "Updation", "Updated", lblMsg);
              
                fnctrlSetting();
            }
            else {
                divamod.style.display = "table-cell";
                lblMsg.innerText = result;
            }
        }
        else {
            divamod.style.display = "table-cell";
            lblMsg.innerText = result;
        }
    }
}

function fnDelete(result)
{
    lblMsg = document.getElementById("lblmsg");

    if (result.includes("already deleted")) {
        lblMsg.innerHTML = result
        return;
    }
     fnDelDisErr("Stock Out Branch", result, "Deletion", "Deleted",lblMsg  );
}

            
//            function fnclear()
//                {    

//                    fnElements();
//                    
//                    if(ModeF=="")
//                        {
//                            txt_VNO.value="";
//                            hid_id.value="0";
//                            postBackHiddenField(ctrlBasestr+"hidSessclr");
//                        }
//                    
//                    ModeF="";
//                    
//                    if(ModeFlag==false) 
//                        {
//                        hid_id.value="";
//                        txt_VNO.value="";
//                        txt_Date.value=hid_Date.value;
//                        txt_Reference.value="";
//                        cbo_Incharge.value="-1";
//                        cbo_StockPoint.value="-1";
//                        cbo_BranchT0.value="-1";
//                        txt_Remarks.value="";
//                       hid_year.value="";
//                        //hid_Date.value="";
//                       ModeFlag=true;
//                        }
////                    GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
////                    GridBtnAdd.style.display="none";
////                    GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
////                    GridBtnClear.style.display="none";

//                 var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
//                 if(GridBtnAdd!=null)
//                 GridBtnAdd.style.display="none";
//                 
//                 var GridBtnUpdate =document.getElementById( ctrlstrgrid + "GridView_btnUpdate");
//                 if(GridBtnUpdate!=null)
//                 GridBtnUpdate.style.display="none";
//                 
//                 var GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
//                 if(GridBtnClear!=null)
//                 GridBtnClear.style.display="none";

//                    
//                    for(i=0;i<gv_ID.rows.length;i++)
//                    {
//                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
//                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
//                    }
//                    
//                    btn_item.style.display="none";
//                    gv_ID.disabled=true;
//                    
//                   var divaadd=document.getElementById("divadd");
//                   divadd.style.display ="table-cell";
//                   fnusctrl_Clear();
//                }

function fnclear()
{    
    
    fnElements();

    if(ModeF=="")
    {
        txt_VNO.value="";
        hid_id.value="0";
        postBackHiddenField(ctrlBasestr+"hidSessclr");
    }

    ModeF="";

    if(ModeFlag==false) 
    {
        hid_id.value="0";
        txt_VNO.value="";
        txt_Date.value=hid_Date.value;
        txt_Reference.value="";
        cbo_Incharge.value="-1";
    //    cbo_StockPoint.value="-1";
        cbo_BranchT0.value="-1";
        cboPurpose.value="-1";
        txtNatureProcess.value="";
        txtDuration.value="";
        txtTransport.value="";
        
        txt_Remarks.value="";
        hid_id.value="0";
        cbo_StockPoint.disabled=false;
        cbo_BranchT0.disabled=false;
        chkFormJJ.checked=false;
        chkForm57f3.checked=false;
        hid_Formjj.value="0";
        hid_Form57F3.value="0";
        btnFormJJ.style.display="none";
        btnForm57f3.style.display="none";
        txtFormJJ.value="";
        txtForm57f3.value="";
        PreparedbyName.value="";
        PreparedbyID.value="";
        CheckedbyName.value="";
        CheckedbyID.value="";
        lblStatus.innerText = "";
        if(hidAoptions.value=="NOT REQUIRED")
        {
            cbo_Against.value="1";
            cbo_Against.disabled=true;
            pRequestOn.style.display ="none";
        }
        else if(hidAoptions.value=="COMPULSORY")
        {
            cbo_Against.value="2";
            cbo_Against.disabled=true;
            pRequestOn.style.display ="table-cell";
        }
        else if(hidAoptions.value=="OPTIONAL")
        {
            cbo_Against.value="1";
            //cbo_Against.disabled=true;
            pRequestOn.style.display ="none";
        }
        
        postBackHiddenField(ctrlBasestr+"hidSessclr");
        ModeFlag=true;
    }
    //                    GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
    //                    GridBtnAdd.style.display="none";
    //                    GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
    //                    GridBtnClear.style.display="none";

    var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
    if(GridBtnAdd!=null)
        GridBtnAdd.style.display="none";

    var GridBtnUpdate =document.getElementById( ctrlstrgrid + "GridView_btnUpdate");
    if(GridBtnUpdate!=null)
        GridBtnUpdate.style.display="none";

    var GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
    if(GridBtnClear!=null)
        GridBtnClear.style.display="none";


    for(i=0;i<gv_ID.rows.length;i++)
    {
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
    }

    btn_item.style.display="none";
    gv_ID.disabled=true;

    var divaadd=document.getElementById("divadd");
    divadd.style.display ="table-cell";
    fnusctrl_Clear();
}
                    
function fnFormatGrid()
{
    var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
    var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
    if(trimAll(hid_GridFormat.value)!="")
    {
        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
        fnFormatIdeaGrid(ctrlstrgrid+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
    }
    var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
    if(hidActiveCtrlColorReQ.value=="1")
        fn_SetCtrlColors();
    fnload(1);
}
             
function fnGeneral()
{
  
}  

function fnpageload()
{

} 

function RequestHandlerload() 
{
//    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnpageload);
} 
    
function fnOpenPopUp(selindex)
{
    fnElements();
    var strerrmsg="";  

    if(trimAll(txt_Date.value)=="")
        strerrmsg = "Stock Out Branch Date \n";
        
    if(cbo_StockPoint.value=="-1")
        strerrmsg += "Stock Point \n";                    


    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
    //                if(selindex=="1")
    //                {
        window.open("../Search/GN_SOBranch_Search.aspx?DtNm=SessSOB&DetailFieldNm=StockOutBDetailID&chkRQ=0&ModIndex=2&Dt="+txt_Date.value+"&VoucherID="+ hid_id.value+"&StockPointID="+cbo_StockPoint.value);
        return true;
        //}
    //                if(selindex=="2")
    //                {
    //                
    //                }
    }

}
        
function SelectTextChange()
{
    fnElements();
    if(cbo_Against.value=="1")
        pRequestOn.style.display ="none";
    else
    {
        pRequestOn.style.display ="table-cell";
        cbo_RequestOn.value="-1";
    } 

    postBackHiddenField(pageCtrlStr+"Hid_against");  
}

function SelectBranchchange()
{
    fnElements();
    if(cbo_Against.value=="2")
        postBackHiddenField(pageCtrlStr+"Hid_against");
}
      
//      function AgainsChange()
//      {
//      postBackHiddenField(pageCtrlStr+"Hid_against");
//      } 

function fnFormJJPrint()
{
    hid_id=document.getElementById(pageCtrlStr+"hidid");
    window.open("../Reports/RP_FormJJ.aspx?ID="+hid_id.value + "&SQL=SOB");
}

function fnForm57Print()
{
    hid_id=document.getElementById(pageCtrlStr+"hidid");
    window.open("../Reports/RP_Challan57.aspx?ID="+hid_id.value + "&SQL=SOB");
}                     