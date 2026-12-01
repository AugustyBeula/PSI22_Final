// JScript File

var strService="ItemPropertyDDLSService";
var masterctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "FIRSTLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
 
 
    var cboPropertyGroup;
    var cboPropertyName;
    var gv_ID;
    var scount;

  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
         {
             cboPropertyGroup = document.getElementById(pageCtrlBaseStr + "cboPropertyGroup");
             cboPropertyName = document.getElementById(pageCtrlBaseStr + "cboPropertyName");
             gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
             hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
            
          }
          
                    
         function fnvalidate()
            {
                    var strerrmsg="";
                    fnElements();
                                      
                                    
                        if(trimAll(cboPropertyName.value)=="-1") 
                        strerrmsg+="Property Name\n";
                   
                    if(trimAll(cboPropertyGroup.value)=="-1") 
                        strerrmsg+="Property Group\n";
                         
                     if(gv_ID==null)
                    strerrmsg+="Property Values\n";
                    if (gv_ID!=null)
                    {  
                    if (gv_ID.rows.length<=1)
                    strerrmsg+="Property Values\n";
                    } 
                                       
                   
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
          
                
                
                
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                    lblMsg=document.getElementById("lblmsg");
                    lblMsg.innerText =""; 

                 var strparam=""
                 
                 
             
                  switch(methodType)
                      {
                            
                         case "insert":
                               ModeFlag=true;
                               return strparam;
                               break;
                              
                        case "update":
                               ModeFlag=true;
                               return cboPropertyName.value + "^" + hidSessionId.value;
                               break;
                            
                        case "delete":
                              return strparam;
                               break;
                               
                          case "Search":
                    
                               break;
                               
                        case "Report":
                              window.open("../Reports/RP_DDLReg.aspx");
                              break;

                      case "clear":
                          return hidSessionId.value;
                          break;
                              
                        
                      }
        
            }
            
            
        function fnInsert(result)
          { 
                var lblAlertMsg=document.getElementById("lblAlertMsg");
                if(lblAlertMsg!=null)
                lblAlertMsg.innerHTML="";
              lblMsg=document.getElementById("lblmsg");
              fnDisErr("Item Property Values", result, "Saved", "Saved" ,lblMsg );
          }

        function fnUpdate(result)
          {
                var lblAlertMsg=document.getElementById("lblAlertMsg");
                if(lblAlertMsg!=null)
                lblAlertMsg.innerHTML="";
              lblMsg=document.getElementById("lblmsg");
              fnDisErr("Item Property Values", result, "Saved", "Saved",lblMsg  );
          }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Complaint", result, "Deletion", "Deleted",lblMsg  );
//          }
        
    function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Item Property DDLs", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Item Property DDLs",lblMsg);
            }
            
        function fnclear()
           {
                 fnElements();
                   if(ModeFlag==false)
                   {
                       cboPropertyGroup.disabled=false;
                       cboPropertyName.disabled=false;
                       cboPropertyGroup.value="-1";
                       cboPropertyName.value="-1";
                       var divamod=document.getElementById("divmod");
                       divamod.style.display="table-cell";
                       document.getElementById(pageCtrlBaseStr+"hidpg").value = "";
                       postBackHiddenField(pageCtrlBaseStr+'hidreset');
                    }
                   if(ModeFlag==true)
                   {
                       cboPropertyGroup.disabled=true;
                       cboPropertyName.disabled=true;
                       GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                        if(GridBtnAdd!=null)
                            GridBtnAdd.style.display="none";

                        GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                        if(GridBtnUpdate!=null)
                            GridBtnUpdate.style.display="none";

                        GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                        if(GridBtnClear!=null)
                            GridBtnClear.style.display="none";
                            
                         var divamod=document.getElementById("divmod");
                         divamod.style.display="none";

                        if (gv_ID!=null) 
                        {         
                            for(i=0;i<gv_ID.rows.length;i++)
                            {
                            gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
                            gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
                            }
                            gv_ID.disabled=true;
                        }
                   }
                   
                   
                   
                 //   fnusctrl_Clear();
                 				         
                
                 
             }



function fnGroupSelect()
{
    fnElements();
     document.getElementById(pageCtrlBaseStr+"hidpg").value = cboPropertyGroup.value;
     postBackHiddenField(pageCtrlBaseStr+'hidselect');
}


function fnPropSelect()
{

    fnElements();
     document.getElementById(pageCtrlBaseStr+"hidpg").value = cboPropertyGroup.value;
     postBackHiddenField(pageCtrlBaseStr+'hidselectprop');

}

function fnctrlclear()
{
    var lblMsg=document.getElementById("lblmsg");
        lblMsg.innerText =""; 
        lblMsg.style.display="none";
   // postBackHiddenField(pageCtrlBaseStr+'hidreset');
}