    var strService="ExecutivesTarget_Service";
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
    var ctrlBasestr=masterctrl +"_" + contentholder+"_";
    
    var txtExecutives;
    var txtExecutives_Id;
    var cbo_FinYear;
    var hid_TargetID;
    var gvwExecutivesTarget;
    var hid_FinYear;
    var hid_ExecutiveID;
    var hidId;
    var Gridstrparam="";
   
      function fnElements()
    {
        
          txtExecutives = document.getElementById(pageCtrlBaseStr + "usrctrlExecutive_txtsearch");
         
          txtExecutives_Id = document.getElementById(pageCtrlBaseStr + "usrctrlExecutive_id");
        
          cbo_FinYear = document.getElementById(pageCtrlBaseStr + "cboFinYear");
        
          hid_TargetID = document.getElementById(pageCtrlBaseStr + "hid_TargetID");
       
          gvwExecutivesTarget = document.getElementById(pageCtrlBaseStr + "gvwExecutivesTarget");
          
          hid_FinYear = document.getElementById(pageCtrlBaseStr + "hid_FinYear");
         
          hid_ExecutiveID = document.getElementById(pageCtrlBaseStr + "hid_ExecutiveID");
         
          hidId = document.getElementById(pageCtrlBaseStr + "hidId");
         
         }
         
        function fnservice()
        {
            return strService;
        }
    
        function fnSelectedItem()
        {
          
            fnElements();
            var ExecutiveName = new Array();
            var strtxt=txtExecutives.value;
            ExecutiveName= strtxt.split(",");
            hidId.value=txtExecutives_Id.value;
            txtExecutives.value = ExecutiveName[0];
            strParam = fnconcat("ExecutiveID" , OleDbTypeBigInt , hidId.value, 1); 
            fnCallWS("ExecutivesTarget_Service",strParam,"sb_ExeTarget","fnExeTargetresult")
        }
    
    function fnExeTargetresult(result)
    {
        if(result>=1)
        {
            hid_TargetID.value=result;
            document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value="1";
            postBackHiddenField(pageCtrlBaseStr+"hid_ExeDetails");
            fnload(1);
        }
        else
        {
            for(inti=1;inti<gvwExecutivesTarget.rows.length;inti++)
                {
                    if((inti + 1) < 10)
                        strPrefix="gvwExecutivesTarget_ctl0";
                    else
                        strPrefix="gvwExecutivesTarget_ctl";

                    txtTarget=document.getElementById(pageCtrlBaseStr + strPrefix +  (inti+1) + "_txtTarget"); 
                    if(trimAll(txtTarget.value)!="")
                     {
                        txtTarget.value="";
                        txtTarget.disabled=false;
                     }   
                }  
            document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value="0";
            fnload(1);
        }
    }
        function fnvalidate()
    {
           
            var strerrmsg="";
            var txtTarget;
            var strmonth;
            
            fnElements();
         
            if(trimAll(txtExecutives_Id.value)=="") 
                strerrmsg+="Executive Name\n";
          
            if(cbo_FinYear.value=="-1" || cbo_FinYear.length==0) 
                strerrmsg+="Fin Year\n";
                
           for(inti=1;inti<gvwExecutivesTarget.rows.length;inti++)
           {
              
                if((inti + 1) < 10)
                strPrefix="gvwExecutivesTarget_ctl0";
                else
                strPrefix="gvwExecutivesTarget_ctl";
              
                txtTarget=document.getElementById(pageCtrlBaseStr + strPrefix +  (inti+1) + "_txtTarget"); 
                strmonth=gvwExecutivesTarget.rows[inti].cells[0].innerText;

                  if (gvwExecutivesTarget.rows.length-1 == inti)
                  {
                      if(trimAll(txtTarget.value)=="")
                        strerrmsg+=strmonth+=" Month Target \n";
                      
                      if(trimAll(txtTarget.value)!="")
                      if (parseFloat(txtTarget.value)==0) 
                         strerrmsg+=strmonth+=" Month Target Must Grater than Zero\n";
                      
                  }
                  else
                  {
                     if(trimAll(txtTarget.value)=="")
                        strerrmsg+=strmonth+=" Month Target \n";
                      
                      if(trimAll(txtTarget.value)!="")
                      if (parseFloat(txtTarget.value)==0) 
                         strerrmsg+=strmonth+=" Month Target Must Grater than Zero\n";
                      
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


        function CallWebMethod(methodType)
        {
            lblMsg=document.getElementById("lblmsg");
            lblMsg.innerText ="";

            fnElements();
              var strparam="";

            switch(methodType)
            {
                case "insert":
                      if(fnLoadSaveGrid()==true)
                       {     
                          ModeFlag=true;
                          return Gridstrparam;
                          break; 
                       }
                      else
                       {
                          return "";
                          break;
                       }
                case "update":
                      if(fnLoadSaveGrid()==true)
                       {     
                          ModeFlag=true;
                          return Gridstrparam;
                          break; 
                       }
                      else
                       {
                          return "";
                          break;
                       }


                case "delete":
                      ModeFlag=true;
                      strparam = fnconcat("ExecutiveID" , OleDbTypeBigInt , hid_ExecutiveID.value, 1); 
                      strparam += fnconcat("Year" , OleDbTypeInteger , hid_FinYear.value, 0);
                      return strparam

                case "Search":
                      return "../Search/Search2005.aspx?tgnm=sr_ExeTarget";                       
                      break;
                      
                case "Report":
                      break; 
            }
        }
 
    function fnLoadSaveGrid()
    {
        fnElements();
        var txtTarget; 
        var strmonth;
        var strTargetID;

              Gridstrparam += fnconcat("TargetID" , OleDbTypeBigInt , hid_TargetID.value, 1); 
              Gridstrparam += fnconcat("ExecutiveID" , OleDbTypeInteger , txtExecutives_Id.value, 1); 
              Gridstrparam += fnconcat("Year" , OleDbTypeInteger , cbo_FinYear.value, 1); 
              
        for(inti=1;inti<gvwExecutivesTarget.rows.length;inti++)
        {
            if((inti + 1) < 10)
            strPrefix="gvwExecutivesTarget_ctl0";
            else
            strPrefix="gvwExecutivesTarget_ctl";

            txtTarget=document.getElementById(pageCtrlBaseStr + strPrefix +  (inti+1) + "_txtTarget"); 
            strTargetID=gvwExecutivesTarget.rows[inti].cells[1].innerText;
            strmonth=gvwExecutivesTarget.rows[inti].cells[0].innerText;

              if (gvwExecutivesTarget.rows.length-1 == inti)
              {
                  if(trimAll(txtTarget.value)=="")
                   {
                    Gridstrparam += fnconcat(strmonth , OleDbTypeCurrency , '', 0);
                   }  
                  else
                   {
                    Gridstrparam += fnconcat(strmonth, OleDbTypeCurrency , txtTarget.value, 0);
                   }  
              }
              else
              {
                  if(trimAll(txtTarget.value)=="")
                   {
                    Gridstrparam += fnconcat(strmonth , OleDbTypeCurrency , '', 1);
                   }  
                  else
                   {
                    Gridstrparam += fnconcat(strmonth, OleDbTypeCurrency , txtTarget.value, 1);           
                   }  
               }
         } 
             Gridstrparam += "^"
            
        for(inti=1;inti<gvwExecutivesTarget.rows.length;inti++)
        {
            if((inti + 1) < 10)
            strPrefix="gvwExecutivesTarget_ctl0";
            else
            strPrefix="gvwExecutivesTarget_ctl";

            txtTarget=document.getElementById(pageCtrlBaseStr + strPrefix +  (inti+1) + "_txtTarget"); 
            strTargetID=gvwExecutivesTarget.rows[inti].cells[1].innerText;
            strmonth=gvwExecutivesTarget.rows[inti].cells[0].innerText;
            
              Gridstrparam += fnconcat("TargetID" , OleDbTypeBigInt , strTargetID, 1); 
              Gridstrparam += fnconcat("ExecutiveID" , OleDbTypeInteger , txtExecutives_Id.value, 1); 
              Gridstrparam += fnconcat("Year" , OleDbTypeInteger , cbo_FinYear.value, 1); 
              Gridstrparam += fnconcat("Month" , OleDbTypeVarChar , strmonth, 1); 
              if(trimAll(txtTarget.value)=="")
                Gridstrparam += fnconcat("Targetvalue" , OleDbTypeCurrency , '', 0);
              else
                Gridstrparam += fnconcat("Targetvalue", OleDbTypeCurrency , txtTarget.value, 0);           
              Gridstrparam += "#"
          }  
         return true;   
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
                fnDisErr("Executives Target:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Executives Target",result, "Insertion", "Inserted" ,lblMsg );
                fnAddReset();
            }
            else
            {
                if(result=="1")
                {   
                   fnDisErr("Executives Target",result, "Insertion", "Inserted" ,lblMsg );
                   fnclear();
                   fnAddctrlSetting();
                }
                else
                {
                    fnAddReset();
                    divadd.style.display ="table-cell";
                    lblMsg.innerText=result;
                }
            }
        }
        
       function fnUpdate(result)
        { 
           var lblMsg=document.getElementById("lblmsg");
            var divamod=document.getElementById("divmod");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
            if(result== -1  ||  result==-100)
            {
                divamod.style.display="table-cell";
                fnDisErr("Executives Target", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {   
                   fnDisErr("Executives Target",result, "Updation", "Updated" ,lblMsg );
                   fnctrlSetting();
                   //fnclear();
                   
                }
                else
                {
                    fnusrctrl_moddelBlock();
                    divamod.style.display ="table-cell";
                    lblMsg.innerText=result;
                }
            }
        }
        
        function fnDelete(result)
        {
            lblMsg=document.getElementById("lblmsg");
            fnDelDisErr("Executives Target", result, "Deletion", "Deleted",lblMsg  );
        }

        function fnclear()
        { 
            fnElements();
            if(ModeFlag==false)
            {
                txtExecutives.value="";
                txtExecutives_Id.value="";
                hid_TargetID.value=0;
                for(inti=1;inti<gvwExecutivesTarget.rows.length;inti++)
                {
                    if((inti + 1) < 10)
                        strPrefix="gvwExecutivesTarget_ctl0";
                    else
                        strPrefix="gvwExecutivesTarget_ctl";

                    txtTarget=document.getElementById(pageCtrlBaseStr + strPrefix +  (inti+1) + "_txtTarget"); 
                    if(trimAll(txtTarget.value)!="")
                     {
                        txtTarget.value="";
                        txtTarget.disabled=false;
                     }   
                }  
                  
                  postBackHiddenField(pageCtrlBaseStr+"hid_Clear");
            }
            if(ModeFlag==true)
            {
                txtExecutives.disabled=true;
                for(inti=1;inti<gvwExecutivesTarget.rows.length;inti++)
                {
                    if((inti + 1) < 10)
                        strPrefix="gvwExecutivesTarget_ctl0";
                    else
                        strPrefix="gvwExecutivesTarget_ctl";
                    txtTarget=document.getElementById(pageCtrlBaseStr + strPrefix +  (inti+1) + "_txtTarget"); 
                    txtTarget.disabled=true;
                }   
            }
          fnusctrl_Clear();  
        }

function fnFormatGrid()
{
    fnload(1)
}
function fnGeneral()
{
}