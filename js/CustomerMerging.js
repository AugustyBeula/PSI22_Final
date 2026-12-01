    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlSourceStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var pageCtrlDestinationStr=masterctrl +"_" + contentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
    var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
    var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
      
    var gv_SourceID;
    var gv_DestinationID;
    var lblErrMsg;
    
    function fnGetGridElements()
    {
        gv_SourceID = document.getElementById(pageCtrlSourceStr + "GV_IdeaGrid");
        gv_DestinationID = document.getElementById(pageCtrlDestinationStr + "GV_IdeaGrid");
        lblErrMsg = document.getElementById(ctrlBasestr + "lblErrMsg");
    }
    
           
    function fnFormatGrid()
    {
    }
           
//    function fnRefresMsg(strMsg)
//    {
//        lblErrMsg=document.getElementById(ctrlBasestr + "lblErrMsg");
//        lblErrMsg.innerText = strMsg;
//    }
            
    function fnPropretyGroup()
    {
        postBackHiddenField(ctrlBasestr+'hid_SessClear');
    }
            
    function fnClientValidate()
    { 

        var strerrmsg="";
        fnGetGridElements();

        if(fnRestrictSplChars()==false)
        return false;

        if(gv_SourceID!=null) 
        if(gv_SourceID.rows.length<=1 || gv_SourceID==null )
        strerrmsg+="Source Customer \n";

        if(gv_DestinationID!=null) 
        if(gv_DestinationID.rows.length<=1 || gv_DestinationID==null )
        strerrmsg+="Destination Customer\n";                    

        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        else
        {
            //document.body.style.cursor = 'wait';
            lblErrMsg.innerText = "Customer Merging in process... Please wait.";
            lblErrMsg.style.color ="#000000";
            
            var frmElements = document.aspnetForm.elements;
            
            for (i=0; i< frmElements.length; i++) 
            {
                var element = frmElements[i]; 
                element.disabled=true;
            }
            if (gv_SourceID!=null) 
            {         
                for(i=0;i<gv_SourceID.rows.length;i++)
                {
                    gv_SourceID.rows[i].cells[gv_SourceID.rows[i].cells.length-1].style.display="none";
                    gv_SourceID.rows[i].cells[gv_SourceID.rows[i].cells.length-2].style.display="none";
                }
                gv_SourceID.disabled=true;
            }

            if (gv_DestinationID!=null) 
            {         
                for(i=0;i<gv_DestinationID.rows.length;i++)
                {
                gv_DestinationID.rows[i].cells[gv_DestinationID.rows[i].cells.length-1].style.display="none";
                gv_DestinationID.rows[i].cells[gv_DestinationID.rows[i].cells.length-2].style.display="none";
                }
                gv_DestinationID.disabled=true;
            }
            postBackHiddenField(ctrlBasestr+'hid_SessValidate');

            return true;
        }
    }     
        
           
    function fnGeneral()
    {
    }

    function fnCursorNormal()
    {
        document.body.style.cursor="normal";    
    }

