// JScript File
var strService="CostCentre";
var masterctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_";
var lstcntrl="IdeatecMaster" + "_" + contentholder+"_";


var hid_id;
var hidFillGroupNames;
var hid_SessClear;
var txtName;
var usrctrlGroupName;
var usrctrlGroupNameID;
var divGroup;
var chkGroup;
  
    function fnservice()
    {
        return strService;
    }
    
    function fnElements()
    {          
        hid_id=document.getElementById(ctrlstr+"hid_id");
        hidFillGroupNames=document.getElementById(ctrlstr+"hidFillGroupNames");
        hid_SessClear=document.getElementById(ctrlstr+"hid_SessClear");
        txtName=document.getElementById(ctrlstr+"txtName");
        usrctrlGroupName=document.getElementById(ctrlstr+"usrctrlGroupName_txtsearch");
        usrctrlGroupNameID=document.getElementById(ctrlstr+"usrctrlGroupName_id");
        divGroup=document.getElementById(ctrlstr+"divGroup");
        chkGroup=document.getElementById(ctrlstr+"chkGroup");
    }
    
    function fnvalidate()
    { 
        var strerrmsg="";
        fnElements();
        if(trimAll(txtName.value)=="") 
            strerrmsg+="Name\n";
            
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
        var strGLP;
        var strparam="";

        fnElements();

        switch(methodType)
        {
            case "insert":
                ModeFlag=true;
                strparam = fnconcat("Fa_CostCentreID" , OleDbTypeBigInt  ,  0,1);
                strparam += fnconcat("Name" , OleDbTypeVarChar  ,trimAll(txtName.value),1);
                if (usrctrlGroupNameID.value !="")
                {    
                    strGPL = usrctrlGroupNameID.value.split(":");
                    strparam += fnconcat("GroupLevel" , OleDbTypeTinyInt,parseInt(strGPL[1])+1,1);
                    strparam += fnconcat("CCGroupID" , OleDbTypeInteger,strGPL[0],1);
                    strparam += fnconcat("FA_CostCentreParentID" , OleDbTypeBigInt,strGPL[2],1);
                }
                else
                {
                    strparam += fnconcat("GroupLevel" , OleDbTypeTinyInt,0,1);
                    strparam += fnconcat("CCGroupID" , OleDbTypeInteger,1,1);
                    strparam += fnconcat("FA_CostCentreParentID" , OleDbTypeBigInt,0,1);
                }   
            
                if(chkGroup.checked==true)
                strparam += fnconcat("IsGroup" , OleDbTypeTinyInt  , 1,1);
                else
                strparam += fnconcat("IsGroup" , OleDbTypeTinyInt  ,0,1);
                return strparam;
            break;  
            
            case "update":
                ModeFlag=true;
                strparam = fnconcat("Fa_CostCentreID" , OleDbTypeBigInt ,hid_id.value,1);
                strparam += fnconcat("Name" , OleDbTypeVarChar  ,trimAll(txtName.value),1);
                if (usrctrlGroupNameID.value !="")
                {    
                    strGPL = usrctrlGroupNameID.value.split(":");
                    strparam += fnconcat("GroupLevel" , OleDbTypeTinyInt,parseInt(strGPL[1])+1,1);
                    strparam += fnconcat("CCGroupID" , OleDbTypeInteger,strGPL[0],1);
                    strparam += fnconcat("FA_CostCentreParentID" , OleDbTypeBigInt,strGPL[2],1);
                }
                else
                {
                    strparam += fnconcat("GroupLevel" , OleDbTypeTinyInt,0,1);
                    strparam += fnconcat("CCGroupID" , OleDbTypeInteger,1,1);
                    strparam += fnconcat("FA_CostCentreParentID" , OleDbTypeBigInt,0,1);
                }   
            
                if(chkGroup.checked==true)
                strparam += fnconcat("IsGroup" , OleDbTypeTinyInt  , 1,1);
                else
                strparam += fnconcat("IsGroup" , OleDbTypeTinyInt  ,0,1);                
                return strparam;
            break;  

            case "delete":
                return strparam;
            break;

            case "Search":
                return "../Search/GN_SearchCostCentre.aspx";
            break;
            
            case "view":
                return strparam;
            break;

            case "Report":
                //window.open("../Reports/RP_Executive.aspx");
            break;     
        }

    }
            
     
        
    function fnInsert(result)
    { 
        lblMsg=document.getElementById("lblmsg");
        var lblAlertMsg=document.getElementById("lblAlertMsg");
        if(lblAlertMsg!=null)
            lblAlertMsg.innerHTML="";
            
        var divaadd=document.getElementById("divadd");
        if(!isNaN(result))
            fnDisErr("Cost Centre", result, "Insertion", "Inserted" ,lblMsg );
        else
        {
            divadd.style.display ="table-cell";
            lblMsg.innerText =result;
        }
    }

    function fnUpdate(result)
    {
        lblMsg=document.getElementById("lblmsg");
        var lblAlertMsg=document.getElementById("lblAlertMsg");
        if(lblAlertMsg!=null)
            lblAlertMsg.innerHTML="";
            
        var divamod=document.getElementById("divmod");
        if(!isNaN(result))
            fnDisErr("Cost Centre", result, "Updation", "Updated",lblMsg  );
        else
        {
            divamod.style.display="table-cell";
            lblMsg.innerText =result;
        }
    }
    
    function fnDelete(result)
    {
        var lblMsg=document.getElementById("lblMsg");
        if(!isNaN(result))
            fnDelDisErr("Cost Centre", result, "Deletion", "Deleted",lblMsg);
        else
            fnDelErr("Cost Centre",lblMsg);
    }

    function fnclear()
    {
        fnElements(); 
        if(ModeFlag==false) 
        {          
            hid_id.value="";
            hidFillGroupNames.value="";
            txtName.value="";
            usrctrlGroupName.value="";
            usrctrlGroupNameID.value="";
            chkGroup.checked=false;
            
            fnusctrl_Clear();
            txtName.focus();
        }
        fnusctrl_Clear();                 
    }

function fnFormatGrid()
{
   var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
   if(hidActiveCtrlColorReQ.value=="1")
        fn_SetCtrlColors();
   
   fnload(1);        
}
                
         
function fnCostCentreselected()
{
    fnElements();
    var strGLP;
     
    txt_CostCentreID=document.getElementById(lstcntrl+"usrctrlCostCentre_id"); 
    
    strGPL = txt_CostCentreID.value.split(":");
    hid_CostCentreID=document.getElementById(ctrlstr+"hid_CostCentreID");
    hid_CostCentreID.value= strGPL[2];
              
}

function fnValidateSelect()
{
    fnElements();
  
    txt_CostCentreID= document.getElementById(lstcntrl+"usrctrlCostCentre_id"); 
  
    if(txt_CostCentreID.value=="")
    {
        alert('Please select any CostCentre');
        return false;
    }
    else
    {
        strGPL = txt_CostCentreID.value.split(":");
        hid_CostCentreID=document.getElementById(lstcntrl+"hid_CostCentreID");
        hid_CostCentreID.value= strGPL[2];
    }
          
    return true;
}


function fnOnclick()
{
    window.open('../Search/GN_SearchCostCentre.aspx','_self')
}           