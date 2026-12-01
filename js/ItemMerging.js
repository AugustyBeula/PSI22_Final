    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlSourceStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var pageCtrlDestinationStr=masterctrl +"_" + contentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
    var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
    var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
      
    var gv_SourceID;
    var gv_DestinationID;
    var gvw_ErrMsg;
    var cboM_PropertyGroup;
    var divElements;
    var lblErrMsg;
                
           function fnGetGridElements()
            {
                cboM_PropertyGroup=document.getElementById(ctrlBasestr + "cboPropertyGroup");
                gv_SourceID = document.getElementById(pageCtrlSourceStr + "GV_IdeaGrid");
                gv_DestinationID = document.getElementById(pageCtrlDestinationStr + "GV_IdeaGrid");
                divElements= document.getElementById(ctrlBasestr + "divElements");
                lblErrMsg = document.getElementById(ctrlBasestr + "lblErrMsg");
                gvw_ErrMsg = document.getElementById(ctrlBasestr + "gvwErrMsg");
            }
           
            function fnFormatGrid()
            {
            }
            
            function fnRefresMsg(strMsg)
            {
                 lblErrMsg=document.getElementById(ctrlBasestr + "lblErrMsg");
                 lblErrMsg.innerText = strMsg;
            }
            
            function fnPropretyGroup()
            {
              postBackHiddenField(ctrlBasestr+'hid_SessClear');
            }
            
            function fnClientValidate()

            { 
            
                var strerrmsg="";
                fnGetGridElements();
                
                if(cboM_PropertyGroup.value=="-1")
                strerrmsg+="Property Group \n";
                
                if(fnRestrictSplChars()==false)
                    return false;
                
                if(gv_SourceID!=null) 
                    if(gv_SourceID.rows.length<=1 || gv_SourceID==null )
                        strerrmsg+="Source Part Numbers \n";
                        
                if(gv_DestinationID!=null) 
                    if(gv_DestinationID.rows.length<=1 || gv_DestinationID==null )
                        strerrmsg+="Destination Part Number\n";                    
                   
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                {
                    //document.body.style.cursor = 'wait';
                    lblErrMsg.innerText = "Item Merging in process... Please wait.";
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
                    document.getElementById(ctrlBasestr + "cboPropertyGroup");
                    postBackHiddenField(ctrlBasestr+'hid_SessValidate');
                    
                    if (gvw_ErrMsg!=null)
                    {
                      gvw_ErrMsg.style.display="none";                 
                      
                    }
                    return true;
                }
            }     
        
            function fnservice()
            {    
                return strService;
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
                            
                            break;
                             

                        case "update":
                         
                            break;
                            
                        case "delete":
                           
                            break;

                        case "Search":
                                    break;
                        case "Report":
                          
                            break;
                        case "print":
                          
                            break;

                    }

            }
               
            
            function fnGeneral()
            {

            }
          
            function fnInsert(result)
            { 
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Ad-hoc Stock IN Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Ad-hoc Stock IN Details",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    if(result.indexOf(":")!="-1")
                    {
                        var rnoid= result.split(":");
                        txtDCNo=document.getElementById(pageCtrlBaseStr+"txtDCNo");
                        txtDCNo.value = rnoid[1];
                        hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
                        hid_id.value = rnoid[0];
                        lblMsg.innerHTML ="<b>New Ad-hoc Stock IN Details :"+ rnoid[1]+ " </b>  Successfully Saved."
                        fnclear();
                        fnAddctrlSetting();
                    }
                    else
                    lblMsg.innerText=result;
                }
            }
          

            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                        fnDisErr("Ad-hoc Stock IN", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Ad-hoc Stock IN", result, "Updation", "Updated",lblMsg  );
                            fnctrlSetting();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }

            function fnDelete(result)
            {
                lblMsg=document.getElementById("lblmsg");
                fnDelDisErr("Ad-hoc Stock IN", result, "Deletion", "Deleted",lblMsg  );
            }

        
            function fnclear()
            {    

                
            }

           function fnFormatGrid()
            {
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
            }


function fnCursorNormal()
{
    document.body.style.cursor="normal";    
}