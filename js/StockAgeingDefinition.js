// JScript File

var strService="StockAgeingDefinition";
var PageContent="IdeatecTransaction_ContentPlaceHolder1_";
var masterctrl="IdeatecTransaction";
var ctrlstr2="IdeatecMaster_ContentPlaceHolder1_";
var contentholder="ContentPlaceHolder1";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";
var strErrorMsg="";

    function fnElements()
    {
        txt_Name=document.getElementById(PageContent+"txtName");
        hid_TypeVal=document.getElementById(PageContent+"hid_TypeVal");
        hid_TypeID=document.getElementById(PageContent+"hid_TypeID");
        hidPostbackSave=document.getElementById(PageContent+"hidPostbackSave");
        txtdefaultstart=document.getElementById(PageContent+"txtdefaultstart");
        gvwAgentCommission = document.getElementById(PageContent + "gvwAgentCommission");
    }

    function fnservice()
    {    
        return strService;
    }
            
    function fnGeneral()
    {
    }

    function fnvalidate()
    {
        fnElements()
        var txtEndPeriod;
        var txtPreEndPeriod;
        var inti;
        var txtDesc;
        
        hid_TypeID=document.getElementById(PageContent+"hid_TypeID");
                
        if(trimAll(txt_Name.value)=="") 
           strErrorMsg+="Name \n";
           
        if(trimAll(txtdefaultstart.value)=="") 
            strErrorMsg+="Defualt Start Period \n";
                       
        for(inti=1;inti<gvwAgentCommission.rows.length;inti++)
        {

            if((inti + 1) < 10)
            {
                strPrefix = "gvwAgentCommission_ctl0";
            }
            else
            {
                strPrefix="gvwAgentCommission_ctl";
            }   
            
            txtEndPeriod = document.getElementById(PageContent + strPrefix +  (inti+1) + "_txtEndPeriod"); 
            txtDesc = document.getElementById(PageContent + strPrefix +  (inti+1) + "_txtDesc");
            
            if (trimAll(txtEndPeriod.value)=='' && ((inti<gvwAgentCommission.rows.length-1) || (inti==1)))
            {
            
                strErrorMsg+="End Period Should not be empty.\n";
                
                if (strErrorMsg != "")
                { 
                break; 
                }
            }
            
            if(trimAll(txtDesc.value)=='')
            {
                strErrorMsg+="Description should not be Empty.\n"; 
                              
                if (strErrorMsg != "")
                { 
                break; 
                }
            }
            
            
        }

        if(strErrorMsg!="")
        {

            alert(strErrorMsg); 
            strErrorMsg="";
            return false;
        }
        else
        {
            //postBackHiddenField(PageContent+'hidPostbackSave'); 
            return true;
        }
    }
    
    function fnSetFocus() 
    {
        hid_Setfocus=document.getElementById(PageContent+"hid_Setfocus");
        hid_Setfocus.value="1";

    }
  
    function fnGridvalidate(result)
    {
        fnElements()
        var txtEndPeriod;
        var txtPreEndPeriod;
        
        if(trimAll(txtdefaultstart.value)=="") 
            strErrorMsg+="Enter Defualt Start Period \n";
          
        for(inti=1;inti<gvwAgentCommission.rows.length;inti++)
        {
            if (strErrorMsg != "")
            { 
            break; 
            }
                    
            if((inti + 1) < 10)
                strPrefix = "gvwAgentCommission_ctl0";
            else
                strPrefix="gvwAgentCommission_ctl";
                
            txtEndPeriod = document.getElementById(PageContent + strPrefix +  (inti+1) + "_txtEndPeriod");
            
             
            
            if(trimAll(txtEndPeriod.value)!='')
            {
                hid_TypeVal=document.getElementById(PageContent+"hid_TypeVal");
                
                if (inti > 0) 
                {
                                        
                    if (parseFloat(txtEndPeriod.value) <= parseFloat(txtdefaultstart.value)) 
                    {
                        strErrorMsg+="End Period " + txtEndPeriod.value + " should be GREATER than default Start period " + txtdefaultstart.value + "\n"; 
                        //strErrorMsg+="End Period " + txtEndPeriod.value + " should not less than default Start period " + txtdefaultstart.value + "\n"; 
                    }
                    if (inti > 1) 
                    {
                    
                      if((inti) < 10)
                         strPrefix = "gvwAgentCommission_ctl0";
                       else
                         strPrefix="gvwAgentCommission_ctl";
                    
                        txtPreEndPeriod = document.getElementById(PageContent + strPrefix +  (inti) + "_txtEndPeriod"); 
                        if (parseFloat(txtEndPeriod.value) <= parseFloat(txtPreEndPeriod.value)) 
                        {
                           //strErrorMsg+="End Period " + txtEndPeriod.value + " should not less than or equal to Start period " + txtPreEndPeriod.value + "\n"; 
                            strErrorMsg+="End Period " + txtEndPeriod.value + " should be GREATER than Start period " + txtPreEndPeriod.value + "\n"; 
                        }
                    }
                    
                    if (strErrorMsg != "")
                    { 
                    break; 
                    }
                }
            }
            else if (trimAll(txtEndPeriod.value)=='' && (inti<gvwAgentCommission.rows.length-1))
            {
            
                strErrorMsg+="End Period Should not be empty.\n";
                
                if (strErrorMsg != "")
                { 
                break; 
                }
            }
        }
        
        if(strErrorMsg!="")
        {
            if(result!="")
            {
                alert(strErrorMsg); 
                strErrorMsg="";
                return false;
            }
            else
            {
                return false;
            }
        }
        else
        {   
            custRound(txtEndPeriod.value,RatePrecision);
            hid_TypeVal.value = true;
            postBackHiddenField(PageContent+'hid_TypeVal'); 
            return true;  
           
        }    
    }


    function fnclear()
    {
        fnElements();
         if(ModeFlag==false)
           {
            hid_TypeID.value="";     
            hid_TypeVal.value="";       
            txt_Name.value="";
            txtdefaultstart.value="0";
            txt_Name.focus();
//            document.getElementById(ctrlBasestr + "AMDVC_" +"ctrlmode").value="0"
             postBackHiddenField(PageContent+'hid_SessClear'); 
            }
         if(ModeFlag==true)
         {
            //ModeFlag=false;
         }
         fnusctrl_Clear();
   
    }

function CallWebMethod(methodType)
{

    fnElements();
    var strparam="";
    
        switch(methodType)
            {
                case "insert":
                    ModeFlag=true;
                    strparam  = fnconcat("StockAgeBucketID" , OleDbTypeInteger ,0,1);
                    strparam += fnconcat("Name" , OleDbTypeVarChar , trimAll(txt_Name.value),1);
                    strparam += fnconcat("StartPeriod" , OleDbTypeVarChar , txtdefaultstart.value, 1);
                    strparam += fnconcat("CreatedOn" , OleDbTypeDBDate , "CreatedOn",1);
                    strparam += fnconcat("Created_ExecutiveID", OleDbTypeInteger , "Created_ExecutiveID", 0);

                    return strparam;
                    break;

                case "update":
                
                    ModeFlag=true;
                    strparam  = fnconcat("StockAgeBucketID" , OleDbTypeInteger ,hid_TypeID.value,1);
                    strparam += fnconcat("Name" , OleDbTypeVarChar , trimAll(txt_Name.value),1);
                    strparam += fnconcat("StartPeriod" , OleDbTypeVarChar , txtdefaultstart.value, 1);
                    strparam += fnconcat("UpdatedOn",OleDbTypeDBDate, "UpdatedOn", 1)
                    strparam += fnconcat("Updated_ExecutiveID", OleDbTypeInteger,"Updated_ExecutiveID", 0)

                    return strparam;
                    break;

                case "delete":
                    ModeFlag=true;
                    strparam = fnconcat("StockAgeBucketID" , OleDbTypeInteger  ,hid_TypeID.value,0);
                    return strparam;
                    break;
                    
                case "clear":
                    ModeFlag=false;
                    return strparam="";
                    break;    
                    
                case "Search":
                
                    return "../Search/Search2005.aspx?tgnm=sr_StockAgeingDefinition";
                    break;
                    
                case "Report":
                
//                    window.open("../Reports/RP_Bank.aspx");
//                    break;
        }

}


    function fnInsert(result)
    { 
        var lblMsg=document.getElementById("lblmsg");
        var divadd=document.getElementById("divadd");
        var lblAlertMsg=document.getElementById("lblAlertMsg");

        if(lblAlertMsg!=null)
            lblAlertMsg.innerHTML="";

        if(result== -1  ||  result==-100)
        {
            divadd.style.display ="table-cell";
            if(result!="-1")
                fnDisErr("Ageing Definition - Stock :",result,"Duplication","Duplication",lblMsg);
            else
                fnDisErr("Ageing Definition - Stock ", result, "Insertion", "Inserted", lblMsg);
            hideCommandColumn();
        }
        else
        {
            if(fnIsValidNumber(result)==true)
            {
                lblMsg.innerHTML ="Ageing Definition - Stock Inserted Successfully";
                fnAddctrlSetting();
                fnPrintDisable();
                hideCommandColumn();
            }
            else
            {
                divadd.style.display ="table-cell";
                lblMsg.innerHTML = result;
            }
        }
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
        
            if(result!="-1")
                fnDisErr("Ageing Definition - Stock :",result,"Duplication","Duplication",lblMsg);
            else
                fnDisErr("Ageing Definition - Stock ",result, "Updation", "Updated" ,lblMsg );
            fnusrctrl_moddelBlock();
            hideCommandColumn();
        }
        else
        {
            if(result=="1")
            {
                fnDisErr("Ageing Definition - Stock ", result, "Updation", "Updated",lblMsg);
                fnPrintDisable();
                hideCommandColumn();
            }
            else
            {
                divamod.style.display="table-cell";
                lblMsg.innerText=lblMsg;
            }
        }
    }
    
    function fnDelete(result)
    {
        var lblMsg=document.getElementById("lblmsg");
        if(!isNaN(result))
        fnDelDisErr("Ageing Definition - Stock ", result, "Deletion", "Deleted",lblMsg);
        else
        fnDelErr("Ageing Definition - Stock ",lblMsg);
    }
           
    function fnFormatGrid()
    {
        fnload(1);
    }


    function hideCommandColumn() {
        var grid = document.getElementById(PageContent + "gvwAgentCommission");
        if (!grid) return;

        var colIndex = grid.rows[0].cells.length - 1; // Assuming last column

        // Hide header cell
        if (grid.rows[0].cells[colIndex])
            grid.rows[0].cells[colIndex].style.display = "none";

        // Hide each row's cell in that column
        for (var i = 1; i < grid.rows.length; i++) {
            if (grid.rows[i].cells[colIndex])
                grid.rows[i].cells[colIndex].style.display = "none";
        }
    }