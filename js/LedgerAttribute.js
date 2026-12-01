// JScript File
    var strService="LedgerAttributeService";
    var masterctrl="IdeatecMaster";
    var contentholder="ContentPlaceHolder1";
    var ctrlstr=masterctrl +"$" + contentholder+"$";
    var ctrlstr2="IdeatecMaster_ContentPlaceHolder1_"
    var lblMsg;
    var CurrentItem = 1;
    var txtPropertyGroup;
  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
        {
             
             txtPropertyGroup = document.getElementById(ctrlstr2 + "txtPropertyGroup");
            lblMsg=document.getElementById("lblmsg");
         } 
          
         function fnvalidate()
         {
             
                    var strerrmsg="";
                    fnElements();
                              
                    if(trimAll(txtPropertyGroup.value)=="") 
                        {
                            strerrmsg+="Attribute Group Name\n";
                        }
                                                                                               
                     if (fnCheckDuplication())
                        {
                            strerrmsg+="Duplication in Attribute name\n";
                        }
                     
                     if (! IsPropertyEntered())
                        {
                            strerrmsg+="Enter Attributes\n";
                        }
                   
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
            }
       
       
       function PropertyGroupChange()
       {    
           fnElements();
           LedgerAttributeService.CheckGroupDuplication(fnconcat("PropertyGroup" , OleDbTypeVarChar  , txtPropertyGroup.value,0),FnGroupCheckResult)                   
                        
            
       }
       
      function  FnGroupCheckResult(result)
        {   
            
           fnElements();
        
            if (result=="True")
            {  
                alert ("Attribute Group Name already exists. Please try another name\n");
                txtPropertyGroup.focus();
                txtPropertyGroup.value = ""
                return false;                
            }
            
            UpdatePropertyGroup();
            return true;
        }
        
        function UpdatePropertyGroup()
            {

                   for(i=1;i<=10;i++)
                    {
                    
                        var h_Data=document.getElementById(ctrlstr2+"h_Data"+i);
                        if (document.getElementById(ctrlstr2+"h_PropIds").value != "" && h_Data.value != "" )
                        {
                        
                            var strdata ;
                            var strval = new Array();
                    
                            strdata = h_Data.value;
                    
                            strval = strdata.split("`");
                            strval[2] = "U";
                            h_Data.value = strval[0] + "`" + strval[1] + "`" + strval[2];                		
                    
                        }
                        
                    
                    }

            }
        
        
        
     function CallWebMethod(methodType)
            {
               
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                 lblMsg.innerText =""; 

                 var strparam="";
                 var strsql="";
                 var strdata="";
                 var strarr;
                 var strtemp;
             
                  switch(methodType)
                      {
                            
                         case "insert":
                         
                                 for(var i=1;i<=10;i++)
                                    {
                                    
                                        txtProperty =document.getElementById(ctrlstr2+"txtProperty"+i);
                                        ColcboType =document.getElementById(ctrlstr2+"cboType"+i);
                                        h_Data=document.getElementById(ctrlstr2+"h_Data"+i);
       
                                        if(h_Data.value != "")
                                        {
                                              switch(ColcboType.value)
                                            {
                                                case "1":    
                                                
                                                       strsql += "*" + "T"
                                                       
                                                       strdata += "|"
                                                       strdata += fnconcat("PropertyGroup" , OleDbTypeVarChar  , txtPropertyGroup.value,1);
                                                       strdata += fnconcat("Name" , OleDbTypeVarChar  , txtProperty.value,1);
                                                       strdata += fnconcat("Type" , OleDbTypeInteger  , ColcboType.value,1);      
                                                       strdata += fnconcat("Text_MaxLength" , OleDbTypeInteger  , h_Data.value,0);      
                                                                            
                                                    break;
                                                case "2":
                                                       strsql += "*" + "D"
                                                       
                                                       strdata += "|"
                                                       strdata += fnconcat("PropertyGroup" , OleDbTypeVarChar  , txtPropertyGroup.value,1);
                                                       strdata += fnconcat("Name" , OleDbTypeVarChar  , txtProperty.value,1);
                                                       strdata += fnconcat("Type" , OleDbTypeInteger  , ColcboType.value,1);      
                                                       strdata += fnconcat("Details" , OleDbTypeVarChar  , h_Data.value,0);      
                                                    
                                                    break;
                                                case "3":
                                                        
                                                        strarr = new Array();
                                                        
                                                        strtemp = h_Data.value;
                                                        
                                                        strarr = strtemp.split(",");
                                                        
                                                        strsql += "*" + "N"
                                                       
                                                       strdata += "|"
                                                       strdata += fnconcat("PropertyGroup" , OleDbTypeVarChar  , txtPropertyGroup.value,1);
                                                       strdata += fnconcat("Name" , OleDbTypeVarChar  , txtProperty.value,1);
                                                       strdata += fnconcat("Type" , OleDbTypeInteger  , ColcboType.value,1);      
                                                       strdata += fnconcat("Number_Precision" , OleDbTypeInteger  , strarr[0],1);      
                                                       strdata += fnconcat("Number_Scale" , OleDbTypeInteger  , strarr[1],0);      
                                                                            
                                                    break;
                                                
                                            }
                                        }
                                        
                                    } 
                    
                               strparam = strsql + "^" + strdata         
                        
                               return strparam;
                               break;
                              
                        case "update":
                        
                               for(var i=1;i<=10;i++)
                                    {
                                        txtProperty =document.getElementById(ctrlstr2+"txtProperty"+i);
                                        ColcboType =document.getElementById(ctrlstr2+"cboType"+i);
                                        h_Data=document.getElementById(ctrlstr2+"h_Data"+i);
       
                                        if(h_Data.value != "")
                                        {
                                                                                              
                                               strdata += "|"
                                               strdata += fnconcat("PropertyGroup" , OleDbTypeVarChar  , txtPropertyGroup.value,1);
                                               strdata += fnconcat("Name" , OleDbTypeVarChar  , txtProperty.value,1);
                                               strdata += fnconcat("Type" , OleDbTypeInteger  , ColcboType.value,1);      
                                               strdata += fnconcat("Data" , OleDbTypeInteger  , h_Data.value,0);      
                                        }
                                    } 
                    
                               strparam = strdata         
                    
                               return strparam;
                               break;
                            
                        case "delete":
                                strparam = fnconcat("PropertyGroup" , OleDbTypeVarChar  , txtPropertyGroup.value,0);
                               return strparam;
                               break;
                               
                        case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_ledgerattribute";
                               break;
                        case "Report":
//                             window.open("../Reports/RP_ItemAttributes.aspx");
                              break;
                      }
            }
            
            
        function fnInsert(result)
        { 
            var divaadd=document.getElementById("divadd");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
            if(lblAlertMsg!=null)
                lblAlertMsg.innerHTML="";
            if(result== -1  ||  result==-100)
            {
                divadd.style.display ="table-cell";
            }
            lblMsg=document.getElementById("lblmsg");
            fnDisErr("Ledger Attributes", result, "Insertion", "Inserted" ,lblMsg );
        }

        function fnUpdate(result)
        {
            var divamod=document.getElementById("divmod");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
            if(lblAlertMsg!=null)
                lblAlertMsg.innerHTML="";
            if(result== -1  ||  result==-100)
            {
                divamod.style.display="table-cell";
            }
            lblMsg=document.getElementById("lblmsg");
            fnDisErr("Ledger Attributes", result, "Updation", "Updated",lblMsg  );
        }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Item Attributes", result, "Deletion", "Deleted",lblMsg  );
//          }
        
        function fnDelete(result)
        {
            var lblMsg=document.getElementById("lblmsg");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
            if(lblAlertMsg!=null)
                lblAlertMsg.innerHTML="";
            if(!isNaN(result))
            fnDelDisErr("Ledger Attributes", result, "Deletion", "Deleted",lblMsg);
            else
            fnDelErr("Ledger Attributes",lblMsg);
        }
        
        
       function fnSetFlagSetDiv(ControlID)
        {
          
                var divtext=document.getElementById("maxlength");
                var divdropdown=document.getElementById("values");
                var divnumber=document.getElementById("precision");
           var cboType = document.getElementById(ctrlstr2+"cboType"+ControlID);
           var h_PropIds = document.getElementById(ctrlstr2+"h_PropIds");
                var txtProperty;
                var ColcboType;
                var h_Data;
                var strIMode;
                var astrIMode;
                
                CurrentItem = ControlID;
                
                for(i=1;i<=10;i++)
                {
                
                    txtProperty = document.getElementById(ctrlstr2+"txtProperty"+i);
                    ColcboType = document.getElementById(ctrlstr2+"cboType"+i);
                    h_Data = document.getElementById(ctrlstr2+"h_Data"+i);
                    
                    if (h_PropIds.value != "")
                    {
                        if(h_Data.value != "")
                        {
                    
                            txtProperty.style.background = "cyan";                
                            ColcboType.style.background = "cyan"; 
                        } 
                    
                    }
                    
                    
                    if(txtProperty.style.background == "white" || txtProperty.style.background == "yellow" || txtProperty.style.background == "")
                    {
                        if (i == CurrentItem)
                        {
                            txtProperty.style.background = "yellow";                
                            ColcboType.style.background = "yellow";
                            h_Data.value = "";                
                        }
                        else
                        {            
                            txtProperty.style.background ="white";                
                            ColcboType.style.background = "white";                
                        }
                    }
                    
                    
                }
                 
                h_Data=document.getElementById(ctrlstr2+"h_Data"+CurrentItem);                
                strIMode ="";
                
                if (h_Data.value != "")
                {
                    strIMode = h_Data.value
                    astrIMode = new Array();
                    astrIMode = strIMode.split("`");
                    strIMode = astrIMode[2];
                }
                             
                switch(cboType.value)
                {
                    case "1":                
                        divtext.style.display="table-cell";
                        divdropdown.style.display="none";
                        divnumber.style.display="none";                        
                        
                        if (h_PropIds !="" && (h_Data.value == "" || strIMode=="I"))
                        {
                            document.getElementById(ctrlstr2+"btn_MaxSave").disabled = false
                            document.getElementById("btntextboxupdate").disabled = true  
                        } 
                        else
                        {
                            document.getElementById("btntextboxupdate").disabled = false
                            document.getElementById(ctrlstr2+"btn_MaxSave").disabled = true                        
                        }
                        
                        LoadTextBoxData(h_Data.value);                        
                        break;
                    case "2":
                        divtext.style.display="none";
                        divdropdown.style.display="table-cell";
                        divnumber.style.display="none";
                        
                        if (h_PropIds !="" && (h_Data.value == "" || strIMode=="I"))
                        {
                            document.getElementById(ctrlstr2+"btn_ValueSave").disabled = false
                            document.getElementById("btnupdatedropdown").disabled = true  
                        } 
                        else
                        {
                            document.getElementById("btnupdatedropdown").disabled = false
                            document.getElementById(ctrlstr2+"btn_ValueSave").disabled = true                        
                        }
                        
                        LoadDropDownData(h_Data.value);                        
                        break;
                    case "3":
                        divtext.style.display="none";
                        divdropdown.style.display="none";
                        divnumber.style.display="table-cell";
                        
                        if (h_PropIds !="" && (h_Data.value == "" || strIMode=="I"))
                        {
                            document.getElementById(ctrlstr2+"btn_ScaleSave").disabled = false
                            document.getElementById("btnnumberupdate").disabled = true  
                        } 
                        else
                        {
                            document.getElementById("btnnumberupdate").disabled = false
                            document.getElementById(ctrlstr2+"btn_ScaleSave").disabled = true                        
                        }
                        
                        LoadNumberData(h_Data.value);                        
                        break;
                    case "0":
                        divtext.style.display="none";
                        divdropdown.style.display="none";
                        divnumber.style.display="none";
                        ClearDetails();
                        break;        
                }
                        
                return true;        
        }
        
        function fnCheckDuplication()
        {
        
            var txtProperty;
            var txtPropertyCheck;
            var txt1;
            var txt2;   
            
            for(i=1;i<=10;i++)
            {
            
                txtProperty =document.getElementById(ctrlstr2+"txtProperty"+i);
                
                for(k=1;k<=10;k++)
                {
                    txtPropertyCheck=document.getElementById(ctrlstr2+"txtProperty"+k);
                    if(k!=i)
                    {                                                 
                        if(trimAll(txtProperty.value) != "" && trimAll(txtPropertyCheck.value) != "")
                        {                            
                            txt1=trimAll(txtProperty.value);
                            txt2=trimAll(txtPropertyCheck.value);
                            
                            txt1 = txt1.toUpperCase();
                            txt2 = txt2.toUpperCase();
                            
                            txt1 = txt1.replace(/ /,"");
                            txt2 = txt2.replace(/ /,"");
                             
                            if(txt1==txt2)
                            {                                   
                                return true;                            
                            }
                        }                       
                    }
                }
            
            }
        
            return false;
        }
        
        function IsPropertyEntered()
        {
             var EntryCounter=0;
             var txtProperty; 
             var ColcboType;
             var h_Data;
            
             for(i=1;i<=10;i++)
                {
                   txtProperty =document.getElementById(ctrlstr2+"txtProperty"+i);
                   ColcboType =document.getElementById(ctrlstr2+"cboType"+i);
                   h_Data=document.getElementById(ctrlstr2+"h_Data"+i);
				   
                   if (txtProperty.value != "" && ColcboType.value !="0" && h_Data.value !="")
                   {
                      EntryCounter++;    
                   }
                }

                if (EntryCounter==0)
                {
                    return false;
                }
                else
                {
                    return true;
                }

        }
        


function TextBoxSave()
   {
       
       	var txtMaxLength;
	   	var h_Data;
	   	var txtProperty;
		
		txtMaxLength=document.getElementById("txtMaxLength");
        h_Data=document.getElementById(ctrlstr2+"h_Data"+CurrentItem);
        txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
       
	   
       if (txtProperty.value == "")
       {
            alert("Enter a value for Attribute " + CurrentItem + ". and try again");     
            return false;     
       }
      			
       if (trimAll(txtMaxLength.value)=="")
       {
            alert("Enter a value for maxlength and try again");
            return false;            
       }
       else if (parseInt(txtMaxLength.value)==0)
       {
            alert("The value entered is 0");
            return false;       
       }
       else if (parseInt(txtMaxLength.value)>100)
       {    
            alert("The value entered is greater than 100");
            return false;       
       }
       else
       { 	 
            if (document.getElementById(ctrlstr2+"h_PropIds").value !="")
            {
               h_Data.value = parseInt(txtMaxLength.value) + "`" + "0" + "`" + "I";
            }  		
            else
            {
               h_Data.value = parseInt(txtMaxLength.value);
            }
            txtMaxLength.value="";
            SaveColor();
			var divtext=document.getElementById("maxlength");
			divtext.style.display="none";			
            return true;
       }
   
   }
   
   function TextBoxUpdate()
   {
       
       	var txtMaxLength;
	   	var h_Data;
	   	var txtProperty;
		
		txtMaxLength=document.getElementById("txtMaxLength");
        h_Data=document.getElementById(ctrlstr2+"h_Data"+CurrentItem);
        txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
       
	   
       if (txtProperty.value == "")
       {
            alert("Enter a value for attribute " + CurrentItem + ". and try again");     
            return false;     
       }
      			
       if (trimAll(txtMaxLength.value)=="")
       {
            alert("Enter a value for maxlength and try again");
            return false;            
       }
       else if (parseInt(txtMaxLength.value)==0)
       {
            alert("The value entered is 0");
            return false;       
       }
       else if (parseInt(txtMaxLength.value)>100)
       {    
            alert("The value entered is greater than 100");
            return false;       
       }
       else
       { 	   		
            var strdata 
            var strval = new Array();
            
            strdata = h_Data.value
            
            strval = strdata.split("`");
            
            strval[0] = parseInt(txtMaxLength.value);
            strval[2] = "U"
            
            h_Data.value = strval[0] + "`" + strval[1] + "`" + strval[2]
            txtMaxLength.value="";
            SaveColor();
			var divtext=document.getElementById("maxlength");
			divtext.style.display="none";			
            return true;
       }
   
   }
   
   
   
function NumberSave()
   {
       
       	var txtScale;
       	var txtPrecision;
	   	var h_Data;
	   	var txtProperty;
		
		
		txtPrecision=document.getElementById("txtPrecision");
		txtScale=document.getElementById("txtScale");		
        h_Data=document.getElementById(ctrlstr2+"h_Data"+CurrentItem);
        txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
       
	   
       if (txtProperty.value == "")
       {
            alert("Enter a value for attribute " + CurrentItem + ". and try again");
            return false;     
       }
      			
       if (trimAll(txtPrecision.value)=="" || trimAll(txtScale.value)=="")
       {
            alert("Enter a value for precision, scale and try again");
            return false;            
       }
       else if (parseInt(txtPrecision.value)==0)
       {
            alert("The value entered for precision is 0");
            return false;       
       }
       else if (parseInt(txtPrecision.value)>10 || parseInt(txtScale.value)>5)
       {    
            alert("The value entered is greater. Allowed values for precision is <= 10 and scale is <= 5.");
            return false;       
       }
       else
       { 	if (document.getElementById(ctrlstr2+"h_PropIds").value !="")
            {
               h_Data.value = txtPrecision.value + "," + txtScale.value + "`" + "0" + "`" + "I";
            }   		
            else
            {
                h_Data.value = txtPrecision.value + "," + txtScale.value;
            }
            txtPrecision.value = "";
            txtScale.value = "";
            SaveColor();
			var divprecision=document.getElementById("precision");
			divprecision.style.display="none";			
            return true;
       }
   
   }
   
   
   function NumberUpdate()
   {
       
       	var txtScale;
       	var txtPrecision;
	   	var h_Data;
	   	var txtProperty;
		
		
		txtPrecision=document.getElementById("txtPrecision");
		txtScale=document.getElementById("txtScale");		
        h_Data=document.getElementById(ctrlstr2+"h_Data"+CurrentItem);
        txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
       
	   
       if (txtProperty.value == "")
       {
            alert("Enter a value for attribute " + CurrentItem + ". and try again");
            return false;     
       }
      			
       if (trimAll(txtPrecision.value)=="" || trimAll(txtScale.value)=="")
       {
            alert("Enter a value for precision, scale and try again");
            return false;            
       }
       else if (parseInt(txtPrecision.value)==0)
       {
            alert("The value entered for precision is 0");
            return false;       
       }
       else if (parseInt(txtPrecision.value)>10 || parseInt(txtScale.value)>5)
       {    
            alert("The value entered is greater. Allowed values for precision is <= 10 and scale is <= 5.");
            return false;       
       }
       else
       { 	
       
            var strdata 
            var strval = new Array();
            
            strdata = h_Data.value
            
            strval = strdata.split("`");
            
            strval[0] = parseInt(txtPrecision.value) + "," + parseInt(txtScale.value);
                        
            strval[2] = "U"
                       
            h_Data.value = strval[0] + "`" + strval[1] + "`" + strval[2]          		
            
            txtPrecision.value = "";
            txtScale.value = "";
            SaveColor();
			var divprecision=document.getElementById("precision");
			divprecision.style.display="none";			
            return true;
       }
   
   }
   
   
function SaveColor()
   {
        var txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
        var ColcboType =document.getElementById(ctrlstr2+"cboType"+CurrentItem);
        txtProperty.style.background = "cyan";                
        ColcboType.style.background = "cyan";        
        return true;
   }
   
function DDAddValues()
   {
        var txtValues=document.getElementById(ctrlstr2+"txtValues");
        var lstvalues=document.getElementById("lstvalues");
        var txtProperty=document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);

        if (txtValues.value == "" || txtProperty.value=="")
           {
                alert("Enter value and attribute to add and try again");
                return false;     
           }                
        if (IsDDAddDuplicate(lstvalues))
        {
                alert("Cannot enter duplicate values");
                return false;     
        }
        AddItem(lstvalues,txtValues.value,txtValues.value);
        txtValues.value = "";
        txtValues.focus();
        return true;
   }
 
function DDRemoveValues()
   {
        
        var lstvalues=document.getElementById("lstvalues");
        var valc;
        var astrcval;
        var h_Data;
        var strIMode;
        var astrIMode;
        
                h_Data=document.getElementById(ctrlstr2+"h_Data"+CurrentItem);                
                strIMode ="";
                
                if (h_Data.value != "")
                {
                    strIMode = h_Data.value
                    astrIMode = new Array();
                    astrIMode = strIMode.split("`");
                    strIMode = astrIMode[2];
                }
       
        if (document.getElementById(ctrlstr2+"h_PropIds").value != "" &&  strIMode != "I" && h_Data.value != "" )
            {
                lstvalues.options[lstvalues.selectedIndex].text = "";
                valc = lstvalues.options[lstvalues.selectedIndex].value;
                astrcval = new Array();
                astrcval = valc.split("?"); 
                lstvalues.options[lstvalues.selectedIndex].value = astrcval[0] + "?" + astrcval[1] + "?D" 
            }
        else
            {
                
                RemoveSelected(lstvalues);
                document.getElementById(ctrlstr2+"txtValues").value="";        
            }
        
   }
   
function AddItem(objListBox, strText,strId)
    {
      var newOpt;
      newOpt = document.createElement("OPTION");
      newOpt = new Option(strText,strId);
      newOpt.id = strId;
      objListBox.add(newOpt);
    }

function LoadSelected()
{  
  var i;
  var lstvalues=document.getElementById("lstvalues");
  for (i = lstvalues.length - 1; i>=0; i--) 
  {
    if (lstvalues.options[i].selected) 
    {
        var txtValues=document.getElementById(ctrlstr2+"txtValues");
        txtValues.value = objListBox.options[i].text;
        return true;
    }
  }
}

function RemoveSelected(objListBox)
{  
  var i;
  for (i = objListBox.length - 1; i>=0; i--) 
  {
    if (objListBox.options[i].selected) 
    {
      objListBox.remove(i);
    }
  }
}

function IsDDAddDuplicate(objListBox)
{  
  var i;
  var txtValues=document.getElementById(ctrlstr2+"txtValues");
  var txt1;
  var txt2;
  
  for (i = objListBox.length - 1; i>=0; i--) 
  {
    
      if(trimAll(objListBox.options[i].text) != "" && trimAll(txtValues.value) != "")
        {                            
            txt1=trimAll(objListBox.options[i].text);
            txt2=trimAll(txtValues.value);
            
            txt1 = txt1.toUpperCase();
            txt2 = txt2.toUpperCase();
            
            txt1 = txt1.replace(/ /,"");
            txt2 = txt2.replace(/ /,"");
             
            if(txt1==txt2)
            {                                   
                return true;                            
            }
        }                       
    
  }
  return false;
}


function SaveDropDown()
{

    var txtValues=document.getElementById(ctrlstr2+"txtValues");
    var lstvalues=document.getElementById("lstvalues");
    var txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
    var h_Data=document.getElementById(ctrlstr2+"h_Data"+CurrentItem);

    if (lstvalues.length == 0 || txtProperty.value=="")
       {
            alert("Enter values in the list and attribute name to save.");
            return false;     
       }                
   else
       { 	
            if (document.getElementById(ctrlstr2+"h_PropIds").value !="")   		
            {
                h_Data.value = ConcatinateFromlist(lstvalues) + "`" + "0" + "`" + "I";                        
            }
            else
            {
                h_Data.value = ConcatinateFromlist(lstvalues);                        
            }
            SaveColor();
	        var divvalues=document.getElementById("values");
	        divvalues.style.display="none";			
            return true;
       }
}

function UpdateDropDown()
{   
    var txtValues=document.getElementById(ctrlstr2+"txtValues");
    var lstvalues=document.getElementById("lstvalues");
    var txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
    var h_Data=document.getElementById(ctrlstr2+"h_Data"+CurrentItem);

    if (lstvalues.length == 0 || txtProperty.value=="")
       {
            alert("Enter values in the list and attribute name to save.");
            return false;     
       }                
   else
       { 	
            var strdata ;
            var strval = new Array();
            
            strdata = h_Data.value;
            
            strval = strdata.split("`");
            
            strval[0] = ConcatinateFromlistUpdateMode(lstvalues);                        
            strval[2] = "U";
            
            h_Data.value = strval[0] + "`" + strval[1] + "`" + strval[2];                		
            
            SaveColor();
	        var divvalues=document.getElementById("values");
	        divvalues.style.display="none";
	        				
            return true;
       }
}




function DeleteProperty()
    {

        var h_Data=document.getElementById(ctrlstr2+"h_Data"+CurrentItem);
        var txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
        var ColcboType =document.getElementById(ctrlstr2+"cboType"+CurrentItem);
        var h_PropIds =document.getElementById(ctrlstr2+"h_PropIds");
        var strdata; 
        var strval = new Array();
        
        if (h_Data.value != "" && h_PropIds.value !="")
        {        
            strdata = h_Data.value;            
            strval = strdata.split("`");           
            strval[2] = "D";
            h_Data.value = strval[0] + "`" + strval[1] + "`" + strval[2];                		
            DeleteColor();
        }
        else
        {
            txtProperty.value = "";
            h_Data.value = "";
            ColcboType.value = "0";
            RestoreColor();                    
        }
        
        ClearDetails();
        
        var divvalues=document.getElementById("values");
        divvalues.style.display="none";	
        var divprecision=document.getElementById("precision");
		divprecision.style.display="none";	
        var divtext=document.getElementById("maxlength");
		divtext.style.display="none";		
        return true;
       
    }

function DeleteColor()
{
        var txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
        var ColcboType =document.getElementById(ctrlstr2+"cboType"+CurrentItem);
        txtProperty.style.background = "red";                
        ColcboType.style.background = "red";        
        return true;
}

function RestoreColor()
{
        var txtProperty =document.getElementById(ctrlstr2+"txtProperty"+CurrentItem);
        var ColcboType =document.getElementById(ctrlstr2+"cboType"+CurrentItem);
        txtProperty.style.background = "white";                
        ColcboType.style.background = "white";        
        return true;
}


function ConcatinateFromlistUpdateMode(objListBox)
{
  var constr="";  
  for (var i = objListBox.length - 1; i>=0; i--) 
  {
    constr = constr + "," + objListBox.options[i].value;    
    objListBox.remove(i);
  }
    constr = constr.substr(1);    
    return constr;
}



function ConcatinateFromlist(objListBox)
{
  var constr="";  
  for (var i = objListBox.length - 1; i>=0; i--) 
  {
    constr = constr + "," + objListBox.options[i].text;
    objListBox.remove(i);
  }
    constr = constr.substr(1);    
    return constr;
}

function RemoveAllFromlist(objListBox)
{
  for (var i = objListBox.length - 1; i>=0; i--) 
  {    
    objListBox.remove(i);
  }
}

function LoadTextBoxData(Data)
{
    if (Data != "")
    {   
        var strmain = new Array();
        var txtMaxLength=document.getElementById("txtMaxLength");
        strmain = Data.split("`");
        
        if (strmain[0]!=undefined)
        {
            if (isNaN(strmain[0])!=true)
            {
                txtMaxLength.value = strmain[0];      
            }
        }
    }
    else
    {
        ClearDetails();
    }
}

function LoadNumberData(Data)
{
    if (Data != "")
    {
        var strarr = new Array();
        var strmain = new Array();
        var txtPrecision=document.getElementById("txtPrecision");
        var txtScale=document.getElementById("txtScale");	
        
        strmain = Data.split("`");
        
        strarr = strmain[0].split(",");
        
        if(parseInt(txtPrecision.value)>10 || parseInt(txtScale.value)>5)
        
        if (strarr[0]!=undefined)
        {
            if (!isNaN(strarr[0]))
            {
                if(!parseInt(strarr[0])>10)
                    txtPrecision.value=strarr[0];
            }
        }
        
        if (strarr[1]!=undefined)
        {
            if (!isNaN(strarr[1]))
            
            if(!parseInt(strarr[1])>5)
                txtScale.value=strarr[1];
        }
    }
    else
    {
        ClearDetails();
    }
}


function LoadDropDownData(Data)
{
    if (Data != "")
    {
        var lstvalues=document.getElementById("lstvalues"); 
        RemoveAllFromlist(lstvalues)
        var h_PropIds =document.getElementById(ctrlstr2+"h_PropIds");
        var strarr = new Array();
        var strmain = new Array();
        strmain = Data.split("`");
        
        strarr = strmain[0].split(",");
        
        for(var i=0;i<strarr.length;i++)
        {
            var strsub = new Array();
            strsub = strarr[i].split("?");    
            
            if (h_PropIds.value !="")
            {
                if (strsub.length > 1)
                {
                if (strsub.length == 3)
                    {
                        AddItem(lstvalues,"",strarr[i]);
                    }
                else
                    {
                        AddItem(lstvalues,strsub[1],strarr[i]);
                    }                    
                }
                else
                {
                    AddItem(lstvalues,strsub[0],strarr[i]);                    
                }
            }
            else
            {
                AddItem(lstvalues,strsub[0],strarr[i]);
            }            
        } 
    }
    else
    {
        ClearDetails();
    }
}
function ClearDetails()
{
    document.getElementById("txtMaxLength").value="";
    document.getElementById("txtPrecision").value="";
    document.getElementById("txtScale").value="";	
    var lstvalues=document.getElementById("lstvalues");    
    RemoveAllFromlist(lstvalues)    
}

function ItemSelected()
{
    var lstvalues=document.getElementById("lstvalues");
    var txtValues=document.getElementById(ctrlstr2+"txtValues");
    
    txtValues.value = lstvalues.options[lstvalues.selectedIndex].text;

}

function ModifySelectedItem()
{

    var lstvalues=document.getElementById("lstvalues");
    var txtValues=document.getElementById(ctrlstr2+"txtValues");
    var valc;
    var astrcval;
    
    if (txtValues.value=="")
    {
        alert ("Enter a value to modify");
        return false;        
    }
    if (IsDDAddDuplicate(lstvalues))
    {
        alert ("Duplicate entry is not allowed");
        return false;    
    }
    
    lstvalues.options[lstvalues.selectedIndex].text = txtValues.value;    
    valc = lstvalues.options[lstvalues.selectedIndex].value;
    astrcval = new Array();
    astrcval = valc.split("?"); 
    if (document.getElementById(ctrlstr2+"h_PropIds").value != "")
    {
        lstvalues.options[lstvalues.selectedIndex].value = astrcval[0] + "?" + txtValues.value
        txtValues.value="";
       
    }
    return true;
}


        function fnclear()
           {
               
             var txtProperty; 
             var ColcboType;
             var h_Data;
             
             var divtext=document.getElementById("maxlength");
             var divdropdown=document.getElementById("values");
             var divnumber=document.getElementById("precision");
            
                        divtext.style.display="none";
                        divdropdown.style.display="none";
                        divnumber.style.display="none";
            
             for(i=1;i<=10;i++)
                {
                   txtProperty =document.getElementById(ctrlstr2+"txtProperty"+i);
                   ColcboType =document.getElementById(ctrlstr2+"cboType"+i);
                   h_Data=document.getElementById(ctrlstr2+"h_Data"+i);
				   
                   txtProperty.value = ""; 
                   ColcboType.value ="0"; 
                   h_Data.value ="";
                   
                   txtProperty.style.background = "white";                
                   ColcboType.style.background = "white"; 
                   
                }
                
//                document.getElementById(ctrlstr2+"txtProperty"+1).value = "Name";
//                document.getElementById(ctrlstr2+"cboType"+1).value = 1;
//                document.getElementById(ctrlstr2+"h_Data"+1).value = 20;
//                
//                document.getElementById(ctrlstr2+"txtProperty"+1).disabled = true;
//                document.getElementById(ctrlstr2+"cboType"+1).disabled = true;
                
             document.getElementById(ctrlstr2 + "txtPropertyGroup").value = "";
                document.getElementById(ctrlstr2+"h_PropIds").value = "";
                
                ClearDetails();
                fnusctrl_Clear();
 //               fnusrCtrlReset();
                       
//                  var divaadd=document.getElementById("divadd");                  
//                  divaadd.style.display="table-cell";
//                  
//                  var divamod=document.getElementById("divmoddel");                  
//                  divamod.style.display="none";
                 
             }
             
             
     function KeyValidateDelimiters( textBox, textEvent )
            {
               var code = textEvent.which; // Netscape Method
               if (code == null)
               {                  
                  code = textEvent.keyCode;//IE 4 Method                  
               }
             
                //, * | ^ ~ $ `?            
            if( code != 44 && code != 42 && code != 124 && code != 94 && code != 126 && code != 36 && code != 96 && code != 63)
               {
                   return true;
               }
               else
               return false;
            }