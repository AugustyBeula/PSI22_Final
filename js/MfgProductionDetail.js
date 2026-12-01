// JavaScript Document
//var strService = "JobCardService";

var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var ctrlBasestr = masterctrl + "_" + contentholder + "_";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

function fnElements() {
    
    hidid = document.getElementById(pageCtrlBaseStr + "hidJobID");
    hidJobItem=document.getElementById(pageCtrlBaseStr + "hidJobItem");
    hidJobItemId=document.getElementById(pageCtrlBaseStr + "hidJobItemId");
    cboJobItem=document.getElementById(pageCtrlBaseStr + "cboJobItem");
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
function fnrefresh()
{
    
    postBackHiddenField(pageCtrlBaseStr+"hidrefresh")
}
function fnopenissue()
{   
    
    fnElements();    
    if (cboJobItem.value=="0" || cboJobItem.value==""||cboJobItem.value =="-1")
    {
      alert("Select JobItem");
      return false;
    }
    else
    {
    window.open("../Manufacture/TN_Production_Issues.aspx?id=0&jobval=" + hidid.value+"&ItemId=" +cboJobItem.value);
    return true;
    }
   // window.open("../Manufacture/TN_Production_Issues.aspx");

}
function fnopenreturn()
{
    
    fnElements();
    if (hidJobItem.value=="0" || hidJobItem.value=="")
    {
      alert("Select JobItem");
      return false;
    }
    else
    {
//    window.open("../Manufacture/TN_Production_Return.aspx");
     window.open("../Manufacture/TN_Production_Return.aspx?id=0&jobval=" + hidid.value+"&ItemId=" + cboJobItem.value);
    return true;
    }

}
function fnGeneral() {

}


function fnFormatGrid() {
    
   
}

function fnJobStageSelect()
{
    
   fnElements();
   postBackHiddenField(pageCtrlBaseStr+"hidJobItem");
}

function fnopenTest(ProductionIssueID, JobId) {
    
       window.open('../Manufacture/TN_Production_Issues.aspx?id=' + ProductionIssueID + '&JobVal=' + JobId);             
       return true;
   }
  function CloseWindow() {
       // window.open('', '_parent', '');
        //window.close();        
    }  
  function fnProductionReturn(ProductionIssueID, JobId) {
      
       window.open('../Manufacture/TN_Production_Return.aspx?id=' + ProductionIssueID + '&JobVal=' + JobId);             
       return true;
   }
