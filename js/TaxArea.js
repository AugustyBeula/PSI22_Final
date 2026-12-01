// JScript File
var strService="TaxArea";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"$" + contentholder+"$";
var Pagectrlstr=masterctrl +"_" + contentholder+"_";
var AMDVCPagectrlstr=masterctrl +"_" + contentholder+"_" + "AMDVC_";

var txt_TaxAreaName;
var hid_TaxAreaID;
var hidmode;
var hid_SessPostBack;
var gvwBranches;

    function fnservice()
    {
        return strService;
    }

    function fnElements()
    {
        txt_TaxAreaName = document.getElementById(Pagectrlstr + "txtName");
        hid_TaxAreaID = document.getElementById(Pagectrlstr + "hid_TaxAreaID");
        hid_SessPostBack = document.getElementById(Pagectrlstr + "hid_SessPostBack");
        hidmode=document.getElementById(AMDVCPagectrlstr+"ctrlmode");
        gvwBranches = document.getElementById(Pagectrlstr + "gvwBranches");
    }
    
    function fnFormatGrid()             
    {
         fnPrintDisable();
    }
    function fnGeneral()
    {
    
    }
          
    function fnvalidate()
    {
        var strerrmsg="";
        fnElements();


        if(trimAll(txt_TaxAreaName.value)=="") 
            strerrmsg+="TaxArea Name\n";

        if(fnRestrictSplChars()==false)
           return false;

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
                ModeFlag=true;
                strparam  =fnconcat("TaxAreaId" , OleDbTypeInteger  ,0,1);
                strparam +=fnconcat("Name" , OleDbTypeVarChar  , txt_TaxAreaName.value,1);
                return strparam;
                break;
            case "update":
                ModeFlag=true;
                strparam = fnconcat("TaxAreaId" , OleDbTypeInteger  ,hid_TaxAreaID.value,1);
                strparam +=fnconcat("Name" , OleDbTypeVarChar  , txt_TaxAreaName.value,1);
                return strparam;
                break;
            case "delete":
                strparam = fnconcat("TaxAreaId" , OleDbTypeInteger  ,hid_TaxAreaID.value,0);
                return strparam;
                break;
            case "Search":
                return "../Search/Search2005.aspx?tgnm=sr_taxArea";
                break;
            case "Report":
                window.open("../Reports/RP_TaxArea.aspx");
                break;     
        }
    }
            
    function fnInsert(result)
    {
        var lblAlertMsg = document.getElementById("lblAlertMsg");
        if (lblAlertMsg != null)
            lblAlertMsg.innerHTML = "";
        var divadd = document.getElementById("divadd");
        var lblMsg = document.getElementById("lblmsg");
        if (result == -1 || result == -100)
        {
            divadd.style.display = "table-cell";
            if (result != "-1")
                fnDisErr("TaxAera:", result, "Duplication", "Duplication", lblMsg);
            else
                fnDisErr("TaxAera", result, "Insertion", "Inserted", lblMsg);

        }
        else
            {
        fnDisErr("TaxArea", result, "Insertion", "Inserted" ,lblMsg );
        fnclear();
        fnAddctrlSetting();
        fnPrintDisable();
        }
    }

    function fnUpdate(result)
    {
        var lblAlertMsg = document.getElementById("lblAlertMsg");
        if (lblAlertMsg != null)
            lblAlertMsg.innerHTML = "";
        var lblMsg=document.getElementById("lblmsg");
        fnDisErr("TaxArea", result, "Updation", "Updated",lblMsg  );
        fnctrlSetting();
        fnPrintDisable();
    }

    function fnDelete(result)
    {
        var lblAlertMsg = document.getElementById("lblAlertMsg");
        if (lblAlertMsg != null)
            lblAlertMsg.innerHTML = "";
        var lblMsg=document.getElementById("lblmsg");
        fnDelDisErr("TaxArea", result, "Deletion", "Deleted",lblMsg  );
    }
        
    function fnclear()
    {
        fnElements();
        
         if (gvwBranches != null)
          {
            gvwBranches.style.display="none";
          }
        
        if(ModeFlag==false)
        {
            txt_TaxAreaName.value=""
            txt_TaxAreaName.disabled=false;
            fnusctrl_Clear();
            txt_TaxAreaName.focus();
        }
        if(ModeFlag==true)
        {
            txt_TaxAreaName.disabled=true;
            //txt_TaxAreaNameID.disabled=true;
        }
        
        if(ModeFlag==true)
         {
         var divamod=document.getElementById("divmod");
                if(divamod!=null)
                divamod.style.display="none";
         }

        //fnload(1);
      
      /*
          var divaadd=document.getElementById("divadd");
              divaadd.style.display="table-cell";
          var divamod=document.getElementById("divmoddel");
              divamod.style.display="none";
              
      */
    }