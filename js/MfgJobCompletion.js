var strService="MfgJobCompletion";
var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var ctrlBasestr = masterctrl + "_" + contentholder + "_";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "grdCConsumableCostGrid"+ "_"+"SECONDLEVEL" +"_";

var hidSummaryFlag;
var txtDate;
var gvwSummary;
var gv_ID;
var chkresult;
var btnPrint;
var hidJobDt;
var hidCurDt;
var btnNew;
var btnCanclCompletion;
var hidJobItem;
var cboJobItem;
function fnElements()
 {
    hidid = document.getElementById(pageCtrlBaseStr + "hidid");
    hidSummaryFlag=document.getElementById(pageCtrlBaseStr+"hidSummaryFlag");
    txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    gvwSummary=document.getElementById(pageCtrlBaseStr+"gvwSummary");
    btnPrint=document.getElementById(pageCtrlBaseStr+"btnPrint");
    btnNew=document.getElementById(pageCtrlBaseStr+"btnNew");
    hidJobDt=document.getElementById(pageCtrlBaseStr+"hidJobDt");
    hidCurDt=document.getElementById(pageCtrlBaseStr+"hidCurDt");
    btnCanclCompletion=document.getElementById(pageCtrlBaseStr+"btnCanclCompletion");
    hidJobItem=document.getElementById(pageCtrlBaseStr + "hidJobItem");
    cboJobItem =document.getElementById(pageCtrlBaseStr + "cboJobItem");
}

function getPdf()
    {
           
        fnElements();
        window.open("../Reports/RP_PostCostingPrint.aspx?flag="+hidid.value+"&ItemID="+cboJobItem.value);
        return true;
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
} // JavaScript Document



function fnGeneral() {

}

function fnFormatGrid() {
    var hid_GridFormat = document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
    if (trimAll(hid_GridFormat.value) != "") {
        var strData = hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
        fnFormatIdeaGrid(pageCtrlStr + "GV_IdeaGrid", strData, RatePrecision.value);
    }
    
}
function fntxtPercentageChange()
{
    fnElements();

    for (inti = 1; inti < gvwSummary.rows.length; inti++) {

        if ((inti + 1) < 10)
            strPrefix = "gvwSummary_ctl0";
        else
            strPrefix = "gvwSummary_ctl";

        txtPercent = document.getElementById(pageCtrlBaseStr + strPrefix + (inti + 1) + "_txtPercent");

        strdesc = gvwSummary.rows[inti].cells[0].innerText;

        if (inti == 2 || inti == 7) {
            if (trimAll(txtPercent.value) == "")
                txtPercent.value = "0.00"
        }
    }

  hidSummaryFlag.value="0"; 
  postBackHiddenField(ctrlBasestr+"hidSummaryChange");

}
function fnCtrlvisible()
{
    var divaadd=document.getElementById("divadd");
    var divamod=document.getElementById("divmod");        
    var divadel=document.getElementById("divdel");    
    var divaSearch=document.getElementById("divSearch");     
    var divaReport=document.getElementById("divReport");
    var divaReset = document.getElementById("divReset");
    
    divadd.style.display ="none";
    divamod.style.display="table-cell";
    divadel.style.display="none";
    divaSearch.style.display="none";
    divaReport.style.display="none";
    divaReset.style.display="none";
}  

function CallWebMethod(methodType)
{
    lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText ="";



    fnElements();


    var strparam="";

    switch(methodType)
    {
        case "insert":
            ModeFlag=true;
            return strparam 
            break;


        case "update":
            ModeFlag=true;
           if (chkresult==true)
           {
                strparam = fnconcat("JobID" , OleDbTypeBigInt  ,hidid.value,1);
                strparam += fnconcat("JobStatusDate" ,OleDbTypeDBDate   ,txtDate.value,1);
                strparam += fnconcat("CompletedExecutiveID" , OleDbTypeInteger,"EID",1);
                strparam += fnconcat("ItemId" , OleDbTypeBigInt  ,cboJobItem.value,0);
                return strparam;
                break;    
            }
    

        case "delete":
            ModeFlag=true;
            fnGridClear();
            fnElements();
            
            strparam = fnconcat("JobID" , OleDbTypeBigInt  ,hidid.value,1);
            strparam += fnconcat("ItemId" , OleDbTypeBigInt  ,cboJobItem.value,0);
            return strparam;
            break;

        case "Search":                                                                 
            return "../Search/Search2005.aspx?tgnm=sr_invoice";
            break;

        case "Report":
        //      window.open("../Reports/RP_PurchaseReceipt.aspx");
            break;

        case "print":
            window.open("../Reports/RP_SalesInvoice.aspx?SaleID="+hidpb.value);
            break;
        }

}
function fnDelete(result)
{

    var lblMsg=document.getElementById("lblMsg");
    fnElements();
    if(!isNaN(result))
    {
    fnDelDisErr("Job Completion", result, "Cancellation", "Cancelled",lblMsg);
    btnPrint.disabled = true;
    btnNew.disabled = false;
    btnCanclCompletion.disabled=true;
    }
    else
    {
    fnDelErr("Job Completion",lblMsg);
    }
}
function fnclear()
{    
    fnElements();
   
//    if  (ModeFlag==false)
//    {
//   
//    }

    if (gv_ID!= null)
    {
        for(i=0;i<gv_ID.rows.length;i++)
        {
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
        }
        gv_ID.disabled=true;
    }
    GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
    GridBtnAdd.style.display="none";
    GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
    GridBtnClear.style.display="none";
    
//    if(gvwSummary!=null)
        gvwSummary.disabled = true
        
//    if (gv_ID2!= null)
//    {
//        for(i=0;i<gv_ID2.rows.length;i++)
//        {
//            gv_ID2.rows(i).cells(gv_ID2.rows(i).cells.length-1).style.display="none";
//            gv_ID2.rows(i).cells(gv_ID2.rows(i).cells.length-2).style.display="none";
//        }
//            gv_ID2.disabled=true;
//    }

//    GridBtnAdd =document.getElementById( pageCtrlStrlc + "GridView_btnAdd");
//    GridBtnAdd.style.display="none";
//    GridBtnClear=document.getElementById( pageCtrlStrlc + "btnClear");
//    GridBtnClear.style.display="none";

//    GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
//    GridBtnAdd.style.display="none";
//    GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
//    GridBtnClear.style.display="none";

    
//    //JobStatus.disabled=true;
//    cboIncharge.disabled=true;
//    cboInchargeIns.disabled=true;
   
}
function fnvalidate()
{
   
   var strerrmsg="";
    strmessage = "";
    fnElements();

      
    chkresult = confirm("Are you sure to set the job as Completed");
    
    
      
      
if(chkresult==true)
{
// if(gv_ID.rows.length<=1 || gv_ID==null )
//        strerrmsg+="Item Details \n";
//        
//    if (gv_ID.rows.length<1)
//    {
//     strerrmsg+="Valid data for Consumable Cost\n";
//    }
//    if (gvwSummary.rows.length<1)
//    {
//      strerrmsg+="Valid data for Summary Grid\n";
//    }
//    if (trimAll(txtDate.value)=="")
//    strerrmsg+="Job completed date\n";
//      if (trimAll(txtDate.value)=="")
//      strerrmsg+="Job completed date\n";
      if(fnCompareDt(txtDate.value,hidJobDt.value)==2)
      {
       strerrmsg+="Job Completion Date should be greater than or equal to Job Date"
      }
      
      if(fnCompareDt(txtDate.value,hidCurDt .value)==1)
      {
       strerrmsg+="Date Should be less than of Current Date"
      }
      
    OuterLoop:

        for (inti = 1; inti < gvwSummary.rows.length; inti++) {

            if ((inti + 1) < 10)
                strPrefix = "gvwSummary_ctl0";
            else
                strPrefix = "gvwSummary_ctl";

            txtPercent = document.getElementById(pageCtrlBaseStr + strPrefix + (inti + 1) + "_txtPercent");

            strdesc = gvwSummary.rows[inti].cells[0].innerText;

            if (inti == 2 || inti == 7) {
                if (trimAll(txtPercent.value) > 99.99)
                    strerrmsg += strdesc += " must be less than or Equal to 99.99% \n";
                if (strerrmsg != "")
                    break OuterLoop;
            }
        }

    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
        return true;
 }
 else
   return false;
}
function fnservice()
{    
    return strService;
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
        fnDisErr("Job Completion", result, "Updation", "Updated",lblMsg);
        fnusrctrl_moddelBlock();
    }
    else
    {
        if(result=="1")
        {
            fnDisErr("Job Completion", result, "Updation", "Updated",lblMsg);
            btnPrint.disabled = false;
            btnNew.disabled = true;
            fnctrlSetting();
            //btnMod.disabled=true;
        }
        else
        {
            divamod.style.display="none";
            
            lblMsg.innerText=result;
            if(lblMsg.innerText=="False") //shan
            lblMsg.innerText="The Information Not Updated"; //shan
            fnclear();
        }
    }
}
function fnGridClear()
{
    fnElements();
   

    GridBtnAdd=document.getElementById( pageCtrlStr + "GridView_btnAdd");
    GridBtnAdd.style.display="none";

    postBackHiddenField(pageCtrlBaseStr+"hidcancelcompletion");
 
}

function fnOpenProdExp()
{
    fnElements();
    window.open("../Manufacture/TN_Production_Expenses.aspx?id=0&jobid=" + hidid.value);

}

 function fnrefresh()
{
    postBackHiddenField(pageCtrlBaseStr+"hidrefresh")
}

function fnJobItemSelect()
{
   fnElements();
   postBackHiddenField(pageCtrlBaseStr+"hidJobItem");
}