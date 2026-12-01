// JScript File
var masterctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var Gridctrlstrl=masterctrl +"_" + contentholder+"_" + "FIRSTLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";

    function fnGridValidate()
        {
            fnElements();
            fnGridBtnCtrl(false, pageCtrlStr);
            
            var strerrmsg="";
            if(fnRestrictSplChars()==false)
                return false;
                
            txt_Value=document.getElementById(Gridctrlstrl+"txt_Value");
            
            if(trimAll(txt_Value.value)=="") 
                strerrmsg+="Value\n";
                
            if(trimAll(cboPropertyName.value)=="-1") 
                strerrmsg+="Property Name\n";
                
            if(trimAll(cboPropertyGroup.value)=="-1") 
                strerrmsg+="Property Group\n";
                
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                fnGridBtnCtrl(true, pageCtrlStr);
                return false;
            }
            else
                return true;
        }
