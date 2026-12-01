// JScript File
 var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var usrctrlPartNumber;
  var usrctrlPartNumberid;
  var usrctrlItem;
  var usrctrlItemid;
  var hidPartNumber;
  var hidItem;
  var hidExecutive;
  var hidExecName;
  var usrctrlExec;
  var usrctrlExecid;
  var strCheckParam;
  var usrctrlCustomer;
  var hidCustomer;
  var usrctrlForm;
  var usrctrlFormid;
  var hidFormID;
  var hidForm;
  
  
    function fnbranchvalidate()
    {
        var strerrmsg="";
        var cboFromBranch=document.getElementById(pageCtrlBaseStr+"cboFromBranch");
        var cboToBranch=document.getElementById(pageCtrlBaseStr+"cboToBranch");
        if(cboFromBranch.value!=-1 && cboToBranch.value!=-1)
        {
            if(cboFromBranch.value==cboToBranch.value)
            strerrmsg = " Choose Different Branches \n"
        
        }
        if(strerrmsg!="")
        {
            alert(strerrmsg);
            return false;
        }
        else
            return true;
    
    
    }
